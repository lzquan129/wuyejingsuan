using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;
using DevExpress.Utils.Extensions;
using Newtonsoft.Json;

namespace 物业精算
{
    public partial class FormPro : Form
    {

        public string locpath { get; set; }

        public FormPro()
        {
            InitializeComponent();
        }

        private void btnSelec_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog dilog = new FolderBrowserDialog();
            dilog.Description = "请选择文件夹";
            if (dilog.ShowDialog() == DialogResult.OK || dilog.ShowDialog() == DialogResult.Yes)
            {
                locpath = dilog.SelectedPath;
                txtBclj.Text = locpath;
            }

           // locpath = AppDomain.CurrentDomain.BaseDirectory + "udata\\";
           // txtBclj.Text = locpath;
        }

        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(txtXmmc.Text))
            {
                MessageBox.Show(@"请填写项目名称");
                return;
            }
            if (String.IsNullOrEmpty(locpath))
            {
                MessageBox.Show(@"请填写保存路径");
                return;
            }
            if (datBegin.Value.Equals(datEnd.Value))
            {
                MessageBox.Show(@"请填写开始时间结束时间");
                return;
            }

            var jfiles = Directory.GetFiles(locpath);
            List<string> fnames = jfiles.Select(d => (Path.GetFileNameWithoutExtension(d))).ToList();
            if (fnames.Contains(txtXmmc.Text))
            {
                MessageBox.Show(@"项目已存在，请换个名称");
                return;
            }

            ProjectInfo pinfo = new ProjectInfo();
            pinfo.pname = txtXmmc.Text;
            pinfo.placpath = locpath;
            pinfo.beginDate = datBegin.Value;
            pinfo.endDate = datEnd.Value;
            //string cfold = locpath + "\\" + txtXmmc.Text + "\\";
            string cfold = GlobalParam.datapath + "\\wyjsds\\" + txtXmmc.Text + "\\";
            pinfo.udatapath = cfold;
            pinfo=GetSelectedCheckBoxValues(groupBox1,pinfo);
            GlobalParam.pcinfo = pinfo;

            string treeitemstc22 = JsonConvert.SerializeObject(pinfo);

            if (!Directory.Exists(cfold))
            {
                Directory.CreateDirectory(cfold);
            }

            string t1Pathtc22 = "";
            //预算阶段
            if (GlobalParam.pcinfo.editTypetext.Contains("预算阶段"))
            {
                if (!Directory.Exists(cfold + "\\" + "opendata"))
                {
                    Directory.CreateDirectory(cfold + "\\" + "opendata");
                }
                t1Pathtc22 = cfold + "\\" + "opendata" + "\\" + txtXmmc.Text + ".pro";
                
            }
            else
            {
                t1Pathtc22 = cfold + "\\" + txtXmmc.Text + ".pro";
            }
            
            File.WriteAllText(t1Pathtc22, treeitemstc22);
            this.DialogResult = DialogResult.OK;
        }

        private void datBegin_ValueChanged(object sender, EventArgs e)
        {
            DateTime bdate = new DateTime(datBegin.Value.Year, datBegin.Value.Month, datBegin.Value.Day, 0, 0, 0);
            datBegin.Value = bdate;
            datEnd.Value = datBegin.Value.AddYears(3).AddMonths(11);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void FormPro_FormClosed(object sender, FormClosedEventArgs e)
        {
            //this.DialogResult = DialogResult.No;
        }

        private ProjectInfo GetSelectedCheckBoxValues(GroupBox groupBox,ProjectInfo pinfo)
        {            
            // 遍历 GroupBox 中的所有控件
            foreach (Control control in groupBox.Controls)
            {
                // 检查控件是否是 CheckBox
                if (control is DevExpress.XtraEditors.CheckEdit checkBox)
                {
                    // 如果 CheckBox 被选中，则添加其 Text 属性到列表中
                    if (checkBox.Checked)
                    {
                        pinfo.editTypetext = checkBox.Text;
                    }
                }
                
            }
            return pinfo;
        }
    }


}
