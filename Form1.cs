using System;
using System.Runtime.InteropServices;
using System.Drawing.Drawing2D;
using System.Drawing;
using System.Windows.Forms;

namespace StayEase
{
    public partial class Form1 : Form
    {
        private Services.UserService _userService;
        private Services.AuthService _authService;
        private System.Windows.Forms.Timer _animTimer;
        private int _animStep;
        private int _animTotalSteps = 18;
        private enum AnimState { None, ToCreate, ToLogin }
        private AnimState _animState = AnimState.None;
        private int _animStartLoginLeft;
        private int _animTargetLoginLeft;
        private int _animStartCreateLeft;
        private int _animTargetCreateLeft;

        public Form1()
        {
            InitializeComponent();
            _userService = new Services.UserService();
            _authService = new Services.AuthService(_userService);
            SetCue(txtEmail, "you@example.com");
            SetCue(txtFullName, "e.g., Juan Dela Cruz");
            SetCue(txtCreateEmail, "you@example.com");
            SetCue(txtCreatePassword, "Password (min 6 chars)");
            SetCue(txtConfirm, "Confirm password");

            CenterPanels();
            if (rightPanel != null)
                rightPanel.Resize += (s, e) => CenterPanels();
            this.Resize += (s, e) => CenterPanels();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            _animTimer = new System.Windows.Forms.Timer();
            _animTimer.Interval = 15;
            _animTimer.Tick += AnimTimer_Tick;

            this.Load += Form1_Load;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            try
            {
                if (createPanel != null && createPanel.Parent != rightPanel)
                    createPanel.Parent = rightPanel;
                if (loginPanel != null && loginPanel.Parent != rightPanel)
                    loginPanel.Parent = rightPanel;
                if (shadowLoginPanel != null && shadowLoginPanel.Parent != rightPanel)
                    shadowLoginPanel.Parent = rightPanel;
                if (shadowCreatePanel != null && shadowCreatePanel.Parent != rightPanel)
                    shadowCreatePanel.Parent = rightPanel;
            }
            catch { }

            if (createPanel != null)
            {
                createPanel.Visible = false;
                createPanel.Left = rightPanel.ClientSize.Width;
            }

            try
            {
                if (_authService.TryRestoreFromRemember())
                {
                    var main = new MainForm(_authService);
                    this.Hide();
                    main.FormClosed += (s, ea) => this.Show();
                    main.Show();
                    return;
                }
            }
            catch { }

            CenterPanels();
            if (loginPanel != null) loginPanel.BringToFront();
            if (shadowLoginPanel != null) shadowLoginPanel.SendToBack();
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int Msg, IntPtr wParam, string lParam);

        private const int EM_SETCUEBANNER = 0x1501;

        private void SetCue(TextBox tb, string cue)
        {
            if (tb == null) return;
            var h = tb.Handle;
            SendMessage(h, EM_SETCUEBANNER, (IntPtr)0, cue ?? string.Empty);
        }

        private void CenterPanels()
        {
            if (rightPanel == null) return;
            if (loginPanel != null)
            {
                loginPanel.Left = Math.Max(0, (rightPanel.ClientSize.Width - loginPanel.Width) / 2);
                loginPanel.Top = Math.Max(0, (rightPanel.ClientSize.Height - loginPanel.Height) / 2);
            }
            if (createPanel != null)
            {
                createPanel.Left = Math.Max(0, (rightPanel.ClientSize.Width - createPanel.Width) / 2);
                createPanel.Top = Math.Max(0, (rightPanel.ClientSize.Height - createPanel.Height) / 2);
            }
            if (shadowLoginPanel != null && loginPanel != null)
            {
                shadowLoginPanel.Left = loginPanel.Left + 6;
                shadowLoginPanel.Top = loginPanel.Top + 6;
                shadowLoginPanel.Width = loginPanel.Width + 6;
                shadowLoginPanel.Height = loginPanel.Height + 6;
            }
            if (shadowCreatePanel != null && createPanel != null)
            {
                shadowCreatePanel.Left = createPanel.Left + 6;
                shadowCreatePanel.Top = createPanel.Top + 6;
                shadowCreatePanel.Width = createPanel.Width + 6;
                shadowCreatePanel.Height = createPanel.Height + 6;
            }
        }

