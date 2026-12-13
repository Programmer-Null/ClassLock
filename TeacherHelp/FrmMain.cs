using System;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;

namespace TeacherHelp
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            // 1. 窗体基础设置 (深色高级感主题)
            this.Text = "呼叫电教委员";
            this.Size = new Size(400, 320);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(45, 50, 60);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // 2. 标题标签
            Label lblTitle = new Label();
            lblTitle.Text = "遇到问题？请点击下方按钮：";
            lblTitle.ForeColor = Color.White;
            lblTitle.Font = new Font("Microsoft YaHei", 14f, FontStyle.Bold);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(50, 30);
            this.Controls.Add(lblTitle);

            // 3. 快捷发送按钮 (PPT专用)
            Button btnPpt = new Button();
            btnPpt.Text = "急需放课件/PPT";
            btnPpt.Size = new Size(300, 50);
            btnPpt.Location = new Point(40, 80);
            btnPpt.BackColor = Color.FromArgb(80, 120, 180);
            btnPpt.ForeColor = Color.White;
            btnPpt.FlatStyle = FlatStyle.Flat;
            btnPpt.Font = new Font("Microsoft YaHei", 12f, FontStyle.Bold);
            btnPpt.FlatAppearance.BorderSize = 0;
            btnPpt.Click += new EventHandler(BtnPpt_Click);
            this.Controls.Add(btnPpt);

            // 4. 自由留言输入框
            TextBox txtMsg = new TextBox();
            txtMsg.Name = "txtMsg"; // 给个名字，方便下面调用
            txtMsg.Location = new Point(40, 150);
            txtMsg.Size = new Size(300, 30);
            txtMsg.Font = new Font("Microsoft YaHei", 12f);
            txtMsg.Text = "自定义留言...";
            txtMsg.ForeColor = Color.Gray;

            // 占位符效果 (输入时消失，清空时出现)
            txtMsg.Enter += new EventHandler(TxtMsg_Enter);
            txtMsg.Leave += new EventHandler(TxtMsg_Leave);
            this.Controls.Add(txtMsg);

            // 5. 发送自定义留言按钮
            Button btnSend = new Button();
            btnSend.Text = "发送留言";
            btnSend.Size = new Size(140, 40);
            btnSend.Location = new Point(40, 200);
            btnSend.BackColor = Color.FromArgb(60, 64, 74);
            btnSend.ForeColor = Color.White;
            btnSend.FlatStyle = FlatStyle.Flat;
            btnSend.Click += new EventHandler(BtnSend_Click);
            this.Controls.Add(btnSend);

            // 6. 关闭按钮
            Button btnClose = new Button();
            btnClose.Text = "关闭";
            btnClose.Size = new Size(140, 40);
            btnClose.Location = new Point(200, 200);
            btnClose.BackColor = Color.FromArgb(60, 64, 74);
            btnClose.ForeColor = Color.White;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Click += new EventHandler(BtnClose_Click);
            this.Controls.Add(btnClose);
        }

        // ================= 核心发送逻辑 =================
        private void SendAlert(string message)
        {
            try
            {
                UdpClient udpClient = new UdpClient();
                udpClient.EnableBroadcast = true;

                // 拼接消息头（带上电脑名字）
                string fullMsg = "【老师求助】" + Environment.MachineName + "：" + message;
                byte[] data = Encoding.UTF8.GetBytes(fullMsg);

                // 广播到 8888 端口
                IPEndPoint ipEndPoint = new IPEndPoint(IPAddress.Broadcast, 8888);
                udpClient.Send(data, data.Length, ipEndPoint);
                udpClient.Close();

                MessageBox.Show("呼叫成功！电教委员马上就到。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("网络异常，请直接联系电教委员。\n" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================= 按钮与事件绑定 =================
        private void BtnPpt_Click(object sender, EventArgs e)
        {
            SendAlert("老师急需使用电脑放课件！");
        }

        private void BtnSend_Click(object sender, EventArgs e)
        {
            // 找到名字叫 txtMsg 的控件
            TextBox txtMsg = this.Controls["txtMsg"] as TextBox;
            if (txtMsg != null)
            {
                if (txtMsg.Text != "自定义留言..." && !string.IsNullOrWhiteSpace(txtMsg.Text))
                {
                    SendAlert(txtMsg.Text);
                    // 发送后清空输入框
                    txtMsg.Text = "自定义留言...";
                    txtMsg.ForeColor = Color.Gray;
                }
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // 输入框占位符交互
        private void TxtMsg_Enter(object sender, EventArgs e)
        {
            TextBox txt = (TextBox)sender;
            if (txt.Text == "自定义留言...")
            {
                txt.Text = "";
                txt.ForeColor = Color.Black;
            }
        }

        private void TxtMsg_Leave(object sender, EventArgs e)
        {
            TextBox txt = (TextBox)sender;
            if (string.IsNullOrWhiteSpace(txt.Text))
            {
                txt.Text = "自定义留言...";
                txt.ForeColor = Color.Gray;
            }
        }
    }
}
