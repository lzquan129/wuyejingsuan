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
using Newtonsoft.Json;

namespace 物业精算
{
    public partial class FormW : Form
    {

        public string dirPath = "";

        public BindingList<treeItem> pms { get; set; }

        public string pname = "测试项目";

        public treeItem_1_4 rpms = new treeItem_1_4();

        public string[] headstrs_1_4 = new string[]
        {
            "id", "pid", "序号", "科目名称", "科目特征", "单位", "收入标准" ,
            "收入基数", "饱和月度", "饱和年度", "起始时间", "截止时间", "主键"
        };

        public FormW()
        {
            InitializeComponent();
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


            c1Command6.Enabled = row != 1;
            c1Command1.Enabled = row != 1;
            c1Command3.Enabled = row != 1;
            c1Command5.Enabled = row != 1;
            c1Command4.Enabled = row != 1;
            c1Command8.Enabled = row != 1;

            int col = c1FlexGrid1.Col;
            if (row > -1 && col > -1)
            {
                text = c1FlexGrid1[row, col] as string;
                address = c1FlexGrid1.GetAddress(row, col);               
            }
            _lblAddress.Text = address;
            _txtFormula.Text = text;
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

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

        private void FormW_Load(object sender, EventArgs e)
        {
            dirPath = GlobalParam.curtpath ;

            if (!Directory.Exists(dirPath))
            {
                Directory.CreateDirectory(dirPath);
            }

            InitLeftTree();

            //var tnode = new treeItem_1_4(0, "1", "顶层节点", " ", " ", "=I1/H1",
            //    "=SUM(H2:H3)", "=SUM(I2:I3)", "=SUM(J2:J3)", "2015/9/28 0:00:00", "2015/9/28 0:00:00",
            //    Guid.NewGuid().ToString(), "1", "root");
            //rpms = tnode;

            //tnode = new treeItem_1_4(1, "2", "一层节点", "特征1", "元/月", "15.75",
            //    "12", "=G2*H2", "=I2*12", "2015/9/28 0:00:00", "2015/9/28 0:00:00",
            //    Guid.NewGuid().ToString(), "21", "1");
            //rpms.AddChildrens(tnode);

            //tnode = new treeItem_1_4(1, "3", "一层节点", "特征2", "元/月", "12.98",
            //    "33", "=G3*H3", "=I3*12", "2015/9/28 0:00:00", "2015/9/28 0:00:00",
            //    Guid.NewGuid().ToString(), "22", "1");
            //rpms.AddChildrens(tnode);

            string t1Path = dirPath + "\\t1.json";

            var content = System.IO.File.ReadAllText(t1Path, System.Text.Encoding.UTF8);
            if (!String.IsNullOrEmpty(content))
            {
                rpms = JsonConvert.DeserializeObject<treeItem_1_4>(content);
            }

            // rpms = 
            InitFlexgrid();
        }

        private void InitFlexgrid()
        {
            c1FlexGrid1.SelectionMode = SelectionModeEnum.Cell;
            c1FlexGrid1.FocusRect = FocusRectEnum.Solid;
           
            c1FlexGrid1.Styles.Highlight.ForeColor = Color.Black;
            c1FlexGrid1.Styles.Highlight.BackColor = Color.LightBlue;
            c1FlexGrid1.Styles.Normal.Border.Style = BorderStyleEnum.Flat;
            c1FlexGrid1.Styles.Normal.Border.Color = Color.Black;

            c1FlexGrid1.Rows.Count = 1;
            c1FlexGrid1.Cols.Count = 13;
            c1FlexGrid1.Cols.Fixed = 0;
            c1FlexGrid1.ExtendLastCol = true;
            c1FlexGrid1[0, 0] = headstrs_1_4[0];
            c1FlexGrid1[0, 1] = headstrs_1_4[1];
            c1FlexGrid1[0, 2] = headstrs_1_4[2];
            c1FlexGrid1[0, 3] = headstrs_1_4[3];
            c1FlexGrid1[0, 4] = headstrs_1_4[4];
            c1FlexGrid1[0, 5] = headstrs_1_4[5];
            c1FlexGrid1[0, 6] = headstrs_1_4[6];
            c1FlexGrid1[0, 7] = headstrs_1_4[7];
            c1FlexGrid1[0, 8] = headstrs_1_4[8];
            c1FlexGrid1[0, 9] = headstrs_1_4[9];
            c1FlexGrid1[0, 10] = headstrs_1_4[10];
            c1FlexGrid1[0, 11] = headstrs_1_4[11];
            c1FlexGrid1[0, 12] = headstrs_1_4[12];
            c1FlexGrid1.Cols[12].Visible = false;

            var col = c1FlexGrid1.Cols[10];
            col.DataType = typeof(DateTime);
            col.Format = "d";
           // col.StarWidth = "*";
            col.MinWidth = 100;

            col = c1FlexGrid1.Cols[11];
            col.DataType = typeof(DateTime);
            col.Format = "d";
           // col.StarWidth = "*";
            col.MinWidth = 100;

            col = c1FlexGrid1.Cols[5];
            col.DataType = typeof(string);
            col.ComboList = "|元/月|元/年";

            col = c1FlexGrid1.Cols[6];
            col.DataType = typeof(string);
            col.Format = "N2";

            col = c1FlexGrid1.Cols[7];
            col.DataType = typeof(string);
            col.Format = "N2";

            // outline tree
            c1FlexGrid1.Tree.Column = 0;
            c1FlexGrid1.Tree.Style = TreeStyleFlags.Simple;
            c1FlexGrid1.AllowMerging = AllowMergingEnum.None;

            // other
            c1FlexGrid1.AllowResizing = AllowResizingEnum.Columns;
            c1FlexGrid1.SelectionMode = SelectionModeEnum.Cell;

            // read XML document into the grid
            //treeItem_1_1 root = rpms.SingleOrDefault(d => String.IsNullOrEmpty(d.ParentFeild));            
            //TreeNode tn = new TreeNode();
            //tn.Text = root.Caption2;
            //tn.Tag = root.Feild;
            //CreateTree(ref tn, root.Feild);
            PopulateGrid();
            c1FlexGrid1.AutoSizeCols();
        }

        #region  初始化

        private void PopulateGrid()
        {
            c1FlexGrid1.Rows.Count = 1;
            GetXMLData(rpms as treeItem_1_4, rpms.Plevel);
        }

        private void GetXMLData(treeItem_1_4 node, int level)
        {
            // skip comment nodes
            //if (node.NodeType == XmlNodeType.Comment)
            //    return;

            // add new row for this node
            int row = c1FlexGrid1.Rows.Count;
            c1FlexGrid1.Rows.Add();

            List<treeItem_1_4> cnodes = node.GetChidchrens(node.id);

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
            }

            // make new row a node
            c1FlexGrid1.Rows[row].IsNode = true;
            c1FlexGrid1.Rows[row].Node.Level = level;

            // if this node has children, get them as well
            if (cnodes.Count > 0)
            {
                // recurse to get children
                foreach (treeItem_1_4 child in node.GetChidchrens(node.id))
                {
                    treeItem_1_4 tchild = child as treeItem_1_4;
                    GetXMLData(tchild, tchild == null ? level + 1 : tchild. Plevel);
                }
                   
            }
        }

