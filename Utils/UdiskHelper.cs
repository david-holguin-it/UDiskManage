using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Management;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UDiskManage.Utils
{
    //=======
    //获取U盘序列号
    //=======

    public static class UdiskHelper
    {
        /// <summary>
        /// 获取U盘硬件ID
        /// </summary>
        /// <param name="type">传入UID,返回U盘序列号； 传入Identifier,返回U盘在电脑上的盘符</param>
        /// <returns></returns>
        public static string GetUSBHardwareID(string type,ref string Errormsg)
        {
            string USBInfo = "";
            string usbName = "";
            DriveInfo[] s = DriveInfo.GetDrives();
            foreach (DriveInfo drive in s)
            {
                if (drive.DriveType == DriveType.Removable)
                {
                    usbName = drive.Name.ToString();
                    break;
                }
            }

            ManagementClass cimobject = new ManagementClass("Win32_DiskDrive");
            ManagementObjectCollection moc = cimobject.GetInstances();
            foreach (ManagementObject mo in moc)
            {
                if (mo.Properties["InterfaceType"].Value.ToString() == "USB")
                {
                    try
                    {
                        //产品名称
                        string Str_Caption = mo.Properties["Caption"].Value.ToString();
                        //总容量
                        string Str_Size = mo.Properties["Size"].Value.ToString();
                        string[] info = mo.Properties["PNPDeviceID"].Value.ToString().Split('&');

                        //制造商ID
                        string[] xxM = info[1].Split('_');
                        string str_xxM = xxM[1].ToString();

                        //U盘序列号
                        string[] xx = info[3].Split('\\');
                        string usbNo = xx[1].ToString();

                        if (type == "UID")
                        {
                            USBInfo = str_xxM + "-" + usbNo;  // U盘ID :  "制造商-序列号"
                        }

                        if (type == "Identifier")
                        {
                            USBInfo = usbName; // U盘在电脑上的盘符  例  E:\
                        }

                    }
                    catch (Exception ex)
                    {
                        Errormsg = ex.Message; 
                    }
                }
            }
            return USBInfo;
        }

    }
}
