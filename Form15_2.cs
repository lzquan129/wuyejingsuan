using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using DevExpress.Data.Extensions;
using C1.Win.TreeView;
using Newtonsoft.Json;

namespace 物业精算
{
    /// <summary>
    /// 基础物业
    /// </summary>
    public partial class Form15_2 : FormBase
    {

        public string dirPath = "";

        public string[] headstrs_11_1 = new string[]
        {
            "主键", "序号", "科目名称", "预算月度", "预算年度", "预算月度(不含税)", "预算年度(不含税)", "销项税", "进项税"
        };

        public Form15_2()
        {
            formid = GlobalParam.openIds[32];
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
            GlobalParam.mfrm.c1Command2.Enabled = false;
            GlobalParam.mfrm.c1Command3.Enabled = false;
            GlobalParam.mfrm.c1Command5.Enabled = false;
            GlobalParam.mfrm.c1Command4.Enabled = false;
            GlobalParam.mfrm.c1Command7.Enabled = false;
            GlobalParam.mfrm.c1Command8.Enabled = false;
            GlobalParam.mfrm.c1Command11.Enabled = false;
            GlobalParam.mfrm.c1Command12.Enabled = false;
            GlobalParam.mfrm.c1Command13.Enabled = false;
            GlobalParam.mfrm._lblAddress.Text = address;
            GlobalParam.mfrm._txtFormula.Text = text;
        }


        private void FormW_Load(object sender, EventArgs e)
        {
            dirPath = GlobalParam.curtpath;

            if (!Directory.Exists(dirPath))
            {
                Directory.CreateDirectory(dirPath);
            }

            //string t1Path = dirPath + "\\t1.json";
            //var content = System.IO.File.ReadAllText(t1Path, System.Text.Encoding.UTF8);
            //if (!String.IsNullOrEmpty(content))
            //{
            //    rpms = JsonConvert.DeserializeObject<treeItem_1_1>(content);
            //}       
            string t1Path = dirPath + "\\opendata\\t152.json";
            if (File.Exists(t1Path))
            {
                var content = System.IO.File.ReadAllText(t1Path, System.Text.Encoding.UTF8);
                if (!String.IsNullOrEmpty(content))
                {
                    var trpms = JsonConvert.DeserializeObject<List<treeItem_11_1>>(content);
                    if (trpms != null && trpms.Count > 0)
                    {
                        for (int i = 0; i < trpms.Count; i++)
                        {
                            int findex = GlobalParam.allrpms15_2.FindIndex(t => t.uuid.Equals(trpms[i].uuid));
                            GlobalParam.allrpms15_2[findex] = trpms[i];
                        }
                    }
                }
            }

            InitFlexgrid();
        }

