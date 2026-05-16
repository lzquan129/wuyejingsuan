namespace 物业精算
{
    partial class Form13_3
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1_2));
            this.c1Sizer1 = new C1.Win.C1Sizer.C1Sizer();
            this.c1SplitContainer2 = new C1.Win.C1SplitContainer.C1SplitContainer();
            this.c1SplitterPanel3 = new C1.Win.C1SplitContainer.C1SplitterPanel();
            this.c1FlexGrid1 = new FlexCalcDemo.FlexCalc();
            this.c1SplitterPanel4 = new C1.Win.C1SplitContainer.C1SplitterPanel();
            this.cellclac1 = new 物业精算.Cellclac();
            ((System.ComponentModel.ISupportInitialize)(this.c1Sizer1)).BeginInit();
            this.c1Sizer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.c1SplitContainer2)).BeginInit();
            this.c1SplitContainer2.SuspendLayout();
            this.c1SplitterPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.c1FlexGrid1)).BeginInit();
            this.c1SplitterPanel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // c1Sizer1
            // 
            this.c1Sizer1.Controls.Add(this.c1SplitContainer2);
            this.c1Sizer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.c1Sizer1.GridDefinition = "100:False:False;\t100:False:False;";
            this.c1Sizer1.Location = new System.Drawing.Point(0, 0);
            this.c1Sizer1.Margin = new System.Windows.Forms.Padding(0);
            this.c1Sizer1.Name = "c1Sizer1";
            this.c1Sizer1.Padding = new System.Windows.Forms.Padding(0);
            this.c1Sizer1.Size = new System.Drawing.Size(884, 532);
            this.c1Sizer1.TabIndex = 0;
            this.c1Sizer1.Text = "c1Sizer1";
            // 
            // c1SplitContainer2
            // 
            this.c1SplitContainer2.AutoSizeElement = C1.Framework.AutoSizeElement.Both;
            this.c1SplitContainer2.CollapsingCueColor = System.Drawing.Color.LightSlateGray;
            this.c1SplitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.c1SplitContainer2.HeaderBackColor = System.Drawing.Color.Black;
            this.c1SplitContainer2.Location = new System.Drawing.Point(0, 0);
            this.c1SplitContainer2.Name = "c1SplitContainer2";
            this.c1SplitContainer2.Panels.Add(this.c1SplitterPanel3);
            this.c1SplitContainer2.Panels.Add(this.c1SplitterPanel4);
            this.c1SplitContainer2.Size = new System.Drawing.Size(884, 532);
            this.c1SplitContainer2.TabIndex = 0;
            this.c1SplitContainer2.UseParentVisualStyle = false;
            // 
            // c1SplitterPanel3
            // 
            this.c1SplitterPanel3.Controls.Add(this.c1FlexGrid1);
            this.c1SplitterPanel3.Height = 285;
            this.c1SplitterPanel3.Location = new System.Drawing.Point(0, 0);
            this.c1SplitterPanel3.Name = "c1SplitterPanel3";
            this.c1SplitterPanel3.Size = new System.Drawing.Size(884, 285);
            this.c1SplitterPanel3.SizeRatio = 53.89D;
            this.c1SplitterPanel3.TabIndex = 0;
            this.c1SplitterPanel3.Width = 884;
            // 
            // c1FlexGrid1
            // 
            this.c1FlexGrid1.AllowResizing = C1.Win.C1FlexGrid.AllowResizingEnum.Both;
            this.c1FlexGrid1.AutoClipboard = true;
            this.c1FlexGrid1.ColumnInfo = "6,1,0,0,0,-1,Columns:";
            this.c1FlexGrid1.DataContext = null;
            this.c1FlexGrid1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.c1FlexGrid1.DrawMode = C1.Win.C1FlexGrid.DrawModeEnum.OwnerDraw;
            this.c1FlexGrid1.Location = new System.Drawing.Point(0, 0);
            this.c1FlexGrid1.Name = "c1FlexGrid1";
            this.c1FlexGrid1.Rows.Count = 5;
            this.c1FlexGrid1.Size = new System.Drawing.Size(884, 285);
            this.c1FlexGrid1.StyleInfo = resources.GetString("c1FlexGrid1.StyleInfo");
            this.c1FlexGrid1.TabIndex = 0;
            this.c1FlexGrid1.AfterEdit += new C1.Win.C1FlexGrid.RowColEventHandler(this.c1FlexGrid1_AfterEdit);
            this.c1FlexGrid1.ChangeEdit += new System.EventHandler(this.c1FlexGrid1_ChangeEdit);
            this.c1FlexGrid1.CellChanged += new C1.Win.C1FlexGrid.RowColEventHandler(this.c1FlexGrid1_CellChanged);
            // 
            // c1SplitterPanel4
            // 
            this.c1SplitterPanel4.Controls.Add(this.cellclac1);
            this.c1SplitterPanel4.Height = 243;
            this.c1SplitterPanel4.Location = new System.Drawing.Point(0, 289);
            this.c1SplitterPanel4.MinHeight = 1;
            this.c1SplitterPanel4.MinWidth = 1;
            this.c1SplitterPanel4.Name = "c1SplitterPanel4";
            this.c1SplitterPanel4.Size = new System.Drawing.Size(884, 243);
            this.c1SplitterPanel4.TabIndex = 1;
            this.c1SplitterPanel4.Width = 884;
            // 
            // cellclac1
            // 
            this.cellclac1.curcellid = null;
            this.cellclac1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cellclac1.Location = new System.Drawing.Point(0, 0);
            this.cellclac1.Name = "cellclac1";
            this.cellclac1.oldcellid = "";
            this.cellclac1.Size = new System.Drawing.Size(884, 243);
            this.cellclac1.spath = null;
            this.cellclac1.TabIndex = 0;
            this.cellclac1.fuzhi += new System.EventHandler(this.cellclac1_fuzhi);
            // 
            // Form1_2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 532);
            this.Controls.Add(this.c1Sizer1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1_2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormW2";
            this.Load += new System.EventHandler(this.FormW_Load);
            ((System.ComponentModel.ISupportInitialize)(this.c1Sizer1)).EndInit();
            this.c1Sizer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.c1SplitContainer2)).EndInit();
            this.c1SplitContainer2.ResumeLayout(false);
            this.c1SplitterPanel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.c1FlexGrid1)).EndInit();
            this.c1SplitterPanel4.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private C1.Win.C1Sizer.C1Sizer c1Sizer1;
        private C1.Win.C1SplitContainer.C1SplitContainer c1SplitContainer2;
        private C1.Win.C1SplitContainer.C1SplitterPanel c1SplitterPanel3;
        private C1.Win.C1SplitContainer.C1SplitterPanel c1SplitterPanel4;
        private FlexCalcDemo.FlexCalc c1FlexGrid1;
        private Cellclac cellclac1;
    }
}