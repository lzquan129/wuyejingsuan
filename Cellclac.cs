using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using C1.Util.Win;
using C1.Win.C1FlexGrid;
using System.IO;
using Newtonsoft.Json;
using DevExpress.Utils.Extensions;
using System.Windows;
//using Laura.Compute;

namespace 物业精算
{
    public partial class Cellclac : UserControl
    {
        private List<string> Headers4 = new List<string> { "id", "特征", "变量", "计算式", "数值", "类型", "备注" };

        private List<string> Headers3 = new List<string> { "id", "特征", "变量", "计算式", "数值", "类型", "备注" };

        //private List<string> Headers4 = new List<string> { "id", "特征", "变量", "计算式", "数值", "类型" };

        //private List<string> Headers3 = new List<string> { "id", "特征", "变量", "计算式", "数值", "类型" };

        private Dictionary<string, string> pd = new Dictionary<string, string>();

        private Dictionary<string, string> cd = new Dictionary<string, string>();

        private Dictionary<string, string> pd3 = new Dictionary<string, string>();

        private Dictionary<string, string> cd3 = new Dictionary<string, string>();

        public event EventHandler fuzhi; 

        public string spath { get; set; }

        public string oldcellid { get; set; }
        public string curcellid { get; set; }
        public Cellclac()
        {
            InitializeComponent();
            oldcellid = "";
            grid3.SelChange += grid3_SelChange;
            grid4.SelChange += grid4_SelChange;                       
        }

        /// <summary>
        /// 保存框的调整后的高度
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /*protected  override  void OnResize(EventArgs e)
        {
            Properties.Settings.Default.cellclacHeight = this.Height;
            Properties.Settings.Default.Save();

            System.Windows.Forms.MessageBox.Show("11111："+ Properties.Settings.Default.cellclacHeight);

            base.OnResize(e);
        }*/
       
        void grid3_SelChange(object sender, EventArgs e)
        {
            int row = grid3.Row;

            int col = grid3.Col;
            if (row > 0 && col == 4)
            {
                // text = c1FlexGrid1[row, col] as string;
                // address = c1FlexGrid1.GetAddress(row, col);
                if (grid3[row, col] != null)
                {
                    object vb = grid3.Evaluate(row, col);
                    txtOut2.Text = vb.ToString();
                }
                else
                {
                    txtOut2.Text = string.Empty;
                }             
            }
        }

        void grid4_SelChange(object sender, EventArgs e)
        {
            int row = grid4.Row;

            int col = grid4.Col;
            if (row > 0 && col == 4)
            {
                // text = c1FlexGrid1[row, col] as string;
                // address = c1FlexGrid1.GetAddress(row, col);
                // txtOut.Text = (grid4[row, col] ?? String.Empty).ToString();
                if (grid4[row, col] != null)
                {
                    object vb = grid4.Evaluate(row, col);
                    txtOut.Text = vb.ToString();
                }
                else
                {
                    txtOut.Text = string.Empty;
                }    
            }
        }

        private void InitFlexGrid3()
        {
            grid3.DataSource = null;
            grid3.AllowMerging = AllowMergingEnum.Custom;
            grid3.Rows.Count = 1;
            grid3.Rows.Fixed = 1;

            grid3.Cols.Count = Headers3.Count;
            for (int i = 0; i < Headers3.Count; i++)
            {
                grid3[0, i] = Headers3[i];
                grid3.Cols[i].Width = 100;
            }
            grid3.Cols[1].Width = 300;
            grid3.Cols[2].Width = 150;
            var col = grid3.Cols[5];
            col.DataType = typeof(string);
            col.ComboList = "|中间值|结果";


            // outline tree
            grid3.Tree.Column = 0;
            grid3.Tree.Style = TreeStyleFlags.Simple;
            grid3.AllowMerging = AllowMergingEnum.None;

            CellStyle style = grid3.Styles.Add("cols_center");
            style.TextAlign = TextAlignEnum.CenterCenter;
            style.BackColor = Color.LightGray;
            grid3.Rows[0].Style = style;
            grid3.Rows[0].Height = 25;
            // some settings to make the marquee look nice
            grid3.Styles.Highlight.ForeColor = Color.Black;
            grid3.Styles.Highlight.BackColor = Color.LightBlue;
            grid3.FocusRect = FocusRectEnum.Solid;
            grid3.AllowDragging = AllowDraggingEnum.Both;
            //c1FlexGrid1.AllowDragging = AllowDraggingEnum.None;
            grid3.AllowResizing = AllowResizingEnum.Columns;
            grid3.Styles.Normal.Border.Style = BorderStyleEnum.Flat;
            grid3.Styles.Normal.Border.Color = Color.Black;
            grid3.AllowMerging = AllowMergingEnum.None;

            grid3.Update();
        }

