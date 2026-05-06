using DevSdkByCS;
using System;
using System.Windows.Forms;

namespace Demo
{
    public class DeviceTreeNode : TreeNode
    {
        // 添加额外的属性或字段
        public Int32 m_userId;
        public NET_SDK_DEVICEINFO m_deviceInfo;
        // 构造函数
        public DeviceTreeNode(Int32 userId, NET_SDK_DEVICEINFO deviceInfo) : base()
        {
            m_userId = userId;
            m_deviceInfo = deviceInfo;
        }


    }
}