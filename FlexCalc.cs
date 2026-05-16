using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Globalization;
using 物业精算;
using C1.Win.C1FlexGrid;

namespace FlexCalcDemo
{
    public class FlexCalc : C1.Win.C1FlexGrid.C1FlexGrid
    {
        // ** fields
        FlexCalcEngine _ce;
        CellStyle _csHeader;
        Rectangle _marqueeRect = Rectangle.Empty;
        Pen _marqueePen = new Pen(Color.Black, 2);


        // ** ctor

        /// <summary>
        /// Initializes a new instance of a FlexCalc control.
        /// </summary>
        public FlexCalc()
        {
            // create calc engine
            _ce = new FlexCalcEngine(this);

            // use owner-draw to render row and column headers
            DrawMode = C1.Win.C1FlexGrid.DrawModeEnum.OwnerDraw;

            // center align row and column headers
            _csHeader = this.Styles.Add("hdr");
            _csHeader.TextAlign = TextAlignEnum.CenterCenter;           
        }

        // ** object model

        // data context exposes objects to the calc engine
        public object DataContext { get; set; }

        // evaluates the content of a cell using the calc engine
        public object Evaluate(int row, int col)
        {
            var val = this[row, col];
            var text = val as string;

            if (text != null)
            {
                if ((!String.IsNullOrEmpty(text) && text.EndsWith("%")))
                {
                    double val2 = Double.Parse(text.Remove(text.Length - 1)) / 100;
                    text = val2 + "";
                }
            }

            if (!string.IsNullOrEmpty(text))
            {
                double dbl;
                DateTime db2 = new DateTime(2000, 1, 1);
                if (text[0] == '=')
                {
                    val = _ce.Evaluate(text);
                }
                else if (double.TryParse(text, out dbl))
                {
                    val = dbl;
                }
                //else if (DateTime.TryParse(text, out db2))
                //{
                //    val = db2;
                //}
            }
            return val;
        }

        // evaluates an expression using the calc engine
        public object Evaluate(string expression)
        {
            return _ce.Evaluate(expression);
        }

        // gets the address of a cell using Excel notation (e.g. A1)
        public string GetAddress(int row, int col)
        {
            return string.Format("{0}{1}", 
                GetAlphaColumnHeader(col - Cols.Fixed),
                row - Rows.Fixed + 1);
        }

        // gets the address of a cell range using Excel notation (e.g. A1:B10)
        public string GetAddress(CellRange rng)
        {
            return rng.IsSingleCell
                ? GetAddress(rng.r1, rng.c1)
                : string.Format("{0}:{1}", GetAddress(rng.r1, rng.c1), GetAddress(rng.r2, rng.c2));
        }

        // ** overrides

        //  get data for display (evaluates formulas)
        public override string GetDataDisplay(int row, int col, out System.Drawing.Image img, out C1.Win.C1FlexGrid.CheckEnum chk)
        {
            // no image, no checkbox
            img = null;
            chk = C1.Win.C1FlexGrid.CheckEnum.None;

            // get raw value
            object val = null;
            try
            {
                val = Evaluate(row, col);
                if (row == 1)
                {
                    if (col == 8)
                    {
                        treeItem_1_1 st = GlobalParam.allrpms1_1.SingleOrDefault(d => d.uuid.Equals(GlobalParam.cselectfrm.formid));
                        
                        if (st != null)
                        {
                            int indexs = GlobalParam.allrpms1_1.IndexOf(st);
                            st.yuesr = val.ToString();
                            GlobalParam.allrpms1_1[indexs] = st;
                        }
                    }
                    if (col == 9)
                    {
                        treeItem_1_1 st = GlobalParam.allrpms1_1.SingleOrDefault(d => d.uuid.Equals(GlobalParam.cselectfrm.formid));
                        if (st != null)
                        {
                            int indexs = GlobalParam.allrpms1_1.IndexOf(st);
                            st.niansr = val.ToString();
                            GlobalParam.allrpms1_1[indexs] = st;
                        }
                    }
                    if (col == 10)
                    {
                        treeItem_1_1 st = GlobalParam.allrpms1_1.SingleOrDefault(d => d.uuid.Equals(GlobalParam.cselectfrm.formid));
                        if (st != null)
                        {
                            int indexs = GlobalParam.allrpms1_1.IndexOf(st);
                            st.bddata = val.ToString();
                            GlobalParam.allrpms1_1[indexs] = st;
                        }
                    }
                    if (col == 11)
                    {
                        treeItem_1_1 st = GlobalParam.allrpms1_1.SingleOrDefault(d => d.uuid.Equals(GlobalParam.cselectfrm.formid));
                        if (st != null)
                        {
                            int indexs = GlobalParam.allrpms1_1.IndexOf(st);
                            st.eddata = val.ToString();
                            GlobalParam.allrpms1_1[indexs] = st;
                        }
                    }
                }

            }
            catch (Exception x)
            {
                val = "ERR: " + x.Message;
            }

            // apply cell format
            var ifmt = val as IFormattable;
            if (ifmt != null)
            {
                var s = GetCellStyleDisplay(row, col);
                var fmt = !string.IsNullOrEmpty(s.Format)
                    ? s.Format
                    : "###0.###"; // set default precision to 9 digits   "#,##0.#########"
                val = ifmt.ToString(fmt, CultureInfo.CurrentCulture);
            }
            else
            {
                // remove leading quotes (as Excel)
                var text = val as string;
                if (!string.IsNullOrEmpty(text) && text[0] == '\'')
                {
                    val = text.Substring(1);
                }
            }

            // done
            return val != null ? val.ToString() : null;
        }

