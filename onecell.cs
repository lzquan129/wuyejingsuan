using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 物业精算
{
    public class onecell
    {
        public string cellindex { get; set; }

        public string strtab1 { get; set; }

        public string strtab2 { get; set; }

        public List<grid3item> grid3items { get; set; }

        public List<grid4item> grid4items { get; set; }

        public string strtab5 { get; set; }

        public onecell(string cellid)
        {
            cellindex = cellid;
            strtab1 = "";
            strtab2 = "";
            grid3items = new List<grid3item>();
            grid4items = new List<grid4item>();
            strtab5 = "";
        }
    }
}
