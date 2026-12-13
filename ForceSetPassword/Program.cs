using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace ForceSetPassword
{
    class Program
    {
        static void Main(string[] args)
        {
            string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ClassLock");

            // ==========设置颜色==========
            Console.ForegroundColor = ConsoleColor.Green;

            // ==========输出密码==========
            string hash = PasswordStore.LoadHash();

            GetHash();

            // ==========输入密码==========
            Console.WriteLine("\t\t\t1.设置密码\n\t\t\t2.删除hash文件\n\n");
            string choose = Console.ReadLine();

            try
            {
                if (Int32.Parse(choose) == 1)
                {
                    Console.Write("输入新密码：");
                    string newPwd = Console.ReadLine();
                    PasswordStore.SetPassword(newPwd);
                    GetHash();
                }
                else if (Int32.Parse(choose) == 2)
                {
                    dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ClassLock");
                    if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                    dir = Path.Combine(dir, "pwd.dat");
                    File.Delete(dir);
                    if (!File.Exists(dir))
                    {
                        Console.WriteLine("文件删除成功！");
                        Console.Beep(1000, 200);
                        Console.Beep(1500, 200);
                        Console.Beep(500, 1000);
                        Console.Beep(1000, 1000);
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                Console.Beep();
                for (int i = 0; i <= 3; i++)
                {
                    Console.Beep(1000, 200);
                    Console.Beep(1500, 200);
                }
            }
        }

        private static void GetHash()
        {
            string hash = PasswordStore.LoadHash();
            Console.WriteLine("目前密码文件哈希值：\t\"" + hash + "\"");
            if (hash != "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92")
            {
            }
            else
            {
                Console.WriteLine("当前密码：123456");
            }

            if (hash == "384fde3636e6e01e0194d2976d8f26410af3e846e573379cb1a09e2f0752d8cc") Console.WriteLine("当前密码：114514");

            if (hash == "15e2b0d3c33891ebb0f1ef609ec419420c20e320ce94c65fbc8c3312448eb225") Console.WriteLine("当前密码：123456789");

            if (hash == "af4415ec67f8b241a2eea8cc14a631fa8ea1aa04bb6f9db38b08562a60804f96") Console.WriteLine("当前密码：Xiaoming_2026_ClassLock");

            if (hash == "c368ca1081d0a564e7eb9da07ec9bb913f87ecdd64f26f5a3cbf46f424fade45") Console.WriteLine("目前密码：Abc_123!@#_Class");

            if (hash == "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855") Console.WriteLine("目前密码为空，直接回车登录即可");

            if (hash == "3f5f59b318f689917df0b233b94de6571bdc4f76afff1a44cb5d78d481d8deca") Console.WriteLine("目前密码：guanzhuSYSTEM-WIN11-MXJ!https://space.bilibili.com/3707048971733961");

            if (hash == "a2882233f31834025dc82ceb7f8a126d6eded3030c9043e6ddf3269aadb1a9d4") Console.WriteLine("目前密码：china110");

            if (hash == "8130d2871ac5a15c5b709fad66a0fd758bd35a991ee9dff4ec28a43de5bc6360") Console.WriteLine("当前密码:China110");

            if (hash == "") Console.WriteLine("密码hash值为空。");
        }
    }
}