        private void Placeholder_Enter(object? sender, EventArgs e)
        {
            if (sender is TextBox tb)
            {
                if (tb == txtEmail && tb.Text == "you@example.com")
                {
                    tb.Text = string.Empty;
                    tb.ForeColor = System.Drawing.Color.Black;
                }
                else if (tb == txtCreateEmail && tb.Text == "you@example.com")
                {
                    tb.Text = string.Empty;
                    tb.ForeColor = System.Drawing.Color.Black;
                }
                else if (tb == txtFullName && tb.Text == "e.g., Juan Dela Cruz")
                {
                    tb.Text = string.Empty;
                    tb.ForeColor = System.Drawing.Color.Black;
                }
            }
        }

        private void Placeholder_Leave(object? sender, EventArgs e)
        {
            if (sender is TextBox tb)
            {
                if ((tb == txtEmail || tb == txtCreateEmail) && string.IsNullOrWhiteSpace(tb.Text))
                {
                    tb.Text = "you@example.com";
                    tb.ForeColor = System.Drawing.Color.Gray;
                }
                else if (tb == txtFullName && string.IsNullOrWhiteSpace(tb.Text))
                {
                    tb.Text = "e.g., Juan Dela Cruz";
                    tb.ForeColor = System.Drawing.Color.Gray;
                }
            }
        }

        private void Password_Enter(object? sender, EventArgs e)
        {
            if (txtPassword != null)
            {
                txtPassword.UseSystemPasswordChar = true;
                txtPassword.ForeColor = System.Drawing.Color.Black;
            }
        }

        private void Password_Leave(object? sender, EventArgs e)
        {
            if (txtPassword != null)
            {
                txtPassword.UseSystemPasswordChar = true;
            }
        }

        private void Password_Enter_Create(object? sender, EventArgs e)
        {
            if (txtCreatePassword != null)
            {
                txtCreatePassword.UseSystemPasswordChar = true;
                txtCreatePassword.ForeColor = System.Drawing.Color.Black;
            }
            if (txtConfirm != null)
            {
                txtConfirm.UseSystemPasswordChar = true;
                txtConfirm.ForeColor = System.Drawing.Color.Black;
            }
        }

        private void Password_Leave_Create(object? sender, EventArgs e)
        {
            if (txtCreatePassword != null)
            {
                txtCreatePassword.UseSystemPasswordChar = true;
            }
            if (txtConfirm != null)
            {
                txtConfirm.UseSystemPasswordChar = true;
            }
        }

        private void BtnShowPassword_CheckedChanged(object? sender, EventArgs e)
        {
            if (txtPassword != null)
                txtPassword.UseSystemPasswordChar = !btnShowPassword.Checked;
        }

        private void LnkForgot_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("To reset your password, please contact support@stayease.local or use the 'Forgot Password' flow.", "Forgot password", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void pbLogo_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.HighQuality;
            var rect = ((PictureBox)sender).ClientRectangle;
            using var b = new LinearGradientBrush(rect, ColorTranslator.FromHtml("#0B3D91"), ColorTranslator.FromHtml("#2E7BE5"), 45f);
            g.FillEllipse(b, 0, 0, rect.Width - 1, rect.Height - 1);
            using var f = new Font("Segoe UI", 12, FontStyle.Bold);
            var text = "SE";
            var size = g.MeasureString(text, f);
            g.DrawString(text, f, Brushes.White, (rect.Width - size.Width) / 2, (rect.Height - size.Height) / 2 - 2);
        }

