using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using C1.Win.TreeView;
using Newtonsoft.Json;
using C1.Win.C1Ribbon;
using ICSharpCode.SharpZipLib.Zip;
using System.Runtime.InteropServices;
using 物业精算.softkey;

namespace 物业精算
{
    public partial class FormMain : C1RibbonForm
    {
        SoftKey ytsoftkey;
        public static string KeyPath;

        private bool _isRestarting; // 判断是否需要重启

        public string dirPath = "";
        public string dirPathbk = "";
        public string dirPathOri = "";

        List<FormBase> ffs = new List<FormBase>();

        public treeItem SelectNode;

        public string pname = "标准模型";
        public BindingList<treeItem> pms { get; set; }

        public BindingList<treeItem> jctms { get; set; }

        public Boolean isClosepanel = false;

        public string[] orifnames = new string[]
        {
            "t2.json", "t3.json", "t4.json", "t5.json", 
            "tc3.json", "tc4.json", "tc5.json", "tc6.json", "tc7.json", "tc8.json", "tc9.json",
            "tj2.json", "tj3.json", "tj4.json", "tj5.json", "tj6.json", "tj7.json", "tj8.json", "tj9.json"
        };

        public FormMain()
        {
            InitializeComponent();
            GlobalParam.Intdic();
            //  GlobalParam.InitAllrpms();
            GlobalParam.mfrm = this;
        }

        private void InitLeftTree(string cname)
        {
            string topTreeNode = "topTreeNode";
            pms = new BindingList<treeItem>();
            pms.Add(new treeItem(GlobalParam.defaultIds[0], cname, topTreeNode, ""));
            pms.Add(new treeItem(GlobalParam.defaultIds[1], "饱和收入测算", "bhsr", topTreeNode));
            // pms.Add(new treeItem(GlobalParam.defaultIds[2], "饱和收入", "bhsr_bh", "bhsr"));
            pms.Add(new treeItem(GlobalParam.defaultIds[3], "基础物业", "jcwy_bh", "bhsr"));
            pms.Add(new treeItem(GlobalParam.defaultIds[4], "停车场", "tcc_bh", "bhsr"));
            pms.Add(new treeItem(GlobalParam.defaultIds[5], "多种经营", "dzjy_bh", "bhsr"));
            pms.Add(new treeItem(GlobalParam.defaultIds[6], "其他收入", "qtsr_bh", "bhsr"));

            pms.Add(new treeItem(GlobalParam.defaultIds[7], "目标收入预测", "mbsr", topTreeNode));
            // pms.Add(new treeItem(GlobalParam.defaultIds[8], "目标收入", "mbsr_mb",  "mbsr"));
            pms.Add(new treeItem(GlobalParam.defaultIds[9], "基础物业", "wyf_mb", "mbsr"));
            pms.Add(new treeItem(GlobalParam.defaultIds[10], "停车场", "tcc_mb", "mbsr"));
            pms.Add(new treeItem(GlobalParam.defaultIds[11], "多种经营", "dzjy_mb", "mbsr"));
            pms.Add(new treeItem(GlobalParam.defaultIds[12], "其他收入", "qtsr_mb", "mbsr"));

            pms.Add(new treeItem(GlobalParam.defaultIds[13], "饱和成本测算", "bhcbcs", topTreeNode));
            // pms.Add(new treeItem(GlobalParam.defaultIds[14], "饱和成本", "bhcb_bhcb", "bhcbcs"));
            pms.Add(new treeItem(GlobalParam.defaultIds[15], "基础物业", "jcwy_bhcb", "bhcbcs"));
            pms.Add(new treeItem(GlobalParam.defaultIds[16], "人工成本", "rgcb_wy", "jcwy_bhcb"));
            pms.Add(new treeItem(GlobalParam.defaultIds[17], "管理类费用", "glfy_wy", "jcwy_bhcb"));
            pms.Add(new treeItem(GlobalParam.defaultIds[18], "业务成本", "ywcb_wy", "jcwy_bhcb"));
            pms.Add(new treeItem(GlobalParam.defaultIds[19], "折旧与摊销", "zjtx_wy", "jcwy_bhcb"));
            // pms.Add(new treeItem(GlobalParam.defaultIds[20], "附加税金", "fjsj_wy", "jcwy_bhcb"));
            pms.Add(new treeItem(GlobalParam.defaultIds[21], "停车场", "tcc_bhcb", "bhcbcs"));
            pms.Add(new treeItem(GlobalParam.defaultIds[22], "多种经营", "dzjy_bhcb", "bhcbcs"));
            pms.Add(new treeItem(GlobalParam.defaultIds[23], "其他收入", "qtsr_bhcb", "bhcbcs"));

            pms.Add(new treeItem(GlobalParam.defaultIds[24], "目标成本测算", "mbcbcs", topTreeNode));
            // pms.Add(new treeItem(GlobalParam.defaultIds[25], "目标成本", "mbcb_mbcb", "mbcbcs"));
            pms.Add(new treeItem(GlobalParam.defaultIds[26], "基础物业", "jcwy_mbcb", "mbcbcs"));
            pms.Add(new treeItem(GlobalParam.defaultIds[27], "人工成本", "rgcb_mwy", "jcwy_mbcb"));
            pms.Add(new treeItem(GlobalParam.defaultIds[28], "管理类费用", "glfy_mwy", "jcwy_mbcb"));
            pms.Add(new treeItem(GlobalParam.defaultIds[29], "业务成本", "ywcb_mwy", "jcwy_mbcb"));
            pms.Add(new treeItem(GlobalParam.defaultIds[30], "折旧与摊销", "zjtx_mwy", "jcwy_mbcb"));
            // pms.Add(new treeItem(GlobalParam.defaultIds[31], "附加税金", "fjsj_mwy", "jcwy_mbcb"));
            pms.Add(new treeItem(GlobalParam.defaultIds[32], "停车场", "tcc_mbcb", "mbcbcs"));
            pms.Add(new treeItem(GlobalParam.defaultIds[33], "多种经营", "dzjy_mbcb", "mbcbcs"));
            pms.Add(new treeItem(GlobalParam.defaultIds[34], "其他收入", "qtsr_mbcb", "mbcbcs"));

            pms.Add(new treeItem(GlobalParam.defaultIds[35], "饱和利润测算", "bhlrcs", topTreeNode));
            // pms.Add(new treeItem(GlobalParam.defaultIds[36], "饱和利润", "bhlr_bhlr", "bhlrcs"));
            pms.Add(new treeItem(GlobalParam.defaultIds[37], "目标利润测算", "mblrcs", topTreeNode));
            // pms.Add(new treeItem(GlobalParam.defaultIds[38], "目标利润", "bhlr_mblr", "mblrcs"));


            //开放式预算
            //InitLeftOpenTree(pms);            

            // c1TreeView1.CheckBoxes = true;
            c1TreeView1.BindingInfo.AutoGenerateColumns = true;
            c1TreeView1.BindingInfo.ParentKeyField = "ParentFeild";
            c1TreeView1.BindingInfo.KeyField = "Feild";
            c1TreeView1.BindingInfo.DataSource = pms;
            c1TreeView1.BindingInfo.BindingMode = BindingMode.OneWay;
            c1TreeView1.BindingInfo.DataMember = "Flag";
            c1TreeView1.Columns[0].Visible = true;
            c1TreeView1.Columns[0].HeaderText = "选择项";
            c1TreeView1.Columns[1].Visible = false;
            c1TreeView1.Columns[1].HeaderText = "";
            c1TreeView1.Columns[2].Visible = false;
            c1TreeView1.Columns[2].HeaderText = "";
            c1TreeView1.Columns[3].Visible = false;

            //c1TreeView1.CheckAll();
            c1TreeView1.ExpandAll();

        }


        /// <summary>
        /// 开放式预算
        /// </summary>
        /// <param name="pms"></param>
        private void InitLeftOpenTree(string cname)
        {
            string topTreeOpenNode = "topTreeOpenNode";           
            pms = new BindingList<treeItem>();
            //pms.Add(new treeItem(GlobalParam.defaultIds[0], cname, topTreeOpenNode, ""));
            pms.Add(new treeItem(GlobalParam.openIds[0], "开放式预算", topTreeOpenNode, ""));
            pms.Add(new treeItem(GlobalParam.openIds[1], "R1年度收入预算", "ndsr", topTreeOpenNode));            
            pms.Add(new treeItem(GlobalParam.openIds[3], "R11基础物业", "jcwy_ndsr", "ndsr"));
            pms.Add(new treeItem(GlobalParam.openIds[4], "R12停车场", "tcc_ndsr", "ndsr"));
            pms.Add(new treeItem(GlobalParam.openIds[5], "R13多种经营", "dzjy_ndsr", "ndsr"));
            pms.Add(new treeItem(GlobalParam.openIds[6], "R14其它业务", "qtyw_ndsr", "ndsr"));
           
            pms.Add(new treeItem(GlobalParam.openIds[7], "R2月度收入预测", "ydsr", topTreeOpenNode));
            pms.Add(new treeItem(GlobalParam.openIds[9], "R21基础物业", "jcwy_ydsr", "ydsr"));
            pms.Add(new treeItem(GlobalParam.openIds[10], "R22停车场", "tcc_ydsr", "ydsr"));
            pms.Add(new treeItem(GlobalParam.openIds[11], "R23多种经营", "dzjy_ydsr", "ydsr"));
            pms.Add(new treeItem(GlobalParam.openIds[12], "R24其它业务", "qtyw_ydsr", "ydsr"));

            pms.Add(new treeItem(GlobalParam.openIds[13], "C1年度成本预算", "ndcb", topTreeOpenNode));
            pms.Add(new treeItem(GlobalParam.openIds[14], "C11基础物业", "jcwy_ndcb", "ndcb"));
            pms.Add(new treeItem(GlobalParam.openIds[15], "C111人工成本", "rgcb_jcwy", "jcwy_ndcb"));
            pms.Add(new treeItem(GlobalParam.openIds[16], "C112管理类费用", "glfy_jcwy", "jcwy_ndcb"));
            pms.Add(new treeItem(GlobalParam.openIds[17], "C113业务成本", "ywcb_jcwy", "jcwy_ndcb"));
            pms.Add(new treeItem(GlobalParam.openIds[18], "C114折旧与摊销", "zjtx_jcwy", "jcwy_ndcb"));
            pms.Add(new treeItem(GlobalParam.openIds[19], "C12停车场", "tcc_ndcb", "ndcb"));
            pms.Add(new treeItem(GlobalParam.openIds[20], "C13多种经营", "dzjy_ndcb", "ndcb"));
            pms.Add(new treeItem(GlobalParam.openIds[21], "C14其它业务", "qtyw_ndcb", "ndcb"));

            pms.Add(new treeItem(GlobalParam.openIds[22], "C2月度成本预测", "ydcb", topTreeOpenNode));
            pms.Add(new treeItem(GlobalParam.openIds[23], "C21基础物业", "jcwy_ydcb", "ydcb"));
            pms.Add(new treeItem(GlobalParam.openIds[24], "C211人工成本", "rgcb_jcwyc21", "jcwy_ydcb"));
            pms.Add(new treeItem(GlobalParam.openIds[25], "C212管理类费用", "glfy_jcwyc21", "jcwy_ydcb"));
            pms.Add(new treeItem(GlobalParam.openIds[26], "C213业务成本", "ywcb_jcwyc21", "jcwy_ydcb"));
            pms.Add(new treeItem(GlobalParam.openIds[27], "C214折旧与摊销", "zjtx_jcwyc21", "jcwy_ydcb"));
            pms.Add(new treeItem(GlobalParam.openIds[28], "C22停车场", "tcc_ydcb", "ydcb"));
            pms.Add(new treeItem(GlobalParam.openIds[29], "C23多种经营", "dzjy_ydcb", "ydcb"));
            pms.Add(new treeItem(GlobalParam.openIds[30], "C24其它业务", "qtyw_ydcb", "ydcb"));

            pms.Add(new treeItem(GlobalParam.openIds[31], "T1年度综合管理费及税金", "T1ndzh", topTreeOpenNode));
            pms.Add(new treeItem(GlobalParam.openIds[32], "T121年度增值税", "T121ndzzr_T1ndzh", "T1ndzh"));

            pms.Add(new treeItem(GlobalParam.openIds[33], "T2月度综合管理费及税金", "T2ydzh", topTreeOpenNode));
            pms.Add(new treeItem(GlobalParam.openIds[34], "T221月度增值税", "T221ydzz_T2ydzh", "T2ydzh"));

            pms.Add(new treeItem(GlobalParam.openIds[35], "L1年度利润预算", "L1ndlr", topTreeOpenNode));
            pms.Add(new treeItem(GlobalParam.openIds[36], "L2月度利润预测", "L2ydlr", topTreeOpenNode));

            c1TreeView1.BindingInfo.AutoGenerateColumns = true;
            c1TreeView1.BindingInfo.ParentKeyField = "ParentFeild";
            c1TreeView1.BindingInfo.KeyField = "Feild";
            c1TreeView1.BindingInfo.DataSource = pms;
            c1TreeView1.BindingInfo.BindingMode = BindingMode.OneWay;
            c1TreeView1.BindingInfo.DataMember = "Flag";
            c1TreeView1.Columns[0].Visible = true;
            c1TreeView1.Columns[0].HeaderText = "选择项";
            c1TreeView1.Columns[1].Visible = false;
            c1TreeView1.Columns[1].HeaderText = "";
            c1TreeView1.Columns[2].Visible = false;
            c1TreeView1.Columns[2].HeaderText = "";
            c1TreeView1.Columns[3].Visible = false;

            //c1TreeView1.CheckAll();
            c1TreeView1.ExpandAll();

        }

        private void InitLeftTreeJz(string cname)
        {
            string topTreeNode = "topTreeNode";
            jctms = new BindingList<treeItem>();
            jctms.Add(new treeItem(GlobalParam.defaultIds[65], cname, topTreeNode, ""));
            // jctms.Add(new treeItem(GlobalParam.defaultIds[66], "基础参数", "xmjcxx", topTreeNode));
            jctms.Add(new treeItem(GlobalParam.defaultIds[67], "基础参数", "jccs", topTreeNode));
            jctms.Add(new treeItem(GlobalParam.defaultIds[68], "基础信息", "jcxx", "jccs"));
            jctms.Add(new treeItem(GlobalParam.defaultIds[69], "收入相关", "srxg", "jccs"));
            jctms.Add(new treeItem(GlobalParam.defaultIds[70], "成本相关", "cbxg", "jccs"));
            jctms.Add(new treeItem(GlobalParam.defaultIds[71], "其它", "xmqt", "jccs"));
            jctms.Add(new treeItem(GlobalParam.defaultIds[72], "合同参数", "xmht", topTreeNode));
            jctms.Add(new treeItem(GlobalParam.defaultIds[73], "基础参数", "htjccs", "xmht"));
            jctms.Add(new treeItem(GlobalParam.defaultIds[74], "项目概况", "htxmgk", "xmht"));
            jctms.Add(new treeItem(GlobalParam.defaultIds[75], "物业费参数", "wyfcs", "xmht"));
            jctms.Add(new treeItem(GlobalParam.defaultIds[76], "公共收益参数", "ggsycs", "xmht"));

            c1TreeView2.BindingInfo.AutoGenerateColumns = true;
            c1TreeView2.BindingInfo.ParentKeyField = "ParentFeild";
            c1TreeView2.BindingInfo.KeyField = "Feild";
            c1TreeView2.BindingInfo.DataSource = jctms;
            c1TreeView2.BindingInfo.BindingMode = BindingMode.OneWay;
            c1TreeView2.BindingInfo.DataMember = "Flag";
            c1TreeView2.Columns[0].Visible = true;
            c1TreeView2.Columns[0].HeaderText = "选择项";
            c1TreeView2.Columns[1].Visible = false;
            c1TreeView2.Columns[1].HeaderText = "";
            c1TreeView2.Columns[2].Visible = false;
            c1TreeView2.Columns[2].HeaderText = "";
            c1TreeView2.Columns[3].Visible = false;

            //c1TreeView2.CheckAll();
            c1TreeView2.ExpandAll();
        }

        private void minimizeRibbonButton_Click(object sender, EventArgs e)
        {
            c1Ribbon1.Minimized = true;
        }

        private void expandRibbonButton_Click(object sender, EventArgs e)
        {
            c1Ribbon1.Minimized = false;
        }

        private void c1Ribbon1_MinimizedChanged(object sender, EventArgs e)
        {
            if (c1Ribbon1.Minimized)
            {
                minimizeRibbonButton.Visible = false;
                expandRibbonButton.Visible = true;
            }
            else
            {
                minimizeRibbonButton.Visible = true;
                expandRibbonButton.Visible = false;
            }
        }

