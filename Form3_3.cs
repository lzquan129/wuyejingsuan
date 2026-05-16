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
using C1.Win.TreeView;
using DevExpress.Data.Extensions;
using DevExpress.Utils.Extensions;
using Newtonsoft.Json;

namespace 物业精算
{
    /// <summary>
    /// 停车厂 收入
    /// </summary>
    public partial class Form3_3 : FormBase
    {

        private treeItem_4_3 ctreeitem = null;

        private bool isedit = false;

        public string dirPath = "";

        public treeItem_3_3 rpms = new treeItem_3_3();

        public string[] headstrs_3_3 = new string[]
        {
            "id", "pid", " 序号 ", "科目名称", "科目特征", " 单位 ", "成本标准" ,
            "成本基数", "饱和月度", "饱和年度", "起始时间", "截止时间", "主键"
        };

        public int coldrow = 0;

        public List<onecell> ocells = new List<onecell>(); 

        public Form3_3()
        {
            formid = GlobalParam.defaultIds[16];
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
            GlobalParam.mfrm.c1Command6.Enabled = row != 1;
            GlobalParam.mfrm.c1Command1.Enabled = row != 1;
            GlobalParam.mfrm.c1Command3.Enabled = row != 1;
            GlobalParam.mfrm.c1Command5.Enabled = row != 1;
            GlobalParam.mfrm.c1Command4.Enabled = row != 1;
            GlobalParam.mfrm.c1Command8.Enabled = row != 1;
            GlobalParam.mfrm.c1Command2.Enabled = true;
            GlobalParam.mfrm.c1Command7.Enabled = true;
            GlobalParam.mfrm.c1Command11.Enabled = true;
            GlobalParam.mfrm.c1Command12.Enabled = true;
            GlobalParam.mfrm.c1Command13.Enabled = true;
            GlobalParam.mfrm._lblAddress.Text = address;
            GlobalParam.mfrm._txtFormula.Text = text;

            int Lastindex = c1FlexGrid1.Rows.Count - 1;
            if (Lastindex >= 2)
            {
                var rng = c1FlexGrid1.GetCellRange(1, 10, 1, 11);
                var newStyle = c1FlexGrid1.Styles.Add(null);
                newStyle.MergeWith(rng.StyleDisplay);
                rng.Style = newStyle;
                newStyle.DataType = typeof(string);
                newStyle.BackColor = Color.LightSalmon;
                c1FlexGrid1.Rows[1][10] = String.Format("=MIND({0}2:{1}{2})", "K", "K", Lastindex);
                c1FlexGrid1.Rows[1][11] = String.Format("=MAXD({0}2:{1}{2})", "L", "L", Lastindex);
            }

            if (row > 0)
            {
                Node nd = c1FlexGrid1.Rows[row].Node;

                if (nd != null && nd.Nodes.Length == 0)
                {
                    if (c1SplitterPanel4.SizeRatio == 0)
                    {
                        c1SplitterPanel3.SizeRatio = 75.0;
                        c1SplitterPanel4.SizeRatio = 25;
                    }

                    if (coldrow != row)
                    {
                        coldrow = row;
                        // coldcol = col;
                        string rowid = c1FlexGrid1[row, 12] as string;
                        string cellid = row + "," + rowid + "";
                        var onec = ocells.SingleOrDefault(d => d.cellindex == cellid);
                        if (onec == null)
                        {
                            onec = new onecell(cellid);
                        }
                        var onecout2 = this.cellclac1.RefreshGridcell(onec);
                        if (onecout2 == null) return;
                        var onecout22 = ocells.SingleOrDefault(d => d.cellindex == onecout2.cellindex);
                        if (onecout22 != null)
                        {
                            ocells.Remove(onecout22);
                        }
                        ocells.Add(onecout2);
                    }
                }
                else
                {
                    c1SplitterPanel3.SizeRatio = 100.0;
                    c1SplitterPanel4.SizeRatio = 0;
                }
            } 

        }


