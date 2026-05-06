using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevSdkByCS;

namespace Demo
{
    static class Program
    {
        public static Live_Dialog live_Dialog;
        //public static Login_Dialog login_Dialog;
        public static bool live_Dialog_Showed = false;
        public static Dictionary<int, NET_SDK_DEVICEINFO> m_deviceDic = new Dictionary<int, NET_SDK_DEVICEINFO>();//Dictionary for save device's userId
        public static Dictionary<int,Color> deviceState = new Dictionary<int,Color>();
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            //Application.Run(new DiscoverDevices());
            Application.Run(new ConnectType_Dialog());
        }
    }
}
