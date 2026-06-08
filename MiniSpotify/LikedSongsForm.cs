using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSpotify
{
    public partial class LikedSongsForm : Form
    {
        private int selectedRowIndex = -1;
        private int selectedSongId = 0;
        private string selectedFilePath = "";

        public LikedSongsForm()
        {
            InitializeComponent();
        }

        private void LoadLikedSongs()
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
    Users.Username AS Uploader
FROM Likes
JOIN Songs ON Likes.SongId = Songs.SongId
JOIN Users ON Songs.UploadedBy = Users.UserId
WHERE Likes.UserId = @id
ORDER BY Songs.SongId DESC";

                var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", Session.LoggedInUserId);

                var adapter = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dgvLikedSongs.DataSource = dt;
                // ===== BEAUTIFUL GRID STYLE (Dashboard style) =====
                dgvLikedSongs.ReadOnly = true;
                dgvLikedSongs.AllowUserToDeleteRows = false;
                dgvLikedSongs.AllowUserToAddRows = false;

                dgvLikedSongs.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;

                dgvLikedSongs.MultiSelect = false;
                dgvLikedSongs.EditMode =
                    DataGridViewEditMode.EditProgrammatically;

                dgvLikedSongs.RowHeadersVisible = false;
                dgvLikedSongs.AllowUserToResizeRows = false;

                dgvLikedSongs.EnableHeadersVisualStyles = false;

                dgvLikedSongs.ColumnHeadersDefaultCellStyle.BackColor =
                    Color.FromArgb(64, 64, 122);

                dgvLikedSongs.ColumnHeadersDefaultCellStyle.ForeColor =
                    Color.White;

                dgvLikedSongs.ColumnHeadersDefaultCellStyle.Font =
                    new Font("Segoe UI", 10, FontStyle.Bold);

                dgvLikedSongs.ColumnHeadersHeight = 40;

                // Cells
                dgvLikedSongs.DefaultCellStyle.Font =
                    new Font("Segoe UI", 10);

                dgvLikedSongs.DefaultCellStyle.SelectionBackColor =
                    Color.FromArgb(220, 230, 255);

                dgvLikedSongs.DefaultCellStyle.SelectionForeColor =
                    Color.Black;

                dgvLikedSongs.BorderStyle = BorderStyle.None;
                dgvLikedSongs.CellBorderStyle =
                    DataGridViewCellBorderStyle.SingleHorizontal;

                dgvLikedSongs.BackgroundColor = Color.White;

                dgvLikedSongs.AlternatingRowsDefaultCellStyle.BackColor =
                    Color.FromArgb(245, 245, 250);

                dgvLikedSongs.RowTemplate.Height = 35;

                if (dgvLikedSongs.Columns.Contains("SongId"))
                    dgvLikedSongs.Columns["SongId"].Visible = false;

                if (dgvLikedSongs.Columns.Contains("FilePath"))
                    dgvLikedSongs.Columns["FilePath"].Visible = false;

                dgvLikedSongs.Columns["Title"].HeaderText = "Title";
                dgvLikedSongs.Columns["Genre"].HeaderText = "Genre";
                dgvLikedSongs.Columns["Uploader"].HeaderText = "Uploader";

                dgvLikedSongs.Columns["Title"].DisplayIndex = 0;
                dgvLikedSongs.Columns["Genre"].DisplayIndex = 1;
                dgvLikedSongs.Columns["Uploader"].DisplayIndex = 2;


            }
        }
        private void LoadStats()
        {
            if (dgvLikedSongs.DataSource == null) return;

            DataTable dt = dgvLikedSongs.DataSource as DataTable;

            lblTotalSongs.Text =
                "🎵 Songs: " + dt.Rows.Count;

            lblTotalLikes.Text =
                "❤ Likes: " + dt.Rows.Count;
        }

        private void LikedSongsForm_Load(object sender, EventArgs e)
        {
            LoadLikedSongs();
            LoadStats();

            btnPlay.Enabled = false;
            btnRemoveLike.Enabled = false;
        }

        private void dgvLikedSongs_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            selectedSongId =
                Convert.ToInt32(
                dgvLikedSongs.Rows[e.RowIndex]
                .Cells["SongId"].Value);

            selectedFilePath =
                dgvLikedSongs.Rows[e.RowIndex]
                .Cells["FilePath"].Value.ToString();

            btnPlay.Enabled = true;
            btnRemoveLike.Enabled = true;
            HighlightSelectedRow(e.RowIndex);

        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            if (selectedSongId == 0) return;

            if (DashboardForm.Instance == null ||
                DashboardForm.Instance.IsDisposed)
            {
                DashboardForm dash = new DashboardForm();
                dash.Show();
            }

            DashboardForm.Instance.Show();
            DashboardForm.Instance.BringToFront();

            DashboardForm.Instance.PlaySongFromOutside(
                selectedSongId,
                selectedFilePath);

            this.Hide();
        }

        private void btnRemoveLike_Click(object sender, EventArgs e)
        {
            if (selectedSongId == 0) return;

            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();

                string query =
                    "DELETE FROM Likes WHERE UserId=@u AND SongId=@s";

                var cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@u", Session.LoggedInUserId);
                cmd.Parameters.AddWithValue("@s", selectedSongId);

                cmd.ExecuteNonQuery();
            }

            selectedSongId = 0;

            LoadLikedSongs();
            LoadStats();

            btnPlay.Enabled = false;
            btnRemoveLike.Enabled = false;
        }
        private void HighlightSelectedRow(int newIndex)
        {
            // remove old highlight
            if (selectedRowIndex >= 0 &&
                selectedRowIndex < dgvLikedSongs.Rows.Count)
            {
                dgvLikedSongs.Rows[selectedRowIndex]
                    .DefaultCellStyle.BackColor =
                    Color.White;
            }

            // apply new highlight
            if (newIndex >= 0 &&
                newIndex < dgvLikedSongs.Rows.Count)
            {
                dgvLikedSongs.Rows[newIndex]
                    .DefaultCellStyle.BackColor =
                    Color.FromArgb(220, 230, 255);
            }

            selectedRowIndex = newIndex;
        }
    }
}
