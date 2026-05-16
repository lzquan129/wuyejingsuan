using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 物业精算
{
    public class MsgHelper
    {
        /// <summary>
        /// 确认信息
        /// </summary>
        /// <param name="message"></param>
        /// <param name="title"></param>
        /// <returns></returns>
        public static bool Confirm(string message, string title = "请确认")
        {
            return MessageBox.Show(message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        public static List<string> GetYearsd(DateTime by, DateTime ey)
        {
            List<string> allyears = new List<string>();
            try
            {
               // DateTime by = Convert.ToDateTime(beginy);
               // DateTime ey = Convert.ToDateTime(endy);

                if (by.Year == ey.Year)
                {
                    allyears.Add(by.Year + "");
                }
                else
                {
                    for (int i = by.Year; i <= ey.Year; i++)
                    {
                        allyears.Add(i + "");
                    }
                }
            }
            catch (Exception ex)
            {
                return new List<string>() { DateTime.Now.Year + "" };
            }
            return allyears;
        } 

        public static List<string> GetYears(string beginy, string endy)
        {
            List<string> allyears = new List<string>();
            try
            {
                DateTime by = Convert.ToDateTime(beginy);
                DateTime ey = Convert.ToDateTime(endy);

                if (by.Year == ey.Year)
                {
                    allyears.Add(by.Year + "");
                }
                else
                {
                    for (int i = by.Year; i <= ey.Year; i++)
                    {
                        allyears.Add(i + "");
                    }
                }
            }
            catch (Exception ex)
            {
                return new List<string>(){DateTime.Now.Year + ""};
            }
            return allyears;
        } 
    }
}
