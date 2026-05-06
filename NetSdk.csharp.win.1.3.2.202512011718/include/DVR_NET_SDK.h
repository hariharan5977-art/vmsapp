/***********************************************************************
** 日期         : 2023-04-22
** 版本号		: 1.3.0
** 描述			:
** 修改记录		:
***********************************************************************/
#ifndef _DVR_NET_SDK_H_
#define _DVR_NET_SDK_H_

#include "dvrdvstypedef.h"
#include "dvrdvsconfig.h"
#include "dvrdvsdefine.h"
#include "DisplayDefine.h"

#ifdef WIN32

#define CALL_METHOD __stdcall

#ifdef __cplusplus
#define __EXTERN_C extern "C"
#else
#define __EXTERN_C extern
#endif

#ifdef DVR_NET_SDK_EXPORTS
#define NET_SDK_API __EXTERN_C __declspec(dllexport)
#else
#ifndef __STATIC__
#define NET_SDK_API __EXTERN_C __declspec(dllimport)
#else
#define NET_SDK_API
#endif
#endif

#else

#define CALL_METHOD
#define NET_SDK_API __attribute__((visibility("default")))

#include "guid.h"
#endif

#if __cplusplus
extern "C"
{
#endif
    /**************************************************=常量定义 | Constant Definition=***************************************************/
    const int MAX_NAMELEN = 36;     // 名称最大长度。
    const int MAX_CONTENTLEN = 512; // 最大内容长度。
    /**************************************************=枚举定义 | Enumeration Definition=***************************************************/
    // 设备状态
    enum NET_DEVICE_STATUS
    {
        NET_DEVICE_STATUS_CONNECTED,  // 设备连接状态
        NET_DEVICE_STATUS_DISCONNECT, // 设备断开状态
    };
    // 码流类型
    enum NET_SDK_STREAM_TYPE
    {
        NET_SDK_MAIN_STREAM = 0, // 主码流
        NET_SDK_SUB_STREAM,      // 子码流
        NET_SDK_THIRD_STREAM,    // 第三码流
        NET_SDK_FOURTH_STREAM,   // 第四码流
    };
    // 播放控制命令
    enum NET_SDK_PLAYCTRL_TYPE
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
    };
    // 视频播放速率
    enum NET_SDK_RPB_SPEED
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
    };
    // 设备上传信息类型
    enum NET_SDK_DEVICE_MSG_TYPE
    {
        NET_SDK_ALARM,     // 设备报警消息
        NET_SDK_RECORD,    // 设备录像信息
        NET_SDK_IVM_RULE,  // 智能行为分析信息(暂时保留)
        NET_SDK_TRADEINFO, // ATM交易信息(暂时保留)
        NET_SDK_IPCCFG,    // 混合型DVR的IPC信息变更(暂时保留)
    };
    // 设备上传信息为智能报警的事件类型
    enum NET_SDK_IVM_RULE_TYPE
    {
        NET_SDK_IVM_RULE_TYPE_VFD,         // 人脸识别报警  NET_SDK_IVM_STATUS_INFO
        NET_SDK_IVM_RULE_TYPE_AVD_SCENE,   // 视频异常诊断场景变化  NET_SDK_IVM_STATUS_INFO
        NET_SDK_IVM_RULE_TYPE_AVD_CLARITY, // 视频异常诊断视频模糊  NET_SDK_IVM_STATUS_INFO
        NET_SDK_IVM_RULE_TYPE_AVD_COLOR,   // 视频异常诊断视频偏色  NET_SDK_IVM_STATUS_INFO
    };
    // 报警类型，配合回调NET_MESSAGE_CALLBACK，NET_MESSAGE_CALLBACK_EX（推荐）使用
    enum NET_SDK_N9000_ALARM_TYPE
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
        NET_SDK_N9000_ALARM_TYPE_VFD,                      // 人脸侦测。
        NET_SDK_N9000_ALARM_TYPE_CDD,                      // Crowdy density。
        NET_SDK_N9000_ALARM_TYPE_IPD,                      // people intrusion。
        NET_SDK_N9000_ALARM_TYPE_CPC,                      // people counting。
        NET_SDK_N9000_ALARM_TYPE_FACE_MATCH,               // 人脸比对报警 for nvr 9000。// 已不再使用，人脸比对属于智能事件
        NET_SDK_N9000_ALARM_TYPE_FACE_MATCH_FOR_IPC,       // 人脸比对报警 for ipc。
        NET_SDK_N9000_ALARM_TYPE_PEA_FOR_IPC,              // 越界侦测与区域入侵侦测。
        NET_SDK_N9000_ALARM_TYPE_TRAJECT,                  // 目标跟踪轨迹(Event事件)。// 已不再使用
        NET_SDK_N9000_ALARM_TYPE_VEHICE,                   // 车牌识别(Event事件)。 for ipc(Event事件)
        NET_SDK_N9000_ALARM_TYPE_AOIENTRY,                 // 进入区域。
        NET_SDK_N9000_ALARM_TYPE_AOILEAVE,                 // 离开区域。
        NET_SDK_N9000_ALARM_TYPE_PASSLINE,                 // 过线统计。for ipc  // 已不再使用
        NET_SDK_N9000_ALARM_TYPE_TRAFFIC,                  // 流量统计（指定区域）。for ipc
        NET_SDK_N9000_ALARM_TYPE_DOOR_BELL,                // 按门铃报警 only IPC。
        NET_SDK_N9000_ALARM_TYPE_PVD,                      // 违停检测。
        NET_SDK_N9000_ALARM_TYPE_LOITER,                   // 徘徊检测。
        NET_SDK_N9000_ALARM_TYPE_ASD,                      // 音频异常。
        NET_SDK_N9000_ALARM_TYPE_EXCEPTION = 0x41,         // 异常报警， //没有事件抛出事件
        NET_SDK_N9000_ALARM_TYPE_IP_CONFLICT,              // IP地址冲突。
        NET_SDK_N9000_ALARM_TYPE_DISK_IO_ERROR,            // 磁盘IO错误。
        NET_SDK_N9000_ALARM_TYPE_DISK_FULL,                // 磁盘满。
        NET_SDK_N9000_ALARM_TYPE_RAID_SUBHEALTH,           // 阵列亚健康。
        NET_SDK_N9000_ALARM_TYPE_RAID_UNAVAILABLE,         // 阵列不可用。
        NET_SDK_N9000_ALARM_TYPE_ILLEIGAL_ACCESS,          // 非法访问。
        NET_SDK_N9000_ALARM_TYPE_NET_DISCONNECT,           // 网络断开。
        NET_SDK_N9000_ALARM_TYPE_NO_DISK,                  // 盘组下没有磁盘。
        NET_SDK_N9000_ALARM_TYPE_SIGNAL_SHELTER,           // 信号遮挡。// 目前没有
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
    };
    // 智能事件定义
    enum NET_SDK_SMART_EVENT_TYPE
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
        NET_SDK_SMART_EVENT_TYPE_PEA_FOR_IPC = 0x12, // 越界侦测与区域入侵侦测 （旧版IPC专属）
        NET_SDK_SMART_EVENT_TYPE_TRAJECT,            // 目标跟踪轨迹，对于IPC，不需要订阅，对于NVR，需要指定通道开启智能事件订阅。
        NET_SDK_SMART_EVENT_TYPE_VEHICLE,            // 车牌for IPC
        NET_SDK_SMART_EVENT_TYPE_AOIENTRY,           // 进入区域for IPC
        NET_SDK_SMART_EVENT_TYPE_AOILEAVE,           // 离开区域for IPC
        NET_SDK_SMART_EVENT_TYPE_PASSLINE = 0x17,    // 按越线统计目标，带有目标抓图相关信息。
        NET_SDK_SMART_EVENT_TYPE_TRAFFIC,            // 按区域统计目标，带有目标抓图相关信息。
        NET_SDK_SMART_EVENT_TYPE_PEA_TARGET,         // 周界防范，区域入侵侦测，带有目标抓图相关信息。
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
    };
    // 磁盘状态
    typedef enum _net_sdk_disk_status
    {
        NET_SDK_DISK_NORMAL,     // 正常
        NET_SDK_DISK_NO_FORMAT,  // 未格式化
        NET_SDK_DISK_FORMATTING, // 正在格式化
        NET_SDK_DISK_EXCEPTION,  // 异常
    } NET_SDK_DISK_STATUS;
    // 磁盘属性
    typedef enum _net_sdkdisk_property
    {
        NET_SDK_DISK_READ_WRITE = 0, // 可正常读写
        NET_SDK_DISK_ONLY_READ,      // 只能读，不能写
        NET_SDK_DISK_REDUNDANCY      // 冗余
    } NET_SDK_DISK_PROPERTY;
    // SDK登录方式
    typedef enum _net_sdk_connect_type
    {
        NET_SDK_CONNECT_TCP = 0,   // TCP方式登陆
        NET_SDK_CONNECT_NAT = 1,   // NAT方式登陆
        NET_SDK_CONNECT_NAT20 = 2, // NAT2方式登陆
        NET_SDK_CONNECT_END        // 结束标识
    } NET_SDK_CONNECT_TYPE;
    // IPC类型
    typedef enum _net_sdk_camera_type
    {
        NET_SDK_NOT_SUPPORT_PTZ = 0,  // 不支持云台的枪机
        NET_SDK_DOME_SUPPORT_PTZ = 1, // 支持云台的枪机
        NET_SDK_SUPPORT_PTZ = 2,      // 支持云台的球机
        NET_SDK_PTZ_END               // 结束标识
    } NET_SDK_CAMERA_TYPE;
    // SDK异常类型
    typedef enum _net_sdk_exception_type
    {
        NETWORK_DISCONNECT = 0, // 设备下线
        NETWORK_RECONNECT,      // 设备上线
        NETWORK_CH_DISCONNECT,  // 通道掉线
        NETWORK_CH_RECONNECT,   // 通道上线
    } NET_SDK_EXCEPTION_TYPE;
    // 设备类型
    enum NET_SDK_DEVICE_TYPE
    {
        NET_SDK_DVR,      // DVR
        NET_SDK_DVS,      // DVS
        NET_SDK_IPCAMERA, // IPC
        NET_SDK_NVR,      // NVR
        NET_SDK_SUPERDVR, // super DVR
        NET_SDK_DECODER,  // 解码器
        NET_SDK_N_DVR,    // N9000的DVR
    };
    // 设备固件类型
    typedef enum _net_sdk_device_firmware_type
    {
        NET_SDK_DEVICE_FIRMWARE_V3,      // V3
        NET_SDK_DEVICE_FIRMWARE_IPC,     // IPC
        NET_SDK_DEVICE_FIRMWARE_NVMS_V1, // nvms v1
        NET_SDK_DEVICE_FIRMWARE_OTHER,   // 其他
    } NET_SDK_DEVICE_FIRMWARE_TYPE;
    // 抓图类型
    enum IMAGE_EVENT_TYPE
    {
        IMAGE_TYPE_ALARM,  // 报警抓图
        IMAGE_TYPE_MANUAL, // 手动抓图
    };
    // 图片排列顺序
    enum IMAGE_SORT_TYPE
    {
        IMAGE_SORT_ASC,  // 升序
        IMAGE_SORT_DESC, // 降序
    };
    // 图片类型
    enum IMAGE_MODE
    {
        IMAGE_MODE_JPG, // jpg
        IMAGE_MODE_PNG, // png
        IMAGE_MODE_BMP, // bmp
    };
    // 通道类型
    typedef enum __Channel_type__
    {
        E_NULL_CHL_TYPE,     // 空通道
        E_DIGITAL_CHL_TYPE,  // 数字通道
        E_ANALOG_CHL_TYPE,   // 模拟通道
        E_ALARMOUT_CHL_TYPE, // 报警输出通道
        E_SENSOR_CHL_TYPE,   // 传感器通道
    } CHANNEL_TYPE;
    // 智能事件规则配置
    typedef enum __IVM_rule_config_type__
    {
        IVM_RULE_VFD_CONFIG,          // 人脸识别配置
        IVM_RULE_VFD_TRIGGER_CONFIG,  // 人脸识别联动配置
        IVM_RULE_VFD_SCHEDULE_CONFIG, // 人脸识别排程
        IVM_RULE_AVD_CONFIG,          // 异常视频配置
    } IVM_RULE_CONFIG_TYPE;
    // 备份数据类型
    typedef enum _net_sdk_backup_data_type
    {
        NET_DVR_BACKUP_DATA_TYPE_DVR,  // 私有格式
        NET_DVR_BACKUP_DATA_TYPE_AVI,  // AVI格式
        NET_DVR_BACKUP_DATA_TYPE_NULL, // 空
    } NET_DVR_BACKUP_DATA_TYPE;
    // 备份状态
    typedef enum _net_sdk_backup_status
    {
        NET_DVR_BACKUP_STOP, // 备份停止
        NET_DVR_BACKUP_END,  // 备份结束
    } NET_DVR_BACKUP_STATUS;
    // 人脸比对属性
    typedef enum _net_sdk_face_info_group__property_type
    {
        NET_SDK_FACE_INFO_GROUP_PROPERTY_ALLOW,   // 允许
        NET_SDK_FACE_INFO_GROUP_PROPERTY_REJECT,  // 拒绝
        NET_SDK_FACE_INFO_GROUP_PROPERTY_LIMITED, // 限制
    } NET_SDK_FACE_INFO_GROUP_PROPERTY_TYPE;
    // 以图搜图类型
    typedef enum _net_sdk_search_image_by_image_type_
    {
        SEARCH_IMAGE_BY_FACE_FEATURES,       // 通过人脸特征搜索
        SEARCH_IMAGE_BY_FACE_IMAGES,         // 通过人脸图片搜索
        SEARCH_IMAGE_BY_FACE_FEATURE_GROUPS, // 通过人脸特征分组搜索
        SEARCH_IMAGE_BY_RECONGNIZED_FILTER,  // 通过与指定人脸特征分组比对是否识别进行过滤
        SEARCH_IMAGE_BY_FACE_IMAGE_DATA,     // 通过图片数据进行搜索
    } NET_SDK_SEARCH_IMAGE_BY_IMAGE_TYPE;
    // 以图搜图类型v2
    typedef enum _net_sdk_search_image_by_image_type_v2
    {
        SEARCH_IMAGE_BY_IMAGE, // 通过人脸图片搜索
        SEARCH_IMAGE_BY_EVENT, // 通过事件搜索
    } NET_SDK_SEARCH_IMAGE_BY_IMAGE_TYPE_V2;
    // 以事件搜图v2
    typedef enum _net_sdk_search_image_by_event_v2
    {
        BY_ALL,          // 搜索“所有”。
        BY_WHITELIST,    // 搜索“常规”。
        BY_STRANGERLIST, // 搜索“陌生人”。
        BY_BLACKLIST,    // 搜索“黑名单”。
    } NET_SDK_SEARCH_IMAGE_BY_EVENT_TYPE_V2;
    // 时间量化类型
    typedef enum _net_sdk_timequantum_type
    {
        ONE_DAY,    // 一天
        ONE_WEEK,   // 一周
        ONE_MONTH,  // 一个月
        ONE_SEASON, // 一个季度
    } NET_SDK_TIMEQUANTUM_TYPE;
    // 人脸比对操作命令
    typedef enum _net_sdk_face_match_operate_type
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
        NET_SDK_SEARCH_CH_SNAP_FACE_IMG_LIST,  // 查询通道人脸，不建议使用，建议使用命令NET_SDK_SEARCH_IMAGE_BY_IMG_V2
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
    } NET_SDK_FACE_MATCH_OPERATE_TYPE;
    // 升级文件类型
    typedef enum upgrade_file_type
    {
        SOFTWARE = 0, // 软件
        KERNEL,       // kernel
        UBOOT,        // uboot
        AILIB,        // Ai lib
    } UPGRADE_FILE_TYPE;
    // U盘备份状态
    typedef enum usb_backup_status
    {
        ONGOING = 0, // 正在备份
        COMPLETE,    // 备份完成
    } USB_BACKUP_STATUS;
    // U盘备份录像格式
    typedef enum usb_backup_format
    {
        AVI = 0, // avi
        PRIVATE, // 私有格式
    } USB_BACKUP_FORMAT;
    // 错误码
    typedef enum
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
        NET_SDK_FACE_PICTURE_INCONFORMITY = 107,    // 图像不符合要求
        NET_SDK_FACE_ITEM_OVER_LIMIT,               // 人员库达到上限
        NET_SDK_FACE_PICTURE_FORMAT_UNSUPPORTED,    // 图片格式不支持
        NET_SDK_FACE_PICTURE_DATA_INCORRECT,        // 图片数据不正确
        NET_SDK_FACE_EXPORT_FAIL,                   // 导出失败
        NET_SDK_FACE_IMPORT_FAIL,                   // 导入失败
        NET_SDK_FACE_VERIFY_FAIL,                   // 验证失败
        NET_SDK_FACE_PICTURE_TOO_LARGE,             // 图片大小超限制
        NET_SDK_FACE_UPDATE_FEATURE_FAIL,           // 更新特征库记录失败
        NET_SDK_FACE_ADD_FEATURE_FAIL,              // 添加特征库记录失败
        NET_SDK_FACE_SEND_PICTURE_FAIL,             // 发送图片特征提取失败
        NET_SDK_FACE_SAVE_PICTURE_FAIL,             // 保存底图失败
        NET_SDK_FACE_SAVE_INFO_FAIL,                // 保存人员信息失败
        NET_SDK_FACE_SAVE_FEATURE_FAIL,             // 保存人员特征失败
        NET_SDK_FACE_EXIST,                         // 已存在相同人脸
        NET_SDK_FACE_UNKNOWN_OPERATE_ERROR,         // 未知特征库操作错误
        NET_SDK_FACE_NOT_UPLOAD,                    // 人脸未上传
    } NET_SDK_ERROR;
    // 以图搜图图片源类型
    typedef enum _net_sdk_search_image_source_v2
    {
        FROM_ALBUM,    // 图片来自目标库
        FROM_SNAP,     // 图片来自抓拍
        FROM_GROUP,    // 图片来自整个目标库所有目标
        FROM_EXTERNAL, // 图片来自自选图片仅支持一张，大小不能超过200KB
    } NET_SDK_SEARCH_IMAGE_SOURCE_V2;
    // 搜索设备类型
    typedef enum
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
    } SEARCH_DEVICE_TYPE;
    // 日志等级
    typedef enum
    {
        YLOG_FATAL = 0, // 严重错误
        YLOG_ERROR = 1, // 错误
        YLOG_WARN = 2,  // 警告
        YLOG_INFO = 3,  // 信息
        YLOG_DEBUG = 4, // 调试
        YLOG_BUFF = 5,  // 码流
    } YLOG_LEVEL;
    // 云台控制命令。
    typedef enum _ptz_com_type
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
    } PTZ_CMD_TYPE;
    // 云台速度。
    typedef enum _ptz_speed
    {
        PTZ_SPEED_1 = 1, // 速度1
        PTZ_SPEED_2 = 2, // 速度2
        PTZ_SPEED_3 = 3, // 速度3
        PTZ_SPEED_4 = 4, // 速度4
        PTZ_SPEED_5 = 5, // 速度5
        PTZ_SPEED_6 = 6, // 速度6
        PTZ_SPEED_7 = 7, // 速度7
        PTZ_SPEED_8 = 8, // 速度8
    } PTZ_SPEED;
    // 门禁设备类型。
    typedef enum _access_control_device_type
    {
        ACCESS_CONTROL_DEVICE_TYPE_OUTDOOR_MASTER = 0,          // 室内主机
        ACCESS_CONTROL_DEVICE_TYPE_OUTDOOR_SLAVE,               // 室内分机
        ACCESS_CONTROL_DEVICE_TYPE_INDOOR_MASTER,               // 室外主机
        ACCESS_CONTROL_DEVICE_TYPE_INDOOR_SLAVE,                // 室外分机
        ACCESS_CONTROL_DEVICE_TYPE_UNKNOWN = 0XFF,              // 未知门禁设备类型
    }ACCESS_CONTROL_DEVICE_TYPE;
    // 通话呼叫类型。
    typedef enum _call_type
    {
        ACCESS_CONTROL_CALL_TYPE_CALL_IN_SUCCESS = 0,  // 呼入成功
        ACCESS_CONTROL_CALL_TYPE_CALL_IN_BREAK,        // 呼入中断
        ACCESS_CONTROL_CALL_TYPE_CALL_IN_TIMEOUT,      // 呼入超时
        ACCESS_CONTROL_CALL_TYPE_CALL_OUT_SUCCESS,     // 呼出成功
        ACCESS_CONTROL_CALL_TYPE_CALL_OUT_BREAK,       // 呼出中断
        ACCESS_CONTROL_CALL_TYPE_CALL_OUT_TIMEOUT,     // 呼出超时
        ACCESS_CONTROL_CALL_TYPE_UNKNOWN = 0XFF,       // 未知呼叫类型
    }ACCESS_CONTROL_CALL_TYPE;
