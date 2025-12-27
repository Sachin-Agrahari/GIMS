<%@ WebHandler Language="C#" Class="Handler" %>

using System;
using System.Web;
using System.IO;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Script.Services;
using System.Web.Services;
using Microsoft.ApplicationBlocks.Data;


public class Handler : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        // DataTable dt = new DataTable();

        if (context.Request.Files.Count > 0)
        {
            HttpFileCollection files = context.Request.Files;

            for (int i = 0; i < files.Count; i++)
            {
                HttpPostedFile file = files[i];

                string fname;
                if (HttpContext.Current.Request.Browser.Browser.ToUpper() == "IE" || HttpContext.Current.Request.Browser.Browser.ToUpper() == "INTERNETEXPLORER")
                {
                    string[] testfiles = file.FileName.Split(new char[] { '\\' });
                    fname = testfiles[testfiles.Length - 1];
                }
                else
                {
                    fname = file.FileName;
                }
                HttpPostedFile PostedFile = files[i];

                string extension = Path.GetExtension(file.FileName);
                var Actualfilename = files.AllKeys[i] + extension;


                string str = " update TT_Payment_Detail Set AttchedFileName ='" + Actualfilename + "'  where entryno ='" + files.AllKeys[i] + "'";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);


                var URL = context.Server.MapPath("~/UploadDocument/PaymentRequest/");
                bool exists = System.IO.Directory.Exists(URL);

                if (!exists)
                    System.IO.Directory.CreateDirectory(URL);

                //  var Actualfilename = MaxId + fname; // upload file rename 
                //create file path
                fname = System.IO.Path.Combine(URL, Actualfilename);
                if (File.Exists(fname)) //check if exit
                {
                    File.Delete(fname); // if exit then delete this file
                }
                file.SaveAs(fname); // then save this file

            }
        }
        context.Response.ContentType = "text/plain";
        context.Response.Write("Saved Successfully!");
    }

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }

}

