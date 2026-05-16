using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using DevExpress.Data.Extensions;
using C1.Win.TreeView;
using DevExpress.Utils.Extensions;
using Newtonsoft.Json;

namespace 物业精算
{
    /// <summary>
    /// 目标 物业
    /// </summary>
    public partial class Form2_2 : FormBase
    {

        public const int fixc = 4;

        public int preyearindex = 0;

        public string dirPath = "";

        public List<DateTime> yearsranges = new List<DateTime>(); 

        public List<string> yearsRG = new List<string>(); 

        public treeItem_2_2 rpms = new treeItem_2_2();

        public List<treeItem_2_2> listrpms = new List<treeItem_2_2>(); 

        public string[] headstrs_2_2 = new string[]
        {
            "id", "pid", "序号", "科目名称", "科目特征", " 单位 ", "收入标准" ,
            "收入基数", "饱和月度", "饱和年度", "起始时间", "截止时间", "空置率",
            "入住收缴率","空置收缴率","上年累计欠费","年度清欠率","剩余月份","年度收入合计","主键","年份"
        };

        public Form2_2()
        {
            formid = GlobalParam.defaultIds[9];
            InitializeComponent();
            this.Text = formid;
            c1FlexGrid1.SelChange += _flex_SelChange;
        }

        void _flex_SelChange(object sender, EventArgs e)
        {
            c1FlexGrid1.Clear(ClearFlags.UserData);

            if (c1FlexGrid1.Cursor == Cursors.Cross)
            {
                CellRange rg = c1FlexGrid1.Selection;
                rg.UserData = "Border";
            }

            // show cell content above grid
            string address = null;
            string text = null;
            string status = "Ready";
            int row = c1FlexGrid1.Row;

            int col = c1FlexGrid1.Col;
            if (row > -1 && col > -1)
            {
                text = c1FlexGrid1[row, col] as string;
                address = c1FlexGrid1.GetAddress(row, col);               
            }
            GlobalParam.mfrm.c1Command6.Enabled = false;
            GlobalParam.mfrm.c1Command1.Enabled = false;
            GlobalParam.mfrm.c1Command3.Enabled = false;
            GlobalParam.mfrm.c1Command5.Enabled = false;
            GlobalParam.mfrm.c1Command4.Enabled = false;
            GlobalParam.mfrm.c1Command8.Enabled = false;
            GlobalParam.mfrm.c1Command2.Enabled = false;
            GlobalParam.mfrm.c1Command7.Enabled = false;
            GlobalParam.mfrm.c1Command11.Enabled = false;
            GlobalParam.mfrm.c1Command12.Enabled = false;
            GlobalParam.mfrm.c1Command13.Enabled = true;
            GlobalParam.mfrm._lblAddress.Text = address;
            GlobalParam.mfrm._txtFormula.Text = text;
        }


        private void FormW_Load(object sender, EventArgs e)
        {
            dirPath = GlobalParam.curtpath ;

            if (!Directory.Exists(dirPath))
            {
                Directory.CreateDirectory(dirPath);
            }

            //var tnode = new treeItem_1_2(0, "1", "基础物业收入", "", "", "",
            //    "", "", "", "2023/1/1 0:00:00", "2023/12/31 0:00:00",
            //    Guid.NewGuid().ToString(), "1", "root");
            //rpms = tnode;

            string t1Path = dirPath + "\\t2.json";
            string t2Path = dirPath + "\\t22.json";

            if (File.Exists(t2Path))
            {
                var content = System.IO.File.ReadAllText(t2Path, System.Text.Encoding.UTF8);
                if (!String.IsNullOrEmpty(content))
                {
                    List<treeItem_2_2> trmps22 = JsonConvert.DeserializeObject<List<treeItem_2_2>>(content);
                    InitFlexgrid();
                    foreach (treeItem_2_2 rp in trmps22)
                    {
                        preyearindex = 0;
                        GetXMLData(rp, rp.Plevel);
                    }
                    UpdateFormula();
                    c1FlexGrid1.AutoSizeCols();
                }
                return;
            }

            if (File.Exists(t1Path))
            {
                var content = System.IO.File.ReadAllText(t1Path, System.Text.Encoding.UTF8);
                if (!String.IsNullOrEmpty(content))
                {
                    rpms = JsonConvert.DeserializeObject<treeItem_2_2>(content);
                }
                InitFlexgrid();
                PopulateGrid();
                UpdateFormula();
                c1FlexGrid1.AutoSizeCols();
            }
        }

