using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using C1.Win.TreeView;

namespace BoundModeWithDataSet
{
    public partial class Form2 : Form
    {

        public BindingList<treeItem> pms { get; set; }

        public BindingList<treeItem_1_1> rpms { get; set; } 

        public string pname = "测试项目";

        public string str_1_1 = "饱和收入";

        string topTreeNode = "topTreeNodeRight";

        public Form2()
        {
            InitializeComponent();
        }

        private void InitLeftTree()
        {
            string topTreeNode = "topTreeNode";
            pms = new BindingList<treeItem>();
            pms.Add(new treeItem(GlobalParam.defaultIds[0], pname, topTreeNode, ""));
            pms.Add(new treeItem(GlobalParam.defaultIds[1], "饱和收入", "bhsr", topTreeNode));
            pms.Add(new treeItem(GlobalParam.defaultIds[7], "饱和收入测算", "bhsrc", "bhsr"));
            pms.Add(new treeItem(GlobalParam.defaultIds[8], "基础物业", "wy", "bhsr"));
            pms.Add(new treeItem(GlobalParam.defaultIds[9], "停车场", "tcc", "bhsr"));
            pms.Add(new treeItem(GlobalParam.defaultIds[10], "多种经营", "dzjy", "bhsr"));
            pms.Add(new treeItem(GlobalParam.defaultIds[11], "其他收入", "qtsr", "bhsr"));
            pms.Add(new treeItem(GlobalParam.defaultIds[2], "目标收入", "mbsr", topTreeNode));
            pms.Add(new treeItem(GlobalParam.defaultIds[3], "饱和成本", "bhcb", topTreeNode));
            pms.Add(new treeItem(GlobalParam.defaultIds[4], "目标成本", "mbcb", topTreeNode));
            pms.Add(new treeItem(GlobalParam.defaultIds[5], "饱和利润", "bhlr", topTreeNode));
            pms.Add(new treeItem(GlobalParam.defaultIds[6], "目标利润", "mblr", topTreeNode));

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

        private void InitRightTree()
        {
            

            rpms = new BindingList<treeItem_1_1>();
            c1TreeView2.BindingInfo.AutoGenerateColumns = true;
            c1TreeView2.BindingInfo.ParentKeyField = "ParentFeild";
            c1TreeView2.BindingInfo.KeyField = "Feild";
            c1TreeView2.BindingInfo.DataSource = rpms;
            c1TreeView2.BindingInfo.BindingMode = BindingMode.OneWay;
            c1TreeView2.BindingInfo.DataMember = "Flag";
            c1TreeView2.Columns[0].Visible = true;
            c1TreeView2.Columns[0].HeaderText = "序号";
            c1TreeView2.Columns[0].Width = 50;
            c1TreeView2.Columns[1].Visible = true;
            c1TreeView2.Columns[1].HeaderText = "科目名称";
            c1TreeView2.Columns[1].Width = 80;
            c1TreeView2.Columns[2].Visible = true;
            c1TreeView2.Columns[2].HeaderText = "科目特征";
            c1TreeView2.Columns[2].Width = 80;
            c1TreeView2.Columns[3].Visible = true;
            c1TreeView2.Columns[3].HeaderText = "单位";
            c1TreeView2.Columns[3].Width = 80;
            c1TreeView2.Columns[4].Visible = true;
            c1TreeView2.Columns[4].HeaderText = "收入标准";
            c1TreeView2.Columns[4].Width = 80;
            c1TreeView2.Columns[5].Visible = true;
            c1TreeView2.Columns[5].HeaderText = "收入基数";
            c1TreeView2.Columns[5].Width = 80;
            c1TreeView2.Columns[6].Visible = true;
            c1TreeView2.Columns[6].HeaderText = "饱和月度";
            c1TreeView2.Columns[6].Width = 70;
            c1TreeView2.Columns[7].Visible = true;
            c1TreeView2.Columns[7].HeaderText = "饱和年度";
            c1TreeView2.Columns[7].Width = 70;
            c1TreeView2.Columns[8].Visible = true;
            c1TreeView2.Columns[8].HeaderText = "起始时间";
            c1TreeView2.Columns[8].Width = 100;
            c1TreeView2.Columns[9].Visible = true;
            c1TreeView2.Columns[9].HeaderText = "截止时间";
            c1TreeView2.Columns[9].Width = 100;

            c1TreeView2.Columns[10].Visible = false;
            c1TreeView2.Columns[11].Visible = false;
            c1TreeView2.Columns[12].Visible = false;


            //c1TreeView2.CheckAll();
            c1TreeView2.ExpandAll();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            InitLeftTree();
            InitRightTree();
        }

        private void c1Command3_Click(object sender, C1.Win.C1Command.ClickEventArgs e)
        {

            rpms.Add(new treeItem_1_1("11", "12","13","14","15",
                "16","17","18","19","110",
                "1211", "1211", ""));
            rpms.Add(new treeItem_1_1("21", "12", "13", "14", "15",
            "16", "17", "18", "19", "110",
            "1222", "1222", "1211"));
            rpms.Add(new treeItem_1_1("21", "12", "13", "14", "15",
               "16", "17", "18", "19", "110",
               "1233", "1233", "1222"));
            rpms.Add(new treeItem_1_1("21", "12", "13", "14", "15",
               "16", "17", "18", "19", "110",
               "1244", "1244", "1222"));
            rpms.Add(new treeItem_1_1("11", "12", "13", "14", "15",
             "16", "17", "18", "19", "110",
            "1223", "1223", ""));
        }



    }
}