        private void InitFlexGrid4()
        {
            grid4.DataSource = null;
            grid4.AllowMerging = AllowMergingEnum.Custom;
            grid4.Rows.Count = 1;
            grid4.Rows.Fixed = 1;

            grid4.Cols.Count = Headers4.Count;
            for (int i = 0; i < Headers4.Count; i++)
            {
                grid4[0, i] = Headers4[i];
                grid4.Cols[i].Width = 100;
            }
            grid4.Cols[1].Width = 300;
            grid4.Cols[2].Width = 150;
            var col = grid4.Cols[5];
            col.DataType = typeof(string);
            col.ComboList = "|中间值|结果";


            // outline tree
            grid4.Tree.Column = 0;
            grid4.Tree.Style = TreeStyleFlags.Simple;
            grid4.AllowMerging = AllowMergingEnum.None;

            CellStyle style = grid4.Styles.Add("cols_center");
            style.TextAlign = TextAlignEnum.CenterCenter;
            style.BackColor = Color.LightGray;
            grid4.Rows[0].Style = style;
            grid4.Rows[0].Height = 25;
            // some settings to make the marquee look nice
            grid4.Styles.Highlight.ForeColor = Color.Black;
            grid4.Styles.Highlight.BackColor = Color.LightBlue;
            grid4.FocusRect = FocusRectEnum.Solid;
            grid4.AllowDragging = AllowDraggingEnum.Both;
            //c1FlexGrid1.AllowDragging = AllowDraggingEnum.None;
            grid4.AllowResizing = AllowResizingEnum.Columns;
            grid4.Styles.Normal.Border.Style = BorderStyleEnum.Flat;
            grid4.Styles.Normal.Border.Color = Color.Black;
            grid4.AllowMerging = AllowMergingEnum.None;

            grid4.Update();

        }

        private void Cellclac_Load(object sender, EventArgs e)
        {
            InitFlexGrid4();
            InitFlexGrid3();
        }

        private void btnZj_Click(object sender, EventArgs e)
        {
            int index = grid4.Rows.Add().Index;
            grid4.Rows[index][0] = index + "";
            grid4.Rows[index][5] = "中间值";

            grid4.Rows[index].IsNode = true;
            grid4.Rows[index].Node.Level = 0;
            grid4.Update();
        }

        private void btnJian_Click(object sender, EventArgs e)
        {
            int cint = grid4.Row;
            grid4.RemoveItem(cint);
            grid4.Update();
        }

        /// <summary>
        /// 计算
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnClac_Click(object sender, EventArgs e)
        {           
            UpdateFormula();
        }


        private string Getfumaler(int col, int row)
        {
            var rem = col % 26;
            var s = (char)((int)'A' + rem);
            return s + "" + row;
        }

        private void grid4_CellChanged(object sender, RowColEventArgs e)
        {
            //if (e.Col == 3 && e.Row >= 1)
            //{
            //    UpdateFormula();
            //}
            if (e.Row >= 1)
            {
                if (e.Col == 3 || e.Col == 5)
                {
                    UpdateFormula();
                }
            }
        }
        /// <summary>
        /// 上移
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void butShangyi_Click(object sender, EventArgs e)
        {
            if (grid4.Rows.Count <= 1)
                return;
            // get current row//s node
            Node nd = grid4.Rows[grid4.Row].Node;

            nd.Move(NodeMoveEnum.Up);

            nd.EnsureVisible();
            grid4.Focus();
            UpdateFormula();
        }
        /// <summary>
        /// 下移
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnXiay_Click(object sender, EventArgs e)
        {
            if (grid4.Rows.Count <= 1)
                return;
            // get current row//s node
            Node nd = grid4.Rows[grid4.Row].Node;

            nd.Move(NodeMoveEnum.Down);
            nd.EnsureVisible();
            grid4.Focus();
            UpdateFormula();
        }
        /// <summary>
        /// 赋值1
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnFZ1_Click(object sender, EventArgs e)
        {
            if (fuzhi != null)
            {
                string[] rowcols = curcellid.Split(',');
                Wargs wag = new Wargs();
                wag.cvalue1 = txtOut.Text;
                wag.prow = Convert.ToInt32(rowcols[0]);
               // wag.pcol = Convert.ToInt32(rowcols[1]);
                wag.valuetype = 4;
                fuzhi(this, wag);

            }
        }

