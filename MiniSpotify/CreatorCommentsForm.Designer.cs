namespace MiniSpotify
{
    partial class CreatorCommentsForm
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panelCommentsList = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblTotalLikes = new System.Windows.Forms.Label();
            this.lblTotalPlays = new System.Windows.Forms.Label();
            this.lblTotalSongs = new System.Windows.Forms.Label();
            this.dgvMySongs = new System.Windows.Forms.DataGridView();
            this.sidebarControl1 = new MiniSpotify.SidebarControl();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMySongs)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(256, 16);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(195, 25);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "💬 Creator Feedback";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(122)))));
            this.panel1.Controls.Add(this.lblTitle);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.ForeColor = System.Drawing.Color.White;
            this.panel1.Location = new System.Drawing.Point(165, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(721, 58);
            this.panel1.TabIndex = 2;
            // 
            // panelCommentsList
            // 
            this.panelCommentsList.AutoScroll = true;
            this.panelCommentsList.BackColor = System.Drawing.Color.White;
            this.panelCommentsList.Location = new System.Drawing.Point(513, 109);
            this.panelCommentsList.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelCommentsList.Name = "panelCommentsList";
            this.panelCommentsList.Size = new System.Drawing.Size(364, 338);
            this.panelCommentsList.TabIndex = 4;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.Control;
            this.panel2.Controls.Add(this.lblTotalLikes);
            this.panel2.Controls.Add(this.lblTotalPlays);
            this.panel2.Controls.Add(this.lblTotalSongs);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(165, 58);
            this.panel2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(721, 46);
            this.panel2.TabIndex = 5;
            // 
            // lblTotalLikes
            // 
            this.lblTotalLikes.AutoSize = true;
            this.lblTotalLikes.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalLikes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(122)))));
            this.lblTotalLikes.Location = new System.Drawing.Point(563, 16);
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
            this.lblTotalPlays.Location = new System.Drawing.Point(315, 16);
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
            this.lblTotalSongs.Location = new System.Drawing.Point(45, 15);
            this.lblTotalSongs.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTotalSongs.Name = "lblTotalSongs";
            this.lblTotalSongs.Size = new System.Drawing.Size(94, 20);
            this.lblTotalSongs.TabIndex = 0;
            this.lblTotalSongs.Text = "🎵 Songs: 0";
            // 
            // dgvMySongs
            // 
            this.dgvMySongs.BackgroundColor = System.Drawing.Color.White;
            this.dgvMySongs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMySongs.Location = new System.Drawing.Point(170, 109);
            this.dgvMySongs.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvMySongs.Name = "dgvMySongs";
            this.dgvMySongs.RowHeadersWidth = 51;
            this.dgvMySongs.RowTemplate.Height = 24;
            this.dgvMySongs.Size = new System.Drawing.Size(339, 338);
            this.dgvMySongs.TabIndex = 6;
            this.dgvMySongs.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMySongs_CellClick);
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
            // CreatorCommentsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(886, 531);
            this.Controls.Add(this.dgvMySongs);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panelCommentsList);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.sidebarControl1);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "CreatorCommentsForm";
            this.Text = "CreatorCommentsForm";
            this.Load += new System.EventHandler(this.CreatorCommentsForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMySongs)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private SidebarControl sidebarControl1;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panelCommentsList;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblTotalLikes;
        private System.Windows.Forms.Label lblTotalPlays;
        private System.Windows.Forms.Label lblTotalSongs;
        private System.Windows.Forms.DataGridView dgvMySongs;
    }
}