/***********************************************************************
** Copyright (C) Tongwei Video Technology Co.,Ltd. All rights reserved.
** Author       : YSW
** Date         : 2010-11-19
** Name         : dvrdvsconfig.h
** Version      : 1.0
** Description  :	描述DVR/DVS相关的一些基本特性
** Modify Record:
1:创建
***********************************************************************/
#ifndef __DVR_DVS_CONFIG_H__
#define __DVR_DVS_CONFIG_H__

#include "dvrdvstypedef.h"

/**************************************************=常量定义 | Constant Definition=***************************************************/
const unsigned int DD_MAX_CAMERA_NUM = 256;										  // 最大摄像头数量。
const unsigned int DD_MAX_CAMERA_NUM_BYTE_LEN = DD_MAX_CAMERA_NUM / 8;			  // 最大摄像头数量字节长度。
const unsigned int DD_MAX_SERIAL_NUMBER_LEN = 64;								  // 最大序列号长度。
const unsigned int DD_MAX_VERSION_BUF_LEN = 64;									  // 最大版本号缓冲区长度。
const unsigned int DD_MAX_NAME_LEN = 64;										  // 最大名称长度。
const unsigned int DD_MAX_NAME_BUF_LEN = (DD_MAX_NAME_LEN * 2) + 4;				  // 最大名称缓冲区长度。
const unsigned int DD_MAX_CAMERA_NAME_LEN = 64;									  // 最大摄像头名称长度。
const unsigned int DD_MAX_CAMERA_NAME_BUF_LEN = (DD_MAX_CAMERA_NAME_LEN * 2) + 4; // 最大摄像头名称缓冲区长度。
const unsigned int DD_MAX_URL_LEN = 256;										  // 最大URL长度。
const unsigned int DD_MAX_URL_BUF_LEN = DD_MAX_URL_LEN + 4;						  // 最大URL缓冲区长度。
const unsigned int DD_MAX_COLOR_CFG_NUM = 3;									  // 最大色彩配置数量。
const unsigned int DD_MAX_TEXT_LEN = 64;										  // 最大文字长度。
const unsigned int DD_MAX_VIDEO_COVER_NUM = 3;									  // 最大视频封面数量。
const unsigned int DD_MAX_USER_NAME_LEN = 64;									  // 最大用户名长度。
const unsigned int DD_MAX_USER_NAME_BUF_LEN = (DD_MAX_USER_NAME_LEN * 2) + 4;	  // 最大用户名缓冲区长度。
const unsigned int DD_MAX_PASSWORD_LEN = 128;									  // 最大密码长度。
const unsigned int DD_MAX_PASSWORD_BUF_LEN = DD_MAX_PASSWORD_LEN + 4;			  // 最大密码缓冲区长度。
const unsigned int DD_MAX_PPPOE_ACCOUNT_LEN = 128;								  // 最大PPPOE账号长度。
const unsigned int DD_MAX_PPPOE_ACCOUNT_BUF_LEN = DD_MAX_PPPOE_ACCOUNT_LEN + 4;	  // 最大PPPOE账号缓冲区长度。
const unsigned int DD_MAX_DDNS_ACCOUNT_LEN = 128;								  // 最大DDNS账号长度。
const unsigned int DD_MAX_DDNS_ACCOUNT_BUF_LEN = DD_MAX_DDNS_ACCOUNT_LEN + 4;	  // 最大DDNS账号缓冲区长度。
const unsigned int DD_MAX_EMAIL_RECEIVE_ADDR_NUM = 3;							  // 最大邮件接收地址数量。
const unsigned int DD_MAX_MOTION_AREA_WIDTH_NUM = 1920 / 16;					  // 最大移动侦测区域宽度数量。
const unsigned int DD_MAX_MOTION_AREA_HIGHT_NUM = (1080 / 16 + 3) & (~3);		  // 最大移动侦测区域高度数量。
const unsigned int DD_MAX_PRESET_NUM = 128;										  // 最大预置点数量。
const unsigned int DD_MAX_ACCOUNT_NUM = 64;										  // 最大账号数量。
const unsigned int DD_MAX_USERGROUP_NUM = 64;									  // 最大用户组数量。
const unsigned int DD_MAX_SUPPORT_RESOLUTION = 7;								  // 最大支持分辨率数量。
const unsigned int DD_MAX_FACE_INFO_GROUPS = 16;								  // 最大支持人脸信息组数量。
const unsigned int DD_MAX_FACE_INFO_IMG = 5;									  // 最大支持人脸信息图片数量。
const unsigned int DD_CONFIG_VERSION = 20101123;								  // 配置版本。
const unsigned int DD_CONFIG_ITEM_FOR_SDK_DEFINE = 0xf000;						  // 这里定义sdk内部使用的命令，使用方式DD_CONFIG_ITEM_FOR_SDK_DEFINE+DD_CONFIG_ITEM_ID，对现有不满足后面的版本需求的消息，内部增加消息字段使之解析成不同结构体。
/**************************************************=结构体定义 | Structure Definition=***************************************************/
// 设备信息：包含的内容，即可用于配置，也可用于查询设备信息。
typedef struct _dd_device_info_
{
	unsigned int iSize;								// 本结构体长度。
	unsigned int deviceID;							// 设备ID(0~255)。
	char deviceNo[DD_MAX_SERIAL_NUMBER_LEN];		// 设备序列号，可能使用字母。
	char deviceName[DD_MAX_NAME_LEN];				// 设备名称（注意考虑双字节字符）。
	char firmwareVersion[DD_MAX_VERSION_BUF_LEN];	// 软件版本号。
	char firmwareBuildDate[DD_MAX_VERSION_BUF_LEN]; // 软件创建日期。
	char hardwareVersion[DD_MAX_VERSION_BUF_LEN];	// 硬件版本。
	char kernelVersion[DD_MAX_VERSION_BUF_LEN];		// 系统内核版本。
	char mcuVersion[DD_MAX_VERSION_BUF_LEN];		// MCU版本。
	unsigned char audioNum;							// 音频数目。
	unsigned char localVideoInNum;					// 本地视频输入通道数目。
	unsigned char netVideoInNum;					// 网络视频输入通道数。
	unsigned char sensorInNum;						// 输入传感器数目。
	unsigned char relayOutNum;						// 输出继电器数目。
	unsigned char rs232Num;							// 232遥感通道数。
	unsigned char rs485Num;							// 485遥感通道数。
	unsigned char networkPortNum;					// 网络端口数目。
	unsigned char diskCtrlNum;						// 硬盘控制数目。
	unsigned char DiskNum;							// 硬盘数目。
	unsigned char vgaNum;							// 显示器数目。
	unsigned char usbNum;							// USB插口数目。
} DD_DEVICE_INFO;
// 基础配置结构体。
typedef struct _dd_basic_config_
{
	unsigned int iSize;					 // 本结构体长度。
	unsigned int videoFormat;			 // 视频制式，取值参考DD_VIDEO_FORMAT。
	unsigned int videoOut;				 // 视频输出设备。
	unsigned int videoOutResolution;	 // 输出分辨率，取值参考DD_VGA_RESOLUTION。
	unsigned int VGARefresh;			 // VGA刷新率。
	unsigned int screensaver;			 // 屏保时间（零表示不开启）。
	unsigned int deviceLanguage;		 // 系统语言。
	unsigned int passwordCheck;			 // 是否开启密码检查。
	unsigned int RecycleRecord;			 // 是否允许覆盖录像。
	unsigned int videoFormatMask;		 // 支持的视频制式掩码（只读），取值为DD_VIDEO_FORMAT定义数据的掩码组合。
	unsigned int videoOutMask;			 // 支持的视频输出设备掩码（只读）。
	unsigned int videoOutResolutionMask; // 支持的视频输出设备分辨率掩码（只读），取值为DD_VGA_RESOLUTION定义数据的掩码组合。
	unsigned int languageMask;			 // 支持的语言掩码（只读）。
} DD_BASIC_CONFIG;
// 时间日期配置结构体。
typedef struct _dd_date_time_config
{
	unsigned int iSize;						// 本结构体长度
	unsigned char dateFormat;				// 日期格式，取值为DD_DATE_MODE
	unsigned char timeFormat;				// 时间格式，12代表12小时制，24代表24小时制
	unsigned char timeZone;					// 时区，取值为DD_TIME_ZOME_NAME
	unsigned char enableNTP;				// 是否开启NTP同步服务
	unsigned short ntpPort;					// NTP端口
	unsigned char daylightSwitch;			// only n9000
	unsigned char recv;						// 预留。
	char ntpServerAddr[DD_MAX_URL_BUF_LEN]; // NTP服务器地址
} DD_DATE_TIME_CONFIG;
// 夏令时配置结构体。
typedef struct _dd_daylight_info_
{
	unsigned char InMonth;		// 第几月进入DST。
	unsigned char InMday;		// 第几日进入DST（日期方式有效）。
	unsigned char OutMonth;		// 第几月出DST。
	unsigned char OutMday;		// 第几日出DST（日期方式有效）。
	unsigned char InWeekIndex;	// 第几周进入DST（周方式有效）。
	unsigned char InWday;		// 星期几进入DST（周方式有效）。
	unsigned char OutWeekIndex; // 第几周出DST（周方式有效）。
	unsigned char OutWday;		// 星期几出DST（周方式有效）。
	unsigned short InYear;		// 进入DST的年份，不定有用，但是放在此，刚好可以对齐结构体，所以保留。
	unsigned short OutYear;		// 出DST的年份，不定有用，但是放在此，刚好可以对齐结构体，所以保留。
	unsigned short enable;		// 是否开启夏令时功能。
	unsigned short type;		// 夏令时设置方式：周或者日期方式。
	unsigned int InSecond;		// 进入DST一天内的秒偏移（0～86399），可转换成时分秒。
	unsigned int OutSecond;		// 出DST一天内的秒偏移（0～86399），可转换成时分秒。
	unsigned int offSet;		// 夏令时的偏移量（0～86399）秒。
} DD_DAYLIGHT_INFO;
// 预览视频组结构体。
typedef struct _dd_live_video_group_
{
	unsigned short holdTime;				  // 停留时间（秒）,零表示无效。
	unsigned short channelNum;				  // 有效通道数目（只读）。
	unsigned int splitMode;					  // 分割模式，取值参考DD_VIEW_SPLIT_MODE。
	unsigned char channel[DD_MAX_CAMERA_NUM]; // 各区域对应的通道编号，数组下标代表通道编号，元素值代表窗体区域编号，0xff表示该通道无效。
} DD_LIVE_VIDEO_GROUP;
// 预览音频组结构体。
typedef struct _dd_live_audio_group_
{
	unsigned short holdTime; // 停留时间（秒）,零表示无效。
	unsigned char volume;	 // 音量（0~100)。
	unsigned char channel;	 // 通道编号。
} DD_LIVE_AUDIO_GROUP;
// 预览显示结构体。
typedef struct _dd_live_display_
{
	unsigned int iSize;								   // 本结构体长度。
	unsigned int showTime;							   // 是否显示系统时间。
	unsigned int showNetwork;						   // 是否显示网络状态。
	unsigned int showHDD;							   // 是否显示硬盘信息。
	unsigned int showUSB;							   // 是否显示移动存储器信息。
	unsigned short alarmInNum;						   // 报警输入数目（只读）。
	unsigned short alarmOutNum;						   // 报警输出数目（只读）。
	unsigned int showAlarmIn;						   // 是否显示报警输入信息。
	unsigned int showAlarmOut;						   // 是否显示报警输出信息。
	unsigned int cameraNum;							   // 有效通道数目（只读）。
	unsigned char showCameraName[DD_MAX_CAMERA_NUM];   // 是否显示通道名称。
	unsigned char showRecordStatus[DD_MAX_CAMERA_NUM]; // 是否显示录像状态。
} DD_LIVE_DISPLAY;
// 通道配置结构体。
typedef struct _dd_channel_config_
{
	unsigned int iSize;					   // 本结构体长度。
	unsigned int hide;					   // 是否隐藏通道。
	char name[DD_MAX_CAMERA_NAME_BUF_LEN]; // 通道名称。
} DD_CHANNEL_CONFIG;
// 视频色彩信息结构体。
typedef struct _dd_video_color_
{
	unsigned int startTime;	  // 此套色彩对应的开始时间（一天内相对时间）。
	unsigned char brightness; // 亮度。
	unsigned char hue;		  // 色度。
	unsigned char saturation; // 饱和度。
	unsigned char contrast;	  // 对比度。
} DD_VIDEO_COLOR;
// 视频色彩方案结构体。
typedef struct _dd_video_color_config_
{
	unsigned int iSize;								 // 本结构体长度。
	unsigned int usedNum;							 // 使用的方案数目，默认为1。
	DD_VIDEO_COLOR videoColor[DD_MAX_COLOR_CFG_NUM]; // 色彩方案。
} DD_VIDEO_COLOR_CONFIG;
// 位置信息结构体。
typedef struct _dd_position_
{
	unsigned short x; // 横坐标。
	unsigned short y; // 纵坐标。
} DD_POSITION;
// 区域信息结构体，x+cx <= 100, y+cy <=100。
typedef struct _dd_area_
{
	unsigned short x;  // 横坐标，取值范围0~99。
	unsigned short y;  // 纵坐标，取值范围0~99。
	unsigned short cx; // 宽度，取值范围1~100。
	unsigned short cy; // 高度，取值范围1~100。
} DD_AREA;
// OSD配置结构体。
typedef struct _dd_video_osd_config_
{
	unsigned int iSize;							 // 本结构体长度。
	unsigned char enableCameraName;				 // 叠加通道名称。
	unsigned char enableTimeStamp;				 // 叠加时间戳。
	unsigned char enableTimeStampWithWeek;		 // 时间戳上加星期。
	unsigned char enableDefineText;				 // 叠加自定义文本。
	DD_POSITION cameraName;						 // 通道名称的位置。
	DD_POSITION timeStamp;						 // 时间戳的位置。
	DD_POSITION defineText;						 // 自定义文本的位置。
	char cameraNameText[DD_MAX_CAMERA_NAME_LEN]; // 叠加通道名。
	char text[DD_MAX_TEXT_LEN];					 // 自定义文本。
	char timeFormat;							 // 时间格式。
	char recv[3];								 // 预留字段。
	struct
	{
		unsigned int enable;		 // 区域覆盖是否有效。
		DD_AREA area;				 // 区域参数。
	} cover[DD_MAX_VIDEO_COVER_NUM]; // 覆盖的区域参数。
} DD_VIDEO_OSD_CONFIG;
// 视频编码配置结构体。
typedef struct _dd_encode_config_
{
	unsigned int iSize;		   // 本结构体长度。
	unsigned short resolution; // 分辨率，取值参考DD_VIDEO_SIZE。
	unsigned short rate;	   // 帧率。
	unsigned short encodeType; // 编码类型，取值参考DD_VIDEO_ENCODE_MODE。
	unsigned short quality;	   // 画质，取值参考DD_IMAGE_QUALITY。
	unsigned short minBitrate; // 码流下限，单位为kbps。
	unsigned short maxBitrate; // 码流上限，单位为kbps。
	unsigned short gop;		   // I帧间隔。
} DD_ENCODE_CONFIG;
// N9000视频编码配置结构体。
typedef struct _dd_encode_config_n9000_
{
	unsigned int iSize;			 // 本结构体长度。
	unsigned int resolution;	 // 分辨率，取值参考DD_VIDEO_SIZE。
	unsigned short rate;		 // 帧率。
	unsigned short encodeType;	 // 编码类型，取值参考DD_VIDEO_ENCODE_MODE。
	unsigned short quality;		 // 画质，取值参考DD_IMAGE_QUALITY。
	unsigned short minBitrate;	 // 码流下限，单位为kbps。
	unsigned short maxBitrate;	 // 码流上限，单位为kbps。
	unsigned short encodeFormat; // 编码264或265，参考DD_VIDEO_ENCODE_FORMAT。
	unsigned short gop;			 // I帧间隔。
} DD_ENCODE_CONFIG_N9000;
// 视频编码配置扩展结构体。
typedef struct _dd_encode_config_ex_
{
	unsigned int iSize;			 // 本结构体长度。
	unsigned int resolution;	 // 分辨率，取值参考DD_VIDEO_SIZE。
	unsigned short rate;		 // 帧率。
	unsigned short encodeType;	 // 编码类型，取值参考DD_VIDEO_ENCODE_MODE。
	unsigned short quality;		 // 画质，取值参考DD_IMAGE_QUALITY。
	unsigned short minBitrate;	 // 码流下限，单位为kbps。
	unsigned short maxBitrate;	 // 码流上限，单位为kbps。
	unsigned short bitrate;		 // 码率。
	unsigned short encodeFormat; // 编码264或265，参考DD_VIDEO_ENCODE_FORMAT。
	unsigned short gop;			 // I帧间隔。
	unsigned short minGop;		 // I帧间隔最小值。
	unsigned short maxGop;		 // I帧间隔最大值。
	char recv[8];				 // 保留字节。
} DD_ENCODE_CONFIG_EX;
// N9000视频编码配置扩展结构体。
typedef struct _dd_encode_config_n9000_ex_
{
	unsigned int iSize;				 // 本结构体长度。
	unsigned int resolution;		 // 分辨率，取值参考DD_VIDEO_SIZE。
	unsigned short rate;			 // 帧率。
	unsigned short encodeType;		 // 编码类型，取值参考DD_VIDEO_ENCODE_MODE。
	unsigned short quality;			 // 画质，取值参考DD_IMAGE_QUALITY。
	unsigned short minBitrate;		 // 码流下限。
	unsigned short maxBitrate;		 // 码流上限。
	unsigned short bitrateRange[16]; // 支持的码率项。
} DD_ENCODE_CONFIG_N9000_Ex;
// 设备支持的编码参数结构体。
typedef struct _dd_encode_config_support_
{
	DD_ENCODE_CONFIG encodeConfig[DD_MAX_SUPPORT_RESOLUTION]; // 视频编码配置信息。
	unsigned int num;										  // 设备实际支持的编码配置个数。
} DD_ENCODE_CONFIG_SUPPORT;
// 录像配置结构体。
typedef struct _dd_record_config_
{
	unsigned int iSize;				// 本结构体长度。
	unsigned char bOnlyVideo;		// 录制视频（仅视频）。
	unsigned char bWithAudio;		// 录制音频（基于录制视频的基础上）。
	unsigned char bindAudioChannel; // 对应的音频通道（不一定和视频通道编号一致）。
	unsigned char bRedundancy;		// 是否冗余录制。
	unsigned short preAlarmTime;	// 警前录像时间。
	unsigned short postAlarmTime;	// 警后录像时间。
	unsigned short expired;			// 录像过期时间。
	unsigned short recv;			// 保留字节。
} DD_RECORD_CONFIG;