        private void FormW_Load(object sender, EventArgs e)
        {
            dirPath = GlobalParam.curtpath ;

            if (!Directory.Exists(dirPath))
            {
                Directory.CreateDirectory(dirPath);
            }

            //var tnode = new treeItem_3_3(0, "1", "停车场收入", "", "", "",
            //    "", "", "", "2023/1/1 0:00:00", "2023/12/31 23:00:00",
            //    Guid.NewGuid().ToString(), "1", "root");
            /**
            var tnode12 = new treeItem_3_3(1, "1", "地下车位数量（产权已售）", "", "", "",
                   "", "", "", "2020/1/28 0:00:00", "2022/9/28 0:00:00",
                   Guid.NewGuid().ToString(), "21", "1");

            var tnode2 = new treeItem_3_3(2, "2", "1-3栋", "第一批交付，共含有车位250个", "个", "6",
               "8", "=G3*H3", "=I3*12", "2020/1/28 0:00:00", "2022/9/28 0:00:00",
               Guid.NewGuid().ToString(), "31", "21");
            tnode12.AddChildrens(tnode2);

            tnode2 = new treeItem_3_3(2, "3", "5-7栋", "第二批交付，共含有车位200个", "个", "9",
               "5", "=G4*H4", "=I4*12", "2020/1/28 0:00:00", "2022/9/28 0:00:00",
               Guid.NewGuid().ToString(), "32", "21");
            tnode12.AddChildrens(tnode2);

            tnode2 = new treeItem_3_3(2, "4", "8栋", "第三批交付，共含有车位70个", "个", "11",
               "13", "=G5*H5", "=I5*12", "2020/1/28 0:00:00", "2022/9/28 0:00:00",
               Guid.NewGuid().ToString(), "33", "21");
            tnode12.AddChildrens(tnode2);
 
            var tnode3 = new treeItem_3_3(1, "4", "地下车位数量（产权未售）", "", " ", "",
               "", "", "", "2020/1/28 0:00:00", "2022/9/28 0:00:00",
               Guid.NewGuid().ToString(), "22", "1");

            var tnode31 = new treeItem_3_3(2, "5", "1-3栋", "第一批交付，共含有车位50个", "㎡", "60",
                "7", "=G7*H7", "=I7*12", "2020/1/28 0:00:00", "2022/9/28 0:00:00",
                Guid.NewGuid().ToString(), "322", "22");
            tnode3.AddChildrens(tnode31);
            tnode.AddChildrens(tnode12);
            tnode.AddChildrens(tnode3);             
            rpms = tnode;             
            **/

            string tcellpath = dirPath + "\\tc3cell.json";
            if (File.Exists(tcellpath))
            {
                var contentcell = System.IO.File.ReadAllText(tcellpath, System.Text.Encoding.UTF8);
                ocells = JsonConvert.DeserializeObject<List<onecell>>(contentcell);
            }

            string t1Path = dirPath + "\\tc3.json";

            var content = System.IO.File.ReadAllText(t1Path, System.Text.Encoding.UTF8);
            if (!String.IsNullOrEmpty(content))
            {
                rpms = JsonConvert.DeserializeObject<treeItem_3_3>(content);
            }

            InitFlexgrid();

            int foldinex = 4;
            cellclac1.spath = GlobalParam.defaultfolds[foldinex];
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
            c1FlexGrid1.Cols.Count = 13;
            c1FlexGrid1.Cols.Fixed = 0;
            c1FlexGrid1.ExtendLastCol = false;
            c1FlexGrid1.Cols[0].Name = headstrs_3_3[0];
            c1FlexGrid1.Cols[0].Caption = headstrs_3_3[0];
            c1FlexGrid1.Cols[1].Name = headstrs_3_3[1];
            c1FlexGrid1.Cols[1].Caption = headstrs_3_3[1];
            c1FlexGrid1.Cols[1].Visible = false;
            c1FlexGrid1.Cols[2].Name = headstrs_3_3[2];
            c1FlexGrid1.Cols[2].Caption = headstrs_3_3[2];
            c1FlexGrid1.Cols[3].Name = headstrs_3_3[3];
            c1FlexGrid1.Cols[3].Caption = headstrs_3_3[3];
            c1FlexGrid1.Cols[4].Name = headstrs_3_3[4];
            c1FlexGrid1.Cols[4].Caption = headstrs_3_3[4];
            c1FlexGrid1.Cols[5].Name = headstrs_3_3[5];
            c1FlexGrid1.Cols[5].Caption = headstrs_3_3[5];
            c1FlexGrid1.Cols[6].Name = headstrs_3_3[6];
            c1FlexGrid1.Cols[6].Caption = headstrs_3_3[6];
            c1FlexGrid1.Cols[7].Name = headstrs_3_3[7];
            c1FlexGrid1.Cols[7].Caption = headstrs_3_3[7];
            c1FlexGrid1.Cols[8].Name = headstrs_3_3[8];
            c1FlexGrid1.Cols[8].Caption = headstrs_3_3[8];
            c1FlexGrid1.Cols[9].Name = headstrs_3_3[9];
            c1FlexGrid1.Cols[9].Caption = headstrs_3_3[9];
            c1FlexGrid1.Cols[10].Name = headstrs_3_3[10];
            c1FlexGrid1.Cols[10].Caption = headstrs_3_3[10];
            c1FlexGrid1.Cols[11].Name = headstrs_3_3[11];
            c1FlexGrid1.Cols[11].Caption = headstrs_3_3[11];
            c1FlexGrid1.Cols[12].Name = headstrs_3_3[12];
            c1FlexGrid1.Cols[12].Caption = headstrs_3_3[12];
            c1FlexGrid1.Cols[12].Visible = false;

            var col = c1FlexGrid1.Cols[10];
            col.DataType = typeof(DateTime);
            col.Format = "d";
           // col.StarWidth = "*";
            col.MinWidth = 100;
            col.MaxWidth = 120;

            col = c1FlexGrid1.Cols[11];
            col.DataType = typeof(DateTime);
            col.Format = "d";
           // col.StarWidth = "*";
            col.MinWidth = 100;
            col.MaxWidth = 120;

            col = c1FlexGrid1.Cols[5];
            col.DataType = typeof(string);
            col.ComboList = "|元/人/月|个|㎡";

            col = c1FlexGrid1.Cols[6];
            col.DataType = typeof(string);
            col.Format = "N2";
           
            col = c1FlexGrid1.Cols[7];
            col.DataType = typeof(string);
            col.Format = "N2";
           

            col = c1FlexGrid1.Cols[8];
            col.DataType = typeof(string);
            col.Format = "N2";
            
            col = c1FlexGrid1.Cols[9];
            col.DataType = typeof(string);
            col.Format = "N2";

            col = c1FlexGrid1.Cols[0];
            col.StyleNew.ForeColor = Color.LightBlue;
            col = c1FlexGrid1.Cols[1];
            col.Width = 1;

            // outline tree
            c1FlexGrid1.Tree.Column = 0;
            c1FlexGrid1.Tree.Style = TreeStyleFlags.Simple;
            c1FlexGrid1.AllowMerging = AllowMergingEnum.None;

           // c1FlexGrid1.Styles.Highlight.ForeColor = Color.Black;
           // c1FlexGrid1.Styles.Highlight.BackColor = Color.Salmon;

            // other
            c1FlexGrid1.AllowResizing = AllowResizingEnum.Columns;
           // c1FlexGrid1.SelectionMode = SelectionModeEnum.Cell;

            PopulateGrid();
            UpdateFormula();
            c1FlexGrid1.AutoSizeCols();
        }

