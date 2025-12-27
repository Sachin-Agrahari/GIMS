using DataAccess;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;

namespace Vgems_WebApi.Controllers
{
    public class LoginController : ApiController
    {
        Login objLogin = new Login();

        [HttpPost]
        [Route("api/Login/Login")]
        public HttpResponseMessage Login(string username, string password)
        {
            var user = objLogin.ValidateUser(username, password);

            if (user != null)
            {

                //  AuthorizationServerProvider obj = new AuthorizationServerProvider();
                //return Request.CreateResponse(HttpStatusCode.Created, new { Token = obj.GenerateToken(user.LOGIN.ToUpper(), user.UserRole.ToUpper()), UserName = user.LOGIN.ToUpper(), UserRole = user.UserRole.ToUpper() });
                return Request.CreateResponse(HttpStatusCode.Created, new { Token = user.LOGIN.ToUpper(), UserName = user.LOGIN.ToUpper(), UserRole = user.UserRole.ToUpper() });
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.Unauthorized, "Unauthorized");
            }
        }

        [HttpGet]
        public string Encrypt(string clearText)
        {
            //clearText = "aj#123";
            string EncryptionKey = "DEEPAK_DISASTER";
            byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(clearBytes, 0, clearBytes.Length);
                        cs.Close();
                    }
                    clearText = Convert.ToBase64String(ms.ToArray());
                }
            }
            return clearText;
        }

        [HttpGet]
        public string GetEmployeeInfo(string UserName)
        {
            string str = "";
            str = "Select Pwd, * from PADS..View_EmpPersonalDetail where  Code ='" + UserName + "' and STATUS = 1  ";
            DataTable dt = new DataTable();
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            foreach (DataRow row in dt.Rows)
            {
                str = Decrypt(row[0].ToString());
            }

            return str;
        }

        [HttpGet]
        [Route("api/Login/GetInfo")]
        public string GetInfo(string UserName)
        {
            string str = "";
            str = "Select [PASSWORD] from PADS..USERS where [USER_NAME] ='" + UserName + "' ";
            DataTable dt = new DataTable();
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            foreach (DataRow row in dt.Rows)
            {
                str = Decrypt(row[0].ToString());
            }

            return str;
        }

        [HttpGet]
        [Route("api/Login/GetInfo")]
        public string GetInfo(string UserName, string DataBase)
        {
            string str = string.Empty;
            str = "Select [PASSWORD] from " + DataBase + "..USERS where [USER_NAME] ='" + UserName + "' ";
            DataTable dt = new DataTable();
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            foreach (DataRow row in dt.Rows)
            {
                str = Decrypt(row[0].ToString());
            }

            return str;
        }

        [HttpGet]
        public string Decrypt(string cipherText)
        {
            //string EncryptionKey = "MAKV2SPBNI99212";
            string EncryptionKey = "DEEPAK_DISASTER";
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(cipherBytes, 0, cipherBytes.Length);
                        cs.Close();
                    }
                    cipherText = Encoding.Unicode.GetString(ms.ToArray());
                }
            }
            return cipherText;
        }

       
        //private const string HttpContext = "MS_HttpContext";
        //private const string RemoteEndpointMessage = "System.ServiceModel.Channels.RemoteEndpointMessageProperty";

        ////[HttpGet]
        ////[Route("api/Login/GetClientIpAddress")]
        //public static string GetClientIpAddress(this HttpRequestMessage request)
        //{
        //    if (request.Properties.ContainsKey(HttpContext))
        //    {
        //        dynamic ctx = request.Properties[HttpContext];
        //        if (ctx != null)
        //        {
        //            return ctx.Request.UserHostAddress;
        //        }
        //    }

        //    if (request.Properties.ContainsKey(RemoteEndpointMessage))
        //    {
        //        dynamic remoteEndpoint = request.Properties[RemoteEndpointMessage];
        //        if (remoteEndpoint != null)
        //        {
        //            return remoteEndpoint.Address;
        //        }
        //    }

        //    return null;
        //}

    }

}
