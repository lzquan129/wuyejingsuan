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
using System.Reflection;

namespace 物业精算
{
    /// <summary>
    /// 目标 物业
    /// </summary>
    public partial class Form12_2 : FormBase
    {

        public const int fixc = 1;

        public int preyearindex = 0;

        public string dirPath = "";

        public List<DateTime> yearsranges = new List<DateTime>(); 

        public List<string> yearsRG = new List<string>(); 

        public treeItem_12_2 rpms = new treeItem_12_2();

        public List<treeItem_12_2> listrpms = new List<treeItem_12_2>(); 

        public string[] headstrs_2_2 = new string[]
        {
            "id", "pid", "编号", "科目名称", " 单位 ", " 收入标准"," 收入基数"," 预算月度 "," 预算年度 "," 税率 "," 分摊方式 ",
            "预测合计","第1月","第2月","第3月","第4月","第5月","第6月","第7月","第8月","第9月","第10月","第11月","第12月",
            "预算-预测差异",
            "预测不含税合计","第1月A","第2月A","第3月A","第4月A","第5月A","第6月A","第7月A","第8月A","第9月A","第10月A","第11月A","第12月A",
            "预测合计销项税金","第1月B","第2月B","第3月B","第4月B","第5月B","第6月B","第7月B","第8月B","第9月B","第10月B","第11月B","第12月B",
            "含税不含税税金验算"
        };