        #region  初始化

        private void PopulateGrid()
        {
            c1FlexGrid1.Rows.Count = 1;
            GetXMLData(rpms as treeItem_3_3, rpms.Plevel);
        }

        private void GetXMLData(treeItem_3_3 node, int level)
        {
            // skip comment nodes
            //if (node.NodeType == XmlNodeType.Comment)
            //    return;

            // add new row for this node
            int row = c1FlexGrid1.Rows.Count;
            c1FlexGrid1.Rows.Add();

            List<treeItem_3_3> cnodes = node.GetChidchrens(node.id);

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
                c1FlexGrid1[row, 12] = node.name;
                //flex.SetCellStyle(row, 1, flex.Styles["Data"]);

                //var rng = c1FlexGrid1.GetCellRange(row, 3, row, 7);
                //var newStyle = c1FlexGrid1.Styles.Add(null);
                //newStyle.MergeWith(rng.StyleDisplay);
                //rng.Style = newStyle;
                //newStyle.BackColor = Color.Yellow;

            }

            // make new row a node
            c1FlexGrid1.Rows[row].IsNode = true;
            c1FlexGrid1.Rows[row].Node.Level = level;

            // if this node has children, get them as well
            if (cnodes.Count > 0)
            {
                // recurse to get children
                foreach (treeItem_3_3 child in node.GetChidchrens(node.id))
                {
                    treeItem_3_3 tchild = child as treeItem_3_3;
                    GetXMLData(tchild, tchild == null ? level + 1 : tchild. Plevel);
                }
                   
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
            UpdateGuanlian();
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

                Row preRow = c1FlexGrid1.Rows[c1FlexGrid1.Row];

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
                row[10] = preRow == null ? DateTime.Now: preRow[10];
                row[11] = preRow == null ? DateTime.Now.AddDays(60): preRow[11];
                row[12] = uuid;
            }
            // c1FlexGrid1.Rows.Insert(c1FlexGrid1.Row);
            c1FlexGrid1.Focus();
            UpdateGuanlian();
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

