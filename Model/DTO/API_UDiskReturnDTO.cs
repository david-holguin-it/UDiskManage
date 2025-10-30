using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UDiskManage.Model.DTO
{
    public class API_UDiskReturnDTO
    {
        /// <summary>
        /// U盘硬件ID
        /// </summary>
        public string PlantArea { get; set; } 
        /// <summary>
        /// U盘硬件ID
        /// </summary>
        public string UdiskSerialNo { get; set; }
        /// <summary>
        /// 操作PC
        /// </summary>
        public string CreateMachine { get; set; }
    }
}
