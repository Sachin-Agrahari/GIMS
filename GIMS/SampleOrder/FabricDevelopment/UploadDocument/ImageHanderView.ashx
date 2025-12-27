<%@ WebHandler Language="C#" Class="ImageHander" %>

using System;
using System.Web;
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
using System.IO;
using System.Data.SqlClient;
using System.Data;

public class ImageHander : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        string RetVal = "0";
        if (context.Request.Files.Count > 0)
        {
            var GrnNo = context.Request.QueryString["GrnNo"].ToString();
            HttpFileCollection files = context.Request.Files;
            for (int i = 0; i < files.Count; i++)
            {
                HttpPostedFile file = files[i];
                string[] fname;
                fname = file.FileName.Split('~');

                var Buyer = fname[0];
                var fabric = fname[1];
               

                HttpPostedFile PostedFile = files[i];

                //  string extension = Path.GetExtension(file.FileName);
                int length = 0;
                length = file.ContentLength;
                byte[] imgbyte = new byte[length];

                file.InputStream.Read(imgbyte, 0, length);

                string strcon = ConfigurationManager.ConnectionStrings["ConnectionString"].ToString();
                SqlConnection connection = new SqlConnection(strcon);
                connection.Open();
                SqlCommand cmd = new SqlCommand("Sp_SaveFabricDesignImage", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Grn_No", GrnNo);
                cmd.Parameters.AddWithValue("@FabricID", fabric);
                cmd.Parameters.AddWithValue("@BuyerID", Buyer);
                cmd.Parameters.AddWithValue("@imgbyte", imgbyte);
                RetVal = cmd.ExecuteScalar().ToString();
                connection.Close();
                //    context.Response.Write(imgbyte);
            }
        }
        context.Response.ContentType = "text/plain";
        context.Response.Write(RetVal);
        
        //var id = context.Request.QueryString["Tbid"].ToString();
        //string str = "";
        //str = " Select Pic Img from Ol_SampleStyleImage where ID = " + id + " ";        
        //System.Data.DataTable dtImg = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        //if (dtImg.Rows.Count > 0)
        //{
        //    if (dtImg.Rows[0][0].ToString().Trim() != "")
        //    {
        //        //context.Response.BinaryWrite((Byte[])dtImg.Rows[0][0]);
        //        byte[] img = (byte[])dtImg.Rows[0]["Img"];
        //        // byte[] img = (byte[])dtImg.Rows[0][0];
        //        string s = System.Text.Encoding.ASCII.GetString(img);
        //        context.Response.ContentType = "image/jpg";
        //        context.Response.BinaryWrite(img);
        //    }
        //}


    }



    public bool IsReusable
    {
        get
        {
            return false;
        }
    }

}