using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
//公共函数说明

//***查找加密锁 
//int FindPort(int start, ref string OutKeyPath);

//查找指定的加密锁(使用普通算法一)
//int FindPort_2(int start, int in_data, int verf_data, ref string OutKeyPath);

//***获到锁的版本
//int NT_GetIDVersion(ref short version,  string KeyPath);

//获到锁的扩展版本
//int NT_GetIDVersionEx(ref short version,  string KeyPath);

//***获到锁的ID
//int GetID(ref int id_1, ref int id_2, string KeyPath);

//***从加密锁中读取一批字节
//int YReadEx(byte[] OutData, short Address, short mylen, string HKey, string LKey, string KeyPath);

//***从加密锁中读取一个字节数据，一般不使用
//int YRead(ref byte OutData, short Address,string HKey, string LKey, string KeyPath);

//***写一批字节到加密锁中
//int YWriteEx(byte[] InData, short Address, short mylen, string HKey, string LKey, string KeyPath);

//***写一个字节的数据到加密锁中，一般不使用
//int YWrite(byte InData, short Address, string HKey, string LKey, string KeyPath);

//***从加密锁中读字符串
//int YReadString(ref string outstring, short Address, short mylen, string HKey, string LKey, string KeyPath);

//***写字符串到加密锁中
//int YWriteString(string InString, short Address, string HKey, string LKey, string KeyPath);

//***算法函数
//int sWriteEx(int in_data , ref int out_data , string KeyPath);
//int sWrite_2Ex(int in_data , ref int out_data ,string KeyPath);
//int sRead(ref int in_data, string KeyPath);
//int sWrite(int out_data, string KeyPath);
//int sWrite_2(int out_data, string KeyPath);

//***设置写密码
//int SetWritePassword(string W_HKey, string W_LKey, string new_HKey, string new_LKey, string KeyPath);

//***设置读密码
//int SetReadPassword(string W_HKey, string W_LKey, string new_HKey, string new_LKey, string KeyPath);

//'设置增强算法密钥一
//int SetCal_2(string Key , string KeyPath);

//使用增强算法一对字符串进行加密
//int EncString(string InString , ref string outstring , string KeyPath);

//使用增强算法一对二进制数据进行加密
// int Cal(byte[] InBuf, byte[] OutBuf, string KeyPath);

//'设置增强算法密钥二
//int SetCal_New(string Key , string KeyPath);

//使用增强算法二对字符串进行加密
//int EncString_New(string InString , ref string outstring , string KeyPath);

//使用增强算法二对二进制数据进行加密
// int Cal_New(byte[] InBuf, byte[] OutBuf, string KeyPath);

//***初始化加密锁函数
//int ReSet( string Path);