        private void _lblAddress_Click(object sender, EventArgs e)
        {

        }
        /// <summary>
        /// 插入同级 上
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void c1Command6_Click(object sender, C1.Win.C1Command.ClickEventArgs e)
        {
            GlobalParam.cselectfrm.Tongji_s();
            GlobalParam.isModfied = true;
        }
        /// <summary>
        /// 插入同级 下
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void c1Command1_Click(object sender, C1.Win.C1Command.ClickEventArgs e)
        {
            GlobalParam.cselectfrm.Tongji_x();
            GlobalParam.isModfied = true;
        }
        /// <summary>
        /// 插入 子级
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void c1Command2_Click(object sender, C1.Win.C1Command.ClickEventArgs e)
        {
            GlobalParam.cselectfrm.Ziji();
            GlobalParam.isModfied = true;
        }
        /// <summary>
        /// 上移一级
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void c1Command3_Click(object sender, C1.Win.C1Command.ClickEventArgs e)
        {
            GlobalParam.cselectfrm.Yiji_s();
            GlobalParam.isModfied = true;
        }
        /// <summary>
        /// 下移 一级
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void c1Command5_Click(object sender, C1.Win.C1Command.ClickEventArgs e)
        {
            GlobalParam.cselectfrm.Yiji_x();
            GlobalParam.isModfied = true;
        }
        /// <summary>
        /// 上
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void c1Command4_Click(object sender, C1.Win.C1Command.ClickEventArgs e)
        {
            GlobalParam.cselectfrm.Paixv_s();
            GlobalParam.isModfied = true;
        }
        /// <summary>
        /// 下
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void c1Command8_Click(object sender, C1.Win.C1Command.ClickEventArgs e)
        {
            GlobalParam.cselectfrm.Paixv_x();
            GlobalParam.isModfied = true;
        }
        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void c1Command7_Click(object sender, C1.Win.C1Command.ClickEventArgs e)
        {
            GlobalParam.cselectfrm.Delete_one();
            GlobalParam.isModfied = true;
        }
        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void c1Command9_Click(object sender, C1.Win.C1Command.ClickEventArgs e)
        {
            GlobalParam.cselectfrm.ToExcel();
        }
        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void c1Command10_Click(object sender, C1.Win.C1Command.ClickEventArgs e)
        {
            GlobalParam.cselectfrm.SaveDate();
            GlobalParam.isModfied = true;
        }

        private void ShowForm(string formid)
        {
            this.panel2.Controls.Clear();

            string assembyname = Assembly.GetExecutingAssembly().GetName().Name;
            // assembyname = "BoundModeWithDataSet";
            FormBase formslt = null;
            string ffname = "";
            GlobalParam.sdic.TryGetValue(formid, out ffname);
            if (!String.IsNullOrEmpty(ffname))
            {
                if (ffs.Count > 0)
                {
                    var f = ffs.FirstOrDefault(d => d.Text == formid);
                    if (f != null)
                    {
                        formslt = f;
                        if (GlobalParam.cselectfrm != null)
                        {
                            GlobalParam.cselectfrm.SaveDate();
                            GlobalParam.cselectfrm.Hide();
                        }
                        GlobalParam.cselectfrm = formslt;
                    }
                    else
                    {
                        formslt = (FormBase)Assembly.Load(assembyname).CreateInstance(assembyname + ffname);
                        if (GlobalParam.cselectfrm != null)
                        {
                            GlobalParam.cselectfrm.SaveDate();
                            GlobalParam.isModfied = true; 
                            GlobalParam.cselectfrm.Hide();
                        }
                        GlobalParam.cselectfrm = formslt;
                        ffs.Add(formslt);
                    }
                }
                else
                {
                    formslt = (FormBase)Assembly.Load(assembyname).CreateInstance(assembyname + ffname);
                    if (GlobalParam.cselectfrm != null)
                    {
                        GlobalParam.cselectfrm.SaveDate();
                        GlobalParam.cselectfrm.Hide();
                    }
                    GlobalParam.cselectfrm = formslt;
                    ffs.Add(formslt);
                }
            }

            //if (formid.Equals(GlobalParam.defaultIds[3]))
            //{
            //    if (ffs.Count > 0)
            //    {
            //        var f = ffs.FirstOrDefault(d => d.Text == GlobalParam.defaultIds[3]);
            //        if (f != null)
            //        {
            //            formslt = f;
            //        }
            //        else
            //        {
            //            formslt = new Form1_2();
            //            if (GlobalParam.cselectfrm != null) GlobalParam.cselectfrm.Hide();
            //            GlobalParam.cselectfrm = formslt;
            //            ffs.Add(formslt);
            //        }
            //    }
            //    else
            //    {
            //        formslt = new Form1_2();
            //        if (GlobalParam.cselectfrm != null) GlobalParam.cselectfrm.Hide();
            //        GlobalParam.cselectfrm = formslt;
            //        ffs.Add(formslt);
            //    }
            //}

            if (formslt != null)
            {
                formslt.FormBorderStyle = FormBorderStyle.None;
                formslt.TopLevel = false;
                formslt.Dock = DockStyle.Fill;
                this.panel2.Controls.Add((Control)formslt);
                formslt.WindowState = FormWindowState.Normal;
                formslt.Show();
                formslt.RefreshData();
            }
        }

        public void ProjectSwichReset()
        {
            this.panel2.Controls.Clear();
            ffs.Clear();
        }

        #region  key 相关工作

        void RegisterDeviceNotification()
        {
            Win32.DEV_BROADCAST_DEVICEINTERFACE dbi = new
                Win32.DEV_BROADCAST_DEVICEINTERFACE();
            int size = Marshal.SizeOf(dbi);
            dbi.dbcc_size = size;
            dbi.dbcc_devicetype = Win32.DBT_DEVTYP_DEVICEINTERFACE;
            dbi.dbcc_reserved = 0;
            dbi.dbcc_classguid = Win32.GUID_DEVINTERFACE_USB_DEVICE;
            dbi.dbcc_name = 0;
            IntPtr buffer = Marshal.AllocHGlobal(size);
            Marshal.StructureToPtr(dbi, buffer, true);
            IntPtr r = Win32.RegisterDeviceNotification(Handle, buffer,
                Win32.DEVICE_NOTIFY_WINDOW_HANDLE);
            if (r == IntPtr.Zero)
                MessageBox.Show(Win32.GetLastError().ToString());
        }

        protected override void WndProc(ref Message m)
        {
            switch (m.Msg)
            {
                case Win32.WM_DEVICECHANGE: OnDeviceChange(ref m); break;
            }
            base.WndProc(ref m);
        }
        void OnDeviceChange(ref Message msg)
        {
            int wParam = (int)msg.WParam;
            if (wParam == Win32.DBT_DEVICEARRIVAL)
            {
                int devType = Marshal.ReadInt32(msg.LParam, 4);
                if (devType == Win32.DBT_DEVTYP_DEVICEINTERFACE)
                {
                    Win32.DEV_BROADCAST_DEVICEINTERFACE1 DeviceInfo = (Win32.DEV_BROADCAST_DEVICEINTERFACE1)Marshal.PtrToStructure(msg.LParam, typeof(Win32.DEV_BROADCAST_DEVICEINTERFACE1));
                    //if (ytsoftkey.CheckKeyByFindort_2() == 0) MessageBox.Show(" 加密锁被插入。");
                }
            }
            if (wParam == Win32.DBT_DEVICEREMOVECOMPLETE)//收到硬件拨出信息后，调用检查锁函数来检查是否锁被拨出
            {
                Win32.DEV_BROADCAST_DEVICEINTERFACE1 DeviceInfo = (Win32.DEV_BROADCAST_DEVICEINTERFACE1)Marshal.PtrToStructure(msg.LParam, typeof(Win32.DEV_BROADCAST_DEVICEINTERFACE1));
                // 这里使用 CheckKeyByFindort_2检查加密锁是否被拨出，也可以使用其它检查锁函数来检查加密锁是否被拨出
                if (ytsoftkey.CheckKeyByFindort_2() != 0) MessageBox.Show(" 加密锁被拨出。");


            }
        }

        #endregion

