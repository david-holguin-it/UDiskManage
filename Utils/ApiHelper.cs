using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using UDiskManage.Model;
using UDiskManage.Model.DTO;
using static System.Windows.Forms.VisualStyles.VisualStyleElement; 

namespace UDiskManage.Utils
{
    /// <summary>
    /// 这个帮助类是用来处理API请求的 
    /// </summary>
    public static class ApiHelper
    {
        /// <summary>
        /// 读取App.config 中的API地址
        /// </summary>
        public static string ApiUrl = System.Configuration.ConfigurationManager.AppSettings["ApiUrl"]; 
        public static string PlantArea = System.Configuration.ConfigurationManager.AppSettings["PlantArea"]; 

        public static bool HttpPost(string url, byte[] byteArray,ref string result)
        { 
            try
            { 
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(ApiUrl + url);

                request.UseDefaultCredentials = true;
                request.PreAuthenticate = true;
                request.Credentials = CredentialCache.DefaultCredentials;

                request.Method = "POST";
                request.ContentType = "application/json";
                request.ContentLength = byteArray.Length;

                Stream dataStream = request.GetRequestStream();

                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
                WebResponse response = request.GetResponse();

                dataStream = response.GetResponseStream();
                StreamReader reader = new StreamReader(dataStream);
                string responseFromServer = reader.ReadToEnd();

                result = responseFromServer;

                reader.Close();
                dataStream.Close();
                response.Close();
                return true;
            }
            catch (Exception ex)
            {
                result = ex.Message;

                return false;
            }
        } 
        public static ApiUser GetUserInfo(string badge,ref string message)
        { 
            string result = "";
            string jsonArrayString = $"{{\"Badge\":\"{badge}\"}}";
            byte[] byteArray = Encoding.UTF8.GetBytes(jsonArrayString); //json 
            bool request =HttpPost("api/UDiskManage/GetUserInfo?Badge=" + badge, byteArray,ref result);
            if (request)
            {
                ApiResult jsonResponse = JsonConvert.DeserializeObject<ApiResult>(result);

                if (jsonResponse.Status == "200")
                {
                    message = $"Query {badge} Information!";
                    // 假设 ApiUser 是一个定义好的类
                    try
                    {
                        ApiUser user = JsonConvert.DeserializeObject<ApiUser>(jsonResponse.Data.ToString());
                        return user;
                    }
                    catch (Exception ex)
                    {
                        message = message + "\n" + ex.Message;
                        return null;
                    }
                }
                else
                {
                    message = jsonResponse.Message;
                    return null;
                }
            }
            else
            {
                message = result;
                return null;
            }
           
        }
        /// <summary>
        /// 注册U盘
        /// </summary>
        /// <param name="param"></param>
        /// <param name="message"></param>
        /// <returns></returns>
        public static string RegisterUDiskInfo(API_UDiskInfoDTO param,ref string message)
        {
            string result = "";
            param.PlantArea = PlantArea;
            string jsonArrayString = JsonConvert.SerializeObject(param);
            byte[] byteArray = Encoding.UTF8.GetBytes(jsonArrayString); //json 
            bool request = HttpPost("api/UDiskManage/RegisterUDiskInfo", byteArray,ref result);
            if (request)
            {
                ApiResult jsonResponse = JsonConvert.DeserializeObject<ApiResult>(result);                
                message = $"USB Register:{(string.IsNullOrEmpty(jsonResponse.Message) ? "Success" : jsonResponse.Message)}";
                return jsonResponse.Status;
            }
            else
            {
                return result;
            }
        }

        /// <summary>
        /// U盘出库
        /// </summary>
        /// <param name="param"></param>
        /// <param name="message"></param>
        /// <returns></returns>
        public static string UDiskOut(API_UDiskOutDTO param, ref string message)
        {
            string result = "";
            param.PlantArea = PlantArea;
            string jsonArrayString = JsonConvert.SerializeObject(param);
            byte[] byteArray = Encoding.UTF8.GetBytes(jsonArrayString); //json 
            bool request = HttpPost("api/UDiskManage/UDiskOut", byteArray, ref result);
            if (request)
            {
                ApiResult jsonResponse = JsonConvert.DeserializeObject<ApiResult>(result);
                message = $"USB Disk Out Stock :{(string.IsNullOrEmpty(jsonResponse.Message) ? "Success" : jsonResponse.Message)}";
                return jsonResponse.Status;
            }
            else
            {
                return result;
            }
        }
        /// <summary>
        /// U盘返仓
        /// </summary>
        /// <param name="param"></param>
        /// <param name="message"></param>
        /// <returns></returns>
        public static string UDiskReturn(API_UDiskReturnDTO param, ref string message)
        {
            string result = "";
            param.PlantArea = PlantArea;
            string jsonArrayString = JsonConvert.SerializeObject(param);
            byte[] byteArray = Encoding.UTF8.GetBytes(jsonArrayString); //json 
            bool request = HttpPost("api/UDiskManage/UDiskReturn", byteArray, ref result);
            if (request)
            {
                ApiResult jsonResponse = JsonConvert.DeserializeObject<ApiResult>(result);
                message = $"USB Return Stock:{(string.IsNullOrEmpty(jsonResponse.Message) ? "Success" : jsonResponse.Message)}";
                return jsonResponse.Status;
            }
            else
            {
                return result;
            }
        }