//***获取字符串长度
//int lstrlenA(string InString );
namespace 物业精算.softkey
{
   public struct  GUID
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
       public byte [] Data1;
       [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
       public byte[] Data2;
       [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
       public byte[] Data3;
       [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
       public byte[] Data4;
    }

    public struct SP_INTERFACE_DEVICE_DATA
    {
        public int cbSize;
        public GUID InterfaceClassGuid;
        public int Flags;
        public IntPtr Reserved;
    }



    public struct SP_DEVINFO_DATA
    {
        public int cbSize;
        public GUID ClassGuid;
        public int DevInst;
        public IntPtr Reserved;
    }


    public struct SP_DEVICE_INTERFACE_DETAIL_DATA
    {
        public int cbSize;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
        public byte[] DevicePath;
    }


    public struct HIDD_ATTRIBUTES
    {
        public int Size;
        public ushort VendorID;
        public ushort ProductID;
        public ushort VersionNumber;
    }


    public struct HIDP_CAPS
    {
        public short Usage;
        public short UsagePage;
        public short InputReportByteLength;
        public short OutputReportByteLength;
        public short FeatureReportByteLength;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
        public short[] Reserved;
        public short NumberLinkCollectionNodes;
        public short NumberInputButtonCaps;
        public short NumberInputValueCaps;
        public short NumberInputDataIndices;
        public short NumberOutputButtonCaps;
        public short NumberOutputValueCaps;
        public short NumberOutputDataIndices;
        public short NumberFeatureButtonCaps;
        public short NumberFeatureValueCaps;
        public short NumberFeatureDataIndices;
    }
    class SoftKey
    {
        private const ushort VID = 0x3689;
        private const ushort PID = 0x8762;
         private const ushort  PID_NEW= 0X2020;
        private const ushort VID_NEW = 0X3689;
        private const ushort PID_NEW_2 = 0X2020;
        private const ushort VID_NEW_2 = 0X2020;
        private const short DIGCF_PRESENT = 0x2;
        private const short DIGCF_DEVICEINTERFACE = 0x10;
        private const short INVALID_HANDLE_VALUE = (-1);
        private const short ERROR_NO_MORE_ITEMS = 259;

        private const uint GENERIC_READ = 0x80000000;
        private const int GENERIC_WRITE = 0x40000000;
        private const uint FILE_SHARE_READ = 0x1;
        private const uint FILE_SHARE_WRITE = 0x2;
        private const uint OPEN_EXISTING = 3;
        private const uint FILE_ATTRIBUTE_NORMAL = 0x80;
        private const uint INFINITE = 0xFFFF;

        private const short MAX_LEN = 495;

        public const int FAILEDGENKEYPAIR = -21;
        public const int FAILENC = -22;
        public const int FAILDEC = -23;
        public const int FAILPINPWD = -24;
        public const int USBStatusFail = -50;  //USB操作失败，可能是没有找到相关的指令

        public const int SM2_ADDBYTE = 97;//加密后的数据会增加的长度
        public const int MAX_ENCLEN = 128; //最大的加密长度分组
        public const int MAX_DECLEN = (MAX_ENCLEN + SM2_ADDBYTE); //最大的解密长度分组
        public const int SM2_USENAME_LEN = 80;// '最大的用户名长度


        public const int ECC_MAXLEN = 32;
        public const int PIN_LEN = 16;

        private const byte GETVERSION = 0x01;
        private const byte GETID = 0x02;
        private const byte GETVEREX = 0x05;
        private const byte CAL_TEA = 0x08;
        private const byte SET_TEAKEY = 0x09;
        private const byte READBYTE = 0x10;
        private const byte WRITEBYTE = 0x11;
        private const byte YTREADBUF = 0x12;
        private const byte YTWRITEBUF = 0x13;
        private const byte MYRESET = 0x20;
        private const byte YTREBOOT = 0x24;
        private const byte SET_ECC_PARA = 0x30;
        private const byte GET_ECC_PARA = 0x31;
        private const byte SET_ECC_KEY = 0x32;
        private const byte GET_ECC_KEY = 0x33;
        private const byte MYENC = 0x34;
        private const byte MYDEC = 0X35;
        private const byte SET_PIN = 0X36;
        private const byte GEN_KEYPAIR = 0x37;
        private const byte YTSIGN = 0x51;
        private const byte YTVERIFY = 0x52;
        private const byte GET_CHIPID = 0x53;
        private const byte YTSIGN_2 = 0x53;

        [DllImport("kernel32.dll")]
        public static extern int lstrlenA(string InString);
        [DllImport("kernel32.dll", EntryPoint = "RtlMoveMemory")]
        public static extern void CopyStringToByte(byte[] pDest, string pSourceg, int ByteLenr);
        [DllImport("kernel32.dll", EntryPoint = "RtlMoveMemory")]
        public static extern void CopyByteToString(StringBuilder pDest, byte[] pSource, int ByteLenr);

        [DllImport("HID.dll")]
        private static extern bool HidD_GetAttributes(IntPtr HidDeviceObject, ref HIDD_ATTRIBUTES Attributes);

        [DllImport("HID.dll")]
        private static extern int HidD_GetHidGuid(ref GUID HidGuid);

        [DllImport("HID.dll")]
        private static extern bool HidD_GetPreparsedData(IntPtr HidDeviceObject, ref IntPtr PreparsedData);

        [DllImport("HID.dll")]
        private static extern int HidP_GetCaps(IntPtr PreparsedData, ref HIDP_CAPS Capabilities);

        [DllImport("HID.dll")]
        private static extern bool HidD_FreePreparsedData(IntPtr PreparsedData);

        [DllImport("HID.dll")]
        private static extern bool HidD_SetFeature(IntPtr HidDeviceObject, byte[] ReportBuffer, int ReportBufferLength);

        [DllImport("HID.dll")]
        private static extern bool HidD_GetFeature(IntPtr HidDeviceObject, byte[] ReportBuffer, int ReportBufferLength);

        [DllImport("SetupApi.dll")]
        private static extern IntPtr SetupDiGetClassDevsA(ref GUID ClassGuid, int Enumerator, int hwndParent, int Flags);

        [DllImport("SetupApi.dll")]
        private static extern bool SetupDiDestroyDeviceInfoList(IntPtr DeviceInfoSet);

        [DllImport("SetupApi.dll")]
        private static extern bool SetupDiGetDeviceInterfaceDetailA(IntPtr DeviceInfoSet, ref  SP_INTERFACE_DEVICE_DATA DeviceInterfaceData, ref SP_DEVICE_INTERFACE_DETAIL_DATA DeviceInterfaceDetailData, int DeviceInterfaceDetailDataSize, ref int RequiredSize, int DeviceInfoData);

        [DllImport("SetupApi.dll")]
        private static extern bool SetupDiEnumDeviceInterfaces(IntPtr DeviceInfoSet, int DeviceInfoData, ref GUID InterfaceClassGuid, int MemberIndex, ref SP_INTERFACE_DEVICE_DATA DeviceInterfaceData);

        [DllImport("kernel32.dll", EntryPoint = "CreateFileA")]
        private static extern IntPtr CreateFile(string lpFileName, uint dwDesiredAccess, uint dwShareMode, uint lpSecurityAttributes, uint dwCreationDisposition, uint dwFlagsAndAttributes, uint hTemplateFile);

        [DllImport("kernel32.dll")]
        private static extern int CloseHandle(IntPtr hObject);

        [DllImport("kernel32.dll")]
        private static extern int GetLastError();


        [DllImport("kernel32.dll", EntryPoint = "CreateSemaphoreA")]
        private static extern IntPtr CreateSemaphore(int lpSemaphoreAttributes, int lInitialCount, int lMaximumCount, string lpName);

        [DllImport("kernel32.dll")]
        private static extern int WaitForSingleObject(IntPtr hHandle, uint dwMilliseconds);

        [DllImport("kernel32.dll")]
        private static extern int ReleaseSemaphore(IntPtr hSemaphore, int lReleaseCount, int lpPreviousCount);

 

        //以下函数用于将字节数组转化为宽字符串
        private static string ByteConvertString(byte[] buffer)
        {
            char[] null_string ={ '\0', '\0' };
            System.Text.Encoding encoding = System.Text.Encoding.Default;
            return encoding.GetString(buffer).TrimEnd(null_string);
        }

        //以下用于将16进制字符串转化为无符号长整型
        private uint HexToInt(string s)
        {
            string[] hexch = { "0", "1", "2", "3", "4", "5", "6", "7",
								       "8", "9", "A", "B", "C", "D", "E", "F"};
            s = s.ToUpper();
            int i, j;
            int r, n, k;
            string ch;

            k = 1; r = 0;
            for (i = s.Length; i > 0; i--)
            {
                ch = s.Substring(i - 1, 1);
                n = 0;
                for (j = 0; j < 16; j++)
                    if (ch == hexch[j])
                        n = j;
                r += (n * k);
                k *= 16;
            }
            return unchecked((uint)r);
        }

        private int HexStringToByteArray(string InString, ref byte [] b)
        {
            int nlen;
            int retutn_len;
            int n,i;
            string temp;
            nlen = InString.Length;
            if (nlen < 16) retutn_len = 16;
            retutn_len = nlen / 2;
            b = new byte[retutn_len];
            i = 0;
            for(n=0;n<nlen;n=n+2)
            {
                temp = InString.Substring( n, 2);
                b[i] =(byte) HexToInt(temp);
                i = i + 1;
             }
             return retutn_len;
        }


        public void EnCode(byte[] inb, byte[] outb, string Key)
        {

            UInt32 cnDelta, y, z, a, b, c, d, temp_2;
            UInt32[] buf = new UInt32[16];
            int n, i, nlen;
            UInt32 sum;
            //UInt32 temp, temp_1;
            string temp_string;


            cnDelta = 2654435769;
            sum = 0;

            nlen = Key.Length;
            i = 0;
            for (n = 1; n <= nlen; n = n + 2)
            {
                temp_string = Key.Substring(n - 1, 2);
                buf[i] = HexToInt(temp_string);
                i = i + 1;
            }
            a = 0; b = 0; c = 0; d = 0;
            for (n = 0; n <= 3; n++)
            {
                a = (buf[n] << (n * 8)) | a;
                b = (buf[n + 4] << (n * 8)) | b;
                c = (buf[n + 4 + 4] << (n * 8)) | c;
                d = (buf[n + 4 + 4 + 4] << (n * 8)) | d;
            }



            y = 0;
            z = 0;
            for (n = 0; n <= 3; n++)
            {
                temp_2 = inb[n];
                y = (temp_2 << (n * 8)) | y;
                temp_2 = inb[n + 4];
                z = (temp_2 << (n * 8)) | z;
            }


            n = 32;

            while (n > 0)
            {
                sum = cnDelta + sum;

                /*temp = (z << 4) & 0xFFFFFFFF;
                temp = (temp + a) & 0xFFFFFFFF;
                temp_1 = (z + sum) & 0xFFFFFFFF;
                temp = (temp ^ temp_1) & 0xFFFFFFFF;
                temp_1 = (z >> 5) & 0xFFFFFFFF;
                temp_1 = (temp_1 + b) & 0xFFFFFFFF;
                temp = (temp ^ temp_1) & 0xFFFFFFFF;
                temp = (temp + y) & 0xFFFFFFFF;
                y = temp & 0xFFFFFFFF;*/
                y += ((z << 4) + a) ^ (z + sum) ^ ((z >> 5) + b);

                /*temp = (y << 4) & 0xFFFFFFFF;
                temp = (temp + c) & 0xFFFFFFFF;
                temp_1 = (y + sum) & 0xFFFFFFFF;
                temp = (temp ^ temp_1) & 0xFFFFFFFF;
                temp_1 = (y >> 5) & 0xFFFFFFFF;
                temp_1 = (temp_1 + d) & 0xFFFFFFFF;
                temp = (temp ^ temp_1) & 0xFFFFFFFF;
                temp = (z + temp) & 0xFFFFFFFF;
                z = temp & 0xFFFFFFFF;*/
                z += ((y << 4) + c) ^ (y + sum) ^ ((y >> 5) + d);
                n = n - 1;

            }

            for (n = 0; n <= 3; n++)
            {
                outb[n] = System.Convert.ToByte((y >> (n * 8)) & 255);
                outb[n + 4] = System.Convert.ToByte((z >> (n * 8)) & 255);
            }

        }

        public void DeCode(byte[] inb, byte[] outb, string Key)
        {

            UInt32 cnDelta, y, z, a, b, c, d, temp_2;
            UInt32[] buf = new UInt32[16];
            int n, i, nlen;
            UInt32 sum;
            //UInt32 temp, temp_1;
            string temp_string;


            cnDelta = 2654435769;
            sum = 0xC6EF3720;

            nlen = Key.Length;
            i = 0;
            for (n = 1; n <= nlen; n = n + 2)
            {
                temp_string = Key.Substring(n - 1, 2);
                buf[i] = HexToInt(temp_string);
                i = i + 1;
            }
            a = 0; b = 0; c = 0; d = 0;
            for (n = 0; n <= 3; n++)
            {
                a = (buf[n] << (n * 8)) | a;
                b = (buf[n + 4] << (n * 8)) | b;
                c = (buf[n + 4 + 4] << (n * 8)) | c;
                d = (buf[n + 4 + 4 + 4] << (n * 8)) | d;
            }



            y = 0;
            z = 0;
            for (n = 0; n <= 3; n++)
            {
                temp_2 = inb[n];
                y = (temp_2 << (n * 8)) | y;
                temp_2 = inb[n + 4];
                z = (temp_2 << (n * 8)) | z;
            }


            n = 32;

            while (n-- > 0)
            {
                z -= ((y << 4) + c) ^ (y + sum) ^ ((y >> 5) + d);
                y -= ((z << 4) + a) ^ (z + sum) ^ ((z >> 5) + b);
                sum -= cnDelta;

            }

            for (n = 0; n <= 3; n++)
            {
                outb[n] = System.Convert.ToByte((y >> (n * 8)) & 255);
                outb[n + 4] = System.Convert.ToByte((z >> (n * 8)) & 255);
            }

        }


        public string StrEnc(string InString, string Key)//使用增强算法，加密字符串
        {

            byte[] b, outb;
            byte[] temp = new byte[8], outtemp = new byte[8];
            int n, i, nlen, outlen;
            string outstring;


            nlen = lstrlenA(InString) + 1;
            if (nlen < 8)
                outlen = 8;
            else
                outlen = nlen;
            b = new byte[outlen];
            outb = new byte[outlen];

            CopyStringToByte(b, InString, nlen);

            b.CopyTo(outb, 0);

            for (n = 0; n <= outlen - 8; n = n + 8)
            {
                for (i = 0; i < 8; i++) temp[i] = b[i + n];
                EnCode(temp, outtemp, Key);
                for (i = 0; i < 8; i++) outb[i + n] = outtemp[i];
            }

            outstring = "";
            for (n = 0; n <= outlen - 1; n++)
            {
                outstring = outstring + outb[n].ToString("X2");
            }
            return outstring;
        }
        public string StrDec(string InString, string Key) //使用增强算法，加密字符串
        {
            byte[] b, outb;
            byte[] temp = new byte[8], outtemp = new byte[8];
            int n, i, nlen, outlen;
            string temp_string;
            StringBuilder c_str;


            nlen = InString.Length;
            if (nlen < 16) outlen = 16;
            outlen = nlen / 2;
            b = new byte[outlen];
            outb = new byte[outlen];

            i = 0;
            for (n = 1; n <= nlen; n = n + 2)
            {
                temp_string = InString.Substring(n - 1, 2);
                b[i] = System.Convert.ToByte(HexToInt(temp_string));
                i = i + 1;
            }

            b.CopyTo(outb, 0);

            for (n = 0; n <= outlen - 8; n = n + 8)
            {
                for (i = 0; i < 8; i++) temp[i] = b[i + n];
                DeCode(temp, outtemp, Key);
                for (i = 0; i < 8; i++) outb[i + n] = outtemp[i];
            }

            c_str = new StringBuilder("", outlen);
            CopyByteToString(c_str, outb, outlen);
            return c_str.ToString();

        }
        
         private bool isfindmydevice(int pos, ref int count, ref string OutPath)
        {

               return  Subisfindmydevice(pos,ref count,ref OutPath);

        }



        private bool Subisfindmydevice(int pos, ref int count, ref string OutPath)
        {
            IntPtr hardwareDeviceInfo;
            SP_INTERFACE_DEVICE_DATA DeviceInfoData= new SP_INTERFACE_DEVICE_DATA();
            int i;
            GUID HidGuid=new GUID();
            SP_DEVICE_INTERFACE_DETAIL_DATA functionClassDeviceData= new SP_DEVICE_INTERFACE_DETAIL_DATA();
            int requiredLength;
            IntPtr d_handle;
            HIDD_ATTRIBUTES Attributes= new HIDD_ATTRIBUTES();

            i = 0; count = 0;
            HidD_GetHidGuid(ref HidGuid);

            hardwareDeviceInfo = SetupDiGetClassDevsA(ref HidGuid, 0, 0, DIGCF_PRESENT | DIGCF_DEVICEINTERFACE);

            if (hardwareDeviceInfo == (IntPtr)INVALID_HANDLE_VALUE)return false;

            DeviceInfoData.cbSize = Marshal.SizeOf(DeviceInfoData);

            while (SetupDiEnumDeviceInterfaces(hardwareDeviceInfo, 0, ref HidGuid, i, ref DeviceInfoData))
            {
                if (GetLastError() == ERROR_NO_MORE_ITEMS )break;
                if (System.IntPtr.Size == 4)
                    functionClassDeviceData.cbSize = 5;
                else
                    functionClassDeviceData.cbSize = 8;
                requiredLength = 0;
                if (!SetupDiGetDeviceInterfaceDetailA(hardwareDeviceInfo, ref DeviceInfoData, ref functionClassDeviceData, 300, ref requiredLength, 0) )
                {
                    SetupDiDestroyDeviceInfoList(hardwareDeviceInfo);
                    return false;
                }
                OutPath = ByteConvertString(functionClassDeviceData.DevicePath);
                d_handle = CreateFile(OutPath,  GENERIC_READ | GENERIC_WRITE, FILE_SHARE_READ | FILE_SHARE_WRITE, 0, OPEN_EXISTING, 0, 0);
                if ((IntPtr)INVALID_HANDLE_VALUE != d_handle )
                {
                    if (HidD_GetAttributes(d_handle, ref Attributes))
                    {
                        if ((Attributes.ProductID == PID) && (Attributes.VendorID == VID) ||
                            (Attributes.ProductID == PID_NEW) && (Attributes.VendorID == VID_NEW) ||
                            (Attributes.ProductID == PID_NEW_2) && (Attributes.VendorID == VID_NEW_2))
                        {
                            if (pos == count)
                            {
                                SetupDiDestroyDeviceInfoList(hardwareDeviceInfo);
                                CloseHandle(d_handle);
                                return true;
                            }
                            count = count + 1;
                        }
                    }
                    CloseHandle(d_handle);
                }
                i = i + 1;
                
            }
            SetupDiDestroyDeviceInfoList(hardwareDeviceInfo);
            return false;
        }

        private bool GetFeature(IntPtr hDevice, byte[] array_out, int out_len)
    {

        bool FeatureStatus;
        bool Status;
        int i;
        byte []FeatureReportBuffer=new byte[512];
        IntPtr Ppd =System.IntPtr.Zero;
        HIDP_CAPS Caps=new HIDP_CAPS();

        if(!HidD_GetPreparsedData(hDevice, ref Ppd))return false;

        if(HidP_GetCaps(Ppd, ref Caps)<=0 )
        {
            HidD_FreePreparsedData(Ppd);
            return false;
         }

        Status = true;

        FeatureReportBuffer[0] = 1;

        FeatureStatus = HidD_GetFeature(hDevice, FeatureReportBuffer, Caps.FeatureReportByteLength);
        if( FeatureStatus)
        {
            for(i=0;i<out_len;i++)
            {
                 array_out[i] = FeatureReportBuffer[i];
            }
        }


        Status = Status && FeatureStatus;
        HidD_FreePreparsedData(Ppd);

        return  Status;
           
        }

        private bool SetFeature(IntPtr hDevice, byte[] array_in, int in_len) 
    {
            bool FeatureStatus;
            bool Status;
            int i;
            byte []FeatureReportBuffer=new byte[512];
            IntPtr Ppd = System.IntPtr.Zero;
            HIDP_CAPS Caps=new HIDP_CAPS();

            if(!HidD_GetPreparsedData(hDevice, ref Ppd))return false;

            if(HidP_GetCaps(Ppd, ref Caps)<=0 )
            {
                HidD_FreePreparsedData(Ppd);
                return false;
             }

            Status = true;

            FeatureReportBuffer[0] = 2;

            for(i=0;i<in_len;i++)
            {
                FeatureReportBuffer[i + 1] = array_in[i + 1];

            }
            FeatureStatus = HidD_SetFeature(hDevice, FeatureReportBuffer, Caps.FeatureReportByteLength);


            Status = Status && FeatureStatus;
            HidD_FreePreparsedData(Ppd);

            return  Status;

    }

        private int NT_FindPort(int start, ref string OutPath)
        {
            int count=0;
            if (!isfindmydevice(start,ref count, ref OutPath))
            {
                return -92;
            }
            return 0;
        }

    private int NT_FindPort_2(int start, int in_data, int verf_data, ref string OutPath )
{
        int count=0;
        int pos;
        int out_data=0;
        int ret;
        for(pos=start;pos<256;pos++)
        {
            if (!isfindmydevice(pos, ref count,ref OutPath) )return  -92 ;
            ret = WriteDword(in_data, OutPath);
            if (ret != 0) continue;
            ret = ReadDword(ref out_data, OutPath);
            if (ret != 0) continue;
            if (out_data == verf_data ){ return 0;}
        }
        return (-92);
    }
        private int OpenMydivece(ref IntPtr hUsbDevice, string Path)
    {
        string OutPath;
        bool biao ;
        int count=0;
        if (Path.Length < 1)
        {
            OutPath = "";
            biao = isfindmydevice(0, ref count, ref OutPath);
            if (!biao )return -92;
            hUsbDevice = CreateFile(OutPath, GENERIC_READ | GENERIC_WRITE, FILE_SHARE_READ | FILE_SHARE_WRITE, 0, OPEN_EXISTING, FILE_ATTRIBUTE_NORMAL, 0);
            if (hUsbDevice == (IntPtr)INVALID_HANDLE_VALUE ) return -92;
        }
        else
        {
            hUsbDevice = CreateFile(Path, GENERIC_READ | GENERIC_WRITE, FILE_SHARE_READ | FILE_SHARE_WRITE, 0, OPEN_EXISTING, FILE_ATTRIBUTE_NORMAL, 0);
            if (hUsbDevice == (IntPtr)INVALID_HANDLE_VALUE ) return -92;
        }
        return 0;
    }

    private int NT_Read(ref byte ele1, ref byte ele2, ref byte ele3, ref byte ele4, string Path)
    {
        byte []array_out=new byte[25];
        IntPtr hUsbDevice=IntPtr.Zero;
        if( OpenMydivece(ref hUsbDevice, Path) != 0 ) return -92;
        if (!GetFeature(hUsbDevice, array_out, 5) ){ CloseHandle(hUsbDevice) ; return -93;}
        CloseHandle(hUsbDevice);
        ele1 = array_out[0];
        ele2 = array_out[1];
        ele3 = array_out[2];
        ele4 = array_out[3];
        return 0;
    }

    private int NT_Write(byte ele1, byte ele2, byte ele3, byte ele4, string Path)
    {
        byte []array_in=new byte[25];
        IntPtr hUsbDevice=IntPtr.Zero;
        if (OpenMydivece(ref hUsbDevice, Path) != 0){ return -92;}
        array_in[1] = 3 ; array_in[2] = ele1 ; array_in[3] = ele2 ; array_in[4] = ele3 ; array_in[5] = ele4;
        if (!SetFeature(hUsbDevice, array_in, 5) ) {CloseHandle(hUsbDevice) ; return -93;}
        CloseHandle(hUsbDevice);
        return 0;
    }

    private int NT_Write_2(byte ele1, byte ele2, byte ele3, byte ele4, string Path)
    {
        byte []array_in=new byte[25];
        IntPtr hUsbDevice=IntPtr.Zero;
        if( OpenMydivece(ref hUsbDevice, Path) != 0) return -92;
        array_in[1] = 4 ; array_in[2] = ele1 ; array_in[3] = ele2 ; array_in[4] = ele3 ; array_in[5] = ele4;
        if (!SetFeature(hUsbDevice, array_in, 5) ){ CloseHandle(hUsbDevice) ; return -93;}
        CloseHandle(hUsbDevice);
        return 0;
    }
    private int GetIDVersion(ref short Version , string Path)
    {
        byte []array_in=new byte[25];
        byte []array_out=new byte[25];
        IntPtr hUsbDevice=IntPtr.Zero;
        if (OpenMydivece(ref hUsbDevice, Path) != 0) return -92;
        array_in[1] = 1;
        if (!SetFeature(hUsbDevice, array_in, 1) ){CloseHandle(hUsbDevice) ; return -93;}
        if (!GetFeature(hUsbDevice, array_out, 1)) {CloseHandle(hUsbDevice) ; return -93;}
        CloseHandle(hUsbDevice);
        Version = array_out[0];
        return 0;
    }

    private int NT_GetID(ref int ID_1, ref int ID_2 , string Path)
    {
        int [] t=new int[8];
        byte []array_in=new byte[25];
        byte []array_out=new byte[25];
        IntPtr hUsbDevice=IntPtr.Zero;
        if( OpenMydivece(ref hUsbDevice, Path) != 0) return -92;
        array_in[1] = 2;
        if (!SetFeature(hUsbDevice, array_in, 1)) {CloseHandle(hUsbDevice) ; return -93;}
        if (!GetFeature(hUsbDevice, array_out, 8)){ CloseHandle(hUsbDevice) ; return -93;}
        CloseHandle(hUsbDevice);
        t[0] = array_out[0] ; t[1] = array_out[1] ; t[2] = array_out[2] ; t[3] = array_out[3];
        t[4] = array_out[4] ; t[5] = array_out[5] ; t[6] = array_out[6] ; t[7] = array_out[7];
        ID_1 = t[3] | (t[2] << 8) | (t[1] << 16) | (t[0] << 24);
        ID_2 = t[7] | (t[6] << 8) | (t[5] << 16) | (t[4] << 24);
        return 0;
    }


    private int Y_Read(byte [] OutData, int address , int nlen , byte [] password ,string Path , int pos)
    {
        int addr_l;
        int addr_h ;
        int n;
        byte []array_in=new byte[512];
        byte []array_out=new byte[512];
        if ((address > MAX_LEN) || (address < 0)) return -81;
        if ((nlen > 255)) return -87;
        if ((nlen + address) > MAX_LEN) return -88;
        addr_h = (address >> 8) * 2;
        addr_l = address & 255;
        IntPtr hUsbDevice=IntPtr.Zero;
        if (OpenMydivece(ref hUsbDevice, Path) != 0) return -92;

        array_in[1] = 0x12;
        array_in[2] = (byte)addr_h;
        array_in[3] = (byte)addr_l;
        array_in[4] = (byte)nlen;
        for(n=0;n<=7;n++)
        {
            array_in[5 + n] = password[n];
        }
        if (!SetFeature(hUsbDevice, array_in, 13)){ CloseHandle(hUsbDevice) ; return -93;}
        if (!GetFeature(hUsbDevice, array_out, nlen + 1) ){ CloseHandle(hUsbDevice) ; return -94;}
        CloseHandle(hUsbDevice);
        if (array_out[0] != 0)
        {
            return -83;
        }
        for(n=0;n<nlen;n++)
        {
            OutData[n + pos] = array_out[n + 1];
        }
        return 0;
    }

    private int Y_Write(byte [] indata, int address, int nlen, byte [] password, string Path, int pos)
    {
        int addr_l;
        int addr_h ;
        int n;
        byte []array_in=new byte[512];
        byte []array_out=new byte[512];
        if ((nlen > 255)) return -87;
        if ((address + nlen - 1) > (MAX_LEN + 17) || (address < 0)) return -81;
        addr_h = (address >> 8) * 2;
        addr_l = address & 255;
        IntPtr hUsbDevice=IntPtr.Zero;
        if (OpenMydivece(ref hUsbDevice, Path) != 0) return -92;
        array_in[1] = 0x13;
        array_in[2] = (byte)addr_h;
        array_in[3] = (byte)addr_l;
        array_in[4] = (byte)nlen;
        for(n=0;n<=7;n++)
        {
            array_in[5 + n] = password[n];
        }
        for(n=0;n<nlen;n++)
        {
            array_in[13 + n] = indata[n + pos];
        }
        if (!SetFeature(hUsbDevice, array_in, 13 + nlen)){ CloseHandle(hUsbDevice) ; return -93;}
        if (!GetFeature(hUsbDevice, array_out, 2)){ CloseHandle(hUsbDevice) ; return -94;}
        CloseHandle(hUsbDevice);
        if (array_out[0] != 0)
        {
            return -82;
        }
        return 0;
    }

    private int NT_Cal(byte [] InBuf , byte [] outbuf, string Path, int pos)
    {
        int n;
        byte []array_in=new byte[25];
        byte []array_out=new byte[25];
        IntPtr hUsbDevice=IntPtr.Zero;
        if (OpenMydivece(ref hUsbDevice, Path) != 0) return -92;
        array_in[1] = 8;
        for(n=2;n<=9;n++)
        {
            array_in[n] = InBuf[n - 2 + pos];
        }
        if (!SetFeature(hUsbDevice, array_in, 9)) {CloseHandle(hUsbDevice) ; return -93;}
        if (!GetFeature(hUsbDevice, array_out, 9)){ CloseHandle(hUsbDevice) ; return -93;}
        CloseHandle(hUsbDevice);
        for(n=0;n <8;n++)
        {
            outbuf[n + pos] = array_out[n];
        }
        if( array_out[8] != 0x55)
        {
            return -20;
        }
        return 0;
    }

    private int NT_SetCal_2(byte [] indata, byte IsHi, string Path, short pos)
    {

        int n;
        byte []array_in=new byte[25];
        byte []array_out=new byte[25];
        IntPtr hUsbDevice=IntPtr.Zero;
        if (OpenMydivece(ref hUsbDevice, Path) != 0) return -92;
        array_in[1] = 9;
        array_in[2] = IsHi;
        for(n=0;n <8;n++)
        {
            array_in[3 + n] = indata[n + pos];
        }
        if (!SetFeature(hUsbDevice, array_in, 11)){ CloseHandle(hUsbDevice) ; return -93;}
        if (!GetFeature(hUsbDevice, array_out, 2) ){ CloseHandle(hUsbDevice) ; return -94;}
        CloseHandle(hUsbDevice);
        if (array_out[0] != 0)
        {
            return -82;
        }

        return 0;
    }

    private int ReadDword(ref int out_data, string Path)
    {
        byte b1=0;
        byte b2=0;
        byte b3=0;
        byte b4=0;
        int t1;
        int t2;
        int t3;
        int t4;
        int ret;
        ret = NT_Read(ref b1, ref b2,ref  b3, ref b4, Path);
        t1 = b1 ; t2 = b2 ; t3 = b3 ; t4 = b4;
        out_data = t1 | (t2 << 8) | (t3 << 16) | (t4 << 24);
        return ret;
    }

    private int WriteDword(int in_data, string Path)
    {
        byte b1;
        byte b2;
        byte b3;
        byte b4 ;
        b1 = (byte)( in_data & 255);
        b2 = (byte)((in_data >> 8) & 255);
        b3 = (byte)((in_data >> 16) & 255);
        b4 = (byte)((in_data >> 24) & 255);
        return NT_Write(b1, b2, b3, b4, Path);
    }

    private int WriteDword_2(int in_data , string Path)
    {
        byte b1;
        byte b2;
        byte b3;
        byte b4;
        b1 = (byte)(in_data & 255);
        b2 = (byte)((in_data >> 8) & 255);
        b3 = (byte)((in_data >> 16) & 255);
        b4 = (byte)((in_data >> 24) & 255);
        return NT_Write_2(b1, b2, b3, b4, Path);
    }
    public int NT_GetIDVersion(ref short Version, string Path)
    {
        int ret;
        IntPtr hsignal;
        hsignal = CreateSemaphore(0, 1, 1, "ex_sim");
        WaitForSingleObject(hsignal, INFINITE);
        ret = GetIDVersion(ref Version, Path);
        ReleaseSemaphore(hsignal, 1, 0);
        CloseHandle(hsignal);
        return ret;
    }

    public int GetID(ref int ID_1, ref int ID_2 , string Path)
    {
        int ret;
        IntPtr hsignal;
        hsignal = CreateSemaphore(0, 1, 1, "ex_sim");
        WaitForSingleObject(hsignal, INFINITE);
        ret = NT_GetID(ref ID_1, ref ID_2, Path);
        ReleaseSemaphore(hsignal, 1, 0);
        CloseHandle(hsignal);
        return ret;
    }

    public int sRead(ref int in_data , string Path)
    {
        int ret;
        IntPtr hsignal;
        hsignal = CreateSemaphore(0, 1, 1, "ex_sim");
        WaitForSingleObject(hsignal, INFINITE);
        ret = ReadDword(ref in_data, Path);
        ReleaseSemaphore(hsignal, 1, 0);
        CloseHandle(hsignal);
        return ret;
    }

    public int sWrite(int out_data, string Path)
    {
        int ret;
        IntPtr hsignal;
        hsignal = CreateSemaphore(0, 1, 1, "ex_sim");
        WaitForSingleObject(hsignal, INFINITE);
        ret = WriteDword(out_data, Path);
        ReleaseSemaphore(hsignal, 1, 0);
        CloseHandle(hsignal);
        return ret;
    }

    public int YWriteEx(byte [] indata , int address, int nlen , string HKey , string LKey , string Path)
    {
        int ret=0;
        IntPtr hsignal;
        byte [] password=new byte[8];
        int n, trashLen = 0;
        int leave;
        int temp_leave ;
        if ((address + nlen - 1 > MAX_LEN) || (address < 0))return -81;

        ret = GetTrashBufLen(Path, ref trashLen);
        if (trashLen < 100) trashLen = 16;
        trashLen = trashLen - 8;
        if (ret != 0) return ret;

        myconvert(HKey, LKey, password);
        hsignal = CreateSemaphore(0, 1, 1, "ex_sim");
        WaitForSingleObject(hsignal, INFINITE);
        temp_leave = address % trashLen;
        leave = trashLen - temp_leave;
        if (leave > nlen) leave = nlen;
        if (leave > 0)
        {
            for(n=0;n<leave / trashLen;n++)
            {
                ret = Y_Write(indata, address + n * trashLen, trashLen, password, Path, trashLen * n);
                if (ret != 0) { ReleaseSemaphore(hsignal, 1, 0); CloseHandle(hsignal); return sub_YWriteEx(indata, address, nlen,HKey, LKey, Path); }
            }
            if (leave - trashLen * n > 0)
            {
                ret = Y_Write(indata, address + n * trashLen, leave - n * trashLen, password, Path, trashLen * n);
                if (ret != 0) { ReleaseSemaphore(hsignal, 1, 0); CloseHandle(hsignal); return sub_YWriteEx(indata, address, nlen, HKey, LKey, Path); }
            }
        }
        nlen = nlen - leave ; address = address + leave;
        if (nlen > 0)
        {

            for(n=0;n<nlen/trashLen;n++)
            {
                ret = Y_Write(indata, address + n * trashLen, trashLen, password, Path, leave + trashLen * n);
                if (ret != 0) { ReleaseSemaphore(hsignal, 1, 0); CloseHandle(hsignal); return sub_YWriteEx(indata, address, nlen, HKey, LKey, Path); }
            }
            if (nlen - trashLen * n > 0)
            {
                ret = Y_Write(indata, address + n * trashLen, nlen - n * trashLen, password, Path, leave + trashLen * n);
                if (ret != 0) { ReleaseSemaphore(hsignal, 1, 0); CloseHandle(hsignal); return sub_YWriteEx(indata, address, nlen, HKey, LKey, Path); }
            }
        }
        ReleaseSemaphore(hsignal, 1, 0);
        CloseHandle(hsignal);
        return ret;
    }

    public int YReadEx(byte [] OutData, short address , short nlen , string HKey, string LKey , string Path)
    {
        int ret=0;
        IntPtr hsignal;
        byte [] password=new byte[8];
        int n, trashLen = 0;

        if ((address + nlen - 1 > MAX_LEN) || (address < 0))return (-81);

        ret = GetTrashBufLen(Path, ref trashLen);
        if (trashLen < 100) trashLen = 16;
        if (ret != 0) return ret;


        myconvert(HKey, LKey, password);
        hsignal = CreateSemaphore(0, 1, 1, "ex_sim");
        WaitForSingleObject(hsignal, INFINITE);
        for(n=0;n<nlen/trashLen;n++)
        {
            ret = Y_Read(OutData, address + n * trashLen, trashLen, password, Path, n * trashLen);
            if (ret != 0) { ReleaseSemaphore(hsignal, 1, 0); CloseHandle(hsignal); return sub_YReadEx(OutData, address, nlen, HKey, LKey, Path); }
        }
        if (nlen - trashLen * n > 0)
        {
            ret = Y_Read(OutData, address + n * trashLen, nlen - trashLen * n, password, Path, trashLen * n);
            if (ret != 0) { ReleaseSemaphore(hsignal, 1, 0); CloseHandle(hsignal); return sub_YReadEx(OutData, address, nlen, HKey, LKey, Path); }
        }
        ReleaseSemaphore(hsignal, 1, 0);
        CloseHandle(hsignal);
        return ret;
    }

    public int FindPort_2(int start, int in_data , int verf_data , ref string OutPath )
    {
        int ret;
        IntPtr hsignal;
        hsignal = CreateSemaphore(0, 1, 1, "ex_sim");
        WaitForSingleObject(hsignal, INFINITE);
        ret = NT_FindPort_2(start, in_data, verf_data, ref OutPath);
        ReleaseSemaphore(hsignal, 1, 0);
        CloseHandle(hsignal);
        return ret;
    }

    public int FindPort(int start, ref string OutPath)
    {
        int ret;
        IntPtr hsignal;
        hsignal = CreateSemaphore(0, 1, 1, "ex_sim");
        WaitForSingleObject(hsignal, INFINITE);
        ret = NT_FindPort(start,ref  OutPath);
        ReleaseSemaphore(hsignal, 1, 0);
        CloseHandle(hsignal);
        return ret;
    }


    public int sWrite_2(int out_data , string Path)
    {
        int ret;
        IntPtr hsignal;
        hsignal = CreateSemaphore(0, 1, 1, "ex_sim");
        WaitForSingleObject(hsignal, INFINITE);
        ret = WriteDword_2(out_data, Path);
        ReleaseSemaphore(hsignal, 1, 0);
        CloseHandle(hsignal);
        return ret;
    }
    private string AddZero(string InKey)
    {
        int nlen;
        int n;
        nlen =InKey.Length;
        for(n=nlen;n<=7;n++)
        {
            InKey = "0" + InKey;
        }
        return  InKey;
    }

    private void myconvert(string HKey, string LKey, byte [] out_data)
    {
        HKey = AddZero(HKey);
        LKey = AddZero(LKey);
        int n;
        for(n=0;n<=3;n++)
        {
            out_data[n] = (byte)HexToInt(HKey.Substring(  n * 2, 2));
        }
        for(n=0;n<=3;n++)
        {
            out_data[n + 4] = (byte)HexToInt(LKey.Substring( n * 2, 2));
        }
    }
    public int YRead(ref byte indata, int address, string HKey, string LKey, string Path)
    {
        int ret;
        IntPtr hsignal;
        byte []ary1=new byte[8];

        if ((address > 495) || (address < 0))return  -81;
        myconvert(HKey, LKey, ary1);
        hsignal = CreateSemaphore(0, 1, 1, "ex_sim");
        WaitForSingleObject(hsignal, INFINITE);
        ret = sub_YRead(ref indata, address, ary1, Path);
        ReleaseSemaphore(hsignal, 1, 0);
        CloseHandle(hsignal);
        return ret;
    }
    private int sub_YRead(ref byte OutData , int address, byte [] password, string Path)
    {
        int n;
        byte []array_in=new byte[25];
        byte []array_out=new byte[25];
        IntPtr hUsbDevice=IntPtr.Zero;
        byte opcode;
        if ((address > 495) || (address < 0))return -81;
        opcode = 128;
        if (address > 255)
        {
            opcode = 160;
            address = address - 256;
        }

        if (OpenMydivece(ref hUsbDevice, Path) != 0) return -92;
        array_in[1] = 16;
        array_in[2] = opcode;
        array_in[3] = (byte)address;
        array_in[4] = (byte)address;
        for(n=0;n<8;n++)
        {
            array_in[5 + n] = password[n];
        }
        if (!SetFeature(hUsbDevice, array_in, 13))
        {
            CloseHandle(hUsbDevice) ; return -93;
        }
        if (!GetFeature(hUsbDevice, array_out, 2))
        {
            CloseHandle(hUsbDevice) ; return -94;
        }
        CloseHandle(hUsbDevice);
        if (array_out[0] != 83)
        {
            return -83;
        }
        OutData = array_out[1];
        return 0;
    }

    public int YWrite(byte indata, int address, string HKey, string LKey, string Path)
    {
        int ret;
        IntPtr hsignal;
        byte [] ary1=new byte[8];

        if ((address > 495) || (address < 0)) return  -81;
        myconvert(HKey, LKey, ary1);
        hsignal = CreateSemaphore(0, 1, 1, "ex_sim");
        WaitForSingleObject(hsignal, INFINITE);
        ret = sub_YWrite(indata, address, ary1, Path);
        ReleaseSemaphore(hsignal, 1, 0);
        CloseHandle(hsignal);
        return ret;
    }
    private int sub_YWrite(byte indata, int address, byte [] password, string Path)
    {
        int n;
        byte []array_in=new byte[25];
        byte []array_out=new byte[25];
        IntPtr hUsbDevice=IntPtr.Zero;
        byte opcode ;
        if ((address > 511) || (address < 0)) return -81;
        opcode = 64;
        if (address > 255)
        {
            opcode = 96;
            address = address - 256;
        }

        if (OpenMydivece(ref hUsbDevice, Path) != 0) return -92;
        array_in[1] = 17;
        array_in[2] = opcode;
        array_in[3] = (byte)address;
        array_in[4] = indata;
        for(n=0;n<8;n++)
        {
            array_in[5 + n] = password[n];
        }
        if (!SetFeature(hUsbDevice, array_in, 13) )
        {
            CloseHandle(hUsbDevice) ; return -93;
        }
        if (!GetFeature(hUsbDevice, array_out, 2))
        {
            CloseHandle(hUsbDevice) ; return -94;
        }
        CloseHandle(hUsbDevice);
        if (array_out[1] != 1)
        {
            return -82;
        }
        return 0;
    }
    public int SetReadPassword(string W_HKey , string W_LKey, string new_HKey, string new_LKey, string Path)
    {
        int ret;
        IntPtr hsignal;
        byte [] ary1=new byte[8];
        byte [] ary2=new byte[8];
        short address;
        myconvert(W_HKey, W_LKey, ary1);
        myconvert(new_HKey, new_LKey, ary2);
        address = 496;
        hsignal = CreateSemaphore(0, 1, 1, "ex_sim");
        WaitForSingleObject(hsignal, INFINITE);
        ret = Y_Write(ary2, address, 8, ary1, Path, 0);
        ReleaseSemaphore(hsignal, 1, 0);
        CloseHandle(hsignal);
        return ret;
    }


    public int SetWritePassword(string W_HKey, string W_LKey, string new_HKey, string new_LKey, string Path)
    {
        int ret;
        IntPtr hsignal;
        byte [] ary1=new byte[8];
        byte [] ary2=new byte[8];
        short address;
        myconvert(W_HKey, W_LKey, ary1);
        myconvert(new_HKey, new_LKey, ary2);
        address = 504;
        hsignal = CreateSemaphore(0, 1, 1, "ex_sim");
        WaitForSingleObject(hsignal, INFINITE);
        ret = Y_Write(ary2, address, 8, ary1, Path, 0);
        ReleaseSemaphore(hsignal, 1, 0);
        CloseHandle(hsignal);
        return ret;
    }

    public int YWriteString(string InString, int address, string HKey, string LKey, string Path)
    {
        int ret=0;
        byte [] ary1=new byte[8];
        IntPtr hsignal;
        int n, trashLen = 0;
        int outlen ;
        int total_len;
        int temp_leave ;
        int leave;
        byte [] b;
        if ((address < 0)) return -81;

        ret = GetTrashBufLen(Path, ref trashLen);
        if (trashLen < 100) trashLen = 16;
        trashLen = trashLen - 8;
        if (ret != 0) return ret;

        myconvert(HKey, LKey, ary1);

        outlen = lstrlenA(InString); //注意，这里不写入结束字符串，与原来的兼容，也可以写入结束字符串，与原来的不兼容，写入长度会增加1
        b=new byte[outlen];
        CopyStringToByte(b, InString, outlen);

        total_len = address + outlen;
        if (total_len > MAX_LEN)return -47;
        hsignal = CreateSemaphore(0, 1, 1, "ex_sim");
        WaitForSingleObject(hsignal, INFINITE);
        temp_leave = address % trashLen;
        leave = trashLen - temp_leave;
        if (leave > outlen)leave = outlen;

        if (leave > 0)
        {
            for(n=0;n<(leave / trashLen);n++)
            {
                ret = Y_Write(b, address + n * trashLen, trashLen, ary1, Path, n * trashLen);
                if (ret != 0) { ReleaseSemaphore(hsignal, 1, 0); CloseHandle(hsignal); return sub_YWrite_new((InString), address, HKey, LKey, Path); }
            }
            if (leave - trashLen * n > 0)
            {
                ret = Y_Write(b, address + n * trashLen, leave - n * trashLen, ary1, Path, trashLen * n);
                if (ret != 0) { ReleaseSemaphore(hsignal, 1, 0); CloseHandle(hsignal); return sub_YWrite_new((InString), address, HKey, LKey, Path); }
            }
        }
        outlen = outlen - leave;
        address = address + leave;
        if (outlen > 0)
        {
            for(n=0;n<(outlen / trashLen);n++)
            {
                ret = Y_Write(b, address + n * trashLen, trashLen, ary1, Path, leave + n * trashLen);
                if (ret != 0){ ReleaseSemaphore(hsignal, 1, 0) ; CloseHandle(hsignal) ; return ret;}
            }
            if (outlen - trashLen * n > 0)
            {
                ret = Y_Write(b, address + n * trashLen, outlen - n * trashLen, ary1, Path, leave + trashLen * n);
                if (ret != 0){ ReleaseSemaphore(hsignal, 1, 0) ; CloseHandle(hsignal) ; return ret;}
            }
        }
        ReleaseSemaphore(hsignal, 1, 0);
        CloseHandle(hsignal);
        return ret;
    }

    public int YReadString(ref string  OutString, int address, int nlen, string HKey, string LKey,  string Path)
    {
        int ret=0;
        byte [] ary1=new byte[8];
        IntPtr hsignal;
        int n, trashLen = 0;
        int total_len ;
        byte [] outb;
        StringBuilder temp_OutString ;
        outb=new byte[nlen];
        myconvert(HKey, LKey, ary1);
        if (address < 0) return -81;

        ret = GetTrashBufLen(Path, ref trashLen);
        if (trashLen < 100) trashLen = 16;
        if (ret != 0) return ret;

        total_len = address + nlen;
        if (total_len > MAX_LEN) return -47;
        hsignal = CreateSemaphore(0, 1, 1, "ex_sim");
        WaitForSingleObject(hsignal, INFINITE);
        for(n=0;n<(nlen /trashLen);n++)
        {
            ret = Y_Read(outb, address + n * trashLen, trashLen, ary1, Path, n * trashLen);
            if (ret != 0) { ReleaseSemaphore(hsignal, 1, 0); CloseHandle(hsignal); return sub_YRead_new(ref OutString, address, nlen, HKey, LKey, Path); }
        }
        if (nlen - trashLen * n > 0)
        {
            ret = Y_Read(outb, address + n * trashLen, nlen - trashLen * n, ary1, Path, trashLen * n);
            if (ret != 0) { ReleaseSemaphore(hsignal, 1, 0); CloseHandle(hsignal); return sub_YRead_new(ref OutString, address, nlen, HKey, LKey, Path); }
        }
        ReleaseSemaphore(hsignal, 1, 0);
        CloseHandle(hsignal);
        temp_OutString = new StringBuilder("", nlen);
        //初始化数据为0，注意，这步一定是需要的
        for (n = 0; n < nlen; n++)
        {
            temp_OutString.Append(0);
        }
        CopyByteToString(temp_OutString, outb, nlen);
        OutString = temp_OutString.ToString();
        return ret;
    }

    public int SetCal_2(string Key, string Path)
    {
        int ret;
        IntPtr hsignal;
        byte [] KeyBuf=new byte[16];
        byte [] inb=new byte[8];
        HexStringToByteArray(Key, ref KeyBuf);
        hsignal = CreateSemaphore(0, 1, 1, "ex_sim");
        WaitForSingleObject(hsignal, INFINITE);
        ret = NT_SetCal_2(KeyBuf, 0, Path, 8);
        if (ret != 0) goto error1;
        ret = NT_SetCal_2(KeyBuf, 1, Path, 0);
    error1:
        ReleaseSemaphore(hsignal, 1, 0);
        CloseHandle(hsignal);
        return ret;
    }

    public int Cal(byte [] InBuf, byte [] outbuf, string Path)
    {
        int ret;
        IntPtr hsignal;
        hsignal = CreateSemaphore(0, 1, 1, "ex_sim");
        WaitForSingleObject(hsignal, INFINITE);
        ret = NT_Cal(InBuf, outbuf, Path, 0);
        ReleaseSemaphore(hsignal, 1, 0);
        CloseHandle(hsignal);
        return ret;
    }

    public int EncString(string InString, ref string OutString, string Path)
    {
        IntPtr hsignal;
        byte[] b;
        byte[] outb;
        int n;
        int nlen, temp_len;
        int ret = 0;

        nlen = lstrlenA(InString) + 1;
        temp_len = nlen;
        if (nlen < 8)
        {
            nlen = 8;
        }


        b = new byte[nlen];
        outb = new byte[nlen];

        CopyStringToByte(b, InString, temp_len);

        b.CopyTo(outb, 0);

        hsignal = CreateSemaphore(0, 1, 1, "ex_sim");
        WaitForSingleObject(hsignal, INFINITE);
        for(n=0;n<=(nlen-8);n=n+8)
        {
            ret = NT_Cal(b, outb, Path, n);
            if (ret != 0) break;
        }
        ReleaseSemaphore(hsignal, 1, 0);
        CloseHandle(hsignal);
        OutString = "";
        for(n=0;n<nlen;n++)
        {
            OutString = OutString + outb[n].ToString("X2");
        }
        return ret;

    }
    public int sWriteEx(int in_data , ref int out_data , string Path)
    {
        int ret;
        IntPtr hsignal;
        hsignal = CreateSemaphore(0, 1, 1, "ex_sim");
        WaitForSingleObject(hsignal, INFINITE);
        ret = WriteDword(in_data, Path);
        if (ret != 0) goto error1;
        ret = ReadDword(ref out_data, Path);
error1:
        ReleaseSemaphore(hsignal, 1, 0);
        CloseHandle(hsignal);
        return ret;
    }

    public int sWrite_2Ex(int in_data , ref int out_data, string Path)
    {
        int ret;
        IntPtr hsignal;
        hsignal = CreateSemaphore(0, 1, 1, "ex_sim");
        WaitForSingleObject(hsignal, INFINITE);
        ret = WriteDword_2(in_data, Path);
        if (ret != 0) goto error1;
        ret = ReadDword(ref out_data, Path);
error1:
        ReleaseSemaphore(hsignal, 1, 0);
        CloseHandle(hsignal);
        return ret;
    }
    public int ReSet( string Path)
    {
        int ret;
        IntPtr hsignal;
        hsignal = CreateSemaphore(0, 1, 1, "ex_sim");
        WaitForSingleObject(hsignal, INFINITE);
        ret = NT_ReSet(Path);
        ReleaseSemaphore(hsignal, 1, 0);
        CloseHandle(hsignal);
        return ret;
    }
    private int NT_ReSet( string Path)
    {
        byte []array_in=new byte[25];
        byte []array_out=new byte[25];
        IntPtr hUsbDevice=IntPtr.Zero;
        if (OpenMydivece(ref hUsbDevice, Path) != 0) return -92;
        array_in[1] = 32;
        if (!SetFeature(hUsbDevice, array_in, 2))
        {
            CloseHandle(hUsbDevice) ; return -93;
        }
        if (!GetFeature(hUsbDevice, array_out, 2))
        {
            CloseHandle(hUsbDevice) ; return -93;
        }
        CloseHandle(hUsbDevice);
        if (array_out[0] != 0)
        {
            return -82;
        }
        return 0;
    }

    public int SetCal_New(string Key, string Path)
    {
        int ret;
        IntPtr hsignal;
        byte[] KeyBuf = new byte[16];
        byte[] inb = new byte[8];
        HexStringToByteArray(Key, ref KeyBuf);
        hsignal = CreateSemaphore(0, 1, 1, "ex_sim");
        WaitForSingleObject(hsignal, INFINITE);
        ret = NT_SetCal_New(KeyBuf, 0, Path, 8);
        if (ret != 0) goto error1;
        ret = NT_SetCal_New(KeyBuf, 1, Path, 0);
    error1:
        ReleaseSemaphore(hsignal, 1, 0);
        CloseHandle(hsignal);
        return ret;
    }

    public int Cal_New(byte[] InBuf, byte[] outbuf, string Path)
    {
        int ret;
        IntPtr hsignal;
        hsignal = CreateSemaphore(0, 1, 1, "ex_sim");
        WaitForSingleObject(hsignal, INFINITE);
        ret = NT_Cal_New(InBuf, outbuf, Path, 0);
        ReleaseSemaphore(hsignal, 1, 0);
        CloseHandle(hsignal);
        return ret;
    }

    public int EncString_New(string InString, ref string OutString, string Path)
    {
        IntPtr hsignal;
        byte[] b;
        byte[] outb;
        int n;
        int nlen, temp_len;
        int ret = 0;

        nlen = lstrlenA(InString) + 1;
        temp_len = nlen;
        if (nlen < 8)
        {
            nlen = 8;
        }


        b = new byte[nlen];
        outb = new byte[nlen];

        CopyStringToByte(b, InString, temp_len);

        b.CopyTo(outb, 0);

        hsignal = CreateSemaphore(0, 1, 1, "ex_sim");
        WaitForSingleObject(hsignal, INFINITE);
        for (n = 0; n <= (nlen - 8); n = n + 8)
        {
            ret = NT_Cal_New(b, outb, Path, n);
            if (ret != 0) break;
        }
        ReleaseSemaphore(hsignal, 1, 0);
        CloseHandle(hsignal);
        OutString = "";
        for (n = 0; n < nlen; n++)
        {
            OutString = OutString + outb[n].ToString("X2");
        }
        return ret;

    }

        public int NT_GetVersionEx(ref short Version, string Path)
        {
            int ret;
            IntPtr hsignal;
            hsignal = CreateSemaphore(0, 1, 1, "ex_sim");
            WaitForSingleObject(hsignal, INFINITE);
            ret = F_GetVersionEx(ref Version, Path);
            ReleaseSemaphore(hsignal, 1, 0);
            CloseHandle(hsignal);
            return ret;
        }

        private int NT_Cal_New(byte[] InBuf, byte[] outbuf, string Path, int pos)
        {
            int n;
            byte[] array_in = new byte[25];
            byte[] array_out = new byte[25];
            IntPtr hUsbDevice=IntPtr.Zero;
            if (OpenMydivece(ref hUsbDevice, Path) != 0) return -92;
            array_in[1] = 12;
            for (n = 2; n <= 9; n++)
            {
                array_in[n] = InBuf[n - 2 + pos];
            }
            if (!SetFeature(hUsbDevice, array_in, 9)) { CloseHandle(hUsbDevice); return -93; }
            if (!GetFeature(hUsbDevice, array_out, 9)) { CloseHandle(hUsbDevice); return -93; }
            CloseHandle(hUsbDevice);
            for (n = 0; n < 8; n++)
            {
                outbuf[n + pos] = array_out[n];
            }
            if (array_out[8] != 0x55)
            {
                return -20;
            }
            return 0;
        }

        private int NT_SetCal_New(byte[] indata, byte IsHi, string Path, short pos)
        {

            int n;
            byte[] array_in = new byte[25];
            byte[] array_out = new byte[25];
            IntPtr hUsbDevice=IntPtr.Zero;
            if (OpenMydivece(ref hUsbDevice, Path) != 0) return -92;
            array_in[1] = 13;
            array_in[2] = IsHi;
            for (n = 0; n < 8; n++)
            {
                array_in[3 + n] = indata[n + pos];
            }
            if (!SetFeature(hUsbDevice, array_in, 11)) { CloseHandle(hUsbDevice); return -93; }
            if (!GetFeature(hUsbDevice, array_out, 2)) { CloseHandle(hUsbDevice); return -94; }
            CloseHandle(hUsbDevice);
            if (array_out[0] != 0)
            {
                return -82;
            }

            return 0;
        }
        private int F_GetVersionEx(ref short Version, string Path)
        {
            byte[] array_in = new byte[25];
            byte[] array_out = new byte[25];
            IntPtr hUsbDevice=IntPtr.Zero;
            if (OpenMydivece(ref hUsbDevice, Path) != 0) return -92;
            array_in[1] = 5;
            if (!SetFeature(hUsbDevice, array_in, 1)) { CloseHandle(hUsbDevice); return -93; }
            if (!GetFeature(hUsbDevice, array_out, 1)) { CloseHandle(hUsbDevice); return -93; }
            CloseHandle(hUsbDevice);
            Version = array_out[0];
            return 0;
        }


        int sub_YRead_new(ref string OutString, int Address, int nlen, string HKey, string LKey, string Path)
        {
            int n, ret = 0;
            byte[] outb;
            StringBuilder temp_OutString;
            outb = new byte[nlen];
            for (n = 0; n < nlen; n++)
            {
                ret = YRead(ref outb[n], Address + n, HKey, LKey, Path);
                if (ret != 0) return ret;
            }
            temp_OutString = new StringBuilder("", nlen);
            //初始化数据为0，注意，这步一定是需要的
            for (n = 0; n < nlen; n++)
            {
                temp_OutString.Append(0);
            }
            CopyByteToString(temp_OutString, outb, nlen);
            OutString = temp_OutString.ToString();
            return ret;
        }

        int sub_YWrite_new(string InString, int Address, string HKey, string LKey, string Path)
        {
            int n, ret = 0;
            byte[] b;
            int outlen = lstrlenA(InString); //注意，这里不写入结束字符串，与原来的兼容，也可以写入结束字符串，与原来的不兼容，写入长度会增加1
            b = new byte[outlen];
            CopyStringToByte(b, InString, outlen);
            for (n = 0; n < outlen; n++)
            {
                ret = YWrite(b[n], Address + n, HKey, LKey, Path);
                if (ret != 0) return ret;
            }
            return ret;
        }

        int sub_YReadEx(byte [] OutData, int Address, int nlen, string HKey, string LKey, string Path)
        {
            int n, ret = 0;
            for (n = 0; n < nlen; n++)
            {
                ret = YRead(ref OutData[n], Address + n, HKey, LKey, Path);
                if (ret != 0) return ret;
            }
            return ret;
        }

        int sub_YWriteEx(byte[] indata, int Address,int len, string HKey, string LKey, string Path)
        {
            int n, ret = 0;
            for (n = 0; n < len; n++)
            {
                ret = YWrite(indata[n], Address + n, HKey, LKey, Path);
                if (ret != 0) return ret;
            }
            return ret;
        }

        public int SetHidOnly(bool IsHidOnly, string Path)
        {
            int ret;
            IntPtr hsignal;
            hsignal = CreateSemaphore(0, 1, 1, "ex_sim");
            WaitForSingleObject(hsignal, INFINITE);
            ret = NT_SetHidOnly(IsHidOnly, Path);
            ReleaseSemaphore(hsignal, 1, 0);
            CloseHandle(hsignal);
            return ret;
        }
        private int NT_SetHidOnly(bool IsHidOnly, string Path)
        {
            byte[] array_in = new byte[25];
            byte[] array_out = new byte[25];
            IntPtr hUsbDevice=IntPtr.Zero;
            if (OpenMydivece(ref hUsbDevice, Path) != 0) return -92;
            array_in[1] = 0x55;
            if (IsHidOnly) array_in[2] = 0; else array_in[2] = 0xff;
            if (!SetFeature(hUsbDevice, array_in, 3))
            {
                CloseHandle(hUsbDevice); return -93;
            }
            if (!GetFeature(hUsbDevice, array_out, 1))
            {
                CloseHandle(hUsbDevice); return -93;
            }
            CloseHandle(hUsbDevice);
            if (array_out[0] != 0)
            {
                return -82;
            }
            return 0;
        }

        public int SetUReadOnly(string Path)
        {
            int ret;
            IntPtr hsignal;
            hsignal = CreateSemaphore(0, 1, 1, "ex_sim");
            WaitForSingleObject(hsignal, INFINITE);
            ret = NT_SetUReadOnly(Path);
            ReleaseSemaphore(hsignal, 1, 0);
            CloseHandle(hsignal);
            return ret;
        }
        private int NT_SetUReadOnly(string Path)
        {
            byte[] array_in = new byte[25];
            byte[] array_out = new byte[25];
            IntPtr hUsbDevice=IntPtr.Zero;
            if (OpenMydivece(ref hUsbDevice, Path) != 0) return -92;
            array_in[1] = 0x56;
            if (!SetFeature(hUsbDevice, array_in, 3))
            {
                CloseHandle(hUsbDevice); return -93;
            }
            if (!GetFeature(hUsbDevice, array_out, 1))
            {
                CloseHandle(hUsbDevice); return -93;
            }
            CloseHandle(hUsbDevice);
            if (array_out[0] != 0)
            {
                return -82;
            }
            return 0;
        }

        private int sub_GetTrashBufLen(IntPtr hDevice, ref int out_len)
        {

            IntPtr Ppd = System.IntPtr.Zero;
            HIDP_CAPS Caps = new HIDP_CAPS();

            if (!HidD_GetPreparsedData(hDevice, ref Ppd)) return -93;

            if (HidP_GetCaps(Ppd, ref Caps) <= 0)
            {
                HidD_FreePreparsedData(Ppd);
                return -93;
            }
            HidD_FreePreparsedData(Ppd);
            out_len = Caps.FeatureReportByteLength - 5;
            return 0;

        }
        private int GetTrashBufLen(string Path, ref int out_len)
        {

            IntPtr hUsbDevice=IntPtr.Zero;
            if (OpenMydivece(ref hUsbDevice, Path) != 0) return -92;
            int ret = sub_GetTrashBufLen(hUsbDevice, ref out_len);
            CloseHandle(hUsbDevice);
            return ret;

        }
        private int NT_Set_SM2_KeyPair(byte[] PriKey, byte[] PubKeyX, byte[] PubKeyY, byte[] sm2_UerName, string Path)
        {

            byte[] array_in = new byte[256];
            byte[] array_out = new byte[25];
            int n = 0; IntPtr hUsbDevice=IntPtr.Zero;

            if (OpenMydivece(ref hUsbDevice, Path) != 0) return -92;
            array_in[1] = 0x32;
            for (n = 0; n < ECC_MAXLEN; n++)
            {
                array_in[2 + n + ECC_MAXLEN * 0] = PriKey[n];
                array_in[2 + n + ECC_MAXLEN * 1] = PubKeyX[n];
                array_in[2 + n + ECC_MAXLEN * 2] = PubKeyY[n];
            }
            for (n = 0; n < SM2_USENAME_LEN; n++)
            {
                array_in[2 + n + ECC_MAXLEN * 3] = sm2_UerName[n];
            }

            if (!SetFeature(hUsbDevice, array_in, ECC_MAXLEN * 3 + SM2_USENAME_LEN + 2)) { CloseHandle(hUsbDevice); return -93; }
            if (!GetFeature(hUsbDevice, array_out, 2)) { CloseHandle(hUsbDevice); return -94; }
            CloseHandle(hUsbDevice);
            if (array_out[0] != 0x20) return USBStatusFail;

            return 0;
        }
        private int NT_GenKeyPair(byte[] PriKey, byte[] PubKey, string Path)
        {

            byte[] array_in = new byte[256];
            byte[] array_out = new byte[256];
            int n = 0; IntPtr hUsbDevice=IntPtr.Zero;
            array_out[0] = 0xfb;

            if (OpenMydivece(ref hUsbDevice, Path) != 0) return -92;
            array_in[1] = GEN_KEYPAIR;
            if (!SetFeature(hUsbDevice, array_in, 2)) { CloseHandle(hUsbDevice); return -93; }
            if (!GetFeature(hUsbDevice, array_out, ECC_MAXLEN * 3 + 2)) { CloseHandle(hUsbDevice); return -94; }
            CloseHandle(hUsbDevice);
            if (array_out[0] != 0x20)
            {

                return FAILEDGENKEYPAIR;//表示读取失败；

            }
            for (n = 0; n < ECC_MAXLEN; n++)
            {
                PriKey[n] = array_out[1 + ECC_MAXLEN * 0 + n];
            }
            for (n = 0; n < (ECC_MAXLEN * 2 + 1); n++)
            {
                PubKey[n] = array_out[1 + ECC_MAXLEN * 1 + n];
            }
            return 0;
        }

        private int NT_GetChipID(byte[] OutChipID, string Path)
        {
            int[] t = new int[8]; int n;
            byte[] array_in = new byte[25];
            byte[] array_out = new byte[25];
            IntPtr hUsbDevice=IntPtr.Zero;
            if (OpenMydivece(ref hUsbDevice, Path) != 0) return -92;
            array_in[1] = GET_CHIPID;
            if (!SetFeature(hUsbDevice, array_in, 1)) { CloseHandle(hUsbDevice); return -93; }
            if (!GetFeature(hUsbDevice, array_out, 17)) { CloseHandle(hUsbDevice); return -93; }
            CloseHandle(hUsbDevice);
            if (array_out[0] != 0x20) return USBStatusFail;
            for (n = 0; n < 16; n++)
            {
                OutChipID[n] = array_out[1 + n];
            }

            return 0;
        }


        private int NT_Get_SM2_PubKey(byte[] KGx, byte[] KGy, byte[] sm2_UerName, string Path)
        {

            byte[] array_in = new byte[256];
            byte[] array_out = new byte[256];
            int n = 0; IntPtr hUsbDevice=IntPtr.Zero;

            if (OpenMydivece(ref hUsbDevice, Path) != 0) return -92;
            array_in[1] = 0x33;
            if (!SetFeature(hUsbDevice, array_in, 2)) { CloseHandle(hUsbDevice); return -93; }
            if (!GetFeature(hUsbDevice, array_out, ECC_MAXLEN * 2 + SM2_USENAME_LEN + 2)) { CloseHandle(hUsbDevice); return -94; }
            CloseHandle(hUsbDevice);
            if (array_out[0] != 0x20) return USBStatusFail;

            for (n = 0; n < ECC_MAXLEN; n++)
            {
                KGx[n] = array_out[1 + ECC_MAXLEN * 0 + n];
                KGy[n] = array_out[1 + ECC_MAXLEN * 1 + n];
            }
            for (n = 0; n < SM2_USENAME_LEN; n++)
            {
                sm2_UerName[n] = array_out[1 + ECC_MAXLEN * 2 + n];
            }

            return 0;
        }

        private int NT_Set_Pin(string old_pin, string new_pin, string Path)
        {

            byte[] array_in = new byte[256];
            byte[] array_out = new byte[256];
            int n = 0; IntPtr hUsbDevice=IntPtr.Zero;

            if (OpenMydivece(ref hUsbDevice, Path) != 0) return -92;
            array_in[1] = SET_PIN;
            byte[] b_oldpin = new byte[PIN_LEN];
            CopyStringToByte(b_oldpin, old_pin, PIN_LEN);
            byte[] b_newpin = new byte[PIN_LEN];
            CopyStringToByte(b_newpin, new_pin, PIN_LEN);
            for (n = 0; n < PIN_LEN; n++)
            {
                array_in[2 + PIN_LEN * 0 + n] = b_oldpin[n];
                array_in[2 + PIN_LEN * 1 + n] = b_newpin[n];
            }

            if (!SetFeature(hUsbDevice, array_in, PIN_LEN * 2 + 2)) { CloseHandle(hUsbDevice); return -93; }
            if (!GetFeature(hUsbDevice, array_out, 2)) { CloseHandle(hUsbDevice); return -94; }
            CloseHandle(hUsbDevice);
            if (array_out[0] != 0x20) return USBStatusFail;
            if (array_out[1] != 0x20) return FAILPINPWD;
            return 0;
        }


        private int NT_SM2_Enc(byte[] inbuf, byte[] outbuf, byte inlen, string Path)
        {

            byte[] array_in = new byte[256];
            byte[] array_out = new byte[256];
            int n = 0; IntPtr hUsbDevice=IntPtr.Zero;

            if (OpenMydivece(ref hUsbDevice, Path) != 0) return -92;
            array_in[1] = MYENC;
            array_in[2] = inlen;
            for (n = 0; n < inlen; n++)
            {
                array_in[3 + n] = inbuf[n];
            }
            if (!SetFeature(hUsbDevice, array_in, inlen + 1 + 2)) { CloseHandle(hUsbDevice); return -93; }
            if (!GetFeature(hUsbDevice, array_out, inlen + SM2_ADDBYTE + 3)) { CloseHandle(hUsbDevice); return -94; }
            CloseHandle(hUsbDevice);
            if (array_out[0] != 0x20) return USBStatusFail;
            if (array_out[1] == 0) return FAILENC;

            for (n = 0; n < (inlen + SM2_ADDBYTE); n++)
            {
                outbuf[n] = array_out[2 + n];
            }

            return 0;
        }

        private int NT_SM2_Dec(byte[] inbuf, byte[] outbuf, byte inlen, string pin, string Path)
        {

            byte[] array_in = new byte[256];
            byte[] array_out = new byte[256];
            int n = 0; IntPtr hUsbDevice=IntPtr.Zero;

            if (OpenMydivece(ref hUsbDevice, Path) != 0) return -92;
            array_in[1] = MYDEC;
            byte[] b_pin = new byte[PIN_LEN];
            CopyStringToByte(b_pin, pin, PIN_LEN);
            for (n = 0; n < PIN_LEN; n++)
            {
                array_in[2 + PIN_LEN * 0 + n] = b_pin[n];
            }
            array_in[2 + PIN_LEN] = inlen;
            for (n = 0; n < inlen; n++)
            {
                array_in[2 + PIN_LEN + 1 + n] = inbuf[n];
            }
            if (!SetFeature(hUsbDevice, array_in, inlen + 1 + 2 + PIN_LEN)) { CloseHandle(hUsbDevice); return -93; }
            if (!GetFeature(hUsbDevice, array_out, inlen - SM2_ADDBYTE + 4)) { CloseHandle(hUsbDevice); return -94; }
            CloseHandle(hUsbDevice);
            if (array_out[2] != 0x20) return FAILPINPWD;
            if (array_out[1] == 0) return FAILENC;
            if (array_out[0] != 0x20) return USBStatusFail;
            for (n = 0; n < (inlen - SM2_ADDBYTE); n++)
            {
                outbuf[n] = array_out[3 + n];
            }

            return 0;
        }

        private int NT_Sign(byte[] inbuf, byte[] outbuf, string pin, string Path)
        {

            byte[] array_in = new byte[256];
            byte[] array_out = new byte[256];
            int n = 0; IntPtr hUsbDevice=IntPtr.Zero;

            if (OpenMydivece(ref hUsbDevice, Path) != 0) return -92;
            array_in[1] = YTSIGN;
            byte[] b_pin = new byte[PIN_LEN];
            CopyStringToByte(b_pin, pin, PIN_LEN);
            for (n = 0; n < PIN_LEN; n++)
            {
                array_in[2 + PIN_LEN * 0 + n] = b_pin[n];
            }
            for (n = 0; n < 32; n++)
            {
                array_in[2 + PIN_LEN + n] = inbuf[n];
            }
            if (!SetFeature(hUsbDevice, array_in, 32 + 2 + PIN_LEN)) { CloseHandle(hUsbDevice); return -93; }
            if (!GetFeature(hUsbDevice, array_out, 64 + 3)) { CloseHandle(hUsbDevice); return -94; }
            CloseHandle(hUsbDevice);
            if (array_out[1] != 0x20) return FAILPINPWD;
            if (array_out[0] != 0x20) return USBStatusFail;
            for (n = 0; n < 64; n++)
            {
                outbuf[n] = array_out[2 + n];
            }

            return 0;
        }

        private int NT_Sign_2(byte[] inbuf, byte[] outbuf, string pin, string Path)
        {

            byte[] array_in = new byte[256];
            byte[] array_out = new byte[256];
            int n = 0; IntPtr hUsbDevice=IntPtr.Zero;

            if (OpenMydivece(ref hUsbDevice, Path) != 0) return -92;
            array_in[1] = YTSIGN_2;
            byte[] b_pin = new byte[PIN_LEN];
            CopyStringToByte(b_pin, pin, PIN_LEN);
            for (n = 0; n < PIN_LEN; n++)
            {
                array_in[2 + PIN_LEN * 0 + n] = b_pin[n];
            }
            for (n = 0; n < 32; n++)
            {
                array_in[2 + PIN_LEN + n] = inbuf[n];
            }
            if (!SetFeature(hUsbDevice, array_in, 32 + 2 + PIN_LEN)) { CloseHandle(hUsbDevice); return -93; }
            if (!GetFeature(hUsbDevice, array_out, 64 + 3)) { CloseHandle(hUsbDevice); return -94; }
            CloseHandle(hUsbDevice);
            if (array_out[1] != 0x20) return FAILPINPWD;
            if (array_out[0] != 0x20) return USBStatusFail;
            for (n = 0; n < 64; n++)
            {
                outbuf[n] = array_out[2 + n];
            }

            return 0;
        }


        private int NT_Verfiy(byte[] inbuf, byte[] InSignBuf, ref bool outbiao, string Path)
        {

            byte[] array_in = new byte[256];
            byte[] array_out = new byte[256];
            int n = 0; IntPtr hUsbDevice=IntPtr.Zero;

            if (OpenMydivece(ref hUsbDevice, Path) != 0) return -92;
            array_in[1] = YTVERIFY;
            for (n = 0; n < 32; n++)
            {
                array_in[2 + n] = inbuf[n];
            }
            for (n = 0; n < 64; n++)
            {
                array_in[2 + 32 + n] = InSignBuf[n];
            }
            if (!SetFeature(hUsbDevice, array_in, 32 + 2 + 64)) { CloseHandle(hUsbDevice); return -93; }
            if (!GetFeature(hUsbDevice, array_out, 3)) { CloseHandle(hUsbDevice); return -94; }
            CloseHandle(hUsbDevice);
            outbiao = (array_out[1] != 0);
            if (array_out[0] != 0x20) return USBStatusFail;

            return 0;
        }
        private string ByteArrayToHexString(byte[] in_data, int nlen)
        {
            string OutString = ""; int n;
            for (n = 0; n < nlen; n++)
            {
                OutString = OutString + in_data[n].ToString("X2");
            }
            return OutString;
        }

        public int YT_GenKeyPair(ref string PriKey, ref string PubKeyX, ref string PubKeyY, string InPath)
        {

            int ret, n; byte[] b_PriKey = new byte[ECC_MAXLEN], b_PubKey = new byte[ECC_MAXLEN * 2 + 1];//其中第一个字节是标志位，忽略
            IntPtr hsignal = CreateSemaphore(0, 1, 1, "ex_sim");
            WaitForSingleObject(hsignal, INFINITE);
            ret = NT_GenKeyPair(b_PriKey, b_PubKey, InPath);
            ReleaseSemaphore(hsignal, 1, 0);
            CloseHandle(hsignal);
            PriKey = ByteArrayToHexString(b_PriKey, ECC_MAXLEN);
            PubKeyX = ""; PubKeyY = "";
            for (n = 0; n < ECC_MAXLEN; n++)
            {
                PubKeyX = PubKeyX + b_PubKey[n + 1].ToString("X2");
                PubKeyY = PubKeyY + b_PubKey[n + 1 + ECC_MAXLEN].ToString("X2");

            }
            return ret;

        }

        public int Set_SM2_KeyPair(string PriKey, string PubKeyX, string PubKeyY, string SM2_UserName, string InPath)
        {

            int ret; byte[] b_PriKey = new byte[ECC_MAXLEN], b_PubKeyX = new byte[ECC_MAXLEN], b_PubKeyY = new byte[ECC_MAXLEN], b_SM2UserName = new byte[SM2_USENAME_LEN];
            HexStringToByteArray(PriKey, ref b_PriKey);
            HexStringToByteArray(PubKeyX, ref b_PubKeyX);
            HexStringToByteArray(PubKeyY, ref b_PubKeyY);
            CopyStringToByte(b_SM2UserName, SM2_UserName, SM2_USENAME_LEN);
            IntPtr hsignal = CreateSemaphore(0, 1, 1, "ex_sim");
            WaitForSingleObject(hsignal, INFINITE);
            ret = NT_Set_SM2_KeyPair(b_PriKey, b_PubKeyX, b_PubKeyY, b_SM2UserName, InPath);
            ReleaseSemaphore(hsignal, 1, 0);
            CloseHandle(hsignal);

            return ret;

        }

        public int Get_SM2_PubKey(ref string PubKeyX, ref string PubKeyY, ref string sm2UserName, string InPath)
        {

            int ret; byte[] b_PubKeyX = new byte[ECC_MAXLEN], b_PubKeyY = new byte[ECC_MAXLEN], b_sm2UserName = new byte[SM2_USENAME_LEN];
            IntPtr hsignal = CreateSemaphore(0, 1, 1, "ex_sim");
            WaitForSingleObject(hsignal, INFINITE);
            ret = NT_Get_SM2_PubKey(b_PubKeyX, b_PubKeyY, b_sm2UserName, InPath);
            ReleaseSemaphore(hsignal, 1, 0);
            CloseHandle(hsignal);
            PubKeyX = ByteArrayToHexString(b_PubKeyX, ECC_MAXLEN);
            PubKeyY = ByteArrayToHexString(b_PubKeyY, ECC_MAXLEN);
            StringBuilder c_str = new StringBuilder("", SM2_USENAME_LEN);
            CopyByteToString(c_str, b_sm2UserName, SM2_USENAME_LEN);
            sm2UserName = c_str.ToString();
            return ret;

        }

        public int GetChipID(ref string OutChipID, string InPath)
        {

            int ret; byte[] b_OutChipID = new byte[16];
            IntPtr hsignal = CreateSemaphore(0, 1, 1, "ex_sim");
            WaitForSingleObject(hsignal, INFINITE);
            ret = NT_GetChipID(b_OutChipID, InPath);
            ReleaseSemaphore(hsignal, 1, 0);
            CloseHandle(hsignal);
            OutChipID = ByteArrayToHexString(b_OutChipID, 16);
            return ret;

        }

        public int SM2_EncBuf(byte[] InBuf, byte[] OutBuf, int inlen, string InPath)
        {

            int ret = 0, n, temp_inlen, incount = 0, outcount = 0; byte[] temp_InBuf = new byte[MAX_ENCLEN+ SM2_ADDBYTE], temp_OutBuf = new byte[MAX_ENCLEN + SM2_ADDBYTE];
            IntPtr hsignal = CreateSemaphore(0, 1, 1, "ex_sim");
            WaitForSingleObject(hsignal, INFINITE);
            while (inlen > 0)
            {
                if (inlen > MAX_ENCLEN)
                    temp_inlen = MAX_ENCLEN;
                else
                    temp_inlen = inlen;
                for (n = 0; n < temp_inlen; n++)
                {
                    temp_InBuf[n] = InBuf[incount + n];
                }
                ret = NT_SM2_Enc(temp_InBuf, temp_OutBuf, (byte)temp_inlen, InPath);
                for (n = 0; n < (temp_inlen + SM2_ADDBYTE); n++)
                {
                    OutBuf[outcount + n] = temp_OutBuf[n];
                }
                if (ret != 0) goto err;
                inlen = inlen - MAX_ENCLEN;
                incount = incount + MAX_ENCLEN;
                outcount = outcount + MAX_DECLEN;
            }
        err:
            ReleaseSemaphore(hsignal, 1, 0);
            CloseHandle(hsignal);
            return ret;

        }

        public int SM2_DecBuf(byte[] InBuf, byte[] OutBuf, int inlen, string pin, string InPath)
        {

            int ret = 0, temp_inlen, n, incount = 0, outcount = 0; byte[] temp_InBuf = new byte[MAX_ENCLEN+ SM2_ADDBYTE], temp_OutBuf = new byte[MAX_ENCLEN + SM2_ADDBYTE];
            IntPtr hsignal = CreateSemaphore(0, 1, 1, "ex_sim");
            WaitForSingleObject(hsignal, INFINITE);
            while (inlen > 0)
            {
                if (inlen > MAX_DECLEN)
                    temp_inlen = MAX_DECLEN;
                else
                    temp_inlen = inlen;
                for (n = 0; n < temp_inlen; n++)
                {
                    temp_InBuf[n] = InBuf[incount + n];
                }
                ret = NT_SM2_Dec(InBuf, temp_OutBuf, (byte)temp_inlen, pin, InPath);
                for (n = 0; n < (temp_inlen - SM2_ADDBYTE); n++)
                {
                    OutBuf[outcount + n] = temp_OutBuf[n];
                }
                if (ret != 0) goto err;
                inlen = inlen - MAX_DECLEN;
                incount = incount + MAX_DECLEN;
                outcount = outcount + MAX_ENCLEN;
            }
        err:
            ReleaseSemaphore(hsignal, 1, 0);
            CloseHandle(hsignal);
            return ret;

        }

        public int SM2_EncString(string InString, ref string OutString, string InPath)
        {
            int n, incount = 0, outcount = 0; byte[] temp_InBuf = new byte[MAX_ENCLEN+ SM2_ADDBYTE], temp_OutBuf = new byte[MAX_ENCLEN + SM2_ADDBYTE];
            int inlen = lstrlenA(InString) + 1;
            int outlen = (int)Math.Ceiling((double)inlen / (MAX_ENCLEN)) * SM2_ADDBYTE + inlen;
            byte[] OutBuf = new byte[outlen];
            byte[] InBuf = new byte[inlen];
            CopyStringToByte(InBuf, InString, inlen);
            int ret = 0, temp_inlen;
            IntPtr hsignal = CreateSemaphore(0, 1, 1, "ex_sim");
            WaitForSingleObject(hsignal, INFINITE);
            while (inlen > 0)
            {
                if (inlen > MAX_ENCLEN)
                    temp_inlen = MAX_ENCLEN;
                else
                    temp_inlen = inlen;
                for (n = 0; n < temp_inlen; n++)
                {
                    temp_InBuf[n] = InBuf[incount + n];
                }
                ret = NT_SM2_Enc(temp_InBuf, temp_OutBuf, (byte)temp_inlen, InPath);
                for (n = 0; n < (temp_inlen + SM2_ADDBYTE); n++)
                {
                    OutBuf[outcount + n] = temp_OutBuf[n];
                }
                if (ret != 0) goto err;
                inlen = inlen - MAX_ENCLEN;
                incount = incount + MAX_ENCLEN;
                outcount = outcount + MAX_DECLEN;
            }
        err:
            OutString = ByteArrayToHexString(OutBuf, outlen);
            ReleaseSemaphore(hsignal, 1, 0);
            CloseHandle(hsignal);
            return ret;

        }

        public int SM2_DecString(string InString, ref string OutString, string pin, string InPath)
        {
            int n, incount = 0, outcount = 0; byte[] temp_InBuf = new byte[MAX_ENCLEN+ SM2_ADDBYTE], temp_OutBuf = new byte[MAX_ENCLEN + SM2_ADDBYTE];
            int inlen = lstrlenA(InString) / 2;
            int outlen = inlen - (int)Math.Ceiling((double)inlen / (MAX_DECLEN)) * SM2_ADDBYTE + 1;
            byte[] InBuf = new byte[inlen];
            byte[] OutBuf = new byte[outlen];
            int ret = 0, temp_inlen;
            HexStringToByteArray(InString, ref InBuf);
            IntPtr hsignal = CreateSemaphore(0, 1, 1, "ex_sim");
            WaitForSingleObject(hsignal, INFINITE);
            while (inlen > 0)
            {
                if (inlen > MAX_DECLEN)
                    temp_inlen = MAX_DECLEN;
                else
                    temp_inlen = inlen;
                for (n = 0; n < temp_inlen; n++)
                {
                    temp_InBuf[n] = InBuf[incount + n];
                }
                ret = NT_SM2_Dec(temp_InBuf, temp_OutBuf, (byte)temp_inlen, pin, InPath);
                for (n = 0; n < (temp_inlen - SM2_ADDBYTE); n++)
                {
                    OutBuf[outcount + n] = temp_OutBuf[n];
                }
                if (ret != 0) goto err;
                inlen = inlen - MAX_DECLEN;
                incount = incount + MAX_DECLEN;
                outcount = outcount + MAX_ENCLEN;
            }
        err:
            ReleaseSemaphore(hsignal, 1, 0);
            CloseHandle(hsignal);
            StringBuilder c_str = new StringBuilder("", outlen);
            CopyByteToString(c_str, OutBuf, outlen);
            OutString = c_str.ToString();
            return ret;

        }



        public int YtSetPin(string old_pin, string new_pin, string InPath)
        {
            int ret;
            IntPtr hsignal = CreateSemaphore(0, 1, 1, "ex_sim");
            WaitForSingleObject(hsignal, INFINITE);
            ret = NT_Set_Pin(old_pin, new_pin, InPath);
            ReleaseSemaphore(hsignal, 1, 0);
            CloseHandle(hsignal);
            return ret;
        }
        private int NT_SetID(byte[] InBuf, string Path)
        {
            int n;
            byte[] array_in = new byte[25];
            byte[] array_out = new byte[25];
            IntPtr hUsbDevice=IntPtr.Zero;
            if (OpenMydivece(ref hUsbDevice, Path) != 0) return -92;
            array_in[1] = 7;
            for (n = 2; n <= 9; n++)
            {
                array_in[n] = InBuf[n - 2];
            }
            if (!SetFeature(hUsbDevice, array_in, 9)) { CloseHandle(hUsbDevice); return -93; }
            if (!GetFeature(hUsbDevice, array_out, 9)) { CloseHandle(hUsbDevice); return -93; }
            CloseHandle(hUsbDevice);
            if (array_out[0] != 0x0)
            {
                return -82;
            }
            return 0;
        }

        public int SetID(string Seed, string Path)
        {
            int ret;
            IntPtr hsignal;
            int n;
            byte[] KeyBuf = new byte[8];
            for (n = 0; n < 8; n++)
            {
                KeyBuf[n] = 0;
            }
            HexStringToByteArray(Seed, ref KeyBuf);
            hsignal = CreateSemaphore(0, 1, 1, "ex_sim");
            WaitForSingleObject(hsignal, INFINITE);
            ret = NT_SetID(KeyBuf, Path);
            ReleaseSemaphore(hsignal, 1, 0);
            CloseHandle(hsignal);
            return ret;
        }

        private int NT_GetProduceDate(ref string OutDate, string Path)
        {
            int n;
            byte[] array_in = new byte[25];
            byte[] array_out = new byte[25];
            IntPtr hUsbDevice=IntPtr.Zero;
            if (OpenMydivece(ref hUsbDevice, Path) != 0) return -92;
            array_in[1] = 15;
            if (!SetFeature(hUsbDevice, array_in, 1)) { CloseHandle(hUsbDevice); return -93; }
            if (!GetFeature(hUsbDevice, array_out, 8)) { CloseHandle(hUsbDevice); return -93; }
            CloseHandle(hUsbDevice);
            OutDate = "";
            for (n = 0; n < 8; n++)
            {
                OutDate = OutDate + array_out[n].ToString("X2");
            }
            return 0;
        }

        //返回锁的出厂编码
        public int GetProduceDate(ref string PDate, string Path)
        {
            int ret;
            IntPtr hsignal;
            hsignal = CreateSemaphore(0, 1, 1, "ex_sim");
            WaitForSingleObject(hsignal, INFINITE);
            ret = NT_GetProduceDate(ref PDate, Path);
            ReleaseSemaphore(hsignal, 1, 0);
            CloseHandle(hsignal);
            return ret;
        }

        public string SnToProduceDate(string InSn)
        {
            string OutString;
            OutString = (2000 + HexToInt(InSn.Substring(0, 2))).ToString() + "年";
            OutString = OutString + (HexToInt(InSn.Substring(2, 2))).ToString() + "月";
            OutString = OutString + (HexToInt(InSn.Substring(4, 2))).ToString() + "日";
            OutString = OutString + (HexToInt(InSn.Substring(6, 2))).ToString() + "时";
            OutString = OutString + (HexToInt(InSn.Substring(8, 2))).ToString() + "分";
            OutString = OutString + (HexToInt(InSn.Substring(10, 2))).ToString() + "秒--";
            OutString = OutString + "序号：" + HexToInt(InSn.Substring(12, 4)).ToString();
            return OutString;
        }

        private int y_setcal(byte[] indata, int address, int nlen, byte[] password, string Path)
        {
            int n;
            byte[] array_in = new byte[25];
            byte[] array_out = new byte[25];
            IntPtr hUsbDevice=IntPtr.Zero;
            if (nlen > 8) return -87;

            if (OpenMydivece(ref hUsbDevice, Path) != 0) return -92;
            array_in[1] = 6;
            array_in[2] = 0;
            array_in[3] = 0;
            array_in[4] = (byte)nlen;
            for (n = 0; n <= 7; n++)
            {
                array_in[5 + n] = password[n];
            }
            for (n = 0; n < nlen; n++)
            {
                array_in[13 + n] = indata[n];
            }
            if (!SetFeature(hUsbDevice, array_in, 13 + nlen))
            {
                CloseHandle(hUsbDevice); return -93;
            }
            if (!GetFeature(hUsbDevice, array_out, 2))
            {
                CloseHandle(hUsbDevice); return -93;
            }
            CloseHandle(hUsbDevice);
            if (array_out[0] != 0)
            {
                return -82;
            }
            return 0;
        }

        public int SetCal(string W_HKey, string W_LKey, string new_HKey, string new_LKey, string Path)
        {
            int ret;
            IntPtr hsignal;
            byte[] ary1 = new byte[8];
            byte[] ary2 = new byte[8];
            short address;
            myconvert(W_HKey, W_LKey, ary1);
            myconvert(new_HKey, new_LKey, ary2);
            address = 0;
            hsignal = CreateSemaphore(0, 1, 1, "ex_sim");
            WaitForSingleObject(hsignal, INFINITE);
            ret = y_setcal(ary2, address, 8, ary1, Path);
            ReleaseSemaphore(hsignal, 1, 0);
            CloseHandle(hsignal);
            return ret;
        }
        public int CheckKeyByFindort_2()
        {
            //使用普通算法一查找指定的加密锁
            string DevicePath = ""; //用于储存加密锁所在的路径
            return FindPort_2(0, 1, 479854276, ref DevicePath);
        }

        //使用带长度的方法从指定的地址读取字符串
        private int ReadStringEx(int addr, ref string outstring, string DevicePath)
        {
            int nlen, ret;
            byte[] buf = new byte[1];
            //先从地址0读到以前写入的字符串的长度
            ret = YReadEx(buf, (short)addr, (short)1, "FAE309A8", "BC2BB61D", DevicePath);
            if (ret != 0) return ret;
            nlen = buf[0];
            //再读取相应长度的字符串
            return YReadString(ref outstring, addr + 1, nlen, "FAE309A8", "BC2BB61D", DevicePath);

        }
        //使用从储存器读取相应数据的方式检查是否存在指定的加密锁
        public int CheckKeyByReadEprom()
        {
            int n, ret;
            string DevicePath = "";//用于储存加密锁所在的路径
            string outstring = "";
            //@NoUseCode_data return 1;//如果没有使用这个功能，直接返回1
            for (n = 0; n < 255; n++)
            {
                ret = FindPort(n, ref DevicePath);
                if (ret != 0) return ret;
                ret = ReadStringEx(0, ref outstring, DevicePath);
                if ((ret == 0) && (outstring.CompareTo("wyhs877") == 0)) return 0;
            }
            return -92;
        }
        //使用增强算法一检查加密锁，这个方法可以有效地防止仿真
        public int CheckKeyByEncstring()
        {
            //推荐加密方案：生成随机数，让锁做加密运算，同时在程序中端使用代码做同样的加密运算，然后进行比较判断。

            int n, ret;
            string DevicePath = "";//用于储存加密锁所在的路径
            string InString;

            //@NoUseKeyEx return 1;//如果没有使用这个功能，直接返回1
            System.Random rnd = new System.Random();

            InString = rnd.Next(0, 32767).ToString("X") + rnd.Next(0, 32767).ToString("X");

            for (n = 0; n < 255; n++)
            {
                ret = FindPort(n, ref DevicePath);
                if (ret != 0) return ret;
                if (Sub_CheckKeyByEncstring(InString, DevicePath) == 0) return 0;
            }
            return -92;
        }

        private int Sub_CheckKeyByEncstring(string InString, string DevicePath)
        {
            //使用增强算法一对字符串进行加密
            int ret;
            string outstring = "";
            string outstring_2;
            ret = EncString(InString, ref outstring, DevicePath);
            if (ret != 0) return ret;
            outstring_2 = StrEnc(InString, "58D728D9A317E00A0A353B2E4C2C1F83");
            if (outstring_2.CompareTo(outstring) == 0)//比较结果是否相符
            {
                ret = 0;
            }
            else
            {
                ret = -92;
            }
            return ret;
        }

        //使用增强算法二检查是否存在对应的加密锁
        public int CheckKeyByEncstring_New()
        {
            int n, ret;
            string DevicePath = "";//用于储存加密锁所在的路径
            string outstring = "";
            System.Random rnd = new System.Random();
            int myrnd = rnd.Next(0, 500);
            String[] EncInString ={ "8812","78","22775","12304","24450","10995","21328","29228","9653","21187","3239","21458","30669","5985","11796","16818","22454","6927","22738","16414","121","21678","12348","19721","16448","450","971","25093","29269","14442",
"6425","5699","6435","6507","5600","24726","6194","8741","2554","31087","3630","7834","6498","23777","20191","15213","17968","27806","32048","14304","23199","12792","17708","14293","29449","16352","13820","13773","10218","13544",
"15338","5355","22488","23875","14945","21231","4497","29891","17897","23102","7660","2266","32301","29657","10724","31385","2040","22881","4244","8371","10035","26393","17716","2426","30951","28130","23839","23774","19776","9536",
"14801","24180","8584","15698","21216","3949","14887","4317","8202","28825","23720","30528","8998","25708","10678","13952","4655","12537","5914","5438","8512","8688","2493","3259","27793","19107","4011","6873","638","26629",
"14861","13339","3456","25255","5933","21922","7728","28860","19573","14130","5451","22550","20591","7467","11688","20519","17606","19087","9794","1025","28738","4866","3124","13396","22735","3268","9398","31092","32118","25270",
"30499","9556","12385","18014","30454","17795","4315","475","19912","17717","9548","10735","17747","12092","5439","28668","20849","4106","863","5127","14877","30639","1908","30381","25967","7137","18538","19252","16802","6638",
"13898","27004","20241","22730","25661","16393","18997","2823","656","26106","30119","20694","30889","19732","1060","31241","7958","5047","8835","26644","6527","30437","8640","4104","20653","25665","16627","7317","3212","11278",
"5976","12304","11813","21291","7751","18024","2466","1308","23356","14130","24653","9731","10704","22430","31376","1185","9661","15487","25077","11353","13533","7239","15143","22316","12586","20743","16367","32701","12991","31345",
"22838","4943","31188","16345","22792","17345","30916","12847","21646","31126","32266","19974","7699","26098","32319","7567","24318","13462","32285","31388","20957","24035","7295","28833","7256","6364","15453","16047","18744","27937",
"20178","31094","25192","25847","15641","19787","10996","24383","29322","24605","30978","378","1698","21377","12256","18891","1784","26279","23029","16627","24902","14434","25292","19541","28008","10532","28943","8179","5976","23806",
"24713","20590","10542","23971","23587","1289","13606","23652","6119","18853","8089","5173","11007","198","18688","19365","2485","30090","22519","30440","8051","3512","9015","31184","2244","7087","15258","2511","27984","20593",
"5659","12278","31202","19874","21970","27383","31333","22401","13819","28965","5090","9971","5103","4723","7811","23416","6439","14960","8082","3379","1343","4689","25465","32485","6128","17126","14275","28657","6932","22177",
"17688","3673","3238","15253","2372","2238","26813","25972","28975","16483","5016","3984","4838","6953","25484","7898","1936","30099","19222","9188","25975","13507","8911","31969","23048","30842","4977","6051","25546","27931",
"8150","21403","11369","15784","20216","989","686","9666","30193","4377","29825","9132","8700","15265","2289","19015","8818","32103","6692","13078","13005","3072","20325","4155","17574","31385","14110","24183","27065","31752",
"218","14125","24032","17598","22337","16991","12563","3277","23070","18606","4462","12773","14428","25949","13609","31066","27140","22605","25759","29214","2624","30721","9292","30403","20826","17307","32454","20346","11964","5341",
"28362","29718","753","29223","26929","28168","31137","126","1782","23140","920","5506","20273","3034","28862","26998","8478","19644","10784","26939","15893","16637","3045","10325","29586","26670","24407","29411","25902","16259",
"29922","32681","30371","972","24080","16905","21963","4988","18313","23557","9377","28835","29465","12350","17213","25334","20905","5111","14811","14790" };
            String[] EncOutString ={ "FC50E2AE6E552A39","1FD832436D484864","B63F6D0661E3C1D7","B2E7EAA5BC7E2879","D9C24332E88564F1","75FD2F96F8FF43F7","B9006F8CF7536CF8","EE1B1CCB058FEFFD","B2978021122E6DE9","B2C1043C05BCDFAB","0874F9957BD61043","8293A975C885EC8D","748C3C114842E049","906ECDBD6E26D4CA","F819DC37F5E78973","5E183E6DE87D34D7","66151329C6EE6354","044D10A815F044C9","F4A12646CA18D2B2","F4E31E3063304B2E","A39ABA63B85639EA","BE2E644271C82A1C","4C30416FA0A8DB56","673DAC2A4CFA0DC6","08D175915A9ED3AC","55121B9B5AC3845B","EE04F002BC39204A","B254E3936D9FEF9D","A564950E21779393","797E3C0F86DE3DF3",
"7CB9DDD3B4006B47","3C7F26F36B572AA7","C32ED407F64B8792","685D78207C88B825","3AAD00F8222264EE","CD0FF59AAC829819","A2C5AA87EBB7FABB","7A4D0CF4C75AF781","44F901CAACAAB47C","BCB55491038D8599","98EE8EC4A7836C34","8CE9EDB3661AC546","09A398184C0F5009","F063CC6846ED89C1","EFDC10322C961008","BC562D5BC2E0840E","FBE0399824900C00","24AFC2F8BB5CAE1E","27825D464144C104","253345EFF361784E","FE3BEC7011C2C5D6","AE8B50CC6C71FAFE","095570A0DB8104BB","6064BFCC29C22806","A8CB68EC49B2B8B5","47571722302EE6F9","A24B0802011C87F0","894B6001B8C8D34D","5C1DB4940B05AFD5","2A1582AE715E21C7",
"0AE2CC036BABD4A7","BB76C57D508E0B72","C9B3AD5B5AC9A85A","7A9830AF5EF73049","32AEF76D6DBC8906","9FA21EF7BA23377E","F98C2B3DD6528ECC","7B6B316B25694D7B","469CD7BE688C1AB1","CFE0FEA53FB1953B","C8D5E6AC6B45232C","E15F5FD6E97359BF","9E3BD886FA599410","6C4950B1CBF40735","9B6AC6A53E0CE906","6208991AFDF58E4C","9751F2402CFDA0B3","8D302CE128718FFE","722FD2E3AF30951C","9A44FF0B1C532892","DD2EBB6C300EF535","029CAA6FF543DD2C","3261912C376B4248","375609B9540B76B3","A7F884B2E10B5B25","F37066901881D82C","01FEE48EF9C62E6F","A2A511DE68EAF6A2","8F38D49CD40E060C","7BE13044DD03C8A4",
"8EA5518C0C91A342","65C78D04CE0F70DA","0273FA04634B7FC6","6FD7BDF2618E041C","0A022A703250A504","08ED47EA6AA7B25D","C902C6E4629E2083","A86F7B0DA34B68D8","03E40A041B0F70C9","295D135158290373","81CDA610F649486E","067AF431D906AC16","11FE51413F9ED798","2BEFFA67D6369DA9","1C16ED00BBEAD8D5","A4C466798EB7A7E2","B917A3785C4C341A","BB0673CA01391BC4","E6B7C3F1C50AF339","78EF0111DCA9AA0F","FC55A92EE5F5A424","CAB015C171109CB7","F50BB26BE6FC8938","FD2B22672C409CEA","17A8CA1B73BE5952","453BF7209808E15F","50DEC0AB388F83E8","1C034D3C9B7C87E6","6643A52339093765","174167F3B4538528",
"2E3B20A7A4D7CB90","CADC6DBE4BE0DE44","D7B2905E8ACBBCEF","6857913121C51E89","53E1E2A44C118578","EDBFB301680C6302","AE77549D4BE38ABB","0B2A346B49ADFFB0","0489D2FC2E2F1858","6ECAD8D18A3B7749","6662124BB758C16F","14A21F39EAEA9A1C","9A005D590E1184AA","AB67B08E74C4613F","CFC0E9209401996C","E1A4CFE6639CC8DB","948D617A9A3F8FB6","91F4533C723393CC","C6DB55C81F708097","9BCBFC1B77B2B78C","7E66FD19535E44C5","31A1FB18BA1428CB","45B5E2CBF768C2A7","91005362886BEC93","AC29FF595A0D5862","2921DB5830533287","10A603FC91BFAFC1","9FF351D41D7EE96B","F45743D64627E43D","8DFF16244A59B266",
"5212AE90FE1DC6F2","7B8FD1BC51F539F9","AB08B2BD40BB9D82","DF31BE8F825BCA85","C90DAF04A4035135","7CBD8D53FE04112F","B51D146D55E71469","A6FB18D6E3F91D47","789E01681C381AF7","68D1761D0E85D488","B4BEB114AD467E5E","EAC81B11DFA9455A","2245062830558222","0BC061FD721A86C4","86F034C39B051009","AD87052145A21EA2","3355B829B7B33131","5CA95FAE249E8E87","405B409A845B44A5","0300057D2BDDFE68","6A33803943D5DF93","6E248EB6FE08B1BA","B3DE0BDE5D76B667","1AA2CB0D6BD6E660","6AFC86E768729687","ABE5609CEC191A00","180BE82913452284","9D44BB8AD36C8B4A","6A2245D190AA438B","449683C4DD567BE8",
"89A681BCB8FEB329","76AEE2158D86B1C9","8B8C9866B0F9D1E6","571680DD48592930","CC87A137F4289F04","7722420283430F6B","B109250BCC8CE556","0CA8AB1F6769494D","6D8EF798A9AB4A78","346DD1DC7FD9755C","DB28657C05A41B2E","CDE663496CF061A6","421526D7E25A4E24","08AAA2E3532A2A23","2E6C130D149A0157","C2B1C461B8BFAFB6","38E57ED4EF0439BC","3303C0E27F1C7878","C8240824197614B8","838EA7F183A65F73","641F910950191A8E","4F4DD7BDF3919039","BE370B193CC31468","0EAD66EE5602F89D","B4CD2AE2FAA4A495","0EF0CA74C831D35B","A14487F20BA9C262","043C521A34674753","E96F5E869D643295","31C63C1330BA9E26",
"5FB7F701354EF800","B2E7EAA5BC7E2879","17BFDD224ED18981","FB4081058F23C993","6C80B2A6D1335B61","7933C38B1FC31681","E7D7A617C5F3FD38","B4F9EB481F3A4B1C","5AAE0F5359244F73","6ECAD8D18A3B7749","7E38F538B82A6B84","949345E1DC5F9EA6","0B4A8F96553DF054","FBA3718D67BCBC46","CE17160162D34004","F444E4520466F073","E8138E8CE5400D44","622BA153D639C5E4","51F00F1CC58CB643","42991331BAF533B4","73F7A6B69B2C7C9A","9D89208E620D4143","94C3B9DC002D62AD","753897B04FF92683","872BB8B5090F75EA","DFD4BD7C375A91E9","B0ACD9A2151E9DD1","56E65E9817292372","593B8F215E0FE77F","8264C75ED95EA367",
"549241E67EB01514","55AE74C4E37B858B","569116123BE765B7","A8870B216D9C7B24","D5EAE1F5CA820D5C","D46A4E3D27D8C167","78BA5B9A1143B01A","DE7239EEBA57D040","6A8C0BD54DFF2883","A8427657FBCD75B2","6E43B88669FC0B01","8041603360B7B7A0","B128BA82A4DA8F44","435F64B52B2716FA","F905B3F33A3B498F","A15DCB87793DBF37","F631D3800C853B08","8603BCA609C043EA","EE429D1D27BC2D84","0DAA1842D25458CA","6BADA357039E14C5","686B0C58BDDDC201","2FCDDBB792450F26","18B59672DF80B2F7","A948C0E549F4D27F","36E58DD11BC73C39","876F3D8BE8BE81B5","5EC3524B3C4BA7EA","ECDC345CC8917E46","D9848A2467C58155",
"48BC5A675E5A3E81","F25534FC52B7E3A2","C828311E9F96CCD6","E82BB1790BC1BA9C","C9D8BA136881329C","78167F97E0C00A0D","D20D0A56F59E9CC8","F607870C51C4F20A","5798DD70ADD06907","C0E30A5035BB0784","636D7CECFA97BDB9","907852A54E529090","5A7B7A838C423CF0","7F2F599FC3D81540","F8988E2A99DE2207","AC9DDA34E933BD74","FF926759884ED51F","BFC7655B1BF0E3F4","6CC1197B500F6862","A14487F20BA9C262","4A6C392FFDBDD271","6FA6DF72A342903B","DFB3FAF70E418CCA","B29007AEBC774C59","942047C13675FEA5","D018E1C10E3CC9B6","1026369EF69F6F23","FEDD2817ACA368B9","5FB7F701354EF800","0816B1E56E58586F",
"B3818F42E5AC6A21","3C355035737B6BDA","9A03B9628E677F6D","86C5D263ADD07AE9","9B872174025ADE14","35CB0CF372A3289D","E6FFCA40C4EF9036","E28EC9CF2AA666CE","FD96394E29C5E247","2587BDE54B844E76","9845CC7EC6B0865F","AB82FC13BFA68085","C5A3E9AA90D811D3","CF33C385C78AF0C4","6DD72D2BD6F2F35B","B11CB4942F35B0E7","B93386DFD2D0E604","9AA1F4CEE2A36DB3","27E92D07A4D5882A","AE6BD65E76DF2951","1BE62C7CA782BEB7","585D4B3C9ED6F6B6","16DE6E033F3F07AC","537E42237AC9E93D","35D79C4ABCC94D63","CD09C47D8266825C","CB44B04C387CE94E","8DDE20142CB1A327","43701A3D524609AD","3E296D4272CAA2EA",
"81DE646B4CE93C2B","CD7CAF7059C45BA1","F067F9C7D115DABA","E5D42C9FD71A75F2","56AC5733A48E9AFD","4C341CD3C3CECD5F","D6E00CAD98C17124","2261FC95267E111E","00B079B736C8D94A","30FCDD5E215A6D32","08825E69F7F1BA97","D813E61280599A4B","F91CBF57E1AA62F5","1CFA638791383507","760FC11D36D0A01B","13300F445CBECEFC","C5EFF6DD8527D474","8320E65F2C302F02","97BFDF1246F9315E","CBA2BC0026B87497","A4C402555711B84D","68DC1AB9E15CBF39","05EF15943592A3D0","DA9775D65D36F13E","89656DF1BAB23915","F2A0E795A3DAAF94","27E353D3DB4EBCE0","98E13739568469E7","9CE479A0871D71BC","4839DA9DC42E8A5B",
"229974A08B0A62FE","B879D9F42F06DEB0","8F5EF0157B25CE51","BB746B6537DBD31A","E81B78B943762D6C","7496B65928AD4646","CB60381B5750F811","A2D5EB64CA3168A7","F9E5947613CBECD6","A46B8CFA9BB0510B","D36FADAE4DA3A594","4BADEAFCEC759AB7","027B924265029691","6E463270BF8EB42B","CDA86B39B8662EC4","494A1737321497CF","1AFC4AF5AD9ED558","D62EFDC98D55DB11","19818C9CED682B60","3686C8D4B50FC7BB","BD0805AA4663E62D","DEA73D96891963E7","CD67C001D0BF684E","4CAC392921CBD254","CA905BB869651EB3","55D431EDD84EC629","1473F270A36804B3","10EB72486D2CD4EC","BB424104F0C05144","6728154D38D3B702",
"353D842143A6612C","A535F1C468807560","0CB62535CD7DD910","5C4E7A04C45EE905","D4C21E5F8BB5FE24","57C3806C6B88D328","EE6B16CE32B91491","002CC2E3C49CC9E6","6C2E4F923B66B781","1E82EB9B31370B6E","502E1152FA73BEAC","04B1D7DD17274CD1","726F93B9360939C6","638F21CE08812E31","D552BA47AFABAEDF","347BD965FC0D77B6","A770C02950C35BCC","34DB38ED45D630D3","E83D29A079290667","803C48E060BD7B81","7F060BA7A060C478","EDB9961BB5F21A86","818F7C88685BB20D","8A03EC875CD2CDEF","77E6D47A2CA42E3B","6208991AFDF58E4C","735C3485ADC43F02","295BE450131D09DA","F10F17814B994F4B","EFB43AB9DCBE6F34",
"92F87A499ABDAFD3","1F3F6B36B1999A07","B531DB9A29E661E3","0C6C9D2A1AADACEA","142861ECCD12AC91","946B69E69A8F680F","4AB27DB7D82EC913","80060D4522958C07","4F850F4CCB758223","1332F7ACCADA95A0","74F39B021B4EDB5C","F6ACB69950FC692E","EB61249B41565569","D55D503A603C9E47","E13EF15DA9F1950B","61D42A3DD406BDE0","B16025D9B881373A","E415BBC41DAA513A","3CDA60929E3DC482","15D3F517B58F0A1F","0479442763D962CF","CD6FC2314A62861F","AB91FBC768D3EEF6","265C911316F429CF","1933D44BDE880B4C","BA16C33EC6225F2E","368D8DD02CCD727F","0C706FF9F89E8A3D","EE46A7EFCF8E8E84","C491720EFE872391",
"CE9DE9BB3B8ADE91","CE9CB42F49A30B74","1AE728E61BC1F350","97BE959CA83FC06D","24A8865580B39BFE","28B044616B346930","7CFC3152528279B5","0E7B36740486009E","963CB50BD2CC167A","A293660A49E18591","10A055C7547B63EC","0414EB9A12F1FD01","1BE9B722A2912C5A","73E68C63C81FB581","82166B7C90520D59","4C2E4DD7E705C847","6F48ABBA973AEE37","55E299DF99515BB7","BD3DB3D87129BD66","734B016D4F123646","B4A6FA3A89570BA5","F0016AAFEE5914D3","B5C6EC4A32C88599","0EA3D36B2BB6B5FD","541F657460FC4425","193DDD84F4A83D6C","4E2D3E3F3F0CEAC6","2B1F2243C8779354","67D39389FA663D49","79E4F70A4FFD5E08",
"488306EB95D3B6DA","076BDC1F662F6C0C","825EFC52C8462283","5BC396B8330A47C1","F0F7BF51B53C6F35","C637EDE2BABBF324","1EF4C25102E4DF85","A6A46673150C33D8","87821AC95F81CDB7","91493C6C1A9D7B7E","443A8822EA879FE6","A90BB9403B5E5359","DD511A893F9F1A54","33AF4E68FD88A763","ECD9D66B6FEBE7F4","541700DE9BD03B99","EE9008E63A29A9F1","87A2299F23290C35","064C6D36B394946A","ECA057BFE7F3AEDF" };
            //@NoUseNewKeyEx return 1;//如果没有使用这个功能，直接返回1
            //@NoSupNewKeyEx return 2;//如果该锁不支持这个功能，直接返回2
            for (n = 0; n < 255; n++)
            {
                ret = FindPort(n, ref DevicePath);
                if (ret != 0) return ret;
                ret = EncString_New(EncInString[myrnd], ref outstring, DevicePath);
                if ((ret == 0) && (outstring.CompareTo(EncOutString[myrnd]) == 0)) return 0;
            }
            return -92;
        }
    }
}
