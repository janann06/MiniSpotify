namespace MiniSpotify
{
    partial class LikedSongsForm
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
            this.btnRemoveLike = new System.Windows.Forms.Button();
            this.btnPlay = new System.Windows.Forms.Button();
            this.dgvLikedSongs = new System.Windows.Forms.DataGridView();
            this.panelStats = new System.Windows.Forms.Panel();
            this.lblTotalLikes = new System.Windows.Forms.Label();
            this.lblTotalSongs = new System.Windows.Forms.Label();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelMain.SuspendLayout();
            this.panelActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLikedSongs)).BeginInit();
            this.panelStats.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // sidebarControl1
            // 
            this.sidebarControl1.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidebarControl1.Location = new System.Drawing.Point(0, 0);
            this.sidebarControl1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.sidebarControl1.MaximumSize = new System.Drawing.Size(165, 0);
            this.sidebarControl1.MinimumSize = new System.Drawing.Size(165, 0);
            this.sidebarControl1.Name = "sidebarControl1";
            this.sidebarControl1.Size = new System.Drawing.Size(165, 531);
            this.sidebarControl1.TabIndex = 0;
            // 
            // panelMain
            // 
            this.panelMain.Controls.Add(this.panelActions);
            this.panelMain.Controls.Add(this.dgvLikedSongs);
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
            this.panelActions.Controls.Add(this.btnRemoveLike);
            this.panelActions.Controls.Add(this.btnPlay);
            this.panelActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelActions.Location = new System.Drawing.Point(0, 450);
            this.panelActions.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelActions.Name = "panelActions";
            this.panelActions.Size = new System.Drawing.Size(721, 81);
            this.panelActions.TabIndex = 3;
            // 
            // btnRemoveLike
            // 
            this.btnRemoveLike.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(122)))));
            this.btnRemoveLike.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRemoveLike.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveLike.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemoveLike.ForeColor = System.Drawing.Color.White;
            this.btnRemoveLike.Location = new System.Drawing.Point(394, 23);
            this.btnRemoveLike.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnRemoveLike.Name = "btnRemoveLike";
            this.btnRemoveLike.Size = new System.Drawing.Size(82, 31);
            this.btnRemoveLike.TabIndex = 1;
            this.btnRemoveLike.Text = "💔 Remove Like";
            this.btnRemoveLike.UseVisualStyleBackColor = false;
            this.btnRemoveLike.Click += new System.EventHandler(this.btnRemoveLike_Click);
            // 
            // btnPlay
            // 
            this.btnPlay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(122)))));
            this.btnPlay.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPlay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPlay.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPlay.ForeColor = System.Drawing.Color.White;
            this.btnPlay.Location = new System.Drawing.Point(250, 23);
            this.btnPlay.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnPlay.Name = "btnPlay";
            this.btnPlay.Size = new System.Drawing.Size(82, 31);
            this.btnPlay.TabIndex = 0;
            this.btnPlay.Text = "▶ Play";
            this.btnPlay.UseVisualStyleBackColor = false;
            this.btnPlay.Click += new System.EventHandler(this.btnPlay_Click);
            // 
            // dgvLikedSongs
            // 
            this.dgvLikedSongs.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvLikedSongs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLikedSongs.Location = new System.Drawing.Point(15, 114);
            this.dgvLikedSongs.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvLikedSongs.Name = "dgvLikedSongs";
            this.dgvLikedSongs.RowHeadersWidth = 51;
            this.dgvLikedSongs.RowTemplate.Height = 24;
            this.dgvLikedSongs.Size = new System.Drawing.Size(690, 331);
            this.dgvLikedSongs.TabIndex = 2;
            this.dgvLikedSongs.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLikedSongs_CellClick);
            // 
            // panelStats
            // 
            this.panelStats.Controls.Add(this.lblTotalLikes);
            this.panelStats.Controls.Add(this.lblTotalSongs);
            this.panelStats.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelStats.Location = new System.Drawing.Point(0, 57);
            this.panelStats.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelStats.Name = "panelStats";
            this.panelStats.Size = new System.Drawing.Size(721, 57);
            this.panelStats.TabIndex = 1;
            // 
            // lblTotalLikes
            // 
            this.lblTotalLikes.AutoSize = true;
            this.lblTotalLikes.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold);
            this.lblTotalLikes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(122)))));
            this.lblTotalLikes.Location = new System.Drawing.Point(555, 17);
            this.lblTotalLikes.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTotalLikes.Name = "lblTotalLikes";
            this.lblTotalLikes.Size = new System.Drawing.Size(87, 20);
            this.lblTotalLikes.TabIndex = 1;
            this.lblTotalLikes.Text = "❤ Likes: 0";
            // 
            // lblTotalSongs
            // 
            this.lblTotalSongs.AutoSize = true;
            this.lblTotalSongs.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold);
            this.lblTotalSongs.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(122)))));
            this.lblTotalSongs.Location = new System.Drawing.Point(64, 17);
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
            this.lblTitle.Location = new System.Drawing.Point(260, 15);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(173, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "❤️ Liked Songs";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // LikedSongsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(886, 531);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.sidebarControl1);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "LikedSongsForm";
            this.Text = "LikedSongsForm";
            this.Load += new System.EventHandler(this.LikedSongsForm_Load);
            this.panelMain.ResumeLayout(false);
            this.panelActions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLikedSongs)).EndInit();
            this.panelStats.ResumeLayout(false);
            this.panelStats.PerformLayout();
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private SidebarControl sidebarControl1;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelStats;
        private System.Windows.Forms.Label lblTotalSongs;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTotalLikes;
        private System.Windows.Forms.Panel panelActions;
        private System.Windows.Forms.Button btnRemoveLike;
        private System.Windows.Forms.Button btnPlay;
        private System.Windows.Forms.DataGridView dgvLikedSongs;
    }
}