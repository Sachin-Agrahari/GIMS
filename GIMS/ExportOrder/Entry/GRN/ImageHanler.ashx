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

        var FabricId = HttpContext.Current.Request.QueryString["FabricId"].ToString();
        var PrintId = HttpContext.Current.Request.QueryString["PrintId"].ToString();
        var ColourID = HttpContext.Current.Request.QueryString["ColourID"].ToString();
        var QualityId = HttpContext.Current.Request.QueryString["QualityId"].ToString();
        var Key_Number = HttpContext.Current.Request.QueryString["Key_Number"].ToString();
        var UOM = HttpContext.Current.Request.QueryString["UOM"].ToString();
        var Process = HttpContext.Current.Request.QueryString["Process"].ToString();
        var Style = HttpContext.Current.Request.QueryString["Style"].ToString();
        var LoginName = HttpContext.Current.Request.QueryString["LoginName"].ToString();
        var Import = HttpContext.Current.Request.QueryString["Import"].ToString();
        var GrnNo = HttpContext.Current.Request.QueryString["GrnNo"].ToString();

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

                if (extension.ToUpper() != ".jpg".ToUpper() && extension.ToUpper() != ".jpeg".ToUpper())
                {
                    context.Response.Write("only jpg format allowed");
                }
                else
                {
                    int length = 0;
                    length = file.ContentLength;
                    byte[] imgbyte = new byte[length];

                    file.InputStream.Read(imgbyte, 0, length);


                    //System.IO.MemoryStream myMemStream = new System.IO.MemoryStream(imgbyte);
                    //System.Drawing.Image fullsizeImage = System.Drawing.Image.FromStream(myMemStream);
                    //System.Drawing.Image newImage = fullsizeImage.GetThumbnailImage(720, 700, null, IntPtr.Zero);
                    //System.IO.MemoryStream myResult = new System.IO.MemoryStream();
                    //newImage.Save(myResult, System.Drawing.Imaging.ImageFormat.Gif);  //Or whatever format you want.
                    //imgbyte = myResult.ToArray();

                    string strcon = ConfigurationManager.ConnectionStrings["ConnectionString"].ToString();
                    SqlConnection connection = new SqlConnection(strcon);
                    connection.Open();
                    SqlCommand cmd = new SqlCommand("SP_ol_StyleMaterialImage", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Key_Number", Key_Number);
                    cmd.Parameters.AddWithValue("@hdMType", "F");
                    cmd.Parameters.AddWithValue("@hdMaterialID", FabricId);
                    cmd.Parameters.AddWithValue("@hdPrintID", PrintId);
                    cmd.Parameters.AddWithValue("@hdColorID", ColourID);
                    cmd.Parameters.AddWithValue("@hdAccType", 0);
                    cmd.Parameters.AddWithValue("@hdSize", "");
                    cmd.Parameters.AddWithValue("@lblPURUOM2", UOM);
                    cmd.Parameters.AddWithValue("@hdProcess", Process);
                    cmd.Parameters.AddWithValue("@LoginName", LoginName);
                    cmd.Parameters.AddWithValue("@DateTime", DateTime.Now.ToString("dd-MMM-yyyy"));
                    cmd.Parameters.AddWithValue("@imgbyte", imgbyte);
                    cmd.Parameters.AddWithValue("@QuaityID", (QualityId == "" ? "0" : QualityId));
                    cmd.Parameters.AddWithValue("@ID", 0);
                    cmd.Parameters.AddWithValue("@Import", Import);
                    cmd.Parameters.AddWithValue("@GrnNo", GrnNo);
                    string count = cmd.ExecuteScalar().ToString();
                    connection.Close();
                    context.Response.Write(count);
                    
                    //if (count >= 0)
                    //{
                    //   context.Response.Write("File Uploaded Successfully!");
                    //}
                    //else
                    //{

                    //}
                }
            }
        }
        context.Response.ContentType = "text/plain";
       // context.Response.Write("File Uploaded Successfully!");
    }
    public bool IsReusable
    {
        get
        {
            return false;
        }

    }



}

