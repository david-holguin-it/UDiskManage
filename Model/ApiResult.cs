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
 
    public class PageResult<T >  
    {
        /// <summary>
        /// 当前页数据
        /// </summary>
        public List<T> data { get; set; } = null; 

        public string status { get; set; }
        public string message { get; set; } 
        /// <summary>
        /// 数据总量
        /// </summary>
        public int total { get; set; }

        /// <summary>
        /// 当前页号（从1开始）
        /// </summary>
        public int pageNo { get; set; }

        /// <summary>
        /// 每页数据量
        /// </summary>
        public int pageSize { get; set; }
    }
} 