#pragma pack(4)
    /**************************************************=结构体定义 | Structure Definition=***************************************************/
    // 对应NET_SDK_DEVICEINFO中function。
    typedef struct _net_sdk_devicefunction_ipc
    {
        unsigned int intelist_enable : 1;        // 表示该结构体是否包含智能能力集列表(后面31位)。
        unsigned int intelist_Perimeter : 1;     // 是否支持区域入侵, 1表示支持, 0表示不支持。
        unsigned int intelist_Tripwire : 1;      // 是否支持绊线侦测, 1表示支持, 0表示不支持。
        unsigned int intelist_Osc : 1;           // 是否支持物品看护, 1表示支持, 0表示不支持。
        unsigned int intelist_Avd : 1;           // 是否支持异常侦测, 1表示支持, 0表示不支持。
        unsigned int intelist_Cpc : 1;           // 是否支持人流量统计, 1表示支持, 0表示不支持。
        unsigned int intelist_Cdd : 1;           // 是否支持人群密度检测, 1表示支持, 0表示不支持。
        unsigned int intelist_Ipd : 1;           // 是否支持人员入侵侦测, 1表示支持, 0表示不支持。
        unsigned int intelist_Vfd : 1;           // 是否支持人脸抓拍, 1表示支持, 0表示不支持。
        unsigned int intelist_Vfd_Match : 1;     // 是否支持人脸比对, 1表示支持, 0表示不支持。
        unsigned int intelist_Vehice : 1;        // 是否支持车牌检测, 1表示支持, 0表示不支持。
        unsigned int intelist_AoiEntry : 1;      // 是否支持进入区域, 1表示支持, 0表示不支持。
        unsigned int intelist_AoiLeave : 1;      // 是否支持离开区域, 1表示支持, 0表示不支持。
        unsigned int intelist_PassLineCount : 1; // 是否支持过线统计, 1表示支持, 0表示不支持。
        unsigned int intelist_Vfd_Detect : 1;    // 是否支持人脸侦测, 1表示支持, 0表示不支持。
        unsigned int intelist_Traffic : 1;       // 是否支持流量统计, 1表示支持, 0表示不支持。
        unsigned int intelist_Thermal : 1;       // 是否支持热成像测温, 1表示支持, 0表示不支持。
        unsigned int intelist_reserver : 15;     // 预留智能功能。
        unsigned int resvFunction[7];            // 预留功能描述。
    } NET_SDK_DEVICE_FUNC_IPC;
    // 设备信息。
    typedef struct _net_sdk_deviceinfo
    {
        unsigned int localVideoInputNum;    // 本地视频输入通道数目。
        unsigned char audioInputNum;        // 音频输入通道数目。
        unsigned char sensorInputNum;       // 传感器输入通道数目。
        unsigned char sensorOutputNum;      // 继电器输出数目。
        unsigned int displayResolutionMask; // 监视器可选择的分辨率。
        unsigned char videoOuputNum;        // 视频输出数目（及支持回放最大通道数）。
        unsigned char netVideoOutputNum;    // 网络回放最大通道数目。
        unsigned int netVideoInputNum;      // 数字信号接入通道数目。
        unsigned char IVSNum;               // 智能分析通道数目。
        unsigned char presetNumOneCH;       // 每个通道预置点数目。
        unsigned char cruiseNumOneCH;       // 每个通道巡航线数目。
        unsigned char presetNumOneCruise;   // 每个巡航线的预置点数目。
        unsigned char trackNumOneCH;        // 每个通道轨迹数目。
        unsigned char userNum;              // 用户数目。
        unsigned char netClientNum;         // 最多客户端数目。
        unsigned char netFirstStreamNum;    // 主码流传输的通道最大数目，即同时可以有几个客户端查看主码流。
        unsigned char deviceType;           // NET_SDK_DEVICE_TYPE。
        unsigned char doblueStream;         // 是否有提供双码流。
        unsigned char audioStream;          // 是否有提供音频流。
        unsigned char talkAudio;            // 是否有对讲功能: 1表示有对讲功能;0表示没有。
        unsigned char bPasswordCheck;       // 操作是否要输入密码。
        unsigned char defBrightness;        // 缺省亮度。
        unsigned char defContrast;          // 缺省对比度。
        unsigned char defSaturation;        // 缺省饱和度。
        unsigned char defHue;               // 缺省色调。
        unsigned short videoInputNum;       // 视频输入通道数目（本地加网络）。
        unsigned short deviceID;            // 设备ID号。
        unsigned int videoFormat;           // 系统当前制式。
        unsigned int function[8];           // 功能描述。
        unsigned int deviceIP;              // 设备网络地址。
        unsigned char deviceMAC[6];         // 设备物理地址。
        unsigned short devicePort;          // 设备端口。
        unsigned int buildDate;             // 创建日期:year<<16 + month<<8 + mday。
        unsigned int buildTime;             // 创建时间:hour<<16 + min<<8 + sec。
        char deviceName[36];                // 设备名称。
        char firmwareVersion[36];           // 固件版本。
        char kernelVersion[64];             // 内核版本。
        char hardwareVersion[36];           // 硬件版本。
        char MCUVersion[36];                // 单片机版本。
        char firmwareVersionEx[64];         // 固件版本扩展，主要针对新产品。
        unsigned int softwareVer;           // 软件协议版本，目前用于IPC的版本兼容。
        char szSN[32];                      // sn。
        char deviceProduct[28];             // 设备型号。
        unsigned int dwProductType;         // 产品类型
    } NET_SDK_DEVICEINFO, * LPNET_SDK_DEVICEINFO;
    // 编码帧信息。
    typedef struct encode_frame_info
    {
        unsigned int keyFrame; // 是否是关键帧，0：是。
        int nWidth;            // 帧宽。
        int nHeight;           // 帧高。
        unsigned int time;     // 帧时间，以秒为单位。
        int frameIndex;        // 帧索引。
        unsigned int dwLen;    // 帧数据长度。
        unsigned char* pData;  // 帧数据。
    } ENCODE_FRAME_INFO;
    // 解码帧信息。
    typedef struct decode_frameInfo
    {
        int nWidth;           // 帧宽。
        int nHeight;          // 帧高。
        unsigned int time;    // 帧时间，以秒为单位。
        unsigned int dwLen;   // 帧数据长度。
        unsigned char* pData; // 帧数据。
    } DECODE_FRAME_INFO;
    // 设备支持的功能，仅支持IPC。
    typedef struct _net_sdk_dev_support_
    {
        unsigned int supportThermometry : 1; // 支持口罩跟体温
        unsigned int supportVfd : 1;         // 人脸检测
        unsigned int supportVfdMatch : 1;    // 人脸比对
        unsigned int supportThermal : 1;     // 热成像
        unsigned int supportPassLine : 1;    // 过线统计
        unsigned int supportresv : 27;       // 待填入
        unsigned int resv[15];               // 预留参数，暂时未用上
    } NET_SDK_DEV_SUPPORT;
    // 数据帧头定义。
    typedef struct _net_sdk_frame_info
    {
        unsigned int deviceID;    // 设备ID号，SDK用来区分设备。
        unsigned int channel;     // 通道号。
        unsigned int frameType;   // 参考DD_FRAME_TYPE。
        unsigned int length;      // 帧数据长度。
        unsigned int keyFrame;    // 0：非关键帧 1：关键帧。
        unsigned int width;       // 数据帧宽度。
        unsigned int height;      // 数据帧高度。
        unsigned int frameIndex;  // 数据帧索引。
        unsigned int frameAttrib; // 数据帧属性，参考DD_FRAME_ATTRIB。
        unsigned int streamID;    // 数据流ID号。
        LONGLONG time;            // 绝对时间，从1970年1月1日0点0分0秒开始的绝对时间，单位微秒,在改变设备时间时会变化。
        LONGLONG relativeTime;    // 相对时间，单位微秒,在改变设备时间时不会变化，是个连续的时间。
    } NET_SDK_FRAME_INFO;
    // 根据时间录像文件信息结构体。
    typedef struct _net_sdk_rec_time
    {
        DWORD dwChannel;   // 通道号。
        DD_TIME startTime; // 该段录像开始时间。
        DD_TIME stopTime;  // 该段录像停止时间。
    } NET_SDK_REC_TIME;
    // 录像文件信息结构体。
    typedef struct _net_sdk_rec_file
    {
        DWORD dwChannel;   // 通道号。
        DWORD bFileLocked; // 录像文件是否被锁定。
        DD_TIME startTime; // 开始时间。
        DD_TIME stopTime;  // 停止时间。
        DWORD dwRecType;   // 录像事件类型，参考DD_RECORD_TYPE。
        DWORD dwPartition; // 记录文件分割。
        DWORD dwFileIndex; // 录像文件索引。
    } NET_SDK_REC_FILE;
    // 根据事件录像文件信息结构体。
    typedef struct _net_sdk_rec_event
    {
        DWORD dwChannel;   // 通道号。
        DD_TIME startTime; // 开始时间。
        DD_TIME stopTime;  // 停止时间。
        DWORD dwRecType;   // 录像事件类型，参考DD_RECORD_TYPE。
    } NET_SDK_REC_EVENT;
    // 设备日志信息结构体。
    typedef struct _net_sdk_log
    {
        DD_TIME strLogTime;            // 日志时间。
        DWORD dwMajorType;             // 主要类型。
        DWORD dwMinorType;             // 次要类型。
        char sNetUser[MAX_NAMELEN];    // 网络用户。
        DWORD dwRemoteHostAddr;        // 远程主机地址。
        char sContent[MAX_CONTENTLEN]; // 详细信息。
    } NET_SDK_LOG, * LPNET_SDK_LOG;
    // 事件信息结构体。
    typedef struct _net_sdk_event
    {
        unsigned short chnn; // 事件对应的通道。
        unsigned short type; // 事件类型。
        DD_TIME startTime;   // 事件产生的开始时间。
        DD_TIME endTime;     // 事件的结束时间。
    } NET_SDK_EVENT, * LPNET_SDK_EVENT;
    // 预览客户端配置信息。
    typedef struct _net_sdk_clientinfo
    {
        LONG lChannel;   // 通道号，从0开始。
        LONG streamType; // 数据流类型，参考NET_SDK_STREAM_TYPE。
        HWND hPlayWnd;   // 播放窗口句柄。
        int bNoDecode;   // 0:解码；1：不解码 仅针对win平台，默认0。

    } NET_SDK_CLIENTINFO, * LPNET_SDK_CLIENTINFO;
    // 报警信息结构体。
    typedef struct _net_sdk_alarminfo
    {
        DWORD dwAlarmType; // 报警类型，参考NET_SDK_N9000_ALARM_TYPE。
        DWORD dwSensorIn;  // 传感器报警输入端口号。
        DWORD dwChannel;   // 在报警与通道相关时，表示报警的通道号，从0开始，与门锁和门磁相关时，表示编号，都是从1开始。
        DWORD dwDisk;      // 在磁盘报警时，表示产生报警的磁盘号。
    } NET_SDK_ALARMINFO;
    // 报警信息结构体。
    typedef struct _net_sdk_alarminfo_ex
    {
        DWORD dwAlarmType;   // 报警类型，参考NET_SDK_N9000_ALARM_TYPE。
        DWORD dwSensorIn;    // 传感器报警输入端口号。
        DWORD dwChannel;     // 在报警与通道相关时，表示报警的通道号，从0开始，与门锁和门磁相关时，表示编号，都是从1开始。
        DWORD dwDisk;        // 在磁盘报警时，表示产生报警的磁盘号。
        char sensorName[36]; // 在传感器报警时，传感器的名称。
        char alarmTime[20];  // 报警触发时间。
        unsigned int status; // 状态值，一般情况1，表示报警触发，0表示报警消失，dwAlarmType为NET_SDK_N9000_ALARM_TYPE_DOORCONTACT_STATUS、NET_SDK_N9000_ALARM_TYPE_DOORLOCK_STATUS时表示状态值。
        char resv[124];      // 预留字段。
    } NET_SDK_ALARMINFO_EX;
    // 录像状态结构体。
    typedef struct _net_sdk_record_status
    {
        DWORD dwRecordType; // 录像事件类型,参考DD_RECORD_TYPE。
        DWORD dwChannel;    // 录像通道号，从0开始。
    } NET_SDK_RECORD_STATUS;
    // 录像状态结构体。
    typedef struct _net_sdk_record_status_ex
    {
        char deviceName[128]; // 设备名称。
        DWORD dwRecordType;   // 录像事件类型,参考DD_RECORD_TYPE。
        DWORD dwChannel;      // 录像通道号，从0开始。
        DWORD dwRecordStatus; // 录像状态，参考DD_RECORD_STATUS。
        DWORD dwStreamType;   // 录像码流，参考NET_SDK_STREAM_TYPE。
        DWORD dwResolution;   // 录像分辨率，高16位表示宽，低16位表示高。
        DWORD dwFrameRate;    // 录像帧率。
        DWORD dwQuality;      // 码率上限 /Kbps。
        DWORD dwBitType;      // 码率类型，参考DD_VIDEO_ENCODE_MODE。
        DWORD dwLevel;        // 图像品质，参考DD_IMAGE_QUALITY。
    } NET_SDK_RECORD_STATUS_EX;
    // 智能事件规则状态。
    typedef struct _net_sdk_IVM_rule_status
    {
        DWORD dwIVMType; // 智能事件类型，参考NET_SDK_IVM_RULE_TYPE。
        DWORD dwIVMSize; // dwIVMType对应事件的结构体大小。
    } NET_SDK_IVM_RULE_STATUS;
    // 人脸检测告警上报。
    typedef struct _net_sdk_IVM_status_info
    {
        DWORD dwAlarmType; // 报警类型，参考NET_SDK_IVM_RULE_TYPE。
        DWORD dwChannel;   // 告警通道号，从0开始。
    } NET_SDK_IVM_STATUS_INFO;
    // 磁盘信息结构体。
    typedef struct _net_sdk_disk_info
    {
        LONG diskIndex;       // 磁盘编号。
        short diskStatus;     // 磁盘状态，参考NET_SDK_DISK_STATUS。
        short diskProperty;   // 磁盘状态，参考NET_SDK_DISK_PROPERTY。
        DWORD diskTotalSpace; // 磁盘总空间，单位MB。
        DWORD diskFreeSpace;  // 磁盘剩余空间，单位MB。
    } NET_SDK_DISK_INFO;
    // JPEG图像信息结构体。
    typedef struct
    {
        WORD wPicSize;    // 图片尺寸：0-CIF，1-QCIF，2-D1，3-UXGA，4-SVGA，5-HD720p，6-VGA，7-XVGA，8-HD900p。
        WORD wPicQuality; // 图片质量系数,0:最好;1:较好;2:一般。
    } NET_SDK_JPEGPARA, * LPNET_SDK_JPEGPARA;
    // 局域网前端发现设备结构体信息。
    typedef struct _net_sdk_device_discovery_info
    {
        unsigned int deviceType;    // 设备类型，参考NET_SDK_DEVICE_TYPE。
        char productType[32];       // 产品类型。
        char strIP[16];             // IP地址。
        char strNetMask[16];        // 子网掩码。
        char strGateWay[16];        // 网关。
        unsigned char byMac[8];     // MAC地址。
        unsigned short netPort;     // 网络端口。
        unsigned short httpPort;    // 客户端端口。
        unsigned int softVer;       // 软件版本号。
        unsigned int softBuildDate; // 软件编译日期。
        unsigned char ucIPMode;     // 0：静态IP；1：dhcp。
        char dwSecondIP[16];        // 双网卡设备的第二IP。
        char dwSecondMask[16];      // 双网卡设备的第二子网掩码。
        char deviceActivated;       // 设备激活状态，1:未激活，0:已激活
        char pwdLevel;              // 密码强度，1：弱，2:中，3强。
        char nocName[16];           // 网卡名称。
        char devName[20];           // 如果此编码格式为UTF8，请将版本号设置为0x10001。
    } NET_SDK_DEVICE_DISCOVERY_INFO;
    // 局域网前端修改设备的结构体信息。
    typedef struct _net_sdk_device_ip_info_
    {
        char szMac[36];      // 设备当前mac地址。
        char szIpAddr[64];   // 要修改成的ip。
        char szMark[36];     // 要修改成的子网掩码。
        char szGateway[36];  // 要修改成的网关。
        char szPassword[64]; // 要修改成的密码。
        char szDdns1[36];    // 要修改成的dns1。
        char szDdns2[36];    // 要修改成的dns2。
        char ucIPMode;       // 0为静态IP, 1为DHCP。
    } NET_SDK_DEVICE_IP_INFO;
    // 获取NVR的通道配置的IPC信息结构体。
    typedef struct _net_sdk_ipc_device_info_
    {
        unsigned int deviceID;        // 设备ID(暂时未用上)。
        unsigned short channel;       // 该网络设备在本地分配的通道(从0开始)。
        unsigned char guid[48];       // 通道的GUID。
        unsigned short status;        // 连接状态（0代表离线，1表示在线）。
        char szEtherName[16];         // 如果为空，默认为eth0。
        char szServer[64];            // 网络设备IP地址。
        unsigned short nPort;         // 网络设备端口号。
        unsigned short nHttpPort;     // HTTP端口。
        unsigned short nCtrlPort;     // 控制端口，一般与nPort相同。
        char szID[64];                // 网络设备标识(或是MAC地址)。
        char username[36];            // 用户名。
        unsigned int manufacturerId;  // 设备厂商ID(暂时未用上)。
        char manufacturerName[36];    // 设备厂商名(暂时未用上)。
        char productModel[36];        // 产品型号(暂时未用上)。
        unsigned char bUseDefaultCfg; // 暂时未用上。
        unsigned char bPOEDevice;     // 暂时未用上。
        unsigned char resv[2];        // 暂时未用上。
        char szChlname[36];           // 通道名称。
    } NET_SDK_IPC_DEVICE_INFO;
    // 设备抓图信息。
    typedef struct _net_sdk_image_
    {
        DWORD dwChannel;        // 抓图通道。
        DWORD dwImageType;      // 抓图类型 IMAGE_EVENT_TYPE。
        DD_TIME_EX captureTime; // 时间。
        DWORD totalNum;         // 图片总数。
        unsigned char resv[8];  // 预留字段。
    } NET_SDK_IMAGE;
    // 设备图片搜索结构体。
    typedef struct _net_sdk_image_sreach
    {
        DWORD dwChannel;       // 抓图通道。
        DD_TIME_EX StartTime;  // 时间。
        DD_TIME_EX StopTime;   // 时间。
        DWORD pageIndex;       // 第几页。
        DWORD pageSize;        // 每页数。
        unsigned int sort;     // 返回排列顺序，IMAGE_SORT_TYPE。
        unsigned char resv[8]; // 预留字段。
    } NET_SDK_IMAGE_SREACH;
    // 图片信息。
    typedef struct _net_sdk_image_info
    {
        unsigned int imageSize; // 图片数据大小。
        unsigned int imageMode; // 图片格式，参考IMAGE_MODE。
        unsigned char resv[8];  // 预留字段。
    } NET_SDK_IMAGE_INFO;
    // PTZ通道信息。
    typedef struct _net_sdk_channel_ptz
    {
        unsigned int dwChannel;    // 通道号，从0开始。
        unsigned int eChanneltype; // 通道类型，参考CHANNEL_TYPE。
        unsigned char resv[8];     // 预留字段。
    } NET_SDK_CHANNEL_PTZ;
    // 矩形框。
    typedef struct _rectangle_
    {
        unsigned int X1; // 左上角X坐标。
        unsigned int Y1; // 左上角Y坐标。
        unsigned int X2; // 右下角X坐标。
        unsigned int Y2; // 右下角Y坐标。
    } RECTANGLE;
    // 人脸识别配置结构体。
    typedef struct _net_sdk_Vfd_Config
    {
        unsigned int bSwitch;           // 使能，0 or 1。
        unsigned int alarmHoldTime;     // 报警持续时间。
        unsigned int saveFacePicture;   // 保存人脸检测脸图片。
        unsigned int saveSourcePicture; // 保存人脸检测源图片。
        unsigned int rectangleNum;      // 矩形框数量。
        RECTANGLE rectangle;            // 矩形框。
        unsigned char resv[40];         // 预留字段。
    } NET_SDK_VFD_CONFIG;
    // 人脸识别联动配置结构体。
    typedef struct _net_sdk_Vfd_trigger_Config
    {
        unsigned short snapCHNum;        // 支持最大抓图通道数。
        unsigned char snapChannelId;     // 抓图通道。
        unsigned char snapBswitch;       // 抓图使能。
        unsigned short recordCHNum;      // 支持最大录像通道数。
        unsigned char recordChannelId;   // 录像通道。
        unsigned char recordBswitch;     // 录像使能。
        unsigned short alarmOutCHNum;    // 支持最大报警输出数。
        unsigned char alarmOutChannelId; // 报警输出通道。
        unsigned char alarmOutBswitch;   // 报警输出使能。
        unsigned char Resv[256];         // 保留，将来用于扩展多通道。
    } NET_SDK_VFD_TRIGGER_CONFIG;
    // 计划时间结构体。
    typedef struct
    {
        unsigned char byStartHour; // 开始时间的小时。
        unsigned char byStartMin;  // 开始时间的分。
        unsigned char byStopHour;  // 结束时间的小时。
        unsigned char byStopMin;   // 结束时间的分。
    } NET_DVR_SCHEDTIME, * LPNET_DVR_SCHEDTIME;
    // 计划日期结构体。
    typedef struct
    {
        unsigned char mounth;            // 月
        unsigned char day;               // 日
        unsigned char Resv[2];           // 预留字段。
        NET_DVR_SCHEDTIME sScheduleTime; // 计划时间。
    } NET_DVR_SCHEDDATE, * LPNET_DVR_SCHEDDATE;
    // 计划周。
    typedef struct
    {
        unsigned int wDay;               // 在星期中的天数，从周日开始，周日为0。
        NET_DVR_SCHEDTIME sScheduleTime; // 计划时间。
    } NET_DVR_SCHEDWEEK, * LPNET_DVR_SCHEDWEEK;
    // 人脸识别计划配置。
    typedef struct
    {
        unsigned int wDayCount;              // sScheduleWeek有效个数。
        unsigned int dayCount;               // sScheduleDate有效个数。
        NET_DVR_SCHEDWEEK sScheduleWeek[70]; // 最多可以订70个。
        NET_DVR_SCHEDDATE sScheduleDate[31]; // 最多可以订31个  值大小来自ipc的协议。
    } NET_SDK_VFD_SCHEDULE_CONFIG;
    // 录像下载时帧信息。
    typedef struct _download_sdk_frame_info
    {
        unsigned int nLength;     // 帧数据长度。
        unsigned short frameType; // 参考DD_FRAME_TYPE。
        unsigned short keyFrame;  // 0：非关键帧 1：关键帧。
        unsigned short nWidth;    // 画面宽, 单位像素, 如果是音频数据则为0。
        unsigned short nHeight;   // 画面高, 如果是音频数据则为0。
        LONGLONG nStamp;          // 帧时间, 单位毫秒, 从1970年1月1日0点0分0秒开始的绝对时间。
    } NET_DVR_DOWNlOAD_FRAME_INFO;
    // 订阅响应信息。
    typedef struct
    {
        char serverAddress[256];   // 订阅标识 后期的续订和退订使用。
        long long currentTime;     // 当前时间。
        long long terminationTime; // 终止时间。
        char resv[64];             // 后期扩展用。
    } NET_DVR_SUBSCRIBE_REPLY;
    // 点的结构体。
    typedef struct
    {
        int X; // X坐标值。
        int Y; // Y坐标值。
    } NET_DVR_IVE_POINT_T;
    // 人脸侦测结果数据头结构体。
    typedef struct
    {
        LONGLONG time;                  // 检测源数据当前时间，微秒级。
        LONGLONG relativeTime;          // 检测源数据相对时间，微秒级。
        unsigned int detectDataLen;     // 检测源数据长度。
        unsigned int softwareVersion;   // 软件版本号, 0xABCDEFGH，AB：厂家 CD：主版本 EFGH：子版本 厂商 1:欧姆龙 版本:V5.00。
        unsigned int softwareBuildDate; // 软件生成日期,0xYYYYMMDD。
        unsigned int faceCnt;           // 人脸的个数，最大40个。
        unsigned int faceDataLen[40];   // 每个人脸的长度。
    } NET_DVR_IVE_VFD_RESULT_HEAD_T;
    // 人脸侦测图片结构体。
    typedef struct
    {
        unsigned int type;    // 图片数据类型，0：JPG; 1：YUV。
        unsigned int status;  // 状态，0：invalid; 1：valid; 2：saved。
        unsigned int width;   // 图片宽度。
        unsigned int height;  // 图片高度。
        unsigned int dataLen; // 图片数据长度。
    } NET_DVR_IVE_VFD_RESULT_DATA_INFO_T;
    // 人脸侦测结果信息。
    typedef struct
    {
        int faceId;                                       // face ID Number。
        unsigned int ptWidth;                             // 坐标比例宽。
        unsigned int ptHeight;                            // 坐标比例高。
        NET_DVR_IVE_POINT_T ptLeftTop;                    // Left-Top     Face Coordinates
        NET_DVR_IVE_POINT_T ptRightTop;                   // Right-Top    Face Coordinates
        NET_DVR_IVE_POINT_T ptLeftBottom;                 // Left-Bottom  Face Coordinates
        NET_DVR_IVE_POINT_T ptRightBottom;                // Right-Bottom Face Coordinates
        int nPose;                                        // Face Pose
        int nConfidence;                                  // Confidence Degree
        int age;                                          // 年龄。
        int sex;                                          // 性别。
        int dtFrames;                                     // 累积帧。
        int featureSize;                                  // 人脸特征数据大小。
        NET_DVR_IVE_POINT_T stPosFaceImg;                 // 人脸左上角坐标(在检测源图片的位置)。
        float feature_score;                              // 特征值判断人脸可信度0~100。
        short eye_dist;                                   // 双眼距离。
        short blur;                                       // 模糊度。
        char pose_est_score;                              // 人脸姿态评估分数0~100。
        char detect_score;                                // 检测算法判断人脸可信度0~100。
        char illumination;                                // 抠图区域平均亮度。
        char faceliveness;                                // 活体0~100。
        char completeness;                                // 遮挡0~100。
        char glasses;                                     // 是否戴眼镜。
        char wearmask;                                    // 是否戴口罩:0：未检测，1：未戴口罩，2：戴口罩。
        char reserved1[1];                                // 预留字段。
        float comprehensive_score;                        // 综合评分，[90,100)：优秀；[80,90)：良好；[70,80)：一般；[60,70)：合格；[50,60)：可选，[0,50)：差。
        int temperature;                                  // 体温。
        int foreheadX;                                    // 额头坐标（临时添加）。
        int foreheadY;                                    // 额头坐标（临时添加）。
        NET_DVR_IVE_POINT_T stHotLeftTop;                 // 热成像人脸左上坐标。
        NET_DVR_IVE_POINT_T stHotRightBottom;             // 热成像人脸右下坐标。
        char cTemperatureMode;                            // 热成像测温模式，0：表示正常测温模式，1:表示温度矫正模式。
        char tempUnitsType;                               // 温度单位，0：摄氏度，1：华氏度。
        char cTemperatureStatus;                          // 体温状态，0：体温正常，1：低温异常，2:高温异常。
        char reserved[5];                                 // 预留字段。
        NET_DVR_IVE_VFD_RESULT_DATA_INFO_T stFaceImgData; // 人脸图像数据。
    } NET_DVR_IVE_VFD_RESULT_FACE_DATA_INFO_T;
    // 异常视频配置结构体。
    typedef struct _net_sdk_AVD_Config
    {
        unsigned int alarmHoldTime;         // 报警持续时间。
        unsigned int sceneChangeSwitch;     // 场景变更使能，0 或 1。
        unsigned int clarityAbnormalSwitch; // 视频模糊使能，0 或 1。
        unsigned int colorAbnormalSwitch;   // 视频偏色使能，0 或 1。
        unsigned int sensitivity;           // 灵敏度。
        unsigned int maxSensitivity;        // 最大灵敏度。
        unsigned int minSensitivity;        // 最小灵敏度。
        char resv[40];                      // 预留字段。
    } NET_SDK_AVD_CONFIG;
    // 异常信息。
    typedef struct
    {
        unsigned int eventId; // 事件ID。
        unsigned int status;  // 事件状态，0：none；1：开始，2：结束，3：正在发生。
        unsigned int type;    // 事件类型，0：无；1：场景；2：清晰；3：颜色。
    } NET_SDK_IVE_AVD_INFO_T;
    // 视频异常检测结构体。
    typedef struct
    {
        unsigned int count;                 // 数量。
        NET_SDK_IVE_AVD_INFO_T avdInfo[32]; // 异常信息。
    } NET_SDK_IVE_AVD_T;
    // 目标矩形框。
    typedef struct
    {
        unsigned int X1; // 左上角x坐标。
        unsigned int Y1; // 左上角y坐标。
        unsigned int X2; // 右下角x坐标。
        unsigned int Y2; // 右下角y坐标。
    } NET_SDK_IVE_RECT_T;
    // 绊线规则信息。
    typedef struct
    {
        unsigned int X1; // 起点x坐标。
        unsigned int Y1; // 起点y坐标。
        unsigned int X2; // 终点x坐标。
        unsigned int Y2; // 终点y坐标。
    } NET_SDK_IVE_LINE_T;
    // 点。
    typedef struct
    {
        int X; // X坐标。
        int Y; // Y坐标。
    } NET_SDK_IVE_POINT_T;
    // 事件数据原图结构体。
    typedef struct
    {
        unsigned int type;                     // 图片编码类型，0：JPG; 1：YUV。
        unsigned int status;                   // 状态，0：invalid; 1：valid; 2：saved。
        unsigned int width;                    // 图片宽度。
        unsigned int height;                   // 图片高度。
        unsigned int dataLen;                  // 图片数据长度。
        unsigned int targetCnt;                // 目标个数。
        unsigned int targetDataLen[40];        // 每个目标的长度。
        LONGLONG releativePts;                 // 相对时间戳。
        unsigned char extendFlag;              // 0 表示旧协议，不支持全局计数器，1表示支持全局计数器。
        unsigned char reserve1[3];             // 预留。
        unsigned int globalEnterCarCounter;    // 总进入车辆数，一直累计。
        unsigned int globalEnterPersonCounter; // 总进入人数，一直累计。
        unsigned int globalEnterBikeCounter;   // 总进入非数，一直累计。
        unsigned int globalLeaveCarCounter;    // 总离开车辆数，一直累计。
        unsigned int globalLeavePersonCounter; // 总离开车辆数，一直累计。
        unsigned int globalLeaveBikeCounter;   // 总离开车辆数，一直累计。
        unsigned char reserve[36];             // 预留字段。
    } NET_SDK_IVE_EventData_T;
    // 事件数据目标图结构体。
    typedef struct
    {
        int targetId;                // 目标ID。
        unsigned int type;           // 目标图编码类型，0：JPG; 1：YUV。
        unsigned int status;         // 目标图状态，0：INVALID; 1：VALID; 2：SAVED。
        unsigned int width;          // 图片宽度。
        unsigned int height;         // 图片高度。
        NET_SDK_IVE_RECT_T pos;      // 目标矩形框。
        unsigned int dataLen;        // 图片数据长度。
        unsigned char targetType;    // 目标类型。
        unsigned char reserved[3];   // 预留字段。
        LONGLONG absolutePts;        // 绝对时间戳
        unsigned char reserved1[44]; // 预留字段。
    } NET_SDK_IVE_EvenTargetData_T;
    // 目标轨迹结构体。
    typedef struct
    {
        unsigned int length;            // 轨迹长度，即个数。
        NET_SDK_IVE_POINT_T points[32]; // 中心点坐标。
    } NET_SDK_IVE_TRAJECT_T;
    // 目标轨迹信息。
    typedef struct
    {
        unsigned int targetId;         // 目标ID。
        NET_SDK_IVE_POINT_T point;     // 当前位置中心点坐标。
        NET_SDK_IVE_RECT_T rect;       // 目标轮廓矩形框。
        unsigned int velocity;         // 速度。
        unsigned int direction;        // 方向。
        NET_SDK_IVE_TRAJECT_T traject; // 轨迹。
    } NET_SDK_IVE_TGT_INFO_T;
    // 目标信息。
    typedef struct
    {
        unsigned int targetNum;                // 数量。
        NET_SDK_IVE_TGT_INFO_T targetInfo[32]; // 轨迹信息。
    } NET_SDK_IVE_TARGET_T;
    // 规则区域结构体。
    typedef struct
    {
        unsigned int pointNum;         // 区域包含点的个数（0或3到8）。
        NET_SDK_IVE_POINT_T point[32]; // 点的坐标信息。
    } NET_SDK_IVE_RULE_BOUNDARY_T;
    // 区域入侵目标信息结构体。
    typedef struct
    {
        unsigned int eventId;                 // 事件ID。
        unsigned int status;                  // 报警状态,0:none；1:start；2:end；3:procedure。
        unsigned int targetId;                // 目标ID。
        NET_SDK_IVE_RULE_BOUNDARY_T boundary; // 区域入域规则信息。
        NET_SDK_IVE_RECT_T rect;              // 目标矩形框。
    } NET_SDK_IVE_PER_INFO_T;
    // 区域入侵信息结构体。
    typedef struct
    {
        unsigned int count;                 // 个数。
        NET_SDK_IVE_PER_INFO_T perInfo[32]; // 区域入侵分析结果信息。
    } NET_SDK_IVE_PERIMETER_T;
    // 绊线分析目标结果信息。
    typedef struct
    {
        unsigned int eventId;    // 事件ID。
        unsigned int status;     // 报警状态,0:none；1:start；2:end；3:procedure。
        unsigned int targetId;   // 目标ID。
        NET_SDK_IVE_LINE_T line; // 绊线规则信息。
        NET_SDK_IVE_RECT_T rect; // 目标矩形框。
    } NET_SDK_IVE_TRIP_INFO_T;
    // 绊线分析结果。
    typedef struct
    {
        unsigned int count;                   // 个数。
        NET_SDK_IVE_TRIP_INFO_T tripInfo[32]; // 绊线分析结果信息。
    } NET_SDK_IVE_TRIPWIRE_T;
    // 绊线检测与区域入侵侦测结构体。
    typedef struct
    {
        NET_SDK_IVE_PERIMETER_T perimeter; // 区域入侵。
        NET_SDK_IVE_TRIPWIRE_T tripwire;   // 绊线检测。
    } NET_SDK_IVE_PEA_T;
    // 物品看护信息。
    typedef struct
    {
        unsigned int eventId;    // 事件ID。
        unsigned int status;     // 0:none；1:start；2:end；3:procedure。
        unsigned int targetId;   // 目标ID。
        NET_SDK_IVE_RECT_T rect; // 目标矩形框。
    } NET_SDK_IVE_OSC_INFO_T;
    // 物品看护检测结果。
    typedef struct
    {
        unsigned int count;                 // 个数。
        NET_SDK_IVE_OSC_INFO_T oscInfo[32]; // 物品看护信息。
    } NET_SDK_IVE_OSC_T;
    // 人数信息。
    typedef struct
    {
        NET_SDK_IVE_RECT_T stRectInfo; // 目标矩形框。
        unsigned char iCrossLineType;  // 跨线类型。
    } NET_SDK_IVE_CPC_INFO_T;
    // 人流量统计信息头。
    typedef struct
    {
        unsigned long long iRelativeTick; // 时间戳。
        unsigned int iCrossInNum;         // 跨线类型I的人数。
        unsigned int iCrossOutNum;        // 跨线类型II的人数。
    } NET_SDK_IVE_CPC_HEAD_INFO_T;
    // 人群密度检测信息。
    typedef struct
    {
        unsigned int iRatio;     // 人群密度等级。
        NET_SDK_IVE_RECT_T rect; // 目标矩形框。
    } NET_SDK_IVE_CDD_INFO_T;
    // 人员入侵侦测信息。
    typedef struct
    {
        unsigned int iTargerId;  // 目标ID号。
        NET_SDK_IVE_RECT_T rect; // 目标矩形框。
    } NET_SDK_IVE_IPD_INFO_T;
    // 人员入侵侦测信息头。
    typedef struct
    {
        unsigned long long iRelativeTick; // 时间戳。
        bool bTriggerAlarm;               // 是否触发了报警。
    } NET_SDK_IVE_IPD_HEAD_INFO_T;
    // N9000人脸比对结构体。
    typedef struct
    {
        DD_TIME_EX frameTime;      // 帧时间。
        unsigned int dwRealFaceID; // 抓拍人脸ID。
        unsigned int dwGrpID;      // 特征组ID。
        unsigned int dwLibFaceID;  // 特征库人脸ID。
        unsigned int dwSimilar;    // 相似度。
        unsigned char byName[32];  // 姓名。
        unsigned int Channel;      // 通道ID。
        unsigned int imgLen; // 人脸数据长度。
    } NET_SDK_IVE_FACE_MATCH_T;
    // 人脸特征库摘要信息。
    typedef struct _net_sdk_tag_avp_store_face_abstract_info
    {
        char szName[32];                // 名称。
        unsigned int dwBirth;           // 出生日期,如19991234。
        char szNativePlace[16];         // 籍贯。
        char szNote[16];                // 备注。
        unsigned char byPicNum;         // 图片数量，最大5张。
        unsigned char byTypeCredential; // 证件类型。
        unsigned char bySex;            // 性别，0：male；1：female。
        unsigned char byGroupCount;     // 组数量。
        unsigned char byGroupID[4];     // 所属组ID。
        union
        {
            struct
            {
                unsigned int dwStartTime;// 开始时间。
                unsigned int dwReserve[3]; // 保留字段。
                unsigned int dwEndTime; // 结束时间。
                unsigned char byReserve[11]; // 保留字段。
                unsigned char byContentType; // 内容类型。
            } PeriodV1; // PeriodV1

            struct
            {
                unsigned int byWeekOrDate; // 周或日期。
                unsigned int dwReserve[3]; // 保留字段。
                unsigned short wStartTime; // 开始时间。
                unsigned short wEndTime;    // 结束时间。
                unsigned short wReserve[5]; // 保留字段。
                unsigned char byMode;  // 录像模式。
                unsigned char byContentType; // 录像内容类型。
            } PeriodV2; // V2.0

            struct
            {
                unsigned char dwReserve[31]; //预留
                unsigned char byContentType; //内容类型。
            } PlaceHolder; // 占位。
        } TimeCycle; // 时间周期。

        char szCredential[32];        // 证件号码, '\0' 结束，具有唯一性。
        unsigned char byPhoneNum[16]; // 手机号码。
        unsigned char byIDParam[16];  // ID，具有唯一性。
    } NET_SDK_AVPSTORE_FACE_ABSTRACT_INFO;
    // TLV buffer 描述。
    typedef struct _net_sdk_tag_TLV_buffer_description
    {
        unsigned char ucID;      // 1B，数据ID,由应用方定义。
        unsigned char ucVersion; // 1B，数据版本,由应用方定义。
        unsigned short usNumber; // 2B，单位数量,最多65535。
        unsigned int dwSize;     // 4B，单个信息大小, 总长度=usNumber*dwSize。
    } NET_SDK_TLV_BUFFER_DESC;
    // 特征数据头信息。
    typedef struct
    {
        unsigned short usPureFeatureSize; // 特征大小。
        unsigned char byAlgVersion1;      // 算法版本1。
        unsigned char byFeatureType;      // 特征类型
        unsigned char byManufactory;      // 特征工厂。
        unsigned char byHeaderSize;       // 头大小。
        unsigned char byAlgVersion2;      // 算法版本2。
        unsigned char byReserved;         // 预留字段。
    } NET_SDK_FEATURE_DATA_HEADER;
    // 图像显示参数。
    typedef struct
    {
        unsigned int minValue;     // 最小值。
        unsigned int maxValue;     // 最大值。
        unsigned int curValue;     // 当前值。
        unsigned int defaultValue; // 默认值。
    } NET_SDK_IMAGE_EFFECT_T;
    // 通道在线状态。
    typedef struct _net_sdk_ch_device_status_
    {
        unsigned short channel;                // 通道，从0开始。
        unsigned short status;                 // 连接状态，0：offline，videoloss；1: online，signal。
        unsigned int chlType;                  // 参考CHANNEL_TYPE。
        char name[DD_MAX_CAMERA_NAME_BUF_LEN]; // 设备名称。
        unsigned char resv[32];                // 预留字段。
    } NET_SDK_CH_DEVICE_STATUS;
    // 通道设备支持鱼眼信息。
    typedef struct _net_sdk_ch_device_support_
    {
        unsigned short channel;       // 通道，从0开始。
        unsigned char supportFisheye; // 是否支持鱼眼。
        unsigned char resv[33];       // 预留字段。
    } NET_SDK_CH_DEVICE_SUPPORT;
    // 人脸比对组信息。
    typedef struct _net_sdk_face_info_group_item_
    {
        unsigned char guid[48];         // 组的guid。
        char name[DD_MAX_NAME_LEN];     // 组的名称。
        unsigned int property;          // 目标组类型，参考NET_SDK_FACE_INFO_GROUP_PROPERTY_TYPE。
        unsigned int groupId;           // 组的ID。
        unsigned int enableAlarmSwitch; // 是否启动报警。
    } NET_SDK_FACE_INFO_GROUP_ITEM;
    // 增加人脸比对目标组的结构体。
    typedef struct _net_sdk_face_info_group_add_
    {
        char name[DD_MAX_NAME_LEN]; // 组的名称。
        unsigned int property;      // 目标组类型，参考NET_SDK_FACE_INFO_GROUP_PROPERTY_TYPE。
    } NET_SDK_FACE_INFO_GROUP_ADD;
    // 删除人脸比对目标组的结构体。
    typedef struct _net_sdk_face_info_group_del_
    {
        unsigned char guid[48]; // 组的guid。
    } NET_SDK_FACE_INFO_GROUP_DEL;
    // 删除人脸比对目标组的扩展结构体。
    typedef struct _net_sdk_face_info_group_del_ex_
    {
        unsigned int groupId;   // 组的ID，中国定制版本用此参数。
        unsigned char guid[48]; // 组的guid，通用版本用此参数。
    } NET_SDK_FACE_INFO_GROUP_DEL_EX;
    // 查询人脸比对目标结构体。
    typedef struct _net_sdk_face_info_list_get_
    {
        unsigned int pageIndex;     // 查询第几页（必填）。
        unsigned int pageSize;      // 每页数量（必填）。
        unsigned int groupId;       // 目标组ID（必填）。
        char name[DD_MAX_NAME_LEN]; // 目标名称 (可为空)，不填时清空，NET_SDK_FACE_INFO_LIST_ITEM中的name。
        unsigned int itemId;        // 目标ID (可为空)，不填时清零，NET_SDK_FACE_INFO_LIST_ITEM中的itemId。
    } NET_SDK_FACE_INFO_LIST_GET;
    // 人脸比对目标所在组信息。
    typedef struct _net_sdk_face_info_list_item_groups_
    {
        unsigned int groupId;      // 组id，获取目标list返回的时候没有guid。
        unsigned char guid[48];    // 组GUID，增加，编辑目标必须要用guid。
        DD_TIME_EX validStartTime; // property为NET_SDK_FACE_INFO_GROUP_PROPERTY_LIMITED时才有validStartTime，validEndTime。
        DD_TIME_EX validEndTime;   // property为NET_SDK_FACE_INFO_GROUP_PROPERTY_LIMITED时才有validStartTime，validEndTime。
    } NET_SDK_FACE_INFO_LIST_ITEM_GROUPS;
    // NVR人脸比对目标信息。
    typedef struct _net_sdk_face_info_list_item_
    {
        unsigned int itemId;                                                // 目标Id。
        char name[DD_MAX_NAME_LEN];                                         // 姓名。
        unsigned int sex;                                                   // 性别，0：男性，1：女性。
        unsigned int birthday;                                              // 生日，格式：YYYYMMDD。
        char nativePlace[DD_MAX_NAME_LEN];                                  // 籍贯。
        unsigned int certificateType;                                       // 证件类型，目前只有0:idCard。
        char certificateNum[DD_MAX_CERTIFICATE_NUM];                        // 证件号码。
        char mobile[20];                                                    // 电话。
        char number[20];                                                    // 编号。
        unsigned int faceImgCount;                                          // 人脸图数量。
        NET_SDK_FACE_INFO_LIST_ITEM_GROUPS groups[DD_MAX_FACE_INFO_GROUPS]; // 所在目标组信息。最大属于16个组。
    } NET_SDK_FACE_INFO_LIST_ITEM;
    // 查询返回的人脸比对目标列表。
    typedef struct _net_sdk_face_info_list_
    {
        unsigned int totalNum;                          // 总目标数。
        unsigned int listNum;                           // 此次返回目标个数。
        NET_SDK_FACE_INFO_LIST_ITEM* pFaceInfoListItem; // 返回目标的列表。
    } NET_SDK_FACE_INFO_LIST;
    // 通道图片信息，可做通道抓取的人脸比对目标图。
    typedef struct _net_sdk_face_img_info_ch_
    {
        DD_TIME_EX frameTime;     // 抓拍时间。
        unsigned int snapImgId;   // 抓拍图片id。
        unsigned int targetImgId; // 目标图片id。
        unsigned int chl;         // 抓拍通道，若返回255 表示已经删除的通道。
        unsigned char isPanorama; // 0表示抓拍图片，1表示全景图。
        unsigned char resv[7];    // 预留字段。
    } NET_SDK_FACE_IMG_INFO_CH;
    // NVR增加人脸比对目标。
    typedef struct _net_sdk_face_info_add_
    {
        NET_SDK_FACE_INFO_LIST_ITEM sFaceInfoItem;                   // 人脸特性信息。
        unsigned int imgNum;                                         // sFaceImgInfo中的图片数目。
        NET_SDK_FACE_IMG_INFO_CH sFaceImgInfo[DD_MAX_FACE_INFO_IMG]; // 通道图片信息，最大5张。
        unsigned int haveImgData;                                    // 是否有外部传送的图片数据，0：无，1：有。
        unsigned int imgWidth;                                       // 外部传送的图片宽，haveImgData为1时有效。
        unsigned int imgHeight;                                      // 部传送的图片高， haveImgData为1时有效。。
        unsigned int imgLen;                                         // 外部传送的图片大小，haveImgData为1时有效。
        unsigned char* imgData;                                      // 图片数据，haveImgData为1时有效。
    } NET_SDK_FACE_INFO_ADD;
    // 编辑人脸比对目标。
    typedef struct _net_sdk_face_info_edit_
    {
        unsigned int delFaceImgs[DD_MAX_FACE_INFO_IMG]; // 需要删除的目标图片下标。
        NET_SDK_FACE_INFO_ADD sFaceInfoItem;            // 修改的目标信息;
    } NET_SDK_FACE_INFO_EDIT;
    // 复制人脸信息结构体。
    typedef struct _net_sdk_face_info_copy_
    {
        unsigned int itemId;                         // 目标ID，通过此id去获取图片。
        char name[DD_MAX_NAME_LEN];                  // 目标姓名，必填。
        unsigned int sex;                            // 性别，0:male；1:female。
        unsigned int birthday;                       // 生日。
        char nativePlace[DD_MAX_NAME_LEN];           // 籍贯。
        unsigned int certificateType;                // 证件类型，目前只有0:idCard。
        char certificateNum[DD_MAX_CERTIFICATE_NUM]; // 证件号码。
        char mobile[20];                             // 电话。
        char number[20];                             // 编号。
        unsigned char guid[48];                      // 组GUID。
    } NET_SDK_FACE_INFO_COPY;
    // 删除人脸信息结构体。
    typedef struct _net_sdk_face_info_del_
    {
        unsigned int faceInfoListItemId;                // 目标Id。
        unsigned int groupsId[DD_MAX_FACE_INFO_GROUPS]; // 目标所在目标组Id。
    } NET_SDK_FACE_INFO_DEL;
    // 目标组人脸比对报警联动信息。
    typedef struct _net_sdk_face_match_alarm_trigger_
    {
        unsigned char guid[48];       // 组GUID。
        unsigned int groupId;         // 组ID。
        unsigned char groupSwitch;    // 是否启用。
        unsigned char alarmOutSwitch; // 是否开启联动报警输出。
        unsigned char alarmOut[16];   // 联动报警输出默认最多16个，下标从1开始。
        unsigned char recSwitch;      // 录像。
        unsigned int recCH[128];      // 联动录像通道，下标从1开始。
        unsigned char snapSwitch;     // 抓图。
        unsigned int snapCH[128];     // 联动抓图通道，下标从1开始。
        unsigned int popVideo;        // 视频弹出。
        unsigned char msgPushSwitch;  // 联动消息推送。
        unsigned char buzzerSwitch;   // 联动蜂鸣器。
        unsigned char popMsgSwitch;   // 联动弹出消息。
        unsigned char emailSwitch;    // 联动邮件。
    } NET_SDK_FACE_MATCH_ALARM_TRIGGER;
    // 人脸对比通道组。
    typedef struct _net_sdk_face_match_chan_group_
    {
        unsigned int faceFeatureGroupsNum;     // 通道拥有的目标组个数。
        unsigned int pfaceFeatureGroupIDs[16]; // 通道拥有的目标组ID列表,有效个数为faceFeatureGroupsNum。
    } NET_SDK_FACE_MATCH_CHAN_GROUP;
    // 人脸比对报警。
    typedef struct _net_sdk_face_match_alarm_
    {
        unsigned int similarity;    // 对比相似度。
        unsigned int enableCH[128]; // 开启的通道，通道下标1开始。
        unsigned int faceFeatureGroupsNum;                        // 目标组联动信息个数。
        NET_SDK_FACE_MATCH_ALARM_TRIGGER* pFaceMatchAlarmTrigger; // 目标组联动信息
    } NET_SDK_FACE_MATCH_ALARM;
    // 查询的人脸图像信息。
    typedef struct _net_sdk_face_info_img_get_
    {
        unsigned int itemId; // 目标id。
        unsigned int index;  // NET_SDK_FACE_INFO_LIST_ITEM中的faceImgCount的index，从1开始
    } NET_SDK_FACE_INFO_IMG_GET;
    // 人脸目标图片数据。
    typedef struct _net_sdk_face_info_img_data_
    {
        unsigned int imgLen;    // 目标图片长度。
        unsigned int grade;     // 人脸评分。
        unsigned char* imgData; // 目标图片数据。
    } NET_SDK_FACE_INFO_IMG_DATA;
    // 以图搜图结构体。
    typedef struct _net_sdk_search_image_by_image_
    {
        unsigned int pageIndex;        // 查询的第几页。
        unsigned int pageSize;         // 每页数量。
        unsigned int similarity;       // 相似度。
        unsigned int resultCountLimit; // 结果个数限制。
        DD_TIME_EX startTime;          // 开始时间。
        DD_TIME_EX endTime;            // 结束时间。
        unsigned int searchType;       // 搜索类型，参考NET_SDK_SEARCH_IMAGE_BY_IMAGE_TYPE。
        struct
        {
            unsigned int itemId;            // 目标ID
        } sfaceFeatures;                    // 人脸特征，当searchType为SEARCH_IMAGE_BY_FACE_FEATURES。
        NET_SDK_FACE_IMG_INFO_CH sfaceImgs; // 人脸图像，当searchType为SEARCH_IMAGE_BY_FACE_FEATURE_GROUPS。
        struct
        {
            unsigned int groupsId; // 人脸组ID。
        } sfaceFeatureGroups;      // 人脸组
        struct
        {
            unsigned int isContainRecognized;    // 是否包含已识别的。
            unsigned int isContainNotRecognized; // 是否包含未识别的。
            unsigned int groupsId;               // 人脸组ID。
        } srecognizedFilter;                     // 识别过滤器。
        struct
        {
            unsigned int imgWidth;  // 图片宽度。
            unsigned int imgHeight; // 图片高度。
            unsigned int imgLen;    // 图像数据长度。
            unsigned char* imgData; // 图像数据。
        } sfaceImgData;             // 人脸图像数据，当searchType为SEARCH_IMAGE_BY_FACE_IMAGE_DATA。
    } NET_SDK_SEARCH_IMAGE_BY_IMAGE;
    // 以图搜图V2。
    typedef struct _net_sdk_search_image_by_image_v2
    {
        unsigned int limitNum;               // 数量限制。
        DD_TIME_EX startTime;                // 开始时间。
        DD_TIME_EX endTime;                  // 结束时间。
        unsigned int similarity;             // 相似度。
        unsigned int searchType;             // 搜索类型，参考NET_SDK_SEARCH_IMAGE_BY_IMAGE_TYPE。
        unsigned int imgSourceType;          // 图片来源，当searchType为SEARCH_IMAGE_BY_IMAGE时用NET_SDK_SEARCH_IMAGE_SOURCE_V2。
        unsigned int imgNum;                 // 图片id数量，当searchType为SEARCH_IMAGE_BY_IMAGE时,imgSourceType为FROM_ALBUM用到。
        unsigned int* imgId;                 // 图片id，当searchType为SEARCH_IMAGE_BY_IMAGE时,imgSourceType为FROM_ALBUM用到。
        unsigned int eventType;              // 当searchType为SEARCH_IMAGE_BY_EVENT时用到，NET_SDK_SEARCH_IMAGE_BY_EVENT_TYPE_V2。
        unsigned int groupsNum;              // 目标库数量，当searchType为SEARCH_IMAGE_BY_IMAGE时,imgSourceType为FROM_GROUP用到。
        unsigned int* groupsId;              // 目标库Id，当searchType为SEARCH_IMAGE_BY_IMAGE时,imgSourceType为FROM_GROUP用到。
        unsigned int sfaceImgsNum;           // 图片数量，当searchType为SEARCH_IMAGE_BY_IMAGE时,imgSourceType为FROM_SNAP用到。
        NET_SDK_FACE_IMG_INFO_CH* sfaceImgs; // SEARCH_IMAGE_BY_FACE_IMAGES,当searchType为SEARCH_IMAGE_BY_IMAGE时,imgSourceType为FROM_SNAP用到。
        struct
        {
            unsigned int imgWidth;  // 图片宽度。
            unsigned int imgHeight; // 图片高度。
            unsigned int imgLen;    // 图像数据长度。
            unsigned char* imgData; // 图像数据。
        } sfaceImgData;             // 当searchType为SEARCH_IMAGE_BY_IMAGE时,imgSourceType为FROM_EXTERNAL用到。
    } NET_SDK_SEARCH_IMAGE_BY_IMAGE_V2;
    // 搜索到的人脸图片信息。
    typedef struct _net_sdk_search_image_item_
    {
        DD_TIME_EX recStartTime;           // 包含人脸的录像开始时间。
        DD_TIME_EX recEndTime;             // 包含人脸的录像开始时间。
        unsigned int similarity;           // 相似度。
        unsigned int faceFeatureId;        // 通过人脸特征搜索时，和哪个特征匹配。
        NET_SDK_FACE_IMG_INFO_CH sfaceImg; // 通过人脸图片搜索时，和哪个图片匹配。
        unsigned char resv[4];             // 预留字段。
    } NET_SDK_SEARCH_IMAGE_ITEM;
    // 以图搜图返回信息。
    typedef struct _net_sdk_search_image_by_image_list_
    {
        unsigned int bEnd;                           // 是否已全部返回。
        unsigned int listNum;                        // 返回数据条数。
        NET_SDK_SEARCH_IMAGE_ITEM* pSearchImageItem; // 返回搜索到的人脸信息。
    } NET_SDK_SEARCH_IMAGE_BY_IMAGE_LIST;
    // 通道人脸抓图数据。
    typedef struct _net_sdk_ch_snap_face_img_list_
    {
        unsigned int bEnd;                        // 数据是否全部返回。
        unsigned int listNum;                     // 当前返回信息条数。
        NET_SDK_FACE_IMG_INFO_CH* pCHFaceImgItem; // 抓到的人脸信息。
    } NET_SDK_CH_SNAP_FACE_IMG_LIST;
    // 查询通道人脸图片。
    typedef struct _net_sdk_ch_snap_face_img_list_sreach_
    {
        DWORD dwChannel;       // 抓图通道。
        DD_TIME_EX startTime;  // 开始时间。
        DD_TIME_EX endTime;    // 结束时间。
        DWORD pageIndex;       // 第几页。
        DWORD pageSize;        // 每页数量。
        unsigned char resv[8]; // 预留字段
    } NET_SDK_CH_SNAP_FACE_IMG_LIST_SEARCH;
    // 搜索智能数据结构体。
    typedef struct _net_sdk_search_smart_target
    {
        unsigned int limitNum;               // 最大数量限制。
        DD_TIME_EX startTime;                // 开始时间。
        DD_TIME_EX endTime;                  // 结束时间。
        unsigned char faceDetection;         // 是否搜索人脸检测，1：搜索，0：不搜索。
        unsigned char faceMatchWhiteList;    // 是否搜索人脸比对白名单列表，1：搜索，0：不搜索。
        unsigned char faceMatchBlackList;    // 是否搜索人脸比对黑名单列表，1：搜索，0：不搜索。
        unsigned char faceMatchStrangerList; // 是否搜索人脸比对陌生人列表，1：搜索，0：不搜索。
        unsigned char intrusion;             // 是否搜索区域入侵，1：搜索，0：不搜索。
        unsigned char tripwire;              // 是否搜索绊线检测，1：搜索，0：不搜索。
        unsigned char car;                   // 是否搜索汽车，1：搜索，0：不搜索。
        unsigned char motor;                 // 是否搜索摩托车，1：搜索，0：不搜索。
        unsigned char male;                  // 是否搜索男性，1：搜索，0：不搜索。
        unsigned char female;                // 是否搜索女性，1：搜索，0：不搜索。
        unsigned char resv[22];              // 预留字段。
    } NET_SDK_SEARCH_SMART_TARGET;
    // 智能目标截图信息结构体。
    typedef struct _net_sdk_smart_target_snap_img_
    {
        DD_TIME_EX frameTime;       // 帧时间。
        unsigned int imgId;         // 图像ID。
        unsigned int chl;           // 截图通道，从0开始，返回值 255 表示已经删除的通道。
        unsigned char pathGUID[48]; // 数据所在的存储GUID
        unsigned int sectionNo;     // 章节编号。
        unsigned int fileIndex;     // 录像文件索引。
        unsigned int blockNo;       // 块编号。
        unsigned int offset;        // 偏移。
        unsigned int eventType;     // 事件类型，参考DD_EVENT_TYPE。
        unsigned char isPanorama;   // 是否是全景图， 0：抓拍图片，1：全景图。
        unsigned char resv[7];      // 预留字段。
    } NET_SDK_SMART_TARGET_SNAP_IMG;
    // 智能目标截图列表。
    typedef struct _net_sdk_smart_target_snap_img_list_
    {
        unsigned int bEnd;                       // 搜索是否结束，1：表搜图已结束， 0：表示后面还有。
        unsigned int listNum;                    // 返回的数量，即pImgItem的个数。
        NET_SDK_SMART_TARGET_SNAP_IMG* pImgItem; // 目标截图信息。
    } NET_SDK_SMART_TARGET_SNAP_IMG_LIST;
    // 人脸图像统计V2结构体。
    typedef struct _net_sdk_face_img_statistic_v2
    {
        unsigned int limitNum;            // 最大数量。
        DD_TIME_EX startTime;             // 开始时间。
        DD_TIME_EX endTime;               // 结束时间。
        unsigned int timeQuantum;         // 时间量化方式，参考NET_SDK_TIMEQUANTUM_TYPE。
        unsigned char faceDetection;      // 是否搜索人脸检测，1：搜索，0：不搜索。
        unsigned char faceMatchWhiteList; // 是否搜索人脸比对白名单列表，1：搜索，0：不搜索。
        unsigned char faceMatchBlackList; // 是否搜索人脸比对黑名单列表，1：搜索，0：不搜索。
        unsigned char faceMatchStranger;  // 是否搜索人脸比对陌生人列表，1：搜索，0：不搜索。
        unsigned char intrusion;          // 是否搜索区域入侵，1：搜索，0：不搜索。
        unsigned char tripwire;           // 是否搜索绊线检测，1：搜索，0：不搜索。
        unsigned char passLine;           // 是否搜索passline检测，1：搜索，0：不搜索。
        unsigned char deduplicate;        // 默认去重。
        unsigned char car;                // 是否搜索汽车，1：搜索，0：不搜索。
        unsigned char motor;              // 是否搜索摩托车，1：搜索，0：不搜索。
        unsigned char male;               // 是否搜索男性，1：搜索，0：不搜索。
        unsigned char female;             // 是否搜索女性，1：搜索，0：不搜索。
        unsigned char resv[22];           // 预留字段。
    } NET_SDK_FACE_IMG_STATISTIC_V2;
    // 通道人脸图像统计信息结构体。
    typedef struct _net_sdk_face_img_statistic_result_chl
    {
        unsigned int chlId;    // 通道号，从0开始。
        unsigned int imageNum; // 图像数量。
    } NET_SDK_FACE_IMG_STATISTIC_RESULT_CHL;
    // 人脸图像统计结果。
    typedef struct _net_sdk_face_img_statistic_result
    {
        unsigned int imageTotalNum;                   // 图像数量。
        unsigned int chlNum;                          // 通道数量。
        NET_SDK_FACE_IMG_STATISTIC_RESULT_CHL* pItem; // 通道人脸统计信息列表。
    } NET_SDK_FACE_IMG_STATISTIC_RESULT;
    // 人脸图像统计结果列表。
    typedef struct _net_sdk_face_img_statistic_result_list
    {
        unsigned int resNum;                      // 结果数量。
        NET_SDK_FACE_IMG_STATISTIC_RESULT* pItem; // 人脸图像统计结果列表。
    } NET_SDK_FACE_IMG_STATISTIC_RESULT_LIST;
    // IPC人脸比对基本信息。
    typedef struct NET_SDK_IVE_BASE_INFO_T
    {
        long long i64SnapTime;   // 抓拍时间。
        unsigned int iSnapPicId; // 抓拍ID。
        int iSimilarity;         // 人脸比对相似度（0-100）。
        int iPersonId;           // 人员ID。
        int iType;               // 名单类型，0：陌生人，1：白名单；2：黑名单。
        char szName[128];        // 姓名。
        int iMale;               // 性别，1：male，0：female。
        int iAge;                // 年龄。
        char szIdentifyNum[128]; // 身份识别号。
        char szTel[64];          // 电话。
        char szRes[128];         // 预留字段。
        int iSnapPicQuality;     // 抓拍人脸质量。
        int iSnapPicAge;         // 抓拍人脸年龄。
        int iSnapPicSex;         // 抓拍人脸性别。
        char livingBody;         // 是否是活体，1：活体；0：非活。
        char comparisonRes;      // 比对结果，1：成功；0：失败。
        char wearmask;           // 是否戴口罩，0：未检测；1：未戴口罩；2：戴口罩。
        char tempUnitsType;      // 温度单位，0：摄氏度；1：华氏度。
        int temperature;         // 体温。
        char keyID[36];          // 人脸库主键。
        char szReserve[20];      // 预留字段。

    } NET_SDK_IVE_BASE_INFO;
    // 智能事件图片信息。
    typedef struct NET_SDK_IVE_PICTURE_INFO_T
    {
        int iWidth;     // 图片宽。
        int iHeight;    // 图片高。
        int iPicFormat; // 图片格式。0：JPG; 1：YUV。
        int iPicSize;   // 图片大小。
    } NET_SDK_IVE_PICTURE_INFO;
    // 绊线检测图片信息结构体。
    typedef struct NET_SDK_PASSLINE_PICTURE_INFO_T
    {
        int iWidth;     // 图片宽。
        int iHeight;    // 图片高。
        int iPicFormat; // 图片格式。0：JPG; 1：YUV。
        int iPicSize;   // 图片大小。
    } NET_SDK_PASSLINE_PICTURE_INFO;
    // IPC人脸比对数据集添加结构体。
    typedef struct NET_SDK_IVE_FACE_MATCH_ADD_ALBUM_INFO_T
    {
        int iType;               // 名单类型，0：陌生人；1：白名单；2：黑名单。
        char szName[128];        // 姓名。
        int iMale;               // 性别，0：女性，1：男性。
        int iAge;                // 年龄。
        char szIdentifyNum[128]; // 身份识别号。
        char szTel[64];          // 电话。
        int iWidth;              // 图片宽。
        int iHeight;             // 图片高。
        int iPicFormat;          // 图片格式，0：JPG；目前仅支持jpg。
        int iPicSize;            // 图片大小。
        char szRes[128];         // 预留字段。
    } NET_SDK_IVE_FACE_MATCH_ADD_ALBUM_INFO;
    // 人脸比对数据操作响应结果。
    typedef struct _net_sdk_net_reply
    {
        unsigned int dwResult; // 操作结果，0：失败，1：成功。
    } NET_SDK_NET_REPLY_RESULT;
    // 人脸比对添加人脸响应结构体。
    typedef struct _net_sdk_ive_face_match_add_face_reply_t
    {
        unsigned int dwResult; // 操作结果，0：失败，1：成功。
        int iPersonId;         // 人员ID。
        char szRes[32];        // 预留字段。
    } NET_SDK_IVE_FACE_MATCH_ADD_FACE_REPLY_T;
    // 人脸比对数据集删除结构体。
    typedef struct NET_SDK_IVE_FACE_MATCH_DELE_ALBUM_INFO_T
    {
        bool bUseKeyFilter;      // 使用键值过滤删除。
        int iKey;                // 键值。
        bool bUseTypeFilter;     // 使用黑白名单过滤删除。
        int iType;               // 名单类型，0：陌生人 1：白名单 2：黑名单。
        bool bUseSexFilter;      // 使用性别过滤删除。
        int iMale;               // 性别，1：male；0：female。
        bool bUseName;           // 使用姓名模糊查询。
        char szName[128];        // 姓名
        bool bUseIdentify;       // 使用ID匹配.
        char szIdentifyNum[128]; // 特征编号。
    } NET_SDK_IVE_FACE_MATCH_DELE_ALBUM_INFO;
    // 人脸比对数据集修改结响应构体。
    typedef struct NET_SDK_IVE_FACE_MATCH_MODIFY_ALBUM_INFO_T
    {
        int iKey;                                         // 键值。
        NET_SDK_IVE_FACE_MATCH_ADD_ALBUM_INFO stBaseInfo; // 基本信息。
    } NET_SDK_IVE_FACE_MATCH_MODIFY_ALBUM_INFO;
    // 人脸比对数据集查询结构体。
    typedef struct NET_SDK_IVE_FACE_MATCH_QUERY_ALBUM_INFO_T
    {
        int iPageNum;            // 页码（从0开始）。
        int iPageSize;           // 每页条目数（范围1-10）。
        bool bUseKeyFilter;      // 使用键值过滤删除。
        int iKey;                // 键值。
        bool bUseNameFilter;     // 使用姓名过滤查询。
        char szName[128];        // 姓名。
        bool bUseTypeFilter;     // 使用黑白名单过滤查询。
        int iType;               // 名单类型，0：陌生人；1：白名单；2：黑名单。
        bool bUseSexFilter;      // 使用性别过滤查询。
        int iMale;               // 性别，1：male；0：female。
        bool bUseIdentify;       // 使用ID匹配。
        char szIdentifyNum[128]; // 特征编号。
    } NET_SDK_IVE_FACE_MATCH_QUERY_ALBUM_INFO;
    // 人脸比对数据集查询响应结构体。
    typedef struct NET_SDK_IVE_FACE_MATCH_QUERY_ALBUM_REPLY_INFO_T
    {
        int iKey;                                         // 键值。
        NET_SDK_IVE_FACE_MATCH_ADD_ALBUM_INFO stBaseInfo; // 基本信息。
    } NET_SDK_IVE_FACE_MATCH_QUERY_ALBUM_REPLY_INFO;
    // 录像备份到U盘进度结构体。
    typedef struct _usb_backup_process
    {
        int process; // 备份进度（0-100）。
        int status;  // 备份状态，参考USB_BACKUP_STATUS。
    } NET_SDK_USB_BACKUP_PROCESS;
    // 录像备份到U盘进度扩展结构体。
    typedef struct _usb_backup_process_ex
    {
        DD_TIME_EX startTime;          // 备份录像开始时间。
        DD_TIME_EX endTime;            // 备份录像结束时间。
        unsigned int dataSize;         // 备份文件大小MB。
        unsigned char backupPath[64];  // 备份路径。
        unsigned char creator[36];     // 备份任务创建者。
        unsigned int progress;         // 备份进度（0-100）。
        unsigned int backupFileFormat; // 备份格式，参考USB_BACKUP_FORMAT。
        unsigned int status;           // 备份状态，参考USB_BACKUP_STATUS。
        unsigned int eventType;        // 备份录像事件类型，参考DD_RECORD_TYPE。
        unsigned char chls[64];        // 备份通道。
        unsigned int chlNum;           // 实际备份通道数量。
    } NET_SDK_USB_BACKUP_PROCESS_EX;
    // 车牌识别报警回调消息头。
    typedef struct
    {
        unsigned int begin_flag;        // 开始标识，0x5a5a5a5a。
        unsigned int item_cnt;          // NET_SDK_IVE_VEHICE_ITEM_INFO的个数。
        unsigned int plate_cnt;         // 检测到车牌个数。
        long long relativeTime;         // 检测源数据相对时间,相对时间。
        long long absoluteTime;         // 检测源数据当前时间,绝对时间。
        unsigned int softwareVersion;   // 软件版本号, 0xABCDEFGH，AB：厂家；CD：主版本；EFGH：子版本 厂商 1:欧姆龙 版本:V5.00。
        unsigned int softwareBuildDate; // 软件生成日期，0xYYYYMMDD。
        unsigned char testFlag;         // 上报类型标识，0：正常上报；1：测试上报。
        unsigned char expandInfoFlag;   // 有无无扩展信息结构标识， 0：无扩展信息结构；1：有扩展信息结构。
        unsigned char resver1[2];       // 预留字段。
        unsigned int resver[1];         // 预留字段。
        unsigned int end_flag;          // 结束标识，0xa5a5a5a5。
    } NET_SDK_IVE_VEHICE_HEAD_INFO;
    // 车牌识别详细信息。
    typedef struct
    {
        unsigned int begin_flag;                // 开始标识，0x5a5a5a5。
        unsigned int data_type;                 // 图片格式类型，0：JPG；1：YUV。
        unsigned int image_type;                // 图片类型，0：原图；1：车牌。
        unsigned int plateId;                   // 车牌ID，作为标识用。
        unsigned int plateCharCount;            // 车牌字符个数。
        char plate[32];                         // 车牌号码, utf8编码。
        char plateCharConfid[32];               // 车牌字符置信度。
        NET_SDK_IVE_RECT_T ptPlateCharRect[32]; // 车牌字符左上角坐标。
        unsigned int ptWidth;                   // 坐标比例宽（用于画车牌跟踪框，或在画面中圈出车牌的位置）。
        unsigned int ptHeight;                  // 坐标比例高。
        NET_SDK_IVE_POINT_T ptLeftTop;          // 车牌左上角坐标。
        NET_SDK_IVE_POINT_T ptRightTop;         // 车牌右上角坐标。
        NET_SDK_IVE_POINT_T ptLeftBottom;       // 车牌左下角坐标。
        NET_SDK_IVE_POINT_T ptRightBottom;      // 车牌右下角坐标。
        unsigned short plateWidth;              // 车牌抓拍图片宽度。
        unsigned short plateHeight;             // 车牌抓拍图片高度。
        unsigned int plateConfidence;           // 置信度。
        unsigned int plateIntensity;            // 车牌亮度。
        unsigned char plateColor;               // 车牌颜色: 0-未知 1-蓝 2-黄 3-白 4-黑 5-绿 6-绿黑 7-红 8-橙 9-青 10-紫 11-灰。
        unsigned char plateStyle;               // 车辆类型。
        unsigned char PlateColorRate;           // 颜色匹配程度；。
        unsigned char vehicleColor;             // 车身颜色。
        unsigned int plateAngleH;               // 车牌水平倾斜角度。
        unsigned int plateAngleV;               // 车牌竖直倾斜角度。
        unsigned int jpeg_len;                  // Jpeg图片实际长度。
        unsigned int jpeg_vir_len;              // Jpeg图片数据按32个字节对齐的总长度。
        char owner[32];                         // 车主名。
        int listType;                           // 名单类型，0-未比对成功，1-陌生车辆，2-白名单，3-黑名单，产生比对类型【1-24】，每个分类预留8个空间,未比对【0,25-31】，未比对空间扩展到8。
        unsigned long long beginTime;           // 开始时间。
        unsigned long long endTime;             // 结束时间。
        unsigned int cardNum;                   // 车牌数量。
        unsigned char endTimeValidForever;      // 结束时间是否为永久有效，1：永久有效，endTime变量无效；0：结束时间非永久有效，endTime起作用。
        unsigned char iVehicleDirect;           // 车辆行驶方向，1未知 2靠近  3远离 4静止
        unsigned char resrv[6];                 // 预留字段。
        unsigned int end_flag;                  // 结束标识，0ax5a5a5a5。
    } NET_SDK_IVE_VEHICE_ITEM_INFO;
    // 流量统计分析结果。
    typedef struct
    {
        unsigned int eventId;                 // 事件ID。
        unsigned char status;                 // 报警状态，0：none；1：start；2：end；3：procedure。
        unsigned char eventDirection;         // 事件方向，1：进入；2：离开。
        unsigned char reserve[2];             // 预留字段。
        unsigned int targetId;                // 目标ID。
        NET_SDK_IVE_RULE_BOUNDARY_T boundary; // 区域入域规则信息。
        NET_SDK_IVE_RECT_T rect;              // 目标矩形框。
    } NET_SDK_IVE_TRAFFIC_INFO_T;
    // 流量统计结果。
    typedef struct
    {
        int enterCarCount;                      // 进入区域的车的辆数量。
        int enterPersonCount;                   // 进入区域的人的数量。
        int enterBikeCount;                     // 进入区域的自行车的数量。
        int leaveCarCount;                      // 离开区域的车的辆数量。
        int leavePersonCount;                   // 离开区域的人的数量。
        int leaveBikeCount;                     // 离开区域的自行车的辆数量。
        int existCarCount;                      // 正在区域的车的数量。
        int existPersonCount;                   // 正在区域的人的数量。
        int existBikeCount;                     // 正在区域的自行车的数量。
        unsigned int count;                     // 总数量，即aoiInfo的数量。
        NET_SDK_IVE_TRAFFIC_INFO_T aoiInfo[32]; // 流量统计分析结果列表。
    } NET_SDK_IVE_TRAFFIC_T;
    // 过线分析结果。
    typedef struct
    {
        unsigned int eventId;     // 事件ID。
        unsigned char status;     // 报警状态，0：none；1：start；2：end；3：procedure。
        unsigned char reserve[3]; // 预留字段。
        unsigned int targetId;    // 目标ID。
        NET_SDK_IVE_LINE_T line;  // 绊线规则信息。
        NET_SDK_IVE_RECT_T rect;  // 目标矩形框。
    } NET_SDK_IVE_PASSLINECOUNT_INFO_T;
    // 过线统计消息。
    typedef struct
    {
        unsigned int enterCarCount;                        // 进入的车的辆数量。
        unsigned int enterPersonCount;                     // 进入的人的数量。
        unsigned int enterBikeCount;                       // 进入的自行车的数量。
        unsigned int leaveCarCount;                        // 离开的车的辆数量。
        unsigned int leavePersonCount;                     // 离开的人的数量。
        unsigned int leaveBikeCount;                       // 离开的自行车的辆数量
        unsigned int existCarCount;                        // 正在的车的数量。
        unsigned int existPersonCount;                     // 正在的人的数量。
        unsigned int existBikeCount;                       // 正在的自行车的数量。
        unsigned int count;                                // 总数量，即passLineInfo的数量。
        NET_SDK_IVE_PASSLINECOUNT_INFO_T passLineInfo[32]; // 过线分析结果列表。
        GUID chlId;                                        // 通道的GUID。
    } NET_SDK_IVE_PASSLINECOUNT_T;
    // 局域网搜索设备结构体信息。
    typedef struct _searched_deviceInfo
    {
        char series[64];              // 序列号。
        char devName[64];             // 设备名称。
        char deviceType[16];          // 设备类型。
        char szproductModel[16];      // 产品型号。
        char szVersion[32];           // 版本。
        char szFactoryName[16];       // 厂商名称。
        char szEthName[16];           // 网络名称。
        unsigned short netport;       // 网络端口。
        unsigned short nHttpPort;     // http端口。
        unsigned int ipaddr;          // ip地址。
        unsigned int gateway;         // 网关。
        unsigned int netmask;         // 掩码。
        unsigned int dns1;            // dns1。
        unsigned int dns2;            // dns2。
        unsigned short nChannelCount; // NVR通道数。
        unsigned int dwSecondIP;      // 从IP地址。
        unsigned int dwSecondMask;    // 从掩码。
    } SEARCHED_DEVICE_INFO;
    // 录像天数信息结构体。
    typedef struct _net_sdk_nvr_diskrec_date_item
    {
        unsigned int diskCount; // 硬盘数量。
        unsigned int diskIndex; // 硬盘索引号。
        char szDiskSizeGB[16];  // 硬盘大小，单位GB。
        char szStartDate[32];   // 录像开始日期，YYYY-MM-DD格式。
        char szEndDate[32];     // 录像结束日期，YYYY-MM-DD格式。
    } NET_SDK_NVR_DISKREC_DATE_ITEM;
    // 主动注册的设备信息。
    typedef struct _reg_login_info
    {
        unsigned int deviceId; // 注册设备id。
        char m_szUserName[36]; // 注册设备用户名。
        char m_szPasswd[36];   // 注册设备密码。
    } REG_LOGIN_INFO;
    // 车辆图片信息。
    typedef struct _net_sdk_vehicle_pic_info
    {
        unsigned int vehicleId;   // 车辆ID。
        char plate[32];           // 车牌号码。
        unsigned long long lTime; // 时间。
    } NET_SDK_VEHICLE_PIC_INFO;
    // 用户组结构体。
    typedef struct _net_sdk_user_group
    {
        char szGroupGuid[48];  // 组GUID。
        char szGroupName[128]; // 组名。
    } NET_SDK_USER_GROUP;
    // NVR通道信息结构体。
    struct NVRChlInfoStruct
    {
        int softwareVersion;              // 软件版本。
        int productType;                  // 产品型号。
        int deviceType;                   // 设备类型。
        int supportSoftEncrypt;           // 是否支持软件加密，1：支持；0：不支持。
        char detailedSoftwareVersion[64]; // 详细软件版本。
        char mac[32];                     // MAC地址。
    };
    // NVR通道列表结构体。
    struct NVRChlListStruct
    {
        char chlList[256][64]; // 通道guid列表。
    };
    // 用户信息结构体。
    typedef struct _net_sdk_user_info
    {
        char m_szUserName[36];           // 用户名称。
        NET_SDK_USER_GROUP szGroup;      // 用户组。
        char m_szEmail[64];              // Email。
        BOOL m_szEnabled;                // 可用状态。
        BOOL m_szAllowModifyPassword;    // 是否允许修改密码。
        BOOL m_szClosePermissionControl; // 是否关闭权限控制。
    } NET_SDK_USER_INFO;
    // 视频二级结构化图像结构体。
    typedef struct
    {
        int iWidth;     // 图片宽。
        int iHeight;    // 图片高。
        int iPicFormat; // 图片格式，0：JPG；1：YUV
        int iPicSize;   // 图片大小。
    } NET_SDK_IVE_VSD_PICTURE_INFO;
    // 非机动车属性。
    typedef struct
    {
        unsigned int dwBikeType;    // 类型，0：未知；1：自行车；2：电瓶车；3：摩托车；4：三轮车。
        unsigned int byReserve[64]; // 预留字段。
    } NET_SDK_IVE_VSD_TARGET_BIKE;
    // 车辆属性
    typedef struct
    {
        unsigned int byColor;     // 颜色 0:未知 1:红 2:橙 3:黄 4:绿 5:蓝 6:青 7:紫 8:黑 9:白 10:银 11:灰 12:金 13:棕。
        unsigned int byYear;      // 年款 0:未知 1:2008年 2:2009年 3:2010年 4:2011年 5:2012年 6:2013年 7:2014年 8:2015年 9:2016年 10:2017年 11:2018年。
        unsigned int byType;      // 类型 0:未知 1:轿车 2:SUV 3:MPV 4:跑车 5:面包车 6:大巴 7:校车 8:公交车 9:轻客车 10:皮卡 11:货车 12:专用车。
        unsigned int byReserve1;  // 预留字段。
        char szBrand[64];         // 品牌。
        char szModel[64];         // 型号。
        unsigned int dwBrandType; // 品牌。
        unsigned int dwModelType; // 型号。
        char szReserve[120];      // 预留字段。
    } NET_SDK_IVE_VSD_TARGET_CAR;
    // 人物属性
    typedef struct
    {
        unsigned int byGender;       // 性别 0:未知 1:男 2:女。
        unsigned int byAge;          // 年龄 0:未知 1:婴幼儿(<7) 2:少年(7-18) 3:青年(18-40) 4:中年(41-60) 5:老年(>60)。
        unsigned int byOrient;       // 方向 0:未知 1:正面 2:背面 3:侧面。
        unsigned int byHat;          // 帽子 0:未知 1:普通帽子 2:未戴帽子。
        unsigned int byGlasses;      // 眼镜 0:未知 1:戴眼镜 2:未戴眼镜。
        unsigned int byBackpack;     // 背包 0:未知 1:有背包 2:没有背包。
        unsigned int byShoulderbag;  // 单肩包 0:未知 1:有单肩包 2:没有单肩包。
        unsigned int byUpperlength;  // 上衣长度 0:未知 1:上身短袖 2:上身长袖。
        unsigned int byLowerlength;  // 下衣长度 0:未知 1:下身短裤 2:下身长裤。
        unsigned int byUppercolor;   // 上身颜色 0:未知 1:红 2:橙 3:黄 4:绿 5:蓝 6:青 7:紫 8:黑 9:白 10:银 11:灰 12:金 13:棕。
        unsigned int byLowercolor;   // 下身颜色 0:未知 1:红 2:橙 3:黄 4:绿 5:蓝 6:青 7:紫 8:黑 9:白 10:银 11:灰 12:金 13:棕。
        unsigned int bySkirt;        // 裙子 0:未知 1:穿裙子 2:未穿裙子。
        unsigned int byMask;         // 口罩 0:未知 1:戴口罩 2:未戴口罩。
        unsigned int byReserve[259]; // 预留字段。
    } NET_SDK_IVE_VSD_TARGET_PERSON;
    // 二级结构化目标联合体。
    typedef union
    {
        NET_SDK_IVE_VSD_TARGET_PERSON person; // 人
        NET_SDK_IVE_VSD_TARGET_CAR car;       // 车
        NET_SDK_IVE_VSD_TARGET_BIKE bike;     // 非
    } NET_SDK_IVE_VSD_TARGET_UNION;

    // 二级结构化目标信息。
    typedef struct
    {
        unsigned int targetId;                    // 目标ID。
        unsigned int targetType;                  // 属性类型，1：person；2：car；4：bike。
        unsigned int dataLen;                     // 目标图数据长度。
        RECTANGLE pos;                            // 目标矩形框。
        int width;                                // 图片宽.。
        int height;                               // 图片高.。
        int picFormat;                            // 图片格式，0：JPG；1：YUV
        NET_SDK_IVE_VSD_TARGET_UNION targetUnion; // 目标属性。
    } NET_SDK_IVE_VSD_TARGET_INFO;
    // 二级结构化数据头信息。
    typedef struct
    {
        unsigned int count;        // 个数。
        unsigned int channel;      // 通道。
        unsigned int relativeTick; // 时间戳。
    } NET_SDK_IVE_VSD_HEAD_INFO;
    // 16位描述的点。
    typedef struct
    {
        short X; // X坐标。
        short Y; // Y坐标。
    } POINT_16;
    // 16位描述的矩形
    typedef struct
    {
        short left;   // 左上角X坐标。
        short top;    // 左上角Y坐标。
        short right;  // 右下角X坐标。
        short bottom; // 右下角Y坐标。
    } RECT_16;
    // 温度检测信息。
    typedef struct
    {
        unsigned int dwRuleID;             // 规则ID。
        POINT_16 MaxTemperPos;             // 温度最高点位置。
        int nMaxTemper;                    // 温度最高点的温度。
        POINT_16 MinTemperPos;             // 温度最低点位置。
        int nMinTemper;                    // 温度最低点的温度。
        int nAverageTemper;                // 平均温度。
        unsigned int dwDegreeUnit;         // 温度单位，0：摄氏度；1：华氏度。
        char szRuleName[64];               // 规则名。
        unsigned int dwRuleType;           // 规则类型，0：点；1：线；2：面。
        unsigned int dwReserve[16];        // 预留字段。
        unsigned short usPolylinePointPos; // 多段线描述点开始位置。
        unsigned short usPolylinePointNum; // 多段线描述点数量。
        int chanel;                        // 对应的通道号。
    } TEMPERATURE_ALARM_INFO_NEW;
    // 着火点信息
    typedef struct
    {
        unsigned int dwTargetID;    // 目标ID。
        unsigned char ucStatus;     // 状态，0：none；1：start；2：end；3：procedure。
        unsigned char ucReverse[3]; // 预留字段。
        RECT_16 Rect16;             // 目标矩形框。
        unsigned int dwReverse[32]; // 预留字段。
    } FIREPOINT_EVNET_INFO_T;
    // 报警输出状态。
    typedef struct
    {
        char szName[64];    // 报警输出名称。
        BOOL bOnlineStatus; // 报警输出通道是否在线。
        BOOL bSwitch;       // 报警状态，TRUE：正在报警；FALSE：表示未在报警。
    } NET_SDK_ALRAM_OUT_STATUS;
    // 车牌信息。
    typedef struct
    {
        unsigned int dwPlateID;       // 车牌ID，作为标识用。
        unsigned int dwEncryptVer;    // 加密版本。
        unsigned int plateCharCount;  // 车牌字符个数。
        char plate[64];               // 车牌号码, utf8编码。
        RECT_16 Rect16;               // 车牌矩形框。
        unsigned int plateConfidence; // 置信度。
        unsigned int plateIntensity;  // 车牌亮度。
        unsigned char plateColor;     // 车牌颜色，1-蓝色 2-黑色 3-黄色 4-白色 5-绿色 6-红色 7-灰色 8-紫色(KISE)。
        unsigned char plateStyle;     // 车辆类型。
        unsigned char PlateColorRate; // 颜色匹配程度。
        unsigned char vehicleColor;   // 车身颜色。
        unsigned int dwBrand;         // 车辆品牌。
        char owner[32];               // 车主名。
        int listType;                 // 名单类型。
        unsigned int dwStartTime;     // 开始时间 1970年开始的秒数。
        unsigned int dwEndTime;       // 结束时间。
        GUID chlId;                   // 通道GUID。
    } VEHICE_PLATE_INFO;
    // 声音异常报警信息结构体。
    typedef struct
    {
        int nSoundLevel;                // 声音强度。
        int nBackgroundLevel;           // 背景音强度，（IPC中没有返回）。
        unsigned char byAlarm;          // 是否告警。
        unsigned char byAbnormalType;   // 异常类型，0:初始值；1:陡升，2:陡降；3:拾音异常。
        unsigned char byReverse[2];	    // 预留字段。
    } NET_SDK_AUDIO_ABNORMAL_INFO_T;
    // 目标跟踪矩形框。
    typedef struct _traject_Rect
    {
        GUID            nodeChlID;      //指通道节点的ID。
        unsigned int    count;          // 个数。
        RECTANGLE       rect[32];       // 目标矩形框（坐标单位：万分比）。
        unsigned char   byReserve[124]; //保留字段,对齐。
    }NET_SDK_TRAIECT_RECT;
    // 录像设备信息。
    typedef struct {
        GUID            nodeChlID;      //指通道节点的ID。
        char            deviceName[36]; // 设备名称。
    }NET_SDK_RECORD_DEVICE, * LPNET_SDK_RECORD_DEVICE;
    // 双目统计信息。
    typedef struct
    {
        unsigned int enterPersonCount;              // 进入人数(成人+儿童数)，同osd显示
        unsigned int enterChildCount;               // 进入儿童数，同osd显示
        unsigned int leavePersonCount;              // 离开人数(成人+儿童数)，同osd显示
        unsigned int leaveChildCount;               // 离开儿童数，同osd显示
        unsigned int existPersonCount;              // 留存人数(成人+儿童数)，同osd显示
        unsigned int existChildCount;               // 留存儿童数，同osd显示
        unsigned int globalEnterChildCounter;       // 总进入儿童数，一直累计，方便对接方做增量计算
        unsigned int globalEnterPersonCounter;      // 总进入人数(成人+儿童)，一直累计，方便对接方做增量计算
        unsigned int globalLeaveChildCounter;       // 总离开儿童数，一直累计，方便对接方做增量计算
        unsigned int globalLeavePersonCounter;      // 总离开人数(成人+儿童)，一直累计，方便对接方做增量计算
        unsigned long long releativePts;            // 相对时间戳
    }NET_SDK_IVE_BINOCULARCOUNT_T;
    // 双目统计事件信息。
    typedef struct
    {
        unsigned int eventId;							// 事件ID
        unsigned char status;						    // 报警状态, 0:none, 1:start, 2:end, 3:procedure
        unsigned char eventDirection;					// 事件方向, 1:进入，2:离开
        unsigned char type;								// 报警类型
        unsigned char targetType;						// 1:成人,2:儿童
        unsigned int targetId;							// 目标ID
        RECT_16 rect;							        // 目标矩形框
        unsigned int ruleId;							// 规则ID
    }NET_SDK_IVE_BINOCULARCOUNT_INFO_T;
    // 双目统计规则信息。
    typedef struct
    {
        unsigned int ruleId;
        unsigned int ruleType;							// 指示当前结构的是线规则还是区域规则，0:线规则,1:区域规则
        unsigned int direction;							// 规则方向,1:任意方向;2:从右到左,从下到上;3:从左到右,从上到下
        unsigned int rulePointNumA;						// 线规则坐标，如果为区域规则，则为A区域
        unsigned int rulePointNumB;						// 线规则类型，此数据为0
    }NET_SDK_IVE_BINOCULARCOUNT_RULE_T;
    // 双目统计图像信息。
    typedef struct
    {
        unsigned int type;								// 0,JPG;1,YUV
        unsigned int status;							// 0,INVALID;1,VALID;2,SAVED
        unsigned int width;								// 图像宽度
        unsigned int height;							// 图像高度
        unsigned int dataLen;							// 图像数据长度
    }NET_SDK_IVE_IMAGEDESC_T;
    // 智能事件检测目标配置
    struct NET_SDK_IVE_DETECT_TARGET_CFG
    {
        BOOL enable;                        // 是否启用。
        int sensitivity;                    // 灵敏度，0-100，-1表示无此参数。
        int stayAlarmThreshold;             // 触发报警时间阈值，单位s,0 ~ 10000，-1表示无此参数。
    };
    // 智能事件规则目标检测配置
    struct NET_SDK_IVE_DETECT_RULE_CFG {
        NET_SDK_IVE_DETECT_TARGET_CFG personDetectCfg; // 人员检测配置。
        NET_SDK_IVE_DETECT_TARGET_CFG carDetectCfg;    // 机动车检测配置。
        NET_SDK_IVE_DETECT_TARGET_CFG motorDetectCfg;  // 非机动车检测配置。
    };
    // 智能事件检测通用配置
    struct NET_SDK_IVE_COMMON_CFG
    {
        BOOL enable;                                   // 是否启用。
        int alarmHoldTime;                             // 报警持续时间，单位s，-1表示无此参数。
        int stayAlarmThreshold;                        // 触发报警时间阈值，单位s，10 ~ 3600，-1表示无此参数。
        unsigned int ruleCount;                        // 规则数量。
        unsigned int ruleCfgCount;                     // 规则配置数量，NET_SDK_IVE_DETECT_RULE_CFG的个数，注意：当ruleCfgCount = 1时，表示所有规则共用同一配置,否则，表示每个规则有单独的配置。
    };
    // 智能事件支持信息
    struct NET_SDK_SMART_SUPPORT
    {
        BOOL supportAOIEntry;              // 是否支持区域进入
        BOOL supportAOILeave;              // 是否支持区域离开
        BOOL supportASD;                   // 是否支持声音异常
        BOOL supportAudioAlarmOut;         // 是否支持音频报警输出
        BOOL supportAutoTrack;             // 是否支持自动跟踪
        BOOL supportAvd;                   // 是否支持视频异常侦测
        BOOL supportBinocularCount;        // 是否支持双目统计
        BOOL supportCdd;                   // 是否支持人群密度检测
        BOOL supportCpc;                   // 是否支持人流量统计
        BOOL supportFire;                  // 是否支持火点检测
        BOOL supportHeatMap;               // 是否支持热力图
        BOOL supportInvokeEventTypeConfig; // 是否支持调用事件类型配置
        BOOL supportIpd;                   // 是否支持人员入侵侦测
        BOOL supportLoitering;             // 是否支持徘徊
        BOOL supportOsc;                   // 是否支持物品看护
        BOOL supportPassLine;              // 是否支持过线
        BOOL supportPea;                   // 是否支持区域入侵检测
        BOOL supportPvd;                   // 是否支持违停检测
        BOOL supportRegionStatistics;      // 是否支持区域统计
        BOOL supportTemperature;           // 是否支持温度检测
        BOOL supportTripwire;              // 是否支持绊线检测
        BOOL supportVehiclePlate;          // 是否支持车牌检测
        BOOL supportVfd;                   // 是否支持人脸检测
        BOOL supportVideoMetadata;         // 是否支持视频二级结构化
        BOOL supportWhiteLightAlarmOut;    // 是否支持白光报警输出
    };
    // 门禁开门参数
    struct UNLOCK_PARAM {
        int lockID;                // 门锁编号，从1开始，若没有对应的门锁，则开启所有的门锁。
        char resv[64];              // 预留字段。
    };
    // 门禁室内机通话记录。
    struct CALL_RECORD {
        BOOL missedCall;            // 是否为未接来电
        char devName[32];           // 设备名称
        unsigned int callType;      // 呼叫类型, 参考ACCESS_CONTROL_CALL_TYPE
        DD_TIME recordTime;         // 记录时间
        DD_TIME startTime;          // 通话开始时间
        DD_TIME endTime;            // 通话结束时间
        GUID chlId;                 // 通道GUID
        unsigned int devType;       // 设备类型，参考 ACCESS_CONTROL_DEVICE_TYPE
        unsigned int communityNo;   // 小区号
        unsigned int sectorNo;      // 单元号
        unsigned int buildingNo;    // 楼栋号
        unsigned int unitNo;        // 房间号
        unsigned int floorNo;       // 楼层号
        unsigned int doorStationNo; // 门号
        char resv[32];              // 预留字段。
    };
    // 门禁室内机通话记录查询参数。
    struct CALL_RECORD_QUERY_PARAM {
        DD_TIME startTime;          // 开始时间
        DD_TIME endTime;            // 结束时间
        unsigned int pageIndex;     // 页码，从1开始
        unsigned int pageSize;      // 页面大小
        char resv[32];              // 预留字段。
    };

    // NVR云升级相关信息
    struct CLOUD_UPGRADE_INFO
    {
        int chlid;                  // 通道ID， -1表示NVR，其他表示NVR的通道
        char state[32];             // 云升级状态
        int progress;               // 当前进度，下载中及转发中才会有此进度节点 万分比
        char version[128];          // 当前版本号
        char newVersionGUID[128];   // 升级版本ID 有新版本通知时才有此节点
    };
