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

        DataTable dt = new DataTable();


        if (context.Request.Files.Count > 0)
        {
            HttpFileCollection files = context.Request.Files;

            
            string RefNo = context.Request.QueryString["RefNo"];
            string ImgeNo = context.Request.QueryString["ImgeNo"];
            string Compcode = context.Request.QueryString["Compcode"];
            
            int PicNo = 0;
            for (int i = 0; i < files.Count; i++)
            {
                HttpPostedFile file = files[i];
                PicNo = i + 1;
                Update(file, RefNo, ImgeNo, Compcode);

            }
        }
        context.Response.ContentType = "text/plain";
        context.Response.Write("File Uploaded Successfully!");
    }
    public bool IsReusable
    {
        get
        {
            return false;
        }

    }

    #region Update Break
    [WebMethod]
    public static string Update(HttpPostedFile file, string RefNo, string PicNo,string Compcode)
    {
        int ret = 0;
        string str = "";
        try
        {
            int length = file.ContentLength;

            byte[] imgbyte = new byte[length];

            HttpPostedFile img = file;

            img.InputStream.Read(imgbyte, 0, length);


            System.IO.MemoryStream myMemStream = new System.IO.MemoryStream(imgbyte);
            System.Drawing.Image fullsizeImage = System.Drawing.Image.FromStream(myMemStream);
            System.Drawing.Image newImage = fullsizeImage.GetThumbnailImage(720, 700, null, IntPtr.Zero);
            System.IO.MemoryStream myResult = new System.IO.MemoryStream();
            newImage.Save(myResult, System.Drawing.Imaging.ImageFormat.Gif);
            imgbyte = myResult.ToArray();

            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString);
            str = "Update OL_TblSampleBuyerOrder set Pic" + PicNo + "=@pic  where Ref_No='" + RefNo + "' and Compcode ='" + Compcode + "'";
            SqlCommand cmd = new SqlCommand(str, con);
            cmd.Parameters.Add(new SqlParameter("@pic", imgbyte));
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();


        }
        catch
        {
        }
        return ret.ToString();
    }
    #endregion



}