        #endregion

        /// <summary>
        /// 插入同级 上
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void c1Command6_Click(object sender, C1.Win.C1Command.ClickEventArgs e)
        {
            if (c1FlexGrid1.Rows.Count > 1)
            {
                string uuid = Guid.NewGuid().ToString().Replace("-", "");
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
            UpdateFormula();
        }
        /// <summary>
        /// 插入同级 下
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void c1Command1_Click(object sender, C1.Win.C1Command.ClickEventArgs e)
        {
            if (c1FlexGrid1.Rows.Count > 1)
            {
                // get current row//s node
                string uuid = Guid.NewGuid().ToString().Replace("-", "");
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
            UpdateFormula();
        }

        /// <summary>
        /// 插入 子级
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void c1Command2_Click(object sender, C1.Win.C1Command.ClickEventArgs e)
        {
            if (c1FlexGrid1.Rows.Count > 1)
            {

                string uuid = Guid.NewGuid().ToString().Replace("-", "");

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
            UpdateFormula();
        }

        /// <summary>
        /// 上移一级
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void c1Command3_Click(object sender, C1.Win.C1Command.ClickEventArgs e)
        {
            if (c1FlexGrid1.Rows.Count <= 1)
                return;
            // get current row//s node
            Node nd = c1FlexGrid1.Rows[c1FlexGrid1.Row].Node;
            nd.Move(NodeMoveEnum.Out);

            if (nd.Parent != null)
            {
                var rowc = nd.Row;
                var rowp = nd.Parent.Row;
                rowc[1] = rowp[0];
            }

            nd.EnsureVisible();
            c1FlexGrid1.Focus();

        }
        /// <summary>
        /// 下移 一级
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void c1Command5_Click(object sender, C1.Win.C1Command.ClickEventArgs e)
        {
            if (c1FlexGrid1.Rows.Count <= 1)
                return;
            // get current row//s node
            Node nd = c1FlexGrid1.Rows[c1FlexGrid1.Row].Node;

            nd.Move(NodeMoveEnum.In);

            if (nd.Parent != null)
            {
                var rowc = nd.Row;
                var rowp = nd.Parent.Row;
                rowc[1] = rowp[0];
            }

            nd.EnsureVisible();
            c1FlexGrid1.Focus();
        }
        /// <summary>
        /// 上
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void c1Command4_Click(object sender, C1.Win.C1Command.ClickEventArgs e)
        {
            if (c1FlexGrid1.Rows.Count <= 1)
                return;
            // get current row//s node
            Node nd = c1FlexGrid1.Rows[c1FlexGrid1.Row].Node;

            nd.Move(NodeMoveEnum.Up);
            // apply movement selected by the user
            // (this will move the selected node)           
            //else if (sender == btnMoveIn) nd.Move(NodeMoveEnum.In);
            //else if (sender == btnMoveUp) nd.Move(NodeMoveEnum.Up);
            //else if (sender == btnMoveDown) nd.Move(NodeMoveEnum.Down);
            //else if (sender == btnMoveFirst) nd.Move(NodeMoveEnum.First);
            //else if (sender == btnMoveLast) nd.Move(NodeMoveEnum.Last);
            // make sure the node is still visible

            UpdateFormula();
            nd.EnsureVisible();
            c1FlexGrid1.Focus();
        }
        /// <summary>
        /// 下
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void c1Command8_Click(object sender, C1.Win.C1Command.ClickEventArgs e)
        {
            if (c1FlexGrid1.Rows.Count <= 1)
                return;
            // get current row//s node
            Node nd = c1FlexGrid1.Rows[c1FlexGrid1.Row].Node;

            nd.Move(NodeMoveEnum.Down);
            // apply movement selected by the user
            // (this will move the selected node)           
            //else if (sender == btnMoveIn) nd.Move(NodeMoveEnum.In);
            //else if (sender == btnMoveUp) nd.Move(NodeMoveEnum.Up);
            //else if (sender == btnMoveDown) nd.Move(NodeMoveEnum.Down);
            //else if (sender == btnMoveFirst) nd.Move(NodeMoveEnum.First);
            //else if (sender == btnMoveLast) nd.Move(NodeMoveEnum.Last);
            // make sure the node is still visible

            // Row row = nd.Row;
            UpdateFormula();

            nd.EnsureVisible();
            c1FlexGrid1.Focus();
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void c1Command7_Click(object sender, C1.Win.C1Command.ClickEventArgs e)
        {
            // get current node
            Node nd = null;
            if (0 < c1FlexGrid1.Rows.Count && 0 <= c1FlexGrid1.Row && c1FlexGrid1.Row < c1FlexGrid1.Rows.Count)
            {
                nd = c1FlexGrid1.Rows[c1FlexGrid1.Row].Node;
            }

            if (nd != null)
            {
                #if EASYWAY
			            // easy way:
			            nd.RemoveNode();
                #else
                // slightly harder way:
                CellRange rg = nd.GetCellRange();
                c1FlexGrid1.Rows.RemoveRange(rg.TopRow, rg.BottomRow - rg.TopRow + 1);
                #endif
                // done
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
        private void c1Command9_Click(object sender, C1.Win.C1Command.ClickEventArgs e)
        {
            SaveFileDialog dlg = new SaveFileDialog();
            dlg.DefaultExt = "xlsx";
            dlg.FileName = "*.xlsx";
            if (dlg.ShowDialog() != DialogResult.OK)
                return;

            // save grid as sheet in the book
            //FileFlags flags =FileFlags.IncludeFixedCells ;
            //c1FlexGrid1.SaveGrid(dlg.FileName, FileFormatEnum.Excel, flags);

            int r = 1;
            int c = 8;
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
            c1FlexGrid1.SaveExcel(dlg.FileName, "sheet01",
            FileFlags.VisibleOnly | FileFlags.IncludeFixedCells | FileFlags.AsDisplayed | FileFlags.Outline | FileFlags.IncludeMergedRanges);

        }

        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void c1Command10_Click(object sender, C1.Win.C1Command.ClickEventArgs e)
        {

            Node nd = c1FlexGrid1.Rows[1].Node;
            var tlist = Table2List(nd);
            string treeitems = JsonConvert.SerializeObject(tlist);
            string t1Path = dirPath + "\\t1.json";
            File.WriteAllText(t1Path, treeitems);

        }

        public treeItem_1_4 Table2List(Node nd)
        {
            // List<treeItem_1_4> rtreeitems = new List<treeItem_1_4>();

            var cnodes = nd.Nodes;
            var row = nd.Row;
            var ttree = new treeItem_1_4(nd.Level,
                row[2].ToString(),
                row[3].ToString(),
                row[4].ToString(),
                row[5].ToString(),
                row[6].ToString(),
                row[7].ToString(),
                row[8].ToString(), 
                row[9].ToString(),
                row[10].ToString(),
                row[11].ToString(),
                row[12].ToString(),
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


        private void UpdateFormula()
        {
            int rs = c1FlexGrid1.Rows.Count;
            int cs = c1FlexGrid1.Cols.Count;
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
                int rw = 1;
                int c = 8;
                c1FlexGrid1[rw, c] = String.Format("=SUM(I{0}:I{1})", 2, rs - 1);
                c = 9;
                c1FlexGrid1[rw, c] = String.Format("=SUM(J{0}:J{1})", 2, rs - 1);
            }

        }


    }
}
