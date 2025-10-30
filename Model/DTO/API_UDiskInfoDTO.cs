using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UDiskManage.Model.DTO
{
    public class API_UDiskInfoDTO
    {
        /// <summary>
        /// PlantArea
        /// </summary>
        public string PlantArea { get; set; }
        /// <summary>
        /// U盘硬件ID
        /// </summary>
        public string UdiskSerialNo { get; set; }

        /// <summary>
        /// U盘类型
        /// </summary>
        public string Utype { get; set; }
        /// <summary>
        /// U盘标签
        /// </summary>
        public string UTag { get; set; }

        /// <summary>
        /// 注册PC
        /// </summary>
        public string CreateMachine { get; set; }
    }
}