        private void UpdateFormula()
        {
            int rs = grid4.Rows.Count;
            int col = 3;

            // String clacstr = "";
            String bianliang = "";
            String gongshi = "";
            pd.Clear();
            cd.Clear();
            for (int r = 1; r < rs; r++)
            {
                // gongshi = grid4.Rows[r][col].ToString();
                bianliang = (grid4.Rows[r][col - 1] ?? String.Empty).ToString();
                gongshi = (grid4.Rows[r][col] ?? String.Empty).ToString();
                //if (String.IsNullOrEmpty(bianliang))
                //{
                //    return;
                //}
                //if (String.IsNullOrEmpty(gongshi))
                //{
                //    return;
                //}

                if (!String.IsNullOrEmpty(bianliang) &&
                    !String.IsNullOrEmpty(gongshi))
                {
                    if (Extensions.IsDecimal(gongshi))
                    {
                        if (!pd.ContainsKey(bianliang))
                        {
                            pd.Add(bianliang, Getfumaler(col + 1, r));
                        }
                    }
                    else
                    {
                        cd.Add(gongshi, Getfumaler(col + 1, r));
                        if (!pd.ContainsKey(bianliang))
                        {
                            pd.Add(bianliang, Getfumaler(col + 1, r));
                            // pd.Add(bianliang, grid4.Evaluate(r, col + 2).ToString());
                        }
                    }
                }

                grid4.Rows[r][col + 1] = gongshi;

            }

            for (int r = 1; r < rs; r++)
            {
                string cellformuler = (grid4.Rows[r][col] ?? String.Empty).ToString();
                if (!String.IsNullOrEmpty(cellformuler))
                {
                    if (!Extensions.IsDecimal(cellformuler))
                    {
                        string calcstrkey = "";
                        cd.TryGetValue(cellformuler, out calcstrkey);
                        if (!String.IsNullOrEmpty(calcstrkey))
                        {
                            foreach (var key in pd.Keys)
                            {
                                string outv = "";
                                pd.TryGetValue(key, out outv);
                                cellformuler = cellformuler.Replace(key, outv);
                            }
                            grid4.Rows[r][col + 1] = "=" + cellformuler;
                        }
                    }
                }
            }
        }

        public onecell Save()
        {
            if (String.IsNullOrEmpty(curcellid))
            {
                return null;
            }

            onecell sonec = new onecell(curcellid);
            // sonec.cellindex = cellid;
            sonec.strtab1 = textBox1.Text;
            sonec.strtab2 = textBox2.Text;
            sonec.strtab5 = textBox3.Text;

            List<grid3item> tgrid3 = new List<grid3item>();

            for (int i = 1; i < grid3.Rows.Count; i++)
            {
                var row = grid3.Rows[i];
                var ttree = new grid3item(row[0] == null ? " " : row[0].ToString(),
                    row[1] == null ? " " : row[1].ToString(),
                    row[2] == null ? " " : row[2].ToString(),
                    row[3] == null ? " " : row[3].ToString(),
                    row[4] == null ? " " : row[4].ToString(),
                    row[5] == null ? " " : row[5].ToString(),
                    row[6] == null ? " " : row[6].ToString());
            tgrid3.Add(ttree);
            }

            sonec.grid3items = tgrid3;

            List<grid4item> tgrid4 = new List<grid4item>();

            for (int i = 1; i < grid4.Rows.Count; i++)
            {
                var row = grid4.Rows[i];
                var ttree = new grid4item(row[0] == null ? " " : row[0].ToString(),
                    row[1] == null ? " " : row[1].ToString(),
                    row[2] == null ? " " : row[2].ToString(),
                    row[3] == null ? " " : row[3].ToString(),
                    row[4] == null ? " " : row[4].ToString(),
                    row[5] == null ? " " : row[5].ToString(),
                    row[6] == null ? " " : row[6].ToString());
                tgrid4.Add(ttree);
            }
            sonec.grid4items = tgrid4;
            //
            return sonec;
        }