        private void InitFlexgrid()
        {
            c1FlexGrid1.SelectionMode = SelectionModeEnum.CellRange;
            c1FlexGrid1.FocusRect = FocusRectEnum.Light;

            c1FlexGrid1.Styles.Highlight.ForeColor = Color.Black;
            // c1FlexGrid1.Styles.Highlight.BackColor = Color.LightBlue;
            c1FlexGrid1.Styles.Highlight.Border.Color = Color.LightBlue;
            c1FlexGrid1.Styles.Normal.Border.Style = BorderStyleEnum.Flat;
            c1FlexGrid1.Styles.Normal.Border.Color = Color.Black;

            c1FlexGrid1.Rows.Count = 1;
            c1FlexGrid1.Cols.Count = 21;
            c1FlexGrid1.Cols.Fixed = fixc;
            c1FlexGrid1.ExtendLastCol = false;
            c1FlexGrid1.Cols[0].Name = headstrs_2_2[0];
            c1FlexGrid1.Cols[0].Caption = headstrs_2_2[0];
            c1FlexGrid1.Cols[1].Name = headstrs_2_2[1];
            c1FlexGrid1.Cols[1].Caption = headstrs_2_2[1];
            c1FlexGrid1.Cols[2].Name = headstrs_2_2[2];
            c1FlexGrid1.Cols[2].Caption = headstrs_2_2[2];
            c1FlexGrid1.Cols[3].Name = headstrs_2_2[3];
            c1FlexGrid1.Cols[3].Caption = headstrs_2_2[3];
            c1FlexGrid1.Cols[4].Name = headstrs_2_2[4];
            c1FlexGrid1.Cols[4].Caption = headstrs_2_2[4];
            c1FlexGrid1.Cols[5].Name = headstrs_2_2[5];
            c1FlexGrid1.Cols[5].Caption = headstrs_2_2[5];
            c1FlexGrid1.Cols[6].Name = headstrs_2_2[6];
            c1FlexGrid1.Cols[6].Caption = headstrs_2_2[6];
            c1FlexGrid1.Cols[7].Name = headstrs_2_2[7];
            c1FlexGrid1.Cols[7].Caption = headstrs_2_2[7];
            c1FlexGrid1.Cols[8].Name = headstrs_2_2[8];
            c1FlexGrid1.Cols[8].Caption = headstrs_2_2[8];
            c1FlexGrid1.Cols[9].Name = headstrs_2_2[9];
            c1FlexGrid1.Cols[9].Caption = headstrs_2_2[9];
            c1FlexGrid1.Cols[10].Name = headstrs_2_2[10];
            c1FlexGrid1.Cols[10].Caption = headstrs_2_2[10];
            c1FlexGrid1.Cols[11].Name = headstrs_2_2[11];
            c1FlexGrid1.Cols[11].Caption = headstrs_2_2[11];

            c1FlexGrid1.Cols[12].Name = headstrs_2_2[12];
            c1FlexGrid1.Cols[12].Caption = headstrs_2_2[12];
            c1FlexGrid1.Cols[13].Name = headstrs_2_2[13];
            c1FlexGrid1.Cols[13].Caption = headstrs_2_2[13];
            c1FlexGrid1.Cols[14].Name = headstrs_2_2[14];
            c1FlexGrid1.Cols[14].Caption = headstrs_2_2[14];
            c1FlexGrid1.Cols[15].Name = headstrs_2_2[15];
            c1FlexGrid1.Cols[15].Caption = headstrs_2_2[15];
            c1FlexGrid1.Cols[16].Name = headstrs_2_2[16];
            c1FlexGrid1.Cols[16].Caption = headstrs_2_2[16];
            c1FlexGrid1.Cols[17].Name = headstrs_2_2[17];
            c1FlexGrid1.Cols[17].Caption = headstrs_2_2[17];
            c1FlexGrid1.Cols[18].Name = headstrs_2_2[18];
            c1FlexGrid1.Cols[18].Caption = headstrs_2_2[18];

            c1FlexGrid1.Cols[19].Name = headstrs_2_2[19];
            c1FlexGrid1.Cols[19].Caption = headstrs_2_2[19];
            c1FlexGrid1.Cols[20].Name = headstrs_2_2[20];
            c1FlexGrid1.Cols[20].Caption = headstrs_2_2[20];
            c1FlexGrid1.Cols[19].Visible = false;
            c1FlexGrid1.Cols[1].Visible = false;

            var col = c1FlexGrid1.Cols[10];
            col.DataType = typeof(DateTime);
            col.Format = "d";
           // col.StarWidth = "*";
            col.MinWidth = 100;
            col.MaxWidth = 120;
            col.AllowEditing = true;

            col = c1FlexGrid1.Cols[11];
            col.DataType = typeof(DateTime);
            col.Format = "d";
           // col.StarWidth = "*";
            col.MinWidth = 100;
            col.MaxWidth = 120;
            col.AllowEditing = false;

            col = c1FlexGrid1.Cols[20];
            col.DataType = typeof(DateTime);
            col.Format = "d";
            // col.StarWidth = "*";
            col.MinWidth = 100;
            col.MaxWidth = 120;
            col.AllowEditing = false;

            col = c1FlexGrid1.Cols[5];
            col.DataType = typeof(string);
            col.ComboList = "|㎡|元/月|元/年";
            col.AllowEditing = false;

            col = c1FlexGrid1.Cols[6];
            col.DataType = typeof(string);
            col.Format = "N2";
            col.AllowEditing = false;

            col = c1FlexGrid1.Cols[7];
            col.DataType = typeof(string);
            col.Format = "N2";
            col.AllowEditing = false;

            col = c1FlexGrid1.Cols[8];
            col.DataType = typeof(string);
            col.Format = "N2";
            col.AllowEditing = false;

            col = c1FlexGrid1.Cols[9];
            col.DataType = typeof(string);
            col.Format = "N2";
            col.AllowEditing = false;

            //col = c1FlexGrid1.Cols[1];
            //col.MaxWidth = 1;

            // outline tree
            c1FlexGrid1.Tree.Column = 0;
            c1FlexGrid1.Tree.Style = TreeStyleFlags.Simple;
            c1FlexGrid1.AllowMerging = AllowMergingEnum.None;

            // other
            c1FlexGrid1.AllowResizing = AllowResizingEnum.Columns;
            // c1FlexGrid1.SelectionMode = SelectionModeEnum.Cell;
        }

