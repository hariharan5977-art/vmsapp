using System.Windows.Forms;

namespace Demo
{
    partial class Live_Dialog
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Live_Dialog));
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabControl4 = new System.Windows.Forms.TabControl();
            this.tabPage17 = new System.Windows.Forms.TabPage();
            this.btnDrawRect = new System.Windows.Forms.Button();
            this.btnShowRule = new System.Windows.Forms.Button();
            this.groupBox_RTSP = new System.Windows.Forms.GroupBox();
            this.btn_RtspUrl = new System.Windows.Forms.Button();
            this.textBox_Rtsp = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.labelTitleName = new System.Windows.Forms.Label();
            this.textBox_Title = new System.Windows.Forms.TextBox();
            this.btn_OsdTime = new System.Windows.Forms.Button();
            this.btn_OsdChlName = new System.Windows.Forms.Button();
            this.btn_OsdTitle = new System.Windows.Forms.Button();
            this.button12 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.btn_ManualRecord = new System.Windows.Forms.Button();
            this.btn_MakeIFrame = new System.Windows.Forms.Button();
            this.btn_Color_Save = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.tkbar_Contrast = new System.Windows.Forms.TrackBar();
            this.label5 = new System.Windows.Forms.Label();
            this.tkbar_Hue = new System.Windows.Forms.TrackBar();
            this.btn_Color_Default = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.tkbar_Saturation = new System.Windows.Forms.TrackBar();
            this.label2 = new System.Windows.Forms.Label();
            this.tkbar_Brightness = new System.Windows.Forms.TrackBar();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_LiveSave = new System.Windows.Forms.Button();
            this.btn_Capture = new System.Windows.Forms.Button();
            this.btn_Live = new System.Windows.Forms.Button();
            this.tkbar_Volume = new System.Windows.Forms.TrackBar();
            this.btn_DeviceSnap = new System.Windows.Forms.Button();
            this.cmb_StreamType = new System.Windows.Forms.ComboBox();
            this.tabPage18 = new System.Windows.Forms.TabPage();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btn_Iris_Open = new System.Windows.Forms.Button();
            this.btn_Iris_Close = new System.Windows.Forms.Button();
            this.label15 = new System.Windows.Forms.Label();
            this.btn_PTZ_3D_Ctrl = new System.Windows.Forms.Button();
            this.btn_Cruise = new System.Windows.Forms.Button();
            this.btn_Cruise_Setup = new System.Windows.Forms.Button();
            this.label14 = new System.Windows.Forms.Label();
            this.cmb_Cruise = new System.Windows.Forms.ComboBox();
            this.btn_Track = new System.Windows.Forms.Button();
            this.label13 = new System.Windows.Forms.Label();
            this.btn_Track_Record = new System.Windows.Forms.Button();
            this.btn_Preset_Del = new System.Windows.Forms.Button();
            this.btn_Preset_Go = new System.Windows.Forms.Button();
            this.btn_Preset_Set = new System.Windows.Forms.Button();
            this.label12 = new System.Windows.Forms.Label();
            this.cmb_Preset = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.btn_AutoScan = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.btn_AutoScan2 = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.btn_Out = new System.Windows.Forms.Button();
            this.btn_In = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.btn_Far = new System.Windows.Forms.Button();
            this.btn_Near = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.btn_PTZ3 = new System.Windows.Forms.Button();
            this.tkbar_Speed = new System.Windows.Forms.TrackBar();
            this.btn_PTZ2 = new System.Windows.Forms.Button();
            this.btn_PTZ1 = new System.Windows.Forms.Button();
            this.btn_PTZ6 = new System.Windows.Forms.Button();
            this.btn_PTZ5 = new System.Windows.Forms.Button();
            this.btn_PTZ4 = new System.Windows.Forms.Button();
            this.btn_PTZ9 = new System.Windows.Forms.Button();
            this.btn_PTZ8 = new System.Windows.Forms.Button();
            this.btn_PTZ7 = new System.Windows.Forms.Button();
            this.panel4 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.tb_PlateNo = new System.Windows.Forms.TextBox();
            this.label44 = new System.Windows.Forms.Label();
            this.label43 = new System.Windows.Forms.Label();
            this.cmb_VehicleListType = new System.Windows.Forms.ComboBox();
            this.cb_DisplaySource = new System.Windows.Forms.CheckBox();
            this.pb_SourceVehicle = new System.Windows.Forms.PictureBox();
            this.pb_SnapVehicle = new System.Windows.Forms.PictureBox();
            this.label40 = new System.Windows.Forms.Label();
            this.gpb_Backup = new System.Windows.Forms.GroupBox();
            this.label39 = new System.Windows.Forms.Label();
            this.groupBox12 = new System.Windows.Forms.GroupBox();
            this.rb_SubStream = new System.Windows.Forms.RadioButton();
            this.rb_MainStream = new System.Windows.Forms.RadioButton();
            this.btn_Playback = new System.Windows.Forms.Button();
            this.label92 = new System.Windows.Forms.Label();
            this.btn_BackupEx = new System.Windows.Forms.Button();
            this.label91 = new System.Windows.Forms.Label();
            this.label89 = new System.Windows.Forms.Label();
            this.dtp_BackupEndTime = new System.Windows.Forms.DateTimePicker();
            this.dtp_BackupStartTime = new System.Windows.Forms.DateTimePicker();
            this.tb_BackupPath = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.btn_Backup = new System.Windows.Forms.Button();
            this.btn_Browser = new System.Windows.Forms.Button();
            this.gpb_EventType = new System.Windows.Forms.GroupBox();
            this.rb_All = new System.Windows.Forms.RadioButton();
            this.gpb_LockFile = new System.Windows.Forms.GroupBox();
            this.rb_Sensor = new System.Windows.Forms.RadioButton();
            this.rb_Motion = new System.Windows.Forms.RadioButton();
            this.btn_Search = new System.Windows.Forms.Button();
            this.dtp_Date = new System.Windows.Forms.DateTimePicker();
            this.cmb_CHNN = new System.Windows.Forms.ComboBox();
            this.tabControl2 = new System.Windows.Forms.TabControl();
            this.tabPage6 = new System.Windows.Forms.TabPage();
            this.lv_File = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tabPage7 = new System.Windows.Forms.TabPage();
            this.lv_Event = new System.Windows.Forms.ListView();
            this.columnHeader7 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader8 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader9 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader21 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tabPage8 = new System.Windows.Forms.TabPage();
            this.lv_Time = new System.Windows.Forms.ListView();
            this.columnHeader12 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader13 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader14 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tabPage9 = new System.Windows.Forms.TabPage();
            this.lv_Date = new System.Windows.Forms.ListView();
            this.columnHeader17 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader18 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader19 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tabPage10 = new System.Windows.Forms.TabPage();
            this.lv_pics = new System.Windows.Forms.ListView();
            this.columnHeader6 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader10 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader11 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tabPage16 = new System.Windows.Forms.TabPage();
            this.lv_IPCVehicle = new System.Windows.Forms.ListView();
            this.columnHeader46 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader47 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader48 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.btn_Logout = new System.Windows.Forms.Button();
            this.btn_SendTransparent = new System.Windows.Forms.Button();
            this.btn_ChangeTime = new System.Windows.Forms.Button();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.tb_RecvXml = new System.Windows.Forms.TextBox();
            this.label21 = new System.Windows.Forms.Label();
            this.tb_SendXml = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.tb_SendUrl = new System.Windows.Forms.TextBox();
            this.btn_SendXml = new System.Windows.Forms.Button();
            this.btn_GetDeviceIpCamInfo = new System.Windows.Forms.Button();
            this.btn_SetDeviceName = new System.Windows.Forms.Button();
            this.btn_GetDevice = new System.Windows.Forms.Button();
            this.btn_Config_Save = new System.Windows.Forms.Button();
            this.btn_Config_Get = new System.Windows.Forms.Button();
            this.btn_Config_Default = new System.Windows.Forms.Button();
            this.btn_Enter_Exit_Config = new System.Windows.Forms.Button();
            this.btn_Upgrade = new System.Windows.Forms.Button();
            this.label18 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.tb_UpgradeFilePath = new System.Windows.Forms.TextBox();
            this.btn_Upgrade_Path_Browse = new System.Windows.Forms.Button();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.test = new System.Windows.Forms.Button();
            this.btnGetRecordStatus = new System.Windows.Forms.Button();
            this.alarmOutStatus = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.label96 = new System.Windows.Forms.Label();
            this.tb_ftpPsw = new System.Windows.Forms.TextBox();
            this.label95 = new System.Windows.Forms.Label();
            this.tb_ftpUserName = new System.Windows.Forms.TextBox();
            this.label94 = new System.Windows.Forms.Label();
            this.tb_ftpPath = new System.Windows.Forms.TextBox();
            this.label93 = new System.Windows.Forms.Label();
            this.tb_ftpServerIp = new System.Windows.Forms.TextBox();
            this.label71 = new System.Windows.Forms.Label();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.button13 = new System.Windows.Forms.Button();
            this.tkbar_VoiceComm_Volum = new System.Windows.Forms.TrackBar();
            this.btn_Voice_Comm = new System.Windows.Forms.Button();
            this.btn_Talk_Trans = new System.Windows.Forms.Button();
            this.btn_ManualAlarm = new System.Windows.Forms.Button();
            this.btn_Clear = new System.Windows.Forms.Button();
            this.label24 = new System.Windows.Forms.Label();
            this.tb_AlarmStatus = new System.Windows.Forms.TextBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.textBoxMsg = new System.Windows.Forms.RichTextBox();
            this.clearMsg = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.btn_msg_callback = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btn_SearchLog = new System.Windows.Forms.Button();
            this.ckb_Log_Error = new System.Windows.Forms.CheckBox();
            this.label23 = new System.Windows.Forms.Label();
            this.ckb_Log_ViewInfo = new System.Windows.Forms.CheckBox();
            this.label22 = new System.Windows.Forms.Label();
            this.ckb_Log_Search = new System.Windows.Forms.CheckBox();
            this.dtp_end = new System.Windows.Forms.DateTimePicker();
            this.ckb_Log_Backup = new System.Windows.Forms.CheckBox();
            this.dtp_start = new System.Windows.Forms.DateTimePicker();
            this.ckb_Log_Playback = new System.Windows.Forms.CheckBox();
            this.lv_Log = new System.Windows.Forms.ListView();
            this.columnHeader15 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader16 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader20 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader22 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader23 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ckb_Log_Confop = new System.Windows.Forms.CheckBox();
            this.ckb_Log_Sysop = new System.Windows.Forms.CheckBox();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.label38 = new System.Windows.Forms.Label();
            this.label37 = new System.Windows.Forms.Label();
            this.label36 = new System.Windows.Forms.Label();
            this.groupBox9 = new System.Windows.Forms.GroupBox();
            this.lv_FaceMatchAlarm = new System.Windows.Forms.ListView();
            this.columnHeader39 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader40 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader41 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader42 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.label35 = new System.Windows.Forms.Label();
            this.btn_SetAlarmTrigger = new System.Windows.Forms.Button();
            this.btn_GetAlarmTrigger = new System.Windows.Forms.Button();
            this.groupBox8 = new System.Windows.Forms.GroupBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.label34 = new System.Windows.Forms.Label();
            this.label32 = new System.Windows.Forms.Label();
            this.cb_CH = new System.Windows.Forms.ComboBox();
            this.dtp_face_end = new System.Windows.Forms.DateTimePicker();
            this.label33 = new System.Windows.Forms.Label();
            this.dtp_face_start = new System.Windows.Forms.DateTimePicker();
            this.btn_Search_Imgbyimg = new System.Windows.Forms.Button();
            this.btn_Get_ChsnapList = new System.Windows.Forms.Button();
            this.lv_ChSnapFaceImage = new System.Windows.Forms.ListView();
            this.columnHeader30 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader32 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader33 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader34 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.label42 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label31 = new System.Windows.Forms.Label();
            this.label30 = new System.Windows.Forms.Label();
            this.label29 = new System.Windows.Forms.Label();
            this.label28 = new System.Windows.Forms.Label();
            this.label27 = new System.Windows.Forms.Label();
            this.tb_Face_Number = new System.Windows.Forms.TextBox();
            this.tb_Face_Mobile = new System.Windows.Forms.TextBox();
            this.tb_Face_CertificateNum = new System.Windows.Forms.TextBox();
            this.tb_Face_NativePlace = new System.Windows.Forms.TextBox();
            this.tb_Face_Birthday = new System.Windows.Forms.TextBox();
            this.tb_Face_Name = new System.Windows.Forms.TextBox();
            this.label26 = new System.Windows.Forms.Label();
            this.btn_Del_Face = new System.Windows.Forms.Button();
            this.btn_Edit_Face = new System.Windows.Forms.Button();
            this.btn_Add_Face = new System.Windows.Forms.Button();
            this.lv_FaceInfo = new System.Windows.Forms.ListView();
            this.columnHeader28 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader29 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader31 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.tb_Group = new System.Windows.Forms.TextBox();
            this.label25 = new System.Windows.Forms.Label();
            this.btn_Del_Groups = new System.Windows.Forms.Button();
            this.btn_Edit_Groups = new System.Windows.Forms.Button();
            this.btn_Add_Groups = new System.Windows.Forms.Button();
            this.btn_Get_Groups = new System.Windows.Forms.Button();
            this.lv_FaceGroup = new System.Windows.Forms.ListView();
            this.columnHeader24 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader25 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader26 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader27 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tabPage11 = new System.Windows.Forms.TabPage();
            this.btn_ChangePsw = new System.Windows.Forms.Button();
            this.btn_AddUser = new System.Windows.Forms.Button();
            this.btn_DeleteUser = new System.Windows.Forms.Button();
            this.btn_EditUser = new System.Windows.Forms.Button();
            this.btn_AddGroup = new System.Windows.Forms.Button();
            this.btn_DelGroup = new System.Windows.Forms.Button();
            this.btn_EditGroup = new System.Windows.Forms.Button();
            this.groupBox17 = new System.Windows.Forms.GroupBox();
            this.tb_GroupName = new System.Windows.Forms.TextBox();
            this.label83 = new System.Windows.Forms.Label();
            this.groupBox18 = new System.Windows.Forms.GroupBox();
            this.ckb_alarmMgr = new System.Windows.Forms.CheckBox();
            this.ckb_securityMgr = new System.Windows.Forms.CheckBox();
            this.ckb_talk = new System.Windows.Forms.CheckBox();
            this.ckb_remoteChlMgr = new System.Windows.Forms.CheckBox();
            this.ckb_localChlMgr = new System.Windows.Forms.CheckBox();
            this.ckb_localSysCfgAndMaintain = new System.Windows.Forms.CheckBox();
            this.ckb_remoteLogin = new System.Windows.Forms.CheckBox();
            this.ckb_scheduleMgr = new System.Windows.Forms.CheckBox();
            this.ckb_net = new System.Windows.Forms.CheckBox();
            this.ckb_diskMgr = new System.Windows.Forms.CheckBox();
            this.ckb_rec = new System.Windows.Forms.CheckBox();
            this.ckb_remoteSysCfgAndMaintain = new System.Windows.Forms.CheckBox();
            this.tabControl3 = new System.Windows.Forms.TabControl();
            this.tabPage12 = new System.Windows.Forms.TabPage();
            this.tabPage13 = new System.Windows.Forms.TabPage();
            this.groupBox16 = new System.Windows.Forms.GroupBox();
            this.label82 = new System.Windows.Forms.Label();
            this.tb_name = new System.Windows.Forms.TextBox();
            this.label81 = new System.Windows.Forms.Label();
            this.label80 = new System.Windows.Forms.Label();
            this.label79 = new System.Windows.Forms.Label();
            this.label78 = new System.Windows.Forms.Label();
            this.label77 = new System.Windows.Forms.Label();
            this.label76 = new System.Windows.Forms.Label();
            this.label75 = new System.Windows.Forms.Label();
            this.label74 = new System.Windows.Forms.Label();
            this.tb_authEff = new System.Windows.Forms.TextBox();
            this.tb_comment = new System.Windows.Forms.TextBox();
            this.tb_modifypsw = new System.Windows.Forms.TextBox();
            this.tb_enabled = new System.Windows.Forms.TextBox();
            this.tb_email = new System.Windows.Forms.TextBox();
            this.tb_mac = new System.Windows.Forms.TextBox();
            this.tb_bms = new System.Windows.Forms.TextBox();
            this.tb_psw = new System.Windows.Forms.TextBox();
            this.btn_QueryGroupList = new System.Windows.Forms.Button();
            this.btn_QueryUserList = new System.Windows.Forms.Button();
            this.lv_PemissionList = new System.Windows.Forms.ListView();
            this.columnHeader54 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader55 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_UserList = new System.Windows.Forms.ListView();
            this.columnHeader51 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader52 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader53 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tabPage14 = new System.Windows.Forms.TabPage();
            this.treeView1 = new System.Windows.Forms.TreeView();
            this.button4 = new System.Windows.Forms.Button();
            this.btn_Live_16windows = new System.Windows.Forms.Button();
            this.cmb_StreamType_16windows = new System.Windows.Forms.ComboBox();
            this.cmb_Channel_16windows = new System.Windows.Forms.ComboBox();
            this.panel20 = new System.Windows.Forms.Panel();
            this.panel19 = new System.Windows.Forms.Panel();
            this.panel18 = new System.Windows.Forms.Panel();
            this.panel17 = new System.Windows.Forms.Panel();
            this.panel16 = new System.Windows.Forms.Panel();
            this.panel15 = new System.Windows.Forms.Panel();
            this.panel14 = new System.Windows.Forms.Panel();
            this.panel13 = new System.Windows.Forms.Panel();
            this.panel12 = new System.Windows.Forms.Panel();
            this.panel11 = new System.Windows.Forms.Panel();
            this.panel10 = new System.Windows.Forms.Panel();
            this.panel9 = new System.Windows.Forms.Panel();
            this.panel8 = new System.Windows.Forms.Panel();
            this.panel7 = new System.Windows.Forms.Panel();
            this.panel6 = new System.Windows.Forms.Panel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.tabPage15 = new System.Windows.Forms.TabPage();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.groupBox10 = new System.Windows.Forms.GroupBox();
            this.lv_SearchImgRes = new System.Windows.Forms.ListView();
            this.columnHeader35 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader36 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader37 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader38 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.label67 = new System.Windows.Forms.Label();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.button1 = new System.Windows.Forms.Button();
            this.lv_Faces = new System.Windows.Forms.ListView();
            this.columnHeader43 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader44 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader45 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.label65 = new System.Windows.Forms.Label();
            this.dtp_face_end1 = new System.Windows.Forms.DateTimePicker();
            this.label66 = new System.Windows.Forms.Label();
            this.dtp_face_start1 = new System.Windows.Forms.DateTimePicker();
            this.btn_Extra = new System.Windows.Forms.Button();
            this.gb_SmartSearchType = new System.Windows.Forms.GroupBox();
            this.pictureBox9 = new System.Windows.Forms.PictureBox();
            this.groupBox22 = new System.Windows.Forms.GroupBox();
            this.checkBox5 = new System.Windows.Forms.CheckBox();
            this.checkBox6 = new System.Windows.Forms.CheckBox();
            this.label90 = new System.Windows.Forms.Label();
            this.checkBox7 = new System.Windows.Forms.CheckBox();
            this.checkBox8 = new System.Windows.Forms.CheckBox();
            this.groupBox20 = new System.Windows.Forms.GroupBox();
            this.rb_Search_BlockList = new System.Windows.Forms.RadioButton();
            this.rb_Search_All = new System.Windows.Forms.RadioButton();
            this.rb_Search_Stranger = new System.Windows.Forms.RadioButton();
            this.rb_Search_AllowList = new System.Windows.Forms.RadioButton();
            this.groupBox21 = new System.Windows.Forms.GroupBox();
            this.checkBox4 = new System.Windows.Forms.CheckBox();
            this.checkBox3 = new System.Windows.Forms.CheckBox();
            this.label88 = new System.Windows.Forms.Label();
            this.label87 = new System.Windows.Forms.Label();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.rb_Vehicle = new System.Windows.Forms.RadioButton();
            this.btn_SmartSearch = new System.Windows.Forms.Button();
            this.rb_Figure = new System.Windows.Forms.RadioButton();
            this.dtp_SmartSearchEnd = new System.Windows.Forms.DateTimePicker();
            this.rb_Face = new System.Windows.Forms.RadioButton();
            this.dtp_SmartSearchStart = new System.Windows.Forms.DateTimePicker();
            this.label85 = new System.Windows.Forms.Label();
            this.label86 = new System.Windows.Forms.Label();
            this.groupBox19 = new System.Windows.Forms.GroupBox();
            this.rb_TargetInfo = new System.Windows.Forms.RadioButton();
            this.btn_ViewSnapPic = new System.Windows.Forms.Button();
            this.rb_OriginalPic = new System.Windows.Forms.RadioButton();
            this.rb_FacePic = new System.Windows.Forms.RadioButton();
            this.pictureBox8 = new System.Windows.Forms.PictureBox();
            this.label84 = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.button3 = new System.Windows.Forms.Button();
            this.lv_ChSnapList = new System.Windows.Forms.ListView();
            this.columnHeader56 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader57 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader58 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader59 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tabPage19 = new System.Windows.Forms.TabPage();
            this.btn_NotDisplay = new System.Windows.Forms.Button();
            this.btn_Display = new System.Windows.Forms.Button();
            this.groupBox14 = new System.Windows.Forms.GroupBox();
            this.label45 = new System.Windows.Forms.Label();
            this.label41 = new System.Windows.Forms.Label();
            this.label51 = new System.Windows.Forms.Label();
            this.label49 = new System.Windows.Forms.Label();
            this.label48 = new System.Windows.Forms.Label();
            this.label47 = new System.Windows.Forms.Label();
            this.pb_SourcePic = new System.Windows.Forms.PictureBox();
            this.pb_SnapPic = new System.Windows.Forms.PictureBox();
            this.pb_TargetPic = new System.Windows.Forms.PictureBox();
            this.groupBox11 = new System.Windows.Forms.GroupBox();
            this.groupBox26 = new System.Windows.Forms.GroupBox();
            this.btn_GetPassLineData = new System.Windows.Forms.Button();
            this.btn_ResetPassLineData = new System.Windows.Forms.Button();
            this.cb_PassLineEnable = new System.Windows.Forms.CheckBox();
            this.btn_GetPassLineConfig = new System.Windows.Forms.Button();
            this.btn_SetPassLineConfig = new System.Windows.Forms.Button();
            this.groupBox24 = new System.Windows.Forms.GroupBox();
            this.cb_BeeperEnable_M = new System.Windows.Forms.CheckBox();
            this.cb_SDRecordEnable_M = new System.Windows.Forms.CheckBox();
            this.cb_MaskEnable = new System.Windows.Forms.CheckBox();
            this.cb_SDCaptureEnable_M = new System.Windows.Forms.CheckBox();
            this.btn_GetMaskConfig = new System.Windows.Forms.Button();
            this.btn_SetMaskConfig = new System.Windows.Forms.Button();
            this.cmb_AlarmTimeMask = new System.Windows.Forms.ComboBox();
            this.label104 = new System.Windows.Forms.Label();
            this.groupBox25 = new System.Windows.Forms.GroupBox();
            this.cb_ThermalEnable = new System.Windows.Forms.CheckBox();
            this.btn_GetThermalConfig = new System.Windows.Forms.Button();
            this.btn_SetThermalConfig = new System.Windows.Forms.Button();
            this.groupBox23 = new System.Windows.Forms.GroupBox();
            this.cb_BeeperEnable_T = new System.Windows.Forms.CheckBox();
            this.cb_SDRecordEnable_T = new System.Windows.Forms.CheckBox();
            this.cb_temperatureEnable = new System.Windows.Forms.CheckBox();
            this.cb_SDCaptureEnable_T = new System.Windows.Forms.CheckBox();
            this.btn_GetTemperatureConfig = new System.Windows.Forms.Button();
            this.btn_SetTemperatureConfig = new System.Windows.Forms.Button();
            this.label100 = new System.Windows.Forms.Label();
            this.cmb_Unit = new System.Windows.Forms.ComboBox();
            this.label99 = new System.Windows.Forms.Label();
            this.label97 = new System.Windows.Forms.Label();
            this.tb_LowLimit = new System.Windows.Forms.TextBox();
            this.cmb_AlarmTimeTemperature = new System.Windows.Forms.ComboBox();
            this.tb_HighLimit = new System.Windows.Forms.TextBox();
            this.label98 = new System.Windows.Forms.Label();
            this.cb_TooLowAlarmEnable = new System.Windows.Forms.CheckBox();
            this.cb_TooHighAlarmEnable = new System.Windows.Forms.CheckBox();
            this.groupBox13 = new System.Windows.Forms.GroupBox();
            this.smartType = new System.Windows.Forms.ComboBox();
            this.button9 = new System.Windows.Forms.Button();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileFToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addDeviceToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.loginLToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.viewAlarmLogVToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.viewExceptionLogEToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deviceInfoIToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deviceInformationMToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deviceTimeTToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deviceCHStatusCToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.CHTypePToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pTZListLToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.getPTZConfigPToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.getChnPresetPToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.getChnCruiseCToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.presetsOfCruiseSToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.帮助HToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.AboutAToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.SDK_GUIDEDToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.deviceTreeView = new System.Windows.Forms.TreeView();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabControl4.SuspendLayout();
            this.tabPage17.SuspendLayout();
            this.groupBox_RTSP.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tkbar_Contrast)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tkbar_Hue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tkbar_Saturation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tkbar_Brightness)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tkbar_Volume)).BeginInit();
            this.tabPage18.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tkbar_Speed)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_SourceVehicle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_SnapVehicle)).BeginInit();
            this.gpb_Backup.SuspendLayout();
            this.groupBox12.SuspendLayout();
            this.gpb_EventType.SuspendLayout();
            this.tabControl2.SuspendLayout();
            this.tabPage6.SuspendLayout();
            this.tabPage7.SuspendLayout();
            this.tabPage8.SuspendLayout();
            this.tabPage9.SuspendLayout();
            this.tabPage10.SuspendLayout();
            this.tabPage16.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tkbar_VoiceComm_Volum)).BeginInit();
            this.groupBox4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.tabPage5.SuspendLayout();
            this.groupBox9.SuspendLayout();
            this.groupBox8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.groupBox7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.groupBox6.SuspendLayout();
            this.tabPage11.SuspendLayout();
            this.groupBox17.SuspendLayout();
            this.groupBox18.SuspendLayout();
            this.tabControl3.SuspendLayout();
            this.groupBox16.SuspendLayout();
            this.tabPage14.SuspendLayout();
            this.tabPage15.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.groupBox10.SuspendLayout();
            this.gb_SmartSearchType.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox9)).BeginInit();
            this.groupBox22.SuspendLayout();
            this.groupBox20.SuspendLayout();
            this.groupBox21.SuspendLayout();
            this.groupBox19.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox8)).BeginInit();
            this.tabPage19.SuspendLayout();
            this.groupBox14.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_SourcePic)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_SnapPic)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_TargetPic)).BeginInit();
            this.groupBox11.SuspendLayout();
            this.groupBox26.SuspendLayout();
            this.groupBox24.SuspendLayout();
            this.groupBox25.SuspendLayout();
            this.groupBox23.SuspendLayout();
            this.groupBox13.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Controls.Add(this.tabPage5);
            this.tabControl1.Controls.Add(this.tabPage11);
            this.tabControl1.Controls.Add(this.tabPage14);
            this.tabControl1.Controls.Add(this.tabPage15);
            this.tabControl1.Controls.Add(this.tabPage19);
            this.tabControl1.Location = new System.Drawing.Point(198, 28);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1246, 687);
            this.tabControl1.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabControl1.TabIndex = 5;
            this.tabControl1.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.tabControl4);
            this.tabPage1.Controls.Add(this.panel4);
            this.tabPage1.Controls.Add(this.panel3);
            this.tabPage1.Controls.Add(this.panel2);
            this.tabPage1.Controls.Add(this.panel1);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1238, 661);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Live";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabControl4
            // 
            this.tabControl4.Controls.Add(this.tabPage17);
            this.tabControl4.Controls.Add(this.tabPage18);
            this.tabControl4.Location = new System.Drawing.Point(966, 6);
            this.tabControl4.Name = "tabControl4";
            this.tabControl4.SelectedIndex = 0;
            this.tabControl4.Size = new System.Drawing.Size(266, 627);
            this.tabControl4.TabIndex = 29;
            // 
            // tabPage17
            // 
            this.tabPage17.Controls.Add(this.btnDrawRect);
            this.tabPage17.Controls.Add(this.btnShowRule);
            this.tabPage17.Controls.Add(this.groupBox_RTSP);
            this.tabPage17.Controls.Add(this.groupBox2);
            this.tabPage17.Controls.Add(this.button12);
            this.tabPage17.Controls.Add(this.button6);
            this.tabPage17.Controls.Add(this.btn_ManualRecord);
            this.tabPage17.Controls.Add(this.btn_MakeIFrame);
            this.tabPage17.Controls.Add(this.btn_Color_Save);
            this.tabPage17.Controls.Add(this.label4);
            this.tabPage17.Controls.Add(this.tkbar_Contrast);
            this.tabPage17.Controls.Add(this.label5);
            this.tabPage17.Controls.Add(this.tkbar_Hue);
            this.tabPage17.Controls.Add(this.btn_Color_Default);
            this.tabPage17.Controls.Add(this.label3);
            this.tabPage17.Controls.Add(this.tkbar_Saturation);
            this.tabPage17.Controls.Add(this.label2);
            this.tabPage17.Controls.Add(this.tkbar_Brightness);
            this.tabPage17.Controls.Add(this.label1);
            this.tabPage17.Controls.Add(this.btn_LiveSave);
            this.tabPage17.Controls.Add(this.btn_Capture);
            this.tabPage17.Controls.Add(this.btn_Live);
            this.tabPage17.Controls.Add(this.tkbar_Volume);
            this.tabPage17.Controls.Add(this.btn_DeviceSnap);
            this.tabPage17.Controls.Add(this.cmb_StreamType);
            this.tabPage17.Location = new System.Drawing.Point(4, 22);
            this.tabPage17.Name = "tabPage17";
            this.tabPage17.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage17.Size = new System.Drawing.Size(258, 601);
            this.tabPage17.TabIndex = 0;
            this.tabPage17.Text = "Live";
            this.tabPage17.UseVisualStyleBackColor = true;
            // 
            // btnDrawRect
            // 
            this.btnDrawRect.Location = new System.Drawing.Point(180, 103);
            this.btnDrawRect.Name = "btnDrawRect";
            this.btnDrawRect.Size = new System.Drawing.Size(75, 23);
            this.btnDrawRect.TabIndex = 56;
            this.btnDrawRect.Text = "draw rect";
            this.btnDrawRect.UseVisualStyleBackColor = true;
            this.btnDrawRect.Click += new System.EventHandler(this.btnDrawRect_Click);
            // 
            // btnShowRule
            // 
            this.btnShowRule.Location = new System.Drawing.Point(103, 103);
            this.btnShowRule.Name = "btnShowRule";
            this.btnShowRule.Size = new System.Drawing.Size(75, 23);
            this.btnShowRule.TabIndex = 55;
            this.btnShowRule.Text = "show rule";
            this.btnShowRule.UseVisualStyleBackColor = true;
            this.btnShowRule.Click += new System.EventHandler(this.btnShowRule_Click);
            // 
            // groupBox_RTSP
            // 
            this.groupBox_RTSP.Controls.Add(this.btn_RtspUrl);
            this.groupBox_RTSP.Controls.Add(this.textBox_Rtsp);
            this.groupBox_RTSP.Location = new System.Drawing.Point(8, 511);
            this.groupBox_RTSP.Name = "groupBox_RTSP";
            this.groupBox_RTSP.Size = new System.Drawing.Size(244, 59);
            this.groupBox_RTSP.TabIndex = 54;
            this.groupBox_RTSP.TabStop = false;
            this.groupBox_RTSP.Text = "Rtsp Url";
            // 
            // btn_RtspUrl
            // 
            this.btn_RtspUrl.Location = new System.Drawing.Point(199, 18);
            this.btn_RtspUrl.Name = "btn_RtspUrl";
            this.btn_RtspUrl.Size = new System.Drawing.Size(41, 23);
            this.btn_RtspUrl.TabIndex = 1;
            this.btn_RtspUrl.Text = "Rtsp";
            this.btn_RtspUrl.UseVisualStyleBackColor = true;
            this.btn_RtspUrl.Click += new System.EventHandler(this.btn_RtspUrl_Click);
            // 
            // textBox_Rtsp
            // 
            this.textBox_Rtsp.Location = new System.Drawing.Point(5, 20);
            this.textBox_Rtsp.Name = "textBox_Rtsp";
            this.textBox_Rtsp.ReadOnly = true;
            this.textBox_Rtsp.Size = new System.Drawing.Size(190, 21);
            this.textBox_Rtsp.TabIndex = 0;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.labelTitleName);
            this.groupBox2.Controls.Add(this.textBox_Title);
            this.groupBox2.Controls.Add(this.btn_OsdTime);
            this.groupBox2.Controls.Add(this.btn_OsdChlName);
            this.groupBox2.Controls.Add(this.btn_OsdTitle);
            this.groupBox2.Location = new System.Drawing.Point(8, 423);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(244, 82);
            this.groupBox2.TabIndex = 53;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "OSD";
            // 
            // labelTitleName
            // 
            this.labelTitleName.AutoSize = true;
            this.labelTitleName.Location = new System.Drawing.Point(3, 21);
            this.labelTitleName.Name = "labelTitleName";
            this.labelTitleName.Size = new System.Drawing.Size(41, 12);
            this.labelTitleName.TabIndex = 56;
            this.labelTitleName.Text = "Title:";
            // 
            // textBox_Title
            // 
            this.textBox_Title.Location = new System.Drawing.Point(44, 16);
            this.textBox_Title.Name = "textBox_Title";
            this.textBox_Title.Size = new System.Drawing.Size(115, 21);
            this.textBox_Title.TabIndex = 55;
            // 
            // btn_OsdTime
            // 
            this.btn_OsdTime.Enabled = false;
            this.btn_OsdTime.Location = new System.Drawing.Point(153, 46);
            this.btn_OsdTime.Name = "btn_OsdTime";
            this.btn_OsdTime.Size = new System.Drawing.Size(87, 23);
            this.btn_OsdTime.TabIndex = 54;
            this.btn_OsdTime.Text = "Time Open";
            this.btn_OsdTime.UseVisualStyleBackColor = true;
            this.btn_OsdTime.Click += new System.EventHandler(this.btn_OsdTime_Click);
            // 
            // btn_OsdChlName
            // 
            this.btn_OsdChlName.Enabled = false;
            this.btn_OsdChlName.Location = new System.Drawing.Point(33, 46);
            this.btn_OsdChlName.Name = "btn_OsdChlName";
            this.btn_OsdChlName.Size = new System.Drawing.Size(93, 23);
            this.btn_OsdChlName.TabIndex = 53;
            this.btn_OsdChlName.Text = "chlName Open";
            this.btn_OsdChlName.UseVisualStyleBackColor = true;
            this.btn_OsdChlName.Click += new System.EventHandler(this.btn_OsdChlName_Click);
            // 
            // btn_OsdTitle
            // 
            this.btn_OsdTitle.Enabled = false;
            this.btn_OsdTitle.Location = new System.Drawing.Point(162, 14);
            this.btn_OsdTitle.Name = "btn_OsdTitle";
            this.btn_OsdTitle.Size = new System.Drawing.Size(79, 23);
            this.btn_OsdTitle.TabIndex = 52;
            this.btn_OsdTitle.Text = "Title Open";
            this.btn_OsdTitle.UseVisualStyleBackColor = true;
            this.btn_OsdTitle.Click += new System.EventHandler(this.btn_OsdTitle_Click);
            // 
            // button12
            // 
            this.button12.Location = new System.Drawing.Point(162, 74);
            this.button12.Name = "button12";
            this.button12.Size = new System.Drawing.Size(75, 23);
            this.button12.TabIndex = 51;
            this.button12.Text = "button12";
            this.button12.UseVisualStyleBackColor = true;
            this.button12.Click += new System.EventHandler(this.button12_Click_1);
            // 
            // button6
            // 
            this.button6.Location = new System.Drawing.Point(174, 394);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(75, 23);
            this.button6.TabIndex = 50;
            this.button6.Text = "button6";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Visible = false;
            this.button6.Click += new System.EventHandler(this.btn_testChangeStreamType_Click);
            // 
            // btn_ManualRecord
            // 
            this.btn_ManualRecord.AutoSize = true;
            this.btn_ManualRecord.Location = new System.Drawing.Point(11, 74);
            this.btn_ManualRecord.Name = "btn_ManualRecord";
            this.btn_ManualRecord.Size = new System.Drawing.Size(135, 23);
            this.btn_ManualRecord.TabIndex = 49;
            this.btn_ManualRecord.Text = "Device Manual Record";
            this.btn_ManualRecord.UseVisualStyleBackColor = true;
            this.btn_ManualRecord.Click += new System.EventHandler(this.btn_ManualRecord_Click);
            // 
            // btn_MakeIFrame
            // 
            this.btn_MakeIFrame.Location = new System.Drawing.Point(229, 45);
            this.btn_MakeIFrame.Name = "btn_MakeIFrame";
            this.btn_MakeIFrame.Size = new System.Drawing.Size(19, 23);
            this.btn_MakeIFrame.TabIndex = 29;
            this.btn_MakeIFrame.Text = "I";
            this.btn_MakeIFrame.UseVisualStyleBackColor = true;
            this.btn_MakeIFrame.Click += new System.EventHandler(this.btn_MakeIFrame_Click);
            // 
            // btn_Color_Save
            // 
            this.btn_Color_Save.Location = new System.Drawing.Point(92, 394);
            this.btn_Color_Save.Name = "btn_Color_Save";
            this.btn_Color_Save.Size = new System.Drawing.Size(75, 23);
            this.btn_Color_Save.TabIndex = 48;
            this.btn_Color_Save.Text = "Save";
            this.btn_Color_Save.UseVisualStyleBackColor = true;
            this.btn_Color_Save.Visible = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(20, 361);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(53, 12);
            this.label4.TabIndex = 47;
            this.label4.Text = "Contrast";
            // 
            // tkbar_Contrast
            // 
            this.tkbar_Contrast.Location = new System.Drawing.Point(99, 344);
            this.tkbar_Contrast.Maximum = 255;
            this.tkbar_Contrast.Name = "tkbar_Contrast";
            this.tkbar_Contrast.Size = new System.Drawing.Size(104, 45);
            this.tkbar_Contrast.TabIndex = 46;
            this.tkbar_Contrast.Scroll += new System.EventHandler(this.tkbar_Contrast_Scroll);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(20, 310);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(23, 12);
            this.label5.TabIndex = 45;
            this.label5.Text = "Hue";
            // 
            // tkbar_Hue
            // 
            this.tkbar_Hue.Location = new System.Drawing.Point(99, 293);
            this.tkbar_Hue.Maximum = 255;
            this.tkbar_Hue.Name = "tkbar_Hue";
            this.tkbar_Hue.Size = new System.Drawing.Size(104, 45);
            this.tkbar_Hue.TabIndex = 44;
            this.tkbar_Hue.Scroll += new System.EventHandler(this.tkbar_Hue_Scroll);
            // 
            // btn_Color_Default
            // 
            this.btn_Color_Default.Enabled = false;
            this.btn_Color_Default.Location = new System.Drawing.Point(10, 394);
            this.btn_Color_Default.Name = "btn_Color_Default";
            this.btn_Color_Default.Size = new System.Drawing.Size(75, 23);
            this.btn_Color_Default.TabIndex = 43;
            this.btn_Color_Default.Text = "Default";
            this.btn_Color_Default.UseVisualStyleBackColor = true;
            this.btn_Color_Default.Click += new System.EventHandler(this.btn_Color_Default_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 259);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(65, 12);
            this.label3.TabIndex = 42;
            this.label3.Text = "Saturation";
            // 
            // tkbar_Saturation
            // 
            this.tkbar_Saturation.Location = new System.Drawing.Point(99, 242);
            this.tkbar_Saturation.Maximum = 255;
            this.tkbar_Saturation.Name = "tkbar_Saturation";
            this.tkbar_Saturation.Size = new System.Drawing.Size(104, 45);
            this.tkbar_Saturation.TabIndex = 41;
            this.tkbar_Saturation.Scroll += new System.EventHandler(this.tkbar_Saturation_Scroll);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(22, 204);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 12);
            this.label2.TabIndex = 40;
            this.label2.Text = "Bright";
            // 
            // tkbar_Brightness
            // 
            this.tkbar_Brightness.Location = new System.Drawing.Point(99, 191);
            this.tkbar_Brightness.Maximum = 255;
            this.tkbar_Brightness.Name = "tkbar_Brightness";
            this.tkbar_Brightness.Size = new System.Drawing.Size(104, 45);
            this.tkbar_Brightness.TabIndex = 39;
            this.tkbar_Brightness.Scroll += new System.EventHandler(this.tkbar_Brightness_Scroll);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(22, 156);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 12);
            this.label1.TabIndex = 38;
            this.label1.Text = "Volume";
            // 
            // btn_LiveSave
            // 
            this.btn_LiveSave.Enabled = false;
            this.btn_LiveSave.Location = new System.Drawing.Point(120, 45);
            this.btn_LiveSave.Name = "btn_LiveSave";
            this.btn_LiveSave.Size = new System.Drawing.Size(103, 23);
            this.btn_LiveSave.TabIndex = 37;
            this.btn_LiveSave.Text = "Save live video";
            this.btn_LiveSave.UseVisualStyleBackColor = true;
            this.btn_LiveSave.Click += new System.EventHandler(this.btn_LiveSave_Click);
            // 
            // btn_Capture
            // 
            this.btn_Capture.Location = new System.Drawing.Point(11, 45);
            this.btn_Capture.Name = "btn_Capture";
            this.btn_Capture.Size = new System.Drawing.Size(103, 23);
            this.btn_Capture.TabIndex = 36;
            this.btn_Capture.Text = "Capture picture";
            this.btn_Capture.UseVisualStyleBackColor = true;
            this.btn_Capture.Click += new System.EventHandler(this.btn_Capture_Click);
            // 
            // btn_Live
            // 
            this.btn_Live.AutoSize = true;
            this.btn_Live.Location = new System.Drawing.Point(120, 19);
            this.btn_Live.Name = "btn_Live";
            this.btn_Live.Size = new System.Drawing.Size(103, 23);
            this.btn_Live.TabIndex = 35;
            this.btn_Live.Text = "Start live";
            this.toolTip1.SetToolTip(this.btn_Live, "NET_SDK_LivePlay");
            this.btn_Live.UseVisualStyleBackColor = true;
            this.btn_Live.Click += new System.EventHandler(this.btn_Live_Click);
            // 
            // tkbar_Volume
            // 
            this.tkbar_Volume.Enabled = false;
            this.tkbar_Volume.Location = new System.Drawing.Point(99, 138);
            this.tkbar_Volume.Maximum = 100;
            this.tkbar_Volume.Minimum = 1;
            this.tkbar_Volume.Name = "tkbar_Volume";
            this.tkbar_Volume.Size = new System.Drawing.Size(104, 45);
            this.tkbar_Volume.TabIndex = 34;
            this.tkbar_Volume.Value = 1;
            this.tkbar_Volume.Scroll += new System.EventHandler(this.tkbar_Volume_Scroll);
            // 
            // btn_DeviceSnap
            // 
            this.btn_DeviceSnap.Location = new System.Drawing.Point(11, 103);
            this.btn_DeviceSnap.Name = "btn_DeviceSnap";
            this.btn_DeviceSnap.Size = new System.Drawing.Size(86, 23);
            this.btn_DeviceSnap.TabIndex = 33;
            this.btn_DeviceSnap.Text = "Device Snap";
            this.btn_DeviceSnap.UseVisualStyleBackColor = true;
            this.btn_DeviceSnap.Click += new System.EventHandler(this.btn_DeviceSnap_Click);
            // 
            // cmb_StreamType
            // 
            this.cmb_StreamType.FormattingEnabled = true;
            this.cmb_StreamType.Items.AddRange(new object[] {
            "MainStream",
            "SubStream"});
            this.cmb_StreamType.Location = new System.Drawing.Point(11, 19);
            this.cmb_StreamType.Name = "cmb_StreamType";
            this.cmb_StreamType.Size = new System.Drawing.Size(93, 20);
            this.cmb_StreamType.TabIndex = 32;
            // 
            // tabPage18
            // 
            this.tabPage18.Controls.Add(this.groupBox1);
            this.tabPage18.Location = new System.Drawing.Point(4, 22);
            this.tabPage18.Name = "tabPage18";
            this.tabPage18.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage18.Size = new System.Drawing.Size(258, 601);
            this.tabPage18.TabIndex = 1;
            this.tabPage18.Text = "PTZ";
            this.tabPage18.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btn_Iris_Open);
            this.groupBox1.Controls.Add(this.btn_Iris_Close);
            this.groupBox1.Controls.Add(this.label15);
            this.groupBox1.Controls.Add(this.btn_PTZ_3D_Ctrl);
            this.groupBox1.Controls.Add(this.btn_Cruise);
            this.groupBox1.Controls.Add(this.btn_Cruise_Setup);
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Controls.Add(this.cmb_Cruise);
            this.groupBox1.Controls.Add(this.btn_Track);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.btn_Track_Record);
            this.groupBox1.Controls.Add(this.btn_Preset_Del);
            this.groupBox1.Controls.Add(this.btn_Preset_Go);
            this.groupBox1.Controls.Add(this.btn_Preset_Set);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.cmb_Preset);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.btn_AutoScan);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.btn_AutoScan2);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.btn_Out);
            this.groupBox1.Controls.Add(this.btn_In);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.btn_Far);
            this.groupBox1.Controls.Add(this.btn_Near);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.btn_PTZ3);
            this.groupBox1.Controls.Add(this.tkbar_Speed);
            this.groupBox1.Controls.Add(this.btn_PTZ2);
            this.groupBox1.Controls.Add(this.btn_PTZ1);
            this.groupBox1.Controls.Add(this.btn_PTZ6);
            this.groupBox1.Controls.Add(this.btn_PTZ5);
            this.groupBox1.Controls.Add(this.btn_PTZ4);
            this.groupBox1.Controls.Add(this.btn_PTZ9);
            this.groupBox1.Controls.Add(this.btn_PTZ8);
            this.groupBox1.Controls.Add(this.btn_PTZ7);
            this.groupBox1.Location = new System.Drawing.Point(6, 10);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(236, 401);
            this.groupBox1.TabIndex = 28;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "PTZ";
            // 
            // btn_Iris_Open
            // 
            this.btn_Iris_Open.AutoSize = true;
            this.btn_Iris_Open.Location = new System.Drawing.Point(102, 185);
            this.btn_Iris_Open.Name = "btn_Iris_Open";
            this.btn_Iris_Open.Size = new System.Drawing.Size(31, 28);
            this.btn_Iris_Open.TabIndex = 58;
            this.btn_Iris_Open.Tag = "13";
            this.btn_Iris_Open.Text = "+";
            this.btn_Iris_Open.UseVisualStyleBackColor = true;
            // 
            // btn_Iris_Close
            // 
            this.btn_Iris_Close.AutoSize = true;
            this.btn_Iris_Close.Location = new System.Drawing.Point(69, 185);
            this.btn_Iris_Close.Name = "btn_Iris_Close";
            this.btn_Iris_Close.Size = new System.Drawing.Size(31, 28);
            this.btn_Iris_Close.TabIndex = 57;
            this.btn_Iris_Close.Tag = "14";
            this.btn_Iris_Close.Text = "-";
            this.btn_Iris_Close.UseVisualStyleBackColor = true;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(12, 369);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(71, 12);
            this.label15.TabIndex = 55;
            this.label15.Text = "PTZ 3D Ctrl";
            // 
            // btn_PTZ_3D_Ctrl
            // 
            this.btn_PTZ_3D_Ctrl.AutoSize = true;
            this.btn_PTZ_3D_Ctrl.Location = new System.Drawing.Point(89, 362);
            this.btn_PTZ_3D_Ctrl.Name = "btn_PTZ_3D_Ctrl";
            this.btn_PTZ_3D_Ctrl.Size = new System.Drawing.Size(45, 28);
            this.btn_PTZ_3D_Ctrl.TabIndex = 54;
            this.btn_PTZ_3D_Ctrl.Text = "Start";
            this.btn_PTZ_3D_Ctrl.UseVisualStyleBackColor = true;
            this.btn_PTZ_3D_Ctrl.Click += new System.EventHandler(this.btn_PTZ_3D_Ctrl_Click);
            // 
            // btn_Cruise
            // 
            this.btn_Cruise.AutoSize = true;
            this.btn_Cruise.Location = new System.Drawing.Point(171, 334);
            this.btn_Cruise.Name = "btn_Cruise";
            this.btn_Cruise.Size = new System.Drawing.Size(45, 23);
            this.btn_Cruise.TabIndex = 53;
            this.btn_Cruise.Tag = "22";
            this.btn_Cruise.Text = "Start";
            this.btn_Cruise.UseVisualStyleBackColor = true;
            // 
            // btn_Cruise_Setup
            // 
            this.btn_Cruise_Setup.AutoSize = true;
            this.btn_Cruise_Setup.Location = new System.Drawing.Point(138, 334);
            this.btn_Cruise_Setup.Name = "btn_Cruise_Setup";
            this.btn_Cruise_Setup.Size = new System.Drawing.Size(33, 23);
            this.btn_Cruise_Setup.TabIndex = 52;
            this.btn_Cruise_Setup.Tag = "19";
            this.btn_Cruise_Setup.Text = "Set";
            this.btn_Cruise_Setup.UseVisualStyleBackColor = true;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(10, 340);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(41, 12);
            this.label14.TabIndex = 51;
            this.label14.Text = "Cruise";
            // 
            // cmb_Cruise
            // 
            this.cmb_Cruise.FormattingEnabled = true;
            this.cmb_Cruise.Items.AddRange(new object[] {
            "1",
            "2"});
            this.cmb_Cruise.Location = new System.Drawing.Point(55, 337);
            this.cmb_Cruise.Name = "cmb_Cruise";
            this.cmb_Cruise.Size = new System.Drawing.Size(76, 20);
            this.cmb_Cruise.TabIndex = 50;
            // 
            // btn_Track
            // 
            this.btn_Track.AutoSize = true;
            this.btn_Track.Enabled = false;
            this.btn_Track.Location = new System.Drawing.Point(110, 301);
            this.btn_Track.Name = "btn_Track";
            this.btn_Track.Size = new System.Drawing.Size(45, 28);
            this.btn_Track.TabIndex = 49;
            this.btn_Track.Tag = "26";
            this.btn_Track.Text = "Start";
            this.btn_Track.UseVisualStyleBackColor = true;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(7, 309);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(35, 12);
            this.label13.TabIndex = 48;
            this.label13.Text = "Track";
            // 
            // btn_Track_Record
            // 
            this.btn_Track_Record.AutoSize = true;
            this.btn_Track_Record.Enabled = false;
            this.btn_Track_Record.Location = new System.Drawing.Point(51, 301);
            this.btn_Track_Record.Name = "btn_Track_Record";
            this.btn_Track_Record.Size = new System.Drawing.Size(52, 28);
            this.btn_Track_Record.TabIndex = 47;
            this.btn_Track_Record.Tag = "28";
            this.btn_Track_Record.Text = "Record";
            this.btn_Track_Record.UseVisualStyleBackColor = true;
            // 
            // btn_Preset_Del
            // 
            this.btn_Preset_Del.AutoSize = true;
            this.btn_Preset_Del.Location = new System.Drawing.Point(203, 271);
            this.btn_Preset_Del.Name = "btn_Preset_Del";
            this.btn_Preset_Del.Size = new System.Drawing.Size(33, 23);
            this.btn_Preset_Del.TabIndex = 46;
            this.btn_Preset_Del.Tag = "17";
            this.btn_Preset_Del.Text = "Del";
            this.btn_Preset_Del.UseVisualStyleBackColor = true;
            // 
            // btn_Preset_Go
            // 
            this.btn_Preset_Go.AutoSize = true;
            this.btn_Preset_Go.Location = new System.Drawing.Point(167, 271);
            this.btn_Preset_Go.Name = "btn_Preset_Go";
            this.btn_Preset_Go.Size = new System.Drawing.Size(31, 23);
            this.btn_Preset_Go.TabIndex = 45;
            this.btn_Preset_Go.Tag = "16";
            this.btn_Preset_Go.Text = "Go";
            this.btn_Preset_Go.UseVisualStyleBackColor = true;
            // 
            // btn_Preset_Set
            // 
            this.btn_Preset_Set.AutoSize = true;
            this.btn_Preset_Set.Location = new System.Drawing.Point(129, 271);
            this.btn_Preset_Set.Name = "btn_Preset_Set";
            this.btn_Preset_Set.Size = new System.Drawing.Size(33, 23);
            this.btn_Preset_Set.TabIndex = 44;
            this.btn_Preset_Set.Tag = "15";
            this.btn_Preset_Set.Text = "Set";
            this.btn_Preset_Set.UseVisualStyleBackColor = true;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(10, 274);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(41, 12);
            this.label12.TabIndex = 43;
            this.label12.Text = "Preset";
            // 
            // cmb_Preset
            // 
            this.cmb_Preset.FormattingEnabled = true;
            this.cmb_Preset.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4"});
            this.cmb_Preset.Location = new System.Drawing.Point(51, 271);
            this.cmb_Preset.Name = "cmb_Preset";
            this.cmb_Preset.Size = new System.Drawing.Size(76, 20);
            this.cmb_Preset.TabIndex = 42;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(9, 249);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(65, 12);
            this.label11.TabIndex = 41;
            this.label11.Text = "RandomScan";
            // 
            // btn_AutoScan
            // 
            this.btn_AutoScan.AutoSize = true;
            this.btn_AutoScan.Location = new System.Drawing.Point(81, 245);
            this.btn_AutoScan.Name = "btn_AutoScan";
            this.btn_AutoScan.Size = new System.Drawing.Size(74, 22);
            this.btn_AutoScan.TabIndex = 40;
            this.btn_AutoScan.Tag = "29";
            this.btn_AutoScan.Text = "Start";
            this.btn_AutoScan.UseVisualStyleBackColor = true;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(10, 222);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(53, 12);
            this.label10.TabIndex = 39;
            this.label10.Text = "AutoScan";
            // 
            // btn_AutoScan2
            // 
            this.btn_AutoScan2.AutoSize = true;
            this.btn_AutoScan2.Location = new System.Drawing.Point(81, 218);
            this.btn_AutoScan2.Name = "btn_AutoScan2";
            this.btn_AutoScan2.Size = new System.Drawing.Size(74, 22);
            this.btn_AutoScan2.TabIndex = 38;
            this.btn_AutoScan2.Tag = "29";
            this.btn_AutoScan2.Text = "Start";
            this.btn_AutoScan2.UseVisualStyleBackColor = true;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(8, 193);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(29, 12);
            this.label9.TabIndex = 37;
            this.label9.Text = "Iris";
            // 
            // btn_Out
            // 
            this.btn_Out.AutoSize = true;
            this.btn_Out.Location = new System.Drawing.Point(102, 153);
            this.btn_Out.Name = "btn_Out";
            this.btn_Out.Size = new System.Drawing.Size(31, 28);
            this.btn_Out.TabIndex = 35;
            this.btn_Out.Tag = "12";
            this.btn_Out.Text = "+";
            this.btn_Out.UseVisualStyleBackColor = true;
            // 
            // btn_In
            // 
            this.btn_In.AutoSize = true;
            this.btn_In.Location = new System.Drawing.Point(69, 153);
            this.btn_In.Name = "btn_In";
            this.btn_In.Size = new System.Drawing.Size(31, 28);
            this.btn_In.TabIndex = 34;
            this.btn_In.Tag = "11";
            this.btn_In.Text = "-";
            this.btn_In.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(8, 162);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(29, 12);
            this.label8.TabIndex = 33;
            this.label8.Text = "Zoom";
            // 
            // btn_Far
            // 
            this.btn_Far.AutoSize = true;
            this.btn_Far.Location = new System.Drawing.Point(102, 123);
            this.btn_Far.Name = "btn_Far";
            this.btn_Far.Size = new System.Drawing.Size(31, 28);
            this.btn_Far.TabIndex = 32;
            this.btn_Far.Tag = "10";
            this.btn_Far.Text = "+";
            this.btn_Far.UseVisualStyleBackColor = true;
            // 
            // btn_Near
            // 
            this.btn_Near.AutoSize = true;
            this.btn_Near.Location = new System.Drawing.Point(69, 123);
            this.btn_Near.Name = "btn_Near";
            this.btn_Near.Size = new System.Drawing.Size(31, 28);
            this.btn_Near.TabIndex = 31;
            this.btn_Near.Tag = "9";
            this.btn_Near.Text = "-";
            this.btn_Near.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(8, 130);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(35, 12);
            this.label7.TabIndex = 30;
            this.label7.Text = "Focus";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(126, 17);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(35, 12);
            this.label6.TabIndex = 29;
            this.label6.Text = "Speed";
            // 
            // btn_PTZ3
            // 
            this.btn_PTZ3.Image = global::Demo.Properties.Resources.bmp00007;
            this.btn_PTZ3.Location = new System.Drawing.Point(68, 82);
            this.btn_PTZ3.Name = "btn_PTZ3";
            this.btn_PTZ3.Size = new System.Drawing.Size(30, 31);
            this.btn_PTZ3.TabIndex = 8;
            this.btn_PTZ3.Tag = "8";
            this.btn_PTZ3.UseVisualStyleBackColor = true;
            // 
            // tkbar_Speed
            // 
            this.tkbar_Speed.Location = new System.Drawing.Point(126, 31);
            this.tkbar_Speed.Maximum = 8;
            this.tkbar_Speed.Name = "tkbar_Speed";
            this.tkbar_Speed.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.tkbar_Speed.Size = new System.Drawing.Size(45, 82);
            this.tkbar_Speed.TabIndex = 28;
            // 
            // btn_PTZ2
            // 
            this.btn_PTZ2.Image = global::Demo.Properties.Resources.bmp00006;
            this.btn_PTZ2.Location = new System.Drawing.Point(39, 82);
            this.btn_PTZ2.Name = "btn_PTZ2";
            this.btn_PTZ2.Size = new System.Drawing.Size(30, 31);
            this.btn_PTZ2.TabIndex = 7;
            this.btn_PTZ2.Tag = "4";
            this.btn_PTZ2.UseVisualStyleBackColor = true;
            // 
            // btn_PTZ1
            // 
            this.btn_PTZ1.Image = global::Demo.Properties.Resources.bmp00005;
            this.btn_PTZ1.Location = new System.Drawing.Point(9, 82);
            this.btn_PTZ1.Name = "btn_PTZ1";
            this.btn_PTZ1.Size = new System.Drawing.Size(30, 31);
            this.btn_PTZ1.TabIndex = 6;
            this.btn_PTZ1.Tag = "6";
            this.btn_PTZ1.UseVisualStyleBackColor = true;
            // 
            // btn_PTZ6
            // 
            this.btn_PTZ6.Image = global::Demo.Properties.Resources.bitmap_p;
            this.btn_PTZ6.Location = new System.Drawing.Point(68, 52);
            this.btn_PTZ6.Name = "btn_PTZ6";
            this.btn_PTZ6.Size = new System.Drawing.Size(30, 31);
            this.btn_PTZ6.TabIndex = 5;
            this.btn_PTZ6.Tag = "2";
            this.btn_PTZ6.UseVisualStyleBackColor = true;
            // 
            // btn_PTZ5
            // 
            this.btn_PTZ5.Image = global::Demo.Properties.Resources.bitmap1;
            this.btn_PTZ5.Location = new System.Drawing.Point(39, 52);
            this.btn_PTZ5.Name = "btn_PTZ5";
            this.btn_PTZ5.Size = new System.Drawing.Size(30, 31);
            this.btn_PTZ5.TabIndex = 4;
            this.btn_PTZ5.Tag = "0";
            this.btn_PTZ5.UseVisualStyleBackColor = true;
            // 
            // btn_PTZ4
            // 
            this.btn_PTZ4.Image = global::Demo.Properties.Resources.bmp00004;
            this.btn_PTZ4.Location = new System.Drawing.Point(9, 52);
            this.btn_PTZ4.Name = "btn_PTZ4";
            this.btn_PTZ4.Size = new System.Drawing.Size(30, 31);
            this.btn_PTZ4.TabIndex = 3;
            this.btn_PTZ4.Tag = "1";
            this.btn_PTZ4.UseVisualStyleBackColor = true;
            // 
            // btn_PTZ9
            // 
            this.btn_PTZ9.Image = global::Demo.Properties.Resources.bmp00003;
            this.btn_PTZ9.Location = new System.Drawing.Point(68, 22);
            this.btn_PTZ9.Name = "btn_PTZ9";
            this.btn_PTZ9.Size = new System.Drawing.Size(30, 31);
            this.btn_PTZ9.TabIndex = 2;
            this.btn_PTZ9.Tag = "7";
            this.btn_PTZ9.UseVisualStyleBackColor = true;
            // 
            // btn_PTZ8
            // 
            this.btn_PTZ8.Image = global::Demo.Properties.Resources.bmp00002;
            this.btn_PTZ8.Location = new System.Drawing.Point(39, 22);
            this.btn_PTZ8.Name = "btn_PTZ8";
            this.btn_PTZ8.Size = new System.Drawing.Size(30, 31);
            this.btn_PTZ8.TabIndex = 1;
            this.btn_PTZ8.Tag = "3";
            this.btn_PTZ8.UseVisualStyleBackColor = true;
            // 
            // btn_PTZ7
            // 
            this.btn_PTZ7.Image = global::Demo.Properties.Resources.bmp00001;
            this.btn_PTZ7.Location = new System.Drawing.Point(9, 22);
            this.btn_PTZ7.Name = "btn_PTZ7";
            this.btn_PTZ7.Size = new System.Drawing.Size(30, 31);
            this.btn_PTZ7.TabIndex = 0;
            this.btn_PTZ7.Tag = "5";
            this.btn_PTZ7.UseVisualStyleBackColor = true;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.Black;
            this.panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel4.ForeColor = System.Drawing.SystemColors.ControlText;
            this.panel4.Location = new System.Drawing.Point(482, 319);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(480, 314);
            this.panel4.TabIndex = 7;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Black;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.ForeColor = System.Drawing.SystemColors.ControlText;
            this.panel3.Location = new System.Drawing.Point(3, 319);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(480, 314);
            this.panel3.TabIndex = 6;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Black;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.panel2.Location = new System.Drawing.Point(482, 6);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(480, 314);
            this.panel2.TabIndex = 5;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Black;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.panel1.Location = new System.Drawing.Point(3, 6);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(480, 314);
            this.panel1.TabIndex = 4;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.tb_PlateNo);
            this.tabPage2.Controls.Add(this.label44);
            this.tabPage2.Controls.Add(this.label43);
            this.tabPage2.Controls.Add(this.cmb_VehicleListType);
            this.tabPage2.Controls.Add(this.cb_DisplaySource);
            this.tabPage2.Controls.Add(this.pb_SourceVehicle);
            this.tabPage2.Controls.Add(this.pb_SnapVehicle);
            this.tabPage2.Controls.Add(this.label40);
            this.tabPage2.Controls.Add(this.gpb_Backup);
            this.tabPage2.Controls.Add(this.gpb_EventType);
            this.tabPage2.Controls.Add(this.btn_Search);
            this.tabPage2.Controls.Add(this.dtp_Date);
            this.tabPage2.Controls.Add(this.cmb_CHNN);
            this.tabPage2.Controls.Add(this.tabControl2);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1238, 661);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Search/Backup";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // tb_PlateNo
            // 
            this.tb_PlateNo.Location = new System.Drawing.Point(971, 68);
            this.tb_PlateNo.Name = "tb_PlateNo";
            this.tb_PlateNo.Size = new System.Drawing.Size(127, 21);
            this.tb_PlateNo.TabIndex = 40;
            this.tb_PlateNo.Visible = false;
            // 
            // label44
            // 
            this.label44.AutoSize = true;
            this.label44.Location = new System.Drawing.Point(906, 71);
            this.label44.Name = "label44";
            this.label44.Size = new System.Drawing.Size(59, 12);
            this.label44.TabIndex = 39;
            this.label44.Text = "Plate No:";
            this.label44.Visible = false;
            // 
            // label43
            // 
            this.label43.AutoSize = true;
            this.label43.Location = new System.Drawing.Point(714, 71);
            this.label43.Name = "label43";
            this.label43.Size = new System.Drawing.Size(59, 12);
            this.label43.TabIndex = 38;
            this.label43.Text = "ListType:";
            this.label43.Visible = false;
            // 
            // cmb_VehicleListType
            // 
            this.cmb_VehicleListType.FormattingEnabled = true;
            this.cmb_VehicleListType.Items.AddRange(new object[] {
            "allList",
            "blackList",
            "whiteList",
            "strangerList"});
            this.cmb_VehicleListType.Location = new System.Drawing.Point(779, 68);
            this.cmb_VehicleListType.Name = "cmb_VehicleListType";
            this.cmb_VehicleListType.Size = new System.Drawing.Size(121, 20);
            this.cmb_VehicleListType.TabIndex = 37;
            this.cmb_VehicleListType.Visible = false;
            // 
            // cb_DisplaySource
            // 
            this.cb_DisplaySource.AutoSize = true;
            this.cb_DisplaySource.Location = new System.Drawing.Point(945, 212);
            this.cb_DisplaySource.Name = "cb_DisplaySource";
            this.cb_DisplaySource.Size = new System.Drawing.Size(108, 16);
            this.cb_DisplaySource.TabIndex = 36;
            this.cb_DisplaySource.Text = "Display Source";
            this.cb_DisplaySource.UseVisualStyleBackColor = true;
            this.cb_DisplaySource.Visible = false;
            // 
            // pb_SourceVehicle
            // 
            this.pb_SourceVehicle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pb_SourceVehicle.Location = new System.Drawing.Point(901, 234);
            this.pb_SourceVehicle.Name = "pb_SourceVehicle";
            this.pb_SourceVehicle.Size = new System.Drawing.Size(243, 223);
            this.pb_SourceVehicle.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pb_SourceVehicle.TabIndex = 35;
            this.pb_SourceVehicle.TabStop = false;
            this.pb_SourceVehicle.Visible = false;
            // 
            // pb_SnapVehicle
            // 
            this.pb_SnapVehicle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pb_SnapVehicle.Location = new System.Drawing.Point(740, 307);
            this.pb_SnapVehicle.Name = "pb_SnapVehicle";
            this.pb_SnapVehicle.Size = new System.Drawing.Size(131, 150);
            this.pb_SnapVehicle.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pb_SnapVehicle.TabIndex = 34;
            this.pb_SnapVehicle.TabStop = false;
            this.pb_SnapVehicle.Visible = false;
            // 
            // label40
            // 
            this.label40.AutoSize = true;
            this.label40.Location = new System.Drawing.Point(14, 509);
            this.label40.Name = "label40";
            this.label40.Size = new System.Drawing.Size(287, 12);
            this.label40.TabIndex = 19;
            this.label40.Text = "Tips:Double click the searched item to playback";
            // 
            // gpb_Backup
            // 
            this.gpb_Backup.Controls.Add(this.label39);
            this.gpb_Backup.Controls.Add(this.groupBox12);
            this.gpb_Backup.Controls.Add(this.tb_BackupPath);
            this.gpb_Backup.Controls.Add(this.label16);
            this.gpb_Backup.Controls.Add(this.btn_Backup);
            this.gpb_Backup.Controls.Add(this.btn_Browser);
            this.gpb_Backup.Location = new System.Drawing.Point(524, 326);
            this.gpb_Backup.Name = "gpb_Backup";
            this.gpb_Backup.Size = new System.Drawing.Size(529, 195);
            this.gpb_Backup.TabIndex = 18;
            this.gpb_Backup.TabStop = false;
            // 
            // label39
            // 
            this.label39.AutoSize = true;
            this.label39.Location = new System.Drawing.Point(224, 48);
            this.label39.Name = "label39";
            this.label39.Size = new System.Drawing.Size(89, 12);
            this.label39.TabIndex = 19;
            this.label39.Text = "Backup process";
            // 
            // groupBox12
            // 
            this.groupBox12.Controls.Add(this.rb_SubStream);
            this.groupBox12.Controls.Add(this.rb_MainStream);
            this.groupBox12.Controls.Add(this.btn_Playback);
            this.groupBox12.Controls.Add(this.label92);
            this.groupBox12.Controls.Add(this.btn_BackupEx);
            this.groupBox12.Controls.Add(this.label91);
            this.groupBox12.Controls.Add(this.label89);
            this.groupBox12.Controls.Add(this.dtp_BackupEndTime);
            this.groupBox12.Controls.Add(this.dtp_BackupStartTime);
            this.groupBox12.Location = new System.Drawing.Point(16, 91);
            this.groupBox12.Name = "groupBox12";
            this.groupBox12.Size = new System.Drawing.Size(507, 94);
            this.groupBox12.TabIndex = 28;
            this.groupBox12.TabStop = false;
            this.groupBox12.Text = "Playback && Backup EX";
            // 
            // rb_SubStream
            // 
            this.rb_SubStream.AutoSize = true;
            this.rb_SubStream.Location = new System.Drawing.Point(14, 57);
            this.rb_SubStream.Name = "rb_SubStream";
            this.rb_SubStream.Size = new System.Drawing.Size(77, 16);
            this.rb_SubStream.TabIndex = 27;
            this.rb_SubStream.Text = "SubStream";
            this.rb_SubStream.UseVisualStyleBackColor = true;
            // 
            // rb_MainStream
            // 
            this.rb_MainStream.AutoSize = true;
            this.rb_MainStream.Checked = true;
            this.rb_MainStream.Location = new System.Drawing.Point(14, 32);
            this.rb_MainStream.Name = "rb_MainStream";
            this.rb_MainStream.Size = new System.Drawing.Size(83, 16);
            this.rb_MainStream.TabIndex = 26;
            this.rb_MainStream.TabStop = true;
            this.rb_MainStream.Text = "MainStream";
            this.rb_MainStream.UseVisualStyleBackColor = true;
            // 
            // btn_Playback
            // 
            this.btn_Playback.Location = new System.Drawing.Point(321, 30);
            this.btn_Playback.Name = "btn_Playback";
            this.btn_Playback.Size = new System.Drawing.Size(75, 21);
            this.btn_Playback.TabIndex = 25;
            this.btn_Playback.Text = "Playback";
            this.btn_Playback.UseVisualStyleBackColor = true;
            this.btn_Playback.Click += new System.EventHandler(this.btn_Playback_Click);
            // 
            // label92
            // 
            this.label92.AutoSize = true;
            this.label92.Location = new System.Drawing.Point(402, 59);
            this.label92.Name = "label92";
            this.label92.Size = new System.Drawing.Size(89, 12);
            this.label92.TabIndex = 24;
            this.label92.Text = "Backup process";
            // 
            // btn_BackupEx
            // 
            this.btn_BackupEx.Location = new System.Drawing.Point(321, 55);
            this.btn_BackupEx.Name = "btn_BackupEx";
            this.btn_BackupEx.Size = new System.Drawing.Size(75, 21);
            this.btn_BackupEx.TabIndex = 19;
            this.btn_BackupEx.Text = "BackupEx";
            this.btn_BackupEx.UseVisualStyleBackColor = true;
            this.btn_BackupEx.Click += new System.EventHandler(this.btn_BackupEx_Click);
            // 
            // label91
            // 
            this.label91.AutoSize = true;
            this.label91.Location = new System.Drawing.Point(107, 58);
            this.label91.Name = "label91";
            this.label91.Size = new System.Drawing.Size(23, 12);
            this.label91.TabIndex = 23;
            this.label91.Text = "end";
            // 
            // label89
            // 
            this.label89.AutoSize = true;
            this.label89.Location = new System.Drawing.Point(107, 34);
            this.label89.Name = "label89";
            this.label89.Size = new System.Drawing.Size(35, 12);
            this.label89.TabIndex = 22;
            this.label89.Text = "start";
            // 
            // dtp_BackupEndTime
            // 
            this.dtp_BackupEndTime.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dtp_BackupEndTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_BackupEndTime.Location = new System.Drawing.Point(148, 53);
            this.dtp_BackupEndTime.Name = "dtp_BackupEndTime";
            this.dtp_BackupEndTime.Size = new System.Drawing.Size(149, 21);
            this.dtp_BackupEndTime.TabIndex = 21;
            // 
            // dtp_BackupStartTime
            // 
            this.dtp_BackupStartTime.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dtp_BackupStartTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_BackupStartTime.Location = new System.Drawing.Point(148, 29);
            this.dtp_BackupStartTime.Name = "dtp_BackupStartTime";
            this.dtp_BackupStartTime.Size = new System.Drawing.Size(149, 21);
            this.dtp_BackupStartTime.TabIndex = 20;
            // 
            // tb_BackupPath
            // 
            this.tb_BackupPath.Location = new System.Drawing.Point(17, 43);
            this.tb_BackupPath.Name = "tb_BackupPath";
            this.tb_BackupPath.Size = new System.Drawing.Size(62, 21);
            this.tb_BackupPath.TabIndex = 19;
            this.tb_BackupPath.Text = "D:\\";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(15, 20);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(59, 12);
            this.label16.TabIndex = 18;
            this.label16.Text = "Save Path";
            // 
            // btn_Backup
            // 
            this.btn_Backup.Location = new System.Drawing.Point(148, 43);
            this.btn_Backup.Name = "btn_Backup";
            this.btn_Backup.Size = new System.Drawing.Size(61, 23);
            this.btn_Backup.TabIndex = 17;
            this.btn_Backup.Text = "Backup";
            this.btn_Backup.UseVisualStyleBackColor = true;
            this.btn_Backup.Click += new System.EventHandler(this.btn_Backup_Click);
            // 
            // btn_Browser
            // 
            this.btn_Browser.Location = new System.Drawing.Point(94, 43);
            this.btn_Browser.Name = "btn_Browser";
            this.btn_Browser.Size = new System.Drawing.Size(30, 23);
            this.btn_Browser.TabIndex = 15;
            this.btn_Browser.Text = "...";
            this.btn_Browser.UseVisualStyleBackColor = true;
            this.btn_Browser.Click += new System.EventHandler(this.btn_Browser_Click);
            // 
            // gpb_EventType
            // 
            this.gpb_EventType.Controls.Add(this.rb_All);
            this.gpb_EventType.Controls.Add(this.gpb_LockFile);
            this.gpb_EventType.Controls.Add(this.rb_Sensor);
            this.gpb_EventType.Controls.Add(this.rb_Motion);
            this.gpb_EventType.Location = new System.Drawing.Point(525, 154);
            this.gpb_EventType.Name = "gpb_EventType";
            this.gpb_EventType.Size = new System.Drawing.Size(144, 166);
            this.gpb_EventType.TabIndex = 13;
            this.gpb_EventType.TabStop = false;
            this.gpb_EventType.Visible = false;
            // 
            // rb_All
            // 
            this.rb_All.AutoSize = true;
            this.rb_All.Location = new System.Drawing.Point(20, 123);
            this.rb_All.Name = "rb_All";
            this.rb_All.Size = new System.Drawing.Size(41, 16);
            this.rb_All.TabIndex = 2;
            this.rb_All.Text = "All";
            this.rb_All.UseVisualStyleBackColor = true;
            // 
            // gpb_LockFile
            // 
            this.gpb_LockFile.Location = new System.Drawing.Point(0, 0);
            this.gpb_LockFile.Name = "gpb_LockFile";
            this.gpb_LockFile.Size = new System.Drawing.Size(144, 166);
            this.gpb_LockFile.TabIndex = 14;
            this.gpb_LockFile.TabStop = false;
            // 
            // rb_Sensor
            // 
            this.rb_Sensor.AutoSize = true;
            this.rb_Sensor.Location = new System.Drawing.Point(20, 75);
            this.rb_Sensor.Name = "rb_Sensor";
            this.rb_Sensor.Size = new System.Drawing.Size(59, 16);
            this.rb_Sensor.TabIndex = 1;
            this.rb_Sensor.Text = "Sensor";
            this.rb_Sensor.UseVisualStyleBackColor = true;
            // 
            // rb_Motion
            // 
            this.rb_Motion.AutoSize = true;
            this.rb_Motion.Checked = true;
            this.rb_Motion.Location = new System.Drawing.Point(20, 26);
            this.rb_Motion.Name = "rb_Motion";
            this.rb_Motion.Size = new System.Drawing.Size(59, 16);
            this.rb_Motion.TabIndex = 0;
            this.rb_Motion.TabStop = true;
            this.rb_Motion.Text = "Motion";
            this.rb_Motion.UseVisualStyleBackColor = true;
            // 
            // btn_Search
            // 
            this.btn_Search.Location = new System.Drawing.Point(523, 120);
            this.btn_Search.Name = "btn_Search";
            this.btn_Search.Size = new System.Drawing.Size(75, 23);
            this.btn_Search.TabIndex = 12;
            this.btn_Search.Text = "Search";
            this.btn_Search.UseVisualStyleBackColor = true;
            this.btn_Search.Click += new System.EventHandler(this.btn_Search_Click);
            // 
            // dtp_Date
            // 
            this.dtp_Date.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dtp_Date.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_Date.Location = new System.Drawing.Point(525, 65);
            this.dtp_Date.Name = "dtp_Date";
            this.dtp_Date.Size = new System.Drawing.Size(157, 21);
            this.dtp_Date.TabIndex = 11;
            // 
            // cmb_CHNN
            // 
            this.cmb_CHNN.FormattingEnabled = true;
            this.cmb_CHNN.Location = new System.Drawing.Point(525, 28);
            this.cmb_CHNN.Name = "cmb_CHNN";
            this.cmb_CHNN.Size = new System.Drawing.Size(93, 20);
            this.cmb_CHNN.TabIndex = 10;
            // 
            // tabControl2
            // 
            this.tabControl2.Controls.Add(this.tabPage6);
            this.tabControl2.Controls.Add(this.tabPage7);
            this.tabControl2.Controls.Add(this.tabPage8);
            this.tabControl2.Controls.Add(this.tabPage9);
            this.tabControl2.Controls.Add(this.tabPage10);
            this.tabControl2.Controls.Add(this.tabPage16);
            this.tabControl2.Location = new System.Drawing.Point(6, 6);
            this.tabControl2.Name = "tabControl2";
            this.tabControl2.SelectedIndex = 0;
            this.tabControl2.Size = new System.Drawing.Size(472, 487);
            this.tabControl2.TabIndex = 0;
            this.tabControl2.SelectedIndexChanged += new System.EventHandler(this.tabControl2_SelectedIndexChanged);
            // 
            // tabPage6
            // 
            this.tabPage6.Controls.Add(this.lv_File);
            this.tabPage6.Location = new System.Drawing.Point(4, 22);
            this.tabPage6.Name = "tabPage6";
            this.tabPage6.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage6.Size = new System.Drawing.Size(464, 461);
            this.tabPage6.TabIndex = 0;
            this.tabPage6.Text = "File";
            this.tabPage6.UseVisualStyleBackColor = true;
            // 
            // lv_File
            // 
            this.lv_File.CheckBoxes = true;
            this.lv_File.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4,
            this.columnHeader5});
            this.lv_File.FullRowSelect = true;
            this.lv_File.GridLines = true;
            this.lv_File.HideSelection = false;
            this.lv_File.Location = new System.Drawing.Point(6, 6);
            this.lv_File.Name = "lv_File";
            this.lv_File.Size = new System.Drawing.Size(452, 449);
            this.lv_File.TabIndex = 0;
            this.lv_File.UseCompatibleStateImageBehavior = false;
            this.lv_File.View = System.Windows.Forms.View.Details;
            this.lv_File.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lv_File_MouseDoubleClick);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Select";
            this.columnHeader1.Width = 50;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Channel";
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Start Time";
            this.columnHeader3.Width = 140;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "Stop Time";
            this.columnHeader4.Width = 140;
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "Status";
            // 
            // tabPage7
            // 
            this.tabPage7.Controls.Add(this.lv_Event);
            this.tabPage7.Location = new System.Drawing.Point(4, 22);
            this.tabPage7.Name = "tabPage7";
            this.tabPage7.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage7.Size = new System.Drawing.Size(464, 461);
            this.tabPage7.TabIndex = 1;
            this.tabPage7.Text = "Event";
            this.tabPage7.UseVisualStyleBackColor = true;
            // 
            // lv_Event
            // 
            this.lv_Event.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader7,
            this.columnHeader8,
            this.columnHeader9,
            this.columnHeader21});
            this.lv_Event.FullRowSelect = true;
            this.lv_Event.GridLines = true;
            this.lv_Event.HideSelection = false;
            this.lv_Event.Location = new System.Drawing.Point(6, 6);
            this.lv_Event.Name = "lv_Event";
            this.lv_Event.Size = new System.Drawing.Size(452, 449);
            this.lv_Event.TabIndex = 1;
            this.lv_Event.UseCompatibleStateImageBehavior = false;
            this.lv_Event.View = System.Windows.Forms.View.Details;
            this.lv_Event.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lv_Event_MouseDoubleClick);
            // 
            // columnHeader7
            // 
            this.columnHeader7.Text = "Channel";
            // 
            // columnHeader8
            // 
            this.columnHeader8.Text = "Start Time";
            this.columnHeader8.Width = 140;
            // 
            // columnHeader9
            // 
            this.columnHeader9.Text = "Stop Time";
            this.columnHeader9.Width = 140;
            // 
            // columnHeader21
            // 
            this.columnHeader21.Text = "Type";
            this.columnHeader21.Width = 120;
            // 
            // tabPage8
            // 
            this.tabPage8.Controls.Add(this.lv_Time);
            this.tabPage8.Location = new System.Drawing.Point(4, 22);
            this.tabPage8.Name = "tabPage8";
            this.tabPage8.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage8.Size = new System.Drawing.Size(464, 461);
            this.tabPage8.TabIndex = 2;
            this.tabPage8.Text = "Time";
            this.tabPage8.UseVisualStyleBackColor = true;
            // 
            // lv_Time
            // 
            this.lv_Time.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader12,
            this.columnHeader13,
            this.columnHeader14});
            this.lv_Time.FullRowSelect = true;
            this.lv_Time.GridLines = true;
            this.lv_Time.HideSelection = false;
            this.lv_Time.Location = new System.Drawing.Point(6, 6);
            this.lv_Time.Name = "lv_Time";
            this.lv_Time.Size = new System.Drawing.Size(452, 449);
            this.lv_Time.TabIndex = 1;
            this.lv_Time.UseCompatibleStateImageBehavior = false;
            this.lv_Time.View = System.Windows.Forms.View.Details;
            this.lv_Time.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lv_Time_MouseDoubleClick);
            // 
            // columnHeader12
            // 
            this.columnHeader12.Text = "Channel";
            // 
            // columnHeader13
            // 
            this.columnHeader13.Text = "Start Time";
            this.columnHeader13.Width = 140;
            // 
            // columnHeader14
            // 
            this.columnHeader14.Text = "Stop Time";
            this.columnHeader14.Width = 140;
            // 
            // tabPage9
            // 
            this.tabPage9.Controls.Add(this.lv_Date);
            this.tabPage9.Location = new System.Drawing.Point(4, 22);
            this.tabPage9.Name = "tabPage9";
            this.tabPage9.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage9.Size = new System.Drawing.Size(464, 461);
            this.tabPage9.TabIndex = 3;
            this.tabPage9.Text = "Date";
            this.tabPage9.UseVisualStyleBackColor = true;
            // 
            // lv_Date
            // 
            this.lv_Date.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader17,
            this.columnHeader18,
            this.columnHeader19});
            this.lv_Date.FullRowSelect = true;
            this.lv_Date.GridLines = true;
            this.lv_Date.HideSelection = false;
            this.lv_Date.Location = new System.Drawing.Point(6, 6);
            this.lv_Date.Name = "lv_Date";
            this.lv_Date.Size = new System.Drawing.Size(452, 449);
            this.lv_Date.TabIndex = 1;
            this.lv_Date.UseCompatibleStateImageBehavior = false;
            this.lv_Date.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader17
            // 
            this.columnHeader17.Text = "Year";
            // 
            // columnHeader18
            // 
            this.columnHeader18.Text = "Month";
            this.columnHeader18.Width = 140;
            // 
            // columnHeader19
            // 
            this.columnHeader19.Text = "Day";
            this.columnHeader19.Width = 140;
            // 
            // tabPage10
            // 
            this.tabPage10.Controls.Add(this.lv_pics);
            this.tabPage10.Location = new System.Drawing.Point(4, 22);
            this.tabPage10.Name = "tabPage10";
            this.tabPage10.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage10.Size = new System.Drawing.Size(464, 461);
            this.tabPage10.TabIndex = 4;
            this.tabPage10.Text = "Picture";
            this.tabPage10.UseVisualStyleBackColor = true;
            // 
            // lv_pics
            // 
            this.lv_pics.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader6,
            this.columnHeader10,
            this.columnHeader11});
            this.lv_pics.FullRowSelect = true;
            this.lv_pics.GridLines = true;
            this.lv_pics.HideSelection = false;
            this.lv_pics.Location = new System.Drawing.Point(6, 6);
            this.lv_pics.Name = "lv_pics";
            this.lv_pics.Size = new System.Drawing.Size(452, 449);
            this.lv_pics.TabIndex = 2;
            this.lv_pics.UseCompatibleStateImageBehavior = false;
            this.lv_pics.View = System.Windows.Forms.View.Details;
            this.lv_pics.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lv_pics_MouseDoubleClick);
            // 
            // columnHeader6
            // 
            this.columnHeader6.Text = "Channel";
            // 
            // columnHeader10
            // 
            this.columnHeader10.Text = "Type";
            this.columnHeader10.Width = 140;
            // 
            // columnHeader11
            // 
            this.columnHeader11.Text = "SnapTime";
            this.columnHeader11.Width = 140;
            // 
            // tabPage16
            // 
            this.tabPage16.Controls.Add(this.lv_IPCVehicle);
            this.tabPage16.Location = new System.Drawing.Point(4, 22);
            this.tabPage16.Name = "tabPage16";
            this.tabPage16.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage16.Size = new System.Drawing.Size(464, 461);
            this.tabPage16.TabIndex = 5;
            this.tabPage16.Text = "IPC vehicle picture";
            this.tabPage16.UseVisualStyleBackColor = true;
            // 
            // lv_IPCVehicle
            // 
            this.lv_IPCVehicle.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader46,
            this.columnHeader47,
            this.columnHeader48});
            this.lv_IPCVehicle.FullRowSelect = true;
            this.lv_IPCVehicle.GridLines = true;
            this.lv_IPCVehicle.HideSelection = false;
            this.lv_IPCVehicle.Location = new System.Drawing.Point(6, 6);
            this.lv_IPCVehicle.Name = "lv_IPCVehicle";
            this.lv_IPCVehicle.Size = new System.Drawing.Size(452, 449);
            this.lv_IPCVehicle.TabIndex = 3;
            this.lv_IPCVehicle.UseCompatibleStateImageBehavior = false;
            this.lv_IPCVehicle.View = System.Windows.Forms.View.Details;
            this.lv_IPCVehicle.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lv_IPCVehicle_MouseDoubleClick);
            // 
            // columnHeader46
            // 
            this.columnHeader46.Text = "Vehicle ID Type";
            this.columnHeader46.Width = 120;
            // 
            // columnHeader47
            // 
            this.columnHeader47.Text = "Time";
            this.columnHeader47.Width = 140;
            // 
            // columnHeader48
            // 
            this.columnHeader48.Text = "Plate";
            this.columnHeader48.Width = 100;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.btn_Logout);
            this.tabPage3.Controls.Add(this.btn_SendTransparent);
            this.tabPage3.Controls.Add(this.btn_ChangeTime);
            this.tabPage3.Controls.Add(this.dateTimePicker1);
            this.tabPage3.Controls.Add(this.tb_RecvXml);
            this.tabPage3.Controls.Add(this.label21);
            this.tabPage3.Controls.Add(this.tb_SendXml);
            this.tabPage3.Controls.Add(this.label19);
            this.tabPage3.Controls.Add(this.label20);
            this.tabPage3.Controls.Add(this.tb_SendUrl);
            this.tabPage3.Controls.Add(this.btn_SendXml);
            this.tabPage3.Controls.Add(this.btn_GetDeviceIpCamInfo);
            this.tabPage3.Controls.Add(this.btn_SetDeviceName);
            this.tabPage3.Controls.Add(this.btn_GetDevice);
            this.tabPage3.Controls.Add(this.btn_Config_Save);
            this.tabPage3.Controls.Add(this.btn_Config_Get);
            this.tabPage3.Controls.Add(this.btn_Config_Default);
            this.tabPage3.Controls.Add(this.btn_Enter_Exit_Config);
            this.tabPage3.Controls.Add(this.btn_Upgrade);
            this.tabPage3.Controls.Add(this.label18);
            this.tabPage3.Controls.Add(this.label17);
            this.tabPage3.Controls.Add(this.tb_UpgradeFilePath);
            this.tabPage3.Controls.Add(this.btn_Upgrade_Path_Browse);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(1238, 661);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Config";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // btn_Logout
            // 
            this.btn_Logout.Location = new System.Drawing.Point(9, 528);
            this.btn_Logout.Name = "btn_Logout";
            this.btn_Logout.Size = new System.Drawing.Size(75, 21);
            this.btn_Logout.TabIndex = 60;
            this.btn_Logout.Text = "Log Out";
            this.btn_Logout.UseVisualStyleBackColor = true;
            this.btn_Logout.Click += new System.EventHandler(this.btn_Logout_Click);
            // 
            // btn_SendTransparent
            // 
            this.btn_SendTransparent.Location = new System.Drawing.Point(1103, 36);
            this.btn_SendTransparent.Name = "btn_SendTransparent";
            this.btn_SendTransparent.Size = new System.Drawing.Size(109, 21);
            this.btn_SendTransparent.TabIndex = 59;
            this.btn_SendTransparent.Text = "TransparentConfig";
            this.btn_SendTransparent.UseVisualStyleBackColor = true;
            this.btn_SendTransparent.Click += new System.EventHandler(this.btn_SendTransparent_Click);
            // 
            // btn_ChangeTime
            // 
            this.btn_ChangeTime.Location = new System.Drawing.Point(497, 305);
            this.btn_ChangeTime.Name = "btn_ChangeTime";
            this.btn_ChangeTime.Size = new System.Drawing.Size(109, 23);
            this.btn_ChangeTime.TabIndex = 58;
            this.btn_ChangeTime.Text = "ChangeDeviceTime";
            this.btn_ChangeTime.UseVisualStyleBackColor = true;
            this.btn_ChangeTime.Click += new System.EventHandler(this.btn_ChangeTime_Click);
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(366, 307);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(125, 21);
            this.dateTimePicker1.TabIndex = 57;
            // 
            // tb_RecvXml
            // 
            this.tb_RecvXml.Location = new System.Drawing.Point(655, 320);
            this.tb_RecvXml.MaxLength = 6553666;
            this.tb_RecvXml.Multiline = true;
            this.tb_RecvXml.Name = "tb_RecvXml";
            this.tb_RecvXml.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.tb_RecvXml.Size = new System.Drawing.Size(489, 190);
            this.tb_RecvXml.TabIndex = 55;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(653, 291);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(53, 12);
            this.label21.TabIndex = 56;
            this.label21.Text = "response";
            // 
            // tb_SendXml
            // 
            this.tb_SendXml.Location = new System.Drawing.Point(655, 75);
            this.tb_SendXml.MaxLength = 6553666;
            this.tb_SendXml.Multiline = true;
            this.tb_SendXml.Name = "tb_SendXml";
            this.tb_SendXml.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.tb_SendXml.Size = new System.Drawing.Size(489, 190);
            this.tb_SendXml.TabIndex = 37;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(653, 46);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(23, 12);
            this.label19.TabIndex = 54;
            this.label19.Text = "XML";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(653, 11);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(53, 12);
            this.label20.TabIndex = 53;
            this.label20.Text = "URL head";
            // 
            // tb_SendUrl
            // 
            this.tb_SendUrl.Location = new System.Drawing.Point(723, 8);
            this.tb_SendUrl.Name = "tb_SendUrl";
            this.tb_SendUrl.Size = new System.Drawing.Size(374, 21);
            this.tb_SendUrl.TabIndex = 52;
            // 
            // btn_SendXml
            // 
            this.btn_SendXml.Location = new System.Drawing.Point(1103, 6);
            this.btn_SendXml.Name = "btn_SendXml";
            this.btn_SendXml.Size = new System.Drawing.Size(75, 23);
            this.btn_SendXml.TabIndex = 51;
            this.btn_SendXml.Text = "Send";
            this.btn_SendXml.UseVisualStyleBackColor = true;
            this.btn_SendXml.Click += new System.EventHandler(this.btn_SendXml_Click);
            // 
            // btn_GetDeviceIpCamInfo
            // 
            this.btn_GetDeviceIpCamInfo.Location = new System.Drawing.Point(497, 256);
            this.btn_GetDeviceIpCamInfo.Name = "btn_GetDeviceIpCamInfo";
            this.btn_GetDeviceIpCamInfo.Size = new System.Drawing.Size(109, 23);
            this.btn_GetDeviceIpCamInfo.TabIndex = 50;
            this.btn_GetDeviceIpCamInfo.Text = "GetIpcInfo";
            this.btn_GetDeviceIpCamInfo.UseVisualStyleBackColor = true;
            this.btn_GetDeviceIpCamInfo.Click += new System.EventHandler(this.btn_GetDeviceIpCamInfo_Click);
            // 
            // btn_SetDeviceName
            // 
            this.btn_SetDeviceName.Location = new System.Drawing.Point(497, 227);
            this.btn_SetDeviceName.Name = "btn_SetDeviceName";
            this.btn_SetDeviceName.Size = new System.Drawing.Size(109, 23);
            this.btn_SetDeviceName.TabIndex = 49;
            this.btn_SetDeviceName.Text = "SetChannelName";
            this.btn_SetDeviceName.UseVisualStyleBackColor = true;
            this.btn_SetDeviceName.Visible = false;
            // 
            // btn_GetDevice
            // 
            this.btn_GetDevice.Location = new System.Drawing.Point(497, 198);
            this.btn_GetDevice.Name = "btn_GetDevice";
            this.btn_GetDevice.Size = new System.Drawing.Size(109, 23);
            this.btn_GetDevice.TabIndex = 48;
            this.btn_GetDevice.Text = "GetChannelName";
            this.btn_GetDevice.UseVisualStyleBackColor = true;
            this.btn_GetDevice.Visible = false;
            this.btn_GetDevice.Click += new System.EventHandler(this.btn_GetDevice_Click);
            // 
            // btn_Config_Save
            // 
            this.btn_Config_Save.Location = new System.Drawing.Point(351, 93);
            this.btn_Config_Save.Name = "btn_Config_Save";
            this.btn_Config_Save.Size = new System.Drawing.Size(109, 23);
            this.btn_Config_Save.TabIndex = 44;
            this.btn_Config_Save.Text = "Save Config";
            this.btn_Config_Save.UseVisualStyleBackColor = true;
            this.btn_Config_Save.Click += new System.EventHandler(this.btn_Config_Save_Click);
            // 
            // btn_Config_Get
            // 
            this.btn_Config_Get.Location = new System.Drawing.Point(351, 64);
            this.btn_Config_Get.Name = "btn_Config_Get";
            this.btn_Config_Get.Size = new System.Drawing.Size(109, 23);
            this.btn_Config_Get.TabIndex = 43;
            this.btn_Config_Get.Text = "Get Config";
            this.btn_Config_Get.UseVisualStyleBackColor = true;
            this.btn_Config_Get.Click += new System.EventHandler(this.btn_Config_Get_Click);
            // 
            // btn_Config_Default
            // 
            this.btn_Config_Default.Location = new System.Drawing.Point(351, 35);
            this.btn_Config_Default.Name = "btn_Config_Default";
            this.btn_Config_Default.Size = new System.Drawing.Size(109, 23);
            this.btn_Config_Default.TabIndex = 42;
            this.btn_Config_Default.Text = "Default";
            this.btn_Config_Default.UseVisualStyleBackColor = true;
            this.btn_Config_Default.Visible = false;
            this.btn_Config_Default.Click += new System.EventHandler(this.btn_Config_Default_Click);
            // 
            // btn_Enter_Exit_Config
            // 
            this.btn_Enter_Exit_Config.Location = new System.Drawing.Point(497, 6);
            this.btn_Enter_Exit_Config.Name = "btn_Enter_Exit_Config";
            this.btn_Enter_Exit_Config.Size = new System.Drawing.Size(109, 23);
            this.btn_Enter_Exit_Config.TabIndex = 37;
            this.btn_Enter_Exit_Config.Text = "Enter Config";
            this.btn_Enter_Exit_Config.UseVisualStyleBackColor = true;
            this.btn_Enter_Exit_Config.Click += new System.EventHandler(this.btn_Enter_Exit_Config_Click);
            // 
            // btn_Upgrade
            // 
            this.btn_Upgrade.Location = new System.Drawing.Point(432, 485);
            this.btn_Upgrade.Name = "btn_Upgrade";
            this.btn_Upgrade.Size = new System.Drawing.Size(75, 23);
            this.btn_Upgrade.TabIndex = 41;
            this.btn_Upgrade.Text = "Upgrade";
            this.btn_Upgrade.UseVisualStyleBackColor = true;
            this.btn_Upgrade.Visible = false;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(298, 490);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(47, 12);
            this.label18.TabIndex = 40;
            this.label18.Text = "label18";
            this.label18.Visible = false;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(6, 490);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(83, 12);
            this.label17.TabIndex = 39;
            this.label17.Text = "DeviceUpgrade";
            this.label17.Visible = false;
            // 
            // tb_UpgradeFilePath
            // 
            this.tb_UpgradeFilePath.Location = new System.Drawing.Point(106, 487);
            this.tb_UpgradeFilePath.Name = "tb_UpgradeFilePath";
            this.tb_UpgradeFilePath.Size = new System.Drawing.Size(181, 21);
            this.tb_UpgradeFilePath.TabIndex = 38;
            this.tb_UpgradeFilePath.Visible = false;
            // 
            // btn_Upgrade_Path_Browse
            // 
            this.btn_Upgrade_Path_Browse.Location = new System.Drawing.Point(351, 485);
            this.btn_Upgrade_Path_Browse.Name = "btn_Upgrade_Path_Browse";
            this.btn_Upgrade_Path_Browse.Size = new System.Drawing.Size(75, 23);
            this.btn_Upgrade_Path_Browse.TabIndex = 37;
            this.btn_Upgrade_Path_Browse.Text = "Browse";
            this.btn_Upgrade_Path_Browse.UseVisualStyleBackColor = true;
            this.btn_Upgrade_Path_Browse.Visible = false;
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.test);
            this.tabPage4.Controls.Add(this.btnGetRecordStatus);
            this.tabPage4.Controls.Add(this.alarmOutStatus);
            this.tabPage4.Controls.Add(this.button5);
            this.tabPage4.Controls.Add(this.label96);
            this.tabPage4.Controls.Add(this.tb_ftpPsw);
            this.tabPage4.Controls.Add(this.label95);
            this.tabPage4.Controls.Add(this.tb_ftpUserName);
            this.tabPage4.Controls.Add(this.label94);
            this.tabPage4.Controls.Add(this.tb_ftpPath);
            this.tabPage4.Controls.Add(this.label93);
            this.tabPage4.Controls.Add(this.tb_ftpServerIp);
            this.tabPage4.Controls.Add(this.label71);
            this.tabPage4.Controls.Add(this.groupBox5);
            this.tabPage4.Controls.Add(this.btn_ManualAlarm);
            this.tabPage4.Controls.Add(this.btn_Clear);
            this.tabPage4.Controls.Add(this.label24);
            this.tabPage4.Controls.Add(this.tb_AlarmStatus);
            this.tabPage4.Controls.Add(this.groupBox4);
            this.tabPage4.Controls.Add(this.groupBox3);
            this.tabPage4.Location = new System.Drawing.Point(4, 22);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage4.Size = new System.Drawing.Size(1238, 661);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "Tool";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // test
            // 
            this.test.Location = new System.Drawing.Point(1078, 154);
            this.test.Name = "test";
            this.test.Size = new System.Drawing.Size(75, 23);
            this.test.TabIndex = 100;
            this.test.Text = "Test";
            this.test.UseVisualStyleBackColor = true;
            this.test.Click += new System.EventHandler(this.Test);
            // 
            // btnGetRecordStatus
            // 
            this.btnGetRecordStatus.Location = new System.Drawing.Point(1047, 51);
            this.btnGetRecordStatus.Name = "btnGetRecordStatus";
            this.btnGetRecordStatus.Size = new System.Drawing.Size(105, 23);
            this.btnGetRecordStatus.TabIndex = 99;
            this.btnGetRecordStatus.Text = "Get Record Status";
            this.btnGetRecordStatus.UseVisualStyleBackColor = true;
            this.btnGetRecordStatus.Click += new System.EventHandler(this.GetRecordStatus);
            // 
            // alarmOutStatus
            // 
            this.alarmOutStatus.Location = new System.Drawing.Point(1025, 96);
            this.alarmOutStatus.Name = "alarmOutStatus";
            this.alarmOutStatus.Size = new System.Drawing.Size(144, 23);
            this.alarmOutStatus.TabIndex = 98;
            this.alarmOutStatus.Text = "Get Alarm Out Status";
            this.alarmOutStatus.UseVisualStyleBackColor = true;
            this.alarmOutStatus.Click += new System.EventHandler(this.alarmOutStatus_Click);
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(683, 596);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(100, 21);
            this.button5.TabIndex = 97;
            this.button5.Text = "Get Support";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // label96
            // 
            this.label96.AutoSize = true;
            this.label96.Location = new System.Drawing.Point(802, 561);
            this.label96.Name = "label96";
            this.label96.Size = new System.Drawing.Size(77, 12);
            this.label96.TabIndex = 96;
            this.label96.Text = "Ftp Password";
            this.label96.Visible = false;
            // 
            // tb_ftpPsw
            // 
            this.tb_ftpPsw.Location = new System.Drawing.Point(891, 558);
            this.tb_ftpPsw.Name = "tb_ftpPsw";
            this.tb_ftpPsw.PasswordChar = '*';
            this.tb_ftpPsw.Size = new System.Drawing.Size(100, 21);
            this.tb_ftpPsw.TabIndex = 95;
            this.tb_ftpPsw.Text = "sbs123";
            this.tb_ftpPsw.Visible = false;
            // 
            // label95
            // 
            this.label95.AutoSize = true;
            this.label95.Location = new System.Drawing.Point(803, 532);
            this.label95.Name = "label95";
            this.label95.Size = new System.Drawing.Size(77, 12);
            this.label95.TabIndex = 94;
            this.label95.Text = "Ftp UserName";
            this.label95.Visible = false;
            // 
            // tb_ftpUserName
            // 
            this.tb_ftpUserName.Location = new System.Drawing.Point(891, 529);
            this.tb_ftpUserName.Name = "tb_ftpUserName";
            this.tb_ftpUserName.Size = new System.Drawing.Size(100, 21);
            this.tb_ftpUserName.TabIndex = 93;
            this.tb_ftpUserName.Text = "sbs123";
            this.tb_ftpUserName.Visible = false;
            // 
            // label94
            // 
            this.label94.AutoSize = true;
            this.label94.Location = new System.Drawing.Point(613, 558);
            this.label94.Name = "label94";
            this.label94.Size = new System.Drawing.Size(53, 12);
            this.label94.TabIndex = 92;
            this.label94.Text = "Ftp Path";
            this.label94.Visible = false;
            // 
            // tb_ftpPath
            // 
            this.tb_ftpPath.Location = new System.Drawing.Point(683, 556);
            this.tb_ftpPath.Name = "tb_ftpPath";
            this.tb_ftpPath.Size = new System.Drawing.Size(100, 21);
            this.tb_ftpPath.TabIndex = 91;
            this.tb_ftpPath.Text = "ftp";
            this.tb_ftpPath.Visible = false;
            // 
            // label93
            // 
            this.label93.AutoSize = true;
            this.label93.Location = new System.Drawing.Point(613, 532);
            this.label93.Name = "label93";
            this.label93.Size = new System.Drawing.Size(71, 12);
            this.label93.TabIndex = 90;
            this.label93.Text = "FtpServerIP";
            this.label93.Visible = false;
            // 
            // tb_ftpServerIp
            // 
            this.tb_ftpServerIp.Location = new System.Drawing.Point(683, 529);
            this.tb_ftpServerIp.Name = "tb_ftpServerIp";
            this.tb_ftpServerIp.Size = new System.Drawing.Size(100, 21);
            this.tb_ftpServerIp.TabIndex = 89;
            this.tb_ftpServerIp.Text = "182.151.52.218";
            this.tb_ftpServerIp.Visible = false;
            // 
            // label71
            // 
            this.label71.AutoSize = true;
            this.label71.Location = new System.Drawing.Point(917, 880);
            this.label71.Name = "label71";
            this.label71.Size = new System.Drawing.Size(53, 12);
            this.label71.TabIndex = 87;
            this.label71.Text = "比对目标";
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.button13);
            this.groupBox5.Controls.Add(this.tkbar_VoiceComm_Volum);
            this.groupBox5.Controls.Add(this.btn_Voice_Comm);
            this.groupBox5.Controls.Add(this.btn_Talk_Trans);
            this.groupBox5.Location = new System.Drawing.Point(467, 391);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(122, 226);
            this.groupBox5.TabIndex = 58;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Voice";
            // 
            // button13
            // 
            this.button13.Location = new System.Drawing.Point(15, 78);
            this.button13.Name = "button13";
            this.button13.Size = new System.Drawing.Size(101, 23);
            this.button13.TabIndex = 99;
            this.button13.Text = "Forward Audio";
            this.button13.UseVisualStyleBackColor = true;
            this.button13.Click += new System.EventHandler(this.buttonForwardAudio_Click);
            // 
            // tkbar_VoiceComm_Volum
            // 
            this.tkbar_VoiceComm_Volum.Enabled = false;
            this.tkbar_VoiceComm_Volum.Location = new System.Drawing.Point(41, 116);
            this.tkbar_VoiceComm_Volum.Maximum = 100;
            this.tkbar_VoiceComm_Volum.Minimum = 1;
            this.tkbar_VoiceComm_Volum.Name = "tkbar_VoiceComm_Volum";
            this.tkbar_VoiceComm_Volum.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.tkbar_VoiceComm_Volum.Size = new System.Drawing.Size(45, 104);
            this.tkbar_VoiceComm_Volum.TabIndex = 59;
            this.tkbar_VoiceComm_Volum.Value = 1;
            this.tkbar_VoiceComm_Volum.Scroll += new System.EventHandler(this.tkbar_VoiceComm_Volum_Scroll);
            // 
            // btn_Voice_Comm
            // 
            this.btn_Voice_Comm.Location = new System.Drawing.Point(15, 49);
            this.btn_Voice_Comm.Name = "btn_Voice_Comm";
            this.btn_Voice_Comm.Size = new System.Drawing.Size(101, 23);
            this.btn_Voice_Comm.TabIndex = 1;
            this.btn_Voice_Comm.Text = "Start";
            this.btn_Voice_Comm.UseVisualStyleBackColor = true;
            this.btn_Voice_Comm.Click += new System.EventHandler(this.btn_Voice_Comm_Click);
            // 
            // btn_Talk_Trans
            // 
            this.btn_Talk_Trans.Location = new System.Drawing.Point(15, 20);
            this.btn_Talk_Trans.Name = "btn_Talk_Trans";
            this.btn_Talk_Trans.Size = new System.Drawing.Size(101, 23);
            this.btn_Talk_Trans.TabIndex = 0;
            this.btn_Talk_Trans.Text = "Transport";
            this.btn_Talk_Trans.UseVisualStyleBackColor = true;
            this.btn_Talk_Trans.Click += new System.EventHandler(this.btn_Talk_Trans_Click);
            // 
            // btn_ManualAlarm
            // 
            this.btn_ManualAlarm.AutoSize = true;
            this.btn_ManualAlarm.Location = new System.Drawing.Point(683, 495);
            this.btn_ManualAlarm.Name = "btn_ManualAlarm";
            this.btn_ManualAlarm.Size = new System.Drawing.Size(81, 28);
            this.btn_ManualAlarm.TabIndex = 57;
            this.btn_ManualAlarm.Text = "ManualAlarm";
            this.btn_ManualAlarm.UseVisualStyleBackColor = true;
            this.btn_ManualAlarm.Click += new System.EventHandler(this.btn_ManualAlarm_Click);
            // 
            // btn_Clear
            // 
            this.btn_Clear.Location = new System.Drawing.Point(745, 246);
            this.btn_Clear.Name = "btn_Clear";
            this.btn_Clear.Size = new System.Drawing.Size(75, 23);
            this.btn_Clear.TabIndex = 4;
            this.btn_Clear.Text = "Clear";
            this.btn_Clear.UseVisualStyleBackColor = true;
            this.btn_Clear.Click += new System.EventHandler(this.btn_Clear_Click);
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Location = new System.Drawing.Point(671, 18);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(125, 12);
            this.label24.TabIndex = 3;
            this.label24.Text = "Current Alarm Status";
            // 
            // tb_AlarmStatus
            // 
            this.tb_AlarmStatus.Location = new System.Drawing.Point(674, 42);
            this.tb_AlarmStatus.Multiline = true;
            this.tb_AlarmStatus.Name = "tb_AlarmStatus";
            this.tb_AlarmStatus.Size = new System.Drawing.Size(233, 188);
            this.tb_AlarmStatus.TabIndex = 2;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.textBoxMsg);
            this.groupBox4.Controls.Add(this.clearMsg);
            this.groupBox4.Controls.Add(this.button2);
            this.groupBox4.Controls.Add(this.btn_msg_callback);
            this.groupBox4.Location = new System.Drawing.Point(683, 294);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(475, 149);
            this.groupBox4.TabIndex = 1;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Message";
            // 
            // textBoxMsg
            // 
            this.textBoxMsg.Location = new System.Drawing.Point(146, 21);
            this.textBoxMsg.Name = "textBoxMsg";
            this.textBoxMsg.Size = new System.Drawing.Size(323, 119);
            this.textBoxMsg.TabIndex = 92;
            this.textBoxMsg.Text = "";
            // 
            // clearMsg
            // 
            this.clearMsg.Location = new System.Drawing.Point(9, 79);
            this.clearMsg.Name = "clearMsg";
            this.clearMsg.Size = new System.Drawing.Size(75, 23);
            this.clearMsg.TabIndex = 91;
            this.clearMsg.Text = "Clear";
            this.clearMsg.UseVisualStyleBackColor = true;
            this.clearMsg.Click += new System.EventHandler(this.clearMsg_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(9, 49);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(122, 23);
            this.button2.TabIndex = 89;
            this.button2.Text = "StartListenException";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // btn_msg_callback
            // 
            this.btn_msg_callback.Location = new System.Drawing.Point(9, 20);
            this.btn_msg_callback.Name = "btn_msg_callback";
            this.btn_msg_callback.Size = new System.Drawing.Size(99, 23);
            this.btn_msg_callback.TabIndex = 0;
            this.btn_msg_callback.Text = "StartListenAlarm";
            this.btn_msg_callback.UseVisualStyleBackColor = true;
            this.btn_msg_callback.Click += new System.EventHandler(this.btn_msg_callback_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btn_SearchLog);
            this.groupBox3.Controls.Add(this.ckb_Log_Error);
            this.groupBox3.Controls.Add(this.label23);
            this.groupBox3.Controls.Add(this.ckb_Log_ViewInfo);
            this.groupBox3.Controls.Add(this.label22);
            this.groupBox3.Controls.Add(this.ckb_Log_Search);
            this.groupBox3.Controls.Add(this.dtp_end);
            this.groupBox3.Controls.Add(this.ckb_Log_Backup);
            this.groupBox3.Controls.Add(this.dtp_start);
            this.groupBox3.Controls.Add(this.ckb_Log_Playback);
            this.groupBox3.Controls.Add(this.lv_Log);
            this.groupBox3.Controls.Add(this.ckb_Log_Confop);
            this.groupBox3.Controls.Add(this.ckb_Log_Sysop);
            this.groupBox3.Location = new System.Drawing.Point(6, 6);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(653, 379);
            this.groupBox3.TabIndex = 0;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Search Log";
            // 
            // btn_SearchLog
            // 
            this.btn_SearchLog.Location = new System.Drawing.Point(480, 302);
            this.btn_SearchLog.Name = "btn_SearchLog";
            this.btn_SearchLog.Size = new System.Drawing.Size(139, 23);
            this.btn_SearchLog.TabIndex = 22;
            this.btn_SearchLog.Text = "Search";
            this.btn_SearchLog.UseVisualStyleBackColor = true;
            this.btn_SearchLog.Click += new System.EventHandler(this.btn_SearchLog_Click);
            // 
            // ckb_Log_Error
            // 
            this.ckb_Log_Error.AutoSize = true;
            this.ckb_Log_Error.Checked = true;
            this.ckb_Log_Error.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ckb_Log_Error.Location = new System.Drawing.Point(480, 269);
            this.ckb_Log_Error.Name = "ckb_Log_Error";
            this.ckb_Log_Error.Size = new System.Drawing.Size(54, 16);
            this.ckb_Log_Error.TabIndex = 21;
            this.ckb_Log_Error.Text = "Error";
            this.ckb_Log_Error.UseVisualStyleBackColor = true;
            this.ckb_Log_Error.Visible = false;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(478, 76);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(53, 12);
            this.label23.TabIndex = 15;
            this.label23.Text = "End time";
            // 
            // ckb_Log_ViewInfo
            // 
            this.ckb_Log_ViewInfo.AutoSize = true;
            this.ckb_Log_ViewInfo.Checked = true;
            this.ckb_Log_ViewInfo.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ckb_Log_ViewInfo.Location = new System.Drawing.Point(559, 228);
            this.ckb_Log_ViewInfo.Name = "ckb_Log_ViewInfo";
            this.ckb_Log_ViewInfo.Size = new System.Drawing.Size(90, 16);
            this.ckb_Log_ViewInfo.TabIndex = 20;
            this.ckb_Log_ViewInfo.Text = "information";
            this.ckb_Log_ViewInfo.UseVisualStyleBackColor = true;
            this.ckb_Log_ViewInfo.Visible = false;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(478, 20);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(65, 12);
            this.label22.TabIndex = 14;
            this.label22.Text = "Start time";
            // 
            // ckb_Log_Search
            // 
            this.ckb_Log_Search.AutoSize = true;
            this.ckb_Log_Search.Checked = true;
            this.ckb_Log_Search.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ckb_Log_Search.Location = new System.Drawing.Point(480, 228);
            this.ckb_Log_Search.Name = "ckb_Log_Search";
            this.ckb_Log_Search.Size = new System.Drawing.Size(60, 16);
            this.ckb_Log_Search.TabIndex = 19;
            this.ckb_Log_Search.Text = "Search";
            this.ckb_Log_Search.UseVisualStyleBackColor = true;
            this.ckb_Log_Search.Visible = false;
            // 
            // dtp_end
            // 
            this.dtp_end.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dtp_end.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_end.Location = new System.Drawing.Point(480, 103);
            this.dtp_end.Name = "dtp_end";
            this.dtp_end.Size = new System.Drawing.Size(151, 21);
            this.dtp_end.TabIndex = 13;
            // 
            // ckb_Log_Backup
            // 
            this.ckb_Log_Backup.AutoSize = true;
            this.ckb_Log_Backup.Checked = true;
            this.ckb_Log_Backup.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ckb_Log_Backup.Location = new System.Drawing.Point(559, 186);
            this.ckb_Log_Backup.Name = "ckb_Log_Backup";
            this.ckb_Log_Backup.Size = new System.Drawing.Size(60, 16);
            this.ckb_Log_Backup.TabIndex = 18;
            this.ckb_Log_Backup.Text = "BackUp";
            this.ckb_Log_Backup.UseVisualStyleBackColor = true;
            this.ckb_Log_Backup.Visible = false;
            // 
            // dtp_start
            // 
            this.dtp_start.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dtp_start.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_start.Location = new System.Drawing.Point(480, 44);
            this.dtp_start.Name = "dtp_start";
            this.dtp_start.Size = new System.Drawing.Size(151, 21);
            this.dtp_start.TabIndex = 12;
            // 
            // ckb_Log_Playback
            // 
            this.ckb_Log_Playback.AutoSize = true;
            this.ckb_Log_Playback.Checked = true;
            this.ckb_Log_Playback.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ckb_Log_Playback.Location = new System.Drawing.Point(480, 186);
            this.ckb_Log_Playback.Name = "ckb_Log_Playback";
            this.ckb_Log_Playback.Size = new System.Drawing.Size(72, 16);
            this.ckb_Log_Playback.TabIndex = 17;
            this.ckb_Log_Playback.Text = "PlayBack";
            this.ckb_Log_Playback.UseVisualStyleBackColor = true;
            this.ckb_Log_Playback.Visible = false;
            // 
            // lv_Log
            // 
            this.lv_Log.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader15,
            this.columnHeader16,
            this.columnHeader20,
            this.columnHeader22,
            this.columnHeader23});
            this.lv_Log.FullRowSelect = true;
            this.lv_Log.GridLines = true;
            this.lv_Log.HideSelection = false;
            this.lv_Log.Location = new System.Drawing.Point(6, 20);
            this.lv_Log.Name = "lv_Log";
            this.lv_Log.Size = new System.Drawing.Size(460, 346);
            this.lv_Log.TabIndex = 1;
            this.lv_Log.UseCompatibleStateImageBehavior = false;
            this.lv_Log.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader15
            // 
            this.columnHeader15.Text = "Type";
            this.columnHeader15.Width = 140;
            // 
            // columnHeader16
            // 
            this.columnHeader16.Text = "UserName";
            // 
            // columnHeader20
            // 
            this.columnHeader20.Text = "Time";
            this.columnHeader20.Width = 140;
            // 
            // columnHeader22
            // 
            this.columnHeader22.Text = "IP Address";
            this.columnHeader22.Width = 70;
            // 
            // columnHeader23
            // 
            this.columnHeader23.Text = "Detail";
            // 
            // ckb_Log_Confop
            // 
            this.ckb_Log_Confop.AutoSize = true;
            this.ckb_Log_Confop.Checked = true;
            this.ckb_Log_Confop.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ckb_Log_Confop.Location = new System.Drawing.Point(559, 148);
            this.ckb_Log_Confop.Name = "ckb_Log_Confop";
            this.ckb_Log_Confop.Size = new System.Drawing.Size(60, 16);
            this.ckb_Log_Confop.TabIndex = 16;
            this.ckb_Log_Confop.Text = "Config";
            this.ckb_Log_Confop.UseVisualStyleBackColor = true;
            this.ckb_Log_Confop.Visible = false;
            // 
            // ckb_Log_Sysop
            // 
            this.ckb_Log_Sysop.AutoSize = true;
            this.ckb_Log_Sysop.Checked = true;
            this.ckb_Log_Sysop.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ckb_Log_Sysop.Location = new System.Drawing.Point(480, 148);
            this.ckb_Log_Sysop.Name = "ckb_Log_Sysop";
            this.ckb_Log_Sysop.Size = new System.Drawing.Size(60, 16);
            this.ckb_Log_Sysop.TabIndex = 15;
            this.ckb_Log_Sysop.Text = "System";
            this.ckb_Log_Sysop.UseVisualStyleBackColor = true;
            this.ckb_Log_Sysop.Visible = false;
            // 
            // tabPage5
            // 
            this.tabPage5.Controls.Add(this.label38);
            this.tabPage5.Controls.Add(this.label37);
            this.tabPage5.Controls.Add(this.label36);
            this.tabPage5.Controls.Add(this.groupBox9);
            this.tabPage5.Controls.Add(this.label35);
            this.tabPage5.Controls.Add(this.btn_SetAlarmTrigger);
            this.tabPage5.Controls.Add(this.btn_GetAlarmTrigger);
            this.tabPage5.Controls.Add(this.groupBox8);
            this.tabPage5.Controls.Add(this.groupBox7);
            this.tabPage5.Controls.Add(this.groupBox6);
            this.tabPage5.Location = new System.Drawing.Point(4, 22);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage5.Size = new System.Drawing.Size(1238, 661);
            this.tabPage5.TabIndex = 4;
            this.tabPage5.Text = "FaceMatchConfig";
            this.tabPage5.UseVisualStyleBackColor = true;
            // 
            // label38
            // 
            this.label38.Location = new System.Drawing.Point(697, 398);
            this.label38.Name = "label38";
            this.label38.Size = new System.Drawing.Size(450, 30);
            this.label38.TabIndex = 31;
            this.label38.Text = "4.Double click the item in the \"Alarm Trigger List\" to edit the alarm trigger,the" +
    "n click the button ";
            // 
            // label37
            // 
            this.label37.Location = new System.Drawing.Point(697, 353);
            this.label37.Name = "label37";
            this.label37.Size = new System.Drawing.Size(450, 34);
            this.label37.TabIndex = 30;
            this.label37.Text = "3.Before search img by img, select a img in the \"CH snap face image\",the search r" +
    "esult will display in the \"Search Results\"";
            // 
            // label36
            // 
            this.label36.Location = new System.Drawing.Point(697, 326);
            this.label36.Name = "label36";
            this.label36.Size = new System.Drawing.Size(450, 18);
            this.label36.TabIndex = 29;
            this.label36.Text = "2.Double click the item in the \"Face Info\" to get the selected face\'s info";
            // 
            // groupBox9
            // 
            this.groupBox9.Controls.Add(this.lv_FaceMatchAlarm);
            this.groupBox9.Location = new System.Drawing.Point(699, 45);
            this.groupBox9.Name = "groupBox9";
            this.groupBox9.Size = new System.Drawing.Size(538, 224);
            this.groupBox9.TabIndex = 27;
            this.groupBox9.TabStop = false;
            this.groupBox9.Text = "Alarm Trigger List";
            // 
            // lv_FaceMatchAlarm
            // 
            this.lv_FaceMatchAlarm.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader39,
            this.columnHeader40,
            this.columnHeader41,
            this.columnHeader42});
            this.lv_FaceMatchAlarm.FullRowSelect = true;
            this.lv_FaceMatchAlarm.GridLines = true;
            this.lv_FaceMatchAlarm.HideSelection = false;
            this.lv_FaceMatchAlarm.LabelEdit = true;
            this.lv_FaceMatchAlarm.Location = new System.Drawing.Point(8, 16);
            this.lv_FaceMatchAlarm.Name = "lv_FaceMatchAlarm";
            this.lv_FaceMatchAlarm.Size = new System.Drawing.Size(524, 196);
            this.lv_FaceMatchAlarm.TabIndex = 25;
            this.lv_FaceMatchAlarm.UseCompatibleStateImageBehavior = false;
            this.lv_FaceMatchAlarm.View = System.Windows.Forms.View.Details;
            this.lv_FaceMatchAlarm.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lv_FaceMatchAlarm_MouseDoubleClick);
            // 
            // columnHeader39
            // 
            this.columnHeader39.Text = "No";
            this.columnHeader39.Width = 40;
            // 
            // columnHeader40
            // 
            this.columnHeader40.Text = "Id";
            this.columnHeader40.Width = 40;
            // 
            // columnHeader41
            // 
            this.columnHeader41.Text = "groupSwitch";
            this.columnHeader41.Width = 90;
            // 
            // columnHeader42
            // 
            this.columnHeader42.Text = "recSwitch";
            this.columnHeader42.Width = 120;
            // 
            // label35
            // 
            this.label35.Location = new System.Drawing.Point(697, 287);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(450, 39);
            this.label35.TabIndex = 26;
            this.label35.Text = "1.Double click the item in the \"Face Info Groups\" to get the selected group\'s fac" +
    "es info,which displayed in  \"Face Info\"";
            // 
            // btn_SetAlarmTrigger
            // 
            this.btn_SetAlarmTrigger.Location = new System.Drawing.Point(864, 16);
            this.btn_SetAlarmTrigger.Name = "btn_SetAlarmTrigger";
            this.btn_SetAlarmTrigger.Size = new System.Drawing.Size(142, 23);
            this.btn_SetAlarmTrigger.TabIndex = 24;
            this.btn_SetAlarmTrigger.Text = "edit face match alarm";
            this.btn_SetAlarmTrigger.UseVisualStyleBackColor = true;
            this.btn_SetAlarmTrigger.Click += new System.EventHandler(this.btn_SetAlarmTrigger_Click);
            // 
            // btn_GetAlarmTrigger
            // 
            this.btn_GetAlarmTrigger.Location = new System.Drawing.Point(708, 16);
            this.btn_GetAlarmTrigger.Name = "btn_GetAlarmTrigger";
            this.btn_GetAlarmTrigger.Size = new System.Drawing.Size(150, 23);
            this.btn_GetAlarmTrigger.TabIndex = 23;
            this.btn_GetAlarmTrigger.Text = "query face match alarm";
            this.btn_GetAlarmTrigger.UseVisualStyleBackColor = true;
            this.btn_GetAlarmTrigger.Click += new System.EventHandler(this.btn_GetAlarmTrigger_Click);
            // 
            // groupBox8
            // 
            this.groupBox8.Controls.Add(this.pictureBox2);
            this.groupBox8.Controls.Add(this.label34);
            this.groupBox8.Controls.Add(this.label32);
            this.groupBox8.Controls.Add(this.cb_CH);
            this.groupBox8.Controls.Add(this.dtp_face_end);
            this.groupBox8.Controls.Add(this.label33);
            this.groupBox8.Controls.Add(this.dtp_face_start);
            this.groupBox8.Controls.Add(this.btn_Search_Imgbyimg);
            this.groupBox8.Controls.Add(this.btn_Get_ChsnapList);
            this.groupBox8.Controls.Add(this.lv_ChSnapFaceImage);
            this.groupBox8.Location = new System.Drawing.Point(3, 416);
            this.groupBox8.Name = "groupBox8";
            this.groupBox8.Size = new System.Drawing.Size(676, 183);
            this.groupBox8.TabIndex = 10;
            this.groupBox8.TabStop = false;
            this.groupBox8.Text = "CH snap face image";
            // 
            // pictureBox2
            // 
            this.pictureBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox2.Location = new System.Drawing.Point(337, 23);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(131, 150);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 21;
            this.pictureBox2.TabStop = false;
            // 
            // label34
            // 
            this.label34.AutoSize = true;
            this.label34.Location = new System.Drawing.Point(479, 26);
            this.label34.Name = "label34";
            this.label34.Size = new System.Drawing.Size(47, 12);
            this.label34.TabIndex = 20;
            this.label34.Text = "Channel";
            // 
            // label32
            // 
            this.label32.AutoSize = true;
            this.label32.Location = new System.Drawing.Point(479, 92);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(23, 12);
            this.label32.TabIndex = 19;
            this.label32.Text = "End";
            // 
            // cb_CH
            // 
            this.cb_CH.FormattingEnabled = true;
            this.cb_CH.Location = new System.Drawing.Point(532, 23);
            this.cb_CH.Name = "cb_CH";
            this.cb_CH.Size = new System.Drawing.Size(93, 20);
            this.cb_CH.TabIndex = 11;
            // 
            // dtp_face_end
            // 
            this.dtp_face_end.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dtp_face_end.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_face_end.Location = new System.Drawing.Point(520, 86);
            this.dtp_face_end.Name = "dtp_face_end";
            this.dtp_face_end.Size = new System.Drawing.Size(151, 21);
            this.dtp_face_end.TabIndex = 17;
            // 
            // label33
            // 
            this.label33.AutoSize = true;
            this.label33.Location = new System.Drawing.Point(479, 62);
            this.label33.Name = "label33";
            this.label33.Size = new System.Drawing.Size(35, 12);
            this.label33.TabIndex = 18;
            this.label33.Text = "Start";
            // 
            // dtp_face_start
            // 
            this.dtp_face_start.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dtp_face_start.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_face_start.Location = new System.Drawing.Point(520, 56);
            this.dtp_face_start.Name = "dtp_face_start";
            this.dtp_face_start.Size = new System.Drawing.Size(151, 21);
            this.dtp_face_start.TabIndex = 16;
            // 
            // btn_Search_Imgbyimg
            // 
            this.btn_Search_Imgbyimg.Location = new System.Drawing.Point(548, 142);
            this.btn_Search_Imgbyimg.Name = "btn_Search_Imgbyimg";
            this.btn_Search_Imgbyimg.Size = new System.Drawing.Size(122, 23);
            this.btn_Search_Imgbyimg.TabIndex = 4;
            this.btn_Search_Imgbyimg.Text = "Search img by img";
            this.btn_Search_Imgbyimg.UseVisualStyleBackColor = true;
            this.btn_Search_Imgbyimg.Click += new System.EventHandler(this.btn_Search_Imgbyimg_Click);
            // 
            // btn_Get_ChsnapList
            // 
            this.btn_Get_ChsnapList.Location = new System.Drawing.Point(548, 113);
            this.btn_Get_ChsnapList.Name = "btn_Get_ChsnapList";
            this.btn_Get_ChsnapList.Size = new System.Drawing.Size(122, 23);
            this.btn_Get_ChsnapList.TabIndex = 3;
            this.btn_Get_ChsnapList.Text = "Query Chsnap List";
            this.btn_Get_ChsnapList.UseVisualStyleBackColor = true;
            this.btn_Get_ChsnapList.Click += new System.EventHandler(this.btn_Get_ChsnapList_Click);
            // 
            // lv_ChSnapFaceImage
            // 
            this.lv_ChSnapFaceImage.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader30,
            this.columnHeader32,
            this.columnHeader33,
            this.columnHeader34});
            this.lv_ChSnapFaceImage.FullRowSelect = true;
            this.lv_ChSnapFaceImage.GridLines = true;
            this.lv_ChSnapFaceImage.HideSelection = false;
            this.lv_ChSnapFaceImage.Location = new System.Drawing.Point(6, 20);
            this.lv_ChSnapFaceImage.Name = "lv_ChSnapFaceImage";
            this.lv_ChSnapFaceImage.Size = new System.Drawing.Size(325, 153);
            this.lv_ChSnapFaceImage.TabIndex = 2;
            this.lv_ChSnapFaceImage.UseCompatibleStateImageBehavior = false;
            this.lv_ChSnapFaceImage.View = System.Windows.Forms.View.Details;
            this.lv_ChSnapFaceImage.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lv_ChSnapFaceImage_MouseDoubleClick);
            // 
            // columnHeader30
            // 
            this.columnHeader30.Text = "No";
            this.columnHeader30.Width = 40;
            // 
            // columnHeader32
            // 
            this.columnHeader32.Text = "Id";
            this.columnHeader32.Width = 40;
            // 
            // columnHeader33
            // 
            this.columnHeader33.Text = "Channel";
            // 
            // columnHeader34
            // 
            this.columnHeader34.Text = "Time";
            this.columnHeader34.Width = 180;
            // 
            // groupBox7
            // 
            this.groupBox7.Controls.Add(this.label42);
            this.groupBox7.Controls.Add(this.pictureBox1);
            this.groupBox7.Controls.Add(this.label31);
            this.groupBox7.Controls.Add(this.label30);
            this.groupBox7.Controls.Add(this.label29);
            this.groupBox7.Controls.Add(this.label28);
            this.groupBox7.Controls.Add(this.label27);
            this.groupBox7.Controls.Add(this.tb_Face_Number);
            this.groupBox7.Controls.Add(this.tb_Face_Mobile);
            this.groupBox7.Controls.Add(this.tb_Face_CertificateNum);
            this.groupBox7.Controls.Add(this.tb_Face_NativePlace);
            this.groupBox7.Controls.Add(this.tb_Face_Birthday);
            this.groupBox7.Controls.Add(this.tb_Face_Name);
            this.groupBox7.Controls.Add(this.label26);
            this.groupBox7.Controls.Add(this.btn_Del_Face);
            this.groupBox7.Controls.Add(this.btn_Edit_Face);
            this.groupBox7.Controls.Add(this.btn_Add_Face);
            this.groupBox7.Controls.Add(this.lv_FaceInfo);
            this.groupBox7.Location = new System.Drawing.Point(6, 201);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new System.Drawing.Size(676, 209);
            this.groupBox7.TabIndex = 9;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "Face Info";
            // 
            // label42
            // 
            this.label42.Location = new System.Drawing.Point(334, 180);
            this.label42.Name = "label42";
            this.label42.Size = new System.Drawing.Size(131, 34);
            this.label42.TabIndex = 20;
            this.label42.Text = "click the picuture box to select a pic";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Location = new System.Drawing.Point(334, 20);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(131, 150);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 19;
            this.pictureBox1.TabStop = false;
            this.toolTip1.SetToolTip(this.pictureBox1, "Click to select a picture");
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // label31
            // 
            this.label31.AutoSize = true;
            this.label31.Location = new System.Drawing.Point(476, 152);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(41, 12);
            this.label31.TabIndex = 18;
            this.label31.Text = "Number";
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.Location = new System.Drawing.Point(476, 125);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(41, 12);
            this.label30.TabIndex = 17;
            this.label30.Text = "Mobile";
            // 
            // label29
            // 
            this.label29.AutoSize = true;
            this.label29.Location = new System.Drawing.Point(476, 98);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(89, 12);
            this.label29.TabIndex = 16;
            this.label29.Text = "CertificateNum";
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Location = new System.Drawing.Point(476, 71);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(77, 12);
            this.label28.TabIndex = 15;
            this.label28.Text = "Native Place";
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Location = new System.Drawing.Point(476, 44);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(53, 12);
            this.label27.TabIndex = 14;
            this.label27.Text = "Birthday";
            // 
            // tb_Face_Number
            // 
            this.tb_Face_Number.Location = new System.Drawing.Point(572, 149);
            this.tb_Face_Number.Name = "tb_Face_Number";
            this.tb_Face_Number.Size = new System.Drawing.Size(89, 21);
            this.tb_Face_Number.TabIndex = 13;
            // 
            // tb_Face_Mobile
            // 
            this.tb_Face_Mobile.Location = new System.Drawing.Point(572, 122);
            this.tb_Face_Mobile.Name = "tb_Face_Mobile";
            this.tb_Face_Mobile.Size = new System.Drawing.Size(89, 21);
            this.tb_Face_Mobile.TabIndex = 12;
            // 
            // tb_Face_CertificateNum
            // 
            this.tb_Face_CertificateNum.Location = new System.Drawing.Point(572, 95);
            this.tb_Face_CertificateNum.Name = "tb_Face_CertificateNum";
            this.tb_Face_CertificateNum.Size = new System.Drawing.Size(89, 21);
            this.tb_Face_CertificateNum.TabIndex = 11;
            // 
            // tb_Face_NativePlace
            // 
            this.tb_Face_NativePlace.Location = new System.Drawing.Point(572, 68);
            this.tb_Face_NativePlace.Name = "tb_Face_NativePlace";
            this.tb_Face_NativePlace.Size = new System.Drawing.Size(89, 21);
            this.tb_Face_NativePlace.TabIndex = 10;
            // 
            // tb_Face_Birthday
            // 
            this.tb_Face_Birthday.Location = new System.Drawing.Point(572, 41);
            this.tb_Face_Birthday.Name = "tb_Face_Birthday";
            this.tb_Face_Birthday.Size = new System.Drawing.Size(89, 21);
            this.tb_Face_Birthday.TabIndex = 9;
            // 
            // tb_Face_Name
            // 
            this.tb_Face_Name.Location = new System.Drawing.Point(572, 14);
            this.tb_Face_Name.Name = "tb_Face_Name";
            this.tb_Face_Name.Size = new System.Drawing.Size(89, 21);
            this.tb_Face_Name.TabIndex = 8;
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Location = new System.Drawing.Point(476, 20);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(29, 12);
            this.label26.TabIndex = 7;
            this.label26.Text = "Name";
            // 
            // btn_Del_Face
            // 
            this.btn_Del_Face.Location = new System.Drawing.Point(618, 180);
            this.btn_Del_Face.Name = "btn_Del_Face";
            this.btn_Del_Face.Size = new System.Drawing.Size(52, 23);
            this.btn_Del_Face.TabIndex = 6;
            this.btn_Del_Face.Text = "Delete";
            this.btn_Del_Face.UseVisualStyleBackColor = true;
            this.btn_Del_Face.Click += new System.EventHandler(this.btn_Del_Face_Click);
            // 
            // btn_Edit_Face
            // 
            this.btn_Edit_Face.Location = new System.Drawing.Point(548, 180);
            this.btn_Edit_Face.Name = "btn_Edit_Face";
            this.btn_Edit_Face.Size = new System.Drawing.Size(52, 23);
            this.btn_Edit_Face.TabIndex = 5;
            this.btn_Edit_Face.Text = "Edit";
            this.btn_Edit_Face.UseVisualStyleBackColor = true;
            this.btn_Edit_Face.Click += new System.EventHandler(this.btn_Edit_Face_Click);
            // 
            // btn_Add_Face
            // 
            this.btn_Add_Face.Location = new System.Drawing.Point(477, 180);
            this.btn_Add_Face.Name = "btn_Add_Face";
            this.btn_Add_Face.Size = new System.Drawing.Size(52, 23);
            this.btn_Add_Face.TabIndex = 4;
            this.btn_Add_Face.Text = "Create";
            this.btn_Add_Face.UseVisualStyleBackColor = true;
            this.btn_Add_Face.Click += new System.EventHandler(this.btn_Add_Face_Click);
            // 
            // lv_FaceInfo
            // 
            this.lv_FaceInfo.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader28,
            this.columnHeader29,
            this.columnHeader31});
            this.lv_FaceInfo.FullRowSelect = true;
            this.lv_FaceInfo.GridLines = true;
            this.lv_FaceInfo.HideSelection = false;
            this.lv_FaceInfo.Location = new System.Drawing.Point(6, 20);
            this.lv_FaceInfo.Name = "lv_FaceInfo";
            this.lv_FaceInfo.Size = new System.Drawing.Size(322, 181);
            this.lv_FaceInfo.TabIndex = 2;
            this.lv_FaceInfo.UseCompatibleStateImageBehavior = false;
            this.lv_FaceInfo.View = System.Windows.Forms.View.Details;
            this.lv_FaceInfo.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lv_FaceInfo_MouseDoubleClick);
            // 
            // columnHeader28
            // 
            this.columnHeader28.Text = "No";
            this.columnHeader28.Width = 40;
            // 
            // columnHeader29
            // 
            this.columnHeader29.Text = "Id";
            this.columnHeader29.Width = 118;
            // 
            // columnHeader31
            // 
            this.columnHeader31.Text = "Name";
            this.columnHeader31.Width = 120;
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.tb_Group);
            this.groupBox6.Controls.Add(this.label25);
            this.groupBox6.Controls.Add(this.btn_Del_Groups);
            this.groupBox6.Controls.Add(this.btn_Edit_Groups);
            this.groupBox6.Controls.Add(this.btn_Add_Groups);
            this.groupBox6.Controls.Add(this.btn_Get_Groups);
            this.groupBox6.Controls.Add(this.lv_FaceGroup);
            this.groupBox6.Location = new System.Drawing.Point(6, 6);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(676, 189);
            this.groupBox6.TabIndex = 0;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "Face Info Groups";
            // 
            // tb_Group
            // 
            this.tb_Group.Location = new System.Drawing.Point(572, 29);
            this.tb_Group.Name = "tb_Group";
            this.tb_Group.Size = new System.Drawing.Size(89, 21);
            this.tb_Group.TabIndex = 8;
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Location = new System.Drawing.Point(501, 32);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(65, 12);
            this.label25.TabIndex = 7;
            this.label25.Text = "Group Name";
            // 
            // btn_Del_Groups
            // 
            this.btn_Del_Groups.Location = new System.Drawing.Point(494, 142);
            this.btn_Del_Groups.Name = "btn_Del_Groups";
            this.btn_Del_Groups.Size = new System.Drawing.Size(75, 23);
            this.btn_Del_Groups.TabIndex = 6;
            this.btn_Del_Groups.Text = "Delete";
            this.btn_Del_Groups.UseVisualStyleBackColor = true;
            this.btn_Del_Groups.Click += new System.EventHandler(this.btn_Del_Groups_Click);
            // 
            // btn_Edit_Groups
            // 
            this.btn_Edit_Groups.Location = new System.Drawing.Point(494, 113);
            this.btn_Edit_Groups.Name = "btn_Edit_Groups";
            this.btn_Edit_Groups.Size = new System.Drawing.Size(75, 23);
            this.btn_Edit_Groups.TabIndex = 5;
            this.btn_Edit_Groups.Text = "Edit";
            this.btn_Edit_Groups.UseVisualStyleBackColor = true;
            this.btn_Edit_Groups.Click += new System.EventHandler(this.btn_Edit_Groups_Click);
            // 
            // btn_Add_Groups
            // 
            this.btn_Add_Groups.Location = new System.Drawing.Point(494, 84);
            this.btn_Add_Groups.Name = "btn_Add_Groups";
            this.btn_Add_Groups.Size = new System.Drawing.Size(75, 23);
            this.btn_Add_Groups.TabIndex = 4;
            this.btn_Add_Groups.Text = "Create";
            this.btn_Add_Groups.UseVisualStyleBackColor = true;
            this.btn_Add_Groups.Click += new System.EventHandler(this.btn_Add_Groups_Click);
            // 
            // btn_Get_Groups
            // 
            this.btn_Get_Groups.Location = new System.Drawing.Point(494, 55);
            this.btn_Get_Groups.Name = "btn_Get_Groups";
            this.btn_Get_Groups.Size = new System.Drawing.Size(75, 23);
            this.btn_Get_Groups.TabIndex = 3;
            this.btn_Get_Groups.Text = "Query";
            this.btn_Get_Groups.UseVisualStyleBackColor = true;
            this.btn_Get_Groups.Click += new System.EventHandler(this.btn_Get_Groups_Click);
            // 
            // lv_FaceGroup
            // 
            this.lv_FaceGroup.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader24,
            this.columnHeader25,
            this.columnHeader26,
            this.columnHeader27});
            this.lv_FaceGroup.FullRowSelect = true;
            this.lv_FaceGroup.GridLines = true;
            this.lv_FaceGroup.HideSelection = false;
            this.lv_FaceGroup.Location = new System.Drawing.Point(6, 20);
            this.lv_FaceGroup.Name = "lv_FaceGroup";
            this.lv_FaceGroup.Size = new System.Drawing.Size(482, 159);
            this.lv_FaceGroup.TabIndex = 2;
            this.lv_FaceGroup.UseCompatibleStateImageBehavior = false;
            this.lv_FaceGroup.View = System.Windows.Forms.View.Details;
            this.lv_FaceGroup.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lv_FaceGroup_MouseDoubleClick);
            // 
            // columnHeader24
            // 
            this.columnHeader24.Text = "No";
            this.columnHeader24.Width = 40;
            // 
            // columnHeader25
            // 
            this.columnHeader25.Text = "Id";
            this.columnHeader25.Width = 40;
            // 
            // columnHeader26
            // 
            this.columnHeader26.Text = "Guid";
            this.columnHeader26.Width = 300;
            // 
            // columnHeader27
            // 
            this.columnHeader27.Text = "Name";
            this.columnHeader27.Width = 120;
            // 
            // tabPage11
            // 
            this.tabPage11.Controls.Add(this.btn_ChangePsw);
            this.tabPage11.Controls.Add(this.btn_AddUser);
            this.tabPage11.Controls.Add(this.btn_DeleteUser);
            this.tabPage11.Controls.Add(this.btn_EditUser);
            this.tabPage11.Controls.Add(this.btn_AddGroup);
            this.tabPage11.Controls.Add(this.btn_DelGroup);
            this.tabPage11.Controls.Add(this.btn_EditGroup);
            this.tabPage11.Controls.Add(this.groupBox17);
            this.tabPage11.Controls.Add(this.groupBox16);
            this.tabPage11.Controls.Add(this.btn_QueryGroupList);
            this.tabPage11.Controls.Add(this.btn_QueryUserList);
            this.tabPage11.Controls.Add(this.lv_PemissionList);
            this.tabPage11.Controls.Add(this.lv_UserList);
            this.tabPage11.Location = new System.Drawing.Point(4, 22);
            this.tabPage11.Name = "tabPage11";
            this.tabPage11.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage11.Size = new System.Drawing.Size(1238, 661);
            this.tabPage11.TabIndex = 5;
            this.tabPage11.Text = "User Manage";
            this.tabPage11.UseVisualStyleBackColor = true;
            // 
            // btn_ChangePsw
            // 
            this.btn_ChangePsw.Location = new System.Drawing.Point(355, 246);
            this.btn_ChangePsw.Name = "btn_ChangePsw";
            this.btn_ChangePsw.Size = new System.Drawing.Size(75, 23);
            this.btn_ChangePsw.TabIndex = 21;
            this.btn_ChangePsw.Text = "Change Psw";
            this.btn_ChangePsw.UseVisualStyleBackColor = true;
            this.btn_ChangePsw.Click += new System.EventHandler(this.btn_ChangePsw_Click);
            // 
            // btn_AddUser
            // 
            this.btn_AddUser.Location = new System.Drawing.Point(271, 247);
            this.btn_AddUser.Name = "btn_AddUser";
            this.btn_AddUser.Size = new System.Drawing.Size(75, 21);
            this.btn_AddUser.TabIndex = 20;
            this.btn_AddUser.Text = "Add User";
            this.btn_AddUser.UseVisualStyleBackColor = true;
            this.btn_AddUser.Click += new System.EventHandler(this.btn_AddUser_Click);
            // 
            // btn_DeleteUser
            // 
            this.btn_DeleteUser.Location = new System.Drawing.Point(189, 247);
            this.btn_DeleteUser.Name = "btn_DeleteUser";
            this.btn_DeleteUser.Size = new System.Drawing.Size(75, 21);
            this.btn_DeleteUser.TabIndex = 19;
            this.btn_DeleteUser.Text = "Delete User";
            this.btn_DeleteUser.UseVisualStyleBackColor = true;
            this.btn_DeleteUser.Click += new System.EventHandler(this.btn_DeleteUser_Click);
            // 
            // btn_EditUser
            // 
            this.btn_EditUser.Location = new System.Drawing.Point(108, 247);
            this.btn_EditUser.Name = "btn_EditUser";
            this.btn_EditUser.Size = new System.Drawing.Size(75, 21);
            this.btn_EditUser.TabIndex = 18;
            this.btn_EditUser.Text = "Edit User";
            this.btn_EditUser.UseVisualStyleBackColor = true;
            this.btn_EditUser.Click += new System.EventHandler(this.btn_EditUser_Click);
            // 
            // btn_AddGroup
            // 
            this.btn_AddGroup.Location = new System.Drawing.Point(319, 6);
            this.btn_AddGroup.Name = "btn_AddGroup";
            this.btn_AddGroup.Size = new System.Drawing.Size(75, 21);
            this.btn_AddGroup.TabIndex = 17;
            this.btn_AddGroup.Text = "Add Group";
            this.btn_AddGroup.UseVisualStyleBackColor = true;
            this.btn_AddGroup.Click += new System.EventHandler(this.btn_AddGroup_Click);
            // 
            // btn_DelGroup
            // 
            this.btn_DelGroup.Location = new System.Drawing.Point(224, 6);
            this.btn_DelGroup.Name = "btn_DelGroup";
            this.btn_DelGroup.Size = new System.Drawing.Size(89, 21);
            this.btn_DelGroup.TabIndex = 16;
            this.btn_DelGroup.Text = "Delete Group";
            this.btn_DelGroup.UseVisualStyleBackColor = true;
            this.btn_DelGroup.Click += new System.EventHandler(this.btn_DelGroup_Click);
            // 
            // btn_EditGroup
            // 
            this.btn_EditGroup.Location = new System.Drawing.Point(143, 6);
            this.btn_EditGroup.Name = "btn_EditGroup";
            this.btn_EditGroup.Size = new System.Drawing.Size(75, 21);
            this.btn_EditGroup.TabIndex = 15;
            this.btn_EditGroup.Text = "Edit Group";
            this.btn_EditGroup.UseVisualStyleBackColor = true;
            this.btn_EditGroup.Click += new System.EventHandler(this.btn_EditGroup_Click);
            // 
            // groupBox17
            // 
            this.groupBox17.Controls.Add(this.tb_GroupName);
            this.groupBox17.Controls.Add(this.label83);
            this.groupBox17.Controls.Add(this.groupBox18);
            this.groupBox17.Controls.Add(this.tabControl3);
            this.groupBox17.Location = new System.Drawing.Point(499, 6);
            this.groupBox17.Name = "groupBox17";
            this.groupBox17.Size = new System.Drawing.Size(719, 620);
            this.groupBox17.TabIndex = 14;
            this.groupBox17.TabStop = false;
            this.groupBox17.Text = "Group Information";
            // 
            // tb_GroupName
            // 
            this.tb_GroupName.Location = new System.Drawing.Point(98, 24);
            this.tb_GroupName.Name = "tb_GroupName";
            this.tb_GroupName.Size = new System.Drawing.Size(184, 21);
            this.tb_GroupName.TabIndex = 15;
            // 
            // label83
            // 
            this.label83.AutoSize = true;
            this.label83.Location = new System.Drawing.Point(18, 27);
            this.label83.Name = "label83";
            this.label83.Size = new System.Drawing.Size(65, 12);
            this.label83.TabIndex = 14;
            this.label83.Text = "Group Name";
            // 
            // groupBox18
            // 
            this.groupBox18.Controls.Add(this.ckb_alarmMgr);
            this.groupBox18.Controls.Add(this.ckb_securityMgr);
            this.groupBox18.Controls.Add(this.ckb_talk);
            this.groupBox18.Controls.Add(this.ckb_remoteChlMgr);
            this.groupBox18.Controls.Add(this.ckb_localChlMgr);
            this.groupBox18.Controls.Add(this.ckb_localSysCfgAndMaintain);
            this.groupBox18.Controls.Add(this.ckb_remoteLogin);
            this.groupBox18.Controls.Add(this.ckb_scheduleMgr);
            this.groupBox18.Controls.Add(this.ckb_net);
            this.groupBox18.Controls.Add(this.ckb_diskMgr);
            this.groupBox18.Controls.Add(this.ckb_rec);
            this.groupBox18.Controls.Add(this.ckb_remoteSysCfgAndMaintain);
            this.groupBox18.Location = new System.Drawing.Point(17, 51);
            this.groupBox18.Name = "groupBox18";
            this.groupBox18.Size = new System.Drawing.Size(674, 102);
            this.groupBox18.TabIndex = 12;
            this.groupBox18.TabStop = false;
            this.groupBox18.Text = "Settings";
            // 
            // ckb_alarmMgr
            // 
            this.ckb_alarmMgr.AutoSize = true;
            this.ckb_alarmMgr.Location = new System.Drawing.Point(192, 75);
            this.ckb_alarmMgr.Name = "ckb_alarmMgr";
            this.ckb_alarmMgr.Size = new System.Drawing.Size(120, 16);
            this.ckb_alarmMgr.TabIndex = 8;
            this.ckb_alarmMgr.Text = "Alarm Management";
            this.ckb_alarmMgr.UseVisualStyleBackColor = true;
            // 
            // ckb_securityMgr
            // 
            this.ckb_securityMgr.AutoSize = true;
            this.ckb_securityMgr.Location = new System.Drawing.Point(472, 49);
            this.ckb_securityMgr.Name = "ckb_securityMgr";
            this.ckb_securityMgr.Size = new System.Drawing.Size(150, 16);
            this.ckb_securityMgr.TabIndex = 11;
            this.ckb_securityMgr.Text = "Account and Authority";
            this.ckb_securityMgr.UseVisualStyleBackColor = true;
            // 
            // ckb_talk
            // 
            this.ckb_talk.AutoSize = true;
            this.ckb_talk.Location = new System.Drawing.Point(472, 75);
            this.ckb_talk.Name = "ckb_talk";
            this.ckb_talk.Size = new System.Drawing.Size(84, 16);
            this.ckb_talk.TabIndex = 2;
            this.ckb_talk.Text = "Audio Talk";
            this.ckb_talk.UseVisualStyleBackColor = true;
            // 
            // ckb_remoteChlMgr
            // 
            this.ckb_remoteChlMgr.AutoSize = true;
            this.ckb_remoteChlMgr.Location = new System.Drawing.Point(14, 49);
            this.ckb_remoteChlMgr.Name = "ckb_remoteChlMgr";
            this.ckb_remoteChlMgr.Size = new System.Drawing.Size(168, 16);
            this.ckb_remoteChlMgr.TabIndex = 6;
            this.ckb_remoteChlMgr.Text = "Remote Camera Management";
            this.ckb_remoteChlMgr.UseVisualStyleBackColor = true;
            // 
            // ckb_localChlMgr
            // 
            this.ckb_localChlMgr.AutoSize = true;
            this.ckb_localChlMgr.Location = new System.Drawing.Point(14, 23);
            this.ckb_localChlMgr.Name = "ckb_localChlMgr";
            this.ckb_localChlMgr.Size = new System.Drawing.Size(162, 16);
            this.ckb_localChlMgr.TabIndex = 0;
            this.ckb_localChlMgr.Text = "Local Camera Management";
            this.ckb_localChlMgr.UseVisualStyleBackColor = true;
            // 
            // ckb_localSysCfgAndMaintain
            // 
            this.ckb_localSysCfgAndMaintain.AutoSize = true;
            this.ckb_localSysCfgAndMaintain.Location = new System.Drawing.Point(321, 75);
            this.ckb_localSysCfgAndMaintain.Name = "ckb_localSysCfgAndMaintain";
            this.ckb_localSysCfgAndMaintain.Size = new System.Drawing.Size(150, 16);
            this.ckb_localSysCfgAndMaintain.TabIndex = 10;
            this.ckb_localSysCfgAndMaintain.Text = "Local System Settings";
            this.ckb_localSysCfgAndMaintain.UseVisualStyleBackColor = true;
            // 
            // ckb_remoteLogin
            // 
            this.ckb_remoteLogin.AutoSize = true;
            this.ckb_remoteLogin.Location = new System.Drawing.Point(191, 23);
            this.ckb_remoteLogin.Name = "ckb_remoteLogin";
            this.ckb_remoteLogin.Size = new System.Drawing.Size(96, 16);
            this.ckb_remoteLogin.TabIndex = 1;
            this.ckb_remoteLogin.Text = "Remote Login";
            this.ckb_remoteLogin.UseVisualStyleBackColor = true;
            // 
            // ckb_scheduleMgr
            // 
            this.ckb_scheduleMgr.AutoSize = true;
            this.ckb_scheduleMgr.Location = new System.Drawing.Point(320, 23);
            this.ckb_scheduleMgr.Name = "ckb_scheduleMgr";
            this.ckb_scheduleMgr.Size = new System.Drawing.Size(138, 16);
            this.ckb_scheduleMgr.TabIndex = 9;
            this.ckb_scheduleMgr.Text = "Schedule Management";
            this.ckb_scheduleMgr.UseVisualStyleBackColor = true;
            // 
            // ckb_net
            // 
            this.ckb_net.AutoSize = true;
            this.ckb_net.Location = new System.Drawing.Point(472, 23);
            this.ckb_net.Name = "ckb_net";
            this.ckb_net.Size = new System.Drawing.Size(132, 16);
            this.ckb_net.TabIndex = 3;
            this.ckb_net.Text = "Network Management";
            this.ckb_net.UseVisualStyleBackColor = true;
            // 
            // ckb_diskMgr
            // 
            this.ckb_diskMgr.AutoSize = true;
            this.ckb_diskMgr.Location = new System.Drawing.Point(191, 49);
            this.ckb_diskMgr.Name = "ckb_diskMgr";
            this.ckb_diskMgr.Size = new System.Drawing.Size(114, 16);
            this.ckb_diskMgr.TabIndex = 7;
            this.ckb_diskMgr.Text = "Disk Management";
            this.ckb_diskMgr.UseVisualStyleBackColor = true;
            // 
            // ckb_rec
            // 
            this.ckb_rec.AutoSize = true;
            this.ckb_rec.Location = new System.Drawing.Point(14, 75);
            this.ckb_rec.Name = "ckb_rec";
            this.ckb_rec.Size = new System.Drawing.Size(180, 16);
            this.ckb_rec.TabIndex = 4;
            this.ckb_rec.Text = "Record Settings Management";
            this.ckb_rec.UseVisualStyleBackColor = true;
            // 
            // ckb_remoteSysCfgAndMaintain
            // 
            this.ckb_remoteSysCfgAndMaintain.AutoSize = true;
            this.ckb_remoteSysCfgAndMaintain.Location = new System.Drawing.Point(321, 49);
            this.ckb_remoteSysCfgAndMaintain.Name = "ckb_remoteSysCfgAndMaintain";
            this.ckb_remoteSysCfgAndMaintain.Size = new System.Drawing.Size(156, 16);
            this.ckb_remoteSysCfgAndMaintain.TabIndex = 5;
            this.ckb_remoteSysCfgAndMaintain.Text = "Remote System Settings";
            this.ckb_remoteSysCfgAndMaintain.UseVisualStyleBackColor = true;
            // 
            // tabControl3
            // 
            this.tabControl3.Controls.Add(this.tabPage12);
            this.tabControl3.Controls.Add(this.tabPage13);
            this.tabControl3.Location = new System.Drawing.Point(17, 159);
            this.tabControl3.Name = "tabControl3";
            this.tabControl3.SelectedIndex = 0;
            this.tabControl3.Size = new System.Drawing.Size(674, 442);
            this.tabControl3.TabIndex = 13;
            // 
            // tabPage12
            // 
            this.tabPage12.Location = new System.Drawing.Point(4, 22);
            this.tabPage12.Name = "tabPage12";
            this.tabPage12.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage12.Size = new System.Drawing.Size(666, 416);
            this.tabPage12.TabIndex = 0;
            this.tabPage12.Text = "Local";
            this.tabPage12.UseVisualStyleBackColor = true;
            // 
            // tabPage13
            // 
            this.tabPage13.Location = new System.Drawing.Point(4, 22);
            this.tabPage13.Name = "tabPage13";
            this.tabPage13.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage13.Size = new System.Drawing.Size(666, 416);
            this.tabPage13.TabIndex = 1;
            this.tabPage13.Text = "Remote";
            this.tabPage13.UseVisualStyleBackColor = true;
            // 
            // groupBox16
            // 
            this.groupBox16.Controls.Add(this.label82);
            this.groupBox16.Controls.Add(this.tb_name);
            this.groupBox16.Controls.Add(this.label81);
            this.groupBox16.Controls.Add(this.label80);
            this.groupBox16.Controls.Add(this.label79);
            this.groupBox16.Controls.Add(this.label78);
            this.groupBox16.Controls.Add(this.label77);
            this.groupBox16.Controls.Add(this.label76);
            this.groupBox16.Controls.Add(this.label75);
            this.groupBox16.Controls.Add(this.label74);
            this.groupBox16.Controls.Add(this.tb_authEff);
            this.groupBox16.Controls.Add(this.tb_comment);
            this.groupBox16.Controls.Add(this.tb_modifypsw);
            this.groupBox16.Controls.Add(this.tb_enabled);
            this.groupBox16.Controls.Add(this.tb_email);
            this.groupBox16.Controls.Add(this.tb_mac);
            this.groupBox16.Controls.Add(this.tb_bms);
            this.groupBox16.Controls.Add(this.tb_psw);
            this.groupBox16.Location = new System.Drawing.Point(6, 424);
            this.groupBox16.Name = "groupBox16";
            this.groupBox16.Size = new System.Drawing.Size(482, 172);
            this.groupBox16.TabIndex = 6;
            this.groupBox16.TabStop = false;
            this.groupBox16.Text = "User Info";
            // 
            // label82
            // 
            this.label82.AutoSize = true;
            this.label82.Location = new System.Drawing.Point(60, 20);
            this.label82.Name = "label82";
            this.label82.Size = new System.Drawing.Size(29, 12);
            this.label82.TabIndex = 18;
            this.label82.Text = "name";
            // 
            // tb_name
            // 
            this.tb_name.Location = new System.Drawing.Point(110, 18);
            this.tb_name.Name = "tb_name";
            this.tb_name.Size = new System.Drawing.Size(100, 21);
            this.tb_name.TabIndex = 17;
            // 
            // label81
            // 
            this.label81.AutoSize = true;
            this.label81.Location = new System.Drawing.Point(237, 112);
            this.label81.Name = "label81";
            this.label81.Size = new System.Drawing.Size(83, 12);
            this.label81.TabIndex = 16;
            this.label81.Text = "authEffective";
            // 
            // label80
            // 
            this.label80.AutoSize = true;
            this.label80.Location = new System.Drawing.Point(257, 81);
            this.label80.Name = "label80";
            this.label80.Size = new System.Drawing.Size(47, 12);
            this.label80.TabIndex = 15;
            this.label80.Text = "comment";
            // 
            // label79
            // 
            this.label79.AutoSize = true;
            this.label79.Location = new System.Drawing.Point(224, 51);
            this.label79.Name = "label79";
            this.label79.Size = new System.Drawing.Size(89, 12);
            this.label79.TabIndex = 14;
            this.label79.Text = "modifyPassword";
            // 
            // label78
            // 
            this.label78.AutoSize = true;
            this.label78.Location = new System.Drawing.Point(262, 20);
            this.label78.Name = "label78";
            this.label78.Size = new System.Drawing.Size(47, 12);
            this.label78.TabIndex = 13;
            this.label78.Text = "enabled";
            // 
            // label77
            // 
            this.label77.AutoSize = true;
            this.label77.Location = new System.Drawing.Point(62, 142);
            this.label77.Name = "label77";
            this.label77.Size = new System.Drawing.Size(35, 12);
            this.label77.TabIndex = 12;
            this.label77.Text = "email";
            // 
            // label76
            // 
            this.label76.AutoSize = true;
            this.label76.Location = new System.Drawing.Point(66, 112);
            this.label76.Name = "label76";
            this.label76.Size = new System.Drawing.Size(23, 12);
            this.label76.TabIndex = 11;
            this.label76.Text = "mac";
            // 
            // label75
            // 
            this.label75.AutoSize = true;
            this.label75.Location = new System.Drawing.Point(13, 81);
            this.label75.Name = "label75";
            this.label75.Size = new System.Drawing.Size(83, 12);
            this.label75.TabIndex = 10;
            this.label75.Text = "bindMacSwitch";
            // 
            // label74
            // 
            this.label74.AutoSize = true;
            this.label74.Location = new System.Drawing.Point(41, 51);
            this.label74.Name = "label74";
            this.label74.Size = new System.Drawing.Size(53, 12);
            this.label74.TabIndex = 9;
            this.label74.Text = "password";
            // 
            // tb_authEff
            // 
            this.tb_authEff.Location = new System.Drawing.Point(324, 109);
            this.tb_authEff.Name = "tb_authEff";
            this.tb_authEff.Size = new System.Drawing.Size(100, 21);
            this.tb_authEff.TabIndex = 7;
            // 
            // tb_comment
            // 
            this.tb_comment.Location = new System.Drawing.Point(324, 78);
            this.tb_comment.Name = "tb_comment";
            this.tb_comment.Size = new System.Drawing.Size(100, 21);
            this.tb_comment.TabIndex = 6;
            // 
            // tb_modifypsw
            // 
            this.tb_modifypsw.Location = new System.Drawing.Point(324, 48);
            this.tb_modifypsw.Name = "tb_modifypsw";
            this.tb_modifypsw.Size = new System.Drawing.Size(100, 21);
            this.tb_modifypsw.TabIndex = 5;
            // 
            // tb_enabled
            // 
            this.tb_enabled.Location = new System.Drawing.Point(324, 18);
            this.tb_enabled.Name = "tb_enabled";
            this.tb_enabled.Size = new System.Drawing.Size(100, 21);
            this.tb_enabled.TabIndex = 4;
            // 
            // tb_email
            // 
            this.tb_email.Location = new System.Drawing.Point(110, 139);
            this.tb_email.Name = "tb_email";
            this.tb_email.Size = new System.Drawing.Size(100, 21);
            this.tb_email.TabIndex = 3;
            // 
            // tb_mac
            // 
            this.tb_mac.Location = new System.Drawing.Point(110, 109);
            this.tb_mac.Name = "tb_mac";
            this.tb_mac.Size = new System.Drawing.Size(100, 21);
            this.tb_mac.TabIndex = 2;
            // 
            // tb_bms
            // 
            this.tb_bms.Location = new System.Drawing.Point(110, 78);
            this.tb_bms.Name = "tb_bms";
            this.tb_bms.Size = new System.Drawing.Size(100, 21);
            this.tb_bms.TabIndex = 1;
            // 
            // tb_psw
            // 
            this.tb_psw.Location = new System.Drawing.Point(110, 48);
            this.tb_psw.Name = "tb_psw";
            this.tb_psw.PasswordChar = '*';
            this.tb_psw.Size = new System.Drawing.Size(100, 21);
            this.tb_psw.TabIndex = 0;
            // 
            // btn_QueryGroupList
            // 
            this.btn_QueryGroupList.Location = new System.Drawing.Point(6, 6);
            this.btn_QueryGroupList.Name = "btn_QueryGroupList";
            this.btn_QueryGroupList.Size = new System.Drawing.Size(131, 21);
            this.btn_QueryGroupList.TabIndex = 7;
            this.btn_QueryGroupList.Text = "Query users group list";
            this.btn_QueryGroupList.UseVisualStyleBackColor = true;
            this.btn_QueryGroupList.Click += new System.EventHandler(this.btn_QueryGroupList_Click);
            // 
            // btn_QueryUserList
            // 
            this.btn_QueryUserList.Location = new System.Drawing.Point(6, 247);
            this.btn_QueryUserList.Name = "btn_QueryUserList";
            this.btn_QueryUserList.Size = new System.Drawing.Size(96, 21);
            this.btn_QueryUserList.TabIndex = 5;
            this.btn_QueryUserList.Text = "Query users list";
            this.btn_QueryUserList.UseVisualStyleBackColor = true;
            this.btn_QueryUserList.Click += new System.EventHandler(this.btn_QueryUserList_Click);
            // 
            // lv_PemissionList
            // 
            this.lv_PemissionList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader54,
            this.columnHeader55});
            this.lv_PemissionList.FullRowSelect = true;
            this.lv_PemissionList.GridLines = true;
            this.lv_PemissionList.HideSelection = false;
            this.lv_PemissionList.Location = new System.Drawing.Point(6, 32);
            this.lv_PemissionList.Name = "lv_PemissionList";
            this.lv_PemissionList.Size = new System.Drawing.Size(482, 159);
            this.lv_PemissionList.TabIndex = 4;
            this.lv_PemissionList.UseCompatibleStateImageBehavior = false;
            this.lv_PemissionList.View = System.Windows.Forms.View.Details;
            this.lv_PemissionList.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lv_PemissionList_MouseDoubleClick);
            // 
            // columnHeader54
            // 
            this.columnHeader54.Text = "Group Id";
            this.columnHeader54.Width = 265;
            // 
            // columnHeader55
            // 
            this.columnHeader55.Text = "Permission Group";
            this.columnHeader55.Width = 111;
            // 
            // lv_UserList
            // 
            this.lv_UserList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader51,
            this.columnHeader52,
            this.columnHeader53});
            this.lv_UserList.FullRowSelect = true;
            this.lv_UserList.GridLines = true;
            this.lv_UserList.HideSelection = false;
            this.lv_UserList.Location = new System.Drawing.Point(6, 280);
            this.lv_UserList.Name = "lv_UserList";
            this.lv_UserList.Size = new System.Drawing.Size(482, 139);
            this.lv_UserList.TabIndex = 3;
            this.lv_UserList.UseCompatibleStateImageBehavior = false;
            this.lv_UserList.View = System.Windows.Forms.View.Details;
            this.lv_UserList.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lv_UserList_MouseDoubleClick);
            // 
            // columnHeader51
            // 
            this.columnHeader51.Text = "User Id";
            this.columnHeader51.Width = 264;
            // 
            // columnHeader52
            // 
            this.columnHeader52.Text = "Name";
            this.columnHeader52.Width = 98;
            // 
            // columnHeader53
            // 
            this.columnHeader53.Text = "Permission Group";
            this.columnHeader53.Width = 96;
            // 
            // tabPage14
            // 
            this.tabPage14.Controls.Add(this.treeView1);
            this.tabPage14.Controls.Add(this.button4);
            this.tabPage14.Controls.Add(this.btn_Live_16windows);
            this.tabPage14.Controls.Add(this.cmb_StreamType_16windows);
            this.tabPage14.Controls.Add(this.cmb_Channel_16windows);
            this.tabPage14.Controls.Add(this.panel20);
            this.tabPage14.Controls.Add(this.panel19);
            this.tabPage14.Controls.Add(this.panel18);
            this.tabPage14.Controls.Add(this.panel17);
            this.tabPage14.Controls.Add(this.panel16);
            this.tabPage14.Controls.Add(this.panel15);
            this.tabPage14.Controls.Add(this.panel14);
            this.tabPage14.Controls.Add(this.panel13);
            this.tabPage14.Controls.Add(this.panel12);
            this.tabPage14.Controls.Add(this.panel11);
            this.tabPage14.Controls.Add(this.panel10);
            this.tabPage14.Controls.Add(this.panel9);
            this.tabPage14.Controls.Add(this.panel8);
            this.tabPage14.Controls.Add(this.panel7);
            this.tabPage14.Controls.Add(this.panel6);
            this.tabPage14.Controls.Add(this.panel5);
            this.tabPage14.Location = new System.Drawing.Point(4, 22);
            this.tabPage14.Name = "tabPage14";
            this.tabPage14.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage14.Size = new System.Drawing.Size(1238, 661);
            this.tabPage14.TabIndex = 6;
            this.tabPage14.Text = "16live";
            this.tabPage14.UseVisualStyleBackColor = true;
            // 
            // treeView1
            // 
            this.treeView1.Location = new System.Drawing.Point(981, 98);
            this.treeView1.Name = "treeView1";
            this.treeView1.Size = new System.Drawing.Size(164, 536);
            this.treeView1.TabIndex = 19;
            this.treeView1.NodeMouseDoubleClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.treeView1_NodeMouseDoubleClick);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(1035, 55);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(65, 23);
            this.button4.TabIndex = 18;
            this.button4.Text = "CloseAll";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // btn_Live_16windows
            // 
            this.btn_Live_16windows.AutoSize = true;
            this.btn_Live_16windows.Location = new System.Drawing.Point(975, 55);
            this.btn_Live_16windows.Name = "btn_Live_16windows";
            this.btn_Live_16windows.Size = new System.Drawing.Size(45, 23);
            this.btn_Live_16windows.TabIndex = 17;
            this.btn_Live_16windows.Text = "Start";
            this.btn_Live_16windows.UseVisualStyleBackColor = true;
            this.btn_Live_16windows.Click += new System.EventHandler(this.btn_Live_16windows_Click);
            // 
            // cmb_StreamType_16windows
            // 
            this.cmb_StreamType_16windows.FormattingEnabled = true;
            this.cmb_StreamType_16windows.Items.AddRange(new object[] {
            "MainStream",
            "SubStream"});
            this.cmb_StreamType_16windows.Location = new System.Drawing.Point(975, 30);
            this.cmb_StreamType_16windows.Name = "cmb_StreamType_16windows";
            this.cmb_StreamType_16windows.Size = new System.Drawing.Size(93, 20);
            this.cmb_StreamType_16windows.TabIndex = 16;
            // 
            // cmb_Channel_16windows
            // 
            this.cmb_Channel_16windows.FormattingEnabled = true;
            this.cmb_Channel_16windows.Location = new System.Drawing.Point(975, 6);
            this.cmb_Channel_16windows.Name = "cmb_Channel_16windows";
            this.cmb_Channel_16windows.Size = new System.Drawing.Size(93, 20);
            this.cmb_Channel_16windows.TabIndex = 15;
            // 
            // panel20
            // 
            this.panel20.BackColor = System.Drawing.Color.Gray;
            this.panel20.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel20.ForeColor = System.Drawing.SystemColors.ControlText;
            this.panel20.Location = new System.Drawing.Point(670, 477);
            this.panel20.Name = "panel20";
            this.panel20.Size = new System.Drawing.Size(221, 157);
            this.panel20.TabIndex = 6;
            // 
            // panel19
            // 
            this.panel19.BackColor = System.Drawing.Color.Gray;
            this.panel19.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel19.ForeColor = System.Drawing.SystemColors.ControlText;
            this.panel19.Location = new System.Drawing.Point(448, 477);
            this.panel19.Name = "panel19";
            this.panel19.Size = new System.Drawing.Size(221, 157);
            this.panel19.TabIndex = 6;
            // 
            // panel18
            // 
            this.panel18.BackColor = System.Drawing.Color.Gray;
            this.panel18.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel18.ForeColor = System.Drawing.SystemColors.ControlText;
            this.panel18.Location = new System.Drawing.Point(227, 477);
            this.panel18.Name = "panel18";
            this.panel18.Size = new System.Drawing.Size(221, 157);
            this.panel18.TabIndex = 8;
            // 
            // panel17
            // 
            this.panel17.BackColor = System.Drawing.Color.Gray;
            this.panel17.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel17.ForeColor = System.Drawing.SystemColors.ControlText;
            this.panel17.Location = new System.Drawing.Point(6, 477);
            this.panel17.Name = "panel17";
            this.panel17.Size = new System.Drawing.Size(221, 157);
            this.panel17.TabIndex = 6;
            // 
            // panel16
            // 
            this.panel16.BackColor = System.Drawing.Color.Gray;
            this.panel16.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel16.ForeColor = System.Drawing.SystemColors.ControlText;
            this.panel16.Location = new System.Drawing.Point(670, 320);
            this.panel16.Name = "panel16";
            this.panel16.Size = new System.Drawing.Size(221, 157);
            this.panel16.TabIndex = 6;
            // 
            // panel15
            // 
            this.panel15.BackColor = System.Drawing.Color.Gray;
            this.panel15.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel15.ForeColor = System.Drawing.SystemColors.ControlText;
            this.panel15.Location = new System.Drawing.Point(448, 320);
            this.panel15.Name = "panel15";
            this.panel15.Size = new System.Drawing.Size(221, 157);
            this.panel15.TabIndex = 6;
            // 
            // panel14
            // 
            this.panel14.BackColor = System.Drawing.Color.Gray;
            this.panel14.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel14.ForeColor = System.Drawing.SystemColors.ControlText;
            this.panel14.Location = new System.Drawing.Point(227, 320);
            this.panel14.Name = "panel14";
            this.panel14.Size = new System.Drawing.Size(221, 157);
            this.panel14.TabIndex = 6;
            // 
            // panel13
            // 
            this.panel13.BackColor = System.Drawing.Color.Gray;
            this.panel13.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel13.ForeColor = System.Drawing.SystemColors.ControlText;
            this.panel13.Location = new System.Drawing.Point(6, 320);
            this.panel13.Name = "panel13";
            this.panel13.Size = new System.Drawing.Size(221, 157);
            this.panel13.TabIndex = 7;
            // 
            // panel12
            // 
            this.panel12.BackColor = System.Drawing.Color.Gray;
            this.panel12.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel12.ForeColor = System.Drawing.SystemColors.ControlText;
            this.panel12.Location = new System.Drawing.Point(670, 163);
            this.panel12.Name = "panel12";
            this.panel12.Size = new System.Drawing.Size(221, 157);
            this.panel12.TabIndex = 6;
            // 
            // panel11
            // 
            this.panel11.BackColor = System.Drawing.Color.Gray;
            this.panel11.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel11.ForeColor = System.Drawing.SystemColors.ControlText;
            this.panel11.Location = new System.Drawing.Point(448, 163);
            this.panel11.Name = "panel11";
            this.panel11.Size = new System.Drawing.Size(221, 157);
            this.panel11.TabIndex = 6;
            // 
            // panel10
            // 
            this.panel10.BackColor = System.Drawing.Color.Gray;
            this.panel10.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel10.ForeColor = System.Drawing.SystemColors.ControlText;
            this.panel10.Location = new System.Drawing.Point(227, 163);
            this.panel10.Name = "panel10";
            this.panel10.Size = new System.Drawing.Size(221, 157);
            this.panel10.TabIndex = 6;
            // 
            // panel9
            // 
            this.panel9.BackColor = System.Drawing.Color.Gray;
            this.panel9.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel9.ForeColor = System.Drawing.SystemColors.ControlText;
            this.panel9.Location = new System.Drawing.Point(6, 163);
            this.panel9.Name = "panel9";
            this.panel9.Size = new System.Drawing.Size(221, 157);
            this.panel9.TabIndex = 6;
            // 
            // panel8
            // 
            this.panel8.BackColor = System.Drawing.Color.Gray;
            this.panel8.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel8.ForeColor = System.Drawing.SystemColors.ControlText;
            this.panel8.Location = new System.Drawing.Point(670, 6);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(221, 157);
            this.panel8.TabIndex = 6;
            // 
            // panel7
            // 
            this.panel7.BackColor = System.Drawing.Color.Gray;
            this.panel7.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel7.ForeColor = System.Drawing.SystemColors.ControlText;
            this.panel7.Location = new System.Drawing.Point(448, 6);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(221, 157);
            this.panel7.TabIndex = 6;
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.Color.Gray;
            this.panel6.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel6.ForeColor = System.Drawing.SystemColors.ControlText;
            this.panel6.Location = new System.Drawing.Point(227, 6);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(221, 157);
            this.panel6.TabIndex = 6;
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.Gray;
            this.panel5.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel5.ForeColor = System.Drawing.SystemColors.ControlText;
            this.panel5.Location = new System.Drawing.Point(6, 6);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(221, 157);
            this.panel5.TabIndex = 5;
            // 
            // tabPage15
            // 
            this.tabPage15.Controls.Add(this.pictureBox4);
            this.tabPage15.Controls.Add(this.pictureBox3);
            this.tabPage15.Controls.Add(this.groupBox10);
            this.tabPage15.Controls.Add(this.label67);
            this.tabPage15.Controls.Add(this.progressBar1);
            this.tabPage15.Controls.Add(this.button1);
            this.tabPage15.Controls.Add(this.lv_Faces);
            this.tabPage15.Controls.Add(this.label65);
            this.tabPage15.Controls.Add(this.dtp_face_end1);
            this.tabPage15.Controls.Add(this.label66);
            this.tabPage15.Controls.Add(this.dtp_face_start1);
            this.tabPage15.Controls.Add(this.btn_Extra);
            this.tabPage15.Controls.Add(this.gb_SmartSearchType);
            this.tabPage15.Controls.Add(this.groupBox19);
            this.tabPage15.Location = new System.Drawing.Point(4, 22);
            this.tabPage15.Name = "tabPage15";
            this.tabPage15.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage15.Size = new System.Drawing.Size(1238, 661);
            this.tabPage15.TabIndex = 7;
            this.tabPage15.Text = "SmartSearch";
            this.tabPage15.UseVisualStyleBackColor = true;
            // 
            // pictureBox4
            // 
            this.pictureBox4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox4.Location = new System.Drawing.Point(1067, 468);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(131, 150);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox4.TabIndex = 53;
            this.pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox3.Location = new System.Drawing.Point(1067, 310);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(131, 150);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox3.TabIndex = 51;
            this.pictureBox3.TabStop = false;
            // 
            // groupBox10
            // 
            this.groupBox10.Controls.Add(this.lv_SearchImgRes);
            this.groupBox10.Location = new System.Drawing.Point(724, 300);
            this.groupBox10.Name = "groupBox10";
            this.groupBox10.Size = new System.Drawing.Size(337, 160);
            this.groupBox10.TabIndex = 52;
            this.groupBox10.TabStop = false;
            this.groupBox10.Text = "Search Results";
            // 
            // lv_SearchImgRes
            // 
            this.lv_SearchImgRes.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader35,
            this.columnHeader36,
            this.columnHeader37,
            this.columnHeader38});
            this.lv_SearchImgRes.FullRowSelect = true;
            this.lv_SearchImgRes.GridLines = true;
            this.lv_SearchImgRes.HideSelection = false;
            this.lv_SearchImgRes.Location = new System.Drawing.Point(6, 20);
            this.lv_SearchImgRes.Name = "lv_SearchImgRes";
            this.lv_SearchImgRes.Size = new System.Drawing.Size(325, 140);
            this.lv_SearchImgRes.TabIndex = 22;
            this.lv_SearchImgRes.UseCompatibleStateImageBehavior = false;
            this.lv_SearchImgRes.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader35
            // 
            this.columnHeader35.Text = "No";
            this.columnHeader35.Width = 40;
            // 
            // columnHeader36
            // 
            this.columnHeader36.Text = "Start";
            // 
            // columnHeader37
            // 
            this.columnHeader37.Text = "Similarity";
            this.columnHeader37.Width = 80;
            // 
            // columnHeader38
            // 
            this.columnHeader38.Text = "FaceFeatureId";
            this.columnHeader38.Width = 180;
            // 
            // label67
            // 
            this.label67.AutoSize = true;
            this.label67.Location = new System.Drawing.Point(777, 114);
            this.label67.Name = "label67";
            this.label67.Size = new System.Drawing.Size(29, 12);
            this.label67.TabIndex = 50;
            this.label67.Text = "进度";
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(812, 112);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(405, 18);
            this.progressBar1.TabIndex = 49;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(1143, 79);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 48;
            this.button1.Text = "Export";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // lv_Faces
            // 
            this.lv_Faces.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader43,
            this.columnHeader44,
            this.columnHeader45});
            this.lv_Faces.FullRowSelect = true;
            this.lv_Faces.GridLines = true;
            this.lv_Faces.HideSelection = false;
            this.lv_Faces.Location = new System.Drawing.Point(778, 136);
            this.lv_Faces.Name = "lv_Faces";
            this.lv_Faces.Size = new System.Drawing.Size(439, 135);
            this.lv_Faces.TabIndex = 47;
            this.lv_Faces.UseCompatibleStateImageBehavior = false;
            this.lv_Faces.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader43
            // 
            this.columnHeader43.Text = "No";
            this.columnHeader43.Width = 40;
            // 
            // columnHeader44
            // 
            this.columnHeader44.Text = "Time";
            this.columnHeader44.Width = 203;
            // 
            // columnHeader45
            // 
            this.columnHeader45.Text = "Identify Id";
            this.columnHeader45.Width = 122;
            // 
            // label65
            // 
            this.label65.AutoSize = true;
            this.label65.Location = new System.Drawing.Point(1026, 56);
            this.label65.Name = "label65";
            this.label65.Size = new System.Drawing.Size(23, 12);
            this.label65.TabIndex = 46;
            this.label65.Text = "End";
            // 
            // dtp_face_end1
            // 
            this.dtp_face_end1.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dtp_face_end1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_face_end1.Location = new System.Drawing.Point(1067, 50);
            this.dtp_face_end1.Name = "dtp_face_end1";
            this.dtp_face_end1.Size = new System.Drawing.Size(151, 21);
            this.dtp_face_end1.TabIndex = 44;
            // 
            // label66
            // 
            this.label66.AutoSize = true;
            this.label66.Location = new System.Drawing.Point(1026, 26);
            this.label66.Name = "label66";
            this.label66.Size = new System.Drawing.Size(35, 12);
            this.label66.TabIndex = 45;
            this.label66.Text = "Start";
            // 
            // dtp_face_start1
            // 
            this.dtp_face_start1.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dtp_face_start1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_face_start1.Location = new System.Drawing.Point(1067, 20);
            this.dtp_face_start1.Name = "dtp_face_start1";
            this.dtp_face_start1.Size = new System.Drawing.Size(151, 21);
            this.dtp_face_start1.TabIndex = 43;
            // 
            // btn_Extra
            // 
            this.btn_Extra.Location = new System.Drawing.Point(1062, 79);
            this.btn_Extra.Name = "btn_Extra";
            this.btn_Extra.Size = new System.Drawing.Size(75, 23);
            this.btn_Extra.TabIndex = 42;
            this.btn_Extra.Text = "Search";
            this.btn_Extra.UseVisualStyleBackColor = true;
            this.btn_Extra.Click += new System.EventHandler(this.btn_Extra_Click);
            // 
            // gb_SmartSearchType
            // 
            this.gb_SmartSearchType.Controls.Add(this.pictureBox9);
            this.gb_SmartSearchType.Controls.Add(this.groupBox22);
            this.gb_SmartSearchType.Controls.Add(this.groupBox20);
            this.gb_SmartSearchType.Controls.Add(this.groupBox21);
            this.gb_SmartSearchType.Controls.Add(this.rb_Vehicle);
            this.gb_SmartSearchType.Controls.Add(this.btn_SmartSearch);
            this.gb_SmartSearchType.Controls.Add(this.rb_Figure);
            this.gb_SmartSearchType.Controls.Add(this.dtp_SmartSearchEnd);
            this.gb_SmartSearchType.Controls.Add(this.rb_Face);
            this.gb_SmartSearchType.Controls.Add(this.dtp_SmartSearchStart);
            this.gb_SmartSearchType.Controls.Add(this.label85);
            this.gb_SmartSearchType.Controls.Add(this.label86);
            this.gb_SmartSearchType.Location = new System.Drawing.Point(12, 202);
            this.gb_SmartSearchType.Name = "gb_SmartSearchType";
            this.gb_SmartSearchType.Size = new System.Drawing.Size(670, 401);
            this.gb_SmartSearchType.TabIndex = 20;
            this.gb_SmartSearchType.TabStop = false;
            this.gb_SmartSearchType.Text = "SmartSearchType";
            // 
            // pictureBox9
            // 
            this.pictureBox9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox9.Location = new System.Drawing.Point(475, 203);
            this.pictureBox9.Name = "pictureBox9";
            this.pictureBox9.Size = new System.Drawing.Size(144, 160);
            this.pictureBox9.TabIndex = 23;
            this.pictureBox9.TabStop = false;
            this.pictureBox9.Click += new System.EventHandler(this.pictureBox9_Click);
            // 
            // groupBox22
            // 
            this.groupBox22.Controls.Add(this.checkBox5);
            this.groupBox22.Controls.Add(this.checkBox6);
            this.groupBox22.Controls.Add(this.label90);
            this.groupBox22.Controls.Add(this.checkBox7);
            this.groupBox22.Controls.Add(this.checkBox8);
            this.groupBox22.Location = new System.Drawing.Point(10, 240);
            this.groupBox22.Name = "groupBox22";
            this.groupBox22.Size = new System.Drawing.Size(397, 81);
            this.groupBox22.TabIndex = 22;
            this.groupBox22.TabStop = false;
            this.groupBox22.Text = "Vehicle";
            this.groupBox22.Visible = false;
            // 
            // checkBox5
            // 
            this.checkBox5.AutoSize = true;
            this.checkBox5.Location = new System.Drawing.Point(180, 55);
            this.checkBox5.Name = "checkBox5";
            this.checkBox5.Size = new System.Drawing.Size(84, 16);
            this.checkBox5.TabIndex = 25;
            this.checkBox5.Text = "MotorCycle";
            this.checkBox5.UseVisualStyleBackColor = true;
            // 
            // checkBox6
            // 
            this.checkBox6.AutoSize = true;
            this.checkBox6.Location = new System.Drawing.Point(94, 55);
            this.checkBox6.Name = "checkBox6";
            this.checkBox6.Size = new System.Drawing.Size(42, 16);
            this.checkBox6.TabIndex = 24;
            this.checkBox6.Text = "Car";
            this.checkBox6.UseVisualStyleBackColor = true;
            // 
            // label90
            // 
            this.label90.AutoSize = true;
            this.label90.Location = new System.Drawing.Point(10, 26);
            this.label90.Name = "label90";
            this.label90.Size = new System.Drawing.Size(35, 12);
            this.label90.TabIndex = 22;
            this.label90.Text = "Event";
            // 
            // checkBox7
            // 
            this.checkBox7.AutoSize = true;
            this.checkBox7.Location = new System.Drawing.Point(180, 26);
            this.checkBox7.Name = "checkBox7";
            this.checkBox7.Size = new System.Drawing.Size(78, 16);
            this.checkBox7.TabIndex = 21;
            this.checkBox7.Text = "checkBox7";
            this.checkBox7.UseVisualStyleBackColor = true;
            // 
            // checkBox8
            // 
            this.checkBox8.AutoSize = true;
            this.checkBox8.Location = new System.Drawing.Point(94, 26);
            this.checkBox8.Name = "checkBox8";
            this.checkBox8.Size = new System.Drawing.Size(78, 16);
            this.checkBox8.TabIndex = 20;
            this.checkBox8.Text = "checkBox8";
            this.checkBox8.UseVisualStyleBackColor = true;
            // 
            // groupBox20
            // 
            this.groupBox20.Controls.Add(this.rb_Search_BlockList);
            this.groupBox20.Controls.Add(this.rb_Search_All);
            this.groupBox20.Controls.Add(this.rb_Search_Stranger);
            this.groupBox20.Controls.Add(this.rb_Search_AllowList);
            this.groupBox20.Location = new System.Drawing.Point(10, 56);
            this.groupBox20.Name = "groupBox20";
            this.groupBox20.Size = new System.Drawing.Size(425, 73);
            this.groupBox20.TabIndex = 16;
            this.groupBox20.TabStop = false;
            this.groupBox20.Text = "Face";
            // 
            // rb_Search_BlockList
            // 
            this.rb_Search_BlockList.AutoSize = true;
            this.rb_Search_BlockList.Location = new System.Drawing.Point(255, 29);
            this.rb_Search_BlockList.Name = "rb_Search_BlockList";
            this.rb_Search_BlockList.Size = new System.Drawing.Size(77, 16);
            this.rb_Search_BlockList.TabIndex = 19;
            this.rb_Search_BlockList.Text = "BlockList";
            this.rb_Search_BlockList.UseVisualStyleBackColor = true;
            // 
            // rb_Search_All
            // 
            this.rb_Search_All.AutoSize = true;
            this.rb_Search_All.Checked = true;
            this.rb_Search_All.Location = new System.Drawing.Point(14, 29);
            this.rb_Search_All.Name = "rb_Search_All";
            this.rb_Search_All.Size = new System.Drawing.Size(41, 16);
            this.rb_Search_All.TabIndex = 16;
            this.rb_Search_All.TabStop = true;
            this.rb_Search_All.Text = "All";
            this.rb_Search_All.UseVisualStyleBackColor = true;
            // 
            // rb_Search_Stranger
            // 
            this.rb_Search_Stranger.AutoSize = true;
            this.rb_Search_Stranger.Location = new System.Drawing.Point(167, 29);
            this.rb_Search_Stranger.Name = "rb_Search_Stranger";
            this.rb_Search_Stranger.Size = new System.Drawing.Size(71, 16);
            this.rb_Search_Stranger.TabIndex = 18;
            this.rb_Search_Stranger.Text = "Stranger";
            this.rb_Search_Stranger.UseVisualStyleBackColor = true;
            // 
            // rb_Search_AllowList
            // 
            this.rb_Search_AllowList.AutoSize = true;
            this.rb_Search_AllowList.Location = new System.Drawing.Point(81, 29);
            this.rb_Search_AllowList.Name = "rb_Search_AllowList";
            this.rb_Search_AllowList.Size = new System.Drawing.Size(77, 16);
            this.rb_Search_AllowList.TabIndex = 17;
            this.rb_Search_AllowList.Text = "AllowList";
            this.rb_Search_AllowList.UseVisualStyleBackColor = true;
            // 
            // groupBox21
            // 
            this.groupBox21.Controls.Add(this.checkBox4);
            this.groupBox21.Controls.Add(this.checkBox3);
            this.groupBox21.Controls.Add(this.label88);
            this.groupBox21.Controls.Add(this.label87);
            this.groupBox21.Controls.Add(this.checkBox2);
            this.groupBox21.Controls.Add(this.checkBox1);
            this.groupBox21.Location = new System.Drawing.Point(10, 143);
            this.groupBox21.Name = "groupBox21";
            this.groupBox21.Size = new System.Drawing.Size(397, 83);
            this.groupBox21.TabIndex = 21;
            this.groupBox21.TabStop = false;
            this.groupBox21.Text = "Figure";
            this.groupBox21.Visible = false;
            // 
            // checkBox4
            // 
            this.checkBox4.AutoSize = true;
            this.checkBox4.Location = new System.Drawing.Point(179, 51);
            this.checkBox4.Name = "checkBox4";
            this.checkBox4.Size = new System.Drawing.Size(78, 16);
            this.checkBox4.TabIndex = 25;
            this.checkBox4.Text = "checkBox4";
            this.checkBox4.UseVisualStyleBackColor = true;
            // 
            // checkBox3
            // 
            this.checkBox3.AutoSize = true;
            this.checkBox3.Location = new System.Drawing.Point(93, 51);
            this.checkBox3.Name = "checkBox3";
            this.checkBox3.Size = new System.Drawing.Size(78, 16);
            this.checkBox3.TabIndex = 24;
            this.checkBox3.Text = "checkBox3";
            this.checkBox3.UseVisualStyleBackColor = true;
            // 
            // label88
            // 
            this.label88.AutoSize = true;
            this.label88.Location = new System.Drawing.Point(9, 51);
            this.label88.Name = "label88";
            this.label88.Size = new System.Drawing.Size(23, 12);
            this.label88.TabIndex = 23;
            this.label88.Text = "Sex";
            // 
            // label87
            // 
            this.label87.AutoSize = true;
            this.label87.Location = new System.Drawing.Point(9, 21);
            this.label87.Name = "label87";
            this.label87.Size = new System.Drawing.Size(35, 12);
            this.label87.TabIndex = 22;
            this.label87.Text = "Event";
            // 
            // checkBox2
            // 
            this.checkBox2.AutoSize = true;
            this.checkBox2.Location = new System.Drawing.Point(179, 21);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new System.Drawing.Size(78, 16);
            this.checkBox2.TabIndex = 21;
            this.checkBox2.Text = "checkBox2";
            this.checkBox2.UseVisualStyleBackColor = true;
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(93, 21);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(78, 16);
            this.checkBox1.TabIndex = 20;
            this.checkBox1.Text = "checkBox1";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // rb_Vehicle
            // 
            this.rb_Vehicle.AutoSize = true;
            this.rb_Vehicle.Location = new System.Drawing.Point(245, 24);
            this.rb_Vehicle.Name = "rb_Vehicle";
            this.rb_Vehicle.Size = new System.Drawing.Size(65, 16);
            this.rb_Vehicle.TabIndex = 14;
            this.rb_Vehicle.Text = "Vehicle";
            this.rb_Vehicle.UseVisualStyleBackColor = true;
            // 
            // btn_SmartSearch
            // 
            this.btn_SmartSearch.Location = new System.Drawing.Point(476, 157);
            this.btn_SmartSearch.Name = "btn_SmartSearch";
            this.btn_SmartSearch.Size = new System.Drawing.Size(122, 23);
            this.btn_SmartSearch.TabIndex = 3;
            this.btn_SmartSearch.Text = "SmartSearch";
            this.btn_SmartSearch.UseVisualStyleBackColor = true;
            this.btn_SmartSearch.Click += new System.EventHandler(this.btn_SmartSearch_Click);
            // 
            // rb_Figure
            // 
            this.rb_Figure.AutoSize = true;
            this.rb_Figure.Location = new System.Drawing.Point(126, 24);
            this.rb_Figure.Name = "rb_Figure";
            this.rb_Figure.Size = new System.Drawing.Size(59, 16);
            this.rb_Figure.TabIndex = 13;
            this.rb_Figure.Text = "Figure";
            this.rb_Figure.UseVisualStyleBackColor = true;
            // 
            // dtp_SmartSearchEnd
            // 
            this.dtp_SmartSearchEnd.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dtp_SmartSearchEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_SmartSearchEnd.Location = new System.Drawing.Point(498, 51);
            this.dtp_SmartSearchEnd.Name = "dtp_SmartSearchEnd";
            this.dtp_SmartSearchEnd.Size = new System.Drawing.Size(151, 21);
            this.dtp_SmartSearchEnd.TabIndex = 17;
            // 
            // rb_Face
            // 
            this.rb_Face.AutoSize = true;
            this.rb_Face.Checked = true;
            this.rb_Face.Location = new System.Drawing.Point(23, 24);
            this.rb_Face.Name = "rb_Face";
            this.rb_Face.Size = new System.Drawing.Size(47, 16);
            this.rb_Face.TabIndex = 12;
            this.rb_Face.TabStop = true;
            this.rb_Face.Text = "Face";
            this.rb_Face.UseVisualStyleBackColor = true;
            // 
            // dtp_SmartSearchStart
            // 
            this.dtp_SmartSearchStart.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dtp_SmartSearchStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_SmartSearchStart.Location = new System.Drawing.Point(498, 21);
            this.dtp_SmartSearchStart.Name = "dtp_SmartSearchStart";
            this.dtp_SmartSearchStart.Size = new System.Drawing.Size(151, 21);
            this.dtp_SmartSearchStart.TabIndex = 16;
            // 
            // label85
            // 
            this.label85.AutoSize = true;
            this.label85.Location = new System.Drawing.Point(457, 57);
            this.label85.Name = "label85";
            this.label85.Size = new System.Drawing.Size(23, 12);
            this.label85.TabIndex = 19;
            this.label85.Text = "End";
            // 
            // label86
            // 
            this.label86.AutoSize = true;
            this.label86.Location = new System.Drawing.Point(457, 27);
            this.label86.Name = "label86";
            this.label86.Size = new System.Drawing.Size(35, 12);
            this.label86.TabIndex = 18;
            this.label86.Text = "Start";
            // 
            // groupBox19
            // 
            this.groupBox19.Controls.Add(this.rb_TargetInfo);
            this.groupBox19.Controls.Add(this.btn_ViewSnapPic);
            this.groupBox19.Controls.Add(this.rb_OriginalPic);
            this.groupBox19.Controls.Add(this.rb_FacePic);
            this.groupBox19.Controls.Add(this.pictureBox8);
            this.groupBox19.Controls.Add(this.label84);
            this.groupBox19.Controls.Add(this.comboBox1);
            this.groupBox19.Controls.Add(this.button3);
            this.groupBox19.Controls.Add(this.lv_ChSnapList);
            this.groupBox19.Location = new System.Drawing.Point(6, 6);
            this.groupBox19.Name = "groupBox19";
            this.groupBox19.Size = new System.Drawing.Size(743, 183);
            this.groupBox19.TabIndex = 11;
            this.groupBox19.TabStop = false;
            this.groupBox19.Text = "CH snap face image";
            // 
            // rb_TargetInfo
            // 
            this.rb_TargetInfo.AutoSize = true;
            this.rb_TargetInfo.Location = new System.Drawing.Point(482, 130);
            this.rb_TargetInfo.Name = "rb_TargetInfo";
            this.rb_TargetInfo.Size = new System.Drawing.Size(59, 16);
            this.rb_TargetInfo.TabIndex = 25;
            this.rb_TargetInfo.TabStop = true;
            this.rb_TargetInfo.Text = "target";
            this.rb_TargetInfo.UseVisualStyleBackColor = true;
            // 
            // btn_ViewSnapPic
            // 
            this.btn_ViewSnapPic.Location = new System.Drawing.Point(595, 63);
            this.btn_ViewSnapPic.Name = "btn_ViewSnapPic";
            this.btn_ViewSnapPic.Size = new System.Drawing.Size(98, 23);
            this.btn_ViewSnapPic.TabIndex = 24;
            this.btn_ViewSnapPic.Text = "View Picture";
            this.btn_ViewSnapPic.UseVisualStyleBackColor = true;
            this.btn_ViewSnapPic.Click += new System.EventHandler(this.btn_ViewSnapPic_Click);
            // 
            // rb_OriginalPic
            // 
            this.rb_OriginalPic.AutoSize = true;
            this.rb_OriginalPic.Location = new System.Drawing.Point(482, 94);
            this.rb_OriginalPic.Name = "rb_OriginalPic";
            this.rb_OriginalPic.Size = new System.Drawing.Size(71, 16);
            this.rb_OriginalPic.TabIndex = 23;
            this.rb_OriginalPic.Text = "original";
            this.rb_OriginalPic.UseVisualStyleBackColor = true;
            // 
            // rb_FacePic
            // 
            this.rb_FacePic.AutoSize = true;
            this.rb_FacePic.Checked = true;
            this.rb_FacePic.Location = new System.Drawing.Point(482, 63);
            this.rb_FacePic.Name = "rb_FacePic";
            this.rb_FacePic.Size = new System.Drawing.Size(47, 16);
            this.rb_FacePic.TabIndex = 22;
            this.rb_FacePic.TabStop = true;
            this.rb_FacePic.Text = "face";
            this.rb_FacePic.UseVisualStyleBackColor = true;
            // 
            // pictureBox8
            // 
            this.pictureBox8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox8.Location = new System.Drawing.Point(337, 23);
            this.pictureBox8.Name = "pictureBox8";
            this.pictureBox8.Size = new System.Drawing.Size(131, 150);
            this.pictureBox8.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox8.TabIndex = 21;
            this.pictureBox8.TabStop = false;
            // 
            // label84
            // 
            this.label84.AutoSize = true;
            this.label84.Location = new System.Drawing.Point(479, 26);
            this.label84.Name = "label84";
            this.label84.Size = new System.Drawing.Size(47, 12);
            this.label84.TabIndex = 20;
            this.label84.Text = "Channel";
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(532, 23);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(93, 20);
            this.comboBox1.TabIndex = 11;
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(595, 150);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(122, 23);
            this.button3.TabIndex = 4;
            this.button3.Text = "Search img by img";
            this.button3.UseVisualStyleBackColor = true;
            // 
            // lv_ChSnapList
            // 
            this.lv_ChSnapList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader56,
            this.columnHeader57,
            this.columnHeader58,
            this.columnHeader59});
            this.lv_ChSnapList.FullRowSelect = true;
            this.lv_ChSnapList.GridLines = true;
            this.lv_ChSnapList.HideSelection = false;
            this.lv_ChSnapList.Location = new System.Drawing.Point(6, 20);
            this.lv_ChSnapList.Name = "lv_ChSnapList";
            this.lv_ChSnapList.Size = new System.Drawing.Size(325, 153);
            this.lv_ChSnapList.TabIndex = 2;
            this.lv_ChSnapList.UseCompatibleStateImageBehavior = false;
            this.lv_ChSnapList.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader56
            // 
            this.columnHeader56.Text = "No";
            this.columnHeader56.Width = 40;
            // 
            // columnHeader57
            // 
            this.columnHeader57.Text = "Id";
            this.columnHeader57.Width = 40;
            // 
            // columnHeader58
            // 
            this.columnHeader58.Text = "Channel";
            // 
            // columnHeader59
            // 
            this.columnHeader59.Text = "Time";
            this.columnHeader59.Width = 180;
            // 
            // tabPage19
            // 
            this.tabPage19.Controls.Add(this.btn_NotDisplay);
            this.tabPage19.Controls.Add(this.btn_Display);
            this.tabPage19.Controls.Add(this.groupBox14);
            this.tabPage19.Controls.Add(this.groupBox11);
            this.tabPage19.Controls.Add(this.groupBox13);
            this.tabPage19.Location = new System.Drawing.Point(4, 22);
            this.tabPage19.Name = "tabPage19";
            this.tabPage19.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage19.Size = new System.Drawing.Size(1238, 661);
            this.tabPage19.TabIndex = 9;
            this.tabPage19.Text = "Intelligent Alarm Config && Display";
            this.tabPage19.UseVisualStyleBackColor = true;
            // 
            // btn_NotDisplay
            // 
            this.btn_NotDisplay.Location = new System.Drawing.Point(852, 31);
            this.btn_NotDisplay.Name = "btn_NotDisplay";
            this.btn_NotDisplay.Size = new System.Drawing.Size(91, 23);
            this.btn_NotDisplay.TabIndex = 115;
            this.btn_NotDisplay.Text = "Stop Display";
            this.btn_NotDisplay.UseVisualStyleBackColor = true;
            this.btn_NotDisplay.Click += new System.EventHandler(this.btn_NotDisplay_Click);
            // 
            // btn_Display
            // 
            this.btn_Display.Location = new System.Drawing.Point(755, 31);
            this.btn_Display.Name = "btn_Display";
            this.btn_Display.Size = new System.Drawing.Size(91, 23);
            this.btn_Display.TabIndex = 114;
            this.btn_Display.Text = "Start Display";
            this.toolTip1.SetToolTip(this.btn_Display, "abc");
            this.btn_Display.UseVisualStyleBackColor = true;
            this.btn_Display.Click += new System.EventHandler(this.btn_Display_Click);
            // 
            // groupBox14
            // 
            this.groupBox14.Controls.Add(this.label45);
            this.groupBox14.Controls.Add(this.label41);
            this.groupBox14.Controls.Add(this.label51);
            this.groupBox14.Controls.Add(this.label49);
            this.groupBox14.Controls.Add(this.label48);
            this.groupBox14.Controls.Add(this.label47);
            this.groupBox14.Controls.Add(this.pb_SourcePic);
            this.groupBox14.Controls.Add(this.pb_SnapPic);
            this.groupBox14.Controls.Add(this.pb_TargetPic);
            this.groupBox14.Location = new System.Drawing.Point(661, 76);
            this.groupBox14.Name = "groupBox14";
            this.groupBox14.Size = new System.Drawing.Size(571, 573);
            this.groupBox14.TabIndex = 113;
            this.groupBox14.TabStop = false;
            this.groupBox14.Text = "Intelligent Alarm Display";
            // 
            // label45
            // 
            this.label45.AutoSize = true;
            this.label45.Location = new System.Drawing.Point(12, 468);
            this.label45.Name = "label45";
            this.label45.Size = new System.Drawing.Size(47, 12);
            this.label45.TabIndex = 116;
            this.label45.Text = "label45";
            // 
            // label41
            // 
            this.label41.AutoSize = true;
            this.label41.Location = new System.Drawing.Point(14, 437);
            this.label41.Name = "label41";
            this.label41.Size = new System.Drawing.Size(0, 12);
            this.label41.TabIndex = 115;
            // 
            // label51
            // 
            this.label51.AutoSize = true;
            this.label51.Location = new System.Drawing.Point(351, 21);
            this.label51.Name = "label51";
            this.label51.Size = new System.Drawing.Size(0, 12);
            this.label51.TabIndex = 114;
            // 
            // label49
            // 
            this.label49.AutoSize = true;
            this.label49.Location = new System.Drawing.Point(151, 211);
            this.label49.Name = "label49";
            this.label49.Size = new System.Drawing.Size(89, 12);
            this.label49.TabIndex = 37;
            this.label49.Text = "Source Picture";
            // 
            // label48
            // 
            this.label48.AutoSize = true;
            this.label48.Location = new System.Drawing.Point(208, 21);
            this.label48.Name = "label48";
            this.label48.Size = new System.Drawing.Size(89, 12);
            this.label48.TabIndex = 36;
            this.label48.Text = "Target Picture";
            // 
            // label47
            // 
            this.label47.AutoSize = true;
            this.label47.Location = new System.Drawing.Point(39, 21);
            this.label47.Name = "label47";
            this.label47.Size = new System.Drawing.Size(77, 12);
            this.label47.TabIndex = 35;
            this.label47.Text = "Snap Picture";
            // 
            // pb_SourcePic
            // 
            this.pb_SourcePic.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pb_SourcePic.Location = new System.Drawing.Point(15, 226);
            this.pb_SourcePic.Name = "pb_SourcePic";
            this.pb_SourcePic.Size = new System.Drawing.Size(305, 187);
            this.pb_SourcePic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pb_SourcePic.TabIndex = 34;
            this.pb_SourcePic.TabStop = false;
            // 
            // pb_SnapPic
            // 
            this.pb_SnapPic.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pb_SnapPic.Location = new System.Drawing.Point(16, 39);
            this.pb_SnapPic.Name = "pb_SnapPic";
            this.pb_SnapPic.Size = new System.Drawing.Size(131, 150);
            this.pb_SnapPic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pb_SnapPic.TabIndex = 33;
            this.pb_SnapPic.TabStop = false;
            // 
            // pb_TargetPic
            // 
            this.pb_TargetPic.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pb_TargetPic.Location = new System.Drawing.Point(189, 41);
            this.pb_TargetPic.Name = "pb_TargetPic";
            this.pb_TargetPic.Size = new System.Drawing.Size(131, 150);
            this.pb_TargetPic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pb_TargetPic.TabIndex = 32;
            this.pb_TargetPic.TabStop = false;
            // 
            // groupBox11
            // 
            this.groupBox11.Controls.Add(this.groupBox26);
            this.groupBox11.Controls.Add(this.groupBox24);
            this.groupBox11.Controls.Add(this.groupBox25);
            this.groupBox11.Controls.Add(this.groupBox23);
            this.groupBox11.Location = new System.Drawing.Point(6, 75);
            this.groupBox11.Name = "groupBox11";
            this.groupBox11.Size = new System.Drawing.Size(586, 450);
            this.groupBox11.TabIndex = 112;
            this.groupBox11.TabStop = false;
            this.groupBox11.Text = "IPC Intelligent config";
            // 
            // groupBox26
            // 
            this.groupBox26.Controls.Add(this.btn_GetPassLineData);
            this.groupBox26.Controls.Add(this.btn_ResetPassLineData);
            this.groupBox26.Controls.Add(this.cb_PassLineEnable);
            this.groupBox26.Controls.Add(this.btn_GetPassLineConfig);
            this.groupBox26.Controls.Add(this.btn_SetPassLineConfig);
            this.groupBox26.Location = new System.Drawing.Point(12, 365);
            this.groupBox26.Name = "groupBox26";
            this.groupBox26.Size = new System.Drawing.Size(482, 66);
            this.groupBox26.TabIndex = 108;
            this.groupBox26.TabStop = false;
            this.groupBox26.Text = "PassLineConfig";
            // 
            // btn_GetPassLineData
            // 
            this.btn_GetPassLineData.Location = new System.Drawing.Point(387, 25);
            this.btn_GetPassLineData.Name = "btn_GetPassLineData";
            this.btn_GetPassLineData.Size = new System.Drawing.Size(75, 23);
            this.btn_GetPassLineData.TabIndex = 4;
            this.btn_GetPassLineData.Text = "GetData";
            this.btn_GetPassLineData.UseVisualStyleBackColor = true;
            this.btn_GetPassLineData.Click += new System.EventHandler(this.btn_GetPassLineData_Click);
            // 
            // btn_ResetPassLineData
            // 
            this.btn_ResetPassLineData.Location = new System.Drawing.Point(308, 25);
            this.btn_ResetPassLineData.Name = "btn_ResetPassLineData";
            this.btn_ResetPassLineData.Size = new System.Drawing.Size(75, 23);
            this.btn_ResetPassLineData.TabIndex = 3;
            this.btn_ResetPassLineData.Text = "Reset";
            this.btn_ResetPassLineData.UseVisualStyleBackColor = true;
            this.btn_ResetPassLineData.Click += new System.EventHandler(this.btn_ResetPassLineData_Click);
            // 
            // cb_PassLineEnable
            // 
            this.cb_PassLineEnable.AutoSize = true;
            this.cb_PassLineEnable.Location = new System.Drawing.Point(21, 26);
            this.cb_PassLineEnable.Name = "cb_PassLineEnable";
            this.cb_PassLineEnable.Size = new System.Drawing.Size(60, 16);
            this.cb_PassLineEnable.TabIndex = 0;
            this.cb_PassLineEnable.Text = "Enable";
            this.cb_PassLineEnable.UseVisualStyleBackColor = true;
            // 
            // btn_GetPassLineConfig
            // 
            this.btn_GetPassLineConfig.Location = new System.Drawing.Point(146, 26);
            this.btn_GetPassLineConfig.Name = "btn_GetPassLineConfig";
            this.btn_GetPassLineConfig.Size = new System.Drawing.Size(75, 21);
            this.btn_GetPassLineConfig.TabIndex = 1;
            this.btn_GetPassLineConfig.Text = "Get";
            this.btn_GetPassLineConfig.UseVisualStyleBackColor = true;
            this.btn_GetPassLineConfig.Click += new System.EventHandler(this.btn_GetPassLineConfig_Click);
            // 
            // btn_SetPassLineConfig
            // 
            this.btn_SetPassLineConfig.Location = new System.Drawing.Point(227, 26);
            this.btn_SetPassLineConfig.Name = "btn_SetPassLineConfig";
            this.btn_SetPassLineConfig.Size = new System.Drawing.Size(75, 21);
            this.btn_SetPassLineConfig.TabIndex = 2;
            this.btn_SetPassLineConfig.Text = "Set";
            this.btn_SetPassLineConfig.UseVisualStyleBackColor = true;
            this.btn_SetPassLineConfig.Click += new System.EventHandler(this.btn_SetPassLineConfig_Click);
            // 
            // groupBox24
            // 
            this.groupBox24.Controls.Add(this.cb_BeeperEnable_M);
            this.groupBox24.Controls.Add(this.cb_SDRecordEnable_M);
            this.groupBox24.Controls.Add(this.cb_MaskEnable);
            this.groupBox24.Controls.Add(this.cb_SDCaptureEnable_M);
            this.groupBox24.Controls.Add(this.btn_GetMaskConfig);
            this.groupBox24.Controls.Add(this.btn_SetMaskConfig);
            this.groupBox24.Controls.Add(this.cmb_AlarmTimeMask);
            this.groupBox24.Controls.Add(this.label104);
            this.groupBox24.Location = new System.Drawing.Point(12, 262);
            this.groupBox24.Name = "groupBox24";
            this.groupBox24.Size = new System.Drawing.Size(482, 97);
            this.groupBox24.TabIndex = 107;
            this.groupBox24.TabStop = false;
            this.groupBox24.Text = "Mask Config";
            // 
            // cb_BeeperEnable_M
            // 
            this.cb_BeeperEnable_M.AutoSize = true;
            this.cb_BeeperEnable_M.Location = new System.Drawing.Point(233, 58);
            this.cb_BeeperEnable_M.Name = "cb_BeeperEnable_M";
            this.cb_BeeperEnable_M.Size = new System.Drawing.Size(90, 16);
            this.cb_BeeperEnable_M.TabIndex = 13;
            this.cb_BeeperEnable_M.Text = "Alarm audio";
            this.cb_BeeperEnable_M.UseVisualStyleBackColor = true;
            // 
            // cb_SDRecordEnable_M
            // 
            this.cb_SDRecordEnable_M.AutoSize = true;
            this.cb_SDRecordEnable_M.Location = new System.Drawing.Point(383, 58);
            this.cb_SDRecordEnable_M.Name = "cb_SDRecordEnable_M";
            this.cb_SDRecordEnable_M.Size = new System.Drawing.Size(60, 16);
            this.cb_SDRecordEnable_M.TabIndex = 15;
            this.cb_SDRecordEnable_M.Text = "Record";
            this.cb_SDRecordEnable_M.UseVisualStyleBackColor = true;
            // 
            // cb_MaskEnable
            // 
            this.cb_MaskEnable.AutoSize = true;
            this.cb_MaskEnable.Location = new System.Drawing.Point(21, 26);
            this.cb_MaskEnable.Name = "cb_MaskEnable";
            this.cb_MaskEnable.Size = new System.Drawing.Size(60, 16);
            this.cb_MaskEnable.TabIndex = 0;
            this.cb_MaskEnable.Text = "Enable";
            this.cb_MaskEnable.UseVisualStyleBackColor = true;
            // 
            // cb_SDCaptureEnable_M
            // 
            this.cb_SDCaptureEnable_M.AutoSize = true;
            this.cb_SDCaptureEnable_M.Location = new System.Drawing.Point(329, 58);
            this.cb_SDCaptureEnable_M.Name = "cb_SDCaptureEnable_M";
            this.cb_SDCaptureEnable_M.Size = new System.Drawing.Size(48, 16);
            this.cb_SDCaptureEnable_M.TabIndex = 14;
            this.cb_SDCaptureEnable_M.Text = "snap";
            this.cb_SDCaptureEnable_M.UseVisualStyleBackColor = true;
            // 
            // btn_GetMaskConfig
            // 
            this.btn_GetMaskConfig.Location = new System.Drawing.Point(251, 26);
            this.btn_GetMaskConfig.Name = "btn_GetMaskConfig";
            this.btn_GetMaskConfig.Size = new System.Drawing.Size(75, 21);
            this.btn_GetMaskConfig.TabIndex = 1;
            this.btn_GetMaskConfig.Text = "Get";
            this.btn_GetMaskConfig.UseVisualStyleBackColor = true;
            this.btn_GetMaskConfig.Click += new System.EventHandler(this.btn_GetMaskConfig_Click);
            // 
            // btn_SetMaskConfig
            // 
            this.btn_SetMaskConfig.Location = new System.Drawing.Point(344, 26);
            this.btn_SetMaskConfig.Name = "btn_SetMaskConfig";
            this.btn_SetMaskConfig.Size = new System.Drawing.Size(75, 21);
            this.btn_SetMaskConfig.TabIndex = 2;
            this.btn_SetMaskConfig.Text = "Set";
            this.btn_SetMaskConfig.UseVisualStyleBackColor = true;
            this.btn_SetMaskConfig.Click += new System.EventHandler(this.btn_SetMaskConfig_Click);
            // 
            // cmb_AlarmTimeMask
            // 
            this.cmb_AlarmTimeMask.FormattingEnabled = true;
            this.cmb_AlarmTimeMask.Items.AddRange(new object[] {
            "3s",
            "5s",
            "10s",
            "20s",
            "30s",
            "60s",
            "2min"});
            this.cmb_AlarmTimeMask.Location = new System.Drawing.Point(92, 56);
            this.cmb_AlarmTimeMask.Name = "cmb_AlarmTimeMask";
            this.cmb_AlarmTimeMask.Size = new System.Drawing.Size(121, 20);
            this.cmb_AlarmTimeMask.TabIndex = 5;
            // 
            // label104
            // 
            this.label104.AutoSize = true;
            this.label104.Location = new System.Drawing.Point(21, 59);
            this.label104.Name = "label104";
            this.label104.Size = new System.Drawing.Size(59, 12);
            this.label104.TabIndex = 6;
            this.label104.Text = "Hold Time";
            // 
            // groupBox25
            // 
            this.groupBox25.Controls.Add(this.cb_ThermalEnable);
            this.groupBox25.Controls.Add(this.btn_GetThermalConfig);
            this.groupBox25.Controls.Add(this.btn_SetThermalConfig);
            this.groupBox25.Location = new System.Drawing.Point(12, 190);
            this.groupBox25.Name = "groupBox25";
            this.groupBox25.Size = new System.Drawing.Size(482, 66);
            this.groupBox25.TabIndex = 106;
            this.groupBox25.TabStop = false;
            this.groupBox25.Text = "Thermal Config";
            // 
            // cb_ThermalEnable
            // 
            this.cb_ThermalEnable.AutoSize = true;
            this.cb_ThermalEnable.Location = new System.Drawing.Point(21, 26);
            this.cb_ThermalEnable.Name = "cb_ThermalEnable";
            this.cb_ThermalEnable.Size = new System.Drawing.Size(60, 16);
            this.cb_ThermalEnable.TabIndex = 0;
            this.cb_ThermalEnable.Text = "Enable";
            this.cb_ThermalEnable.UseVisualStyleBackColor = true;
            // 
            // btn_GetThermalConfig
            // 
            this.btn_GetThermalConfig.Location = new System.Drawing.Point(251, 26);
            this.btn_GetThermalConfig.Name = "btn_GetThermalConfig";
            this.btn_GetThermalConfig.Size = new System.Drawing.Size(75, 21);
            this.btn_GetThermalConfig.TabIndex = 1;
            this.btn_GetThermalConfig.Text = "Get";
            this.btn_GetThermalConfig.UseVisualStyleBackColor = true;
            this.btn_GetThermalConfig.Click += new System.EventHandler(this.btn_GetThermalConfig_Click);
            // 
            // btn_SetThermalConfig
            // 
            this.btn_SetThermalConfig.Location = new System.Drawing.Point(344, 26);
            this.btn_SetThermalConfig.Name = "btn_SetThermalConfig";
            this.btn_SetThermalConfig.Size = new System.Drawing.Size(75, 21);
            this.btn_SetThermalConfig.TabIndex = 2;
            this.btn_SetThermalConfig.Text = "Set";
            this.btn_SetThermalConfig.UseVisualStyleBackColor = true;
            this.btn_SetThermalConfig.Visible = false;
            this.btn_SetThermalConfig.Click += new System.EventHandler(this.btn_SetThermalConfig_Click);
            // 
            // groupBox23
            // 
            this.groupBox23.Controls.Add(this.cb_BeeperEnable_T);
            this.groupBox23.Controls.Add(this.cb_SDRecordEnable_T);
            this.groupBox23.Controls.Add(this.cb_temperatureEnable);
            this.groupBox23.Controls.Add(this.cb_SDCaptureEnable_T);
            this.groupBox23.Controls.Add(this.btn_GetTemperatureConfig);
            this.groupBox23.Controls.Add(this.btn_SetTemperatureConfig);
            this.groupBox23.Controls.Add(this.label100);
            this.groupBox23.Controls.Add(this.cmb_Unit);
            this.groupBox23.Controls.Add(this.label99);
            this.groupBox23.Controls.Add(this.label97);
            this.groupBox23.Controls.Add(this.tb_LowLimit);
            this.groupBox23.Controls.Add(this.cmb_AlarmTimeTemperature);
            this.groupBox23.Controls.Add(this.tb_HighLimit);
            this.groupBox23.Controls.Add(this.label98);
            this.groupBox23.Controls.Add(this.cb_TooLowAlarmEnable);
            this.groupBox23.Controls.Add(this.cb_TooHighAlarmEnable);
            this.groupBox23.Location = new System.Drawing.Point(12, 14);
            this.groupBox23.Name = "groupBox23";
            this.groupBox23.Size = new System.Drawing.Size(482, 170);
            this.groupBox23.TabIndex = 105;
            this.groupBox23.TabStop = false;
            this.groupBox23.Text = "Temperature Config";
            // 
            // cb_BeeperEnable_T
            // 
            this.cb_BeeperEnable_T.AutoSize = true;
            this.cb_BeeperEnable_T.Location = new System.Drawing.Point(372, 92);
            this.cb_BeeperEnable_T.Name = "cb_BeeperEnable_T";
            this.cb_BeeperEnable_T.Size = new System.Drawing.Size(90, 16);
            this.cb_BeeperEnable_T.TabIndex = 13;
            this.cb_BeeperEnable_T.Text = "Alarm audio";
            this.cb_BeeperEnable_T.UseVisualStyleBackColor = true;
            // 
            // cb_SDRecordEnable_T
            // 
            this.cb_SDRecordEnable_T.AutoSize = true;
            this.cb_SDRecordEnable_T.Location = new System.Drawing.Point(372, 135);
            this.cb_SDRecordEnable_T.Name = "cb_SDRecordEnable_T";
            this.cb_SDRecordEnable_T.Size = new System.Drawing.Size(60, 16);
            this.cb_SDRecordEnable_T.TabIndex = 15;
            this.cb_SDRecordEnable_T.Text = "Record";
            this.cb_SDRecordEnable_T.UseVisualStyleBackColor = true;
            // 
            // cb_temperatureEnable
            // 
            this.cb_temperatureEnable.AutoSize = true;
            this.cb_temperatureEnable.Location = new System.Drawing.Point(21, 26);
            this.cb_temperatureEnable.Name = "cb_temperatureEnable";
            this.cb_temperatureEnable.Size = new System.Drawing.Size(60, 16);
            this.cb_temperatureEnable.TabIndex = 0;
            this.cb_temperatureEnable.Text = "Enable";
            this.cb_temperatureEnable.UseVisualStyleBackColor = true;
            // 
            // cb_SDCaptureEnable_T
            // 
            this.cb_SDCaptureEnable_T.AutoSize = true;
            this.cb_SDCaptureEnable_T.Location = new System.Drawing.Point(372, 114);
            this.cb_SDCaptureEnable_T.Name = "cb_SDCaptureEnable_T";
            this.cb_SDCaptureEnable_T.Size = new System.Drawing.Size(48, 16);
            this.cb_SDCaptureEnable_T.TabIndex = 14;
            this.cb_SDCaptureEnable_T.Text = "Snap";
            this.cb_SDCaptureEnable_T.UseVisualStyleBackColor = true;
            // 
            // btn_GetTemperatureConfig
            // 
            this.btn_GetTemperatureConfig.Location = new System.Drawing.Point(251, 26);
            this.btn_GetTemperatureConfig.Name = "btn_GetTemperatureConfig";
            this.btn_GetTemperatureConfig.Size = new System.Drawing.Size(75, 21);
            this.btn_GetTemperatureConfig.TabIndex = 1;
            this.btn_GetTemperatureConfig.Text = "Get";
            this.btn_GetTemperatureConfig.UseVisualStyleBackColor = true;
            this.btn_GetTemperatureConfig.Click += new System.EventHandler(this.btn_GetTemperatureConfig_Click);
            // 
            // btn_SetTemperatureConfig
            // 
            this.btn_SetTemperatureConfig.Location = new System.Drawing.Point(344, 26);
            this.btn_SetTemperatureConfig.Name = "btn_SetTemperatureConfig";
            this.btn_SetTemperatureConfig.Size = new System.Drawing.Size(75, 21);
            this.btn_SetTemperatureConfig.TabIndex = 2;
            this.btn_SetTemperatureConfig.Text = "Set";
            this.btn_SetTemperatureConfig.UseVisualStyleBackColor = true;
            this.btn_SetTemperatureConfig.Click += new System.EventHandler(this.btn_SetTemperatureConfig_Click);
            // 
            // label100
            // 
            this.label100.AutoSize = true;
            this.label100.Location = new System.Drawing.Point(270, 136);
            this.label100.Name = "label100";
            this.label100.Size = new System.Drawing.Size(89, 12);
            this.label100.TabIndex = 12;
            this.label100.Text = "（0.0-99.0）℃";
            // 
            // cmb_Unit
            // 
            this.cmb_Unit.FormattingEnabled = true;
            this.cmb_Unit.Items.AddRange(new object[] {
            "℃",
            "℉"});
            this.cmb_Unit.Location = new System.Drawing.Point(92, 57);
            this.cmb_Unit.Name = "cmb_Unit";
            this.cmb_Unit.Size = new System.Drawing.Size(121, 20);
            this.cmb_Unit.TabIndex = 3;
            // 
            // label99
            // 
            this.label99.AutoSize = true;
            this.label99.Location = new System.Drawing.Point(270, 104);
            this.label99.Name = "label99";
            this.label99.Size = new System.Drawing.Size(89, 12);
            this.label99.TabIndex = 11;
            this.label99.Text = "（0.0-99.0）℃";
            // 
            // label97
            // 
            this.label97.AutoSize = true;
            this.label97.Location = new System.Drawing.Point(18, 60);
            this.label97.Name = "label97";
            this.label97.Size = new System.Drawing.Size(29, 12);
            this.label97.TabIndex = 4;
            this.label97.Text = "Unit";
            // 
            // tb_LowLimit
            // 
            this.tb_LowLimit.Location = new System.Drawing.Point(151, 133);
            this.tb_LowLimit.Name = "tb_LowLimit";
            this.tb_LowLimit.Size = new System.Drawing.Size(100, 21);
            this.tb_LowLimit.TabIndex = 10;
            // 
            // cmb_AlarmTimeTemperature
            // 
            this.cmb_AlarmTimeTemperature.FormattingEnabled = true;
            this.cmb_AlarmTimeTemperature.Items.AddRange(new object[] {
            "3s",
            "5s",
            "10s",
            "20s",
            "30s",
            "60s",
            "2min"});
            this.cmb_AlarmTimeTemperature.Location = new System.Drawing.Point(328, 57);
            this.cmb_AlarmTimeTemperature.Name = "cmb_AlarmTimeTemperature";
            this.cmb_AlarmTimeTemperature.Size = new System.Drawing.Size(121, 20);
            this.cmb_AlarmTimeTemperature.TabIndex = 5;
            // 
            // tb_HighLimit
            // 
            this.tb_HighLimit.Location = new System.Drawing.Point(151, 102);
            this.tb_HighLimit.Name = "tb_HighLimit";
            this.tb_HighLimit.Size = new System.Drawing.Size(100, 21);
            this.tb_HighLimit.TabIndex = 9;
            // 
            // label98
            // 
            this.label98.AutoSize = true;
            this.label98.Location = new System.Drawing.Point(257, 60);
            this.label98.Name = "label98";
            this.label98.Size = new System.Drawing.Size(59, 12);
            this.label98.TabIndex = 6;
            this.label98.Text = "Hold Time";
            // 
            // cb_TooLowAlarmEnable
            // 
            this.cb_TooLowAlarmEnable.AutoSize = true;
            this.cb_TooLowAlarmEnable.Location = new System.Drawing.Point(21, 133);
            this.cb_TooLowAlarmEnable.Name = "cb_TooLowAlarmEnable";
            this.cb_TooLowAlarmEnable.Size = new System.Drawing.Size(102, 16);
            this.cb_TooLowAlarmEnable.TabIndex = 8;
            this.cb_TooLowAlarmEnable.Text = "Low threshold";
            this.cb_TooLowAlarmEnable.UseVisualStyleBackColor = true;
            // 
            // cb_TooHighAlarmEnable
            // 
            this.cb_TooHighAlarmEnable.AutoSize = true;
            this.cb_TooHighAlarmEnable.Location = new System.Drawing.Point(21, 103);
            this.cb_TooHighAlarmEnable.Name = "cb_TooHighAlarmEnable";
            this.cb_TooHighAlarmEnable.Size = new System.Drawing.Size(108, 16);
            this.cb_TooHighAlarmEnable.TabIndex = 7;
            this.cb_TooHighAlarmEnable.Text = "High threshold";
            this.cb_TooHighAlarmEnable.UseVisualStyleBackColor = true;
            // 
            // groupBox13
            // 
            this.groupBox13.Controls.Add(this.smartType);
            this.groupBox13.Controls.Add(this.button9);
            this.groupBox13.Location = new System.Drawing.Point(6, 6);
            this.groupBox13.Name = "groupBox13";
            this.groupBox13.Size = new System.Drawing.Size(586, 66);
            this.groupBox13.TabIndex = 102;
            this.groupBox13.TabStop = false;
            this.groupBox13.Text = "IPC Intelligent Function";
            // 
            // smartType
            // 
            this.smartType.FormattingEnabled = true;
            this.smartType.Location = new System.Drawing.Point(132, 27);
            this.smartType.Name = "smartType";
            this.smartType.Size = new System.Drawing.Size(121, 20);
            this.smartType.TabIndex = 100;
            this.smartType.Text = "Event Type";
            this.smartType.SelectedIndexChanged += new System.EventHandler(this.smartTypeChanged);
            // 
            // button9
            // 
            this.button9.Location = new System.Drawing.Point(11, 25);
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(117, 23);
            this.button9.TabIndex = 76;
            this.button9.Text = "Subscribe";
            this.button9.UseVisualStyleBackColor = true;
            this.button9.Click += new System.EventHandler(this.btn_smart_subscribe_Click);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "online_32.ico");
            this.imageList1.Images.SetKeyName(1, "offline_32.ico");
            // 
            // saveFileDialog1
            // 
            this.saveFileDialog1.DefaultExt = "jpg";
            this.saveFileDialog1.Filter = "bmp files(*.jpg)|*.jpg||";
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileFToolStripMenuItem,
            this.deviceInfoIToolStripMenuItem,
            this.getPTZConfigPToolStripMenuItem,
            this.帮助HToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1448, 25);
            this.menuStrip1.TabIndex = 58;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileFToolStripMenuItem
            // 
            this.fileFToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addDeviceToolStripMenuItem,
            this.loginLToolStripMenuItem,
            this.viewAlarmLogVToolStripMenuItem,
            this.viewExceptionLogEToolStripMenuItem});
            this.fileFToolStripMenuItem.Name = "fileFToolStripMenuItem";
            this.fileFToolStripMenuItem.Size = new System.Drawing.Size(53, 21);
            this.fileFToolStripMenuItem.Text = "File(&F)";
            // 
            // addDeviceToolStripMenuItem
            // 
            this.addDeviceToolStripMenuItem.Name = "addDeviceToolStripMenuItem";
            this.addDeviceToolStripMenuItem.Size = new System.Drawing.Size(196, 22);
            this.addDeviceToolStripMenuItem.Text = "AddDevice(&A)";
            this.addDeviceToolStripMenuItem.Click += new System.EventHandler(this.addDeviceToolStripMenuItem_Click);
            // 
            // loginLToolStripMenuItem
            // 
            this.loginLToolStripMenuItem.Name = "loginLToolStripMenuItem";
            this.loginLToolStripMenuItem.Size = new System.Drawing.Size(196, 22);
            this.loginLToolStripMenuItem.Text = "DeleteDevice(&D)";
            this.loginLToolStripMenuItem.Click += new System.EventHandler(this.loginLToolStripMenuItem_Click);
            // 
            // viewAlarmLogVToolStripMenuItem
            // 
            this.viewAlarmLogVToolStripMenuItem.Name = "viewAlarmLogVToolStripMenuItem";
            this.viewAlarmLogVToolStripMenuItem.Size = new System.Drawing.Size(196, 22);
            this.viewAlarmLogVToolStripMenuItem.Text = "ViewAlarmLog(&V)";
            this.viewAlarmLogVToolStripMenuItem.Click += new System.EventHandler(this.viewAlarmLogVToolStripMenuItem_Click);
            // 
            // viewExceptionLogEToolStripMenuItem
            // 
            this.viewExceptionLogEToolStripMenuItem.Name = "viewExceptionLogEToolStripMenuItem";
            this.viewExceptionLogEToolStripMenuItem.Size = new System.Drawing.Size(196, 22);
            this.viewExceptionLogEToolStripMenuItem.Text = "ViewExceptionLog(&E)";
            this.viewExceptionLogEToolStripMenuItem.Click += new System.EventHandler(this.viewExceptionLogEToolStripMenuItem_Click);
            // 
            // deviceInfoIToolStripMenuItem
            // 
            this.deviceInfoIToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.deviceInformationMToolStripMenuItem,
            this.deviceTimeTToolStripMenuItem,
            this.deviceCHStatusCToolStripMenuItem,
            this.CHTypePToolStripMenuItem,
            this.pTZListLToolStripMenuItem});
            this.deviceInfoIToolStripMenuItem.Name = "deviceInfoIToolStripMenuItem";
            this.deviceInfoIToolStripMenuItem.Size = new System.Drawing.Size(93, 21);
            this.deviceInfoIToolStripMenuItem.Text = "DeviceInfo(&I)";
            // 
            // deviceInformationMToolStripMenuItem
            // 
            this.deviceInformationMToolStripMenuItem.Name = "deviceInformationMToolStripMenuItem";
            this.deviceInformationMToolStripMenuItem.Size = new System.Drawing.Size(202, 22);
            this.deviceInformationMToolStripMenuItem.Text = "DeviceInformation(&M)";
            this.deviceInformationMToolStripMenuItem.Click += new System.EventHandler(this.deviceInformationMToolStripMenuItem_Click);
            // 
            // deviceTimeTToolStripMenuItem
            // 
            this.deviceTimeTToolStripMenuItem.Name = "deviceTimeTToolStripMenuItem";
            this.deviceTimeTToolStripMenuItem.Size = new System.Drawing.Size(202, 22);
            this.deviceTimeTToolStripMenuItem.Text = "DeviceTime(&T)";
            this.deviceTimeTToolStripMenuItem.Click += new System.EventHandler(this.deviceTimeTToolStripMenuItem_Click);
            // 
            // deviceCHStatusCToolStripMenuItem
            // 
            this.deviceCHStatusCToolStripMenuItem.Name = "deviceCHStatusCToolStripMenuItem";
            this.deviceCHStatusCToolStripMenuItem.Size = new System.Drawing.Size(202, 22);
            this.deviceCHStatusCToolStripMenuItem.Text = "DeviceCHStatus(&C)";
            this.deviceCHStatusCToolStripMenuItem.Click += new System.EventHandler(this.deviceCHStatusCToolStripMenuItem_Click);
            // 
            // CHTypePToolStripMenuItem
            // 
            this.CHTypePToolStripMenuItem.Name = "CHTypePToolStripMenuItem";
            this.CHTypePToolStripMenuItem.Size = new System.Drawing.Size(202, 22);
            this.CHTypePToolStripMenuItem.Text = "PTZCamType(&P)";
            this.CHTypePToolStripMenuItem.Click += new System.EventHandler(this.CHTypePToolStripMenuItem_Click);
            // 
            // pTZListLToolStripMenuItem
            // 
            this.pTZListLToolStripMenuItem.Name = "pTZListLToolStripMenuItem";
            this.pTZListLToolStripMenuItem.Size = new System.Drawing.Size(202, 22);
            this.pTZListLToolStripMenuItem.Text = "SupportPTZList(&L)";
            this.pTZListLToolStripMenuItem.Click += new System.EventHandler(this.pTZListLToolStripMenuItem_Click);
            // 
            // getPTZConfigPToolStripMenuItem
            // 
            this.getPTZConfigPToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.getChnPresetPToolStripMenuItem,
            this.getChnCruiseCToolStripMenuItem,
            this.presetsOfCruiseSToolStripMenuItem});
            this.getPTZConfigPToolStripMenuItem.Name = "getPTZConfigPToolStripMenuItem";
            this.getPTZConfigPToolStripMenuItem.Size = new System.Drawing.Size(114, 21);
            this.getPTZConfigPToolStripMenuItem.Text = "GetPTZConfig(&P)";
            // 
            // getChnPresetPToolStripMenuItem
            // 
            this.getChnPresetPToolStripMenuItem.Name = "getChnPresetPToolStripMenuItem";
            this.getChnPresetPToolStripMenuItem.Size = new System.Drawing.Size(183, 22);
            this.getChnPresetPToolStripMenuItem.Text = "GetChnPreset(&P)";
            this.getChnPresetPToolStripMenuItem.Click += new System.EventHandler(this.getChnPresetPToolStripMenuItem_Click);
            // 
            // getChnCruiseCToolStripMenuItem
            // 
            this.getChnCruiseCToolStripMenuItem.Name = "getChnCruiseCToolStripMenuItem";
            this.getChnCruiseCToolStripMenuItem.Size = new System.Drawing.Size(183, 22);
            this.getChnCruiseCToolStripMenuItem.Text = "GetChnCruise(&C)";
            // 
            // presetsOfCruiseSToolStripMenuItem
            // 
            this.presetsOfCruiseSToolStripMenuItem.Name = "presetsOfCruiseSToolStripMenuItem";
            this.presetsOfCruiseSToolStripMenuItem.Size = new System.Drawing.Size(183, 22);
            this.presetsOfCruiseSToolStripMenuItem.Text = "PresetsOfCruise(&S)";
            // 
            // 帮助HToolStripMenuItem
            // 
            this.帮助HToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.AboutAToolStripMenuItem,
            this.SDK_GUIDEDToolStripMenuItem});
            this.帮助HToolStripMenuItem.Name = "帮助HToolStripMenuItem";
            this.帮助HToolStripMenuItem.Size = new System.Drawing.Size(64, 21);
            this.帮助HToolStripMenuItem.Text = "Help(&H)";
            // 
            // AboutAToolStripMenuItem
            // 
            this.AboutAToolStripMenuItem.Name = "AboutAToolStripMenuItem";
            this.AboutAToolStripMenuItem.Size = new System.Drawing.Size(153, 22);
            this.AboutAToolStripMenuItem.Text = "About(&A)";
            this.AboutAToolStripMenuItem.Click += new System.EventHandler(this.AboutAToolStripMenuItem_Click);
            // 
            // SDK_GUIDEDToolStripMenuItem
            // 
            this.SDK_GUIDEDToolStripMenuItem.Name = "SDK_GUIDEDToolStripMenuItem";
            this.SDK_GUIDEDToolStripMenuItem.Size = new System.Drawing.Size(153, 22);
            this.SDK_GUIDEDToolStripMenuItem.Text = "SDK Guide(&S)";
            this.SDK_GUIDEDToolStripMenuItem.Click += new System.EventHandler(this.SDK_GUIDEDToolStripMenuItem_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // deviceTreeView
            // 
            this.deviceTreeView.DrawMode = System.Windows.Forms.TreeViewDrawMode.OwnerDrawText;
            this.deviceTreeView.Location = new System.Drawing.Point(4, 28);
            this.deviceTreeView.Name = "deviceTreeView";
            this.deviceTreeView.Size = new System.Drawing.Size(192, 684);
            this.deviceTreeView.TabIndex = 59;
            this.deviceTreeView.DrawNode += new System.Windows.Forms.DrawTreeNodeEventHandler(this.treeViewNvr_DrawNode);
            this.deviceTreeView.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.deviceTreeViewOnSelect);
            this.deviceTreeView.DoubleClick += new System.EventHandler(this.deviceTreeView_DoubleClick);
            // 
            // Live_Dialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1448, 724);
            this.Controls.Add(this.deviceTreeView);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.tabControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Live_Dialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Live_Dialog";
            this.Load += new System.EventHandler(this.Live_Dialog_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabControl4.ResumeLayout(false);
            this.tabPage17.ResumeLayout(false);
            this.tabPage17.PerformLayout();
            this.groupBox_RTSP.ResumeLayout(false);
            this.groupBox_RTSP.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tkbar_Contrast)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tkbar_Hue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tkbar_Saturation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tkbar_Brightness)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tkbar_Volume)).EndInit();
            this.tabPage18.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tkbar_Speed)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_SourceVehicle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_SnapVehicle)).EndInit();
            this.gpb_Backup.ResumeLayout(false);
            this.gpb_Backup.PerformLayout();
            this.groupBox12.ResumeLayout(false);
            this.groupBox12.PerformLayout();
            this.gpb_EventType.ResumeLayout(false);
            this.gpb_EventType.PerformLayout();
            this.tabControl2.ResumeLayout(false);
            this.tabPage6.ResumeLayout(false);
            this.tabPage7.ResumeLayout(false);
            this.tabPage8.ResumeLayout(false);
            this.tabPage9.ResumeLayout(false);
            this.tabPage10.ResumeLayout(false);
            this.tabPage16.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            this.tabPage4.ResumeLayout(false);
            this.tabPage4.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tkbar_VoiceComm_Volum)).EndInit();
            this.groupBox4.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.tabPage5.ResumeLayout(false);
            this.groupBox9.ResumeLayout(false);
            this.groupBox8.ResumeLayout(false);
            this.groupBox8.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.groupBox7.ResumeLayout(false);
            this.groupBox7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.groupBox6.ResumeLayout(false);
            this.groupBox6.PerformLayout();
            this.tabPage11.ResumeLayout(false);
            this.groupBox17.ResumeLayout(false);
            this.groupBox17.PerformLayout();
            this.groupBox18.ResumeLayout(false);
            this.groupBox18.PerformLayout();
            this.tabControl3.ResumeLayout(false);
            this.groupBox16.ResumeLayout(false);
            this.groupBox16.PerformLayout();
            this.tabPage14.ResumeLayout(false);
            this.tabPage14.PerformLayout();
            this.tabPage15.ResumeLayout(false);
            this.tabPage15.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.groupBox10.ResumeLayout(false);
            this.gb_SmartSearchType.ResumeLayout(false);
            this.gb_SmartSearchType.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox9)).EndInit();
            this.groupBox22.ResumeLayout(false);
            this.groupBox22.PerformLayout();
            this.groupBox20.ResumeLayout(false);
            this.groupBox20.PerformLayout();
            this.groupBox21.ResumeLayout(false);
            this.groupBox21.PerformLayout();
            this.groupBox19.ResumeLayout(false);
            this.groupBox19.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox8)).EndInit();
            this.tabPage19.ResumeLayout(false);
            this.groupBox14.ResumeLayout(false);
            this.groupBox14.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_SourcePic)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_SnapPic)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_TargetPic)).EndInit();
            this.groupBox11.ResumeLayout(false);
            this.groupBox26.ResumeLayout(false);
            this.groupBox26.PerformLayout();
            this.groupBox24.ResumeLayout(false);
            this.groupBox24.PerformLayout();
            this.groupBox25.ResumeLayout(false);
            this.groupBox25.PerformLayout();
            this.groupBox23.ResumeLayout(false);
            this.groupBox23.PerformLayout();
            this.groupBox13.ResumeLayout(false);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.TabPage tabPage5;
        private System.Windows.Forms.GroupBox gpb_EventType;
        private System.Windows.Forms.RadioButton rb_All;
        private System.Windows.Forms.RadioButton rb_Sensor;
        private System.Windows.Forms.RadioButton rb_Motion;
        private System.Windows.Forms.Button btn_Search;
        private System.Windows.Forms.DateTimePicker dtp_Date;
        private System.Windows.Forms.ComboBox cmb_CHNN;
        private System.Windows.Forms.TabControl tabControl2;
        private System.Windows.Forms.TabPage tabPage6;
        private System.Windows.Forms.TabPage tabPage7;
        private System.Windows.Forms.TabPage tabPage8;
        private System.Windows.Forms.TabPage tabPage9;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileFToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem loginLToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 帮助HToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem AboutAToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem SDK_GUIDEDToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deviceInfoIToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deviceInformationMToolStripMenuItem;
        private System.Windows.Forms.ListView lv_File;
        private System.Windows.Forms.GroupBox gpb_Backup;
        private System.Windows.Forms.TextBox tb_BackupPath;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Button btn_Backup;
        private System.Windows.Forms.Button btn_Browser;
        private System.Windows.Forms.GroupBox gpb_LockFile;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.ColumnHeader columnHeader5;
        private System.Windows.Forms.ListView lv_Event;
        private System.Windows.Forms.ColumnHeader columnHeader7;
        private System.Windows.Forms.ColumnHeader columnHeader8;
        private System.Windows.Forms.ColumnHeader columnHeader9;
        private System.Windows.Forms.ColumnHeader columnHeader21;
        private System.Windows.Forms.ListView lv_Time;
        private System.Windows.Forms.ColumnHeader columnHeader12;
        private System.Windows.Forms.ColumnHeader columnHeader13;
        private System.Windows.Forms.ColumnHeader columnHeader14;
        private System.Windows.Forms.ListView lv_Date;
        private System.Windows.Forms.ColumnHeader columnHeader17;
        private System.Windows.Forms.ColumnHeader columnHeader18;
        private System.Windows.Forms.ColumnHeader columnHeader19;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.TextBox tb_RecvXml;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.TextBox tb_SendXml;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.TextBox tb_SendUrl;
        private System.Windows.Forms.Button btn_SendXml;
        private System.Windows.Forms.Button btn_GetDeviceIpCamInfo;
        private System.Windows.Forms.Button btn_SetDeviceName;
        private System.Windows.Forms.Button btn_GetDevice;
        private System.Windows.Forms.Button btn_Config_Save;
        private System.Windows.Forms.Button btn_Config_Get;
        private System.Windows.Forms.Button btn_Config_Default;
        private System.Windows.Forms.Button btn_Enter_Exit_Config;
        private System.Windows.Forms.Button btn_Upgrade;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox tb_UpgradeFilePath;
        private System.Windows.Forms.Button btn_Upgrade_Path_Browse;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Button btn_ChangeTime;
        private System.Windows.Forms.TabPage tabPage10;
        private System.Windows.Forms.ListView lv_pics;
        private System.Windows.Forms.ColumnHeader columnHeader6;
        private System.Windows.Forms.ColumnHeader columnHeader10;
        private System.Windows.Forms.ColumnHeader columnHeader11;
        private System.Windows.Forms.ToolStripMenuItem deviceTimeTToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deviceCHStatusCToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem CHTypePToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pTZListLToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem getPTZConfigPToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem getChnPresetPToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem getChnCruiseCToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem presetsOfCruiseSToolStripMenuItem;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btn_SearchLog;
        private System.Windows.Forms.CheckBox ckb_Log_Error;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.CheckBox ckb_Log_ViewInfo;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.CheckBox ckb_Log_Search;
        private System.Windows.Forms.DateTimePicker dtp_end;
        private System.Windows.Forms.CheckBox ckb_Log_Backup;
        private System.Windows.Forms.DateTimePicker dtp_start;
        private System.Windows.Forms.CheckBox ckb_Log_Playback;
        private System.Windows.Forms.ListView lv_Log;
        private System.Windows.Forms.ColumnHeader columnHeader15;
        private System.Windows.Forms.ColumnHeader columnHeader16;
        private System.Windows.Forms.ColumnHeader columnHeader20;
        private System.Windows.Forms.ColumnHeader columnHeader22;
        private System.Windows.Forms.ColumnHeader columnHeader23;
        private System.Windows.Forms.CheckBox ckb_Log_Confop;
        private System.Windows.Forms.CheckBox ckb_Log_Sysop;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Button btn_msg_callback;
        private System.Windows.Forms.Button btn_Clear;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.TextBox tb_AlarmStatus;
        private System.Windows.Forms.Button btn_ManualAlarm;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.TrackBar tkbar_VoiceComm_Volum;
        private System.Windows.Forms.Button btn_Voice_Comm;
        private System.Windows.Forms.Button btn_Talk_Trans;
        private System.Windows.Forms.GroupBox groupBox8;
        private System.Windows.Forms.ComboBox cb_CH;
        private System.Windows.Forms.Button btn_Search_Imgbyimg;
        private System.Windows.Forms.Button btn_Get_ChsnapList;
        private System.Windows.Forms.ListView lv_ChSnapFaceImage;
        private System.Windows.Forms.ColumnHeader columnHeader30;
        private System.Windows.Forms.ColumnHeader columnHeader32;
        private System.Windows.Forms.ColumnHeader columnHeader33;
        private System.Windows.Forms.ColumnHeader columnHeader34;
        private System.Windows.Forms.GroupBox groupBox7;
        private System.Windows.Forms.Label label31;
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.Label label29;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.TextBox tb_Face_Number;
        private System.Windows.Forms.TextBox tb_Face_Mobile;
        private System.Windows.Forms.TextBox tb_Face_CertificateNum;
        private System.Windows.Forms.TextBox tb_Face_NativePlace;
        private System.Windows.Forms.TextBox tb_Face_Birthday;
        private System.Windows.Forms.TextBox tb_Face_Name;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Button btn_Del_Face;
        private System.Windows.Forms.Button btn_Edit_Face;
        private System.Windows.Forms.Button btn_Add_Face;
        private System.Windows.Forms.ListView lv_FaceInfo;
        private System.Windows.Forms.ColumnHeader columnHeader28;
        private System.Windows.Forms.ColumnHeader columnHeader29;
        private System.Windows.Forms.ColumnHeader columnHeader31;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.TextBox tb_Group;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Button btn_Del_Groups;
        private System.Windows.Forms.Button btn_Edit_Groups;
        private System.Windows.Forms.Button btn_Add_Groups;
        private System.Windows.Forms.Button btn_Get_Groups;
        private System.Windows.Forms.ListView lv_FaceGroup;
        private System.Windows.Forms.ColumnHeader columnHeader24;
        private System.Windows.Forms.ColumnHeader columnHeader25;
        private System.Windows.Forms.ColumnHeader columnHeader26;
        private System.Windows.Forms.ColumnHeader columnHeader27;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Label label34;
        private System.Windows.Forms.Label label32;
        private System.Windows.Forms.DateTimePicker dtp_face_end;
        private System.Windows.Forms.Label label33;
        private System.Windows.Forms.DateTimePicker dtp_face_start;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Button btn_SetAlarmTrigger;
        private System.Windows.Forms.Button btn_GetAlarmTrigger;
        private System.Windows.Forms.ListView lv_FaceMatchAlarm;
        private System.Windows.Forms.ColumnHeader columnHeader39;
        private System.Windows.Forms.ColumnHeader columnHeader40;
        private System.Windows.Forms.ColumnHeader columnHeader41;
        private System.Windows.Forms.ColumnHeader columnHeader42;
        private System.Windows.Forms.GroupBox groupBox9;
        private System.Windows.Forms.Label label35;
        private System.Windows.Forms.Label label38;
        private System.Windows.Forms.Label label37;
        private System.Windows.Forms.Label label36;
        private System.Windows.Forms.Label label71;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button btn_SendTransparent;
        private System.Windows.Forms.TabPage tabPage11;
        private System.Windows.Forms.Button btn_QueryUserList;
        private System.Windows.Forms.ListView lv_PemissionList;
        private System.Windows.Forms.ColumnHeader columnHeader54;
        private System.Windows.Forms.ListView lv_UserList;
        private System.Windows.Forms.ColumnHeader columnHeader51;
        private System.Windows.Forms.ColumnHeader columnHeader52;
        private System.Windows.Forms.GroupBox groupBox16;
        private System.Windows.Forms.Label label82;
        private System.Windows.Forms.TextBox tb_name;
        private System.Windows.Forms.Label label81;
        private System.Windows.Forms.Label label80;
        private System.Windows.Forms.Label label79;
        private System.Windows.Forms.Label label78;
        private System.Windows.Forms.Label label77;
        private System.Windows.Forms.Label label76;
        private System.Windows.Forms.Label label75;
        private System.Windows.Forms.Label label74;
        private System.Windows.Forms.TextBox tb_authEff;
        private System.Windows.Forms.TextBox tb_comment;
        private System.Windows.Forms.TextBox tb_modifypsw;
        private System.Windows.Forms.TextBox tb_enabled;
        private System.Windows.Forms.TextBox tb_email;
        private System.Windows.Forms.TextBox tb_mac;
        private System.Windows.Forms.TextBox tb_bms;
        private System.Windows.Forms.TextBox tb_psw;
        private System.Windows.Forms.ColumnHeader columnHeader53;
        private System.Windows.Forms.Button btn_QueryGroupList;
        private System.Windows.Forms.ColumnHeader columnHeader55;
        private System.Windows.Forms.CheckBox ckb_localSysCfgAndMaintain;
        private System.Windows.Forms.CheckBox ckb_scheduleMgr;
        private System.Windows.Forms.CheckBox ckb_alarmMgr;
        private System.Windows.Forms.CheckBox ckb_diskMgr;
        private System.Windows.Forms.CheckBox ckb_remoteChlMgr;
        private System.Windows.Forms.CheckBox ckb_remoteSysCfgAndMaintain;
        private System.Windows.Forms.CheckBox ckb_rec;
        private System.Windows.Forms.CheckBox ckb_net;
        private System.Windows.Forms.CheckBox ckb_talk;
        private System.Windows.Forms.CheckBox ckb_remoteLogin;
        private System.Windows.Forms.CheckBox ckb_localChlMgr;
        private System.Windows.Forms.CheckBox ckb_securityMgr;
        private System.Windows.Forms.GroupBox groupBox18;
        private System.Windows.Forms.TabControl tabControl3;
        private System.Windows.Forms.TabPage tabPage12;
        private System.Windows.Forms.TabPage tabPage13;
        private System.Windows.Forms.GroupBox groupBox17;
        private System.Windows.Forms.Button btn_AddGroup;
        private System.Windows.Forms.Button btn_DelGroup;
        private System.Windows.Forms.Button btn_EditGroup;
        private System.Windows.Forms.TextBox tb_GroupName;
        private System.Windows.Forms.Label label83;
        private System.Windows.Forms.Button btn_AddUser;
        private System.Windows.Forms.Button btn_DeleteUser;
        private System.Windows.Forms.Button btn_EditUser;
        private System.Windows.Forms.ToolStripMenuItem addDeviceToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewAlarmLogVToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewExceptionLogEToolStripMenuItem;
        private System.Windows.Forms.Button btn_Logout;
        private System.Windows.Forms.TabPage tabPage14;
        private System.Windows.Forms.Button btn_Live_16windows;
        private System.Windows.Forms.ComboBox cmb_StreamType_16windows;
        private System.Windows.Forms.ComboBox cmb_Channel_16windows;
        private System.Windows.Forms.Panel panel20;
        private System.Windows.Forms.Panel panel19;
        private System.Windows.Forms.Panel panel18;
        private System.Windows.Forms.Panel panel17;
        private System.Windows.Forms.Panel panel16;
        private System.Windows.Forms.Panel panel15;
        private System.Windows.Forms.Panel panel14;
        private System.Windows.Forms.Panel panel13;
        private System.Windows.Forms.Panel panel12;
        private System.Windows.Forms.Panel panel11;
        private System.Windows.Forms.Panel panel10;
        private System.Windows.Forms.Panel panel9;
        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.TreeView treeView1;
        private System.Windows.Forms.TabPage tabPage15;
        private System.Windows.Forms.RadioButton rb_Search_BlockList;
        private System.Windows.Forms.RadioButton rb_Search_Stranger;
        private System.Windows.Forms.RadioButton rb_Search_AllowList;
        private System.Windows.Forms.RadioButton rb_Search_All;
        private System.Windows.Forms.RadioButton rb_Vehicle;
        private System.Windows.Forms.RadioButton rb_Figure;
        private System.Windows.Forms.RadioButton rb_Face;
        private System.Windows.Forms.GroupBox groupBox19;
        private System.Windows.Forms.PictureBox pictureBox8;
        private System.Windows.Forms.Label label84;
        private System.Windows.Forms.Label label85;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.DateTimePicker dtp_SmartSearchEnd;
        private System.Windows.Forms.Label label86;
        private System.Windows.Forms.DateTimePicker dtp_SmartSearchStart;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button btn_SmartSearch;
        private System.Windows.Forms.ListView lv_ChSnapList;
        private System.Windows.Forms.ColumnHeader columnHeader56;
        private System.Windows.Forms.ColumnHeader columnHeader57;
        private System.Windows.Forms.ColumnHeader columnHeader58;
        private System.Windows.Forms.ColumnHeader columnHeader59;
        private System.Windows.Forms.GroupBox gb_SmartSearchType;
        private System.Windows.Forms.GroupBox groupBox22;
        private System.Windows.Forms.CheckBox checkBox5;
        private System.Windows.Forms.CheckBox checkBox6;
        private System.Windows.Forms.Label label90;
        private System.Windows.Forms.CheckBox checkBox7;
        private System.Windows.Forms.CheckBox checkBox8;
        private System.Windows.Forms.GroupBox groupBox20;
        private System.Windows.Forms.GroupBox groupBox21;
        private System.Windows.Forms.CheckBox checkBox4;
        private System.Windows.Forms.CheckBox checkBox3;
        private System.Windows.Forms.Label label88;
        private System.Windows.Forms.Label label87;
        private System.Windows.Forms.CheckBox checkBox2;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.Button btn_BackupEx;
        private System.Windows.Forms.Label label91;
        private System.Windows.Forms.Label label89;
        private System.Windows.Forms.DateTimePicker dtp_BackupEndTime;
        private System.Windows.Forms.DateTimePicker dtp_BackupStartTime;
        private System.Windows.Forms.Label label92;
        private System.Windows.Forms.Button btn_Playback;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.TextBox tb_ftpServerIp;
        private System.Windows.Forms.Label label93;
        private System.Windows.Forms.Label label94;
        private System.Windows.Forms.TextBox tb_ftpPath;
        private System.Windows.Forms.Label label96;
        private System.Windows.Forms.TextBox tb_ftpPsw;
        private System.Windows.Forms.Label label95;
        private System.Windows.Forms.TextBox tb_ftpUserName;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.PictureBox pictureBox9;
        private System.Windows.Forms.Button btn_ChangePsw;
        private System.Windows.Forms.Button btn_ViewSnapPic;
        private System.Windows.Forms.RadioButton rb_OriginalPic;
        private System.Windows.Forms.RadioButton rb_FacePic;
        private System.Windows.Forms.RadioButton rb_SubStream;
        private System.Windows.Forms.RadioButton rb_MainStream;
        private System.Windows.Forms.TabControl tabControl4;
        private System.Windows.Forms.TabPage tabPage17;
        private System.Windows.Forms.Button btn_ManualRecord;
        private System.Windows.Forms.Button btn_MakeIFrame;
        private System.Windows.Forms.Button btn_Color_Save;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TrackBar tkbar_Contrast;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TrackBar tkbar_Hue;
        private System.Windows.Forms.Button btn_Color_Default;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TrackBar tkbar_Saturation;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TrackBar tkbar_Brightness;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_LiveSave;
        private System.Windows.Forms.Button btn_Capture;
        private System.Windows.Forms.Button btn_Live;
        private System.Windows.Forms.TrackBar tkbar_Volume;
        private System.Windows.Forms.Button btn_DeviceSnap;
        private System.Windows.Forms.ComboBox cmb_StreamType;
        private System.Windows.Forms.TabPage tabPage18;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btn_Iris_Open;
        private System.Windows.Forms.Button btn_Iris_Close;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Button btn_PTZ_3D_Ctrl;
        private System.Windows.Forms.Button btn_Cruise;
        private System.Windows.Forms.Button btn_Cruise_Setup;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.ComboBox cmb_Cruise;
        private System.Windows.Forms.Button btn_Track;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button btn_Track_Record;
        private System.Windows.Forms.Button btn_Preset_Del;
        private System.Windows.Forms.Button btn_Preset_Go;
        private System.Windows.Forms.Button btn_Preset_Set;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.ComboBox cmb_Preset;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button btn_AutoScan;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btn_AutoScan2;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btn_Out;
        private System.Windows.Forms.Button btn_In;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btn_Far;
        private System.Windows.Forms.Button btn_Near;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btn_PTZ3;
        private System.Windows.Forms.TrackBar tkbar_Speed;
        private System.Windows.Forms.Button btn_PTZ2;
        private System.Windows.Forms.Button btn_PTZ1;
        private System.Windows.Forms.Button btn_PTZ6;
        private System.Windows.Forms.Button btn_PTZ5;
        private System.Windows.Forms.Button btn_PTZ4;
        private System.Windows.Forms.Button btn_PTZ9;
        private System.Windows.Forms.Button btn_PTZ8;
        private System.Windows.Forms.Button btn_PTZ7;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.GroupBox groupBox10;
        private System.Windows.Forms.ListView lv_SearchImgRes;
        private System.Windows.Forms.ColumnHeader columnHeader35;
        private System.Windows.Forms.ColumnHeader columnHeader36;
        private System.Windows.Forms.ColumnHeader columnHeader37;
        private System.Windows.Forms.ColumnHeader columnHeader38;
        private System.Windows.Forms.Label label67;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ListView lv_Faces;
        private System.Windows.Forms.ColumnHeader columnHeader43;
        private System.Windows.Forms.ColumnHeader columnHeader44;
        private System.Windows.Forms.ColumnHeader columnHeader45;
        private System.Windows.Forms.Label label65;
        private System.Windows.Forms.DateTimePicker dtp_face_end1;
        private System.Windows.Forms.Label label66;
        private System.Windows.Forms.DateTimePicker dtp_face_start1;
        private System.Windows.Forms.Button btn_Extra;
        private System.Windows.Forms.RadioButton rb_TargetInfo;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Label label39;
        private System.Windows.Forms.GroupBox groupBox12;
        private System.Windows.Forms.Label label40;
        private System.Windows.Forms.TabPage tabPage19;
        private System.Windows.Forms.Label label48;
        private System.Windows.Forms.Label label47;
        private System.Windows.Forms.PictureBox pb_SourcePic;
        private System.Windows.Forms.PictureBox pb_SnapPic;
        private System.Windows.Forms.PictureBox pb_TargetPic;
        private System.Windows.Forms.Label label49;
        private System.Windows.Forms.GroupBox groupBox13;
        private System.Windows.Forms.Button button9;
        private System.Windows.Forms.GroupBox groupBox23;
        private System.Windows.Forms.CheckBox cb_BeeperEnable_T;
        private System.Windows.Forms.CheckBox cb_SDRecordEnable_T;
        private System.Windows.Forms.CheckBox cb_temperatureEnable;
        private System.Windows.Forms.CheckBox cb_SDCaptureEnable_T;
        private System.Windows.Forms.Button btn_GetTemperatureConfig;
        private System.Windows.Forms.Button btn_SetTemperatureConfig;
        private System.Windows.Forms.Label label100;
        private System.Windows.Forms.ComboBox cmb_Unit;
        private System.Windows.Forms.Label label99;
        private System.Windows.Forms.Label label97;
        private System.Windows.Forms.TextBox tb_LowLimit;
        private System.Windows.Forms.ComboBox cmb_AlarmTimeTemperature;
        private System.Windows.Forms.TextBox tb_HighLimit;
        private System.Windows.Forms.Label label98;
        private System.Windows.Forms.CheckBox cb_TooLowAlarmEnable;
        private System.Windows.Forms.CheckBox cb_TooHighAlarmEnable;
        private System.Windows.Forms.GroupBox groupBox25;
        private System.Windows.Forms.CheckBox cb_ThermalEnable;
        private System.Windows.Forms.Button btn_GetThermalConfig;
        private System.Windows.Forms.Button btn_SetThermalConfig;
        private System.Windows.Forms.GroupBox groupBox24;
        private System.Windows.Forms.CheckBox cb_BeeperEnable_M;
        private System.Windows.Forms.CheckBox cb_SDRecordEnable_M;
        private System.Windows.Forms.CheckBox cb_MaskEnable;
        private System.Windows.Forms.CheckBox cb_SDCaptureEnable_M;
        private System.Windows.Forms.Button btn_GetMaskConfig;
        private System.Windows.Forms.Button btn_SetMaskConfig;
        private System.Windows.Forms.ComboBox cmb_AlarmTimeMask;
        private System.Windows.Forms.Label label104;
        private System.Windows.Forms.GroupBox groupBox26;
        private System.Windows.Forms.Button btn_GetPassLineData;
        private System.Windows.Forms.Button btn_ResetPassLineData;
        private System.Windows.Forms.CheckBox cb_PassLineEnable;
        private System.Windows.Forms.Button btn_GetPassLineConfig;
        private System.Windows.Forms.Button btn_SetPassLineConfig;
        private System.Windows.Forms.GroupBox groupBox11;
        private System.Windows.Forms.GroupBox groupBox14;
        private System.Windows.Forms.Button btn_NotDisplay;
        private System.Windows.Forms.Button btn_Display;
        private System.Windows.Forms.Label label51;
        private System.Windows.Forms.Label label41;
        private System.Windows.Forms.Label label42;
        private System.Windows.Forms.Button button12;
        private System.Windows.Forms.TabPage tabPage16;
        private System.Windows.Forms.ListView lv_IPCVehicle;
        private System.Windows.Forms.ColumnHeader columnHeader46;
        private System.Windows.Forms.ColumnHeader columnHeader47;
        private System.Windows.Forms.ColumnHeader columnHeader48;
        private System.Windows.Forms.PictureBox pb_SnapVehicle;
        private System.Windows.Forms.PictureBox pb_SourceVehicle;
        private System.Windows.Forms.CheckBox cb_DisplaySource;
        private System.Windows.Forms.TextBox tb_PlateNo;
        private System.Windows.Forms.Label label44;
        private System.Windows.Forms.Label label43;
        private System.Windows.Forms.ComboBox cmb_VehicleListType;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.Button btn_OsdTitle;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btn_OsdTime;
        private System.Windows.Forms.Button btn_OsdChlName;
        private System.Windows.Forms.TextBox textBox_Title;
        private System.Windows.Forms.Label labelTitleName;
        private System.Windows.Forms.GroupBox groupBox_RTSP;
        private System.Windows.Forms.Button btn_RtspUrl;
        private System.Windows.Forms.TextBox textBox_Rtsp;
        private System.Windows.Forms.Button btnShowRule;
        private System.Windows.Forms.Button btnDrawRect;
        private TreeView deviceTreeView;
        private Button clearMsg;
        private RichTextBox textBoxMsg;
        private Button alarmOutStatus;
        private Button button13;
        private Label label45;
        private Button btnGetRecordStatus;
        private Button test;
        private ComboBox smartType;
    }
}