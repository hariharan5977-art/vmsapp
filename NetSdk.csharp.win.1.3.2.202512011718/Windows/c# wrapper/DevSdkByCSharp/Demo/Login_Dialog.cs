using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevSdkByCS;
using System.Runtime.InteropServices;
using System.Net;

namespace Demo
{
    public partial class Login_Dialog : Form
    {
        public static string m_username;
        public static string m_password;
        public static string m_ip;
        public static ushort m_port;
        private Random random = new Random();
        string m_strDeviceSN;
        NET_SDK_CONNECT_TYPE m_eConnectType;
        static int userId = 0;
        static NET_SDK_DEVICEINFO oNET_SDK_DEVICEINFO = new NET_SDK_DEVICEINFO();
        public Login_Dialog()
        {
            InitializeComponent();
            tb_UserName.Text = Properties.Settings.Default.userName;
            tb_Psw.Text = Properties.Settings.Default.psw;
            tb_IP.Text = Properties.Settings.Default.deviceIP;
            tb_Port.Text = Properties.Settings.Default.port;
        }
        //public Login_Dialog(string ip,string port)
        //{
        //    InitializeComponent();
        //    tb_UserName.Text = Properties.Settings.Default.userName;
        //    tb_Psw.Text = Properties.Settings.Default.psw;
        //    tb_IP.Text = ip;
        //    tb_Port.Text = port;
        //}
        private void radioButton1_Click(object sender, EventArgs e)
        {
            tb_IP.Visible = true;
            tb_Domain.Visible = false;
            tb_P2P.Visible = false;
            tb_Port.Text = "6036";
            tb_Sn.Enabled = false;
            label5.Text = "IP";
        }

        private void radioButton2_Click(object sender, EventArgs e)
        {
            tb_IP.Visible = false;
            tb_Domain.Visible = true;
            tb_P2P.Visible = false;
            tb_Port.Text = "6036";
            tb_Sn.Enabled = false;
            label5.Text = "Domain";
        }

        private void radioButton3_Click(object sender, EventArgs e)
        {
            tb_IP.Visible = false;
            tb_Domain.Visible = false;
            tb_P2P.Visible = true;
            tb_Port.Text = "40002";
            tb_Sn.Enabled = true;
            label5.Text = "Server";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (Program.live_Dialog_Showed)
            {
                this.Hide();
                return;
            }
            SaveParameter();
            Environment.Exit(0);
        }