        public Form12_2()
        {
            formid = GlobalParam.openIds[9];
            InitializeComponent();
            this.Text = formid;
            c1FlexGrid1.SelChange += _flex_SelChange;
            c1FlexGrid1.AfterEdit += c1FlexGrid1_AfterEdit;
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
            dirPath = GlobalParam.curtpath ;                           ;

            if (!Directory.Exists(dirPath))
            {
                Directory.CreateDirectory(dirPath);
            }

            //var tnode = new treeItem_1_2(0, "1", "基础物业收入", "", "", "",
            //    "", "", "", "2023/1/1 0:00:00", "2023/12/31 0:00:00",
            //    Guid.NewGuid().ToString(), "1", "root");
            //rpms = tnode;

            string t1Path = dirPath + "\\opendata\\t2.json";
            string t2Path = dirPath + "\\opendata\\t122.json";

            if (File.Exists(t2Path))
            {
                var content = System.IO.File.ReadAllText(t2Path, System.Text.Encoding.UTF8);
                if (!String.IsNullOrEmpty(content))
                {
                    List<treeItem_12_2> trmps22 = JsonConvert.DeserializeObject<List<treeItem_12_2>>(content);
                    InitFlexgrid();
                    foreach (treeItem_12_2 rp in trmps22)
                    {
                        //preyearindex = 0;
                        GetXMLData(rp, rp.Plevel);
                    }
                    //UpdateFormula();
                    c1FlexGrid1.AutoSizeCols();
                }               
                return;
            }

            if (File.Exists(t1Path))
            {
                var content = System.IO.File.ReadAllText(t1Path, System.Text.Encoding.UTF8);
                if (!String.IsNullOrEmpty(content))
                {
                    rpms = JsonConvert.DeserializeObject<treeItem_12_2>(content);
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
            c1FlexGrid1.Cols.Count = headstrs_2_2.Count();
            c1FlexGrid1.Cols.Fixed = fixc;
            c1FlexGrid1.ExtendLastCol = false;
            c1FlexGrid1.Cols[0].Name = headstrs_2_2[0];
            c1FlexGrid1.Cols[0].Caption = headstrs_2_2[0];
            c1FlexGrid1.Cols[1].Name = headstrs_2_2[1];
            c1FlexGrid1.Cols[1].Caption = headstrs_2_2[1];
            c1FlexGrid1.Cols[2].Name = headstrs_2_2[2];
            c1FlexGrid1.Cols[2].Caption = headstrs_2_2[2];

            for (int i = 3; i < headstrs_2_2.Count(); i++)
            {
                var col = c1FlexGrid1.Cols[i];

                c1FlexGrid1.Cols[i].Name = headstrs_2_2[i];
                c1FlexGrid1.Cols[i].Caption = headstrs_2_2[i];

                if (headstrs_2_2[i].Contains("A"))
                {
                    c1FlexGrid1.Cols[i].Caption = headstrs_2_2[i].Replace("A","");
                }

                if (headstrs_2_2[i].Contains("B"))
                {
                    c1FlexGrid1.Cols[i].Caption = headstrs_2_2[i].Replace("B", "");
                }

                if (i == 10)
                {
                    col = c1FlexGrid1.Cols[i];
                    col.DataType = typeof(string);
                    col.ComboList = "|按月分摊|自定义分摊";
                    //col.AllowEditing = false;
                }
                else
                {
                    col.DataType = typeof(string);
                    col.Format = "N2";
                    //col.AllowEditing = false;
                }
            }
          
            c1FlexGrid1.Cols[1].Visible = false;
            c1FlexGrid1.Cols[5].Visible = false;
            c1FlexGrid1.Cols[6].Visible = false;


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
            //yearsRG = GetYearsRG(rpms);

            var tnode = new treeItem_12_2();
            tnode.AddChildrens(rpms);
            GetXMLData2_1(tnode.children[0], tnode.Plevel + 1);

            //for (int i = 0; i < yearsRG.Count; i++)
            {
                //preyearindex = 0;
                //string year = yearsRG[i];
                /*var tnode = new treeItem_12_2(-1, "1", year + "年", year + "/12/31", "", "",
                    "", "", "", "", "", "", "", "", "", "", "", "0",new DateTime(Convert.ToInt32(year), 12, 31, 0, 0, 0), 
                    Guid.NewGuid().ToString(), "root", "superroot");*/
                /*var tnode = new treeItem_12_2();
                tnode.AddChildrens(rpms);
                GetXMLData2_1(tnode, tnode.Plevel + 1);*/
            }
           //  GetXMLData(rpms as treeItem_2_2, rpms.Plevel);
           // GetXMLData(rpms as treeItem_2_2, rpms.Plevel);
        }

        private void GetXMLData(treeItem_12_2 node, int level)
        {
            preyearindex++;
            // skip comment nodes
            //if (node.NodeType == XmlNodeType.Comment)
            //    return;

            // add new row for this node
            int row = c1FlexGrid1.Rows.Count;
            c1FlexGrid1.Rows.Add();

            List<treeItem_12_2> cnodes = node.GetChidchrens(node.id);

            Type myType = typeof(treeItem_12_2);

            // 获取MyClass的所有公共属性  
            PropertyInfo[] properties = myType.GetProperties();

            c1FlexGrid1.Rows[row][2]= GlobalParam.GetPropertyValue(node, "rowbh");
            //c1FlexGrid1.Rows[row][2] = GlobalParam.GetPropertyValue(node, "kmmc");

           
            int cindexK = headstrs_2_2.FindIndex(d => d.Equals(headstrs_2_2[11]));

            
            int cindexW2 = headstrs_2_2.FindIndex(d => d.Equals(headstrs_2_2[24]));
            
            int cindexX6 = headstrs_2_2.FindIndex(d => d.Equals(headstrs_2_2[25]));
            
            int cindexAK6 = headstrs_2_2.FindIndex(d => d.Equals(headstrs_2_2[38]));
            
            int cindexAY2 = headstrs_2_2.FindIndex(d => d.Equals(headstrs_2_2[headstrs_2_2.Length - 1]));

            int cindexH = headstrs_2_2.FindIndex(d => d.Equals(headstrs_2_2[8]));

            for (int j = 3; j < headstrs_2_2.Count(); j++)
            {
                foreach (PropertyInfo property in properties)
                {
                    if (property.Name.Contains("Caption") && property.Name.Substring(7).Equals((j - 2).ToString()))
                    {                       
                        object valueys = GlobalParam.GetPropertyValue(node, property.Name);
                        if (j == 4 || j == 11 || j == 9 || j == 10 || j == 24 || j == 25 || j == 38 || j == 51)
                        {
                            if(valueys==null  || string.IsNullOrEmpty(valueys.ToString()))
                            {
                                //c1FlexGrid1.Rows[row][j] = "0";
                                c1FlexGrid1[row, j] = "";
                            }
                            else
                            {
                                c1FlexGrid1[row, j] = valueys.ToString();
                                //c1FlexGrid1.Rows[row][j] = valueys.ToString();
                            }
                            //c1FlexGrid1.Rows[row][j] = string.IsNullOrEmpty(valueys.ToString()) ? "" : valueys.ToString();
                        }
                        else
                        {
                            if (valueys == null || string.IsNullOrEmpty(valueys.ToString()))
                            {
                                c1FlexGrid1[row, j] = "0";
                                //c1FlexGrid1.Rows[row][j] = "0";
                            }
                            else
                            {
                                c1FlexGrid1[row, j] = valueys.ToString();
                                //c1FlexGrid1.Rows[row][j] = valueys.ToString();
                            }
                            //c1FlexGrid1.Rows[row][j] = string.IsNullOrEmpty(valueys.ToString()) ? "0" : valueys.ToString();
                        }
                        break;
                    }
                }
            }           

            // make new row a node
            c1FlexGrid1.Rows[row].IsNode = true;
            c1FlexGrid1.Rows[row].Node.Level = level;

            // if this node has children, get them as well
            if (cnodes.Count > 0)
            {
                // recurse to get children
                foreach (treeItem_12_2 child in node.GetChidchrens(node.id))
                {
                    treeItem_12_2 tchild = child as treeItem_12_2;
                    GetXMLData(tchild, tchild == null ? level + 1 : tchild. Plevel);
                }
                   
            }
        }

        private void GetXMLData2_1(treeItem_12_2 node, int level)
        {
            //preyearindex++;
            // skip comment nodes
            //if (node.NodeType == XmlNodeType.Comment)
            //    return;

            // add new row for this node
            int row = c1FlexGrid1.Rows.Count;
            c1FlexGrid1.Rows.Add();

            try
            {

                List<treeItem_12_2> cnodes = node.GetChidchrens(node.id);

                c1FlexGrid1[row, 0] = node.id;
                c1FlexGrid1[row, 1] = node.pid;
                c1FlexGrid1[row, 2] = node.Caption1;
                c1FlexGrid1[row, 3] = node.Caption2;
                c1FlexGrid1[row, 4] = node.Caption4;
                c1FlexGrid1[row, 5] = node.Caption5;
                c1FlexGrid1[row, 6] = node.Caption6;
                string str7 = node.Caption7.Replace("H", "E");
                str7 = str7.Replace("G", "F");
                str7 = str7.Replace("I", "G");
                c1FlexGrid1[row, 7] = str7;
                string str8 = node.Caption8.Replace("I", "G");
                str8 = str8.Replace("J", "H");
                c1FlexGrid1[row, 8] = str8;
                c1FlexGrid1[row, 9] = node.Caption11;

                /*Type myType = typeof(treeItem_12_2);

                // 获取MyClass的所有公共属性  
                PropertyInfo[] properties = myType.GetProperties();

                for (int j = 2; j < 11; j++)
                {
                    foreach (PropertyInfo property in properties)
                    {
                        if (property.Name.Contains("Caption") && property.Name.Substring(7).Equals((j - 1).ToString()))
                        {
                            object valueys = GlobalParam.GetPropertyValue(node.children[0], property.Name);
                            if(valueys!=null)
                            {
                                c1FlexGrid1.Rows[row][j] = valueys.ToString();
                            }                        
                            break;
                        }
                    }
                }*/

                // make new row a node
                c1FlexGrid1.Rows[row].IsNode = true;
                c1FlexGrid1.Rows[row].Node.Level = level;

                // if this node has children, get them as well
                if (cnodes.Count > 0)
                {
                    // recurse to get children
                    foreach (treeItem_12_2 child in node.GetChidchrens(node.id))
                    {
                        treeItem_12_2 tchild = child as treeItem_12_2;
                        GetXMLData2_1(tchild, tchild == null ? level + 1 : tchild.Plevel + 1);
                    }

                }
            }
            catch (Exception)
            {
                return;
            }
        }

        private void GetYearRange(treeItem_12_2 node)
        {
            List<treeItem_12_2> cnodes = node.GetChidchrens(node.id);
            yearsranges.Add(Convert.ToDateTime(node.Caption9));
            yearsranges.Add(Convert.ToDateTime(node.Caption10));
            if (cnodes.Count > 0)
            {
                foreach (treeItem_12_2 child in node.GetChidchrens(node.id))
                {
                    treeItem_12_2 tchild = child as treeItem_12_2;
                    GetYearRange(tchild);
                }
            }
        }

        private List<string> GetYearsRG(treeItem_12_2 node)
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
            string t2Path = dirPath + "opendata\\t121.json";
            if (File.Exists(t2Path))
            {
                var content = System.IO.File.ReadAllText(t2Path, System.Text.Encoding.UTF8);
                if (!String.IsNullOrEmpty(content))
                {
                    GlobalParam.allrpms12_1 = JsonConvert.DeserializeObject<List<treeItem_12_1>>(content);
                }
            }

            List<treeItem_12_2> treeItem22S = new List<treeItem_12_2>();
            int rs = c1FlexGrid1.Cols.Count;

            Node nd = c1FlexGrid1.Rows[1].Node;
            treeItem_12_2 stree = Table2List(nd);
            treeItem22S.Add(stree);

            int nindex = nd.Row.Index;
            GlobalParam.allrpms12_1[1].Caption1= c1FlexGrid1.Evaluate(nindex, 8).ToString();

            for (int r = 11; r < rs; r++)
            {                
                string nextr = c1FlexGrid1.Evaluate(nindex, r).ToString();
                //int sindex = GlobalParam.allrpms2_1.IndexOf(sing25);

                Type myType = typeof(treeItem_12_1);

                // 获取MyClass的所有公共属性  
                PropertyInfo[] properties = myType.GetProperties();
                foreach (PropertyInfo property in properties)
                {
                    if (property.Name.Contains("Caption") && property.Name.Contains((r - 9).ToString()))
                    {
                        property.SetValue(GlobalParam.allrpms12_1[1], nextr);
                        break;
                    }
                }                                
            }

            string treeitems = JsonConvert.SerializeObject(treeItem22S);
            string t1Path = dirPath + "opendata\\t122.json";
            File.WriteAllText(t1Path, treeitems);

            string wtreeitems = JsonConvert.SerializeObject(GlobalParam.allrpms12_1);
            //string wt1Path = dirPath + "opendata\\t121.json";
            File.WriteAllText(t2Path, wtreeitems);

            string t3Path = dirPath + "opendata\\t162.json";
            if (File.Exists(t3Path))
            {
                var content = System.IO.File.ReadAllText(t3Path, System.Text.Encoding.UTF8);
                if (!String.IsNullOrEmpty(content))
                {
                    GlobalParam.allrpms16_2 = JsonConvert.DeserializeObject<List<treeItem_12_1>>(content);
                }
            }
                                               
            GlobalParam.allrpms16_2[1].Caption1 = c1FlexGrid1.Evaluate(nindex, 8).ToString();

            for (int r = 11; r < rs; r++)
            {
                string nextr = c1FlexGrid1.Evaluate(nindex, r).ToString();               

                Type myType = typeof(treeItem_12_1);

                // 获取MyClass的所有公共属性  
                PropertyInfo[] properties = myType.GetProperties();
                foreach (PropertyInfo property in properties)
                {
                    if (property.Name.Contains("Caption") && property.Name.Contains((r - 9).ToString()))
                    {
                        property.SetValue(GlobalParam.allrpms16_2[1], nextr);
                        break;
                    }
                }
            }

            wtreeitems = JsonConvert.SerializeObject(GlobalParam.allrpms16_2);           
            File.WriteAllText(t3Path, wtreeitems);

            string t4Path = dirPath + "opendata\\t172.json";
            if (File.Exists(t4Path))
            {
                var content = System.IO.File.ReadAllText(t4Path, System.Text.Encoding.UTF8);
                if (!String.IsNullOrEmpty(content))
                {
                    GlobalParam.allrpms17_2 = JsonConvert.DeserializeObject<List<treeItem_12_1>>(content);
                }
            }
            
            for (int r = 26; r < 38; r++)
            {
                string nextr = c1FlexGrid1.Evaluate(nindex, r).ToString();

                Type myType = typeof(treeItem_12_1);

                // 获取MyClass的所有公共属性  
                PropertyInfo[] properties = myType.GetProperties();
                foreach (PropertyInfo property in properties)
                {
                    if (property.Name.Contains("Caption") && property.Name.Contains((r + 4).ToString()))
                    {
                        property.SetValue(GlobalParam.allrpms17_2[1], nextr);
                        break;
                    }
                }
            }

            wtreeitems = JsonConvert.SerializeObject(GlobalParam.allrpms17_2);
            File.WriteAllText(t4Path, wtreeitems);

        }

        public treeItem_12_2 Table2List(Node nd)
        {
            // List<treeItem_1_2> rtreeitems = new List<treeItem_1_2>();

            var cnodes = nd.Nodes;
            var row = nd.Row;
            List<string> strlist = new List<string> { nd.Level.ToString()};
            for (int i=0; i< 53; i++)
            {
                strlist.Add(row[i] == null ? "" : row[i].ToString());
            }
            var ttree = new treeItem_12_2(strlist);
            /*var ttree = new treeItem_2_2(nd.Level,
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
                row[0].ToString(), row[1].ToString());*/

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
                if (nd.Data !=null && nd.Data.ToString().StartsWith("root"))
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

                String fum_K = "=";
                int cindexK = headstrs_2_2.FindIndex(d => d.Equals(headstrs_2_2[11]));

                String fum_W2 = "=";
                int cindexW2 = headstrs_2_2.FindIndex(d => d.Equals(headstrs_2_2[24]));
                String fum_X6 = "=";
                int cindexX6 = headstrs_2_2.FindIndex(d => d.Equals(headstrs_2_2[25]));
                String fum_AK6 = "=";
                int cindexAK6 = headstrs_2_2.FindIndex(d => d.Equals(headstrs_2_2[38]));
                String fum_AY2 = "=";
                int cindexAY2 = headstrs_2_2.FindIndex(d => d.Equals(headstrs_2_2[headstrs_2_2.Length-1]));

                int cindexH = headstrs_2_2.FindIndex(d => d.Equals(headstrs_2_2[8]));
                
                if (nodes != null && nodes.Any())
                {
                    for(int i=10;i< headstrs_2_2.Count();i++)
                    {
                        int cindex = headstrs_2_2.FindIndex(d => d.Equals(headstrs_2_2[i]));
                        if(i==10)
                        {
                            c1FlexGrid1[r, cindex] = "";
                        }

                        //object valueys = GlobalParam.GetPropertyValue(nd, "Caption8");
                        object valueys = c1FlexGrid1[r, cindexH];
                        if (i>11 && i<24)
                        {                            
                            c1FlexGrid1[r, cindex] = valueys.ToString().Replace("H", GlobalParam.ColumnLabelFromIndex(cindex));
                            fum_K += "+"+ GlobalParam.ColumnLabelFromIndex(cindex)+ r.ToString();
                        }
                        if (i == 24)
                        {
                            c1FlexGrid1[r, cindexK] = fum_K;

                            fum_W2 += GlobalParam.ColumnLabelFromIndex(cindexH) + r.ToString() + "-" + GlobalParam.ColumnLabelFromIndex(cindexK) + r.ToString();

                            c1FlexGrid1[r, cindexW2] = fum_W2;
                        }

                        if (i > 25 && i < 38)
                        {                            
                            c1FlexGrid1[r, cindex] = valueys.ToString().Replace("H", GlobalParam.ColumnLabelFromIndex(cindex));
                            fum_X6 += "+" + GlobalParam.ColumnLabelFromIndex(cindex) + r.ToString();
                        }

                        if (i == 38)
                        {
                            c1FlexGrid1[r, cindexX6] = fum_X6;
                        }

                        if (i > 38 && i < 51)
                        {
                            c1FlexGrid1[r, cindex] = valueys.ToString().Replace("H", GlobalParam.ColumnLabelFromIndex(cindex));
                            fum_AK6 += "+" + GlobalParam.ColumnLabelFromIndex(cindex) + r.ToString();
                        }
                        if (i == 51)
                        {
                            c1FlexGrid1[r, cindexAK6] = fum_AK6;

                            fum_AY2 += GlobalParam.ColumnLabelFromIndex(cindexK) + r.ToString() + "-" + "("+GlobalParam.ColumnLabelFromIndex(cindexX6) + r.ToString()+"+"+ GlobalParam.ColumnLabelFromIndex(cindexAK6) + r.ToString()+")";

                            c1FlexGrid1[r, cindexAY2] = fum_AY2;
                        }


                    }                   
                }
                else
                {                    
                    /*if (r > 1)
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

                    }*/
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

        private void c1FlexGrid1_AfterEdit(object sender, RowColEventArgs e)
        {
            if (e.Col == 10 && e.Row > 1)
            {
                if (c1FlexGrid1.Rows[e.Row][e.Col] != null)
                {
                    var str = c1FlexGrid1.Rows[e.Row][e.Col].ToString();

                    String fum_J = "=";
                    String fum_I = "=";
                    //int cindexJ = headstrs_2_2.FindIndex(d => d.Equals(headstrs_2_2[9]));
                    int cindexI = headstrs_2_2.FindIndex(d => d.Equals(headstrs_2_2[8]));
                    //int cindexH = headstrs_2_2.FindIndex(d => d.Equals(headstrs_2_2[7]));
                    int cindexG = headstrs_2_2.FindIndex(d => d.Equals(headstrs_2_2[6]));

                    int cindexH = headstrs_2_2.FindIndex(d => d.Equals(headstrs_2_2[8]));
                    String fum_K = "=";
                    int cindexK = headstrs_2_2.FindIndex(d => d.Equals(headstrs_2_2[11]));

                    String fum_W2 = "=";
                    int cindexW2 = headstrs_2_2.FindIndex(d => d.Equals(headstrs_2_2[24]));
                    String fum_X6 = "=";
                    int cindexX6 = headstrs_2_2.FindIndex(d => d.Equals(headstrs_2_2[25]));
                    String fum_AK6 = "=";
                    int cindexAK6 = headstrs_2_2.FindIndex(d => d.Equals(headstrs_2_2[38]));
                    String fum_AY2 = "=";
                    int cindexAY2 = headstrs_2_2.FindIndex(d => d.Equals(headstrs_2_2[headstrs_2_2.Length - 1]));

                    int cindexJ = headstrs_2_2.FindIndex(d => d.Equals(headstrs_2_2[9]));

                    Node nd = c1FlexGrid1.Rows[e.Row].Node;
                    if (nd.Children >= 1)
                    {
                        c1FlexGrid1.Rows[e.Row][e.Col] = "";
                        return;
                    }
                    var nodes = nd.Nodes;
                    int r = e.Row;
                    try
                    {
                        if (str.Contains("月"))
                        {
                            for (int i = 10; i < headstrs_2_2.Count(); i++)
                            {
                                int cindex = headstrs_2_2.FindIndex(d => d.Equals(headstrs_2_2[i]));
                                
                                if (i > 11 && i < 24)
                                {
                                    string fum_12 = "="+GlobalParam.ColumnLabelFromIndex(cindexH) + e.Row.ToString() + "/" + 12;
                                    c1FlexGrid1[e.Row, cindex] = fum_12;
                                    fum_K += "+" + GlobalParam.ColumnLabelFromIndex(cindex) + r.ToString();
                                }
                                if (i == 24)
                                {
                                    c1FlexGrid1[r, cindexK] = fum_K;

                                    fum_W2 += GlobalParam.ColumnLabelFromIndex(cindexH) + r.ToString() + "-" + GlobalParam.ColumnLabelFromIndex(cindexK) + r.ToString();

                                    c1FlexGrid1[r, cindexW2] = fum_W2;
                                }

                                if (i > 25 && i < 38)
                                {
                                    string fum_26 = "=" + GlobalParam.ColumnLabelFromIndex(cindex-14) + e.Row.ToString() + "/" + "("+"1"+"+"+ GlobalParam.ColumnLabelFromIndex(cindexJ) + e.Row.ToString() + ")";
                                    c1FlexGrid1[e.Row, cindex] = fum_26;
                                    //c1FlexGrid1[r, cindex] = valueys.ToString().Replace("H", GlobalParam.ColumnLabelFromIndex(cindex));
                                    fum_X6 += "+" + GlobalParam.ColumnLabelFromIndex(cindex) + r.ToString();
                                }

                                if (i == 38)
                                {
                                    c1FlexGrid1[r, cindexX6] = fum_X6;
                                }

                                if (i > 38 && i < 51)
                                {
                                    string fum_39 = "=" + GlobalParam.ColumnLabelFromIndex(cindex - 13) + e.Row.ToString() + "/" + "(" + "1" + "+" + GlobalParam.ColumnLabelFromIndex(cindexJ) + e.Row.ToString() + ")";
                                    c1FlexGrid1[e.Row, cindex] = fum_39;
                                    //c1FlexGrid1[r, cindex] = valueys.ToString().Replace("H", GlobalParam.ColumnLabelFromIndex(cindex));
                                    fum_AK6 += "+" + GlobalParam.ColumnLabelFromIndex(cindex) + r.ToString();
                                }
                                if (i == 51)
                                {
                                    c1FlexGrid1[r, cindexAK6] = fum_AK6;

                                    fum_AY2 += GlobalParam.ColumnLabelFromIndex(cindexK) + r.ToString() + "-" + "(" + GlobalParam.ColumnLabelFromIndex(cindexX6) + r.ToString() + "+" + GlobalParam.ColumnLabelFromIndex(cindexAK6) + r.ToString() + ")";

                                    c1FlexGrid1[r, cindexAY2] = fum_AY2;
                                }

                            }                            

                        }
                        if (str.Contains("自"))
                        {
                            for (int i = 10; i < headstrs_2_2.Count(); i++)
                            {
                                int cindex = headstrs_2_2.FindIndex(d => d.Equals(headstrs_2_2[i]));

                                if (i > 11 && i < 24)
                                {
                                    //string fum_12 = "=" + GlobalParam.ColumnLabelFromIndex(cindexH) + e.Row.ToString() + "/" + 12;
                                    //c1FlexGrid1[e.Row, cindex] = fum_12;
                                    fum_K += "+" + GlobalParam.ColumnLabelFromIndex(cindex) + r.ToString();
                                }
                                if (i == 24)
                                {
                                    c1FlexGrid1[r, cindexK] = fum_K;

                                    fum_W2 += GlobalParam.ColumnLabelFromIndex(cindexH) + r.ToString() + "-" + GlobalParam.ColumnLabelFromIndex(cindexK) + r.ToString();

                                    c1FlexGrid1[r, cindexW2] = fum_W2;
                                }

                                if (i > 25 && i < 38)
                                {
                                    //string fum_26 = "=" + GlobalParam.ColumnLabelFromIndex(cindex - 14) + e.Row.ToString() + "/" + "(" + "1" + "+" + GlobalParam.ColumnLabelFromIndex(cindexJ) + e.Row.ToString() + ")";
                                    //c1FlexGrid1[e.Row, cindex] = fum_26;
                                    //c1FlexGrid1[r, cindex] = valueys.ToString().Replace("H", GlobalParam.ColumnLabelFromIndex(cindex));
                                    fum_X6 += "+" + GlobalParam.ColumnLabelFromIndex(cindex) + r.ToString();
                                }

                                if (i == 38)
                                {
                                    c1FlexGrid1[r, cindexX6] = fum_X6;
                                }

                                if (i > 38 && i < 51)
                                {
                                    //string fum_39 = "=" + GlobalParam.ColumnLabelFromIndex(cindex - 13) + e.Row.ToString() + "/" + "(" + "1" + "+" + GlobalParam.ColumnLabelFromIndex(cindexJ) + e.Row.ToString() + ")";
                                    //c1FlexGrid1[e.Row, cindex] = fum_39;
                                    //c1FlexGrid1[r, cindex] = valueys.ToString().Replace("H", GlobalParam.ColumnLabelFromIndex(cindex));
                                    fum_AK6 += "+" + GlobalParam.ColumnLabelFromIndex(cindex) + r.ToString();
                                }
                                if (i == 51)
                                {
                                    c1FlexGrid1[r, cindexAK6] = fum_AK6;

                                    fum_AY2 += GlobalParam.ColumnLabelFromIndex(cindexK) + r.ToString() + "-" + "(" + GlobalParam.ColumnLabelFromIndex(cindexX6) + r.ToString() + "+" + GlobalParam.ColumnLabelFromIndex(cindexAK6) + r.ToString() + ")";

                                    c1FlexGrid1[r, cindexAY2] = fum_AY2;
                                }

                            }

                        }
                    }
                    catch (Exception)
                    {
                        return;
                    }
                }
                c1FlexGrid1.AutoSizeCols();
            }

            if (e.Col == 5 && e.Row == 1)
            {
                c1FlexGrid1.Rows[e.Row][e.Col] = "";
                return;
            }

           
        }
    }
}