        #region  初始化

        private void PopulateGrid()
        {
            c1FlexGrid1.Rows.Count = 1;
            yearsRG = GetYearsRG(rpms);
            for (int i = 0; i < yearsRG.Count; i++)
            {
                preyearindex = 0;
                string year = yearsRG[i];
                var tnode = new treeItem_2_2(-1, "1", year + "年", year + "/12/31", "", "",
                    "", "", "", "", "", "", "", "", "", "", "", "0",new DateTime(Convert.ToInt32(year), 12, 31, 0, 0, 0), 
                    Guid.NewGuid().ToString(), "root", "superroot");
                tnode.AddChildrens(rpms);
                GetXMLData2_1(tnode, tnode.Plevel + 1, tnode.Year);
            }
           //  GetXMLData(rpms as treeItem_2_2, rpms.Plevel);
           // GetXMLData(rpms as treeItem_2_2, rpms.Plevel);
        }

        private void GetXMLData(treeItem_2_2 node, int level)
        {
            preyearindex++;
            // skip comment nodes
            //if (node.NodeType == XmlNodeType.Comment)
            //    return;

            // add new row for this node
            int row = c1FlexGrid1.Rows.Count;
            c1FlexGrid1.Rows.Add();

            List<treeItem_2_2> cnodes = node.GetChidchrens(node.id);

            // if (cnodes.Count == 0)
            {
                c1FlexGrid1[row, 0] = node.id;
                c1FlexGrid1[row, 1] = node.pid;
                c1FlexGrid1[row, 2] = node.Caption1;
                c1FlexGrid1[row, 3] = node.Caption2;
                c1FlexGrid1[row, 4] = node.Caption3;
                c1FlexGrid1[row, 5] = node.Caption4;
                c1FlexGrid1[row, 6] = node.Caption5;
                c1FlexGrid1[row, 7] = node.Caption6;
                c1FlexGrid1[row, 8] = node.Caption7; 
                c1FlexGrid1[row, 9] = node.Caption8;
                c1FlexGrid1[row, 10] = node.Caption9;
                c1FlexGrid1[row, 11] = node.Caption10;
                c1FlexGrid1[row, 12] = node.Kongzhi;
                c1FlexGrid1[row, 13] = node.RZ_Shoujiao;
                c1FlexGrid1[row, 14] = node.KZ_Shoujiao;
                c1FlexGrid1[row, 15] = node.Qianfei;
                c1FlexGrid1[row, 16] = node.QinQianlv;
                c1FlexGrid1[row, 17] = node.SY_Yuefen;
                c1FlexGrid1[row, 18] = node.Nian_Sr_Heji;
                c1FlexGrid1[row, 19] = node.name;
                c1FlexGrid1[row, 20] = node.Year;
                ////flex.SetCellStyle(row, 1, flex.Styles["Data"]);
                //var rng = c1FlexGrid1.GetCellRange(row, 0 + fixc, row, 11);
                //var rng2 = c1FlexGrid1.GetCellRange(row, 12, row, 14);
                //// create a brand new style for this cell,
                //// initialize it from the original style
                //var newStyle = c1FlexGrid1.Styles.Add(null);
                //var newStyle2 = c1FlexGrid1.Styles.Add(null);
                //newStyle.MergeWith(rng.StyleDisplay);
                //newStyle2.MergeWith(rng2.StyleDisplay);
                //// assign the new style to the cell
                //rng.Style = newStyle;
                //rng2.Style = newStyle2;
                //if (node.id.StartsWith("root"))
                //{
                //    newStyle.BackColor = Color.LightSeaGreen;
                //}
                //else
                //{
                //    newStyle.BackColor = Color.LightSkyBlue;
                //    newStyle2.BackColor = Color.Yellow;
                //}
            }

            // make new row a node
            c1FlexGrid1.Rows[row].IsNode = true;
            c1FlexGrid1.Rows[row].Node.Level = level;

            // if this node has children, get them as well
            if (cnodes.Count > 0)
            {
                // recurse to get children
                foreach (treeItem_2_2 child in node.GetChidchrens(node.id))
                {
                    treeItem_2_2 tchild = child as treeItem_2_2;
                    GetXMLData(tchild, tchild == null ? level + 1 : tchild. Plevel);
                }
                   
            }
        }