        /// <summary>
        /// 根据UDiskSerialNo 获取 U 盘信息
        /// </summary>
        /// <param name="uDiskSerialNo"></param>
        /// <param name="message"></param>
        /// <returns></returns>
        public static ApiUdisk GetUDiskInfoByUDiskSerialNo(string uDiskSerialNo, ref string message)
        {
            string result = "";
            string jsonArrayString = $"{{\"uDiskSerialNo\":\"{uDiskSerialNo}\"}}";
            byte[] byteArray = Encoding.UTF8.GetBytes(jsonArrayString); //json 
            bool request = HttpPost("api/UDiskManage/GetUDiskInfoByUDiskSerialNo?PlantArea="+ PlantArea + "&&uDiskSerialNo=" + uDiskSerialNo, byteArray, ref result);
            if (request)
            {
                ApiResult jsonResponse = JsonConvert.DeserializeObject<ApiResult>(result);

                if (jsonResponse.Status == "200")
                {
                    message = $"Query {uDiskSerialNo} Information Success!"; 
                    try
                    {
                        ApiUdisk udisk = JsonConvert.DeserializeObject<ApiUdisk>(jsonResponse.Data.ToString());
                        return udisk;
                    }
                    catch (Exception ex)
                    {
                        message = message + "\n" + ex.Message;
                        return null;
                    }
                }
                else
                {
                    message = jsonResponse.Message;
                    return null;
                }
            }
            else
            {
                message = result;
                return null;
            }
        }

        /// <summary>
        /// 上传U 盘查杀记录
        /// </summary>
        /// <param name="param"></param>
        /// <param name="message"></param>
        /// <returns></returns>
        public static string UDiskScanRecord(API_UDiskScanRecordDTO param, ref string message)
        {
            string result = "";
            param.PlantArea = PlantArea;
            string jsonArrayString = JsonConvert.SerializeObject(param);
            byte[] byteArray = Encoding.UTF8.GetBytes(jsonArrayString); //json 
            bool request = HttpPost("api/UDiskManage/UDiskScanRecord", byteArray, ref result);
            if (request)
            {
                ApiResult jsonResponse = JsonConvert.DeserializeObject<ApiResult>(result);
                message = $"Add USB Disk Scan Result:{(string.IsNullOrEmpty(jsonResponse.Message) ? "Success" : jsonResponse.Message)}";
                return jsonResponse.Status;
            }
            else
            {
                return result;
            }
        }
        public static List<ApiUdisk> GetUDiskList(string plant, ref string message)
        {
            string result = "";
            var query = new
            {
                PlantArea = plant,
                PageNo = 1,
                PageSize = 10
            };
            string jsonArrayString = JsonConvert.SerializeObject(query); 
            byte[] byteArray = Encoding.UTF8.GetBytes(jsonArrayString); //json 
            bool request = HttpPost("api/UDiskManage/GetUDiskPageList", byteArray, ref result);
            if (request)
            {
                ApiResult jsonResponse = JsonConvert.DeserializeObject<ApiResult>(result);

                if (jsonResponse.Status == "200")
                {
                    message = $"Query {plant} Information Success!";
                    try
                    {
                        //    PageResult jsonResponse2 = JsonConvert.DeserializeObject<PageResult<>>(jsonResponse.Data.ToString());
                        PageResult<ApiUdisk> jsonResponse2 = JsonConvert.DeserializeObject<PageResult<ApiUdisk>>(jsonResponse.Data.ToString());
                     //   PageResult<ApiUdisk> jsonResponse3 = JsonConvert.DeserializeObject<PageResult<ApiUdisk>>(jsonResponse2.Data.ToString()); 
                    //    PageResult<ApiUdisk> udisk = JsonConvert.DeserializeObject<PageResult<ApiUdisk>>(jsonResponse2.Data.ToString());
                        return jsonResponse2.data;
                    }
                    catch (Exception ex)
                    {
                        message = message + "\n" + ex.Message;
                        return null;
                    }
                }
                else
                {
                    message = jsonResponse.Message;
                    return null;
                }
            }
            else
            {
                message = result;
                return null;
            }
        }

    }
}