        public void Open()
        {
            
        }

        // grid 3

        private void UpdateFormula3()
        {
            int rs = grid3.Rows.Count;
            int col = 3;

            // String clacstr = "";
            String bianliang = "";
            String gongshi = "";
            pd3.Clear();
            cd3.Clear();
            for (int r = 1; r < rs; r++)
            {
                // gongshi = grid3.Rows[r][col].ToString();
                bianliang = (grid3.Rows[r][col - 1] ?? String.Empty).ToString();
                gongshi = (grid3.Rows[r][col] ?? String.Empty).ToString();
                //if (String.IsNullOrEmpty(bianliang))
                //{
                //    return;
                //}
                //if (String.IsNullOrEmpty(gongshi))
                //{
                //    return;
                //}


                if (!String.IsNullOrEmpty(bianliang) &&
                    !String.IsNullOrEmpty(gongshi))
                {
                    if (Extensions.IsDecimal(gongshi))
                    {
                        if (!pd3.ContainsKey(bianliang))
                        {
                            pd3.Add(bianliang, Getfumaler(col + 1, r));
                        }
                    }
                    else
                    {
                        cd3.Add(gongshi, Getfumaler(col + 1, r));
                        if (!pd3.ContainsKey(bianliang))
                        {
                            pd3.Add(bianliang, Getfumaler(col + 1, r));
                        }
                    }
                }
                grid3.Rows[r][col + 1] = gongshi;
            }

            for (int r = 1; r < rs; r++)
            {
                var cellformuler = (grid3.Rows[r][col] ?? String.Empty).ToString();
                if (!String.IsNullOrEmpty(cellformuler))
                {
                    if (!Extensions.IsDecimal(cellformuler))
                    {
                        string calcstrkey = "";
                        cd3.TryGetValue(cellformuler, out calcstrkey);
                        if (!String.IsNullOrEmpty(calcstrkey))
                        {
                            foreach (var key in pd3.Keys)
                            {
                                string outv = "";
                                pd3.TryGetValue(key, out outv);
                                cellformuler = cellformuler.Replace(key, outv);
                            }
                            grid3.Rows[r][col + 1] = "=" + cellformuler;
                        }
                    }
                }  
            }
        }


        private void btnZJ2_Click(object sender, EventArgs e)
        {
            int index = grid3.Rows.Add().Index;
            grid3.Rows[index][0] = index + "";
            grid3.Rows[index][5] = "中间值";

            grid3.Rows[index].IsNode = true;
            grid3.Rows[index].Node.Level = 0;
            grid3.Update();
        }

        private void btnXJ2_Click(object sender, EventArgs e)
        {
            int cint = grid3.Row;
            grid3.RemoveItem(cint);
            grid3.Update();
        }

        private void btnSY2_Click(object sender, EventArgs e)
        {
            if (grid3.Rows.Count <= 1)
                return;
            // get current row//s node
            Node nd = grid3.Rows[grid3.Row].Node;

            nd.Move(NodeMoveEnum.Up);

            nd.EnsureVisible();
            grid3.Focus();
            UpdateFormula3();
        }
        /// <summary>
        /// 下移
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnXY2_Click(object sender, EventArgs e)
        {
            if (grid3.Rows.Count <= 1)
                return;
            // get current row//s node
            Node nd = grid3.Rows[grid3.Row].Node;

            nd.Move(NodeMoveEnum.Down);
            nd.EnsureVisible();
            grid3.Focus();
            UpdateFormula3();
        }

        private void btnClac2_Click(object sender, EventArgs e)
        {
            UpdateFormula3();
        }
        /// <summary>
        /// 赋值2
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnFZ2_Click(object sender, EventArgs e)
        {
            if (fuzhi != null)
            {
                string[] rowcols = curcellid.Split(',');
                Wargs wag = new Wargs();
                wag.cvalue1 = txtOut2.Text;
                wag.prow = Convert.ToInt32(rowcols[0]);
                // wag.pcol = Convert.ToInt32(rowcols[1]);
                wag.valuetype = 3;
                fuzhi(this, wag);

            }
        }