                Row preRow = c1FlexGrid1.Rows[c1FlexGrid1.Row];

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
                row[10] = preRow == null ? DateTime.Now : preRow[10];
                row[11] = preRow == null ? DateTime.Now.AddDays(60) : preRow[11];
                row[12] = uuid;
            }
            // c1FlexGrid1.Rows.Insert(c1FlexGrid1.Row);
            c1FlexGrid1.Focus();
            UpdateGuanlian();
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
                UpdateGuanlian();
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
            UpdateGuanlian();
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
            UpdateGuanlian();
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
            UpdateGuanlian();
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
                UpdateGuanlian();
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

            //int r = 1;
            //int c = 8;
            int rs = c1FlexGrid1.Rows.Count;
            int cs = c1FlexGrid1.Cols.Count;

            for (int r = 1; r < rs; r++)
            {
                for (int c = 6; c <= 9; c++)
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
            GlobalParam.allrpms3_2[1].yuesr = c1FlexGrid1.Evaluate(1, 8).ToString();
            GlobalParam.allrpms3_2[1].niansr = c1FlexGrid1.Evaluate(1, 9).ToString();

            string htreeitems = JsonConvert.SerializeObject(GlobalParam.allrpms3_2);
            string ht1Path = dirPath + "\\tc2.json";
            File.WriteAllText(ht1Path, htreeitems);

            Node nd = c1FlexGrid1.Rows[1].Node;
            var tlist = Table2List(nd);
            string treeitems = JsonConvert.SerializeObject(tlist);
            string t1Path = dirPath + "\\tc3.json";
            File.WriteAllText(t1Path, treeitems);

            string begindstr = c1FlexGrid1.Evaluate(1, 10).ToString();
            string enddstr = c1FlexGrid1.Evaluate(1, 11).ToString();

            List<string> yearsall = MsgHelper.GetYears(begindstr, enddstr);
            // 注释掉旧代码
            //for (int i = 0; i < yearsall.Count; i++)
            //{
            //    treeItem_4_1 t21 = new treeItem_4_1(Guid.NewGuid().ToString(), yearsall[i], "0", "0", "0", "0", "0");

            //    if (!GlobalParam.allrpms4_1.Any(d => d.nianf.Equals(t21.nianf)))
            //    {
            //        GlobalParam.allrpms4_1.Add(t21);
            //    }
            //}
            //treeItem_4_1 thj = new treeItem_4_1(Guid.NewGuid().ToString(), "合计", "0", "0", "0", "0", "0");
            //if (!GlobalParam.allrpms4_1.Any(d => d.nianf.Equals(thj.nianf)))
            //{
            //    GlobalParam.allrpms4_1.Add(thj);
            //}

            //string treeitemstc11 = JsonConvert.SerializeObject(GlobalParam.allrpms4_1);
            //string t1Pathtc11 = dirPath + "\\tc11.json";
            //File.WriteAllText(t1Pathtc11, treeitemstc11);


            //注释掉旧代码
            //for (int i = 0; i < yearsall.Count; i++)
            //{
            //    treeItem_4_2 t21 = new treeItem_4_2(Guid.NewGuid().ToString(), yearsall[i], "0", "0", "0", "0", "0");
            //    if (!GlobalParam.allrpms4_2.Any(d => d.nianf.Equals(t21.nianf)))
            //    {
            //        GlobalParam.allrpms4_2.Add(t21);
            //    }
                
            //}
            //treeItem_4_2 thj42 = new treeItem_4_2(Guid.NewGuid().ToString(), "合计", "0", "0", "0", "0", "0");
            //if (!GlobalParam.allrpms4_2.Any(d => d.nianf.Equals(thj42.nianf)))
            //{
            //    GlobalParam.allrpms4_2.Add(thj42);
            //}

            //string treeitemstc22 = JsonConvert.SerializeObject(GlobalParam.allrpms4_2);
            //string t1Pathtc22 = dirPath + "\\tc22.json";
            //File.WriteAllText(t1Pathtc22, treeitemstc22);

            onecell onecout2 = cellclac1.Save();
            if (onecout2 != null)
            {
                var onecout22 = ocells.SingleOrDefault(d => d.cellindex == onecout2.cellindex);
                if (onecout22 != null)
                {
                    ocells.Remove(onecout22);
                }
                ocells.Add(onecout2);
            }

            string tcellpath = dirPath + "\\tc3cell.json";
            string cellcontent = JsonConvert.SerializeObject(ocells);
            File.WriteAllText(tcellpath, cellcontent);

        }

