using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 物业精算
{
    public class GlobalParam
    {
        public static string[] defaultIds = new string[]
        {
            "f1900c2e", // 0
            "13c6ef7e",
            "e1d37ba8",
            "ab2b0e89",
            "b4e33582",
            "1c59defa", //5
            "7b6b8023",
            "6656c267",
            "bd34f23a",
            "f7e32cd4",
            "10290bd6", //10
            "88e7db8d",
            "16d7d1ad",
            "3c06e640",
            "35da260b",
            "3cc74dda", //15
            "3f8981f3",
            "3da28c10",
            "3290bd66",
            "38e7db89",
            "3616d7d1", //20
            "3506e640",
            "35260b5c",
            "b18a9cc4",
            "d34f23aa",
            "34f23aa9", //25 
            "aacce73b5",
            "2cd4d879c",
            "a34544a2b",
            "846a4b078",
            "2f8c845e2",//30 
            "a49d440fd",
            "9264c9bad",
            "a8a453b90",
            "5bd34f23a",
            "dc34d879c",
            "c34544869",
            "46a4b078f",
            "f8c845e2b",
            "fa49d440f7",
            "9264c9bad1", //40
            "a453b907a4",
            "d34f23aa90",
            "cd4d879c31",
            "44a2bca2c6",
            "46a4b078f1",  //45
            "c845e2be900",
            "a00d411a1c0",
            "34365da260b",
            "35c18a9cc74",
            "f23aa901404", //50
            "223aa901405",
            "323aa901406",
            "423aa901407",
            "523aa901408",
            "5341a902408",//55
            "5442a903408",
            "5543a904408",
            "5644a905408",
            "5745a906408",
            "5846a907408",//60
            "5947a908408",
            "6048a909408",
            "6148a909438",
            "6149a909468",
            "6159a909469",//65
            "6151a909470",
            "6152a909471",
            "6153a909472",
            "6154a909473",
            "6155a909474",//70
            "6156a909475",
            "6157a909476",
            "6158a909477",
            "6159a909478",
            "6160a909479",//75
            "6161a909481",
            "6162a909482",
            "6163a909483",
            "6164a909484",
            "6165a909485",
            "6166a909486",
            "6167a909487",
        };

        public static string[] openIds = new string[]
       {
            "0f1900c2e", // 0
            "013c6ef7e",
            "0e1d37ba8",
            "0ab2b0e89",
            "0b4e33582",
            "01c59defa", //5
            "07b6b8023",
            "06656c267",
            "0bd34f23a",
            "0f7e32cd4",
            "010290bd6", //10
            "088e7db8d",
            "016d7d1ad",
            "03c06e640",
            "035da260b",
            "03cc74dda", //15
            "03f8981f3",
            "03da28c10",
            "03290bd66",
            "038e7db89",
            "03616d7d1", //20
            "03506e640",
            "035260b5c",
            "0b18a9cc4",
            "0d34f23aa",
            "034f23aa9", //25 
            "0aacce73b5",
            "02cd4d879c",
            "0a34544a2b",
            "0846a4b078",
            "02f8c845e2",//30 
            "0a49d440fd",
            "09264c9bad",
            "0a8a453b90",
            "05bd34f23a",
            "0dc34d879c",
            "0c34544869",
            "046a4b078f",
            "0f8c845e2b",
            "0fa49d440f7",
            "09264c9bad1", //40
            "0a453b907a4",
            "0d34f23aa90",
            "cd4d879c31",
            "44a2bca2c6",
            "46a4b078f1",  //45
            "c845e2be900",
            "a00d411a1c0",
            "34365da260b",
            "35c18a9cc74",
            "f23aa901404", //50
            "223aa901405",
            "323aa901406",
            "423aa901407",
            "523aa901408",
            "5341a902408",//55
            "5442a903408",
            "5543a904408",
            "5644a905408",
            "5745a906408",
            "5846a907408",//60
            "5947a908408",
            "6048a909408",
            "6148a909438",
            "6149a909468",
            "6159a909469",//65
            "6151a909470",
            "6152a909471",
            "6153a909472",
            "6154a909473",
            "6155a909474",//70
            "6156a909475",
            "6157a909476",
            "6158a909477",
            "6159a909478",
            "6160a909479",//75
            "6161a909481",
            "6162a909482",
            "6163a909483",
            "6164a909484",
            "6165a909485",
            "6166a909486",
            "6167a909487",
       };

        public static string[] defaultfolds = new string[]
        {
            "精算模板库\\饱和收入测算\\基础物业\\",
            "精算模板库\\饱和收入测算\\停车场\\",
            "精算模板库\\饱和收入测算\\多种经营\\",
            "精算模板库\\饱和收入测算\\其他收入\\",
            "精算模板库\\饱和成本测算\\基础物业\\人工成本\\",
            "精算模板库\\饱和成本测算\\基础物业\\管理类费用\\",
            "精算模板库\\饱和成本测算\\基础物业\\业务成本\\",
            "精算模板库\\饱和成本测算\\基础物业\\折旧与摊销\\",
            "精算模板库\\饱和成本测算\\停车场\\",
            "精算模板库\\饱和成本测算\\多种经营\\",
            "精算模板库\\饱和成本测算\\其他收入\\"
        };

        /// <summary>
        /// 是否修改
        /// </summary>
        public static Boolean isModfied = false;

        public static FormBase cselectfrm = new FormBase();

        public static FormMain mfrm;

        public static Dictionary<String, String> sdic = new Dictionary<string, string>();

        public static List<treeItem_1_1> allrpms1_1 = new List<treeItem_1_1>();

        public static List<treeItem_2_1> allrpms2_1 = new List<treeItem_2_1>();

        public static List<treeItem_3_2> allrpms3_2 = new List<treeItem_3_2>();

        public static List<treeItem_3_1> allrpms3_1 = new List<treeItem_3_1>();

        public static List<treeItem_4_1> allrpms4_1 = new List<treeItem_4_1>();

        public static List<treeItem_4_2> allrpms4_2 = new List<treeItem_4_2>();

        public static List<treeItem_5_1> allrpms5_1 = new List<treeItem_5_1>();

        public static List<treeItem_5_2> allrpms5_2 = new List<treeItem_5_2>();

        public static List<treeItem_11_1> allrpms11_1 = new List<treeItem_11_1>();

        public static List<treeItem_12_1> allrpms12_1 = new List<treeItem_12_1>();

        public static List<treeItem_12_2> allrpms12_2 = new List<treeItem_12_2>();

        public static List<treeItem_11_1> allrpms13_1 = new List<treeItem_11_1>();

        public static List<treeItem_11_1> allrpms13_2 = new List<treeItem_11_1>();

        public static List<treeItem_12_1> allrpms14_1 = new List<treeItem_12_1>();

        public static List<treeItem_12_1> allrpms14_2 = new List<treeItem_12_1>();

        public static List<treeItem_11_2> allrpms15_1 = new List<treeItem_11_2>();

        public static List<treeItem_11_1> allrpms15_2 = new List<treeItem_11_1>();

        public static List<treeItem_12_1> allrpms16_2 = new List<treeItem_12_1>();

        public static List<treeItem_11_1> allrpms17_1 = new List<treeItem_11_1>();

        public static List<treeItem_12_1> allrpms17_2 = new List<treeItem_12_1>();


        public static string curtpath = "";

        public static string datapath = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);

        //0827
        public static string curtpathopen = "";
        public static string curtdsfilename = "";
        public static ProjectInfo pcinfo = null;
        public static void InitAllrpms(string bgstr = "2023/1/1 0:00:00", string endstr = "2025/12/31 23:00:00")
        {           
            allrpms1_1.Clear();
            allrpms3_2.Clear();
            allrpms3_1.Clear();
            allrpms5_1.Clear();
            var tnode = new treeItem_1_1(defaultIds[50], "1", "饱和收入", "=D2+D3+D4+D5", "=E2+E3+E4+E5",
                    bgstr, endstr);
            var tnode2 = new treeItem_1_1(defaultIds[3], "2", "基础物业成本", "0", "0",
                    bgstr, endstr);
            var tnode3 = new treeItem_1_1(defaultIds[4], "3", "停车场收入", "0", "0",
                    bgstr, endstr);
            var tnode4 = new treeItem_1_1(defaultIds[5], "4", "多种经营收入", "0", "0",
                    bgstr, endstr);
            var tnode5 = new treeItem_1_1(defaultIds[6], "5", "其他收入", "0", "0",
                    bgstr, endstr);
            allrpms1_1.Add(tnode);
            allrpms1_1.Add(tnode2);
            allrpms1_1.Add(tnode3);
            allrpms1_1.Add(tnode4);
            allrpms1_1.Add(tnode5);

            var tnode32 = new treeItem_3_2(defaultIds[51], "1", "基础物业", "=D2+D3+D4+D5", "=E2+E3+E4+E5");
            var tnode232 = new treeItem_3_2(defaultIds[16], "2", "人工成本", "0", "0");
            var tnode332 = new treeItem_3_2(defaultIds[17], "3", "管理类费用", "0", "0");
            var tnode432 = new treeItem_3_2(defaultIds[18], "4", "业务成本", "0", "0");
            var tnode532 = new treeItem_3_2(defaultIds[19], "5", "折旧与摊销", "0", "0");
            allrpms3_2.Add(tnode32);
            allrpms3_2.Add(tnode232);
            allrpms3_2.Add(tnode332);
            allrpms3_2.Add(tnode432);
            allrpms3_2.Add(tnode532);


            var tnode31 = new treeItem_3_1(defaultIds[52], "1", "饱和成本", "=D2+D3+D4+D5", "=E2+E3+E4+E5");
            var tnode231 = new treeItem_3_1(defaultIds[15], "2", "基础物业", "0", "0");
            var tnode331 = new treeItem_3_1(defaultIds[21], "3", "停车场", "0", "0");
            var tnode431 = new treeItem_3_1(defaultIds[22], "4", "多种经营", "0", "0");
            var tnode531 = new treeItem_3_1(defaultIds[23], "5", "其他业务", "0", "0");
            allrpms3_1.Add(tnode31);
            allrpms3_1.Add(tnode231);
            allrpms3_1.Add(tnode331);
            allrpms3_1.Add(tnode431);
            allrpms3_1.Add(tnode531);

            var tnode511 = new treeItem_5_1(defaultIds[56], "1", "项目总饱和", "=D2+D3+D4+D5", "0", "=F2+F3+F4+F5", "=G2+G3+G4+G5",
                "0", "=I2+I3+I4+I5", "0", "=K2+K3+K4+K5", "=L2+L3+L4+L5", "=L1/D1");
            var tnode512 = new treeItem_5_1(defaultIds[57], "2", "基础物业", "0", "0", "=D2*(1-E2)", "0",
                "0", "=G2*H2", "0", "=G2*J2", "=F2-G2-I2-K2", "=L2/D2");
            var tnode513 = new treeItem_5_1(defaultIds[58], "3", "停车场", "0", "0", "=D3*(1-E3)", "0",
                "0", "=G3*H3", "0", "=G3*J3", "=F3-G3-I3-K3", "=L3/D3");
            var tnode514 = new treeItem_5_1(defaultIds[59], "4", "多种经营", "0", "0", "=D4*(1-E4)", "0",
                "0", "=G4*H4", "0", "=G4*J4", "=F4-G4-I4-K4", "=L4/D4");
            var tnode515 = new treeItem_5_1(defaultIds[60], "5", "其他业务", "0", "0", "=D5*(1-E5)", "0",
                "0", "=G5*H5", "0", "=G5*J5", "=F5-G5-I5-K5", "=L5/D5");

            allrpms5_1.Add(tnode511);
            allrpms5_1.Add(tnode512);
            allrpms5_1.Add(tnode513);
            allrpms5_1.Add(tnode514);
            allrpms5_1.Add(tnode515);

            // var tnode211 = new treeItem_2_1();
            // var tnode211 = new treeItem_2_1();            
        }


        /// <summary>
        /// 初始开放式预算的值
        /// </summary>
        /// <param name="bgstr"></param>
        /// <param name="endstr"></param>
        public static void InitOpenAllrpms(string bgstr = "2023/1/1 0:00:00", string endstr = "2025/12/31 23:00:00")
        {
            allrpms11_1.Clear();
            var tnode = new treeItem_11_1(openIds[1], "1", "R1年度收入预算", "=D2+D3+D4+D5", "=E2+E3+E4+E5",
                   "=F2+F3+F4+F5", "=G2+G3+G4+G5", "=H2+H3+H4+H5", "=I2+I3+I4+I5");
            var tnode2 = new treeItem_11_1(openIds[2], "2", "R11基础物业", "0", "0", "0", "0", "0", "0");
            var tnode3 = new treeItem_11_1(openIds[3], "3", "R12停车场", "0", "0", "0", "0", "0", "0");
            var tnode4 = new treeItem_11_1(openIds[4], "4", "R13多种经营", "0", "0", "0", "0", "0", "0");
            var tnode5 = new treeItem_11_1(openIds[5], "5", "R14其它业务", "0", "0", "0", "0", "0", "0");
            allrpms11_1.Add(tnode);
            allrpms11_1.Add(tnode2);
            allrpms11_1.Add(tnode3);
            allrpms11_1.Add(tnode4);
            allrpms11_1.Add(tnode5);

            allrpms13_1.Clear();
            var tnode13 = new treeItem_11_1(openIds[6], "1", "C1年度收入预算", "=D2+D3+D4+D5", "=E2+E3+E4+E5",
                   "=F2+F3+F4+F5", "=G2+G3+G4+G5", "=H2+H3+H4+H5", "=I2+I3+I4+I5");
            var tnode132 = new treeItem_11_1(openIds[7], "2", "C11基础物业", "0", "0", "0", "0", "0", "0");
            var tnode133 = new treeItem_11_1(openIds[8], "3", "C12停车场", "0", "0", "0", "0", "0", "0");
            var tnode134 = new treeItem_11_1(openIds[9], "4", "C13多种经营", "0", "0", "0", "0", "0", "0");
            var tnode135 = new treeItem_11_1(openIds[10], "5", "C14其它业务", "0", "0", "0", "0", "0", "0");
            allrpms13_1.Add(tnode13);
            allrpms13_1.Add(tnode132);
            allrpms13_1.Add(tnode133);
            allrpms13_1.Add(tnode134);
            allrpms13_1.Add(tnode135);

            allrpms13_2.Clear();
            var tnode1331 = new treeItem_11_1(openIds[6], "1", "C11基础物业", "=D2+D3+D4+D5", "=E2+E3+E4+E5",
                   "=F2+F3+F4+F5", "=G2+G3+G4+G5", "=H2+H3+H4+H5", "=I2+I3+I4+I5");
            var tnode1332 = new treeItem_11_1(openIds[7], "2", "C111人工成本", "0", "0", "0", "0", "0", "0");
            var tnode1333 = new treeItem_11_1(openIds[8], "3", "C112管理类费用", "0", "0", "0", "0", "0", "0");
            var tnode1334 = new treeItem_11_1(openIds[9], "4", "C113业务成本", "0", "0", "0", "0", "0", "0");
            var tnode1335 = new treeItem_11_1(openIds[10], "5", "C114折旧与摊销", "0", "0", "0", "0", "0", "0");
            allrpms13_2.Add(tnode1331);
            allrpms13_2.Add(tnode1332);
            allrpms13_2.Add(tnode1333);
            allrpms13_2.Add(tnode1334);
            allrpms13_2.Add(tnode1335);

            allrpms15_2.Clear();
            var tnode1521 = new treeItem_11_1(openIds[16], "1", "R1年度收入销项税额金额", "0", "", "0", "0", "=H2+H3+H4+H5", "");
            var tnode1522 = new treeItem_11_1(openIds[17], "2", "R11基础物业", "0", "0", "0", "0", "=E2-G2", "");
            var tnode1523 = new treeItem_11_1(openIds[18], "3", "R12停车场", "0", "0", "0", "0", "=E3-G3", "");
            var tnode1524 = new treeItem_11_1(openIds[19], "4", "R13多种经营", "0", "0", "0", "0", "=E4-G4", "");
            var tnode1525 = new treeItem_11_1(openIds[20], "5", "R14其它业务", "0", "0", "0", "0", "=E5-G5", "");
            var tnode1526 = new treeItem_11_1(openIds[21], "6", "C1年度成本预算进项税金额", "0", "0", "0", "0", "", "=I7+I8+I9+I10");
            var tnode1527 = new treeItem_11_1(openIds[22], "7", "C11基础物业", "0", "0", "0", "0", "", "=E7-G7");
            var tnode1528 = new treeItem_11_1(openIds[23], "8", "C12停车场", "0", "0", "0", "0", "", "=E8-G8");
            var tnode1529 = new treeItem_11_1(openIds[24], "9", "C13多种经营", "0", "0", "0", "0", "", "=E9-G9");
            var tnode152a = new treeItem_11_1(openIds[25], "10", "C14其它业务", "0", "0", "0", "0", "", "=E10-G10");
            var tnode152b = new treeItem_11_1(openIds[26], "11", "小计", "0", "0", "0", "0", "=H1", "=I6");
            var tnode152c = new treeItem_11_1(openIds[27], "12", "T121年度增值税", "0", "0", "0", "0", "", "=H11-I11");
            allrpms15_2.Add(tnode1521);
            allrpms15_2.Add(tnode1522);
            allrpms15_2.Add(tnode1523);
            allrpms15_2.Add(tnode1524);
            allrpms15_2.Add(tnode1525);
            allrpms15_2.Add(tnode1526);
            allrpms15_2.Add(tnode1527);
            allrpms15_2.Add(tnode1528);
            allrpms15_2.Add(tnode1529);
            allrpms15_2.Add(tnode152a);
            allrpms15_2.Add(tnode152b);
            allrpms15_2.Add(tnode152c);

            allrpms17_1.Clear();
            var tnode1711 = new treeItem_11_1(openIds[28], "1", "R1年度收入预算", "0", "", "", "=G2+G3+G4+G5", "(不含税)", "");
            var tnode1712 = new treeItem_11_1(openIds[29], "2", "R11基础物业", "0", "0", "", "0", "(不含税)", "");
            var tnode1713 = new treeItem_11_1(openIds[30], "3", "R12停车场", "0", "0", "", "0", "(不含税)", "");
            var tnode1714 = new treeItem_11_1(openIds[31], "4", "R13多种经营", "0", "0", "", "0", "(不含税)", "");
            var tnode1715 = new treeItem_11_1(openIds[32], "5", "R14其它业务", "0", "0", "", "0", "(不含税)", "");
            var tnode1716 = new treeItem_11_1(openIds[33], "6", "C1年度成本预算", "0", "0", "", "=G7+G8+G9+G10", "(不含税)", "");
            var tnode1717 = new treeItem_11_1(openIds[34], "7", "C11基础物业", "0", "0", "", "0", "(不含税)", "");
            var tnode1718 = new treeItem_11_1(openIds[35], "8", "C12停车场", "0", "0", "", "0", "(不含税)", "");
            var tnode1719 = new treeItem_11_1(openIds[36], "9", "C13多种经营", "0", "0", "", "0", "(不含税)", "");
            var tnode171a = new treeItem_11_1(openIds[37], "10", "C14其它业务", "0", "0", "", "0", "(不含税)", "");
            var tnode171b = new treeItem_11_1(openIds[38], "11", "T1年度综合管理费及税金", "0", "0", "", "=G12+G13", "", "");
            var tnode171c = new treeItem_11_1(openIds[39], "12", "T11综合管理费", "0", "0", "", "0", "", "");
            var tnode171d = new treeItem_11_1(openIds[40], "13", "T12年度应纳税费", "0", "0", "", "0", "", "");
            var tnode171e = new treeItem_11_1(openIds[41], "14", "L1年度利润预算", "0", "0", "", "=G1-G6-G12", "", "");
            var tnode171f = new treeItem_11_1(openIds[42], "15", "年度利润率", "0", "0", "", "=G14/G1", "", "");
            allrpms17_1.Add(tnode1711);
            allrpms17_1.Add(tnode1712);
            allrpms17_1.Add(tnode1713);
            allrpms17_1.Add(tnode1714);
            allrpms17_1.Add(tnode1715);
            allrpms17_1.Add(tnode1716);
            allrpms17_1.Add(tnode1717);
            allrpms17_1.Add(tnode1718);
            allrpms17_1.Add(tnode1719);
            allrpms17_1.Add(tnode171a);
            allrpms17_1.Add(tnode171b);
            allrpms17_1.Add(tnode171c);
            allrpms17_1.Add(tnode171d);
            allrpms17_1.Add(tnode171e);
            allrpms17_1.Add(tnode171f);

        }

        public static treeItem_5_2 GerKuai52(int id, string year)
        {
            string pid = year + id;
            var tnode522 = new treeItem_5_2(3, year, (id + 1) + "", pid, defaultIds[57], "3", "基础物业", "0", "0", "0", "0",
                 "0", "0", "0", "0", "0", "0");
            var tnode523 = new treeItem_5_2(3, year, (id + 2) + "", pid, defaultIds[58], "4", "停车场", "0", "0", "0", "0",
                    "0", "0", "0", "0", "0", "0");
            var tnode524 = new treeItem_5_2(3, year, (id + 3) + "", pid, defaultIds[59], "5", "多种经营", "0", "0", "0", "0",
                 "0", "0", "0", "0", "0", "0");
            var tnode525 = new treeItem_5_2(3, year, (id + 4) + "", pid, defaultIds[60], "6", "其他业务", "0", "0", "0", "0",
                 "0", "0", "0", "0", "0", "0");
            var tnode521 = new treeItem_5_2(2, year, id + "", pid, defaultIds[56], "2", year + "年目标", "0", "0", "0", "0",
                "0", "0", "0", "0", "0", "0");
            tnode521.AddChildrens(tnode522);
            tnode521.AddChildrens(tnode523);
            tnode521.AddChildrens(tnode524);
            tnode521.AddChildrens(tnode525);
            return tnode521;
        }

        public static List<treeItem_5_2> GerKuai52ex(int id, string year)
        {
            List<treeItem_5_2> ttreeItem52s = new List<treeItem_5_2>();
            string pid = year + id;
            var tnode522 = new treeItem_5_2(3, year, (id + 1) + "", pid, defaultIds[57], "3", "基础物业", "0", "0", "0", "0",
                 "0", "0", "0", "0", "0", "0");
            var tnode523 = new treeItem_5_2(3, year, (id + 2) + "", pid, defaultIds[58], "4", "停车场", "0", "0", "0", "0",
                    "0", "0", "0", "0", "0", "0");
            var tnode524 = new treeItem_5_2(3, year, (id + 3) + "", pid, defaultIds[59], "5", "多种经营", "0", "0", "0", "0",
                 "0", "0", "0", "0", "0", "0");
            var tnode525 = new treeItem_5_2(3, year, (id + 4) + "", pid, defaultIds[60], "6", "其他业务", "0", "0", "0", "0",
                 "0", "0", "0", "0", "0", "0");
            var tnode521 = new treeItem_5_2(2, year, id + "", pid, defaultIds[56], "2", year + "年目标", "0", "0", "0", "0",
                "0", "0", "0", "0", "0", "0");
            //tnode521.AddChildrens(tnode522);
            //tnode521.AddChildrens(tnode523);
            //tnode521.AddChildrens(tnode524);
            //tnode521.AddChildrens(tnode525);
            ttreeItem52s.Add(tnode521);
            ttreeItem52s.Add(tnode522);
            ttreeItem52s.Add(tnode523);
            ttreeItem52s.Add(tnode524);
            ttreeItem52s.Add(tnode525);
            return ttreeItem52s;
        }


        //public static List<string> years = new List<string>(){"2023","2024","2025"}; 
        
        public static void Intdic()
        {
            sdic.Add(defaultIds[1], ".Form1_1");
            sdic.Add(defaultIds[3], ".Form1_2");
            sdic.Add(defaultIds[4], ".Form1_3");
            sdic.Add(defaultIds[5], ".Form1_4");
            sdic.Add(defaultIds[6], ".Form1_5");
            sdic.Add(defaultIds[7], ".Form2_1");
            sdic.Add(defaultIds[9], ".Form2_2");
            sdic.Add(defaultIds[10], ".Form2_3");
            sdic.Add(defaultIds[11], ".Form2_4");
            sdic.Add(defaultIds[12], ".Form2_5");
            sdic.Add(defaultIds[13], ".Form3_1");
            sdic.Add(defaultIds[15], ".Form3_2");
            sdic.Add(defaultIds[16], ".Form3_3");
            sdic.Add(defaultIds[17], ".Form3_4");
            sdic.Add(defaultIds[18], ".Form3_5");
            sdic.Add(defaultIds[19], ".Form3_6");
            sdic.Add(defaultIds[21], ".Form3_7");
            sdic.Add(defaultIds[22], ".Form3_8");
            sdic.Add(defaultIds[23], ".Form3_9");

            sdic.Add(defaultIds[24], ".Form4_1");
            sdic.Add(defaultIds[26], ".Form4_2");
            sdic.Add(defaultIds[27], ".Form4_3");
            sdic.Add(defaultIds[28], ".Form4_4");
            sdic.Add(defaultIds[29], ".Form4_5");
            sdic.Add(defaultIds[30], ".Form4_6");
            sdic.Add(defaultIds[32], ".Form4_7");
            sdic.Add(defaultIds[33], ".Form4_8");
            sdic.Add(defaultIds[34], ".Form4_9");
            sdic.Add(defaultIds[35], ".Form5_1");
            sdic.Add(defaultIds[37], ".Form5_2");

            sdic.Add(defaultIds[68], ".Form6_2");
            sdic.Add(defaultIds[69], ".Form6_3");
            sdic.Add(defaultIds[70], ".Form6_4");
            sdic.Add(defaultIds[71], ".Form6_5");

            sdic.Add(defaultIds[73], ".Form6_6");
            sdic.Add(defaultIds[74], ".Form6_7");
            sdic.Add(defaultIds[75], ".Form6_8");
            sdic.Add(defaultIds[76], ".Form6_9");

            IntdicOpen();
        }


        /// <summary>
        /// 加载开放式预算菜单
        /// </summary>
        public static void IntdicOpen()
        {
            sdic.Add(openIds[1], ".Form11_1");
            sdic.Add(openIds[3], ".Form11_2");
            sdic.Add(openIds[4], ".Form11_3");
            sdic.Add(openIds[5], ".Form11_4");
            sdic.Add(openIds[6], ".Form11_5");
            sdic.Add(openIds[7], ".Form12_1");
            sdic.Add(openIds[9], ".Form12_2");
            sdic.Add(openIds[10], ".Form12_3");
            sdic.Add(openIds[11], ".Form12_4");
            sdic.Add(openIds[12], ".Form12_5");
            sdic.Add(openIds[13], ".Form13_1");
            sdic.Add(openIds[14], ".Form13_2");
            sdic.Add(openIds[15], ".Form13_3");
            sdic.Add(openIds[16], ".Form13_4");
            sdic.Add(openIds[17], ".Form13_5");
            sdic.Add(openIds[18], ".Form13_6");
            sdic.Add(openIds[19], ".Form13_7");
            sdic.Add(openIds[20], ".Form13_8");
            sdic.Add(openIds[21], ".Form13_9");
            sdic.Add(openIds[22], ".Form14_1");
            sdic.Add(openIds[23], ".Form14_2");
            sdic.Add(openIds[24], ".Form14_3");
            sdic.Add(openIds[25], ".Form14_4");
            sdic.Add(openIds[26], ".Form14_5");
            sdic.Add(openIds[27], ".Form14_6");
            sdic.Add(openIds[28], ".Form14_7");
            sdic.Add(openIds[29], ".Form14_8");
            sdic.Add(openIds[30], ".Form14_9");
            sdic.Add(openIds[31], ".Form15_1");
            sdic.Add(openIds[32], ".Form15_2");
            sdic.Add(openIds[33], ".Form16_1");
            sdic.Add(openIds[34], ".Form16_2");
            sdic.Add(openIds[35], ".Form17_1");
            sdic.Add(openIds[36], ".Form17_2");
        }

        /// <summary>
        /// 将索引（1-based）转换为Excel列标 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>        
        public static string ColumnLabelFromIndex(int index)
        {
            if (index <= 0) throw new ArgumentOutOfRangeException(nameof(index), "索引必须大于0。");

            StringBuilder sb = new StringBuilder();
            while (index > 0)
            {
                index--; // 转换为0-based索引  
                int remainder = index % 26;
                sb.Insert(0, (char)('A' + remainder));
                index /= 26;
            }
            return sb.ToString();
        }


        public static object GetPropertyValue(object obj, string propertyName)
        {
            // 获取对象的类型  
            Type type = obj.GetType();

            // 获取属性信息  
            PropertyInfo propertyInfo = type.GetProperty(propertyName);

            // 检查属性是否存在并且可读  
            if (propertyInfo != null && propertyInfo.CanRead)
            {
                // 获取属性值  
                return propertyInfo.GetValue(obj);
            }
            else
            {
                // 属性不存在或不可读时抛出异常或返回null等  
                throw new ArgumentException($"Property '{propertyName}' not found or not readable on object of type '{obj.GetType().Name}'.");
            }
        }
    }
    }
