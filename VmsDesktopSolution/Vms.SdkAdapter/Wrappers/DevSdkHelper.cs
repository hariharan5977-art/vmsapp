using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace DevSdkByCS
{
    using System.Net;
    using POINTERHANDLE = Int64;
    #region 委托
    public delegate void EXCEPTION_CALLBACK(
        UInt32 dwType,
        Int32 lUserID,
        Int32 lHandle,
        IntPtr pUser
    );
    public delegate void LIVE_DATA_CALLBACK(
        POINTERHANDLE lLiveHandle,
        NET_SDK_FRAME_INFO frameInfo,
        IntPtr pBuffer,
        IntPtr pUser
    );
    public delegate void LIVE_DATA_CALLBACK_EX(
        POINTERHANDLE lLiveHandle,
        uint dataType,
        IntPtr pBuffer,
        uint dataLen,
        IntPtr pUser
    );
    public delegate void NET_MESSAGE_CALLBACK(
        Int32 lCommand,
        Int32 lUserID,
        IntPtr pBuf,
        UInt32 dwBufLen,
        IntPtr pUser
    );
    public delegate void NET_MESSAGE_CALLBACK_EX(
        Int32 lCommand,
        Int32 lUserID,
        IntPtr pBuf,
        UInt32 dwBufLen,
        IntPtr pUser
    );
    public delegate void ACCEPT_REGISTER_CALLBACK(
        Int32 lUserID,
        Int32 lRegisterID,
        IntPtr pDeviceInfo,
        IntPtr pUser
    );
    public delegate void DRAW_FUN_CALLBACK(POINTERHANDLE lLiveHandle, IntPtr hDC, IntPtr pUser);
    public delegate void BACKUP_DATA_CALLBACK(
        POINTERHANDLE lFileHandle,
        UInt32 dataType,
        IntPtr pBuffer,
        UInt32 dataLen,
        IntPtr pUser
    );
    public delegate void SUBSCRIBE_CALLBACK(
        Int32 lUserID,
        Int32 dwCommand,
        IntPtr pBuf,
        UInt32 dwBufLen,
        IntPtr pUser
    );
    public delegate void SUBSCRIBE_CALLBACK_V2(
        Int32 lUserID,
        Int32 channelID,
        Int32 dwCommand,
        IntPtr pBuf,
        UInt32 dwBufLen,
        IntPtr pUser
    );
    public delegate void PLAY_DATA_CALLBACK(
        POINTERHANDLE lLiveHandle,
        NET_SDK_FRAME_INFO frameInfo,
        IntPtr pBuffer,
        IntPtr pUser
    );
    public delegate void PLAY_YUV_DATA_CALLBACK(
        POINTERHANDLE lLiveHandle,
        DECODE_FRAME_INFO frameInfo,
        IntPtr pUser
    );
    public delegate void TALK_DATA_CALLBACK(
        POINTERHANDLE lVoiceComHandle,
        IntPtr pRecvDataBuffer,
        int dwBufSize,
        byte byAudioFlag,
        IntPtr pUser
    );
    public delegate void YUV_DATA_CALLBACK(
        POINTERHANDLE lLiveHandle,
        DECODE_FRAME_INFO frameInfo,
        IntPtr pUser
    );
    public delegate void IPTool_SearchDataCallBack(
        IntPtr hwaddr,
        IntPtr szDevIP,
        Int32 opt,
        string szXmlData,
        IntPtr pParam,
        string szRecvFromNIC
    );

    // SDK搜索设备回调。
    public delegate void IPTool_SearchDataCallBackEx(
        IntPtr hwaddr,
        IntPtr szDevIP,
        Int32 opt,
        ref SEARCHED_DEVICE_INFO pData,
        IntPtr pParam,
        string szRecvFromNIC
    );

    // 未注册设备的回调。
    public delegate void ACCEPT_UNREGISTER_CALLBACK(
        Int32 lUserID,
        Int32 lRegisterID,
        ref NET_SDK_DEVICEINFO pDeviceInfo,
        IntPtr pUser
    );

    #endregion 委托

    #region 枚举定义
    public enum NET_DEVICE_STATUS
    {

        NET_DEVICE_STATUS_CONNECTED,  // 设备连接状态
        NET_DEVICE_STATUS_DISCONNECT, // 设备断开状态
    }
    public enum NET_SDK_STREAM_TYPE
    {

        NET_SDK_MAIN_STREAM = 0, // 主码流
        NET_SDK_SUB_STREAM,      // 子码流
        NET_SDK_THIRD_STREAM,    // 第三码流
        NET_SDK_FOURTH_STREAM,   // 第四码流
    }
    public enum NET_SDK_PLAYCTRL_TYPE
    {

        NET_SDK_PLAYCTRL_PAUSE,       // 暂停
        NET_SDK_PLAYCTRL_FF,          // 快进
        NET_SDK_PLAYCTRL_REW,         // 后退
        NET_SDK_PLAYCTRL_RESUME,      // 恢复
        NET_SDK_PLAYCTRL_STOP,        // 停止
        NET_SDK_PLAYCTRL_FRAME,       // 单帧播放
        NET_SDK_PLAYCTRL_NORMAL,      // 正常播放
        NET_SDK_PLAYCTRL_STARTAUDIO,  // 该控制类型及以下两个控制类型只有在SDK内部解码显示时才会起作用
        NET_SDK_PLAYCTRL_STOPAUDIO,   // 停止语音
        NET_SDK_PLAYCTRL_AUDIOVOLUME, // 调节语音音量，此时通过NET_SDK_PlayBackControl函数中的dwInValue参数实现语音调节
        NET_SDK_PLAYCTRL_SETPOS,      // 播放进度,以1970年1月1日起的秒数计算
        NET_SDK_PLAYCTRL_PREVIOUS,    // 单帧回放
    }
    public enum NET_SDK_RPB_SPEED
    {

        NET_SDK_RPB_SPEED_1_32X = 1, // 1/32倍速
        NET_SDK_RPB_SPEED_1_16X,     // 1/16倍速
        NET_SDK_RPB_SPEED_1_8X,      // 1/8倍速
        NET_SDK_RPB_SPEED_1_4X,      // 1/4倍速
        NET_SDK_RPB_SPEED_1_2X,      // 1/2倍速
        NET_SDK_RPB_SPEED_1X,        // 1倍速
        NET_SDK_RPB_SPEED_2X,        // 2倍速
        NET_SDK_RPB_SPEED_4X,        // 4倍速
        NET_SDK_RPB_SPEED_8X,        // 8倍速
        NET_SDK_RPB_SPEED_16X,       // 16倍速
        NET_SDK_RPB_SPEED_32X,       // 32倍速
    }
    public enum NET_SDK_DEVICE_MSG_TYPE
    {

        NET_SDK_ALARM,     // 设备报警消息
        NET_SDK_RECORD,    // 设备录像信息
        NET_SDK_IVM_RULE,  // 智能行为分析信息(暂时保留)
        NET_SDK_TRADEINFO, // ATM交易信息(暂时保留)
        NET_SDK_IPCCFG,    // 混合型DVR的IPC信息变更(暂时保留)
    }
    public enum NET_SDK_IVM_RULE_TYPE
    {

        NET_SDK_IVM_RULE_TYPE_VFD,         // 人脸识别报警  NET_SDK_IVM_STATUS_INFO
        NET_SDK_IVM_RULE_TYPE_AVD_SCENE,   // 视频异常诊断场景变化  NET_SDK_IVM_STATUS_INFO
        NET_SDK_IVM_RULE_TYPE_AVD_CLARITY, // 视频异常诊断视频模糊  NET_SDK_IVM_STATUS_INFO
        NET_SDK_IVM_RULE_TYPE_AVD_COLOR,   // 视频异常诊断视频偏色  NET_SDK_IVM_STATUS_INFO
    }
    public enum NET_SDK_N9000_ALARM_TYPE
    {

        NET_SDK_N9000_ALARM_TYPE_RANGE_BEGIN,              // 开始标志。
        NET_SDK_N9000_ALARM_TYPE_MOTION = 0x01,            // 移动侦测报警输入。
        NET_SDK_N9000_ALARM_TYPE_SENSOR,                   // 传感器报警输入。
        NET_SDK_N9000_ALARM_TYPE_VLOSS,                    // 视频丢失报警输入。
        NET_SDK_N9000_ALARM_TYPE_FRONT_OFFLINE,            // 前端设备掉线报警。
        NET_SDK_N9000_ALARM_TYPE_OSC,                      // 物品看护侦测报警。
        NET_SDK_N9000_ALARM_TYPE_AVD,                      // 视频异常侦测报警。
        NET_SDK_N9000_ALARM_TYPE_AVD_SCENE,                // 视频场景变化，（仅IPC）。
        NET_SDK_N9000_ALARM_TYPE_AVD_CLARITY,              // 视频模糊，（仅IPC）。
        NET_SDK_N9000_ALARM_TYPE_AVD_COLOR,                // 视频色彩变化，（仅IPC）。
        NET_SDK_N9000_ALARM_TYPE_PEA_TRIPWIRE,             // 越界侦测报警。
        NET_SDK_N9000_ALARM_TYPE_PEA_PERIMETER,            // 区域入侵侦测报警。
        NET_SDK_N9000_ALARM_TYPE_VFD,                      // 人脸侦测（目前仅IPC）。
        NET_SDK_N9000_ALARM_TYPE_CDD,                      // Crowdy density。
        NET_SDK_N9000_ALARM_TYPE_IPD,                      // people intrusion。
        NET_SDK_N9000_ALARM_TYPE_CPC,                      // people counting。
        NET_SDK_N9000_ALARM_TYPE_FACE_MATCH,               // 人脸比对报警 for nvr 9000。
        NET_SDK_N9000_ALARM_TYPE_FACE_MATCH_FOR_IPC,       // 人脸比对报警 for ipc。
        NET_SDK_N9000_ALARM_TYPE_PEA_FOR_IPC,              // 越界侦测与区域入侵侦测。
        NET_SDK_N9000_ALARM_TYPE_TRAJECT,                  // 目标跟踪轨迹(Event事件)。
        NET_SDK_N9000_ALARM_TYPE_VEHICE,                   // 车牌for ipc(Event事件)。
        NET_SDK_N9000_ALARM_TYPE_AOIENTRY,                 // 进入区域for ipc。
        NET_SDK_N9000_ALARM_TYPE_AOILEAVE,                 // 离开区域for ipc。
        NET_SDK_N9000_ALARM_TYPE_PASSLINE,                 // 过线统计。
        NET_SDK_N9000_ALARM_TYPE_TRAFFIC,                  // 流量统计（指定区域）。
        NET_SDK_N9000_ALARM_TYPE_DOOR_BELL,                // 按门铃报警 only IPC。
        NET_SDK_N9000_ALARM_TYPE_PVD,                      // 违停检测。
        NET_SDK_N9000_ALARM_TYPE_LOITER,                   // 徘徊检测。
        NET_SDK_N9000_ALARM_TYPE_ASD,                      // 音频异常。
        NET_SDK_N9000_ALARM_TYPE_EXCEPTION = 0x41,         // 异常报警。
        NET_SDK_N9000_ALARM_TYPE_IP_CONFLICT,              // IP地址冲突。
        NET_SDK_N9000_ALARM_TYPE_DISK_IO_ERROR,            // 磁盘IO错误。
        NET_SDK_N9000_ALARM_TYPE_DISK_FULL,                // 磁盘满。
        NET_SDK_N9000_ALARM_TYPE_RAID_SUBHEALTH,           // 阵列亚健康。
        NET_SDK_N9000_ALARM_TYPE_RAID_UNAVAILABLE,         // 阵列不可用。
        NET_SDK_N9000_ALARM_TYPE_ILLEIGAL_ACCESS,          // 非法访问。
        NET_SDK_N9000_ALARM_TYPE_NET_DISCONNECT,           // 网络断开。
        NET_SDK_N9000_ALARM_TYPE_NO_DISK,                  // 盘组下没有磁盘。
        NET_SDK_N9000_ALARM_TYPE_SIGNAL_SHELTER,           // 信号遮挡。
        NET_SDK_N9000_ALARM_TYPE_HDD_PULL_OUT,             // 前面板硬盘拔出。
        NET_SDK_N9000_ALARM_TYPE_ALARM_OUT = 0x51,         // 报警输出的类型，报警输出也有状态需要管理。
        NET_SDK_N9000_ALARM_TYPE_DISARM,                   // 设备撤防告警。
        NET_SDK_N9000_ALARM_TYPE_ARM,                      // 设备布防告警。
        NET_SDK_N9000_ALARM_TYPE_TEMPERATURE_ALARM = 0x61, // AI告警，温度检测。
        NET_SDK_N9000_ALARM_TYPE_FIREPOINT,                // AI告警，火点检测。
        NET_SDK_N9000_ALARM_TYPE_BINOCULARCOUNT_OVERMAN,   // AI告警，双目统计超员告警，目前仅支持IPC。
        NET_SDK_N9000_ALARM_TYPE_BINOCULARCOUNT_REVERSE,   // AI告警，双目统计反向告警，目前仅支持IPC。
        NET_SDK_N9000_ALARM_TYPE_FRONT_ONLINE,             // 前端设备上线。
        NET_SDK_N9000_ALARM_TYPE_VLOSS_OFF,                // 视频丢失报警输出关闭。
        NET_SDK_N9000_ALARM_TYPE_AVD_OFF,                  // 视频异常侦测报警输出关闭。
        NET_SDK_N9000_ALARM_TYPE_DISK_IO_ERROR_OFF,        // 磁盘IO错误报警输出关闭。
        NET_SDK_N9000_ALARM_TYPE_DISK_FULL_OFF,            // 磁盘满报警输出关闭。
        NET_SDK_N9000_ALARM_TYPE_NO_DISK_OFF,              // 盘组下没有磁盘报警输出关闭。
        NET_SDK_N9000_ALARM_TYPE_TAMPER,                   // 防拆报警，（仅IPC）。
        NET_SDK_N9000_ALARM_TYPE_DOORCONTACT_ALARM,        // 门磁报警，（仅IPC）。
        NET_SDK_N9000_ALARM_TYPE_DOORCONTACT_STATUS,       // 门磁状态报警，状态值对应NET_SDK_ALARMINFO_EX的status属性，0：未知 1：开门 2：关门，（仅IPC）。
        NET_SDK_N9000_ALARM_TYPE_DOORLOCK_STATUS,          // 门锁状态报警，状态值对应NET_SDK_ALARMINFO_EX的status属性，0：自动 1：常开 2：常闭，（仅IPC）。
        NET_SDK_N9000_ALARM_TYPE_UNLOCKING_EVENT,          // 门禁开门报警，（仅IPC）。
        NET_SDK_N9000_ALARM_TYPE_RANGE_END = 0xFF,         // 不能超过这个值，否则会出错。
    }
    public enum NET_SDK_SMART_EVENT_TYPE
    {

        NET_SDK_SMART_EVENT_TYPE_RANGE_BEGIN,        // 开始标识
        NET_SDK_SMART_EVENT_TYPE_OSC = 0x05,         // 物品看护侦测事件（仅IPC）。
        NET_SDK_SMART_EVENT_TYPE_AVD = 0x06,         // 视频异常侦测事件（仅IPC）。
        NET_SDK_SMART_EVENT_TYPE_VFD = 0x0C,         // 人脸侦测（仅IPC）。
        NET_SDK_SMART_EVENT_TYPE_CDD,                // 人群密度（仅IPC，5.x版本已经没有）。
        NET_SDK_SMART_EVENT_TYPE_IPD,                // 人员入侵（仅IPC，5.x版本已经没有）。
        NET_SDK_SMART_EVENT_TYPE_CPC,                // 人数统计（仅IPC，5.x版本已经没有）。
        NET_SDK_SMART_EVENT_TYPE_FACE_MATCH,         // 人脸比对 for NVR 9000
        NET_SDK_SMART_EVENT_TYPE_FACE_MATCH_FOR_IPC, // 人脸比对 for IPC
        NET_SDK_SMART_EVENT_TYPE_PEA_FOR_IPC = 0x12, // 越界侦测与区域入侵侦测
        NET_SDK_SMART_EVENT_TYPE_TRAJECT,            // 目标跟踪轨迹，对于IPC，不需要订阅，对于NVR，需要指定通道开启智能事件订阅。
        NET_SDK_SMART_EVENT_TYPE_VEHICLE,            // 车牌for IPC
        NET_SDK_SMART_EVENT_TYPE_AOIENTRY,           // 进入区域for IPC
        NET_SDK_SMART_EVENT_TYPE_AOILEAVE,           // 离开区域for IPC
        NET_SDK_SMART_EVENT_TYPE_PASSLINE = 0x17,    // 按越线统计目标，带有目标抓图相关信息。
        NET_SDK_SMART_EVENT_TYPE_TRAFFIC,            // 按区域统计目标，带有目标抓图相关信息。
        NET_SDK_SMART_EVENT_TYPE_PEA_TARGET,         // 越界侦测与区域入侵侦测,带有目标抓图相关信息
        NET_SDK_SMART_EVENT_TYPE_VSD,                // 视频二级结构化
        NET_SDK_SMART_EVENT_TYPE_TEMPERATURE_ALARM,  // AI告警，温度检测。
        NET_SDK_SMART_EVENT_TYPE_FIREPOINT,          // AI告警，火点检测。
        NET_SDK_SMART_EVENT_TYPE_NVR_VEHICLE,        // 车牌事件 for NVR
        NET_SDK_SMART_EVENT_TYPE_NVR_AOIENTRY,       // 进入区域 for NVR
        NET_SDK_SMART_EVENT_TYPE_NVR_AOILEAVE,       // 离开区域 for NVR
        NET_SDK_SMART_EVENT_TYPE_PVD,                // 违停检测，带抓图信息。
        NET_SDK_SMART_EVENT_TYPE_LOITER,             // 徘徊检测，带抓图信息。
        NET_SDK_SMART_EVENT_TYPE_ASD,                // 声音异常，会持续返回设备检测到的声音信息，是否触发报警需自行判断（IPC没有背景音）。
        NET_SDK_SMART_EVENT_TYPE_VFD_MATCH_FAILED,   // 人脸比对失败。
        NET_SDK_SMART_EVENT_TYPE_BINOCULARCOUNT,     // 双目人数统计。
        NET_SDK_SMART_EVENT_TYPE_FALLING,            // 高空抛物。
        NET_SDK_SMART_EVENT_TYPE_TRIPWIRE,           // 周界防范，跨界侦测，带有目标抓图相关信息。
        NET_SDK_SMART_EVENT_TYPE_HEATMAP,            // 热力图。
        NET_SDK_SMART_EVENT_TYPE_THERMAL_PEA,        // 热成像区域入侵，带有目标抓图相关信息，（目前仅支持IPC）。
        NET_SDK_SMART_EVENT_TYPE_THERMAL_AOIENTRY,   // 热成像通道进入区域，带有目标抓图相关信息，（目前仅支持IPC）。
        NET_SDK_SMART_EVENT_TYPE_THERMAL_AOILEAVE,   // 热成像通道离开区域，带有目标抓图相关信息，（目前仅支持IPC）。
    }
    public enum NET_SDK_DISK_STATUS
    {

        NET_SDK_DISK_NORMAL,     // 正常
        NET_SDK_DISK_NO_FORMAT,  // 未格式化
        NET_SDK_DISK_FORMATTING, // 正在格式化
        NET_SDK_DISK_EXCEPTION,  // 异常
    }
    public enum NET_SDK_DISK_PROPERTY
    {

        NET_SDK_DISK_READ_WRITE = 0, // 可正常读写
        NET_SDK_DISK_ONLY_READ,      // 只能读，不能写
        NET_SDK_DISK_REDUNDANCY      // 冗余
    }
    public enum NET_SDK_CONNECT_TYPE
    {

        NET_SDK_CONNECT_TCP = 0,   // TCP方式登陆
        NET_SDK_CONNECT_NAT = 1,   // NAT方式登陆
        NET_SDK_CONNECT_NAT20 = 2, // NAT2方式登陆
        NET_SDK_CONNECT_END        // 结束标识
    }
    public enum NET_SDK_CAMERA_TYPE
    {

        NET_SDK_NOT_SUPPORT_PTZ = 0,  // 不支持云台的枪机
        NET_SDK_DOME_SUPPORT_PTZ = 1, // 支持云台的枪机
        NET_SDK_SUPPORT_PTZ = 2,      // 支持云台的球机
        NET_SDK_PTZ_END               // 结束标识
    }
    public enum NET_SDK_EXCEPTION_TYPE
    {

        NETWORK_DISCONNECT = 0, // 设备下线
        NETWORK_RECONNECT,      // 设备上线
        NETWORK_CH_DISCONNECT,  // 通道掉线
        NETWORK_CH_RECONNECT,   // 通道上线
    }
    public enum NET_SDK_DEVICE_TYPE
    {

        NET_SDK_DVR,      // DVR
        NET_SDK_DVS,      // DVS
        NET_SDK_IPCAMERA, // IPC
        NET_SDK_NVR,      // NVR
        NET_SDK_SUPERDVR, // super DVR
        NET_SDK_DECODER,  // 解码器
        NET_SDK_N_DVR,    // N9000的DVR
    }
    public enum NET_SDK_DEVICE_FIRMWARE_TYPE
    {

        NET_SDK_DEVICE_FIRMWARE_V3,      // V3
        NET_SDK_DEVICE_FIRMWARE_IPC,     // IPC
        NET_SDK_DEVICE_FIRMWARE_NVMS_V1, // nvms v1
        NET_SDK_DEVICE_FIRMWARE_OTHER,   // 其他
    }
    public enum IMAGE_EVENT_TYPE
    {

        IMAGE_TYPE_ALARM,  // 报警抓图
        IMAGE_TYPE_MANUAL, // 手动抓图
    }
    public enum IMAGE_SORT_TYPE
    {

        IMAGE_SORT_ASC,  // 升序
        IMAGE_SORT_DESC, // 降序
    }
    public enum IMAGE_MODE
    {

        IMAGE_MODE_JPG, // jpg
        IMAGE_MODE_PNG, // png
        IMAGE_MODE_BMP, // bmp
    }
    public enum CHANNEL_TYPE
    {

        E_NULL_CHL_TYPE,     // 空通道
        E_DIGITAL_CHL_TYPE,  // 数字通道
        E_ANALOG_CHL_TYPE,   // 模拟通道
        E_ALARMOUT_CHL_TYPE, // 报警输出通道
        E_SENSOR_CHL_TYPE,   // 传感器通道
    }
    public enum IVM_RULE_CONFIG_TYPE
    {

        IVM_RULE_VFD_CONFIG,          // 人脸识别配置
        IVM_RULE_VFD_TRIGGER_CONFIG,  // 人脸识别联动配置
        IVM_RULE_VFD_SCHEDULE_CONFIG, // 人脸识别排程
        IVM_RULE_AVD_CONFIG,          // 异常视频配置
    }
    public enum NET_DVR_BACKUP_DATA_TYPE
    {

        NET_DVR_BACKUP_DATA_TYPE_DVR,  // 私有格式
        NET_DVR_BACKUP_DATA_TYPE_AVI,  // AVI格式
        NET_DVR_BACKUP_DATA_TYPE_NULL, // 空
    }
    public enum NET_DVR_BACKUP_STATUS
    {

        NET_DVR_BACKUP_STOP, // 备份停止
        NET_DVR_BACKUP_END,  // 备份结束
    }
    public enum NET_SDK_FACE_INFO_GROUP_PROPERTY_TYPE
    {

        NET_SDK_FACE_INFO_GROUP_PROPERTY_ALLOW,   // 允许
        NET_SDK_FACE_INFO_GROUP_PROPERTY_REJECT,  // 拒绝
        NET_SDK_FACE_INFO_GROUP_PROPERTY_LIMITED, // 限制
    }
    public enum NET_SDK_SEARCH_IMAGE_BY_IMAGE_TYPE
    {

        SEARCH_IMAGE_BY_FACE_FEATURES,       // 通过人脸特征搜索
        SEARCH_IMAGE_BY_FACE_IMAGES,         // 通过人脸图片搜索
        SEARCH_IMAGE_BY_FACE_FEATURE_GROUPS, // 通过人脸特征分组搜索
        SEARCH_IMAGE_BY_RECONGNIZED_FILTER,  // 通过与指定人脸特征分组比对是否识别进行过滤
        SEARCH_IMAGE_BY_FACE_IMAGE_DATA,     // 通过图片数据进行搜索
    }
    public enum NET_SDK_SEARCH_IMAGE_BY_IMAGE_TYPE_V2
    {

        SEARCH_IMAGE_BY_IMAGE, // 通过人脸图片搜索
        SEARCH_IMAGE_BY_EVENT, // 通过事件搜索
    }
    public enum NET_SDK_SEARCH_IMAGE_BY_EVENT_TYPE_V2
    {

        BY_ALL,          // 搜索“所有”。
        BY_WHITELIST,    // 搜索“常规”。
        BY_STRANGERLIST, // 搜索“陌生人”。
        BY_BLACKLIST,    // 搜索“黑名单”。
    }
    public enum NET_SDK_TIMEQUANTUM_TYPE
    {

        ONE_DAY,    // 一天
        ONE_WEEK,   // 一周
        ONE_MONTH,  // 一个月
        ONE_SEASON, // 一个季度
    }
    public enum NET_SDK_FACE_MATCH_OPERATE_TYPE
    {

        NET_SDK_GET_FACE_MATCH_SUPPORT = 0x01, // 是否支持人脸比对
        NET_SDK_GET_FACE_INFO_GROUP_LIST,      // 获取目标组list
        NET_SDK_ADD_FACE_INFO_GROUP,           // 增加目标组
        NET_SDK_SET_FACE_INFO_GROUP,           // 编辑目标组
        NET_SDK_DEL_FACE_INFO_GROUP,           // 删除目标组
        NET_SDK_GET_FACE_INFO_LIST,            // 获取目标list
        NET_SDK_ADD_FACE_INFO,                 // 增加目标
        NET_SDK_SET_FACE_INFO,                 // 编辑目标
        NET_SDK_DEL_FACE_INFO,                 // 删除目标
        NET_SDK_GET_FACE_MATCH_ALARM,          // 获取比对报警联动
        NET_SDK_SET_FACE_MATCH_ALARM,          // 设置比对报警联动
        NET_SDK_GET_FACE_INFO_IMG,             // 获取目标图片数据
        NET_SDK_SEARCH_IMAGE_BY_IMG,           // 以图搜图
        NET_SDK_SEARCH_CH_SNAP_FACE_IMG_LIST,  // 查询通道人脸
        NET_SDK_SEARCH_CH_SNAP_FACE_IMG,       // 查询通道人脸图片数据
        NET_SDK_ADD_FACE_IPC,                  // IPC添加人脸
        NET_SDK_DEL_FACE_IPC,                  // IPC删除人脸
        NET_SDK_EDIT_FACE_IPC,                 // IPC编辑人脸
        NET_SDK_GET_FACE_IPC_LIST,             // IPC获取人脸列表
        NET_SDK_COPY_FACE_INFO,                // IPC复制人脸信息
        NET_SDK_SEARCH_IMAGE_BY_IMG_V2,        // 以图搜图V2
        NET_SDK_SEARCH_SMART_TARGET_LIST,      // 搜索目标列表
        NET_SDK_SEARCH_SMART_TARGET_IMG,       // 搜索目标图片
        NET_SDK_GET_FACE_IMG_STATISTIC_V2,     // 获取人脸图片数据统计v2
        NET_SDK_GET_FACE_INFO,                 // 获取人脸信息
    }
    public enum UPGRADE_FILE_TYPE
    {

        SOFTWARE = 0, // 软件
        KERNEL,       // kernel
        UBOOT,        // uboot
        AILIB,        // Ai lib
    }
    public enum USB_BACKUP_STATUS
    {

        ONGOING = 0, // 正在备份
        COMPLETE,    // 备份完成
    }
    public enum USB_BACKUP_FORMAT
    {

        AVI = 0, // avi
        PRIVATE, // 私有格式
    }
    public enum NET_SDK_ERROR
    {

        NET_SDK_SUCCESS,                             // 没有错误
        NET_SDK_PASSWORD_ERROR,                      // 用户名或密码错误
        NET_SDK_NOENOUGH_AUTH,                       // 权限不足
        NET_SDK_NOINIT,                              // 没有初始化
        NET_SDK_CHANNEL_ERROR,                       // 通道号错误
        NET_SDK_OVER_MAXLINK,                        // 连接到设备的客户端个数超过最大
        NET_SDK_LOGIN_REFUSED,                       // SDK登陆被拒绝
        NET_SDK_VERSION_NOMATCH,                     // SDK版本不匹配
        NET_SDK_NETWORK_FAIL_CONNECT,                // 链接服务器失败
        NET_SDK_NETWORK_NOT_CONNECT,                 // 服务器未链接上
        NET_SDK_NETWORK_SEND_ERROR,                  // 向服务器发送失败
        NET_SDK_NETWORK_RECV_ERROR,                  // 从服务器接收数据失败
        NET_SDK_NETWORK_RECV_TIMEOUT,                // 从服务器接收数据超时
        NET_SDK_NETWORK_ERRORDATA,                   // 传输的数据有误
        NET_SDK_ORDER_ERROR,                         // 调用次序错误
        NET_SDK_OPER_BY_OTHER,                       // 操作方式有误
        NET_SDK_OPER_NOPERMIT,                       // 无此权限
        NET_SDK_COMMAND_TIMEOUT,                     // 命令执行超时
        NET_SDK_ERROR_SERIALPORT,                    // 串口号错误
        NET_SDK_ERROR_ALARMPORT,                     // 报警端口错误
        NET_SDK_PARAMETER_ERROR,                     // 参数错误
        NET_SDK_CHAN_EXCEPTION,                      // 服务器通道处于错误状态
        NET_SDK_NODISK,                              // 没有硬盘
        NET_SDK_ERROR_DISKNUM,                       // 硬盘号错误
        NET_SDK_DISK_FULL,                           // 服务器硬盘已满
        NET_SDK_DISK_ERROR,                          // 服务器硬盘出现错误
        NET_SDK_NOSUPPORT,                           // 服务器不支持
        NET_SDK_BUSY,                                // 服务器忙
        NET_SDK_MODIFY_FAIL,                         // 服务器修改失败
        NET_SDK_PASSWORD_FORMAT_ERROR,               // 密码格式有误
        NET_SDK_DISK_FORMATING,                      // 硬盘正在格式化，不能启动操作
        NET_SDK_DVR_NORESOURCE,                      // 设备资源不足
        NET_SDK_DVR_OPRATE_FAILED,                   // 操作失败
        NET_SDK_OPEN_HOSTSOUND_FAIL,                 // 打开PC机声音失败
        NET_SDK_DVR_VOICEOPENED,                     // 服务器语音对讲被占用
        NET_SDK_TIME_INPUTERROR,                     // 时间输入错误
        NET_SDK_NOSPECFILE,                          // 回放时服务器没有指定的文件
        NET_SDK_CREATEFILE_ERROR,                    // 创建文件出错
        NET_SDK_FILEOPENFAIL,                        // 打开文件失败
        NET_SDK_OPERNOTFINISH,                       // 上次的操作还没有完成
        NET_SDK_GETPLAYTIMEFAIL,                     // 获取当前播放的时间出错
        NET_SDK_PLAYFAIL,                            // 播放出错
        NET_SDK_FILEFORMAT_ERROR,                    // 文件格式错误
        NET_SDK_DIR_ERROR,                           // 路径错误
        NET_SDK_ALLOC_RESOURCE_ERROR,                // 资源分配错误
        NET_SDK_AUDIO_MODE_ERROR,                    // 音频模式错误
        NET_SDK_NOENOUGH_BUF,                        // 缓冲区太小
        NET_SDK_CREATESOCKET_ERROR,                  // 创建socket出错
        NET_SDK_SETSOCKET_ERROR,                     // 设置socket出错
        NET_SDK_MAX_NUM,                             // 个数达到最大
        NET_SDK_USERNOTEXIST,                        // 用户不存在
        NET_SDK_WRITEFLASHERROR,                     // 写入flash出错
        NET_SDK_UPGRADEFAIL,                         // 升级失败
        NET_SDK_CARDHAVEINIT,                        // 解码卡已经初始化过
        NET_SDK_PLAYERFAILED,                        // 调用播放库中某个函数失败
        NET_SDK_MAX_USERNUM,                         // 设备端用户数达到最大
        NET_SDK_GETLOCALIPANDMACFAIL,                // 获得客户端的IP地址或物理地址失败
        NET_SDK_NOENCODEING,                         // 该通道没有编码
        NET_SDK_IPMISMATCH,                          // IP地址不匹配
        NET_SDK_MACMISMATCH,                         // 物理地址不匹配
        NET_SDK_UPGRADELANGMISMATCH,                 // 升级文件语言不匹配
        NET_SDK_MAX_PLAYERPORT,                      // 播放器路数达到最大
        NET_SDK_NOSPACEBACKUP,                       // 备份设备中没有足够空间进行备份
        NET_SDK_NODEVICEBACKUP,                      // 没有找到指定的备份设备
        NET_SDK_PICTURE_BITS_ERROR,                  // 图像素位数不符，限24色
        NET_SDK_PICTURE_DIMENSION_ERROR,             // 图片高*宽超限， 限128*256
        NET_SDK_PICTURE_SIZ_ERROR,                   // 图片大小超限，限100K
        NET_SDK_LOADPLAYERSDKFAILED,                 // 载入当前目录下Player SDK出错
        NET_SDK_LOADPLAYERSDKPROC_ERROR,             // 找不到Player SDK中某个函数入口
        NET_SDK_LOADDSSDKFAILED,                     // 载入当前目录下DS SDK出错
        NET_SDK_LOADDSSDKPROC_ERROR,                 // 找不到DS SDK中某个函数入口
        NET_SDK_DSSDK_ERROR,                         // 调用硬解码库DS SDK中某个函数失败
        NET_SDK_VOICEMONOPOLIZE,                     // 声卡被独占
        NET_SDK_JOINMULTICASTFAILED,                 // 加入多播组失败
        NET_SDK_CREATEDIR_ERROR,                     // 建立日志文件目录失败
        NET_SDK_BINDSOCKET_ERROR,                    // 绑定套接字失败
        NET_SDK_SOCKETCLOSE_ERROR,                   // socket连接中断，此错误通常是由于连接中断或目的地不可达
        NET_SDK_USERID_ISUSING,                      // 注销时用户ID正在进行某操作
        NET_SDK_PROGRAM_EXCEPTION,                   // 程序异常
        NET_SDK_WRITEFILE_FAILED,                    // 写文件失败
        NET_SDK_FORMAT_READONLY,                     // 禁止格式化只读硬盘
        NET_SDK_WITHSAMEUSERNAME,                    // 用户配置结构中存在相同的用户名
        NET_SDK_DEVICETYPE_ERROR,                    // 导入参数时设备型号不匹配
        NET_SDK_LANGUAGE_ERROR,                      // 导入参数时语言不匹配
        NET_SDK_PARAVERSION_ERROR,                   // 导入参数时软件版本不匹配
        NET_SDK_FILE_SUCCESS,                        // 文件已经创建成功
        NET_SDK_FILE_NOFIND,                         // 找不到该文件
        NET_SDK_NOMOREFILE,                          // 没有更多的相关文件
        NET_SDK_FILE_EXCEPTION,                      // 文件异常
        NET_SDK_TRY_LATER,                           // 梢后尝试
        NET_SDK_DEVICE_OFFLINE,                      // 设备下线
        NET_SDK_CREATEJPEGSTREAM_FAIL,               // 创建JPEG流失败
        NET_SDK_USER_ERROR_NO_USER,                  // 用户不存在
        NET_SDK_USER_ERROR_USER_OR_PASSWORD_IS_NULL, // 输入用户名或者密码为空
        NET_SDK_USER_ERROR_ALREDAY_LOGIN,            // 用户已登录
        NET_SDK_USER_ERROR_SYSTEM_BUSY,              // 设备正忙
        NET_SDK_DEVICE_NOT_SUPPROT,                  // DEVICE不支持
        NET_SDK_USER_ERROR_SYSTEM_NO_READY,          // N9K设备还没有准备好 刚刚登录获取预置点巡航线list还未成功
        NET_SDK_CHANNEL_OFFLINE,                     // 预览N9K设备时通道不在线
        NET_SDK_GETREADYINFO_FAIL,                   // 获取N9K能力集失败
        NET_SDK_NORESOURCE,                          // SDK资源不足
        NET_SDK_DEVICE_QUERYSYSTEMCAPS_FAIL,         // 查询系统配置信息失败
        NET_SDK_INBUFFER_TOSMALL,                    // 输入BUF不足
        NET_SDK_NO_PASSWORD_STRENGTH,                // 密码强度错误
        NET_SDK_FILE_NOT_MATCH_PRODUCT,              // 产品型号与升级文件不匹配
        NET_SDK_FACE_PICTURE_INCONFORMITY = 107,     // 图像不符合要求
        NET_SDK_FACE_ITEM_OVER_LIMIT,                // 人员库达到上限
        NET_SDK_FACE_PICTURE_FORMAT_UNSUPPORTED,     // 图片格式不支持
        NET_SDK_FACE_PICTURE_DATA_INCORRECT,         // 图片数据不正确
        NET_SDK_FACE_EXPORT_FAIL,                    // 导出失败
        NET_SDK_FACE_IMPORT_FAIL,                    // 导入失败
        NET_SDK_FACE_VERIFY_FAIL,                    // 验证失败
        NET_SDK_FACE_PICTURE_TOO_LARGE,              // 图片大小超限制
        NET_SDK_FACE_UPDATE_FEATURE_FAIL,            // 更新特征库记录失败
        NET_SDK_FACE_ADD_FEATURE_FAIL,               // 添加特征库记录失败
        NET_SDK_FACE_SEND_PICTURE_FAIL,              // 发送图片特征提取失败
        NET_SDK_FACE_SAVE_PICTURE_FAIL,              // 保存底图失败
        NET_SDK_FACE_SAVE_INFO_FAIL,                 // 保存人员信息失败
        NET_SDK_FACE_SAVE_FEATURE_FAIL,              // 保存人员信息失败
        NET_SDK_FACE_EXIST,                          // 已存在相同人脸
        NET_SDK_FACE_UNKNOWN_OPERATE_ERROR,          // 未知特征库操作错误
        NET_SDK_FACE_NOT_UPLOAD,                     // 人脸未上传
    }
    public enum NET_SDK_SEARCH_IMAGE_SOURCE_V2
    {

        FROM_ALBUM,    // 图片来自目标库
        FROM_SNAP,     // 图片来自抓拍
        FROM_GROUP,    // 图片来自整个目标库所有目标
        FROM_EXTERNAL, // 图片来自自选图片仅支持一张，大小不能超过200KB
    }
    public enum SEARCH_DEVICE_TYPE
    {

        _SEARCH_STANDARD = 0x001, // 标准设备
        _SEARCH_ONVIF = 0x002,    // onvif设备
        _SEARCH_UPNP = 0x004,     // upnp设备
        _SEARCH_AIPSTAR = 0x008,  // AIPSTAR设备
        _SEARCH_DAHUA = 0x010,    // 大华设备
        _SEARCH_HIK = 0x020,      // 海康设备
        _SEARCH_UNIVIEW = 0x040,  // 宇视设备
        _SEARCH_YCX = 0x080,      // YCX设备
        _SEARCH_SPECO = 0x100,    // SPECO设备
        _SEARCH_ALL = 0xffff,     // 全部设备类型
    }
    public enum YLOG_LEVEL
    {

        YLOG_FATAL = 0, // 严重错误
        YLOG_ERROR = 1, // 错误
        YLOG_WARN = 2,  // 警告
        YLOG_INFO = 3,  // 信息
        YLOG_DEBUG = 4, // 调试
        YLOG_BUFF = 5,  // 码流
    }
    public enum PTZ_CMD_TYPE
    {

        PTZ_CMD_STOP = 0,           // 停止。
        PTZ_CMD_LEFT,               // 左。
        PTZ_CMD_RIGHT,              // 右。
        PTZ_CMD_UP,                 // 上。
        PTZ_CMD_DOWN,               // 下。
        PTZ_CMD_LEFT_UP,            // 左上。
        PTZ_CMD_LEFT_DOWN,          // 左下。
        PTZ_CMD_RIGHT_UP,           // 右上。
        PTZ_CMD_RIGHT_DOWN,         // 右下。
        PTZ_CMD_NEAR,               // 拉近。
        PTZ_CMD_FAR,                // 调远。
        PTZ_CMD_ZOOM_OUT,           // 缩小。
        PTZ_CMD_ZOOM_IN,            // 放大。
        PTZ_CMD_IRIS_OPEN,          // 开启光圈。
        PTZ_CMD_IRIS_CLOSE,         // 关闭光圈。
        PTZ_CMD_PRESET_SET,         // 设置预置点。
        PTZ_CMD_PRESET_GO,          // 到第几个预置点。
        PTZ_CMD_PRESET_DEL,         // 删除预置点。
        PTZ_CMD_CRUISE_CFG,         // 设置巡航线,相当于执行Enter、Set、Leave三个命令。
        PTZ_CMD_ENTER_CURISE_MODE,  // 进入巡航模式,此后可以设置巡航的预置点。
        PTZ_CMD_CRUISE_SET,         // 设置巡航线的预置点。
        PTZ_CMD_LEAVE_CURISE_MODE,  // 退出设置巡航。
        PTZ_CMD_CRUISE_RUN,         // 选择一个巡航线进行巡航。
        PTZ_CMD_CRUISE_STOP,        // 停止巡航。
        PTZ_CMD_CRUISE_DEL,         // 删除巡航线。
        PTZ_CMD_TRACK_START,        // 开始轨迹。
        PTZ_CMD_TRACK_STOP,         // 停止轨迹。
        PTZ_CMD_TRACK_START_RECORD, // 开始保存轨迹。
        PTZ_CMD_TRACK_STOP_RECORD,  // 停止保存轨迹。
        PTZ_CMD_AUTO_SCAN_START,    // 开始自动扫描。
        PTZ_CMD_AUTO_SCAN_STOP,     // 停止自动扫描。
        PTZ_CMD_RESET = 0xF0,       // 复位云台状态。
    }
    public enum PTZ_SPEED
    {

        PTZ_SPEED_1 = 1, // 速度1
        PTZ_SPEED_2 = 2, // 速度2
        PTZ_SPEED_3 = 3, // 速度3
        PTZ_SPEED_4 = 4, // 速度4
        PTZ_SPEED_5 = 5, // 速度5
        PTZ_SPEED_6 = 6, // 速度6
        PTZ_SPEED_7 = 7, // 速度7
        PTZ_SPEED_8 = 8, // 速度8
    }
    public enum DD_CONFIG_ITEM_ID
    {

        DD_CONFIG_ITEM_SYSTEM_BASE = 0x0100, // 命令开始标志。
        DD_CONFIG_ITEM_DEVICE_INFO,          // DD_DEVICE_INFO。
        DD_CONFIG_ITEM_SYSTEM_BASIC,         // DD_BASIC_CONFIG。
        DD_CONFIG_ITEM_DATE_TIME,            // DD_DATE_TIME_CONFIG。
        DD_CONFIG_ITEM_DAYLIGHT_INFO,        // DD_DAYLIGHT_INFO。
        DD_CONFIG_ITEM_SYSTEM_END,           // 命令结束标志。

        DD_CONFIG_ITEM_LIVE_BASE = 0x0200, // 命令开始标志。
        DD_CONFIG_ITEM_LIVE_MAIN_CAMERA,   // DD_LIVE_VIDEO_GROUP * VIDEO_INPUT_NUM。
        DD_CONFIG_ITEM_LIVE_SPOT_CAMERA,   // DD_LIVE_VIDEO_GROUP * VIDEO_INPUT_NUM。
        DD_CONFIG_ITEM_LIVE_AUDIO,         // DD_LIVE_AUDIO_GROUP * AUDIO_INPUT_NUM。
        DD_CONFIG_ITEM_LIVE_DISPLAY,       // DD_LIVE_DISPLAY。
        DD_CONFIG_ITEM_LIVE_END,           // 命令结束标志。

        DD_CONFIG_ITEM_CHNN_BASE = 0x0300, // 命令开始标志。
        DD_CONFIG_ITEM_CHNN_CONFIG,        // DD_CHANNEL_CONFIG * VIDEO_INPUT_NUM。
        DD_CONFIG_ITEM_VIDEO_COLOR,        // DD_VIDEO_COLOR_CONFIG * VIDEO_INPUT_NUM。
        DD_CONFIG_ITEM_VIDEO_OSD,          // DD_VIDEO_OSD_CONFIG * VIDEO_INPUT_NUM。
        DD_CONFIG_ITEM_CHNN_END,           // 命令结束标志。

        DD_CONFIG_ITEM_ENCODE_BASE = 0x0400, // 命令开始标志。
        DD_CONFIG_ITEM_ENCODE_MASK_MAJOR,    // DD_ENCODE_CONFIG_SUPPORT。
        DD_CONFIG_ITEM_ENCODE_MASK_MINOR,    // DD_ENCODE_CONFIG_SUPPORT。
        DD_CONFIG_ITEM_ENCODE_SCHEDULE,      // DD_ENCODE_CONFIG * VIDEO_INPUT_NUM。
        DD_CONFIG_ITEM_ENCODE_ALARM,         // DD_ENCODE_CONFIG * VIDEO_INPUT_NUM。
        DD_CONFIG_ITEM_ENCODE_NETWORK,       // DD_ENCODE_CONFIG * VIDEO_INPUT_NUM。
        DD_CONFIG_ITEM_ENCODE_SCHEDULE_EX,   // DD_ENCODE_CONFIG_EX * VIDEO_INPUT_NUM。
        DD_CONFIG_ITEM_ENCODE_NETWORK_EX,    // DD_ENCODE_CONFIG_EX * VIDEO_INPUT_NUM。
        DD_CONFIG_ITEM_ENCODE_END,           // 命令结束标志。

        DD_CONFIG_ITEM_RECORD_BASE = 0x0500,     // 命令开始标志。
        DD_CONFIG_ITEM_RECORD_MASK,              // DD_RECORD_CONFIG_MASK。
        DD_CONFIG_ITEM_RECORD_SETUP,             // DD_RECORD_CONFIG * VIDEO_INPUT_NUM。
        DD_CONFIG_ITEM_RECORD_SCHEDULE_SCHEDULE, // DD_WEEK_SCHEDULE * VIDEO_INPUT_NUM。
        DD_CONFIG_ITEM_RECORD_SCHEDULE_MOTION,   // DD_WEEK_SCHEDULE * VIDEO_INPUT_NUM。
        DD_CONFIG_ITEM_RECORD_SCHEDULE_SENSOR,   // DD_WEEK_SCHEDULE * VIDEO_INPUT_NUM。
        DD_CONFIG_ITEM_RECORD_END,               // 命令结束标志。

        DD_CONFIG_ITEM_NETWORK_BASE = 0x0600, // 命令开始标志。
        DD_CONFIG_ITEM_NETWORK_IP,            // DD_NETWORK_IP_CONFIG。
        DD_CONFIG_ITEM_NETWORK_ADVANCE,       // DD_NETWORK_ADVANCE_CONFIG。
        DD_CONFIG_ITEM_NETWORK_DDNS,          // DD_DDNS_CONFIG。
        DD_CONFIG_ITEM_DDNS_SERVER_INFO,      // DD_DDNS_SERVER_INFO。
        DD_CONFIG_ITEM_NETWORK_SMTP,          // DD_SMTP_CONFIG。

        DD_CONFIG_ITEM_AUTO_REPORT,      // DD_AUTO_REPORT。
        DD_CONFIG_ITEM_NETWORK_PLATFORM, // 平台ip设置。
        DD_CONFIG_ITEM_NETWORK_END,      // 命令结束标志。

        DD_CONFIG_ITEM_ACCOUNT_BASE = 0x0700, // 命令开始标志。
        DD_CONFIG_ITEM_ACCOUNT,               // DD_ACCOUNT_CONFIG * MAX_USER_NUM。
        DD_CONFIG_ITEM_ACCOUNT_END,           // 命令结束标志。

        DD_CONFIG_ITEM_SENSOR_BASE = 0x0800, // 命令开始标志。
        DD_CONFIG_ITEM_SENSOR_SETUP,         // DD_SENSOR_CONFIG * SENSOR_INPUT_NUM。
        DD_CONFIG_ITEM_SENSOR_SCHEDULE,      // DD_WEEK_SCHEDULE * SENSOR_INPUT_NUM。
        DD_CONFIG_ITEM_SENSOR_ALARM_OUT,     // DD_TRIGGER_ALARM_OUT * SENSOR_INPUT_NUM。
        DD_CONFIG_ITEM_SENSOR_TO_RECORD,     // DD_TRIGGER_RECORD * SENSOR_INPUT_NUM。
        DD_CONFIG_ITEM_SENSOR_TO_PTZ,        // (DD_TRIGGER_PTZ * VIDEO_INPUT_NUM) * SENSOR_INPUT_NUM。
        DD_CONFIG_ITEM_SENSOR_END,           // 命令结束标志。

        DD_CONFIG_ITEM_MOTION_BASE = 0x0900, // 命令开始标志。
        DD_CONFIG_ITEM_MOTION_SETUP,         // DD_MOTION_CONFIG * VIDEO_INPUT_NUM。
        DD_CONFIG_ITEM_MOTION_SCHEDULE,      // DD_WEEK_SCHEDULE * VIDEO_INPUT_NUM。
        DD_CONFIG_ITEM_MOTION_ALARM_OUT,     // DD_TRIGGER_ALARM_OUT * VIDEO_INPUT_NUM。
        DD_CONFIG_ITEM_MOTION_TO_RECORD,     // DD_TRIGGER_RECORD * VIDEO_INPUT_NUM。
        DD_CONFIG_ITEM_MOTION_TO_PTZ,        // (DD_TRIGGER_PTZ * VIDEO_INPUT_NUM) * VIDEO_INPUT_NUM。
        DD_CONFIG_ITEM_MOTION_END,           // 命令结束标志。

        DD_CONFIG_ITEM_SHELTER_BASE = 0x0a00, // 命令开始标志。
        DD_CONFIG_ITEM_SHELTER_SETUP,         // DD_MOTION_CONFIG * VIDEO_INPUT_NUM。
        DD_CONFIG_ITEM_SHELTER_SCHEDULE,      // DD_WEEK_SCHEDULE * VIDEO_INPUT_NUM。
        DD_CONFIG_ITEM_SHELTER_ALARM_OUT,     // DD_TRIGGER_ALARM_OUT * VIDEO_INPUT_NUM。
        DD_CONFIG_ITEM_SHELTER_TO_RECORD,     // DD_TRIGGER_RECORD * VIDEO_INPUT_NUM。
        DD_CONFIG_ITEM_SHELTER_TO_PTZ,        // (DD_TRIGGER_PTZ * VIDEO_INPUT_NUM) * VIDEO_INPUT_NUM。
        DD_CONFIG_ITEM_SHELTER_END,           // 命令结束标志。

        DD_CONFIG_ITEM_VLOSS_BASE = 0x0b00, // 命令开始标志。
        DD_CONFIG_ITEM_VLOSS_SCHEDULE,      // DD_WEEK_SCHEDULE * VIDEO_INPUT_NUM。
        DD_CONFIG_ITEM_VLOSS_ALARM_OUT,     // DD_TRIGGER_ALARM_OUT * VIDEO_INPUT_NUM。
        DD_CONFIG_ITEM_VLOSS_TO_RECORD,     // DD_TRIGGER_RECORD * VIDEO_INPUT_NUM。
        DD_CONFIG_ITEM_VLOSS_TO_PTZ,        // (DD_TRIGGER_PTZ * VIDEO_INPUT_NUM) * VIDEO_INPUT_NUM。
        DD_CONFIG_ITEM_VLOSS_END,           // 命令结束标志。

        DD_CONFIG_ITEM_ALARM_OUT_BASE = 0x0c00, // 命令开始标志。
        DD_CONFIG_ITEM_RELAY_SETUP,             // DD_RELAY_CONFIG * RELAY_NUM。
        DD_CONFIG_ITEM_RELAY_SCHEDULE,          // DD_WEEK_SCHEDULE * RELAY_NUM。
        DD_CONFIG_ITEM_BUZZER_SETUP,            // DD_BUZZER_CONFIG。
        DD_CONFIG_ITEM_BUZZER_SCHEDULE,         // DD_WEEK_SCHEDULE。
        DD_CONFIG_ITEM_ALARM_OUT_END,           // 命令结束标志。

        DD_CONFIG_ITEM_PTZ_BASE = 0x0d00, // 命令开始标志。
        DD_CONFIG_ITEM_PTZ_SETUP,         // DD_PTZ_CONFIG * VIDEO_INPUT_NUM。
        DD_CONFIG_ITEM_PTZ_PRESET,        // DD_PTZ_PRESET_CONFIG * VIDEO_INPUT_NUM。
        DD_CONFIG_ITEM_PTZ_PROTOCOL_INFO, // DD_PTZ_PROTOCOL_INFO。
        DD_CONFIG_ITEM_PTZ_END,           // 命令结束标志。

        DD_DECODER_CONFIG_ITEM_BASE = 0x0e00, // 命令开始标志。
        DD_DECODER_CONFIG_DEVICE_INFO,        // DEC_DEVICE_CONFIG。
        DD_DECODER_CONFIG_NETWORK_INFO,       // DEC_NETWORK_CONFIG。
        DD_DECODER_CONFIG_NTP_INFO,           // DEC_ADVANCE_NETWORK。
        DD_DECODER_CONFIG_DDNS_INFO,          // DEC_DDNS_INFO。
        DD_DECODER_CONFIG_SENSOR_SETUP,       // DEC_SENSOR_SETUP* VIDEO_INPUT_NUM。
        DD_DECODER_CONFIG_SENSOR_SCHEDULE,    // DEC_WEEK_SCHEDULE * VIDEO_INPUT_NUM。
        DD_DECODER_CONFIG_OTHER_ALARMOUT,     // DEC_OTHER_ALARM* VIDEO_INPUT_NUM。

        DD_ITEM_ALARM_STATUS = 0x0f00, // 当前报警状态，仅N9000  DD_ALARM_STATUS_INFO * NUM。

        DD_CONFIG_ITEM_SMART_BASE = 0x1000, // 命令开始标志。
        DD_CONFIG_ITEM_SMART_VFD,           // 人脸侦测 DD_SMART_VFD_CONFIG * VIDEO_INPUT_NUM。

        DD_CONFIG_ITEM_END // 命令结束标志。
    }
    public enum DD_VIDEO_FORMAT
    {

        DD_VIDEO_FORMAT_NTSC = 0x01, // NTSC制式。
        DD_VIDEO_FORMAT_PAL = 0x02   // PAL制式。
    }
    public enum DD_FRAME_TYPE
    {

        DD_FRAME_TYPE_NONE = 0x00,              // 空类型数据帧。
        DD_FRAME_TYPE_VIDEO = 0x01,             // 视频数据帧。
        DD_FRAME_TYPE_AUDIO = 0x02,             // 音频数据帧。
        DD_FRAME_TYPE_TALK_AUDIO = 0x03,        // 对讲音频数据帧。
        DD_FRAME_TYPE_JPEG = 0x04,              // JPEG图片流数据帧。
        DD_FRAME_TYPE_VIDEO_FORMAT = 0x05,      // 视频格式帧。
        DD_FRAME_TYPE_AUDIO_FORMAT = 0x06,      // 音频格式帧。
        DD_FRAME_TYPE_TALK_AUDIO_FORMAT = 0x07, // 对讲音频格式帧。
        DD_FRAME_TYPE_RESV1 = 0x08,             // 保留。
        DD_FRAME_TYPE_RESV2 = 0x09,             // 保留。
        DD_FRAME_TYPE_END = 0x0a,               // 结束标志。
    }
    public enum DD_FRAME_ATTRIB
    {

        DD_PLAY_FRAME_NO_SHOW = 0x01,        // 此帧不显示。
        DD_PLAY_FRAME_SHOW = 0x02,           // 此帧可显示。
        DD_PLAY_FRAME_ALL_END = 0x04,        // 数据读取结束了，后面再没有数据。
        DD_PLAY_FRAME_SEC_END = 0x08,        // 此事件段结束了。
        DD_PLAY_FRAME_NO_TIME_STAMP = 0x10,  // 此帧数据有时间戳，抓图的时候注意要屏蔽打时间的功能。
        DD_PLAY_FRAME_FF = 0x20,             // 当前帧用于快进。
        DD_LIVE_FRAME_FIRST_STREAM = 0x40,   // 此帧为现场主码流。
        DD_LIVE_FRAME_SECOND_STREAM = 0x80,  // 此帧为现场子码流。
        DD_LIVE_FRAME_JPEG = 0x100,          // 此帧为JPEG图片。
        DD_LIVE_FRAME_TALK = 0x200,          // 此帧为对讲语音数据。
        DD_LIVE_FRAME_THIRD_STREAM = 0x400,  // 此帧为现场第三码流。
        DD_LIVE_FRAME_FOURTH_STREAM = 0x800, // 此帧为现场第四码流。
    }
    public enum DD_VIDEO_SIZE
    {

        DD_VIDEO_SIZE_QCIF = 0x0001,     // QCIF。
        DD_VIDEO_SIZE_CIF = 0x0002,      // CIF。
        DD_VIDEO_SIZE_HD1 = 0x0004,      // HD1。
        DD_VIDEO_SIZE_D1 = 0x0008,       // D1。
        DD_VIDEO_SIZE_QVGA = 0x0010,     // QVGA。
        DD_VIDEO_SIZE_VGA = 0x0020,      // VGA。
        DD_VIDEO_SIZE_XVGA = 0x0040,     // XVGA。
        DD_VIDEO_SIZE_QQVGA = 0x0080,    // QQVGA。
        DD_VIDEO_SIZE_480P = 0x0100,     // 480P。
        DD_VIDEO_SIZE_720P = 0x0200,     // 720P。
        DD_VIDEO_SIZE_1080P = 0x0400,    // 1080P。
        DD_VIDEO_SIZE_960H = 0x0800,     // 960H。
        DD_VIDEO_SIZE_960P = 0x01000,    //(1280 X 960)。
        DD_VIDEO_SIZE_SXGA = 0x02000,    //(1280 X 1024)。
        DD_VIDEO_SIZE_3M = 0x04000,      //(2048 X 1536)。
        DD_VIDEO_SIZE_16_9_3M = 0x10000, //(2304 X 1296)。
        DD_VIDEO_SIZE_2K = 0x20000,      //(2560 X 1440)。
        DD_VIDEO_SIZE_HDLITE = 0x40000,  //(960 X 1080)。
    }
    public enum DD_VIDEO_ENCODE_MODE
    {
        DD_VIDEO_ENCODE_MODE_NONE,       // 无。
        DD_VIDEO_ENCODE_MODE_VBR = 0x01, // 变码流。
        DD_VIDEO_ENCODE_MODE_CBR = 0x02  // 固定码流。
    }
    public enum DD_VIDEO_ENCODE_FORMAT
    {

        DD_VIDEO_ENCODE_FORMAT_H264 = 0x0,      // H264
        DD_VIDEO_ENCODE_FORMAT_H265 = 0x01,     // H265
        DD_VIDEO_ENCODE_FORMAT_MJPEG = 0x02,    // MJPEG
        DD_VIDEO_ENCODE_FORMAT_H264PLUS = 0x03, // H264+
        DD_VIDEO_ENCODE_FORMAT_H265PLUS = 0x04, // H265+
    }
    public enum DD_IMAGE_QUALITY
    {

        DD_IMAGE_QUALITY_LOWEST = 0x01,   // 最低。
        DD_IMAGE_QUALITY_LOWER = 0x02,    // 较低。
        DD_IMAGE_QUALITY_LOW = 0x03,      // 低。
        DD_IMAGE_QUALITY_MEDIUM = 0x04,   // 中等。
        DD_IMAGE_QUALITY_HEIGHTER = 0x05, // 较高。
        DD_IMAGE_QUALITY_HEIGHTEST = 0x06 // 最高。
    }
    public enum DD_VGA_RESOLUTION
    {

        DD_VGA_640X480 = 0x0001,       // 640X480
        DD_VGA_720X480 = 0x0002,       // 720X480
        DD_VGA_720X576 = 0x0004,       // 720X576
        DD_VGA_800X600 = 0x0008,       // 800X600
        DD_VGA_1024X768 = 0x0010,      // 1024X768
        DD_VGA_1280X960 = 0x0020,      // 1280X960
        DD_VGA_1280X1024 = 0x0040,     // 1280X1024
        DD_VGA_1920X1080 = 0x0080,     // 1920X1080
        DD_VGA_320X240 = 0x0100,       // 320X240
        DD_VGA_352X240 = 0x0200,       // 352X240
        DD_VGA_480X240 = 0x0400,       // 480X240
        DD_VGA_704X480 = 0x0800,       // 704X480
        DD_VGA_704X576 = 0x1000,       // 704X576
        DD_VGA_960X480 = 0x2000,       // 960X480
        DD_VGA_960X576 = 0x4000,       // 960X576
        DD_VGA_960X1080 = 0x8000,      // 960X1080
        DD_VGA_1280X720 = 0x00010000,  // 1280X720
        DD_VGA_1600X1200 = 0x00020000, // 1600X1200
        DD_VGA_1920X1536 = 0x00040000, // 1920X1536
        DD_VGA_2048X1536 = 0x00080000, // 2048X1536
        DD_VGA_2304X1296 = 0x00100000, // 2304X1296
        DD_VGA_2560X1440 = 0x00200000, // 2560X1440
        DD_VGA_2592X1520 = 0x00400000, // 2592X1520
        DD_VGA_2592X1944 = 0x00800000, // 2592X1944
        DD_VGA_3840X2160 = 0x01000000, // 3840X2160
    }
    public enum DD_DATE_MODE
    {

        DD_DATE_MODE_YMD = 0x01, // 年月日模式。
        DD_DATE_MODE_MDY = 0x02, // 月日年模式。
        DD_DATE_MODE_DMY = 0x03  // 日月年模式。
    }
    public enum DD_TIME_ZOME_NAME
    {

        DD_TIME_ZONE_GMT_D12 = 0, // GMT-12:00
        DD_TIME_ZONE_GMT_D11,     // GMT-11:00
        DD_TIME_ZONE_GMT_D10,     // GMT-10:00
        DD_TIME_ZONE_GMT_D9,      // GMT-09:00
        DD_TIME_ZONE_GMT_D8,      // GMT-08:00
        DD_TIME_ZONE_GMT_D7,      // GMT-07:00
        DD_TIME_ZONE_GMT_D6,      // GMT-06:00
        DD_TIME_ZONE_GMT_D5,      // GMT-05:00
        DD_TIME_ZONE_GMT_D4_30,   // GMT-04:30
        DD_TIME_ZONE_GMT_D4,      // GMT-04:00
        DD_TIME_ZONE_GMT_D3_30,   // GMT-03:30
        DD_TIME_ZONE_GMT_D3,      // GMT-03:00
        DD_TIME_ZONE_GMT_D2,      // GMT-02:00
        DD_TIME_ZONE_GMT_D1,      // GMT-01:00
        DD_TIME_ZONE_GMT,         // GMT+00:00 (格林威治标准时间)。
        DD_TIME_ZONE_GMT_A1,      // GMT+01:00
        DD_TIME_ZONE_GMT_A2,      // GMT+02:00
        DD_TIME_ZONE_GMT_A3,      // GMT+03:00
        DD_TIME_ZONE_GMT_A3_30,   // GMT+03:30
        DD_TIME_ZONE_GMT_A4,      // GMT+04:00
        DD_TIME_ZONE_GMT_A4_30,   // GMT+04:30
        DD_TIME_ZONE_GMT_A5,      // GMT+05:00
        DD_TIME_ZONE_GMT_A5_30,   // GMT+05:30
        DD_TIME_ZONE_GMT_A5_45,   // GMT+05:45
        DD_TIME_ZONE_GMT_A6,      // GMT+06:00
        DD_TIME_ZONE_GMT_A6_30,   // GMT+06:30
        DD_TIME_ZONE_GMT_A7,      // GMT+07:00
        DD_TIME_ZONE_GMT_A8,      // GMT+08:00
        DD_TIME_ZONE_GMT_A9,      // GMT+09:00
        DD_TIME_ZONE_GMT_A9_30,   // GMT+09:30
        DD_TIME_ZONE_GMT_A10,     // GMT+10:00
        DD_TIME_ZONE_GMT_A11,     // GMT+11:00
        DD_TIME_ZONE_GMT_A12,     // GMT+12:00
        DD_TIME_ZONE_GMT_A13,     // GMT+13:00
        DD_TIME_ZONE_NUM          // 时区总数，用于计算枚举值的数量。
    }
    public enum DD_USER_GROUP
    {

        DD_USER_GROUP_NONE = 0x00,    // 无。
        DD_USER_GROUP_ADMIN = 0x01,   // 管理员，拥有所有的权限。
        DD_USER_GROUP_ADVANCE = 0x02, // 高级用户，默认具有：基本、录像、配置、回放、备份、数据管理、磁盘管理，云台控制，远程登录，及全通道权限。
        DD_USER_GROUP_NORMAL = 0x04   // 一般用户，默认具有：基本、录像、回放、备份、云台控制、远程登录，及全通道权限。
    }
    public enum DD_OPERATE_TYPE
    {

        DD_OPERATE_ADD = 0x01,    // 添加。
        DD_OPERATE_EDIT = 0x02,   // 编辑。
        DD_OPERATE_DELETE = 0x03, // 删除。
    }
    public enum DD_RECORD_TYPE:ulong
    {

        DD_RECORD_TYPE_NONE = 0x00,                             // 空
        DD_RECORD_TYPE_MANUAL = 0x01,                           // 手动录像
        DD_RECORD_TYPE_SCHEDULE = 0x02,                         // 排程录像
        DD_RECORD_TYPE_MOTION = 0x04,                           // 移动侦测录像
        DD_RECORD_TYPE_SENSOR = 0x08,                           // 传感器录像
        DD_RECORD_TYPE_GSENSOR = 0x10,                          // GSENSOR
        DD_RECORD_TYPE_PERSON_PERIMETER = 0x20,                 // 人形区域入侵侦测. 1.4主干原定义-遮挡报警 DD_RECORD_TYPE_SHELTER = 0x20
        DD_RECORD_TYPE_OVERSPEED = 0x40,                        // 超速
        DD_RECORD_TYPE_OVERBOUND = 0x80,                        // 越界
        DD_RECORD_TYPE_OSC = 0x0100,                            // 物品看护侦测录像
        DD_RECORD_TYPE_AVD = 0x0200,                            // 异常侦测
        DD_RECORD_TYPE_TRIPWIRE = 0x0400,                       // 跨界侦测
        DD_RECORD_TYPE_PERIMETER = 0x0800,                      // 区域入侵侦测
        DD_RECORD_TYPE_VFD = 0x1000,                            // 人脸识别
        DD_RECORD_TYPE_POS = 0x2000,                            // POS
        DD_RECORD_TYPE_SMART_MOTION = 0x4000,                   // 智能移动
        DD_RECORD_TYPE_FACE_MATCH = 0x8000,                     // 人脸比对
        DD_RECORD_TYPE_CPC = 0x10000,                           // 人流量统计
        DD_RECORD_TYPE_CDD = 0x20000,                           // 人群密度检测
        DD_RECORD_TYPE_IPD = 0x40000,                           // 人员入侵
        DD_RECORD_TYPE_SMART_AOI_ENTRY = 0x80000,               // 区域进入
        DD_RECORD_TYPE_SMART_AOI_LEAVE = 0x100000,              // 区域离开
        DD_RECORD_TYPE_VEHICLE_PERIMETER = 0x200000,            // 汽车区域入侵侦测. 原定义-DD_RECORD_TYPE_SMART_PASS_LINE 过线统计
        DD_RECORD_TYPE_SMART_PLATE_MATCH = 0x400000,            // 车牌比对
        DD_RECORD_TYPE_SMART_FIRE_POINT = 0x800000,             // 火点检测
        DD_RECORD_TYPE_TEMPERATURE_ALARAM = 0x1000000,          // 温度检测
        DD_RECORD_TYPE_SMART_VSD = 0x2000000,                   // 视频化结构
        DD_RECORD_TYPE_SMD_PERSION = 0x4000000,                 // SMD人
        DD_RECORD_TYPE_SMD_CAR = 0x8000000,                     // SMD车
        DD_RECORD_TYPE_ASD = 0x10000000,                        // 声音异常侦测
        DD_RECORD_TYPE_INTELLIGENT = DD_RECORD_TYPE_CPC | DD_RECORD_TYPE_CDD | DD_RECORD_TYPE_IPD | DD_RECORD_TYPE_OSC | DD_RECORD_TYPE_AVD | DD_RECORD_TYPE_TRIPWIRE | DD_RECORD_TYPE_PERIMETER | DD_RECORD_TYPE_VFD | DD_RECORD_TYPE_SMART_MOTION | DD_RECORD_TYPE_FACE_MATCH | DD_RECORD_TYPE_SMART_AOI_ENTRY | DD_RECORD_TYPE_SMART_AOI_LEAVE | DD_RECORD_TYPE_SMART_PLATE_MATCH | DD_RECORD_TYPE_SMART_FIRE_POINT | DD_RECORD_TYPE_TEMPERATURE_ALARAM | DD_RECORD_TYPE_SMART_VSD | DD_RECORD_TYPE_VEHICLE_PERIMETER | DD_RECORD_TYPE_PERSON_PERIMETER, // AI
        DD_RECORD_TYPE_COMBINA_DD_RECORD_TYPES = DD_RECORD_TYPE_MOTION | DD_RECORD_TYPE_SENSOR | DD_RECORD_TYPE_FACE_MATCH | DD_RECORD_TYPE_PERIMETER | DD_RECORD_TYPE_TRIPWIRE | DD_RECORD_TYPE_VEHICLE_PERIMETER | DD_RECORD_TYPE_PERSON_PERIMETER, // 普通事件录像
        DD_RECORD_TYPE_INTELLIGENT_SCHEDULE = 0xFFFFFFFF - 1,   //智能录像排程配置专用,不能修改,不能随智能类型归类变化
        DD_RECORD_TYPE_ALL = 0xFFFFFFFF,                        //所有的录像类型
    }
    public enum DD_RECORD_STATUS
    {

        DD_RECORD_STATUS_OFF = 0, // 停止录像。
        DD_RECORD_STATUS_ON,      // 录像中。
        DD_RECORD_STATUS_ABNORMAL // 录像异常。
    }
    public enum DD_EVENT_TYPE
    {

        DD_EVENT_TYPE_MOTION = 0x00000001,  // 移动侦测。
        DD_EVENT_TYPE_SENSOR = 0x00000002,  // 传感器报警。
        DD_EVENT_TYPE_V_LOSS = 0x00000004,  // 视频丢失。
        DD_EVENT_TYPE_V_COVER = 0x00000008, // 视频遮挡。
    }
    public enum DD_VIEW_SPLIT_MODE
    {

        DD_VIEW_SPLIT_1X1 = 0x00010000,  // 1X1
        DD_VIEW_SPLIT_2X2 = 0x00020000,  // 2X2
        DD_VIEW_SPLIT_1A2 = 0x00040000,  // 2X3
        DD_VIEW_SPLIT_2X3,               // 2X3
        DD_VIEW_SPLIT_1A5 = 0x00080000,  // 3X3
        DD_VIEW_SPLIT_3X3,               // 3X3
        DD_VIEW_SPLIT_1A7 = 0x00100000,  // 4X4
        DD_VIEW_SPLIT_1A12,              // 4X4
        DD_VIEW_SPLIT_4X4,               // 4X4
        DD_VIEW_SPLIT_2A6 = 0x00200000,  // 4X6
        DD_VIEW_SPLIT_4X6,               // 4X6
        DD_VIEW_SPLIT_1A9 = 0x00400000,  // 5X5
        DD_VIEW_SPLIT_4A9,               // 5X5
        DD_VIEW_SPLIT_1A16,              // 5X5
        DD_VIEW_SPLIT_4A16,              // 5X5
        DD_VIEW_SPLIT_5X5,               // 5X5
        DD_VIEW_SPLIT_1A11 = 0x00800000, // 6X6
        DD_VIEW_SPLIT_1A20,              // 6X6
        DD_VIEW_SPLIT_4A20,              // 6X6
        DD_VIEW_SPLIT_6X6,               // 6X6
    }
    public enum N9000_LOG_TYPE
    {

        LOG_ALARM_MOTION = 0x100,          // 移动侦测报警。
        LOG_ALARM_SENSOR,                  // 传感器报警。
        LOG_ALARM_ALARMOUTPUT,             // 报警输出。
        LOG_ALARM_OCCLUSION,               // 遮蔽报警。
        LOG_ALARM_VLOSS,                   // 视频丢失报警。
        LOG_ALARM_VEHICLE_PLATE_MATCH,     // 车牌识别报警。
        LOG_ALARM_INTELLIGENT,             // 智能侦测报警。
        LOG_ALARM_FACE_MATCH,              // 人脸对比报警。
        LOG_ALARM_COMBINED,                // 组合报警。
        LOG_OPERATE_RECORD_SPB,            // 录像检索/回放/备份。
        LOG_OPERATE_MANUAL_RECORD,         // 手动录像。
        LOG_OPERATE_MANUAL_ALARM,          // 手动报警。
        LOG_OPERATE_SYSTEM_MAINTENANCE,    // 系统维护。
        LOG_OPERATE_PTZ_CONTROL,           // 云台控制。
        LOG_OPERATE_AUDIO_TALK,            // 语音对讲。
        LOG_OPERATE_SYSTEM_SCR,            // 开关机。
        LOG_OPERATE_LOGIN_LOGOUT,          // 登录/登出。
        LOG_OPERATE_SNAPSHOT_MSPB,         // 图片。
        LOG_OPERATE_FORMAT_HD,             // 格式化磁盘。
        LOG_OPERATE_HDD_INSERT,            // 硬盘插入。
        LOG_OPERATE_FEATURELIBRARY,        // 特征库增加。
        LOG_CONFIG_CHANNEL,                // 通道参数。
        LOG_CONFIG_RECORD,                 // 录像参数。
        LOG_CONFIG_ALARM,                  // 报警参数。
        LOG_CONFIG_DISK,                   // 磁盘参数。
        LOG_CONFIG_NETWORK,                // 网络参数。
        LOG_CONFIG_SCHEDULE,               // 排程参数。
        LOG_CONFIG_USER,                   // 用户参数。
        LOG_CONFIG_BASIC,                  // 基本配置。
        LOG_EXCEPTION_UNLAWFUL_ACCESS,     // 非法访问。
        LOG_EXCEPTION_DISK_FULL,           // 磁盘满。
        LOG_EXCEPTION_DISK_IO_ERROR,       // 磁盘读写出错。
        LOG_EXCEPTION_IP_COLLISION,        // IP地址冲突。
        LOG_EXCEPTION_INTERNET_DISCONNECT, // 网络断开。
        LOG_EXCEPTION_IPC_DISCONNECT,      // 前端掉线。
        LOG_EXCEPTION_ABNORMAL_SHUTDOWN,   // 系统异常关机。
        LOG_EXCEPTION_NO_DISK,             // 无磁盘。
        LOG_EXCEPTION_VIDEO_LOSS,          // 视频丢失。
    }
    public enum N9000_LOG_MAJOR_TYPE
    {

        LOG_ALL = 0x01,     // 全部类型。
        LOG_ALARM_ALL,      // 报警日志。
        LOG_OPERATE_ALL,    // 操作日志。
        LOG_CONFIG_ALL,     // 设置日志。
        LOG_EXCEPTION_ALL,  // 异常日志。
        LOG_INFOR_ALL,      // 其它日志。
        LOG_MAJOR_TYPE_END, // 结束标志。
    }
    public enum DD_VIDEO_SIZE_N9000:ulong
    {

        DD_VIDEO_SIZE_640X480 = 0x0001,       // 640X480。
        DD_VIDEO_SIZE_720X480 = 0x0002,       // 720X480。
        DD_VIDEO_SIZE_720X576 = 0x0004,       // 720X576。
        DD_VIDEO_SIZE_800X600 = 0x0008,       // 800X600。
        DD_VIDEO_SIZE_1024X768 = 0x0010,      // 1024X768。
        DD_VIDEO_SIZE_1280X960 = 0x0020,      // 1280X960。
        DD_VIDEO_SIZE_1280X1024 = 0x0040,     // 1280X1024。
        DD_VIDEO_SIZE_1920X1080 = 0x0080,     // 1920X1080。
        DD_VIDEO_SIZE_320X240 = 0x0100,       // 320X240。
        DD_VIDEO_SIZE_352X240 = 0x0200,       // 352X240。
        DD_VIDEO_SIZE_480X240 = 0x0400,       // 480X240。
        DD_VIDEO_SIZE_704X480 = 0x0800,       // 704X480。
        DD_VIDEO_SIZE_704X576 = 0x1000,       // 704X576。
        DD_VIDEO_SIZE_960X480 = 0x2000,       // 960X480。
        DD_VIDEO_SIZE_960X576 = 0x4000,       // 960X576。
        DD_VIDEO_SIZE_960X1080 = 0x8000,      // 960X1080。
        DD_VIDEO_SIZE_1280X720 = 0x00010000,  // 1280X720。
        DD_VIDEO_SIZE_1600X1200 = 0x00020000, // 1600X1200。
        DD_VIDEO_SIZE_1920X1536 = 0x00040000, // 1920X1536。
        DD_VIDEO_SIZE_2048X1536 = 0x00080000, // 2048X1536。
        DD_VIDEO_SIZE_2304X1296 = 0x00100000, // 2304X1296。
        DD_VIDEO_SIZE_2560X1440 = 0x00200000, // 2560X1440。
        DD_VIDEO_SIZE_2592X1520 = 0x00400000, // 2592X1520。
        DD_VIDEO_SIZE_2592X1944 = 0x00800000, // 2592X1944。
        DD_VIDEO_SIZE_3840X2160 = 0x01000000, // 3840X2160。
        DD_VIDEO_SIZE_352X288 = 0x02000000,   // 352X288。
        DD_VIDEO_SIZE_480X480 = 0x04000000,   // 480X480。
        DD_VIDEO_SIZE_960X540 = 0x08000000,   // 960X540。
        DD_VIDEO_SIZE_960X960 = 0x10000000,   // 960X960。
        DD_VIDEO_SIZE_1920X1920 = 0x20000000, // 1920X1920。
        DD_VIDEO_SIZE_2160X2160 = 0x40000000, // 2160X2160。
        DD_VIDEO_SIZE_4096X2160 = 0x80000000, // 4096X2160。
    }
    public enum DD_PTZ_CONFIG_E
    {

        DD_PTZ_CONFIG_PRESET = 0x1, // 预置点配置。
        DD_PTZ_CONFIG_CRUISE,       // 巡航线配置。
        DD_PTZ_CONFIG_CRUISE_POINT, // 巡航点配置。
    }
    public enum LAYOUT_LAYER
    {

        LAYOUT_LAYER_0, // 标准分割层。
        LAYOUT_LAYER_1, // 画中画层。
    }
    public enum STREAM_TYPE
    {

        STREAM_TYPE_NONE,           // 无。
        STREAM_TYPE_LIVE,           // 预览。
        STREAM_TYPE_PLAYBACK = 100, // 回放。
    }
    public enum LAYOUT_PIP_POSITION
    {

        LAYOUT_PIP_LEFT_TOP,     // 左上。
        LAYOUT_PIP_RIGHT_TOP,    // 右上。
        LAYOUT_PIP_LEFT_BOTTOM,  // 左下。
        LAYOUT_PIP_RIGHT_BOTTOM, // 右下。
        LAYOUT_PIP_NUM,          // 画中画个数。
    }
    public enum CH_STATUS
    {

        CH_STATUS_FREE = 0,       // 空闲。
        CH_STATUS_VLOSS = 1,      // 视频丢失。
        CH_STATUS_DISCONNECT = 2, // 掉线。
        CH_STATUS_NO_AUTH = 3,    // 没有鉴权。
        CH_STATUS_RECORD = 4      // 录像。
    }
    public enum FISHEYE_MODE
    {

        FISHEYE_ORIGNAL = 0,                // 原始模式,即顶/壁/底装模式下的鱼眼图,相当于退出鱼眼校正模式
        FISHEYE_ROOF = 0x0100,              // 顶装(吸顶)
        FISHEYE_ROOF_2x180 = 0x0102,        // 顶装之2个关联的180°矩形展开画面，任何时刻两子窗口均组成360°全景，又叫“双全景”，两个矩形展开画面均支持左右移动起始点操作，并相互联动;
        FISHEYE_ROOF_FISH_3PTZ,             // 顶装之原始图像 + 3个独立子画面，子画面和原始图像中的子框均支持变倍、移动操作，原始图像还支持旋转改变起始点操作;
        FISHEYE_ROOF_FISH_4PTZ,             // 项装之原始图像 + 4个独立子画面，子画面和原始图像中的子框均支持变倍、移动操作，原始图像还支持旋转改变起始点操作
        FISHEYE_ROOF_FISH_8PTZ = 0x0106,    // 项装之原始图像 + 8个独立子画面，子画面和原始图像中的子框均支持变倍、移动操作，原始图像还支持旋转改变起始点操作;
        FISHEYE_WALL = 0x0200,              // 壁装
        FISHEYE_WALL_180,                   // 壁装之180全景图，从左到右180°矩形展开全景，180°矩形展开全景支持上下移动操作，改变垂直视角;
        FISHEYE_WALL_180_3PTZ,              // 壁装之180°矩形展开全景 + 3个独立子画面，子画面和矩形展开全景中的子框均支持变倍、移动操作，矩形展开全景支持上下移动操作，改变垂直视角
        FISHEYE_WALL_180_4PTZ,              // 壁装之180°矩形展开全景 + 4个独立子画面，子画面和矩形展开全景中的子框均支持变倍、移动操作，矩形展开全景支持上下移动操作，改变垂直视角
        FISHEYE_WALL_180_8PTZ,              // 壁装之180°矩形展开全景 + 8个独立子画面，子画面和矩形展开全景中的子框均支持变倍、移动操作，矩形展开全景支持上下移动操作，改变垂直视角
        FISHEYE_DESKTOP = 0x0300,           // 底装(桌面)
        FISHEYE_DESKTOP_2x180 = 0x0302,     // 底装之2个关联的180°矩形展开画面，任何时刻两子窗口均组成360°全景，又叫“双全景”，两个矩形展开画面均支持左右移动起始点操作，并相互联动;
        FISHEYE_DESKTOP_FISH_3PTZ,          // 底装之原始图像 + 3个独立子画面，子画面和原始图像中的子框均支持变倍、移动操作，原始图像还支持旋转改变起始点操作;
        FISHEYE_DESKTOP_FISH_4PTZ,          // 底装之原始图像 + 4个独立子画面，子画面和原始图像中的子框均支持变倍、移动操作，原始图像还支持旋转改变起始点操作
        FISHEYE_DESKTOP_FISH_8PTZ = 0x0306, // 底装之原始图像 + 8个独立子画面，子画面和原始图像中的子框均支持变倍、移动操作，原始图像还支持旋转改变起始点操作;
    }
    public enum RENDER_TYPE
    {

        MP_RENDER_NOTSET = 0,                         // 未设置。
        MP_RENDER_DDRAW,                              // ddraw渲染。
        MP_RENDER_D3D,                                // d3d渲染。
        MP_RENDER_OPENGL,                             // 非windows平台opengl渲染。
        MP_RENDER_SDL2,                               // SDL_AUTO。
        MP_RENDER_SDL2_SOFTWARE,                      // SDL_RENDERER_SOFTWARE。
        MP_RENDER_SDL2_OCX = MP_RENDER_SDL2_SOFTWARE, // OCX 使用。
        MP_RENDER_SDL2_FORLIBVA,                      // SDL libva。
        MP_RENDER_CALLER,                             // 播放库只解码，回调YUV数据给caller自己渲染。
    }


    public enum ACCESS_CONTROL_DEVICE_TYPE
    {
        ACCESS_CONTROL_DEVICE_TYPE_OUTDOOR_MASTER = 0,          // 室内主机
        ACCESS_CONTROL_DEVICE_TYPE_OUTDOOR_SLAVE,               // 室内分机
        ACCESS_CONTROL_DEVICE_TYPE_INDOOR_MASTER,               // 室外主机
        ACCESS_CONTROL_DEVICE_TYPE_INDOOR_SLAVE,                // 室外分机
        ACCESS_CONTROL_DEVICE_TYPE_UNKNOWN = 0XFF,              // 未知门禁设备类型
    }
    public enum ACCESS_CONTROL_CALL_TYPE
    {
        ACCESS_CONTROL_CALL_TYPE_CALL_IN_SUCCESS = 0,  // 呼入成功
        ACCESS_CONTROL_CALL_TYPE_CALL_IN_BREAK,        // 呼入中断
        ACCESS_CONTROL_CALL_TYPE_CALL_IN_TIMEOUT,      // 呼入超时
        ACCESS_CONTROL_CALL_TYPE_CALL_OUT_SUCCESS,     // 呼出成功
        ACCESS_CONTROL_CALL_TYPE_CALL_OUT_BREAK,       // 呼出中断
        ACCESS_CONTROL_CALL_TYPE_CALL_OUT_TIMEOUT,     // 呼出超时
        ACCESS_CONTROL_CALL_TYPE_UNKNOWN = 0XFF,       // 未知呼叫类型
    }
    #endregion

    #region 结构体定义
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct VEHICLE_PLATE_INFO
    {
        public uint dwPlateID;
        public uint dwEncryptVer;
        public uint plateCharCount;

        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
        public string plate;

        public RECT_16 Rect16;
        public uint plateConfidence;
        public uint plateIntensity;
        public byte plateColor;
        public byte plateStyle;
        public byte PlateColorRate;
        public byte vehicleColor;
        public uint dwBrand;

        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
        public string owner;

        public int listType;
        public uint dwStartTime;
        public uint dwEndTime;
        public GUID chlId;
    }

    public struct IPC_FACE_INFO
    {
        public string itemId; //id
        public string listType; //名单类型
        public string name; //名称
        public string sex; //male   female
        public string age;
        public string identifyNumber;
        public string telephone;
        public string pictureData; //图片数据
    }

    public struct Searched_IPC_FACE_INFO
    {
        public string snapTime;
        public string faceID;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_DEVICEINFO_EX
    {
        public NET_SDK_DEVICEINFO devInfo;
        public int userId;
        public string devIP;
        public int chl; //-1:device itself 0:channel 1;1:channel 2.......
        public bool online;
        public bool isManualRecording;
        public string btn_ManualRecord_txt;
        public string devName;
        public int registerId;
        public bool subscribVFD;
        public bool subscribVFDMatch;
        public byte[] addressVFD;
        public byte[] addressVFDMatch;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct SDK_FRAME_INFO
    {
        public UInt32 nLength; //帧数据长度 the length of the frame
        public UInt32 frameType; //参考DD_FRAME_TYPE refer to DD_FRAME_TYPE
        public UInt32 keyFrame; //0：非关键帧 1：关键帧 0:not key frame 1:key frame
        public UInt32 nWidth; //画面宽, 单位像素, 如果是音频数据则为0 the width of the image, be 0 if the frame is audio
        public UInt32 nHeight; //画面高, 如果是音频数据则为0 the height of the image, be 0 if the frame is audio
        public Int64 nStamp; //帧时间, 单位毫秒, 从1970年1月1日0点0分0秒开始的绝对时间 the frame's time stamp
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct BITMAPINFOHEADER
    {
        public uint biSize;
        public int biWidth;
        public int biHeight;
        public ushort biPlanes;
        public ushort biBitCount;
        public int biCompression;
        public uint biSizeImage;
        public int biXPelsPerMeter;
        public int biYPelsPerMeter;
        public uint biClrUsed;
        public uint biClrImportant;

        public void Init()
        {
            biSize = (uint)Marshal.SizeOf(this);
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct GUID
    {
        public uint Data1;
        public ushort Data2;
        public ushort Data3;

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
        public byte[] Data4;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_DEVICE_FUNC_IPC
    {
        public UInt32 intelist_enable; // 表示该结构体是否包含智能能力集列表(后面31位)。
        public UInt32 intelist_Perimeter; // 是否支持区域入侵, 1表示支持, 0表示不支持。
        public UInt32 intelist_Tripwire; // 是否支持绊线侦测, 1表示支持, 0表示不支持。
        public UInt32 intelist_Osc; // 是否支持物品看护, 1表示支持, 0表示不支持。
        public UInt32 intelist_Avd; // 是否支持异常侦测, 1表示支持, 0表示不支持。
        public UInt32 intelist_Cpc; // 是否支持人流量统计, 1表示支持, 0表示不支持。
        public UInt32 intelist_Cdd; // 是否支持人群密度检测, 1表示支持, 0表示不支持。
        public UInt32 intelist_Ipd; // 是否支持人员入侵侦测, 1表示支持, 0表示不支持。
        public UInt32 intelist_Vfd; // 是否支持人脸抓拍, 1表示支持, 0表示不支持。
        public UInt32 intelist_Vfd_Match; // 是否支持人脸比对, 1表示支持, 0表示不支持。
        public UInt32 intelist_Vehice; // 是否支持车牌检测, 1表示支持, 0表示不支持。
        public UInt32 intelist_AoiEntry; // 是否支持进入区域, 1表示支持, 0表示不支持。
        public UInt32 intelist_AoiLeave; // 是否支持离开区域, 1表示支持, 0表示不支持。
        public UInt32 intelist_PassLineCount; // 是否支持过线统计, 1表示支持, 0表示不支持。
        public UInt32 intelist_Vfd_Detect; // 是否支持人脸侦测, 1表示支持, 0表示不支持。
        public UInt32 intelist_Traffic; // 是否支持流量统计, 1表示支持, 0表示不支持。
        public UInt32 intelist_Thermal; // 是否支持热成像测温, 1表示支持, 0表示不支持。
        public UInt32 intelist_reserver; // 预留智能功能。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U4, SizeConst = 7)]
        public UInt32[] resvFunction; // 预留功能描述。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_DEVICEINFO
    {
        public UInt32 localVideoInputNum; // 本地视频输入通道数目。
        public byte audioInputNum; // 音频输入通道数目。
        public byte sensorInputNum; // 传感器输入通道数目。
        public byte sensorOutputNum; // 继电器输出数目。
        public UInt32 displayResolutionMask; // 监视器可选择的分辨率。
        public byte videoOuputNum; // 视频输出数目（及支持回放最大通道数）。
        public byte netVideoOutputNum; // 网络回放最大通道数目。
        public UInt32 netVideoInputNum; // 数字信号接入通道数目。
        public byte IVSNum; // 智能分析通道数目。
        public byte presetNumOneCH; // 每个通道预置点数目。
        public byte cruiseNumOneCH; // 每个通道巡航线数目。
        public byte presetNumOneCruise; // 每个巡航线的预置点数目。
        public byte trackNumOneCH; // 每个通道轨迹数目。
        public byte userNum; // 用户数目。
        public byte netClientNum; // 最多客户端数目。
        public byte netFirstStreamNum; // 主码流传输的通道最大数目，即同时可以有几个客户端查看主码流。
        public byte deviceType; // NET_SDK_DEVICE_TYPE。
        public byte doblueStream; // 是否有提供双码流。
        public byte audioStream; // 是否有提供音频流。
        public byte talkAudio; // 是否有对讲功能: 1表示有对讲功能;0表示没有。
        public byte bPasswordCheck; // 操作是否要输入密码。
        public byte defBrightness; // 缺省亮度。
        public byte defContrast; // 缺省对比度。
        public byte defSaturation; // 缺省饱和度。
        public byte defHue; // 缺省色调。
        public UInt16 videoInputNum; // 视频输入通道数目（本地加网络）。
        public UInt16 deviceID; // 设备ID号。
        public UInt32 videoFormat; // 系统当前制式。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U4, SizeConst = 8)]
        public UInt32[] function; // 功能描述。
        public UInt32 deviceIP; // 设备网络地址。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 6)]
        public byte[] deviceMAC; // 设备物理地址。
        public UInt16 devicePort; // 设备端口。
        public UInt32 buildDate; // 创建日期:year<<16 + month<<8 + mday。
        public UInt32 buildTime; // 创建时间:hour<<16 + min<<8 + sec。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 36)]
        public byte[] deviceName; // 设备名称。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 36)]
        public byte[] firmwareVersion; // 固件版本。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 64)]
        public byte[] kernelVersion; // 内核版本。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 36)]
        public byte[] hardwareVersion; // 硬件版本。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 36)]
        public byte[] MCUVersion; // 单片机版本。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 64)]
        public byte[] firmwareVersionEx; // 固件版本扩展，主要针对新产品。
        public UInt32 softwareVer; // 软件协议版本，目前用于IPC的版本兼容。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 32)]
        public byte[] szSN; // sn。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 28)]
        public byte[] deviceProduct; // 设备型号。

        public UInt32 dwProductType;         // 产品类型

        public IPAddress GetDeviceIP()
        {
            return new IPAddress(deviceIP);
        }

        public string GetDeviceIPStr()
        {
            return DevSdkHelper.IntToIp(deviceIP);
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct DD_DISK_STATUS
        {
            public byte disk; // 磁盘号。
            public byte status; // 参考NET_SDK_DISK_STATUS。
            public byte property; // 参考NET_SDK_DISK_PROPERTY。
            public byte resv; // 预留。
            public UInt64 capacity; // 磁盘总容量，单位为字节。
            public UInt64 free_space; // 磁盘剩余容量，单位为字节。
        }

        public string GetDeviceMAC()
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < deviceMAC.Length; i++)
            {
                string str = deviceMAC[i].ToString("X");
                str = str.Length == 1 ? "0" + str : str;
                if (i < 5)
                    sb.Append(str + ":");
                else
                    sb.Append(str);
            }
            return sb.ToString();
        }

        public string GetDeviceName()
        {
            return DevSdkHelper.ByteToStr(deviceName);
        }

        public string GetFirmwareVersion()
        {
            return DevSdkHelper.ByteToStr(firmwareVersion);
        }

        public string GetKernelVersion()
        {
            return DevSdkHelper.ByteToStr(kernelVersion);
        }

        public string GetHardwareVersion()
        {
            return DevSdkHelper.ByteToStr(hardwareVersion);
        }

        public string GetMCUVersion()
        {
            return DevSdkHelper.ByteToStr(MCUVersion);
        }

        public string GetFirmwareVersionEx()
        {
            return DevSdkHelper.ByteToStr(firmwareVersionEx);
        }

        public string GetDeviceProduct()
        {
            return DevSdkHelper.ByteToStr(deviceProduct);
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct ENCODE_FRAME_INFO
    {
        public UInt32 keyFrame; // 是否是关键帧，0：是。
        public Int32 nWidth; // 帧宽。
        public Int32 nHeight; // 帧高。
        public UInt32 time; // 帧时间，以秒为单位。
        public Int32 frameIndex; // 帧索引。
        public UInt32 dwLen; // 帧数据长度。
        public IntPtr pData; // 帧数据。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DECODE_FRAME_INFO
    {
        public Int32 nWidth; // 帧宽。
        public Int32 nHeight; // 帧高。
        public UInt32 time; // 帧时间，以秒为单位。
        public UInt32 dwLen; // 帧数据长度。
        public IntPtr pData; // 帧数据。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_DEV_SUPPORT
    {
        public UInt32 supportThermometry; // 支持口罩跟体温
        public UInt32 supportVfd; // 人脸检测
        public UInt32 supportVfdMatch; // 人脸比对
        public UInt32 supportThermal; // 热成像
        public UInt32 supportPassLine; // 过线统计
        public UInt32 supportresv; // 待填入

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U4, SizeConst = 15)]
        public UInt32[] resv; // 预留参数，暂时未用上
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_FRAME_INFO
    {
        public UInt32 deviceID; // 设备ID号，SDK用来区分设备。
        public UInt32 channel; // 通道号。
        public UInt32 frameType; // 参考DD_FRAME_TYPE。
        public UInt32 length; // 帧数据长度。
        public UInt32 keyFrame; // 0：非关键帧 1：关键帧。
        public UInt32 width; // 数据帧宽度。
        public UInt32 height; // 数据帧高度。
        public UInt32 frameIndex; // 数据帧索引。
        public UInt32 frameAttrib; // 数据帧属性，参考DD_FRAME_ATTRIB。
        public UInt32 streamID; // 数据流ID号。
        public Int64 time; // 绝对时间，从1970年1月1日0点0分0秒开始的绝对时间，单位微秒,在改变设备时间时会变化。
        public Int64 relativeTime; // 相对时间，单位微秒,在改变设备时间时不会变化，是个连续的时间。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_REC_TIME
    {
        public UInt32 dwChannel; // 通道号。
        public DD_TIME startTime; // 该段录像开始时间。
        public DD_TIME stopTime; // 该段录像停止时间。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_REC_FILE
    {
        public UInt32 dwChannel; // 通道号。
        public UInt32 bFileLocked; // 录像文件是否被锁定。
        public DD_TIME startTime; // 开始时间。
        public DD_TIME stopTime; // 停止时间。
        public UInt32 dwRecType; // 录像事件类型，参考DD_RECORD_TYPE。
        public UInt32 dwPartition; // 记录文件分割。
        public UInt32 dwFileIndex; // 录像文件索引。

        public string GetName() => $"CH{dwChannel}_{startTime.year}{startTime.month+1:D2}{startTime.mday:D2}";
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_REC_EVENT
    {
        public UInt32 dwChannel; // 通道号。
        public DD_TIME startTime; // 开始时间。
        public DD_TIME stopTime; // 停止时间。
        public UInt32 dwRecType; // 录像事件类型，参考DD_RECORD_TYPE。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_LOG
    {
        public DD_TIME strLogTime; // 日志时间。
        public UInt32 dwMajorType; // 主要类型。
        public UInt32 dwMinorType; // 次要类型。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 36)]
        public byte[] sNetUser; // 网络用户。
        public UInt32 dwRemoteHostAddr; // 远程主机地址。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 512)]
        public byte[] sContent; // 详细信息。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_EVENT
    {
        public UInt16 chnn; // 事件对应的通道。
        public UInt16 type; // 事件类型。
        public DD_TIME startTime; // 事件产生的开始时间。
        public DD_TIME endTime; // 事件的结束时间。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_CLIENTINFO
    {
        public Int32 lChannel; // 通道号，从0开始。
        public Int32 streamType; // 数据流类型，参考NET_SDK_STREAM_TYPE。
        public IntPtr hPlayWnd; // 播放窗口句柄。
        public Int32 bNoDecode; // 0:解码；1：不解码 仅针对win平台，默认0。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_ALARMINFO
    {
        public UInt32 dwAlarmType; // 报警类型，参考NET_SDK_N9000_ALARM_TYPE。
        public UInt32 dwSensorIn; // 传感器报警输入端口号。
        public UInt32 dwChannel; // 在报警与通道相关时，表示报警的通道号。
        public UInt32 dwDisk; // 在磁盘报警时，表示产生报警的磁盘号。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_ALARMINFO_EX
    {
        public UInt32 dwAlarmType; // 报警类型，参考NET_SDK_N9000_ALARM_TYPE。
        public UInt32 dwSensorIn; // 传感器报警输入端口号。
        public UInt32 dwChannel; // 在报警与通道相关时，表示报警的通道号。
        public UInt32 dwDisk; // 在磁盘报警时，表示产生报警的磁盘号。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 36)]
        public byte[] sensorName; // 在传感器报警时，传感器的名称。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 20)]
        public byte[] alarmTime; // 报警触发时间。

        public UInt32 status; // 状态值，一般情况1，表示报警触发，0表示报警消失，dwAlarmType为NET_SDK_N9000_ALARM_TYPE_DOORCONTACT_STATUS、NET_SDK_N9000_ALARM_TYPE_DOORLOCK_STATUS时表示状态值。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 124)]
        public byte[] resv; // 预留字段。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_RECORD_STATUS
    {
        public UInt32 dwRecordType; // 录像事件类型,参考DD_RECORD_TYPE。
        public UInt32 dwChannel; // 录像通道号，从0开始。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_RECORD_STATUS_EX
    {
        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 128)]
        public byte[] deviceName; // 设备名称。
        public UInt32 dwRecordType; // 录像事件类型,参考DD_RECORD_TYPE。
        public UInt32 dwChannel; // 录像通道号，从0开始。
        public UInt32 dwRecordStatus; // 录像状态，参考DD_RECORD_STATUS。
        public UInt32 dwStreamType; // 录像码流，参考NET_SDK_STREAM_TYPE。
        public UInt32 dwResolution; // 录像分辨率，参考DD_VIDEO_SIZE_N9000。
        public UInt32 dwFrameRate; // 录像帧率。
        public UInt32 dwQuality; // 码率上限 /Kbps。
        public UInt32 dwBitType; // 码率类型，参考DD_VIDEO_ENCODE_MODE。
        public UInt32 dwLevel; // 图像品质，参考DD_IMAGE_QUALITY。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVM_RULE_STATUS
    {
        public UInt32 dwIVMType; // 智能事件类型，参考NET_SDK_IVM_RULE_TYPE。
        public UInt32 dwIVMSize; // dwIVMType对应事件的结构体大小。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVM_STATUS_INFO
    {
        public UInt32 dwAlarmType; // 报警类型，参考NET_SDK_IVM_RULE_TYPE。
        public UInt32 dwChannel; // 告警通道号，从0开始。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_DISK_INFO
    {
        public Int32 diskIndex; // 磁盘编号。
        public Int16 diskStatus; // 磁盘状态，参考NET_SDK_DISK_STATUS。
        public Int16 diskProperty; // 磁盘状态，参考NET_SDK_DISK_PROPERTY。
        public UInt32 diskTotalSpace; // 磁盘总空间，单位MB。
        public UInt32 diskFreeSpace; // 磁盘剩余空间，单位MB。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_JPEGPARA
    {
        public UInt16 wPicSize; // 图片尺寸：0-CIF，1-QCIF，2-D1，3-UXGA，4-SVGA，5-HD720p，6-VGA，7-XVGA，8-HD900p。
        public UInt16 wPicQuality; // 图片质量系数,0:最好;1:较好;2:一般。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_DEVICE_DISCOVERY_INFO
    {
        public UInt32 deviceType; // 设备类型，参考NET_SDK_DEVICE_TYPE。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 32)]
        public byte[] productType; // 产品类型。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 16)]
        public byte[] strIP; // IP地址。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 16)]
        public byte[] strNetMask; // 子网掩码。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 16)]
        public byte[] strGateWay; // 网关。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 8)]
        public byte[] byMac; // MAC地址。
        public UInt16 netPort; // 网络端口。
        public UInt16 httpPort; // 客户端端口。
        public UInt32 softVer; // 软件版本号。
        public UInt32 softBuildDate; // 软件编译日期。
        public byte ucIPMode; // 0：静态IP；1：dhcp。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 16)]
        public byte[] dwSecondIP; // 双网卡设备的第二IP。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 16)]
        public byte[] dwSecondMask; // 双网卡设备的第二子网掩码。
        public byte deviceActivated; // 设备激活状态，1:未激活状态，2:激活状态。
        public byte pwdLevel; // 密码强度，1：弱，2:中，3强。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 16)]
        public byte[] nocName; // 网卡名称。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 20)]
        public byte[] devName; // 设备名称。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_DEVICE_IP_INFO
    {
        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 36)]
        public byte[] szMac; // 设备当前mac地址。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 64)]
        public byte[] szIpAddr; // 要修改成的ip。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 36)]
        public byte[] szMark; // 要修改成的子网掩码。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 36)]
        public byte[] szGateway; // 要修改成的网关。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 64)]
        public byte[] szPassword; // 要修改成的密码。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 36)]
        public byte[] szDdns1; // 要修改成的dns1。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 36)]
        public byte[] szDdns2; // 要修改成的dns2。
        public byte ucIPMode; // 0为静态IP, 1为DHCP。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IPC_DEVICE_INFO
    {
        public UInt32 deviceID; // 设备ID(暂时未用上)。
        public UInt16 channel; // 该网络设备在本地分配的通道(从0开始)。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 48)]
        public byte[] guid; // 通道的GUID。
        public UInt16 status; // 连接状态（0代表离线，1表示在线）。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 16)]
        public byte[] szEtherName; // 如果为空，默认为eth0。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 64)]
        public byte[] szServer; // 网络设备IP地址。
        public UInt16 nPort; // 网络设备端口号。
        public UInt16 nHttpPort; // HTTP端口。
        public UInt16 nCtrlPort; // 控制端口，一般与nPort相同。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 64)]
        public byte[] szID; // 网络设备标识(或是MAC地址)。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 36)]
        public byte[] username; // 用户名。
        public UInt32 manufacturerId; // 设备厂商ID(暂时未用上)。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 36)]
        public byte[] manufacturerName; // 设备厂商名(暂时未用上)。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 36)]
        public byte[] productModel; // 产品型号(暂时未用上)。
        public byte bUseDefaultCfg; // 暂时未用上。
        public byte bPOEDevice; // 暂时未用上。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 2)]
        public byte[] resv; // 暂时未用上。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 36)]
        public byte[] szChlname; // 通道名称。

        public static int GetSize()
        {
            return Marshal.SizeOf(typeof(NET_SDK_IPC_DEVICE_INFO));
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IMAGE
    {
        public UInt32 dwChannel; // 抓图通道。
        public UInt32 dwImageType; // 抓图类型 IMAGE_EVENT_TYPE。
        public DD_TIME_EX captureTime; // 时间。
        public UInt32 totalNum; // 图片总数。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 8)]
        public byte[] resv; // 预留字段。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IMAGE_SREACH
    {
        public UInt32 dwChannel; // 抓图通道。
        public DD_TIME_EX StartTime; // 时间。
        public DD_TIME_EX StopTime; // 时间。
        public UInt32 pageIndex; // 第几页。
        public UInt32 pageSize; // 每页数。
        public UInt32 sort; // 返回排列顺序，IMAGE_SORT_TYPE。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 8)]
        public byte[] resv; // 预留字段。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IMAGE_INFO
    {
        public UInt32 imageSize; // 图片数据大小。
        public UInt32 imageMode; // 图片格式，参考IMAGE_MODE。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 8)]
        public byte[] resv; // 预留字段。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_CHANNEL_PTZ
    {
        public UInt32 dwChannel; // 通道号，从0开始。
        public UInt32 eChanneltype; // 通道类型，参考CHANNEL_TYPE。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 8)]
        public byte[] resv; // 预留字段。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct RECTANGLE
    {
        public UInt32 X1; // 左上角X坐标。
        public UInt32 Y1; // 左上角Y坐标。
        public UInt32 X2; // 右下角X坐标。
        public UInt32 Y2; // 右下角Y坐标。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_VFD_CONFIG
    {
        public UInt32 bSwitch; // 使能，0 or 1。
        public UInt32 alarmHoldTime; // 报警持续时间。
        public UInt32 saveFacePicture; // 保存人脸检测脸图片。
        public UInt32 saveSourcePicture; // 保存人脸检测源图片。
        public UInt32 rectangleNum; // 矩形框数量。
        public RECTANGLE rectangle; // 矩形框。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 40)]
        public byte[] resv; // 预留字段。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_VFD_TRIGGER_CONFIG
    {
        public UInt16 snapCHNum; // 支持最大抓图通道数。
        public byte snapChannelId; // 抓图通道。
        public byte snapBswitch; // 抓图使能。
        public UInt16 recordCHNum; // 支持最大录像通道数。
        public byte recordChannelId; // 录像通道。
        public byte recordBswitch; // 录像使能。
        public UInt16 alarmOutCHNum; // 支持最大报警输出数。
        public byte alarmOutChannelId; // 报警输出通道。
        public byte alarmOutBswitch; // 报警输出使能。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 256)]
        public byte[] Resv; // 保留，将来用于扩展多通道。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_DVR_SCHEDTIME
    {
        public byte byStartHour; // 开始时间的小时。
        public byte byStartMin; // 开始时间的分。
        public byte byStopHour; // 结束时间的小时。
        public byte byStopMin; // 结束时间的分。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_DVR_SCHEDDATE
    {
        public byte mounth; // 月
        public byte day; // 日

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 2)]
        public byte[] Resv; // 预留字段。
        public NET_DVR_SCHEDTIME sScheduleTime; // 计划时间。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_DVR_SCHEDWEEK
    {
        public UInt32 wDay; // 在星期中的天数，从周日开始，周日为0。
        public NET_DVR_SCHEDTIME sScheduleTime; // 计划时间。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_VFD_SCHEDULE_CONFIG
    {
        public UInt32 wDayCount; // sScheduleWeek有效个数。
        public UInt32 dayCount; // sScheduleDate有效个数。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.Struct, SizeConst = 70)]
        public NET_DVR_SCHEDWEEK[] sScheduleWeek;

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.Struct, SizeConst = 31)]
        public NET_DVR_SCHEDDATE[] sScheduleDate;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_DVR_DOWNlOAD_FRAME_INFO
    {
        public UInt32 nLength; // 帧数据长度。
        public UInt16 frameType; // 参考DD_FRAME_TYPE。
        public UInt16 keyFrame; // 0：非关键帧 1：关键帧。
        public UInt16 nWidth; // 画面宽, 单位像素, 如果是音频数据则为0。
        public UInt16 nHeight; // 画面高, 如果是音频数据则为0。
        public Int64 nStamp; // 帧时间, 单位毫秒, 从1970年1月1日0点0分0秒开始的绝对时间。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_DVR_SUBSCRIBE_REPLY
    {
        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 256)]
        public byte[] serverAddress; // 订阅标识 后期的续订和退订使用。
        public Int64 currentTime; // 当前时间。
        public Int64 terminationTime; // 终止时间。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 64)]
        public byte[] resv; // 后期扩展用。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_DVR_IVE_POINT_T
    {
        public Int32 X; // X坐标值。
        public Int32 Y; // Y坐标值。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_DVR_IVE_VFD_RESULT_HEAD_T
    {
        public Int64 time; // 检测源数据当前时间，微秒级。
        public Int64 relativeTime; // 检测源数据相对时间，微秒级。
        public UInt32 detectDataLen; // 检测源数据长度。
        public UInt32 softwareVersion; // 软件版本号, 0xABCDEFGH，AB：厂家 CD：主版本 EFGH：子版本 厂商 1:欧姆龙 版本:V5.00。
        public UInt32 softwareBuildDate; // 软件生成日期,0xYYYYMMDD。
        public UInt32 faceCnt; // 人脸的个数，最大40个。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U4, SizeConst = 40)]
        public UInt32[] faceDataLen; // 每个人脸的长度。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_DVR_IVE_VFD_RESULT_DATA_INFO_T
    {
        public UInt32 type; // 图片数据类型，0：JPG; 1：YUV。
        public UInt32 status; // 状态，0：invalid; 1：valid; 2：saved。
        public UInt32 width; // 图片宽度。
        public UInt32 height; // 图片高度。
        public UInt32 dataLen; // 图片数据长度。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_DVR_IVE_VFD_RESULT_FACE_DATA_INFO_T
    {
        public Int32 faceId; // face ID Number。
        public UInt32 ptWidth; // 坐标比例宽。
        public UInt32 ptHeight; // 坐标比例高。
        public NET_DVR_IVE_POINT_T ptLeftTop; // Left-Top     Face Coordinates
        public NET_DVR_IVE_POINT_T ptRightTop; // Right-Top    Face Coordinates
        public NET_DVR_IVE_POINT_T ptLeftBottom; // Left-Bottom  Face Coordinates
        public NET_DVR_IVE_POINT_T ptRightBottom; // Right-Bottom Face Coordinates
        public Int32 nPose; // Face Pose
        public Int32 nConfidence; // Confidence Degree
        public Int32 age; // 年龄。
        public Int32 sex; // 性别。
        public Int32 dtFrames; // 累积帧。
        public Int32 featureSize; // 人脸特征数据大小。
        public NET_DVR_IVE_POINT_T stPosFaceImg; // 人脸左上角坐标(在检测源图片的位置)。
        public Single feature_score; // 特征值判断人脸可信度0~100。
        public Int16 eye_dist; // 双眼距离。
        public Int16 blur; // 模糊度。
        public byte pose_est_score; // 人脸姿态评估分数0~100。
        public byte detect_score; // 检测算法判断人脸可信度0~100。
        public byte illumination; // 抠图区域平均亮度。
        public byte faceliveness; // 活体0~100。
        public byte completeness; // 遮挡0~100。
        public byte glasses; // 是否戴眼镜。
        public byte wearmask; // 是否戴口罩:0：未检测，1：未戴口罩，2：戴口罩。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 1)]
        public byte[] reserved1; // 预留字段。
        public Single comprehensive_score; // 综合评分，[90,100)：优秀；[80,90)：良好；[70,80)：一般；[60,70)：合格；[50,60)：可选，[0,50)：差。
        public Int32 temperature; // 体温。
        public Int32 foreheadX; // 额头坐标（临时添加）。
        public Int32 foreheadY; // 额头坐标（临时添加）。
        public NET_DVR_IVE_POINT_T stHotLeftTop; // 热成像人脸左上坐标。
        public NET_DVR_IVE_POINT_T stHotRightBottom; // 热成像人脸右下坐标。
        public byte cTemperatureMode; // 热成像测温模式，0：表示正常测温模式，1:表示温度矫正模式。
        public byte tempUnitsType; // 温度单位，0：摄氏度，1：华氏度。
        public byte cTemperatureStatus; // 体温状态，0：体温正常，1：低温异常，2:高温异常。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 5)]
        public byte[] reserved; // 预留字段。
        public NET_DVR_IVE_VFD_RESULT_DATA_INFO_T stFaceImgData; // 人脸图像数据。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_AVD_CONFIG
    {
        public UInt32 alarmHoldTime; // 报警持续时间。
        public UInt32 sceneChangeSwitch; // 场景变更使能，0 或 1。
        public UInt32 clarityAbnormalSwitch; // 视频模糊使能，0 或 1。
        public UInt32 colorAbnormalSwitch; // 视频偏色使能，0 或 1。
        public UInt32 sensitivity; // 灵敏度。
        public UInt32 maxSensitivity; // 最大灵敏度。
        public UInt32 minSensitivity; // 最小灵敏度。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 40)]
        public byte[] resv; // 预留字段。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_AVD_INFO_T
    {
        public UInt32 eventId; // 事件ID。
        public UInt32 status; // 事件状态，0：none；1：开始，2：结束，3：正在发生。
        public UInt32 type; // 事件类型，0：无；1：场景；2：清晰；3：颜色。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_AVD_T
    {
        public UInt32 count; // 数量。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.Struct, SizeConst = 32)]
        public NET_SDK_IVE_AVD_INFO_T[] avdInfo;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_RECT_T
    {
        public UInt32 X1; // 左上角x坐标。
        public UInt32 Y1; // 左上角y坐标。
        public UInt32 X2; // 右下角x坐标。
        public UInt32 Y2; // 右下角y坐标。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_LINE_T
    {
        public UInt32 X1; // 起点x坐标。
        public UInt32 Y1; // 起点y坐标。
        public UInt32 X2; // 终点x坐标。
        public UInt32 Y2; // 终点y坐标。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_POINT_T
    {
        public Int32 X; // X坐标。
        public Int32 Y; // Y坐标。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_EventData_T
    {
        public UInt32 type; // 图片编码类型，0：JPG; 1：YUV。
        public UInt32 status; // 状态，0：invalid; 1：valid; 2：saved。
        public UInt32 width; // 图片宽度。
        public UInt32 height; // 图片高度。
        public UInt32 dataLen; // 图片数据长度。
        public UInt32 targetCnt; // 目标个数。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U4, SizeConst = 40)]
        public UInt32[] targetDataLen; // 每个目标的长度。
        public Int64 releativePts; // 相对时间戳。
        public byte extendFlag; // 0 表示旧协议，不支持全局计数器，1表示支持全局计数器。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 3)]
        public byte[] reserve1; // 预留。
        public UInt32 globalEnterCarCounter; // 总进入车辆数，一直累计。
        public UInt32 globalEnterPersonCounter; // 总进入人数，一直累计。
        public UInt32 globalEnterBikeCounter; // 总进入非数，一直累计。
        public UInt32 globalLeaveCarCounter; // 总离开车辆数，一直累计。
        public UInt32 globalLeavePersonCounter; // 总离开车辆数，一直累计。
        public UInt32 globalLeaveBikeCounter; // 总离开车辆数，一直累计。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 36)]
        public byte[] reserve; // 预留字段。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_EvenTargetData_T
    {
        public Int32 targetId; // 目标ID。
        public UInt32 type; // 目标图编码类型，0：JPG; 1：YUV。
        public UInt32 status; // 目标图状态，0：INVALID; 1：VALID; 2：SAVED。
        public UInt32 width; // 图片宽度。
        public UInt32 height; // 图片高度。
        public NET_SDK_IVE_RECT_T pos; // 目标矩形框。
        public UInt32 dataLen; // 图片数据长度。
        public byte targetType; // 目标类型。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 3)]
        public byte[] reserved; // 预留字段。
        public Int64 absolutePts; // 绝对时间戳

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 44)]
        public byte[] reserved1; // 预留字段。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_TRAJECT_T
    {
        public UInt32 length; // 轨迹长度，即个数。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.Struct, SizeConst = 32)]
        public NET_SDK_IVE_POINT_T[] points;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_TGT_INFO_T
    {
        public UInt32 targetId; // 目标ID。
        public NET_SDK_IVE_POINT_T point; // 当前位置中心点坐标。
        public NET_SDK_IVE_RECT_T rect; // 目标轮廓矩形框。
        public UInt32 velocity; // 速度。
        public UInt32 direction; // 方向。
        public NET_SDK_IVE_TRAJECT_T traject; // 轨迹。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_TARGET_T
    {
        public UInt32 targetNum; // 数量。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.Struct, SizeConst = 32)]
        public NET_SDK_IVE_TGT_INFO_T[] targetInfo;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_RULE_BOUNDARY_T
    {
        public UInt32 pointNum; // 区域包含点的个数（0或3到8）。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.Struct, SizeConst = 32)]
        public NET_SDK_IVE_POINT_T[] point;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_PER_INFO_T
    {
        public UInt32 eventId; // 事件ID。
        public UInt32 status; // 报警状态,0:none；1:start；2:end；3:procedure。
        public UInt32 targetId; // 目标ID。
        public NET_SDK_IVE_RULE_BOUNDARY_T boundary; // 区域入域规则信息。
        public NET_SDK_IVE_RECT_T rect; // 目标矩形框。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_PERIMETER_T
    {
        public UInt32 count; // 个数。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.Struct, SizeConst = 32)]
        public NET_SDK_IVE_PER_INFO_T[] perInfo;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_TRIP_INFO_T
    {
        public UInt32 eventId; // 事件ID。
        public UInt32 status; // 报警状态,0:none；1:start；2:end；3:procedure。
        public UInt32 targetId; // 目标ID。
        public NET_SDK_IVE_LINE_T line; // 绊线规则信息。
        public NET_SDK_IVE_RECT_T rect; // 目标矩形框。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_TRIPWIRE_T
    {
        public UInt32 count; // 个数。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.Struct, SizeConst = 32)]
        public NET_SDK_IVE_TRIP_INFO_T[] tripInfo;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_PEA_T
    {
        public NET_SDK_IVE_PERIMETER_T perimeter; // 区域入侵。
        public NET_SDK_IVE_TRIPWIRE_T tripwire; // 绊线检测。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_OSC_INFO_T
    {
        public UInt32 eventId; // 事件ID。
        public UInt32 status; // 0:none；1:start；2:end；3:procedure。
        public UInt32 targetId; // 目标ID。
        public NET_SDK_IVE_RECT_T rect; // 目标矩形框。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_OSC_T
    {
        public UInt32 count; // 个数。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.Struct, SizeConst = 32)]
        public NET_SDK_IVE_OSC_INFO_T[] oscInfo;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_CPC_INFO_T
    {
        public NET_SDK_IVE_RECT_T stRectInfo; // 目标矩形框。
        public byte iCrossLineType; // 跨线类型。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_CPC_HEAD_INFO_T
    {
        public UInt64 iRelativeTick; // 时间戳。
        public UInt32 iCrossInNum; // 跨线类型I的人数。
        public UInt32 iCrossOutNum; // 跨线类型II的人数。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_CDD_INFO_T
    {
        public UInt32 iRatio; // 人群密度等级。
        public NET_SDK_IVE_RECT_T rect; // 目标矩形框。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_IPD_INFO_T
    {
        public UInt32 iTargerId; // 目标ID号。
        public NET_SDK_IVE_RECT_T rect; // 目标矩形框。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_IPD_HEAD_INFO_T
    {
        public UInt64 iRelativeTick; // 时间戳。
        public Boolean bTriggerAlarm; // 是否触发了报警。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_FACE_MATCH_T
    {
        public DD_TIME_EX frameTime; // 帧时间。
        public UInt32 dwRealFaceID; // 抓拍人脸ID。0xf0000xf000
        public UInt32 dwGrpID; // 特征组ID。
        public UInt32 dwLibFaceID; // 特征库人脸ID。
        public UInt32 dwSimilar; // 相似度。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 32)]
        public byte[] byName; // 姓名。
        public UInt32 Channel; // 通道ID。
        public UInt32 imgLen; // 人脸数据长度。
    }


    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_AVPSTORE_FACE_ABSTRACT_INFO
    {
        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 32)]
        public byte[] szName; //  名称。
        public UInt32 dwBirth; //  出生日期,如19991234。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 16)]
        public byte[] szNativePlace; //  籍贯。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 16)]
        public byte[] szNote; //  备注。
        public byte byPicNum; //  图片数量，最大5张。
        public byte byTypeCredential; //  证件类型。
        public byte bySex; //  性别，0：male；1：female。
        public byte byGroupCount; //  组数量。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 4)]
        public byte[] byGroupID; //  所属组ID。
        [StructLayout(LayoutKind.Explicit)]
        public struct NET_SDK_AVPSTORE_FACE_ABSTRACT_INFO_TimeCycle
        {
            [StructLayout(LayoutKind.Explicit)]
            public struct TimeCyclePeriodV1
            {
                [FieldOffset(0)]
                public UInt32 dwStartTime; // 开始时间。

                [FieldOffset(16)]
                public UInt32 dwEndTime; // 结束时间。

                [FieldOffset(31)]
                public byte byContentType; // 内容类型。
            }
            [FieldOffset(0)]
            public TimeCyclePeriodV1 PeriodV1;

            [StructLayout(LayoutKind.Explicit)]
            public struct TimeCyclePeriodV2
            {
                [FieldOffset(0)]
                public UInt32 byWeekOrDate; // 周或日期。
                [FieldOffset(16)]
                public UInt16 wStartTime; // 开始时间。
                [FieldOffset(18)]
                public UInt16 wEndTime; // 结束时间。

                [FieldOffset(30)]
                public byte byMode; // 录像模式。
                [FieldOffset(31)]
                public byte byContentType; // 录像内容类型。
            }
            [FieldOffset(0)]
            public TimeCyclePeriodV2 PeriodV2;

            [StructLayout(LayoutKind.Explicit)]
            public struct TimeCyclePlaceHolder
            {
                [FieldOffset(31)]
                public byte byContentType; // 内容类型。
            }
            [FieldOffset(0)]
            public TimeCyclePlaceHolder PlaceHolder;
        }
        public NET_SDK_AVPSTORE_FACE_ABSTRACT_INFO_TimeCycle TimeCycle; // 时间周期。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 32)]
        public byte[] szCredential; //  证件号码, '\0' 结束，具有唯一性。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 16)]
        public byte[] byPhoneNum; //  手机号码。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 16)]
        public byte[] byIDParam; //  ID，具有唯一性。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_TLV_BUFFER_DESC
    {
        public byte ucID; // 1B，数据ID,由应用方定义。
        public byte ucVersion; // 1B，数据版本,由应用方定义。
        public UInt16 usNumber; // 2B，单位数量,最多65535。
        public UInt32 dwSize; // 4B，单个信息大小, 总长度=usNumber*dwSize。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_FEATURE_DATA_HEADER
    {
        public UInt16 usPureFeatureSize; // 特征大小。
        public byte byAlgVersion1; // 算法版本1。
        public byte byFeatureType; // 特征类型
        public byte byManufactory; // 特征工厂。
        public byte byHeaderSize; // 头大小。
        public byte byAlgVersion2; // 算法版本2。
        public byte byReserved; // 预留字段。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IMAGE_EFFECT_T
    {
        public UInt32 minValue; // 最小值。
        public UInt32 maxValue; // 最大值。
        public UInt32 curValue; // 当前值。
        public UInt32 defaultValue; // 默认值。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_CH_DEVICE_STATUS
    {
        public UInt16 channel; // 通道，从0开始。
        public UInt16 status; // 连接状态，0：offline，videoloss；1: online，signal。
        public UInt32 chlType; // 参考CHANNEL_TYPE。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 132)]
        public byte[] name; // 设备名称。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 32)]
        public byte[] resv; // 预留字段。

        public string GetName()
        {
            return DevSdkHelper.RemoveEmptyChar(Encoding.UTF8.GetString(name).Trim());
        }

        public static int GetSize()
        {
            return System.Runtime.InteropServices.Marshal.SizeOf(typeof(NET_SDK_CH_DEVICE_STATUS));
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_CH_DEVICE_SUPPORT
    {
        public UInt16 channel; // 通道，从0开始。
        public byte supportFisheye; // 是否支持鱼眼。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 33)]
        public byte[] resv; // 预留字段。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_FACE_INFO_GROUP_ITEM
    {
        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 48)]
        public byte[] guid; // 组的guid。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 64)]
        public byte[] name; // 组的名称。
        public UInt32 property; // 目标组类型，参考NET_SDK_FACE_INFO_GROUP_PROPERTY_TYPE。
        public UInt32 groupId; // 组的ID。
        public UInt32 enableAlarmSwitch; // 是否启动报警。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_FACE_INFO_GROUP_ADD
    {
        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 64)]
        public byte[] name; // 组的名称。
        public UInt32 property; // 目标组类型，参考NET_SDK_FACE_INFO_GROUP_PROPERTY_TYPE。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_FACE_INFO_GROUP_DEL
    {
        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 48)]
        public byte[] guid; // 组的guid。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_FACE_INFO_GROUP_DEL_EX
    {
        public UInt32 groupId; // 组的ID，中国定制版本用此参数。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 48)]
        public byte[] guid; // 组的guid，通用版本用此参数。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_FACE_INFO_LIST_GET
    {
        public UInt32 pageIndex; // 查询第几页（必填）。
        public UInt32 pageSize; // 每页数量（必填）。
        public UInt32 groupId; // 目标组ID（必填）。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 64)]
        public byte[] name; // 目标名称 (可为空)，不填时清空，NET_SDK_FACE_INFO_LIST_ITEM中的name。
        public UInt32 itemId; // 目标ID (可为空)，不填时清零，NET_SDK_FACE_INFO_LIST_ITEM中的itemId。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_FACE_INFO_LIST_ITEM_GROUPS
    {
        public UInt32 groupId; // 组id，获取目标list返回的时候没有guid。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 48)]
        public byte[] guid; // 组GUID，增加，编辑目标必须要用guid。
        public DD_TIME_EX validStartTime; // property为NET_SDK_FACE_INFO_GROUP_PROPERTY_LIMITED时才有validStartTime，validEndTime。
        public DD_TIME_EX validEndTime; // property为NET_SDK_FACE_INFO_GROUP_PROPERTY_LIMITED时才有validStartTime，validEndTime。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_FACE_INFO_LIST_ITEM
    {
        public UInt32 itemId; // 目标Id。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 64)]
        public byte[] name; // 姓名。
        public UInt32 sex; // 性别。
        public UInt32 birthday; // 生日。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 64)]
        public byte[] nativePlace; // 籍贯。
        public UInt32 certificateType; // 证件类型，目前只有0:idCard。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 20)]
        public byte[] certificateNum; // 证件号码。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 20)]
        public byte[] mobile; // 电话。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 20)]
        public byte[] number; // 编号。
        public UInt32 faceImgCount; // 人脸图数量。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.Struct, SizeConst = 16)]
        public NET_SDK_FACE_INFO_LIST_ITEM_GROUPS[] groups;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_FACE_INFO_LIST
    {
        public UInt32 totalNum; // 总目标数。
        public UInt32 listNum; // 此次返回目标个数。
        public IntPtr pFaceInfoListItem; // 返回目标的列表，NET_SDK_FACE_INFO_LIST_ITEM。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_FACE_IMG_INFO_CH
    {
        public DD_TIME_EX frameTime; // 抓拍时间。
        public UInt32 snapImgId; // 抓拍图片id。
        public UInt32 targetImgId; // 目标图片id。
        public UInt32 chl; // 抓拍通道，若返回255 表示已经删除的通道。
        public byte isPanorama; // 0表示抓拍图片，1表示全景图。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 7)]
        public byte[] resv; // 预留字段。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_FACE_INFO_ADD
    {
        public NET_SDK_FACE_INFO_LIST_ITEM sFaceInfoItem; // 人脸特性信息。
        public UInt32 imgNum; // sFaceImgInfo中的图片数目。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.Struct, SizeConst = 5)]
        public NET_SDK_FACE_IMG_INFO_CH[] sFaceImgInfo;
        public UInt32 haveImgData; // 是否有外部传送的图片数据，0：无，1：有。
        public UInt32 imgWidth; // 外部传送的图片宽，haveImgData为1时有效。
        public UInt32 imgHeight; // 部传送的图片高， haveImgData为1时有效。。
        public UInt32 imgLen; // 外部传送的图片大小，haveImgData为1时有效。
        public IntPtr imgData; // 图片数据，haveImgData为1时有效。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_FACE_INFO_EDIT
    {
        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U4, SizeConst = 5)]
        public UInt32[] delFaceImgs; // 需要删除的目标图片下标。
        public NET_SDK_FACE_INFO_ADD sFaceInfoItem; // 修改的目标信息;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_FACE_INFO_COPY
    {
        public UInt32 itemId; // 目标ID，通过此id去获取图片。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 64)]
        public byte[] name; // 目标姓名，必填。
        public UInt32 sex; // 性别，0:male；1:female。
        public UInt32 birthday; // 生日。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 64)]
        public byte[] nativePlace; // 籍贯。
        public UInt32 certificateType; // 证件类型，目前只有0:idCard。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 20)]
        public byte[] certificateNum; // 证件号码。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 20)]
        public byte[] mobile; // 电话。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 20)]
        public byte[] number; // 编号。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 48)]
        public byte[] guid; // 组GUID。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_FACE_INFO_DEL
    {
        public UInt32 faceInfoListItemId; // 目标Id。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U4, SizeConst = 16)]
        public UInt32[] groupsId; // 目标所在目标组Id。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_FACE_MATCH_ALARM_TRIGGER
    {
        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 48)]
        public byte[] guid; // 组GUID。
        public UInt32 groupId; // 组ID。
        public byte groupSwitch; // 是否启用。
        public byte alarmOutSwitch; // 是否开启联动报警输出。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 16)]
        public byte[] alarmOut; // 联动报警输出默认最多16个，下标从1开始。
        public byte recSwitch; // 录像。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U4, SizeConst = 128)]
        public UInt32[] recCH; // 联动录像通道，下标从1开始。
        public byte snapSwitch; // 抓图。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U4, SizeConst = 128)]
        public UInt32[] snapCH; // 联动抓图通道，下标从1开始。
        public UInt32 popVideo; // 视频弹出。
        public byte msgPushSwitch; // 联动消息推送。
        public byte buzzerSwitch; // 联动蜂鸣器。
        public byte popMsgSwitch; // 联动弹出消息。
        public byte emailSwitch; // 联动邮件。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_FACE_MATCH_CHAN_GROUP
    {
        public UInt32 faceFeatureGroupsNum; // 通道拥有的目标组个数。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U4, SizeConst = 16)]
        public UInt32[] pfaceFeatureGroupIDs; // 通道拥有的目标组ID列表,有效个数为faceFeatureGroupsNum。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_FACE_MATCH_ALARM
    {
        public UInt32 similarity; // 对比相似度。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U4, SizeConst = 128)]
        public UInt32[] enableCH; // 开启的通道，通道下标1开始。
        public UInt32 faceFeatureGroupsNum; // 目标组联动信息个数。
        public IntPtr pFaceMatchAlarmTrigger; // 目标组联动信息，NET_SDK_FACE_MATCH_ALARM_TRIGGER。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_FACE_INFO_IMG_GET
    {
        public UInt32 itemId; // 目标id。
        public UInt32 index; // NET_SDK_FACE_INFO_LIST_ITEM中的faceImgCount的index，从1开始
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_FACE_INFO_IMG_DATA
    {
        public UInt32 imgLen; // 目标图片长度。
        public UInt32 grade; // 人脸评分。
        public IntPtr imgData; // 目标图片数据。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_SEARCH_IMAGE_BY_IMAGE
    {
        public UInt32 pageIndex; //  查询的第几页。
        public UInt32 pageSize; //  每页数量。
        public UInt32 similarity; //  相似度。
        public UInt32 resultCountLimit; //  结果个数限制。
        public DD_TIME_EX startTime; //  开始时间。
        public DD_TIME_EX endTime; //  结束时间。
        public UInt32 searchType; //  搜索类型，参考NET_SDK_SEARCH_IMAGE_BY_IMAGE_TYPE。

        public struct NET_SDK_SEARCH_IMAGE_BY_IMAGE_sfaceFeatures
        {
            public UInt32 itemId; // 目标ID
        }

        public NET_SDK_SEARCH_IMAGE_BY_IMAGE_sfaceFeatures sfaceFeatures; // 人脸特征，当searchType为SEARCH_IMAGE_BY_FACE_FEATURES。
        public NET_SDK_FACE_IMG_INFO_CH sfaceImgs; //  人脸图像，当searchType为SEARCH_IMAGE_BY_FACE_FEATURE_GROUPS。

        public struct NET_SDK_SEARCH_IMAGE_BY_IMAGE_sfaceFeatureGroups
        {
            public UInt32 groupsId; // 人脸组ID。
        }

        public NET_SDK_SEARCH_IMAGE_BY_IMAGE_sfaceFeatureGroups sfaceFeatureGroups; // 人脸组

        public struct NET_SDK_SEARCH_IMAGE_BY_IMAGE_srecognizedFilter
        {
            public UInt32 isContainRecognized; // 是否包含已识别的。
            public UInt32 isContainNotRecognized; // 是否包含未识别的。
            public UInt32 groupsId; // 人脸组ID。DD_ACCOUNT_CONFIG
        }

        public NET_SDK_SEARCH_IMAGE_BY_IMAGE_srecognizedFilter srecognizedFilter; // 识别过滤器。

        public struct NET_SDK_SEARCH_IMAGE_BY_IMAGE_sfaceImgData
        {
            public UInt32 imgWidth; // 图片宽度。
            public UInt32 imgHeight; // 图片高度。
            public UInt32 imgLen; // 图像数据长度。
            public IntPtr imgData; // 图像数据。
        }

        public NET_SDK_SEARCH_IMAGE_BY_IMAGE_sfaceImgData sfaceImgData; // 人脸图像数据，当searchType为SEARCH_IMAGE_BY_FACE_IMAGE_DATA。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_SEARCH_IMAGE_BY_IMAGE_V2
    {
        public UInt32 limitNum; //  数量限制。
        public DD_TIME_EX startTime; //  开始时间。
        public DD_TIME_EX endTime; //  结束时间。
        public UInt32 similarity; //  相似度。
        public UInt32 searchType; //  搜索类型，参考NET_SDK_SEARCH_IMAGE_BY_IMAGE_TYPE。
        public UInt32 imgSourceType; //  图片来源，当searchType为SEARCH_IMAGE_BY_IMAGE时用NET_SDK_SEARCH_IMAGE_SOURCE_V2。
        public UInt32 imgNum; //  图片id数量，当searchType为SEARCH_IMAGE_BY_IMAGE时,imgSourceType为FROM_ALBUM用到。
        public IntPtr imgId; //  图片id，当searchType为SEARCH_IMAGE_BY_IMAGE时,imgSourceType为FROM_ALBUM用到。
        public UInt32 eventType; //  当searchType为SEARCH_IMAGE_BY_EVENT时用到，NET_SDK_SEARCH_IMAGE_BY_EVENT_TYPE_V2。
        public UInt32 groupsNum; //  目标库数量，当searchType为SEARCH_IMAGE_BY_IMAGE时,imgSourceType为FROM_GROUP用到。
        public IntPtr groupsId; //  目标库Id，当searchType为SEARCH_IMAGE_BY_IMAGE时,imgSourceType为FROM_GROUP用到。
        public UInt32 sfaceImgsNum; //  图片数量，当searchType为SEARCH_IMAGE_BY_IMAGE时,imgSourceType为FROM_SNAP用到。
        public IntPtr sfaceImgs; //  SEARCH_IMAGE_BY_FACE_IMAGES,当searchType为SEARCH_IMAGE_BY_IMAGE时,imgSourceType为FROM_SNAP用到。

        public struct NET_SDK_SEARCH_IMAGE_BY_IMAGE_V2_sfaceImgData
        {
            public UInt32 imgWidth; // 图片宽度。
            public UInt32 imgHeight; // 图片高度。
            public UInt32 imgLen; // 图像数据长度。
            public IntPtr imgData; // 图像数据。
        }

        public NET_SDK_SEARCH_IMAGE_BY_IMAGE_V2_sfaceImgData sfaceImgData; // 当searchType为SEARCH_IMAGE_BY_IMAGE时,imgSourceType为FROM_EXTERNAL用到。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_SEARCH_IMAGE_ITEM
    {
        public DD_TIME_EX recStartTime; // 包含人脸的录像开始时间。
        public DD_TIME_EX recEndTime; // 包含人脸的录像开始时间。
        public UInt32 similarity; // 相似度。
        public UInt32 faceFeatureId; // 通过人脸特征搜索时，和哪个特征匹配。
        public NET_SDK_FACE_IMG_INFO_CH sfaceImg; // 通过人脸图片搜索时，和哪个图片匹配。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 4)]
        public byte[] resv; // 预留字段。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_SEARCH_IMAGE_BY_IMAGE_LIST
    {
        public UInt32 bEnd; // 是否已全部返回。
        public UInt32 listNum; // 返回数据条数。
        public IntPtr pSearchImageItem; // 返回搜索到的人脸信息，NET_SDK_SEARCH_IMAGE_ITEM。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_CH_SNAP_FACE_IMG_LIST
    {
        public UInt32 bEnd; // 数据是否全部返回。
        public UInt32 listNum; // 当前返回信息条数。
        public IntPtr pCHFaceImgItem; // 抓到的人脸信息，NET_SDK_FACE_IMG_INFO_CH。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_CH_SNAP_FACE_IMG_LIST_SEARCH
    {
        public UInt32 dwChannel; // 抓图通道。
        public DD_TIME_EX startTime; // 开始时间。
        public DD_TIME_EX endTime; // 结束时间。
        public UInt32 pageIndex; // 第几页。
        public UInt32 pageSize; // 每页数量。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 8)]
        public byte[] resv; // 预留字段
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_SEARCH_SMART_TARGET
    {
        public UInt32 limitNum; // 最大数量限制。
        public DD_TIME_EX startTime; // 开始时间。
        public DD_TIME_EX endTime; // 结束时间。
        public byte faceDetection; // 是否搜索人脸检测，1：搜索，0：不搜索。
        public byte faceMatchWhiteList; // 是否搜索人脸比对白名单列表，1：搜索，0：不搜索。
        public byte faceMatchBlackList; // 是否搜索人脸比对黑名单列表，1：搜索，0：不搜索。
        public byte faceMatchStrangerList; // 是否搜索人脸比对陌生人列表，1：搜索，0：不搜索。
        public byte intrusion; // 是否搜索区域入侵，1：搜索，0：不搜索。
        public byte tripwire; // 是否搜索绊线检测，1：搜索，0：不搜索。
        public byte car; // 是否搜索汽车，1：搜索，0：不搜索。
        public byte motor; // 是否搜索摩托车，1：搜索，0：不搜索。
        public byte male; // 是否搜索男性，1：搜索，0：不搜索。
        public byte female; // 是否搜索女性，1：搜索，0：不搜索。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 22)]
        public byte[] resv; // 预留字段。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_SMART_TARGET_SNAP_IMG
    {
        public DD_TIME_EX frameTime; // 帧时间。
        public UInt32 imgId; // 图像ID。
        public UInt32 chl; // 截图通道，从0开始，返回值 255 表示已经删除的通道。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 48)]
        public byte[] pathGUID; // 数据所在的存储GUID
        public UInt32 sectionNo; // 章节编号。
        public UInt32 fileIndex; // 录像文件索引。
        public UInt32 blockNo; // 块编号。
        public UInt32 offset; // 偏移。
        public UInt32 eventType; // 事件类型，参考DD_EVENT_TYPE。
        public byte isPanorama; // 是否是全景图， 0：抓拍图片，1：全景图。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 7)]
        public byte[] resv; // 预留字段。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_SMART_TARGET_SNAP_IMG_LIST
    {
        public UInt32 bEnd; // 搜索是否结束，1：表搜图已结束， 0：表示后面还有。
        public UInt32 listNum; // 返回的数量，即pImgItem的个数。
        public IntPtr pImgItem; // 目标截图信息，NET_SDK_SMART_TARGET_SNAP_IMG。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_FACE_IMG_STATISTIC_V2
    {
        public UInt32 limitNum; // 最大数量。
        public DD_TIME_EX startTime; // 开始时间。
        public DD_TIME_EX endTime; // 结束时间。
        public UInt32 timeQuantum; // 时间量化方式，参考NET_SDK_TIMEQUANTUM_TYPE。
        public byte faceDetection; // 是否搜索人脸检测，1：搜索，0：不搜索。
        public byte faceMatchWhiteList; // 是否搜索人脸比对白名单列表，1：搜索，0：不搜索。
        public byte faceMatchBlackList; // 是否搜索人脸比对黑名单列表，1：搜索，0：不搜索。
        public byte faceMatchStranger; // 是否搜索人脸比对陌生人列表，1：搜索，0：不搜索。
        public byte intrusion; // 是否搜索区域入侵，1：搜索，0：不搜索。
        public byte tripwire; // 是否搜索绊线检测，1：搜索，0：不搜索。
        public byte passLine; // 是否搜索passline检测，1：搜索，0：不搜索。
        public byte deduplicate; // 默认去重。
        public byte car; // 是否搜索汽车，1：搜索，0：不搜索。
        public byte motor; // 是否搜索摩托车，1：搜索，0：不搜索。
        public byte male; // 是否搜索男性，1：搜索，0：不搜索。
        public byte female; // 是否搜索女性，1：搜索，0：不搜索。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 22)]
        public byte[] resv; // 预留字段。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_FACE_IMG_STATISTIC_RESULT_CHL
    {
        public UInt32 chlId; // 通道号，从0开始。
        public UInt32 imageNum; // 图像数量。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_FACE_IMG_STATISTIC_RESULT
    {
        public UInt32 imageTotalNum; // 图像数量。
        public UInt32 chlNum; // 通道数量。
        public IntPtr pItem; // 通道人脸统计信息列表，NET_SDK_FACE_IMG_STATISTIC_RESULT_CHL。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_FACE_IMG_STATISTIC_RESULT_LIST
    {
        public UInt32 resNum; // 结果数量。
        public IntPtr pItem; // 人脸图像统计结果列表，NET_SDK_FACE_IMG_STATISTIC_RESULT。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_BASE_INFO
    {
        public Int64 i64SnapTime; // 抓拍时间。
        public UInt32 iSnapPicId; // 抓拍ID。
        public Int32 iSimilarity; // 人脸比对相似度（0-100）。
        public Int32 iPersonId; // 人员ID。
        public Int32 iType; // 名单类型，0：陌生人，1：白名单；2：黑名单。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 128)]
        public byte[] szName; // 姓名。
        public Int32 iMale; // 性别，1：male，0：female。
        public Int32 iAge; // 年龄。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 128)]
        public byte[] szIdentifyNum; // 身份识别号。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 64)]
        public byte[] szTel; // 电话。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 128)]
        public byte[] szRes; // 预留字段。
        public Int32 iSnapPicQuality; // 抓拍人脸质量。
        public Int32 iSnapPicAge; // 抓拍人脸年龄。
        public Int32 iSnapPicSex; // 抓拍人脸性别。
        public byte livingBody; // 是否是活体，1：活体；0：非活。
        public byte comparisonRes; // 比对结果，1：成功；0：失败。
        public byte wearmask; // 是否戴口罩，0：未检测；1：未戴口罩；2：戴口罩。
        public byte tempUnitsType; // 温度单位，0：摄氏度；1：华氏度。
        public Int32 temperature; // 体温。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 36)]
        public byte[] keyID; // 人脸库主键。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 20)]
        public byte[] szReserve; // 预留字段。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_PICTURE_INFO
    {
        public Int32 iWidth; // 图片宽。
        public Int32 iHeight; // 图片高。
        public Int32 iPicFormat; // 图片格式。0：JPG; 1：YUV。
        public Int32 iPicSize; // 图片大小。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_PASSLINE_PICTURE_INFO
    {
        public Int32 iWidth; // 图片宽。
        public Int32 iHeight; // 图片高。
        public Int32 iPicFormat; // 图片格式。0：JPG; 1：YUV。
        public Int32 iPicSize; // 图片大小。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_FACE_MATCH_ADD_ALBUM_INFO
    {
        public Int32 iType; // 名单类型，0：陌生人；1：白名单；2：黑名单。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 128)]
        public byte[] szName; // 姓名。
        public Int32 iMale; // 性别，1：male；0：female。
        public Int32 iAge; // 年龄。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 128)]
        public byte[] szIdentifyNum; // 身份识别号。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 64)]
        public byte[] szTel; // 电话。
        public Int32 iWidth; // 图片宽。
        public Int32 iHeight; // 图片高。
        public Int32 iPicFormat; // 图片格式。
        public Int32 iPicSize; // 图片大小。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 128)]
        public byte[] szRes; // 预留字段。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_NET_REPLY_RESULT
    {
        public UInt32 dwResult; // 操作结果。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_FACE_MATCH_ADD_FACE_REPLY_T
    {
        public UInt32 dwResult; // 操作结果。
        public Int32 iPersonId; // 人员ID。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 32)]
        public byte[] szRes; // 预留字段。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_FACE_MATCH_DELE_ALBUM_INFO
    {
        public Boolean bUseKeyFilter; // 使用键值过滤删除。
        public Int32 iKey; // 键值。
        public Boolean bUseTypeFilter; // 使用黑白名单过滤删除。
        public Int32 iType; // 名单类型，0：陌生人 1：白名单 2：黑名单。
        public Boolean bUseSexFilter; // 使用性别过滤删除。
        public Int32 iMale; // 性别，1：male；0：female。
        public Boolean bUseName; // 使用姓名模糊查询。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 128)]
        public byte[] szName; // 姓名
        public Boolean bUseIdentify; // 使用ID匹配.

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 128)]
        public byte[] szIdentifyNum; // 特征编号。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_FACE_MATCH_MODIFY_ALBUM_INFO
    {
        public Int32 iKey; // 键值。
        public NET_SDK_IVE_FACE_MATCH_ADD_ALBUM_INFO stBaseInfo; // 基本信息。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_FACE_MATCH_QUERY_ALBUM_INFO
    {
        public Int32 iPageNum; // 页码（从0开始）。
        public Int32 iPageSize; // 每页条目数（范围1-10）。
        public Boolean bUseKeyFilter; // 使用键值过滤删除。
        public Int32 iKey; // 键值。
        public Boolean bUseNameFilter; // 使用姓名过滤查询。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 128)]
        public byte[] szName; // 姓名。
        public Boolean bUseTypeFilter; // 使用黑白名单过滤查询。
        public Int32 iType; // 名单类型，0：陌生人；1：白名单；2：黑名单。
        public Boolean bUseSexFilter; // 使用性别过滤查询。
        public Int32 iMale; // 性别，1：male；0：female。
        public Boolean bUseIdentify; // 使用ID匹配。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 128)]
        public byte[] szIdentifyNum; // 特征编号。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_FACE_MATCH_QUERY_ALBUM_REPLY_INFO
    {
        public Int32 iKey; // 键值。
        public NET_SDK_IVE_FACE_MATCH_ADD_ALBUM_INFO stBaseInfo; // 基本信息。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_USB_BACKUP_PROCESS
    {
        public Int32 process; // 备份进度（0-100）。
        public Int32 status; // 备份状态，参考USB_BACKUP_STATUS。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_USB_BACKUP_PROCESS_EX
    {
        public DD_TIME_EX startTime; // 备份录像开始时间。
        public DD_TIME_EX endTime; // 备份录像结束时间。
        public UInt32 dataSize; // 备份文件大小MB。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 64)]
        public byte[] backupPath; // 备份路径。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 36)]
        public byte[] creator; // 备份任务创建者。
        public UInt32 progress; // 备份进度（0-100）。
        public UInt32 backupFileFormat; // 备份格式，参考USB_BACKUP_FORMAT。
        public UInt32 status; // 备份状态，参考USB_BACKUP_STATUS。
        public UInt32 eventType; // 备份录像事件类型，参考DD_RECORD_TYPE。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 64)]
        public byte[] chls; // 备份通道。
        public UInt32 chlNum; // 实际备份通道数量。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_VEHICE_HEAD_INFO
    {
        public UInt32 begin_flag; // 开始标识，0x5a5a5a5a。
        public UInt32 item_cnt; // NET_SDK_IVE_VEHICE_ITEM_INFO的个数。
        public UInt32 plate_cnt; // 检测到车牌个数。
        public Int64 relativeTime; // 检测源数据相对时间,相对时间。
        public Int64 absoluteTime; // 检测源数据当前时间,绝对时间。
        public UInt32 softwareVersion; // 软件版本号, 0xABCDEFGH，AB：厂家；CD：主版本；EFGH：子版本 厂商 1:欧姆龙 版本:V5.00。
        public UInt32 softwareBuildDate; // 软件生成日期，0xYYYYMMDD。
        public byte testFlag; // 上报类型标识，0：正常上报；1：测试上报。
        public byte expandInfoFlag; // 有无无扩展信息结构标识， 0：无扩展信息结构；1：有扩展信息结构。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 2)]
        public byte[] resver1; // 预留字段。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U4, SizeConst = 1)]
        public UInt32[] resver; // 预留字段。
        public UInt32 end_flag; // 结束标识，0xa5a5a5a5。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_VEHICE_ITEM_INFO
    {
        public UInt32 begin_flag; // 开始标识，0x5a5a5a5。
        public UInt32 data_type; // 图片格式类型，0：JPG；1：YUV。
        public UInt32 image_type; // 图片类型，0：原图；1：车牌。
        public UInt32 plateId; // 车牌ID，作为标识用。
        public UInt32 plateCharCount; // 车牌字符个数。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 32)]
        public byte[] plate; // 车牌号码, utf8编码。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 32)]
        public byte[] plateCharConfid; // 车牌字符置信度。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.Struct, SizeConst = 32)]
        public NET_SDK_IVE_RECT_T[] ptPlateCharRect;
        public UInt32 ptWidth; // 坐标比例宽（用于画车牌跟踪框，或在画面中圈出车牌的位置）。
        public UInt32 ptHeight; // 坐标比例高。
        public NET_SDK_IVE_POINT_T ptLeftTop; // 车牌左上角坐标。
        public NET_SDK_IVE_POINT_T ptRightTop; // 车牌右上角坐标。
        public NET_SDK_IVE_POINT_T ptLeftBottom; // 车牌左下角坐标。
        public NET_SDK_IVE_POINT_T ptRightBottom; // 车牌右下角坐标。
        public UInt16 plateWidth; // 车牌抓拍图片宽度。
        public UInt16 plateHeight; // 车牌抓拍图片高度。
        public UInt32 plateConfidence; // 置信度。
        public UInt32 plateIntensity; // 车牌亮度。
        public byte plateColor; // 车牌颜色: 0-未知 1-蓝 2-黄 3-白 4-黑 5-绿 6-绿黑 7-红 8-橙 9-青 10-紫 11-灰。
        public byte plateStyle; // 车辆类型。
        public byte PlateColorRate; // 颜色匹配程度；。
        public byte vehicleColor; // 车身颜色。
        public UInt32 plateAngleH; // 车牌水平倾斜角度。
        public UInt32 plateAngleV; // 车牌竖直倾斜角度。
        public UInt32 jpeg_len; // Jpeg图片实际长度。
        public UInt32 jpeg_vir_len; // Jpeg图片数据按32个字节对齐的总长度。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 32)]
        public byte[] owner; // 车主名。
        public Int32 listType; // 名单类型，0-未比对成功，1-陌生车辆，2-白名单，3-黑名单，产生比对类型【1-24】，每个分类预留8个空间,未比对【0,25-31】，未比对空间扩展到8。
        public UInt64 beginTime; // 开始时间。
        public UInt64 endTime; // 结束时间。
        public UInt32 cardNum; // 车牌数量。
        public byte endTimeValidForever; // 结束时间是否为永久有效，1：永久有效，endTime变量无效；0：结束时间非永久有效，endTime起作用。
        public byte iVehicleDirect; // 车辆行驶方向，1未知 2靠近  3远离。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 6)]
        public byte[] resrv; // 预留字段。
        public UInt32 end_flag; // 结束标识，0ax5a5a5a5。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_TRAFFIC_INFO_T
    {
        public UInt32 eventId; // 事件ID。
        public byte status; // 报警状态，0：none；1：start；2：end；3：procedure。
        public byte eventDirection; // 事件方向，1：进入；2：离开。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 2)]
        public byte[] reserve; // 预留字段。
        public UInt32 targetId; // 目标ID。
        public NET_SDK_IVE_RULE_BOUNDARY_T boundary; // 区域入域规则信息。
        public NET_SDK_IVE_RECT_T rect; // 目标矩形框。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_TRAFFIC_T
    {
        public Int32 enterCarCount; // 进入区域的车的辆数量。
        public Int32 enterPersonCount; // 进入区域的人的数量。
        public Int32 enterBikeCount; // 进入区域的自行车的数量。
        public Int32 leaveCarCount; // 离开区域的车的辆数量。
        public Int32 leavePersonCount; // 离开区域的人的数量。
        public Int32 leaveBikeCount; // 离开区域的自行车的辆数量。
        public Int32 existCarCount; // 正在区域的车的数量。
        public Int32 existPersonCount; // 正在区域的人的数量。
        public Int32 existBikeCount; // 正在区域的自行车的数量。
        public UInt32 count; // 总数量，即aoiInfo的数量。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.Struct, SizeConst = 32)]
        public NET_SDK_IVE_TRAFFIC_INFO_T[] aoiInfo;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_PASSLINECOUNT_INFO_T
    {
        public UInt32 eventId; // 事件ID。
        public byte status; // 报警状态，0：none；1：start；2：end；3：procedure。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 3)]
        public byte[] reserve; // 预留字段。
        public UInt32 targetId; // 目标ID。
        public NET_SDK_IVE_LINE_T line; // 绊线规则信息。
        public NET_SDK_IVE_RECT_T rect; // 目标矩形框。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_PASSLINECOUNT_T
    {
        public UInt32 enterCarCount; // 进入的车的辆数量。
        public UInt32 enterPersonCount; // 进入的人的数量。
        public UInt32 enterBikeCount; // 进入的自行车的数量。
        public UInt32 leaveCarCount; // 离开的车的辆数量。
        public UInt32 leavePersonCount; // 离开的人的数量。
        public UInt32 leaveBikeCount; // 离开的自行车的辆数量
        public UInt32 existCarCount; // 正在的车的数量。
        public UInt32 existPersonCount; // 正在的人的数量。
        public UInt32 existBikeCount; // 正在的自行车的数量。
        public UInt32 count; // 总数量，即passLineInfo的数量。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.Struct, SizeConst = 32)]
        public NET_SDK_IVE_PASSLINECOUNT_INFO_T[] passLineInfo;
        public GUID chlId; // 通道的GUID。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct SEARCHED_DEVICE_INFO
    {
        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 64)]
        public byte[] series; // 序列号。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 64)]
        public byte[] devName; // 设备名称。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 16)]
        public byte[] deviceType; // 设备类型。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 16)]
        public byte[] szproductModel; // 产品型号。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 32)]
        public byte[] szVersion; // 版本。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 16)]
        public byte[] szFactoryName; // 厂商名称。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 16)]
        public byte[] szEthName; // 网络名称。
        public UInt16 netport; // 网络端口。
        public UInt16 nHttpPort; // http端口。
        public UInt32 ipaddr; // ip地址。
        public UInt32 gateway; // 网关。
        public UInt32 netmask; // 掩码。
        public UInt32 dns1; // dns1。
        public UInt32 dns2; // dns2。
        public UInt16 nChannelCount; // NVR通道数。
        public UInt32 dwSecondIP; // 从IP地址。
        public UInt32 dwSecondMask; // 从掩码。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_NVR_DISKREC_DATE_ITEM
    {
        public UInt32 diskCount; // 硬盘数量。
        public UInt32 diskIndex; // 硬盘索引号。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 16)]
        public byte[] szDiskSizeGB; // 硬盘大小，单位GB。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 32)]
        public byte[] szStartDate; // 录像开始日期，YYYY-MM-DD格式。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 32)]
        public byte[] szEndDate; // 录像结束日期，YYYY-MM-DD格式。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct REG_LOGIN_INFO
    {
        public UInt32 deviceId; // 注册设备id。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 36)]
        public byte[] m_szUserName; // 注册设备用户名。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 36)]
        public byte[] m_szPasswd; // 注册设备密码。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_VEHICLE_PIC_INFO
    {
        public UInt32 vehicleId; // 车辆ID。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 32)]
        public byte[] plate; // 车牌号码。
        public UInt64 lTime; // 时间。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_USER_GROUP
    {
        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 48)]
        public byte[] szGroupGuid; // 组GUID。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 128)]
        public byte[] szGroupName; // 组名。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NVRChlInfoStruct
    {
        public Int32 softwareVersion; // 软件版本。
        public Int32 productType; // 产品型号。
        public Int32 deviceType; // 设备类型。
        public Int32 supportSoftEncrypt; // 是否支持软件加密，1：支持；0：不支持。

        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
        public string detailedSoftwareVersion; // 详细软件版本。

        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
        public string mac; // MAC地址。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NVRChlListStruct
    {
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
        public struct ChlListItem
        {
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
            public string guid;
        }

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.Struct, SizeConst = 20)]
        public ChlListItem[] chlList; // 通道guid列表。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_USER_INFO
    {
        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 36)]
        public byte[] m_szUserName; // 用户名称。
        public NET_SDK_USER_GROUP szGroup; // 用户组。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 64)]
        public byte[] m_szEmail; // Email。
        public Boolean m_szEnabled; // 可用状态。
        public Boolean m_szAllowModifyPassword; // 是否允许修改密码。
        public Boolean m_szClosePermissionControl; // 是否关闭权限控制。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_VSD_PICTURE_INFO
    {
        public Int32 iWidth; // 图片宽。
        public Int32 iHeight; // 图片高。
        public Int32 iPicFormat; // 图片格式，0：JPG；1：YUV
        public Int32 iPicSize; // 图片大小。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4, Size = 260)]
    public unsafe struct NET_SDK_IVE_VSD_TARGET_BIKE
    {
        public UInt32 dwBikeType; // 类型，0：未知；1：自行车；2：电瓶车；3：摩托车；4：三轮车。
        public fixed UInt32 byReserve[64];
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4, Size = 272)]
    public unsafe struct NET_SDK_IVE_VSD_TARGET_CAR
    {
        public UInt32 byColor; // 颜色 0:未知 1:红 2:橙 3:黄 4:绿 5:蓝 6:青 7:紫 8:黑 9:白 10:银 11:灰 12:金 13:棕。
        public UInt32 byYear; // 年款 0:未知 1:2008年 2:2009年 3:2010年 4:2011年 5:2012年 6:2013年 7:2014年 8:2015年 9:2016年 10:2017年 11:2018年。
        public UInt32 byType; // 类型 0:未知 1:轿车 2:SUV 3:MPV 4:跑车 5:面包车 6:大巴 7:校车 8:公交车 9:轻客车 10:皮卡 11:货车 12:专用车。
        public UInt32 byReserve1; // 预留字段。

        public fixed byte szBrand[64]; // 品牌。

        public fixed byte szModel[64]; // 型号。
        public UInt32 dwBrandType; // 品牌。
        public UInt32 dwModelType; // 型号。

        public fixed byte szReserve[120]; // 预留字段。

    }

    [StructLayout(LayoutKind.Sequential, Pack = 4, Size = 1088)]
    public unsafe struct NET_SDK_IVE_VSD_TARGET_PERSON
    {
        public UInt32 byGender; // 性别 0:未知 1:男 2:女。
        public UInt32 byAge; // 年龄 0:未知 1:婴幼儿(<7) 2:少年(7-18) 3:青年(18-40) 4:中年(41-60) 5:老年(>60)。
        public UInt32 byOrient; // 方向 0:未知 1:正面 2:背面 3:侧面。
        public UInt32 byHat; // 帽子 0:未知 1:普通帽子 2:未戴帽子。
        public UInt32 byGlasses; // 眼镜 0:未知 1:戴眼镜 2:未戴眼镜。
        public UInt32 byBackpack; // 背包 0:未知 1:有背包 2:没有背包。
        public UInt32 byShoulderbag; // 单肩包 0:未知 1:有单肩包 2:没有单肩包。
        public UInt32 byUpperlength; // 上衣长度 0:未知 1:上身短袖 2:上身长袖。
        public UInt32 byLowerlength; // 下衣长度 0:未知 1:下身短裤 2:下身长裤。
        public UInt32 byUppercolor; // 上身颜色 0:未知 1:红 2:橙 3:黄 4:绿 5:蓝 6:青 7:紫 8:黑 9:白 10:银 11:灰 12:金 13:棕。
        public UInt32 byLowercolor; // 下身颜色 0:未知 1:红 2:橙 3:黄 4:绿 5:蓝 6:青 7:紫 8:黑 9:白 10:银 11:灰 12:金 13:棕。
        public UInt32 bySkirt; // 裙子 0:未知 1:穿裙子 2:未穿裙子。
        public UInt32 byMask; // 口罩 0:未知 1:戴口罩 2:未戴口罩。
        public fixed UInt32 byReserve[259]; // 预留字段。
    }

    [StructLayout(LayoutKind.Explicit, Pack = 4, Size = 1088)]
    public struct NET_SDK_IVE_VSD_TARGET_UNION
    {
        [FieldOffset(0)]
        public NET_SDK_IVE_VSD_TARGET_PERSON person; // 人
        [FieldOffset(0)]
        public NET_SDK_IVE_VSD_TARGET_CAR car; // 车
        [FieldOffset(0)]
        public NET_SDK_IVE_VSD_TARGET_BIKE bike; // 非
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_VSD_TARGET_INFO
    {
        public UInt32 targetId; // 目标ID。
        public UInt32 targetType; // 属性类型，1：person；2：car；4：bike。
        public UInt32 dataLen; // 目标图数据长度。
        public RECTANGLE pos; // 目标矩形框。
        public Int32 width; // 图片宽.。
        public Int32 height; // 图片高.。
        public Int32 picFormat; // 图片格式，0：JPG；1：YUV
        public NET_SDK_IVE_VSD_TARGET_UNION targetUnion; // 目标属性。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_VSD_HEAD_INFO
    {
        public UInt32 count; // 个数。
        public UInt32 channel; // 通道。
        public UInt32 relativeTick; // 时间戳。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct POINT_16
    {
        public Int16 X; // X坐标。
        public Int16 Y; // Y坐标。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct RECT_16
    {
        public Int16 left; // 左上角X坐标。
        public Int16 top; // 左上角Y坐标。
        public Int16 right; // 右下角X坐标。
        public Int16 bottom; // 右下角Y坐标。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct TEMPERATURE_ALARM_INFO_NEW
    {
        public UInt32 dwRuleID; // 规则ID。
        public POINT_16 MaxTemperPos; // 温度最高点位置。
        public Int32 nMaxTemper; // 温度最高点的温度。
        public POINT_16 MinTemperPos; // 温度最低点位置。
        public Int32 nMinTemper; // 温度最低点的温度。
        public Int32 nAverageTemper; // 平均温度。
        public UInt32 dwDegreeUnit; // 温度单位，0：摄氏度；1：华氏度。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 64)]
        public byte[] szRuleName; // 规则名。
        public UInt32 dwRuleType; // 规则类型，0：点；1：线；2：面。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U4, SizeConst = 16)]
        public UInt32[] dwReserve; // 预留字段。
        public UInt16 usPolylinePointPos; // 多段线描述点开始位置。
        public UInt16 usPolylinePointNum; // 多段线描述点数量。
        public Int32 chanel; // 对应的通道号。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct FIREPOINT_EVNET_INFO_T
    {
        public UInt32 dwTargetID; // 目标ID。
        public byte ucStatus; // 状态，0：none；1：start；2：end；3：procedure。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 3)]
        public byte[] ucReverse; // 预留字段。
        public RECT_16 Rect16; // 目标矩形框。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U4, SizeConst = 32)]
        public UInt32[] dwReverse; // 预留字段。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_ALRAM_OUT_STATUS
    {
        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 64)]
        public byte[] szName; // 报警输出名称。
        public Boolean bOnlineStatus; // 报警输出通道是否在线。
        public Boolean bSwitch; // 报警状态，TRUE：正在报警；FALSE：表示未在报警。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct VEHICE_PLATE_INFO
    {
        public UInt32 dwPlateID; // 车牌ID，作为标识用。
        public UInt32 dwEncryptVer; // 加密版本。
        public UInt32 plateCharCount; // 车牌字符个数。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 64)]
        public byte[] plate; // 车牌号码, utf8编码。
        public RECT_16 Rect16; // 车牌矩形框。
        public UInt32 plateConfidence; // 置信度。
        public UInt32 plateIntensity; // 车牌亮度。
        public byte plateColor; // 车牌颜色，1-蓝色 2-黑色 3-黄色 4-白色 5-绿色 6-红色 7-灰色 8-紫色(KISE)。
        public byte plateStyle; // 车辆类型。
        public byte PlateColorRate; // 颜色匹配程度。
        public byte vehicleColor; // 车身颜色。
        public UInt32 dwBrand; // 车辆品牌。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 32)]
        public byte[] owner; // 车主名。
        public Int32 listType; // 名单类型。
        public UInt32 dwStartTime; // 开始时间 1970年开始的秒数。
        public UInt32 dwEndTime; // 结束时间。
        public GUID chlId; // 通道GUID。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_AUDIO_ABNORMAL_INFO_T
    {
        public Int32 nSoundLevel; // 声音强度。
        public Int32 nBackgroundLevel; // 背景音强度，（IPC中没有返回）。
        public byte byAlarm; // 是否告警。
        public byte byAbnormalType; // 异常类型，0:初始值；1:陡升，2:陡降；3:拾音异常。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 2)]
        public byte[] byReverse; // 预留字段。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_TRAIECT_RECT
    {
        public GUID nodeChlID; // 指通道节点的ID。
        public UInt32 count; // 个数。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.Struct, SizeConst = 32)]
        public RECTANGLE[] rect;

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 124)]
        public byte[] byReserve; // 保留字段,对齐。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_RECORD_DEVICE
    {
        public GUID nodeChlID; // 指通道节点的ID。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 36)]
        public byte[] deviceName; // 设备名称。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_BINOCULARCOUNT_T
    {
        public UInt32 enterPersonCount;              // 进入人数(成人+儿童数)，同osd显示
        public UInt32 enterChildCount;               // 进入儿童数，同osd显示
        public UInt32 leavePersonCount;              // 离开人数(成人+儿童数)，同osd显示
        public UInt32 leaveChildCount;               // 离开儿童数，同osd显示
        public UInt32 existPersonCount;              // 留存人数(成人+儿童数)，同osd显示
        public UInt32 existChildCount;               // 留存儿童数，同osd显示
        public UInt32 globalEnterChildCounter;       // 总进入儿童数，一直累计，方便对接方做增量计算
        public UInt32 globalEnterPersonCounter;      // 总进入人数(成人+儿童)，一直累计，方便对接方做增量计算
        public UInt32 globalLeaveChildCounter;       // 总离开儿童数，一直累计，方便对接方做增量计算
        public UInt32 globalLeavePersonCounter;      // 总离开人数(成人+儿童)，一直累计，方便对接方做增量计算
        public UInt64 releativePts;                 // 相对时间戳
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_BINOCULARCOUNT_INFO_T
    {
        public UInt32 eventId;                       // 事件ID
        public byte status;                        // 报警状态, 0:none 1:start 2:end 3:procedure
        public byte eventDirection;                // 事件方向 1:进入, 2:离开
        public byte type;                          // 报警类型
        public byte targetType;                    // 目标类型 1:成人, 2:儿童
        public UInt32 targetId;                      // 目标ID
        public RECT_16 rect;                       // 目标矩形框
        public UInt32 ruleId;                        // 规则ID
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_BINOCULARCOUNT_RULE_T
    {
        public UInt32 ruleId;                        // 规则ID
        public UInt32 ruleType;                      // 规则类型, 0:线规则, 1:区域规则
        public UInt32 direction;                     // 规则方向, 1:任意方向, 2:从右到左, 从下到上, 3:从左到右, 从上到下
        public UInt32 rulePointNumA;                 // 线规则坐标, 如果为区域规则, 则为A区域
        public UInt32 rulePointNumB;                 // 线规则类型, 此数据为0
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_IMAGEDESC_T
    {
        public UInt32 type;                          // 图像类型, 0: JPG, 1: YUV
        public UInt32 status;                        // 状态, 0: INVALID, 1: VALID, 2: SAVED
        public UInt32 width;                         // 图像宽度
        public UInt32 height;                        // 图像高度
        public UInt32 dataLen;                       // 图像数据长度
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_DEVICE_INFO
    {
        public UInt32 iSize; // 本结构体长度。
        public UInt32 deviceID; // 设备ID(0~255)。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 64)]
        public byte[] deviceNo; // 设备序列号，可能使用字母。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 64)]
        public byte[] deviceName; // 设备名称（注意考虑双字节字符）。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 64)]
        public byte[] firmwareVersion; // 软件版本号。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 64)]
        public byte[] firmwareBuildDate; // 软件创建日期。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 64)]
        public byte[] hardwareVersion; // 硬件版本。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 64)]
        public byte[] kernelVersion; // 系统内核版本。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 64)]
        public byte[] mcuVersion; // MCU版本。
        public byte audioNum; // 音频数目。
        public byte localVideoInNum; // 本地视频输入通道数目。
        public byte netVideoInNum; // 网络视频输入通道数。
        public byte sensorInNum; // 输入传感器数目。
        public byte relayOutNum; // 输出继电器数目。
        public byte rs232Num; // 232遥感通道数。
        public byte rs485Num; // 485遥感通道数。
        public byte networkPortNum; // 网络端口数目。
        public byte diskCtrlNum; // 硬盘控制数目。
        public byte DiskNum; // 硬盘数目。
        public byte vgaNum; // 显示器数目。
        public byte usbNum; // USB插口数目。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_BASIC_CONFIG
    {
        public UInt32 iSize; // 本结构体长度。
        public UInt32 videoFormat; // 视频制式，取值参考DD_VIDEO_FORMAT。
        public UInt32 videoOut; // 视频输出设备。
        public UInt32 videoOutResolution; // 输出分辨率，取值参考DD_VGA_RESOLUTION。
        public UInt32 VGARefresh; // VGA刷新率。
        public UInt32 screensaver; // 屏保时间（零表示不开启）。
        public UInt32 deviceLanguage; // 系统语言。
        public UInt32 passwordCheck; // 是否开启密码检查。
        public UInt32 RecycleRecord; // 是否允许覆盖录像。
        public UInt32 videoFormatMask; // 支持的视频制式掩码（只读），取值为DD_VIDEO_FORMAT定义数据的掩码组合。
        public UInt32 videoOutMask; // 支持的视频输出设备掩码（只读）。
        public UInt32 videoOutResolutionMask; // 支持的视频输出设备分辨率掩码（只读），取值为DD_VGA_RESOLUTION定义数据的掩码组合。
        public UInt32 languageMask; // 支持的语言掩码（只读）。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_DATE_TIME_CONFIG
    {
        public UInt32 iSize; // 本结构体长度
        public byte dateFormat; // 日期格式，取值为DD_DATE_MODE
        public byte timeFormat; // 时间格式，12代表12小时制，24代表24小时制
        public byte timeZone; // 时区，取值为DD_TIME_ZOME_NAME
        public byte enableNTP; // 是否开启NTP同步服务
        public UInt16 ntpPort; // NTP端口
        public byte daylightSwitch; // only n9000
        public byte recv; // 预留。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 260)]
        public byte[] ntpServerAddr; // NTP服务器地址
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_DAYLIGHT_INFO
    {
        public byte InMonth; // 第几月进入DST。
        public byte InMday; // 第几日进入DST（日期方式有效）。
        public byte OutMonth; // 第几月出DST。
        public byte OutMday; // 第几日出DST（日期方式有效）。
        public byte InWeekIndex; // 第几周进入DST（周方式有效）。
        public byte InWday; // 星期几进入DST（周方式有效）。
        public byte OutWeekIndex; // 第几周出DST（周方式有效）。
        public byte OutWday; // 星期几出DST（周方式有效）。
        public UInt16 InYear; // 进入DST的年份，不定有用，但是放在此，刚好可以对齐结构体，所以保留。
        public UInt16 OutYear; // 出DST的年份，不定有用，但是放在此，刚好可以对齐结构体，所以保留。
        public UInt16 enable; // 是否开启夏令时功能。
        public UInt16 type; // 夏令时设置方式：周或者日期方式。
        public UInt32 InSecond; // 进入DST一天内的秒偏移（0～86399），可转换成时分秒。
        public UInt32 OutSecond; // 出DST一天内的秒偏移（0～86399），可转换成时分秒。
        public UInt32 offSet; // 夏令时的偏移量（0～86399）秒。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_LIVE_VIDEO_GROUP
    {
        public UInt16 holdTime; // 停留时间（秒）,零表示无效。
        public UInt16 channelNum; // 有效通道数目（只读）。
        public UInt32 splitMode; // 分割模式，取值参考DD_VIEW_SPLIT_MODE。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 128)]
        public byte[] channel; // 各区域对应的通道编号，数组下标代表通道编号，元素值代表窗体区域编号，0xff表示该通道无效。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_LIVE_AUDIO_GROUP
    {
        public UInt16 holdTime; // 停留时间（秒）,零表示无效。
        public byte volume; // 音量（0~100)。
        public byte channel; // 通道编号。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_LIVE_DISPLAY
    {
        public UInt32 iSize; // 本结构体长度。
        public UInt32 showTime; // 是否显示系统时间。
        public UInt32 showNetwork; // 是否显示网络状态。
        public UInt32 showHDD; // 是否显示硬盘信息。
        public UInt32 showUSB; // 是否显示移动存储器信息。
        public UInt16 alarmInNum; // 报警输入数目（只读）。
        public UInt16 alarmOutNum; // 报警输出数目（只读）。
        public UInt32 showAlarmIn; // 是否显示报警输入信息。
        public UInt32 showAlarmOut; // 是否显示报警输出信息。
        public UInt32 cameraNum; // 有效通道数目（只读）。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 128)]
        public byte[] showCameraName; // 是否显示通道名称。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 128)]
        public byte[] showRecordStatus; // 是否显示录像状态。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_CHANNEL_CONFIG
    {
        public UInt32 iSize; // 本结构体长度。
        public UInt32 hide; // 是否隐藏通道。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 132)]
        public byte[] name; // 通道名称。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_VIDEO_COLOR
    {
        public UInt32 startTime; // 此套色彩对应的开始时间（一天内相对时间）。
        public byte brightness; // 亮度。
        public byte hue; // 色度。
        public byte saturation; // 饱和度。
        public byte contrast; // 对比度。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_VIDEO_COLOR_CONFIG
    {
        public UInt32 iSize; // 本结构体长度。
        public UInt32 usedNum; // 使用的方案数目，默认为1。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.Struct, SizeConst = 3)]
        public DD_VIDEO_COLOR[] videoColor;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_POSITION
    {
        public UInt16 x; // 横坐标。
        public UInt16 y; // 纵坐标。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_AREA
    {
        public UInt16 x; // 横坐标，取值范围0~99。
        public UInt16 y; // 纵坐标，取值范围0~99。
        public UInt16 cx; // 宽度，取值范围1~100。
        public UInt16 cy; // 高度，取值范围1~100。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_VIDEO_OSD_CONFIG
    {
        public UInt32 iSize; //  本结构体长度。
        public byte enableCameraName; //  叠加通道名称。
        public byte enableTimeStamp; //  叠加时间戳。
        public byte enableTimeStampWithWeek; //  时间戳上加星期。
        public byte enableDefineText; //  叠加自定义文本。
        public DD_POSITION cameraName; //  通道名称的位置。
        public DD_POSITION timeStamp; //  时间戳的位置。
        public DD_POSITION defineText; //  自定义文本的位置。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 64)]
        public byte[] cameraNameText; //  叠加通道名。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 64)]
        public byte[] text; //  自定义文本。
        public byte timeFormat; //  时间格式。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 3)]
        public byte[] recv; //  预留字段。

        public struct DD_VIDEO_OSD_CONFIG_cover
        {
            public UInt32 enable; // 区域覆盖是否有效。
            public DD_AREA area; // 区域参数。
        }

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.Struct, SizeConst = 3)]
        public DD_VIDEO_OSD_CONFIG_cover[] cover; // 覆盖的区域参数。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_ENCODE_CONFIG
    {
        public UInt32 iSize; // 本结构体长度。
        public UInt16 resolution; // 分辨率，取值参考DD_VIDEO_SIZE。
        public UInt16 rate; // 帧率。
        public UInt16 encodeType; // 编码类型，取值参考DD_VIDEO_ENCODE_MODE。
        public UInt16 quality; // 画质，取值参考DD_IMAGE_QUALITY。
        public UInt16 minBitrate; // 码流下限，单位为kbps。
        public UInt16 maxBitrate; // 码流上限，单位为kbps。
        public UInt16 gop; // I帧间隔。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_ENCODE_CONFIG_N9000
    {
        public UInt32 iSize; // 本结构体长度。
        public UInt32 resolution; // 分辨率，取值参考DD_VIDEO_SIZE。
        public UInt16 rate; // 帧率。
        public UInt16 encodeType; // 编码类型，取值参考DD_VIDEO_ENCODE_MODE。
        public UInt16 quality; // 画质，取值参考DD_IMAGE_QUALITY。
        public UInt16 minBitrate; // 码流下限，单位为kbps。
        public UInt16 maxBitrate; // 码流上限，单位为kbps。
        public UInt16 encodeFormat; // 编码264或265，参考DD_VIDEO_ENCODE_FORMAT。
        public UInt16 gop; // I帧间隔。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_ENCODE_CONFIG_EX
    {
        public UInt32 iSize; // 本结构体长度。
        public UInt32 resolution; // 分辨率，取值参考DD_VIDEO_SIZE。
        public UInt16 rate; // 帧率。
        public UInt16 encodeType; // 编码类型，取值参考DD_VIDEO_ENCODE_MODE。
        public UInt16 quality; // 画质，取值参考DD_IMAGE_QUALITY。
        public UInt16 minBitrate; // 码流下限，单位为kbps。
        public UInt16 maxBitrate; // 码流上限，单位为kbps。
        public UInt16 bitrate; // 码率。
        public UInt16 encodeFormat; // 编码264或265，参考DD_VIDEO_ENCODE_FORMAT。
        public UInt16 gop; // I帧间隔。
        public UInt16 minGop; // I帧间隔最小值。
        public UInt16 maxGop; // I帧间隔最大值。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 8)]
        public byte[] recv; // 保留字节。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_ENCODE_CONFIG_N9000_Ex
    {
        public UInt32 iSize; // 本结构体长度。
        public UInt32 resolution; // 分辨率，取值参考DD_VIDEO_SIZE。
        public UInt16 rate; // 帧率。
        public UInt16 encodeType; // 编码类型，取值参考DD_VIDEO_ENCODE_MODE。
        public UInt16 quality; // 画质，取值参考DD_IMAGE_QUALITY。
        public UInt16 minBitrate; // 码流下限。
        public UInt16 maxBitrate; // 码流上限。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U2, SizeConst = 16)]
        public UInt16[] bitrateRange; // 支持的码率项。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_ENCODE_CONFIG_SUPPORT
    {
        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.Struct, SizeConst = 7)]
        public DD_ENCODE_CONFIG[] encodeConfig;
        public UInt32 num; // 设备实际支持的编码配置个数。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_RECORD_CONFIG
    {
        public UInt32 iSize; // 本结构体长度。
        public byte bOnlyVideo; // 录制视频（仅视频）。
        public byte bWithAudio; // 录制音频（基于录制视频的基础上）。
        public byte bindAudioChannel; // 对应的音频通道（不一定和视频通道编号一致）。
        public byte bRedundancy; // 是否冗余录制。
        public UInt16 preAlarmTime; // 警前录像时间。
        public UInt16 postAlarmTime; // 警后录像时间。
        public UInt16 expired; // 录像过期时间。
        public UInt16 recv; // 保留字节。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_RECORD_CONFIG_MASK
    {
        public UInt32 iSize; // 本结构体长度。
        public byte bindAudioChannel; // 是否支持视音频通道绑定。
        public byte bRedundancy; // 是否支持冗余录制。
        public byte recv1; // 保留字节。
        public byte recv2; // 保留字节。
        public UInt16 minPreAlarmTime; // 最小警前录像时间。
        public UInt16 maxPreAlarmTime; // 最大警前录像时间。
        public UInt16 minPostAlarmTime; // 最小警后录像时间。
        public UInt16 maxPostAlarmTime; // 最大警后录像时间。
        public UInt16 minExpired; // 最小录像数据过期时间。
        public UInt16 maxExpired; // 最大录像数据过期时间。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_DATE_SCHEDULE
    {
        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U8, SizeConst = 24)]
        public UInt64[] hour; // 日排程结构，24代表24小时，unsigned long long的每一位代表每一分钟的状态。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_WEEK_SCHEDULE
    {
        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.Struct, SizeConst = 7)]
        public DD_DATE_SCHEDULE[] week;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_NETWORK_IP_CONFIG
    {
        public UInt32 iSize; // 本结构体长度。
        public UInt32 useDHCP; // 是否使用动态网络地址。
        public UInt32 IP; // 网络地址。
        public UInt32 subnetMask; // 子网掩码。
        public UInt32 gateway; // 网关。
        public UInt32 preferredDNS; // 主网络域名服务器地址。
        public UInt32 alternateDNS; // 从网络域名服务器地址。
        public UInt32 usePPPoE; // 是否使用PPPoE。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 132)]
        public byte[] account; // PPPoE的帐号。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 132)]
        public byte[] password; // PPPoE的密码。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_NETWORK_ADVANCE_CONFIG
    {
        public UInt32 iSize; // 本结构体长度。
        public byte bMessagePort; // 是否支持消息端口（只读）。
        public byte bAlarmPort; // 是否支持报警端口（只读）。
        public byte bMultiCastIP; // 是否支持多播地址（只读）。
        public byte bMTUByteNum; // 是否支持MTU字节数（只读）。
        public UInt16 httpPort; // HTTP端口。
        public UInt16 datePort; // 数据端口。
        public UInt16 messagePort; // 消息命令端口。
        public UInt16 alarmPort; // 报警端口。
        public UInt16 maxOnlineUserNum; // 支持的最大在线用户数目（只读）。
        public UInt16 OnlineUserNum; // 在线用户数目。
        public UInt32 multiCastIP; // 多播地址。
        public UInt32 mtuByteNum; // MTU字节数。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_DDNS_CONFIG
    {
        public UInt32 iSize; // 本结构体长度。
        public UInt16 enable; // 是否启用DDNS。
        public UInt16 interval; // 上报更新周期。
        public UInt32 useDDNSServer; // 使用的DDNS服务器类型或者地址。
        public UInt32 userHostDomain; // 是否服务器主机域名。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 132)]
        public byte[] userName; // DDNS帐号。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 132)]
        public byte[] password; // DDNS密码。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 260)]
        public byte[] hostDomain; // 服务器主机域名（对应某个协议，可以指定服务器）。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_DDNS_SERVER_INFO
    {
        public byte DDNSID; // 对应的服务器ID   ID大于0对应的服务器名称才有效。
        public byte supportproperty; // 支持的除用户名密码外的其它属性的MASK，NCFG_ENUM_DDNS_SUPPORT_PROPERTY。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 2)]
        public byte[] noused; // 未启用的DDNS服务器。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 64)]
        public byte[] DDNSServerName; // DDNS服务器的地址。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_SMTP_CONFIG
    {
        public UInt32 iSize; // 本结构体长度。
        public UInt16 port; // 邮件服务端口。
        public UInt16 enableSSL; // 是否启用SSL检查。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 260)]
        public byte[] server; // 发送服务器地址。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 260)]
        public byte[] sendAddress; // 发送邮件地址。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 132)]
        public byte[] password; // 帐号密码。
        public UInt32 enableRecvAddrNum; // 可用的接收地址数目（只读）。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 3)]
        public byte[] receiveAddress; // 接收地址列表。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_AUTO_REPORT
    {
        public UInt32 bUse; // 是否启用自动上报注册功能。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 256)]
        public byte[] host; // 注册的平台服务器地址。
        public UInt32 dwPort; // 注册的平台服务器端口。
        public UInt32 ID; // 分配的注册ID。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_ACCOUNT_CONFIG
    {
        public UInt32 iSize; // 本结构体长度。
        public UInt32 enable; // 是否启用该帐号。
        public UInt32 bindMAC; // 是否绑定物理地址。
        public UInt32 group; // 所属群组，取值参考DD_USER_GROUP。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 8)]
        public byte[] MAC; // 被绑定的物理地址。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 132)]
        public byte[] name; // 用户名称。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 132)]
        public byte[] password; // 帐号密码。
        public byte logSearch; // 日志搜索权限。
        public byte systemSetup; // 系统配置。
        public byte fileManagement; // 文件管理。
        public byte diskManagement; // 磁盘管理。
        public byte remoteLogin; // 远程登入。
        public byte twoWayAudio; // 语音对讲。
        public byte systemMaintain; // 系统维护。
        public byte OnlineUserManagement; // 在线用户管理。
        public byte shutdown; // 关机或者重启。
        public byte alarmOutCtrl; // 报警输出控制。
        public byte netAlarm; // 网络报警。
        public byte netSerialCtrl; // 网络串口控制。
        public byte authLive; // 现场预览。
        public byte authRecord; // 本地录像。
        public byte authPlayback; // 本地检索回放。
        public byte authBackup; // 本地备份。
        public byte authPTZ; // 本地云台。
        public byte netAuthView; // 现场控制。
        public byte netauthRecord; // 远程录像。
        public byte netauthPlayback; // 远程现场回放。
        public byte netauthBackup; // 远程备份。
        public byte netauthPTZ; // 远程云台。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 2)]
        public byte[] recv; // 保留字节。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 16)]
        public byte[] authLiveCH; // 现场预览通道。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 16)]
        public byte[] authRecordCH; // 本地手动录像。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 16)]
        public byte[] authPlaybackCH; // 本地检索及回放。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 16)]
        public byte[] authBackupCH; // 本地备份。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 16)]
        public byte[] authPTZCH; // 本地云台控制。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 16)]
        public byte[] netAuthViewCH; // 远程现场预览。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 16)]
        public byte[] netAuthRecordCH; // 远程手动录像。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 16)]
        public byte[] netAuthPlaybackCH; // 远程回放。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 16)]
        public byte[] netAuthBackupCH; // 远程备份。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 16)]
        public byte[] netAuthPTZCH; // 远程云台控制。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_TRIGGER_ALARM_OUT
    {
        public byte toBuzzer; // 触发蜂鸣器报警。
        public byte ShowFullScreen; // 触发大画面报警（通道号，0xff为不触发）。
        public byte sendEmail; // 发送邮件。
        public byte toUploadToAlarmCentre; // 上传到报警中心。
        public UInt32 toAlarmOut; // 报警输出（比特位对应输出设备）。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_TRIGGER_RECORD
    {
        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 16)]
        public byte[] snapCH; // 触发抓图。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 16)]
        public byte[] recordCH; // 触发录像。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_TRIGGER_PTZ
    {
        public byte toPTZType; // 联动类型（预置点、巡航线、轨迹）DD_PTZ_TYPE。
        public byte toIndex; // 联动的（预置点、巡航线、轨迹）编号。
        public byte backIndex; // 联动的返回（预置点、巡航线、轨迹）编号。
        public byte recv; // 保留字节。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_SENSOR_CONFIG
    {
        public UInt32 iSize; // 本结构体长度。
        public byte enable; // 是否启用侦测。
        public byte bNO; // 设备类型：常开或者常闭。
        public UInt16 holdTime; // 延迟时间。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 132)]
        public byte[] name; // 设备名称。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_MOTION_AREA
    {
        public UInt32 sensitivity; // 灵敏度（0～7），数字越大灵敏度越高。
        public UInt16 widthNum; // 区域的横向栅格数目。
        public UInt16 heightNum; // 区域的纵向栅格数目。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 68)]
        public byte[] area; // 区域的栅格掩码数据，兼容1920x1080，每块8X8大小。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_MOTION_CONFIG
    {
        public UInt32 iSize; // 本结构体长度。
        public byte enable; // 是否启用移动侦测。
        public byte recv; // 保留字节。
        public UInt16 holdTime; // 延迟时间。
        public DD_MOTION_AREA area; // 区域设置。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_BUZZER_CONFIG
    {
        public byte enable; // 蜂鸣器启用开关。
        public byte recv; // 保留字节。
        public UInt16 holdTime; // 延迟时间。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_RELAY_CONFIG
    {
        public byte enable; // 报警输出设备启用开关。
        public byte recv; // 保留字节。
        public UInt16 holdTime; // 延迟时间。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 132)]
        public byte[] name; // 设备名称。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_SERIAL_CONFIG
    {
        public UInt32 baudRate; // 波特率。
        public UInt32 dataBit; // 数据位。
        public UInt32 stopBit; // 停止位。
        public UInt32 parity; // 奇偶校验位。
        public UInt32 dataFlowControl; // 数据流控制。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_PTZ_CONFIG
    {
        public UInt32 iSize; // 本结构体长度。
        public byte enable; // 是否启用云台功能。
        public byte address; // 地址。
        public byte recv1; // 保留字节。
        public byte recv2; // 保留字节。
        public UInt32 protocol; // 协议。
        public DD_SERIAL_CONFIG serial; // 串口。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_PTZ_PROTOCOL_INFO
    {
        public UInt32 protocolID; // 对应的协议类型ID。
        public UInt32 protocolProperty; // 支持的除ID、波特率之外的其它属性的MASK,比如是否支持轨迹等特殊属性。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 64)]
        public byte[] ProtocolName; // 协议名称。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_PTZ_PRESET_CONFIG
    {
        public UInt32 iSize; // 本结构体长度。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 128)]
        public byte[] enablePreset; // 预置点掩码。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_CONFIG_ITEM_HEAD
    {
        public UInt16 itemID; // ID。
        public UInt16 num; // 元素数目，比如多少个通道，每个通道对应一个元素。
        public UInt16 subLen; // 每个元素的长度。
        public UInt16 recv; // 保留字节。
        public UInt32 len; // 数据总长度。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_CONFIG_BLOCK_HEAD
    {
        public UInt32 biSize; // 本结构体长度。
        public UInt32 ItemNum; // 元素数目。
        public UInt32 netcfgver; // 当前定义的版本号，设备端固定传输DD_CONFIG_VERSION，客户端根据需要动态判断。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_CONFIG_ITEM_HEAD_EX
    {
        public DD_CONFIG_ITEM_HEAD item_head; // 配置头信息。
        public UInt32 start_pos; // 文件中偏移。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_ALARM_STATUS_INFO
    {
        public UInt32 iSize; // 本结构体长度。
        public Int32 chanl; // 报警通道，跟通道无关的报警是-1， 跟通道相关的是通道，io之类的报警是个数。
        public UInt32 alarmType; // 报警事件 NET_SDK_N9000_ALARM_TYPE。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_ALARM_STATUS_INFO_Ex
    {
        public UInt32 iSize; // 本结构体长度。
        public Int32 index; // 报警通道，跟通道无关的报警是-1， 跟通道相关的是通道，io之类的报警是个数。
        public UInt32 alarmType; // 报警事件类型，NET_SDK_N9000_ALARM_TYPE_RAID_SUBHEALTH：阵列亚健康 NET_SDK_N9000_ALARM_TYPE_RAID_UNAVAILABLE：阵列不可用。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 32)]
        public byte[] alarmNode; // 报警节点。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 32)]
        public byte[] recv; // 保留字节
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_NETWORK_PLATFORM
    {
        public UInt32 CurrentPlat; // 当前平台，默认为1，表示平台软件，2表示国标。
        public UInt32 Switcher; // 平台软件，1表示启用，0表示未启用。
        public UInt32 Port; // 平台软件，端口。
        public UInt32 ReportId; // 平台软件，设备ID。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 16)]
        public byte[] szAddress; // 平台软件，ip地址。
        public UInt32 SwitchGB; // 国标，1表示启用，0表示未启用。
        public UInt32 PortGB; // 国标，端口。
        public UInt32 uLocalPort; // 国标，本地端口。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 16)]
        public byte[] szRelm; // 国标，sip服务器域。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 16)]
        public byte[] szAddressGB; // 国标，地址。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 16)]
        public byte[] szUserName; // 国标，用户名。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 16)]
        public byte[] szPassword; // 国标，密码。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 32)]
        public byte[] szDeviceIdGB; // 国标，设备ID。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 32)]
        public byte[] szServerIdGB; // 国标，sip服务器ID。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_SMART_VFD_CONFIG
    {
        public UInt32 iSize; // 本结构体长度。
        public byte enableFaceDetect; // 是否开启人脸检测。
        public byte enableSaveFacePicture; // 是否保存人脸图片。
        public UInt16 enableSaveSourcePicture; // 是否保存人脸检测源图片。
        public UInt32 holdTime; // 持续时间。
        public DD_POSITION startPoint; // 矩形的左上点坐标信息。
        public DD_POSITION endPoint; // 矩形的右下点坐标信息。
        public UInt32 pushModeType; // 抓拍模式，0：自动模式，不会重复抓拍， 1：以固定时间间隔进行抓拍的模式。
        public UInt32 intervalTime; // 抓拍的间隔周期，单位秒，仅在抓拍模式为1的情况下有效。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_TIME
    {
        public byte second; // Seconds after minute (0–59)。
        public byte minute; // Minutes after hour (0–59)。
        public byte hour; // Hours since midnight (0–23)。
        public byte wday; // Day of week (0–6; Sunday = 0)。
        public byte mday; // Day of month (1–31)。
        public byte month; // Month (0–11; January = 0)。
        public UInt16 year; // Year (current year minus 1900)。
        public Int32 nTotalseconds; // 总秒数。
        public Int32 nMicrosecond; // 微秒。

        public DateTime ToDateTime()
        {
            try { return new DateTime(year + 1900, month + 1, mday, hour, minute, second); }
            catch { return DateTime.MinValue; }
        }

        public static DD_TIME FromDateTime(DateTime dt)
        {
            return new DD_TIME
            {
                year = (ushort)(dt.Year - 1900),
                month = (byte)(dt.Month - 1),
                mday = (byte)dt.Day,
                hour = (byte)dt.Hour,
                minute = (byte)dt.Minute,
                second = (byte)dt.Second,
                wday = (byte)dt.DayOfWeek,
                nTotalseconds = (int)((DateTimeOffset)dt).ToUnixTimeSeconds()
            };
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_TIME_EX
    {
        public byte second; // Seconds after minute (0–59)。
        public byte minute; // Minutes after hour (0–59)。
        public byte hour; // Hours since midnight (0–23)。
        public byte wday; // Day of week (0–6; Sunday = 0)。
        public byte mday; // Day of month (1–31)。
        public byte month; // Month (1–12; January = 1)。
        public UInt16 year; // Year (current year )。
        public Int32 nTotalseconds; // 总秒数。
        public Int32 nMicrosecond; // 微秒。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_DATE
    {
        public byte mday; // day of month, (1 - 31)。
        public byte month; // month, (1 - 12)。
        public UInt16 year; // current solar year(公元年份)。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_LOG_INFO
    {
        public UInt32 majorType; // 主类型，取值参考DD_LOG_CONTENT。
        public UInt32 minorType; // 子类型，取值参考DD_LOG_TYPE。
        public UInt32 time; // 该日志发生时间。
        public UInt32 IP; // 产生该日志时用户IP。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 36)]
        public byte[] name; // 该日志对应地用户名称。
        public DD_TIME localTime; // 设备当地时间，后期填写。
        public UInt32 infoLen; // 日志信息长度。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 1024)]
        public byte[] info; // 日志信息数据。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_RECORD_LOG
    {
        public byte bLocked; // 0表示未锁定，1表示锁定。
        public byte bUnofficial; // 0表示正式记录，1表示非正式记录（即修改时间后的重叠记录）。
        public byte enableCard; // 是否使用卡号。
        public byte recv1; // 保留字节。
        public UInt16 diskIndex; // 磁盘序号。
        public UInt16 fileIndex; // 文件序号。
        public UInt16 logIndex; // 子序号。
        public UInt16 recv2; // 保留字节。
        public UInt16 deviceID; // 设备序号。
        public UInt16 cameraID; // 摄像头序号。
        public UInt32 channel; // 虚拟通道号。
        public UInt32 type; // 录像类型，取值参考DD_RECORD_TYPE。
        public UInt32 size; // 该段录像数据长度。
        public DD_TIME startTime; // 起始时间。
        public DD_TIME endTime; // 结束时间。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 32)]
        public byte[] cardNo; // 卡号。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_CRUISE_POINT_INFO
    {
        public UInt32 presetIndex; // 预置点下标（1-128）。
        public UInt32 dwellSpeed; // 巡航速度（1-8）。
        public UInt32 dwellTime; // 巡航时间（秒）。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_CH_CRUISE
    {
        public UInt32 channel; // 通道，从0开始。
        public UInt32 cruiseIndex; // 续航线下标。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 64)]
        public byte[] cruiseName; // 巡航线名称。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DD_PTZ_PRESET_CONFIG_Ex
    {
        public UInt32 channel; // 通道，从0开始。
        public UInt32 presetIndex; // 预置点下标。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 64)]
        public byte[] presetName; // 预置点名称。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct PTZ_3D_POINT_INFO
    {
        public Int32 selBeginX; // 鼠标拖选方框起始点的x坐标（相对于当前窗口左上角）。
        public Int32 selBeginY; // 鼠标拖选方框结束点的y坐标（相对于当前窗口左上角）。
        public Int32 selEndX; // 鼠标拖选方框结束点的x坐标（相对于当前窗口左上角）。
        public Int32 selEndY; // 鼠标拖选方框结束点的y坐标（相对于当前窗口左上角）。
        public Int32 displayWidth; // 图像显示区域宽度。
        public Int32 displayHeight; // 图像显示区域高度。

        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.I4, SizeConst = 2)]
        public Int32[] reserve; // 保留字段。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct RULE_POINT
    {
        public Int32 m_RulePoint_x1; // 第一个规则点横坐标。
        public Int32 m_RulePoint_y1; // 第一个规则点纵坐标。
        public Int32 m_RulePoint_x2; // 第二个规则点横坐标。
        public Int32 m_RulePoint_y2; // 第二个规则点纵坐标。
        public Int32 m_RulePoint_x3; // 第三个规则点横坐标。
        public Int32 m_RulePoint_y3; // 第三个规则点纵坐标。
        public Int32 m_RulePoint_x4; // 第四个规则点横坐标。
        public Int32 m_RulePoint_y4; // 第四个规则点纵坐标。
        public Int32 m_RulePoint_x5; // 第五个规则点横坐标。
        public Int32 m_RulePoint_y5; // 第五个规则点纵坐标。
        public Int32 m_RulePoint_x6; // 第六个规则点横坐标。
        public Int32 m_RulePoint_y6; // 第六个规则点纵坐标。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct RULE_POINT_LIST
    {
        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.Struct, SizeConst = 4)]
        public RULE_POINT[] rule_point;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct TARGET_POINT
    {
        public Int32 m_RulePoint_x1; // 目标框左上角横坐标。
        public Int32 m_RulePoint_y1; // 目标框左上角纵坐标。
        public Int32 m_RulePoint_x2; // 目标框右下角横坐标。
        public Int32 m_RulePoint_y2; // 目标框右下角纵坐标。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct DISPLAY_PORT
    {
        public UInt16 index; // 区域编号。
        public UInt16 zOrder; // Z轴显示顺序LAYOUT_LAYER。
        public UInt16 xPos; // 左上角横坐标。
        public UInt16 yPos; // 左上角纵坐标。
        public UInt16 cx; // 显示区域宽度（像素）。
        public UInt16 cy; // 显示区域高度（像素）。
        public UInt16 channel; // 通道号，从0开始。
        public UInt16 streamType; // 参考STREAM_TYPE。
        public UInt32 deviceID; // 设备ID。
        public UInt32 liveHandle; // 预览句柄，NET_SDK_LivePlay或NET_SDK_LivePlayEx的返回值。
        public DRAW_FUN_CALLBACK drawCallBackFunc; // 预览绘制回调。
        public IntPtr cbParam; // 回调参数。
    }
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_DETECT_TARGET_CFG
    {
        bool enable;                          // 是否启用。
        Int32 sensitivity;                    // 灵敏度，0-100，-1表示无此参数。
        Int32 stayAlarmThreshold;             // 触发报警时间阈值，单位s,0 ~ 10000，-1表示无此参数。
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_DETECT_RULE_CFG
    {
        NET_SDK_IVE_DETECT_TARGET_CFG personDetectCfg; // 人员检测配置。
        NET_SDK_IVE_DETECT_TARGET_CFG carDetectCfg;    // 机动车检测配置。
        NET_SDK_IVE_DETECT_TARGET_CFG motorDetectCfg;  // 非机动车检测配置。
    };

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_IVE_COMMON_CFG
    {
        bool enable;                                   // 是否启用。
        Int32 alarmHoldTime;                           // 报警持续时间，单位s，-1表示无此参数。
        Int32 stayAlarmThreshold;                      // 触发报警时间阈值，单位s，10 ~ 3600，-1表示无此参数。
        UInt32 ruleCount;                              // 规则数量。
        UInt32 ruleCfgCount;                           // 规则配置数量，NET_SDK_IVE_DETECT_RULE_CFG的个数，注意：当ruleCfgCount = 1时，表示所有规则共用同一配置,否则，表示每个规则有单独的配置。

    };

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NET_SDK_SMART_SUPPORT
    {
        bool supportAOIEntry;              // 是否支持区域进入
        bool supportAOILeave;              // 是否支持区域离开
        bool supportASD;                   // 是否支持声音异常
        bool supportAudioAlarmOut;         // 是否支持音频报警输出
        bool supportAutoTrack;             // 是否支持自动跟踪
        bool supportAvd;                   // 是否支持视频异常侦测
        bool supportBinocularCount;        // 是否支持双目统计
        bool supportCdd;                   // 是否支持人群密度检测
        bool supportCpc;                   // 是否支持人流量统计
        bool supportFire;                  // 是否支持火点检测
        bool supportHeatMap;               // 是否支持热力图
        bool supportInvokeEventTypeConfig; // 是否支持调用事件类型配置
        bool supportIpd;                   // 是否支持人员入侵侦测
        bool supportLoitering;             // 是否支持徘徊
        bool supportOsc;                   // 是否支持物品看护
        bool supportPassLine;              // 是否支持过线
        bool supportPea;                   // 是否支持区域入侵检测
        bool supportPvd;                   // 是否支持违停检测
        bool supportRegionStatistics;      // 是否支持区域统计
        bool supportTemperature;           // 是否支持温度检测
        bool supportTripwire;              // 是否支持绊线检测
        bool supportVehiclePlate;          // 是否支持车牌检测
        bool supportVfd;                   // 是否支持人脸检测
        bool supportVideoMetadata;         // 是否支持视频二级结构化
        bool supportWhiteLightAlarmOut;    // 是否支持白光报警输出
    };

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct UNLOCK_PARAM
    {
        public Int32 lockID;                // 门锁编号，从1开始，若没有对应的门锁，则开启所有的门锁。
        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 64)]
        public byte[] resv;              // 预留字段。
    };
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct CALL_RECORD
    {
        bool missedCall;            // 是否为未接来电
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
        string devName;             // 设备名称
        UInt32 callType;            // 呼叫类型, 参考ACCESS_CONTROL_CALL_TYPE
        DD_TIME recordTime;         // 记录时间
        DD_TIME startTime;          // 通话开始时间
        DD_TIME endTime;            // 通话结束时间
        GUID chlId;                 // 通道GUID
        UInt32 devType;             // 设备类型，参考 ACCESS_CONTROL_DEVICE_TYPE
        UInt32 communityNo;         // 小区号
        UInt32 sectorNo;            // 单元号
        UInt32 buildingNo;          // 楼栋号
        UInt32 unitNo;              // 房间号
        UInt32 floorNo;             // 楼层号
        UInt32 doorStationNo;       // 门号
        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 32)]
        public byte[] resv;         // 预留字段。
    };
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct CALL_RECORD_QUERY_PARAM
    {
        DD_TIME startTime;          // 开始时间
        DD_TIME endTime;            // 结束时间
        UInt32 pageIndex;           // 页码，从1开始
        UInt32 pageSize;            // 页面大小
        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 32)]
        public byte[] resv;         // 预留字段。
    };

    // NVR云升级相关信息
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct CLOUD_UPGRADE_INFO
    {
        int chlid;                  // 通道ID， -1表示NVR，其他表示NVR的通道
        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 32)]
        public byte[] state;             // 云升级状态
        int progress;               // 当前进度，下载中及转发中才会有此进度节点 万分比
        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 128)]
        public byte[] version;          // 当前版本号
        [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = 128)]
        public byte[] newVersionGUID;   // 升级版本ID 有新版本通知时才有此节点
    };

    #endregion 结构体，枚举定义

    public class DevSdkHelper
    {
        #region 常量 const
        public const string DVR_NET_SDK = "DVR_NET_SDK.dll";
        public const string Video_Display_SDK = "VideoDisplaySDK.dll";
        public const Int32 DD_MAX_CAMERA_NAME_LEN = 64;
        public const Int32 DD_MAX_CAMERA_NAME_BUF_LEN = (DD_MAX_CAMERA_NAME_LEN * 2) + 4;
        public const Int32 DD_MAX_NAME_LEN = 64;
        public const Int32 DD_MAX_NAME_BUF_LEN = (DD_MAX_NAME_LEN * 2) + 4;

        public const int NET_SDK_IVM_RULE_TYPE_VFD = 0; //人脸识别报警  face recognize alarm
        public const int NET_SDK_IVM_RULE_TYPE_AVD_SCENE = 1; //视频异常诊断场景变化  scene change alarm
        public const int NET_SDK_IVM_RULE_TYPE_AVD_CLARITY = 2; //视频异常诊断视频模糊  scene's clarity too low
        public const int NET_SDK_IVM_RULE_TYPE_AVD_COLOR = 3; //视频异常诊断视频偏色  scene's color is abnormal

        public const int DD_RECORD_STATUS_OFF = 0; //录像停止状态  recording stoped
        public const int DD_RECORD_STATUS_ON = 1; //录像中 recording
        public const int DD_RECORD_STATUS_ABNORMAL = 2; //录像异常 record abnormal

        public const int SEARCH_IMAGE_BY_IMAGE = 0; //通过人脸图片搜索
        public const int SEARCH_IMAGE_BY_EVENT = 1; //通过事件搜索

        public const int FROM_ALBUM = 0; //图片来自目标库
        public const int FROM_SNAP = 1; //图片来自抓拍
        public const int FROM_GROUP = 2; //图片来自整个目标库所有目标
        public const int FROM_EXTERNAL = 3; //图片来自自选图片仅支持一张，大小不能超过200KB

        public const int BY_ALL = 0; //搜索“所有” byAll
        public const int BY_WHITELIST = 1; //搜索“常规” byWhiteList
        public const int BY_STRANGERLIST = 2; //搜索“陌生人”byStrangerList
        public const int BY_BLACKLIST = 3; //搜索“黑名单”byBlackList

        public const int DEVICE_DISCONNECT = 0; //设备掉线 device disconnect
        public const int DEVICE_RECONNECT = 1; //设备上线 device reconnect
        public const int CHL_DISCONNECT = 2; //通道掉线 channel disconnect
        public const int CHL_RECONNECT = 3; //通道上线 channel reconnect

        public const int PTZ_CMD_STOP = 0; //PTZ控制停止 PTZ control cmd stop
        public const int PTZ_CMD_LEFT = 1; //PTZ控制左转 PTZ control cmd left
        public const int PTZ_CMD_RIGHT = 2; //PTZ控制右转 PTZ control cmd right
        public const int PTZ_CMD_UP = 3; //PTZ控制上仰 PTZ control cmd up
        public const int PTZ_CMD_DOWN = 4; //PTZ控制下俯 PTZ control cmd down
        public const int PTZ_CMD_LEFT_UP = 5; //PTZ控制左上转 PTZ control cmd left up
        public const int PTZ_CMD_LEFT_DOWN = 6; //PTZ控制左下 PTZ control cmd
        public const int PTZ_CMD_RIGHT_UP = 7; //PTZ控制右上 PTZ control cmd
        public const int PTZ_CMD_RIGHT_DOWN = 8; //PTZ控制右下 PTZ control cmd
        public const int PTZ_CMD_NEAR = 9; //PTZ控制焦点前焦 PTZ control cmd
        public const int PTZ_CMD_FAR = 10; //PTZ控制焦点后焦 PTZ control cmd
        public const int PTZ_CMD_ZOOM_OUT = 11; //PTZ控制焦距变小(倍率变小) PTZ control cmd
        public const int PTZ_CMD_ZOOM_IN = 12; //PTZ控制焦距变大(倍率变大) PTZ control cmd
        public const int PTZ_CMD_IRIS_OPEN = 13; //PTZ控制开启光圈 PTZ control cmd
        public const int PTZ_CMD_IRIS_CLOSE = 14; //PTZ控制关闭光圈 PTZ control cmd

        public const int PTZ_CMD_PRESET_SET = 15; //云台设置预设点
        public const int PTZ_CMD_PRESET_GO = 16; //云台调用预设点
        public const int PTZ_CMD_PRESET_DEL = 17; //云台删除预设点

        public const int PTZ_CMD_CRUISE_CFG = 18; //设置巡航线,相当于执行Enter、Set、Leave三个命令
        public const int PTZ_CMD_ENTER_CURISE_MODE = 19; //进入巡航模式,此后可以设置巡航的预置点
        public const int PTZ_CMD_LEAVE_CURISE_MODE = 21; //退出设置巡航
        public const int PTZ_CMD_CRUISE_RUN = 22; //选择一个巡航线进行巡航
        public const int PTZ_CMD_CRUISE_STOP = 23; //云台停止巡航
        public const int PTZ_CMD_CRUISE_DEL = 24; //删除巡航线

        public const int PTZ_CMD_TRACK_START = 25; //开始轨迹
        public const int PTZ_CMD_TRACK_STOP = 26; //停止轨迹
        public const int PTZ_CMD_TRACK_START_RECORD = 27; //开始保存轨迹
        public const int PTZ_CMD_TRACK_STOP_RECORD = 28; //停止保存轨迹

        public const int PTZ_CMD_AUTO_SCAN_START = 29; //开始自动扫描
        public const int PTZ_CMD_AUTO_SCAN_STOP = 30; //停止自动扫描

        public const int NET_SDK_MAIN_STREAM = 0; //主码流
        public const int NET_SDK_SUB_STREAM = 1; //子码流
        public const int NET_SDK_THIRD_STREAM = 2; //第3码流
        public const int NET_SDK_FOURTH_STREAM = 3; //第4码流
        #endregion 常量 const


        #region SDK对外接口
        ////////////////////////////////////////////////////////////////////////////////
        /********************************SDK接口函数声明*********************************/
        ////////////////////////////////////////基本信息及登录设备////////////////////////////////////////

        //获取SDK的版本信息
        [DllImport(DVR_NET_SDK)]
        public static extern int NET_SDK_GetSDKVersion();

        //获取SDK的版本号和build信息
        [DllImport(DVR_NET_SDK)]
        public static extern int NET_SDK_GetSDKBuildVersion();

        // SDK初始化及退出
        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_Init();

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_Cleanup();

        //设置重连参数
        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_SetConnectTime(
            UInt32 dwWaitTime = 5000,
            UInt32 dwTryTimes = 3
        );

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_SetReconnect(
            UInt32 dwInterval = 5000,
            bool bEnableRecon = true
        );

        // SDK被动接收DVR注册 的本地端口号
        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_SetRegisterPort(
            UInt16 wRegisterPort,
            IntPtr ptr,
            int num
        );

        //添加主动注册设备的信息
        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_AddRegisterDeviceInfo(IntPtr pLoginInfo, uint deviceNum); //pLoginInfo为REG_LOGIN_INFO数组转换成的IntPtr

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_SetRegisterCallback(
            ACCEPT_REGISTER_CALLBACK fRegisterCBFun,
            IntPtr pUser
        );

        // 异常消息回调函数
        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_SetSDKMessageCallBack(
            UInt32 nMessage,
            IntPtr hWnd,
            EXCEPTION_CALLBACK fExceptionCallBack,
            IntPtr[] pUser
        );

        // 错误查询
        [DllImport(DVR_NET_SDK)]
        public static extern UInt32 NET_SDK_GetLastError();

        //登录登出设备
        [DllImport(DVR_NET_SDK)]
        public static extern Int32 NET_SDK_LoginEx(
            String sDVRIP,
            UInt16 wDVRPort,
            String sUserName,
            String sPassword,
            ref NET_SDK_DEVICEINFO lpDeviceInfo,
            NET_SDK_CONNECT_TYPE eConnectType,
            String sDevSN
        );

        [DllImport(DVR_NET_SDK)]
        public static extern Int32 NET_SDK_Login(
            String sDVRIP,
            UInt16 wDVRPort,
            String sUserName,
            String sPassword,
            ref NET_SDK_DEVICEINFO lpDeviceInfo
        );

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_Logout(Int32 lUserID);

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_GetDeviceDiskStatus(int lUserID, IntPtr pBuf, int dwBufSize, ref int pDiskCount);

        // 设备报警或状态回调 device alarm or record status
        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_SetDVRMessageCallBack(
            NET_MESSAGE_CALLBACK fMessageCallBack,
            IntPtr pUser
        );

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_SetDVRMessageCallBackEx(
            NET_MESSAGE_CALLBACK_EX fMessageCallBack,
            IntPtr pUser
        );

        [DllImport(DVR_NET_SDK)]
        public static extern Int32 NET_SDK_SetupAlarmChan(Int32 lUserID);

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_CloseAlarmChan(Int32 lAlarmHandle);

        //主动查询当前报警信息：N9000当前报警， IPC，3.0设备主动上报的报警
        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_GetAlarmStatus(
            Int32 lUserID,
            IntPtr lpOutBuffer,
            int dwOutBufferSize,
            ref int lpBytesReturned
        );

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_SetDeviceManualAlarm(
            Int32 lUserID,
            int[] pAramChannel,
            int[] pValue,
            int lAramChannelCount,
            bool bAlarmOpen
        );

        ////////////////////////////////////////获取设备信息////////////////////////////////////////

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_GetDeviceInfo(
            Int32 lUserID,
            ref NET_SDK_DEVICEINFO pdecviceInfo
        );

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_GetDeviceTime(Int32 lUserID, ref DD_TIME pTime); //获取设备当前时间

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_GetDeviceCHStatus(
            Int32 lUserID,
            IntPtr pDeviceCHStatus,
            Int32 lBuffSize,
            ref Int32 pCHCount
        ); //获取NVR的通道状态

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_GetDeviceIPCInfo(
            Int32 lUserID,
            IntPtr pDeviceIPCInfo,
            Int32 lBuffSize,
            ref Int32 pCHCount
        );

        ////////////////////////////////////////预览相关接口////////////////////////////////////////
        [DllImport(DVR_NET_SDK)]
        public static extern POINTERHANDLE NET_SDK_LivePlay(
            Int32 lUserID,
            ref NET_SDK_CLIENTINFO lpClientInfo,
            LIVE_DATA_CALLBACK fLiveDataCallBack,
            IntPtr pUser
        );

        [DllImport(DVR_NET_SDK)]
        public static extern POINTERHANDLE NET_SDK_LivePlayEx(
            Int32 lUserID,
            ref NET_SDK_CLIENTINFO lpClientInfo,
            LIVE_DATA_CALLBACK_EX fLiveDataCallBack,
            IntPtr pUser
        );

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_StopLivePlay(POINTERHANDLE lLiveHandle);

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_SetLiveDataCallBack(
            POINTERHANDLE lLiveHandle,
            LIVE_DATA_CALLBACK fLiveDataCallBack,
            IntPtr pUser
        );

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_MakeKeyFrame(Int32 lUserID, Int32 lChannel);

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_MakeKeyFrameSub(Int32 lUserID, Int32 lChannel);

        //动态生成I帧
        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_MakeKeyFrameEx(
            Int32 lUserID,
            Int32 lChannel,
            int streamType
        );

        //根据文件时间查找录像文件
        [DllImport(DVR_NET_SDK)]
        public static extern POINTERHANDLE NET_SDK_FindFile(
            Int32 lUserID,
            Int32 lChannel,
            ref DD_TIME lpStartTime,
            ref DD_TIME lpStopTime
        );

        [DllImport(DVR_NET_SDK)]
        public static extern Int32 NET_SDK_FindNextFile(
            POINTERHANDLE lFindHandle,
            ref NET_SDK_REC_FILE lpFindData
        );

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_FindClose(POINTERHANDLE lFindHandle);

        //下载录像文件
        [DllImport(DVR_NET_SDK)]
        public static extern POINTERHANDLE NET_SDK_GetFileByTime(
            Int32 lUserID,
            Int32 lChannel,
            ref DD_TIME lpStartTime,
            ref DD_TIME lpStopTime,
            String sSavedFileName
        );

        [DllImport(DVR_NET_SDK)]
        public static extern POINTERHANDLE NET_SDK_GetFileByTimeEx(
            Int32 lUserID,
            Int32 lChannel,
            ref DD_TIME lpStartTime,
            ref DD_TIME lpStopTime,
            String sSavedFileName,
            bool bCustomFormat,
            bool bUseCallBack,
            BACKUP_DATA_CALLBACK fBackupDataCallBack,
            IntPtr pUser
        );

        [DllImport(DVR_NET_SDK)]
        public static extern POINTERHANDLE NET_SDK_GetFileByTimeExV2(
            Int32 lUserID,
            Int32 lChannel,
            ref DD_TIME lpStartTime,
            ref DD_TIME lpStopTime,
            String sSavedFileName,
            byte recFormat,
            bool bFirstStream,
            bool bUseCallBack,
            BACKUP_DATA_CALLBACK fBackupDataCallBack,
            IntPtr pUser
        );

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_StopGetFile(POINTERHANDLE lFileHandle);

        [DllImport(DVR_NET_SDK)]
        public static extern Int32 NET_SDK_GetDownloadPos(POINTERHANDLE lFileHandle);

        //按事件查找录像
        [DllImport(DVR_NET_SDK)]
        public static extern POINTERHANDLE NET_SDK_FindEvent(
            Int32 lUserID,
            Int32 lChannel,
            uint dwRecType,
            ref DD_TIME lpStartTime,
            ref DD_TIME lpStopTime
        );

        [DllImport(DVR_NET_SDK)]
        public static extern int NET_SDK_FindNextEvent(
            POINTERHANDLE lFindHandle,
            ref NET_SDK_REC_EVENT lpFindData
        );

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_FindEventClose(POINTERHANDLE lFindHandle);

        //按时间查找录像
        [DllImport(DVR_NET_SDK)]
        public static extern POINTERHANDLE NET_SDK_FindTime(
            Int32 lUserID,
            Int32 lChannel,
            ref DD_TIME lpStartTime,
            ref DD_TIME lpStopTime
        );

        [DllImport(DVR_NET_SDK)]
        public static extern int NET_SDK_FindNextTime(
            POINTERHANDLE lFindHandle,
            ref NET_SDK_REC_TIME lpRecTime
        );

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_FindTimeClose(POINTERHANDLE lFindHandle);

        //录像日期查找
        [DllImport(DVR_NET_SDK)]
        public static extern POINTERHANDLE NET_SDK_FindRecDate(Int32 lUserID);

        [DllImport(DVR_NET_SDK)]
        public static extern int NET_SDK_FindNextRecDate(
            POINTERHANDLE lFindHandle,
            ref DD_DATE lpRecDate
        );

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_FindRecDateClose(POINTERHANDLE lFindHandle);

        //录像回放
        [DllImport(DVR_NET_SDK)]
        public static extern POINTERHANDLE NET_SDK_PlayBackByTime(
            Int32 lUserID,
            uint[] lChannels,
            int channelNum,
            ref DD_TIME lpStartTime,
            ref DD_TIME lpStopTime,
            IntPtr[] hWnds
        );

        //录像回放，可选择码流
        [DllImport(DVR_NET_SDK)]
        public static extern POINTERHANDLE NET_SDK_PlayBackByTimeEx(
            Int32 lUserID,
            uint[] lChannels,
            int channelNum,
            ref DD_TIME lpStartTime,
            ref DD_TIME lpStopTime,
            IntPtr[] hWnds,
            bool firstStream
        );

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_PlayBackControl(
            POINTERHANDLE playHandle,
            int dwControlCode,
            int dwInValue,
            int[] lpOutValue
        );

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_StopPlayBack(POINTERHANDLE playHandle);

        //回放录像文件时的数据捕获
        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_SetPlayDataCallBack(
            POINTERHANDLE playHandle,
            PLAY_DATA_CALLBACK fPlayDataCallBack,
            IntPtr pUser
        );

        //回放录像捕捉YUV数据
        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_SetPlayYUVCallBack(
            POINTERHANDLE playHandle,
            PLAY_YUV_DATA_CALLBACK fYuvCallBack,
            IntPtr pUser
        );

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_PlayBackSaveData(
            POINTERHANDLE playHandle,
            Int32 lChannel,
            string filePath
        );

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_StopPlayBackSave(POINTERHANDLE playHandle, Int32 lChannel);

        //回放的其他操作
        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_PlayBackCaptureFile(
            POINTERHANDLE playHandle,
            Int32 lChannel,
            string filePath
        );

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_RefreshPlay(POINTERHANDLE playHandle);

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_GetPlayBackOsdTime(POINTERHANDLE playHandle, ref DD_TIME lpOsdTime);

        //手动录像
        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_StartDVRRecord(
            Int32 lUserID,
            int lChannel,
            int lRecordType
        );

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_StopDVRRecord(Int32 lUserID, int lChannel);

        //////////////////////////人脸比对////////////////////////
        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_FaceMatchOperate(
            Int32 lUserID,
            int dwCommand,
            IntPtr lpInBuffer,
            UInt32 dwInBufferSize,
            IntPtr lpOutBuffer,
            UInt32 dwOutBufferSize,
            ref uint lpBytesReturned
        );

        [DllImport(DVR_NET_SDK)]
        //画面叠加字符和图像
        public static extern bool NET_SDK_RegisterDrawFun(
            POINTERHANDLE lLiveHandle,
            DRAW_FUN_CALLBACK fDrawFun,
            IntPtr pUser
        );

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_SetSubscribCallBack(
            SUBSCRIBE_CALLBACK fSubscribCallBack,
            IntPtr pUser
        );

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_SetSubscribCallBack_V2(
            SUBSCRIBE_CALLBACK_V2 fSubscribCallBack,
            IntPtr pUser
        );

        //实时视频抓图 capture picture(need preview)
        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_CapturePicture(POINTERHANDLE lLiveHandle, string picFileName);

        //通道抓图（不需要开启预览）capture picture(no need preview)
        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_CaptureJpeg(
            int lUserID,
            int lChannel,
            int dwResolution,
            IntPtr sJpegPicBuffer,
            int dwPicBufSize,
            ref int lpSizeReturned
        );

        //设备快照（仅支持N9000）
        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_RemoteSnap(int lUserID, int lChannel);

        //搜索设备的快照（仅支持N9000）
        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_SearchPictures(
            int lUserID,
            NET_SDK_IMAGE_SREACH sInSreachImage,
            Int32 lInImageBufferSize,
            IntPtr pOutImageInfo,
            ref Int32 pOutImageNum
        );

        //下载设备的快照（仅支持N9000）
        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_DownLoadPicture(
            int lUserID,
            NET_SDK_IMAGE captureImage,
            ref NET_SDK_IMAGE_INFO pOutImageInfo,
            IntPtr pOutBuffer,
            Int32 outBufferSize
        );

        //独占声卡模式下开启声音
        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_OpenSound(POINTERHANDLE lLiveHandle);

        //调节播放音量
        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_Volume(POINTERHANDLE lLiveHandle, int wVolume);

        //独占声卡模式下关闭声音
        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_CloseSound();

        //实时预览时数据捕获
        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_SaveLiveData(POINTERHANDLE lLiveHandle, string filePath); //保存实时预览数据

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_StopSaveLiveData(POINTERHANDLE lLiveHandle); //停止数据捕获

        //获取预览视频显示参数
        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_GetVideoEffect_Ex(
            int lUserID,
            int lChannel,
            ref NET_SDK_IMAGE_EFFECT_T BrightValue,
            ref NET_SDK_IMAGE_EFFECT_T ContrastValue,
            ref NET_SDK_IMAGE_EFFECT_T SaturationValue,
            ref NET_SDK_IMAGE_EFFECT_T HueValue
        );

        //设置预览视频显示参数
        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_SetVideoEffect_Ex(
            int lUserID,
            int lChannel,
            int BrightValue,
            int ContrastValue,
            int SaturationValue,
            int HueValue
        );

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_GetDefaultVideoEffect(
            int lUserID,
            ref int pBrightValue,
            ref int pContrastValue,
            ref int pSaturationValue,
            ref int pHueValue
        );

        //远程参数配置
        [DllImport(DVR_NET_SDK)]
        public static extern int NET_SDK_EnterDVRConfig(int lUserID);

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_ExitDVRConfig(int lUserID);

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_GetDVRConfig(
            int lUserID,
            uint dwCommand,
            int lChannel,
            IntPtr lpOutBuffer,
            int dwOutBufferSize,
            ref int lpBytesReturned,
            bool bDefautlConfig
        );

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_SetDVRConfig(
            int lUserID,
            uint dwCommand,
            int lChannel,
            IntPtr lpOutBuffer,
            int dwOutBufferSize
        );

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_ChangTime(int lUserID, Int32 time);

        //********************************************************************************
        [DllImport(Video_Display_SDK)]
        public static extern bool DISPLAY_TextOut(
            IntPtr hWnd,
            UInt32 deviceID,
            int lChannel,
            Int32 streamType,
            int x,
            int y,
            string pText
        );

        [DllImport(Video_Display_SDK)]
        public static extern bool DisplayText(
            int lUserID,
            int lChannel,
            Int32 streamType,
            int x,
            int y,
            string pText
        );

        //********************************************************************************
        //PTZ
        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_PTZControl(
            POINTERHANDLE lLiveHandle,
            int dwPTZCommand,
            int dwSpeed
        );

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_PTZControl_Other(
            int lUserID,
            int lChannel,
            int dwPTZCommand,
            int dwSpeed
        );

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_PTZControl_3D(
            POINTERHANDLE lLiveHandle,
            int lChannel,
            ref PTZ_3D_POINT_INFO pPtz3DInfo
        );

        //Preset
        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_PTZPreset(
            POINTERHANDLE lLiveHandle,
            int dwPTZPresetCmd,
            int dwPresetIndex
        );

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_PTZPreset_Other(
            int lUserID,
            int lChannel,
            int dwPTZPresetCmd,
            int dwPresetIndex
        );

        //Cruise
        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_PTZCruise(
            POINTERHANDLE lLiveHandle,
            int dwPTZCruiseCmd,
            int byCruiseRoute
        );

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_PTZCruise_Other(
            int lUserID,
            int lChannel,
            int dwPTZCruiseCmd,
            int byCruiseRoute
        );

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_PTZSetCruise(
            POINTERHANDLE lLiveHandle,
            int byCruiseRoute,
            IntPtr pCruisePoint,
            int pointNum
        );

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_PTZSetCruise_Other(
            int lUserID,
            int lChannel,
            int byCruiseRoute,
            IntPtr pCruisePoint,
            int pointNum
        );

        //Track
        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_PTZTrack(POINTERHANDLE lLiveHandle, int dwPTZTrackCmd);

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_PTZTrack_Other(
            int lUserID,
            int lChannel,
            int dwPTZTrackCmd
        );

        //AutoScan
        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_PTZAutoScan(
            POINTERHANDLE lLiveHandle,
            int dwPTZAutoScanCmd,
            int dwSpeed,
            bool bIsAutoScan = true
        );

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_PTZAutoScan_Other(
            int lUserID,
            int lChannel,
            bool dwPTZAutoScanCmd
        );

        //Dome information
        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_GetPTZCameraType(int lUserID, ref int pCameraType); //0 不支持云台的枪机 1支持云台的枪机 2支持云台的球机

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_GetSupportPtzList(
            int lUserID,
            int listNum,
            IntPtr pOutChannelPtz,
            ref int returnListNum
        );

        [DllImport(DVR_NET_SDK)] //dwCommand: 1:preset 2:cruise 3:presets of cruise
        public static extern bool NET_SDK_GetPTZConfig(
            int lUserID,
            int lChannel,
            int dwCommand,
            IntPtr lpInBuffer,
            int dwInBufferSize,
            IntPtr lpOutBuffer,
            int dwOutBufferSize,
            ref int lpBytesReturned
        );

        //Log
        [DllImport(DVR_NET_SDK)] //dwType:1:all 2:alarm log 3:operate log 4:config log 5:exception log 6:other
        public static extern POINTERHANDLE NET_SDK_FindDVRLog(
            int lUserID,
            int dwType,
            ref DD_TIME lpStartTime,
            ref DD_TIME lpStopTime
        );

        [DllImport(DVR_NET_SDK)]
        public static extern int NET_SDK_FindNextLog(POINTERHANDLE lLogHandle, IntPtr lpLogData);

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_FindLogClose(POINTERHANDLE lLogHandle);

        //FindEvnet
        [DllImport(DVR_NET_SDK)]
        public static extern POINTERHANDLE NET_SDK_FindEventInfo(
            int lUserID,
            uint dwType,
            uint channlMask,
            ref DD_TIME lpStartTime,
            ref DD_TIME lpStopTime
        );

        [DllImport(DVR_NET_SDK)]
        public static extern int NET_SDK_FindNextEventInfo(
            POINTERHANDLE lEventHandle,
            ref NET_SDK_EVENT lpEventData
        );

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_FindEventInfoClose(POINTERHANDLE lLogHandle);

        //Discover Devices
        [DllImport(DVR_NET_SDK)]
        public static extern int NET_SDK_DiscoverDevice(
            IntPtr pDeviceInfo,
            int bufNum,
            int waitSeconds
        );

        [DllImport(DVR_NET_SDK)]
        public static extern POINTERHANDLE NET_SDK_StartVoiceCom(
            int lUserID,
            bool bNeedCBNoEncData,
            TALK_DATA_CALLBACK fVoiceDataCallBack,
            IntPtr pUser,
            int lChannel = -1
        );

        [DllImport(DVR_NET_SDK)]
        public static extern POINTERHANDLE NET_SDK_StartVoiceComTalk(
            int lUserID,
            bool bNeedCBNoEncData,
            TALK_DATA_CALLBACK fVoiceDataCallBack,
            IntPtr pUser,
            int lChannel = -1
        );

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_GetAudioInfo(
            POINTERHANDLE lVoiceComHandle,
            IntPtr pAudioInfo,
            int infoLen
        );

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_SetVoiceComClientVolume(POINTERHANDLE lVoiceComHandle, int wVolume);

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_StopVoiceCom(POINTERHANDLE lVoiceComHandle);

        [DllImport(DVR_NET_SDK)]
        public static extern POINTERHANDLE NET_SDK_StartVoiceCom_MR(
            int lUserID,
            bool bNeedNoEncodeData,
            TALK_DATA_CALLBACK fVoiceDataCallBack,
            IntPtr pUser,
            int lChannel = -1
        );

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_VoiceComSendData(
            POINTERHANDLE lVoiceComHandle,
            IntPtr pSendBuf,
            int dwBufSize
        );

        [DllImport(DVR_NET_SDK)]
        public static extern POINTERHANDLE NET_SDK_InitAudioDecoder(IntPtr pAudioInfo, UInt32 infoLen);

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_DecodeAudioFrame(
            POINTERHANDLE lDecodeHandle,
            IntPtr pInBuffer,
            UInt32 inLen,
            IntPtr pOutBuffer,
            ref int pOutLen
        );

        [DllImport(DVR_NET_SDK)]
        public static extern void NET_SDK_ReleaseAudioDecoder(POINTERHANDLE lDecodeHandle);

        [DllImport(DVR_NET_SDK)]
        public static extern POINTERHANDLE NET_SDK_InitAudioEncoder(IntPtr pAudioInfo, int infoLen);

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_EncodeAudioFrame(
            POINTERHANDLE lEncodeHandle,
            IntPtr pInBuffer,
            int inLen,
            IntPtr pOutBuffer,
            ref int pOutLen
        );

        [DllImport(DVR_NET_SDK)]
        public static extern void NET_SDK_ReleaseAudioEncoder(POINTERHANDLE lEncodeHandle);

        [DllImport(DVR_NET_SDK)] //dwCommand 0:video exception diagnosis 1:Face detection
        public static extern bool NET_SDK_SmartSubscrib(
            int lUserID,
            int dwCommand,
            int lChannel,
            ref NET_DVR_SUBSCRIBE_REPLY pOutBuffer
        );

        [DllImport(DVR_NET_SDK)] //dwCommand 0:video exception diagnosis 1:Face detection
        public static extern bool NET_SDK_UnSmartSubscrib(
            int lUserID,
            int dwCommand,
            int lChannel,
            IntPtr pInServerAddress,
            ref int dwResult
        );

        //remote upgrade
        [DllImport(DVR_NET_SDK)] //
        public static extern POINTERHANDLE NET_SDK_Upgrade(int lUserID, string sFileName);

        [DllImport(DVR_NET_SDK)] //fileType,type of the upgrade file; 0:software;1:kernel;2:Uboot;3:AIlib
        public static extern POINTERHANDLE NET_SDK_UpgradeIPC(
            int lUserID,
            string sFileName,
            uint fileType
        );

        [DllImport(DVR_NET_SDK)] //-1表示失败，其他值定义如下:1－升级成功 2－正在升级 3－升级失败 4－网络断开，状态未知 5－升级文件语言版本不匹配
        public static extern int NET_SDK_GetUpgradeState(POINTERHANDLE lUpgradeHandle);

        [DllImport(DVR_NET_SDK)] //-1表示失败，0～100表示升级进度
        public static extern int NET_SDK_GetUpgradeProgress(POINTERHANDLE lUpgradeHandle);

        [DllImport(DVR_NET_SDK)] //关闭远程升级句柄，释放资源
        public static extern bool NET_SDK_CloseUpgradeHandle(POINTERHANDLE lUpgradeHandle);

        [DllImport(DVR_NET_SDK)] //NVR云升级
        public static extern bool NET_SDK_GetCloudUpgradeInfo(int lUserID, ref CLOUD_UPGRADE_INFO pCloudUpgradeInfo, int lBuffSize, ref int pCuiCount);

        [DllImport(DVR_NET_SDK)] 
        public static extern bool NET_SDK_CloudUpgrade(int lUserID, string versionGUID);

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_CloudUpgradeNode(int lUserID, int lChannel, string versionGUID);


        [DllImport(DVR_NET_SDK)] //恢复设备默认参数
        public static extern bool NET_SDK_RestoreConfig(int lUserID);

        [DllImport(DVR_NET_SDK)] //导出配置文件
        public static extern bool NET_SDK_GetConfigFile(int lUserID, string sFileName);

        [DllImport(DVR_NET_SDK)] //导入配置文件
        public static extern bool NET_SDK_SetConfigFile(int lUserID, string sFileName);

        [DllImport(DVR_NET_SDK)] //
        public static extern bool NET_SDK_RebootDVR(int lUserID);

        [DllImport(DVR_NET_SDK)] //
        public static extern POINTERHANDLE NET_SDK_FindDisk(int lUserID);

        [DllImport(DVR_NET_SDK)] //
        public static extern bool NET_SDK_GetNextDiskInfo(
            POINTERHANDLE lDiskHandle,
            IntPtr pDiskInfo
        );

        [DllImport(DVR_NET_SDK)] //
        public static extern bool NET_SDK_FindDiskClose(POINTERHANDLE lDiskHandle);

        [DllImport(DVR_NET_SDK)] //lDiskNumber 硬盘号，从0开始，0xff表示对所有硬盘有效（不包括只读硬盘） only support 3.0DVR
        public static extern POINTERHANDLE NET_SDK_FormatDisk(int lUserID, int lDiskNumber);

        [DllImport(DVR_NET_SDK)] // currentDisk从0开始，-1为初始状态;percent进度是0～100 ;status 0-正在格式化；1-硬盘全部格式化完成；2-格式化当前硬盘出错，不能继续格式化此硬盘，本地和网络硬盘都会出现此错误；3-由于网络异常造成网络硬盘丢失而不能开始格式化当前硬盘only support 3.0DVR
        public static extern bool NET_SDK_GetFormatProgress(
            POINTERHANDLE lFormatHandle,
            ref int currentDisk,
            ref int percent,
            ref int status
        );

        [DllImport(DVR_NET_SDK)] //only support 3.0DVR
        public static extern bool NET_SDK_CloseFormatHandle(POINTERHANDLE lFormatHandle);

        [DllImport(DVR_NET_SDK)] //
        public static extern bool NET_SDK_ModifyDeviceNetInfo(
            ref NET_SDK_DEVICE_IP_INFO pDeviceIPInfo
        );

        [DllImport(DVR_NET_SDK)] //
        public static extern bool NET_SDK_SetYUVCallBack(
            POINTERHANDLE lLiveHandle,
            YUV_DATA_CALLBACK fYuvCallBack,
            IntPtr pUser
        );

        [DllImport(DVR_NET_SDK)] //
        public static extern bool NET_SDK_TransparentConfig(
            int lUserID,
            string sendXML,
            string strUrl,
            IntPtr lpOutBuffer,
            int dwOutBufferSize,
            ref int lpBytesReturned
        );

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_GetDeviceSupportFunction(
            int lUserID,
            ref NET_SDK_DEV_SUPPORT pDevSupport
        );

        //预览支持码流数
        [DllImport(DVR_NET_SDK)]
        public static extern uint NET_SDK_SupportStreamNum(int lUserID, int lChannel);

        [DllImport(DVR_NET_SDK)]
        public static extern int NET_SDK_GetSha1Encrypt(
            int lUserID,
            string pIn,
            int iLenIn,
            IntPtr szOut,
            int outLen,
            ref int lpBytesReturned
        );

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_SetLogToFile(
            bool bLogEnable,
            string strLogDi,
            bool bAutoDel,
            int logLevel
        );

        [DllImport(DVR_NET_SDK)] //P2P2.0 设置，sdk运行期间仅能调用一次生效（2.0协议限制）config p2p2.0, can be call only one time(the p2p2.0 limited)
        public static extern bool NET_SDK_SetNat2Addr(string sServerAddr, ushort wDVRPort);

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_GetRtspUrl(
            int lUserID,
            int lChlID,
            int lStreamType,
            IntPtr pRtspUrl
        );

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_ShowRect(POINTERHANDLE lPlayHandle, int x1, int x2, int y1, int y2);

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_ShowRuleBoxList(
            POINTERHANDLE lPlayHandle,
            RULE_POINT_LIST rule_point
        );

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_ShowRectList(
            POINTERHANDLE lPlayHandle,
            IntPtr pVFDRectData,
            int nBufLen
        );

        [DllImport(DVR_NET_SDK)]
        public static extern bool NET_SDK_GetAlarmOutStatus(
            int lUserID,
            IntPtr PALarmOutStatus,
            int lBuffSize,
            ref int pAlarmOutCount
        );

        [DllImport(DVR_NET_SDK)]
        public static extern UInt32 NET_SDK_GetRecordDevice(Int32 lUserID, IntPtr lpRecordDevice, UInt32 maxNum);

        // 局域网设备搜索（异步方式，只支持windows）。
        [DllImport(DVR_NET_SDK)]
        public static extern UInt32 NET_SDK_DiscoverDeviceStart(
            IPTool_SearchDataCallBack SearchCallBack,
            IPTool_SearchDataCallBackEx SearchCallBackEx,
            IntPtr pParam,
            UInt32 SearchTypeMask,
            Int32 nMaxRecordCount
        );

        // 停止局域网设备搜索（异步方式，只支持windows）。
        [DllImport(DVR_NET_SDK)]
        public static extern void NET_SDK_DiscoverDeviceStop(UInt32 hSearch);

        // 该函数为未注册设备的回调,接收到回调之后再调用NET_SDK_AddRegisterDeviceInfo通知SDK。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_SetUnRegisterCallback(
            ACCEPT_UNREGISTER_CALLBACK fUnRegisterCBFun,
            IntPtr pUser
        );

        // 获取错误信息（此接口废弃）。
        [DllImport(DVR_NET_SDK)]
        public static extern IntPtr NET_SDK_GetErrorMsg(IntPtr pErrorNo);

        // 使用IP和端口激活设备。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_ActiveDevice(IntPtr pIp, Int32 iPort, IntPtr password);

        // 使用MAC地址激活设备。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_ActiveDeviceByMac(IntPtr pMac, IntPtr password);

        // 获取设备当前正在发生的报警信息（NET_SDK_GetAlarmStatus扩展接口）。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_GetAlarmStatusEx(
            Int32 lUserID,
            IntPtr lpOutBuffer,
            UInt32 dwOutBufferSize,
            ref int lpBytesReturned,
            ref int exStructNum
        );

        //  获取设备设备的用户信息（目前仅支持N9000）。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_GetDeviceUsers(
            Int32 lUserID,
            IntPtr pUserInfo,
            ref int pUserCount
        );

        // 获取设备支持的功能，例如，是否支持鱼眼，是否支持热成像等。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_GetDeviceCHSupportFunction(
            Int32 lUserID,
            IntPtr pDeviceCHSupport,
            Int32 lBuffSize,
            ref int pCHCount
        );

        // 获取设备固件类型。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_GetDeviceFirmwareType(
            Int32 lUserID,
            ref int pFirmwareType
        );

        // 通过设备名称获取设备IP地址。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_GetDeviceIPByName(
            string sSerIP,
            UInt32 wSerPort,
            string sDvrName,
            string sDvrIP
        );

        // 获取设备产品子ID。
        [DllImport(DVR_NET_SDK)]
        public static extern Int32 NET_SDK_GetProductSubID(string sDVRIP, UInt16 wDVRPort);

        // 获取设备类型名称。
        [DllImport(DVR_NET_SDK)]
        public static extern Int32 NET_SDK_GetDeviceTypeName(
            Int32 lUserID,
            byte[] pNameBuffer,
            Int32 bufferLen
        );

        // 获取录像状态信息（IPC不支持）。
        [DllImport(DVR_NET_SDK)]
        public static extern Int32 NET_SDK_GetRecordStatus(
            Int32 lUserID,
            IntPtr pRecordStatus,
            Int32 maxNum
        );

        // 获取录像状态信息（IPC不支持），NET_SDK_GetRecordStatus的扩展接口。
        [DllImport(DVR_NET_SDK)]
        public static extern Int32 NET_SDK_GetRecordStatusEx(
            Int32 lUserID,
            IntPtr pRecordStatus,
            Int32 maxNum
        );

        // 获取设备在线通道列表（IPC不支持）。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_QueryOnlineChlList(
            Int32 lUserID,
            ref NVRChlListStruct chlList,
            ref int outSize
        );

        // 获取设备通道信息（IPC不支持）。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_GetNvrChlInfo(
            Int32 lUserID,
            string chlId,
            ref NVRChlInfoStruct ipcChlInfo
        );

        // 设置预览回调（NET_SDK_SetLiveDataCallBack的扩展）。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_SetLiveDataCallBackEx(
            POINTERHANDLE lLiveHandle,
            LIVE_DATA_CALLBACK_EX fLiveDataCallBack,
            IntPtr pUser
        );

        // 设置播放库的帧缓冲区个数（此功能暂未支持）。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_SetPlayerBufNumber(
            POINTERHANDLE lLiveHandle,
            UInt32 dwBufNum
        );

        // 显示规则框（包括区域入侵、过线）。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_ShowRule(
            POINTERHANDLE lPlayHandle,
            Int32 lUserID,
            Int32 lChannel,
            Boolean bShow
        );

        // 获取预览视频显示参数。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_GetVideoEffect(
            Int32 lUserID,
            Int32 lChannel,
            ref UInt32 pBrightValue,
            ref UInt32 pContrastValue,
            ref UInt32 pSaturationValue,
            ref UInt32 pHueValue
        );

        // 获取预览视频显示参数。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_SetVideoEffect(
            Int32 lUserID,
            Int32 lChannel,
            UInt32 dwBrightValue,
            UInt32 dwContrastValue,
            UInt32 dwSaturationValue,
            UInt32 dwHueValue
        );

        // 设置预览视频显示参数。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_SaveVideoEffect(
            Int32 lUserID,
            Int32 lChannel,
            UInt32 dwBrightValue,
            UInt32 dwContrastValue,
            UInt32 dwSaturationValue,
            UInt32 dwHueValue
        );

        // JPEG格式抓图接口。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_CaptureJPEGData_V2(
            Int32 lUserID,
            Int32 lChannel,
            IntPtr sJpegPicBuffer,
            UInt32 dwPicSize,
            ref int lpSizeReturned
        );

        // JPEG格式抓图接口，直接保存为本地文件。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_CaptureJPEGFile_V2(
            Int32 lUserID,
            Int32 lChannel,
            string sPicFileName
        );

        // 抓取JPEG格式图片并保存,仅win版本支持，在解码库中抓图。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_CaptureJPEGPicture(
            Int32 lUserID,
            Int32 lChannel,
            ref NET_SDK_JPEGPARA lpJpegPara,
            IntPtr sJpegPicBuffer,
            UInt32 dwPicSize,
            ref int lpSizeReturned
        );

        // 设备截图，bmp格式（不需开启预览）。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_CapturePicture_Other(
            Int32 lUserID,
            Int32 lChannel,
            string sPicFileName
        );

        // 设备截图，热成像图片，jpeg格式（仅支持IPC）。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_CaptureThermalJpeg(
            Int32 lUserID,
            Int32 lChannel,
            Int32 dwResolution,
            IntPtr sJpegPicBuffer,
            UInt32 dwPicBufSize,
            ref int lpSizeReturned
        );

        // 通过时间获取录像文件到本地。
        [DllImport(DVR_NET_SDK)]
        public static extern POINTERHANDLE NET_SDK_GetFileByTime(
            Int32 lUserID, 
            UInt32 dwChannel, 
            ref DD_TIME lpStartTime, 
            ref DD_TIME lpStopTime, 
            string sSavedFileName
        );

        // 同一设备的不同通道请求同步回放...
        [DllImport(DVR_NET_SDK)]
        public static extern Int32 NET_SDK_PlayBackByTimeSync(
            Int32 lUserID,
            uint[] pChannels,
            Int32 channelNum,
            ref DD_TIME lpStartTime,
            ref DD_TIME lpStopTime,
            IntPtr[] hWnds,
            Boolean bFirstStream
        );

        // 单一设备多路回放的时候，获取根据用户id和通道号获取回放的句柄
        [DllImport(DVR_NET_SDK)]
        public static extern POINTERHANDLE NET_SDK_GetPlayBackSyncHandle(
            Int32 lUserID, 
            Int32 lChannel
        );

        // 控制录像同步回放的状态。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_PlayBackControlSync(
            UInt32 dwControlCode,
            UInt32 dwInValue,
            ref int lpOutValue
        );

        // 停止同步回放录像。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_StopPlayBackSync();

        // 保存录像文件到U盘（仅N9000支持）。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_SaveFileToUsbByTime(
            Int32 lUserID,
            ref NET_SDK_REC_FILE recordFile,
            UInt32 recFormat
        );

        // 获取备份录像文件到U盘的状态信息。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_GetSaveFileToUsbProcess(
            Int32 lUserID,
            IntPtr pUsbBackProcess,
            UInt32 lBuffSize,
            ref UInt32 taskCount
        );

        // 录像文件锁定(仅支持DVR)。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_LockFile(
            Int32 lUserID,
            IntPtr pFileToLock,
            Int32 fileNum
        );

        // 录像文件解锁（仅支持DVR）。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_UnlockFile(
            Int32 lUserID,
            IntPtr pFileToUnlock,
            Int32 fileNum
        );

        // 删除录像文件（仅支持3.0DVR）。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_DeleteRecFile(
            Int32 lUserID,
            IntPtr pFileToUnlock,
            Int32 fileNum
        );

        // IPC设备云台3D控制功能（不开启预览）。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_PTZControl_3D_Ex(
            Int32 lUserID,
            Int32 lChannel,
            ref PTZ_3D_POINT_INFO pPtz3DInfo
        );

        // 远程升级，固件升级。
        [DllImport(DVR_NET_SDK)]
        public static extern POINTERHANDLE NET_SDK_UpgradeEx(Int32 lUserID, string sFileName);

        // 关闭设备（IPC不支持）。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_ShutDownDVR(Int32 lUserID);

        // 获取录像天数（仅支持N9000）。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_GetNvrRecordDays(
            Int32 lUserID,
            IntPtr pDiskRecDateInfo,
            Int32 lBuffSize,
            ref int pDISKCount
        );

        // 修改硬盘属性。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_ChangeDiskProperty(
            Int32 lUserID,
            Int32 lDiskNumber,
            Int16 newProperty
        );

        // 获取设备配置--子码流编码信息（仅支持3.0DVR）。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_GetDVRConfig_SubStreamEncodeInfo(
            Int32 lUserID,
            Int32 lChannel,
            IntPtr lpOutBuffer,
            UInt32 dwOutBufferSize,
            ref int lpBytesReturned,
            Boolean bDefautlConfig
        );

        // 设置设备配置--子码流编码信息（仅支持3.0DVR）。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_SetDVRConfig_SubStreamEncodeInfo(
            Int32 lUserID,
            Int32 lChannel,
            IntPtr lpInBuffer,
            UInt32 dwInBufferSize
        );

        // 设置设备配置--子码流编码信息,NET_SDK_GetDVRConfig_SubStreamEncodeInfo的扩展接口（仅支持3.0DVR）。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_GetDVRConfig_SubStreamEncodeInfo_Ex(
            Int32 lUserID,
            Int32 lChannel,
            IntPtr lpOutBuffer,
            UInt32 dwOutBufferSize,
            ref int lpBytesReturned,
            Boolean bDefautlConfig
        );

        // 保存配置参数（此功能暂时无效）。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_SaveConfig(Int32 lUserID);

        // 整型时间转换为格式化的时间。
        [DllImport(DVR_NET_SDK)]
        public static extern void NET_SDK_FormatTime(Int64 intTime, ref DD_TIME pFormatTime);

        // 获取设备的用户组信息（仅支持N9000）。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_GetUserGroups(
            Int32 lUserID,
            IntPtr pUserGroup,
            ref UInt32 groupNum
        );

        // 用户管理（仅支持N9000）。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_ManageUser(
            Int32 lUserID,
            UInt32 dwCommand,
            string userName,
            string groupGuid,
            string groupName,
            string password,
            string email,
            Boolean allowModifyPwd,
            string newName,
            Boolean closePermissionCtrl
        );

        // 用户管理（仅支持N9000）。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_UserManage(
            Int32 lUserID,
            UInt32 dwCommand,
            string userName,
            UInt32 userType,
            string password,
            string email,
            Boolean allowModifyPwd,
            string newName,
            Boolean closePermissionCtrl
        );

        // 获取设备的智能配置信息（仅支持IPC）。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_GetIVMRuleConfig(
            Int32 lUserID,
            UInt32 dwCommand,
            Int32 lChannel,
            IntPtr lpOutBuffer,
            UInt32 dwOutBufferSize,
            ref int lpBytesReturned
        );

        // 设置设备的智能配置信息（仅支持IPC）。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_SetIVMRuleConfig(
            Int32 lUserID,
            UInt32 dwCommand,
            Int32 lChannel,
            IntPtr lpInBuffer,
            UInt32 dwInBufferSize
        );

        // 获取车辆配置（仅支持IPC）。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_GetVehicleConfig(Int32 lUserID);

        // 修改Onvif用户信息（DVR不支持），仅修改密码。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_ModifyIntegrateUser(
            Int32 lUserID,
            string sUserName,
            string sPassword
        );
        //获取智能事件参数配置（目前仅支持NVR）。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_GetSmartEventConfig(
            Int32 lUserID,
            UInt32 dwCommand,
            Int32 lChannel,
            IntPtr lpOutBuffer,
            UInt32 dwOutBufferSize,
            ref int lpBytesReturned
        );
        // 编辑智能事件参数配置（目前仅支持NVR）。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_EditSmartEventConfig(
            Int32 lUserID,
            UInt32 dwCommand,
            Int32 lChannel,
            IntPtr lpInBuffer,
            UInt32 dwInBufferSize
            );
        // 编辑智能事件参数配置（目前仅支持NVR）。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_GetSmarEventSupport(
            Int32 lUserID,
            Int32 lChannel,
            ref NET_SDK_SMART_SUPPORT pSmartSupport
            );
        // 开启人脸侦测。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_EnableShowVFD(Boolean bEnable);

        // API协议透传接口（支持公网）。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_ApiInterface(
            Int32 lUserID,
            string sendXML,
            string strUrl,
            IntPtr lpOutBuffer,
            UInt32 dwOutBufferSize,
            ref int lpBytesReturned
        );

        // (仅支持windows)设置鱼眼校正模式，进入鱼眼校正模式与退出鱼眼校正模式都需要调用此接口,仅单窗口模式使用。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_SetFishEyeAdjust(
            POINTERHANDLE lPlayHandle,
            UInt32 fishEyeMode
        );

        // (仅支持windows)设置焦点，用于判断当前操作作用于鱼眼校正的哪个分割区域。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_FishEyeAdjustFocus(
            POINTERHANDLE lPlayHandle,
            Int32 nX,
            Int32 nY
        );

        // (仅支持windows)设置焦点，用于判断当前操作作用于鱼眼校正的哪个分割区域
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_FishEyeAdjustFocusEx(
            POINTERHANDLE lPlayHandle,
            Int32 nX,
            Int32 nY,
            ref int nIndex
        );

        // (仅支持windows)电子云台移动，只有进入鱼眼校正模式下，属于电子云台的分割才可以移动。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_FishEyeAdjustMove(
            POINTERHANDLE lPlayHandle,
            Int32 nMoveX,
            Int32 nMoveY
        );

        // (仅支持windows)获取当前焦点所在的校正区域位置。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_FishEyeAdjustGetArea(
            POINTERHANDLE lPlayHandle,
            ref RECTANGLE AreaRect
        );

        // (仅支持windows)电子云台放大，只有进入鱼眼校正模式下，属于电子云台的分割才可以放大。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_FishEyeAdjustZoom(
            POINTERHANDLE lPlayHandle,
            in RECTANGLE ZoomRect
        );
        // 门禁开门。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_UnlockAccessControl(
            Int32 lUserID, 
            Int32 lChannel
        );

        // 设置设备IP地址。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_SetDeviceIP(
            string pMac,
            string password,
            string ipAddr,
            string netmask,
            string gateway,
            string DNSServer1,
            string DNSServer2
        );
        // 门禁开门扩展接口（建议使用）。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_UnlockAccessControlEx(
            Int32 lUserID, 
            Int32 lChannel, 
            UNLOCK_PARAM unlockParam
        );
        // 获取门禁室内机通话记录。
        [DllImport(DVR_NET_SDK)]
        public static extern Boolean NET_SDK_GetCallLog(
            Int32 lUserID,
            in CALL_RECORD_QUERY_PARAM queryParam,
            IntPtr pRecord, 
            in UInt32 maxNum, 
            ref UInt32 num, 
            ref UInt32 totalNum
        );
        #endregion SDK对外接口

        #region 工具方法
        public static string RemoveEmptyChar(string value)
        {
            //return value.Replace('\0'.ToString(), string.Empty);
            return value.TrimEnd('\0');
        }

        public static byte[] RemoveZero(byte[] src)
        {
            List<byte> resList = new List<byte>();
            for (int i = 0; i < src.Length; i++)
            {
                if (src[i] != 0)
                    resList.Add(src[i]);
                else
                    break;
            }
            return resList.ToArray();
        }

        public static string ByteToStr(byte[] src)
        {
            return Encoding.UTF8.GetString(RemoveZero(src));
        }

        public static string ByteToStr(byte[] src, bool utf8)
        {
            if (utf8)
                return Encoding.UTF8.GetString(RemoveZero(src));
            else
                return Encoding.ASCII.GetString(RemoveZero(src));
        }

        public static string IntToIp(long ipInt)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(ipInt & 0xFF).Append(".");
            sb.Append((ipInt >> 8) & 0xFF).Append(".");
            sb.Append((ipInt >> 16) & 0xFF).Append(".");
            sb.Append((ipInt >> 24) & 0xFF);
            return sb.ToString();
        }

        public static UInt32 IpToInt(string ip)
        {
            char[] separator = new char[] { '.' };
            string[] items = ip.Split(separator);
            return UInt32.Parse(items[3]) << 24
                | UInt32.Parse(items[2]) << 16
                | UInt32.Parse(items[1]) << 8
                | UInt32.Parse(items[0]);
        }

        [DllImport("winmm.dll", SetLastError = true)]
        public static extern uint mixerGetNumDevs();

        public static string GetbiCompression(int biCompression)
        {
            string res = Convert.ToString(biCompression, 2);
            while (res.Length < 32)
                res = "0" + res;
            StringBuilder sbres = new StringBuilder();
            string part1 = res.Substring(24, 8);
            int ipart1 = Convert.ToInt32(part1, 2);
            part1 = Chr(ipart1);
            sbres.Append(part1);

            part1 = res.Substring(16, 8);
            ipart1 = Convert.ToInt32(part1, 2);
            part1 = Chr(ipart1);
            sbres.Append(part1);

            part1 = res.Substring(8, 8);
            ipart1 = Convert.ToInt32(part1, 2);
            part1 = Chr(ipart1);
            sbres.Append(part1);

            part1 = res.Substring(0, 8);
            ipart1 = Convert.ToInt32(part1, 2);
            part1 = Chr(ipart1);
            sbres.Append(part1);

            return sbres.ToString();
        }

        public static string Chr(int asciiCode)
        {
            if (asciiCode >= 0 && asciiCode <= 255)
            {
                System.Text.ASCIIEncoding asciiEncoding = new System.Text.ASCIIEncoding();
                byte[] byteArray = new byte[] { (byte)asciiCode };
                string strCharacter = asciiEncoding.GetString(byteArray);
                return (strCharacter);
            }
            else
            {
                throw new Exception("ASCII Code is not valid.");
            }
        }

        public static DateTime GetDateTime(long timestamp)
        {
            //long begtime = timestamp * 10000000;
            long begtime = timestamp * 10;
            DateTime dt_1970 = new DateTime(1970, 1, 1, 0, 0, 0);
            long tricks_1970 = dt_1970.Ticks; //1970年1月1日刻度
            long time_tricks = tricks_1970 + begtime; //日志日期刻度
            DateTime dt = new DateTime(time_tricks); //转化为DateTime
            return dt;
        }

        public static IntPtr PointArrayToIntPtr<T>(T[] points)
        {
            if (points == null || points.Length == 0)
                return IntPtr.Zero;
            int size = Marshal.SizeOf(typeof(T));
            IntPtr lpoints = Marshal.AllocHGlobal(size * points.Length);
            IntPtr tmp = lpoints;
            for (int i = 0; i < points.Length; i++, tmp += size)
            {
                Marshal.StructureToPtr(points[i], tmp, false);
            }
            return lpoints;
        }

        public static int Size<T>()
        {
            return Marshal.SizeOf(typeof(T));
        }
        public unsafe static string GetBytesAsString(byte* byteStr, uint length)
        {
            var builder = new StringBuilder();

            // 遍历byteStr中的每个字节

            for (int i = 0; i < length; i++)
            {
                if (byteStr[i] == 0) break;
                // 将每个字节转换为字符并追加到StringBuilder中
                builder.Append((char)byteStr[i]);
            }

            // 将StringBuilder转换为字符串
            return builder.ToString();
        }
        #endregion 工具方法
    }
}
