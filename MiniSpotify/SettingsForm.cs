using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSpotify
{
    public partial class SettingsForm : Form
    {
        private string selectedProfilePath = "";
        public SettingsForm()
        {
            InitializeComponent();
        }

        private void SettingsForm_Load(object sender, EventArgs e)
        {
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();

                string query = "SELECT Username, Email, PasswordHash, ProfileImagePath FROM Users WHERE UserId=@id";

                var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", Session.LoggedInUserId);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        txtUsername.Text = reader["Username"].ToString();
                        txtEmail.Text = reader["Email"].ToString();

                        txtPassword.UseSystemPasswordChar = true;
                        txtPassword.Text = "";

                        string imagePath = reader["ProfileImagePath"].ToString();

                        string defaultPath = Path.Combine(Application.StartupPath, "default_user.png");

                        if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
                        {
                            picProfile.Image = Image.FromFile(imagePath);
                            selectedProfilePath = imagePath;
                        }
                        else if (File.Exists(defaultPath))
                        {
                            picProfile.Image = Image.FromFile(defaultPath);
                        }
                    }
                }
            }
        }

        private void btnChangePhoto_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files (*.jpg;*.png)|*.jpg;*.png";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                selectedProfilePath = ofd.FileName;

                // Load image safely
                Image img;
                using (var fs = new FileStream(selectedProfilePath, FileMode.Open, FileAccess.Read))
                {
                    img = Image.FromStream(fs);
                }

                picProfile.Image = new Bitmap(img);
            }
        }

        private void btnSaveChanges_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
        string.IsNullOrWhiteSpace(txtEmail.Text) ||
        string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("All fields required");
                return;
            }

            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();

                string query = @"UPDATE Users
                         SET Username=@u,
                             Email=@e,
                             PasswordHash=@p,
                             ProfileImagePath=@img
                         WHERE UserId=@id";

                var cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@u", txtUsername.Text);
                cmd.Parameters.AddWithValue("@e", txtEmail.Text);

                // HASH PASSWORD (VERY IMPORTANT)
                cmd.Parameters.AddWithValue("@p",
                    SecurityHelper.HashPassword(txtPassword.Text));

                cmd.Parameters.AddWithValue("@img", selectedProfilePath);
                cmd.Parameters.AddWithValue("@id", Session.LoggedInUserId);

                cmd.ExecuteNonQuery();
            }

            Session.Username = txtUsername.Text;

            MessageBox.Show("Profile Updated Successfully!");

        }
    }
}
