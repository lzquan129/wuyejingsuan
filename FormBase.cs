using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 物业精算
{
    public partial class FormBase : Form
    {
        public FormBase()
        {
            InitializeComponent();
        }

        public string formid;

        public virtual void RefreshData()
        {
            
        }

        /// <summary>
        /// 同级 上
        /// </summary>
        public virtual void Tongji_s()
        {
            
        }

        public virtual void Tongji_x()
        {
            
        }

        /// <summary>
        /// 子集
        /// </summary>
        public virtual void Ziji()
        {
            
        }

        /// <summary>
        /// 移一级  上
        /// </summary>
        public virtual void Yiji_s()
        {
            
        }

        /// <summary>
        /// 移一级 下
        /// </summary>
        public virtual void Yiji_x()
        {
            
        }

        /// <summary>
        /// 排序 上
        /// </summary>
        public virtual void Paixv_s()
        {
            
        }

        /// <summary>
        /// 排序 下
        /// </summary>
        public virtual void Paixv_x()
        {
            
        }

        /// <summary>
        /// 删除一条
        /// </summary>
        public virtual void Delete_one()
        {
            
        }

        public virtual void ToExcel()
        {
            
        }

        public virtual void SaveDate()
        {
            
        }

        public virtual void SetBackColor(Color c)
        {
            
        }
        /// <summary>
        /// 导出 饱和
        /// </summary>
        public virtual void ExportBaohe()
        {
            
        }

        public virtual void ImportBaohe()
        {
            
        }
        /// <summary>
        /// export fz
        /// </summary>
        public virtual void ExportFz()
        {
            
        }

        public virtual void ImportFz()
        {
            
        }


    }
}
