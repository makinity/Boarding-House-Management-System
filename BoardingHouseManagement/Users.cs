using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.Cmp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BoardingHouseManagement
{
    public partial class Rooms : Form
    {
        public Rooms()
        {
            InitializeComponent();
            SetupRoomListView();

            for (int i = 0; i < lvRooms.Items.Count; i++)
            {
                if (i % 2 == 0)
                    lvRooms.Items[i].BackColor = Color.White;
                else
                    lvRooms.Items[i].BackColor = Color.FromArgb(245, 245, 245);
            }

            LoadRooms();
        }


        private void SetupRoomListView()
        {
            lvRooms.Columns.Clear();

            lvRooms.Columns.Add("ID", 172);
            lvRooms.Columns.Add("Room Code", 172);
            lvRooms.Columns.Add("Capacity", 172);
            lvRooms.Columns.Add("Vacancy", 172);
            lvRooms.Columns.Add("Status", 172);
        }


        private void panel9_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {
            AdministratorForm main = new AdministratorForm();
            main.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {
            Bookings main = new Bookings();
            main.Show();
            this.Hide();
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label10_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            loginForm.Show();
            this.Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Tenants main = new Tenants();
            main.Show();
            this.Hide();
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void LoadRooms()
        {
            lvRooms.Items.Clear();

            string connStr = "server=localhost;database=board;uid=root;pwd=root;";
            string query = "SELECT idrooms, RoomCode, Capacity, Vacancy, Status FROM rooms";

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                try
                {
                    conn.Open();

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            ListViewItem item = new ListViewItem(dr["idrooms"].ToString());
                            item.SubItems.Add(dr["RoomCode"].ToString());
                            item.SubItems.Add(dr["Capacity"].ToString());
                            item.SubItems.Add(dr["Vacancy"].ToString());
                            item.SubItems.Add(dr["Status"].ToString());

                            lvRooms.Items.Add(item);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading rooms: " + ex.Message);
                }
            }

        }

        private void Add_Room_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(RoomCode.Text))
            {
                MessageBox.Show("Please enter room code.");
                return;
            }

            if (Capacity.SelectedIndex == -1 || Vacancy.SelectedIndex == -1)
            {
                MessageBox.Show("Please select capacity and vacancy.");
                return;
            }

            string roomCode = RoomCode.Text.Trim();
            int capacity = Convert.ToInt32(Capacity.SelectedItem);
            int vacancy = Convert.ToInt32(Vacancy.SelectedItem);

            if (vacancy > capacity)
            {
                MessageBox.Show("Vacancy cannot exceed capacity.");
                return;
            }

            string status = GetRoomStatus(capacity, vacancy);

            string connStr = "server=localhost;database=board;uid=root;pwd=root;";
            string query = @"INSERT INTO rooms (RoomCode, Capacity, Vacancy, Status)
                     VALUES (@RoomCode, @Capacity, @Vacancy, @Status)";

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                try
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@RoomCode", roomCode);
                        cmd.Parameters.AddWithValue("@Capacity", capacity);
                        cmd.Parameters.AddWithValue("@Vacancy", vacancy);
                        cmd.Parameters.AddWithValue("@Status", status);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Room added successfully!");
                    ClearRoomFields();
                    LoadRooms();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error adding room:\n" + ex.Message);
                }
            }
        }
        private void ClearRoomFields()
        {
            RoomCode.Clear();
            Capacity.SelectedIndex = -1;
            Vacancy.SelectedIndex = -1;
            Status.SelectedIndex = -1;
        }

        public int selectedRoomId;
        private void lvRooms_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (lvRooms.SelectedItems.Count == 0)
                return;

            ListViewItem item = lvRooms.SelectedItems[0];

            RoomCode.Text = item.SubItems[1].Text;
            Capacity.Text = item.SubItems[2].Text;
            Vacancy.Text = item.SubItems[3].Text;
            Status.Text = item.SubItems[4].Text;

            selectedRoomId = Convert.ToInt32(item.SubItems[0].Text);
        }

        private void update_Click(object sender, EventArgs e)
        {
            if (selectedRoomId == 0)
            {
                MessageBox.Show("Please select a room to update.");
                return;
            }

            if (Capacity.SelectedIndex == -1 || Vacancy.SelectedIndex == -1)
            {
                MessageBox.Show("Please select capacity and vacancy.");
                return;
            }

            string roomCode = RoomCode.Text.Trim();
            int newCapacity = Convert.ToInt32(Capacity.SelectedItem);
            int newVacancy = Convert.ToInt32(Vacancy.SelectedItem);

            if (newVacancy > newCapacity)
            {
                MessageBox.Show("Vacancy cannot exceed capacity.");
                return;
            }

            int occupied = newCapacity - newVacancy;

            if (occupied < 0)
            {
                MessageBox.Show("Invalid occupancy values.");
                return;
            }

            string status = GetRoomStatus(newCapacity, newVacancy);

            string connStr = "server=localhost;database=board;uid=root;pwd=root;";
            string query = @"UPDATE rooms 
                     SET RoomCode = @RoomCode,
                         Capacity = @Capacity,
                         Vacancy = @Vacancy,
                         Status = @Status
                     WHERE idrooms = @RoomId";

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                try
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@RoomCode", roomCode);
                        cmd.Parameters.AddWithValue("@Capacity", newCapacity);
                        cmd.Parameters.AddWithValue("@Vacancy", newVacancy);
                        cmd.Parameters.AddWithValue("@Status", status);
                        cmd.Parameters.AddWithValue("@RoomId", selectedRoomId);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Room updated successfully!");
                    LoadRooms();
                    ClearRoomFields();
                    selectedRoomId = 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating room:\n" + ex.Message);
                }
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (selectedRoomId == 0)
            {
                MessageBox.Show("Please select a room to delete.");
                return;
            }

            int capacity = Convert.ToInt32(Capacity.SelectedItem);
            int vacancy = Convert.ToInt32(Vacancy.SelectedItem);
            int occupied = capacity - vacancy;

            if (occupied > 0)
            {
                MessageBox.Show("Cannot delete a room with tenants.",
                                "Action Denied",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete this room?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            string connStr = "server=localhost;database=board;uid=root;pwd=root;";
            string query = "DELETE FROM rooms WHERE idrooms = @RoomId";

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                try
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@RoomId", selectedRoomId);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Room deleted successfully!");
                    LoadRooms();
                    ClearRoomFields();
                    selectedRoomId = 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting room:\n" + ex.Message);
                }
            }
        }
        private string GetRoomStatus(int capacity, int vacancy)
        {
            if (vacancy == capacity)
                return "Vacant";
            else if (vacancy == 0)
                return "Occupied";
            else
                return "Partially Occupied";
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            ClearRoomFields();
        }

        private void SearchRooms(string keyword)
        {
            lvRooms.Items.Clear();

            string connStr = "server=localhost;database=board;uid=root;pwd=root;";
            string query = @"SELECT idrooms, RoomCode, Capacity, Vacancy, Status
                     FROM rooms
                     WHERE RoomCode LIKE @search
                        OR Status LIKE @search";

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@search", "%" + keyword + "%");

                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            ListViewItem item = new ListViewItem(dr["idrooms"].ToString());
                            item.SubItems.Add(dr["RoomCode"].ToString());
                            item.SubItems.Add(dr["Capacity"].ToString());
                            item.SubItems.Add(dr["Vacancy"].ToString());
                            item.SubItems.Add(dr["Status"].ToString());

                            lvRooms.Items.Add(item);
                        }
                    }
                }
            }
        }


        private void searchIcon_Click(object sender, EventArgs e)
        {
            string keyword = searchBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                LoadRooms(); // Reset if empty
            }
            else
            {
                SearchRooms(keyword);
            }
        }
    }
}
