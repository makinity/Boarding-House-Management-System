using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BoardingHouseManagement
{
    public partial class Tenants : Form
    {
        public int selectedTenantId = 0;
        public int originalRoomId = 0;

        public Tenants()
        {
            InitializeComponent();
            LoadAvailableRooms();
            SetupTenantListView();
            for (int i = 0; i < lvTenants.Items.Count; i++)
            {
                if (i % 2 == 0)
                    lvTenants.Items[i].BackColor = Color.White;
                else
                    lvTenants.Items[i].BackColor = Color.FromArgb(245, 245, 245);
            }
            LoadTenants();
        }

        private void SetupTenantListView()
        {
            lvTenants.Columns.Clear();

            lvTenants.Columns.Add("ID", 90);
            lvTenants.Columns.Add("Name", 150);
            lvTenants.Columns.Add("Phone", 140);
            lvTenants.Columns.Add("Room ID", 90);
            lvTenants.Columns.Add("Date Joined", 170);
            lvTenants.Columns.Add("Status", 100);
        }

        private void LoadTenants()
        {
            lvTenants.Items.Clear();

            string connStr = "server=localhost;database=board;uid=root;pwd=root;";
            string query = "SELECT idtenants, Name, Phone, RoomID, DateJoined, Status FROM tenants";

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
                            ListViewItem item = new ListViewItem(dr["idtenants"].ToString());
                            item.SubItems.Add(dr["Name"].ToString());
                            item.SubItems.Add(dr["Phone"].ToString());
                            item.SubItems.Add(dr["RoomID"].ToString());
                            item.SubItems.Add(dr["DateJoined"].ToString());
                            item.SubItems.Add(dr["Status"].ToString());

                            lvTenants.Items.Add(item);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading tenants: " + ex.Message);
                }
            }

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {
            AdministratorForm main = new AdministratorForm();
            main.Show();
            this.Hide();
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

        private void label8_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            loginForm.Show();
            this.Close();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {
            Rooms main = new Rooms();
            main.Show();
            this.Hide();
        }

        private void Save_Click(object sender, EventArgs e)
        {
            // 1. Validate input
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text) ||
                cbRoomID.SelectedIndex == -1)
            {
                MessageBox.Show("Please complete all fields.");
                return;
            }

            string name = txtName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            ComboBoxItem selectedRoom = (ComboBoxItem)cbRoomID.SelectedItem;
            int roomId = selectedRoom.Value;
            DateTime dateJoined = dateTimePicker1.Value;
            string tenantStatus = "Active";

            string connStr = "server=localhost;database=board;uid=root;pwd=root;";

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                MySqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    string checkRoom = @"SELECT Capacity, Vacancy FROM rooms 
                                 WHERE idrooms = @RoomID";

                    int capacity = 0;
                    int vacancy = 0;

                    using (MySqlCommand cmd = new MySqlCommand(checkRoom, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@RoomID", roomId);
                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (!dr.Read())
                                throw new Exception("Room not found.");

                            capacity = Convert.ToInt32(dr["Capacity"]);
                            vacancy = Convert.ToInt32(dr["Vacancy"]);
                        }
                    }

                    if (vacancy <= 0)
                    {
                        MessageBox.Show("Selected room is already full.");
                        transaction.Rollback();
                        return;
                    }

                    string insertTenant = @"INSERT INTO tenants 
                (Name, Phone, RoomID, DateJoined, Status)
                VALUES (@Name, @Phone, @RoomID, @DateJoined, @Status)";

                    using (MySqlCommand cmd = new MySqlCommand(insertTenant, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.Parameters.AddWithValue("@Phone", phone);
                        cmd.Parameters.AddWithValue("@RoomID", roomId);
                        cmd.Parameters.AddWithValue("@DateJoined", dateJoined);
                        cmd.Parameters.AddWithValue("@Status", tenantStatus);
                        cmd.ExecuteNonQuery();
                    }

                    int newVacancy = vacancy - 1;
                    string newStatus;

                    if (newVacancy == capacity)
                        newStatus = "Vacant";
                    else if (newVacancy == 0)
                        newStatus = "Occupied";
                    else
                        newStatus = "Partially Occupied";

                    string updateRoom = @"UPDATE rooms 
                SET Vacancy = @Vacancy, Status = @Status
                WHERE idrooms = @RoomID";

                    using (MySqlCommand cmd = new MySqlCommand(updateRoom, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@Vacancy", newVacancy);
                        cmd.Parameters.AddWithValue("@Status", newStatus);
                        cmd.Parameters.AddWithValue("@RoomID", roomId);
                        cmd.ExecuteNonQuery();
                    }

                    transaction.Commit();

                    MessageBox.Show("Tenant saved and room updated successfully!");
                    ClearTenantFields();
                    LoadTenants();
                    LoadAvailableRooms();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Error saving tenant:\n" + ex.Message);
                }
            }
        }

        private void LoadAvailableRooms()
        {
            cbRoomID.Items.Clear();

            string connStr = "server=localhost;database=board;uid=root;pwd=root;";
            string query = @"SELECT idrooms, RoomCode, Vacancy, Capacity
                     FROM rooms
                     WHERE Vacancy > 0";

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
                            int roomId = Convert.ToInt32(dr["idrooms"]);
                            string roomCode = dr["RoomCode"].ToString();
                            int vacancy = Convert.ToInt32(dr["Vacancy"]);
                            int capacity = Convert.ToInt32(dr["Capacity"]);

                            // Display text
                            string display = $"{roomCode} ({vacancy}/{capacity})";

                            // Store ID but show readable text
                            cbRoomID.Items.Add(new ComboBoxItem(display, roomId));
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading rooms:\n" + ex.Message);
                }
            }
        }


        private void ClearTenantFields()
        {
            txtName.Clear();
            txtPhone.Clear();
            cbRoomID.SelectedIndex = -1;
        }

        private void lvTenants_MouseClick(object sender, MouseEventArgs e)
        {
            if (lvTenants.SelectedItems.Count == 0)
                return;

            ListViewItem item = lvTenants.SelectedItems[0];

            selectedTenantId = Convert.ToInt32(item.SubItems[0].Text);
            txtName.Text = item.SubItems[1].Text;
            txtPhone.Text = item.SubItems[2].Text;
            originalRoomId = Convert.ToInt32(item.SubItems[3].Text);

            foreach (ComboBoxItem cbItem in cbRoomID.Items)
            {
                if (cbItem.Value == originalRoomId)
                {
                    cbRoomID.SelectedItem = cbItem;
                    break;
                }
            }
        }

        private void Update_Click(object sender, EventArgs e)
        {
            if (selectedTenantId == 0)
            {
                MessageBox.Show("Please select a tenant to update.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text) ||
                cbRoomID.SelectedIndex == -1)
            {
                MessageBox.Show("Please complete all fields.");
                return;
            }

            string name = txtName.Text.Trim();
            string phone = txtPhone.Text.Trim();

            ComboBoxItem selectedRoom = (ComboBoxItem)cbRoomID.SelectedItem;
            int newRoomId = selectedRoom.Value;

            string connStr = "server=localhost;database=board;uid=root;pwd=root;";

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                MySqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // 🔄 IF ROOM CHANGED
                    if (newRoomId != originalRoomId)
                    {
                        // 1️⃣ Check NEW room vacancy
                        string checkRoom = @"SELECT Capacity, Vacancy 
                                     FROM rooms 
                                     WHERE idrooms = @RoomID";

                        int capacity;
                        int vacancy;

                        using (MySqlCommand cmd = new MySqlCommand(checkRoom, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@RoomID", newRoomId);
                            using (MySqlDataReader dr = cmd.ExecuteReader())
                            {
                                if (!dr.Read())
                                    throw new Exception("Selected room not found.");

                                capacity = Convert.ToInt32(dr["Capacity"]);
                                vacancy = Convert.ToInt32(dr["Vacancy"]);
                            }
                        }

                        if (vacancy <= 0)
                        {
                            MessageBox.Show("Selected room is already full.");
                            transaction.Rollback();
                            return;
                        }

                        // 2️⃣ RESTORE OLD ROOM vacancy
                        string restoreOldRoom = @"
                    UPDATE rooms
                    SET Vacancy = Vacancy + 1,
                        Status = CASE
                            WHEN Vacancy + 1 = Capacity THEN 'Vacant'
                            ELSE 'Partially Occupied'
                        END
                    WHERE idrooms = @OldRoomID";

                        using (MySqlCommand cmd = new MySqlCommand(restoreOldRoom, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@OldRoomID", originalRoomId);
                            cmd.ExecuteNonQuery();
                        }

                        // 3️⃣ REDUCE NEW ROOM vacancy
                        string updateNewRoom = @"
                    UPDATE rooms
                    SET Vacancy = Vacancy - 1,
                        Status = CASE
                            WHEN Vacancy - 1 = 0 THEN 'Occupied'
                            ELSE 'Partially Occupied'
                        END
                    WHERE idrooms = @NewRoomID";

                        using (MySqlCommand cmd = new MySqlCommand(updateNewRoom, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@NewRoomID", newRoomId);
                            cmd.ExecuteNonQuery();
                        }

                        // 4️⃣ DELETE OLD PAYMENT RECORDS (VERY IMPORTANT)
                        string deleteOldPayments = @"
                    DELETE FROM payments
                    WHERE TenantID = @TenantID
                      AND RoomID = @OldRoomID";

                        using (MySqlCommand cmd = new MySqlCommand(deleteOldPayments, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@TenantID", selectedTenantId);
                            cmd.Parameters.AddWithValue("@OldRoomID", originalRoomId);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // 5️⃣ UPDATE TENANT DETAILS
                    string updateTenant = @"
                UPDATE tenants
                SET Name = @Name,
                    Phone = @Phone,
                    RoomID = @RoomID
                WHERE idtenants = @TenantID";

                    using (MySqlCommand cmd = new MySqlCommand(updateTenant, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.Parameters.AddWithValue("@Phone", phone);
                        cmd.Parameters.AddWithValue("@RoomID", newRoomId);
                        cmd.Parameters.AddWithValue("@TenantID", selectedTenantId);
                        cmd.ExecuteNonQuery();
                    }

                    transaction.Commit();

                    MessageBox.Show("Tenant updated successfully!");

                    ClearTenantFields();
                    LoadTenants();
                    LoadAvailableRooms();

                    selectedTenantId = 0;
                    originalRoomId = 0;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Error updating tenant:\n" + ex.Message);
                }
            }
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            if (selectedTenantId == 0)
            {
                MessageBox.Show("Please select a tenant to delete.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete this tenant?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            string connStr = "server=localhost;database=board;uid=root;pwd=root;";

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                MySqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // 1️⃣ Get tenant's room ID
                    string getRoom = @"SELECT RoomID FROM tenants 
                               WHERE idtenants = @TenantID";

                    int roomId;

                    using (MySqlCommand cmd = new MySqlCommand(getRoom, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@TenantID", selectedTenantId);
                        object result = cmd.ExecuteScalar();

                        if (result == null)
                            throw new Exception("Tenant not found.");

                        roomId = Convert.ToInt32(result);
                    }

                    // 2️⃣ Delete tenant
                    string deleteTenant = @"DELETE FROM tenants 
                                    WHERE idtenants = @TenantID";

                    using (MySqlCommand cmd = new MySqlCommand(deleteTenant, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@TenantID", selectedTenantId);
                        cmd.ExecuteNonQuery();
                    }

                    // 3️⃣ Restore room vacancy
                    string updateRoom = @"UPDATE rooms
                SET Vacancy = Vacancy + 1,
                    Status = CASE
                        WHEN Vacancy + 1 = Capacity THEN 'Vacant'
                        ELSE 'Partially Occupied'
                    END
                WHERE idrooms = @RoomID";

                    using (MySqlCommand cmd = new MySqlCommand(updateRoom, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@RoomID", roomId);
                        cmd.ExecuteNonQuery();
                    }

                    transaction.Commit();

                    MessageBox.Show("Tenant deleted successfully!");

                    ClearTenantFields();
                    LoadTenants();
                    LoadAvailableRooms();

                    selectedTenantId = 0;
                    originalRoomId = 0;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Error deleting tenant:\n" + ex.Message);
                }
            }
        }

        private void SearchTenants(string keyword)
        {
            lvTenants.Items.Clear();

            string connStr = "server=localhost;database=board;uid=root;pwd=root;";
            string query = @"SELECT idtenants, Name, Phone, RoomID, DateJoined, Status
                     FROM tenants
                     WHERE Name LIKE @search
                        OR Phone LIKE @search
                        OR Status LIKE @search";

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                try
                {
                    conn.Open();

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@search", "%" + keyword + "%");

                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                ListViewItem item = new ListViewItem(dr["idtenants"].ToString());
                                item.SubItems.Add(dr["Name"].ToString());
                                item.SubItems.Add(dr["Phone"].ToString());
                                item.SubItems.Add(dr["RoomID"].ToString());
                                item.SubItems.Add(dr["DateJoined"].ToString());
                                item.SubItems.Add(dr["Status"].ToString());

                                lvTenants.Items.Add(item);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Search error:\n" + ex.Message);
                }
            }
        }

        private void searchIcon_Click(object sender, EventArgs e)
        {
            string keyword = searchBox.Text.Trim();

            MessageBox.Show("Searching: " + keyword);

            if (string.IsNullOrWhiteSpace(keyword))
            {
                LoadTenants(); 
                return;
            }

            SearchTenants(keyword);
        }
    }
}
