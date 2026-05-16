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
    public class treeItem_3_6 : treeobject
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

        public IList<treeItem_3_6> children = new List<treeItem_3_6>();

        public treeItem_3_6()
        {
            //children = new List<treeobject>();
            id = "root";
        }

        public treeItem_3_6(int clevel, string caption1, string caption2, string caption3, string caption4,
            string caption5, string caption6, string caption7, string caption8, string caption9,
            string caption10, string namer,string idr, string pidr, string zhejiu)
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
        }

        public void AddChildrens(treeItem_3_6 cdnode)
        {
            this.children.Add(cdnode);
        }

        public List<treeItem_3_6> GetChidchrens(string pidr)
        {
            List<treeItem_3_6> chidrens = this.children.Where(d => d.pid == pidr).ToList();
            return chidrens;
        }

    }
}