        private void StartAnimationToCreate()
        {
            if (_animState != AnimState.None) return;
            createPanel.Visible = true;
            _animState = AnimState.ToCreate;
            _animStep = 0;
            _animStartLoginLeft = loginPanel.Left;
            _animTargetLoginLeft = loginPanel.Left - (loginPanel.Width + 40);
            _animStartCreateLeft = rightPanel.ClientSize.Width;
            _animTargetCreateLeft = _animStartLoginLeft;
            createPanel.Left = _animStartCreateLeft;
            _animTimer.Start();
        }

        private void StartAnimationToLogin()
        {
            if (_animState != AnimState.None) return;
            createPanel.Visible = true;
            _animState = AnimState.ToLogin;
            _animStep = 0;
            _animStartLoginLeft = loginPanel.Left;
            _animTargetLoginLeft = (rightPanel.ClientSize.Width - loginPanel.Width) / 2;
            _animStartCreateLeft = createPanel.Left;
            _animTargetCreateLeft = rightPanel.ClientSize.Width;
            loginPanel.Visible = true;
            _animTimer.Start();
        }

        private void AnimTimer_Tick(object? sender, EventArgs e)
        {
            _animStep++;
            float t = Math.Min(1f, (float)_animStep / _animTotalSteps);
            float tt = (float)(0.5 - 0.5 * Math.Cos(Math.PI * t));
            if (_animState == AnimState.ToCreate)
            {
                loginPanel.Left = (int)(_animStartLoginLeft + (_animTargetLoginLeft - _animStartLoginLeft) * tt);
                createPanel.Left = (int)(_animStartCreateLeft + (_animTargetCreateLeft - _animStartCreateLeft) * tt);
                if (shadowLoginPanel != null) shadowLoginPanel.Left = loginPanel.Left + 6;
                if (shadowCreatePanel != null) shadowCreatePanel.Left = createPanel.Left + 6;
                if (t >= 1f)
                {
                    _animTimer.Stop();
                    _animState = AnimState.None;
                    loginPanel.Visible = false;
                    CenterPanels();
                }
            }
            else if (_animState == AnimState.ToLogin)
            {
                loginPanel.Left = (int)(_animStartLoginLeft + (_animTargetLoginLeft - _animStartLoginLeft) * tt);
                createPanel.Left = (int)(_animStartCreateLeft + (_animTargetCreateLeft - _animStartCreateLeft) * tt);
                if (shadowLoginPanel != null) shadowLoginPanel.Left = loginPanel.Left + 6;
                if (shadowCreatePanel != null) shadowCreatePanel.Left = createPanel.Left + 6;
                if (t >= 1f)
                {
                    _animTimer.Stop();
                    _animState = AnimState.None;
                    createPanel.Visible = false;
                    CenterPanels();
                }
            }
        }

        private void leftPanel_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.HighQuality;
            var rect = leftPanel.ClientRectangle;
            using (var brush = new LinearGradientBrush(rect, ColorTranslator.FromHtml("#0B3D91"), ColorTranslator.FromHtml("#072a62"), 90f))
            {
                g.FillRectangle(brush, rect);
            }
            using (var pen = new Pen(Color.FromArgb(40, Color.White), 2))
            {
                int cx = 40;
                for (int y = 120; y < rect.Height - 40; y += 28)
                {
                    g.DrawLine(pen, cx, y, cx + 18, y);
                }
            }
        }

        private void BtnCreateAccount_Click(object? sender, EventArgs e)
        {
            this.Text = "StayEase — Create Account";
            StartAnimationToCreate();
        }