#pragma pack()
    /**************************************************=回调函数定义 | Callback Function Definition=***************************************************/
    /**
     * @description: SDK操作异常时数据回调。
     * @param {DWORD} dwType [in]异常或重连等消息的类型，参考NET_SDK_EXCEPTION_TYPE。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lHandle [in]出现异常的相应类型的句柄。
     * @param {void} *pUser [in]用户自定义参数，在设置回调函数时传入。
     */
    typedef void(CALLBACK* EXCEPTION_CALLBACK)(DWORD dwType, LONG lUserID, LONG lHandle, void* pUser);
    /**
     * @description: 预览时数据回调。
     * @param {POINTERHANDLE} lLiveHandle [in]预览句柄，NET_SDK_LivePlay或NET_SDK_LivePlayEx的返回值。
     * @param {HDC} hDC [in]设备描述表句柄
     * @param {void} *pUser [in]用户自定义参数，在设置回调函数时传入。
     */
    typedef void(CALLBACK* DRAW_FUN_CALLBACK)(POINTERHANDLE lLiveHandle, HDC hDC, void* pUser);
    /**
     * @description: 实时预览数据捕获时数据回调。
     * @param {POINTERHANDLE} lLiveHandle [in]预览句柄，NET_SDK_LivePlay或NET_SDK_LivePlayEx的返回值。
     * @param {NET_SDK_FRAME_INFO} frameInfo [in]实时预览数据帧信息。
     * @param {BYTE} *pBuffer [in]缓冲区指针。
     * @param {void} *pUser [in]用户自定义参数，在设置回调函数时传入。
     */
    typedef void(CALLBACK* LIVE_DATA_CALLBACK)(POINTERHANDLE lLiveHandle, NET_SDK_FRAME_INFO frameInfo, BYTE* pBuffer, void* pUser);
    /**
     * @description: 实时预览数据捕获时解码后YUV数据回调。
     * @param {POINTERHANDLE} lLiveHandle [in]预览句柄，NET_SDK_LivePlay或NET_SDK_LivePlayEx的返回值。
     * @param {DECODE_FRAME_INFO} frameInfo [in]实时预览数据帧解码后YUV数据。
     * @param {void} *pUser [in]用户自定义参数，在设置回调函数时传入。
     */
    typedef void(CALLBACK* YUV_DATA_CALLBACK)(POINTERHANDLE lLiveHandle, DECODE_FRAME_INFO frameInfo, void* pUser);
    /**
     * @description: 实时预览数据捕获时数据回调。
     * @param {POINTERHANDLE} lLiveHandle [in]预览句柄，NET_SDK_LivePlay或NET_SDK_LivePlayEx的返回值。
     * @param {UINT} dataType [out]数据帧类型，参考DD_FRAME_TYPE。
     * @param {BYTE} *pBuffer [out]缓冲区指针，内容是 NET_SDK_FRAME_INFO + FrameData。
     * @param {UINT} dataLen [out]缓冲区数据长度。
     * @param {void} *pUser [in]用户自定义参数，在设置回调函数时传入。
     */
    typedef void(CALLBACK* LIVE_DATA_CALLBACK_EX)(POINTERHANDLE lLiveHandle, UINT dataType, BYTE* pBuffer, UINT dataLen, void* pUser);
    /**
     * @description: 报警时数据回调。
     * @param {LONG} lCommand [in]指令句柄，参考NET_SDK_DEVICE_MSG_TYPE。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {char} *pBuf [in]缓冲区指针，根据lCommand的不同，使用对应的数据结构接收。
     * @param {DWORD} dwBufLen [in]缓冲区长度。
     * @param {void} *pUser [in]用户自定义参数，在设置回调函数时传入。
     * @return {BOOL} 无意义
     * @remark 根据lCommand的不同，对应的数据结构如下：
     *
     * | lCommand          | pBuf的结构                                                            |       备注       |
     * | ----------------- | --------------------------------------------------------------------- | :--------------: |
     * | NET_SDK_ALARM     | NET_SDK_ALARMINFO\*(dwBufLen / sizeof(NET_SDK_ALARMINFO))             |        -         |
     * | NET_SDK_RECORD    | NET_SDK_RECORD_STATUS\*(dwBufLen / sizeof(NET_SDK_RECORD_STATUS))     | 目前只不支持 IPC |
     * | NET_SDK_IVM_RULE  | NET_SDK_IVM_RULE_STATUS\*(dwBufLen / sizeof(NET_SDK_IVM_RULE_STATUS)) |  目前只支持 IPC  |
     * | NET_SDK_TRADEINFO | -                                                                     |     暂未用到     |
     * | NET_SDK_IPCCFG    | -                                                                     |     暂未用到     |
     */
    typedef BOOL(CALLBACK* NET_MESSAGE_CALLBACK)(LONG lCommand, LONG lUserID, char* pBuf, DWORD dwBufLen, void* pUser);
    /**
     * @description: 报警时数据回调。
     * @param {LONG} lCommand [in]指令句柄，参考NET_SDK_DEVICE_MSG_TYPE。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {char} *pBuf [in]缓冲区指针，根据lCommand的不同，使用对应的数据结构接收。
     * @param {DWORD} dwBufLen [in]缓冲区长度。
     * @param {void} *pUser [in]用户自定义参数，在设置回调函数时传入。
     * @return {BOOL} 无意义
     * @remark 根据lCommand的不同，对应的数据结构如下：
     *
     * | lCommand          | pBuf的结构                                                             |       备注       |
     * | ----------------- | ----------------------------------------------------------------------- | :--------------: |
     * | NET_SDK_ALARM     | NET_SDK_ALARMINFO_EX\*(dwBufLen / sizeof(NET_SDK_ALARMINFO_EX))         |        -         |
     * | NET_SDK_RECORD    | NET_SDK_RECORD_STATUS_EX\*(dwBufLen / sizeof(NET_SDK_RECORD_STATUS_EX)) | 目前只不支持 IPC |
     * | NET_SDK_IVM_RULE  | NET_SDK_IVM_RULE_STATUS\*(dwBufLen / sizeof(NET_SDK_IVM_RULE_STATUS))   |  目前只支持 IPC  |
     * | NET_SDK_TRADEINFO | -                                                                       |     暂未用到     |
     * | NET_SDK_IPCCFG    | -                                                                       |     暂未用到     |
     */
    typedef BOOL(CALLBACK* NET_MESSAGE_CALLBACK_EX)(LONG lCommand, LONG lUserID, char* pBuf, DWORD dwBufLen, void* pUser);
    /**
     * @description: 录像回放时数据回调。
     * @param {POINTERHANDLE} lPlayHandle [in]预览句柄，NET_SDK_LivePlay或NET_SDK_LivePlayEx的返回值。
     * @param {NET_SDK_FRAME_INFO} frameInfo [in]文件数据回放码流帧信息。
     * @param {BYTE} *pBuffer [in]回放时数据缓冲指针。
     * @param {void} *pUser [in]用户自定义参数，在设置回调函数时传入。
     */
    typedef void(CALLBACK* PLAY_DATA_CALLBACK)(POINTERHANDLE lPlayHandle, NET_SDK_FRAME_INFO frameInfo, BYTE* pBuffer, void* pUser);
    /**
     * @description: 录像回放时YUV数据回调。
     * @param {POINTERHANDLE} lPlayHandle [in]预览句柄，NET_SDK_LivePlay或NET_SDK_LivePlayEx的返回值。
     * @param {DECODE_FRAME_INFO} frameInfo [in]文件数据回放码流帧信息。
     * @param {void} *pUser [in]用户自定义参数，在设置回调函数时传入。
     */
    typedef void(CALLBACK* PLAY_YUV_DATA_CALLBACK)(POINTERHANDLE lPlayHandle, DECODE_FRAME_INFO frameInfo, void* pUser);
    /**
     * @description: 语音对讲时数据回调。
     * @param {POINTERHANDLE} lVoiceComHandle
     * @param {char} *pRecvDataBuffer [in]接收对讲数据缓冲指针,接收到的对讲数据为编码前的PCM数据。
     * @param {DWORD} dwBufSize [in]缓冲区大小。
     * @param {BYTE} byAudioFlag [in]音频标记，值只能为1，表示设备端发送过来的对讲数据。
     * @param {void} *pUser [in]用户自定义参数，在设置回调函数时传入。
     */
    typedef void(CALLBACK* TALK_DATA_CALLBACK)(POINTERHANDLE lVoiceComHandle, char* pRecvDataBuffer, DWORD dwBufSize, BYTE byAudioFlag, void* pUser);
    /**
     * @description: 设备接收DVR主动注册的回调信息。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lRegisterID [in]设备接收DVR主动注册的ID号。
     * @param {LPNET_SDK_DEVICEINFO} pDeviceInfo [in]主动注册设备信息。
     * @param {void} *pUser [in]用户自定义参数，在设置回调函数时传入。
     */
    typedef void(CALLBACK* ACCEPT_REGISTER_CALLBACK)(LONG lUserID, LONG lRegisterID, LPNET_SDK_DEVICEINFO pDeviceInfo, void* pUser);
    /**
     * @description: 未注册设备的回调。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lRegisterID [in]设备接收DVR主动注册的ID号。
     * @param {LPNET_SDK_DEVICEINFO} pDeviceInfo [in]主动注册设备信息。
     * @param {void} *pUser [in]用户自定义参数，在设置回调函数时传入。
     */
    typedef void(CALLBACK* ACCEPT_UNREGISTER_CALLBACK)(LONG lUserID, LONG lRegisterID, LPNET_SDK_DEVICEINFO pDeviceInfo, void* pUser);
    /**
     * @description: 下载录像时数据回调。
     * @param {LONG} lFileHandle [in]下载句柄，NET_SDK_GetFileByTime、NET_SDK_GetFileByTimeEx、NET_SDK_GetFileByTimeExV2的返回值。
     * @param {UINT} dataType [in]数据类型。
     * @param {BYTE} *pBuffer [in]录像文件数据。
     * @param {UINT} dataLen [in]数据长度。
     * @param {void} *pUser [in]用户自定义参数，在设置回调函数时传入。
     */
    typedef void(CALLBACK* BACKUP_DATA_CALLBACK)(POINTERHANDLE lFileHandle, UINT dataType, BYTE* pBuffer, UINT dataLen, void* pUser);
    /**
     * @description: 订阅的智能事件发生时上传的分析数据回调。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {DWORD} dwCommand [out]智能事件类型，参考NET_SDK_SMART_EVENT_TYPE。
     * @param {char} *pBuf [out]返回的数据。
     * @param {DWORD} dwBufLen [out]返回的数据长度。
     * @param {void} *pUser [in]用户自定义参数，在设置回调函数时传入。
     * @remark 根据dwCommand的不同，对应的数据结构如下：
     *
     * | dwCommand 宏定义                             | dwCommand 对应值  | dwCommand 含义                            | 数据结构定义                                                                                                                                                                                         |
     * | ------------------------------------------- | ---------------- | ----------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------  |
     * | NET_SDK_SMART_EVENT_TYPE_OSC                | 5                | 物品看护侦测事件（仅 IPC）                   | NET_SDK_IVE_OSC_T                                                                                                                                                                                  |
     * | NET_SDK_SMART_EVENT_TYPE_AVD                | 6                | 视频异常诊断功能检测（仅 IPC）               | NET_SDK_IVE_AVD_T                                                                                                                                                                                   |
     * | NET_SDK_SMART_EVENT_TYPE_VFD                | 12               | 人脸检测（仅 IPC）                         | NET_DVR_IVE_VFD_RESULT_HEAD_T+[NET_DVR_IVE_VFD_RESULT_DATA_INFO_T+源图片]+[NET_DVR_IVE_VFD_RESULT_FACE_DATA_INFO_T+人脸图+人脸特征值 ]+...+[NET_DVR_IVE_VFD_RESULT_FACE_DATA_INFO_T+人脸图+人脸特征值]    |
     * | NET_SDK_SMART_EVENT_TYPE_CDD                | 13               | 人群密度检测（仅 IPC）                      | \_                                                                                                                                                                                                  |
     * | NET_SDK_SMART_EVENT_TYPE_IPD                | 14               | 人员入侵（仅IPC）                          | \_                                                                                                                                                                                                  |
     * | NET_SDK_SMART_EVENT_TYPE_CPC                | 15               | 人数统计（仅IPC）                          | \_                                                                                                                                                                                                  |
     * | NET_SDK_SMART_EVENT_TYPE_FACE_MATCH         | 16               | 人脸比对                                  | NVR NET_SDK_IVE_FACE_MATCH_T+ 抓拍图 + NET_SDK_AVPSTORE_FACE_ABSTRACT_INFO + NET_DVR_IVE_VFD_RESULT_FACE_DATA_INFO_T+ 目标图 + NET_SDK_TLV_BUFFER_DESC+ 背景图                                         |
     * | NET_SDK_SMART_EVENT_TYPE_FACE_MATCH_FOR_IPC | 17               | 人脸比对（仅 IPC）                         | NET_SDK_IVE_BASE_INFO+ NET_SDK_IVE_PICTURE_INFO + fullPicture + NET_SDK_IVE_PICTURE_INFO + snapPicture                                                                                               |
     * | NET_SDK_SMART_EVENT_TYPE_PEA_FOR_IPC        | 18               | 越界侦测与区域入侵侦测（仅 IPC）             | NET_SDK_IVE_PEA_T                                                                                                                                                                                    |
     * | NET_SDK_SMART_EVENT_TYPE_TRAJECT            | 19               | 目标跟踪轨迹                               | NET_SDK_TRAIECT_RECT（注意：NET_SDK_TRAIECT_RECT中每个rect的坐标为万分比                                                                                                                                                                                |
     * | NET_SDK_SMART_EVENT_TYPE_VEHICE             | 20               | 车牌识别（仅 IPC）                         | NET_SDK_IVE_VEHICE_HEAD_INFO + NET_SDK_IVE_VEHICE_ITEM_INFO + fullPicture + [NET_SDK_IVE_VEHICE_ITEM_INFO + snapPicture]\*count                                                                      |
     * | NET_SDK_SMART_EVENT_TYPE_AOIENTRY           | 21               | 进入区域事件侦测（仅 IPC）                  | NET_SDK_EVENT + NET_SDK_IVE_PICTURE_INFO + fullPicture + \[NET_SDK_IVE_PICTURE_INFO + snapPicture\]\*count                                                                                           |
     * | NET_SDK_SMART_EVENT_TYPE_AOILEAVE           | 22               | 离开区域事件侦测（仅 IPC）                  | NET_SDK_EVENT + NET_SDK_IVE_PICTURE_INFO + fullPicture + \[NET_SDK_IVE_PICTURE_INFO + snapPicture\]\*count                                                                                           |
     * | NET_SDK_SMART_EVENT_TYPE_PASSLINE           | 23               | 过线统计                                  | NET_SDK_IVE_PASSLINECOUNT_T + NET_SDK_IVE_PICTURE_INFO + fullPicture + \[NET_SDK_IVE_PICTURE_INFO + snapPicture\]\*count                                                                             |
     * | NET_SDK_SMART_EVENT_TYPE_TRAFFIC            | 24               | 流量统计,（指定区域，仅 IPC)                | NET_SDK_IVE_TRAFFIC_T + NET_SDK_IVE_EventData_T + fullPicture + \[NET_SDK_IVE_EvenTargetData_T+ snapPicture\]\*count                                                                                 |
     * | NET_SDK_SMART_EVENT_TYPE_PEA_TARGET         | 25               | 越界侦测与区域入侵侦测,带有目标抓图相关信息    | NET_SDK_EVENT + NET_SDK_IVE_PICTURE_INFO + fullPicture + \[NET_SDK_IVE_PICTURE_INFO + snapPicture\]\*count                                                                                           |
     * | NET_SDK_SMART_EVENT_TYPE_VSD                | 26               | 视频二级结构化。                           | NET_SDK_IVE_VSD_HEAD_INFO + NET_SDK_IVE_PICTURE_INFO + fullPicture + [NET_SDK_IVE_VSD_TARGET_INFO + snapPicture]\*count                                                                              |
     * | NET_SDK_SMART_EVENT_TYPE_TEMPERATURE_ALARM  | 27               | 温度检测。                                | TEMPERATURE_ALARM_INFO_NEW                                                                                                                                                                           |
     * | NET_SDK_SMART_EVENT_TYPE_FIREPOINT          | 28               | 火点检测。                                | NULL                                                                                                                                                                                                 |
     * | NET_SDK_SMART_EVENT_TYPE_NVR_VEHICLE        | 29               | 车牌事件，带抓图信息（仅 NVR）               | VEHICE_PLATE_INFO + NET_SDK_IVE_PICTURE_INFO + fullPicture + [NET_SDK_IVE_PICTURE_INFO + snapPicture]                                                                                                |
     * | NET_SDK_SMART_EVENT_TYPE_NVR_AOIENTRY       | 30               | 进入区域，带抓图信息（仅 NVR）               | NET_SDK_EVENT + NET_SDK_IVE_PICTURE_INFO + fullPicture + \[NET_SDK_IVE_PICTURE_INFO + snapPicture\]\*count                                                                                           |
     * | NET_SDK_SMART_EVENT_TYPE_NVR_AOILEAVE       | 31               | 离开区域，带抓图信息（仅 NVR）               | NET_SDK_EVENT + NET_SDK_IVE_PICTURE_INFO + fullPicture + \[NET_SDK_IVE_PICTURE_INFO + snapPicture\]\*count                                                                                           |
     * | NET_SDK_SMART_EVENT_TYPE_PVD                | 32               | 违停检测，带抓图信息。                      | NET_SDK_EVENT + NET_SDK_IVE_PICTURE_INFO + fullPicture + \[NET_SDK_IVE_PICTURE_INFO + snapPicture\]\*count                                                                                           |
     * | NET_SDK_SMART_EVENT_TYPE_LOITER             | 33               | 徘徊检测，带抓图信息。                      | NET_SDK_EVENT + NET_SDK_IVE_PICTURE_INFO + fullPicture + \[NET_SDK_IVE_PICTURE_INFO + snapPicture\]\*count                                                                                           |
     * | NET_SDK_SMART_EVENT_TYPE_ASD                | 34               | 声音异常。                                | NET_SDK_EVENT + NET_SDK_AUDIO_ABNORMAL_INFO_T\*count                                                                                                                                                 |
     * | NET_SDK_SMART_EVENT_TYPE_BINOCULARCOUNT     | 35               | 双目统计。                                | NET_SDK_EVENT + [NET_SDK_TLV_BUFFER_DESC + NET_SDK_IVE_BINOCULARCOUNT_T] + [NET_SDK_TLV_BUFFER_DESC+ NET_SDK_IVE_BINOCULARCOUNT_INFO_T*n] + [NET_SDK_TLV_BUFFER_DESC + (NET_SDK_IVE_BINOCULARCOUNT_RULE_T + rulePointNumA*NET_SDK_IVE_POINT_T + rulePointNumB*NET_SDK_IVE_POINT_T)*n] + [NET_SDK_TLV_BUFFER_DESC + NET_SDK_IVE_IMAGEDESC_T] + [NET_SDK_TLV_BUFFER_DESC + fullPicture]   |
     */
    typedef void(CALLBACK* SUBSCRIBE_CALLBACK)(LONG lUserID, DWORD dwCommand, char* pBuf, DWORD dwBufLen, void* pUser);

    /**
     * @description: 订阅的智能事件发生时上传的分析数据回调。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} channelID [out]事件关联的通道id。
     * @param {DWORD} dwCommand [out]智能事件类型，参考NET_SDK_SMART_EVENT_TYPE。
     * @param {char} *pBuf [out]返回的数据。
     * @param {DWORD} dwBufLen [out]返回的数据长度。
     * @param {void} *pUser [in]用户自定义参数，在设置回调函数时传入。
     * @remark 根据dwCommand的不同，对应的数据结构如下：
     *
     * | dwCommand 宏定义                             | dwCommand 对应值  | dwCommand 含义                            | 数据结构定义                                                                                                                                                                                         |
     * | ------------------------------------------- | ---------------- | ----------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------  |
     * | NET_SDK_SMART_EVENT_TYPE_OSC                | 5                | 物品看护侦测事件（仅 IPC）                   | NET_SDK_IVE_OSC_T                                                                                                                                                                                  |
     * | NET_SDK_SMART_EVENT_TYPE_AVD                | 6                | 视频异常诊断功能检测（仅 IPC）               | NET_SDK_IVE_AVD_T                                                                                                                                                                                   |
     * | NET_SDK_SMART_EVENT_TYPE_VFD                | 12               | 人脸检测（仅 IPC）                         | NET_DVR_IVE_VFD_RESULT_HEAD_T+[NET_DVR_IVE_VFD_RESULT_DATA_INFO_T+源图片]+[NET_DVR_IVE_VFD_RESULT_FACE_DATA_INFO_T+人脸图+人脸特征值 ]+...+[NET_DVR_IVE_VFD_RESULT_FACE_DATA_INFO_T+人脸图+人脸特征值]    |
     * | NET_SDK_SMART_EVENT_TYPE_CDD                | 13               | 人群密度检测（仅 IPC）                      | \_                                                                                                                                                                                                  |
     * | NET_SDK_SMART_EVENT_TYPE_IPD                | 14               | 人员入侵（仅IPC）                          | \_                                                                                                                                                                                                  |
     * | NET_SDK_SMART_EVENT_TYPE_CPC                | 15               | 人数统计（仅IPC）                          | \_                                                                                                                                                                                                  |
     * | NET_SDK_SMART_EVENT_TYPE_FACE_MATCH         | 16               | 人脸比对                                  | NVR NET_SDK_IVE_FACE_MATCH_T+ 抓拍图 + NET_SDK_AVPSTORE_FACE_ABSTRACT_INFO + NET_DVR_IVE_VFD_RESULT_FACE_DATA_INFO_T+ 目标图 + NET_SDK_TLV_BUFFER_DESC+ 背景图                                         |
     * | NET_SDK_SMART_EVENT_TYPE_FACE_MATCH_FOR_IPC | 17               | 人脸比对（仅 IPC）                         | NET_SDK_IVE_BASE_INFO+ NET_SDK_IVE_PICTURE_INFO + fullPicture + NET_SDK_IVE_PICTURE_INFO + snapPicture                                                                                               |
     * | NET_SDK_SMART_EVENT_TYPE_PEA_FOR_IPC        | 18               | 越界侦测与区域入侵侦测（仅 IPC）             | NET_SDK_IVE_PEA_T                                                                                                                                                                                    |
     * | NET_SDK_SMART_EVENT_TYPE_TRAJECT            | 19               | 目标跟踪轨迹                               | NET_SDK_TRAIECT_RECT（注意：NET_SDK_TRAIECT_RECT中每个rect的坐标为万分比）                                                                                                                                                                                |
     * | NET_SDK_SMART_EVENT_TYPE_VEHICE             | 20               | 车牌识别（仅 IPC）                         | NET_SDK_IVE_VEHICE_HEAD_INFO + NET_SDK_IVE_VEHICE_ITEM_INFO + fullPicture + [NET_SDK_IVE_VEHICE_ITEM_INFO + snapPicture]\*count                                                                      |
     * | NET_SDK_SMART_EVENT_TYPE_AOIENTRY           | 21               | 进入区域事件侦测（仅 IPC）                  | NET_SDK_EVENT + NET_SDK_IVE_PICTURE_INFO + fullPicture + \[NET_SDK_IVE_PICTURE_INFO + snapPicture\]\*count                                                                                           |
     * | NET_SDK_SMART_EVENT_TYPE_AOILEAVE           | 22               | 离开区域事件侦测（仅 IPC）                  | NET_SDK_EVENT + NET_SDK_IVE_PICTURE_INFO + fullPicture + \[NET_SDK_IVE_PICTURE_INFO + snapPicture\]\*count                                                                                           |
     * | NET_SDK_SMART_EVENT_TYPE_PASSLINE           | 23               | 过线统计                                  | NET_SDK_IVE_PASSLINECOUNT_T + NET_SDK_IVE_PICTURE_INFO + fullPicture + \[NET_SDK_IVE_PICTURE_INFO + snapPicture\]\*count                                                                             |
     * | NET_SDK_SMART_EVENT_TYPE_TRAFFIC            | 24               | 流量统计,（指定区域，仅 IPC)                | NET_SDK_IVE_TRAFFIC_T + NET_SDK_IVE_EventData_T + fullPicture + \[NET_SDK_IVE_EvenTargetData_T+ snapPicture\]\*count                                                                                 |
     * | NET_SDK_SMART_EVENT_TYPE_PEA_TARGET         | 25               | 越界侦测与区域入侵侦测,带有目标抓图相关信息    | NET_SDK_EVENT + NET_SDK_IVE_PICTURE_INFO + fullPicture + \[NET_SDK_IVE_PICTURE_INFO + snapPicture\]\*count                                                                                           |
     * | NET_SDK_SMART_EVENT_TYPE_VSD                | 26               | 视频二级结构化。                           | NET_SDK_IVE_VSD_HEAD_INFO + NET_SDK_IVE_PICTURE_INFO + fullPicture + [NET_SDK_IVE_VSD_TARGET_INFO + snapPicture]\*count                                                                              |
     * | NET_SDK_SMART_EVENT_TYPE_TEMPERATURE_ALARM  | 27               | 温度检测。                                | TEMPERATURE_ALARM_INFO_NEW                                                                                                                                                                           |
     * | NET_SDK_SMART_EVENT_TYPE_FIREPOINT          | 28               | 火点检测。                                | NULL                                                                                                                                                                                                 |
     * | NET_SDK_SMART_EVENT_TYPE_NVR_VEHICLE        | 29               | 车牌事件，带抓图信息（仅 NVR）               | VEHICE_PLATE_INFO + NET_SDK_IVE_PICTURE_INFO + fullPicture + [NET_SDK_IVE_PICTURE_INFO + snapPicture]                                                                                                |
     * | NET_SDK_SMART_EVENT_TYPE_NVR_AOIENTRY       | 30               | 进入区域，带抓图信息（仅 NVR）               | NET_SDK_EVENT + NET_SDK_IVE_PICTURE_INFO + fullPicture + \[NET_SDK_IVE_PICTURE_INFO + snapPicture\]\*count                                                                                           |
     * | NET_SDK_SMART_EVENT_TYPE_NVR_AOILEAVE       | 31               | 离开区域，带抓图信息（仅 NVR）               | NET_SDK_EVENT + NET_SDK_IVE_PICTURE_INFO + fullPicture + \[NET_SDK_IVE_PICTURE_INFO + snapPicture\]\*count                                                                                           |
     * | NET_SDK_SMART_EVENT_TYPE_PVD                | 32               | 违停检测，带抓图信息。                      | NET_SDK_EVENT + NET_SDK_IVE_PICTURE_INFO + fullPicture + \[NET_SDK_IVE_PICTURE_INFO + snapPicture\]\*count                                                                                           |
     * | NET_SDK_SMART_EVENT_TYPE_LOITER             | 33               | 徘徊检测，带抓图信息。                      | NET_SDK_EVENT + NET_SDK_IVE_PICTURE_INFO + fullPicture + \[NET_SDK_IVE_PICTURE_INFO + snapPicture\]\*count                                                                                           |
     * | NET_SDK_SMART_EVENT_TYPE_ASD                | 34               | 声音异常。                                | NET_SDK_EVENT + NET_SDK_AUDIO_ABNORMAL_INFO_T\*count                                                                                                                                                 |
     * | NET_SDK_SMART_EVENT_TYPE_BINOCULARCOUNT     | 35               | 双目统计。                                | NET_SDK_EVENT + [NET_SDK_TLV_BUFFER_DESC + NET_SDK_IVE_BINOCULARCOUNT_T] + [NET_SDK_TLV_BUFFER_DESC+ NET_SDK_IVE_BINOCULARCOUNT_INFO_T*n] + [NET_SDK_TLV_BUFFER_DESC + (NET_SDK_IVE_BINOCULARCOUNT_RULE_T + rulePointNumA*NET_SDK_IVE_POINT_T + rulePointNumB*NET_SDK_IVE_POINT_T)*n] + [NET_SDK_TLV_BUFFER_DESC + NET_SDK_IVE_IMAGEDESC_T] + [NET_SDK_TLV_BUFFER_DESC + fullPicture]   |
     */
    typedef void(CALLBACK* SUBSCRIBE_CALLBACK_V2)(LONG lUserID, LONG channelID, DWORD dwCommand, char* pBuf, DWORD dwBufLen, void* pUser);
    /**
    * @description: SDK搜索设备回调。
    * @param {char} *hwaddr [out]搜索到的设备的mac地址。
    * @param {char} *szDevIP [out]搜索到的设备的IP地址。
    * @param {int} opt [out]预留字段
    * @param {char} *szXmlData [out]设备完整信息的xml。
    * @param {void} *pParam [out]预留字段。
    * @param {char} *szRecvFromNIC [out]预留字段
    */
    typedef void(CALLBACK* IPTool_SearchDataCallBack)(char* hwaddr, char* szDevIP, int opt, const char* szXmlData, void* pParam, const char* szRecvFromNIC);
    /**
     * @description: SDK搜索设备回调。
     * @param {char} *hwaddr [out]搜索到的设备的mac地址。
     * @param {char} *szDevIP [out]搜索到的设备的IP地址。
     * @param {int} opt [out]预留字段。
     * @param {SEARCHED_DEVICE_INFO} *pData [out]设备完整信息的结构体
     * @param {void} *pParam [out]预留字段。
     * @param {char} *szRecvFromNIC [out]预留字段。
     */
    typedef void(CALLBACK* IPTool_SearchDataCallBackEx)(char* hwaddr, char* szDevIP, int opt, const SEARCHED_DEVICE_INFO* pData, void* pParam, const char* szRecvFromNIC);
    /**************************************************=接口定义 | Interface Definition=***************************************************/
    /**************************************************==初始化、基本信息获取及设备登录 | Initialization, Basic Information Acquisition And Device Login==***************************************************/
    /**************************************************===SDK初始化 | SDK Initialization===**************************************************/
    /**
     * @description: 初始化SDK,需在调用其他SDK接口前调用。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_Init();
    /**
     * @description: 释放SDK资源，需在程序退出前调用。DD_RECORD_TYPE_INTELLIGENTDD_RECORD_TYPE_INTELLIGENT
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_Cleanup();
    /**
     * @description: 设置SDK连接参数。
     * @param {DWORD} dwWaitTime [in]超时时间，单位毫秒，取值需大于300。实际最大超时时间为connect超时时间(connect超时时间因系统的不同而不同)，超出部分无效。默认值为5000
     * @param {DWORD} dwTryTimes [in]连接尝试次数（保留），参数默认值为3。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_SetConnectTime(DWORD dwWaitTime = 5000, DWORD dwTryTimes = 3);
    /**
     * @description: 设置SDK重连功能。
     * @param {DWORD} dwInterval [in]重连间隔时间，单位为毫秒，默认值为5000。
     * @param {BOOL} bEnableRecon [in]重连开关，为TRUE，表示开启重连，为False表示关闭重连，默认值为TRUE。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_SetReconnect(DWORD dwInterval = 5000, BOOL bEnableRecon = TRUE);
    /**************************************************===自动搜索设备 | Auto-Search Devices===**************************************************/
    /**
     * @description: 局域网前端设备发现。
     * @param {NET_SDK_DEVICE_DISCOVERY_INFO} *pDeviceInfo [out]用于保存发现的设备信息，需要传入的一个数组，数组大小为bufNum，如果发现的设备大于bufNum则只返回bufNUm个 。
     * @param {int} bufNum [in]pDeviceInfo数组的大小。
     * @param {int} waitSeconds [in]等待时间，单位为秒，默认值为3。
     * @return {int} 返回值为发现设备的个数，没有发现设备或者查找出错时返回值为0。
     */
    NET_SDK_API int CALL_METHOD NET_SDK_DiscoverDevice(NET_SDK_DEVICE_DISCOVERY_INFO* pDeviceInfo, int bufNum, int waitSeconds = 3);
