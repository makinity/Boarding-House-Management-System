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
    public partial class Bookings : Form
    {
        public int selectedTenantId;
        public int selectedRoomId;
        public Bookings()
        {
            InitializeComponent();
            SetupPaymentsListView();
            LoadMonths();
            LoadYears();

            // auto-select current month & year
            cbMonth.SelectedItem = DateTime.Now.ToString("MMMM");
            cbYear.SelectedItem = DateTime.Now.Year;

            TryLoadPayments();
        }

        private void LoadMonths()
        {
            cbMonth.Items.Clear();
            foreach (string month in System.Globalization.DateTimeFormatInfo
                                     .InvariantInfo.MonthNames)
            {
                if (!string.IsNullOrEmpty(month))
                    cbMonth.Items.Add(month);
            }
        }

        private void LoadYears()
        {
            cbYear.Items.Clear();
            int currentYear = DateTime.Now.Year;

            for (int i = currentYear - 5; i <= currentYear + 5; i++)
            {
                cbYear.Items.Add(i);
            }
        }

        private void SetupPaymentsListView()
        {
            lvPayments.View = View.Details;
            lvPayments.FullRowSelect = true;
            lvPayments.GridLines = true;

            lvPayments.Columns.Clear();
            lvPayments.Columns.Add("Tenant ID", 110);
            lvPayments.Columns.Add("Name", 170);
            lvPayments.Columns.Add("Room ID", 120);
            lvPayments.Columns.Add("Room Code", 150);
            lvPayments.Columns.Add("Status", 120);
            lvPayments.Columns.Add("Payment Status", 120);
        }

        private void LoadTenantsForPayments()
        {
            if (cbMonth.SelectedIndex == -1 || cbYear.SelectedIndex == -1)
            {
                MessageBox.Show("Please select month and year.");
                return;
            }

            string month = cbMonth.SelectedItem.ToString();
            int year = Convert.ToInt32(cbYear.SelectedItem);

            lvPayments.Items.Clear();

            string connStr = "server=localhost;database=board;uid=root;pwd=root;";
            string query = @"
        SELECT 
            t.idtenants,
            t.Name,
            t.RoomID,
            r.RoomCode,
            t.Status AS TenantStatus,
            IFNULL(p.PaymentStatus, 'Unpaid') AS PaymentStatus
        FROM tenants t
        INNER JOIN rooms r ON t.RoomID = r.idrooms
        LEFT JOIN payments p 
            ON p.TenantID = t.idtenants
           AND p.RoomID = t.RoomID
           AND p.Month = @month
           AND p.Year = @year
        WHERE t.Status = 'Active'
    ";

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                try
                {
                    conn.Open();

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@month", month);
                        cmd.Parameters.AddWithValue("@year", year);

                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                ListViewItem item = new ListViewItem(dr["idtenants"].ToString());
                                item.SubItems.Add(dr["Name"].ToString());
                                item.SubItems.Add(dr["RoomID"].ToString());
                                item.SubItems.Add(dr["RoomCode"].ToString());
                                item.SubItems.Add(dr["TenantStatus"].ToString());
                                item.SubItems.Add(dr["PaymentStatus"].ToString());

                                // OPTIONAL: visual feedback
                                if (dr["PaymentStatus"].ToString() == "Paid")
                                    item.BackColor = Color.LightGreen;
                                else
                                    item.BackColor = Color.MistyRose;

                                lvPayments.Items.Add(item);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading payments:\n" + ex.Message);
                }
            }
        }




        private void lvPayments_MouseDoubleClick(object sender, MouseEventArgs e)
        {

        }



        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {
            AdministratorForm main = new AdministratorForm();
            main.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Tenants main = new Tenants();
            main.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Rooms main = new Rooms();
            main.Show();
            this.Hide();
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            loginForm.Show();
            this.Close();
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void lvPayments_MouseClick(object sender, MouseEventArgs e)
        {
            if (lvPayments.SelectedItems.Count == 0)
                return;

            ListViewItem item = lvPayments.SelectedItems[0];

            selectedTenantId = Convert.ToInt32(item.SubItems[0].Text);
            selectedRoomId = Convert.ToInt32(item.SubItems[2].Text);

            TenantName.Text = item.SubItems[1].Text;
            RoomCode.Text = item.SubItems[3].Text;

            MarkAsPaid.Enabled = true;
            MarkAsUnpaid.Enabled = true;
        }

        private bool PaymentExists(int tenantId, int roomId, string month, int year)
        {
            string connStr = "server=localhost;database=board;uid=root;pwd=root;";
            string query = @"
        SELECT COUNT(*) 
        FROM payments 
        WHERE TenantID = @tenantId
          AND RoomID = @roomId
          AND Month = @month
          AND Year = @year
    ";

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@tenantId", tenantId);
                    cmd.Parameters.AddWithValue("@roomId", roomId);
                    cmd.Parameters.AddWithValue("@month", month);
                    cmd.Parameters.AddWithValue("@year", year);

                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        private void MarkAsPaid_Click(object sender, EventArgs e)
        {
            if (selectedTenantId == 0 || selectedRoomId == 0)
            {
                MessageBox.Show("Please select a tenant.");
                return;
            }

            if (cbMonth.SelectedIndex == -1 || cbYear.SelectedIndex == -1)
            {
                MessageBox.Show("Please select month and year.");
                return;
            }

            string month = cbMonth.SelectedItem.ToString();
            int year = Convert.ToInt32(cbYear.SelectedItem);

            string connStr = "server=localhost;database=board;uid=root;pwd=root;";

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();

                if (PaymentExists(selectedTenantId, selectedRoomId, month, year))
                {
                    // UPDATE
                    string updateQuery = @"
                UPDATE payments 
                SET PaymentStatus = 'Paid',
                    DateUpdated = NOW()
                WHERE TenantID = @tenantId
                  AND RoomID = @roomId
                  AND Month = @month
                  AND Year = @year
            ";

                    using (MySqlCommand cmd = new MySqlCommand(updateQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@tenantId", selectedTenantId);
                        cmd.Parameters.AddWithValue("@roomId", selectedRoomId);
                        cmd.Parameters.AddWithValue("@month", month);
                        cmd.Parameters.AddWithValue("@year", year);

                        cmd.ExecuteNonQuery();
                    }
                }
                else
                {
                    // INSERT
                    string insertQuery = @"
                INSERT INTO payments (TenantID, RoomID, Month, Year, PaymentStatus, DateUpdated)
                VALUES (@tenantId, @roomId, @month, @year, 'Paid', NOW())
            ";

                    using (MySqlCommand cmd = new MySqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@tenantId", selectedTenantId);
                        cmd.Parameters.AddWithValue("@roomId", selectedRoomId);
                        cmd.Parameters.AddWithValue("@month", month);
                        cmd.Parameters.AddWithValue("@year", year);

                        cmd.ExecuteNonQuery();
                    }
                }
            }

            MessageBox.Show("Payment marked as PAID ✅");

            TryLoadPayments();
        }

        private void MarkAsUnpaid_Click(object sender, EventArgs e)
        {
            if (selectedTenantId == 0 || selectedRoomId == 0)
            {
                MessageBox.Show("Please select a tenant.");
                return;
            }

            if (cbMonth.SelectedIndex == -1 || cbYear.SelectedIndex == -1)
            {
                MessageBox.Show("Please select month and year.");
                return;
            }

            string month = cbMonth.SelectedItem.ToString();
            int year = Convert.ToInt32(cbYear.SelectedItem);

            string connStr = "server=localhost;database=board;uid=root;pwd=root;";

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();

                if (PaymentExists(selectedTenantId, selectedRoomId, month, year))
                {
                    string updateQuery = @"
                UPDATE payments 
                SET PaymentStatus = 'Unpaid',
                    DateUpdated = NOW()
                WHERE TenantID = @tenantId
                  AND RoomID = @roomId
                  AND Month = @month
                  AND Year = @year
            ";

                    using (MySqlCommand cmd = new MySqlCommand(updateQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@tenantId", selectedTenantId);
                        cmd.Parameters.AddWithValue("@roomId", selectedRoomId);
                        cmd.Parameters.AddWithValue("@month", month);
                        cmd.Parameters.AddWithValue("@year", year);

                        cmd.ExecuteNonQuery();
                    }
                }
                else
                {
                    string insertQuery = @"
                INSERT INTO payments (TenantID, RoomID, Month, Year, PaymentStatus, DateUpdated)
                VALUES (@tenantId, @roomId, @month, @year, 'Unpaid', NOW())
            ";

                    using (MySqlCommand cmd = new MySqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@tenantId", selectedTenantId);
                        cmd.Parameters.AddWithValue("@roomId", selectedRoomId);
                        cmd.Parameters.AddWithValue("@month", month);
                        cmd.Parameters.AddWithValue("@year", year);

                        cmd.ExecuteNonQuery();
                    }
                }
            }

            MessageBox.Show("Payment marked as UNPAID ❌");

            TryLoadPayments();
        }

        private void cbMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            TryLoadPayments();
        }

        private void TryLoadPayments()
        {
            if (cbMonth.SelectedIndex == -1 || cbYear.SelectedIndex == -1)
                return;

            LoadTenantsForPayments();
        }

        private void cbYear_MouseClick(object sender, MouseEventArgs e)
        {
            TryLoadPayments();
        }
    }
}
