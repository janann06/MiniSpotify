using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace MiniSpotify
{
    public partial class CreatorCommentsForm : Form
    {
        private int selectedSongId = 0;

        public CreatorCommentsForm()
        {
            InitializeComponent();
        }

        private void CreatorCommentsForm_Load(object sender, EventArgs e)
        {

            LoadMySongs();
            UpdateStats();
        }

        // ===========================
        // LOAD CREATOR SONGS
        // ===========================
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
            }

            if (dgvMySongs.Columns.Count == 0)
                return;

            // Hide ID
            if (dgvMySongs.Columns.Contains("SongId"))
                dgvMySongs.Columns["SongId"].Visible = false;

            // Rename headers
            dgvMySongs.Columns["Title"].HeaderText = "Title";
            dgvMySongs.Columns["Genre"].HeaderText = "Genre";
            dgvMySongs.Columns["PlayCount"].HeaderText = "Plays";
            dgvMySongs.Columns["LikeCount"].HeaderText = "Likes";

            StyleGrid();

            // 🔥 Auto select first song if exists
            if (dgvMySongs.Rows.Count > 0)
            {
                dgvMySongs.Rows[0].Selected = true;
                selectedSongId = Convert.ToInt32(
                    dgvMySongs.Rows[0].Cells["SongId"].Value);

                LoadComments(selectedSongId);
            }
            else
            {
                panelCommentsList.Controls.Clear();
                ShowNoSongsMessage();
            }
        }

        // ===========================
        // GRID STYLE
        // ===========================
        private void StyleGrid()
        {
            dgvMySongs.ReadOnly = true;
            dgvMySongs.AllowUserToAddRows = false;
            dgvMySongs.RowHeadersVisible = false;
            dgvMySongs.MultiSelect = false;
            dgvMySongs.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvMySongs.EnableHeadersVisualStyles = false;
            dgvMySongs.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(64, 64, 122);
            dgvMySongs.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;
            dgvMySongs.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dgvMySongs.DefaultCellStyle.Font =
                new Font("Segoe UI", 10);

            dgvMySongs.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(220, 230, 255);
            // NORMAL TEXT COLOR
            dgvMySongs.DefaultCellStyle.ForeColor = Color.Black;

            // SELECTED ROW TEXT COLOR
            dgvMySongs.DefaultCellStyle.SelectionForeColor = Color.Black;


            dgvMySongs.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(245, 245, 250);

            dgvMySongs.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvMySongs.RowTemplate.Height = 35;
        }

 

        // ===========================
        // LOAD COMMENTS
        // ===========================
        private void LoadComments(int songId)
        {
            panelCommentsList.Controls.Clear();

            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();

                string query = @"
SELECT Users.Username, Comments.CommentText
FROM Comments
JOIN Users ON Comments.UserId = Users.UserId
WHERE Comments.SongId = @id
ORDER BY Comments.CommentId DESC";

                var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", songId);

                using (var reader = cmd.ExecuteReader())
                {
                    int y = 10;

                    while (reader.Read())
                    {
                        Panel card = new Panel();
                        card.Size = new Size(
                            panelCommentsList.Width - 25, 75);
                        card.Location = new Point(5, y);
                        card.BackColor =
                            Color.FromArgb(240, 240, 250);
                        card.BorderStyle =
                            BorderStyle.FixedSingle;

                        Label lblUser = new Label();
                        lblUser.Text =
                            reader["Username"].ToString();
                        lblUser.Font =
                            new Font("Segoe UI", 9,
                                FontStyle.Bold);
                        lblUser.Location =
                            new Point(10, 8);
                        lblUser.AutoSize = true;

                        Label lblText = new Label();
                        lblText.Text =
                            reader["CommentText"].ToString();
                        lblText.Font =
                            new Font("Segoe UI", 9);
                        lblText.Location =
                            new Point(10, 35);
                        lblText.MaximumSize =
                            new Size(card.Width - 20, 0);
                        lblText.AutoSize = true;

                        card.Controls.Add(lblUser);
                        card.Controls.Add(lblText);

                        panelCommentsList.Controls.Add(card);

                        y += 85;
                    }
                }
            }

            if (panelCommentsList.Controls.Count == 0)
            {
                ShowNoCommentsMessage();
            }
        }

        // ===========================
        // STATS
        // ===========================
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
                cmd.Parameters.AddWithValue("@id",
                    Session.LoggedInUserId);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        lblTotalSongs.Text =
                            "🎵 Songs: " +
                            reader["TotalSongs"].ToString();

                        lblTotalPlays.Text =
                            "▶ Plays: " +
                            reader["TotalPlays"].ToString();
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
                cmd.Parameters.AddWithValue("@id",
                    Session.LoggedInUserId);

                lblTotalLikes.Text =
                    "❤ Likes: " +
                    cmd.ExecuteScalar().ToString();
            }
        }

        // ===========================
        // HELPERS
        // ===========================
        private void ShowNoCommentsMessage()
        {
            Label lbl = new Label();
            lbl.Text = "No comments yet for this song.";
            lbl.ForeColor = Color.Gray;
            lbl.Font =
                new Font("Segoe UI", 10, FontStyle.Italic);
            lbl.Location = new Point(10, 20);
            lbl.AutoSize = true;

            panelCommentsList.Controls.Add(lbl);
        }

        private void ShowNoSongsMessage()
        {
            Label lbl = new Label();
            lbl.Text = "You haven't uploaded any songs yet.";
            lbl.ForeColor = Color.Gray;
            lbl.Font =
                new Font("Segoe UI", 11, FontStyle.Italic);
            lbl.Location = new Point(10, 20);
            lbl.AutoSize = true;

            panelCommentsList.Controls.Add(lbl);
        }

        private void dgvMySongs_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            selectedSongId = Convert.ToInt32(
                dgvMySongs.Rows[e.RowIndex]
                .Cells["SongId"].Value);

            LoadComments(selectedSongId);
        }
    }
}