#ifdef WIN32
#ifdef DVR_NET_SDK_EXPORTS
    /**
     * @description: 局域网设备搜索（异步方式，只支持windows）。
     * @param {IPTool_SearchDataCallBack} SearchCallBack [in]接收搜索结果的回调函数，搜索结果是xml方式。
     * @param {IPTool_SearchDataCallBackEx} SearchCallBackEx [in]接收搜索结果的回调函数，搜索结果是SEARCHED_DEVICE_INFO结构体。
     * @param {void} *pParam [in]用户数据。
     * @param {unsigned int} SearchTypeMask  [in]搜索设备类型。
     * @param {int} nMaxRecordCount [in]最多搜素到的数量。
     * @return {unsigned int} 返回值为搜索的句柄值。
     */
    NET_SDK_API unsigned int CALL_METHOD NET_SDK_DiscoverDeviceStart(IPTool_SearchDataCallBack SearchCallBack, IPTool_SearchDataCallBackEx SearchCallBackEx, void* pParam, unsigned int SearchTypeMask, int nMaxRecordCount);
    /**
     * @description: 停止局域网设备搜索（异步方式，只支持windows）。
     * @param {unsigned int} hSearch [in]开始搜索的句柄，NET_SDK_DiscoverDeviceStart的返回值。
     */
    NET_SDK_API void CALL_METHOD NET_SDK_DiscoverDeviceStop(unsigned int hSearch);
