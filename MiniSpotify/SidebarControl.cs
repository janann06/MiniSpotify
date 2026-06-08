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
    public partial class SidebarControl : UserControl
    {
        public SidebarControl()
        {
            InitializeComponent();
            lblUsername.Text = "Hi, " + Session.Username;
        }

        private void OpenForm(Form formToOpen)
        {
            Form currentForm = this.ParentForm;

            formToOpen.StartPosition = FormStartPosition.CenterScreen;
            formToOpen.Show();

            if (currentForm != null)
                currentForm.Hide();   // ← use Hide instead of Close
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            
        }

        private void btnUploadSongs_Click(object sender, EventArgs e)
        {
            
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            
        }
        // home button
        private void button1_Click(object sender, EventArgs e)
        {
            OpenForm(new DashboardForm());
            this.Hide();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void mediaPlayer_Enter(object sender, EventArgs e)
        {

        }
        // logout button
        private void button7_Click(object sender, EventArgs e)
        {
            Session.LoggedInUserId = 0;
            OpenForm(new LoginForm());
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            OpenForm(new SettingsForm());
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            OpenForm(new CreatorCommentsForm());
            this.Hide();
        }
 
        private void button4_Click(object sender, EventArgs e)
        {
            OpenForm(new UploadSongForm());
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            OpenForm(new LikedSongsForm());
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            OpenForm(new MyPlaylistForm());
            this.Hide();
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelSidebar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblUsername_Click(object sender, EventArgs e)
        {

        }

        private void SidebarControl_Load(object sender, EventArgs e)
        {
            LoadUserProfile();
        }
        private void LoadUserProfile()
        {

            string defaultPath = Path.Combine(
                Application.StartupPath,
                "Assets",
                "default_user.png");

            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();

                string query =
                    "SELECT ProfileImagePath FROM Users WHERE UserId=@id";

                var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id",
                    Session.LoggedInUserId);

                object result = cmd.ExecuteScalar();

                string imagePath = result?.ToString();

                if (!string.IsNullOrEmpty(imagePath) &&
                    File.Exists(imagePath))
                {
                    picProfile.Image = Image.FromFile(imagePath);
                }
                else if (File.Exists(defaultPath))
                {
                    picProfile.Image = Image.FromFile(defaultPath);
                }
                else
                {
                    picProfile.Image = null;
                }
            }
        }
    }

}