        private void FormMain_Load(object sender, EventArgs e)
        {
            ////初始化我们的操作加密锁的类
            //ytsoftkey = new SoftKey();
            ////这个用于判断系统中是否存在着加密锁。不需要是指定的加密锁,
            //if (ytsoftkey.FindPort(0, ref KeyPath) != 0)
            //{
            //    MessageBox.Show("未找到加密锁,请插入加密锁后，再进行操作。");
            //    Application.Exit();
            //}
            //RegisterDeviceNotification();//注册加密锁事件插拨通知

            /*dirPath = AppDomain.CurrentDomain.BaseDirectory + "udata\\";
            dirPathbk = AppDomain.CurrentDomain.BaseDirectory + "udata\\bk";
            dirPathOri = AppDomain.CurrentDomain.BaseDirectory + "udata\\oris";

            string propath = dirPath + "tes.json";

            var content = System.IO.File.ReadAllText(propath, System.Text.Encoding.UTF8);
            if (!String.IsNullOrEmpty(content))
            {
                GlobalParam.pcinfo = JsonConvert.DeserializeObject<ProjectInfo>(content);
                GlobalParam.curtpath = AppDomain.CurrentDomain.BaseDirectory + "udata\\";
            }
            // th2
            if (GlobalParam.pcinfo != null)
            {
                string th2Path = dirPath + "\\th2.json";
                string wt1Path = dirPath + "\\t11.json";
                string t1Pathtc11 = dirPath + "\\tc11.json";
                string t1Pathtc22 = dirPath + "\\tc22.json";

                var yearsall = MsgHelper.GetYearsd(GlobalParam.pcinfo.beginDate, GlobalParam.pcinfo.endDate);
                if (!File.Exists(th2Path))
                {
                    int idindex = 1;
                    var tnode521 = new treeItem_5_2(1, "汇总", idindex + "", "subroot", GlobalParam.defaultIds[61], "1",
                        "项目总目标", "0", "0", "0", "0",
                        "0", "0", "0", "0", "0", "0");
                    idindex++;
                    GlobalParam.allrpms5_2.Add(tnode521);
                    for (int i = 0; i < yearsall.Count; i++)
                    {
                        var cnode = GlobalParam.GerKuai52ex(idindex, yearsall[i]);
                        idindex += 5;
                        GlobalParam.allrpms5_2.AddRange(cnode);
                    }

                    string treeth2 = JsonConvert.SerializeObject(GlobalParam.allrpms5_2);
                    File.WriteAllText(th2Path, treeth2);
                }
                else
                {
                    var content2 = System.IO.File.ReadAllText(th2Path, System.Text.Encoding.UTF8);
                    if (!String.IsNullOrEmpty(content2))
                    {
                        GlobalParam.allrpms5_2 = JsonConvert.DeserializeObject<List<treeItem_5_2>>(content2);
                    }
                }

                // t11
                if (!File.Exists(wt1Path))
                {
                    GlobalParam.allrpms2_1.Clear();
                    string sum1 = "=";
                    string sum2 = "=";
                    string sum3 = "=";
                    string sum4 = "=";
                    for (int i = 0; i < yearsall.Count; i++)
                    {
                        treeItem_2_1 t21 = new treeItem_2_1(Guid.NewGuid().ToString(), yearsall[i], "0", "0", "0", "0",
                            String.Format("=C{0}+D{1}+E{2}+F{3}", i + 1, i + 1, i + 1, i + 1));
                        GlobalParam.allrpms2_1.Add(t21);
                        sum1 += "C" + (i + 1) + "+";
                        sum2 += "D" + (i + 1) + "+";
                        sum3 += "E" + (i + 1) + "+";
                        sum4 += "F" + (i + 1) + "+";
                    }
                    treeItem_2_1 thj = new treeItem_2_1(Guid.NewGuid().ToString(), "合计", sum1.TrimEnd('+'),
                        sum2.TrimEnd('+'),
                        sum3.TrimEnd('+'), sum4.TrimEnd('+'), "0");
                    GlobalParam.allrpms2_1.Add(thj);
                    string wtreeitems = JsonConvert.SerializeObject(GlobalParam.allrpms2_1);
                    File.WriteAllText(wt1Path, wtreeitems);
                }
                else
                {
                    //to do
                }
                // tc11
                if (!File.Exists(t1Pathtc11))
                {
                    string sum1 = "=";
                    string sum2 = "=";
                    string sum3 = "=";
                    string sum4 = "=";
                    for (int i = 0; i < yearsall.Count; i++)
                    {
                        treeItem_4_1 t41 = new treeItem_4_1(Guid.NewGuid().ToString(), yearsall[i], "0", "0", "0", "0",
                            String.Format("=C{0}+D{1}+E{2}+F{3}", i + 1, i + 1, i + 1, i + 1));
                        GlobalParam.allrpms4_1.Add(t41);
                        sum1 += "C" + (i + 1) + "+";
                        sum2 += "D" + (i + 1) + "+";
                        sum3 += "E" + (i + 1) + "+";
                        sum4 += "F" + (i + 1) + "+";
                    }
                    treeItem_4_1 thj = new treeItem_4_1(Guid.NewGuid().ToString(), "合计", sum1.TrimEnd('+'),
                        sum2.TrimEnd('+'),
                        sum3.TrimEnd('+'), sum4.TrimEnd('+'), "0");
                    GlobalParam.allrpms4_1.Add(thj);

                    string treeitemstc11 = JsonConvert.SerializeObject(GlobalParam.allrpms4_1);
                    File.WriteAllText(t1Pathtc11, treeitemstc11);
                }
                else
                {
                    // to do
                }


                // tc22
                if (!File.Exists(t1Pathtc22))
                {
                    string sum1 = "=";
                    string sum2 = "=";
                    string sum3 = "=";
                    string sum4 = "=";
                    for (int i = 0; i < yearsall.Count; i++)
                    {
                        treeItem_4_2 t42 = new treeItem_4_2(Guid.NewGuid().ToString(), yearsall[i], "0", "0", "0", "0",
                            String.Format("=C{0}+D{1}+E{2}+F{3}", i + 1, i + 1, i + 1, i + 1));
                        GlobalParam.allrpms4_2.Add(t42);
                        sum1 += "C" + (i + 1) + "+";
                        sum2 += "D" + (i + 1) + "+";
                        sum3 += "E" + (i + 1) + "+";
                        sum4 += "F" + (i + 1) + "+";
                    }
                    treeItem_4_2 thj42 = new treeItem_4_2(Guid.NewGuid().ToString(), "合计", sum1.TrimEnd('+'),
                        sum2.TrimEnd('+'),
                        sum3.TrimEnd('+'), sum4.TrimEnd('+'), "0");
                    GlobalParam.allrpms4_2.Add(thj42);

                    string treeitemstc22 = JsonConvert.SerializeObject(GlobalParam.allrpms4_2);
                    File.WriteAllText(t1Pathtc22, treeitemstc22);
                }

                string wt121Path = dirPath + "opendata\\t121.json";
                if (!File.Exists(wt121Path))
                {
                    GlobalParam.allrpms12_1.Clear();
                    List<string> t0str = new List<string> { Guid.NewGuid().ToString(), "R2年度收入预算" };
                    List<string> t1str = new List<string> { Guid.NewGuid().ToString(), "R21基础物业" };
                    List<string> t2str = new List<string> { Guid.NewGuid().ToString(), "R22停车场" };
                    List<string> t3str = new List<string> { Guid.NewGuid().ToString(), "R23多种经营" };
                    List<string> t4str = new List<string> { Guid.NewGuid().ToString(), "R24其它业务" };                   
                    for (int i = 3; i < 45; i++)
                    {
                        t0str.Add(String.Format("={0}2+{0}3+{0}4+{0}5", GlobalParam.ColumnLabelFromIndex(i)));
                        t1str.Add("0");
                        t2str.Add("0");
                        t3str.Add("0");
                        t4str.Add("0");
                    }
                    var tnode = new treeItem_12_1(t0str);
                    var tnode1 = new treeItem_12_1(t1str);
                    var tnode2 = new treeItem_12_1(t2str);
                    var tnode3 = new treeItem_12_1(t3str);
                    var tnode4 = new treeItem_12_1(t4str);
                  
                    GlobalParam.allrpms12_1.Add(tnode);
                    GlobalParam.allrpms12_1.Add(tnode1);
                    GlobalParam.allrpms12_1.Add(tnode2);
                    GlobalParam.allrpms12_1.Add(tnode3);
                    GlobalParam.allrpms12_1.Add(tnode4);
                    
                    string wtreeitems = JsonConvert.SerializeObject(GlobalParam.allrpms12_1);
                    File.WriteAllText(wt121Path, wtreeitems);
                }

                string wt141Path = dirPath + "opendata\\t141.json";
                if (!File.Exists(wt141Path))
                {
                    GlobalParam.allrpms14_1.Clear();
                    List<string> t0str = new List<string> { Guid.NewGuid().ToString(), "C2月度成本预测" };
                    List<string> t1str = new List<string> { Guid.NewGuid().ToString(), "C21基础物业" };
                    List<string> t2str = new List<string> { Guid.NewGuid().ToString(), "C22停车场" };
                    List<string> t3str = new List<string> { Guid.NewGuid().ToString(), "C23多种经营" };
                    List<string> t4str = new List<string> { Guid.NewGuid().ToString(), "C24其它业务" };
                    for (int i = 3; i < 45; i++)
                    {
                        t0str.Add(String.Format("={0}2+{0}3+{0}4+{0}5", GlobalParam.ColumnLabelFromIndex(i)));
                        t1str.Add("0");
                        t2str.Add("0");
                        t3str.Add("0");
                        t4str.Add("0");
                    }
                    var tnode = new treeItem_12_1(t0str);
                    var tnode1 = new treeItem_12_1(t1str);
                    var tnode2 = new treeItem_12_1(t2str);
                    var tnode3 = new treeItem_12_1(t3str);
                    var tnode4 = new treeItem_12_1(t4str);

                    GlobalParam.allrpms14_1.Add(tnode);
                    GlobalParam.allrpms14_1.Add(tnode1);
                    GlobalParam.allrpms14_1.Add(tnode2);
                    GlobalParam.allrpms14_1.Add(tnode3);
                    GlobalParam.allrpms14_1.Add(tnode4);

                    string wtreeitems = JsonConvert.SerializeObject(GlobalParam.allrpms14_1);
                    File.WriteAllText(wt141Path, wtreeitems);
                }

                string wt142Path = dirPath + "opendata\\t142.json";
                if (!File.Exists(wt142Path))
                {
                    GlobalParam.allrpms14_2.Clear();
                    List<string> t0str = new List<string> { Guid.NewGuid().ToString(), "C11基础物业" };
                    List<string> t1str = new List<string> { Guid.NewGuid().ToString(), "C111人工成本" };
                    List<string> t2str = new List<string> { Guid.NewGuid().ToString(), "C112管理类费用" };
                    List<string> t3str = new List<string> { Guid.NewGuid().ToString(), "C113业务成本" };
                    List<string> t4str = new List<string> { Guid.NewGuid().ToString(), "C114折旧与摊销" };
                    for (int i = 3; i < 45; i++)
                    {
                        t0str.Add(String.Format("={0}2+{0}3+{0}4+{0}5", GlobalParam.ColumnLabelFromIndex(i)));
                        t1str.Add("0");
                        t2str.Add("0");
                        t3str.Add("0");
                        t4str.Add("0");
                    }
                    var tnode = new treeItem_12_1(t0str);
                    var tnode1 = new treeItem_12_1(t1str);
                    var tnode2 = new treeItem_12_1(t2str);
                    var tnode3 = new treeItem_12_1(t3str);
                    var tnode4 = new treeItem_12_1(t4str);

                    GlobalParam.allrpms14_2.Add(tnode);
                    GlobalParam.allrpms14_2.Add(tnode1);
                    GlobalParam.allrpms14_2.Add(tnode2);
                    GlobalParam.allrpms14_2.Add(tnode3);
                    GlobalParam.allrpms14_2.Add(tnode4);

                    string wtreeitems = JsonConvert.SerializeObject(GlobalParam.allrpms14_2);
                    File.WriteAllText(wt142Path, wtreeitems);
                }

                string wt162Path = dirPath + "opendata\\t162.json";
                if (!File.Exists(wt162Path))
                {
                    GlobalParam.allrpms16_2.Clear();
                    List<string> t0str = new List<string> { Guid.NewGuid().ToString(), "R2月度收入销项税额金额" };
                    List<string> t1str = new List<string> { Guid.NewGuid().ToString(), "R21基础物业" };
                    List<string> t2str = new List<string> { Guid.NewGuid().ToString(), "R22停车场" };
                    List<string> t3str = new List<string> { Guid.NewGuid().ToString(), "R23多种经营" };
                    List<string> t4str = new List<string> { Guid.NewGuid().ToString(), "R24其它业务" };
                    List<string> t20str = new List<string> { Guid.NewGuid().ToString(), "C2月度成本预算进项税金额" };
                    List<string> t21str = new List<string> { Guid.NewGuid().ToString(), "C21基础物业" };
                    List<string> t22str = new List<string> { Guid.NewGuid().ToString(), "C22停车场" };
                    List<string> t23str = new List<string> { Guid.NewGuid().ToString(), "C23多种经营" };
                    List<string> t24str = new List<string> { Guid.NewGuid().ToString(), "C24其它业务" };
                    List<string> t5str = new List<string> { Guid.NewGuid().ToString(), "T221月度增值税" };
                    for (int i = 3; i < 45; i++)
                    {
                        t0str.Add(String.Format("={0}2+{0}3+{0}4+{0}5", GlobalParam.ColumnLabelFromIndex(i)));                       
                        t20str.Add(String.Format("={0}7+{0}8+{0}9+{0}10", GlobalParam.ColumnLabelFromIndex(i)));                        
                        t5str.Add(String.Format("={0}1-{0}6", GlobalParam.ColumnLabelFromIndex(i)));
                        if(i==55)
                        {
                            t1str.Add("");
                            t2str.Add("");
                            t3str.Add("");
                            t4str.Add("");
                            t21str.Add("");
                            t22str.Add("");
                            t23str.Add("");
                            t24str.Add("");
                        }
                        else
                        {
                            t1str.Add("0");
                            t2str.Add("0");
                            t3str.Add("0");
                            t4str.Add("0");
                            t21str.Add("0");
                            t22str.Add("0");
                            t23str.Add("0");
                            t24str.Add("0");
                        }
                    }
                    var tnode = new treeItem_12_1(t0str);
                    var tnode1 = new treeItem_12_1(t1str);
                    var tnode2 = new treeItem_12_1(t2str);
                    var tnode3 = new treeItem_12_1(t3str);
                    var tnode4 = new treeItem_12_1(t4str);
                    var tnode20 = new treeItem_12_1(t20str);
                    var tnode21 = new treeItem_12_1(t21str);
                    var tnode22 = new treeItem_12_1(t22str);
                    var tnode23 = new treeItem_12_1(t23str);
                    var tnode24 = new treeItem_12_1(t24str);
                    var tnode5 = new treeItem_12_1(t5str);

                    GlobalParam.allrpms16_2.Add(tnode);
                    GlobalParam.allrpms16_2.Add(tnode1);
                    GlobalParam.allrpms16_2.Add(tnode2);
                    GlobalParam.allrpms16_2.Add(tnode3);
                    GlobalParam.allrpms16_2.Add(tnode4);
                    GlobalParam.allrpms16_2.Add(tnode20);
                    GlobalParam.allrpms16_2.Add(tnode21);
                    GlobalParam.allrpms16_2.Add(tnode22);
                    GlobalParam.allrpms16_2.Add(tnode23);
                    GlobalParam.allrpms16_2.Add(tnode24);
                    GlobalParam.allrpms16_2.Add(tnode5);

                    string wtreeitems = JsonConvert.SerializeObject(GlobalParam.allrpms16_2);
                    File.WriteAllText(wt162Path, wtreeitems);
                }

                string wt172Path = dirPath + "opendata\\t172.json";
                if (!File.Exists(wt172Path))
                {
                    GlobalParam.allrpms17_2.Clear();
                    List<string> t0str = new List<string> { Guid.NewGuid().ToString(), "R2月度收入预算" };
                    List<string> t1str = new List<string> { Guid.NewGuid().ToString(), "R21基础物业" };
                    List<string> t2str = new List<string> { Guid.NewGuid().ToString(), "R22停车场" };
                    List<string> t3str = new List<string> { Guid.NewGuid().ToString(), "R23多种经营" };
                    List<string> t4str = new List<string> { Guid.NewGuid().ToString(), "R24其它业务" };
                    List<string> t20str = new List<string> { Guid.NewGuid().ToString(), "C2月度成本预算" };
                    List<string> t21str = new List<string> { Guid.NewGuid().ToString(), "C21基础物业" };
                    List<string> t22str = new List<string> { Guid.NewGuid().ToString(), "C22停车场" };
                    List<string> t23str = new List<string> { Guid.NewGuid().ToString(), "C23多种经营" };
                    List<string> t24str = new List<string> { Guid.NewGuid().ToString(), "C24其它业务" };
                    List<string> t5str = new List<string> { Guid.NewGuid().ToString(), "T2年度综合管理费及税金" };
                    List<string> t6str = new List<string> { Guid.NewGuid().ToString(), "T21综合管理费" };
                    List<string> t7str = new List<string> { Guid.NewGuid().ToString(), "T22月度应纳税费" };
                    List<string> t8str = new List<string> { Guid.NewGuid().ToString(), "L2月度利润预算" };
                    List<string> t9str = new List<string> { Guid.NewGuid().ToString(), "月度利润率" };                  
                    for (int i = 3; i < 45; i++)
                    {                        
                        if (i == 31 || i == 44)
                        {
                            t1str.Add("");
                            t2str.Add("");
                            t3str.Add("");
                            t4str.Add("");
                            t21str.Add("");
                            t22str.Add("");
                            t23str.Add("");
                            t24str.Add("");
                            t0str.Add("");
                            t20str.Add("");
                            t5str.Add("");
                            t8str.Add("");
                            t9str.Add("");
                            t6str.Add("");
                            t7str.Add("");
                        }
                        else
                        {
                            t1str.Add("0");
                            t2str.Add("0");
                            t3str.Add("0");
                            t4str.Add("0");
                            t21str.Add("0");
                            t22str.Add("0");
                            t23str.Add("0");
                            t24str.Add("0");
                            t6str.Add("0");
                            t7str.Add("0");
                            t0str.Add(String.Format("={0}2+{0}3+{0}4+{0}5", GlobalParam.ColumnLabelFromIndex(i)));
                            t20str.Add(String.Format("={0}7+{0}8+{0}9+{0}10", GlobalParam.ColumnLabelFromIndex(i)));
                            t5str.Add(String.Format("={0}12+{0}13", GlobalParam.ColumnLabelFromIndex(i)));
                            t8str.Add(String.Format("={0}1-{0}6-{0}11", GlobalParam.ColumnLabelFromIndex(i)));
                            t9str.Add(String.Format("={0}14/{0}1", GlobalParam.ColumnLabelFromIndex(i)));
                        }
                    }
                    var tnode = new treeItem_12_1(t0str);
                    var tnode1 = new treeItem_12_1(t1str);
                    var tnode2 = new treeItem_12_1(t2str);
                    var tnode3 = new treeItem_12_1(t3str);
                    var tnode4 = new treeItem_12_1(t4str);
                    var tnode20 = new treeItem_12_1(t20str);
                    var tnode21 = new treeItem_12_1(t21str);
                    var tnode22 = new treeItem_12_1(t22str);
                    var tnode23 = new treeItem_12_1(t23str);
                    var tnode24 = new treeItem_12_1(t24str);
                    var tnode5 = new treeItem_12_1(t5str);
                    var tnode6 = new treeItem_12_1(t6str);
                    var tnode7 = new treeItem_12_1(t7str);
                    var tnode8 = new treeItem_12_1(t8str);
                    var tnode9 = new treeItem_12_1(t9str);

                    GlobalParam.allrpms17_2.Add(tnode);
                    GlobalParam.allrpms17_2.Add(tnode1);
                    GlobalParam.allrpms17_2.Add(tnode2);
                    GlobalParam.allrpms17_2.Add(tnode3);
                    GlobalParam.allrpms17_2.Add(tnode4);
                    GlobalParam.allrpms17_2.Add(tnode20);
                    GlobalParam.allrpms17_2.Add(tnode21);
                    GlobalParam.allrpms17_2.Add(tnode22);
                    GlobalParam.allrpms17_2.Add(tnode23);
                    GlobalParam.allrpms17_2.Add(tnode24);
                    GlobalParam.allrpms17_2.Add(tnode5);
                    GlobalParam.allrpms17_2.Add(tnode6);
                    GlobalParam.allrpms17_2.Add(tnode7);
                    GlobalParam.allrpms17_2.Add(tnode8);
                    GlobalParam.allrpms17_2.Add(tnode9);

                    string wtreeitems = JsonConvert.SerializeObject(GlobalParam.allrpms17_2);
                    File.WriteAllText(wt172Path, wtreeitems);
                }


                GlobalParam.InitAllrpms(GlobalParam.pcinfo.beginDate.ToString(),
                    GlobalParam.pcinfo.endDate.ToString());

            }

            InitLeftTree(pname);
            InitLeftTreeJz("基础信息输入");*/
        }