        private void PbFacebook_Click(object? sender, EventArgs e)
        {
            try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("https://www.facebook.com/mikeytv4") { UseShellExecute = true }); } catch { }
        }

        private void PbInstagram_Click(object? sender, EventArgs e)
        {
            try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("https://www.instagram.com/tijeyh/   ") { UseShellExecute = true }); } catch { }
        }

        private void PbGithub_Click(object? sender, EventArgs e)
        {
            try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("https://github.com/MikeyTv/") { UseShellExecute = true }); } catch { }
        }

        private void pbFacebook_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics; g.SmoothingMode = SmoothingMode.HighQuality;
            var r = ((PictureBox)sender).ClientRectangle; using var b = new SolidBrush(Color.FromArgb(59, 89, 152)); g.FillEllipse(b, 0, 0, r.Width - 1, r.Height - 1);
            using var f = new Font("Segoe UI", 8, FontStyle.Bold);
            var sz = g.MeasureString("f", f); g.DrawString("f", f, Brushes.White, (r.Width - sz.Width) / 2, (r.Height - sz.Height) / 2 - 2);
        }

        private void pbInstagram_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics; g.SmoothingMode = SmoothingMode.HighQuality; var r = ((PictureBox)sender).ClientRectangle;
            using var b = new LinearGradientBrush(r, Color.FromArgb(193, 53, 132), Color.FromArgb(255, 245, 66), 45f); g.FillEllipse(b, 0, 0, r.Width - 1, r.Height - 1);
            using var f = new Font("Segoe UI", 8, FontStyle.Bold); var sz = g.MeasureString("ig", f); g.DrawString("ig", f, Brushes.White, (r.Width - sz.Width) / 2, (r.Height - sz.Height) / 2 - 2);
        }

        private void pbGithub_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics; g.SmoothingMode = SmoothingMode.HighQuality; var r = ((PictureBox)sender).ClientRectangle;
            using var b = new SolidBrush(Color.Black); g.FillEllipse(b, 0, 0, r.Width - 1, r.Height - 1);
            using var f = new Font("Segoe UI", 8, FontStyle.Bold); var sz = g.MeasureString("GH", f); g.DrawString("GH", f, Brushes.White, (r.Width - sz.Width) / 2, (r.Height - sz.Height) / 2 - 2);
        }

        private void BtnBackToSignIn_Click(object? sender, EventArgs e)
        {
            this.Text = "StayEase — Login";
            StartAnimationToLogin();
        }

        private void BtnSignIn_Click(object? sender, EventArgs e)
        {
            var email = txtEmail?.Text?.Trim() ?? string.Empty;
            var pwd = txtPassword?.Text ?? string.Empty;
            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Please enter an email address.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (pwd.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var user = _userService.ValidateCredentials(email, pwd);
            if (user != null)
            {
                if (chkRemember != null && chkRemember.Checked)
                {
                    var token = Guid.NewGuid().ToString("N");
                    var expires = DateTime.UtcNow.AddDays(30);
                    _userService.SetRememberToken(user.Email, token, expires);
                    _authService.PersistRemember(user.Email, token, expires);
                }
                else
                {
                    _authService.ClearRemember();
                    _userService.ClearRememberToken(user.Email);
                }

                _authService.SetCurrentUser(user);
                var main = new MainForm(_authService);
                this.Hide();
                main.FormClosed += (s, ea) => this.Show();
                main.Show();
            }
            else
            {
                MessageBox.Show("Invalid email or password.", "Authentication Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCreate_Click(object? sender, EventArgs e)
        {
            var name = txtFullName?.Text?.Trim() ?? string.Empty;
            var email = txtCreateEmail?.Text?.Trim() ?? string.Empty;
            var pwd = txtCreatePassword?.Text ?? string.Empty;
            var confirm = txtConfirm?.Text ?? string.Empty;
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Please enter your full name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Please enter an email address.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (pwd.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (pwd != confirm)
            {
                MessageBox.Show("Passwords do not match.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var ok = _userService.CreateUser(name, email, pwd);
            if (ok)
            {
                MessageBox.Show($"Account created for {name} ({email})", "Account Created", MessageBoxButtons.OK, MessageBoxIcon.Information);
                BtnBackToSignIn_Click(null, EventArgs.Empty);
            }
            else
            {
                MessageBox.Show("Unable to create account. Email may already exist or data is invalid.", "Create Account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void loginPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void rightPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void createPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void createPanel_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void rightPanel_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void brandLabel_Click(object sender, EventArgs e)
        {

        }
    }
}
