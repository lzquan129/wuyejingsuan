using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 物业精算
{
    /// <summary>
    /// 项目信息
    /// </summary>
    public class ProjectInfo
    {
        public string pname { get; set; }

        public string placpath { get; set; }

        public DateTime beginDate { get; set; }

        public DateTime endDate { get; set; }
        /// <summary>
        /// 20230725
        /// </summary>
        public string udatapath { get; set; }
        /// <summary>
        /// 编辑类型
        /// </summary>
        public string editTypetext { get; set; }
    }
}
