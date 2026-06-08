namespace MiniSpotify
{
    partial class MyPlaylistForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.sidebarControl1 = new MiniSpotify.SidebarControl();
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelActions = new System.Windows.Forms.Panel();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnPlay = new System.Windows.Forms.Button();
            this.dgvMySongs = new System.Windows.Forms.DataGridView();
            this.panelStats = new System.Windows.Forms.Panel();
            this.lblTotalLikes = new System.Windows.Forms.Label();
            this.lblTotalPlays = new System.Windows.Forms.Label();
            this.lblTotalSongs = new System.Windows.Forms.Label();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelMain.SuspendLayout();
            this.panelActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMySongs)).BeginInit();
            this.panelStats.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // sidebarControl1
            // 
            this.sidebarControl1.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidebarControl1.Location = new System.Drawing.Point(0, 0);
            this.sidebarControl1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.sidebarControl1.Name = "sidebarControl1";
            this.sidebarControl1.Size = new System.Drawing.Size(165, 531);
            this.sidebarControl1.TabIndex = 0;
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(250)))));
            this.panelMain.Controls.Add(this.panelActions);
            this.panelMain.Controls.Add(this.dgvMySongs);
            this.panelMain.Controls.Add(this.panelStats);
            this.panelMain.Controls.Add(this.panelHeader);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(165, 0);
            this.panelMain.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(721, 531);
            this.panelMain.TabIndex = 1;
            // 
            // panelActions
            // 
            this.panelActions.BackColor = System.Drawing.Color.White;
            this.panelActions.Controls.Add(this.btnDelete);
            this.panelActions.Controls.Add(this.btnPlay);
            this.panelActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelActions.Location = new System.Drawing.Point(0, 482);
            this.panelActions.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelActions.MaximumSize = new System.Drawing.Size(0, 49);
            this.panelActions.MinimumSize = new System.Drawing.Size(0, 49);
            this.panelActions.Name = "panelActions";
            this.panelActions.Size = new System.Drawing.Size(721, 49);
            this.panelActions.TabIndex = 3;
            this.panelActions.Paint += new System.Windows.Forms.PaintEventHandler(this.panelActions_Paint);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(122)))));
            this.btnDelete.Enabled = false;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(340, 8);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(101, 32);
            this.btnDelete.TabIndex = 2;
            this.btnDelete.Text = "🗑 Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnPlay
            // 
            this.btnPlay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(122)))));
            this.btnPlay.Enabled = false;
            this.btnPlay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPlay.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPlay.ForeColor = System.Drawing.Color.White;
            this.btnPlay.Location = new System.Drawing.Point(213, 8);
            this.btnPlay.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnPlay.Name = "btnPlay";
            this.btnPlay.Size = new System.Drawing.Size(82, 31);
            this.btnPlay.TabIndex = 0;
            this.btnPlay.Text = "▶ Play";
            this.btnPlay.UseVisualStyleBackColor = false;
            this.btnPlay.Click += new System.EventHandler(this.btnPlay_Click);
            // 
            // dgvMySongs
            // 
            this.dgvMySongs.AllowUserToAddRows = false;
            this.dgvMySongs.BackgroundColor = System.Drawing.Color.White;
            this.dgvMySongs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMySongs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMySongs.Location = new System.Drawing.Point(0, 114);
            this.dgvMySongs.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvMySongs.Name = "dgvMySongs";
            this.dgvMySongs.ReadOnly = true;
            this.dgvMySongs.RowHeadersWidth = 51;
            this.dgvMySongs.RowTemplate.Height = 24;
            this.dgvMySongs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMySongs.Size = new System.Drawing.Size(721, 417);
            this.dgvMySongs.TabIndex = 2;
            this.dgvMySongs.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMySongs_CellClick);
            // 
            // panelStats
            // 
            this.panelStats.Controls.Add(this.lblTotalLikes);
            this.panelStats.Controls.Add(this.lblTotalPlays);
            this.panelStats.Controls.Add(this.lblTotalSongs);
            this.panelStats.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelStats.Location = new System.Drawing.Point(0, 57);
            this.panelStats.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelStats.MaximumSize = new System.Drawing.Size(0, 57);
            this.panelStats.MinimumSize = new System.Drawing.Size(0, 57);
            this.panelStats.Name = "panelStats";
            this.panelStats.Size = new System.Drawing.Size(721, 57);
            this.panelStats.TabIndex = 1;
            // 
            // lblTotalLikes
            // 
            this.lblTotalLikes.AutoSize = true;
            this.lblTotalLikes.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalLikes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(122)))));
            this.lblTotalLikes.Location = new System.Drawing.Point(532, 15);
            this.lblTotalLikes.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTotalLikes.Name = "lblTotalLikes";
            this.lblTotalLikes.Size = new System.Drawing.Size(87, 20);
            this.lblTotalLikes.TabIndex = 2;
            this.lblTotalLikes.Text = "❤ Likes: 0";
            // 
            // lblTotalPlays
            // 
            this.lblTotalPlays.AutoSize = true;
            this.lblTotalPlays.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalPlays.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(122)))));
            this.lblTotalPlays.Location = new System.Drawing.Point(304, 15);
            this.lblTotalPlays.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTotalPlays.Name = "lblTotalPlays";
            this.lblTotalPlays.Size = new System.Drawing.Size(80, 20);
            this.lblTotalPlays.TabIndex = 1;
            this.lblTotalPlays.Text = "▶ Plays: 0";
            // 
            // lblTotalSongs
            // 
            this.lblTotalSongs.AutoSize = true;
            this.lblTotalSongs.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalSongs.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(122)))));
            this.lblTotalSongs.Location = new System.Drawing.Point(39, 15);
            this.lblTotalSongs.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTotalSongs.Name = "lblTotalSongs";
            this.lblTotalSongs.Size = new System.Drawing.Size(94, 20);
            this.lblTotalSongs.TabIndex = 0;
            this.lblTotalSongs.Text = "🎵 Songs: 0";
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(122)))));
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelHeader.MaximumSize = new System.Drawing.Size(0, 57);
            this.panelHeader.MinimumSize = new System.Drawing.Size(0, 57);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(721, 57);
            this.panelHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(258, 7);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(164, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "🎵 My Playlist";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // MyPlaylistForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(205)))), ((int)(((byte)(230)))));
            this.ClientSize = new System.Drawing.Size(886, 531);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.sidebarControl1);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "MyPlaylistForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "My Playlist";
            this.Load += new System.EventHandler(this.MyPlaylistForm_Load);
            this.panelMain.ResumeLayout(false);
            this.panelActions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMySongs)).EndInit();
            this.panelStats.ResumeLayout(false);
            this.panelStats.PerformLayout();
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private SidebarControl sidebarControl1;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelStats;
        private System.Windows.Forms.Label lblTotalSongs;
        private System.Windows.Forms.Label lblTotalLikes;
        private System.Windows.Forms.Label lblTotalPlays;
        private System.Windows.Forms.Panel panelActions;
        private System.Windows.Forms.DataGridView dgvMySongs;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnPlay;
    }
}