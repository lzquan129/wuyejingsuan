using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace 物业精算
{

    public class treeItem_11_1
    {
        public string uuid { get; set; }

        public string xvhao { get; set; }

        public string kmmc { get; set; }

        public string bhyd { get; set; }

        public string bhnd { get; set; }

        public string bhydnr { get; set; }

        public string bhndnr { get; set; }

        public string bhydxr { get; set; }

        public string bhndxr { get; set; }

        public treeItem_11_1(string puuid, string pxvhao, string pkmc, string pbhyd, string pbhnd,
            string pbhydnr, string pbhndnr, string pbhydxr, string pbhndxr)
        {
            uuid = puuid;
            xvhao = pxvhao;
            kmmc = pkmc;
            bhyd = pbhyd;
            bhnd = pbhnd;
            bhydnr = pbhydnr;
            bhndnr = pbhndnr;
            bhydxr = pbhydxr;
            bhndxr = pbhndxr;
        }

        public treeItem_11_1()
        {
            uuid = Guid.NewGuid().ToString();
        }

    }

    public class treeItem_11_2 : treeobject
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

        public string Caption11 { get; set; }

        public IList<treeItem_11_2> children = new List<treeItem_11_2>();

        public treeItem_11_2()
        {
            //children = new List<treeobject>();
            id = "root";
        }

        public treeItem_11_2(int clevel, string caption1, string caption2, string caption3, string caption4,
            string caption5, string caption6, string caption7, string caption8, string caption9,
            string caption10, string caption11, string namer, string idr, string pidr)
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
            Caption11 = caption11;
        }

        public void AddChildrens(treeItem_11_2 cdnode)
        {
            this.children.Add(cdnode);
        }

        public List<treeItem_11_2> GetChidchrens(string pidr)
        {
            List<treeItem_11_2> chidrens = this.children.Where(d => d.pid == pidr).ToList();
            return chidrens;
        }

    }

    public class treeItem_12_1
    {
        public string uuid { get; set; }

        public string kmmc { get; set; }
       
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
        public string Caption11 { get; set; }
        public string Caption12 { get; set; }
        public string Caption13 { get; set; }
        public string Caption14 { get; set; }
        public string Caption15 { get; set; }
        public string Caption16 { get; set; }
        public string Caption17 { get; set; }
        public string Caption18 { get; set; }
        public string Caption19 { get; set; }
        public string Caption20 { get; set; }
        public string Caption21 { get; set; }
        public string Caption22 { get; set; }
        public string Caption23 { get; set; }
        public string Caption24 { get; set; }
        public string Caption25 { get; set; }
        public string Caption26 { get; set; }
        public string Caption27 { get; set; }
        public string Caption28 { get; set; }
        public string Caption29 { get; set; }
        public string Caption30 { get; set; }
        public string Caption31 { get; set; }
        public string Caption32 { get; set; }
        public string Caption33 { get; set; }
        public string Caption34 { get; set; }
        public string Caption35 { get; set; }
        public string Caption36 { get; set; }
        public string Caption37 { get; set; }
        public string Caption38 { get; set; }
        public string Caption39 { get; set; }
        public string Caption40 { get; set; }
        public string Caption41 { get; set; }
        public string Caption42 { get; set; }       


        public treeItem_12_1(List<string> param)
        {
            uuid = param[0];
            kmmc = param[1];

            // 获取MyClass类型的Type信息  
            Type myType = typeof(treeItem_12_1);

            // 获取MyClass的所有公共属性  
            PropertyInfo[] properties = myType.GetProperties();

            for (int i = 2; i < param.Count; i++)
            {                
                foreach (PropertyInfo property in properties)
                {
                    if(property.Name.Contains("Caption") && property.Name.Contains((i-1).ToString()))
                    {                        
                        property.SetValue(this, param[i]);                        
                    }                    
                }
            }
        }

        public treeItem_12_1()
        {
            uuid = Guid.NewGuid().ToString();
        }

    }

    public class treeItem_12_2 : treeobject
    {
        public int Plevel { get; set; }
        public string uuid { get; set; }        

        public string rowbh { get; set; }

        public string kmmc { get; set; }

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
        public string Caption11 { get; set; }
        public string Caption12 { get; set; }
        public string Caption13 { get; set; }
        public string Caption14 { get; set; }
        public string Caption15 { get; set; }
        public string Caption16 { get; set; }
        public string Caption17 { get; set; }
        public string Caption18 { get; set; }
        public string Caption19 { get; set; }
        public string Caption20 { get; set; }
        public string Caption21 { get; set; }
        public string Caption22 { get; set; }
        public string Caption23 { get; set; }
        public string Caption24 { get; set; }
        public string Caption25 { get; set; }
        public string Caption26 { get; set; }
        public string Caption27 { get; set; }
        public string Caption28 { get; set; }
        public string Caption29 { get; set; }
        public string Caption30 { get; set; }
        public string Caption31 { get; set; }
        public string Caption32 { get; set; }
        public string Caption33 { get; set; }
        public string Caption34 { get; set; }
        public string Caption35 { get; set; }
        public string Caption36 { get; set; }
        public string Caption37 { get; set; }
        public string Caption38 { get; set; }
        public string Caption39 { get; set; }
        public string Caption40 { get; set; }
        public string Caption41 { get; set; }
        public string Caption42 { get; set; }
        public string Caption43 { get; set; }
        public string Caption44 { get; set; }
        public string Caption45 { get; set; }
        public string Caption46 { get; set; }
        public string Caption47 { get; set; }
        public string Caption48 { get; set; }
        public string Caption49 { get; set; }


        public treeItem_12_2(List<string> param)
        {
            Plevel = int.Parse(param[0]);
            uuid = param[1];
            kmmc = param[2];
            rowbh = param[3];

            // 获取MyClass类型的Type信息  
            Type myType = typeof(treeItem_12_2);

            // 获取MyClass的所有公共属性  
            PropertyInfo[] properties = myType.GetProperties();

            for (int i = 4; i < param.Count; i++)
            {
                foreach (PropertyInfo property in properties)
                {
                    if (property.Name.Contains("Caption") && property.Name.Contains((i - 3).ToString()))
                    {
                        property.SetValue(this, param[i]);
                    }
                }
            }
        }

        public treeItem_12_2()
        {
            uuid = Guid.NewGuid().ToString();
        }

        public IList<treeItem_12_2> children = new List<treeItem_12_2>();

        public void AddChildrens(treeItem_12_2 cdnode)
        {
            this.children.Add(cdnode);
        }

        public List<treeItem_12_2> GetChidchrens(string pidr)
        {
            List<treeItem_12_2> chidrens = this.children.Where(d => d.pid == pidr).ToList();
            return chidrens;
        }

    }
}
