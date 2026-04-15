namespace StayEase
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel leftPanel;
        private System.Windows.Forms.Label brandLabel;
        private System.Windows.Forms.Label featuresLabel;
        private System.Windows.Forms.Panel rightPanel;
        private System.Windows.Forms.Panel shadowLoginPanel;
        private System.Windows.Forms.Panel shadowCreatePanel;
        private System.Windows.Forms.Panel loginPanel;
        private System.Windows.Forms.PictureBox pbLogo;
        private System.Windows.Forms.Label lblMicrocopy;
        private System.Windows.Forms.CheckBox chkRemember;
        private System.Windows.Forms.LinkLabel lnkForgot;
        private System.Windows.Forms.Label lblLoginTitle;
        private System.Windows.Forms.Label lblLoginSub;
        private System.Windows.Forms.CheckBox btnShowPassword;
        private System.Windows.Forms.Button btnCreateAccount;
        private System.Windows.Forms.Button btnSignIn;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label labelPassword;
        private System.Windows.Forms.Label labelEmail;
        private System.Windows.Forms.Panel createPanel;
        private System.Windows.Forms.Label lblCreateTitle;
        private System.Windows.Forms.Label lblCreateSub;
        private System.Windows.Forms.Button btnBackToSignIn;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.TextBox txtConfirm;
        private System.Windows.Forms.TextBox txtCreatePassword;
        private System.Windows.Forms.TextBox txtCreateEmail;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label labelConfirm;
        private System.Windows.Forms.Label labelCreatePassword;
        private System.Windows.Forms.Label labelCreateEmail;
        private System.Windows.Forms.Label labelFullName;
        private System.Windows.Forms.Panel topPanel;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Panel btnRed;
        private System.Windows.Forms.Panel btnYellow;
        private System.Windows.Forms.Panel btnGreen;
        private System.Windows.Forms.PictureBox pbFacebook;
        private System.Windows.Forms.PictureBox pbInstagram;
        private System.Windows.Forms.PictureBox pbGithub;
        private System.Windows.Forms.Label lblVersion;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            leftPanel = new Panel();
            featuresLabel = new Label();
            brandLabel = new Label();
            rightPanel = new Panel();
            createPanel = new Panel();
            btnBackToSignIn = new Button();
            btnCreate = new Button();
            txtConfirm = new TextBox();
            txtCreatePassword = new TextBox();
            txtCreateEmail = new TextBox();
            txtFullName = new TextBox();
            labelConfirm = new Label();
            labelCreatePassword = new Label();
            labelCreateEmail = new Label();
            labelFullName = new Label();
            lblCreateSub = new Label();
            lblCreateTitle = new Label();
            loginPanel = new Panel();
            btnShowPassword = new CheckBox();
            btnCreateAccount = new Button();
            btnSignIn = new Button();
            txtPassword = new TextBox();
            txtEmail = new TextBox();
            labelPassword = new Label();
            labelEmail = new Label();
            lblLoginSub = new Label();
            lblLoginTitle = new Label();
            chkRemember = new CheckBox();
            lnkForgot = new LinkLabel();
            pbLogo = new PictureBox();
            lblMicrocopy = new Label();
            pbFacebook = new PictureBox();
            pbInstagram = new PictureBox();
            pbGithub = new PictureBox();
            lblVersion = new Label();
            topPanel = new Panel();
            titleLabel = new Label();
            btnRed = new Panel();
            btnYellow = new Panel();
            btnGreen = new Panel();
            leftPanel.SuspendLayout();
            rightPanel.SuspendLayout();
            createPanel.SuspendLayout();
            loginPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbLogo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbFacebook).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbInstagram).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbGithub).BeginInit();
            topPanel.SuspendLayout();
            SuspendLayout();
            // 
            // leftPanel
            // 
            leftPanel.BackColor = Color.FromArgb(0, 87, 173);
            leftPanel.Controls.Add(featuresLabel);
            leftPanel.Controls.Add(brandLabel);
            leftPanel.Dock = DockStyle.Left;
            leftPanel.Location = new Point(0, 0);
            leftPanel.Name = "leftPanel";
            leftPanel.Padding = new Padding(24);
            leftPanel.Size = new Size(320, 497);
            leftPanel.TabIndex = 1;
            // 
            // featuresLabel
            // 
            featuresLabel.AutoSize = true;
            featuresLabel.Font = new Font("Segoe UI", 9F);
            featuresLabel.ForeColor = Color.WhiteSmoke;
            featuresLabel.Location = new Point(24, 80);
            featuresLabel.MaximumSize = new Size(260, 0);
            featuresLabel.Name = "featuresLabel";
            featuresLabel.Size = new Size(186, 60);
            featuresLabel.TabIndex = 0;
            featuresLabel.Text = "• Search thousands of hotels\r\n• Book rooms with real availability\r\n• Secure online payments\r\n• Manage bookings anytime";
            // 
            // brandLabel
            // 
            brandLabel.AutoSize = true;
            brandLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            brandLabel.ForeColor = Color.Orange;
            brandLabel.Location = new Point(24, 24);
            brandLabel.Name = "brandLabel";
            brandLabel.Size = new Size(128, 37);
            brandLabel.TabIndex = 1;
            brandLabel.Text = "StayEase";
            brandLabel.Click += brandLabel_Click;
            // 
            // rightPanel
            // 
            rightPanel.BackColor = Color.FromArgb(243, 243, 243);
            rightPanel.Controls.Add(createPanel);
            rightPanel.Controls.Add(loginPanel);
            rightPanel.Dock = DockStyle.Fill;
            rightPanel.Location = new Point(0, 0);
            rightPanel.Name = "rightPanel";
            rightPanel.Padding = new Padding(32);
            rightPanel.Size = new Size(1247, 497);
            rightPanel.TabIndex = 2;
            rightPanel.Paint += rightPanel_Paint_1;
            // 
            // createPanel
            // 
            createPanel.Anchor = AnchorStyles.None;
            createPanel.BackColor = Color.White;
            createPanel.BorderStyle = BorderStyle.FixedSingle;
            createPanel.Controls.Add(btnBackToSignIn);
            createPanel.Controls.Add(btnCreate);
            createPanel.Controls.Add(txtConfirm);
            createPanel.Controls.Add(txtCreatePassword);
            createPanel.Controls.Add(txtCreateEmail);
            createPanel.Controls.Add(txtFullName);
            createPanel.Controls.Add(labelConfirm);
            createPanel.Controls.Add(labelCreatePassword);
            createPanel.Controls.Add(labelCreateEmail);
            createPanel.Controls.Add(labelFullName);
            createPanel.Controls.Add(lblCreateSub);
            createPanel.Controls.Add(lblCreateTitle);
            createPanel.Location = new Point(486, 96);
            createPanel.Name = "createPanel";
            createPanel.Padding = new Padding(18);
            createPanel.Size = new Size(420, 380);
            createPanel.TabIndex = 1;
            createPanel.Visible = false;
            createPanel.Paint += createPanel_Paint_1;
            // 
            // btnBackToSignIn
            // 
            btnBackToSignIn.FlatStyle = FlatStyle.System;
            btnBackToSignIn.Location = new Point(24, 346);
            btnBackToSignIn.Name = "btnBackToSignIn";
            btnBackToSignIn.Size = new Size(360, 28);
            btnBackToSignIn.TabIndex = 0;
            btnBackToSignIn.Text = "<- Back to Sign In";
            btnBackToSignIn.Click += BtnBackToSignIn_Click;
            // 
            // btnCreate
            // 
            btnCreate.BackColor = Color.FromArgb(0, 118, 214);
            btnCreate.FlatStyle = FlatStyle.Flat;
            btnCreate.ForeColor = Color.White;
            btnCreate.Location = new Point(24, 309);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(360, 36);
            btnCreate.TabIndex = 1;
            btnCreate.Text = "Create Account";
            btnCreate.UseVisualStyleBackColor = false;
            btnCreate.Click += BtnCreate_Click;
            // 
            // txtConfirm
            // 
            txtConfirm.Location = new Point(24, 280);
            txtConfirm.Name = "txtConfirm";
            txtConfirm.Size = new Size(360, 23);
            txtConfirm.TabIndex = 2;
            txtConfirm.UseSystemPasswordChar = true;
            txtConfirm.Enter += Password_Enter_Create;
            txtConfirm.Leave += Password_Leave_Create;
            // 
            // txtCreatePassword
            // 
            txtCreatePassword.Location = new Point(24, 220);
            txtCreatePassword.Name = "txtCreatePassword";
            txtCreatePassword.Size = new Size(360, 23);
            txtCreatePassword.TabIndex = 3;
            txtCreatePassword.UseSystemPasswordChar = true;
            txtCreatePassword.Enter += Password_Enter_Create;
            txtCreatePassword.Leave += Password_Leave_Create;
            // 
            // txtCreateEmail
            // 
            txtCreateEmail.ForeColor = Color.Gray;
            txtCreateEmail.Location = new Point(24, 160);
            txtCreateEmail.Name = "txtCreateEmail";
            txtCreateEmail.Size = new Size(360, 23);
            txtCreateEmail.TabIndex = 4;
            txtCreateEmail.Text = "you@example.com";
            txtCreateEmail.Enter += Placeholder_Enter;
            txtCreateEmail.Leave += Placeholder_Leave;
            // 
            // txtFullName
            // 
            txtFullName.ForeColor = Color.Gray;
            txtFullName.Location = new Point(24, 96);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(360, 23);
            txtFullName.TabIndex = 5;
            txtFullName.Text = "e.g., Juan Dela Cruz";
            txtFullName.Enter += Placeholder_Enter;
            txtFullName.Leave += Placeholder_Leave;
            // 
            // labelConfirm
            // 
            labelConfirm.AutoSize = true;
            labelConfirm.Font = new Font("Segoe UI", 9F);
            labelConfirm.Location = new Point(24, 260);
            labelConfirm.Name = "labelConfirm";
            labelConfirm.Size = new Size(104, 15);
            labelConfirm.TabIndex = 6;
            labelConfirm.Text = "Confirm password";
            // 
            // labelCreatePassword
            // 
            labelCreatePassword.AutoSize = true;
            labelCreatePassword.Font = new Font("Segoe UI", 9F);
            labelCreatePassword.Location = new Point(24, 200);
            labelCreatePassword.Name = "labelCreatePassword";
            labelCreatePassword.Size = new Size(187, 15);
            labelCreatePassword.TabIndex = 7;
            labelCreatePassword.Text = "Password (minimum 6 characters)";
            // 
            // labelCreateEmail
            // 
            labelCreateEmail.AutoSize = true;
            labelCreateEmail.Font = new Font("Segoe UI", 9F);
            labelCreateEmail.Location = new Point(24, 140);
            labelCreateEmail.Name = "labelCreateEmail";
            labelCreateEmail.Size = new Size(79, 15);
            labelCreateEmail.TabIndex = 8;
            labelCreateEmail.Text = "Email address";
            // 
            // labelFullName
            // 
            labelFullName.AutoSize = true;
            labelFullName.Font = new Font("Segoe UI", 9F);
            labelFullName.Location = new Point(24, 76);
            labelFullName.Name = "labelFullName";
            labelFullName.Size = new Size(59, 15);
            labelFullName.TabIndex = 9;
            labelFullName.Text = "Full name";
            // 
            // lblCreateSub
            // 
            lblCreateSub.AutoSize = true;
            lblCreateSub.Font = new Font("Segoe UI", 9F);
            lblCreateSub.ForeColor = Color.DimGray;
            lblCreateSub.Location = new Point(24, 36);
            lblCreateSub.Name = "lblCreateSub";
            lblCreateSub.Size = new Size(181, 15);
            lblCreateSub.TabIndex = 10;
            lblCreateSub.Text = "Free and takes less than a minute";
            // 
            // lblCreateTitle
            // 
            lblCreateTitle.AutoSize = true;
            lblCreateTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblCreateTitle.Location = new Point(24, 8);
            lblCreateTitle.Name = "lblCreateTitle";
            lblCreateTitle.Size = new Size(273, 25);
            lblCreateTitle.TabIndex = 11;
            lblCreateTitle.Text = "Create your StayEase account";
            // 
            // loginPanel
            // 
            loginPanel.Anchor = AnchorStyles.None;
            loginPanel.BackColor = Color.White;
            loginPanel.BorderStyle = BorderStyle.FixedSingle;
            loginPanel.Controls.Add(btnShowPassword);
            loginPanel.Controls.Add(btnCreateAccount);
            loginPanel.Controls.Add(btnSignIn);
            loginPanel.Controls.Add(txtPassword);
            loginPanel.Controls.Add(txtEmail);
            loginPanel.Controls.Add(labelPassword);
            loginPanel.Controls.Add(labelEmail);
            loginPanel.Controls.Add(lblLoginSub);
            loginPanel.Controls.Add(lblLoginTitle);
            loginPanel.Controls.Add(chkRemember);
            loginPanel.Controls.Add(lnkForgot);
            loginPanel.Controls.Add(pbLogo);
            loginPanel.Controls.Add(lblMicrocopy);
            loginPanel.Controls.Add(pbFacebook);
            loginPanel.Controls.Add(pbInstagram);
            loginPanel.Controls.Add(pbGithub);
            loginPanel.Location = new Point(486, 96);
            loginPanel.Name = "loginPanel";
            loginPanel.Padding = new Padding(18);
            loginPanel.Size = new Size(420, 375);
            loginPanel.TabIndex = 0;
            loginPanel.Paint += loginPanel_Paint;
            // 
            // btnShowPassword
            // 
            btnShowPassword.AutoSize = true;
            btnShowPassword.Location = new Point(24, 176);
            btnShowPassword.Name = "btnShowPassword";
            btnShowPassword.Size = new Size(108, 19);
            btnShowPassword.TabIndex = 0;
            btnShowPassword.Text = "Show password";
            btnShowPassword.CheckedChanged += BtnShowPassword_CheckedChanged;
            // 
            // btnCreateAccount
            // 
            btnCreateAccount.FlatStyle = FlatStyle.System;
            btnCreateAccount.Location = new Point(24, 268);
            btnCreateAccount.Name = "btnCreateAccount";
            btnCreateAccount.Size = new Size(360, 30);
            btnCreateAccount.TabIndex = 1;
            btnCreateAccount.Text = "Create a new account";
            btnCreateAccount.Click += BtnCreateAccount_Click;
            // 
            // btnSignIn
            // 
            btnSignIn.BackColor = Color.FromArgb(0, 118, 214);
            btnSignIn.FlatStyle = FlatStyle.Flat;
            btnSignIn.ForeColor = Color.White;
            btnSignIn.Location = new Point(24, 224);
            btnSignIn.Name = "btnSignIn";
            btnSignIn.Size = new Size(360, 36);
            btnSignIn.TabIndex = 2;
            btnSignIn.Text = "Sign In";
            btnSignIn.UseVisualStyleBackColor = false;
            btnSignIn.Click += BtnSignIn_Click;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(24, 156);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(360, 23);
            txtPassword.TabIndex = 3;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(24, 96);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(360, 23);
            txtEmail.TabIndex = 4;
            // 
            // labelPassword
            // 
            labelPassword.AutoSize = true;
            labelPassword.Font = new Font("Segoe UI", 9F);
            labelPassword.Location = new Point(24, 136);
            labelPassword.Name = "labelPassword";
            labelPassword.Size = new Size(57, 15);
            labelPassword.TabIndex = 5;
            labelPassword.Text = "Password";
            // 
            // labelEmail
            // 
            labelEmail.AutoSize = true;
            labelEmail.Font = new Font("Segoe UI", 9F);
            labelEmail.Location = new Point(24, 76);
            labelEmail.Name = "labelEmail";
            labelEmail.Size = new Size(79, 15);
            labelEmail.TabIndex = 6;
            labelEmail.Text = "Email address";
            // 
            // lblLoginSub
            // 
            lblLoginSub.AutoSize = true;
            lblLoginSub.Font = new Font("Segoe UI", 9F);
            lblLoginSub.ForeColor = Color.DimGray;
            lblLoginSub.Location = new Point(24, 36);
            lblLoginSub.Name = "lblLoginSub";
            lblLoginSub.Size = new Size(178, 15);
            lblLoginSub.TabIndex = 7;
            lblLoginSub.Text = "Sign in to your StayEase account";
            // 
            // lblLoginTitle
            // 
            lblLoginTitle.AutoSize = true;
            lblLoginTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblLoginTitle.Location = new Point(24, 8);
            lblLoginTitle.Name = "lblLoginTitle";
            lblLoginTitle.Size = new Size(140, 25);
            lblLoginTitle.TabIndex = 8;
            lblLoginTitle.Text = "Welcome back";
            // 
            // chkRemember
            // 
            chkRemember.AutoSize = true;
            chkRemember.Location = new Point(24, 196);
            chkRemember.Name = "chkRemember";
            chkRemember.Size = new Size(104, 19);
            chkRemember.TabIndex = 9;
            chkRemember.Text = "Remember me";
            // 
            // lnkForgot
            // 
            lnkForgot.AutoSize = true;
            lnkForgot.Location = new Point(280, 196);
            lnkForgot.Name = "lnkForgot";
            lnkForgot.Size = new Size(100, 15);
            lnkForgot.TabIndex = 10;
            lnkForgot.TabStop = true;
            lnkForgot.Text = "Forgot password?";
            lnkForgot.LinkClicked += LnkForgot_LinkClicked;
            // 
            // pbLogo
            // 
            pbLogo.Location = new Point(24, 8);
            pbLogo.Name = "pbLogo";
            pbLogo.Size = new Size(40, 40);
            pbLogo.TabIndex = 11;
            pbLogo.TabStop = false;
            pbLogo.Paint += pbLogo_Paint;
            // 
            // lblMicrocopy
            // 
            lblMicrocopy.AutoSize = true;
            lblMicrocopy.Font = new Font("Segoe UI", 8F);
            lblMicrocopy.ForeColor = Color.Gray;
            lblMicrocopy.Location = new Point(80, 56);
            lblMicrocopy.Name = "lblMicrocopy";
            lblMicrocopy.Size = new Size(210, 13);
            lblMicrocopy.TabIndex = 12;
            lblMicrocopy.Text = "Your perfect stay. Just a few clicks away.";
            // 
            // pbFacebook
            // 
            pbFacebook.Cursor = Cursors.Hand;
            pbFacebook.Location = new Point(24, 312);
            pbFacebook.Name = "pbFacebook";
            pbFacebook.Size = new Size(28, 28);
            pbFacebook.TabIndex = 13;
            pbFacebook.TabStop = false;
            pbFacebook.Click += PbFacebook_Click;
            pbFacebook.Paint += pbFacebook_Paint;
            // 
            // pbInstagram
            // 
            pbInstagram.Cursor = Cursors.Hand;
            pbInstagram.Location = new Point(64, 312);
            pbInstagram.Name = "pbInstagram";
            pbInstagram.Size = new Size(28, 28);
            pbInstagram.TabIndex = 14;
            pbInstagram.TabStop = false;
            pbInstagram.Click += PbInstagram_Click;
            pbInstagram.Paint += pbInstagram_Paint;
            // 
            // pbGithub
            // 
            pbGithub.Cursor = Cursors.Hand;
            pbGithub.Location = new Point(104, 312);
            pbGithub.Name = "pbGithub";
            pbGithub.Size = new Size(28, 28);
            pbGithub.TabIndex = 15;
            pbGithub.TabStop = false;
            pbGithub.Click += PbGithub_Click;
            pbGithub.Paint += pbGithub_Paint;
            // 
            // lblVersion
            // 
            lblVersion.AutoSize = true;
            lblVersion.Font = new Font("Segoe UI", 8F);
            lblVersion.ForeColor = Color.DimGray;
            lblVersion.Location = new Point(300, 8);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new Size(79, 13);
            lblVersion.TabIndex = 4;
            lblVersion.Text = "StayEase V 1.0";
            // 
            // topPanel
            // 
            topPanel.BackColor = Color.FromArgb(0, 102, 204);
            topPanel.Controls.Add(titleLabel);
            topPanel.Controls.Add(btnRed);
            topPanel.Controls.Add(btnYellow);
            topPanel.Controls.Add(btnGreen);
            topPanel.Controls.Add(lblVersion);
            topPanel.Dock = DockStyle.Top;
            topPanel.Location = new Point(320, 0);
            topPanel.Name = "topPanel";
            topPanel.Size = new Size(927, 32);
            topPanel.TabIndex = 0;
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 9F);
            titleLabel.ForeColor = Color.White;
            titleLabel.Location = new Point(284, 6);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(100, 15);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "StayEase — Login";
            // 
            // btnRed
            // 
            btnRed.BackColor = Color.FromArgb(255, 94, 94);
            btnRed.Location = new Point(8, 10);
            btnRed.Name = "btnRed";
            btnRed.Size = new Size(12, 12);
            btnRed.TabIndex = 1;
            // 
            // btnYellow
            // 
            btnYellow.BackColor = Color.FromArgb(255, 204, 0);
            btnYellow.Location = new Point(26, 10);
            btnYellow.Name = "btnYellow";
            btnYellow.Size = new Size(12, 12);
            btnYellow.TabIndex = 2;
            // 
            // btnGreen
            // 
            btnGreen.BackColor = Color.FromArgb(84, 214, 120);
            btnGreen.Location = new Point(44, 10);
            btnGreen.Name = "btnGreen";
            btnGreen.Size = new Size(12, 12);
            btnGreen.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1247, 497);
            Controls.Add(topPanel);
            Controls.Add(leftPanel);
            Controls.Add(rightPanel);
            MinimumSize = new Size(820, 420);
            Name = "Form1";
            Text = "StayEase — Login";
            leftPanel.ResumeLayout(false);
            leftPanel.PerformLayout();
            rightPanel.ResumeLayout(false);
            createPanel.ResumeLayout(false);
            createPanel.PerformLayout();
            loginPanel.ResumeLayout(false);
            loginPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbLogo).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbFacebook).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbInstagram).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbGithub).EndInit();
            topPanel.ResumeLayout(false);
            topPanel.PerformLayout();
            ResumeLayout(false);
        }
    }
}
