using System;
using System.Windows.Forms;
using StayEase.Services;

namespace StayEase
{
    public class MainForm : Form
    {
        private readonly AuthService _auth;
        private Label lblWelcome;
        private Button btnSignOut;

        public MainForm(AuthService auth)
        {
            _auth = auth ?? throw new ArgumentNullException(nameof(auth));
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.lblWelcome = new System.Windows.Forms.Label();
            this.btnSignOut = new System.Windows.Forms.Button();
            this.SuspendLayout();
 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblWelcome.Location = new System.Drawing.Point(24, 24);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(200, 21);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Welcome to StayEase";

            this.btnSignOut.Location = new System.Drawing.Point(24, 64);
            this.btnSignOut.Name = "btnSignOut";
            this.btnSignOut.Size = new System.Drawing.Size(120, 32);
            this.btnSignOut.TabIndex = 1;
            this.btnSignOut.Text = "Sign out";
            this.btnSignOut.Click += BtnSignOut_Click;

            this.ClientSize = new System.Drawing.Size(480, 320);
            this.Controls.Add(this.btnSignOut);
            this.Controls.Add(this.lblWelcome);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "StayEase — Dashboard";
            this.Load += MainForm_Load;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void MainForm_Load(object? sender, EventArgs e)
        {
            if (_auth.CurrentUser != null)
            {
                lblWelcome.Text = $"Welcome, {_auth.CurrentUser.FullName}";
            }
        }

        private void BtnSignOut_Click(object? sender, EventArgs e)
        {
            _auth.ClearRemember();
            var login = Application.OpenForms["Form1"] as Form;
            if (login != null)
            {
                login.Show();
            }
            this.Close();
        }
    }
}
