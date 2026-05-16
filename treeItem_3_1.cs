using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 物业精算
{
    /// <summary>
    /// 饱和成本 汇总
    /// </summary>
    public class treeItem_3_1
    {
        public string uuid { get; set; }

        public string xvhao { get; set; }

        public string kmmc { get; set; }

        public string yuesr { get; set; }

        public string niansr { get; set; }

        //public string bddata { get; set; }

        //public string eddata { get; set; }

        public treeItem_3_1 (string puuid, string pxvhao, string pkmc, string pyuesr,
            string pniansr)
        {
            uuid = puuid;
            xvhao = pxvhao;
            kmmc = pkmc;
            yuesr = pyuesr;
            niansr = pniansr;
        }

        public treeItem_3_1()
        {
            uuid = Guid.NewGuid().ToString();
        }

    }
}