        /// <summary>
        /// cell change
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void grid3_CellChanged(object sender, RowColEventArgs e)
        {
            //if (e.Col == 3 && e.Row >= 1)
            //{
            //    UpdateFormula3();
            //}

            if (e.Row >= 1)
            {
                if (e.Col == 3 || e.Col == 5)
                {
                    UpdateFormula3();
                }
            }

        }

        /// <summary>
        /// 刷新
        /// </summary>
        public void RefreshGrid(string mucellid)
        {
            //this.textBox1.Text = mucellid;
            curcellid = mucellid;


        }


        public onecell RefreshGridcell(onecell onecell)
        {            
            txtOut.Text = "";
            txtOut2.Text = "";
            //cellid = onecell.;
            if (String.IsNullOrEmpty(curcellid))
            {
                curcellid = onecell.cellindex;

                if (onecell.grid3items.Count > 0)
                {
                    grid3.Rows.Count = onecell.grid3items.Count + 1;
                    for (int i = 0; i < onecell.grid3items.Count; i++)
                    {
                        grid3.Rows[i + 1][0] = onecell.grid3items[i].id;
                        grid3.Rows[i + 1][1] = onecell.grid3items[i].tezheng;
                        grid3.Rows[i + 1][2] = onecell.grid3items[i].bianliang;
                        grid3.Rows[i + 1][3] = onecell.grid3items[i].jsshi;
                        grid3.Rows[i + 1][4] = onecell.grid3items[i].shuzhi;
                        grid3.Rows[i + 1][5] = onecell.grid3items[i].leixing;
                        grid3.Rows[i + 1][6] = onecell.grid3items[i].jieguo;
                    }
                }
                if (onecell.grid4items.Count > 0)
                {
                    grid4.Rows.Count = onecell.grid4items.Count + 1;
                    for (int i = 0; i < onecell.grid4items.Count; i++)
                    {
                        grid4.Rows[i + 1][0] = onecell.grid4items[i].id;
                        grid4.Rows[i + 1][1] = onecell.grid4items[i].tezheng;
                        grid4.Rows[i + 1][2] = onecell.grid4items[i].bianliang;
                        grid4.Rows[i + 1][3] = onecell.grid4items[i].jsshi;
                        grid4.Rows[i + 1][4] = onecell.grid4items[i].shuzhi;
                        grid4.Rows[i + 1][5] = onecell.grid4items[i].leixing;
                        grid4.Rows[i + 1][6] = onecell.grid4items[i].jieguo;
                    }
                }

                textBox1.Text = String.IsNullOrEmpty(onecell.strtab1) ? "" : onecell.strtab1;
                textBox2.Text = String.IsNullOrEmpty(onecell.strtab2) ? "" : onecell.strtab2;
                textBox3.Text = String.IsNullOrEmpty(onecell.strtab5) ? "" : onecell.strtab5;
                
                return null;
            }

            onecell sonec = new onecell(curcellid);
            // sonec.cellindex = cellid;
            sonec.strtab1 = textBox1.Text;
            sonec.strtab2 = textBox2.Text;
            sonec.strtab5 = textBox3.Text;

            List<grid3item> tgrid3 = new List<grid3item>();

            for (int i = 1; i < grid3.Rows.Count; i++)
            {
                var row = grid3.Rows[i];
                var ttree = new grid3item(row[0] == null ? " " : row[0].ToString(),
                    row[1] == null ? " " : row[1].ToString(),
                    row[2] == null ? " " : row[2].ToString(),
                    row[3] == null ? " " : row[3].ToString(),
                    row[4] == null ? " " : row[4].ToString(),
                    row[5] == null ? " " : row[5].ToString(),
                    row[6] == null ? " " : row[6].ToString());
                tgrid3.Add(ttree);
            }

            sonec.grid3items = tgrid3;

            List<grid4item> tgrid4 = new List<grid4item>();

            for (int i = 1; i < grid4.Rows.Count; i++)
            {
                var row = grid4.Rows[i];
                var ttree = new grid4item(row[0] == null ? " " : row[0].ToString(),
                    row[1] == null ? " " : row[1].ToString(),
                    row[2] == null ? " " : row[2].ToString(),
                    row[3] == null ? " " : row[3].ToString(),
                    row[4] == null ? " " : row[4].ToString(),
                    row[5] == null ? " " : row[5].ToString(),
                    row[6] == null ? " " : row[6].ToString());
                tgrid4.Add(ttree);
            }
            sonec.grid4items = tgrid4;
            //
            curcellid = onecell.cellindex;
            textBox1.Text = onecell.strtab1;
            textBox2.Text = onecell.strtab2;
            textBox3.Text = onecell.strtab5;

            grid3.Rows.Count = onecell.grid3items.Count + 1;
            for (int i = 0; i < onecell.grid3items.Count; i++)
            {
                grid3.Rows[i + 1][0] = onecell.grid3items[i].id;
                grid3.Rows[i + 1][1] = onecell.grid3items[i].tezheng;
                grid3.Rows[i + 1][2] = onecell.grid3items[i].bianliang;
                grid3.Rows[i + 1][3] = onecell.grid3items[i].jsshi;
                grid3.Rows[i + 1][4] = onecell.grid3items[i].shuzhi;
                grid3.Rows[i + 1][5] = onecell.grid3items[i].leixing;
                grid3.Rows[i + 1][6] = onecell.grid3items[i].jieguo;
            }
            grid4.Rows.Count = onecell.grid4items.Count + 1;
            for (int i = 0; i < onecell.grid4items.Count; i++)
            {
                grid4.Rows[i + 1][0] = onecell.grid4items[i].id;
                grid4.Rows[i + 1][1] = onecell.grid4items[i].tezheng;
                grid4.Rows[i + 1][2] = onecell.grid4items[i].bianliang;
                grid4.Rows[i + 1][3] = onecell.grid4items[i].jsshi;
                grid4.Rows[i + 1][4] = onecell.grid4items[i].shuzhi;
                grid4.Rows[i + 1][5] = onecell.grid4items[i].leixing;
                grid4.Rows[i + 1][6] = onecell.grid4items[i].jieguo;
            }
        
            return sonec;
        }
        /// <summary>
        /// 导出标准计算
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnExport_Click(object sender, EventArgs e)
        {
            //MessageBox.Show(@"敬请期待");
            SaveFileDialog dlg = new SaveFileDialog();
            dlg.DefaultExt = "bz";
            dlg.FileName = "标准计算.bz";
            dlg.InitialDirectory = AppDomain.CurrentDomain.BaseDirectory + spath;
            dlg.RestoreDirectory = false;
            if (dlg.ShowDialog() != DialogResult.OK)
                return;
            //grid3.SaveExcel(dlg.FileName, "标准计算",
            //FileFlags.VisibleOnly | FileFlags.IncludeFixedCells | FileFlags.AsDisplayed | FileFlags.Outline | FileFlags.IncludeMergedRanges);
            List<grid3item> tlist = Grid32List();
            string treeitems = JsonConvert.SerializeObject(tlist);
            string sname = dlg.FileName;
            FileStream fs = new FileStream(sname, FileMode.Create);
            BinaryWriter binWriter = new BinaryWriter(fs);
            binWriter.Write(treeitems);
            binWriter.Close();
            fs.Close();

        }
        /// <summary>
        /// 导入标准计算
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnImport_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Multiselect = false;//该值确定是否可以选择多个文件
            dialog.Title = @"请选择文件";
            dialog.Filter = @"所有文件(*.bz)|*.bz";
            dialog.InitialDirectory = AppDomain.CurrentDomain.BaseDirectory + spath;
            dialog.RestoreDirectory = false;
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                string opname = dialog.FileName;
                FileStream fs = new FileStream(opname, FileMode.Open, FileAccess.Read);
                BinaryReader r = new BinaryReader(fs);
                string ustr = r.ReadString();
                r.Close();
                fs.Close();

