using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 物业精算
{
    public class treeItem_6_8 : treeobject
    {

        public int Plevel { get; set; }

        public string Xvhao { get; set; }

        public string Mcheng { get; set; }

        public string Dzhi { get; set; }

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

        public IList<treeItem_6_8> children = new List<treeItem_6_8>();

        public treeItem_6_8()
        {
            //children = new List<treeobject>();
            id = "root";
        }

        public treeItem_6_8(int clevel,string pxvhao, string pmcheng, string pdzhi, string caption1, string caption2, string caption3, string caption4,
            string caption5, string caption6, string caption7, string caption8, string caption9,
            string caption10, string namer,string idr, string pidr)
        {
            Plevel = clevel;
            Xvhao = pxvhao;
            Mcheng = pmcheng;
            Dzhi = pdzhi;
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
        }

        public void AddChildrens(treeItem_6_8 cdnode)
        {
            this.children.Add(cdnode);
        }

        public List<treeItem_6_8> GetChidchrens(string pidr)
        {
            List<treeItem_6_8> chidrens = this.children.Where(d => d.pid == pidr).ToList();
            return chidrens;
        }

    }
}
