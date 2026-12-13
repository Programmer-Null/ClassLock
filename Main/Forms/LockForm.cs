using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Diagnostics;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ClassLock
{
    public sealed class LockForm : Form
    {
        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);
        private static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
        private const uint SWP_NOSIZE = 0x0001; private const uint SWP_NOMOVE = 0x0002; private const uint SWP_NOACTIVATE = 0x0010;

        public bool AllowClose { get; set; }
        public event EventHandler UnlockRequested;

        private readonly Screen _screen;
        private readonly Timer _clockTimer, _topmostTimer, _networkTimer;
        private readonly Button _unlockButton, _btnShowChat;
        private readonly Image _backgroundImage;

        private Panel _loginPanel, _chatPanel;
        private TextBox _txtPwd, _txtChatInput;
        private Label _lblErr;
        private Button _btnSubmit, _btnCancel;
        private RichTextBox _txtChatHistory;
        private Button _btnHouMen;

        private Font _fontTime, _fontDate, _fontCardTitle, _fontCardContent, _fontTopRight;
        private bool _isNetworkDown = false;

        public LockForm(Screen screen, string imagePath)
        {
            _screen = screen;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            TopMost = true;
            KeyPreview = true;
            DoubleBuffered = true;
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);

            if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath)) { try { _backgroundImage = Image.FromFile(imagePath); } catch { } }
            Bounds = screen.Bounds;

            if (screen.Primary)
            {
                // 1. 解锁按钮
                _unlockButton = new Button { Text = "解 锁", FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(80, 20, 25, 35), ForeColor = Color.FromArgb(200, 220, 255), Cursor = Cursors.Hand };
                _unlockButton.FlatAppearance.BorderColor = Color.FromArgb(120, 80, 120, 180);
                _unlockButton.Click += UnlockBtn_Click;
                Controls.Add(_unlockButton);

                // 2. 预加载密码面板
                _loginPanel = new Panel { Size = new Size(460, 520), BackColor = Color.FromArgb(45, 50, 60), BorderStyle = BorderStyle.FixedSingle, Visible = false };
                Label lblTitle = new Label { Text = "请输入解锁密码（默认123456）", Location = new Point(30, 20), AutoSize = true, Font = new Font("Microsoft YaHei", 14f, FontStyle.Bold), ForeColor = Color.White };
                _txtPwd = new TextBox { Location = new Point(30, 60), Width = 400, Font = new Font("Microsoft YaHei", 20f), PasswordChar = '●', Multiline = false, ImeMode = ImeMode.Disable };
                _txtPwd.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; BtnSubmit_Click(null, null); } };
                _lblErr = new Label { Location = new Point(30, 110), Width = 400, Font = new Font("Microsoft YaHei", 11f), ForeColor = Color.OrangeRed };
                _btnSubmit = new Button { Text = "提 交", Location = new Point(30, 140), Size = new Size(190, 50), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(80, 120, 180), ForeColor = Color.White, Font = new Font("Microsoft YaHei", 12f, FontStyle.Bold) };
                _btnSubmit.FlatAppearance.BorderSize = 0; _btnSubmit.Click += BtnSubmit_Click;
                _btnCancel = new Button { Text = "取 消", Location = new Point(240, 140), Size = new Size(190, 50), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(60, 64, 74), ForeColor = Color.White, Font = new Font("Microsoft YaHei", 12f, FontStyle.Bold) };
                _btnCancel.FlatAppearance.BorderSize = 0; _btnCancel.Click += BtnCancel_Click;

                string[] keys = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "清空", "0", "退格" };
                for (int i = 0; i < keys.Length; i++)
                {
                    Button btnNum = new Button { Text = keys[i], Font = new Font("Microsoft YaHei", 14f, FontStyle.Bold), Size = new Size(120, 60), Location = new Point(30 + (i % 3) * 135, 210 + (i / 3) * 70), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(30, 35, 45), ForeColor = Color.White };
                    btnNum.FlatAppearance.BorderColor = Color.FromArgb(80, 80, 80);
                    btnNum.Click += (s, ev) =>
                    {
                        string key = ((Button)s).Text;
                        if (key == "清空") _txtPwd.Text = "";
                        else if (key == "退格") { if (_txtPwd.Text.Length > 0) _txtPwd.Text = _txtPwd.Text.Substring(0, _txtPwd.Text.Length - 1); }
                        else _txtPwd.Text += key;
                        _txtPwd.Focus();
                    };
                    _loginPanel.Controls.Add(btnNum);
                }
                _loginPanel.Controls.Add(lblTitle); _loginPanel.Controls.Add(_txtPwd); _loginPanel.Controls.Add(_btnSubmit); _loginPanel.Controls.Add(_btnCancel); _loginPanel.Controls.Add(_lblErr);
                Controls.Add(_loginPanel);

                // 3. 初始化聊天面板
                InitChatPanel();

                // 4. 聊天按钮
                _btnShowChat = new Button { Text = "聊 天", Size = new Size(100, 50), BackColor = Color.FromArgb(60, 64, 74), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                _btnShowChat.Click += (s, e) => { _chatPanel.Visible = true; _chatPanel.BringToFront(); _txtChatInput.Focus(); };
                Controls.Add(_btnShowChat);

                // 5. 后门
                _btnHouMen = new Button { Text = "🐛", Size = new Size(20, 20), BackColor = Color.FromArgb(60, 64, 74), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                _btnHouMen.Click +=_btnHouMen_Click;
                Controls.Add(_btnHouMen);
            }

            // 定时器
            _clockTimer = new Timer { Interval = 1000 }; _clockTimer.Tick += (s, e) => Invalidate(); _clockTimer.Start();
            _topmostTimer = new Timer { Interval = 3000 }; _topmostTimer.Tick += (s, e) => { if (IsHandleCreated && !IsDisposed && !AllowClose && Visible) SetWindowPos(Handle, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE); }; _topmostTimer.Start();
            _networkTimer = new Timer { Interval = 2000 }; _networkTimer.Tick += (s, e) => { bool cur = NetworkInterface.GetIsNetworkAvailable(); if (!cur && !_isNetworkDown) { _isNetworkDown = true; Invalidate(); } else if (cur && _isNetworkDown) { _isNetworkDown = false; Invalidate(); } }; _networkTimer.Start();

            Relayout();
        }

        private void InitChatPanel()
        {
            _chatPanel = new Panel { Size = new Size(800, 500), BackColor = Color.White, Visible = false, BorderStyle = BorderStyle.FixedSingle };
            _txtChatHistory = new RichTextBox { Location = new Point(30, 30), Size = new Size(740, 340), BorderStyle = BorderStyle.None, Font = new Font("Microsoft YaHei", 14f), ReadOnly = true };
            _txtChatInput = new TextBox { Location = new Point(30, 400), Size = new Size(600, 40), Font = new Font("Microsoft YaHei", 14f) };

            _txtChatInput.Enter += (s, e) => { if (_topmostTimer != null) _topmostTimer.Stop(); TopMost = false; try { System.Diagnostics.Process.Start("tabtip.exe"); } catch { } };
            _txtChatInput.Leave += (s, e) => { if (!IsDisposed && !AllowClose) { TopMost = true; if (_topmostTimer != null) _topmostTimer.Start(); } };

            Button btnSend = new Button { Text = "发送", Location = new Point(650, 398), Size = new Size(120, 44), BackColor = Color.DeepSkyBlue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnSend.Click += (s, e) => { if (string.IsNullOrWhiteSpace(_txtChatInput.Text)) return; _txtChatHistory.AppendText("\n\n我：\n" + _txtChatInput.Text); _txtChatInput.Text = ""; };

            _chatPanel.Controls.Add(_txtChatHistory); _chatPanel.Controls.Add(_txtChatInput); _chatPanel.Controls.Add(btnSend);
            Controls.Add(_chatPanel);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            Bounds = _screen.Bounds;
            Relayout();
            Activate();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Relayout();
        }

        private void Relayout()
        {
            int w = ClientSize.Width;
            int h = ClientSize.Height;
            if (w <= 100 || h <= 100) return;

            if (_fontTime != null) _fontTime.Dispose();
            if (_fontDate != null) _fontDate.Dispose();
            if (_fontCardTitle != null) _fontCardTitle.Dispose();
            if (_fontCardContent != null) _fontCardContent.Dispose();
            if (_fontTopRight != null) _fontTopRight.Dispose();

            try
            {
                _fontTime = new Font("Microsoft YaHei", Math.Max(50, h * 0.14f), FontStyle.Bold);
                _fontDate = new Font("Microsoft YaHei", Math.Max(16, h * 0.035f));
                _fontCardTitle = new Font("Microsoft YaHei", Math.Max(10, h * 0.018f), FontStyle.Bold);
                _fontCardContent = new Font("Microsoft YaHei", Math.Max(8, h * 0.014f));
                _fontTopRight = new Font("Microsoft YaHei", Math.Max(10, h * 0.018f));
            }
            catch
            {
                _fontTime = new Font("Arial", 12f); _fontDate = new Font("Arial", 12f);
                _fontCardTitle = new Font("Arial", 12f); _fontCardContent = new Font("Arial", 12f); _fontTopRight = new Font("Arial", 12f);
            }

            if (_unlockButton != null)
            {
                int bw = Math.Max(90, (int)(w * 0.07));
                int bh = Math.Max(34, (int)(h * 0.05));
                if (_unlockButton.Font != null) _unlockButton.Font.Dispose();
                _unlockButton.Font = new Font("Microsoft YaHei", Math.Max(9f, h * 0.020f));
                _unlockButton.Bounds = new Rectangle(w - bw - 30, h - bh - 30, bw, bh);
            }

            if (_btnShowChat != null)
            {
                _btnShowChat.Bounds = new Rectangle(w - 200, h - 80, 100, 50);
            }

            if (_loginPanel != null && _loginPanel.Visible)
                _loginPanel.Location = new Point((w - _loginPanel.Width) / 2, (h - _loginPanel.Height) / 2);

            if (_chatPanel != null && _chatPanel.Visible)
                _chatPanel.Location = new Point((w - _chatPanel.Width) / 2, (h - _chatPanel.Height) / 2);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            int w = ClientSize.Width;
            int h = ClientSize.Height;

            if (_backgroundImage != null)
            {
                float scale = Math.Max((float)w / _backgroundImage.Width, (float)h / _backgroundImage.Height);
                int newW = (int)(_backgroundImage.Width * scale);
                int newH = (int)(_backgroundImage.Height * scale);
                g.DrawImage(_backgroundImage, (w - newW) / 2, (h - newH) / 2, newW, newH);
            }
            else
            {
                using (var brush = new LinearGradientBrush(ClientRectangle, Color.FromArgb(20, 30, 48), Color.FromArgb(36, 59, 85), 45f))
                    g.FillRectangle(brush, ClientRectangle);
            }

            using (var brush = new LinearGradientBrush(new Rectangle(0, 0, w, h / 4), Color.FromArgb(120, 0, 0, 0), Color.Transparent, LinearGradientMode.Vertical))
                g.FillRectangle(brush, 0, 0, w, h / 4);
            using (var brush = new LinearGradientBrush(new Rectangle(0, h - h / 2, w, h / 2), Color.Transparent, Color.FromArgb(200, 0, 0, 0), LinearGradientMode.Vertical))
                g.FillRectangle(brush, 0, h - h / 2, w, h / 2);

            DateTime now = DateTime.Now;
            string timeStr = now.ToString("HH:mm");
            string dateStr = now.ToString("M月d日，dddd", new CultureInfo("zh-CN"));

            DrawTextWithShadow(g, timeStr, _fontTime, w / 2, (int)(h * 0.35));
            DrawTextWithShadow(g, dateStr, _fontDate, w / 2, (int)(h * 0.50), Color.FromArgb(220, 220, 220));

            if (_isNetworkDown)
                DrawTextWithShadow(g, "⚠️ 警告：网络已断开，请勿拔网线！", _fontCardTitle, w / 2, (int)(h * 0.62), Color.Red);

            DrawCards(g, w, h);
            DrawTopRightInfo(g, w, h);
        }

        private void DrawTextWithShadow(Graphics g, string text, Font font, float x, float y, Color? textColor = null)
        {
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            using (Brush shadowBrush = new SolidBrush(Color.FromArgb(180, 0, 0, 0)))
            using (Brush textBrush = new SolidBrush(textColor.HasValue ? textColor.Value : Color.White))
            {
                g.DrawString(text, font, shadowBrush, x + 4, y + 5, sf);
                g.DrawString(text, font, textBrush, x, y, sf);
            }
        }

        private void DrawCards(Graphics g, int w, int h)
        {
            string[] titles = { "班级守则", "电教委员提醒", "操作提示" };
            string[] contents = { "爱护公物\n严禁乱动电脑", "下课请及时关机\n关好门窗", "如需解锁\n请点击右下角按钮" };
            int cardCount = Math.Min(titles.Length, contents.Length);
            if (cardCount == 0) return;

            int cardWidth = (int)(w * 0.18);
            int cardHeight = (int)(h * 0.16);
            int gap = (int)(w * 0.02);
            int totalWidth = (cardCount * cardWidth) + ((cardCount - 1) * gap);
            int startX = (w - totalWidth) / 2;
            int startY = h - cardHeight - (int)(h * 0.12);

            for (int i = 0; i < cardCount; i++)
            {
                Rectangle rect = new Rectangle(startX + i * (cardWidth + gap), startY, cardWidth, cardHeight);
                using (var path = GetRoundedRect(rect, 10))
                using (var brush = new SolidBrush(Color.FromArgb(130, 20, 25, 35)))
                    g.FillPath(brush, path);

                g.DrawString(titles[i], _fontCardTitle, Brushes.White, rect.X + 15, rect.Y + 15);
                float titleHeight = _fontCardTitle.GetHeight(g);
                using (Brush contentBrush = new SolidBrush(Color.FromArgb(180, 200, 200, 200)))
                    g.DrawString(contents[i], _fontCardContent, contentBrush, rect.X + 15, rect.Y + 15 + titleHeight + 8);
            }
        }

        private void DrawTopRightInfo(Graphics g, int w, int h)
        {
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Far })
            {
                g.DrawString("动态壁纸", _fontTopRight, Brushes.White, w - 30, 30, sf);
                g.DrawString("喜欢吗？", _fontTopRight, Brushes.LightGray, w - 30, 30 + _fontTopRight.Height + 5, sf);
            }
        }

        private GraphicsPath GetRoundedRect(Rectangle bounds, int radius)
        {
            int diameter = radius * 2;
            Size size = new Size(diameter, diameter);
            Rectangle arc = new Rectangle(bounds.Location, size);
            GraphicsPath path = new GraphicsPath();
            if (radius == 0) { path.AddRectangle(bounds); return path; }
            path.AddArc(arc, 180, 90);
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void UnlockBtn_Click(object sender, EventArgs e)
        {
            if (_loginPanel == null) return;
            if (_topmostTimer != null) _topmostTimer.Stop();

            _loginPanel.Location = new Point((ClientSize.Width - _loginPanel.Width) / 2, (ClientSize.Height - _loginPanel.Height) / 2);
            _loginPanel.Visible = true;
            _loginPanel.BringToFront();
            _txtPwd.Text = "";
            _lblErr.Text = "";
            _txtPwd.Focus();
        }

        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            if (PasswordStore.Verify(_txtPwd.Text))
            {
                _loginPanel.Visible = false;
                if (UnlockRequested != null)
                    this.BeginInvoke(new Action(() => { UnlockRequested(this, EventArgs.Empty); }));
            }
            else
            {
                _lblErr.Text = "密码错误，请重试";
                _txtPwd.SelectAll();
                _txtPwd.Focus();
                NetworkHelper.SendLanAlert("【警报】" + Environment.MachineName + " 正在被尝试解锁！密码：" + _txtPwd.Text);
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            _loginPanel.Visible = false;
            if (!AllowClose)
            {
                if (_topmostTimer != null) _topmostTimer.Start();
                Activate();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!AllowClose) { e.Cancel = true; return; }
            _clockTimer.Stop(); _topmostTimer.Stop(); _networkTimer.Stop();
            if (_backgroundImage != null) _backgroundImage.Dispose();
            base.OnFormClosing(e);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.Shift | Keys.Q))
            {
                System.Diagnostics.Process.GetCurrentProcess().Kill();
                return true;
            }

            if (keyData == (Keys.Alt | Keys.F4) || keyData == (Keys.Control | Keys.Escape) || keyData == Keys.Escape)
                return true;

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void _btnHouMen_Click(object sender, EventArgs e)
        {
            try
            {
                if (_topmostTimer != null) _topmostTimer.Stop();

                if (TopMost) TopMost = false;

                // 1. 使用 BaseDirectory 获取当前真实运行目录（最稳妥）
                string exeDir = AppDomain.CurrentDomain.BaseDirectory;
                string targetPath = Path.Combine(exeDir, "ForceSetPassword.exe");

                // 2. 加一道保险：如果文件真的不在，给你个温馨提示
                if (!File.Exists(targetPath))
                {
                    MessageBox.Show("找不到 ForceSetPassword.exe！\n请确认它和 Main.exe 在同一个文件夹里。\n当前查找路径：" + targetPath);
                    return;
                }

                // 3. 使用 UseShellExecute = true（告诉 Windows 用系统资源管理器去启动它）
                ProcessStartInfo psi = new ProcessStartInfo(targetPath);
                psi.UseShellExecute = true;
                psi.WorkingDirectory = exeDir; // 顺手设好工作目录，防止黑框框闪退

                Process.Start(psi);
            }
            catch (Exception er)
            {
                MessageBox.Show("启动失败：" + er.Message);
            }
        }
    }
}
