using AxWMPLib;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Management.Instrumentation;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace MiniSpotify
{

    public partial class DashboardForm : Form
    {
        public static DashboardForm Instance;

        // ===== Song State Variables =====
        private bool isPlaying = false;
        private int currentSongId = 0;
        private string currentFilePath = "";
        private string currentSongTitle = "";
        private string currentUploader = "";
        private bool isLiked = false;
        private int playingRowIndex = -1;
        private int autoPlaySongId = 0;
        private string autoPlayFilePath = "";

        public DashboardForm()
        {
            InitializeComponent();
            Instance = this;

            mediaPlayer.uiMode = "none";
            mediaPlayer.settings.autoStart = false;
        }


        public DashboardForm(int songId, string filePath) : this()
        {
            autoPlaySongId = songId;
            autoPlayFilePath = filePath;

            PlaySongFromOutside(songId, filePath);

        }
        private void OpenForm(Form formToOpen)
        {
            Form currentForm = this.ParentForm;

            formToOpen.StartPosition = FormStartPosition.CenterScreen;
            formToOpen.Show();

            if (currentForm != null)
                currentForm.Hide();   // ← use Hide instead of Close
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            // =============================
            // 1️⃣ LOAD SONGS
            // =============================
            LoadSongs();

            // =============================
            // 2️⃣ TIMER FOR PLAYER
            // =============================
            timerPlayer.Interval = 1000;
            timerPlayer.Start();

            // =============================
            // 3️⃣ USERNAME DISPLAY
            // =============================
            lblUsername.Text = "Hi, " + Session.Username;
            lblUsername.ForeColor = Color.White;
            lblUsername.Font = new Font("Segoe UI", 11, FontStyle.Bold);

            // =============================
            // 4️⃣ LOAD PROFILE IMAGE
            // =============================
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();

                string query = "SELECT ProfileImagePath FROM Users WHERE UserId=@id";
                var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", Session.LoggedInUserId);

                object result = cmd.ExecuteScalar();

                string imagePath = result?.ToString();

                string defaultPath = Path.Combine(
    Application.StartupPath,
    "Assets",
    "default_user.png"
);


                if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
                {
                    picUser.Image = Image.FromFile(imagePath);
                }
                else if (File.Exists(defaultPath))
                {
                    picUser.Image = Image.FromFile(defaultPath);
                }
                else
                {
                    picUser.Image = null; // safety fallback
                }

            }

            // =============================
            // 5️⃣ SORT COMBOBOX
            // =============================
            cmbSort.Items.Clear();
            cmbSort.Items.AddRange(new string[]
            {
        "Latest",
        "Oldest",
        "Genre (A-Z)",
        "Genre (Z-A)",
        "Most Liked"
            });

            cmbSort.SelectedIndex = 0;
            cmbSort.BackColor = Color.White;
            cmbSort.ForeColor = Color.Black;
            cmbSort.FlatStyle = FlatStyle.Flat;

            // =============================
            // 6️⃣ MEDIA PLAYER SETTINGS
            // =============================
            mediaPlayer.uiMode = "none";
            mediaPlayer.settings.autoStart = false;

            trackVolume.Minimum = 0;
            trackVolume.Maximum = 100;
            trackVolume.Value = 50;

            mediaPlayer.settings.volume = trackVolume.Value;

            // =============================
            // 7️⃣ PLAY BUTTON STYLE
            // =============================
            btnPlayPause.FlatStyle = FlatStyle.Flat;
            btnPlayPause.FlatAppearance.BorderSize = 0;
            btnPlayPause.BackColor = Color.White;
            btnPlayPause.ForeColor = Color.FromArgb(64, 64, 122);
            btnPlayPause.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            btnPlayPause.Text = "▶";
            btnPlayPause.Size = new Size(30, 30);
            btnPlayPause.Parent = panelMusic;
            btnPlayPause.BringToFront();
            btnPlayPause.Visible = true;
            btnPlayPause.FlatAppearance.MouseOverBackColor = Color.FromArgb(200, 200, 240);

            // =============================
            // 8️⃣ LIKE BUTTON
            // =============================
            btnLike.Parent = panelMusic;
            btnLike.BringToFront();
            btnLike.Visible = false;  // hide until song selected

            // =============================
            // 9️⃣ MUSIC LABELS INITIAL STATE
            // =============================
            lblSongTitle.Text = "No song playing";
            lblUploader.Text = "";
            lblCurrentTime.Text = "00:00";
            lblTotalTime.Text = "00:00";
            trackProgress.Value = 0;

            // =============================
            // 🔟 COMMENTS DISABLED INITIALLY
            // =============================
            txtComment.Enabled = false;
            btnPostComment.Enabled = false;

            // ===== AUTO PLAY FROM MY PLAYLIST =====
            if (autoPlaySongId != 0)
            {
                foreach (DataGridViewRow row in dgvSongs.Rows)
                {
                    if (Convert.ToInt32(row.Cells["SongId"].Value)
                        == autoPlaySongId)
                    {
                        dgvSongs.ClearSelection();
                        row.Selected = true;

                        currentSongId = autoPlaySongId;
                        currentFilePath = autoPlayFilePath;

                        currentSongTitle =
                            row.Cells["Title"].Value.ToString();

                        currentUploader =
                            row.Cells["Uploader"].Value.ToString();

                        lblSongTitle.Text = currentSongTitle;
                        lblUploader.Text = currentUploader;

                        mediaPlayer.URL = currentFilePath;
                        mediaPlayer.Ctlcontrols.play();

                        btnPlayPause.Text = "⏸";
                        isPlaying = true;

                        HighlightPlayingRow(row.Index);

                        break;
                    }
                }
            }

        }


        private void btnPlayPause_Click(object sender, EventArgs e)
        {
            if (currentSongId == 0) return;

            if (currentSongId == 0) return;

            // REAL STATE from media player
            bool reallyPlaying =
                mediaPlayer.playState ==
                WMPLib.WMPPlayState.wmppsPlaying;

            if (!reallyPlaying)
            {
                mediaPlayer.Ctlcontrols.play();
                btnPlayPause.Text = "⏸";
                isPlaying = true;
            }
            else
            {
                mediaPlayer.Ctlcontrols.pause();
                btnPlayPause.Text = "▶";
                isPlaying = false;
            }
        }



        private void trackVolume_Scroll(object sender, EventArgs e)
        {
            mediaPlayer.settings.volume = trackVolume.Value;

        }
        private void mediaPlayer_PlayStateChange(
        object sender,
        AxWMPLib._WMPOCXEvents_PlayStateChangeEvent e)
        {
            if (e.newState == (int)WMPLib.WMPPlayState.wmppsMediaEnded)
            {
                btnPlayPause.Text = "▶";
                isPlaying = false;
            }

            if (e.newState == (int)WMPLib.WMPPlayState.wmppsMediaEnded)
            {
                if (dgvSongs.SelectedRows.Count == 0) return;

                int currentIndex = dgvSongs.SelectedRows[0].Index;

                // play next automatically
                PlaySongAtIndex(currentIndex + 1);
            }



            if (e.newState == (int)WMPLib.WMPPlayState.wmppsReady)
            {
                Console.WriteLine("Media Ready");
            }

            if (e.newState == (int)WMPLib.WMPPlayState.wmppsUndefined)
            {
                MessageBox.Show("Media error or unsupported format.");
            }
        }


        private void SidebarHover(object sender, EventArgs e)
        {
            ((Button)sender).BackColor = Color.FromArgb(230, 230, 250);
        }

        private void SidebarLeave(object sender, EventArgs e)
        {
            ((Button)sender).BackColor = Color.White;
        }




        private void SidebarButton_MouseEnter(object sender, EventArgs e)
        {
            ((Button)sender).BackColor = Color.FromArgb(230, 230, 250);
        }

        private void SidebarButton_MouseLeave(object sender, EventArgs e)
        {
            ((Button)sender).BackColor = Color.Transparent;
        }




        private void LoadComments(int songId)
        {

            panelCommentsList.Controls.Clear();

            if (songId == 0)
                return;

            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();

                string query = @"
        SELECT Users.Username, Comments.CommentText
        FROM Comments
        JOIN Users ON Comments.UserId = Users.UserId
        WHERE Comments.SongId = @s
        ORDER BY Comments.CommentId DESC";

                var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@s", songId);

                using (var reader = cmd.ExecuteReader())
                {
                    int y = 10;

                    while (reader.Read())
                    {
                        Panel card = new Panel();
                        card.Size = new Size(panelCommentsList.Width - 25, 60);
                        card.Location = new Point(5, y);
                        card.BackColor = Color.FromArgb(240, 240, 250);
                        card.BorderStyle = BorderStyle.FixedSingle;

                        Label lblUser = new Label();
                        lblUser.Text = reader["Username"].ToString();
                        lblUser.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                        lblUser.Location = new Point(10, 5);
                        lblUser.AutoSize = true;

                        Label lblText = new Label();
                        lblText.Text = reader["CommentText"].ToString();
                        lblText.Font = new Font("Segoe UI", 9);
                        lblText.Location = new Point(10, 25);
                        lblText.AutoSize = true;

                        card.Controls.Add(lblUser);
                        card.Controls.Add(lblText);

                        panelCommentsList.Controls.Add(card);

                        y += 70;
                    }
                }
            }

        }


        private void LoadSongs()
        {
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();

                // 🔹 Sorting logic
                string orderBy = "Songs.SongId DESC"; // Default = Latest

                if (cmbSort != null && !string.IsNullOrEmpty(cmbSort.Text))
                {
                    if (cmbSort.Text == "Oldest")
                        orderBy = "Songs.SongId ASC";
                    else if (cmbSort.Text == "Genre (A-Z)")
                        orderBy = "Songs.Genre ASC";
                    else if (cmbSort.Text == "Genre (Z-A)")
                        orderBy = "Songs.Genre DESC";
                    else if (cmbSort.Text == "Most Liked")
                        orderBy = "LikeCount DESC";
                }

                string query = $@"
SELECT 
    Songs.SongId,
    Songs.Title,
    Songs.Genre,
    Songs.FilePath,
    Songs.CoverImage,
    Users.Username AS Uploader,
    (SELECT COUNT(*) FROM Likes WHERE Likes.SongId = Songs.SongId) AS LikeCount
FROM Songs
JOIN Users ON Songs.UploadedBy = Users.UserId
ORDER BY {orderBy}";

                if (dgvSongs.Columns.Contains("CoverImage"))
                    dgvSongs.Columns["CoverImage"].Visible = false;

                var adapter = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dgvSongs.DataSource = dt;
                // Disable editing


                // 🔹 Make DataGridView Read-Only
                dgvSongs.ReadOnly = true;
                dgvSongs.AllowUserToDeleteRows = false;
                dgvSongs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvSongs.EditMode = DataGridViewEditMode.EditProgrammatically;



                // 🔹 Hide unwanted columns safely
                if (dgvSongs.Columns.Contains("SongId"))
                    dgvSongs.Columns["SongId"].Visible = false;

                if (dgvSongs.Columns.Contains("FilePath"))
                    dgvSongs.Columns["FilePath"].Visible = false;

                // 🔹 Header Styling
                dgvSongs.EnableHeadersVisualStyles = false;
                dgvSongs.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(64, 64, 122);
                dgvSongs.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgvSongs.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                dgvSongs.ColumnHeadersHeight = 40;

                // 🔹 Cell Styling
                dgvSongs.DefaultCellStyle.Font = new Font("Segoe UI", 10);
                dgvSongs.DefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 230, 250);
                dgvSongs.DefaultCellStyle.SelectionForeColor = Color.Black;

                dgvSongs.BorderStyle = BorderStyle.None;
                dgvSongs.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                dgvSongs.BackgroundColor = Color.White;
                dgvSongs.RowHeadersVisible = false;
                dgvSongs.AllowUserToAddRows = false;
                dgvSongs.AllowUserToResizeRows = false;
                dgvSongs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvSongs.MultiSelect = false;
                dgvSongs.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 250);
                dgvSongs.RowTemplate.Height = 35;

                // 🔹 Safe header renaming
                if (dgvSongs.Columns.Contains("Title"))
                    dgvSongs.Columns["Title"].HeaderText = "Title";

                if (dgvSongs.Columns.Contains("Genre"))
                    dgvSongs.Columns["Genre"].HeaderText = "Genre";

                if (dgvSongs.Columns.Contains("Uploader"))
                    dgvSongs.Columns["Uploader"].HeaderText = "Uploader";

                if (dgvSongs.Columns.Contains("LikeCount"))
                {
                    dgvSongs.Columns["LikeCount"].HeaderText = "Likes";
                    dgvSongs.Columns["LikeCount"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }

                foreach (DataGridViewColumn col in dgvSongs.Columns)
                {
                    col.ReadOnly = true;
                }

                currentSongId = 0;
                txtComment.Clear();
                txtComment.Enabled = false;
                btnPostComment.Enabled = false;


            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {

        }

        private void btnPostComment_Click(object sender, EventArgs e)
        {
            if (dgvSongs.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a song first.");
                MessageBox.Show("Current Song ID: " + currentSongId);

                return;
            }

            if (txtComment.Text.Trim() == "")
            {
                MessageBox.Show("Comment cannot be empty.");
                return;
            }

            int songId = Convert.ToInt32(dgvSongs.SelectedRows[0].Cells["SongId"].Value);

            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();

                string query = "INSERT INTO Comments (UserId, SongId, CommentText) VALUES (@u,@s,@c)";
                var cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@u", Session.LoggedInUserId);
                cmd.Parameters.AddWithValue("@s", songId);
                cmd.Parameters.AddWithValue("@c", txtComment.Text);

                cmd.ExecuteNonQuery();
            }

            txtComment.Clear();
            LoadComments(currentSongId);

        }

        private void dgvSongs_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex < 0) return;

            currentSongId = Convert.ToInt32(dgvSongs.Rows[e.RowIndex].Cells["SongId"].Value);
            currentFilePath = dgvSongs.Rows[e.RowIndex].Cells["FilePath"].Value.ToString();
            currentSongTitle = dgvSongs.Rows[e.RowIndex].Cells["Title"].Value.ToString();
            currentUploader = dgvSongs.Rows[e.RowIndex].Cells["Uploader"].Value.ToString();

            // Show in music panel
            lblSongTitle.Text = currentSongTitle;
            lblUploader.Text = currentUploader;

            

            // Load comments
            LoadComments(currentSongId);
            txtComment.Enabled = true;
            btnPostComment.Enabled = true;


            trackProgress.Value = 0;
            lblCurrentTime.Text = "00:00";
            lblTotalTime.Text = "00:00";
            CheckIfLiked(currentSongId);
            btnLike.Visible = true;
            btnLike.BringToFront();

            string coverPath = dgvSongs.Rows[e.RowIndex]
    .Cells["CoverImage"].Value?.ToString();

            if (!string.IsNullOrEmpty(coverPath) && File.Exists(coverPath))
            {
                picCover.Image = Image.FromFile(coverPath);
            }
            else
            {
                picCover.Image = Properties.Resources.default_cover;

            }
            HighlightPlayingRow(e.RowIndex);
            mediaPlayer.URL = currentFilePath;



        }

        private void lstComments_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            Session.LoggedInUserId = 0;

            LoginForm login = new LoginForm();
            login.Show();

            this.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            SettingsForm settings = new SettingsForm();
            settings.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            MyCommentsForm my = new MyCommentsForm();
            my.ShowDialog();
        }


        private void cmbSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSongs();
            if (dgvSongs.DataSource == null) return;

            DataTable dt = dgvSongs.DataSource as DataTable;
            if (dt == null) return;

            switch (cmbSort.SelectedItem.ToString())
            {
                case "Latest":
                    dt.DefaultView.Sort = "SongId DESC";
                    break;

                case "Oldest":
                    dt.DefaultView.Sort = "SongId ASC";
                    break;

                case "Genre (A-Z)":
                    dt.DefaultView.Sort = "Genre ASC";
                    break;

                case "Genre (Z-A)":
                    dt.DefaultView.Sort = "Genre DESC";
                    break;

                case "Most Liked":
                    dt.DefaultView.Sort = "LikeCount DESC";
                    break;
            }
        }


        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (dgvSongs.DataSource == null) return;

            DataTable dt = dgvSongs.DataSource as DataTable;
            if (dt == null) return;

            string keyword = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(keyword))
            {
                dt.DefaultView.RowFilter = "";
            }
            else
            {
                dt.DefaultView.RowFilter =
                    $"Title LIKE '%{keyword}%' OR Genre LIKE '%{keyword}%' OR Uploader LIKE '%{keyword}%'";
            }
        }

        private void btnSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSearch.PerformClick();
            }
        }

        private void mediaPlayer_Enter(object sender, EventArgs e)
        {

        }

        private void timerPlayer_Tick(object sender, EventArgs e)
        {
            if (mediaPlayer.currentMedia == null) return;

            if (mediaPlayer.playState == WMPLib.WMPPlayState.wmppsPlaying)
            {
                int totalSeconds = (int)mediaPlayer.currentMedia.duration;
                int currentSeconds = (int)mediaPlayer.Ctlcontrols.currentPosition;

                // Set progress bar range
                trackProgress.Maximum = totalSeconds;

                if (currentSeconds <= totalSeconds)
                    trackProgress.Value = currentSeconds;

                // Show time
                lblCurrentTime.Text = TimeSpan.FromSeconds(currentSeconds).ToString(@"mm\:ss");
                lblTotalTime.Text = TimeSpan.FromSeconds(totalSeconds).ToString(@"mm\:ss");
            }
        }

        private void trackProgress_MouseUp(object sender, MouseEventArgs e)
        {
            mediaPlayer.Ctlcontrols.currentPosition = trackProgress.Value;
        }

        private void trackProgress_Scroll(object sender, EventArgs e)
        {
            mediaPlayer.Ctlcontrols.currentPosition = trackProgress.Value;
        }
        private void IncreasePlayCount(int songId)
        {
            if (songId == 0) return;

            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();

                string query = "UPDATE Songs SET PlayCount = PlayCount + 1 WHERE SongId=@id";
                var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", songId);

                cmd.ExecuteNonQuery();
            }
        }
        private void PlaySongAtIndex(int index)
        {
            if (index < 0 || index >= dgvSongs.Rows.Count) return;

            dgvSongs.ClearSelection();
            dgvSongs.Rows[index].Selected = true;
            HighlightPlayingRow(index);

            currentSongId = Convert.ToInt32(
                dgvSongs.Rows[index].Cells["SongId"].Value);

            currentFilePath = dgvSongs.Rows[index]
                .Cells["FilePath"].Value.ToString();

            currentSongTitle = dgvSongs.Rows[index]
                .Cells["Title"].Value.ToString();

            currentUploader = dgvSongs.Rows[index]
                .Cells["Uploader"].Value.ToString();

            lblSongTitle.Text = currentSongTitle;
            lblUploader.Text = currentUploader;

            mediaPlayer.URL = currentFilePath;
            mediaPlayer.Ctlcontrols.play();

            btnPlayPause.Text = "⏸";
            isPlaying = true;
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (dgvSongs.SelectedRows.Count == 0) return;

            int currentIndex = dgvSongs.SelectedRows[0].Index;
            PlaySongAtIndex(currentIndex - 1);
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (dgvSongs.SelectedRows.Count == 0) return;

            int currentIndex = dgvSongs.SelectedRows[0].Index;
            PlaySongAtIndex(currentIndex + 1);
        }

        private void panelMusic_Resize(object sender, EventArgs e)
        {
            int centerY = panelMusic.Height / 3;
            // Cover Image
            picCover.Location = new Point(15, 17);

            // Song title
            lblSongTitle.Location = new Point(113, 17);

            // Artist
            lblUploader.Location = new Point(114, 51);

            // ❤️ Like Button
            btnLike.Location = new Point(
    lblSongTitle.Right + 15,
    lblSongTitle.Top - 5
);

            btnPlayPause.Location = new Point(
        panelMusic.Width - 90,
        centerY - btnPlayPause.Height /3
    );


        }

        private void CheckIfLiked(int songId)
        {
            if (songId == 0)
            {
                btnLike.Visible = false;
                return;
            }

            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();

                string query = "SELECT COUNT(*) FROM Likes WHERE UserId=@u AND SongId=@s";
                var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@u", Session.LoggedInUserId);
                cmd.Parameters.AddWithValue("@s", songId);

                int count = Convert.ToInt32(cmd.ExecuteScalar());

                if (count > 0)
                {
                    isLiked = true;
                    btnLike.Text = "❤";
                    btnLike.ForeColor = Color.Red;
                }
                else
                {
                    isLiked = false;
                    btnLike.Text = "♡";
                    btnLike.ForeColor = Color.White;
                }
            }
        }

        private void btnLike_Click(object sender, EventArgs e)
        {
            if (currentSongId == 0) return;

            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();

                if (!isLiked)
                {
                    // ADD LIKE
                    string insert = "INSERT INTO Likes (UserId, SongId) VALUES (@u,@s)";
                    var cmd = new MySqlCommand(insert, conn);
                    cmd.Parameters.AddWithValue("@u", Session.LoggedInUserId);
                    cmd.Parameters.AddWithValue("@s", currentSongId);
                    cmd.ExecuteNonQuery();
                }
                else
                {
                    // REMOVE LIKE
                    string delete = "DELETE FROM Likes WHERE UserId=@u AND SongId=@s";
                    var cmd = new MySqlCommand(delete, conn);
                    cmd.Parameters.AddWithValue("@u", Session.LoggedInUserId);
                    cmd.Parameters.AddWithValue("@s", currentSongId);
                    cmd.ExecuteNonQuery();
                }
            }

            // Refresh UI
            CheckIfLiked(currentSongId);
            LoadSongs(); // refresh likes count in grid
                         // Re-select current song
            foreach (DataGridViewRow row in dgvSongs.Rows)
            {
                if (Convert.ToInt32(row.Cells["SongId"].Value) == currentSongId)
                {
                    row.Selected = true;
                    break;
                }
            }

        }

        private void btnUploadSongs_Click(object sender, EventArgs e)
        {
            UploadSongForm upload = new UploadSongForm();

            // ⭐ pass refresh function
            upload.RefreshDashboard = LoadSongs;

            upload.ShowDialog();

        }

        

        private void buttonSettings(object sender, EventArgs e)
        {
            this.Hide();   // Hide dashboard

            OpenForm(new SettingsForm());  // Refresh songs
        }

        private void HighlightPlayingRow(int newIndex)
        {
            // remove old highlight
            if (playingRowIndex >= 0 &&
                playingRowIndex < dgvSongs.Rows.Count)
            {
                dgvSongs.Rows[playingRowIndex].DefaultCellStyle.BackColor = Color.White;
            }

            // apply new highlight
            if (newIndex >= 0 &&
                newIndex < dgvSongs.Rows.Count)
            {
                dgvSongs.Rows[newIndex].DefaultCellStyle.BackColor =
                    Color.FromArgb(220, 230, 255); // soft Spotify glow
            }

            playingRowIndex = newIndex;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            OpenForm(new MyPlaylistForm());
        }
        public void PlaySongFromOutside(int songId, string filePath)
        {
            autoPlaySongId = songId;
            autoPlayFilePath = filePath;

            LoadSongs();

            foreach (DataGridViewRow row in dgvSongs.Rows)
            {
                if (Convert.ToInt32(row.Cells["SongId"].Value) == songId)
                {
                    dgvSongs.ClearSelection();
                    row.Selected = true;

                    currentSongId = songId;
                    currentFilePath = filePath;

                    lblSongTitle.Text =
                        row.Cells["Title"].Value.ToString();

                    lblUploader.Text =
                        row.Cells["Uploader"].Value.ToString();

                    mediaPlayer.URL = currentFilePath;
                    mediaPlayer.Ctlcontrols.play();

                    btnPlayPause.Text = "⏸";
                    isPlaying = true;

                    HighlightPlayingRow(row.Index);
                    break;
                }
            }
        }
        public void StopIfPlaying(int songId)
        {
            if (currentSongId == songId)
            {
                mediaPlayer.Ctlcontrols.stop();

                isPlaying = false;
                currentSongId = 0;

                btnPlayPause.Text = "▶";
                lblSongTitle.Text = "No song playing";
                lblUploader.Text = "";

                trackProgress.Value = 0;
                lblCurrentTime.Text = "00:00";
                lblTotalTime.Text = "00:00";
            }
        }
        private void DashboardForm_Activated(object sender, EventArgs e)
        {
            if (mediaPlayer.playState ==
                WMPLib.WMPPlayState.wmppsPlaying)
            {
                btnPlayPause.Text = "⏸";
                isPlaying = true;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            OpenForm(new LikedSongsForm());
            this.Hide();
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            OpenForm(new CreatorCommentsForm());
            this.Hide();
        }
    }

}
