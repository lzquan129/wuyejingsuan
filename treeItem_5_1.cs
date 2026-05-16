using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 物业精算
{
    public class treeItem_5_1
    {
        public string uuid { get; set; }

        public string xvhao { get; set; }
        /// <summary>
        /// 科目名称
        /// </summary>
        public string kmmc { get; set; }
        /// <summary>
        /// 年度饱和收入
        /// </summary>
        public string ndbhsr { get; set; }
        /// <summary>
        /// 增值税税率
        /// </summary>
        public string zzssl { get; set; }
        /// <summary>
        /// 年度饱和收入(不含税）
        /// </summary>
        public string ndbhsr2 { get; set; }
        /// <summary>
        /// 年度饱和成本
        /// </summary>
        public string cbnian { get; set; }
        /// <summary>
        /// 附加税税率
        /// </summary>
        public string fjssl { get; set; }
        /// <summary>
        /// 年度税金及附加
        /// </summary>
        public string sjjfjnian { get; set; }
        /// <summary>
        /// 管理费用计提比率
        /// </summary>
        public string glfytbl { get; set; }
        /// <summary>
        /// 年度管理费用分摊
        /// </summary>
        public string glfyft { get; set; }
        /// <summary>
        /// 年度饱和利润
        /// </summary>
        public string baohelr_nian { get; set; }
        /// <summary>
        /// 年度饱和利润率
        /// </summary>
        public string lrl_nian { get; set; }

        public treeItem_5_1(string uid, string xvh,
            string pkmmc,
            string pndbhsr,
            string pzzssl,
            string pndbhsr2,
            string pcbnian,
            string pfjssl,
            string psjjfjnian,
            string pglfytbl,
            string pglfyft,
            string pbaohelr_nian,
            string plrl_nian)
        {
            uuid = uid;
            xvhao = xvh;
            kmmc = pkmmc;
            ndbhsr = pndbhsr;
            zzssl = pzzssl;
            ndbhsr2 = pndbhsr2;
            cbnian = pcbnian;
            fjssl = pfjssl;
            sjjfjnian = psjjfjnian;
            glfytbl = pglfytbl;
            glfyft = pglfyft;
            baohelr_nian = pbaohelr_nian;
            lrl_nian = plrl_nian;

        }

        public treeItem_5_1()
        {
            uuid = Guid.NewGuid().ToString();
        }

    }
}