        private void initProjectData()
        {
            dirPath = AppDomain.CurrentDomain.BaseDirectory + "udata\\";
            dirPathbk = AppDomain.CurrentDomain.BaseDirectory + "udata\\bk";
            dirPathOri = AppDomain.CurrentDomain.BaseDirectory + "udata\\oris";

            string propath = dirPath + "tes.json";

            var content = System.IO.File.ReadAllText(propath, System.Text.Encoding.UTF8);
            if (!String.IsNullOrEmpty(content))
            {
                //GlobalParam.pcinfo = JsonConvert.DeserializeObject<ProjectInfo>(content);
                GlobalParam.curtpath = AppDomain.CurrentDomain.BaseDirectory + "udata\\";
            }
            // th2
            if (GlobalParam.pcinfo != null)
            {
                string th2Path = dirPath + "\\th2.json";
                string wt1Path = dirPath + "\\t11.json";
                string t1Pathtc11 = dirPath + "\\tc11.json";
                string t1Pathtc22 = dirPath + "\\tc22.json";

                var yearsall = MsgHelper.GetYearsd(GlobalParam.pcinfo.beginDate, GlobalParam.pcinfo.endDate);
                if (!File.Exists(th2Path))
                {
                    int idindex = 1;
                    var tnode521 = new treeItem_5_2(1, "汇总", idindex + "", "subroot", GlobalParam.defaultIds[61], "1",
                        "项目总目标", "0", "0", "0", "0",
                        "0", "0", "0", "0", "0", "0");
                    idindex++;
                    GlobalParam.allrpms5_2.Add(tnode521);
                    for (int i = 0; i < yearsall.Count; i++)
                    {
                        var cnode = GlobalParam.GerKuai52ex(idindex, yearsall[i]);
                        idindex += 5;
                        GlobalParam.allrpms5_2.AddRange(cnode);
                    }

                    string treeth2 = JsonConvert.SerializeObject(GlobalParam.allrpms5_2);
                    File.WriteAllText(th2Path, treeth2);
                }
                else
                {
                    var content2 = System.IO.File.ReadAllText(th2Path, System.Text.Encoding.UTF8);
                    if (!String.IsNullOrEmpty(content2))
                    {
                        GlobalParam.allrpms5_2 = JsonConvert.DeserializeObject<List<treeItem_5_2>>(content2);
                    }
                }

                // t11
                if (!File.Exists(wt1Path))
                {
                    GlobalParam.allrpms2_1.Clear();
                    string sum1 = "=";
                    string sum2 = "=";
                    string sum3 = "=";
                    string sum4 = "=";
                    for (int i = 0; i < yearsall.Count; i++)
                    {
                        treeItem_2_1 t21 = new treeItem_2_1(Guid.NewGuid().ToString(), yearsall[i], "0", "0", "0", "0",
                            String.Format("=C{0}+D{1}+E{2}+F{3}", i + 1, i + 1, i + 1, i + 1));
                        GlobalParam.allrpms2_1.Add(t21);
                        sum1 += "C" + (i + 1) + "+";
                        sum2 += "D" + (i + 1) + "+";
                        sum3 += "E" + (i + 1) + "+";
                        sum4 += "F" + (i + 1) + "+";
                    }
                    treeItem_2_1 thj = new treeItem_2_1(Guid.NewGuid().ToString(), "合计", sum1.TrimEnd('+'),
                        sum2.TrimEnd('+'),
                        sum3.TrimEnd('+'), sum4.TrimEnd('+'), "0");
                    GlobalParam.allrpms2_1.Add(thj);
                    string wtreeitems = JsonConvert.SerializeObject(GlobalParam.allrpms2_1);
                    File.WriteAllText(wt1Path, wtreeitems);
                }
                else
                {
                    //to do
                }
                // tc11
                if (!File.Exists(t1Pathtc11))
                {
                    string sum1 = "=";
                    string sum2 = "=";
                    string sum3 = "=";
                    string sum4 = "=";
                    for (int i = 0; i < yearsall.Count; i++)
                    {
                        treeItem_4_1 t41 = new treeItem_4_1(Guid.NewGuid().ToString(), yearsall[i], "0", "0", "0", "0",
                            String.Format("=C{0}+D{1}+E{2}+F{3}", i + 1, i + 1, i + 1, i + 1));
                        GlobalParam.allrpms4_1.Add(t41);
                        sum1 += "C" + (i + 1) + "+";
                        sum2 += "D" + (i + 1) + "+";
                        sum3 += "E" + (i + 1) + "+";
                        sum4 += "F" + (i + 1) + "+";
                    }
                    treeItem_4_1 thj = new treeItem_4_1(Guid.NewGuid().ToString(), "合计", sum1.TrimEnd('+'),
                        sum2.TrimEnd('+'),
                        sum3.TrimEnd('+'), sum4.TrimEnd('+'), "0");
                    GlobalParam.allrpms4_1.Add(thj);

                    string treeitemstc11 = JsonConvert.SerializeObject(GlobalParam.allrpms4_1);
                    File.WriteAllText(t1Pathtc11, treeitemstc11);
                }
                else
                {
                    // to do
                }


                // tc22
                if (!File.Exists(t1Pathtc22))
                {
                    string sum1 = "=";
                    string sum2 = "=";
                    string sum3 = "=";
                    string sum4 = "=";
                    for (int i = 0; i < yearsall.Count; i++)
                    {
                        treeItem_4_2 t42 = new treeItem_4_2(Guid.NewGuid().ToString(), yearsall[i], "0", "0", "0", "0",
                            String.Format("=C{0}+D{1}+E{2}+F{3}", i + 1, i + 1, i + 1, i + 1));
                        GlobalParam.allrpms4_2.Add(t42);
                        sum1 += "C" + (i + 1) + "+";
                        sum2 += "D" + (i + 1) + "+";
                        sum3 += "E" + (i + 1) + "+";
                        sum4 += "F" + (i + 1) + "+";
                    }
                    treeItem_4_2 thj42 = new treeItem_4_2(Guid.NewGuid().ToString(), "合计", sum1.TrimEnd('+'),
                        sum2.TrimEnd('+'),
                        sum3.TrimEnd('+'), sum4.TrimEnd('+'), "0");
                    GlobalParam.allrpms4_2.Add(thj42);

                    string treeitemstc22 = JsonConvert.SerializeObject(GlobalParam.allrpms4_2);
                    File.WriteAllText(t1Pathtc22, treeitemstc22);
                }

                /*string wt121Path = dirPath + "opendata\\t121.json";
                if (!File.Exists(wt121Path))
                {
                    GlobalParam.allrpms12_1.Clear();
                    List<string> t0str = new List<string> { Guid.NewGuid().ToString(), "R2年度收入预算" };
                    List<string> t1str = new List<string> { Guid.NewGuid().ToString(), "R21基础物业" };
                    List<string> t2str = new List<string> { Guid.NewGuid().ToString(), "R22停车场" };
                    List<string> t3str = new List<string> { Guid.NewGuid().ToString(), "R23多种经营" };
                    List<string> t4str = new List<string> { Guid.NewGuid().ToString(), "R24其它业务" };                   
                    for (int i = 3; i < 45; i++)
                    {
                        t0str.Add(String.Format("={0}2+{0}3+{0}4+{0}5", GlobalParam.ColumnLabelFromIndex(i)));
                        t1str.Add("0");
                        t2str.Add("0");
                        t3str.Add("0");
                        t4str.Add("0");
                    }
                    var tnode = new treeItem_12_1(t0str);
                    var tnode1 = new treeItem_12_1(t1str);
                    var tnode2 = new treeItem_12_1(t2str);
                    var tnode3 = new treeItem_12_1(t3str);
                    var tnode4 = new treeItem_12_1(t4str);
                  
                    GlobalParam.allrpms12_1.Add(tnode);
                    GlobalParam.allrpms12_1.Add(tnode1);
                    GlobalParam.allrpms12_1.Add(tnode2);
                    GlobalParam.allrpms12_1.Add(tnode3);
                    GlobalParam.allrpms12_1.Add(tnode4);
                    
                    string wtreeitems = JsonConvert.SerializeObject(GlobalParam.allrpms12_1);
                    File.WriteAllText(wt121Path, wtreeitems);
                }

                string wt141Path = dirPath + "opendata\\t141.json";
                if (!File.Exists(wt141Path))
                {
                    GlobalParam.allrpms14_1.Clear();
                    List<string> t0str = new List<string> { Guid.NewGuid().ToString(), "C2月度成本预测" };
                    List<string> t1str = new List<string> { Guid.NewGuid().ToString(), "C21基础物业" };
                    List<string> t2str = new List<string> { Guid.NewGuid().ToString(), "C22停车场" };
                    List<string> t3str = new List<string> { Guid.NewGuid().ToString(), "C23多种经营" };
                    List<string> t4str = new List<string> { Guid.NewGuid().ToString(), "C24其它业务" };
                    for (int i = 3; i < 45; i++)
                    {
                        t0str.Add(String.Format("={0}2+{0}3+{0}4+{0}5", GlobalParam.ColumnLabelFromIndex(i)));
                        t1str.Add("0");
                        t2str.Add("0");
                        t3str.Add("0");
                        t4str.Add("0");
                    }
                    var tnode = new treeItem_12_1(t0str);
                    var tnode1 = new treeItem_12_1(t1str);
                    var tnode2 = new treeItem_12_1(t2str);
                    var tnode3 = new treeItem_12_1(t3str);
                    var tnode4 = new treeItem_12_1(t4str);

                    GlobalParam.allrpms14_1.Add(tnode);
                    GlobalParam.allrpms14_1.Add(tnode1);
                    GlobalParam.allrpms14_1.Add(tnode2);
                    GlobalParam.allrpms14_1.Add(tnode3);
                    GlobalParam.allrpms14_1.Add(tnode4);

                    string wtreeitems = JsonConvert.SerializeObject(GlobalParam.allrpms14_1);
                    File.WriteAllText(wt141Path, wtreeitems);
                }

                string wt142Path = dirPath + "opendata\\t142.json";
                if (!File.Exists(wt142Path))
                {
                    GlobalParam.allrpms14_2.Clear();
                    List<string> t0str = new List<string> { Guid.NewGuid().ToString(), "C11基础物业" };
                    List<string> t1str = new List<string> { Guid.NewGuid().ToString(), "C111人工成本" };
                    List<string> t2str = new List<string> { Guid.NewGuid().ToString(), "C112管理类费用" };
                    List<string> t3str = new List<string> { Guid.NewGuid().ToString(), "C113业务成本" };
                    List<string> t4str = new List<string> { Guid.NewGuid().ToString(), "C114折旧与摊销" };
                    for (int i = 3; i < 45; i++)
                    {
                        t0str.Add(String.Format("={0}2+{0}3+{0}4+{0}5", GlobalParam.ColumnLabelFromIndex(i)));
                        t1str.Add("0");
                        t2str.Add("0");
                        t3str.Add("0");
                        t4str.Add("0");
                    }
                    var tnode = new treeItem_12_1(t0str);
                    var tnode1 = new treeItem_12_1(t1str);
                    var tnode2 = new treeItem_12_1(t2str);
                    var tnode3 = new treeItem_12_1(t3str);
                    var tnode4 = new treeItem_12_1(t4str);

                    GlobalParam.allrpms14_2.Add(tnode);
                    GlobalParam.allrpms14_2.Add(tnode1);
                    GlobalParam.allrpms14_2.Add(tnode2);
                    GlobalParam.allrpms14_2.Add(tnode3);
                    GlobalParam.allrpms14_2.Add(tnode4);

                    string wtreeitems = JsonConvert.SerializeObject(GlobalParam.allrpms14_2);
                    File.WriteAllText(wt142Path, wtreeitems);
                }

                string wt162Path = dirPath + "opendata\\t162.json";
                if (!File.Exists(wt162Path))
                {
                    GlobalParam.allrpms16_2.Clear();
                    List<string> t0str = new List<string> { Guid.NewGuid().ToString(), "R2月度收入销项税额金额" };
                    List<string> t1str = new List<string> { Guid.NewGuid().ToString(), "R21基础物业" };
                    List<string> t2str = new List<string> { Guid.NewGuid().ToString(), "R22停车场" };
                    List<string> t3str = new List<string> { Guid.NewGuid().ToString(), "R23多种经营" };
                    List<string> t4str = new List<string> { Guid.NewGuid().ToString(), "R24其它业务" };
                    List<string> t20str = new List<string> { Guid.NewGuid().ToString(), "C2月度成本预算进项税金额" };
                    List<string> t21str = new List<string> { Guid.NewGuid().ToString(), "C21基础物业" };
                    List<string> t22str = new List<string> { Guid.NewGuid().ToString(), "C22停车场" };
                    List<string> t23str = new List<string> { Guid.NewGuid().ToString(), "C23多种经营" };
                    List<string> t24str = new List<string> { Guid.NewGuid().ToString(), "C24其它业务" };
                    List<string> t5str = new List<string> { Guid.NewGuid().ToString(), "T221月度增值税" };
                    for (int i = 3; i < 45; i++)
                    {
                        t0str.Add(String.Format("={0}2+{0}3+{0}4+{0}5", GlobalParam.ColumnLabelFromIndex(i)));                       
                        t20str.Add(String.Format("={0}7+{0}8+{0}9+{0}10", GlobalParam.ColumnLabelFromIndex(i)));                        
                        t5str.Add(String.Format("={0}1-{0}6", GlobalParam.ColumnLabelFromIndex(i)));
                        if(i==55)
                        {
                            t1str.Add("");
                            t2str.Add("");
                            t3str.Add("");
                            t4str.Add("");
                            t21str.Add("");
                            t22str.Add("");
                            t23str.Add("");
                            t24str.Add("");
                        }
                        else
                        {
                            t1str.Add("0");
                            t2str.Add("0");
                            t3str.Add("0");
                            t4str.Add("0");
                            t21str.Add("0");
                            t22str.Add("0");
                            t23str.Add("0");
                            t24str.Add("0");
                        }
                    }
                    var tnode = new treeItem_12_1(t0str);
                    var tnode1 = new treeItem_12_1(t1str);
                    var tnode2 = new treeItem_12_1(t2str);
                    var tnode3 = new treeItem_12_1(t3str);
                    var tnode4 = new treeItem_12_1(t4str);
                    var tnode20 = new treeItem_12_1(t20str);
                    var tnode21 = new treeItem_12_1(t21str);
                    var tnode22 = new treeItem_12_1(t22str);
                    var tnode23 = new treeItem_12_1(t23str);
                    var tnode24 = new treeItem_12_1(t24str);
                    var tnode5 = new treeItem_12_1(t5str);

                    GlobalParam.allrpms16_2.Add(tnode);
                    GlobalParam.allrpms16_2.Add(tnode1);
                    GlobalParam.allrpms16_2.Add(tnode2);
                    GlobalParam.allrpms16_2.Add(tnode3);
                    GlobalParam.allrpms16_2.Add(tnode4);
                    GlobalParam.allrpms16_2.Add(tnode20);
                    GlobalParam.allrpms16_2.Add(tnode21);
                    GlobalParam.allrpms16_2.Add(tnode22);
                    GlobalParam.allrpms16_2.Add(tnode23);
                    GlobalParam.allrpms16_2.Add(tnode24);
                    GlobalParam.allrpms16_2.Add(tnode5);

                    string wtreeitems = JsonConvert.SerializeObject(GlobalParam.allrpms16_2);
                    File.WriteAllText(wt162Path, wtreeitems);
                }

                string wt172Path = dirPath + "opendata\\t172.json";
                if (!File.Exists(wt172Path))
                {
                    GlobalParam.allrpms17_2.Clear();
                    List<string> t0str = new List<string> { Guid.NewGuid().ToString(), "R2月度收入预算" };
                    List<string> t1str = new List<string> { Guid.NewGuid().ToString(), "R21基础物业" };
                    List<string> t2str = new List<string> { Guid.NewGuid().ToString(), "R22停车场" };
                    List<string> t3str = new List<string> { Guid.NewGuid().ToString(), "R23多种经营" };
                    List<string> t4str = new List<string> { Guid.NewGuid().ToString(), "R24其它业务" };
                    List<string> t20str = new List<string> { Guid.NewGuid().ToString(), "C2月度成本预算" };
                    List<string> t21str = new List<string> { Guid.NewGuid().ToString(), "C21基础物业" };
                    List<string> t22str = new List<string> { Guid.NewGuid().ToString(), "C22停车场" };
                    List<string> t23str = new List<string> { Guid.NewGuid().ToString(), "C23多种经营" };
                    List<string> t24str = new List<string> { Guid.NewGuid().ToString(), "C24其它业务" };
                    List<string> t5str = new List<string> { Guid.NewGuid().ToString(), "T2年度综合管理费及税金" };
                    List<string> t6str = new List<string> { Guid.NewGuid().ToString(), "T21综合管理费" };
                    List<string> t7str = new List<string> { Guid.NewGuid().ToString(), "T22月度应纳税费" };
                    List<string> t8str = new List<string> { Guid.NewGuid().ToString(), "L2月度利润预算" };
                    List<string> t9str = new List<string> { Guid.NewGuid().ToString(), "月度利润率" };                  
                    for (int i = 3; i < 45; i++)
                    {                        
                        if (i == 31 || i == 44)
                        {
                            t1str.Add("");
                            t2str.Add("");
                            t3str.Add("");
                            t4str.Add("");
                            t21str.Add("");
                            t22str.Add("");
                            t23str.Add("");
                            t24str.Add("");
                            t0str.Add("");
                            t20str.Add("");
                            t5str.Add("");
                            t8str.Add("");
                            t9str.Add("");
                            t6str.Add("");
                            t7str.Add("");
                        }
                        else
                        {
                            t1str.Add("0");
                            t2str.Add("0");
                            t3str.Add("0");
                            t4str.Add("0");
                            t21str.Add("0");
                            t22str.Add("0");
                            t23str.Add("0");
                            t24str.Add("0");
                            t6str.Add("0");
                            t7str.Add("0");
                            t0str.Add(String.Format("={0}2+{0}3+{0}4+{0}5", GlobalParam.ColumnLabelFromIndex(i)));
                            t20str.Add(String.Format("={0}7+{0}8+{0}9+{0}10", GlobalParam.ColumnLabelFromIndex(i)));
                            t5str.Add(String.Format("={0}12+{0}13", GlobalParam.ColumnLabelFromIndex(i)));
                            t8str.Add(String.Format("={0}1-{0}6-{0}11", GlobalParam.ColumnLabelFromIndex(i)));
                            t9str.Add(String.Format("={0}14/{0}1", GlobalParam.ColumnLabelFromIndex(i)));
                        }
                    }
                    var tnode = new treeItem_12_1(t0str);
                    var tnode1 = new treeItem_12_1(t1str);
                    var tnode2 = new treeItem_12_1(t2str);
                    var tnode3 = new treeItem_12_1(t3str);
                    var tnode4 = new treeItem_12_1(t4str);
                    var tnode20 = new treeItem_12_1(t20str);
                    var tnode21 = new treeItem_12_1(t21str);
                    var tnode22 = new treeItem_12_1(t22str);
                    var tnode23 = new treeItem_12_1(t23str);
                    var tnode24 = new treeItem_12_1(t24str);
                    var tnode5 = new treeItem_12_1(t5str);
                    var tnode6 = new treeItem_12_1(t6str);
                    var tnode7 = new treeItem_12_1(t7str);
                    var tnode8 = new treeItem_12_1(t8str);
                    var tnode9 = new treeItem_12_1(t9str);

                    GlobalParam.allrpms17_2.Add(tnode);
                    GlobalParam.allrpms17_2.Add(tnode1);
                    GlobalParam.allrpms17_2.Add(tnode2);
                    GlobalParam.allrpms17_2.Add(tnode3);
                    GlobalParam.allrpms17_2.Add(tnode4);
                    GlobalParam.allrpms17_2.Add(tnode20);
                    GlobalParam.allrpms17_2.Add(tnode21);
                    GlobalParam.allrpms17_2.Add(tnode22);
                    GlobalParam.allrpms17_2.Add(tnode23);
                    GlobalParam.allrpms17_2.Add(tnode24);
                    GlobalParam.allrpms17_2.Add(tnode5);
                    GlobalParam.allrpms17_2.Add(tnode6);
                    GlobalParam.allrpms17_2.Add(tnode7);
                    GlobalParam.allrpms17_2.Add(tnode8);
                    GlobalParam.allrpms17_2.Add(tnode9);

                    string wtreeitems = JsonConvert.SerializeObject(GlobalParam.allrpms17_2);
                    File.WriteAllText(wt172Path, wtreeitems);
                }*/


                GlobalParam.InitAllrpms(GlobalParam.pcinfo.beginDate.ToString(),
                    GlobalParam.pcinfo.endDate.ToString());

            }

            InitLeftTree(pname);
            InitLeftTreeJz("基础信息输入");

        }

