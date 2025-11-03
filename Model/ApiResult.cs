using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UDiskManage.Model
{
    public class ApiResult
    {
        public string Status { get; set; }
        public string Message { get; set; }
        public object Data { get; set; }
    }
    public class ApiResponse<T>
    {
        public string Status { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
    }

    public class PageResult<T >  
    {
        /// <summary>
        /// Datos de la página actua
        /// </summary>
        public List<T> data { get; set; } = null; 

        public string status { get; set; }
        public string message { get; set; }
        /// <summary>
        /// Cantidad total de datos
        /// </summary>
        public int total { get; set; }

        /// <summary>
        /// Número de la página actual (comenzando desde 1)
        /// </summary>
        public int pageNo { get; set; }

        /// <summary>
        /// Cantidad de datos por página
        /// </summary>
        public int pageSize { get; set; }
    }
} 