                List<grid3item> grid3items = JsonConvert.DeserializeObject<List<grid3item>>(ustr);

                InitFlexGrid3();

                grid3.Rows.Count = grid3items.Count + 1;
                for (int i = 0; i < grid3items.Count; i++)
                {
                    grid3.Rows[i + 1][0] = grid3items[i].id;
                    grid3.Rows[i + 1][1] = grid3items[i].tezheng;
                    grid3.Rows[i + 1][2] = grid3items[i].bianliang;
                    grid3.Rows[i + 1][3] = grid3items[i].jsshi;
                    grid3.Rows[i + 1][4] = grid3items[i].shuzhi;
                    grid3.Rows[i + 1][5] = grid3items[i].leixing;
                    grid3.Rows[i + 1][6] = grid3items[i].jieguo;
                }

            }
        }
        /// <summary>
        /// 导出基数计算
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnExport4_Click(object sender, EventArgs e)
        {
            //MessageBox.Show(@"敬请期待");
            SaveFileDialog dlg = new SaveFileDialog();
            dlg.DefaultExt = "cjs";
            dlg.FileName = "基数计算.cjs";
            dlg.InitialDirectory = AppDomain.CurrentDomain.BaseDirectory + spath;
            dlg.RestoreDirectory = false;
            if (dlg.ShowDialog() != DialogResult.OK)
                return;

            List<grid4item> tlist4 = Grid42List();
            string treeitems = JsonConvert.SerializeObject(tlist4);
            string sname = dlg.FileName;
            FileStream fs = new FileStream(sname, FileMode.Create);
            BinaryWriter binWriter = new BinaryWriter(fs);
            binWriter.Write(treeitems);
            binWriter.Close();
            fs.Close();

        }
        /// <summary>
        /// 导入标准计算
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnImport4_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Multiselect = false;//该值确定是否可以选择多个文件
            dialog.Title = @"请选择文件";
            dialog.Filter = @"所有文件(*.cjs)|*.cjs";
            dialog.InitialDirectory = AppDomain.CurrentDomain.BaseDirectory + spath;
            dialog.RestoreDirectory = false;
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                string opname = dialog.FileName;
                FileStream fs = new FileStream(opname, FileMode.Open, FileAccess.Read);
                BinaryReader r = new BinaryReader(fs);
                string ustr = r.ReadString();
                r.Close();
                fs.Close();

                List<grid4item> grid4items = JsonConvert.DeserializeObject<List<grid4item>>(ustr);
                InitFlexGrid4();

                grid4.Rows.Count = grid4items.Count + 1;
                for (int i = 0; i < grid4items.Count; i++)
                {
                    grid4.Rows[i + 1][0] = grid4items[i].id;
                    grid4.Rows[i + 1][1] = grid4items[i].tezheng;
                    grid4.Rows[i + 1][2] = grid4items[i].bianliang;
                    grid4.Rows[i + 1][3] = grid4items[i].jsshi;
                    grid4.Rows[i + 1][4] = grid4items[i].shuzhi;
                    grid4.Rows[i + 1][5] = grid4items[i].leixing;
                    grid4.Rows[i + 1][6] = grid4items[i].jieguo;
                }
            }
        }

        public List<grid3item> Grid32List()
        {
            List<grid3item> tgrid3 = new List<grid3item>();
            for (int i = 1; i < grid3.Rows.Count; i++)
            {
                var row = grid3.Rows[i];
                var ttree = new grid3item(row[0] == null ? " " : row[0].ToString(),
                    row[1] == null ? " " : row[1].ToString(),
                    row[2] == null ? " " : row[2].ToString(),
                    row[3] == null ? " " : row[3].ToString(),
                    row[4] == null ? " " : row[4].ToString(),
                    row[5] == null ? " " : row[5].ToString(),
                    row[6] == null ? " " : row[6].ToString());
                tgrid3.Add(ttree);
            }
            return tgrid3;
        }

        public List<grid4item> Grid42List()
        {
            List<grid4item> tgrid4 = new List<grid4item>();

            for (int i = 1; i < grid4.Rows.Count; i++)
            {
                var row = grid4.Rows[i];
                var ttree = new grid4item(row[0] == null ? " " : row[0].ToString(),
                    row[1] == null ? " " : row[1].ToString(),
                    row[2] == null ? " " : row[2].ToString(),
                    row[3] == null ? " " : row[3].ToString(),
                    row[4] == null ? " " : row[4].ToString(),
                    row[5] == null ? " " : row[5].ToString(),
                    row[6] == null ? " " : row[6].ToString());
                tgrid4.Add(ttree);
            }
            return tgrid4;
        } 


        //weituo
    }
}
