using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using C1.Win.TreeView;
using Newtonsoft.Json;

namespace 物业精算
{
    public partial class FormMain2 : Form
    {

        private bool _isRestarting; // 判断是否需要重启

        public string dirPath = "";
        public string dirPathbk = "";
        public string dirPathOri = "";

        List<FormBase> ffs = new List<FormBase>(); 

        public treeItem SelectNode;

        public string pname = "测试项目";
        public BindingList<treeItem> pms { get; set; }

        public BindingList<treeItem> jctms { get; set; }
        public FormMain2()
        {
            InitializeComponent();
            GlobalParam.Intdic();
          //  GlobalParam.InitAllrpms();
           // GlobalParam.mfrm = this;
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


        private void FormW_Load(object sender, EventArgs e)
        {
            dirPath = AppDomain.CurrentDomain.BaseDirectory + "udata\\";
            dirPathbk = AppDomain.CurrentDomain.BaseDirectory + "udata\\bk";
            dirPathOri = AppDomain.CurrentDomain.BaseDirectory + "udata\\oris";

            string propath = dirPath + "tes.json";

            var content = System.IO.File.ReadAllText(propath, System.Text.Encoding.UTF8);
            if (!String.IsNullOrEmpty(content))
            {
                GlobalParam.pcinfo = JsonConvert.DeserializeObject<ProjectInfo>(content);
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


                GlobalParam.InitAllrpms(GlobalParam.pcinfo.beginDate.ToString(),
                    GlobalParam.pcinfo.endDate.ToString());

            }

            InitLeftTree(pname);
            InitLeftTreeJz("基础信息输入");
        }


        /// <summary>
        /// 插入同级 上
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void c1Command6_Click(object sender, C1.Win.C1Command.ClickEventArgs e)
        {
             GlobalParam.cselectfrm.Tongji_s();
        }
        /// <summary>
        /// 插入同级 下
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void c1Command1_Click(object sender, C1.Win.C1Command.ClickEventArgs e)
        {
            GlobalParam.cselectfrm.Tongji_x();
        }

        /// <summary>
        /// 插入 子级
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void c1Command2_Click(object sender, C1.Win.C1Command.ClickEventArgs e)
        {
            GlobalParam.cselectfrm.Ziji();
        }

        /// <summary>
        /// 上移一级
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void c1Command3_Click(object sender, C1.Win.C1Command.ClickEventArgs e)
        {
            GlobalParam.cselectfrm.Yiji_s();
        }
        /// <summary>
        /// 下移 一级
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void c1Command5_Click(object sender, C1.Win.C1Command.ClickEventArgs e)
        {
            GlobalParam.cselectfrm.Yiji_x();
        }
        /// <summary>
        /// 上
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void c1Command4_Click(object sender, C1.Win.C1Command.ClickEventArgs e)
        {
            GlobalParam.cselectfrm.Paixv_s();
        }
        /// <summary>
        /// 下
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void c1Command8_Click(object sender, C1.Win.C1Command.ClickEventArgs e)
        {
            GlobalParam.cselectfrm.Paixv_x();
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void c1Command7_Click(object sender, C1.Win.C1Command.ClickEventArgs e)
        {
            GlobalParam.cselectfrm.Delete_one();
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
        }


        private void ShowForm(string formid)
        {
            this.c1SplitterPanel2.Controls.Clear();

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
                this.c1SplitterPanel2.Controls.Add((Control)formslt);
                formslt.WindowState = FormWindowState.Normal;
                formslt.Show();
                formslt.RefreshData();
            }
        }


        /// <summary>
        /// 双击事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void c1TreeView1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            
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

        public void Restart()
        {
            _isRestarting = true;
            //DialogResult = DialogResult.Retry;
            //Close();
            Application.Restart();
        }

        /// <summary>
        /// 重置
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void barItemChongZ_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (MsgHelper.Confirm(@"重置系统会重新启动系统?"))
            {
                foreach (string p in Directory.GetFileSystemEntries(dirPath))
                {
                    if (File.Exists(p))
                    {
                        // 删除文件
                        File.Delete(p);
                    }
                }


                string[] fs = Directory.GetFiles(dirPathOri);
                foreach (var f in fs)
                {
                    File.Copy(f, dirPath + Path.GetFileName(f), true);
                }

                FormPro fpf = new FormPro();
                if (fpf.ShowDialog() == DialogResult.OK)
                {

                    string propath = dirPath + "tes.json";

                    var content = System.IO.File.ReadAllText(propath, System.Text.Encoding.UTF8);
                    if (!String.IsNullOrEmpty(content))
                    {
                        GlobalParam.pcinfo = JsonConvert.DeserializeObject<ProjectInfo>(content);
                    }   
                    // 1
                    string t2Path = dirPath + "\\t2.json";
                    content = System.IO.File.ReadAllText(t2Path, System.Text.Encoding.UTF8);

                    if (!String.IsNullOrEmpty(content))
                    {
                        treeItem_1_2 tree12 = JsonConvert.DeserializeObject<treeItem_1_2>(content);
                        tree12.Caption9 = GlobalParam.pcinfo.beginDate.ToString();
                        tree12.Caption10 = GlobalParam.pcinfo.endDate.ToString();

                        string treeitems12 = JsonConvert.SerializeObject(tree12);
                        File.WriteAllText(t2Path, treeitems12);
                    }    
  
                    // 3
                    string t3Path = dirPath + "\\t3.json";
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
                    string t4Path = dirPath + "\\t4.json";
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
                    string t5Path = dirPath + "\\t5.json";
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
                    string tc3path = dirPath + "\\tc3.json";
                    string tc4path = dirPath + "\\tc4.json";
                    string tc5path = dirPath + "\\tc5.json";
                    string tc6path = dirPath + "\\tc6.json";
                    string tc7path = dirPath + "\\tc7.json";
                    string tc8path = dirPath + "\\tc8.json";
                    string tc9path = dirPath + "\\tc9.json";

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

                Restart();
            }
        }

        /// <summary>
        /// 演示数据
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void barItemShili_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (MsgHelper.Confirm(@"加载演示数据会重新启动系统?"))
            {
                foreach (string p in Directory.GetFileSystemEntries(dirPath))
                {
                    if (File.Exists(p))
                    {
                        // 删除文件
                        File.Delete(p);
                    }
                }

                string[] fs = Directory.GetFiles(dirPathbk);
                foreach (var f in fs)
                {
                    File.Copy(f,dirPath + Path.GetFileName(f),true);
                }
                Restart();
            }
        }

        private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_isRestarting) return;
        }

        /// <summary>
        /// 打开
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void barbtnOpen_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Multiselect = false;//该值确定是否可以选择多个文件
            dialog.Title = "请选择文件夹";
            dialog.Filter = "所有文件(*.json)|*.json";
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                string file = dialog.FileName;

                var content = System.IO.File.ReadAllText(file, System.Text.Encoding.UTF8);
                if (!String.IsNullOrEmpty(content))
                {
                    GlobalParam.pcinfo = JsonConvert.DeserializeObject<ProjectInfo>(content);
                }     




            }
        }
        /// <summary>
        /// 新建
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnNewPro_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            FormPro fpf = new FormPro();
            if (fpf.ShowDialog() == DialogResult.OK)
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

    }
}