// 此结构体为（只读）内容，用于查询设备支持参数。
typedef struct _dd_record_config_mask_
{
	unsigned int iSize;				 // 本结构体长度。
	unsigned char bindAudioChannel;	 // 是否支持视音频通道绑定。
	unsigned char bRedundancy;		 // 是否支持冗余录制。
	unsigned char recv1;			 // 保留字节。
	unsigned char recv2;			 // 保留字节。
	unsigned short minPreAlarmTime;	 // 最小警前录像时间。
	unsigned short maxPreAlarmTime;	 // 最大警前录像时间。
	unsigned short minPostAlarmTime; // 最小警后录像时间。
	unsigned short maxPostAlarmTime; // 最大警后录像时间。
	unsigned short minExpired;		 // 最小录像数据过期时间。
	unsigned short maxExpired;		 // 最大录像数据过期时间。
} DD_RECORD_CONFIG_MASK;

// 日排程结构体。
typedef struct _dd_date_schedule_
{
	unsigned long long hour[24]; // 日排程结构，24代表24小时，unsigned long long的每一位代表每一分钟的状态。
} DD_DATE_SCHEDULE;

// 周排程结构体。
typedef struct _dd_week_schedule_
{
	DD_DATE_SCHEDULE week[7]; // 周排程结构，7表示每周7天的排程。
} DD_WEEK_SCHEDULE;
// 网络IP配置结构体。
typedef struct _dd_network_ip_config_
{
	unsigned int iSize;							// 本结构体长度。
	unsigned int useDHCP;						// 是否使用动态网络地址。
	unsigned int IP;							// 网络地址。
	unsigned int subnetMask;					// 子网掩码。
	unsigned int gateway;						// 网关。
	unsigned int preferredDNS;					// 主网络域名服务器地址。
	unsigned int alternateDNS;					// 从网络域名服务器地址。
	unsigned int usePPPoE;						// 是否使用PPPoE。
	char account[DD_MAX_PPPOE_ACCOUNT_BUF_LEN]; // PPPoE的帐号。
	char password[DD_MAX_PASSWORD_BUF_LEN];		// PPPoE的密码。
} DD_NETWORK_IP_CONFIG;
// 网络高级配置结构体。
typedef struct _dd_network_advance_config_
{
	unsigned int iSize;				 // 本结构体长度。
	unsigned char bMessagePort;		 // 是否支持消息端口（只读）。
	unsigned char bAlarmPort;		 // 是否支持报警端口（只读）。
	unsigned char bMultiCastIP;		 // 是否支持多播地址（只读）。
	unsigned char bMTUByteNum;		 // 是否支持MTU字节数（只读）。
	unsigned short httpPort;		 // HTTP端口。
	unsigned short datePort;		 // 数据端口。
	unsigned short messagePort;		 // 消息命令端口。
	unsigned short alarmPort;		 // 报警端口。
	unsigned short maxOnlineUserNum; // 支持的最大在线用户数目（只读）。
	unsigned short OnlineUserNum;	 // 在线用户数目。
	unsigned int multiCastIP;		 // 多播地址。
	unsigned int mtuByteNum;		 // MTU字节数。
} DD_NETWORK_ADVANCE_CONFIG;
// DDNS配置结构体。
typedef struct _dd_ddns_config_
{
	unsigned int iSize;							// 本结构体长度。
	unsigned short enable;						// 是否启用DDNS。
	unsigned short interval;					// 上报更新周期。
	unsigned int useDDNSServer;					// 使用的DDNS服务器类型或者地址。
	unsigned int userHostDomain;				// 是否服务器主机域名。
	char userName[DD_MAX_DDNS_ACCOUNT_BUF_LEN]; // DDNS帐号。
	char password[DD_MAX_PASSWORD_BUF_LEN];		// DDNS密码。
	char hostDomain[DD_MAX_URL_BUF_LEN];		// 服务器主机域名（对应某个协议，可以指定服务器）。
} DD_DDNS_CONFIG;
// DDNS服务器信息结构体。
typedef struct _dd_ddns_server_info
{
	unsigned char DDNSID;		   // 对应的服务器ID   ID大于0对应的服务器名称才有效。
	unsigned char supportproperty; // 支持的除用户名密码外的其它属性的MASK，NCFG_ENUM_DDNS_SUPPORT_PROPERTY。
	unsigned char noused[2];	   // 未启用的DDNS服务器。
	char DDNSServerName[64];	   // DDNS服务器的地址。
} DD_DDNS_SERVER_INFO;
// SMTP配置结构体。
typedef struct _dd_smtp_config_
{
	unsigned int iSize;														// 本结构体长度。
	unsigned short port;													// 邮件服务端口。
	unsigned short enableSSL;												// 是否启用SSL检查。
	char server[DD_MAX_URL_BUF_LEN];										// 发送服务器地址。
	char sendAddress[DD_MAX_URL_BUF_LEN];									// 发送邮件地址。
	char password[DD_MAX_PASSWORD_BUF_LEN];									// 帐号密码。
	unsigned int enableRecvAddrNum;											// 可用的接收地址数目（只读）。
	char receiveAddress[DD_MAX_EMAIL_RECEIVE_ADDR_NUM][DD_MAX_URL_BUF_LEN]; // 接收地址列表。
} DD_SMTP_CONFIG;
// 被动接收DVR注册结构体。
typedef struct _dd_auto_report_
{
	unsigned int bUse;	 // 是否启用自动上报注册功能。
	char host[256];		 // 注册的平台服务器地址。
	unsigned int dwPort; // 注册的平台服务器端口。
	unsigned int ID;	 // 分配的注册ID。
} DD_AUTO_REPORT;
// 账户配置结构体。
typedef struct _dd_account_config_
{
	unsigned int iSize;											 // 本结构体长度。
	unsigned int enable;										 // 是否启用该帐号。
	unsigned int bindMAC;										 // 是否绑定物理地址。
	unsigned int group;											 // 所属群组，取值参考DD_USER_GROUP。
	char MAC[8];												 // 被绑定的物理地址。
	char name[DD_MAX_USER_NAME_BUF_LEN];						 // 用户名称。
	char password[DD_MAX_PASSWORD_BUF_LEN];						 // 帐号密码。
	unsigned char logSearch;									 // 日志搜索权限。
	unsigned char systemSetup;									 // 系统配置。
	unsigned char fileManagement;								 // 文件管理。
	unsigned char diskManagement;								 // 磁盘管理。
	unsigned char remoteLogin;									 // 远程登入。
	unsigned char twoWayAudio;									 // 语音对讲。
	unsigned char systemMaintain;								 // 系统维护。
	unsigned char OnlineUserManagement;							 // 在线用户管理。
	unsigned char shutdown;										 // 关机或者重启。
	unsigned char alarmOutCtrl;									 // 报警输出控制。
	unsigned char netAlarm;										 // 网络报警。
	unsigned char netSerialCtrl;								 // 网络串口控制。
	unsigned char authLive;										 // 现场预览。
	unsigned char authRecord;									 // 本地录像。
	unsigned char authPlayback;									 // 本地检索回放。
	unsigned char authBackup;									 // 本地备份。
	unsigned char authPTZ;										 // 本地云台。
	unsigned char netAuthView;									 // 现场控制。
	unsigned char netauthRecord;								 // 远程录像。
	unsigned char netauthPlayback;								 // 远程现场回放。
	unsigned char netauthBackup;								 // 远程备份。
	unsigned char netauthPTZ;									 // 远程云台。
	unsigned char recv[2];										 // 保留字节。
	unsigned char authLiveCH[DD_MAX_CAMERA_NUM_BYTE_LEN];		 // 现场预览通道。
	unsigned char authRecordCH[DD_MAX_CAMERA_NUM_BYTE_LEN];		 // 本地手动录像。
	unsigned char authPlaybackCH[DD_MAX_CAMERA_NUM_BYTE_LEN];	 // 本地检索及回放。
	unsigned char authBackupCH[DD_MAX_CAMERA_NUM_BYTE_LEN];		 // 本地备份。
	unsigned char authPTZCH[DD_MAX_CAMERA_NUM_BYTE_LEN];		 // 本地云台控制。
	unsigned char netAuthViewCH[DD_MAX_CAMERA_NUM_BYTE_LEN];	 // 远程现场预览。
	unsigned char netAuthRecordCH[DD_MAX_CAMERA_NUM_BYTE_LEN];	 // 远程手动录像。
	unsigned char netAuthPlaybackCH[DD_MAX_CAMERA_NUM_BYTE_LEN]; // 远程回放。
	unsigned char netAuthBackupCH[DD_MAX_CAMERA_NUM_BYTE_LEN];	 // 远程备份。
	unsigned char netAuthPTZCH[DD_MAX_CAMERA_NUM_BYTE_LEN];		 // 远程云台控制。
} DD_ACCOUNT_CONFIG;
// 触发报警输出结构体。
typedef struct _dd_trigger_alarm_out_
{
	unsigned char toBuzzer;				 // 触发蜂鸣器报警。
	unsigned char ShowFullScreen;		 // 触发大画面报警（通道号，0xff为不触发）。
	unsigned char sendEmail;			 // 发送邮件。
	unsigned char toUploadToAlarmCentre; // 上传到报警中心。
	unsigned int toAlarmOut;			 // 报警输出（比特位对应输出设备）。
} DD_TRIGGER_ALARM_OUT;
// 触发录像结构体。
typedef struct _dd_trigger_record_
{
	unsigned char snapCH[DD_MAX_CAMERA_NUM_BYTE_LEN];	// 触发抓图。
	unsigned char recordCH[DD_MAX_CAMERA_NUM_BYTE_LEN]; // 触发录像。
} DD_TRIGGER_RECORD;
// 触发云台结构体。
typedef struct _dd_trigger_ptz_
{
	unsigned char toPTZType; // 联动类型（预置点、巡航线、轨迹）DD_PTZ_TYPE。
	unsigned char toIndex;	 // 联动的（预置点、巡航线、轨迹）编号。
	unsigned char backIndex; // 联动的返回（预置点、巡航线、轨迹）编号。
	unsigned char recv;		 // 保留字节。
} DD_TRIGGER_PTZ;
// 传感器配置结构体。
typedef struct _dd_sensor_config_
{
	unsigned int iSize;				// 本结构体长度。
	unsigned char enable;			// 是否启用侦测。
	unsigned char bNO;				// 设备类型：常开或者常闭。
	unsigned short holdTime;		// 延迟时间。
	char name[DD_MAX_NAME_BUF_LEN]; // 设备名称。
} DD_SENSOR_CONFIG;
// 移动区域结构体。
typedef struct _dd_motion_area_
{
	unsigned int sensitivity;														// 灵敏度（0～7），数字越大灵敏度越高。
	unsigned short widthNum;														// 区域的横向栅格数目。
	unsigned short heightNum;														// 区域的纵向栅格数目。
	unsigned char area[DD_MAX_MOTION_AREA_HIGHT_NUM][DD_MAX_MOTION_AREA_WIDTH_NUM]; // 区域的栅格掩码数据，兼容1920x1080，每块8X8大小。
} DD_MOTION_AREA;
// 移动配置结构体。
typedef struct _dd_motion_config_
{
	unsigned int iSize;		 // 本结构体长度。
	unsigned char enable;	 // 是否启用移动侦测。
	unsigned char recv;		 // 保留字节。
	unsigned short holdTime; // 延迟时间。
	DD_MOTION_AREA area;	 // 区域设置。
} DD_MOTION_CONFIG;
// 蜂鸣器配置结构体。
typedef struct _dd_buzzer_config_
{
	unsigned char enable;	 // 蜂鸣器启用开关。
	unsigned char recv;		 // 保留字节。
	unsigned short holdTime; // 延迟时间。
} DD_BUZZER_CONFIG;
// 延迟配置结构体。
typedef struct _dd_relay_config_
{
	unsigned char enable;			// 报警输出设备启用开关。
	unsigned char recv;				// 保留字节。
	unsigned short holdTime;		// 延迟时间。
	char name[DD_MAX_NAME_BUF_LEN]; // 设备名称。
} DD_RELAY_CONFIG;
// 序列配置结构体。
typedef struct _dd_serial_config_
{
	unsigned int baudRate;		  // 波特率。
	unsigned int dataBit;		  // 数据位。
	unsigned int stopBit;		  // 停止位。
	unsigned int parity;		  // 奇偶校验位。
	unsigned int dataFlowControl; // 数据流控制。
} DD_SERIAL_CONFIG;
// 云台配置结构体。
typedef struct _dd_ptz_config_
{
	unsigned int iSize;		 // 本结构体长度。
	unsigned char enable;	 // 是否启用云台功能。
	unsigned char address;	 // 地址。
	unsigned char recv1;	 // 保留字节。
	unsigned char recv2;	 // 保留字节。
	unsigned int protocol;	 // 协议。
	DD_SERIAL_CONFIG serial; // 串口。
} DD_PTZ_CONFIG;
// 云台协议信息结构体。
typedef struct _dd_ptz_protocol_info
{
	unsigned int protocolID;	   // 对应的协议类型ID。
	unsigned int protocolProperty; // 支持的除ID、波特率之外的其它属性的MASK,比如是否支持轨迹等特殊属性。
	char ProtocolName[64];		   // 协议名称。
} DD_PTZ_PROTOCOL_INFO;
// 云台预置点配置结构体。
typedef struct _dd_ptz_preset_config_
{
	unsigned int iSize;							   // 本结构体长度。
	unsigned char enablePreset[DD_MAX_PRESET_NUM]; // 预置点掩码。
} DD_PTZ_PRESET_CONFIG;

