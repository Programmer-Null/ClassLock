using System;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Server
{
    class Program
    {
        static NotifyIcon _notifyIcon = new NotifyIcon();

        static void Main(string[] args)
        {
            Console.Title = "电教委员监控中心 - 接收端";

            _notifyIcon.Icon = SystemIcons.Information;
            _notifyIcon.Visible = true;

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("==================================================");
            Console.WriteLine("        📡 电教委员监控中心 (UDP Server)");
            Console.WriteLine("==================================================");
            Console.ResetColor();
            Console.WriteLine("正在监听端口: 8888 ...");
            Console.WriteLine("等待接收来自教室电脑的警报...\n");

            Thread listenThread = new Thread(new ThreadStart(StartListening));
            listenThread.IsBackground = true;
            listenThread.Start();

            while (true)
            {
                Thread.Sleep(1000);
            }
        }

        private static void StartListening()
        {
            UdpClient udpServer = null;
            try
            {
                udpServer = new UdpClient(8888);
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[致命错误] 无法绑定端口 8888。可能被其他程序占用。");
                Console.WriteLine("详细信息：" + ex.Message);
                Console.ResetColor();
                return;
            }

            IPEndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);

            while (true)
            {
                try
                {
                    byte[] data = udpServer.Receive(ref remoteEP);
                    string message = Encoding.UTF8.GetString(data);
                    string time = DateTime.Now.ToString("HH:mm:ss");
                    string clientIp = remoteEP.Address.ToString().Replace("::ffff:", "");

                    // 【修复】去掉了 $ 符号，改用最原始的字符串拼接
                    Console.ForegroundColor = ConsoleColor.Gray;
                    Console.Write("[" + time + "] ");

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write("[来自 " + clientIp + "] ");

                    if (message.Contains("老师求助"))
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine(message);
                        ShowNotification("🔔 老师呼叫电教委员", message);
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine(message);
                        ShowNotification("🚨 安全警报：发现异常", message);
                    }

                    Console.ResetColor();

                    Console.Beep(1000, 200);
                    Console.Beep(1500, 200);
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("[接收异常] " + ex.Message);
                    Console.ResetColor();
                }
            }
        }

        static void ShowNotification(string title, string message)
        {
            _notifyIcon.BalloonTipTitle = title;
            _notifyIcon.BalloonTipText = message;
            _notifyIcon.BalloonTipIcon = ToolTipIcon.Warning;
            _notifyIcon.ShowBalloonTip(3000);
        }
    }
}