        private void GetXMLData2_1(treeItem_2_2 node, int level, DateTime pyear)
        {
            preyearindex++;
            // skip comment nodes
            //if (node.NodeType == XmlNodeType.Comment)
            //    return;

            // add new row for this node
            int row = c1FlexGrid1.Rows.Count;
            c1FlexGrid1.Rows.Add();

            List<treeItem_2_2> cnodes = node.GetChidchrens(node.id);

            // if (cnodes.Count == 0)
            {
                c1FlexGrid1[row, 0] = node.id;
                c1FlexGrid1[row, 1] = node.pid;
                c1FlexGrid1[row, 2] = node.Caption1;
                c1FlexGrid1[row, 3] = node.Caption2;
                c1FlexGrid1[row, 4] = node.Caption3;
                c1FlexGrid1[row, 5] = node.Caption4;
                c1FlexGrid1[row, 6] = node.Caption5;
                c1FlexGrid1[row, 7] = node.Caption6;
                c1FlexGrid1[row, 8] = node.Caption7;
                c1FlexGrid1[row, 9] = node.Caption8;
                c1FlexGrid1[row, 10] = node.Caption9;
                c1FlexGrid1[row, 11] = node.Caption10;
                c1FlexGrid1[row, 12] = node.Kongzhi;
                c1FlexGrid1[row, 13] = node.RZ_Shoujiao.Equals("0") ? "1" : node.RZ_Shoujiao;
                c1FlexGrid1[row, 14] = node.KZ_Shoujiao.Equals("0") ? "1" : node.KZ_Shoujiao;
                c1FlexGrid1[row, 15] = node.Qianfei;
                c1FlexGrid1[row, 16] = node.QinQianlv;
                c1FlexGrid1[row, 17] = node.SY_Yuefen;
                c1FlexGrid1[row, 18] = node.Nian_Sr_Heji;
                c1FlexGrid1[row, 19] = node.name;
                c1FlexGrid1[row, 20] = pyear;
                ////flex.SetCellStyle(row, 1, flex.Styles["Data"]);
                //var rng = c1FlexGrid1.GetCellRange(row, 0 + fixc, row, 11);
                //var rng2 = c1FlexGrid1.GetCellRange(row, 12, row, 14);
                //// create a brand new style for this cell,
                //// initialize it from the original style
                //var newStyle = c1FlexGrid1.Styles.Add(null);
                //var newStyle2 = c1FlexGrid1.Styles.Add(null);
                //newStyle.MergeWith(rng.StyleDisplay);
                //newStyle2.MergeWith(rng2.StyleDisplay);
                //// assign the new style to the cell
                //rng.Style = newStyle;
                //rng2.Style = newStyle2;
                //if (node.id.StartsWith("root"))
                //{
                //    newStyle.BackColor = Color.LightSeaGreen;
                //}
                //else
                //{
                //    newStyle.BackColor = Color.LightSkyBlue;
                //    newStyle2.BackColor = Color.Yellow;
                //}
            }

            // make new row a node
            c1FlexGrid1.Rows[row].IsNode = true;
            c1FlexGrid1.Rows[row].Node.Level = level;

            // if this node has children, get them as well
            if (cnodes.Count > 0)
            {
                // recurse to get children
                foreach (treeItem_2_2 child in node.GetChidchrens(node.id))
                {
                    treeItem_2_2 tchild = child as treeItem_2_2;
                    GetXMLData2_1(tchild, tchild == null ? level + 1 : tchild.Plevel + 1, pyear);
                }

            }
        }

        private void GetYearRange(treeItem_2_2 node)
        {
            List<treeItem_2_2> cnodes = node.GetChidchrens(node.id);
            yearsranges.Add(Convert.ToDateTime(node.Caption9));
            yearsranges.Add(Convert.ToDateTime(node.Caption10));
            if (cnodes.Count > 0)
            {
                foreach (treeItem_2_2 child in node.GetChidchrens(node.id))
                {
                    treeItem_2_2 tchild = child as treeItem_2_2;
                    GetYearRange(tchild);
                }
            }
        }