// 配置头信息。
typedef struct _dd_config_item_head_
{
	unsigned short itemID; // ID。
	unsigned short num;	   // 元素数目，比如多少个通道，每个通道对应一个元素。
	unsigned short subLen; // 每个元素的长度。
	unsigned short recv;   // 保留字节。
	unsigned int len;	   // 数据总长度。
} DD_CONFIG_ITEM_HEAD;
// 配置块头信息。
typedef struct _dd_config_block_head_
{
	unsigned int biSize;	// 本结构体长度。
	unsigned int ItemNum;	// 元素数目。
	unsigned int netcfgver; // 当前定义的版本号，设备端固定传输DD_CONFIG_VERSION，客户端根据需要动态判断。
} DD_CONFIG_BLOCK_HEAD;
// 配置头信息扩展结构体·。
typedef struct _dd_config_item_head_ex_
{
	DD_CONFIG_ITEM_HEAD item_head; // 配置头信息。
	unsigned int start_pos;		   // 文件中偏移。
} DD_CONFIG_ITEM_HEAD_EX;
// 报警状态信息。
typedef struct _alarm_status
{
	unsigned int iSize;		// 本结构体长度。
	int chanl;				// 报警通道，跟通道无关的报警是-1， 跟通道相关的是通道，io之类的报警是个数。
	unsigned int alarmType; // 报警事件 NET_SDK_N9000_ALARM_TYPE。
} DD_ALARM_STATUS_INFO;
// 报警状态信息扩展结构体。
typedef struct _alarm_status_ex
{
	unsigned int iSize;		// 本结构体长度。
	int index;				// 报警通道，跟通道无关的报警是-1， 跟通道相关的是通道，io之类的报警是个数。
	unsigned int alarmType; // 报警事件类型，NET_SDK_N9000_ALARM_TYPE_RAID_SUBHEALTH：阵列亚健康 NET_SDK_N9000_ALARM_TYPE_RAID_UNAVAILABLE：阵列不可用。
	char alarmNode[32];		// 报警节点。
	char recv[32];			// 保留字节
} DD_ALARM_STATUS_INFO_Ex;
// 注册上级平台，N9000支持国标和平台软件两种平台，ipc可忽略国标。
typedef struct _network_platform
{
	unsigned int CurrentPlat; // 当前平台，默认为1，表示平台软件，2表示国标。
	unsigned int Switcher;	  // 平台软件，1表示启用，0表示未启用。
	unsigned int Port;		  // 平台软件，端口。
	unsigned int ReportId;	  // 平台软件，设备ID。
	char szAddress[16];		  // 平台软件，ip地址。
	unsigned int SwitchGB;	  // 国标，1表示启用，0表示未启用。
	unsigned int PortGB;	  // 国标，端口。
	unsigned int uLocalPort;  // 国标，本地端口。
	char szRelm[16];		  // 国标，sip服务器域。
	char szAddressGB[16];	  // 国标，地址。
	char szUserName[16];	  // 国标，用户名。
	char szPassword[16];	  // 国标，密码。
	char szDeviceIdGB[32];	  // 国标，设备ID。
	char szServerIdGB[32];	  // 国标，sip服务器ID。
} DD_NETWORK_PLATFORM;
// 人脸比对配置。
typedef struct _dd_smart_vfd_config_
{
	unsigned int iSize;						// 本结构体长度。
	unsigned char enableFaceDetect;			// 是否开启人脸检测。
	unsigned char enableSaveFacePicture;	// 是否保存人脸图片。
	unsigned short enableSaveSourcePicture; // 是否保存人脸检测源图片。
	unsigned int holdTime;					// 持续时间。
	DD_POSITION startPoint;					// 矩形的左上点坐标信息。
	DD_POSITION endPoint;					// 矩形的右下点坐标信息。
	unsigned int pushModeType;				// 抓拍模式，0：自动模式，不会重复抓拍， 1：以固定时间间隔进行抓拍的模式。
	unsigned int intervalTime;				// 抓拍的间隔周期，单位秒，仅在抓拍模式为1的情况下有效。
} DD_SMART_VFD_CONFIG;
/**************************************************=枚举定义 | Enumeration Definition=***************************************************/
// 配置命令类型，配合NET_SDK_GetDVRConfig使用。
typedef enum dd_config_item_id
{
	DD_CONFIG_ITEM_SYSTEM_BASE = 0x0100, // 命令开始标志。
	DD_CONFIG_ITEM_DEVICE_INFO,			 // lpOutBuffer保存的数据为DD_DEVICE_INFO。
	DD_CONFIG_ITEM_SYSTEM_BASIC,		 // lpOutBuffer保存的数据为DD_BASIC_CONFIG。
	DD_CONFIG_ITEM_DATE_TIME,			 // lpOutBuffer保存的数据为DD_DATE_TIME_CONFIG。
	DD_CONFIG_ITEM_DAYLIGHT_INFO,		 // 夏令时配置（N9000不支持），lpOutBuffer保存的数据为DD_DAYLIGHT_INFO。
	DD_CONFIG_ITEM_SYSTEM_END,			 // 命令结束标志。

	DD_CONFIG_ITEM_LIVE_BASE = 0x0200, // 命令开始标志。
	DD_CONFIG_ITEM_LIVE_MAIN_CAMERA,   // （N9000不支持），lpOutBuffer保存的数据为DD_LIVE_VIDEO_GROUP * VIDEO_INPUT_NUM。
	DD_CONFIG_ITEM_LIVE_SPOT_CAMERA,   // （N9000不支持），lpOutBuffer保存的数据为DD_LIVE_VIDEO_GROUP * VIDEO_INPUT_NUM。
	DD_CONFIG_ITEM_LIVE_AUDIO,		   // （N9000不支持），lpOutBuffer保存的数据为DD_LIVE_AUDIO_GROUP * AUDIO_INPUT_NUM。
	DD_CONFIG_ITEM_LIVE_DISPLAY,	   // （N9000不支持），lpOutBuffer保存的数据为DD_LIVE_DISPLAY。
	DD_CONFIG_ITEM_LIVE_END,		   // 命令结束标志。

	DD_CONFIG_ITEM_CHNN_BASE = 0x0300, // 命令开始标志。
	DD_CONFIG_ITEM_CHNN_CONFIG,		   // lpOutBuffer保存的数据为DD_CHANNEL_CONFIG * VIDEO_INPUT_NUM。
	DD_CONFIG_ITEM_VIDEO_COLOR,		   // lpOutBuffer保存的数据为DD_VIDEO_COLOR_CONFIG * VIDEO_INPUT_NUM。
	DD_CONFIG_ITEM_VIDEO_OSD,		   // lpOutBuffer保存的数据为DD_VIDEO_OSD_CONFIG * VIDEO_INPUT_NUM。
	DD_CONFIG_ITEM_CHNN_END,		   // 命令结束标志。

	DD_CONFIG_ITEM_ENCODE_BASE = 0x0400, // 命令开始标志。
	DD_CONFIG_ITEM_ENCODE_MASK_MAJOR,	 // lpOutBuffer保存的数据为DD_ENCODE_CONFIG_SUPPORT。
	DD_CONFIG_ITEM_ENCODE_MASK_MINOR,	 // lpOutBuffer保存的数据为DD_ENCODE_CONFIG_SUPPORT。
	DD_CONFIG_ITEM_ENCODE_SCHEDULE,		 // lpOutBuffer保存的数据为DD_ENCODE_CONFIG * VIDEO_INPUT_NUM。
	DD_CONFIG_ITEM_ENCODE_ALARM,		 // lpOutBuffer保存的数据为DD_ENCODE_CONFIG * VIDEO_INPUT_NUM。
	DD_CONFIG_ITEM_ENCODE_NETWORK,		 // lpOutBuffer保存的数据为DD_ENCODE_CONFIG * VIDEO_INPUT_NUM。
	DD_CONFIG_ITEM_ENCODE_SCHEDULE_EX,	 // lpOutBuffer保存的数据为DD_ENCODE_CONFIG_EX * VIDEO_INPUT_NUM。
	DD_CONFIG_ITEM_ENCODE_NETWORK_EX,	 // lpOutBuffer保存的数据为DD_ENCODE_CONFIG_EX * VIDEO_INPUT_NUM。
	DD_CONFIG_ITEM_ENCODE_END,			 // 命令结束标志。

	DD_CONFIG_ITEM_RECORD_BASE = 0x0500,	 // 命令开始标志。
	DD_CONFIG_ITEM_RECORD_MASK,				 //（N9000不支持），lpOutBuffer保存的数据为DD_RECORD_CONFIG_MASK。
	DD_CONFIG_ITEM_RECORD_SETUP,			 //（N9000不支持），lpOutBuffer保存的数据为DD_RECORD_CONFIG * VIDEO_INPUT_NUM。
	DD_CONFIG_ITEM_RECORD_SCHEDULE_SCHEDULE, //（N9000不支持），lpOutBuffer保存的数据为DD_WEEK_SCHEDULE * VIDEO_INPUT_NUM。
	DD_CONFIG_ITEM_RECORD_SCHEDULE_MOTION,	 //（N9000不支持），lpOutBuffer保存的数据为DD_WEEK_SCHEDULE * VIDEO_INPUT_NUM。
	DD_CONFIG_ITEM_RECORD_SCHEDULE_SENSOR,	 //（N9000不支持），lpOutBuffer保存的数据为DD_WEEK_SCHEDULE * VIDEO_INPUT_NUM。
	DD_CONFIG_ITEM_RECORD_END,				 // 命令结束标志。

	DD_CONFIG_ITEM_NETWORK_BASE = 0x0600, // 命令开始标志。
	DD_CONFIG_ITEM_NETWORK_IP,			  // lpOutBuffer保存的数据为DD_NETWORK_IP_CONFIG, 仅支持获取设备本身IP，不支持获取设备下的通道设备的IP, 即：NET_SDK_GetDVRConfig的lChannel参数无效。
	DD_CONFIG_ITEM_NETWORK_ADVANCE,		  // lpOutBuffer保存的数据为DD_NETWORK_ADVANCE_CONFIG。
	DD_CONFIG_ITEM_NETWORK_DDNS,		  // lpOutBuffer保存的数据为DD_DDNS_CONFIG。
	DD_CONFIG_ITEM_DDNS_SERVER_INFO,	  // lpOutBuffer保存的数据为DD_DDNS_SERVER_INFO。
	DD_CONFIG_ITEM_NETWORK_SMTP,		  // lpOutBuffer保存的数据为DD_SMTP_CONFIG。

	DD_CONFIG_ITEM_AUTO_REPORT,		 // lpOutBuffer保存的数据为DD_AUTO_REPORT。
	DD_CONFIG_ITEM_NETWORK_PLATFORM, // 平台ip设置。
	DD_CONFIG_ITEM_NETWORK_END,		 // 命令结束标志。

	DD_CONFIG_ITEM_ACCOUNT_BASE = 0x0700, // 命令开始标志。
	DD_CONFIG_ITEM_ACCOUNT,				  // lpOutBuffer保存的数据为DD_ACCOUNT_CONFIG * MAX_USER_NUM。
	DD_CONFIG_ITEM_ACCOUNT_END,			  // 命令结束标志。

	DD_CONFIG_ITEM_SENSOR_BASE = 0x0800, // 命令开始标志。
	DD_CONFIG_ITEM_SENSOR_SETUP,		 // lpOutBuffer保存的数据为DD_SENSOR_CONFIG * SENSOR_INPUT_NUM。
	DD_CONFIG_ITEM_SENSOR_SCHEDULE,		 // lpOutBuffer保存的数据为DD_WEEK_SCHEDULE * SENSOR_INPUT_NUM。
	DD_CONFIG_ITEM_SENSOR_ALARM_OUT,	 // lpOutBuffer保存的数据为DD_TRIGGER_ALARM_OUT * SENSOR_INPUT_NUM。
	DD_CONFIG_ITEM_SENSOR_TO_RECORD,	 // lpOutBuffer保存的数据为DD_TRIGGER_RECORD * SENSOR_INPUT_NUM。
	DD_CONFIG_ITEM_SENSOR_TO_PTZ,		 // lpOutBuffer保存的数据为(DD_TRIGGER_PTZ * VIDEO_INPUT_NUM) * SENSOR_INPUT_NUM。
	DD_CONFIG_ITEM_SENSOR_END,			 // 命令结束标志。

	DD_CONFIG_ITEM_MOTION_BASE = 0x0900, // 命令开始标志。
	DD_CONFIG_ITEM_MOTION_SETUP,		 // lpOutBuffer保存的数据为DD_MOTION_CONFIG * VIDEO_INPUT_NUM。
	DD_CONFIG_ITEM_MOTION_SCHEDULE,		 // lpOutBuffer保存的数据为DD_WEEK_SCHEDULE * VIDEO_INPUT_NUM。
	DD_CONFIG_ITEM_MOTION_ALARM_OUT,	 // lpOutBuffer保存的数据为DD_TRIGGER_ALARM_OUT * VIDEO_INPUT_NUM。
	DD_CONFIG_ITEM_MOTION_TO_RECORD,	 // lpOutBuffer保存的数据为DD_TRIGGER_RECORD * VIDEO_INPUT_NUM。
	DD_CONFIG_ITEM_MOTION_TO_PTZ,		 // lpOutBuffer保存的数据为(DD_TRIGGER_PTZ * VIDEO_INPUT_NUM) * VIDEO_INPUT_NUM。
	DD_CONFIG_ITEM_MOTION_END,			 // 命令结束标志。

	DD_CONFIG_ITEM_SHELTER_BASE = 0x0a00, // 命令开始标志。
	DD_CONFIG_ITEM_SHELTER_SETUP,		  // lpOutBuffer保存的数据为DD_MOTION_CONFIG * VIDEO_INPUT_NUM。
	DD_CONFIG_ITEM_SHELTER_SCHEDULE,	  // lpOutBuffer保存的数据为DD_WEEK_SCHEDULE * VIDEO_INPUT_NUM。
	DD_CONFIG_ITEM_SHELTER_ALARM_OUT,	  // lpOutBuffer保存的数据为DD_TRIGGER_ALARM_OUT * VIDEO_INPUT_NUM。
	DD_CONFIG_ITEM_SHELTER_TO_RECORD,	  // lpOutBuffer保存的数据为DD_TRIGGER_RECORD * VIDEO_INPUT_NUM。
	DD_CONFIG_ITEM_SHELTER_TO_PTZ,		  // lpOutBuffer保存的数据为(DD_TRIGGER_PTZ * VIDEO_INPUT_NUM) * VIDEO_INPUT_NUM。
	DD_CONFIG_ITEM_SHELTER_END,			  // 命令结束标志。

	DD_CONFIG_ITEM_VLOSS_BASE = 0x0b00, // 命令开始标志。
	DD_CONFIG_ITEM_VLOSS_SCHEDULE,		// lpOutBuffer保存的数据为DD_WEEK_SCHEDULE * VIDEO_INPUT_NUM。
	DD_CONFIG_ITEM_VLOSS_ALARM_OUT,		// lpOutBuffer保存的数据为DD_TRIGGER_ALARM_OUT * VIDEO_INPUT_NUM。
	DD_CONFIG_ITEM_VLOSS_TO_RECORD,		// lpOutBuffer保存的数据为DD_TRIGGER_RECORD * VIDEO_INPUT_NUM。
	DD_CONFIG_ITEM_VLOSS_TO_PTZ,		// lpOutBuffer保存的数据为(DD_TRIGGER_PTZ * VIDEO_INPUT_NUM) * VIDEO_INPUT_NUM。
	DD_CONFIG_ITEM_VLOSS_END,			// 命令结束标志。

	DD_CONFIG_ITEM_ALARM_OUT_BASE = 0x0c00, // 命令开始标志。
	DD_CONFIG_ITEM_RELAY_SETUP,				// lpOutBuffer保存的数据为DD_RELAY_CONFIG * RELAY_NUM。
	DD_CONFIG_ITEM_RELAY_SCHEDULE,			// lpOutBuffer保存的数据为DD_WEEK_SCHEDULE * RELAY_NUM。
	DD_CONFIG_ITEM_BUZZER_SETUP,			// lpOutBuffer保存的数据为DD_BUZZER_CONFIG。
	DD_CONFIG_ITEM_BUZZER_SCHEDULE,			// lpOutBuffer保存的数据为DD_WEEK_SCHEDULE。
	DD_CONFIG_ITEM_ALARM_OUT_END,			// 命令结束标志。

	DD_CONFIG_ITEM_PTZ_BASE = 0x0d00, // 命令开始标志。
	DD_CONFIG_ITEM_PTZ_SETUP,		  // lpOutBuffer保存的数据为DD_PTZ_CONFIG * VIDEO_INPUT_NUM。
	DD_CONFIG_ITEM_PTZ_PRESET,		  // lpOutBuffer保存的数据为DD_PTZ_PRESET_CONFIG * VIDEO_INPUT_NUM。
	DD_CONFIG_ITEM_PTZ_PROTOCOL_INFO, // lpOutBuffer保存的数据为DD_PTZ_PROTOCOL_INFO。
	DD_CONFIG_ITEM_PTZ_END,			  // 命令结束标志。

	DD_DECODER_CONFIG_ITEM_BASE = 0x0e00, // 命令开始标志。
	DD_DECODER_CONFIG_DEVICE_INFO,		  // 暂时未使用。
	DD_DECODER_CONFIG_NETWORK_INFO,		  // 暂时未使用。
	DD_DECODER_CONFIG_NTP_INFO,			  // 暂时未使用。
	DD_DECODER_CONFIG_DDNS_INFO,		  // 暂时未使用。
	DD_DECODER_CONFIG_SENSOR_SETUP,		  // 暂时未使用。
	DD_DECODER_CONFIG_SENSOR_SCHEDULE,	  // 暂时未使用。
	DD_DECODER_CONFIG_OTHER_ALARMOUT,	  // 暂时未使用。

	DD_ITEM_ALARM_STATUS = 0x0f00, // 当前报警状态，仅N9000，lpOutBuffer保存的数据为DD_ALARM_STATUS_INFO * NUM。

	DD_CONFIG_ITEM_SMART_BASE = 0x1000, // 命令开始标志。
	DD_CONFIG_ITEM_SMART_VFD,			// 人脸侦测，lpOutBuffer保存的数据为DD_SMART_VFD_CONFIG * VIDEO_INPUT_NUM。

	DD_CONFIG_ITEM_END // 命令结束标志。
} DD_CONFIG_ITEM_ID;
/**************************************************=====**************************************************/
#endif //__DVR_DVS_CONFIG_H__
