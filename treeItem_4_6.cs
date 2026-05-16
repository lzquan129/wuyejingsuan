using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 物业精算
{
    /// <summary>
    /// 基础物业 折旧成本
    /// </summary>
    public class treeItem_4_6 : treeobject
    {
        public int Plevel { get; set; }

        public string Caption1 { get; set; }

        public string Caption2 { get; set; }

        public string Caption3 { get; set; }

        public string Caption4 { get; set; }

        public string Caption5 { get; set; }

        public string Caption6 { get; set; }

        public string Caption7 { get; set; }

        public string Caption8 { get; set; }

        public string Caption9 { get; set; }

        public string Caption10 { get; set; }
        /// <summary>
        /// 新加  
        /// </summary>
        public string Zhejyue { get; set; }

        /// <summary>
        /// 标准系数
        /// </summary>
        public string BiaoZcolf { get; set; }
        /// <summary>
        /// 基数系数
        /// </summary>
        public string Jiscolf { get; set; }
        /// <summary>
        /// 剩余月份
        /// </summary>
        public string SY_Yuefen { get; set; }
        /// <summary>
        /// 年收入合计
        /// </summary>
        public string Nian_Sr_Heji { get; set; }
        /// <summary>
        /// 年
        /// </summary>
        public DateTime Year { get; set; }

        public IList<treeItem_4_6> children = new List<treeItem_4_6>();

        public treeItem_4_6()
        {
            //children = new List<treeobject>();
            id = "root";
            BiaoZcolf = "0";
            Jiscolf = "0";
            Nian_Sr_Heji = "0";
        }

        public treeItem_4_6(int clevel, string caption1, string caption2, string caption3, string caption4,
            string caption5, string caption6, string caption7, string caption8, string caption9,
            string caption10, string namer,string idr, string pidr, string zhejiu,
            string cof1, string cof2, string cof3, string cof4, DateTime cyear)
        {
            Plevel = clevel;
            id = idr;
            name = namer;
            pid = pidr;
            Caption1 = caption1;
            Caption2 = caption2;
            Caption3 = caption3;
            Caption4 = caption4;
            Caption5 = caption5;
            Caption6 = caption6;
            Caption7 = caption7;
            Caption8 = caption8;
            Caption9 = caption9;
            Caption10 = caption10;
            Zhejyue = zhejiu;
            BiaoZcolf = cof1;
            Jiscolf = cof2;
            SY_Yuefen = cof3;
            Nian_Sr_Heji = cof4;
            Year = cyear;
        }

        public void AddChildrens(treeItem_4_6 cdnode)
        {
            this.children.Add(cdnode);
        }

        public List<treeItem_4_6> GetChidchrens(string pidr)
        {
            List<treeItem_4_6> chidrens = this.children.Where(d => d.pid == pidr).ToList();
            return chidrens;
        }

    }
}
