using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ClassLock
{
    public sealed class FrmSettings : Form
    {
        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HT_CAPTION = 0x2;

        private static readonly Color BgWindow = Color.FromArgb(32, 32, 32);
        private static readonly Color BgSidebar = Color.FromArgb(40, 40, 40);
        private static readonly Color BgCard = Color.FromArgb(45, 45, 45);
        private static readonly Color BgCardHover = Color.FromArgb(58, 58, 58);
        private static readonly Color Accent = Color.FromArgb(76, 153, 232);
        private static readonly Color TextMain = Color.White;
        private static readonly Color TextSub = Color.FromArgb(175, 175, 175);

        private Panel _sidebar;
        private Panel _contentHost;
        private Panel _topBar;
        private Label _lblSearch;
        private Label _lblSaveStatus;

        private Button[] _navButtons;
        private Panel[] _pages;
        private int _currentPage = 0;

        // 控件引用
        private NumericUpDown _nudTopMost, _nudNetInterval, _nudFrameMs;
        private CheckBox _chkWin, _chkAltTab, _chkAltF4, _chkPrint;
        private NumericUpDown _nudAlertPort, _nudChatPort;

        public FrmSettings()
        {
            AppConfig.Load();

            Text = "设置 - ClassLock";
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(900, 620);
            BackColor = BgWindow;
            Font = new Font("Microsoft YaHei", 10f);
            AutoScaleMode = AutoScaleMode.None;

            BuildTopBar();
            BuildSidebar();
            BuildContentPages();
            BuildBottomBar();

            SwitchPage(0);
        }

        // ================= 顶部栏 =================
        private void BuildTopBar()
        {
            _topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = BgWindow
            };
            _topBar.MouseDown += DragWindow;
            Controls.Add(_topBar);

            // 返回/标题
            Label lblBack = new Label
            {
                Text = "←  设置",
                ForeColor = TextMain,
                Font = new Font("Microsoft YaHei", 11f),
                Location = new Point(18, 14),
                AutoSize = true
            };
            lblBack.MouseDown += DragWindow;
            _topBar.Controls.Add(lblBack);

            // 搜索框外观
            Panel searchBox = new Panel
            {
                Location = new Point(190, 8),
                Size = new Size(320, 34),
                BackColor = Color.FromArgb(44, 44, 44)
            };
            _lblSearch = new Label
            {
                Text = "🔍  查找设置（快捷键、壁纸、端口…）",
                ForeColor = TextSub,
                Location = new Point(10, 7),
                AutoSize = true,
                Font = new Font("Microsoft YaHei", 9.5f)
            };
            searchBox.Controls.Add(_lblSearch);
            _topBar.Controls.Add(searchBox);

            // 最小化
            Button btnMin = new Button
            {
                Text = "—",
                Location = new Point(ClientSize.Width - 96, 0),
                Size = new Size(44, 44),
                FlatStyle = FlatStyle.Flat,
                ForeColor = TextMain,
                BackColor = BgWindow,
                TabStop = false
            };
            btnMin.FlatAppearance.BorderSize = 0;
            btnMin.Click += (s, e) => WindowState = FormWindowState.Minimized;
            _topBar.Controls.Add(btnMin);

            // 关闭
            Button btnClose = new Button
            {
                Text = "✕",
                Location = new Point(ClientSize.Width - 48, 0),
                Size = new Size(44, 44),
                FlatStyle = FlatStyle.Flat,
                ForeColor = TextMain,
                BackColor = BgWindow,
                TabStop = false
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => Close();
            _topBar.Controls.Add(btnClose);
        }

        private void DragWindow(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        // ================= 左侧导航 =================
        private void BuildSidebar()
        {
            _sidebar = new Panel
            {
                Location = new Point(0, 50),
                Size = new Size(210, ClientSize.Height - 50),
                BackColor = BgSidebar
            };
            Controls.Add(_sidebar);

            // 头像
            Panel avatar = new Panel
            {
                Location = new Point(20, 18),
                Size = new Size(44, 44),
                BackColor = Color.FromArgb(230, 230, 230)
            };
            avatar.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (Brush b = new SolidBrush(Color.FromArgb(90, 90, 90)))
                {
                    e.Graphics.FillEllipse(b, 13, 7, 18, 18);
                    e.Graphics.FillEllipse(b, 7, 24, 30, 18);
                }
            };
            _sidebar.Controls.Add(avatar);

            Label lblUser = new Label
            {
                Text = Environment.UserName, 
                ForeColor = TextMain,
                Location = new Point(75, 26),
                AutoSize = true,
                Font = new Font("Microsoft YaHei", 10.5f, FontStyle.Bold)
            };
            _sidebar.Controls.Add(lblUser);

            Label lblRole = new Label
            {
                Text = "ClassLock 管理员",
                ForeColor = TextSub,
                Location = new Point(75, 46),
                AutoSize = true,
                Font = new Font("Microsoft YaHei", 8f)
            };
            _sidebar.Controls.Add(lblRole);

            string[] navTexts = {
                "🏠   主页",
                "🖼   个性化（壁纸）",
                "⌨   系统与快捷键",
                "📡   网络与警报",
                "🔒   密码与安全"
            };

            _navButtons = new Button[navTexts.Length];
            for (int i = 0; i < navTexts.Length; i++)
            {
                int idx = i;
                Button btn = new Button
                {
                    Text = navTexts[i],
                    TextAlign = ContentAlignment.MiddleLeft,
                    Location = new Point(10, 86 + i * 46),
                    Size = new Size(190, 40),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = BgSidebar,
                    ForeColor = TextMain,
                    Font = new Font("Microsoft YaHei", 10f),
                    Cursor = Cursors.Hand
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.Click += (s, e) => SwitchPage(idx);
                _sidebar.Controls.Add(btn);
                _navButtons[i] = btn;
            }
        }

        private void SwitchPage(int index)
        {
            _currentPage = index;
            for (int i = 0; i < _navButtons.Length; i++)
            {
                _navButtons[i].BackColor = (i == index) ? Color.FromArgb(60, 64, 70) : BgSidebar;
                _navButtons[i].ForeColor = (i == index) ? Color.White : Color.FromArgb(210, 210, 210);
            }
            for (int i = 0; i < _pages.Length; i++)
                _pages[i].Visible = (i == index);
        }

        // ================= 右侧页面 =================
        private void BuildContentPages()
        {
            _contentHost = new Panel
            {
                Location = new Point(210, 50),
                Size = new Size(ClientSize.Width - 210, ClientSize.Height - 50 - 56),
                BackColor = BgWindow
            };
            Controls.Add(_contentHost);

            _pages = new Panel[_navButtons.Length];
            for (int i = 0; i < _pages.Length; i++)
            {
                _pages[i] = new Panel
                {
                    Dock = DockStyle.Fill,
                    BackColor = BgWindow,
                    Visible = false
                };
                _contentHost.Controls.Add(_pages[i]);
            }

            BuildHomePage(_pages[0]);
            BuildWallpaperPage(_pages[1]);
            BuildSystemPage(_pages[2]);
            BuildNetworkPage(_pages[3]);
            BuildPasswordPage(_pages[4]);
        }

        // -------- 0. 主页 --------
        private void BuildHomePage(Panel page)
        {
            Label title = new Label
            {
                Text = "主页",
                ForeColor = TextMain,
                Font = new Font("Microsoft YaHei", 20f),
                Location = new Point(28, 18),
                AutoSize = true
            };
            page.Controls.Add(title);

            // 设备卡片
            Panel deviceCard = new Panel
            {
                Location = new Point(28, 78),
                Size = new Size(620, 110),
                BackColor = BgWindow
            };
            page.Controls.Add(deviceCard);

            Panel iconBox = new Panel
            {
                Location = new Point(0, 10),
                Size = new Size(96, 74),
                BackColor = Color.FromArgb(15, 40, 75)
            };
            iconBox.Paint += (s, e) =>
            {
                TextRenderer.DrawText(e.Graphics, "🛡️", new Font("Segoe UI Emoji", 28f),
                    new Rectangle(0, 0, iconBox.Width, iconBox.Height), Color.DeepSkyBlue,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
            deviceCard.Controls.Add(iconBox);

            Label lblPcName = new Label
            {
                Text = Environment.MachineName,
                ForeColor = TextMain,
                Font = new Font("Microsoft YaHei", 13f, FontStyle.Bold),
                Location = new Point(112, 12),
                AutoSize = true
            };
            deviceCard.Controls.Add(lblPcName);

            Label lblPcInfo = new Label
            {
                Text = "默认解锁密码 123456  |  壁纸帧率间隔 " + AppConfig.WallpaperFrameMs + " ms",
                ForeColor = TextSub,
                Location = new Point(112, 44),
                AutoSize = true
            };
            deviceCard.Controls.Add(lblPcInfo);

            Label lblPcLink = new Label
            {
                Text = "打开数据目录",
                ForeColor = Accent,
                Location = new Point(112, 70),
                AutoSize = true,
                Cursor = Cursors.Hand
            };
            lblPcLink.Click += (s, e) =>
            {
                string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ClassLock");
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                Process.Start("explorer.exe", dir);
            };
            deviceCard.Controls.Add(lblPcLink);

            // 右侧状态
            Label lblStatus = new Label
            {
                Text = "📡  警报端口 " + AppConfig.AlertPort + "\r\n● 配置已加载",
                ForeColor = Color.FromArgb(120, 210, 150),
                Location = new Point(460, 16),
                Size = new Size(160, 50),
                Font = new Font("Microsoft YaHei", 9f)
            };
            deviceCard.Controls.Add(lblStatus);

            // 推荐设置卡片
            Panel recCard = new Panel
            {
                Location = new Point(28, 206),
                Size = new Size(620, 260),
                BackColor = BgCard
            };
            page.Controls.Add(recCard);

            Label lblRec = new Label
            {
                Text = "推荐设置\r\n最近使用的和常用的设置",
                ForeColor = TextMain,
                Location = new Point(20, 16),
                Size = new Size(300, 52),
                Font = new Font("Microsoft YaHei", 10f)
            };
            recCard.Controls.Add(lblRec);

            AddRecRow(recCard, 82, "🖼", "壁纸与帧率", "配置静态/动态壁纸文件夹与刷新间隔", 1);
            AddRecRow(recCard, 134, "⌨", "快捷键拦截", "屏蔽 Win / Alt+Tab / Alt+F4 / PrintScreen", 2);
            AddRecRow(recCard, 186, "🔒", "密码与后门", "修改解锁密码、重置默认密码", 4);
        }

        private void AddRecRow(Panel parent, int y, string icon, string title, string desc, int targetPage)
        {
            Panel row = new Panel
            {
                Location = new Point(1, y),
                Size = new Size(parent.Width - 2, 50),
                BackColor = Color.FromArgb(52, 52, 52),
                Cursor = Cursors.Hand
            };
            Label lblIcon = new Label
            {
                Text = icon,
                ForeColor = TextMain,
                Location = new Point(18, 13),
                AutoSize = true,
                Font = new Font("Segoe UI Emoji", 12f),
                BackColor = Color.Transparent
            };
            Label lblTitle = new Label
            {
                Text = title,
                ForeColor = TextMain,
                Location = new Point(62, 6),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            Label lblDesc = new Label
            {
                Text = desc,
                ForeColor = TextSub,
                Location = new Point(62, 26),
                AutoSize = true,
                Font = new Font("Microsoft YaHei", 8.5f),
                BackColor = Color.Transparent
            };
            Label lblArrow = new Label
            {
                Text = "›",
                ForeColor = TextSub,
                Location = new Point(parent.Width - 35, 10),
                AutoSize = true,
                Font = new Font("Microsoft YaHei", 16f),
                BackColor = Color.Transparent
            };

            EventHandler click = (s, e) => SwitchPage(targetPage);
            row.Click += click;
            lblIcon.Click += click;
            lblTitle.Click += click;
            lblDesc.Click += click;
            lblArrow.Click += click;

            row.MouseEnter += (s, e) => row.BackColor = BgCardHover;
            row.MouseLeave += (s, e) => row.BackColor = Color.FromArgb(52, 52, 52);

            row.Controls.AddRange(new Control[] { lblIcon, lblTitle, lblDesc, lblArrow });
            parent.Controls.Add(row);
        }

        // -------- 1. 壁纸 --------
        private void BuildWallpaperPage(Panel page)
        {
            AddPageTitle(page, "个性化（壁纸）");

            Panel card = AddCard(page, 80, 380);
            AddFieldLabel(card, 20, 18, "动态壁纸帧间隔 (ms)：");
            _nudFrameMs = new NumericUpDown
            {
                Location = new Point(230, 16),
                Size = new Size(100, 28),
                Minimum = 30,
                Maximum = 2000,
                Value = Math.Max(30, Math.Min(2000, AppConfig.WallpaperFrameMs))
            };
            card.Controls.Add(_nudFrameMs);
            Label lblTip = new Label
            {
                Text = "160ms ≈ 6 FPS（护核显）；33ms ≈ 30 FPS（更流畅）",
                ForeColor = TextSub,
                Location = new Point(345, 20),
                AutoSize = true,
                Font = new Font("Microsoft YaHei", 8.5f)
            };
            card.Controls.Add(lblTip);

            Button btnOpenWall = new Button
            {
                Text = "打开壁纸根目录",
                Location = new Point(20, 70),
                Size = new Size(180, 38),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(60, 64, 74),
                ForeColor = Color.White
            };
            btnOpenWall.FlatAppearance.BorderSize = 0;
            btnOpenWall.Click += (s, e) =>
            {
                string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ClassLock", "Wallpapers");
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                Process.Start("explorer.exe", dir);
            };
            card.Controls.Add(btnOpenWall);

            Button btnOpenDyn = new Button
            {
                Text = "打开动态壁纸文件夹",
                Location = new Point(220, 70),
                Size = new Size(200, 38),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(60, 64, 74),
                ForeColor = Color.White
            };
            btnOpenDyn.FlatAppearance.BorderSize = 0;
            btnOpenDyn.Click += (s, e) =>
            {
                string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ClassLock", "Wallpapers", "Dynamic");
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                Process.Start("explorer.exe", dir);
            };
            card.Controls.Add(btnOpenDyn);

            Label lblHelp = new Label
            {
                Text = "说明：\r\n" +
                       "• 根目录放 .jpg / .png，锁屏每次随机抽一张。\r\n" +
                       "• Dynamic 文件夹放 .gif 或多张序列图片（按文件名排序轮播）。\r\n" +
                       "• 原生 GDI+ 不直接解码 MP4；如要视频背景需改用 WMP/WebView2。",
                ForeColor = TextSub,
                Location = new Point(20, 130),
                Size = new Size(560, 100),
                Font = new Font("Microsoft YaHei", 9f)
            };
            card.Controls.Add(lblHelp);
        }

        // -------- 2. 系统与快捷键 --------
        private void BuildSystemPage(Panel page)
        {
            AddPageTitle(page, "系统与快捷键拦截");

            Panel card = AddCard(page, 80, 420);

            AddFieldLabel(card, 20, 20, "锁屏置顶抢焦点间隔 (ms)：");
            _nudTopMost = new NumericUpDown
            {
                Location = new Point(260, 18),
                Size = new Size(110, 28),
                Minimum = 500,
                Maximum = 10000,
                Increment = 500,
                Value = Math.Max(500, Math.Min(10000, AppConfig.TopMostInterval))
            };
            card.Controls.Add(_nudTopMost);

            AddFieldLabel(card, 20, 65, "断网检测间隔 (ms)：");
            _nudNetInterval = new NumericUpDown
            {
                Location = new Point(260, 63),
                Size = new Size(110, 28),
                Minimum = 500,
                Maximum = 10000,
                Increment = 500,
                Value = Math.Max(500, Math.Min(10000, AppConfig.NetworkInterval))
            };
            card.Controls.Add(_nudNetInterval);

            _chkWin = AddCheck(card, 20, 115, "屏蔽 Win 键（左/右）", AppConfig.BlockWinKey);
            _chkAltTab = AddCheck(card, 20, 155, "屏蔽 Alt + Tab", AppConfig.BlockAltTab);
            _chkAltF4 = AddCheck(card, 20, 195, "屏蔽 Alt + F4 / Alt + Esc", AppConfig.BlockAltF4);
            _chkPrint = AddCheck(card, 20, 235, "屏蔽 PrintScreen / 菜单键", AppConfig.BlockPrintScreen);

            Label lblWarn = new Label
            {
                Text = "注意：Ctrl + Alt + Del 为系统安全序列，普通程序无法拦截。\r\n" +
                       "另外 LockForm 内置了 Ctrl+Shift+Q 强杀进程逃生热键（代码里保留）。",
                ForeColor = Color.FromArgb(220, 180, 100),
                Location = new Point(20, 285),
                Size = new Size(560, 60),
                Font = new Font("Microsoft YaHei", 8.8f)
            };
            card.Controls.Add(lblWarn);
        }

        // -------- 3. 网络与警报 --------
        private void BuildNetworkPage(Panel page)
        {
            AddPageTitle(page, "网络与局域网警报");

            Panel card = AddCard(page, 80, 330);

            AddFieldLabel(card, 20, 22, "警报广播端口（UDP）：");
            _nudAlertPort = new NumericUpDown
            {
                Location = new Point(250, 20),
                Size = new Size(110, 28),
                Minimum = 1024,
                Maximum = 65535,
                Value = Math.Max(1024, Math.Min(65535, AppConfig.AlertPort))
            };
            card.Controls.Add(_nudAlertPort);

            AddFieldLabel(card, 20, 68, "聊天端口（预留）：");
            _nudChatPort = new NumericUpDown
            {
                Location = new Point(250, 66),
                Size = new Size(110, 28),
                Minimum = 1024,
                Maximum = 65535,
                Value = Math.Max(1024, Math.Min(65535, AppConfig.ChatPort))
            };
            card.Controls.Add(_nudChatPort);

            Button btnTest = new Button
            {
                Text = "发送测试警报（当前填写端口）",
                Location = new Point(20, 115),
                Size = new Size(260, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(80, 120, 180),
                ForeColor = Color.White
            };
            btnTest.FlatAppearance.BorderSize = 0;
            btnTest.Click += (s, e) =>
            {
                AppConfig.AlertPort = (int)_nudAlertPort.Value;
                NetworkHelper.SendLanAlert("【测试警报】来自 " + Environment.MachineName + " 设置界面的连通性测试");
                _lblSaveStatus.Text = "测试广播已发往端口 " + AppConfig.AlertPort;
            };
            card.Controls.Add(btnTest);

            Label lblNetTip = new Label
            {
                Text = "• 监控端 Server 默认监听 8888；老师端 TeacherHelp 也发往 8888。\r\n" +
                       "• 若修改端口，请同步修改 Server / TeacherHelp 里的端口号。\r\n" +
                       "• 若广播不到，检查 Windows 防火墙是否放行 UDP 入站，或多网卡环境。",
                ForeColor = TextSub,
                Location = new Point(20, 175),
                Size = new Size(560, 85),
                Font = new Font("Microsoft YaHei", 9f)
            };
            card.Controls.Add(lblNetTip);
        }

        // -------- 4. 密码与安全 --------
        private void BuildPasswordPage(Panel page)
        {
            AddPageTitle(page, "密码与安全");

            Panel card = AddCard(page, 80, 320);

            Button btnChangePwd = new Button
            {
                Text = "修改解锁密码…",
                Location = new Point(20, 24),
                Size = new Size(220, 44),
                FlatStyle = FlatStyle.Flat,
                BackColor = Accent,
                ForeColor = Color.White,
                Font = new Font("Microsoft YaHei", 10.5f, FontStyle.Bold)
            };
            btnChangePwd.FlatAppearance.BorderSize = 0;
            btnChangePwd.Click += (s, e) =>
            {
                using (var dlg = new SetPasswordForm())
                    dlg.ShowDialog(this);
            };
            card.Controls.Add(btnChangePwd);

            Button btnResetPwd = new Button
            {
                Text = "重置为默认密码（123456）",
                Location = new Point(260, 24),
                Size = new Size(240, 44),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(60, 64, 74),
                ForeColor = Color.White
            };
            btnResetPwd.FlatAppearance.BorderSize = 0;
            btnResetPwd.Click += (s, e) =>
            {
                if (MessageBox.Show(this, "确定要把解锁密码重置为 123456 吗？", "确认",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    PasswordStore.SetPassword("123456");
                    _lblSaveStatus.Text = "解锁密码已重置为 123456";
                }
            };
            card.Controls.Add(btnResetPwd);

            Label lblSec = new Label
            {
                Text = "密码存储：SHA256 哈希 → %AppData%\\ClassLock\\pwd.dat\r\n" +
                       "后门按钮 🐛：锁屏时启动同目录 ForceSetPassword.exe（可强制改密/删哈希）。\r\n" +
                       "输错密码时会通过 UDP 广播警报给电教委员监控中心。",
                ForeColor = TextSub,
                Location = new Point(20, 96),
                Size = new Size(580, 90),
                Font = new Font("Microsoft YaHei", 9f)
            };
            card.Controls.Add(lblSec);
        }

        // ================= 底部操作栏 =================
        private void BuildBottomBar()
        {
            Panel bottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 56,
                BackColor = Color.FromArgb(38, 38, 38)
            };
            Controls.Add(bottom);

            _lblSaveStatus = new Label
            {
                Text = "配置路径：" + AppConfig.ConfigPath,
                ForeColor = TextSub,
                Location = new Point(20, 18),
                AutoSize = true,
                Font = new Font("Microsoft YaHei", 8.5f)
            };
            bottom.Controls.Add(_lblSaveStatus);

            Button btnReset = new Button
            {
                Text = "恢复默认",
                Location = new Point(ClientSize.Width - 350, 10),
                Size = new Size(100, 36),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(60, 64, 74),
                ForeColor = Color.White
            };
            btnReset.FlatAppearance.BorderSize = 0;
            btnReset.Click += (s, e) =>
            {
                AppConfig.Reset();
                LoadUiFromConfig();
                _lblSaveStatus.Text = "已恢复默认值（尚未保存）";
            };
            bottom.Controls.Add(btnReset);

            Button btnSave = new Button
            {
                Text = "保存设置",
                Location = new Point(ClientSize.Width - 235, 10),
                Size = new Size(110, 36),
                FlatStyle = FlatStyle.Flat,
                BackColor = Accent,
                ForeColor = Color.White
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += (s, e) =>
            {
                ReadUiToConfig();
                AppConfig.Save();
                _lblSaveStatus.Text = "已保存：" + DateTime.Now.ToString("HH:mm:ss");
                MessageBox.Show(this, "设置已保存！重启锁屏或主程序后完全生效。", "ClassLock",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            bottom.Controls.Add(btnSave);

            Button btnClose = new Button
            {
                Text = "关闭",
                Location = new Point(ClientSize.Width - 115, 10),
                Size = new Size(90, 36),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(60, 64, 74),
                ForeColor = Color.White
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => Close();
            bottom.Controls.Add(btnClose);
        }

        private void LoadUiFromConfig()
        {
            _nudFrameMs.Value = Math.Max(_nudFrameMs.Minimum, Math.Min(_nudFrameMs.Maximum, AppConfig.WallpaperFrameMs));
            _nudTopMost.Value = Math.Max(_nudTopMost.Minimum, Math.Min(_nudTopMost.Maximum, AppConfig.TopMostInterval));
            _nudNetInterval.Value = Math.Max(_nudNetInterval.Minimum, Math.Min(_nudNetInterval.Maximum, AppConfig.NetworkInterval));
            _nudAlertPort.Value = Math.Max(_nudAlertPort.Minimum, Math.Min(_nudAlertPort.Maximum, AppConfig.AlertPort));
            _nudChatPort.Value = Math.Max(_nudChatPort.Minimum, Math.Min(_nudChatPort.Maximum, AppConfig.ChatPort));

            _chkWin.Checked = AppConfig.BlockWinKey;
            _chkAltTab.Checked = AppConfig.BlockAltTab;
            _chkAltF4.Checked = AppConfig.BlockAltF4;
            _chkPrint.Checked = AppConfig.BlockPrintScreen;
        }

        private void ReadUiToConfig()
        {
            AppConfig.WallpaperFrameMs = (int)_nudFrameMs.Value;
            AppConfig.TopMostInterval = (int)_nudTopMost.Value;
            AppConfig.NetworkInterval = (int)_nudNetInterval.Value;
            AppConfig.AlertPort = (int)_nudAlertPort.Value;
            AppConfig.ChatPort = (int)_nudChatPort.Value;

            AppConfig.BlockWinKey = _chkWin.Checked;
            AppConfig.BlockAltTab = _chkAltTab.Checked;
            AppConfig.BlockAltF4 = _chkAltF4.Checked;
            AppConfig.BlockPrintScreen = _chkPrint.Checked;
        }

        // ================= UI 小工具 =================
        private void AddPageTitle(Panel page, string text)
        {
            page.Controls.Add(new Label
            {
                Text = text,
                ForeColor = TextMain,
                Font = new Font("Microsoft YaHei", 18f, FontStyle.Bold),
                Location = new Point(28, 20),
                AutoSize = true
            });
        }

        private Panel AddCard(Panel page, int y, int height)
        {
            Panel card = new Panel
            {
                Location = new Point(28, y),
                Size = new Size(620, height),
                BackColor = BgCard
            };
            page.Controls.Add(card);
            return card;
        }

        private void AddFieldLabel(Panel parent, int x, int y, string text)
        {
            parent.Controls.Add(new Label
            {
                Text = text,
                ForeColor = TextMain,
                Location = new Point(x, y),
                AutoSize = true
            });
        }

        private CheckBox AddCheck(Panel parent, int x, int y, string text, bool isChecked)
        {
            CheckBox cb = new CheckBox
            {
                Text = text,
                Checked = isChecked,
                Location = new Point(x, y),
                AutoSize = true,
                ForeColor = TextMain
            };
            parent.Controls.Add(cb);
            return cb;
        }
    }
}