        private List<string> GetYearsRG(treeItem_2_2 node)
        {
            List<string> allyears = new List<string>();
            try
            {
                GetYearRange(node);
                if (yearsranges.Count > 0)
                {
                    DateTime by = yearsranges.Min();
                    DateTime ed = yearsranges.Max();

                    if (by.Year == ed.Year)
                    {
                        allyears.Add(by.Year + "");
                    }
                    else
                    {
                        for (int i = by.Year; i <= ed.Year; i++)
                        {
                            allyears.Add(i + "");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return new List<string>() { DateTime.Now.Year + "" };
            }
            return allyears;
        } 

        #endregion

        #region  菜单

        /// <summary>
        /// 插入同级 上
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public override void Tongji_s()
        {
            if (c1FlexGrid1.Rows.Count > 1)
            {
                string uuid = Guid.NewGuid().ToString().Replace("-", "");
                uuid = uuid.Replace("e", "a");
                // get current row//s node
                Node nd = c1FlexGrid1.Rows[c1FlexGrid1.Row].Node;
                var row1 = nd.Row;
                // add relative as requested by user
                // (could be a child or a sibling)
                var nd2 = nd.AddNode((NodeTypeEnum)7, " ");
                var row = nd2.Row;
                row[0] = (nd2.Level + 1) + "" + uuid.Substring(0, 3);
                row[1] = row1[1];
                row[2] = " ";
                row[3] = " ";
                row[4] = " ";
                row[5] = " ";
                row[6] = "0.00";
                row[7] = "0.00";
                row[8] = "";
                row[9] = "";
                row[10] = DateTime.Now;
                row[11] = DateTime.Now.AddDays(60);
                row[19] = uuid;
            }
            // c1FlexGrid1.Rows.Insert(c1FlexGrid1.Row);
            c1FlexGrid1.Focus();
            UpdateFormula();
        }
        /// <summary>
        /// 插入同级 下
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public override void Tongji_x()
        {
            if (c1FlexGrid1.Rows.Count > 1)
            {
                // get current row//s node
                string uuid = Guid.NewGuid().ToString().Replace("-", "");
                uuid = uuid.Replace("e", "a");
                Node nd = c1FlexGrid1.Rows[c1FlexGrid1.Row].Node;
                var row1 = nd.Row;
                // add relative as requested by user
                // (could be a child or a sibling)
                var nd2 = nd.AddNode((NodeTypeEnum)6, " ");
                var row = nd2.Row;
                row[0] = (nd2.Level + 1) + "" + uuid.Substring(0, 3);
                row[1] = row1[1];
                row[2] = " ";
                row[3] = " ";
                row[4] = " ";
                row[5] = " ";
                row[6] = "0.00";
                row[7] = "0.00";
                row[8] = "";
                row[9] = "";
                row[10] = DateTime.Now;
                row[11] = DateTime.Now.AddDays(60);
                row[19] = uuid;
            }
            // c1FlexGrid1.Rows.Insert(c1FlexGrid1.Row);
            c1FlexGrid1.Focus();
            UpdateFormula();
        }

        /// <summary>
        /// 插入 子级
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public override void Ziji()
        {
            if (c1FlexGrid1.Rows.Count > 1)
            {

                string uuid = Guid.NewGuid().ToString().Replace("-", "");
                uuid = uuid.Replace("e", "a");
                // get current row//s node
                Node nd = c1FlexGrid1.Rows[c1FlexGrid1.Row].Node;
                var row1 = nd.Row;
                // add relative as requested by user
                // (could be a child or a sibling)
                var nd2 = nd.AddNode((NodeTypeEnum)3, " ");
                var row = nd2.Row;
                row[0] = (nd2.Level + 1) + "" + uuid.Substring(0,3);
                row[1] = row1[0];
                row[2] = "";
                row[3] = " ";
                row[4] = " ";
                row[5] = " ";
                row[6] = "0.00";
                row[7] = "0.00";
                row[8] = "";
                row[9] = "";
                row[10] = DateTime.Now;
                row[11] = DateTime.Now.AddDays(60);
                row[19] = uuid;
            }
            // c1FlexGrid1.Rows.Insert(c1FlexGrid1.Row);
            c1FlexGrid1.Focus();
            UpdateFormula();
        }

        /// <summary>
        /// 上移一级
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public override void Yiji_s()
        {
            if (c1FlexGrid1.Rows.Count <= 1)
                return;
            // get current row//s node
            Node nd = c1FlexGrid1.Rows[c1FlexGrid1.Row].Node;
            if (nd.Parent != null)
            {
                if (nd.Parent.Level == 0)
                {
                    return;
                }
                nd.Move(NodeMoveEnum.Out);
                var rowc = nd.Row;
                var rowp = nd.Parent.Row;
                rowc[1] = rowp[0];

                var nodes = nd.Nodes;
                foreach (var cn in nodes)
                {
                    cn.Row[1] = rowc[0];
                }
                nd.EnsureVisible();
                c1FlexGrid1.Focus();
                UpdateFormula();
            }  

        }
        /// <summary>
        /// 下移 一级
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public override void Yiji_x()
        {
            if (c1FlexGrid1.Rows.Count <= 1)
                return;
            // get current row//s node
            Node nd = c1FlexGrid1.Rows[c1FlexGrid1.Row].Node;
            // 上一个节点
            if (nd.Level == 0)
            {
                return;
            }
            nd.Move(NodeMoveEnum.In);

            if (nd.PrevNode != null)
            {
                var rowc = nd.Row;
                var rowp = nd.PrevNode.Row;
                var nodes = nd.Nodes;
                rowc[1] = rowp[1];
                foreach (var cn in nodes)
                {
                    cn.Row[1] = rowc[0];
                }
            }
            else
            {
                var rowc = nd.Row;
                var rowp = nd.Parent.Row;
                var nodes = nd.Nodes;
                rowc[1] = rowp[0];
                foreach (var cn in nodes)
                {
                    cn.Row[1] = rowc[0];
                }
            }
            nd.EnsureVisible();
            c1FlexGrid1.Focus();
            UpdateFormula();
        }
        /// <summary>
        /// 上移
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public override void Paixv_s()
        {
            if (c1FlexGrid1.Rows.Count <= 1)
                return;
            // get current row//s node
            Node nd = c1FlexGrid1.Rows[c1FlexGrid1.Row].Node;

            nd.Move(NodeMoveEnum.Up);

            nd.EnsureVisible();
            c1FlexGrid1.Focus();
            UpdateFormula();
        }
        /// <summary>
        /// 下移
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public override void Paixv_x()
        {
            if (c1FlexGrid1.Rows.Count <= 1)
                return;
            // get current row//s node
            Node nd = c1FlexGrid1.Rows[c1FlexGrid1.Row].Node;

            nd.Move(NodeMoveEnum.Down);
            nd.EnsureVisible();
            c1FlexGrid1.Focus();
            UpdateFormula();
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public override void Delete_one()
        {
            // get current node
            Node nd = null;
            if (0 < c1FlexGrid1.Rows.Count && 0 <= c1FlexGrid1.Row && c1FlexGrid1.Row < c1FlexGrid1.Rows.Count)
            {
                nd = c1FlexGrid1.Rows[c1FlexGrid1.Row].Node;
            }

            if (nd != null)
            {

                if (!MsgHelper.Confirm("是否删除选中信息，子节点将一起删除"))
                {
                    return;
                }

                #if EASYWAY
			        // easy way:
			        nd.RemoveNode();
                #else
                // slightly harder way:
                CellRange rg = nd.GetCellRange();
                c1FlexGrid1.Rows.RemoveRange(rg.TopRow, rg.BottomRow - rg.TopRow + 1);
                #endif
                // done
                UpdateFormula();
                c1FlexGrid1.Focus();
            }

        }

        // delegate used for setting DataTable values
        public delegate void ValueSetter(int r, int c, object value);
        private void SetValue(int r, int c, object value)
        {
            c1FlexGrid1.Rows[r][c] = value;
        }

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public override void ToExcel()
        {
            SaveFileDialog dlg = new SaveFileDialog();
            dlg.DefaultExt = "xlsx";
            dlg.FileName = "*.xlsx";
            if (dlg.ShowDialog() != DialogResult.OK)
                return;

            // save grid as sheet in the book
            //FileFlags flags =FileFlags.IncludeFixedCells ;
            //c1FlexGrid1.SaveGrid(dlg.FileName, FileFormatEnum.Excel, flags);

            int rs = c1FlexGrid1.Rows.Count;
            int cs = c1FlexGrid1.Cols.Count;

            for (int r = 1; r < rs; r++)
            {
                for (int c = 6; c <= 18; c++)
                {
                    if ((c > 9 && c < 15) || c == 16 || c > 18) 
                    {
                        continue;
                    }
                    object val = null;
                    try
                    {
                        val = c1FlexGrid1.Evaluate(r, c);
                    }
                    catch (Exception x)
                    {
                        val = "ERR: " + x.Message;
                    }
                    this.Invoke(new ValueSetter(SetValue), new object[] { r, c, val });
                }
            }
           
            c1FlexGrid1.SaveExcel(dlg.FileName, "sheet01",
            FileFlags.VisibleOnly | FileFlags.IncludeFixedCells | FileFlags.AsDisplayed | FileFlags.Outline | FileFlags.IncludeMergedRanges);

        }

        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public override void SaveDate()
        {
            string t2Path = dirPath + "\\t11.json";
            if (File.Exists(t2Path))
            {
                var content = System.IO.File.ReadAllText(t2Path, System.Text.Encoding.UTF8);
                if (!String.IsNullOrEmpty(content))
                {
                    GlobalParam.allrpms2_1 = JsonConvert.DeserializeObject<List<treeItem_2_1>>(content);
                }
            }

            List<treeItem_2_2> treeItem22S = new List<treeItem_2_2>();
            int rs = c1FlexGrid1.Rows.Count;
            for (int r = 1; r < rs; r++)
            {
                Node nd = c1FlexGrid1.Rows[r].Node;
                if (nd.Data.ToString().StartsWith("root"))
                {
                    string cy = nd.Row[3].ToString().Replace("年", "");
                    int nindex = nd.Row.Index + 1;
                    string nextr = c1FlexGrid1.Evaluate(nindex, 18).ToString();
                    var sing25 = GlobalParam.allrpms2_1.SingleOrDefault(d => d.nianf.Equals(cy));
                    if (sing25 != null)
                    {
                        sing25.Caption1 = nextr;
                        //int sindex = GlobalParam.allrpms2_1.IndexOf(sing25);
                        //GlobalParam.allrpms2_1[sindex] = sing25;
                    }

                    treeItem_2_2 stree = Table2List(nd);
                    treeItem22S.Add(stree);
                }
            }

            string treeitems = JsonConvert.SerializeObject(treeItem22S);
            string t1Path = dirPath + "\\t22.json";
            File.WriteAllText(t1Path, treeitems);

            string wtreeitems = JsonConvert.SerializeObject(GlobalParam.allrpms2_1);
            string wt1Path = dirPath + "\\t11.json";
            File.WriteAllText(wt1Path, wtreeitems);

        }

        public treeItem_2_2 Table2List(Node nd)
        {
            // List<treeItem_1_2> rtreeitems = new List<treeItem_1_2>();

            var cnodes = nd.Nodes;
            var row = nd.Row;
            var ttree = new treeItem_2_2(nd.Level,
                row[2] == null ? " ": row[2].ToString(),
                row[3] == null ? " " : row[3].ToString(),
                row[4] == null ? " " : row[4].ToString(),
                row[5] == null ? " " : row[5].ToString(),
                row[6] == null ? " " : row[6].ToString(),
                row[7] == null ? " " : row[7].ToString(),
                row[8] == null ? " " : row[8].ToString(),
                row[9] == null ? " " : row[9].ToString(),
                row[10] == null ? " " : row[10].ToString(),
                row[11] == null ? " " : row[11].ToString(),
                row[12] == null ? " " : row[12].ToString(),
                row[13] == null ? " " : row[13].ToString(),
                row[14] == null ? " " : row[14].ToString(),
                row[15] == null ? " " : row[15].ToString(),
                row[16] == null ? " " : row[16].ToString(),
                row[17] == null ? " " : row[17].ToString(),
                row[18] == null ? " " : row[18].ToString(),
                row[20] == null ? Convert.ToDateTime("2000/1/1 0:00:00") : Convert.ToDateTime(row[20].ToString()),
                row[19] == null ? " " : row[19].ToString(),
                row[0].ToString(), row[1].ToString());

            if (cnodes.Any())
            {
                foreach (var c in cnodes)
                {
                    ttree.AddChildrens(Table2List(c));
                }
            }
            return ttree;
        }


        #endregion

        private string Getfumaler(int index)
        {
            var rem = index % 26 - fixc;
            var s = (char)((int)'A' + rem);
            return s + "";
        }

        private void UpdateFormula()
        {
            int rs = c1FlexGrid1.Rows.Count;
            int cs = c1FlexGrid1.Cols.Count;

            for (int r = 1; r < rs; r++)
            {

                Node nd = c1FlexGrid1.Rows[r].Node;
                if (nd.Data.ToString().StartsWith("root"))
                {
                    var rng1 = c1FlexGrid1.GetCellRange(r, 1, r, headstrs_2_2.Length - 1);
                    var newStyle1 = c1FlexGrid1.Styles.Add(null);
                    newStyle1.MergeWith(rng1.StyleDisplay);
                    rng1.Style = newStyle1;
                    newStyle1.BackColor = Color.LightBlue;
                    continue;
                }
                var nodes = nd.Nodes;

                //J

                String fum_J = "=";
                String fum_I = "=";
                String fum_H = "=";
                String fum_G = "=";
                String fum_N = "=";
                String fum_SY = "=";
                int cindexK = headstrs_2_2.FindIndex(d => d.Equals(headstrs_2_2[10]));
                int cindexJ = headstrs_2_2.FindIndex(d => d.Equals(headstrs_2_2[9]));
                int cindexI = headstrs_2_2.FindIndex(d => d.Equals(headstrs_2_2[8]));
                int cindexH = headstrs_2_2.FindIndex(d => d.Equals(headstrs_2_2[7]));
                int cindexG = headstrs_2_2.FindIndex(d => d.Equals(headstrs_2_2[6]));
                int cindexN = headstrs_2_2.FindIndex(d => d.Equals(headstrs_2_2[18]));
                int cindexSY = headstrs_2_2.FindIndex(d => d.Equals(headstrs_2_2[17]));
                List<string> indexarr_J = new List<string>();
                List<string> indexarr_I = new List<string>();
                List<string> indexarr_H = new List<string>();
                List<string> indexarr_N = new List<string>();
                string indexarr_G = "";
                if (nodes != null && nodes.Any())
                {
                    foreach (var n in nodes)
                    {
                        indexarr_J.Add(Getfumaler(cindexJ) + n.Row.Index);
                        indexarr_I.Add(Getfumaler(cindexI) + n.Row.Index);
                        indexarr_H.Add(Getfumaler(cindexH) + n.Row.Index);
                        indexarr_N.Add(Getfumaler(cindexN) + n.Row.Index);
                    }
                    indexarr_G = (Getfumaler(cindexG + 2) + nd.Row.Index) + "/" +
                            (Getfumaler(cindexG + 1) + nd.Row.Index);
                    fum_J += String.Join("+", indexarr_J);
                    fum_I += String.Join("+", indexarr_I);
                    fum_H += String.Join("+", indexarr_H);
                    fum_N += String.Join("+", indexarr_N);
                    fum_G += indexarr_G;
                    c1FlexGrid1[r, cindexJ] = fum_J;
                    c1FlexGrid1[r, cindexI] = fum_I;
                    c1FlexGrid1[r, cindexH] = fum_H;
                    c1FlexGrid1[r, cindexG] = fum_G;
                    c1FlexGrid1[r, cindexN] = fum_N;

                    // var rng = c1FlexGrid1.GetCellRange(r, cindexK, r, cindexK + 3);
                    var rng = c1FlexGrid1.GetCellRange(r, cindexK, r, cindexK);
                    var newStyle = c1FlexGrid1.Styles.Add(null);
                    newStyle.MergeWith(rng.StyleDisplay);
                    rng.Style = newStyle;
                    newStyle.DataType = typeof(string);
                    newStyle.BackColor = Color.LightSalmon;

                    string dfum = String.Format("=MIND({0}{1}:{2}{3})", Getfumaler(cindexK), nodes.First().Row.Index,
                        Getfumaler(cindexK), nodes.Last().Row.Index);
                    c1FlexGrid1.Rows[r][cindexK] = dfum;

                    var rng1 = c1FlexGrid1.GetCellRange(r, 1, r, headstrs_2_2.Length-1);
                    var newStyle1 = c1FlexGrid1.Styles.Add(null);
                    newStyle1.MergeWith(rng1.StyleDisplay);
                    rng1.Style = newStyle1;
                    newStyle1.BackColor = Color.LightBlue;
                }
                else
                {
                    if (r > 1)
                    {
                        int cindexJ_2 = cindexJ - 1;
                        fum_J += Getfumaler(cindexJ_2) + nd.Row.Index + "*12";

                        int cindexI_2 = cindexI - 1;
                        int cindexI_3 = cindexI - 2;

                        fum_I += Getfumaler(cindexI_2) + nd.Row.Index + "*" +
                                 Getfumaler(cindexI_3) + nd.Row.Index;
                        // - 1
                        int indexStartY = cindexSY - 7;
                        if (nd.Row[indexStartY] != null && !String.IsNullOrEmpty(nd.Row[indexStartY].ToString()))
                        {
                            DateTime cendyear = Convert.ToDateTime(nd.Row[cindexSY + 3]);
                            DateTime cudate = Convert.ToDateTime(nd.Row[indexStartY]);
                            if (cudate.Year == cendyear.Year)
                            {
                                //int alldays = new DateTime(cyaer, 12, 31).DayOfYear;
                                //int cdays = cudate.DayOfYear;
                                // double syue = Math.Round(((alldays - cdays)/30.0), 6, MidpointRounding.AwayFromZero);
                                // double syue = ((alldays - cdays) / 30.0);
                                fum_SY += String.Format("({0}-{1})/30", Getfumaler(cindexSY + 3) + nd.Row.Index,
                                    Getfumaler(indexStartY) + nd.Row.Index);
                                c1FlexGrid1[r, cindexSY] = fum_SY;
                            }
                            else
                            {
                                fum_SY += 12;
                                c1FlexGrid1[r, cindexSY] = fum_SY;
                            }
                        }
                        // -2
                        int tineg = cindexN - 10;
                        int tinek = cindexN - 6;
                        int tinel = cindexN - 5;
                        int tinem = cindexN - 4;
                        int tinen = cindexN - 3;
                        int tineo = cindexN - 2;
                        int tinep = cindexN - 1;

                        // =(G13*(1-K13)*L13+G13*K13*M13)*P13+N13*O13
                        fum_N += String.Format("({0}*(1-{1})*{2}+{3}*{4}*{5})*{6}+{7}*{8}",
                            Getfumaler(tineg) + nd.Row.Index,
                            Getfumaler(tinek) + nd.Row.Index,
                            Getfumaler(tinel) + nd.Row.Index,
                            Getfumaler(tineg) + nd.Row.Index,
                            Getfumaler(tinek) + nd.Row.Index,
                            Getfumaler(tinem) + nd.Row.Index,
                            Getfumaler(tinep) + nd.Row.Index,
                            Getfumaler(tinen) + nd.Row.Index,
                            Getfumaler(tineo) + nd.Row.Index);

                        c1FlexGrid1[r, cindexJ] = fum_J;
                        c1FlexGrid1[r, cindexI] = fum_I;
                        if (nd.Row[tinek] != null && !String.IsNullOrEmpty(nd.Row[tinek].ToString()) &&
                            nd.Row[tinel] != null && !String.IsNullOrEmpty(nd.Row[tinel].ToString()) &&
                            nd.Row[tinem] != null && !String.IsNullOrEmpty(nd.Row[tinem].ToString()) &&
                            nd.Row[tineo] != null && !String.IsNullOrEmpty(nd.Row[tineo].ToString()))
                        {
                            if (nd.Row[tinek].ToString().Trim().Length > 0 &&
                                nd.Row[tinel].ToString().Trim().Length > 0 &&
                                nd.Row[tinem].ToString().Trim().Length > 0)
                            {

                                DateTime cendyear = Convert.ToDateTime(nd.Row[cindexSY + 3]);
                                DateTime cudate = Convert.ToDateTime(nd.Row[indexStartY]);
                                if (cudate.Year == cendyear.Year)
                                {
                                    c1FlexGrid1[r, cindexN] = fum_N;
                                }
                                else
                                {                                    
                                    //=(G5*(1-K5)*(1-L5)+G5*K5*(1-M5))*P5
                                    String fum_mm = "=" + String.Format("({0}*(1-{1})*(1-{2})+{3}*{4}*(1-{5}))*{6}",
                                        Getfumaler(tineg) + (nd.Row.Index - preyearindex),
                                        Getfumaler(tinek) + (nd.Row.Index - preyearindex),
                                        Getfumaler(tinel) + (nd.Row.Index - preyearindex),
                                        Getfumaler(tineg) + (nd.Row.Index - preyearindex),
                                        Getfumaler(tinek) + (nd.Row.Index - preyearindex),
                                        Getfumaler(tinem) + (nd.Row.Index - preyearindex),
                                        Getfumaler(tinep) + (nd.Row.Index - preyearindex));
                                    c1FlexGrid1[r, tinen] = fum_mm;
                                    c1FlexGrid1[r, cindexN] = fum_N;
                                }
                            }
                        }
                     
                        if (!String.IsNullOrEmpty(c1FlexGrid1[r, cindexG].ToString()))
                        {
                            if (c1FlexGrid1[r, cindexG].ToString().StartsWith("="))
                            {
                                c1FlexGrid1[r, cindexG] = 0;
                            }
                        }
                        if (!String.IsNullOrEmpty(c1FlexGrid1[r, cindexH].ToString()))
                        {
                            if (c1FlexGrid1[r, cindexH].ToString().StartsWith("="))
                            {
                                c1FlexGrid1[r, cindexH] = 0;
                            }
                        }

                    }
                }

                //var rng = c1FlexGrid1.GetCellRange(r, 0);
                //// create a brand new style for this cell,
                //// initialize it from the original style
                //var newStyle = c1FlexGrid1.Styles.Add(null);
                //newStyle.MergeWith(rng.StyleDisplay);
                //// assign the new style to the cell
                //rng.Style = newStyle;
                //newStyle.BackColor = Color.RoyalBlue;
                c1FlexGrid1[r, 2] = r;
            }

        }

        public override void RefreshData()
        {
            this.FormW_Load(null, null);
        }

        public override void SetBackColor(Color c)
        {
            CellRange rg = c1FlexGrid1.Selection;
            var newStyle = c1FlexGrid1.Styles.Add(null);
            newStyle.MergeWith(rg.StyleDisplay);
            rg.Style = newStyle;
            newStyle.BackColor = c;
        }

    }
}
