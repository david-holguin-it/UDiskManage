using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UDiskManage.Model.DTO
{
    public  class APIUDiskInOutRecord
    {
        public int Id { get; set; }  
        public string PlantArea { get; set; }
        public string UdiskSerialNo { get; set; }
        public string OpType { get; set; }
        public string OldKeepBadge { get; set; }
        public string OldKeepName { get; set; }
        public string OldKeepDep{ get; set; }
        public string OldKeepTel { get; set; }  
        public string OldStatus { get; set; }
        public string OldStatusName { get; set; }
        public string NewKeepBadge { get; set; }
        public string NewKeepName { get; set; }
        public string NewKeepDep { get; set; }
        public string NewKeepTel { get; set; }
        public string NewStatus { get; set; }   
        public string NewStatusName { get; set; }
        public string CreateMachine { get; set; }
        public string Cdt { get; set; }

    }
}
