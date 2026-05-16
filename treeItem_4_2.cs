using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 物业精算
{
    public class treeItem_4_2
    {
        public string uuid { get; set; }

        public string nianf { get; set; }

        /// <summary>
        /// wuye
        /// </summary>
        public string Caption1 { get; set; }
        /// <summary>
        /// tingche
        /// </summary>
        public string Caption2 { get; set; }
        /// <summary>
        /// dzjy
        /// </summary>
        public string Caption3 { get; set; }
        /// <summary>
        /// qt
        /// </summary>
        public string Caption4 { get; set; }

        /// <summary>
        /// 目标收入
        /// </summary>
        public string Caption5 { get; set; }


        public treeItem_4_2 (string puuid, string pnian, string pc1, string pc2,
            string pc3, string pc4, string pc5)
        {
            uuid = puuid;
            nianf = pnian;
            Caption1 = pc1;
            Caption2 = pc2;
            Caption3 = pc3;
            Caption4 = pc4;
            Caption5 = pc5;
        }

        public treeItem_4_2()
        {
            uuid = Guid.NewGuid().ToString();
        }

    }
}
