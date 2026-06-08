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
    public partial class UploadSongForm : Form
    {
        private string selectedFilePath = "";
        private string selectedImagePath = "";
        public Action RefreshDashboard;



        public UploadSongForm()
        {
            InitializeComponent();
            btnUpload.FlatAppearance.MouseOverBackColor = Color.FromArgb(90, 90, 150);
            btnSelectFile.FlatAppearance.MouseOverBackColor = Color.FromArgb(90, 90, 150);
            btnSelectImage.FlatAppearance.MouseOverBackColor = Color.FromArgb(90, 90, 150);


        }

        private void UploadSongForm_Load(object sender, EventArgs e)
        {
            cmbGenre.Items.AddRange(new string[]
{
    "Pop",
    "Rock",
    "Classical",
    "Jazz",
    "Hip Hop",
    "Electronic",
    "Devotional"
});

        }

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {
            panelCard.Location = new Point(
    (this.Width - panelCard.Width) / 2,
    (this.Height - panelCard.Height) / 2
);

        }

        private void btnSelectFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "MP3 Files (*.mp3)|*.mp3|WAV Files (*.wav)|*.wav|MP4 Files (*.mp4)|*.mp4";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                selectedFilePath = ofd.FileName;
                lblFileName.Text = System.IO.Path.GetFileName(selectedFilePath);
            }

        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            if (txtTitle.Text.Trim() == "")
            {
                MessageBox.Show("Enter song title.");
                return;
            }

            if (cmbGenre.SelectedIndex == -1)
            {
                MessageBox.Show("Select genre.");
                return;
            }

            if (string.IsNullOrEmpty(selectedFilePath))
            {
                MessageBox.Show("Select audio file.");
                return;
            }

            // If no image selected → set default
            if (string.IsNullOrEmpty(selectedImagePath))
            {
                selectedImagePath = "default_cover.jpg";
            }
            // ===== CREATE FOLDERS =====
            string songsFolder = Path.Combine(
                Application.StartupPath,
                "Assets",
                "Songs");

            string coversFolder = Path.Combine(
                Application.StartupPath,
                "Assets",
                "Covers");

            Directory.CreateDirectory(songsFolder);
            Directory.CreateDirectory(coversFolder);

            string newSongPath = Path.Combine(
    songsFolder,
    Path.GetFileName(selectedFilePath)
);

            File.Copy(selectedFilePath, newSongPath, true);

            string newImagePath;

            if (!string.IsNullOrEmpty(selectedImagePath)
                && File.Exists(selectedImagePath))
            {
                // user selected image → copy it
                newImagePath = Path.Combine(
                    coversFolder,
                    Path.GetFileName(selectedImagePath)
                );

                File.Copy(selectedImagePath, newImagePath, true);
            }
            else
            {
                // use default image (NO COPY NEEDED)
                newImagePath = Path.Combine(
                    coversFolder,
                    "default_cover.jpg"
                );
            }




            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();

                string query = @"INSERT INTO Songs 
            (Title, Genre, FilePath, UploadedBy, CoverImage) 
            VALUES (@t,@g,@f,@u,@c)";

                var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@t", txtTitle.Text);
                cmd.Parameters.AddWithValue("@g", cmbGenre.Text);
                cmd.Parameters.AddWithValue("@u", Session.LoggedInUserId);
                cmd.Parameters.AddWithValue("@f", newSongPath);
                cmd.Parameters.AddWithValue("@c", newImagePath);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Song uploaded successfully!");
            RefreshDashboard?.Invoke();
            this.Close();

        }
        private void btnSelectImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files (*.jpg;*.png)|*.jpg;*.png";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                selectedImagePath = ofd.FileName;
                pictureBoxCover.Image = Image.FromFile(selectedImagePath);
            }
        }
    }
}