        public treeItem_3_3 Table2List(Node nd)
        {
            // List<treeItem_3_3> rtreeitems = new List<treeItem_3_3>();

            var cnodes = nd.Nodes;
            var row = nd.Row;

            c1FlexGrid1.Rows[row.Index][10] = c1FlexGrid1.Evaluate(row.Index, 10).ToString();
            c1FlexGrid1.Rows[row.Index][11] = c1FlexGrid1.Evaluate(row.Index, 11).ToString();

            var ttree = new treeItem_3_3(nd.Level,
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
                row[12] == null ? " " : row[12].ToString(),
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
            var rem = index % 26;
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
                var  nodes = nd.Nodes;

                //J

                String fum_J = "=";
                String fum_I = "=";
                String fum_H = "=";
                String fum_G = "=";
                int cindexK = headstrs_3_3.FindIndex(d => d.Equals(headstrs_3_3[10]));
                int cindexJ = headstrs_3_3.FindIndex(d => d.Equals(headstrs_3_3[9]));
                int cindexI = headstrs_3_3.FindIndex(d => d.Equals(headstrs_3_3[8]));
                int cindexH = headstrs_3_3.FindIndex(d => d.Equals(headstrs_3_3[7]));
                int cindexG = headstrs_3_3.FindIndex(d => d.Equals(headstrs_3_3[6]));
                List<string> indexarr_J = new List<string>();
                List<string> indexarr_I = new List<string>();
                List<string> indexarr_H = new List<string>();
                string indexarr_G = "";
                if (nodes != null && nodes.Any())
                {
                    foreach (var n in nodes)
                    {
                        indexarr_J.Add(Getfumaler(cindexJ) + n.Row.Index);
                        indexarr_I.Add(Getfumaler(cindexI) + n.Row.Index);
                        indexarr_H.Add(Getfumaler(cindexH) + n.Row.Index);
                    }
                    indexarr_G = (Getfumaler(cindexG + 2) + nd.Row.Index) + "/" +
                            (Getfumaler(cindexG + 1) + nd.Row.Index);
                    fum_J += String.Join("+", indexarr_J);
                    fum_I += String.Join("+", indexarr_I);
                    fum_H += String.Join("+", indexarr_H);
                    fum_G += indexarr_G;
                    c1FlexGrid1[r, cindexJ] = fum_J;
                    c1FlexGrid1[r, cindexI] = fum_I;
                    c1FlexGrid1[r, cindexH] = fum_H;
                    c1FlexGrid1[r, cindexG] = fum_G;

                    var rng = c1FlexGrid1.GetCellRange(r, cindexK, r, cindexK);
                    var newStyle = c1FlexGrid1.Styles.Add(null);
                    newStyle.MergeWith(rng.StyleDisplay);
                    rng.Style = newStyle;
                    newStyle.DataType = typeof(string);
                    newStyle.BackColor = Color.LightSalmon;

                    string dfum = String.Format("=MIND({0}{1}:{2}{3})", Getfumaler(cindexK), nodes.First().Row.Index,
                        Getfumaler(cindexK), nodes.Last().Row.Index);
                    c1FlexGrid1.Rows[r][cindexK] = dfum;

                    var rng1 = c1FlexGrid1.GetCellRange(r, 1, r, headstrs_3_3.Length - 1);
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
                        c1FlexGrid1[r, cindexJ] = fum_J;
                        c1FlexGrid1[r, cindexI] = fum_I;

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
                c1FlexGrid1[r, 2] = r;
            }

            /**
            for (int r = 2; r < rs; r++)
            {
                //for (int c = sel.LeftCol; c <= sel.RightCol; c++)
                //{

                //}
                int c = 9;

                int rindex = r - 1 + 1;

                var ftext = c1FlexGrid1[r, c] as string;

                if (ftext != null )
                {
                     c1FlexGrid1[r, c] = String.Format("=I{0}*12",rindex);
                }

                c = 8;

                ftext = c1FlexGrid1[r, c] as string;

                if (ftext != null )
                {
                    c1FlexGrid1[r, c] = String.Format("=G{0}*H{1}", rindex, rindex);
                }
            }
            {

                int nlevel = 0;
                int rw = 1;
                Node nd = c1FlexGrid1.Rows[rw].Node;

                int c = 8;
                c1FlexGrid1[rw, c] = String.Format("=SUM(I{0}:I{1})", 2, rs - 1);
                c = 9;
                c1FlexGrid1[rw, c] = String.Format("=SUM(J{0}:J{1})", 2, rs - 1);
            }  **/




        }

        public void SetGroups(C1FlexGrid flex, params string[] props)
        {
            int totalOn = c1FlexGrid1.Cols[props[0]].SafeIndex;
            string caption = "Total for {0}";
            c1FlexGrid1.Subtotal(AggregateEnum.Sum, 1, 1, totalOn, caption);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void c1FlexGrid1_CellChanged(object sender, RowColEventArgs e)
        {            
            if (e.Col == 10 && e.Row > 1)
            {
                if (c1FlexGrid1.Rows[e.Row][e.Col] != null)
                {
                    var str = c1FlexGrid1.Rows[e.Row][e.Col].ToString();
                    if (str.StartsWith("=")) return;
                    try
                    {
                        DateTime ydata = Convert.ToDateTime(str);
                        c1FlexGrid1.Rows[e.Row][e.Col] = new DateTime(ydata.Year, ydata.Month, ydata.Day, 0, 0, 0);
                        var rng = c1FlexGrid1.GetCellRange(e.Row, e.Col, e.Row, e.Col);
                        var newStyle = c1FlexGrid1.Styles.Add(null);
                        newStyle.MergeWith(rng.StyleDisplay);
                        rng.Style = newStyle;
                        if (ydata < GlobalParam.pcinfo.beginDate || ydata > GlobalParam.pcinfo.endDate)
                        {
                            newStyle.BackColor = Color.OrangeRed;
                        }
                        else
                        {
                            newStyle.BackColor = Color.White;
                        }
                    }
                    catch (Exception)
                    {
                        // c1FlexGrid1.Rows[e.Row][e.Col] = new DateTime(2023, 1, 1, 0, 0, 0);
                        return;
                    }
                }

            }

            if (isedit)
            {
                string tc3Path = dirPath + "\\tc33.json";
                if (File.Exists(tc3Path))
                {
                    var content = System.IO.File.ReadAllText(tc3Path, System.Text.Encoding.UTF8);
                    if (!String.IsNullOrEmpty(content))
                    {
                        List<treeItem_4_3> trmps43 = JsonConvert.DeserializeObject<List<treeItem_4_3>>(content);
                        foreach (var rmp22 in trmps43)
                        {
                            Row cr = c1FlexGrid1.Rows[e.Row];

                            SelXMLDataByName(rmp22, cr[12].ToString());
                            if (ctreeitem != null)
                            {
                                ctreeitem.Caption5 = cr[6].ToString();
                                ctreeitem.Caption6 = cr[7].ToString();
                                ctreeitem.Caption9 = cr[10].ToString();
                                ctreeitem.Caption10 = cr[11].ToString();
                            }
                        }

                        string treeitems = JsonConvert.SerializeObject(trmps43);
                        File.WriteAllText(tc3Path, treeitems);
                        isedit = false;
                    }
                }
            }

        }

        private void c1FlexGrid1_ChangeEdit(object sender, EventArgs e)
        {
            isedit = true;                       
        }

        /// <summary>
        /// 关联跟新
        /// </summary>
        private void UpdateGuanlian()
        {
            string t2Path = dirPath + "\\tc33.json";
            if (File.Exists(t2Path))
            {
                File.Delete(t2Path);
            }
        }

        private void SelXMLDataByName(treeItem_4_3 node, string nameid)
        {
            treeItem_4_3 find = new treeItem_4_3();
            List<treeItem_4_3> cnodes = node.GetChidchrens(node.id);
            if (node.name.Equals(nameid))
            {
                ctreeitem = node;
                return;

            }
            if (cnodes.Count > 0)
            {
                // recurse to get children
                foreach (treeItem_4_3 child in node.GetChidchrens(node.id))
                {
                    treeItem_4_3 tchild = child as treeItem_4_3;
                    SelXMLDataByName(tchild, nameid);
                }
            }
        }

        public override void RefreshData()
        {
            UpdateFormula();
        }

        private void cellclac1_fuzhi(object sender, EventArgs e)
        {
            Wargs wg = e as Wargs;
            if (wg != null)
            {
                int trow = wg.prow;
                int tcol = 7;
                if (wg.valuetype == 4)
                {
                    tcol = 7;
                }
                if (wg.valuetype == 3)
                {
                    tcol = 6;
                }
                c1FlexGrid1[trow, tcol] = wg.cvalue1;
				
				c1FlexGrid1.Refresh();
            }
        }

        public override void SetBackColor(Color c)
        {
            CellRange rg = c1FlexGrid1.Selection;
            var newStyle = c1FlexGrid1.Styles.Add(null);
            newStyle.MergeWith(rg.StyleDisplay);
            rg.Style = newStyle;
            newStyle.BackColor = c;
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

        public override void ExportBaohe()
        {
            int foldinex = 4;
            string szhui = "饱和成本_基础物业_人工成本";
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            //打开的文件选择对话框上的标题
            saveFileDialog.Title = @"导出模板";
            saveFileDialog.Filter = @"饱和类模板(*.bh)|*.bh";
            saveFileDialog.FilterIndex = 1;
            //saveFileDialog.RestoreDirectory = true;
            saveFileDialog.InitialDirectory = AppDomain.CurrentDomain.BaseDirectory + GlobalParam.defaultfolds[foldinex];
            //saveFileDialog.InitialDirectory = AppDomain.CurrentDomain.BaseDirectory;
            saveFileDialog.FileName = szhui + Guid.NewGuid().ToString().Substring(0, 6) + ".bh";

            DialogResult DR = saveFileDialog.ShowDialog();
            if (DR == DialogResult.OK && saveFileDialog.FileName.Length > 0)
            {

                Node nd = c1FlexGrid1.Rows[1].Node;
                var tlist = Table2List(nd);
                string treeitems = JsonConvert.SerializeObject(tlist);

                string sname = saveFileDialog.FileName;
                FileStream fs = new FileStream(sname, FileMode.Create);
                BinaryWriter binWriter = new BinaryWriter(fs);
                binWriter.Write(szhui);
                binWriter.Write(treeitems);
                binWriter.Close();
                fs.Close();
            }
        }

        public override void ImportBaohe()
        {
            int foldinex = 4;
            string szhui = "饱和成本_基础物业_人工成本";
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Multiselect = false;//该值确定是否可以选择多个文件
            dialog.Title = @"请选择文件夹";
            dialog.Filter = @"所有文件(*.bh)|*.bh";
            dialog.InitialDirectory = AppDomain.CurrentDomain.BaseDirectory + GlobalParam.defaultfolds[foldinex];

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                string opname = dialog.FileName;
                FileStream fs = new FileStream(opname, FileMode.Open, FileAccess.Read);
                BinaryReader r = new BinaryReader(fs);
                string uhead = r.ReadString();
                string ustr = r.ReadString();
                r.Close();
                fs.Close();

                if (!uhead.Equals(szhui))
                {
                    MessageBox.Show(@"模板匹配出错");
                    return;
                }

                rpms = JsonConvert.DeserializeObject<treeItem_3_3>(ustr);
                GetXMLData33(rpms, GlobalParam.pcinfo.beginDate.ToString(),
                                        GlobalParam.pcinfo.endDate.ToString());
                InitFlexgrid();
                //string refpath = dirPath + "\\t22.json";
                //if (File.Exists(refpath))
                //{
                //    File.Delete(refpath);
                //}
                UpdateGuanlian();
            }
        }

        private void c1FlexGrid1_AfterEdit(object sender, RowColEventArgs e)
        {
            c1FlexGrid1.Refresh();           
        }
    }
}
