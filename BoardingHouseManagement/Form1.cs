using MySql.Data.MySqlClient;

namespace BoardingHouseManagement
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        //close btn
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        //login btn
        string connString = "server=localhost;database=board;uid=root;pwd=root;";
        private void button1_Click(object sender, EventArgs e)
        {
            string user = username.Text;
            string pass = password.Text;

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Please enter both username and password.");
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM users WHERE username = @user AND password = @pass";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@user", user);
                    cmd.Parameters.AddWithValue("@pass", pass);

                    int result = Convert.ToInt32(cmd.ExecuteScalar());

                    if (result > 0)
                    {
                        AdministratorForm main = new AdministratorForm();
                        main.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Invalid username or password.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error connecting to database: " + ex.Message);
            }
        }
    }
}
