using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 物业精算
{
    public class treeItem
    {
        public string Caption { get; set; }

        public string Id { get; set; }

        public string Feild { get; set; }

        public string ParentFeild { get; set; }

        /// <summary>
        /// Initializes a new instance
        /// </summary>
        public treeItem(string id, string caption, string feild, string parentFeild)
        {
            Id = id;
            Caption = caption;
            Feild = feild;
            ParentFeild = parentFeild;
        }
    }
}