        // invalidate all cells that contain formulas after any edits
        public override bool SetData(int row, int col, object value)
        {
            var retVal = base.SetData(row, col, value);

            //if (retVal)
            //{
            //    for (int r = TopRow; r <= BottomRow; r++)
            //    {
            //        for (int c = LeftCol; c <= RightCol; c++)
            //        {
            //            var text = this.GetData(r, c) as string;
            //            if (!string.IsNullOrEmpty(text) && text[0] == '=')
            //            {
            //                Invalidate(r, c);
            //            }
            //        }
            //    }
            //}

            return retVal;
        }

        // draw row and column headers
        //protected override void OnOwnerDrawCell(C1.Win.C1FlexGrid.OwnerDrawCellEventArgs e)
        //{
        //    if (e.Col == 0 && e.Row >= Rows.Fixed)
        //    {
        //        var row = e.Row - Rows.Fixed + 1;
        //        e.Text = row.ToString();
        //        e.Style = _csHeader;
        //    }
        //    else if (e.Row == 0 && e.Col >= Cols.Fixed)
        //    {
        //        var col = e.Col - Cols.Fixed;
        //        e.Text = GetAlphaColumnHeader(col);
        //        e.Style = _csHeader;
        //    }
        //    base.OnOwnerDrawCell(e);
        //}

        static string GetAlphaColumnHeader(int i)
        {
            return GetAlphaColumnHeader(i, string.Empty);
        }
        static string GetAlphaColumnHeader(int i, string s)
        {
            var rem = i % 26;
            s = (char)((int)'A' + rem) + s;
            i = i / 26 - 1;
            return i < 0 ? s : GetAlphaColumnHeader(i, s);
        }

        // draw Excel-style marquee to highlight the selection
        protected override void OnPaint(System.Windows.Forms.PaintEventArgs e)
        {
            // fire event
            base.OnPaint(e);

            int rowsall = this.Rows.Count;
            for (int i = 1; i < rowsall; i++)
            {
                if (this.Rows[i].IsNode)
                {
                    var rcSel = this.GetCellRect(i, 0);
                    int nwd = 18 + (this.Rows[i].Node.Level)*10;
                    //if (this.Rows[i].Node.Level == 0 )
                    //{
                    //    nwd = 20;
                    //}
                    int rnwd = rcSel.Width - nwd > 0 ? rcSel.Width - nwd - 1: 10;
                    Rectangle rcSel2 = new Rectangle(rcSel.X + nwd + 1, rcSel.Y, rnwd, rcSel.Height -2);
                    e.Graphics.FillRectangle(new SolidBrush(Color.LightBlue), rcSel2);
                    //Rectangle rcSel3 = this.GetCellRect(i, 1);
                    //rcSel3.Inflate(rcSel3.Width - 2,rcSel3.Height -2);
                    //e.Graphics.FillRectangle(new SolidBrush(Color.LightBlue), rcSel3);
                }
            }


            // compute marquee rectangle
            //var sel = this.Selection;
            //if (sel.IsValid)
            //{
            //    var rcSel = this.GetCellRect(sel.TopRow, sel.LeftCol);
            //    if (!sel.IsSingleCell)
            //    {
            //        rcSel = Rectangle.Union(rcSel, this.GetCellRect(sel.BottomRow, sel.RightCol));
            //    }
            //    if (rcSel != _marqueeRect)
            //    {
            //        _marqueeRect = rcSel;
            //        Invalidate();
            //    }
            //}

            //// draw marquee rectangle
            //if (!_marqueeRect.IsEmpty)
            //{
            //    e.Graphics.DrawRectangle(_marqueePen, _marqueeRect);
            //}
        }
    }
}