        private void InitFlexgrid()
        {
            c1FlexGrid1.SelectionMode = SelectionModeEnum.CellRange;
            c1FlexGrid1.FocusRect = FocusRectEnum.Light;

            c1FlexGrid1.Styles.Highlight.ForeColor = Color.Black;
            // c1FlexGrid1.Styles.Highlight.BackColor = Color.LightBlue;
            c1FlexGrid1.Styles.Highlight.Border.Color = Color.LimeGreen;
            c1FlexGrid1.Styles.Normal.Border.Style = BorderStyleEnum.Flat;
            c1FlexGrid1.Styles.Normal.Border.Color = Color.Black;

            c1FlexGrid1.Rows.Count = 1;
            c1FlexGrid1.Cols.Count = 9;
            c1FlexGrid1.Cols.Fixed = 0;
            c1FlexGrid1.ExtendLastCol = false;
            c1FlexGrid1.Cols[0].Name = headstrs_11_1[0];
            c1FlexGrid1.Cols[0].Caption = headstrs_11_1[0];
            c1FlexGrid1.Cols[1].Name = headstrs_11_1[1];
            c1FlexGrid1.Cols[1].Caption = headstrs_11_1[1];
            c1FlexGrid1.Cols[2].Name = headstrs_11_1[2];
            c1FlexGrid1.Cols[2].Caption = headstrs_11_1[2];
            c1FlexGrid1.Cols[3].Name = headstrs_11_1[3];
            c1FlexGrid1.Cols[3].Caption = headstrs_11_1[3];
            c1FlexGrid1.Cols[4].Name = headstrs_11_1[4];
            c1FlexGrid1.Cols[4].Caption = headstrs_11_1[4];
            c1FlexGrid1.Cols[5].Name = headstrs_11_1[5];
            c1FlexGrid1.Cols[5].Caption = headstrs_11_1[5];
            c1FlexGrid1.Cols[6].Name = headstrs_11_1[6];
            c1FlexGrid1.Cols[6].Caption = headstrs_11_1[6];
            c1FlexGrid1.Cols[7].Name = headstrs_11_1[7];
            c1FlexGrid1.Cols[7].Caption = headstrs_11_1[7];
            c1FlexGrid1.Cols[8].Name = headstrs_11_1[8];
            c1FlexGrid1.Cols[8].Caption = headstrs_11_1[8];

            c1FlexGrid1.Cols[3].Visible= false;
            c1FlexGrid1.Cols[0].Visible = false;
            c1FlexGrid1.Cols[4].Visible = false;
            c1FlexGrid1.Cols[6].Visible = false;
            c1FlexGrid1.Cols[5].Visible = false;
            c1FlexGrid1.Cols[1].Visible = false;

            /*var col = c1FlexGrid1.Cols[5];
            col.DataType = typeof(DateTime);
            col.Format = "d";
            col.MinWidth = 100;
            col.MaxWidth = 120;

            col = c1FlexGrid1.Cols[6];
            col.DataType = typeof(DateTime);
            col.Format = "d";
            col.MinWidth = 100;
            col.MaxWidth = 120;*/

            var col = c1FlexGrid1.Cols[3];
            col.DataType = typeof(string);
            col.Format = "N2";

            col = c1FlexGrid1.Cols[4];
            col.DataType = typeof(string);
            col.Format = "N2";

            col = c1FlexGrid1.Cols[5];
            col.DataType = typeof(string);
            col.Format = "N2";

            col = c1FlexGrid1.Cols[6];
            col.DataType = typeof(string);
            col.Format = "N2";

            col = c1FlexGrid1.Cols[7];
            col.DataType = typeof(string);
            col.Format = "N2";

            col = c1FlexGrid1.Cols[8];
            col.DataType = typeof(string);
            col.Format = "N2";

            col = c1FlexGrid1.Cols[0];
            col.Width = 1;

            // other
            c1FlexGrid1.AllowResizing = AllowResizingEnum.Both;
            //c1FlexGrid1.SelectionMode = SelectionModeEnum.Cell;
            c1FlexGrid1.AllowMerging = AllowMergingEnum.None;

            PopulateGrid();
            c1FlexGrid1.AutoSizeCols();
        }

        #region  初始化