        private void initProjectOpenData()
        {
            dirPath = AppDomain.CurrentDomain.BaseDirectory + "udata\\";
            dirPathbk = AppDomain.CurrentDomain.BaseDirectory + "udata\\opendata\\bk";
            dirPathOri = AppDomain.CurrentDomain.BaseDirectory + "udata\\opendata\\oris";

            string propath = dirPath + "opendata\\tes.json";

            var content = System.IO.File.ReadAllText(propath, System.Text.Encoding.UTF8);
            if (!String.IsNullOrEmpty(content))
            {
                //GlobalParam.pcinfo = JsonConvert.DeserializeObject<ProjectInfo>(content);
                GlobalParam.curtpath = AppDomain.CurrentDomain.BaseDirectory + "udata\\";
            }
            // th2
            if (GlobalParam.pcinfo != null)
            {                
                string wt121Path = dirPath + "opendata\\t121.json";
                if (!File.Exists(wt121Path))
                {
                    GlobalParam.allrpms12_1.Clear();
                    List<string> t0str = new List<string> { Guid.NewGuid().ToString(), "R2年度收入预算" };
                    List<string> t1str = new List<string> { Guid.NewGuid().ToString(), "R21基础物业" };
                    List<string> t2str = new List<string> { Guid.NewGuid().ToString(), "R22停车场" };
                    List<string> t3str = new List<string> { Guid.NewGuid().ToString(), "R23多种经营" };
                    List<string> t4str = new List<string> { Guid.NewGuid().ToString(), "R24其它业务" };
                    for (int i = 3; i < 45; i++)
                    {
                        t0str.Add(String.Format("={0}2+{0}3+{0}4+{0}5", GlobalParam.ColumnLabelFromIndex(i)));
                        t1str.Add("0");
                        t2str.Add("0");
                        t3str.Add("0");
                        t4str.Add("0");
                    }
                    var tnode = new treeItem_12_1(t0str);
                    var tnode1 = new treeItem_12_1(t1str);
                    var tnode2 = new treeItem_12_1(t2str);
                    var tnode3 = new treeItem_12_1(t3str);
                    var tnode4 = new treeItem_12_1(t4str);

                    GlobalParam.allrpms12_1.Add(tnode);
                    GlobalParam.allrpms12_1.Add(tnode1);
                    GlobalParam.allrpms12_1.Add(tnode2);
                    GlobalParam.allrpms12_1.Add(tnode3);
                    GlobalParam.allrpms12_1.Add(tnode4);

                    string wtreeitems = JsonConvert.SerializeObject(GlobalParam.allrpms12_1);
                    File.WriteAllText(wt121Path, wtreeitems);
                }

                string wt141Path = dirPath + "opendata\\t141.json";
                if (!File.Exists(wt141Path))
                {
                    GlobalParam.allrpms14_1.Clear();
                    List<string> t0str = new List<string> { Guid.NewGuid().ToString(), "C2月度成本预测" };
                    List<string> t1str = new List<string> { Guid.NewGuid().ToString(), "C21基础物业" };
                    List<string> t2str = new List<string> { Guid.NewGuid().ToString(), "C22停车场" };
                    List<string> t3str = new List<string> { Guid.NewGuid().ToString(), "C23多种经营" };
                    List<string> t4str = new List<string> { Guid.NewGuid().ToString(), "C24其它业务" };
                    for (int i = 3; i < 45; i++)
                    {
                        t0str.Add(String.Format("={0}2+{0}3+{0}4+{0}5", GlobalParam.ColumnLabelFromIndex(i)));
                        t1str.Add("0");
                        t2str.Add("0");
                        t3str.Add("0");
                        t4str.Add("0");
                    }
                    var tnode = new treeItem_12_1(t0str);
                    var tnode1 = new treeItem_12_1(t1str);
                    var tnode2 = new treeItem_12_1(t2str);
                    var tnode3 = new treeItem_12_1(t3str);
                    var tnode4 = new treeItem_12_1(t4str);

                    GlobalParam.allrpms14_1.Add(tnode);
                    GlobalParam.allrpms14_1.Add(tnode1);
                    GlobalParam.allrpms14_1.Add(tnode2);
                    GlobalParam.allrpms14_1.Add(tnode3);
                    GlobalParam.allrpms14_1.Add(tnode4);

                    string wtreeitems = JsonConvert.SerializeObject(GlobalParam.allrpms14_1);
                    File.WriteAllText(wt141Path, wtreeitems);
                }

                string wt142Path = dirPath + "opendata\\t142.json";
                if (!File.Exists(wt142Path))
                {
                    GlobalParam.allrpms14_2.Clear();
                    List<string> t0str = new List<string> { Guid.NewGuid().ToString(), "C11基础物业" };
                    List<string> t1str = new List<string> { Guid.NewGuid().ToString(), "C111人工成本" };
                    List<string> t2str = new List<string> { Guid.NewGuid().ToString(), "C112管理类费用" };
                    List<string> t3str = new List<string> { Guid.NewGuid().ToString(), "C113业务成本" };
                    List<string> t4str = new List<string> { Guid.NewGuid().ToString(), "C114折旧与摊销" };
                    for (int i = 3; i < 45; i++)
                    {
                        t0str.Add(String.Format("={0}2+{0}3+{0}4+{0}5", GlobalParam.ColumnLabelFromIndex(i)));
                        t1str.Add("0");
                        t2str.Add("0");
                        t3str.Add("0");
                        t4str.Add("0");
                    }
                    var tnode = new treeItem_12_1(t0str);
                    var tnode1 = new treeItem_12_1(t1str);
                    var tnode2 = new treeItem_12_1(t2str);
                    var tnode3 = new treeItem_12_1(t3str);
                    var tnode4 = new treeItem_12_1(t4str);

                    GlobalParam.allrpms14_2.Add(tnode);
                    GlobalParam.allrpms14_2.Add(tnode1);
                    GlobalParam.allrpms14_2.Add(tnode2);
                    GlobalParam.allrpms14_2.Add(tnode3);
                    GlobalParam.allrpms14_2.Add(tnode4);

                    string wtreeitems = JsonConvert.SerializeObject(GlobalParam.allrpms14_2);
                    File.WriteAllText(wt142Path, wtreeitems);
                }

                string wt162Path = dirPath + "opendata\\t162.json";
                if (!File.Exists(wt162Path))
                {
                    GlobalParam.allrpms16_2.Clear();
                    List<string> t0str = new List<string> { Guid.NewGuid().ToString(), "R2月度收入销项税额金额" };
                    List<string> t1str = new List<string> { Guid.NewGuid().ToString(), "R21基础物业" };
                    List<string> t2str = new List<string> { Guid.NewGuid().ToString(), "R22停车场" };
                    List<string> t3str = new List<string> { Guid.NewGuid().ToString(), "R23多种经营" };
                    List<string> t4str = new List<string> { Guid.NewGuid().ToString(), "R24其它业务" };
                    List<string> t20str = new List<string> { Guid.NewGuid().ToString(), "C2月度成本预算进项税金额" };
                    List<string> t21str = new List<string> { Guid.NewGuid().ToString(), "C21基础物业" };
                    List<string> t22str = new List<string> { Guid.NewGuid().ToString(), "C22停车场" };
                    List<string> t23str = new List<string> { Guid.NewGuid().ToString(), "C23多种经营" };
                    List<string> t24str = new List<string> { Guid.NewGuid().ToString(), "C24其它业务" };
                    List<string> t5str = new List<string> { Guid.NewGuid().ToString(), "T221月度增值税" };
                    for (int i = 3; i < 45; i++)
                    {
                        t0str.Add(String.Format("={0}2+{0}3+{0}4+{0}5", GlobalParam.ColumnLabelFromIndex(i)));
                        t20str.Add(String.Format("={0}7+{0}8+{0}9+{0}10", GlobalParam.ColumnLabelFromIndex(i)));
                        t5str.Add(String.Format("={0}1-{0}6", GlobalParam.ColumnLabelFromIndex(i)));
                        if (i == 55)
                        {
                            t1str.Add("");
                            t2str.Add("");
                            t3str.Add("");
                            t4str.Add("");
                            t21str.Add("");
                            t22str.Add("");
                            t23str.Add("");
                            t24str.Add("");
                        }
                        else
                        {
                            t1str.Add("0");
                            t2str.Add("0");
                            t3str.Add("0");
                            t4str.Add("0");
                            t21str.Add("0");
                            t22str.Add("0");
                            t23str.Add("0");
                            t24str.Add("0");
                        }
                    }
                    var tnode = new treeItem_12_1(t0str);
                    var tnode1 = new treeItem_12_1(t1str);
                    var tnode2 = new treeItem_12_1(t2str);
                    var tnode3 = new treeItem_12_1(t3str);
                    var tnode4 = new treeItem_12_1(t4str);
                    var tnode20 = new treeItem_12_1(t20str);
                    var tnode21 = new treeItem_12_1(t21str);
                    var tnode22 = new treeItem_12_1(t22str);
                    var tnode23 = new treeItem_12_1(t23str);
                    var tnode24 = new treeItem_12_1(t24str);
                    var tnode5 = new treeItem_12_1(t5str);

                    GlobalParam.allrpms16_2.Add(tnode);
                    GlobalParam.allrpms16_2.Add(tnode1);
                    GlobalParam.allrpms16_2.Add(tnode2);
                    GlobalParam.allrpms16_2.Add(tnode3);
                    GlobalParam.allrpms16_2.Add(tnode4);
                    GlobalParam.allrpms16_2.Add(tnode20);
                    GlobalParam.allrpms16_2.Add(tnode21);
                    GlobalParam.allrpms16_2.Add(tnode22);
                    GlobalParam.allrpms16_2.Add(tnode23);
                    GlobalParam.allrpms16_2.Add(tnode24);
                    GlobalParam.allrpms16_2.Add(tnode5);

                    string wtreeitems = JsonConvert.SerializeObject(GlobalParam.allrpms16_2);
                    File.WriteAllText(wt162Path, wtreeitems);
                }

                string wt172Path = dirPath + "opendata\\t172.json";
                if (!File.Exists(wt172Path))
                {
                    GlobalParam.allrpms17_2.Clear();
                    List<string> t0str = new List<string> { Guid.NewGuid().ToString(), "R2月度收入预算" };
                    List<string> t1str = new List<string> { Guid.NewGuid().ToString(), "R21基础物业" };
                    List<string> t2str = new List<string> { Guid.NewGuid().ToString(), "R22停车场" };
                    List<string> t3str = new List<string> { Guid.NewGuid().ToString(), "R23多种经营" };
                    List<string> t4str = new List<string> { Guid.NewGuid().ToString(), "R24其它业务" };
                    List<string> t20str = new List<string> { Guid.NewGuid().ToString(), "C2月度成本预算" };
                    List<string> t21str = new List<string> { Guid.NewGuid().ToString(), "C21基础物业" };
                    List<string> t22str = new List<string> { Guid.NewGuid().ToString(), "C22停车场" };
                    List<string> t23str = new List<string> { Guid.NewGuid().ToString(), "C23多种经营" };
                    List<string> t24str = new List<string> { Guid.NewGuid().ToString(), "C24其它业务" };
                    List<string> t5str = new List<string> { Guid.NewGuid().ToString(), "T2年度综合管理费及税金" };
                    List<string> t6str = new List<string> { Guid.NewGuid().ToString(), "T21综合管理费" };
                    List<string> t7str = new List<string> { Guid.NewGuid().ToString(), "T22月度应纳税费" };
                    List<string> t8str = new List<string> { Guid.NewGuid().ToString(), "L2月度利润预算" };
                    List<string> t9str = new List<string> { Guid.NewGuid().ToString(), "月度利润率" };
                    for (int i = 3; i < 45; i++)
                    {
                        if (i == 31 || i == 44)
                        {
                            t1str.Add("");
                            t2str.Add("");
                            t3str.Add("");
                            t4str.Add("");
                            t21str.Add("");
                            t22str.Add("");
                            t23str.Add("");
                            t24str.Add("");
                            t0str.Add("");
                            t20str.Add("");
                            t5str.Add("");
                            t8str.Add("");
                            t9str.Add("");
                            t6str.Add("");
                            t7str.Add("");
                        }
                        else
                        {
                            t1str.Add("0");
                            t2str.Add("0");
                            t3str.Add("0");
                            t4str.Add("0");
                            t21str.Add("0");
                            t22str.Add("0");
                            t23str.Add("0");
                            t24str.Add("0");
                            t6str.Add("0");
                            t7str.Add("0");
                            t0str.Add(String.Format("={0}2+{0}3+{0}4+{0}5", GlobalParam.ColumnLabelFromIndex(i)));
                            t20str.Add(String.Format("={0}7+{0}8+{0}9+{0}10", GlobalParam.ColumnLabelFromIndex(i)));
                            t5str.Add(String.Format("={0}12+{0}13", GlobalParam.ColumnLabelFromIndex(i)));
                            t8str.Add(String.Format("={0}1-{0}6-{0}11", GlobalParam.ColumnLabelFromIndex(i)));
                            t9str.Add(String.Format("={0}14/{0}1", GlobalParam.ColumnLabelFromIndex(i)));
                        }
                    }
                    var tnode = new treeItem_12_1(t0str);
                    var tnode1 = new treeItem_12_1(t1str);
                    var tnode2 = new treeItem_12_1(t2str);
                    var tnode3 = new treeItem_12_1(t3str);
                    var tnode4 = new treeItem_12_1(t4str);
                    var tnode20 = new treeItem_12_1(t20str);
                    var tnode21 = new treeItem_12_1(t21str);
                    var tnode22 = new treeItem_12_1(t22str);
                    var tnode23 = new treeItem_12_1(t23str);
                    var tnode24 = new treeItem_12_1(t24str);
                    var tnode5 = new treeItem_12_1(t5str);
                    var tnode6 = new treeItem_12_1(t6str);
                    var tnode7 = new treeItem_12_1(t7str);
                    var tnode8 = new treeItem_12_1(t8str);
                    var tnode9 = new treeItem_12_1(t9str);

                    GlobalParam.allrpms17_2.Add(tnode);
                    GlobalParam.allrpms17_2.Add(tnode1);
                    GlobalParam.allrpms17_2.Add(tnode2);
                    GlobalParam.allrpms17_2.Add(tnode3);
                    GlobalParam.allrpms17_2.Add(tnode4);
                    GlobalParam.allrpms17_2.Add(tnode20);
                    GlobalParam.allrpms17_2.Add(tnode21);
                    GlobalParam.allrpms17_2.Add(tnode22);
                    GlobalParam.allrpms17_2.Add(tnode23);
                    GlobalParam.allrpms17_2.Add(tnode24);
                    GlobalParam.allrpms17_2.Add(tnode5);
                    GlobalParam.allrpms17_2.Add(tnode6);
                    GlobalParam.allrpms17_2.Add(tnode7);
                    GlobalParam.allrpms17_2.Add(tnode8);
                    GlobalParam.allrpms17_2.Add(tnode9);

                    string wtreeitems = JsonConvert.SerializeObject(GlobalParam.allrpms17_2);
                    File.WriteAllText(wt172Path, wtreeitems);
                }


                /*GlobalParam.InitOpenAllrpms(GlobalParam.pcinfo.beginDate.ToString(),
                    GlobalParam.pcinfo.endDate.ToString());*/

            }
            pname = "预算模型";
            InitLeftOpenTree(pname);
            InitLeftTreeJz("基础信息输入");
        }

