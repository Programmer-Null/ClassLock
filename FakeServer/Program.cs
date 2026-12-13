using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace FakeServer
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "伪造发送端 - 测试专用";
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("=====================================");
            Console.WriteLine("  伪发送端已启动（向局域网 8888 端口广播）");
            Console.WriteLine("  输入你想发送的消息，按回车发送！");
            Console.WriteLine("  输入 'exit' 退出程序。");
            Console.WriteLine("=====================================");
            Console.ResetColor();

            UdpClient udpClient = new UdpClient();
            // 开启广播权限，允许向 255.255.255.255 发送数据
            udpClient.EnableBroadcast = true;

            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("\n请输入要发送的警报内容 > ");
                Console.ResetColor();

                string input = Console.ReadLine();

                if (string.IsNullOrEmpty(input)) continue;
                if (input.ToLower() == "exit") break;

                try
                {
                    // 把字符串转换成字节数组
                    byte[] data = Encoding.UTF8.GetBytes(input);

                    // 目标地址：广播地址 + 端口 8888
                    IPEndPoint ipEndPoint = new IPEndPoint(IPAddress.Broadcast, 8888);

                    // 发送！
                    udpClient.Send(data, data.Length, ipEndPoint);

                    Console.ForegroundColor = ConsoleColor.Green;
                    // 去掉了新语法，用最原始的字符串拼接
                    Console.WriteLine("[" + DateTime.Now.ToString("HH:mm:ss") + "] 发送成功！数据已飞向局域网。");
                    Console.ResetColor();
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("发送失败：" + ex.Message);
                    Console.ResetColor();
                }
            }

            udpClient.Close();
        }
    }
}
