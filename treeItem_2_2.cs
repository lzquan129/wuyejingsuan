using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 物业精算
{
    public class treeItem_2_2 : treeobject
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
        /// 空置率
        /// </summary>
        public string Kongzhi { get; set; }
        /// <summary>
        /// 入住收缴
        /// </summary>
        public string RZ_Shoujiao { get; set; }
        /// <summary>
        /// 空置收缴
        /// </summary>
        public string KZ_Shoujiao { get; set; }
        /// <summary>
        /// 欠费
        /// </summary>
        public string Qianfei { get; set; }
        /// <summary>
        /// 清欠率
        /// </summary>
        public string QinQianlv { get; set; }
        /// <summary>
        /// 剩余月份
        /// </summary>
        public string SY_Yuefen { get; set; }
        /// <summary>
        /// 年收入合计
        /// </summary>
        public string Nian_Sr_Heji { get; set; }

        public DateTime Year { get; set; }

        public IList<treeItem_2_2> children = new List<treeItem_2_2>();

        public treeItem_2_2()
        {
            //children = new List<treeobject>();
            id = "root";
            Nian_Sr_Heji = "0";
            Kongzhi = "0";
            RZ_Shoujiao = "0";
            KZ_Shoujiao = "0";
            Qianfei = "0";
            QinQianlv = "0";
            // Kongzhi = "0";
        }

        public static treeItem_2_2 T12to22(treeItem_1_2 item12)
        {
            treeItem_2_2 item22 = new treeItem_2_2(item12.Plevel,
                item12.Caption1,
                item12.Caption2,
                item12.Caption3,
                item12.Caption4,
                item12.Caption5,
                item12.Caption6,
                item12.Caption7,
                item12.Caption8,
                item12.Caption9,
                item12.Caption10, "", "", "", "", "", "", "",new DateTime(2000,1,1), 
                item12.name,
                item12.id,
                item12.pid);
            return item22;
        }

        public treeItem_2_2(int clevel, string caption1, string caption2, string caption3, string caption4,
            string caption5, string caption6, string caption7, string caption8, string caption9,
            string caption10, string cof1, string cof2, string cof3, string cof4, string cof5, 
            string cof6, string cof7, DateTime cyear,
            string namer, string idr, string pidr)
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

            Kongzhi = cof1;
            RZ_Shoujiao = cof2;
            KZ_Shoujiao = cof3;
            Qianfei = cof4;
            QinQianlv = cof5;
            SY_Yuefen = cof6;
            Nian_Sr_Heji = cof7;
            Year = cyear;
        }

        public void AddChildrens(treeItem_2_2 cdnode)
        {
            this.children.Add(cdnode);
        }

        public List<treeItem_2_2> GetChidchrens(string pidr)
        {
            List<treeItem_2_2> chidrens = this.children.Where(d => d.pid == pidr).ToList();
            return chidrens;
        }

    }
}