        private void Login_Dialog_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (Program.live_Dialog_Showed)
            {
                this.Hide();
                return;
            }
            SaveParameter();
            Environment.Exit(0);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                m_eConnectType = NET_SDK_CONNECT_TYPE.NET_SDK_CONNECT_TCP;
            }
            else if (radioButton2.Checked)
            {
                m_eConnectType = NET_SDK_CONNECT_TYPE.NET_SDK_CONNECT_TCP;
            }
            else if (radioButton3.Checked)
            {
                m_eConnectType = NET_SDK_CONNECT_TYPE.NET_SDK_CONNECT_NAT;
            }
            else if (radioButton4.Checked)
            {
                m_eConnectType = NET_SDK_CONNECT_TYPE.NET_SDK_CONNECT_NAT20;
            }
            SaveParameter();
            GetDlgItemText();
            Login();
        }
        private void Login()
        {
            if (Program.live_Dialog_Showed)
            {
                if (m_eConnectType == NET_SDK_CONNECT_TYPE.NET_SDK_CONNECT_TCP)
                {
                    userId = DevSdkHelper.NET_SDK_Login(m_ip, m_port, m_username, m_password, ref oNET_SDK_DEVICEINFO);
                    IPAddress ip = IPAddress.Parse(m_ip);
                    oNET_SDK_DEVICEINFO.deviceIP = BitConverter.ToUInt32(ip.GetAddressBytes(), 0);
                }
                else if (m_eConnectType == NET_SDK_CONNECT_TYPE.NET_SDK_CONNECT_NAT || m_eConnectType == NET_SDK_CONNECT_TYPE.NET_SDK_CONNECT_NAT20)
                {
                    if (radioButton4.Checked)
                        DevSdkHelper.NET_SDK_SetNat2Addr(m_ip, m_port);
                    for (int i = 0; i < 10; i++)
                    {
                        if (userId < 1)
                            userId = DevSdkHelper.NET_SDK_LoginEx(m_ip, m_port, m_username, m_password, ref oNET_SDK_DEVICEINFO, m_eConnectType, m_strDeviceSN);
                        else
                            break;
                    }
                }
                if (userId < 1)
                {
                    MessageBox.Show("Login in failed! End ...");
                    return;
                }
                else
                {
                    Color color = GenerateRandomColor();
                    Program.m_deviceDic.Add(userId, oNET_SDK_DEVICEINFO);
                    Program.deviceState.Add(userId, color);

                    if (Program.live_Dialog != null)
                    {
                        if (m_eConnectType == NET_SDK_CONNECT_TYPE.NET_SDK_CONNECT_TCP)
                        {
                            Program.live_Dialog.AddDevice(userId, m_ip, oNET_SDK_DEVICEINFO);
                        }
                        else if (m_eConnectType == NET_SDK_CONNECT_TYPE.NET_SDK_CONNECT_NAT || m_eConnectType == NET_SDK_CONNECT_TYPE.NET_SDK_CONNECT_NAT20)
                        {
                            Program.live_Dialog.AddDevice(userId, m_strDeviceSN, oNET_SDK_DEVICEINFO);
                        }
                        this.Hide();
                        return;
                    }
                }
            }

            bool bResult = DevSdkHelper.NET_SDK_Init();
            DevSdkHelper.NET_SDK_SetConnectTime();
            DevSdkHelper.NET_SDK_SetReconnect();
            if (bResult)
            {
                //int size = Marshal.SizeOf(typeof(NET_SDK_DEVICEINFO));
                //IntPtr tempPtr = Marshal.AllocHGlobal(size);
                //Marshal.StructureToPtr(log, tempPtr, true);
                //userId = DevSdkHelper.NET_SDK_LoginEx(m_ip, m_port, m_username, m_password, ref oNET_SDK_DEVICEINFO, m_eConnectType, "");
                //userId = DevSdkHelper.NET_SDK_LoginEx(m_ip, m_port, m_username, m_password, ref oNET_SDK_DEVICEINFO, m_eConnectType, m_strDeviceSN);
                //oNET_SDK_DEVICEINFO.deviceIP = DevSdkHelper.IpToInt(m_ip);
                //userId = DevSdkHelper.NET_SDK_LoginEx(m_ip, m_port, m_username, m_password, tempPtr, m_eConnectType, "");
                //oNET_SDK_DEVICEINFO = (NET_SDK_DEVICEINFO)Marshal.PtrToStructure(tempPtr, typeof(NET_SDK_DEVICEINFO));
                if (m_eConnectType == NET_SDK_CONNECT_TYPE.NET_SDK_CONNECT_TCP)
                {
                    userId = DevSdkHelper.NET_SDK_Login(m_ip, m_port, m_username, m_password, ref oNET_SDK_DEVICEINFO);
                    IPAddress ip = IPAddress.Parse(m_ip);
                    oNET_SDK_DEVICEINFO.deviceIP = BitConverter.ToUInt32(ip.GetAddressBytes(), 0);
                }
                else if (m_eConnectType == NET_SDK_CONNECT_TYPE.NET_SDK_CONNECT_NAT || m_eConnectType == NET_SDK_CONNECT_TYPE.NET_SDK_CONNECT_NAT20)
                {
                    if (radioButton4.Checked)
                        DevSdkHelper.NET_SDK_SetNat2Addr(m_ip, m_port);
                    for (int i = 0; i < 10; i++)
                    {
                        if (userId < 1)
                            userId = DevSdkHelper.NET_SDK_LoginEx(m_ip, m_port, m_username, m_password, ref oNET_SDK_DEVICEINFO, m_eConnectType, m_strDeviceSN);
                        else
                            break;
                    }
                }
                if (userId < 1)
                {
                    MessageBox.Show("Login in failed! End ...");
                    return;
                }
                else
                {
                    Program.m_deviceDic.Add(userId, oNET_SDK_DEVICEINFO);
                    Color color = GenerateRandomColor();
                    Program.deviceState.Add(userId, color);
                    this.Hide();
                    Program.live_Dialog = new Live_Dialog(userId, oNET_SDK_DEVICEINFO, m_username, m_password);
                    if (m_eConnectType == NET_SDK_CONNECT_TYPE.NET_SDK_CONNECT_TCP)
                    {
                        Program.live_Dialog.AddDevice(userId, m_ip, oNET_SDK_DEVICEINFO);
                    }
                    else if (m_eConnectType == NET_SDK_CONNECT_TYPE.NET_SDK_CONNECT_NAT || m_eConnectType == NET_SDK_CONNECT_TYPE.NET_SDK_CONNECT_NAT20)
                    {
                        Program.live_Dialog.AddDevice(userId, m_strDeviceSN, oNET_SDK_DEVICEINFO);
                    }

                    Program.live_Dialog.ShowDlg();

                    if (Program.live_Dialog.DialogResult == DialogResult.OK)
                    {
                        Program.live_Dialog.Dispose();
                        Program.live_Dialog = null;
                        this.Show();
                    }
                    else
                    {
                        DevSdkHelper.NET_SDK_Cleanup();
                        Environment.Exit(0);
                    }

                }

            }

        }

        private Color GenerateRandomColor()
        {
            // 生成随机颜色（不包含白色）
            int red = random.Next(256);
            int green = random.Next(256);
            int blue = random.Next(256);

            while (red + green + blue > 600) // 如果颜色过亮，则重新生成
            {
                red = random.Next(256);
                green = random.Next(256);
                blue = random.Next(256);
            }

            return Color.FromArgb(red, green, blue);
        }

        private void GetDlgItemText()
        {
            m_username = tb_UserName.Text.Trim();
            m_password = tb_Psw.Text.Trim();
            if (m_eConnectType == NET_SDK_CONNECT_TYPE.NET_SDK_CONNECT_NAT || m_eConnectType == NET_SDK_CONNECT_TYPE.NET_SDK_CONNECT_NAT20)//如果是P2P方式
            {
                m_ip = tb_P2P.Text.Trim();
            }
            else
                m_ip = tb_IP.Text.Trim();
            string temp = tb_Port.Text.Trim();
            if (temp.Length > 0)
                m_port = Convert.ToUInt16(temp);

            else
                m_port = 0;
            m_strDeviceSN = tb_Sn.Text.Trim();
        }
        private void SaveParameter()
        {
            Properties.Settings.Default.userName = tb_UserName.Text;
            Properties.Settings.Default.psw = tb_Psw.Text;
            Properties.Settings.Default.deviceIP = tb_IP.Text;
            Properties.Settings.Default.port = tb_Port.Text;
            Properties.Settings.Default.Save();
        }

        private void radioButton4_Click(object sender, EventArgs e)
        {
            tb_IP.Visible = false;
            tb_Domain.Visible = false;
            tb_P2P.Visible = true;
            tb_Port.Text = "40002";
            tb_Sn.Enabled = true;
            label5.Text = "Server";
        }

    }
}
