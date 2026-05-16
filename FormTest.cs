using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;

namespace 物业精算
{
    public partial class FormTest : Form
    {
        public FormTest()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DateTime by = Convert.ToDateTime("2023/1/1 0:00:00");
            DateTime ey = Convert.ToDateTime("2023/12/31 0:00:00");
            int days = by.DayOfYear;
            int ends = ey.DayOfYear;
            int r = ends - days;
        }
    }
}