        private void c1TreeView1_MouseClick(object sender, MouseEventArgs e)
        {
            try
            {
                if (c1TreeView1.GetFocusedNode() != null)
                {
                    var value = c1TreeView1.GetFocusedNode().GetValue() as treeItem;
                    SelectNode = value;
                    if (value != null)
                    {
                        ShowForm(value.Id);
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }

        private void c1TreeView2_MouseClick(object sender, MouseEventArgs e)
        {
            try
            {
                if (c1TreeView2.GetFocusedNode() != null)
                {
                    var value = c1TreeView2.GetFocusedNode().GetValue() as treeItem;
                    SelectNode = value;
                    if (value != null)
                    {
                        ShowForm(value.Id);
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }
        /// <summary>
        /// 导航
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void rbAcceptCustomer_Click(object sender, EventArgs e)
        {
            isClosepanel = !isClosepanel;
            if (isClosepanel)
            {
                c1SplitterPanel1.SizeRatio = 0;
                c1SplitterPanel2.SizeRatio = 100;
            }
            else
            {
                c1SplitterPanel1.SizeRatio = 18;
               // c1SplitterPanel2.SizeRatio = 100;
            }
        }
        /// <summary>
        /// 新建项目
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void rbtnNewPro_Click(object sender, EventArgs e)
        {
            FormPro fpf = new FormPro();
            if (fpf.ShowDialog() == DialogResult.OK)
            {
                ProjectSwichReset();
                
                //1111111
                {
                   // Directory.CreateDirectory(GlobalParam.pcinfo.placpath + "\\udata\\");

                    this.Text = @"物业精算大师 V1.0.240930  " + "(" + GlobalParam.pcinfo.placpath + "\\"
                        + GlobalParam.pcinfo.pname + ".wy )";
                    //string dirPath2 = GlobalParam.pcinfo.udatapath;
					string dirPath2 = GlobalParam.datapath + "\\wyjsds\\"+GlobalParam.pcinfo.pname+"\\";
                    if (!Directory.Exists(dirPath2))
                    {
                        Directory.CreateDirectory(dirPath2);
                    }

                    

                    //预算阶段
                    if (GlobalParam.pcinfo.editTypetext.Contains("预算阶段"))
                    {
                        initProjectOpenData();
                        dirPath2 = dirPath2 + "opendata\\";
                        if (!Directory.Exists(dirPath2))
                        {
                            Directory.CreateDirectory(dirPath2);
                        }

                        GlobalParam.curtpathopen = GlobalParam.pcinfo.placpath;
                        GlobalParam.curtdsfilename = GlobalParam.pcinfo.pname;

                        rbtnNewOpenBudget(dirPath2);
                        return;
                    }

                    initProjectData();

                    string[] fs = Directory.GetFiles(dirPathOri);
                    foreach (var f in fs)
                    {
                        File.Copy(f, dirPath2 + Path.GetFileName(f), true);
                    }

                    string t2Path = dirPath2 + "\\t2.json";
                    string content = System.IO.File.ReadAllText(t2Path, System.Text.Encoding.UTF8);

                    if (!String.IsNullOrEmpty(content))
                    {
                        treeItem_1_2 tree12 = JsonConvert.DeserializeObject<treeItem_1_2>(content);
                        tree12.Caption9 = GlobalParam.pcinfo.beginDate.ToString();
                        tree12.Caption10 = GlobalParam.pcinfo.endDate.ToString();

                        string treeitems12 = JsonConvert.SerializeObject(tree12);
                        File.WriteAllText(t2Path, treeitems12);
                    }

                    // 3
                    string t3Path = dirPath2 + "\\t3.json";
                    content = System.IO.File.ReadAllText(t3Path, System.Text.Encoding.UTF8);

                    if (!String.IsNullOrEmpty(content))
                    {
                        treeItem_1_3 tree13 = JsonConvert.DeserializeObject<treeItem_1_3>(content);
                        tree13.Caption9 = GlobalParam.pcinfo.beginDate.ToString();
                        tree13.Caption10 = GlobalParam.pcinfo.endDate.ToString();

                        string treeitems13 = JsonConvert.SerializeObject(tree13);
                        File.WriteAllText(t3Path, treeitems13);
                    }

                    // 4
                    string t4Path = dirPath2 + "\\t4.json";
                    content = System.IO.File.ReadAllText(t4Path, System.Text.Encoding.UTF8);

                    if (!String.IsNullOrEmpty(content))
                    {
                        treeItem_1_4 tree14 = JsonConvert.DeserializeObject<treeItem_1_4>(content);
                        tree14.Caption9 = GlobalParam.pcinfo.beginDate.ToString();
                        tree14.Caption10 = GlobalParam.pcinfo.endDate.ToString();

                        string treeitems14 = JsonConvert.SerializeObject(tree14);
                        File.WriteAllText(t4Path, treeitems14);
                    }

                    // 5
                    string t5Path = dirPath2 + "\\t5.json";
                    content = System.IO.File.ReadAllText(t5Path, System.Text.Encoding.UTF8);

                    if (!String.IsNullOrEmpty(content))
                    {
                        treeItem_1_5 tree15 = JsonConvert.DeserializeObject<treeItem_1_5>(content);
                        tree15.Caption9 = GlobalParam.pcinfo.beginDate.ToString();
                        tree15.Caption10 = GlobalParam.pcinfo.endDate.ToString();

                        string treeitems15 = JsonConvert.SerializeObject(tree15);
                        File.WriteAllText(t5Path, treeitems15);
                    }

                    // tc3 -- tc9
                    string tc3path = dirPath2 + "\\tc3.json";
                    string tc4path = dirPath2 + "\\tc4.json";
                    string tc5path = dirPath2 + "\\tc5.json";
                    string tc6path = dirPath2 + "\\tc6.json";
                    string tc7path = dirPath2 + "\\tc7.json";
                    string tc8path = dirPath2 + "\\tc8.json";
                    string tc9path = dirPath2 + "\\tc9.json";

                    content = System.IO.File.ReadAllText(tc3path, System.Text.Encoding.UTF8);
                    if (!String.IsNullOrEmpty(content))
                    {
                        treeItem_3_3 tree33 = JsonConvert.DeserializeObject<treeItem_3_3>(content);
                        tree33.Caption9 = GlobalParam.pcinfo.beginDate.ToString();
                        tree33.Caption10 = GlobalParam.pcinfo.endDate.ToString();

                        string treeitems33 = JsonConvert.SerializeObject(tree33);
                        File.WriteAllText(tc3path, treeitems33);
                    }
                    content = System.IO.File.ReadAllText(tc4path, System.Text.Encoding.UTF8);
                    if (!String.IsNullOrEmpty(content))
                    {
                        treeItem_3_4 tree34 = JsonConvert.DeserializeObject<treeItem_3_4>(content);
                        tree34.Caption9 = GlobalParam.pcinfo.beginDate.ToString();
                        tree34.Caption10 = GlobalParam.pcinfo.endDate.ToString();

                        string treeitems34 = JsonConvert.SerializeObject(tree34);
                        File.WriteAllText(tc4path, treeitems34);
                    }
                    content = System.IO.File.ReadAllText(tc5path, System.Text.Encoding.UTF8);
                    if (!String.IsNullOrEmpty(content))
                    {
                        treeItem_3_5 tree35 = JsonConvert.DeserializeObject<treeItem_3_5>(content);
                        tree35.Caption9 = GlobalParam.pcinfo.beginDate.ToString();
                        tree35.Caption10 = GlobalParam.pcinfo.endDate.ToString();

                        string treeitems35 = JsonConvert.SerializeObject(tree35);
                        File.WriteAllText(tc5path, treeitems35);
                    }
                    content = System.IO.File.ReadAllText(tc6path, System.Text.Encoding.UTF8);
                    if (!String.IsNullOrEmpty(content))
                    {
                        treeItem_3_6 tree36 = JsonConvert.DeserializeObject<treeItem_3_6>(content);
                        tree36.Caption9 = GlobalParam.pcinfo.beginDate.ToString();
                        tree36.Caption10 = GlobalParam.pcinfo.endDate.ToString();

                        string treeitems36 = JsonConvert.SerializeObject(tree36);
                        File.WriteAllText(tc6path, treeitems36);
                    }
                    content = System.IO.File.ReadAllText(tc7path, System.Text.Encoding.UTF8);
                    if (!String.IsNullOrEmpty(content))
                    {
                        treeItem_3_7 tree37 = JsonConvert.DeserializeObject<treeItem_3_7>(content);
                        tree37.Caption9 = GlobalParam.pcinfo.beginDate.ToString();
                        tree37.Caption10 = GlobalParam.pcinfo.endDate.ToString();

                        string treeitems37 = JsonConvert.SerializeObject(tree37);
                        File.WriteAllText(tc7path, treeitems37);
                    }
                    content = System.IO.File.ReadAllText(tc8path, System.Text.Encoding.UTF8);
                    if (!String.IsNullOrEmpty(content))
                    {
                        treeItem_3_8 tree38 = JsonConvert.DeserializeObject<treeItem_3_8>(content);
                        tree38.Caption9 = GlobalParam.pcinfo.beginDate.ToString();
                        tree38.Caption10 = GlobalParam.pcinfo.endDate.ToString();

                        string treeitems38 = JsonConvert.SerializeObject(tree38);
                        File.WriteAllText(tc8path, treeitems38);
                    }
                    content = System.IO.File.ReadAllText(tc9path, System.Text.Encoding.UTF8);
                    if (!String.IsNullOrEmpty(content))
                    {
                        treeItem_3_9 tree39 = JsonConvert.DeserializeObject<treeItem_3_9>(content);
                        tree39.Caption9 = GlobalParam.pcinfo.beginDate.ToString();
                        tree39.Caption10 = GlobalParam.pcinfo.endDate.ToString();

                        string treeitems39 = JsonConvert.SerializeObject(tree39);
                        File.WriteAllText(tc9path, treeitems39);
                    }
                }
                //chusihua 
                if (GlobalParam.pcinfo != null)
                {
                    string dirPath2 = GlobalParam.pcinfo.udatapath;
                    string th2Path = dirPath2 + "\\th2.json";
                    string wt1Path = dirPath2 + "\\t11.json";
                    string t1Pathtc11 = dirPath2 + "\\tc11.json";
                    string t1Pathtc22 = dirPath2 + "\\tc22.json";
                    GlobalParam.allrpms5_2.Clear();

                    var yearsall = MsgHelper.GetYearsd(GlobalParam.pcinfo.beginDate, GlobalParam.pcinfo.endDate);
                    if (!File.Exists(th2Path))
                    {
                        int idindex = 1;
                        var tnode521 = new treeItem_5_2(1, "汇总", idindex + "", "subroot", GlobalParam.defaultIds[61], "1",
                            "项目总目标", "0", "0", "0", "0",
                            "0", "0", "0", "0", "0", "0");
                        idindex++;
                        GlobalParam.allrpms5_2.Add(tnode521);
                        for (int i = 0; i < yearsall.Count; i++)
                        {
                            var cnode = GlobalParam.GerKuai52ex(idindex, yearsall[i]);
                            idindex += 5;
                            GlobalParam.allrpms5_2.AddRange(cnode);
                        }

                        string treeth2 = JsonConvert.SerializeObject(GlobalParam.allrpms5_2);
                        File.WriteAllText(th2Path, treeth2);
                    }
                    else
                    {
                        var content2 = System.IO.File.ReadAllText(th2Path, System.Text.Encoding.UTF8);
                        if (!String.IsNullOrEmpty(content2))
                        {
                            GlobalParam.allrpms5_2 = JsonConvert.DeserializeObject<List<treeItem_5_2>>(content2);
                        }
                    }

                    // t11
                    if (!File.Exists(wt1Path))
                    {
                        GlobalParam.allrpms2_1.Clear();
                        string sum1 = "=";
                        string sum2 = "=";
                        string sum3 = "=";
                        string sum4 = "=";
                        for (int i = 0; i < yearsall.Count; i++)
                        {
                            treeItem_2_1 t21 = new treeItem_2_1(Guid.NewGuid().ToString(), yearsall[i], "0", "0", "0", "0",
                                String.Format("=C{0}+D{1}+E{2}+F{3}", i + 1, i + 1, i + 1, i + 1));
                            GlobalParam.allrpms2_1.Add(t21);
                            sum1 += "C" + (i + 1) + "+";
                            sum2 += "D" + (i + 1) + "+";
                            sum3 += "E" + (i + 1) + "+";
                            sum4 += "F" + (i + 1) + "+";
                        }
                        treeItem_2_1 thj = new treeItem_2_1(Guid.NewGuid().ToString(), "合计", sum1.TrimEnd('+'),
                            sum2.TrimEnd('+'),
                            sum3.TrimEnd('+'), sum4.TrimEnd('+'), "0");
                        GlobalParam.allrpms2_1.Add(thj);
                        string wtreeitems = JsonConvert.SerializeObject(GlobalParam.allrpms2_1);
                        File.WriteAllText(wt1Path, wtreeitems);
                    }
                    else
                    {
                        //to do
                    }
                    // tc11
                    if (!File.Exists(t1Pathtc11))
                    {
                        GlobalParam.allrpms4_1.Clear();
                        string sum1 = "=";
                        string sum2 = "=";
                        string sum3 = "=";
                        string sum4 = "=";
                        for (int i = 0; i < yearsall.Count; i++)
                        {
                            treeItem_4_1 t41 = new treeItem_4_1(Guid.NewGuid().ToString(), yearsall[i], "0", "0", "0", "0",
                                String.Format("=C{0}+D{1}+E{2}+F{3}", i + 1, i + 1, i + 1, i + 1));
                            GlobalParam.allrpms4_1.Add(t41);
                            sum1 += "C" + (i + 1) + "+";
                            sum2 += "D" + (i + 1) + "+";
                            sum3 += "E" + (i + 1) + "+";
                            sum4 += "F" + (i + 1) + "+";
                        }
                        treeItem_4_1 thj = new treeItem_4_1(Guid.NewGuid().ToString(), "合计", sum1.TrimEnd('+'),
                            sum2.TrimEnd('+'),
                            sum3.TrimEnd('+'), sum4.TrimEnd('+'), "0");
                        GlobalParam.allrpms4_1.Add(thj);

                        string treeitemstc11 = JsonConvert.SerializeObject(GlobalParam.allrpms4_1);
                        File.WriteAllText(t1Pathtc11, treeitemstc11);
                    }
                    else
                    {
                        // to do
                    }


                    // tc22
                    if (!File.Exists(t1Pathtc22))
                    {
                        GlobalParam.allrpms4_2.Clear();
                        string sum1 = "=";
                        string sum2 = "=";
                        string sum3 = "=";
                        string sum4 = "=";
                        for (int i = 0; i < yearsall.Count; i++)
                        {
                            treeItem_4_2 t42 = new treeItem_4_2(Guid.NewGuid().ToString(), yearsall[i], "0", "0", "0", "0",
                                String.Format("=C{0}+D{1}+E{2}+F{3}", i + 1, i + 1, i + 1, i + 1));
                            GlobalParam.allrpms4_2.Add(t42);
                            sum1 += "C" + (i + 1) + "+";
                            sum2 += "D" + (i + 1) + "+";
                            sum3 += "E" + (i + 1) + "+";
                            sum4 += "F" + (i + 1) + "+";
                        }
                        treeItem_4_2 thj42 = new treeItem_4_2(Guid.NewGuid().ToString(), "合计", sum1.TrimEnd('+'),
                            sum2.TrimEnd('+'),
                            sum3.TrimEnd('+'), sum4.TrimEnd('+'), "0");
                        GlobalParam.allrpms4_2.Add(thj42);

                        string treeitemstc22 = JsonConvert.SerializeObject(GlobalParam.allrpms4_2);
                        File.WriteAllText(t1Pathtc22, treeitemstc22);
                    }


                    GlobalParam.InitAllrpms(GlobalParam.pcinfo.beginDate.ToString(),
                        GlobalParam.pcinfo.endDate.ToString());

                    //压缩文件
                    CreateZip(GlobalParam.pcinfo.placpath, GlobalParam.pcinfo.pname);
                    GlobalParam.curtpath = GlobalParam.pcinfo.udatapath;
                }


            }
        }
        #region digui
        private void GetXMLData12(treeItem_1_2 node, string btime, string endtime)
        {
            List<treeItem_1_2> cnodes = node.GetChidchrens(node.id);
            node.Caption9 = btime;
            node.Caption10 = endtime;
            if (cnodes.Count > 0)
            {
                // recurse to get children
                foreach (treeItem_1_2 child in node.GetChidchrens(node.id))
                {
                    GetXMLData12(child, btime, endtime);
                }
            }
        }

        private void GetXMLData13(treeItem_1_3 node, string btime, string endtime)
        {
            List<treeItem_1_3> cnodes = node.GetChidchrens(node.id);
            node.Caption9 = btime;
            node.Caption10 = endtime;
            if (cnodes.Count > 0)
            {
                // recurse to get children
                foreach (treeItem_1_3 child in node.GetChidchrens(node.id))
                {
                    GetXMLData13(child, btime, endtime);
                }
            }
        }

        private void GetXMLData14(treeItem_1_4 node, string btime, string endtime)
        {
            List<treeItem_1_4> cnodes = node.GetChidchrens(node.id);
            node.Caption9 = btime;
            node.Caption10 = endtime;
            if (cnodes.Count > 0)
            {
                // recurse to get children
                foreach (treeItem_1_4 child in node.GetChidchrens(node.id))
                {
                    GetXMLData14(child, btime, endtime);
                }
            }
        }

        private void GetXMLData15(treeItem_1_5 node, string btime, string endtime)
        {
            List<treeItem_1_5> cnodes = node.GetChidchrens(node.id);
            node.Caption9 = btime;
            node.Caption10 = endtime;
            if (cnodes.Count > 0)
            {
                // recurse to get children
                foreach (treeItem_1_5 child in node.GetChidchrens(node.id))
                {
                    GetXMLData15(child, btime, endtime);
                }
            }
        }


        private void GetXMLData33(treeItem_3_3 node, string btime, string endtime)
        {
            List<treeItem_3_3> cnodes = node.GetChidchrens(node.id);
            node.Caption9 = btime;
            node.Caption10 = endtime;
            if (cnodes.Count > 0)
            {
                // recurse to get children
                foreach (treeItem_3_3 child in node.GetChidchrens(node.id))
                {
                    GetXMLData33(child, btime, endtime);
                }
            }
        }

        private void GetXMLData34(treeItem_3_4 node, string btime, string endtime)
        {
            List<treeItem_3_4> cnodes = node.GetChidchrens(node.id);
            node.Caption9 = btime;
            node.Caption10 = endtime;
            if (cnodes.Count > 0)
            {
                // recurse to get children
                foreach (treeItem_3_4 child in node.GetChidchrens(node.id))
                {
                    GetXMLData34(child, btime, endtime);
                }
            }
        }

        private void GetXMLData35(treeItem_3_5 node, string btime, string endtime)
        {
            List<treeItem_3_5> cnodes = node.GetChidchrens(node.id);
            node.Caption9 = btime;
            node.Caption10 = endtime;
            if (cnodes.Count > 0)
            {
                // recurse to get children
                foreach (treeItem_3_5 child in node.GetChidchrens(node.id))
                {
                    GetXMLData35(child, btime, endtime);
                }
            }
        }

        private void GetXMLData36(treeItem_3_6 node, string btime, string endtime)
        {
            List<treeItem_3_6> cnodes = node.GetChidchrens(node.id);
            node.Caption9 = btime;
            node.Caption10 = endtime;
            if (cnodes.Count > 0)
            {
                // recurse to get children
                foreach (treeItem_3_6 child in node.GetChidchrens(node.id))
                {
                    GetXMLData36(child, btime, endtime);
                }
            }
        }


        private void GetXMLData37(treeItem_3_7 node, string btime, string endtime)
        {
            List<treeItem_3_7> cnodes = node.GetChidchrens(node.id);
            node.Caption9 = btime;
            node.Caption10 = endtime;
            if (cnodes.Count > 0)
            {
                // recurse to get children
                foreach (treeItem_3_7 child in node.GetChidchrens(node.id))
                {
                    GetXMLData37(child, btime, endtime);
                }
            }
        }


        private void GetXMLData38(treeItem_3_8 node, string btime, string endtime)
        {
            List<treeItem_3_8> cnodes = node.GetChidchrens(node.id);
            node.Caption9 = btime;
            node.Caption10 = endtime;
            if (cnodes.Count > 0)
            {
                // recurse to get children
                foreach (treeItem_3_8 child in node.GetChidchrens(node.id))
                {
                    GetXMLData38(child, btime, endtime);
                }
            }
        }

        private void GetXMLData39(treeItem_3_9 node, string btime, string endtime)
        {
            List<treeItem_3_9> cnodes = node.GetChidchrens(node.id);
            node.Caption9 = btime;
            node.Caption10 = endtime;
            if (cnodes.Count > 0)
            {
                // recurse to get children
                foreach (treeItem_3_9 child in node.GetChidchrens(node.id))
                {
                    GetXMLData39(child, btime, endtime);
                }
            }
        }


        #endregion
       
        /// <summary>
        /// 预算阶段
        /// </summary>
        /// <param name="dirPath"></param>
        private void rbtnNewOpenBudget(string dirPath)
        {
            dirPathOri = AppDomain.CurrentDomain.BaseDirectory + "udata\\opendata\\oris";
            string[] fs = Directory.GetFiles(dirPathOri);
            foreach (var f in fs)
            {
                File.Copy(f, dirPath + Path.GetFileName(f), true);
            }

            GlobalParam.InitOpenAllrpms(GlobalParam.pcinfo.beginDate.ToString(),
                        GlobalParam.pcinfo.endDate.ToString());

            //压缩文件
            CreateZip(GlobalParam.pcinfo.placpath, GlobalParam.pcinfo.pname);
            GlobalParam.curtpath = GlobalParam.pcinfo.udatapath;
        }

        /// <summary>
        /// 打开
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void rbtnOpen_Click(object sender, EventArgs e)
        {

            //int ret;
            //ret = ytsoftkey.CheckKeyByReadEprom();

            //if (ret != 0)
            //{
            //    MessageBox.Show("未找到加密锁，该功能无法使用", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    return;
            //}
						

            DateTime oldbegintime = new DateTime(1900,1,1);
            DateTime oldendtime = new DateTime(1900,1,1);
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Multiselect = false;//该值确定是否可以选择多个文件
            dialog.Title = @"请选择文件夹";
            dialog.Filter = @"所有文件(*.wy)|*.wy";
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                ProjectSwichReset();

                string dsfile = dialog.FileName;
                GlobalParam.curtpathopen = Path.GetDirectoryName(dsfile);
                GlobalParam.curtdsfilename = Path.GetFileNameWithoutExtension(dsfile);
                //string spath = Path.GetDirectoryName(dsfile) + "\\" + Path.GetFileNameWithoutExtension(dsfile);
                string starpath = GlobalParam.datapath + "\\wyjsds\\";
				string spath= GlobalParam.datapath + "\\wyjsds\\" + Path.GetFileNameWithoutExtension(dsfile);
                if (Directory.Exists(spath))
                {
                    Directory.Delete(spath, true);
                }

                //UnZip(dsfile, Path.GetDirectoryName(dsfile));
				UnZip(dsfile, starpath);
                string profile = spath + "\\" + Path.GetFileNameWithoutExtension(dsfile) + ".pro";
                var content = System.IO.File.ReadAllText(profile, System.Text.Encoding.UTF8);
                if (!String.IsNullOrEmpty(content))
                {
                    GlobalParam.pcinfo = JsonConvert.DeserializeObject<ProjectInfo>(content);
                    if (GlobalParam.pcinfo != null)
                    {
                        #region  修改时间

                        oldbegintime = GlobalParam.pcinfo.beginDate;
                        oldendtime = GlobalParam.pcinfo.endDate;

                        FormProM fpf = new FormProM();
                        if (fpf.ShowDialog() == DialogResult.OK)
                        {
                            //预算阶段
                            if (GlobalParam.pcinfo.editTypetext !=null && GlobalParam.pcinfo.editTypetext.Contains("预算阶段"))
                            {
                                initProjectOpenData();
                                GlobalParam.curtpath = spath+"\\";                                
                                if (!Directory.Exists(spath + "\\opendata\\"))
                                {
                                    Directory.CreateDirectory(spath + "\\opendata\\");
                                }

                                string[] fs = Directory.GetFiles(spath);
                                foreach (var f in fs)
                                {
                                    File.Copy(f, spath + "\\opendata\\" + Path.GetFileName(f), true);
                                }

                                GlobalParam.InitOpenAllrpms(GlobalParam.pcinfo.beginDate.ToString(),
                                    GlobalParam.pcinfo.endDate.ToString());

                                this.Text = @"物业精算大师 V1.0.240930  " + "(" + dsfile + ")";                                


                                return;
                            }

                            initProjectData();

                            if (!oldbegintime.Equals(GlobalParam.pcinfo.beginDate)
                                || !oldendtime.Equals(GlobalParam.pcinfo.endDate))
                            {

                                string dirPath2 = spath;
                                string th2Path = dirPath2 + "\\th2.json";
                                string wt1Path = dirPath2 + "\\t11.json";
                                string t1Pathtc11 = dirPath2 + "\\tc11.json";
                                string t1Pathtc22 = dirPath2 + "\\tc22.json";

                                //1
                                var jfiles = Directory.GetFiles(dirPath2).Where(f => f.EndsWith(".json")).ToList();

                                foreach (var f in jfiles)
                                {
                                    string orif = Path.GetFileName(f);
                                    if (!orifnames.Contains(orif))
                                    {
                                        //File.Delete(f);  //因数据不实时，不删除非数据源文件
                                    }
                                }


                                string t2Path = dirPath2 + "\\t2.json";
                                content = System.IO.File.ReadAllText(t2Path, System.Text.Encoding.UTF8);

                                if (!String.IsNullOrEmpty(content))
                                {
                                    treeItem_1_2 tree12 = JsonConvert.DeserializeObject<treeItem_1_2>(content);
                                   // tree12.Caption9 = GlobalParam.pcinfo.beginDate.ToString();
                                   // tree12.Caption10 = GlobalParam.pcinfo.endDate.ToString();
                                    GetXMLData12(tree12, GlobalParam.pcinfo.beginDate.ToString(),
                                        GlobalParam.pcinfo.endDate.ToString());
                                    string treeitems12 = JsonConvert.SerializeObject(tree12);
                                    File.WriteAllText(t2Path, treeitems12);
                                }

                                string t3Path = dirPath2 + "\\t3.json";
                                content = System.IO.File.ReadAllText(t3Path, System.Text.Encoding.UTF8);

                                if (!String.IsNullOrEmpty(content))
                                {
                                    treeItem_1_3 tree13 = JsonConvert.DeserializeObject<treeItem_1_3>(content);
                                   // tree13.Caption9 = GlobalParam.pcinfo.beginDate.ToString();
                                   // tree13.Caption10 = GlobalParam.pcinfo.endDate.ToString();
                                    GetXMLData13(tree13, GlobalParam.pcinfo.beginDate.ToString(),
                                       GlobalParam.pcinfo.endDate.ToString());
                                    string treeitems13 = JsonConvert.SerializeObject(tree13);
                                    File.WriteAllText(t3Path, treeitems13);
                                }

                                // 4
                                string t4Path = dirPath2 + "\\t4.json";
                                content = System.IO.File.ReadAllText(t4Path, System.Text.Encoding.UTF8);

                                if (!String.IsNullOrEmpty(content))
                                {
                                    treeItem_1_4 tree14 = JsonConvert.DeserializeObject<treeItem_1_4>(content);
                                   // tree14.Caption9 = GlobalParam.pcinfo.beginDate.ToString();
                                   // tree14.Caption10 = GlobalParam.pcinfo.endDate.ToString();
                                    GetXMLData14(tree14, GlobalParam.pcinfo.beginDate.ToString(),
                                        GlobalParam.pcinfo.endDate.ToString());
                                    string treeitems14 = JsonConvert.SerializeObject(tree14);
                                    File.WriteAllText(t4Path, treeitems14);
                                }

                                // 5
                                string t5Path = dirPath2 + "\\t5.json";
                                content = System.IO.File.ReadAllText(t5Path, System.Text.Encoding.UTF8);

                                if (!String.IsNullOrEmpty(content))
                                {
                                    treeItem_1_5 tree15 = JsonConvert.DeserializeObject<treeItem_1_5>(content);
                                    //tree15.Caption9 = GlobalParam.pcinfo.beginDate.ToString();
                                    //tree15.Caption10 = GlobalParam.pcinfo.endDate.ToString();
                                    GetXMLData15(tree15, GlobalParam.pcinfo.beginDate.ToString(),
                                        GlobalParam.pcinfo.endDate.ToString());

                                    string treeitems15 = JsonConvert.SerializeObject(tree15);
                                    File.WriteAllText(t5Path, treeitems15);
                                }


                                // tc3 -- tc9
                                string tc3path = dirPath2 + "\\tc3.json";
                                string tc4path = dirPath2 + "\\tc4.json";
                                string tc5path = dirPath2 + "\\tc5.json";
                                string tc6path = dirPath2 + "\\tc6.json";
                                string tc7path = dirPath2 + "\\tc7.json";
                                string tc8path = dirPath2 + "\\tc8.json";
                                string tc9path = dirPath2 + "\\tc9.json";

                                content = System.IO.File.ReadAllText(tc3path, System.Text.Encoding.UTF8);
                                if (!String.IsNullOrEmpty(content))
                                {
                                    treeItem_3_3 tree33 = JsonConvert.DeserializeObject<treeItem_3_3>(content);
                                   // tree33.Caption9 = GlobalParam.pcinfo.beginDate.ToString();
                                   // tree33.Caption10 = GlobalParam.pcinfo.endDate.ToString();
                                    GetXMLData33(tree33, GlobalParam.pcinfo.beginDate.ToString(),
                                       GlobalParam.pcinfo.endDate.ToString());
                                    string treeitems33 = JsonConvert.SerializeObject(tree33);
                                    File.WriteAllText(tc3path, treeitems33);
                                }
                                content = System.IO.File.ReadAllText(tc4path, System.Text.Encoding.UTF8);
                                if (!String.IsNullOrEmpty(content))
                                {
                                    treeItem_3_4 tree34 = JsonConvert.DeserializeObject<treeItem_3_4>(content);
                                   // tree34.Caption9 = GlobalParam.pcinfo.beginDate.ToString();
                                   // tree34.Caption10 = GlobalParam.pcinfo.endDate.ToString();
                                    GetXMLData34(tree34, GlobalParam.pcinfo.beginDate.ToString(),
                                    GlobalParam.pcinfo.endDate.ToString());

                                    string treeitems34 = JsonConvert.SerializeObject(tree34);
                                    File.WriteAllText(tc4path, treeitems34);
                                }
                                content = System.IO.File.ReadAllText(tc5path, System.Text.Encoding.UTF8);
                                if (!String.IsNullOrEmpty(content))
                                {
                                    treeItem_3_5 tree35 = JsonConvert.DeserializeObject<treeItem_3_5>(content);
                                    //tree35.Caption9 = GlobalParam.pcinfo.beginDate.ToString();
                                    //tree35.Caption10 = GlobalParam.pcinfo.endDate.ToString();
                                    GetXMLData35(tree35, GlobalParam.pcinfo.beginDate.ToString(),
                                    GlobalParam.pcinfo.endDate.ToString());
                                    string treeitems35 = JsonConvert.SerializeObject(tree35);
                                    File.WriteAllText(tc5path, treeitems35);
                                }
                                content = System.IO.File.ReadAllText(tc6path, System.Text.Encoding.UTF8);
                                if (!String.IsNullOrEmpty(content))
                                {
                                    treeItem_3_6 tree36 = JsonConvert.DeserializeObject<treeItem_3_6>(content);
                                   // tree36.Caption9 = GlobalParam.pcinfo.beginDate.ToString();
                                   // tree36.Caption10 = GlobalParam.pcinfo.endDate.ToString();
                                    GetXMLData36(tree36, GlobalParam.pcinfo.beginDate.ToString(),
                                    GlobalParam.pcinfo.endDate.ToString());

                                    string treeitems36 = JsonConvert.SerializeObject(tree36);
                                    File.WriteAllText(tc6path, treeitems36);
                                }
                                content = System.IO.File.ReadAllText(tc7path, System.Text.Encoding.UTF8);
                                if (!String.IsNullOrEmpty(content))
                                {
                                    treeItem_3_7 tree37 = JsonConvert.DeserializeObject<treeItem_3_7>(content);
                                   // tree37.Caption9 = GlobalParam.pcinfo.beginDate.ToString();
                                   // tree37.Caption10 = GlobalParam.pcinfo.endDate.ToString();
                                    GetXMLData37(tree37, GlobalParam.pcinfo.beginDate.ToString(),
                                    GlobalParam.pcinfo.endDate.ToString());
                                    string treeitems37 = JsonConvert.SerializeObject(tree37);
                                    File.WriteAllText(tc7path, treeitems37);
                                }
                                content = System.IO.File.ReadAllText(tc8path, System.Text.Encoding.UTF8);
                                if (!String.IsNullOrEmpty(content))
                                {
                                    treeItem_3_8 tree38 = JsonConvert.DeserializeObject<treeItem_3_8>(content);
                                   // tree38.Caption9 = GlobalParam.pcinfo.beginDate.ToString();
                                   // tree38.Caption10 = GlobalParam.pcinfo.endDate.ToString();
                                    GetXMLData38(tree38, GlobalParam.pcinfo.beginDate.ToString(),
                                    GlobalParam.pcinfo.endDate.ToString());
                                    string treeitems38 = JsonConvert.SerializeObject(tree38);
                                    File.WriteAllText(tc8path, treeitems38);
                                }
                                content = System.IO.File.ReadAllText(tc9path, System.Text.Encoding.UTF8);
                                if (!String.IsNullOrEmpty(content))
                                {
                                    treeItem_3_9 tree39 = JsonConvert.DeserializeObject<treeItem_3_9>(content);
                                    //tree39.Caption9 = GlobalParam.pcinfo.beginDate.ToString();
                                    //tree39.Caption10 = GlobalParam.pcinfo.endDate.ToString();
                                    GetXMLData39(tree39, GlobalParam.pcinfo.beginDate.ToString(),
                                    GlobalParam.pcinfo.endDate.ToString());
                                    string treeitems39 = JsonConvert.SerializeObject(tree39);
                                    File.WriteAllText(tc9path, treeitems39);
                                }


                                //2
                                GlobalParam.allrpms5_2.Clear();

                                var yearsall = MsgHelper.GetYearsd(GlobalParam.pcinfo.beginDate, GlobalParam.pcinfo.endDate);
                                if (!File.Exists(th2Path))
                                {
                                    int idindex = 1;
                                    var tnode521 = new treeItem_5_2(1, "汇总", idindex + "", "subroot", GlobalParam.defaultIds[61], "1",
                                        "项目总目标", "0", "0", "0", "0",
                                        "0", "0", "0", "0", "0", "0");
                                    idindex++;
                                    GlobalParam.allrpms5_2.Add(tnode521);
                                    for (int i = 0; i < yearsall.Count; i++)
                                    {
                                        var cnode = GlobalParam.GerKuai52ex(idindex, yearsall[i]);
                                        idindex += 5;
                                        GlobalParam.allrpms5_2.AddRange(cnode);
                                    }

                                    string treeth2 = JsonConvert.SerializeObject(GlobalParam.allrpms5_2);
                                    File.WriteAllText(th2Path, treeth2);
                                }
                                else
                                {
                                    var content2 = System.IO.File.ReadAllText(th2Path, System.Text.Encoding.UTF8);
                                    if (!String.IsNullOrEmpty(content2))
                                    {
                                        GlobalParam.allrpms5_2 = JsonConvert.DeserializeObject<List<treeItem_5_2>>(content2);
                                    }
                                }

                                // t11
                                if (!File.Exists(wt1Path))
                                {
                                    GlobalParam.allrpms2_1.Clear();
                                    string sum1 = "=";
                                    string sum2 = "=";
                                    string sum3 = "=";
                                    string sum4 = "=";
                                    for (int i = 0; i < yearsall.Count; i++)
                                    {
                                        treeItem_2_1 t21 = new treeItem_2_1(Guid.NewGuid().ToString(), yearsall[i], "0", "0", "0", "0",
                                            String.Format("=C{0}+D{1}+E{2}+F{3}", i + 1, i + 1, i + 1, i + 1));
                                        GlobalParam.allrpms2_1.Add(t21);
                                        sum1 += "C" + (i + 1) + "+";
                                        sum2 += "D" + (i + 1) + "+";
                                        sum3 += "E" + (i + 1) + "+";
                                        sum4 += "F" + (i + 1) + "+";
                                    }
                                    treeItem_2_1 thj = new treeItem_2_1(Guid.NewGuid().ToString(), "合计", sum1.TrimEnd('+'),
                                        sum2.TrimEnd('+'),
                                        sum3.TrimEnd('+'), sum4.TrimEnd('+'), "0");
                                    GlobalParam.allrpms2_1.Add(thj);
                                    string wtreeitems = JsonConvert.SerializeObject(GlobalParam.allrpms2_1);
                                    File.WriteAllText(wt1Path, wtreeitems);
                                }
                                else
                                {
                                    //to do
                                }
                                // tc11
                                if (!File.Exists(t1Pathtc11))
                                {
                                    GlobalParam.allrpms4_1.Clear();
                                    string sum1 = "=";
                                    string sum2 = "=";
                                    string sum3 = "=";
                                    string sum4 = "=";
                                    for (int i = 0; i < yearsall.Count; i++)
                                    {
                                        treeItem_4_1 t41 = new treeItem_4_1(Guid.NewGuid().ToString(), yearsall[i], "0", "0", "0", "0",
                                            String.Format("=C{0}+D{1}+E{2}+F{3}", i + 1, i + 1, i + 1, i + 1));
                                        GlobalParam.allrpms4_1.Add(t41);
                                        sum1 += "C" + (i + 1) + "+";
                                        sum2 += "D" + (i + 1) + "+";
                                        sum3 += "E" + (i + 1) + "+";
                                        sum4 += "F" + (i + 1) + "+";
                                    }
                                    treeItem_4_1 thj = new treeItem_4_1(Guid.NewGuid().ToString(), "合计", sum1.TrimEnd('+'),
                                        sum2.TrimEnd('+'),
                                        sum3.TrimEnd('+'), sum4.TrimEnd('+'), "0");
                                    GlobalParam.allrpms4_1.Add(thj);

                                    string treeitemstc11 = JsonConvert.SerializeObject(GlobalParam.allrpms4_1);
                                    File.WriteAllText(t1Pathtc11, treeitemstc11);
                                }
                                else
                                {
                                    // to do
                                }


                                // tc22
                                if (!File.Exists(t1Pathtc22))
                                {
                                    GlobalParam.allrpms4_2.Clear();
                                    string sum1 = "=";
                                    string sum2 = "=";
                                    string sum3 = "=";
                                    string sum4 = "=";
                                    for (int i = 0; i < yearsall.Count; i++)
                                    {
                                        treeItem_4_2 t42 = new treeItem_4_2(Guid.NewGuid().ToString(), yearsall[i], "0", "0", "0", "0",
                                            String.Format("=C{0}+D{1}+E{2}+F{3}", i + 1, i + 1, i + 1, i + 1));
                                        GlobalParam.allrpms4_2.Add(t42);
                                        sum1 += "C" + (i + 1) + "+";
                                        sum2 += "D" + (i + 1) + "+";
                                        sum3 += "E" + (i + 1) + "+";
                                        sum4 += "F" + (i + 1) + "+";
                                    }
                                    treeItem_4_2 thj42 = new treeItem_4_2(Guid.NewGuid().ToString(), "合计", sum1.TrimEnd('+'),
                                        sum2.TrimEnd('+'),
                                        sum3.TrimEnd('+'), sum4.TrimEnd('+'), "0");
                                    GlobalParam.allrpms4_2.Add(thj42);

                                    string treeitemstc22 = JsonConvert.SerializeObject(GlobalParam.allrpms4_2);
                                    File.WriteAllText(t1Pathtc22, treeitemstc22);
                                }


                                GlobalParam.InitAllrpms(GlobalParam.pcinfo.beginDate.ToString(),
                                    GlobalParam.pcinfo.endDate.ToString());

                            }
                        }
                        #endregion

                        this.Text = @"物业精算大师 V1.0.240930  " + "(" + dsfile + ")";                     
                        GlobalParam.curtpath = spath + "\\";

                    }


                }
            }
        }

        //private void panel2_Paint(object sender, PaintEventArgs e)
        //{

        //}

        public void CreateZip(string savepath, string zipname)
        {

            if (!Directory.Exists(savepath))
            {
                savepath = GlobalParam.curtpathopen;
            }

            //dirPath = savepath + "\\" + zipname;
            //预算阶段
            if (GlobalParam.pcinfo.editTypetext != null && GlobalParam.pcinfo.editTypetext.Contains("预算阶段"))
            {
                dirPath = GlobalParam.datapath + "\\wyjsds\\" + zipname + "\\opendata\\";
            }
            else
            {
                dirPath = GlobalParam.datapath + "\\wyjsds\\" + zipname;
            }
                
            string zipFileName = savepath + "\\" + zipname + ".wy";

            if (!Directory.Exists(dirPath))
            {
                //dirPath = savepath + "\\" + GlobalParam.curtdsfilename;
                dirPath =GlobalParam.curtpath;
                zipFileName = savepath + "\\" + GlobalParam.curtdsfilename + ".wy";
            }

            if (zipname.Equals("guxad"))
            {
                dirPath = AppDomain.CurrentDomain.BaseDirectory + "udata\\";
                zipFileName = AppDomain.CurrentDomain.BaseDirectory + "guxad.wy";
            }

            using (ZipOutputStream zipStream = new ZipOutputStream(System.IO.File.Create(zipFileName)))
            {
                zipStream.SetLevel(6);
                var jfiles = Directory.GetFiles(dirPath).Where(f => f.EndsWith(".json")
                    || f.EndsWith(".pro")).ToList();
                foreach (var f in jfiles)
                {
                    string entname = Path.GetFileName(f);
                    ZipEntry newEntry = new ZipEntry(entname);
                    zipStream.PutNextEntry(newEntry);
                    using (FileStream fs = File.OpenRead(f))
                    {
                        byte[] buffer = new byte[4096];
                        int bytesRead;
                        do
                        {
                            bytesRead = fs.Read(buffer, 0, buffer.Length);
                            zipStream.Write(buffer, 0, bytesRead);
                        } while (bytesRead > 0);
                        fs.Close();
                    }
                }
                zipStream.Flush();
                zipStream.Finish();
                zipStream.Close();
            }
        }


        public void CreateZip22222(string savepath, string zipname, 
            string saveasstr, string outzip)
        {
            if (!Directory.Exists(savepath))
            {
                savepath = GlobalParam.curtpathopen;
            }

            //dirPath = savepath + "\\" + zipname;
            //预算阶段
            if (GlobalParam.pcinfo.editTypetext != null && GlobalParam.pcinfo.editTypetext.Contains("预算阶段"))
            {
                dirPath = GlobalParam.datapath + "\\wyjsds\\" + zipname + "\\opendata\\";
            }
            else
            {
                dirPath = GlobalParam.datapath + "\\wyjsds\\" + zipname;
            }           
            string zipFileName = savepath + "\\" + zipname + ".wy";

            if (!Directory.Exists(dirPath))
            {
                dirPath = savepath + "\\" + GlobalParam.curtdsfilename;
                zipFileName = savepath + "\\" + GlobalParam.curtdsfilename + ".wy";
            }

            if (zipname.Equals("guxad"))
            {
                dirPath = AppDomain.CurrentDomain.BaseDirectory + "udata\\";
                zipFileName = AppDomain.CurrentDomain.BaseDirectory + "guxad.wy";
            }

            zipFileName = outzip;

            using (ZipOutputStream zipStream = new ZipOutputStream(System.IO.File.Create(zipFileName)))
            {
                zipStream.SetLevel(6);
                var jfiles = Directory.GetFiles(dirPath).Where(f => f.EndsWith(".json")
                    || f.EndsWith(".pro")).ToList();
                foreach (var f in jfiles)
                {
                    string entname = Path.GetFileName(f);

                    if (Path.GetExtension(f).Equals(".pro"))
                    {
                        string entname2 = saveasstr + ".pro";
                        ZipEntry newEntry = new ZipEntry(entname2);
                        zipStream.PutNextEntry(newEntry);
                        using (FileStream fs = File.OpenRead(f))
                        {
                            byte[] buffer = new byte[4096];
                            int bytesRead;
                            do
                            {
                                bytesRead = fs.Read(buffer, 0, buffer.Length);
                                zipStream.Write(buffer, 0, bytesRead);
                            } while (bytesRead > 0);
                            fs.Close();
                        }
                    }
                    else
                    {
                        ZipEntry newEntry = new ZipEntry(entname);
                        zipStream.PutNextEntry(newEntry);
                        using (FileStream fs = File.OpenRead(f))
                        {
                            byte[] buffer = new byte[4096];
                            int bytesRead;
                            do
                            {
                                bytesRead = fs.Read(buffer, 0, buffer.Length);
                                zipStream.Write(buffer, 0, bytesRead);
                            } while (bytesRead > 0);
                            fs.Close();
                        }
                    }
                }
                zipStream.Flush();
                zipStream.Finish();
                zipStream.Close();
            }
        }


        /// <summary>
        /// jieya
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="targetDirectory"></param>
        /// <param name="password"></param>
        /// <param name="OverWrite"></param>
        /// <returns></returns>
        public  List<string> UnZip(string filePath, string targetDirectory, string password = "", bool OverWrite = true)
        {
            targetDirectory = targetDirectory + "\\" + Path.GetFileNameWithoutExtension(filePath);
            if (!Directory.Exists(targetDirectory))
            {
                Directory.CreateDirectory(targetDirectory);
            }
            if (!targetDirectory.EndsWith("\\"))
            {
                targetDirectory = targetDirectory + "\\";
            }

            List<string> fileList = new List<string>();
            try
            {
                using (ZipInputStream zipfiles = new ZipInputStream(File.OpenRead(filePath)))
                {
                    ZipEntry theEntry;

                    while ((theEntry = zipfiles.GetNextEntry()) != null)
                    {
                        string directoryName = "";
                        string pathToZip = "";
                        pathToZip = theEntry.Name;
                        if (pathToZip != "")
                        {
                            directoryName = Path.GetDirectoryName(pathToZip) + "\\";
                        }
                        string fileName = Path.GetFileName(pathToZip);
                        Directory.CreateDirectory(targetDirectory + directoryName);

                        if (fileName != "")
                        {
                            if (File.Exists(targetDirectory + directoryName + fileName) && OverWrite ||
                                !File.Exists(targetDirectory + directoryName + fileName))
                            {
                                using (FileStream streamWriter = File.Create(targetDirectory + directoryName + fileName))
                                {
                                    int size = 2048;
                                    byte[] data = new byte[2048];
                                    while (true)
                                    {
                                        size = zipfiles.Read(data, 0, data.Length);
                                        if (size > 0)
                                        {
                                            streamWriter.Write(data, 0, size);
                                        }
                                        else
                                        {
                                            fileList.Add(targetDirectory + directoryName + fileName);
                                            break;
                                        }
                                    }
                                    streamWriter.Close();
                                }
                            }
                        }

                    }
                    zipfiles.Close();
                }

                return fileList;
            }
            catch (Exception ex)
            {
                return fileList;
            }
        }

        /// <summary>
        /// baocun
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSave_Click(object sender, EventArgs e)
        {					
            if (GlobalParam.pcinfo.pname.Equals("guxad"))
            {
                MessageBox.Show(@"请先打开项目或新建项目");
                return;
            }
			
			//正在打开的form数据没有保存，此处进行保存
			if (GlobalParam.cselectfrm != null)
			{
				GlobalParam.cselectfrm.SaveDate();				
			}

            // CreateZip(GlobalParam.pcinfo.placpath, GlobalParam.pcinfo.pname);
            CreateZip(GlobalParam.curtpathopen, GlobalParam.curtdsfilename);
            GlobalParam.isModfied = false;
            MessageBox.Show(@"保存成功");
        }
        /// <summary>
        /// 另存为
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void rbtnSaveAs_Click(object sender, EventArgs e)
        {
            if (GlobalParam.pcinfo.pname.Equals("guxad"))
            {
                MessageBox.Show(@"请先打开项目或新建项目");
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            //打开的文件选择对话框上的标题
            saveFileDialog.Title = @"另存为";
            //设置文件类型
            saveFileDialog.Filter = "项目文件(*.wy)|*.wy";
            //设置默认文件类型显示顺序
            saveFileDialog.FilterIndex = 1;
            //保存对话框是否记忆上次打开的目录
            saveFileDialog.RestoreDirectory = true;
            //设置是否允许多选
             DialogResult DR = saveFileDialog.ShowDialog();
            if (DR == DialogResult.OK && saveFileDialog.FileName.Length > 0)
            {
               // var folderpath = System.IO.Path.GetDirectoryName(saveFileDialog.FileName);
               string sname = System.IO.Path.GetFileNameWithoutExtension(saveFileDialog.FileName);
               // CreateZip(folderpath, sname);
               CreateZip22222(GlobalParam.pcinfo.placpath, GlobalParam.pcinfo.pname, sname, saveFileDialog.FileName);
                string zipFileName = GlobalParam.pcinfo.placpath + "\\" + GlobalParam.pcinfo.pname + ".wy";
                if (File.Exists(zipFileName))
                {
                   // File.Copy(zipFileName, saveFileDialog.FileName, true);
                    MessageBox.Show(@"保存成功");
                }else if (File.Exists(AppDomain.CurrentDomain.BaseDirectory + "guxad.wy"))
                {
                   // File.Copy(AppDomain.CurrentDomain.BaseDirectory + "guxad.wy", saveFileDialog.FileName, true);
                    MessageBox.Show(@"保存成功");
                }
                else
                {
                    MessageBox.Show(@"保存失败");
                }
            }

        }

        private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
        {
			//正在打开的form数据没有保存，此处进行保存
			if (GlobalParam.cselectfrm != null)
			{
				GlobalParam.cselectfrm.SaveDate();				
			}

            if (GlobalParam.isModfied)
            {
                if (!GlobalParam.pcinfo.pname.Equals("guxad"))
                {
                    if (MsgHelper.Confirm("项目已修改是否保存?"))
                    {
                        CreateZip(GlobalParam.pcinfo.placpath, GlobalParam.pcinfo.pname);
                    }
                }
            }
        }

        /// <summary>
        /// 项目信息
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void rbtnXmxinxi_Click(object sender, EventArgs e)
        {
            if (GlobalParam.pcinfo.pname.Equals("guxad"))
            {
                MessageBox.Show(@"请先打开项目或新建项目");
                return;
            }
            else
            {
                FormProM fpf = new FormProM();
                if (fpf.ShowDialog() == DialogResult.OK)
                {

                }
            }
        }

        /// <summary>
        /// 填充底色
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void c1ColorPicker1_ColorChanged(object sender, EventArgs e)
        {
            //Color cr = c1ColorPicker1.Color;
            //GlobalParam.cselectfrm.SetBackColor(cr);
        }

        private void c1ColorPicker1_CustomButtonClick(object sender, EventArgs e)
        {

        }

        private void c1CommandLink13_CommandChanged(object sender, EventArgs e)
        {

        }

        private void c1Command13_Click(object sender, C1.Win.C1Command.ClickEventArgs e)
        {
            ColorDialog cdr = new ColorDialog();
            cdr.Color = Color.Gold;
            if (cdr.ShowDialog() == DialogResult.OK)
            {
                Color cr = cdr.Color;
                GlobalParam.cselectfrm.SetBackColor(cr);
            }
        }
        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void c1Command12_Click(object sender, C1.Win.C1Command.ClickEventArgs e)
        {
            // MessageBox.Show("dc");
            GlobalParam.cselectfrm.ExportBaohe();
        }
        /// <summary>
        /// 导入
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void c1Command11_Click(object sender, C1.Win.C1Command.ClickEventArgs e)
        {
            //MessageBox.Show("dr");
            GlobalParam.cselectfrm.ImportBaohe();
        }



    }
}
