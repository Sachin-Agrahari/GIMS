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
            string Style = context.Request.QueryString["Style"];
            HttpPostedFile file = files[0];
            Update(file, Style);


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
    public static string Update(HttpPostedFile file, string CurrStyle)
    {
        int ret = 0;
        string str = "";
        try
        {
            int length = file.ContentLength;

            byte[] imgbyte = new byte[length];

            HttpPostedFile img = file;

            img.InputStream.Read(imgbyte, 0, length);

            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString);           
            str = "insert into style_specsheet(StyleId,spec_sheet2)";
            str += "values(@StyleId,@spec_sheet2)";


            SqlCommand cmd = new SqlCommand("OL_SPSaveProdSampleImage", con);
            cmd.CommandType = CommandType.StoredProcedure;            
            cmd.Parameters.Add(new SqlParameter("@StyleId", CurrStyle));
            cmd.Parameters.Add(new SqlParameter("@spec_sheet2", imgbyte));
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

