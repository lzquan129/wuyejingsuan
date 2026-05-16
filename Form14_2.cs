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
using System.Reflection;

namespace 物业精算
{
    /// <summary>
    /// 基础物业
    /// </summary>
    public partial class Form14_2 : FormBase
    {

        public string dirPath = "";

        public List<string> yearsall = new List<string>();

        public List<string> headstrs_2_1 = new List<string>()
        {
            "主键", "科目名称","预算年度",
            "预测合计","第1月","第2月","第3月","第4月","第5月","第6月","第7月","第8月","第9月","第10月","第11月","第12月",
            "预算-预测差异",
            "不含税合计","第1月","第2月","第3月","第4月","第5月","第6月","第7月","第8月","第9月","第10月","第11月","第12月",
            "预测进项税合计","第1月","第2月","第3月","第4月","第5月","第6月","第7月","第8月","第9月","第10月","第11月","第12月",
            "预测合计不含税"
        };

        public Form14_2()
        {
            formid = GlobalParam.openIds[23];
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

            string t2Path = dirPath + "\\opendata\\t142.json";           

            if (File.Exists(t2Path))
            {
                var content = System.IO.File.ReadAllText(t2Path, System.Text.Encoding.UTF8);
                if (!String.IsNullOrEmpty(content))
                {
                    GlobalParam.allrpms14_2 = JsonConvert.DeserializeObject<List<treeItem_12_1>>(content);
                }
            }
            //else
            //{
            //    //初始化
            //    yearsall = MsgHelper.GetYears("2023/1/1 0:00:00", "2025/12/31 23:00:00");
            //    string t1Path = dirPath + "\\t1.json";
            //    if (File.Exists(t1Path))
            //    {
            //        var content = System.IO.File.ReadAllText(t1Path, System.Text.Encoding.UTF8);
            //        if (!String.IsNullOrEmpty(content))
            //        {
            //            var trpms = JsonConvert.DeserializeObject<List<treeItem_1_1>>(content);
            //            //if (trpms != null && trpms.Count > 0)
            //            //{
            //            //    for (int i = 0; i < trpms.Count; i++)
            //            //    {
            //            //        int findex = GlobalParam.allrpms1_1.FindIndex(t => t.uuid.Equals(trpms[i].uuid));
            //            //        GlobalParam.allrpms1_1[findex] = trpms[i];
            //            //    }
            //            //}
            //            trpms.RemoveAt(0);
            //            DateTime lowd = trpms.Min(d => Convert.ToDateTime(d.bddata));
            //            DateTime upd = trpms.Max(d => Convert.ToDateTime(d.eddata));
            //            yearsall = MsgHelper.GetYearsd(lowd, upd);
            //        }
            //    }

            //    for (int i = 0; i < yearsall.Count; i++)
            //    {
            //        treeItem_2_1 t21 = new treeItem_2_1(Guid.NewGuid().ToString(), yearsall[i],"0","0","0","0","0");
            //        GlobalParam.allrpms2_1.Add(t21);
            //    }
            //    treeItem_2_1 thj = new treeItem_2_1(Guid.NewGuid().ToString(), "合计", "0", "0", "0", "0", "0");
            //    GlobalParam.allrpms2_1.Add(thj);
            //}
            //string t1Path = dirPath + "\\t1.json";
         
            InitFlexgrid();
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
            c1FlexGrid1.Cols.Count = headstrs_2_1.Count;
            c1FlexGrid1.Cols.Fixed = 0;
            c1FlexGrid1.ExtendLastCol = false;
            c1FlexGrid1.Cols[0].Name = headstrs_2_1[0];
            c1FlexGrid1.Cols[0].Caption = headstrs_2_1[0];
            c1FlexGrid1.Cols[0].Visible = false;

            c1FlexGrid1.Cols[1].Name = headstrs_2_1[1];
            c1FlexGrid1.Cols[1].Caption = headstrs_2_1[1];            

            for (int i = 2; i < headstrs_2_1.Count; i++)
            {
                var col = c1FlexGrid1.Cols[i];

                c1FlexGrid1.Cols[i].Name = headstrs_2_1[i];
                c1FlexGrid1.Cols[i].Caption = headstrs_2_1[i];

                col.DataType = typeof(string);
                col.Format = "N2";
            }

            var col2 = c1FlexGrid1.Cols[0];
            col2.Width = 1;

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
            c1FlexGrid1.Rows.Count = GlobalParam.allrpms14_2.Count + 1;

            Type myType = typeof(treeItem_12_1);

            // 获取MyClass的所有公共属性  
            PropertyInfo[] properties = myType.GetProperties();

            if (GlobalParam.allrpms14_2.Count > 0)
            {
                for (int i = 0; i < GlobalParam.allrpms14_2.Count; i++)
                {
                    c1FlexGrid1.Rows[i + 1][0] = GlobalParam.allrpms14_2[i].uuid;
                    c1FlexGrid1.Rows[i + 1][1] = GlobalParam.allrpms14_2[i].kmmc;

                    for (int j = 2; j < headstrs_2_1.Count; j++)
                    {                       
                        //c1FlexGrid1.Rows[i + 1][headstrs_2_1[2]] = GlobalParam.allrpms14_2[i].Caption1;
                        //c1FlexGrid1.Rows[i + 1][headstrs_2_1[3]] = GlobalParam.allrpms14_2[i].Caption2;
                        // 获取MyClass类型的Type信息  
                        
                        foreach (PropertyInfo property in properties)
                        {
                            if (property.Name.Contains("Caption") && property.Name.Substring(7).Equals((j - 1).ToString()))
                            {  
                                object valueys= GlobalParam.GetPropertyValue(GlobalParam.allrpms14_2[i], property.Name);
                                if (valueys == null)
                                {
                                    c1FlexGrid1.Rows[i + 1][j] ="";
                                }
                                else
                                {
                                    c1FlexGrid1.Rows[i + 1][j] = valueys.ToString();
                                }
                                break;
                            }
                        }                        
                    }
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
            string t2Path = dirPath + "opendata\\t141.json";
            if (File.Exists(t2Path))
            {
                var content = System.IO.File.ReadAllText(t2Path, System.Text.Encoding.UTF8);
                if (!String.IsNullOrEmpty(content))
                {
                    GlobalParam.allrpms14_1 = JsonConvert.DeserializeObject<List<treeItem_12_1>>(content);
                }
            }

            
            int rs = c1FlexGrid1.Cols.Count;

            //Node nd = c1FlexGrid1.Rows[1].Node;            

            int nindex = 1;
            GlobalParam.allrpms14_1[1].Caption1 = c1FlexGrid1.Evaluate(nindex, 2).ToString();

            for (int r = 3; r < rs; r++)
            {
                string nextr = c1FlexGrid1.Evaluate(nindex, r) == null ? "" : c1FlexGrid1.Evaluate(nindex, r).ToString();
                //int sindex = GlobalParam.allrpms2_1.IndexOf(sing25);

                Type myType = typeof(treeItem_12_1);

                // 获取MyClass的所有公共属性  
                PropertyInfo[] properties = myType.GetProperties();
                foreach (PropertyInfo property in properties)
                {
                    if (property.Name.Contains("Caption") && property.Name.Contains((r - 1).ToString()))
                    {
                        property.SetValue(GlobalParam.allrpms14_1[1], nextr);
                        break;
                    }
                }
            }
           
            string wtreeitems = JsonConvert.SerializeObject(GlobalParam.allrpms14_1);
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

            GlobalParam.allrpms16_2[6].Caption1 = c1FlexGrid1.Evaluate(nindex, 2).ToString();

            for (int r = 3; r < rs; r++)
            {
                string nextr = c1FlexGrid1.Evaluate(nindex, r).ToString();

                Type myType = typeof(treeItem_12_1);

                // 获取MyClass的所有公共属性  
                PropertyInfo[] properties = myType.GetProperties();
                foreach (PropertyInfo property in properties)
                {
                    if (property.Name.Contains("Caption") && property.Name.Contains((r - 1).ToString()))
                    {
                        property.SetValue(GlobalParam.allrpms16_2[6], nextr);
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
                        property.SetValue(GlobalParam.allrpms17_2[6], nextr);
                        break;
                    }
                }
            }

            wtreeitems = JsonConvert.SerializeObject(GlobalParam.allrpms17_2);
            File.WriteAllText(t4Path, wtreeitems);

        }




        #endregion

        private void Form2_1_Activated(object sender, EventArgs e)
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
