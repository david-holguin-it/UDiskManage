using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UDiskManage.Model.DTO
{
    public class API_UDiskOutDTO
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
        /// 新保管人工号
        /// </summary>
        public string NewKeepBadge { get; set; }

        /// <summary>
        /// 新保管人部门
        /// </summary>
        public string NewKeepDep { get; set; }

        /// <summary>
        /// 新保管人电话
        /// </summary>
        public string NewKeepTel { get; set; }

        /// <summary>
        /// 操作PC
        /// </summary>
        public string CreateMachine { get; set; }
    }
}
