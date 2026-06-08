using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace MiniSpotify
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            this.ActiveControl = null;

            SetPlaceholder();
            txtEmail.Text = "Email";
            txtEmail.ForeColor = Color.Gray;

            txtPassword.Text = "Password";
            txtPassword.ForeColor = Color.Gray;
            txtPassword.UseSystemPasswordChar = false;

            txtEmail.Enter += txtEmail_Enter;
            txtEmail.Leave += txtEmail_Leave;

            txtPassword.Enter += txtPassword_Enter;
            txtPassword.Leave += txtPassword_Leave;

            


            panelCard.Left = (this.ClientSize.Width - panelCard.Width) / 2;
            panelCard.Top = (this.ClientSize.Height - panelCard.Height) / 2;
            btnLogin.MouseEnter += btnLogin_MouseEnter;
            btnLogin.MouseLeave += btnLogin_MouseLeave;

            System.Drawing.Drawing2D.GraphicsPath path =
        new System.Drawing.Drawing2D.GraphicsPath();

            path.AddArc(0, 0, 20, 20, 180, 90);
            path.AddArc(panelCard.Width - 20, 0, 20, 20, 270, 90);
            path.AddArc(panelCard.Width - 20, panelCard.Height - 20, 20, 20, 0, 90);
            path.AddArc(0, panelCard.Height - 20, 20, 20, 90, 90);
            path.CloseAllFigures();

            panelCard.Region = new Region(path);

            Session.Username = txtEmail.Text;


        }

        private void OpenForm(Form formToOpen)
        {
            Form currentForm = this.ParentForm;

            formToOpen.StartPosition = FormStartPosition.CenterScreen;
            formToOpen.Show();

            if (currentForm != null)
                currentForm.Hide();   // ← use Hide instead of Close
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            using (LinearGradientBrush brush =
                new LinearGradientBrush(this.ClientRectangle,
                Color.FromArgb(220, 220, 235),
                Color.FromArgb(200, 205, 230),
                90F))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }

        private void SetPlaceholder()
        {
            txtEmail.Text = "Email";
            txtEmail.ForeColor = Color.Gray;

            txtPassword.Text = "Password";
            txtPassword.ForeColor = Color.Gray;
        }


        private void btnLogin_MouseEnter(object sender, EventArgs e)
        {
            btnLogin.BackColor = Color.FromArgb(90, 90, 150);
        }

        private void btnLogin_MouseLeave(object sender, EventArgs e)
        {
            btnLogin.BackColor = Color.FromArgb(64, 64, 122);
        }


        


        private void btnLogin_Click(object sender, EventArgs e)
        {

            if (txtEmail.Text == "Email" || txtPassword.Text == "Password")
            {
                MessageBox.Show("Please enter Email and Password");
                return;
            }

            string email = txtEmail.Text;
            string password = SecurityHelper.HashPassword(txtPassword.Text);

            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();

                string query = "SELECT UserId, Username FROM Users WHERE Email=@e AND PasswordHash=@p";

                var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@e", email);
                cmd.Parameters.AddWithValue("@p", password);

                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    Session.LoggedInUserId = Convert.ToInt32(reader["UserId"]);
                    Session.Username = reader["Username"].ToString();

                    this.Hide();
                    OpenForm(new DashboardForm());
                }
                else
                {
                    MessageBox.Show("Invalid Credentials");
                }

            }
        }

        

        private void panelCard_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            
            this.ActiveControl = lblTitle;

            
            GraphicsPath path = new GraphicsPath();

            path.AddArc(0, 0, 20, 20, 180, 90);
            path.AddArc(panelCard.Width - 20, 0, 20, 20, 270, 90);
            path.AddArc(panelCard.Width - 20, panelCard.Height - 20, 20, 20, 0, 90);
            path.AddArc(0, panelCard.Height - 20, 20, 20, 90, 90);
            path.CloseAllFigures();

            panelCard.Region = new Region(path);
        }

        private void txtEmail_Enter(object sender, EventArgs e)
        {
            if (txtEmail.Text == "Email")
            {
                txtEmail.Text = "";
                txtEmail.ForeColor = Color.Black;
            }
        }

        private void txtEmail_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                txtEmail.Text = "Email";
                txtEmail.ForeColor = Color.Gray;
            }
        }

        private void txtEmail_Enter_1(object sender, EventArgs e)
        {
            

        }

        private void txtPassword_Enter(object sender, EventArgs e)
        {
            if (txtPassword.Text == "Password")
            {
                txtPassword.Text = "";
                txtPassword.ForeColor = Color.Black;
                txtPassword.UseSystemPasswordChar = true;
            }

        }

        private void txtPassword_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                txtPassword.UseSystemPasswordChar = false;
                txtPassword.Text = "Password";
                txtPassword.ForeColor = Color.Gray;
            }

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            RegisterForm register = new RegisterForm();
            register.Show();
            this.Hide();
        }
    }
}
