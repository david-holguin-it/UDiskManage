using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UDiskManage.Model.DTO
{
    public class APIUDiskScanRecord
    {
        /// <summary>
        /// PlantArea
        /// </summary>
        public string PlantArea { get; set; }
        /// <summary>
        /// ID hardware del USB
        /// </summary>
        public string UdiskSerialNo { get; set; }

        public DateTime ScanSTime { get; set; }
        public DateTime ScanEtime { get; set; }

        public string ScanResult { get; set; }

        public string ScanDetail { get; set; }
        public string Cdt { get; set; }
        /// <summary>
        /// RegistrarPC
        /// </summary>
        public string CreateMachine { get; set; }
    }
}
