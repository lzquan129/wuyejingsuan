using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 物业精算
{
    /// <summary>
    /// 物业 汇总
    /// </summary>
    public class treeItem_3_2
    {
        public string uuid { get; set; }

        public string xvhao { get; set; }

        public string kmmc { get; set; }

        public string yuesr { get; set; }

        public string niansr { get; set; }

        //public string bddata { get; set; }

        //public string eddata { get; set; }

        public treeItem_3_2 (string puuid, string pxvhao, string pkmc, string pyuesr,
            string pniansr)
        {
            uuid = puuid;
            xvhao = pxvhao;
            kmmc = pkmc;
            yuesr = pyuesr;
            niansr = pniansr;
        }

        public treeItem_3_2()
        {
            uuid = Guid.NewGuid().ToString();
        }

    }
}
