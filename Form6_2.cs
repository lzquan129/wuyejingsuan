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
    public partial class Form6_2 : FormBase
    {

        public string dirPath = "";

        public treeItem_6_2 jcrpms = new treeItem_6_2();

        public string[] headstrs_1_2 = new string[]
        {
            "id", "pid", "序号", "参数名称", "值",  "自定义字段1" ,
            "自定义字段2", "自定义字段3", "自定义字段4", 
            "自定义字段5", "自定义字段6", "自定义字段7",
            "自定义字段8", "自定义字段9", "自定义字段10", "主键"
        };

        public Form6_2()
        {
            formid = GlobalParam.defaultIds[68];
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
            GlobalParam.mfrm.c1Command11.Enabled = false;
            GlobalParam.mfrm.c1Command12.Enabled = false;
            GlobalParam.mfrm.c1Command13.Enabled = true;
            GlobalParam.mfrm._lblAddress.Text = address;
            GlobalParam.mfrm._txtFormula.Text = text;
        }


        private void FormW_Load(object sender, EventArgs e)
        {
            dirPath = GlobalParam.curtpath ;

            //预算阶段
            if (GlobalParam.pcinfo.editTypetext != null && GlobalParam.pcinfo.editTypetext.Contains("预算阶段"))
            {
                dirPath = dirPath+ "\\opendata\\";
            }            

            if (!Directory.Exists(dirPath))
            {
                Directory.CreateDirectory(dirPath);
            }


            string t1Path = dirPath + "\\tj2.json";
            var content = System.IO.File.ReadAllText(t1Path, System.Text.Encoding.UTF8);
            if (!String.IsNullOrEmpty(content))
            {
                jcrpms = JsonConvert.DeserializeObject<treeItem_6_2>(content);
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
            c1FlexGrid1.Cols[0].Name = headstrs_1_2[0];
            c1FlexGrid1.Cols[0].Caption = headstrs_1_2[0];
            c1FlexGrid1.Cols[1].Name = headstrs_1_2[1];
            c1FlexGrid1.Cols[1].Caption = headstrs_1_2[1];
			c1FlexGrid1.Cols[1].Visible = false;
            c1FlexGrid1.Cols[2].Name = headstrs_1_2[2];
            c1FlexGrid1.Cols[2].Caption = headstrs_1_2[2];
            c1FlexGrid1.Cols[3].Name = headstrs_1_2[3];
            c1FlexGrid1.Cols[3].Caption = headstrs_1_2[3];
            c1FlexGrid1.Cols[4].Name = headstrs_1_2[4];
            c1FlexGrid1.Cols[4].Caption = headstrs_1_2[4];
            c1FlexGrid1.Cols[5].Name = headstrs_1_2[5];
            c1FlexGrid1.Cols[5].Caption = headstrs_1_2[5];
            c1FlexGrid1.Cols[6].Name = headstrs_1_2[6];
            c1FlexGrid1.Cols[6].Caption = headstrs_1_2[6];
            c1FlexGrid1.Cols[7].Name = headstrs_1_2[7];
            c1FlexGrid1.Cols[7].Caption = headstrs_1_2[7];
            c1FlexGrid1.Cols[8].Name = headstrs_1_2[8];
            c1FlexGrid1.Cols[8].Caption = headstrs_1_2[8];
            c1FlexGrid1.Cols[9].Name = headstrs_1_2[9];
            c1FlexGrid1.Cols[9].Caption = headstrs_1_2[9];
            c1FlexGrid1.Cols[10].Name = headstrs_1_2[10];
            c1FlexGrid1.Cols[10].Caption = headstrs_1_2[10];
            c1FlexGrid1.Cols[11].Name = headstrs_1_2[11];
            c1FlexGrid1.Cols[11].Caption = headstrs_1_2[11];
            c1FlexGrid1.Cols[12].Name = headstrs_1_2[12];
            c1FlexGrid1.Cols[12].Caption = headstrs_1_2[12];

            c1FlexGrid1.Cols[13].Name = headstrs_1_2[13];
            c1FlexGrid1.Cols[13].Caption = headstrs_1_2[13];

            c1FlexGrid1.Cols[14].Name = headstrs_1_2[14];
            c1FlexGrid1.Cols[14].Caption = headstrs_1_2[14];

            c1FlexGrid1.Cols[15].Name = headstrs_1_2[15];
            c1FlexGrid1.Cols[15].Caption = headstrs_1_2[15];
            c1FlexGrid1.Cols[15].Visible = false;

            var col = c1FlexGrid1.Cols[10];
            col.DataType = typeof(string);

            col = c1FlexGrid1.Cols[11];
            col.DataType = typeof(string);

            col = c1FlexGrid1.Cols[5];
            col.DataType = typeof(string);
           // col.ComboList = "|㎡|元/月|元/年";

            col = c1FlexGrid1.Cols[6];
            col.DataType = typeof(string);
           // col.Format = "N2";

            col = c1FlexGrid1.Cols[7];
            col.DataType = typeof(string);
           // col.Format = "N2";

            col = c1FlexGrid1.Cols[8];
            col.DataType = typeof(string);
           // col.Format = "N2";

            col = c1FlexGrid1.Cols[9];
            col.DataType = typeof(string);
           // col.Format = "N2";
            col = c1FlexGrid1.Cols[0];
            col.DataType = typeof(string);
            col.Width = 60;

            col = c1FlexGrid1.Cols[1];
            col.DataType = typeof(string);
            col.Width = 60;

            col = c1FlexGrid1.Cols[2];
            col.DataType = typeof(string);
            col.Width = 60;
            col = c1FlexGrid1.Cols[3];
            col.DataType = typeof(string);
            col.Width = 150;
            col = c1FlexGrid1.Cols[4];
            col.DataType = typeof(string);
            col.Width = 100;

            col = c1FlexGrid1.Cols[0];
            col.StyleNew.ForeColor = Color.LightBlue;
            col = c1FlexGrid1.Cols[1];
            col.Width = 1;

            // outline tree
            c1FlexGrid1.Tree.Column = 0;
            c1FlexGrid1.Tree.Style = TreeStyleFlags.Simple;
            c1FlexGrid1.AllowMerging = AllowMergingEnum.None;

            // other
            c1FlexGrid1.AllowResizing = AllowResizingEnum.Columns;
            //c1FlexGrid1.SelectionMode = SelectionModeEnum.RowRange;

            PopulateGrid();
            UpdateFormula();
           // c1FlexGrid1.AutoSizeCols();
        }

        #region  初始化

        private void PopulateGrid()
        {
            c1FlexGrid1.Rows.Count = 1;
            GetXMLData(jcrpms as treeItem_6_2, jcrpms.Plevel);

            //int Lastindex = c1FlexGrid1.Rows.Count - 1;
            //if (Lastindex > 2)
            //{
            //    var rng = c1FlexGrid1.GetCellRange(1, 10, 1, 11);
            //    var newStyle = c1FlexGrid1.Styles.Add(null);
            //    newStyle.MergeWith(rng.StyleDisplay);
            //    rng.Style = newStyle;
            //    newStyle.DataType = typeof(string);
            //    newStyle.BackColor = Color.LightSalmon;
            //    c1FlexGrid1.Rows[1][10] = String.Format("=MIND({0}2:{1}{2})", "K", "K", Lastindex);
            //    c1FlexGrid1.Rows[1][11] = String.Format("=MAXD({0}2:{1}{2})", "L", "L", Lastindex);
            //}
        }

        private void GetXMLData(treeItem_6_2 node, int level)
        {
            // skip comment nodes
            //if (node.NodeType == XmlNodeType.Comment)
            //    return;

            // add new row for this node
            int row = c1FlexGrid1.Rows.Count;
            c1FlexGrid1.Rows.Add();

            List<treeItem_6_2> cnodes = node.GetChidchrens(node.id);

            // if (cnodes.Count == 0)
            {
                c1FlexGrid1[row, 0] = node.id;
                c1FlexGrid1[row, 1] = node.pid;

                c1FlexGrid1[row, 2] = node.Xvhao;
                c1FlexGrid1[row, 3] = node.Mcheng;
                c1FlexGrid1[row, 4] = node.Dzhi;
                c1FlexGrid1[row, 5] = node.Caption1;
                c1FlexGrid1[row, 6] = node.Caption2;
                c1FlexGrid1[row, 7] = node.Caption3;
                c1FlexGrid1[row, 8] = node.Caption4;
                c1FlexGrid1[row, 9] = node.Caption5;
                c1FlexGrid1[row, 10] = node.Caption6;
                c1FlexGrid1[row, 11] = node.Caption7;
                c1FlexGrid1[row, 12] = node.Caption8;
                c1FlexGrid1[row, 13] = node.Caption9;
                c1FlexGrid1[row, 14] = node.Caption10;
                c1FlexGrid1[row, 15] = node.name;
                //flex.SetCellStyle(row, 1, flex.Styles["Data"]);
            }

            // make new row a node
            c1FlexGrid1.Rows[row].IsNode = true;
            c1FlexGrid1.Rows[row].Node.Level = level;

            // if this node has children, get them as well
            if (cnodes.Count > 0)
            {
                // recurse to get children
                foreach (treeItem_6_2 child in node.GetChidchrens(node.id))
                {
                    treeItem_6_2 tchild = child as treeItem_6_2;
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

                string xvh = nd.Row[2].ToString();
                int lastindex = xvh.LastIndexOf('.');
                xvh = xvh.Remove(lastindex, xvh.Length - lastindex);

                var row1 = nd.Row;
                // add relative as requested by user
                // (could be a child or a sibling)
                var nd2 = nd.AddNode((NodeTypeEnum)7, " ");
                var row = nd2.Row;
                row[0] = (nd2.Level + 1) + "" + uuid.Substring(0, 3);
                row[1] = row1[1];
                row[2] = xvh + "." + (nd2.Index + 1);
                row[3] = " ";
                row[4] = " ";
                row[5] = " ";
                row[6] = " ";
                row[7] = " ";
                row[8] = " ";
                row[9] = " ";
                row[10] = " ";
                row[11] = " ";
                row[12] = " ";
                row[13] = " ";
                row[14] = " ";
                row[15] = uuid;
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

                string xvh = nd.Row[2].ToString();
                int lastindex = xvh.LastIndexOf('.');
                xvh = xvh.Remove(lastindex, xvh.Length - lastindex);
                var row1 = nd.Row;
                // add relative as requested by user
                // (could be a child or a sibling)
                var nd2 = nd.AddNode((NodeTypeEnum)6, " ");
                var row = nd2.Row;
                row[0] = (nd2.Level + 1) + "" + uuid.Substring(0, 3);
                row[1] = row1[1];
                row[2] = xvh + "." + (nd2.Index + 1);
                row[3] = " ";
                row[4] = " ";
                row[5] = " ";
                row[6] = " ";
                row[7] = " ";
                row[8] = " ";
                row[9] = " ";
                row[10] = " ";
                row[11] = " ";
                row[12] = " ";
                row[13] = " ";
                row[14] = " ";
                row[15] = uuid;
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
                row[2] = nd.Row[2] + "." + (nd2.Index + 1);
                row[3] = " ";
                row[4] = " ";
                row[5] = " ";
                row[6] = " ";
                row[7] = " ";
                row[8] = " ";
                row[9] = " ";
                row[10] = " ";
                row[11] = " ";
                row[12] = " ";
                row[13] = " ";
                row[14] = " ";
                row[15] = uuid;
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

            //for (int r = 1; r < rs; r++)
            //{
            //    for (int c = 6; c <= 9; c++)
            //    {
            //        object val = null;
            //        try
            //        {
            //            val = c1FlexGrid1.Evaluate(r, c);
            //        }
            //        catch (Exception x)
            //        {
            //            val = "ERR: " + x.Message;
            //        }
            //        this.Invoke(new ValueSetter(SetValue), new object[] { r, c, val });
            //    }
            //}
           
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
            Node nd = c1FlexGrid1.Rows[1].Node;
            var tlist = Table2List(nd);
            string treeitems = JsonConvert.SerializeObject(tlist);
            string t1Path = dirPath + "\\tj2.json";
            File.WriteAllText(t1Path, treeitems);
        }

        public treeItem_6_2 Table2List(Node nd)
        {
            // List<treeItem_6_2> rtreeitems = new List<treeItem_6_2>();

            var cnodes = nd.Nodes;
            var row = nd.Row;
            var ttree = new treeItem_6_2(nd.Level,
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
                var nodes = nd.Nodes;

                if (nodes != null && nodes.Any())
                {
                    var rng1 = c1FlexGrid1.GetCellRange(r, 1, r, headstrs_1_2.Length - 1);
                    var newStyle1 = c1FlexGrid1.Styles.Add(null);
                    newStyle1.MergeWith(rng1.StyleDisplay);
                    rng1.Style = newStyle1;
                    newStyle1.BackColor = Color.LightBlue;
                }
            }

        }

        private void c1FlexGrid1_CellChanged(object sender, RowColEventArgs e)
        {
            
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
