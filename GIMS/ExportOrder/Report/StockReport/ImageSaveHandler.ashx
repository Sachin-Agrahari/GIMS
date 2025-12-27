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

        var Accessory = HttpContext.Current.Request.QueryString["Accessory"].ToString();
        var AccType = HttpContext.Current.Request.QueryString["AccType"].ToString();
        var AccSize = HttpContext.Current.Request.QueryString["AccSize"].ToString();
        var AccColour = HttpContext.Current.Request.QueryString["AccColour"].ToString();
        var HLoginName = HttpContext.Current.Request.QueryString["HLoginName"].ToString();
        var AccProcess = HttpContext.Current.Request.QueryString["AccProcess"].ToString();
        var Import = HttpContext.Current.Request.QueryString["Import"].ToString();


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
                int length = 0;
                length = file.ContentLength;
                byte[] imgbyte = new byte[length];

                file.InputStream.Read(imgbyte, 0, length);


                System.IO.MemoryStream myMemStream = new System.IO.MemoryStream(imgbyte);
                System.Drawing.Image fullsizeImage = System.Drawing.Image.FromStream(myMemStream);
                System.Drawing.Image newImage = fullsizeImage.GetThumbnailImage(720, 700, null, IntPtr.Zero);
                System.IO.MemoryStream myResult = new System.IO.MemoryStream();
                newImage.Save(myResult, System.Drawing.Imaging.ImageFormat.Gif);  //Or whatever format you want.
                imgbyte = myResult.ToArray();

                string strcon = ConfigurationManager.ConnectionStrings["ConnectionString"].ToString();
                SqlConnection connection = new SqlConnection(strcon);
                connection.Open();
                SqlCommand cmd = new SqlCommand("SP_ol_StyleMaterialImage", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Key_Number", "");
                cmd.Parameters.AddWithValue("@hdMType", "A");
                cmd.Parameters.AddWithValue("@hdMaterialID", Accessory);
                cmd.Parameters.AddWithValue("@hdPrintID", 0);
                cmd.Parameters.AddWithValue("@hdColorID", AccColour);
                cmd.Parameters.AddWithValue("@hdAccType", AccType);
                cmd.Parameters.AddWithValue("@hdSize", AccSize);
                cmd.Parameters.AddWithValue("@lblPURUOM2", "");
                cmd.Parameters.AddWithValue("@hdProcess", AccProcess);
                cmd.Parameters.AddWithValue("@LoginName", HLoginName);
                cmd.Parameters.AddWithValue("@DateTime", DateTime.Now.ToString("dd-MMM-yyyy"));
                cmd.Parameters.AddWithValue("@imgbyte", imgbyte);
                cmd.Parameters.AddWithValue("@QuaityID", 0);
                cmd.Parameters.AddWithValue("@ID", 0);
                cmd.Parameters.AddWithValue("@Import", Import);
                int count = cmd.ExecuteNonQuery();
                connection.Close();
                if (count == 1)
                {
                    context.Response.Write("1");
                }
                else
                {
                    context.Response.Write("0");
                }
            }
        }
        context.Response.ContentType = "text/plain";
        //   context.Response.Write("File Uploaded Successfully!");
    }
    public bool IsReusable
    {
        get
        {
            return false;
        }

    }



}

