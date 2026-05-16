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
    public partial class Form5_2 : FormBase
    {

        public string dirPath = "";

        public string[] headstrs_5_2 = new string[]
        {
            "id", "序号", "科目名称", "年度目标收入", "增值税税率","年度目标收入(不含税）",
            "年度目标成本","附加税税率","年度税金及附加","管理费用计提比率","年度管理费用分摊","年度目标利润","年度目标利润率",
            "层级","名称2","pid"
        };

        public Form5_2()
        {
            formid = GlobalParam.defaultIds[37];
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
            dirPath = GlobalParam.curtpath ;

            if (!Directory.Exists(dirPath))
            {
                Directory.CreateDirectory(dirPath);
            }

            //string t1Path = dirPath + "\\t1.json";
            //var content = System.IO.File.ReadAllText(t1Path, System.Text.Encoding.UTF8);
            //if (!String.IsNullOrEmpty(content))
            //{
            //    rpms = JsonConvert.DeserializeObject<treeItem_5_1>(content);
            //}       
            string t1Path = dirPath + "\\th2.json";
            if (File.Exists(t1Path))
            {
                var content = System.IO.File.ReadAllText(t1Path, System.Text.Encoding.UTF8);
                if (!String.IsNullOrEmpty(content))
                {

                    GlobalParam.allrpms5_2 = JsonConvert.DeserializeObject<List<treeItem_5_2>>(content);

                    //var trpms = JsonConvert.DeserializeObject<List<treeItem_5_2>>(content);
                    //if (trpms != null && trpms.Count > 0)
                    //{
                    //    for (int i = 0; i < trpms.Count; i++)
                    //    {
                    //        int findex = GlobalParam.allrpms5_2.FindIndex(t => t.id.Equals(trpms[i].id));
                    //        GlobalParam.allrpms5_2[findex] = trpms[i];
                    //    }
                    //}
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
            c1FlexGrid1.Cols.Count = 16;
            c1FlexGrid1.Cols.Fixed = 0;
            c1FlexGrid1.ExtendLastCol = false;
            c1FlexGrid1.Cols[0].Name = headstrs_5_2[0];
            c1FlexGrid1.Cols[0].Caption = headstrs_5_2[0];
            c1FlexGrid1.Cols[1].Name = headstrs_5_2[1];
            c1FlexGrid1.Cols[1].Caption = headstrs_5_2[1];
            c1FlexGrid1.Cols[2].Name = headstrs_5_2[2];
            c1FlexGrid1.Cols[2].Caption = headstrs_5_2[2];
            c1FlexGrid1.Cols[3].Name = headstrs_5_2[3];
            c1FlexGrid1.Cols[3].Caption = headstrs_5_2[3];
            c1FlexGrid1.Cols[4].Name = headstrs_5_2[4];
            c1FlexGrid1.Cols[4].Caption = headstrs_5_2[4];

            c1FlexGrid1.Cols[5].Name = headstrs_5_2[5];
            c1FlexGrid1.Cols[5].Caption = headstrs_5_2[5];
            c1FlexGrid1.Cols[6].Name = headstrs_5_2[6];
            c1FlexGrid1.Cols[6].Caption = headstrs_5_2[6];
            c1FlexGrid1.Cols[7].Name = headstrs_5_2[7];
            c1FlexGrid1.Cols[7].Caption = headstrs_5_2[7];
            c1FlexGrid1.Cols[8].Name = headstrs_5_2[8];
            c1FlexGrid1.Cols[8].Caption = headstrs_5_2[8];
            c1FlexGrid1.Cols[9].Name = headstrs_5_2[9];
            c1FlexGrid1.Cols[9].Caption = headstrs_5_2[9];
            c1FlexGrid1.Cols[10].Name = headstrs_5_2[10];
            c1FlexGrid1.Cols[10].Caption = headstrs_5_2[10];
            c1FlexGrid1.Cols[11].Name = headstrs_5_2[11];
            c1FlexGrid1.Cols[11].Caption = headstrs_5_2[11];
            c1FlexGrid1.Cols[12].Name = headstrs_5_2[12];
            c1FlexGrid1.Cols[12].Caption = headstrs_5_2[12];

            c1FlexGrid1.Cols[13].Name = headstrs_5_2[13];
            c1FlexGrid1.Cols[13].Caption = headstrs_5_2[13];
            c1FlexGrid1.Cols[13].Visible = false;

            c1FlexGrid1.Cols[14].Name = headstrs_5_2[14];
            c1FlexGrid1.Cols[14].Caption = headstrs_5_2[14];
            c1FlexGrid1.Cols[14].Visible = false;

            c1FlexGrid1.Cols[15].Name = headstrs_5_2[15];
            c1FlexGrid1.Cols[15].Caption = headstrs_5_2[15];
            c1FlexGrid1.Cols[15].Visible = false;

            for (int i = 3; i < headstrs_5_2.Count(); i++)
            {
                var col = c1FlexGrid1.Cols[i];
                col.DataType = typeof(string);

                col.Format = "N2";
                if (i == 4 || i == 7 || i == 9)
                {
                    //col.Format = "N5";
                    col.Format = "P2";
                }
                if (i == 12)
                {
                    col.Format = "N5";                   
                }
            }

            // outline tree
            c1FlexGrid1.Tree.Column = 0;
            c1FlexGrid1.Tree.Style = TreeStyleFlags.Simple;
            c1FlexGrid1.AllowMerging = AllowMergingEnum.None;

            // other
            c1FlexGrid1.AllowResizing = AllowResizingEnum.Columns;
           // c1FlexGrid1.SelectionMode = SelectionModeEnum.Cell;
            c1FlexGrid1.AllowMerging = AllowMergingEnum.None;

            PopulateGrid();
            c1FlexGrid1.AutoSizeCols();
        }

        #region  初始化

        public void PopulateGrid()
        {
            c1FlexGrid1.Rows.Count = GlobalParam.allrpms5_2.Count + 1;

            if (GlobalParam.allrpms5_2.Count > 0)
            {
                for (int i = 0; i < GlobalParam.allrpms5_2.Count; i++)
                {
                    c1FlexGrid1.Rows[i + 1][headstrs_5_2[0]] = GlobalParam.allrpms5_2[i].id;
                    c1FlexGrid1.Rows[i + 1][headstrs_5_2[1]] = GlobalParam.allrpms5_2[i].id;
                    c1FlexGrid1.Rows[i + 1][headstrs_5_2[2]] = GlobalParam.allrpms5_2[i].kmmc;
                    c1FlexGrid1.Rows[i + 1][headstrs_5_2[3]] = GlobalParam.allrpms5_2[i].ndbhsr;
                    c1FlexGrid1.Rows[i + 1][headstrs_5_2[4]] = GlobalParam.allrpms5_2[i].zzssl;
                    c1FlexGrid1.Rows[i + 1][headstrs_5_2[5]] = GlobalParam.allrpms5_2[i].ndbhsr2;
                    c1FlexGrid1.Rows[i + 1][headstrs_5_2[6]] = GlobalParam.allrpms5_2[i].cbnian;
                    c1FlexGrid1.Rows[i + 1][headstrs_5_2[7]] = GlobalParam.allrpms5_2[i].fjssl;
                    c1FlexGrid1.Rows[i + 1][headstrs_5_2[8]] = GlobalParam.allrpms5_2[i].sjjfjnian;
                    c1FlexGrid1.Rows[i + 1][headstrs_5_2[9]] = GlobalParam.allrpms5_2[i].glfytbl;
                    c1FlexGrid1.Rows[i + 1][headstrs_5_2[10]] = GlobalParam.allrpms5_2[i].glfyft;
                    c1FlexGrid1.Rows[i + 1][headstrs_5_2[11]] = GlobalParam.allrpms5_2[i].baohelr_nian;
                    c1FlexGrid1.Rows[i + 1][headstrs_5_2[12]] = GlobalParam.allrpms5_2[i].lrl_nian;
                    c1FlexGrid1.Rows[i + 1][headstrs_5_2[13]] = GlobalParam.allrpms5_2[i].Plevel;
                    c1FlexGrid1.Rows[i + 1][headstrs_5_2[14]] = GlobalParam.allrpms5_2[i].name;
                    c1FlexGrid1.Rows[i + 1][headstrs_5_2[15]] = GlobalParam.allrpms5_2[i].pid;
                    // int level = i == 0 ? 1 : 2;

                    if (i > 0)
                    {
                        var rng = c1FlexGrid1.GetCellRange(i+1, 4, i+1, 4);
                        var newStyle = c1FlexGrid1.Styles.Add(null);
                        newStyle.MergeWith(rng.StyleDisplay);
                        rng.Style = newStyle;
                        //newStyle.BackColor = Color.Yellow;

                         rng = c1FlexGrid1.GetCellRange(i + 1, 7, i + 1, 7);
                         newStyle = c1FlexGrid1.Styles.Add(null);
                        newStyle.MergeWith(rng.StyleDisplay);
                        rng.Style = newStyle;
                        //newStyle.BackColor = Color.Yellow;

                         rng = c1FlexGrid1.GetCellRange(i + 1, 9, i + 1, 9);
                         newStyle = c1FlexGrid1.Styles.Add(null);
                        newStyle.MergeWith(rng.StyleDisplay);
                        rng.Style = newStyle;
                        //newStyle.BackColor = Color.Yellow;
                    }

                    // make new row a node

                    c1FlexGrid1.Rows[i + 1].IsNode = true;
                    c1FlexGrid1.Rows[i + 1].Node.Level = GlobalParam.allrpms5_2[i].Plevel;

                }

                //var rng = c1FlexGrid1.GetCellRange(1, 4, 1, 5);
                //var newStyle = c1FlexGrid1.Styles.Add(null);
                //newStyle.MergeWith(rng.StyleDisplay);
                //rng.Style = newStyle;
                //newStyle.DataType = typeof(string);
                //newStyle.BackColor = Color.LightSalmon;
                UpdateFormula();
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
                for (int c = 3; c <= 12; c++)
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
            //Node nd = c1FlexGrid1.Rows[1].Node;
            //var tlist = Table2List(nd);
            List<treeItem_5_2> alltree11 = new List<treeItem_5_2>();
            for (int i = 1; i < c1FlexGrid1.Rows.Count; i++)
            {
                var row = c1FlexGrid1.Rows[i];
                var ttree = new treeItem_5_2(
                    row[13] == null ? 1: Convert.ToInt32(row[13]),
                    row[14] == null ? " " : row[14].ToString(),
                    row[0] == null ? " " : row[0].ToString(),
                    row[15] == null ? " " : row[15].ToString(),
                    row[0] == null ? " " : row[0].ToString(),
                    row[1] == null ? " " : row[1].ToString(),
                    row[2] == null ? " " : row[2].ToString(),
                    row[3] == null ? " " : row[3].ToString(),
                    row[4] == null ? " " : row[4].ToString(),
                    row[5] == null ? " " : row[5].ToString(),
                    row[6] == null ? " " : row[6].ToString(),
                    row[7] == null ? " " : row[7].ToString(),
                    row[8] == null ? " " : row[8].ToString(),
                    row[9] == null ? " " : row[9].ToString(),
                    row[10] == null ? " " : row[10].ToString(),
                    row[11] == null ? " " : row[11].ToString(),
                    row[12] == null ? " " : row[12].ToString());
                alltree11.Add(ttree);
            }
            GlobalParam.allrpms5_2 = alltree11;
            string treeitems = JsonConvert.SerializeObject(alltree11);
            string t1Path = dirPath + "\\th2.json";
            File.WriteAllText(t1Path, treeitems);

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

        private void Form5_2_Activated(object sender, EventArgs e)
        {
            PopulateGrid();
        }

        public override void RefreshData()
        {
            PopulateGrid();
        }


        private string Getfumaler(int index)
        {
            var rem = index % 26;
            var s = (char)((int)'A' + rem);
            return s + "";
        }

        private void UpdateFormula()
        {
            int cs = c1FlexGrid1.Cols.Count;
            int rs = c1FlexGrid1.Rows.Count;
            int cindexD = headstrs_5_2.FindIndex(d => d.Equals(headstrs_5_2[3]));
            int cindexE = headstrs_5_2.FindIndex(d => d.Equals(headstrs_5_2[4]));
            int cindexF = headstrs_5_2.FindIndex(d => d.Equals(headstrs_5_2[5]));
            int cindexG = headstrs_5_2.FindIndex(d => d.Equals(headstrs_5_2[6]));
            int cindexI = headstrs_5_2.FindIndex(d => d.Equals(headstrs_5_2[8]));
            int cindexK = headstrs_5_2.FindIndex(d => d.Equals(headstrs_5_2[10]));
            int cindexL = headstrs_5_2.FindIndex(d => d.Equals(headstrs_5_2[11]));
            int cindexM = headstrs_5_2.FindIndex(d => d.Equals(headstrs_5_2[12]));

            var yearsall = MsgHelper.GetYearsd(GlobalParam.pcinfo.beginDate, GlobalParam.pcinfo.endDate);
            List<string> indexList = new List<string>();
            for (int i = 0; i < yearsall.Count; i++)
            {
                indexList.Add("D" + (i*5 + 2).ToString());
            }

            string fum1 = "=" + String.Join("+", indexList);
            string fum2 = fum1.Replace("D", "F");
            string fum3 = fum1.Replace("D", "G");
            string fum4 = fum1.Replace("D", "I");
            string fum5 = fum1.Replace("D", "K");
            string fum6 = fum1.Replace("D", "L");

            string fumE = "=D2*(1-E2)";

            for (int r = 1; r < rs; r++)
            {
                if (r == 1)
                {
                    c1FlexGrid1[r, cindexD] = fum1;
                    c1FlexGrid1[r, cindexF] = fum2;
                    c1FlexGrid1[r, cindexG] = fum3;
                    c1FlexGrid1[r, cindexI] = fum4;
                    c1FlexGrid1[r, cindexK] = fum5;
                    c1FlexGrid1[r, cindexL] = fum6;
                }
                Node nd = c1FlexGrid1.Rows[r].Node;
                if (nd.Level == 3)
                {
                    c1FlexGrid1[r, cindexF] = String.Format("=D{0}*(1-E{1})", r, r);
                    c1FlexGrid1[r, cindexI] = String.Format("=G{0}*H{1}", r, r);
                    c1FlexGrid1[r, cindexK] = String.Format("=G{0}*J{1}", r, r);
                    c1FlexGrid1[r, cindexL] = String.Format("=F{0}-G{1}-I{2}-K{3}",r,r,r,r);
                }
                if (nd.Level == 2)
                {
                    c1FlexGrid1[r, cindexF] = String.Format("=SUM(F{0}:F{1})", r+1,r+4);
                    c1FlexGrid1[r, cindexI] = String.Format("=SUM(I{0}:I{1})", r + 1, r + 4);
                    c1FlexGrid1[r, cindexK] = String.Format("=SUM(K{0}:K{1})", r + 1, r + 4);
                    c1FlexGrid1[r, cindexL] = String.Format("=F{0}-G{1}-I{2}-K{3}", r, r, r, r);
                }
                c1FlexGrid1[r, cindexM] = String.Format("=L{0}/D{1}", r, r);
            }

        }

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
