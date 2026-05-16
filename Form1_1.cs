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
    public partial class Form1_1 : FormBase
    {

        public string dirPath = "";

        public string[] headstrs_1_1 = new string[]
        {
            "主键", "序号", "科目名称", "饱和月度", "饱和年度", "起始时间", "截止时间" 
        };

        public Form1_1()
        {
            formid = GlobalParam.defaultIds[1];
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
            string t1Path = dirPath + "\\t1.json";
            if (File.Exists(t1Path))
            {
                var content = System.IO.File.ReadAllText(t1Path, System.Text.Encoding.UTF8);
                if (!String.IsNullOrEmpty(content))
                {
                    var trpms = JsonConvert.DeserializeObject<List<treeItem_1_1>>(content);
                    if (trpms != null && trpms.Count > 0)
                    {
                        for (int i = 0; i < trpms.Count; i++)
                        {
                            int findex = GlobalParam.allrpms1_1.FindIndex(t => t.uuid.Equals(trpms[i].uuid));
                            GlobalParam.allrpms1_1[findex] = trpms[i];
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
            c1FlexGrid1.Cols.Count = 7;
            c1FlexGrid1.Cols.Fixed = 0;
            c1FlexGrid1.ExtendLastCol = false;
            c1FlexGrid1.Cols[0].Name = headstrs_1_1[0];
            c1FlexGrid1.Cols[0].Caption = headstrs_1_1[0];
            c1FlexGrid1.Cols[1].Name = headstrs_1_1[1];
            c1FlexGrid1.Cols[1].Caption = headstrs_1_1[1];
            c1FlexGrid1.Cols[2].Name = headstrs_1_1[2];
            c1FlexGrid1.Cols[2].Caption = headstrs_1_1[2];
            c1FlexGrid1.Cols[3].Name = headstrs_1_1[3];
            c1FlexGrid1.Cols[3].Caption = headstrs_1_1[3];
            c1FlexGrid1.Cols[4].Name = headstrs_1_1[4];
            c1FlexGrid1.Cols[4].Caption = headstrs_1_1[4];
            c1FlexGrid1.Cols[5].Name = headstrs_1_1[5];
            c1FlexGrid1.Cols[5].Caption = headstrs_1_1[5];
            c1FlexGrid1.Cols[6].Name = headstrs_1_1[6];
            c1FlexGrid1.Cols[6].Caption = headstrs_1_1[6];

            var col = c1FlexGrid1.Cols[5];
            col.DataType = typeof(DateTime);
            col.Format = "d";
            col.MinWidth = 100;
            col.MaxWidth = 120;

            col = c1FlexGrid1.Cols[6];
            col.DataType = typeof(DateTime);
            col.Format = "d";
            col.MinWidth = 100;
            col.MaxWidth = 120;

            col = c1FlexGrid1.Cols[3];
            col.DataType = typeof(string);
            col.Format = "N2";

            col = c1FlexGrid1.Cols[4];
            col.DataType = typeof(string);
            col.Format = "N2";

            col = c1FlexGrid1.Cols[0];
            col.Width = 1;

            // other
            c1FlexGrid1.AllowResizing = AllowResizingEnum.Both;
            //c1FlexGrid1.SelectionMode = SelectionModeEnum.Cell;
            c1FlexGrid1.AllowMerging = AllowMergingEnum.None;

            PopulateGrid();
           // c1FlexGrid1.AutoSizeCols();
        }

        #region  初始化

        public void PopulateGrid()
        {
            c1FlexGrid1.Rows.Count = GlobalParam.allrpms1_1.Count + 1;

            if (GlobalParam.allrpms1_1.Count > 0)
            {
                for (int i = 0; i < GlobalParam.allrpms1_1.Count; i++)
                {
                    c1FlexGrid1.Rows[i + 1][headstrs_1_1[0]] = GlobalParam.allrpms1_1[i].uuid;
                    c1FlexGrid1.Rows[i + 1][headstrs_1_1[1]] = GlobalParam.allrpms1_1[i].xvhao;
                    c1FlexGrid1.Rows[i + 1][headstrs_1_1[2]] = GlobalParam.allrpms1_1[i].kmmc;
                    c1FlexGrid1.Rows[i + 1][headstrs_1_1[3]] = GlobalParam.allrpms1_1[i].yuesr;
                    c1FlexGrid1.Rows[i + 1][headstrs_1_1[4]] = GlobalParam.allrpms1_1[i].niansr;
                    c1FlexGrid1.Rows[i + 1][headstrs_1_1[5]] = GlobalParam.allrpms1_1[i].bddata;
                    c1FlexGrid1.Rows[i + 1][headstrs_1_1[6]] = GlobalParam.allrpms1_1[i].eddata;
                }

                var rng = c1FlexGrid1.GetCellRange(1, 5, 1, 6);
                var newStyle = c1FlexGrid1.Styles.Add(null);
                newStyle.MergeWith(rng.StyleDisplay);
                rng.Style = newStyle;
                newStyle.DataType = typeof(string);
                newStyle.BackColor = Color.LightSalmon;
                c1FlexGrid1.Rows[1][5] = "=MIND(F2:F4)";
                c1FlexGrid1.Rows[1][6] = "=MAXD(G2:G4)";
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
            GlobalParam.allrpms5_1[1].ndbhsr = c1FlexGrid1.Evaluate(2, 4).ToString();
            GlobalParam.allrpms5_1[2].ndbhsr = c1FlexGrid1.Evaluate(3, 4).ToString();
            GlobalParam.allrpms5_1[3].ndbhsr = c1FlexGrid1.Evaluate(4, 4).ToString();
            GlobalParam.allrpms5_1[4].ndbhsr = c1FlexGrid1.Evaluate(5, 4).ToString();

            string htreeitems = JsonConvert.SerializeObject(GlobalParam.allrpms5_1);
            string ht1Path = dirPath + "\\th1.json";
            File.WriteAllText(ht1Path, htreeitems);



            //Node nd = c1FlexGrid1.Rows[1].Node;
            //var tlist = Table2List(nd);

            c1FlexGrid1.Rows[1][5] = c1FlexGrid1.Evaluate(1, 5).ToString();
            c1FlexGrid1.Rows[1][6] = c1FlexGrid1.Evaluate(1, 6).ToString(); 

            List<treeItem_1_1> alltree11 = new List<treeItem_1_1>();
            for (int i = 1; i < c1FlexGrid1.Rows.Count; i++)
            {
                var row = c1FlexGrid1.Rows[i];
                var ttree = new treeItem_1_1(row[0] == null ? " " : row[0].ToString(),
                    row[1] == null ? " " : row[1].ToString(),
                    row[2] == null ? " " : row[2].ToString(),
                    row[3] == null ? " " : row[3].ToString(),
                    row[4] == null ? " " : row[4].ToString(),
                    row[5] == null ? " " : row[5].ToString(),
                    row[6] == null ? " " : row[6].ToString());
                alltree11.Add(ttree);
            }
            string treeitems = JsonConvert.SerializeObject(alltree11);
            string t1Path = dirPath + "\\t1.json";
            File.WriteAllText(t1Path, treeitems);

            DateTime lowd = Convert.ToDateTime(c1FlexGrid1.Rows[1][5]);
            DateTime upd = Convert.ToDateTime(c1FlexGrid1.Rows[1][6]);
            // 注释掉旧代码
            //List<string> yearsall = MsgHelper.GetYearsd(lowd, upd);
            //GlobalParam.allrpms2_1.Clear();
            //string sum1 = "=";
            //string sum2 = "=";
            //string sum3 = "=";
            //string sum4 = "=";
            //for (int i = 0; i < yearsall.Count; i++)
            //{
            //    treeItem_2_1 t21 = new treeItem_2_1(Guid.NewGuid().ToString(), yearsall[i], "0", "0", "0", "0",
            //        String.Format("=C{0}+D{1}+E{2}+F{3}", i + 1, i + 1, i + 1, i + 1));
            //    GlobalParam.allrpms2_1.Add(t21);
            //    sum1 += "C" + (i + 1) + "+";
            //    sum2 += "D" + (i + 1) + "+";
            //    sum3 += "E" + (i + 1) + "+";
            //    sum4 += "F" + (i + 1) + "+";
            //}
            //treeItem_2_1 thj = new treeItem_2_1(Guid.NewGuid().ToString(), "合计", sum1.TrimEnd('+'), sum2.TrimEnd('+'),
            //    sum3.TrimEnd('+'), sum4.TrimEnd('+'), "0");
            //GlobalParam.allrpms2_1.Add(thj);
            //string wtreeitems = JsonConvert.SerializeObject(GlobalParam.allrpms2_1);
            //string wt1Path = dirPath + "\\t11.json";
            //File.WriteAllText(wt1Path, wtreeitems);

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