#endif
#endif
    /**************************************************===被动接收设备注册 | Passive Receiving Device Registration===**************************************************/
    /**
     * @description: 设备接收DVR主动注册的本地平台端口号。
     * @param {WORD} wRegisterPort [in]设备接收DVR主动注册的本地平台端口号。
     * @param {REG_LOGIN_INFO} *pLoginInfo [in]要主动注册连接SDK的设备的信息，需传入一个数组数组。
     * @param {unsigned int} deviceNum [in]pLoginInfo的长度。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_SetRegisterPort(WORD wRegisterPort, REG_LOGIN_INFO* pLoginInfo = NULL, unsigned int deviceNum = 0);
    /**
     * @description: 添加要主动注册连接sdk的设备的信息。
     * @param {REG_LOGIN_INFO} *pLoginInfo [in]要主动注册连接SDK的设备的信息，需传入一个数组数组。
     * @param {unsigned int} deviceNum [in]pLoginInfo的长度。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_AddRegisterDeviceInfo(REG_LOGIN_INFO* pLoginInfo, unsigned int deviceNum);
    /**
     * @description: 设备接收DVR主动注册的本地平台端口号的回调函数。
     * @param {ACCEPT_REGISTER_CALLBACK} fRegisterCBFun [in]设备接收DVR主动注册的本地平台端口号回调信息。
     * @param {void} *pUser [in]用户传入的自定义参数。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_SetRegisterCallback(ACCEPT_REGISTER_CALLBACK fRegisterCBFun, void* pUser);
    /**
     * @description: 该函数为未注册设备的回调,接收到回调之后再调用NET_SDK_AddRegisterDeviceInfo通知SDK。
     * @param {ACCEPT_UNREGISTER_CALLBACK} fUnRegisterCBFun [in]回调函数，参考ACCEPT_UNREGISTER_CALLBACK。
     * @param {void} *pUser [in]用户自定义参数。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_SetUnRegisterCallback(ACCEPT_UNREGISTER_CALLBACK fUnRegisterCBFun, void* pUser);
    /**************************************************===异常消息回调 | Exception Message Callback===**************************************************/
    /**
     * @description: SDK操作异常回调函数。
     * @param {UINT} nMessage [in]消息。
     * @param {HWND} hWnd [in]接收异常信息消息的窗口句柄。
     * @param {EXCEPTION_CALLBACK} fExceptionCallBack [in]接收异常消息的回调函数，回调当前异常的相关信息，参考EXCEPTION_CALLBACK。
     * @param {void} *pUser [in]用户自定义参数。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_SetSDKMessageCallBack(UINT nMessage, HWND hWnd, EXCEPTION_CALLBACK fExceptionCallBack, void* pUser);
    /**************************************************===获取SDK信息 | Get SDK Info===**************************************************/
    /**
     * @description: 获取SDK的版本信息。
     * @return {DWORD} SDK版本信息，2个高字节表示主版本，2个低字节表示次版本。如0x00010000：表示版本为1.0。
     */
    NET_SDK_API DWORD CALL_METHOD NET_SDK_GetSDKVersion();
    /**
     * @description: 获取SDK的版本号和build信息。
     * @return {DWORD} SDK的版本号和build信息。2个高字节表示版本号 ：25~32位表示主版本号，17~24位表示次版本号；2个低字节表示build信息。如0x01000101：表示版本号为1.0，build 号是0101。
     */
    NET_SDK_API DWORD CALL_METHOD NET_SDK_GetSDKBuildVersion();
    /**************************************************===获取错误信息 | Get Error Information===**************************************************/
    /**
     * @description: 返回最后操作的错误码。
     * @return {DWORD} 返回值为错误码。错误码主要分为两大类，分别是网络通讯库错误码和软硬解库错误码。具体含义参考NET_SDK_ERROR。
     */
    NET_SDK_API DWORD CALL_METHOD NET_SDK_GetLastError();
    /**
     * @description: 获取错误信息（此接口废弃）。
     * @param {LONG} *pErrorNo [out]错误码。
     * @return {char *} 目前未用到，为NULL。
     */
    NET_SDK_API char* CALL_METHOD NET_SDK_GetErrorMsg(LONG* pErrorNo = NULL);
    /**************************************************===设备登录、登出 | Device Login, Logout===**************************************************/
    /**
     * @description: 用户注册设备。
     * @param {char} *sDVRIP [in]设备IP地址。
     * @param {WORD} wDVRPort [in]设备端口号。
     * @param {char} *sUserName [in]登录的用户名。
     * @param {char} *sPassword [in]用户密码。
     * @param {LPNET_SDK_DEVICEINFO} lpDeviceInfo [out]设备信息 NET_SDK_DEVICEINFO。
     * @return {LONG} -1表示失败，其他值表示返回的用户ID值。该用户ID具有唯一性，后续对设备的操作都需要通过此ID实现。
     * @remark 设备允许有32个注册用户名，且同时最多允许128个用户注册。
     */
    NET_SDK_API LONG CALL_METHOD NET_SDK_Login(char* sDVRIP, WORD wDVRPort, char* sUserName, char* sPassword, LPNET_SDK_DEVICEINFO lpDeviceInfo);
    /**
     * @description: 用户注册设备（NET_SDK_Login）的扩展接口。
     * @param {char} *sDVRIP [in]设备IP地址或P2P服务器地址（P2P模式时为P2P服务器地址）。
     * @param {WORD} wDVRPort [in]设备端口号（P2P模式时为P2P服务器端口号）。
     * @param {char} *sUserName [in]登录的用户名。
     * @param {char} *sPassword [in]用户密码。
     * @param {LPNET_SDK_DEVICEINFO} lpDeviceInfo [out]设备信息 NET_SDK_DEVICEINFO。
     * @param {NET_SDK_CONNECT_TYPE} eConnectType [in]设备连接类型，参见以下关于NET_SDK_CONNECT_TYPE。
     * @param {char} *sDevSN [in]P2P模式时设备序列号，TCP模式时忽略此参数。
     * @return {LONG} -1表示失败，其他值表示返回的用户ID值。该用户ID具有唯一性，后续对设备的操作都需要通过此ID实现。
     * @remark 设备允许有32个注册用户名，且同时最多允许128个用户注册。
     */
    NET_SDK_API LONG CALL_METHOD NET_SDK_LoginEx(char* sDVRIP, WORD wDVRPort, char* sUserName, char* sPassword, LPNET_SDK_DEVICEINFO lpDeviceInfo, NET_SDK_CONNECT_TYPE eConnectType, const char* sDevSN = NULL);
    /**
     * @description: 用户注销。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_Logout(LONG lUserID);
    /**
     * @description: 设置P2P2.0地址。
     * @param {char} *sServerAddr [in]IP地址（P2P模式时为P2P服务器地址（c2020.autonat.com，若用户的P2P服务器为自建，需填写对应的服务器地址））。
     * @param {WORD} wDVRPort [in]P2P端口号
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_SetNat2Addr(char* sServerAddr, WORD wDVRPort);
    /**************************************************===设备激活 | Device Activation===**************************************************/
    /**
     * @description: 使用IP和端口激活设备。
     * @param {char} *pIp [in]待激活设备的IP地址(可以是169.254开头的从IP)。
     * @param {int} iPort [in]待激活设备的http端口。
     * @param {char} *password [in]激活设备密码。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_ActiveDevice(char* pIp, int iPort, char* password);
    /**
     * @description: 使用MAC地址激活设备。
     * @param {char} *pMac [in]设备MAC地址。
     * @param {char} *password [in]激活设备密码。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_ActiveDeviceByMac(char* pMac, char* password);
    /**************************************************==设备报警信息 | Device Alarm Information==**************************************************/
    /**************************************************===设置设备报警信息回调 | Set Device Alarm Information Callback===**************************************************/
    /**
     * @description: 设置SDK操作异常回调函数。
     * @param {NET_MESSAGE_CALLBACK} fMessageCallBack [in]接收异常消息的回调函数，回调当前异常的相关信息，参考EXCEPTION_CALLBACK。
     * @param {void} *pUser [in]用户自定义参数。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_SetDVRMessageCallBack(NET_MESSAGE_CALLBACK fMessageCallBack, void* pUser);
    /**
     * @description: 设置SDK操作异常回调函数（NET_SDK_SetDVRMessageCallBack的扩展，回调函数参数不同）。
     * @param {NET_MESSAGE_CALLBACK_EX} fMessageCallBack [in]接收异常消息的回调函数，回调当前异常的相关信息，参考NET_MESSAGE_CALLBACK_EX。
     * @param {void} *pUser [in]用户自定义参数。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_SetDVRMessageCallBackEx(NET_MESSAGE_CALLBACK_EX fMessageCallBack, void* pUser);
    /**************************************************===布防和撤防 | Setting Up And Disarming===**************************************************/
    /**
     * @description: 建立报警上传通道，获取报警等信息。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @return {LONG} -1表示失败，其他值作为NET_SDK_CloseAlarmChan函数的句柄参数。
     */
    NET_SDK_API LONG CALL_METHOD NET_SDK_SetupAlarmChan(LONG lUserID);
    /**
     * @description: 撤销报警上传通道。
     * @param {LONG} lAlarmHandle [in]NET_SDK_SetupAlarmChan的返回值。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_CloseAlarmChan(LONG lAlarmHandle);
    /**************************************************===报警信息和报警输出状态 | Alarm Information And Alarm Output Status===**************************************************/
    /**
     * @description: 获取设备当前正在发生的报警信息。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LPVOID} lpOutBuffer [out]输出报警事件的buffer，为DD_ALARM_STATUS_INFO结构体数组的数据。
     * @param {DWORD} dwOutBufferSize [in]lpOutBuffer申请的空间大小。
     * @param {LPDWORD} lpBytesReturned [out]返回的lpOutBuffer中有效数据大小。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_GetAlarmStatus(LONG lUserID, LPVOID lpOutBuffer, DWORD dwOutBufferSize, LPDWORD lpBytesReturned);
    /**
     * @description: 获取设备当前正在发生的报警信息（NET_SDK_GetAlarmStatus扩展接口）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LPVOID} lpOutBuffer [out]输出报警事件的buffer，为DD_ALARM_STATUS_INFO结构体数组的数据。
     * @param {DWORD} dwOutBufferSize [in]lpOutBuffer申请的空间大小。
     * @param {LPDWORD} lpBytesReturned [out]返回的lpOutBuffer中有效数据大小。
     * @param {int} *exStructNum [out]返回的阵列报警数量。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_GetAlarmStatusEx(LONG lUserID, LPVOID lpOutBuffer, DWORD dwOutBufferSize, LPDWORD lpBytesReturned, int* exStructNum);
    /**
     * @description: 获取报警输出状态信息。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {NET_SDK_ALRAM_OUT_STATUS} *pAlarmOutInfo [out]报警输出信息数组，参考NET_SDK_ALRAM_OUT_STATUS。
     * @param {LONG} lBuffSize [in]pAlarmOutInfo数组的长度。
     * @param {LONG} *pAlarmOutCount [out]实际返回的报警输出数量，值小于或等于lBuffSize。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_GetAlarmOutStatus(LONG lUserID, NET_SDK_ALRAM_OUT_STATUS* pAlarmOutInfo, LONG lBuffSize, LONG* pAlarmOutCount);
    /**************************************************===手动报警 | Manual Alarm===**************************************************/
    /**
     * @description: 设置手动报警。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} *pAramChannel [in]通道列表（元素个数由lAramChannelCount指定）。
     * @param {LONG} *pValue [in]通道对应的手动报警状态（1表示当前通道开启手动报警，0表示关闭，若全为0表示所有通道关闭报警）。
     * @param {LONG} lAramChannelCount [in]pAramChannel中手动报警通道数量（注：设备通道中报警通道数量在NET_SDK_DEVICEINFO:: sensorOutputNum字段中获取，该结构体调用NET_SDK_Login后通过参数返回）。
     * @param {BOOL} bAlarmOpen [in]TRUE表示打开报警，FALSE表示关闭报警 。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_SetDeviceManualAlarm(LONG lUserID, LONG* pAramChannel, LONG* pValue, LONG lAramChannelCount, BOOL bAlarmOpen);
    /**************************************************==获取设备信息 | Get Device Information==**************************************************/
    /**
     * @description: 获取登录的设备的参数信息。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LPNET_SDK_DEVICEINFO} pdecviceInfo [out]设备参数信息，参考LPNET_SDK_DEVICEINFO。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_GetDeviceInfo(LONG lUserID, LPNET_SDK_DEVICEINFO pdecviceInfo);
    /**
     * @description: 获取设备当前系统时间。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {DD_TIME} *pTime [in]获取设备系统时间指针。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。每次获取时间最多等50毫秒，如果在这个时间内视频帧还没有到达客户端，接口就会返回失败，需要多次调用此接口，直到接口返回成功。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_GetDeviceTime(LONG lUserID, DD_TIME* pTime);
    /**
     * @description: 获取NVR设备配置IPC信息接口。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {NET_SDK_IPC_DEVICE_INFO} *pDeviceIPCInfo [out]设备当前所配置的IPC信息结构体buffer,参考NET_SDK_IPC_DEVICE_INFO。
     * @param {LONG} lBuffSize [in]pDeviceIPCInfo长度(sizeof(NET_SDK_IPC_DEVICE_INFO) * 最大数字通道数量)
     * @param {LONG} *pIPCCount [out]设备当前实际配置的IPC数量
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_GetDeviceIPCInfo(LONG lUserID, NET_SDK_IPC_DEVICE_INFO* pDeviceIPCInfo, LONG lBuffSize, LONG* pIPCCount);
    /**
     * @description: 获取NVR设备通道信息，通道类型，是否在线，模拟通道是否接入视频等。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {NET_SDK_CH_DEVICE_STATUS} *pDeviceCHStatus [out]设备当前所配置的通道在线状态，参考NET_SDK_CH_DEVICE_STATUS。
     * @param {LONG} lBuffSize [in]pDeviceCHStatus长度(sizeof(NET_SDK_CH_DEVICE_STATUS) * 设备支持通道数) 。
     * @param {LONG} *pCHCount [out]设备当前实际存在通道数量。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_GetDeviceCHStatus(LONG lUserID, NET_SDK_CH_DEVICE_STATUS* pDeviceCHStatus, LONG lBuffSize, LONG* pCHCount);
    /**
     * @description:  获取设备设备的用户信息（目前仅支持N9000）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {NET_SDK_USER_INFO} *pUserInfo [out]用户信息结构体数组，参考NET_SDK_USER_INFO。
     * @param {LONG} *pUserCount [out]实际的用户数量。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_GetDeviceUsers(LONG lUserID, NET_SDK_USER_INFO* pUserInfo, LONG* pUserCount);

    /**
     * @description: 获取设备支持的功能，例如，是否支持鱼眼，是否支持热成像等。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {NET_SDK_CH_DEVICE_SUPPORT} *pDeviceCHSupport [out]设备支持的功能数组，参考NET_SDK_CH_DEVICE_SUPPORT。
     * @param {LONG} lBuffSize [in]pDeviceCHSupport申请的空间大小。
     * @param {LONG} *pCHCount [out]实际pDeviceCHSupport中保存的NET_SDK_CH_DEVICE_SUPPORT的数量。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_GetDeviceCHSupportFunction(LONG lUserID, NET_SDK_CH_DEVICE_SUPPORT* pDeviceCHSupport, LONG lBuffSize, LONG* pCHCount);
    /**
     * @description: 获取设备支持的功能（仅支持IPC）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {NET_SDK_DEV_SUPPORT} *pDevSupport [out]设备支持的功能信息。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_GetDeviceSupportFunction(LONG lUserID, NET_SDK_DEV_SUPPORT* pDevSupport);
    /**
     * @description: 数据SHA1加密。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {void} *pIn [in]输入的数据。
     * @param {int} iLenIn [in]输入数据长度。
     * @param {void} *szOut [out]加密后的数据。
     * @param {int} outLen [out]加密后的数据的长度。
     * @param {int} *lpBytesReturned [out]此参数暂未使用。
     * @return {int} -1表示失败，其余表示输出的数据大小。
     */
    NET_SDK_API int CALL_METHOD NET_SDK_GetSha1Encrypt(LONG lUserID, const void* pIn, int iLenIn, void* szOut, int outLen, int* lpBytesReturned);
    /**
     * @description: 获取设备的RTSP URL。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {LONG} lStreamType [in]码流类型，0代表主码流，其余代表主码流。
     * @param {char} *sRtspUrl [out]设备的RTSP URL。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_GetRtspUrl(LONG lUserID, LONG lChannel, LONG lStreamType, char* sRtspUrl);

    /**
     * @description: 获取设备固件类型。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {NET_SDK_DEVICE_FIRMWARE_TYPE} *pFirmwareType [out]设备固件类型。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_GetDeviceFirmwareType(LONG lUserID, NET_SDK_DEVICE_FIRMWARE_TYPE* pFirmwareType);
    /**
     * @description: 通过设备名称获取设备IP地址。
     * @param {char} *sSerIP [in]nat服务器IP。
     * @param {DWORD} wSerPort [in]nat服务器端口。
     * @param {char} *sDvrName [in]设备名称。
     * @param {char} *sDvrIP [out]设备IP。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_GetDeviceIPByName(char* sSerIP, DWORD wSerPort, char* sDvrName, char* sDvrIP);
    /**
     * @description: 获取设备产品子ID。
     * @param {char} *sDVRIP [in]设备的IP地址。
     * @param {WORD} wDVRPort [in]设备的数据端口。
     * @return {LONG} -1表示失败，其余代表设备产品子ID。
     */
    NET_SDK_API LONG CALL_METHOD NET_SDK_GetProductSubID(char* sDVRIP, WORD wDVRPort);
    /**
     * @description: 获取设备类型名称。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {char} *pNameBuffer [out]设备类型名称。
     * @param {int} bufferLen [out]pNameBuffer申请的空间大小。
     * @return {LONG} pNameBuffer的实际长度。
     */
    NET_SDK_API LONG CALL_METHOD NET_SDK_GetDeviceTypeName(LONG lUserID, char* pNameBuffer, int bufferLen);
    /**
     * @description: 获取录像状态信息（IPC不支持）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {NET_SDK_RECORD_STATUS} *pRecordStatus [out]录像状态结构体数组。
     * @param {LONG} maxNum [in]pRecordStatus保存的结构体数量。
     * @return {LONG} 实际返回的状态数量。
     */
    NET_SDK_API LONG CALL_METHOD NET_SDK_GetRecordStatus(LONG lUserID, NET_SDK_RECORD_STATUS* pRecordStatus, LONG maxNum);
    /**
     * @description: 获取录像状态信息（IPC不支持），NET_SDK_GetRecordStatus的扩展接口。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {NET_SDK_RECORD_STATUS_EX} *pRecordStatus [out]录像状态结构体数组。
     * @param {LONG} maxNum [in]pRecordStatus保存的结构体数量
     * @return {LONG} 实际返回的状态数量。
     */
    NET_SDK_API LONG CALL_METHOD NET_SDK_GetRecordStatusEx(LONG lUserID, NET_SDK_RECORD_STATUS_EX* pRecordStatus, LONG maxNum);
    /**
     * @description: 获取设备在线通道列表（IPC不支持）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {NVRChlListStruct} *chlList [out]通道在线信息。
     * @param {int} *outSize [out]chlList返回的数量。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_QueryOnlineChlList(LONG lUserID, NVRChlListStruct* chlList, int* outSize);
    /**
     * @description: 获取设备通道信息（IPC不支持）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {char} *chlId [in]通道guid字符串，可使用NET_SDK_QueryOnlineChlList获取。
     * @param {NVRChlInfoStruct} *ipcChlInfo [out]通道信息。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_GetNvrChlInfo(LONG lUserID, const char* chlId, NVRChlInfoStruct* ipcChlInfo);
    /**
     * @description: 获取设备录像上设备信息，设备可能已经删除或者离线。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {NET_SDK_RECORD_DEVICE*} lpRecordDevice [out]录像设备信息结构体数组。
     * @param {unsigned int} maxNum [in]lpRecordDevice保存的结构体数量。
     * @return {unsigned int} 录像设备的数量。
     */
    NET_SDK_API unsigned int CALL_METHOD NET_SDK_GetRecordDevice(LONG lUserID, NET_SDK_RECORD_DEVICE* lpRecordDevice, unsigned int maxNum);
    /**************************************************==现场预览 | Live Preview==**************************************************/
    /**************************************************===实时预览 | Real-Time Preview===**************************************************/
    /**
     * @description: 实时预览。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LPNET_SDK_CLIENTINFO} lpClientInfo [in]预览参数，参考LPNET_SDK_CLIENTINFO。
     * @param {LIVE_DATA_CALLBACK} fLiveDataCallBack [in]预览数据回调参数，默认值为NULL，参考LIVE_DATA_CALLBACK。
     * @param {void} *pUser [in]用户自定义参数。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     * @remark 在调用此接口成功后，若需要捕获实时码流数据，可以调用接口NET_SDK_SetLiveDataCallBack、NET_SDK_SetLiveDataCallBackEx或者NET_SDK_SetYUVCallBack来注册捕获码流数据的回调函数，并在回调函数中自行处理回调上来的码流数据。
     */
    NET_SDK_API POINTERHANDLE CALL_METHOD NET_SDK_LivePlay(LONG lUserID, LPNET_SDK_CLIENTINFO lpClientInfo, LIVE_DATA_CALLBACK fLiveDataCallBack = NULL, void* pUser = NULL);
    /**
     * @description: 实时预览（NET_SDK_LivePlay的扩展）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LPNET_SDK_CLIENTINFO} lpClientInfo [in]预览参数，参考结构体LPNET_SDK_CLIENTINFO。
     * @param {LIVE_DATA_CALLBACK_EX} fLiveDataCallBack [in]预览数据回调参数，默认值为NULL，参考LIVE_DATA_CALLBACK_EX。
     * @param {void} *pUser [in]用户自定义参数。
     * @return {POINTERHANDLE} -1表示失败，其他值作为NET_SDK_StopLivePlay等函数的句柄参数。
     * @remark 在调用此接口成功后，若需要捕获实时码流数据，可以调用接口口NET_SDK_SetLiveDataCallBack、NET_SDK_SetLiveDataCallBackEx或者NET_SDK_SetYUVCallBack来注册捕获码流数据的回调函数，并在回调函数中自行处理回调上来的码流数据。
     */
    NET_SDK_API POINTERHANDLE CALL_METHOD NET_SDK_LivePlayEx(LONG lUserID, LPNET_SDK_CLIENTINFO lpClientInfo, LIVE_DATA_CALLBACK_EX fLiveDataCallBack = NULL, void* pUser = NULL);
    /**
     * @description: 停止预览。
     * @param {POINTERHANDLE} lLiveHandle [in]预览句柄，NET_SDK_LivePlay或NET_SDK_LivePlayEx的返回值。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_StopLivePlay(POINTERHANDLE lLiveHandle);
    /**
     * @description: 设置预览回调。
     * @param {POINTERHANDLE} lLiveHandle [in]预览句柄，NET_SDK_LivePlay或NET_SDK_LivePlayEx的返回值。
     * @param {LIVE_DATA_CALLBACK} fLiveDataCallBack [in]回调函数，参考LIVE_DATA_CALLBACK。
     * @param {void} *pUser [in]用户自定义参数。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_SetLiveDataCallBack(POINTERHANDLE lLiveHandle, LIVE_DATA_CALLBACK fLiveDataCallBack, void* pUser);
    /**
     * @description: 设置预览回调（NET_SDK_SetLiveDataCallBack的扩展）。
     * @param {POINTERHANDLE} lLiveHandle [in]预览句柄，NET_SDK_LivePlay或NET_SDK_LivePlayEx的返回值。
     * @param {LIVE_DATA_CALLBACK_EX} fLiveDataCallBack [in]回调函数，参考LIVE_DATA_CALLBACK_EX。
     * @param {void} *pUser [in]用户自定义参数。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_SetLiveDataCallBackEx(POINTERHANDLE lLiveHandle, LIVE_DATA_CALLBACK_EX fLiveDataCallBack, void* pUser);
    /**
     * @description: 获取设备预览支持的码流数。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @return {unsigned int} 返回设备支持的预览码流数量。
     */
    NET_SDK_API unsigned int CALL_METHOD NET_SDK_SupportStreamNum(LONG lUserID, LONG lChannel);

    /**
     * @description: 设置预览解码后YUV数据回调。
     * @param {POINTERHANDLE} lLiveHandle [in]预览句柄，NET_SDK_LivePlay或NET_SDK_LivePlayEx的返回值。
     * @param {YUV_DATA_CALLBACK} fYuvCallBack [in]回调函数，参考YUV_DATA_CALLBACK。
     * @param {void} *pUser [in]用户自定义参数。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_SetYUVCallBack(POINTERHANDLE lLiveHandle, YUV_DATA_CALLBACK fYuvCallBack, void* pUser);

    /**
     * @description: 主码流动态产生一个关键帧（N9000暂不支持）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_MakeKeyFrame(LONG lUserID, LONG lChannel);
    /**
     * @description: 子码流动态产生一个关键帧（N9000暂不支持）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_MakeKeyFrameSub(LONG lUserID, LONG lChannel);
    /**
     * @description: 码流动态产生一个关键帧（N9000暂不支持）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {unsigned int} streamType [in]码流类型，从0开始。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_MakeKeyFrameEx(LONG lUserID, LONG lChannel, unsigned int streamType);

    /**
     * @description: 设置播放库的帧缓冲区个数（此功能暂未支持）。
     * @param {POINTERHANDLE} lLiveHandle [in]预览句柄，NET_SDK_LivePlay或NET_SDK_LivePlayEx的返回值。
     * @param {DWORD} dwBufNum [in]所要设置的单视频播放时缓冲区最大的帧数，取值范围[1,50]，SDK默认的帧缓冲区大小为15。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_SetPlayerBufNumber(POINTERHANDLE lLiveHandle, DWORD dwBufNum);
    /**
     * @description: 实时预览或回放时画面叠加字符和图像。
     * @param {POINTERHANDLE} lLiveHandle [in]预览句柄，NET_SDK_LivePlay或NET_SDK_LivePlayEx的返回值。
     * @param {DRAW_FUN_CALLBACK} fDrawFun [in]画图回调函数，参考DRAW_FUN_CALLBACK。
     * @param {void} *pUser [in]用户自定义参数。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_RegisterDrawFun(POINTERHANDLE lLiveHandle, DRAW_FUN_CALLBACK fDrawFun, void* pUser);
    /**
     * @description: (仅支持windows)显示矩形框。
     * @param {POINTERHANDLE} lPlayHandle [in]预览句柄，NET_SDK_LivePlay或NET_SDK_LivePlayEx的返回值。
     * @param {int} x1 [in]矩形左上角的 x 坐标。
     * @param {int} x2 [in]矩形右下角的 x 坐标。
     * @param {int} y1 [in]矩形左上角的 y 坐标。
     * @param {int} y2 [in]矩形右下角的 y 坐标。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_ShowRect(POINTERHANDLE lPlayHandle, int x1, int x2, int y1, int y2);
    /**
     * @description: (仅支持windows)显示自定义规则框列表。
     * @param {POINTERHANDLE} lPlayHandle [in]预览句柄，NET_SDK_LivePlay或NET_SDK_LivePlayEx的返回值。
     * @param {RULE_POINT_LIST} rule_point [in]规则框列表。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_ShowRuleBoxList(POINTERHANDLE lPlayHandle, RULE_POINT_LIST rule_point);
    /**
     * @description: (仅支持windows)画规自定义则框。
     * @param {POINTERHANDLE} lPlayHandle [in]预览句柄，NET_SDK_LivePlay或NET_SDK_LivePlayEx的返回值。
     * @param {unsigned char} *pVFDRectData [in]人脸识别矩形框数据。
     * @param {int} nBufLen [in]pVFDRectData申请空间大小。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_ShowRectList(POINTERHANDLE lPlayHandle, const unsigned char* pVFDRectData, int nBufLen);
    /**
     * @description: 显示规则框（包括区域入侵、过线）。
     * @param {POINTERHANDLE} lPlayHandle [in]预览句柄，NET_SDK_LivePlay或NET_SDK_LivePlayEx的返回值。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {BOOL} bShow [in]是否显示。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_ShowRule(POINTERHANDLE lPlayHandle, LONG lUserID, LONG lChannel, BOOL bShow);
    /**************************************************===预览时声音控制 | Sound Controls During Preview===**************************************************/
    /**
     * @description: 预览时独占声卡模式下开启声音。
     * @param {POINTERHANDLE} lLiveHandle [in]预览句柄，NET_SDK_LivePlay或NET_SDK_LivePlayEx的返回值。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     * @remark 如果当前是共享模式播放，调用该接口将返回失败。以独占方式只能打开一路通道播放，即依次打开多个通道时仅打开最后一路。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_OpenSound(POINTERHANDLE lLiveHandle);
    /**
     * @description: 预览时独占声卡模式下关闭声音。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_CloseSound();
    /**
     * @description: 调节预览播放音量。
     * @param {POINTERHANDLE} lLiveHandle [in]预览句柄，NET_SDK_LivePlay或NET_SDK_LivePlayEx的返回值。
     * @param {WORD} wVolume [in]音量值，取值范围[0,0xffff]。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_Volume(POINTERHANDLE lLiveHandle, WORD wVolume);
    /**************************************************===预览数据捕获 | Preview Data Capture===**************************************************/
    /**
     * @description: 保存实时预览数据。
     * @param {POINTERHANDLE} lLiveHandle [in]预览句柄，NET_SDK_LivePlay或NET_SDK_LivePlayEx的返回值。
     * @param {char} *sFileName [in]文件路径，注意：请使用绝对路径，不要使用相对路径。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_SaveLiveData(POINTERHANDLE lLiveHandle, char* sFileName);
    /**
     * @description: 停止保存实时预览数据。
     * @param {POINTERHANDLE} lLiveHandle [in]预览句柄，NET_SDK_LivePlay或NET_SDK_LivePlayEx的返回值。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_StopSaveLiveData(POINTERHANDLE lLiveHandle);
    /**************************************************===预览参数配置 | Preview Parameter Configuration===**************************************************/
    /**
     * @description: 获取预览视频显示参数。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {NET_SDK_IMAGE_EFFECT_T} *pBrightValue [out]亮度指针，参考NET_SDK_IMAGE_EFFECT_T。
     * @param {NET_SDK_IMAGE_EFFECT_T} *pContrastValue [out]对比度指针，参考NET_SDK_IMAGE_EFFECT_T。
     * @param {NET_SDK_IMAGE_EFFECT_T} *pSaturationValue [out]饱和度指针，参考NET_SDK_IMAGE_EFFECT_T。
     * @param {NET_SDK_IMAGE_EFFECT_T} *pHueValue [out]色度指针，参考NET_SDK_IMAGE_EFFECT_T。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_GetVideoEffect_Ex(LONG lUserID, LONG lChannel, NET_SDK_IMAGE_EFFECT_T* pBrightValue, NET_SDK_IMAGE_EFFECT_T* pContrastValue, NET_SDK_IMAGE_EFFECT_T* pSaturationValue, NET_SDK_IMAGE_EFFECT_T* pHueValue);
    /**
     * @description: 设置预览视频显示参数。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {DWORD} dwBrightValue [in]亮度，取值范围NET_SDK_GetVideoEffect_Ex 返回的[minValue,maxValue]。
     * @param {DWORD} dwContrastValue [in]对比度，取值范围NET_SDK_GetVideoEffect_Ex 返回的[minValue,maxValue]。
     * @param {DWORD} dwSaturationValue [in]饱和度，取值范围NET_SDK_GetVideoEffect_Ex 返回的[minValue,maxValue]
     * @param {DWORD} dwHueValue [in]色度，取值范围NET_SDK_GetVideoEffect_Ex 返回的[minValue,maxValue]。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_SetVideoEffect_Ex(LONG lUserID, LONG lChannel, DWORD dwBrightValue, DWORD dwContrastValue, DWORD dwSaturationValue, DWORD dwHueValue);
    /**
     * @description: 获取预览视频显示参数。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {DWORD} *pBrightValue [out]亮度。
     * @param {DWORD} *pContrastValue [out]对比度。
     * @param {DWORD} *pSaturationValue [out]饱和度。
     * @param {DWORD} *pHueValue [out]色度。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_GetVideoEffect(LONG lUserID, LONG lChannel, DWORD* pBrightValue, DWORD* pContrastValue, DWORD* pSaturationValue, DWORD* pHueValue);
    /**
     * @description: 获取预览视频显示参数。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {DWORD} dwBrightValue [out]亮度值。
     * @param {DWORD} dwContrastValue [out]对比度值。
     * @param {DWORD} dwSaturationValue [out]饱和度值。
     * @param {DWORD} dwHueValue [out]色度值。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_SetVideoEffect(LONG lUserID, LONG lChannel, DWORD dwBrightValue, DWORD dwContrastValue, DWORD dwSaturationValue, DWORD dwHueValue);
    /**
     * @description: 获取默认的视频显示参数。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {DWORD} *pBrightValue [out]亮度值。
     * @param {DWORD} *pContrastValue [out]对比度值。
     * @param {DWORD} *pSaturationValue [out]饱和度值。
     * @param {DWORD} *pHueValue [out]色度值。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_GetDefaultVideoEffect(LONG lUserID, DWORD* pBrightValue, DWORD* pContrastValue, DWORD* pSaturationValue, DWORD* pHueValue);
    /**
     * @description: 设置预览视频显示参数。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {DWORD} dwBrightValue [in]亮度，取值范围NET_SDK_GetVideoEffect_Ex 返回的[minValue,maxValue]。
     * @param {DWORD} dwContrastValue [in]对比度，取值范围NET_SDK_GetVideoEffect_Ex 返回的[minValue,maxValue]。
     * @param {DWORD} dwSaturationValue [in]饱和度，取值范围NET_SDK_GetVideoEffect_Ex 返回的[minValue,maxValue]。
     * @param {DWORD} dwHueValue [in]色度，取值范围NET_SDK_GetVideoEffect_Ex 返回的[minValue,maxValue]。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_SaveVideoEffect(LONG lUserID, LONG lChannel, DWORD dwBrightValue, DWORD dwContrastValue, DWORD dwSaturationValue, DWORD dwHueValue);
    /**************************************************==视频抓图 | Video Screenshot==**************************************************/
    /**
     * @description: JPEG格式抓图接口。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {char} *sJpegPicBuffer [out]抓图JPEG数据缓存区。
     * @param {DWORD} dwPicSize [in]sJpegPicBuffer缓存区的大小
     * @param {LPDWORD} lpSizeReturned [out]实际抓图得到的JPEG数据大小。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     * @remark 此接口可在不开启码流情况下可以实现JPEG抓图。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_CaptureJPEGData_V2(LONG lUserID, LONG lChannel, char* sJpegPicBuffer, DWORD dwPicSize, LPDWORD lpSizeReturned);
    /**
     * @description: JPEG格式抓图接口，直接保存为本地文件。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {char} *sPicFileName [in]JPEG文件保存路径，注意：请使用绝对路径，不要使用相对路径。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     * @remark 此接口可在不开启码流情况下可以实现JPEG抓图。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_CaptureJPEGFile_V2(LONG lUserID, LONG lChannel, char* sPicFileName);
    /**
     * @description: 抓取JPEG格式图片并保存,仅win版本支持，在解码库中抓图。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {LPNET_SDK_JPEGPARA} lpJpegPara [in]JPEG图片参数结构体，参考LPNET_SDK_JPEGPARA(此参数并未使用)。
     * @param {char} *sJpegPicBuffer [out]JPEG数据缓存。
     * @param {DWORD} dwPicSize [in]sJpegPicBuffer申请的缓存大小。
     * @param {LPDWORD} lpSizeReturned [out]实际的JPEG数据大小。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_CaptureJPEGPicture(LONG lUserID, LONG lChannel, LPNET_SDK_JPEGPARA lpJpegPara, char* sJpegPicBuffer, DWORD dwPicSize, LPDWORD lpSizeReturned);
    /**
     * @description: 设备截图，bmp格式（需要先开启预览）。
     * @param {POINTERHANDLE} lLiveHandle [in]预览句柄，NET_SDK_LivePlay或NET_SDK_LivePlayEx的返回值。
     * @param {char} *sPicFileName [in]保存的路径，注意：请使用绝对路径，不要使用相对路径。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_CapturePicture(POINTERHANDLE lLiveHandle, char* sPicFileName);
    /**
     * @description: 设备截图，bmp格式（不需开启预览）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {char} *sPicFileName [in]保存的路径，注意：请使用绝对路径，不要使用相对路径。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_CapturePicture_Other(LONG lUserID, LONG lChannel, char* sPicFileName);
    /**
     * @description: 设备截图，jpeg格式（仅支持IPC和N9000）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {LONG} dwResolution [in]分辨率，暂时不支持。
     * @param {char} *sJpegPicBuffer [out]jepg图片数据指针。
     * @param {DWORD} dwPicBufSize [in]sJpegPicBuffers申请的空间大小。
     * @param {LPDWORD} lpSizeReturned [out]实际返回的数据大小。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_CaptureJpeg(LONG lUserID, LONG lChannel, LONG dwResolution, char* sJpegPicBuffer, DWORD dwPicBufSize, LPDWORD lpSizeReturned);
    /**
     * @description: 设备截图，热成像图片，jpeg格式（仅支持IPC）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {LONG} dwResolution [in]分辨率，暂时不支持。
     * @param {char} *sJpegPicBuffer [out]jepg图片数据指针。
     * @param {DWORD} dwPicBufSize [in]sJpegPicBuffers申请的空间大小。
     * @param {LPDWORD} lpSizeReturned [out]实际返回的数据大小。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_CaptureThermalJpeg(LONG lUserID, LONG lChannel, LONG dwResolution, char* sJpegPicBuffer, DWORD dwPicBufSize, LPDWORD lpSizeReturned);
    /**************************************************===设备图片 | Devices Images===**************************************************/
    /**
     * @description: 获取远程设备的图片列表(仅N9000设备支持)。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {NET_SDK_IMAGE_SREACH} sInSreachImage [in]查询条件，参考NET_SDK_IMAGE_SREACH。
     * @param {LONG} lInImageBufferSize [in]pOutImageInfo申请的空间大小。
     * @param {NET_SDK_IMAGE} *pOutImageInfo [out]返回的图片信息，参考NET_SDK_IMAGE。
     * @param {LONG} *pOutImageNum [out]返回图片信息条数目。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     * @remark 此接口可在不开启码流情况下查询设备中保存的抓图信息。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_SearchPictures(LONG lUserID, NET_SDK_IMAGE_SREACH sInSreachImage, LONG lInImageBufferSize, NET_SDK_IMAGE* pOutImageInfo, LONG* pOutImageNum);
    /**
     * @description: 控制远程设备抓图，图片保存设备本地。(仅N9000支持）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {int} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_RemoteSnap(LONG lUserID, int lChannel);
    /**
     * @description: 下载远程图片（仅N9000设备支持）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {NET_SDK_IMAGE} captureImage [in]NET_SDK_SearchPictures返回的搜索到的图片列表中的一条数据。
     * @param {NET_SDK_IMAGE_INFO} *pOutImageInfo [out]下载的图片的信息。
     * @param {char} *pOutBuffer [out]返回图片数据（当图片存在且申请的空间大小大于等于图片大小才生效）。
     * @param {int} outBufferSize [in]pOutBuffer申请的缓冲区大小。
     * @return {BOOL} 成功返回TRUE，包括以下两种情况：图片存在，而outBufferSize的大小小于图片的大小时，返回成功，上层应用可以解析pOutImageInfo中的参数得到图片的大小。图片存在，outBufferSize的大小大于等于下载图片的大小时，pOutBuffer返回的就是图片数据；失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_DownLoadPicture(LONG lUserID, NET_SDK_IMAGE captureImage, NET_SDK_IMAGE_INFO* pOutImageInfo, char* pOutBuffer, int outBufferSize);
    /**************************************************==录像文件回放、下载和锁定 | Recording Playback, Download And Lock==**************************************************/
    /**************************************************===录像文件查找 | Video File Lookup===**************************************************/
    /**
     * @description: 根据文件时间查找设备录像文件。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {DD_TIME} *lpStartTime [in]文件的开始时间。
     * @param {DD_TIME} *lpStopTime [in]文件的结束时间。
     * @return {POINTERHANDLE} -1表示失败，其他值为文件查找句柄，作为NET_SDK_FindClose的输入。
     * @remark 该接口指定了要查找的录像文件的类型和查找时间范围，调用成功后，就可以调用NET_SDK_FindNextFile接口来获取文件信息。
     */
    NET_SDK_API POINTERHANDLE CALL_METHOD NET_SDK_FindFile(LONG lUserID, LONG lChannel, DD_TIME* lpStartTime, DD_TIME* lpStopTime);
    /**
     * @description: 逐个获取查找到的文件信息。
     * @param {POINTERHANDLE} lFindHandle [in]文件查找句柄，NET_SDK_FindFile的返回值。
     * @param {NET_SDK_REC_FILE} *lpFindData [out]保存文件信息的指针，参考NET_SDK_REC_FILE。
     * @return {LONG} -1表示失败，其他值表示当前的获取状态等信息，对应NET_SDK_ERROR中的值。
     */
    NET_SDK_API LONG CALL_METHOD NET_SDK_FindNextFile(POINTERHANDLE lFindHandle, NET_SDK_REC_FILE* lpFindData);
    /**
     * @description: 关闭文件查找，释放资源。
     * @param {POINTERHANDLE} lFindHandle [in]文件查找句柄，NET_SDK_FindFile的返回值。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_FindClose(POINTERHANDLE lFindHandle);
    /**************************************************===录像日期查找 | Recording Date Lookup===**************************************************/
    /**
     * @description: 根据日期查找录像文件。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @return {POINTERHANDLE} -1表示失败，其他值作为查找句柄。
     */
    NET_SDK_API POINTERHANDLE CALL_METHOD NET_SDK_FindRecDate(LONG lUserID);
    /**
     * @description: 逐个获取查找到得录像文件。
     * @param {POINTERHANDLE} lFindHandle [in]文件查找句柄，NET_SDK_FindFile的返回值。
     * @param {DD_DATE} *lpRecDate [in]录像日期，参考DD_DATE。
     * @return {LONG} -1表示失败，其他值表示当前的获取状态等信息，对应NET_SDK_ERROR中的值。
     */
    NET_SDK_API LONG CALL_METHOD NET_SDK_FindNextRecDate(POINTERHANDLE lFindHandle, DD_DATE* lpRecDate);
    /**
     * @description: 关闭根据日期查找录像文件，释放资源。
     * @param {POINTERHANDLE} lFindHandle [in]文件查找句柄，NET_SDK_FindFile的返回值。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_FindRecDateClose(POINTERHANDLE lFindHandle);
    /**************************************************===按事件查找录像文件 | Find Recording By Event===**************************************************/
    /**
     * @description: 根据事件查找录像文件。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {DWORD} dwRecType [in]事件类型。
     * @param {DD_TIME} *lpStartTime [in]文件的开始时间，参考DD_TIME。
     * @param {DD_TIME} *lpStopTime [in]文件的结束时间，参考DD_TIME。
     * @return {POINTERHANDLE} -1表示失败，其他值作为查找句柄。
     * @remark 该接口指定了要查找的录像文件(按事件)的信息，调用成功后，就可以调用NET_SDK_FindNextEvent接口来获取文件信息。按事件查找出的录像文件针对开始时间和停止时间，因此只支持按时间回放NET_SDK_PlayBackByTime()。
     */
    NET_SDK_API POINTERHANDLE CALL_METHOD NET_SDK_FindEvent(LONG lUserID, LONG lChannel, DWORD dwRecType, DD_TIME* lpStartTime, DD_TIME* lpStopTime);
    /**
     * @description: 逐个获取查找到的文件信息。
     * @param {POINTERHANDLE} lFindHandle [in]文件查找句柄，NET_SDK_FindEvent的返回值。
     * @param {NET_SDK_REC_EVENT} *lpRecEvent [out]保存录像事件文件信息的指针，参考NET_SDK_REC_EVENT。
     * @return {LONG} -1表示失败，其他值表示当前的获取状态等信息，对应NET_SDK_ERROR中的值。
     * @remark 在调用该接口获取查找文件之前，必须先调用NET_SDK_FindEvent得到当前的查找句柄。按事件查找出的录像文件针对开始时间和停止时间，因此只支持按时间回放NET_SDK_PlayBackByTime()。
     */
    NET_SDK_API LONG CALL_METHOD NET_SDK_FindNextEvent(POINTERHANDLE lFindHandle, NET_SDK_REC_EVENT* lpRecEvent);
    /**
     * @description: 关闭根据事件查找录像文件，释放资源。
     * @param {POINTERHANDLE} lFindHandle [in]文件查找句柄，NET_SDK_FindEvent的返回值。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_FindEventClose(POINTERHANDLE lFindHandle);
    /**************************************************===按时间查找录像 | Find Recording By Time===**************************************************/
    /**
     * @description: 根据时间查找录像文件。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {DD_TIME} *lpStartTime [in]开始时间，参考DD_TIME。
     * @param {DD_TIME} *lpStopTime [in]结束时间，参考DD_TIME。
     * @return {POINTERHANDLE}  -1表示失败，其他值作为查找句柄。
     */
    NET_SDK_API POINTERHANDLE CALL_METHOD NET_SDK_FindTime(LONG lUserID, LONG lChannel, DD_TIME* lpStartTime, DD_TIME* lpStopTime);
    /**
     * @description: 逐个获取查找到的录像文件。
     * @param {POINTERHANDLE} lFindHandle [in]文件查找句柄，NET_SDK_FindTime的返回值。
     * @param {NET_SDK_REC_TIME} *lpRecTime [in] 录像时间，参考NET_SDK_REC_TIME。
     * @return {LONG} -1表示失败，其他值表示当前的获取状态等信息，对应NET_SDK_ERROR中的值。
     */
    NET_SDK_API LONG CALL_METHOD NET_SDK_FindNextTime(POINTERHANDLE lFindHandle, NET_SDK_REC_TIME* lpRecTime);
    /**
     * @description: 关闭根据时间查找录像文件，释放资源。
     * @param {POINTERHANDLE} lFindHandle [in]文件查找句柄，NET_SDK_FindTime的返回值。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_FindTimeClose(POINTERHANDLE lFindHandle);
    /**************************************************===回放录像文件 | Playback Of The Recording===**************************************************/
    /**
     * @description: 按时间回放录像文件，请求主码流录像。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} *pChannels [in]要回放的通道号数组，通道号从0开始。
     * @param {LONG} channelNum [in]数组pChannels中通道的个数。
     * @param {DD_TIME} *lpStartTime [in]文件的开始时间指针，参考DD_TIME。
     * @param {DD_TIME} *lpStopTime [in]文件结束时间指针，参考DD_TIME。
     * @param {HWND} *hWnds [in]回放的窗口句柄（仅支持Windows平台），若置为空，SDK仍能收到码流数据，但不解码显示。
     * @return {POINTERHANDLE} -1表示失败，其他值作为回放句柄。
     * @remark 该接口指定了当前要播放的录像文件，在调用该接口成功后，可以通过接口NET_SDK_SetPlayDataCallBack、NET_SDK_SetPlayYUVCallBack注册回调函数，捕获录像的码流数据并自行处理。
     */
    NET_SDK_API POINTERHANDLE CALL_METHOD NET_SDK_PlayBackByTime(LONG lUserID, LONG* pChannels, LONG channelNum, DD_TIME* lpStartTime, DD_TIME* lpStopTime, HWND* hWnds);
    /**
     * @description: 按时间回放录像文件，支持主码流、子码流切换。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} *pChannels [in]要回放的通道号数组，通道号从0开始。
     * @param {LONG} channelNum [in]数组pChannels中通道的个数。
     * @param {DD_TIME} *lpStartTime [in]文件的开始时间指针，参考DD_TIME。
     * @param {DD_TIME} *lpStopTime [in]文件结束时间指针，参考DD_TIME。
     * @param {HWND} *hWnds [in]回放的窗口句柄（仅支持Windows平台），若置为空，SDK仍能收到码流数据，但不解码显示。
     * @param {BOOL} bFirstStream [in]是否回放主码流，false为子码流。
     * @return {POINTERHANDLE} -1表示失败，其他值作为回放句柄。
     * @remark 该接口指定了当前要播放的录像文件，在调用该接口成功后，可以通过接口NET_SDK_SetPlayDataCallBack、NET_SDK_SetPlayYUVCallBack注册回调函数，捕获录像的码流数据并自行处理。
     */
    NET_SDK_API POINTERHANDLE CALL_METHOD NET_SDK_PlayBackByTimeEx(LONG lUserID, LONG* pChannels, LONG channelNum, DD_TIME* lpStartTime, DD_TIME* lpStopTime, HWND* hWnds, BOOL bFirstStream);
    /**
     * @description: 同一设备的不同通道请求同步回放，支持主码流、子码流切换（同步回放存在排他性，播放时只能同步回放或者异步回放选其一）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} *pChannels [in]要回放的通道号数组，通道号从0开始。
     * @param {LONG} channelNum [in]数组pChannels中通道的个数。
     * @param {DD_TIME} *lpStartTime [in]文件的开始时间指针，参考DD_TIME。
     * @param {DD_TIME} *lpStopTime [in]文件结束时间指针，参考DD_TIME。
     * @param {HWND} *hWnds [in]回放的窗口句柄（仅支持Windows平台），若置为空，SDK仍能收到码流数据，但不解码显示。
     * @param {BOOL} bFirstStream [in]是否回放主码流，false为子码流。
     * @return {unsigned int} 0表示失败，大于0的值表示回放成功下标异或。例如：同步回放4路码流，第三个回放失败，其他成功，返回值为11，即二进制1011。
     * @remark 同步回放不支持快退功能。
     */
    NET_SDK_API int CALL_METHOD NET_SDK_PlayBackByTimeSync(LONG lUserID, LONG* pChannels, LONG channelNum, DD_TIME* lpStartTime, DD_TIME* lpStopTime, HWND* hWnds, BOOL bFirstStream);

    /**
     * @description: 单一设备多路回放的时候，获取根据用户id和通道号获取回放的句柄
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lChannel [in]回放的通道号数组，通道号从0开始。
     * @return {POINTERHANDLE}  对应的播放句柄
     * @remark 单一设备多路回放的时候，获取根据用户id和通道号获取回放的句柄。
     */
    NET_SDK_API POINTERHANDLE CALL_METHOD NET_SDK_GetPlayBackSyncHandle(LONG lUserID, LONG lChannel);
    /**
     * @description: 控制录像回放的状态。
     * @param {POINTERHANDLE} lPlayHandle [in]播放句柄,NET_SDK_PlayBackByTime或NET_SDK_PlayBackByTimeEx的返回值
     * @param {DWORD} dwControlCode [in]控制录像回放状态命令，参考NET_SDK_PLAYCTRL_TYPE。
     * @param {DWORD} dwInValue [in]设置的参数，如设置文件回放的进度时，此参数表示进度值；开始播放时，此参数表示断点续传的文件位置（Byte）。
     * @param {DWORD} *lpOutValue [out]获取的参数，如获取当前播放文件总的时间，此参数就是得到的总时间。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     * @remark 该接口中的第三个参数是否需要输入数值与控制命令有关，NET_SDK_PLAYSETPOS命令下此参数表示回放的进度；当控制命令是开始播放时，第三个参数的值表示播放当前文件的偏移量，若该值为0表示从文件的起始位置播放，若该值不为0则表示断点续传的文件位置（Byte)。该接口中的第四个参数表示当前控制命令操作所获取到的相应的参数.
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_PlayBackControl(POINTERHANDLE lPlayHandle, DWORD dwControlCode, DWORD dwInValue, DWORD* lpOutValue);
    /**
     * @description: 控制录像同步回放的状态。
     * @param {DWORD} dwControlCode [in]控制录像回放状态命令，参考NET_SDK_PLAYCTRL_TYPE。
     * @param {DWORD} dwInValue [in]设置的参数，如设置文件回放的进度时，此参数表示进度值；如开始播放时，此参数表示断点续传的文件位置（Byte）。
     * @param {DWORD} *lpOutValue [out]获取的参数，如获取当前播放文件总的时间，此参数就是得到的总时间。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     * @remark 该接口中的第二个参数是否需要输入数值与控制命令有关，NET_SDK_PLAYSETPOS命令下此参数表示回放的进度；当控制命令是开始播放时，第二个参数的值表示播放当前文件的偏移量，若该值为0表示从文件的起始位置播放，若该值不为0则表示断点续传的文件位置（Byte)。该接口中的第三个参数表示当前控制命令操作所获取到的相应的参数.
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_PlayBackControlSync(DWORD dwControlCode, DWORD dwInValue, DWORD* lpOutValue);
    /**
     * @description: 停止回放录像文件。
     * @param {POINTERHANDLE} lPlayHandle [in]回放的句柄，NET_SDK_PlayBackByTime或NET_SDK_PlayBackByTimeEx的返回值。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_StopPlayBack(POINTERHANDLE lPlayHandle);
    /**
     * @description: 停止同步回放录像。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_StopPlayBackSync();
    /**************************************************===回放录像文件时的数据捕获 | Data Capture When Playing Back Recording Files===**************************************************/
    /**
     * @description: 注册录像回放回调函数，捕获录像数据。
     * @param {POINTERHANDLE} lPlayHandle [in]回放的句柄，NET_SDK_PlayBackByTime或NET_SDK_PlayBackByTimeEx的返回值。
     * @param {PLAY_DATA_CALLBACK} fPlayDataCallBack [in]录像数据回调函数。
     * @param {void} *pUser [in]用户自定义参数。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_SetPlayDataCallBack(POINTERHANDLE lPlayHandle, PLAY_DATA_CALLBACK fPlayDataCallBack, void* pUser);
    /**
     * @description: 注册回调函数，捕获YUV录像数据（目前只在windows版本有效）。可在回调处接收YUV数据，处理需尽快返回，否则会阻塞底层解码线程。（无需SDK显示时，调用NET_SDK_PlayBackByTime时，窗口句柄传NULL即可）。
     * @param {POINTERHANDLE} lPlayHandle [in]回放的句柄，NET_SDK_PlayBackByTime或NET_SDK_PlayBackByTimeEx的返回值。
     * @param {PLAY_YUV_DATA_CALLBACK} fYuvCallBack [in]录像数据回调函数。
     * @param {void} *pUser [in]用户自定义参数。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_SetPlayYUVCallBack(POINTERHANDLE lPlayHandle, PLAY_YUV_DATA_CALLBACK fYuvCallBack, void* pUser);

    /**
     * @description: 捕获回放的录像数据，并保存成文件。
     * @param {POINTERHANDLE} lPlayHandle [in]回放的句柄，NET_SDK_PlayBackByTime或NET_SDK_PlayBackByTimeEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {char} *sFileName [in]保存数据的文件路径，注意：请使用绝对路径，不要使用相对路径。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_PlayBackSaveData(POINTERHANDLE lPlayHandle, LONG lChannel, char* sFileName);
    /**
     * @description: 停止保存录像数据。
     * @param {POINTERHANDLE} lPlayHandle [in]回放的句柄，NET_SDK_PlayBackByTime或NET_SDK_PlayBackByTimeEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_StopPlayBackSave(POINTERHANDLE lPlayHandle, LONG lChannel);
    /**************************************************===回放的其他操作 | Additional Actions For Playback===**************************************************/
    /**
     * @description: 获取录像回放时显示的OSD时间。
     * @param {POINTERHANDLE} lPlayHandle [in]回放的句柄，NET_SDK_PlayBackByTime或NET_SDK_PlayBackByTimeEx的返回值。
     * @param {DD_TIME} *lpOsdTime [out] 获取的OSD时间的指针。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_GetPlayBackOsdTime(POINTERHANDLE lPlayHandle, DD_TIME* lpOsdTime);
    /**
     * @description: 录像回放时抓图，并保存在文件中。
     * @param {POINTERHANDLE} lPlayHandle [in]回放的句柄，NET_SDK_PlayBackByTime或NET_SDK_PlayBackByTimeEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {char} *sFileName [in]保存图片数据的文件路径，注意：请使用绝对路径，不要使用相对路径。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_PlayBackCaptureFile(POINTERHANDLE lPlayHandle, LONG lChannel, char* sFileName);
    /**
     * @description: 刷新显示回放窗口。
     * @param {POINTERHANDLE} lPlayHandle [in]回放的句柄，NET_SDK_PlayBackByTime或NET_SDK_PlayBackByTimeEx的返回值。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_RefreshPlay(POINTERHANDLE lPlayHandle);
    /**************************************************===下载录像文件 | Download Recording===**************************************************/
    /**
     * @description: 按时间下载录像文件。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {DD_TIME} *lpStartTime [in]开始时间指针。
     * @param {DD_TIME} *lpStopTime [in]结束时间指针。
     * @param {char} *sSavedFileName [in]保存到本地的文件路径，注意：请使用绝对路径，不要使用相对路径。
     * @return {POINTERHANDLE} -1表示失败，其他值作为下载文件的句柄。
     */
    NET_SDK_API POINTERHANDLE CALL_METHOD NET_SDK_GetFileByTime(LONG lUserID, LONG lChannel, DD_TIME* lpStartTime, DD_TIME* lpStopTime, char* sSavedFileName);
    /**
     * @description: 按时间下载录像文件扩展接口。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {DD_TIME} *lpStartTime [in]开始时间指针。
     * @param {DD_TIME} *lpStopTime [in]结束时间指针。
     * @param {char} *sSavedFileName [in]保存到本地的文件路径。
     * @param {BOOL} bCustomFormat [in]是否使用私有文件格式，TRUE表示使用私有文件格式。
     * @param {BOOL} bUseCallBack [in]是否使用回调，TRUE表示使用。
     * @param {BACKUP_DATA_CALLBACK} fBackupDataCallBack [in]回调函数。
     * @param {void} *pUser [in]用户自定义参数。
     * @return {POINTERHANDLE} -1表示失败，其他值作为下载文件的句柄。
     */
    NET_SDK_API POINTERHANDLE CALL_METHOD NET_SDK_GetFileByTimeEx(LONG lUserID, LONG lChannel, DD_TIME* lpStartTime, DD_TIME* lpStopTime, char* sSavedFileName, BOOL bCustomFormat, BOOL bUseCallBack = false, BACKUP_DATA_CALLBACK fBackupDataCallBack = NULL, void* pUser = NULL);
    /**
     * @description: 按时间下载录像文件扩展接口V2。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {DD_TIME} *lpStartTime [in]开始时间指针。
     * @param {DD_TIME} *lpStopTime [in]结束时间指针。
     * @param {char} *sSavedFileName [in]保存到本地的文件路径，注意：请使用绝对路径，不要使用相对路径。
     * @param {char} recFormat [in]是否使用私有文件格式，1表示使用私有文件格式。
     * @param {BOOL} bFirstStream [in]是否下载主码流，TRUE表示主码流。
     * @param {BOOL} bUseCallBack [in]是否使用回调，TRUE表示使用。
     * @param {BACKUP_DATA_CALLBACK} fBackupDataCallBack [in]回调函数。
     * @param {void} *pUser [in]用户自定义参数。
     * @return {POINTERHANDLE} -1表示失败，其他值作为下载文件的句柄。
     */
    NET_SDK_API POINTERHANDLE CALL_METHOD NET_SDK_GetFileByTimeExV2(LONG lUserID, LONG lChannel, DD_TIME* lpStartTime, DD_TIME* lpStopTime, char* sSavedFileName, char recFormat, BOOL bFirstStream, BOOL bUseCallBack = false, BACKUP_DATA_CALLBACK fBackupDataCallBack = NULL, void* pUser = NULL);
    /**
     * @description: 停止下载录像文件。
     * @param {POINTERHANDLE} lFileHandle [in]下载句柄，NET_SDK_GetFileByTime、NET_SDK_GetFileByTimeEx、NET_SDK_GetFileByTimeExV2的返回值。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_StopGetFile(POINTERHANDLE lFileHandle);
    /**
     * @description: 获取当前下载录像文件的进度。
     * @param {POINTERHANDLE} lFileHandle [in]下载句柄，NET_SDK_GetFileByTime、NET_SDK_GetFileByTimeEx、NET_SDK_GetFileByTimeExV2的返回值。
     * @return {int} -1表示失败；0～100表示下载的进度；100表示下载结束；正常范围0-100，如返回200表明出现网络异常。
     * @remark 该接口用于获取按文件名下载录像文件时的下载进度。判断下载进度是用时间来判断的，进度=（当前下载到的时间-文件开始时间）/（文件结束时间-文件开始时间）。
     */
    NET_SDK_API int CALL_METHOD NET_SDK_GetDownloadPos(POINTERHANDLE lFileHandle);
    /**
     * @description: 保存录像文件到U盘（仅N9000支持）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {NET_SDK_REC_FILE} *recordFile [in]要保存的录像文件信息。
     * @param {USB_BACKUP_FORMAT} recFormat [in]备份的格式。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_SaveFileToUsbByTime(LONG lUserID, NET_SDK_REC_FILE* recordFile, USB_BACKUP_FORMAT recFormat);
    /**
     * @description: 获取备份录像文件到U盘的状态信息。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {NET_SDK_USB_BACKUP_PROCESS_EX} *pUsbBackProcess [out]备份的状态信息。
     * @param {unsigned int} lBuffSize [in]pUsbBackProcess的大小。
     * @param {unsigned int} *taskCount [out]备份的的任务数量。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_GetSaveFileToUsbProcess(LONG lUserID, NET_SDK_USB_BACKUP_PROCESS_EX* pUsbBackProcess, unsigned int lBuffSize, unsigned int* taskCount);
    /**************************************************===录像文件锁定和删除 | Recording File Locking And Deletion===**************************************************/
    /**
     * @description: 录像文件锁定(仅支持DVR)。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {NET_SDK_REC_FILE} *pFileToLock [in]文件锁定指针。
     * @param {LONG} fileNum [in]文件数量。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_LockFile(LONG lUserID, NET_SDK_REC_FILE* pFileToLock, LONG fileNum);
    /**
     * @description: 录像文件解锁（仅支持DVR）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {NET_SDK_REC_FILE} *pFileToUnlock [in]文件解锁指针。
     * @param {LONG} fileNum [in]文件数量。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_UnlockFile(LONG lUserID, NET_SDK_REC_FILE* pFileToUnlock, LONG fileNum);
    /**
     * @description: 删除录像文件（接口废弃，不允许删除录像）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {NET_SDK_REC_FILE} *pFileToUnlock [in]文件解锁指针。
     * @param {LONG} fileNum [in]文件数量。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_DeleteRecFile(LONG lUserID, NET_SDK_REC_FILE* pFileToUnlock, LONG fileNum);
    /**************************************************===手动录像 | Manual Recording===**************************************************/
    /**
     * @description: 远程手动启动设备录像（仅支持N9000）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lChannel [in]通道号，从0开始，0x00ff表示所有模拟通道，0xff00表示所有数字通道，0xffff表示所有模拟和数字通道。
     * @param {LONG} lRecordType [in]录像类型（此参数暂时无效）。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_StartDVRRecord(LONG lUserID, LONG lChannel, LONG lRecordType);
    /**
     * @description: 远程手动停止设备录像（仅支持N9000）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lChannel [in]通道号，从0开始，0x00ff表示所有模拟通道，0xff00表示所有数字通道，0xffff表示所有模拟和数字通道。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_StopDVRRecord(LONG lUserID, LONG lChannel);
    /**************************************************==云台控制 | PTZ Control==**************************************************/
    /**************************************************===云台控制操作 | Gimbal Control Operation===**************************************************/
    /**
     * @description: 云台控制操作(需先启动图象预览)。
     * @param {POINTERHANDLE} lLiveHandle [in]预览句柄，NET_SDK_LivePlay或NET_SDK_LivePlayEx的返回值。
     * @param {DWORD} dwPTZCommand [in]云台控制命令，参考PTZ_CMD_TYPE。
     * @param {DWORD} dwSpeed [in]云台速度，参考PTZ_SPEED。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     * @remark 对云台实施的每一个动作都需要调用该接口两次，分别是开始和停止控制，由接口中的dwPTZCommand参数中的开始和停止决定。在调用此接口之前需要先开启预览。与设备之间的云台各项操作的命令都对应于设备与云台之间的控制码，设备会根据目前设置的解码器种类和解码器地址向云台发送控制码。如果目前设备上设置的解码器与云台设备的不匹配，需要重新配置设备的解码器。如果云台设备所需的解码器设备不支持，则无法用该接口控制。云台默认以最大速度动作。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_PTZControl(POINTERHANDLE lLiveHandle, DWORD dwPTZCommand, DWORD dwSpeed);
    /**
     * @description: 云台控制操作(不用启动图象预览)。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {DWORD} dwPTZCommand [in]云台控制命令，参考PTZ_CMD_TYPE。
     * @param {DWORD} dwSpeed [in]云台速度，参考PTZ_SPEED。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     * @remark 对云台实施的每一个动作都需要调用该接口两次，分别是开始和停止控制，由接口中的dwPTZCommand参数中的开始和停止决定。在调用此接口之前需要先开启预览。与设备之间的云台各项操作的命令都对应于设备与云台之间的控制码，设备会根据目前设置的解码器种类和解码器地址向云台发送控制码。如果目前设备上设置的解码器与云台设备的不匹配，需要重新配置设备的解码器。如果云台设备所需的解码器设备不支持，则无法用该接口控制。云台默认以最大速度动作。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_PTZControl_Other(LONG lUserID, LONG lChannel, DWORD dwPTZCommand, DWORD dwSpeed);
    /**
     * @description: IPC设备云台3D控制功能。
     * @param {POINTERHANDLE} lLiveHandle [in]预览句柄，NET_SDK_LivePlay或NET_SDK_LivePlayEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {PTZ_3D_POINT_INFO} *pPtz3DInfo [in]云台3D控制参数信息。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_PTZControl_3D(POINTERHANDLE lLiveHandle, LONG lChannel, PTZ_3D_POINT_INFO* pPtz3DInfo);
    /**
     * @description: IPC设备云台3D控制功能（不开启预览）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {PTZ_3D_POINT_INFO} *pPtz3DInfo [in] 云台3D控制参数信息。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_PTZControl_3D_Ex(LONG lUserID, LONG lChannel, PTZ_3D_POINT_INFO* pPtz3DInfo);
    /**************************************************===云台预置点操作 | Gimbal Preset Point Operation===**************************************************/
    /**
     * @description: 云台预置点操作（需先启动预览）。
     * @param {POINTERHANDLE} lLiveHandle [in]预览句柄，NET_SDK_LivePlay或NET_SDK_LivePlayEx的返回值。
     * @param {DWORD} dwPTZPresetCmd [in]操作云台预置点命令，参考PTZ_CMD_TYPE。
     * @param {DWORD} dwPresetIndex [in]预置点的序号，最多支持255个预置点。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     * @remark 与设备之间的云台各项操作的命令都对应于设备与云台之间的控制码，设备会根据目前设置的解码器种类和解码器地址向云台发送控制码。如果目前设备上设置的解码器与云台设备的不匹配，需要重新配置设备的解码器。如果云台设备所需的解码器设备不支持，则无法用该接口控制。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_PTZPreset(POINTERHANDLE lLiveHandle, DWORD dwPTZPresetCmd, DWORD dwPresetIndex);
    /**
     * @description: 云台预置点操作（不需要启动预览）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {DWORD} dwPTZPresetCmd [in]操作云台预置点命令，参考PTZ_CMD_TYPE。
     * @param {DWORD} dwPresetIndex [in]预置点的序号，最多支持255个预置点。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     * @remark 与设备之间的云台各项操作的命令都对应于设备与云台之间的控制码，设备会根据目前设置的解码器种类和解码器地址向云台发送控制码。如果目前设备上设置的解码器与云台设备的不匹配，需要重新配置设备的解码器。如果云台设备所需的解码器设备不支持，则无法用该接口控制。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_PTZPreset_Other(LONG lUserID, LONG lChannel, DWORD dwPTZPresetCmd, DWORD dwPresetIndex);
    /**************************************************===云台巡航操作 | Gimbal Cruise Operation===**************************************************/
    /**
     * @description: 云台巡航操作（需先启动预览）。
     * @param {POINTERHANDLE} lLiveHandle [in]预览句柄，NET_SDK_LivePlay或NET_SDK_LivePlayEx的返回值。
     * @param {DWORD} dwPTZCruiseCmd [in]操作云台巡航命令，参考PTZ_CMD_TYPE。
     * @param {BYTE} byCruiseRoute [in]巡航路径，最多支持32条路径.
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     * @remark 与设备之间的云台各项操作的命令都对应于设备与云台之间的控制码，设备会根据目前设置的解码器种类和解码器地址向云台发送控制码。如果目前设备上设置的解码器与云台设备的不匹配，需要重新配置设备的解码器。如果云台设备所需的解码器设备不支持，则无法用该接口控制。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_PTZCruise(POINTERHANDLE lLiveHandle, DWORD dwPTZCruiseCmd, BYTE byCruiseRoute);
    /**
     * @description: 云台巡航操作（不需要启动预览）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {DWORD} dwPTZCruiseCmd [in]操作云台巡航命令，参考PTZ_CMD_TYPE。
     * @param {BYTE} byCruiseRoute [in]巡航路径，最多支持32条路径.
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_PTZCruise_Other(LONG lUserID, LONG lChannel, DWORD dwPTZCruiseCmd, BYTE byCruiseRoute);
    /**
     * @description: 设置云台巡航路线（需先启动预览）。
     * @param {POINTERHANDLE} lLiveHandle [in]预览句柄，NET_SDK_LivePlay或NET_SDK_LivePlayEx的返回值。
     * @param {BYTE} byCruiseRoute [in]巡航路线。
     * @param {DD_CRUISE_POINT_INFO} *pCruisePoint [in]巡航点。
     * @param {WORD} pointNum [in]巡航点数。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_PTZSetCruise(POINTERHANDLE lLiveHandle, BYTE byCruiseRoute, DD_CRUISE_POINT_INFO* pCruisePoint, WORD pointNum);
    /**
     * @description: 设置云台巡航路线。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {BYTE} byCruiseRoute [in]巡航路线。
     * @param {DD_CRUISE_POINT_INFO} *pCruisePoint [in]巡航点。
     * @param {WORD} pointNum [in]巡航点数。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_PTZSetCruise_Other(LONG lUserID, LONG lChannel, BYTE byCruiseRoute, DD_CRUISE_POINT_INFO* pCruisePoint, WORD pointNum);
    /**************************************************===云台轨迹操作 | Gimbal Trajectory Operation===**************************************************/
    /**
     * @description: 云台轨迹操作（需先启动预览）。
     * @param {POINTERHANDLE} lLiveHandle [in]预览句柄，NET_SDK_LivePlay或NET_SDK_LivePlayEx的返回值。
     * @param {DWORD} dwPTZTrackCmd [in]操作云台轨迹命令，参考PTZ_CMD_TYPE。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     * @remark 与设备之间的云台各项操作的命令都对应于设备与云台之间的控制码，设备会根据目前设置的解码器种类和解码器地址向云台发送控制码。如果目前设备上设置的解码器与云台设备的不匹配，需要重新配置设备的解码器。如果云台设备所需的解码器设备不支持，则无法用该接口控制。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_PTZTrack(POINTERHANDLE lLiveHandle, DWORD dwPTZTrackCmd);
    /**
     * @description: 云台轨迹操作（不需要先启动预览）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {DWORD} dwPTZTrackCmd [in]操作云台轨迹命令，参考PTZ_CMD_TYPE。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     * @remark 与设备之间的云台各项操作的命令都对应于设备与云台之间的控制码，设备会根据目前设置的解码器种类和解码器地址向云台发送控制码。如果目前设备上设置的解码器与云台设备的不匹配，需要重新配置设备的解码器。如果云台设备所需的解码器设备不支持，则无法用该接口控制。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_PTZTrack_Other(LONG lUserID, LONG lChannel, DWORD dwPTZTrackCmd);
    /**************************************************===云台自动扫描操作 | Gimbal Automatic Scanning Operation===**************************************************/
    /**
     * @description: 云台自动扫描操作（需先启动预览）。
     * @param {POINTERHANDLE} lLiveHandle [in]预览句柄，NET_SDK_LivePlay或NET_SDK_LivePlayEx的返回值。
     * @param {DWORD} dwPTZAutoScanCmd [in]操作云台自动扫描命令，参考PTZ_CMD_TYPE。
     * @param {DWORD} dwSpeed [in]云台速度，参考PTZ_SPEED。
     * @param {BOOL} bIsAutoScan [in]是否自动扫描，TURE表示自动扫描，FALSE表示随机扫描。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_PTZAutoScan(POINTERHANDLE lLiveHandle, DWORD dwPTZAutoScanCmd, DWORD dwSpeed, BOOL bIsAutoScan = TRUE);
    /**
     * @description: 云台自动扫描操作（不需要先启动预览）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {DWORD} dwPTZAutoScanCmd [in]操作云台自动扫描命令，参考PTZ_CMD_TYPE。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_PTZAutoScan_Other(LONG lUserID, LONG lChannel, DWORD dwPTZAutoScanCmd);
    /**************************************************===获取云台信息 | Get Gimbal Information===**************************************************/
    /**
     * @description: 获取PTZ相关配置。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {DWORD} dwPTZCmd [in]设备配置命令，参考DD_PTZ_CONFIG_E。
     * @param {LPVOID} lpInBuffer [in]发送数据的缓冲指针，不需要为NULL。
     * @param {DWORD} dwInBufferSize [in]发送数据的缓冲长度(以字节为单位) ，不需要为0。
     * @param {LPVOID} lpOutBuffer [out]接收数据的缓冲指针。
     * @param {DWORD} dwOutBufferSize [in]接收数据的缓冲长度(以字节为单位)，不能为0。
     * @param {LPDWORD} lpBytesReturned [out]实际收到的数据长度指针，不能为NULL。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     * @remark 不同的获取功能对应不同的结构体和命令号，如下表所示：
     *
     * | dwPTZCmd命令值 | dwPTZCmd含义 | 发送数据lpInBuffer | 接收结构体 |
     * | --- | --- | --- | --- |
     * | DD_PTZ_CONFIG_PRESET | 获取通道预置点 | NULL | DD_PTZ_PRESET_CONFIG_Ex |
     * | DD_PTZ_CONFIG_CRUISE | 获取通道巡航线 | NULL | DD_CH_CRUISE |
     * | DD_PTZ_CONFIG_CRUISE_POINT | 获取通道巡航线上预置点 | unsigned int(cruiseIndex) | DD_CRUISE_POINT_INFO |
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_GetPTZConfig(LONG lUserID, LONG lChannel, DWORD dwPTZCmd, LPVOID lpInBuffer, DWORD dwInBufferSize, LPVOID lpOutBuffer, DWORD dwOutBufferSize, LPDWORD lpBytesReturned);
    /**
     * @description: 获取NVR设备通道中支持PTZ的列表（仅针对N9000设备）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {int} listNum [in]pOutChannelPtz申请的内存能支持返回NET_SDK_CHANNEL_PTZ的个数。
     * @param {NET_SDK_CHANNEL_PTZ} *pOutChannelPtz [out]返回支持PTZ信息列表。
     * @param {int} *returnListNum [out]实际上返回PTZ信息列表中有效值的个数。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_GetSupportPtzList(LONG lUserID, int listNum, NET_SDK_CHANNEL_PTZ* pOutChannelPtz, int* returnListNum);
    /**
     * @description: 获取摄像机支持PTZ的类型(仅针对摄像机)。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {NET_SDK_CAMERA_TYPE} *pCameraType [out]返回的摄像机PTZ类型。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_GetPTZCameraType(LONG lUserID, NET_SDK_CAMERA_TYPE* pCameraType);
    /**************************************************==语音对讲和转发 | Voice Intercom And Forwarding==**************************************************/
    /**************************************************===语音对讲 | Voice Intercom===**************************************************/
    /**
     * @description: 启动语音对讲。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {BOOL} bNeedCBNoEncData [in]本地语音数据回调时是否需要对语音进行编码，选择TRUE, 设备端过来流直接回调。选择FALSE，设备端过来流解码之后再回调。
     * @param {TALK_DATA_CALLBACK} fVoiceDataCallBack [in]音频数据回调函数。
     * @param {void} *pUser [in]用户自定义参数。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @return {POINTERHANDLE} -1表示失败，其他值作为语音对讲句柄。
     */
    NET_SDK_API POINTERHANDLE CALL_METHOD NET_SDK_StartVoiceCom(LONG lUserID, BOOL bNeedCBNoEncData, TALK_DATA_CALLBACK fVoiceDataCallBack, void* pUser, LONG lChannel = -1);
     /**
     * @description: 启动语音广播，用于单对多通道对讲。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {BOOL} bNeedCBNoEncData [in]本地语音数据回调时是否需要对语音进行编码，选择TRUE, 设备端过来流直接回调。选择FALSE，设备端过来流解码之后再回调。
     * @param {TALK_DATA_CALLBACK} fVoiceDataCallBack [in]音频数据回调函数。
     * @param {void} *pUser [in]用户自定义参数。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @return {POINTERHANDLE} -1表示失败，其他值作为语音对讲句柄。
     */
    NET_SDK_API POINTERHANDLE CALL_METHOD NET_SDK_StartVoiceComTalk(LONG lUserID, BOOL bNeedCBNoEncData, TALK_DATA_CALLBACK fVoiceDataCallBack, void* pUser, LONG lChannel = -1);
    /**
     * @description: 获取音频信息。
     * @param {POINTERHANDLE} lVoiceComHandle [in]语音对讲句柄，NET_SDK_StartVoiceCom或NET_SDK_StartVoiceCom_MR的返回值。
     * @param {void} *pAudioInfo [in]音频信息指针。
     * @param {LONG} infoLen [in]音频信息pAudioInfo的长度。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_GetAudioInfo(POINTERHANDLE lVoiceComHandle, void* pAudioInfo, LONG infoLen);
    /**
     * @description: 设置语音对讲客户端的音量。
     * @param {POINTERHANDLE} lVoiceComHandle [in]语音对讲句柄，NET_SDK_StartVoiceCom或NET_SDK_StartVoiceCom_MR的返回值。
     * @param {WORD} wVolume [in]音量值，取值范围[0,0xffff]。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_SetVoiceComClientVolume(POINTERHANDLE lVoiceComHandle, WORD wVolume);
    /**
     * @description: 停止语音对讲或者语音转发。
     * @param {POINTERHANDLE} lVoiceComHandle [in]语音对讲或语音转发句柄，NET_SDK_StartVoiceCom或NET_SDK_StartVoiceCom_MR的返回值。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_StopVoiceCom(POINTERHANDLE lVoiceComHandle);
    /**************************************************===语音转发 | Voice Forwarding===**************************************************/
    /**
     * @description: 开启语音转发功能。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {BOOL} bNeedNoEncodeData [in]语音数据是否不需要编码处理，选择TRUE,设备端过来流直接回调，发往设备端流sdk做编码。选择FALSE，设备端过来流解码之后再回调，往设备端流sdk不做编码。
     * @param {TALK_DATA_CALLBACK} fVoiceDataCallBack [in]语音数据回调函数。
     * @param {void} *pUser [in]用户自定义参数。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备次参数无效，默认值为-1，表示设备本身。
     * @return {POINTERHANDLE} -1表示失败，其他值作为语音转发句柄。
     */
    NET_SDK_API POINTERHANDLE CALL_METHOD NET_SDK_StartVoiceCom_MR(LONG lUserID, BOOL bNeedNoEncodeData, TALK_DATA_CALLBACK fVoiceDataCallBack, void* pUser, LONG lChannel = -1);
    /**
     * @description: 语音转发实时数据发送。
     * @param {POINTERHANDLE} lVoiceComHandle [in]语音转发句柄，NET_SDK_StartVoiceCom_MR的返回值。
     * @param {char} *pSendBuf [in]数据发送缓冲指针，缓冲区中的要发送的数据为编码前的PCM数据。
     * @param {DWORD} dwBufSize [in]缓冲区大小。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_VoiceComSendData(POINTERHANDLE lVoiceComHandle, char* pSendBuf, DWORD dwBufSize);
    /**************************************************===音频解码 | Decode Audio===**************************************************/
    /**
     * @description: 初始化音频解码器。
     * @param {void} *pAudioInfo [in]音频信息指针，WAVEFORMATEX格式。
     * @param {LONG} infoLen [in]音频信息长度。
     * @return {POINTERHANDLE} -1表示失败，其他值为音频解码句柄。
     */
    NET_SDK_API POINTERHANDLE CALL_METHOD NET_SDK_InitAudioDecoder(void* pAudioInfo, LONG infoLen);
    /**
     * @description: 音频解码。
     * @param {POINTERHANDLE} lDecHandle [in]音频编码句柄，NET_SDK_InitAudioDecoder的返回值。
     * @param {unsigned char} *pInBuffer [in]输入缓冲区，按采样标准（采样频率为16000，16位采样，单通道）获取的PCM音频数据，规定输入数据的大小为1280字节。
     * @param {LONG} inLen [out]输出缓冲区，编码后的数据长度。
     * @param {unsigned char} *pOutBuffer [out]输出缓冲区，编码后的输出数据大小为80字节。
     * @param {int} *pOutLen [out]输出缓冲区，编码后的输出数据长度。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     * @remark 主要为配合语音对讲、转发功能而设定，当需将客户端的原始音频数据发送至设备端，可采用音频编码函数将原始数据压缩编码后再发往设备端；客户端获取设备端发送过来的压缩码流，可调用音频解码函数NET_SDK_DecodeAudioFrame进行数据解码。在调用编解码函数之前都需要做相应的初始化操作，在结束调用后还需要做释放资源的操作。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_DecodeAudioFrame(POINTERHANDLE lDecHandle, unsigned char* pInBuffer, LONG inLen, unsigned char* pOutBuffer, int* pOutLen);
    /**
     * @description: 释放音频解码资源
     * @param {POINTERHANDLE} lDecHandle [in]音频编码句柄，NET_SDK_InitAudioDecoder的返回值。
     */
    NET_SDK_API void CALL_METHOD NET_SDK_ReleaseAudioDecoder(POINTERHANDLE lDecHandle);
    /**************************************************===音频编码 | Audio Codec===**************************************************/
    /**
     * @description: 初始化音频编码器。
     * @param {void} *pAudioInfo [in]音频信息指针。
     * @param {LONG} infoLen [in]音频信息长度。
     * @return {POINTERHANDLE} -1表示失败，其他值为音频编码句柄。
     */
    NET_SDK_API POINTERHANDLE CALL_METHOD NET_SDK_InitAudioEncoder(void* pAudioInfo, LONG infoLen);
    /**
     * @description: 音频编码。
     * @param {POINTERHANDLE} lEncodeHandle [in]音频编码句柄，NET_SDK_InitAudioEncoder的返回值。
     * @param {unsigned char} *pInBuffer [in]输入缓冲区，按采样标准（采样频率为16000Hz，16位采样，单通道）获取的PCM音频数据，规定输入数据的大小为1280字节。
     * @param {LONG} inLen [in]输入缓冲区pInBuffer的长度。
     * @param {unsigned char} *pOutBuffer [out]输出缓冲区，编码后的输出数据大小为80字节。
     * @param {int} *pOutLen [out]输出缓冲区pOutBuffer的长度。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     * @remark 主要为配合语音对讲、转发功能而设定，当需将客户端的原始音频数据发送至设备端，可采用音频编码函数将原始数据压缩编码后再发往设备端；客户端获取设备端发送过来的压缩码流，可调用音频解码函数NET_SDK_DecodeAudioFrame进行数据解码。在调用编解码函数之前都需要做相应的初始化操作，在结束调用后还需要做释放资源的操作。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_EncodeAudioFrame(POINTERHANDLE lEncodeHandle, unsigned char* pInBuffer, LONG inLen, unsigned char* pOutBuffer, int* pOutLen);
    /**
     * @description: 释放音频编码资源。
     * @param {POINTERHANDLE} lEncodeHandle [in]音频编码接口，NET_SDK_InitAudioEncoder的返回值。
     */
    NET_SDK_API void CALL_METHOD NET_SDK_ReleaseAudioEncoder(POINTERHANDLE lEncodeHandle);
    /**************************************************==设备维护管理 | Equipment Maintenance Management==**************************************************/
    /**************************************************===设备升级 | Device Upgrade===**************************************************/
    /**
     * @description: 远程升级，tar包升级。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {char} *sFileName [in]升级的文件路径（包括文件名），注意：请使用绝对路径，不要使用相对路径。
     * @return {POINTERHANDLE} -1表示失败，其他值作为升级句柄。
     */
    NET_SDK_API POINTERHANDLE CALL_METHOD NET_SDK_Upgrade(LONG lUserID, char* sFileName);
    /**
     * @description: 远程升级，固件升级。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {char} *sFileName [in]升级的文件路径（包括文件名），注意：请使用绝对路径，不要使用相对路径。
     * @return {POINTERHANDLE} -1表示失败，其他值作为固件升级句柄。
     */
    NET_SDK_API POINTERHANDLE CALL_METHOD NET_SDK_UpgradeEx(LONG lUserID, char* sFileName);
    /**
     * @description: 远程升级IPC。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {char} *sFileName [in]升级的文件路径（包括文件名），注意：请使用绝对路径，不要使用相对路径。
     * @param {unsigned int} fileType [in]升级的文件类型 0:software;1:kernel;2:Uboot;3:AIlib。
     * @return {POINTERHANDLE} -1表示失败，其他值作为IPC升级句柄。
     */
    NET_SDK_API POINTERHANDLE CALL_METHOD NET_SDK_UpgradeIPC(LONG lUserID, char* sFileName, unsigned int fileType);
    /**
     * @description: 获取远程升级的状态。
     * @param {POINTERHANDLE} lUpgradeHandle [in]升级句柄，NET_SDK_Upgrade、NET_SDK_UpgradeEx或NET_SDK_UpgradeIPC的返回值。
     * @return {int} -1表示失败，设备升级中SDK无法和设备通讯，其他值表示状态，参考NET_SDK_ERROR。
     */
    NET_SDK_API int CALL_METHOD NET_SDK_GetUpgradeState(POINTERHANDLE lUpgradeHandle);
    /**
     * @description: 获取远程升级的进度。
     * @param {POINTERHANDLE} lUpgradeHandle [in]升级句柄，NET_SDK_Upgrade、NET_SDK_UpgradeEx或NET_SDK_UpgradeIPC的返回值。
     * @param {int} *pError [out]升级错误返回码，需要先初始化。
     * @return {int} -1表示失败，0～100表示升级进度。
     */
    NET_SDK_API int CALL_METHOD NET_SDK_GetUpgradeProgress(POINTERHANDLE lUpgradeHandle, int* pError = NULL);
    /**
     * @description: 关闭远程升级句柄，释放资源。
     * @param {POINTERHANDLE} lUpgradeHandle [in]升级句柄，NET_SDK_Upgrade、NET_SDK_UpgradeEx或NET_SDK_UpgradeIPC的返回值。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_CloseUpgradeHandle(POINTERHANDLE lUpgradeHandle);
    /**
     * @description: 获取云升级信息
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {CLOUD_UPGRADE_INFO*} pCloudUpgradeInfo [in]CLOUD_UPGRADE_INFO数组。
     * @param {LONG} lBuffSize [in]CLOUD_UPGRADE_INFO数组长度。
     * @param {LONG*} pCuiCount [out]实际CLOUD_UPGRADE_INFO数组长度。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_GetCloudUpgradeInfo(LONG lUserID, CLOUD_UPGRADE_INFO* pCloudUpgradeInfo, LONG lBuffSize, LONG* pCuiCount);
    /**
     * @description: 云升级NVR
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {char*} versionGUID [in]要升级的版本号，NET_SDK_GetCloudUpgradeInfo接口获取。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_CloudUpgrade(LONG lUserID, char* versionGUID);
    /**
     * @description: 云升级NVR下面的IPC
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始.
     * @param {char*} versionGUID [in]要升级的版本号。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_CloudUpgradeNode(LONG lUserID, LONG lChannel, char* versionGUID);
    /**************************************************===设备日志查找 | Device Log Lookup===**************************************************/
    /**
     * @description: 查找设备的日志信息（不支持IPC）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {DWORD} dwType [in]日志类型，参考N9000_LOG_MAJOR_TYPE。
     * @param {DD_TIME} *lpStartTime [in]文件的开始时间。
     * @param {DD_TIME} *lpStopTime [in]文件结束时间。
     * @return {POINTERHANDLE} -1表示失败，其他值作为查找日志句柄。
     */
    NET_SDK_API POINTERHANDLE CALL_METHOD NET_SDK_FindDVRLog(LONG lUserID, DWORD dwType, DD_TIME* lpStartTime, DD_TIME* lpStopTime);
    /**
     * @description: 逐条获取查找到的日志信息（不支持IPC）。
     * @param {POINTERHANDLE} lLogHandle [in]日志查找句柄，NET_SDK_FindDVRLog的返回值。
     * @param {LPNET_SDK_LOG} lpLogData [out]保存日志信息的指针。
     * @return {LONG} -1表示失败，其他值表示当前的获取状态等信息，参考NET_SDK_ERROR。
     * @remark 在调用该接口获取查找日志之前，必须先调用NET_SDK_FindDVRLog得到当前的查找句柄。
     */
    NET_SDK_API LONG CALL_METHOD NET_SDK_FindNextLog(POINTERHANDLE lLogHandle, LPNET_SDK_LOG lpLogData);
    /**
     * @description: 释放查找日志的资源（不支持IPC）。
     * @param {POINTERHANDLE} lLogHandle [in]日志查找句柄，NET_SDK_FindDVRLog的返回值。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_FindLogClose(POINTERHANDLE lLogHandle);
    /**************************************************===事件信息查找 | Event Information Lookup===**************************************************/
    /**
     * @description: 查找事件信息（仅支持3.0DVR）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {DWORD} dwType [in]事件类型，具体事件类型参考DD_EVENT_TYPE。
     * @param {ULONGLONG} channlMask [in]事件发生的通道，((ULONGLONG)0x1 << N) N表示查询的通道。
     * @param {DD_TIME} *lpStartTime [in]事件的开始时间。
     * @param {DD_TIME} *lpStopTime [in]事件的结束时间。
     * @return {POINTERHANDLE} -1表示失败，其他值作为事件信息查找句柄。
     */
    NET_SDK_API POINTERHANDLE CALL_METHOD NET_SDK_FindEventInfo(LONG lUserID, DWORD dwType, ULONGLONG channlMask, DD_TIME* lpStartTime, DD_TIME* lpStopTime);
    /**
     * @description: 逐个获取查找到的事件信息（仅支持3.0DVR）。
     * @param {POINTERHANDLE} lEventHandle [in]事件信息查找句柄，NET_SDK_FindEventInfo的返回值。
     * @param {LPNET_SDK_EVENT} lpEventData [out]保存事件信息的指针。
     * @return {LONG} -1表示失败，其他值表示当前的获取事件信息的状态，参考NET_SDK_ERROR。
     * @remark 在调用该接口获取查找文件之前，必须先调用NET_SDK_FindEventInfo得到当前的查找句柄。
     */
    NET_SDK_API LONG CALL_METHOD NET_SDK_FindNextEventInfo(POINTERHANDLE lEventHandle, LPNET_SDK_EVENT lpEventData);
    /**
     * @description: 查找事件信息关闭，释放资源（仅支持3.0DVR）。
     * @param {POINTERHANDLE} lEventHandle [in]事件信息查找句柄，NET_SDK_FindEventInfo的返回值。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_FindEventInfoClose(POINTERHANDLE lEventHandle);
    /**************************************************===导入导出配置文件 | Import Export Profile===**************************************************/
    /**
     * @description: 恢复设备默认配置（仅支持N9000）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_RestoreConfig(LONG lUserID);

    /**
     * @description: 导出配置文件。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {char} *sFileName [in]存放保存配置文件的文件路径（二进制文件），注意：请使用绝对路径，不要使用相对路径。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     * @remark 接口调用之后，会有一个重连的操作，需要等待大约5秒钟，后续的接口才能完成。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_GetConfigFile(LONG lUserID, char* sFileName);
    /**
     * @description: 导入配置文件。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {char} *sFileName [in]存放保存配置文件的文件路径（二进制文件），注意：请使用绝对路径，不要使用相对路径。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_SetConfigFile(LONG lUserID, char* sFileName);
    /**************************************************===关机和重启 | Shutdown And Restart===**************************************************/
    /**
     * @description: 关闭设备（IPC不支持）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_ShutDownDVR(LONG lUserID);
    /**
     * @description: 重启设备（IPC不支持）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_RebootDVR(LONG lUserID);
    /**************************************************===设置设备IP地址 | Set Device IP Address===**************************************************/
    /**
     * @description: 设置设备IP地址。
     * @param {const char} *mac [in]设备的MAC地址。
     * @param {const char} *password [in]设备的管理员密码
     * @param {const char} *ipAddr [in]要设置的IP地址
     * @param {const char} *netmask [in]要设置的子网掩码
     * @param {const char} *gateway [in]要设置的网关
     * @param {const char} *DNSServer1 [in]要设置的首选DNS服务器
     * @param {const char} *DNSServer2 [in]要设置的备选DNS服务器
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_SetDeviceIP(const char* mac, const char* password, const char* ipAddr, const char* netmask, const char* gateway, const char* DNSServer1, const char* DNSServer2);
    /**************************************************===磁盘管理 | Managing Disks===**************************************************/
    /**
     * @description: 获取设备硬盘信息。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @return {POINTERHANDLE} -1表示失败，其他值作为获取磁盘信息句柄。
     */
    NET_SDK_API POINTERHANDLE CALL_METHOD NET_SDK_FindDisk(LONG lUserID);
    /**
     * @description: 依次获取设备一个硬盘信息。（多次调用直到返回失败）。
     * @param {POINTERHANDLE} lDiskHandle [in]获取磁盘信息句柄，NET_SDK_FindDisk的返回值
     * @param {NET_SDK_DISK_INFO} *pDiskInfo [out]返回的磁盘信息。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_GetNextDiskInfo(POINTERHANDLE lDiskHandle, NET_SDK_DISK_INFO* pDiskInfo);
    /**
     * @description: 获取设备硬盘信息结束后，释放资源。
     * @param {POINTERHANDLE} lDiskHandle [in]获取磁盘信息句柄，NET_SDK_FindDisk的返回值
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_FindDiskClose(POINTERHANDLE lDiskHandle);
    /**
     * @description: 远程格式化设备硬盘（仅支持3.0DVR）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lDiskNumber [in]硬盘号，从0开始，0xff表示对所有硬盘有效（不包括只读硬盘）。
     * @return {POINTERHANDLE} -1表示失败，其他值作为格式化硬盘句柄。
     * @remark 格式化过程中如果网络断了，设备上的格式化操作依然会继续，但是客户端无法收到状态。
     */
    NET_SDK_API POINTERHANDLE CALL_METHOD NET_SDK_FormatDisk(LONG lUserID, LONG lDiskNumber);
    /**
     * @description: 获取格式化硬盘的进度（仅支持3.0DVR）。
     * @param {POINTERHANDLE} lFormatHandle [in]格式化硬盘句柄，NET_SDK_FormatDisk的返回值。
     * @param {LONG} *pCurrentFormatDisk [out]指向保存当前正在格式化的硬盘号的指针，硬盘号从0开始，-1为初始状态。
     * @param {LONG} *pCurrentDiskPos [out]指向保存当前正在格式化的硬盘的进度的指针，进度是0～100。
     * @param {LONG} *pFormatStatic [out] 指向保存硬盘格式化状态的指针，0-正在格式化；1-硬盘全部格式化完成；2-格式化当前硬盘出错，不能继续格式化此硬盘，本地和网络硬盘都会出现此错误；3-由于网络异常造成网络硬盘丢失而不能开始格式化当前硬盘。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_GetFormatProgress(POINTERHANDLE lFormatHandle, LONG* pCurrentFormatDisk, LONG* pCurrentDiskPos, LONG* pFormatStatic);
    /**
     * @description: 关闭格式化硬盘句柄，释放资源（仅支持3.0DVR）。
     * @param {POINTERHANDLE} lFormatHandle [in]格式化硬盘句柄，NET_SDK_FormatDisk的返回值。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_CloseFormatHandle(POINTERHANDLE lFormatHandle);
    /**
     * @description: 获取录像天数（仅支持N9000）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {NET_SDK_NVR_DISKREC_DATE_ITEM} *pDiskRecDateInfo [out]录像天数信息。
     * @param {LONG} lBuffSize [in]pDiskRecDateInfo申请空间大小。
     * @param {LONG} *pDISKCount [out]磁盘数量。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_GetNvrRecordDays(LONG lUserID, NET_SDK_NVR_DISKREC_DATE_ITEM* pDiskRecDateInfo, LONG lBuffSize, LONG* pDISKCount);
    /**
     * @description: 修改硬盘属性（接口废弃）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lDiskNumber [in]硬盘编号，从0开始。
     * @param {short} newProperty [in]属性值。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_ChangeDiskProperty(LONG lUserID, LONG lDiskNumber, short newProperty);
    /**************************************************==远程参数配置 | Remote Parameter Configuration==**************************************************/
    /**
     * @description: 进入设备配置（仅支持3.0DVR），配置修改同时只允许单人操作。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @return {LONG} 操作的状态值，-3:发送失败  -1:有人在操作  -2：没有权限  -4：参数错误 0：成功。
     */
    NET_SDK_API LONG CALL_METHOD NET_SDK_EnterDVRConfig(LONG lUserID);
    /**
     * @description: 获取设备配置（仅支持3.0DVR）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {DWORD} dwCommand [in]配置类型，参考DD_CONFIG_ITEM_ID。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {LPVOID} lpOutBuffer [out]配置数据指针。
     * @param {DWORD} dwOutBufferSize [in]lpOutBuffer申请的空间大小。
     * @param {LPDWORD} lpBytesReturned [out]实际返回的数据大小。
     * @param {BOOL} bDefautlConfig [in]是否是默认配置，TRUE表示获取默认配置。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     * @remark 不同的dwCommand，对应接收lpOutBuffer保存的数据结构不同，例如：dwCommand为DD_CONFIG_ITEM_DEVICE_INFO时，lpOutBuffer保存的是DD_DEVICE_INFO，实际情况，参考DD_CONFIG_ITEM_ID的说明。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_GetDVRConfig(LONG lUserID, DWORD dwCommand, LONG lChannel, LPVOID lpOutBuffer, DWORD dwOutBufferSize, LPDWORD lpBytesReturned, BOOL bDefautlConfig);
    /**
     * @description: 设置设备配置（仅支持3.0DVR）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {DWORD} dwCommand [in]配置类型，参考DD_CONFIG_ITEM_ID。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {LPVOID} lpInBuffer [in]输入的配置信息
     * @param {DWORD} dwInBufferSize [in]lpInBuffer申请的空间大小。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     * @remark 不同的dwCommand，对应接收lpInBuffer保存的数据结构不同，例如：dwCommand为DD_CONFIG_ITEM_DEVICE_INFO时，lpInBuffer保存的是DD_DEVICE_INFO，实际情况，参考DD_CONFIG_ITEM_ID的说明。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_SetDVRConfig(LONG lUserID, DWORD dwCommand, LONG lChannel, LPVOID lpInBuffer, DWORD dwInBufferSize);
    /**
     * @description: 退出设备配置（仅支持3.0DVR）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_ExitDVRConfig(LONG lUserID);

    /**
     * @description: 获取设备配置--子码流编码信息（仅支持3.0DVR）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {LPVOID} lpOutBuffer [out]配置数据指针，保存的数据格式为DD_ENCODE_CONFIG * VIDEO_INPUT_NUM。
     * @param {DWORD} dwOutBufferSize [in]lpOutBuffer申请的空间大小。
     * @param {LPDWORD} lpBytesReturned [out]实际返回的数据大小。
     * @param {BOOL} bDefautlConfig [in]是否是默认配置，TRUE表示获取默认配置。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_GetDVRConfig_SubStreamEncodeInfo(LONG lUserID, LONG lChannel, LPVOID lpOutBuffer, DWORD dwOutBufferSize, LPDWORD lpBytesReturned, BOOL bDefautlConfig);
    /**
     * @description: 设置设备配置--子码流编码信息（仅支持3.0DVR）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {LPVOID} lpInBuffer [in]配置数据指针，保存的数据格式为DD_ENCODE_CONFIG * VIDEO_INPUT_NUM。
     * @param {DWORD} dwInBufferSize [in]lpInBuffer申请的空间大小。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_SetDVRConfig_SubStreamEncodeInfo(LONG lUserID, LONG lChannel, LPVOID lpInBuffer, DWORD dwInBufferSize);

    /**
     * @description: 设置设备配置--子码流编码信息,NET_SDK_GetDVRConfig_SubStreamEncodeInfo的扩展接口（仅支持3.0DVR）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {LPVOID} lpOutBuffer [out]配置数据指针，保存的数据格式为DD_ENCODE_CONFIG * VIDEO_INPUT_NUM。
     * @param {DWORD} dwOutBufferSize [in]lpOutBuffer申请的空间大小。
     * @param {LPDWORD} lpBytesReturned [out]实际返回的数据大小。
     * @param {BOOL} bDefautlConfig [in]是否是默认配置，TRUE表示获取默认配置。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_GetDVRConfig_SubStreamEncodeInfo_Ex(LONG lUserID, LONG lChannel, LPVOID lpOutBuffer, DWORD dwOutBufferSize, LPDWORD lpBytesReturned, BOOL bDefautlConfig);
    /**
     * @description: 保存配置参数（此功能暂时无效）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_SaveConfig(LONG lUserID);
    /**
     * @description: 修改设备系统时间。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {unsigned int} time [in]设备系统时间,从1970年1月1日0点0分0秒累计的秒数。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_ChangTime(LONG lUserID, unsigned int time);
    /**
     * @description: 根据MAC地址匹配，修改设备网络配置（接口废弃）。
     * @param {NET_SDK_DEVICE_IP_INFO*} pDeviceIPInfo [in]设备网络配置。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_ModifyDeviceNetInfo(NET_SDK_DEVICE_IP_INFO* pDeviceIPInfo);
    /**
     * @description: 整型时间转换为格式化的时间。
     * @param {LONGLONG} intTime [in]数据帧信息中返回的整型时间,从1970年1月1日0点0分0秒开始的绝对时间，单位微秒。
     * @param {DD_TIME} *pFormatTime [out]转化后的DD_TIME格式的时间。
     */
    NET_SDK_API void CALL_METHOD NET_SDK_FormatTime(LONGLONG intTime, DD_TIME* pFormatTime);

    /**
     * @description: 获取设备的用户组信息（仅支持N9000）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {NET_SDK_USER_GROUP} *pUserGroup [out]用户组信息。
     * @param {DWORD} &groupNum [out]实际返回的用户组数量。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_GetUserGroups(LONG lUserID, NET_SDK_USER_GROUP* pUserGroup, DWORD& groupNum);

    /**
     * @description: 用户管理 (IPC不支持修改用户名)。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {DD_OPERATE_TYPE} dwCommand [in]要执行的操作。
     * @param {char} *userName [in]用户名。
     * @param {char} *groupGuid [in]用户组guid。
     * @param {char} *groupName [in]用户组名。
     * @param {char} *password [in]用户密码。
     * @param {char} *email [in]邮箱。
     * @param {BOOL} allowModifyPwd [in]是否修改密码，为TRUE时，允许修改密码。
     * @param {char} *newName [in]新用户名。
     * @param {BOOL} closePermissionCtrl [in]是否关闭用户的用户权限控制，为TRUE表示关闭。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_ManageUser(LONG lUserID, DD_OPERATE_TYPE dwCommand, char* userName, char* groupGuid, char* groupName, char* password, char* email, BOOL allowModifyPwd, char* newName = NULL, BOOL closePermissionCtrl = FALSE);
    /**
     * @description: 用户管理 (IPC不支持修改用户名)。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {DD_OPERATE_TYPE} dwCommand [in]要执行的操作。
     * @param {char} *userName [in]用户名。
     * @param {DD_USER_GROUP} userType [in]用户组类型。
     * @param {char} *password [in]用户密码。
     * @param {char} *email [in]邮箱。
     * @param {BOOL} allowModifyPwd [in]是否修改密码，为TRUE时，允许修改密码。
     * @param {char} *newName [in]新用户名。
     * @param {BOOL} closePermissionCtrl [in]是否关闭用户的用户权限控制，为TRUE表示关闭。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_UserManage(LONG lUserID, DD_OPERATE_TYPE dwCommand, char* userName, DD_USER_GROUP userType, char* password, char* email, BOOL allowModifyPwd, char* newName = NULL, BOOL closePermissionCtrl = FALSE);

    /**
     * @description: 获取设备的智能配置信息（仅支持IPC）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {DWORD} dwCommand [in]设备配置命令，参考IVM_RULE_CONFIG_TYPE。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {LPVOID} lpOutBuffer [out]接收数据的缓冲指针。
     * @param {DWORD} dwOutBufferSize [in]接收数据的缓冲指针lpOutBuffer的长度(以字节为单位)，不能为0。
     * @param {LPDWORD} lpBytesReturned [out]实际收到的数据长度指针，不能为NULL。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_GetIVMRuleConfig(LONG lUserID, DWORD dwCommand, LONG lChannel, LPVOID lpOutBuffer, DWORD dwOutBufferSize, LPDWORD lpBytesReturned);
    /**
     * @description: 设置设备的智能配置信息（仅支持IPC）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {DWORD} dwCommand [in]设备配置命令，参考IVM_RULE_CONFIG_TYPE。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {LPVOID} lpInBuffer [in]输入数据的缓冲指针。
     * @param {DWORD} dwInBufferSize [in]接收数据的缓冲指针lpInBuffer的长度(以字节为单位)，不能为0。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_SetIVMRuleConfig(LONG lUserID, DWORD dwCommand, LONG lChannel, LPVOID lpInBuffer, DWORD dwInBufferSize);
    /**
     * @description: sdk日志配置，默认关闭。
     * @param {BOOL} bLogEnable [in]是否开启控制台日志和输出日志到本地文件，默认为FALSE。
     * @param {char} *strLogDir [in]本地文件保存路径，注意：请使用绝对路径，不要使用相对路径。
     * @param {BOOL} bAutoDel [in]自动删除功能，目前已废弃，随便传值。
     * @param {int} logLevel [in]输出日志的等级，参考YLOG_LEVEL。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_SetLogToFile(BOOL bLogEnable = FALSE, char* strLogDir = NULL, BOOL bAutoDel = TRUE, int logLevel = YLOG_DEBUG);
    /**
     * @description: 获取车辆配置（仅支持IPC）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_GetVehicleConfig(LONG lUserID);
    /**
     * @description: 修改Onvif用户信息（DVR不支持），仅修改密码。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {char} *sUserName [in]Onvif账号。
     * @param {char} *sPassword [in]Onvif账号的密码。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_ModifyIntegrateUser(LONG lUserID, char* sUserName, char* sPassword);
    /**
     * @description: 编辑智能事件参数配置（目前仅支持NVR）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {DWORD} dwCommand [in]智能事件类型。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {LPVOID} lpOutBuffer [out]输出数据。
     * @param {DWORD} dwOutBufferSize [out]输出数据缓存。
     * @param {LPDWORD} lpBytesReturned [out]输出大小。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     * @remark 根据 dwCommand 的不同，对应的lpOutBuffer数据结构如下：
     *
     * | dwCommand 宏定义                      | dwCommand 对应值 | dwCommand 含义         | 数据结构(lpOutBuffer)定义   |
     * | ------------------------------------- | ---------------- | ---------------------- | ---------------------- |
     * | NET_SDK_SMART_EVENT_TYPE_PASSLINE     | 0x17             | 按越线统计目标         | NET_SDK_IVE_COMMON_CFG + ruleCfgCount * NET_SDK_IVE_DETECT_RULE_CFG |
     * | NET_SDK_SMART_EVENT_TYPE_TRAFFIC      | 0x18             | 按区域统计目标         | NET_SDK_IVE_COMMON_CFG + ruleCfgCount * NET_SDK_IVE_DETECT_RULE_CFG |
     * | NET_SDK_SMART_EVENT_TYPE_PEA_TARGET   | 0x19             | 周界防范，区域入侵侦测  | NET_SDK_IVE_COMMON_CFG + ruleCfgCount * NET_SDK_IVE_DETECT_RULE_CFG |
     * | NET_SDK_SMART_EVENT_TYPE_VSD          | 0x1a             | 视频二级结构化          | NET_SDK_IVE_COMMON_CFG + ruleCfgCount * NET_SDK_IVE_DETECT_RULE_CFG |
     * | NET_SDK_SMART_EVENT_TYPE_NVR_AOIENTRY | 0x1e             | 进入区域 for NVR       | NET_SDK_IVE_COMMON_CFG + ruleCfgCount * NET_SDK_IVE_DETECT_RULE_CFG |
     * | NET_SDK_SMART_EVENT_TYPE_NVR_AOILEAVE | 0x1f             | 离开区域 for NVR       | NET_SDK_IVE_COMMON_CFG + ruleCfgCount * NET_SDK_IVE_DETECT_RULE_CFG |
     * | NET_SDK_SMART_EVENT_TYPE_PVD          | 0x20             | 违停检测               | NET_SDK_IVE_COMMON_CFG + ruleCfgCount * NET_SDK_IVE_DETECT_RULE_CFG |
     * | NET_SDK_SMART_EVENT_TYPE_LOITER       | 0x21             | 徘徊检测               | NET_SDK_IVE_COMMON_CFG + ruleCfgCount * NET_SDK_IVE_DETECT_RULE_CFG |
     * | NET_SDK_SMART_EVENT_TYPE_TRIPWIRE     | 0x26             | 周界防范，跨界侦测       | NET_SDK_IVE_COMMON_CFG + ruleCfgCount * NET_SDK_IVE_DETECT_RULE_CFG |
     * | NET_SDK_SMART_EVENT_TYPE_HEATMAP      | 0x27             | 热力图                 | NET_SDK_IVE_COMMON_CFG + ruleCfgCount * NET_SDK_IVE_DETECT_RULE_CFG |
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_GetSmartEventConfig(LONG lUserID, DWORD dwCommand, LONG lChannel, LPVOID lpOutBuffer, DWORD dwOutBufferSize, LPDWORD lpBytesReturned);
    /**
     * @description: 编辑智能事件参数配置（目前仅支持NVR）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {DWORD} dwCommand [in]智能事件类型。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {LPVOID} lpInBuffer [in]输入数据。
     * @param {DWORD} dwInBufferSize [in]输入大小。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     * @remark 根据 dwCommand 的不同，对应的lpInBuffer数据结构如下：
     *
     * | dwCommand 宏定义                      | dwCommand 对应值 | dwCommand 含义         | 数据结构(lpInBuffer)定义   |
     * | ------------------------------------- | ---------------- | ---------------------- | ---------------------- |
     * | NET_SDK_SMART_EVENT_TYPE_PASSLINE     | 0x17             | 按越线统计目标         | NET_SDK_IVE_COMMON_CFG + ruleCfgCount * NET_SDK_IVE_DETECT_RULE_CFG |
     * | NET_SDK_SMART_EVENT_TYPE_TRAFFIC      | 0x18             | 按区域统计目标         | NET_SDK_IVE_COMMON_CFG + ruleCfgCount * NET_SDK_IVE_DETECT_RULE_CFG |
     * | NET_SDK_SMART_EVENT_TYPE_PEA_TARGET   | 0x19             | 周界防范，区域入侵侦测 | NET_SDK_IVE_COMMON_CFG + ruleCfgCount * NET_SDK_IVE_DETECT_RULE_CFG |
     * | NET_SDK_SMART_EVENT_TYPE_VSD          | 0x1a             | 视频二级结构化          | NET_SDK_IVE_COMMON_CFG + ruleCfgCount * NET_SDK_IVE_DETECT_RULE_CFG |
     * | NET_SDK_SMART_EVENT_TYPE_NVR_AOIENTRY | 0x1e             | 进入区域 for NVR       | NET_SDK_IVE_COMMON_CFG + ruleCfgCount * NET_SDK_IVE_DETECT_RULE_CFG |
     * | NET_SDK_SMART_EVENT_TYPE_NVR_AOILEAVE | 0x1f             | 离开区域 for NVR       | NET_SDK_IVE_COMMON_CFG + ruleCfgCount * NET_SDK_IVE_DETECT_RULE_CFG |
     * | NET_SDK_SMART_EVENT_TYPE_PVD          | 0x20             | 违停检测               | NET_SDK_IVE_COMMON_CFG + ruleCfgCount * NET_SDK_IVE_DETECT_RULE_CFG |
     * | NET_SDK_SMART_EVENT_TYPE_LOITER       | 0x21             | 徘徊检测               | NET_SDK_IVE_COMMON_CFG + ruleCfgCount * NET_SDK_IVE_DETECT_RULE_CFG |
     * | NET_SDK_SMART_EVENT_TYPE_TRIPWIRE     | 0x26             | 周界防范，跨界侦测     | NET_SDK_IVE_COMMON_CFG + ruleCfgCount * NET_SDK_IVE_DETECT_RULE_CFG |
     * | NET_SDK_SMART_EVENT_TYPE_HEATMAP      | 0x27             | 热力图                 | NET_SDK_IVE_COMMON_CFG + ruleCfgCount * NET_SDK_IVE_DETECT_RULE_CFG |
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_EditSmartEventConfig(LONG lUserID, DWORD dwCommand, LONG lChannel, LPVOID lpInBuffer, DWORD dwInBufferSize);
    /**
     * @description: 获取设备通道智能事件支持情况（目前仅支持NVR）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {NET_SDK_SMART_SUPPORT} pSmartSupport [out]智能事件支持情况结构体指针。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_GetSmarEventSupport(LONG lUserID, LONG lChannel, NET_SDK_SMART_SUPPORT* pSmartSupport);
    /**************************************************==智能报警 | Smart Alarms==**************************************************/
    /**
     * @description: 设置智能分析事件上报回调。
     * @param {SUBSCRIBE_CALLBACK} fSubscribCallBack [in]回调函数。
     * @param {void} *pUser [in]用户自定义参数。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_SetSubscribCallBack(SUBSCRIBE_CALLBACK fSubscribCallBack, void* pUser);
    /**
     * @description: 设置智能分析事件上报回调V2,适配多目IPC。
     * @param {SUBSCRIBE_CALLBACK_V2} fSubscribCallBack [in]回调函数。
     * @param {void} *pUser [in]用户自定义参数。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_SetSubscribCallBack_V2(SUBSCRIBE_CALLBACK_V2 fSubscribCallBack, void* pUser);
    /**
     * @description: 订阅智能事件。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {DWORD} dwCommand [in]设备配置命令，参考NET_SDK_SMART_EVENT_TYPE。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {NET_DVR_SUBSCRIBE_REPLY} *pOutBuffer [out]输出数据的缓冲指针。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_SmartSubscrib(LONG lUserID, DWORD dwCommand, LONG lChannel, NET_DVR_SUBSCRIBE_REPLY* pOutBuffer);
    /**
     * @description: 取消订阅智能事件（仅支持IPC）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {DWORD} dwCommand [in]设备配置命令，参考NET_SDK_SMART_EVENT_TYPE。
     * @param {LONG} lChannel [in]通道编号，从0开始，IPC设备此参数无效。
     * @param {char} *pInServerAddress [in]订阅时返回的服务地址。
     * @param {int} *dwResult [out]向设备发送取消订阅时设备返回信息。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_UnSmartSubscrib(LONG lUserID, DWORD dwCommand, LONG lChannel, char* pInServerAddress, int* dwResult);
    /**************************************************==人脸比对 | Face Comparison==**************************************************/
    /**
     * @description: 开启人脸侦测。
     * @param {BOOL} bEnable [in]是否开启，TRUE:开启；FALSE: 不开启。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_EnableShowVFD(BOOL bEnable);
    /**
     * @description: 人脸对比相关操作。包括：是否支持人脸对比、人脸目标组管理，人脸目标管理，对比报警配置、获取目标数据。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {DWORD} dwCommand [in]命令类型，参考NET_SDK_FACE_MATCH_OPERATE_TYPE。
     * @param {LPVOID} lpInBuffer [in]发送数据的缓冲指针。
     * @param {DWORD} dwInBufferSize [in]发送数据的缓冲长度(以字节为单位)。
     * @param {LPVOID} lpOutBuffer [out]接收数据的缓冲指针。
     * @param {DWORD} dwOutBufferSize [in]接收数据的缓冲长度(以字节为单位)。
     * @param {LPDWORD} lpBytesReturned [out]实际收到的数据长度指针，不大于dwOutBufferSize。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     * @remark 不同的获取功能对应不同的结构体和命令号，如下表所示：
     *
     * ???+ note
     *
     *     IPC仅支持命令：NET_SDK_GET_FACE_MATCH_SUPPORT、NET_SDK_ADD_FACE_IPC、NET_SDK_DEL_FACE_IPC、NET_SDK_EDIT_FACE_IPC、NET_SDK_GET_FACE_IPC_LIST。
     *
     * | dwCommand 宏定义                     | dwCommand 对应值 | dwCommand 含义          | 发送数据                                 | 接收数据                                                                                                                     |
     * | ------------------------------------ | ---------------- | ----------------------- | ---------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------- |
     * | NET_SDK_GET_FACE_MATCH_SUPPORT       | 0x01             | 是否支持人脸比对        | NULL                                     | DWORD                                                                                                                        |
     * | NET_SDK_GET_FACE_INFO_GROUP_LIST     | 0x02             | 获取目标组 list         | NULL                                     | NET_SDK_FACE_INFO_GROUP_ITEM\*num                                                                                            |
     * | NET_SDK_ADD_FACE_INFO_GROUP          | 0x03             | 增加目标组              | NET_SDK_FACE_INFO_GROUP_ADD              | NULL                                                                                                                         |
     * | NET_SDK_SET_FACE_INFO_GROUP          | 0x04             | 编辑目标组              | NET_SDK_FACE_INFO_GROUP_ITEM             | NULL                                                                                                                         |
     * | NET_SDK_DEL_FACE_INFO_GROUP          | 0x05             | 删除目标组              | NET_SDK_FACE_INFO_GROUP_DEL              | NULL                                                                                                                         |
     * | NET_SDK_GET_FACE_INFO_LIST           | 0x06             | 获取目标 list           | NET_SDK_FACE_INFO_LIST_GET               | NET_SDK_FACE_INFO_LIST                                                                                                       |
     * | NET_SDK_ADD_FACE_INFO                | 0x07             | 增加目标                | NET_SDK_FACE_INFO_ADD                    | NULL                                                                                                                         |
     * | NET_SDK_SET_FACE_INFO                | 0x08             | 编辑目标                | NET_SDK_FACE_INFO_EDIT                   | NULL                                                                                                                         |
     * | NET_SDK_DEL_FACE_INFO                | 0x09             | 删除目标                | NET_SDK_FACE_INFO_DEL                    | NULL                                                                                                                         |
     * | NET_SDK_GET_FACE_MATCH_ALARM         | 0x0A             | 获取比对报警联动        | NULL                                     | NET_SDK_FACE_MATCH_ALARM                                                                                                     |
     * | NET_SDK_SET_FACE_MATCH_ALARM         | 0x0B             | 设置比对报警联动        | NET_SDK_FACE_MATCH_ALARM                 | NULL                                                                                                                         |
     * | NET_SDK_GET_FACE_INFO_IMG            | 0x0C             | 获取目标数据            | NET_SDK_FACE_INFO_IMG_GET                | NET_SDK_FACE_INFO_IMG_DATA                                                                                                   |
     * | NET_SDK_SEARCH_IMAGE_BY_IMG          | 0x0D             | 以图搜图                | NET_SDK_SEARCH_IMAGE_BY_IMAGE            | NET_SDK_SEARCH_IMAGE_BY_IMAGE_LIST                                                                                           |
     * | NET_SDK_SEARCH_CH_SNAP_FACE_IMG_LIST | 0x0E             | 查询通道人脸列表         | NET_SDK_CH_SNAP_FACE_IMG_LIST_SEARCH     | NET_SDK_CH_SNAP_FACE_IMG_LIST                                                                                                |
     * | NET_SDK_SEARCH_CH_SNAP_FACE_IMG      | 0x0F             | 查询通道人脸图片数据     | NET_SDK_FACE_IMG_INFO_CH                 | NET_SDK_FACE_INFO_IMG_DATA                                                                                                   |
     * | NET_SDK_ADD_FACE_IPC                 | 0x10             | IPC 添加人脸            | NET_SDK_IVE_FACE_MATCH_ADD_ALBUM_INFO + 人脸图像   | NET_SDK_NET_REPLY_RESULT                                                                                                     |
     * | NET_SDK_DEL_FACE_IPC                 | 0x11             | IPC 删除人脸            | NET_SDK_IVE_FACE_MATCH_DELE_ALBUM_INFO   | NET_SDK_NET_REPLY_RESULT                                                                                                     |
     * | NET_SDK_EDIT_FACE_IPC                | 0x12             | IPC 编辑人脸            | NET_SDK_IVE_FACE_MATCH_MODIFY_ALBUM_INFO + 人脸图像(不修改则不传) | NET_SDK_NET_REPLY_RESULT                                                                                                     |
     * | NET_SDK_GET_FACE_IPC_LIST            | 0x13             | IPC 获取人脸列表        | NET_SDK_IVE_FACE_MATCH_QUERY_ALBUM_INFO  | total（int32:符合查询条件的总数目）+ num（int3，当前次返回的结果条目数）+ NET_SDK_IVE_FACE_MATCH_QUERY_ALBUM_REPLY_INFO\*num |
     * | NET_SDK_COPY_FACE_INFO               | 0x14             | 复制人脸信息            | NET_SDK_FACE_INFO_COPY                   | NULL                                                                                                                         |
     * | NET_SDK_SEARCH_IMAGE_BY_IMG_V2       | 0x15             | 以图搜图 V2             | NET_SDK_SEARCH_IMAGE_BY_IMAGE_V2         | NET_SDK_CH_SNAP_FACE_IMG_LIST                                                                                                |
     * | NET_SDK_SEARCH_SMART_TARGET_LIST     | 0x16             | 搜索目标列表            | NET_SDK_SEARCH_SMART_TARGET              | NET_SDK_SMART_TARGET_SNAP_IMG_LIST                                                                                           |
     * | NET_SDK_SEARCH_SMART_TARGET_IMG      | 0x17             | 搜索目标图片            | NET_SDK_SMART_TARGET_SNAP_IMG            | NET_SDK_FACE_INFO_IMG_DATA                                                                                                   |
     * | NET_SDK_GET_FACE_IMG_STATISTIC_V2    | 0x18             | 获取人脸图片数据统计 v2 | NET_SDK_FACE_IMG_STATISTIC_V2            | NET_SDK_FACE_IMG_STATISTIC_RESULT_LIST                                                                                       |
     * | NET_SDK_GET_FACE_INFO                | 0x19             | 获取人脸信息            | NET_SDK_FACE_INFO_LIST_GET               | NET_SDK_FACE_INFO_LIST                                                                                                       |
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_FaceMatchOperate(LONG lUserID, DWORD dwCommand, LPVOID lpInBuffer, DWORD dwInBufferSize, LPVOID lpOutBuffer, DWORD dwOutBufferSize, LPDWORD lpBytesReturned);
    /**************************************************==协议透传 | Protocol Transparency==**************************************************/
    /**
     * @description: API协议透传接口（支持公网）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {char} *sendXML [in]API协议中的xml内容。
     * @param {char} *strUrl [in]API协议的URL字段。（不包括ip跟端口。eg：原API协议为http:// [:port]/PtzStopCruise[/channelId]，在此url为PtzStopCruise/channelId）。
     * @param {LPVOID} lpOutBuffer [out]接收数据缓冲指针。
     * @param {DWORD} dwOutBufferSize [in]接收数据缓冲指针的大小。
     * @param {LPDWORD} lpBytesReturned [out]实际返回数据的大小。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_ApiInterface(LONG lUserID, char* sendXML, char* strUrl, LPVOID lpOutBuffer, DWORD dwOutBufferSize, LPDWORD lpBytesReturned);
    /**
     * @description: API协议透传接口（支持公网）。
     * @param {LONG} lUserID [in]用户ID，NET_SDK_Login或NET_SDK_LoginEx的返回值。
     * @param {char} *sendXML [in]API协议中的xml内容。
     * @param {char} *strUrl [in]API协议的URL字段。（不包括ip跟端口。eg：原API协议为http:// [:port]/PtzStopCruise[/channelId]，在此url为PtzStopCruise/channelId）。
     * @param {LPVOID} lpOutBuffer [out]接收数据缓冲指针。
     * @param {DWORD} dwOutBufferSize [in]接收数据缓冲指针的大小。
     * @param {LPDWORD} lpBytesReturned [out]实际返回数据的大小。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_TransparentConfig(LONG lUserID, char* sendXML, char* strUrl, LPVOID lpOutBuffer, DWORD dwOutBufferSize, LPDWORD lpBytesReturned);
#ifdef WIN32
    /**************************************************==鱼眼校正 | Fisheye Correction==**************************************************/
    /**
     * @description: (仅支持windows)设置鱼眼校正模式，进入鱼眼校正模式与退出鱼眼校正模式都需要调用此接口,仅单窗口模式使用。
     * @param {POINTERHANDLE} lPlayHandle [in]预览句柄，NET_SDK_LivePlay或NET_SDK_LivePlayEx的返回值。
     * @param {FISHEYE_MODE} fishEyeMode [in] 鱼眼模式。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_SetFishEyeAdjust(POINTERHANDLE lPlayHandle, FISHEYE_MODE fishEyeMode);

    /**
     * @description: (仅支持windows)设置焦点，用于判断当前操作作用于鱼眼校正的哪个分割区域。
     * @param {POINTERHANDLE} lPlayHandle [in]预览句柄，NET_SDK_LivePlay或NET_SDK_LivePlayEx的返回值。
     * @param {int} nX [in]当前焦点的X坐标值，相对于当前播放窗口坐标系。
     * @param {int} nY [in]当前焦点的Y坐标值，相对于当前播放窗口坐标系。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_FishEyeAdjustFocus(POINTERHANDLE lPlayHandle, int nX, int nY);
    /**
     * @description: (仅支持windows)设置焦点，用于判断当前操作作用于鱼眼校正的哪个分割区域
     * @param {POINTERHANDLE} lPlayHandle [in]预览句柄，NET_SDK_LivePlay或NET_SDK_LivePlayEx的返回值。
     * @param {int} nX [in]当前焦点的X坐标值，相对于当前播放窗口坐标系。
     * @param {int} nY [in]当前焦点的Y坐标值，相对于当前播放窗口坐标系。
     * @param {int} &nIndex [in]焦点Index。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_FishEyeAdjustFocusEx(POINTERHANDLE lPlayHandle, int nX, int nY, int& nIndex);

    /**
     * @description: (仅支持windows)电子云台移动，只有进入鱼眼校正模式下，属于电子云台的分割才可以移动。
     * @param {POINTERHANDLE} lPlayHandle [in]预览句柄，NET_SDK_LivePlay或NET_SDK_LivePlayEx的返回值。
     * @param {int} nMoveX [in]鼠标左键拖拽时相对于起点之X坐标轴上的水平偏移量，向右为正，向左为负，以起点为原点。
     * @param {int} nMoveY [in]鼠标左键拖拽时相对于起点之Y坐标轴上的垂直偏移量，向上为正，向下为负，以起点为原点。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_FishEyeAdjustMove(POINTERHANDLE lPlayHandle, int nMoveX, int nMoveY);

    /**
     * @description: (仅支持windows)获取当前焦点所在的校正区域位置。
     * @param {POINTERHANDLE} lPlayHandle [in]预览句柄，NET_SDK_LivePlay或NET_SDK_LivePlayEx的返回值。
     * @param {RECT} &AreaRect [out] 前焦点所在校正区域的位置，相对于当前播放窗口坐标系。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_FishEyeAdjustGetArea(POINTERHANDLE lPlayHandle, RECT& AreaRect);

    /**
     * @description: (仅支持windows)电子云台放大，只有进入鱼眼校正模式下，属于电子云台的分割才可以放大。
     * @param {POINTERHANDLE} lPlayHandle [in]预览句柄，NET_SDK_LivePlay或NET_SDK_LivePlayEx的返回值。
     * @param {RECT} &ZoomRect [in]指定要放大的区域位置信息，相对于当前播放窗口坐标系。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_FishEyeAdjustZoom(POINTERHANDLE lPlayHandle, const RECT& ZoomRect);
    /**************************************************=====**************************************************/
