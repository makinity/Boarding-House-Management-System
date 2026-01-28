using Guna.UI2.WinForms;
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
    public partial class AdministratorForm : Form
    {
        string connStr = "server=localhost;database=board;uid=root;pwd=root;";
        Dictionary<string, Guna2Panel> roomPanels;


        public AdministratorForm()
        {
            InitializeComponent();
            
            lblTotalRooms.Text = GetTotalRooms().ToString();

            var (vacant, occupied) = GetRoomStatusCount();
            lblTenants.Text = GetTotalTenants().ToString();

            roomPanels = new Dictionary<string, Guna2Panel>
                {
                    { "R-101", guna2Panel31 },
                    { "R-102", guna2Panel29 },
                    { "R-103", guna2Panel27 },
                    { "R-104", guna2Panel25 },
                    { "R-105", guna2Panel35 },

                    { "R-201", guna2Panel15 },
                    { "R-202", guna2Panel13 },
                    { "R-203", guna2Panel11 },
                    { "R-204", guna2Panel9 },
                    { "R-205", guna2Panel39 },

                    { "R-301", guna2Panel7 },
                    { "R-302", guna2Panel5 },
                    { "R-303", guna2Panel3 },
                    { "R-304", guna2Panel1 },
                    { "R-305", guna2Panel33 },

                    { "R-401", guna2Panel23 },
                    { "R-402", guna2Panel21 },
                    { "R-403", guna2Panel19 },
                    { "R-404", guna2Panel17 },
                    { "R-405", guna2Panel37 },
                };
            LoadRoomsDonut();

        }

        private void LoadRoomsDonut()
        {
            int totalRooms = GetTotalRooms();
            var (vacant, occupied) = GetRoomStatusCount();

            double occupiedPercent = (double)occupied / totalRooms * 100;

            guna2CircleProgressBar1.Minimum = 0;
            guna2CircleProgressBar1.Maximum = 100;
            guna2CircleProgressBar1.Value = (int)Math.Round(occupiedPercent);

            guna2CircleProgressBar1.ProgressColor = Color.Gold;    
            guna2CircleProgressBar1.ProgressColor2 = Color.Gold;
            guna2CircleProgressBar1.FillColor = Color.DodgerBlue; 
            guna2CircleProgressBar1.BackColor = Color.Transparent;

            LoadRoomsPlanPanels();

        }

        private void LoadRoomsPlanPanels()
        {
            string query = "SELECT idrooms, RoomCode, Status FROM rooms";

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        string roomCode = dr["RoomCode"].ToString();
                        string status = dr["Status"].ToString();
                        int roomId = Convert.ToInt32(dr["idrooms"]);

                        // skip if panel not mapped
                        if (!roomPanels.ContainsKey(roomCode))
                            continue;

                        Guna2Panel panel = roomPanels[roomCode];

                        panel.FillColor = status == "Vacant"
                            ? Color.LightSkyBlue
                            : Color.Gold;

                        panel.Tag = roomId;

                        if (guna2HtmlToolTip1 != null)
                        {
                            guna2HtmlToolTip1.SetToolTip(
                                panel,
                                $"{roomCode} - {status}"
                            );
                        }
                    }
                }
            }
        }



        private int GetTotalRooms()
        {
            string query = "SELECT COUNT(*) FROM rooms";
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        private (int vacant, int occupied) GetRoomStatusCount()
        {
            string query = @"
        SELECT 
            SUM(Status = 'Vacant') AS Vacant,
            SUM(Status = 'Occupied') AS Occupied
        FROM rooms";

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return (
                            Convert.ToInt32(dr["Vacant"]),
                            Convert.ToInt32(dr["Occupied"])
                        );
                    }
                }
            }
            return (0, 0);
        }

        private int GetTotalTenants()
        {
            string query = "SELECT COUNT(*) FROM tenants WHERE Status = 'Active'";
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }


        private void pictureBox7_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void slot_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Panel12_Paint(object sender, PaintEventArgs e)
        {

        }

        private void slot_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click_1(object sender, EventArgs e)
        {
            Tenants main = new Tenants();
            main.Show();
            this.Hide();
        }

        private void label3_Click_1(object sender, EventArgs e)
        {
            Rooms main = new Rooms();
            main.Show();
            this.Hide();
        }

        private void label4_Click_1(object sender, EventArgs e)
        {
            Bookings main = new Bookings();
            main.Show();
            this.Hide();
        }

        private void label19_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            loginForm.Show();
            this.Close();
        }
    }
}
