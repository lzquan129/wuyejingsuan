using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 物业精算
{
    public class treeItem_1_1
    {
        public string uuid { get; set; }

        public string xvhao { get; set; }

        public string kmmc { get; set; }

        public string yuesr { get; set; }

        public string niansr { get; set; }

        public string bddata { get; set; }

        public string eddata { get; set; }

        public treeItem_1_1 (string puuid, string pxvhao, string pkmc, string pyuesr,
            string pniansr, string pbddata, string peddata)
        {
            uuid = puuid;
            xvhao = pxvhao;
            kmmc = pkmc;
            yuesr = pyuesr;
            niansr = pniansr;
            bddata = pbddata;
            eddata = peddata;
        }

        public treeItem_1_1()
        {
            uuid = Guid.NewGuid().ToString();
        }

    }
}
