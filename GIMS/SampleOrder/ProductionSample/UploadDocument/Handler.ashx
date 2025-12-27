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


            //str = "insert into style_specsheet(StyleId,spec_sheet2,imagetype,DTTM)";
            //str += "values(@StyleId,@spec_sheet2,'I',getdate())";

            str = "if Exists (Select * from  style_specsheet where Styleid =@StyleId)";
            str += " begin ";
            str += "    update  style_specsheet Set spec_sheet2 = @spec_sheet2,DTTM=getdate() where Styleid =@StyleId";
            str += " end ";
            str += " else begin ";
            str += "    insert into style_specsheet(StyleId,spec_sheet2,imagetype,DTTM) values(@StyleId,@spec_sheet2,'I',getdate())";
            str += " end";

            SqlCommand cmd = new SqlCommand(str, con);
            cmd.CommandType = CommandType.Text;            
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

