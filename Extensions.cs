using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 物业精算
{
    public static class Extensions
    {
        /// <summary>
        /// 判断是否为数字
        /// </summary>
        /// <param name="val"></param>
        /// <returns></returns>
        public static bool IsDecimal(this object val)
        {
            if (val == null) return false;
            decimal test;
            return decimal.TryParse(val.ToString(), out test);
        }
    }
}
