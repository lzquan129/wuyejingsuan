using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 物业精算
{
    public class grid3item
    {
        public string id { get; set; }

        public string tezheng { get; set; }

        public string bianliang { get; set; }

        public string jsshi { get; set; }

        public string shuzhi { get; set; }

        public string leixing { get; set; }

        public string jieguo { get; set; }

        public grid3item(string pid, string ptezheng, string pbianliang, string pjsshi, string pshuzhi,
            string pleixing,string pjieguo)
        {
            id = pid;
            tezheng = ptezheng;
            bianliang = pbianliang;
            jsshi = pjsshi;
            shuzhi = pshuzhi;
            leixing = pleixing;
            jieguo = pjieguo;
        }

    }
}
