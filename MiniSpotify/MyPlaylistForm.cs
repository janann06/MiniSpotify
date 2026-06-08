using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace MiniSpotify
{
    public partial class MyPlaylistForm : Form
    {
        private int selectedSongId = 0;
        private string selectedFilePath = "";

        public MyPlaylistForm()
        {
            InitializeComponent();
        }

        private void LoadMySongs()
        {
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();

                string query = @"
SELECT 
    Songs.SongId,
    Songs.Title,
    Songs.Genre,
    Songs.FilePath,
    Songs.PlayCount,
    (SELECT COUNT(*) 
        FROM Likes 
        WHERE Likes.SongId = Songs.SongId) AS LikeCount
FROM Songs
WHERE UploadedBy = @id
ORDER BY SongId DESC";

                var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", Session.LoggedInUserId);

                var adapter = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dgvMySongs.DataSource = dt;

                // ===== GRID STYLE =====
                dgvMySongs.ReadOnly = true;
                dgvMySongs.AllowUserToAddRows = false;
                dgvMySongs.AllowUserToDeleteRows = false;
                dgvMySongs.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;

                dgvMySongs.MultiSelect = false;
                dgvMySongs.RowHeadersVisible = false;

                dgvMySongs.EnableHeadersVisualStyles = false;
                dgvMySongs.ColumnHeadersDefaultCellStyle.BackColor =
                    Color.FromArgb(64, 64, 122);

                dgvMySongs.ColumnHeadersDefaultCellStyle.ForeColor =
                    Color.White;

                dgvMySongs.ColumnHeadersDefaultCellStyle.Font =
                    new Font("Segoe UI", 10, FontStyle.Bold);

                dgvMySongs.ColumnHeadersHeight = 40;

                dgvMySongs.DefaultCellStyle.Font =
                    new Font("Segoe UI", 10);

                dgvMySongs.DefaultCellStyle.SelectionBackColor =
                    Color.FromArgb(230, 230, 250);

                dgvMySongs.DefaultCellStyle.SelectionForeColor =
                    Color.Black;

                dgvMySongs.BackgroundColor = Color.White;
                dgvMySongs.BorderStyle = BorderStyle.None;
                dgvMySongs.CellBorderStyle =
                    DataGridViewCellBorderStyle.SingleHorizontal;

                dgvMySongs.AlternatingRowsDefaultCellStyle.BackColor =
                    Color.FromArgb(245, 245, 250);

                dgvMySongs.RowTemplate.Height = 35;


                if (dgvMySongs.Columns.Contains("SongId"))
                    dgvMySongs.Columns["SongId"].Visible = false;

                if (dgvMySongs.Columns.Contains("FilePath"))
                    dgvMySongs.Columns["FilePath"].Visible = false;
            }
        }

        private void UpdateStats()
        {
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();

                string query = @"
SELECT 
COUNT(*) AS TotalSongs,
IFNULL(SUM(PlayCount),0) AS TotalPlays
FROM Songs
WHERE UploadedBy=@id";

                var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", Session.LoggedInUserId);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        lblTotalSongs.Text =
                            "🎵 Songs: " + reader["TotalSongs"];

                        lblTotalPlays.Text =
                            "▶ Plays: " + reader["TotalPlays"];
                    }
                }
            }

            LoadTotalLikes();
        }

        private void LoadTotalLikes()
        {
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();

                string query = @"
SELECT COUNT(*) 
FROM Likes
JOIN Songs ON Likes.SongId = Songs.SongId
WHERE Songs.UploadedBy=@id";

                var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", Session.LoggedInUserId);

                lblTotalLikes.Text =
                    "❤ Likes: " + cmd.ExecuteScalar();
            }
        }

        private void MyPlaylistForm_Load(object sender, EventArgs e)
        {
            LoadMySongs();
            UpdateStats();

            btnPlay.Enabled = false;
            btnDelete.Enabled = false;
        }

        private void dgvMySongs_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            selectedSongId =
                Convert.ToInt32(
                    dgvMySongs.Rows[e.RowIndex]
                    .Cells["SongId"].Value);

            selectedFilePath =
                dgvMySongs.Rows[e.RowIndex]
                .Cells["FilePath"].Value.ToString();

            btnPlay.Enabled = true;
            btnDelete.Enabled = true;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedSongId == 0) return;

            DialogResult result = MessageBox.Show(
                "Delete this song?",
                "Confirm",
                MessageBoxButtons.YesNo);

            if (result != DialogResult.Yes) return;

            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();

                // 1️⃣ delete comments first
                string deleteComments =
                    "DELETE FROM Comments WHERE SongId=@id";

                var cmd1 = new MySqlCommand(deleteComments, conn);
                cmd1.Parameters.AddWithValue("@id", selectedSongId);
                cmd1.ExecuteNonQuery();

                // 2️⃣ delete likes
                string deleteLikes =
                    "DELETE FROM Likes WHERE SongId=@id";

                var cmd2 = new MySqlCommand(deleteLikes, conn);
                cmd2.Parameters.AddWithValue("@id", selectedSongId);
                cmd2.ExecuteNonQuery();

                // 3️⃣ NOW delete song
                string deleteSong =
                    "DELETE FROM Songs WHERE SongId=@id AND UploadedBy=@u";

                var cmd3 = new MySqlCommand(deleteSong, conn);
                cmd3.Parameters.AddWithValue("@id", selectedSongId);
                cmd3.Parameters.AddWithValue("@u", Session.LoggedInUserId);
                cmd3.ExecuteNonQuery();
            }


            selectedSongId = 0;
            LoadMySongs();
            UpdateStats();

            btnPlay.Enabled = false;
            btnDelete.Enabled = false;
            // ⭐ stop dashboard player if deleted song was playing
            if (DashboardForm.Instance != null &&
                !DashboardForm.Instance.IsDisposed)
            {
                DashboardForm.Instance.StopIfPlaying(selectedSongId);
            }

        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            if (selectedSongId == 0) return;

            if (DashboardForm.Instance == null ||
                DashboardForm.Instance.IsDisposed)
            {
                DashboardForm dashboard = new DashboardForm();
                dashboard.Show();
            }

            DashboardForm.Instance.Show();
            DashboardForm.Instance.BringToFront();

            DashboardForm.Instance.PlaySongFromOutside(
                selectedSongId,
                selectedFilePath);

            this.Hide();
        }

        private void panelActions_Paint(object sender, PaintEventArgs e)
        {

        }

        
    }
}
