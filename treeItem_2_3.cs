using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 物业精算
{
    public class treeItem_2_3 : treeobject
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
        /// 提取比率
        /// </summary>
        public string Tiqbilv { get; set; }
        /// <summary>
        /// 车位使用率
        /// </summary>
        public string ChewShiylv { get; set; }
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


        public IList<treeItem_2_3> children = new List<treeItem_2_3>();

        public treeItem_2_3()
        {
            //children = new List<treeobject>();
            id = "root";
            Tiqbilv = "0";
            ChewShiylv = "0";
            Nian_Sr_Heji = "0";
        }

        public treeItem_2_3(int clevel, string caption1, string caption2, string caption3, string caption4,
            string caption5, string caption6, string caption7, string caption8, string caption9, string caption10, string namer,
            string idr, string pidr,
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
            Tiqbilv = cof1;
            ChewShiylv = cof2;
            SY_Yuefen = cof3;
            Nian_Sr_Heji = cof4;
            Year = cyear;
        }

        public void AddChildrens(treeItem_2_3 cdnode)
        {
            this.children.Add(cdnode);
        }

        public List<treeItem_2_3> GetChidchrens(string pidr)
        {
            List<treeItem_2_3> chidrens = this.children.Where(d => d.pid == pidr).ToList();
            return chidrens;
        }

    }
}