        public void PopulateGrid()
        {
            c1FlexGrid1.Rows.Count = GlobalParam.allrpms15_2.Count + 1;
            /*String fum_D = "=";
            String fum_E = "=";
            String fum_F = "=";
            String fum_G = "=";
            int cindexD = headstrs_11_1.FindIndex(d => d.Equals(headstrs_11_1[3]));
            int cindexE = headstrs_11_1.FindIndex(d => d.Equals(headstrs_11_1[4]));
            int cindexF = headstrs_11_1.FindIndex(d => d.Equals(headstrs_11_1[5]));
            int cindexG = headstrs_11_1.FindIndex(d => d.Equals(headstrs_11_1[6]));*/
            

            if (GlobalParam.allrpms15_2.Count > 0)
            {
                for (int i = 0; i < GlobalParam.allrpms15_2.Count; i++)
                {
                    c1FlexGrid1.Rows[i + 1][headstrs_11_1[0]] = GlobalParam.allrpms15_2[i].uuid;
                    c1FlexGrid1.Rows[i + 1][headstrs_11_1[1]] = GlobalParam.allrpms15_2[i].xvhao;
                    c1FlexGrid1.Rows[i + 1][headstrs_11_1[2]] = GlobalParam.allrpms15_2[i].kmmc;
                    c1FlexGrid1.Rows[i + 1][headstrs_11_1[3]] = GlobalParam.allrpms15_2[i].bhyd;
                    c1FlexGrid1.Rows[i + 1][headstrs_11_1[4]] = GlobalParam.allrpms15_2[i].bhnd;
                    c1FlexGrid1.Rows[i + 1][headstrs_11_1[5]] = GlobalParam.allrpms15_2[i].bhydnr;
                    c1FlexGrid1.Rows[i + 1][headstrs_11_1[6]] = GlobalParam.allrpms15_2[i].bhndnr;
                    c1FlexGrid1.Rows[i + 1][headstrs_11_1[7]] = GlobalParam.allrpms15_2[i].bhydxr;
                    c1FlexGrid1.Rows[i + 1][headstrs_11_1[8]] = GlobalParam.allrpms15_2[i].bhndxr;

                    /*if (i == 0)
                    {
                        c1FlexGrid1.Rows[i + 1][headstrs_11_1[7]] = GlobalParam.allrpms15_2[i].bhydxr;
                        c1FlexGrid1.Rows[i + 1][headstrs_11_1[8]] = GlobalParam.allrpms15_2[i].bhndxr;
                    }
                    else
                    {
                        double r7 = double.Parse(GlobalParam.allrpms15_2[i].bhyd) - double.Parse(GlobalParam.allrpms15_2[i].bhydnr);
                        c1FlexGrid1.Rows[i + 1][headstrs_11_1[7]] = r7.ToString();
                        double r8 = double.Parse(GlobalParam.allrpms15_2[i].bhnd) - double.Parse(GlobalParam.allrpms15_2[i].bhndnr);
                        c1FlexGrid1.Rows[i + 1][headstrs_11_1[8]] = r8.ToString();
                    }*/
                }

                /*var rng = c1FlexGrid1.GetCellRange(1, 5, 1, 6);
                var newStyle = c1FlexGrid1.Styles.Add(null);
                newStyle.MergeWith(rng.StyleDisplay);
                rng.Style = newStyle;
                newStyle.DataType = typeof(string);
                newStyle.BackColor = Color.LightSalmon;*/
                //c1FlexGrid1.Rows[1][5] = "=MIND(F2:F4)";
                //c1FlexGrid1.Rows[1][6] = "=MAXD(G2:G4)";
            }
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
                row[12] = uuid;
            }
            // c1FlexGrid1.Rows.Insert(c1FlexGrid1.Row);
            c1FlexGrid1.Focus();
            // UpdateFormula();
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
                row[12] = uuid;
            }
            // c1FlexGrid1.Rows.Insert(c1FlexGrid1.Row);
            c1FlexGrid1.Focus();
            // UpdateFormula();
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
                row[12] = uuid;
            }
            // c1FlexGrid1.Rows.Insert(c1FlexGrid1.Row);
            c1FlexGrid1.Focus();
            // UpdateFormula();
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
                // UpdateFormula();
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
            // UpdateFormula();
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
            // UpdateFormula();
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
            // UpdateFormula();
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
                //  UpdateFormula();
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
                for (int c = 3; c <= 4; c++)
                {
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
            List<treeItem_11_1> alltree11 = new List<treeItem_11_1>();
            for (int i = 1; i < c1FlexGrid1.Rows.Count; i++)
            {
                var row = c1FlexGrid1.Rows[i];
                var ttree = new treeItem_11_1(row[0] == null ? " " : row[0].ToString(),
                    row[1] == null ? " " : row[1].ToString(),
                    row[2] == null ? " " : row[2].ToString(),
                    row[3] == null ? " " : row[3].ToString(),
                    row[4] == null ? " " : row[4].ToString(),
                    row[5] == null ? " " : row[5].ToString(),
                    row[6] == null ? " " : row[6].ToString(),
                    row[7] == null ? " " : row[7].ToString(),                    
                    row[8] == null ? " " : row[8].ToString());
                alltree11.Add(ttree);
            }
            string treeitems = JsonConvert.SerializeObject(alltree11);
            string t1Path = dirPath + "opendata\\t152.json";
            File.WriteAllText(t1Path, treeitems);

            string rt1Path = dirPath + "\\opendata\\t151.json";
            if (File.Exists(rt1Path))
            {
                var content = System.IO.File.ReadAllText(rt1Path, System.Text.Encoding.UTF8);
                if (!String.IsNullOrEmpty(content))
                {
                    var trpms = JsonConvert.DeserializeObject<treeItem_11_2>(content);

                    string row18 = c1FlexGrid1.Evaluate(11, 7).ToString();
                    string row19 = c1FlexGrid1.Evaluate(11, 8).ToString();                   
                   

                    GetXMLData(trpms as treeItem_11_2, trpms.Plevel,row18,row19);

                    string htreeitems = JsonConvert.SerializeObject(trpms);                    
                    File.WriteAllText(rt1Path, htreeitems);                   
                }
            }            

            
        }

        private void GetXMLData(treeItem_11_2 node, int level,string cap7,string cap8)
        {                               
            List<treeItem_11_2> cnodes = node.GetChidchrens(node.id);

            if(node.Caption2.Contains("T1212年度进项税"))
            {
                node.Caption8 = cap8;
            }

            if (node.Caption2.Contains("T1211年度销项税"))
            {
                node.Caption8 = cap7;
            }                       

            // if this node has children, get them as well
            if (cnodes.Count > 0)
            {
                // recurse to get children
                foreach (treeItem_11_2 child in node.GetChidchrens(node.id))
                {
                    treeItem_11_2 tchild = child as treeItem_11_2;
                    GetXMLData(tchild, tchild == null ? level + 1 : tchild.Plevel,cap7,cap8);
                }

            }
        }

        //public treeItem_1_2 Table2List(Node nd)
        //{
        //    // List<treeItem_1_2> rtreeitems = new List<treeItem_1_2>();

        //    var cnodes = nd.Nodes;
        //    var row = nd.Row;
        //    var ttree = new treeItem_1_2(nd.Level,
        //        row[2] == null ? " ": row[2].ToString(),
        //        row[3] == null ? " " : row[3].ToString(),
        //        row[4] == null ? " " : row[4].ToString(),
        //        row[5] == null ? " " : row[5].ToString(),
        //        row[6] == null ? " " : row[6].ToString(),
        //        row[7] == null ? " " : row[7].ToString(),
        //        row[8] == null ? " " : row[8].ToString(),
        //        row[9] == null ? " " : row[9].ToString(),
        //        row[10] == null ? " " : row[10].ToString(),
        //        row[11] == null ? " " : row[11].ToString(),
        //        row[12] == null ? " " : row[12].ToString(),
        //        row[0].ToString(), row[1].ToString());

        //    if (cnodes.Any())
        //    {
        //        foreach (var c in cnodes)
        //        {
        //            ttree.AddChildrens(Table2List(c));
        //        }
        //    }
        //    return ttree;
        //}


        #endregion

        private void Form1_1_Activated(object sender, EventArgs e)
        {
            PopulateGrid();
        }

        public override void RefreshData()
        {
            PopulateGrid();
        }


        //private string Getfumaler(int index)
        //{
        //    var rem = index % 26;
        //    var s = (char)((int)'A' + rem);
        //    return s + "";
        //}

        //private void UpdateFormula()
        //{
        //    int rs = c1FlexGrid1.Rows.Count;
        //    int cs = c1FlexGrid1.Cols.Count;

        //    for (int r = 1; r < rs; r++)
        //    {

        //        Node nd = c1FlexGrid1.Rows[r].Node;
        //        var nodes = nd.Nodes;

        //        //J

        //        String fum_J = "=";
        //        String fum_I = "=";
        //        String fum_H = "=";
        //        String fum_G = "=";
        //        int cindexJ = headstrs_1_2.FindIndex(d => d.Equals(headstrs_1_2[9]));
        //        int cindexI = headstrs_1_2.FindIndex(d => d.Equals(headstrs_1_2[8]));
        //        int cindexH = headstrs_1_2.FindIndex(d => d.Equals(headstrs_1_2[7]));
        //        int cindexG = headstrs_1_2.FindIndex(d => d.Equals(headstrs_1_2[6]));
        //        List<string> indexarr_J = new List<string>();
        //        List<string> indexarr_I = new List<string>();
        //        List<string> indexarr_H = new List<string>();
        //        string indexarr_G = "";
        //        if (nodes != null && nodes.Any())
        //        {
        //            foreach (var n in nodes)
        //            {
        //                indexarr_J.Add(Getfumaler(cindexJ) + n.Row.Index);
        //                indexarr_I.Add(Getfumaler(cindexI) + n.Row.Index);
        //                indexarr_H.Add(Getfumaler(cindexH) + n.Row.Index);
        //            }
        //            indexarr_G = (Getfumaler(cindexG + 2) + nd.Row.Index) + "/" +
        //                    (Getfumaler(cindexG + 1) + nd.Row.Index);
        //            fum_J += String.Join("+", indexarr_J);
        //            fum_I += String.Join("+", indexarr_I);
        //            fum_H += String.Join("+", indexarr_H);
        //            fum_G += indexarr_G;
        //            c1FlexGrid1[r, cindexJ] = fum_J;
        //            c1FlexGrid1[r, cindexI] = fum_I;
        //            c1FlexGrid1[r, cindexH] = fum_H;
        //            c1FlexGrid1[r, cindexG] = fum_G;
        //        }
        //        else
        //        {
        //            if (r > 1)
        //            {
        //                int cindexJ_2 = cindexJ - 1;
        //                fum_J += Getfumaler(cindexJ_2) + nd.Row.Index + "*12";

        //                int cindexI_2 = cindexI - 1;
        //                int cindexI_3 = cindexI - 2;

        //                fum_I += Getfumaler(cindexI_2) + nd.Row.Index + "*" +
        //                         Getfumaler(cindexI_3) + nd.Row.Index;
        //                c1FlexGrid1[r, cindexJ] = fum_J;
        //                c1FlexGrid1[r, cindexI] = fum_I;

        //                if (!String.IsNullOrEmpty(c1FlexGrid1[r, cindexG].ToString()))
        //                {
        //                    if (c1FlexGrid1[r, cindexG].ToString().StartsWith("="))
        //                    {
        //                        c1FlexGrid1[r, cindexG] = 0;
        //                    }
        //                }
        //                if (!String.IsNullOrEmpty(c1FlexGrid1[r, cindexH].ToString()))
        //                {
        //                    if (c1FlexGrid1[r, cindexH].ToString().StartsWith("="))
        //                    {
        //                        c1FlexGrid1[r, cindexH] = 0;
        //                    }
        //                }

        //            }
        //        }
        //        c1FlexGrid1[r, 2] = r;
        //    }
        //}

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
