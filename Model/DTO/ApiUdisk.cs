using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UDiskManage.Model.DTO
{
    public class ApiUdisk
    {
        /// <summary>
        /// D de clave primaria
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// ID de hardware del USB
        /// </summary>
        public string UdiskSerialNo { get; set; }

        /// <summary>
        /// tipo de memoria USB
        /// </summary>
        public string Utype { get; set; }

        /// <summary>
        /// fecha de registro
        /// </summary>
        public DateTime RegisterDate { get; set; }

        /// <summary>
        /// fecha de recepción
        /// </summary>
        public DateTime? GetDate { get; set; }

        /// <summary>
        /// ID del responsable de custodia
        /// </summary>
        public string KeepBadge { get; set; }

        /// <summary>
        /// nombre del responsable de custodia
        /// </summary>
        public string KeepName { get; set; }

        /// <summary>
        /// departamento al que pertenece la persona encargada de custodiar un objeto, documento o equipo
        /// </summary>
        public string KeepDep { get; set; }

        /// <summary>
        /// número de contacto de la persona encargada de custodiar un objeto, documento o equipo
        /// </summary>
        public string KeepTel { get; set; }

        /// <summary>
        /// label del USB
        /// </summary>
        public string Utag { get; set; }

        /// <summary>
        /// estado
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// nombre del estado
        /// </summary>
        public string StatusName { get; set; }

        /// <summary>
        /// estado de los datos
        /// </summary>
        public int DataStatus { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime Cdt { get; set; }

        /// <summary>
        /// 注册PC
        /// </summary>
        public string CreateMachine { get; set; }
    }
}
