using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 物业精算
{
    public class Wargs : EventArgs
    {
        public string cvalue1 { get; set; }

        public int prow { get; set; }

       // public int pcol { get; set; }

        public int valuetype { get; set; }
    }
}