#endif
    /**************************************************==门禁管理 | Access Control==**************************************************/
    /**
     * @description: 门禁开门。
     * @param {LONG} lUserID [in]预览句柄，NET_SDK_LivePlay或NET_SDK_LivePlayEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始，对于室外机（IPC），此参数无效。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_UnlockAccessControl(LONG lUserID, LONG lChannel);
    /**
     * @description: 门禁开门扩展接口（建议使用）。
     * @param {LONG} lUserID [in]预览句柄，NET_SDK_LivePlay或NET_SDK_LivePlayEx的返回值。
     * @param {LONG} lChannel [in]通道编号，从0开始，对于室外机（IPC），此参数无效。
     * @param {UNLOCK_PARAM} unlockParam [in]开门参数。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_UnlockAccessControlEx(LONG lUserID, LONG lChannel, UNLOCK_PARAM unlockParam);
    /**
     * @description: 获取门禁室内机通话记录。
     * @param {LONG} lUserID [in]预览句柄，NET_SDK_LivePlay或NET_SDK_LivePlayEx的返回值。
     * @param {const CALL_RECORD_QUERY_PARAM&} queryParam [in]查询参数。
     * @param {CALL_RECORD*} pRecord [out]通话记录数组。
     * @param {const unsigned int} maxNum [in]pRecord数组容量。
     * @param {unsigned int&} num [out]实际查询到通话记录数量。
     * @param {unsigned int&} totalNum [out]总的通话记录数量。
     * @return {BOOL} 成功返回TRUE,失败返回FALSE。
     */
    NET_SDK_API BOOL CALL_METHOD NET_SDK_GetCallLog(LONG lUserID, const CALL_RECORD_QUERY_PARAM& queryParam, CALL_RECORD* pRecord, const unsigned int maxNum, unsigned int& num, unsigned int& totalNum);
    /**************************************************=====**************************************************/
#ifdef __cplusplus
}
#endif

#endif