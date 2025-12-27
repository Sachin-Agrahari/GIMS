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
        var id = context.Request.QueryString["Tbid"].ToString();
        //var PicNo = context.Request.QueryString["PicNo"].ToString();
        string str = "";

        //str = "Select CASE when spec_sheet2 IS NULL THEN spec_sheet else spec_sheet2 end  Img from style_specsheet where id =" + id + " ";

        str = "Select  spec_sheet2  Img from style_specsheet where id =" + id + " ";
        
        System.Data.DataTable dtImg = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        if (dtImg.Rows.Count > 0)
        {
            if (dtImg.Rows[0][0].ToString().Trim() != "")
            {
                //context.Response.BinaryWrite((Byte[])dtImg.Rows[0][0]);
                byte[] img = (byte[])dtImg.Rows[0]["Img"];

                System.IO.MemoryStream myMemStream = new System.IO.MemoryStream(img);
                System.Drawing.Image fullsizeImage = System.Drawing.Image.FromStream(myMemStream);
                System.Drawing.Image newImage = fullsizeImage.GetThumbnailImage(1000, 1000, null, IntPtr.Zero);
                System.IO.MemoryStream myResult = new System.IO.MemoryStream();
                newImage.Save(myResult, System.Drawing.Imaging.ImageFormat.Gif); 
                img = myResult.ToArray(); 
                
                string s = System.Text.Encoding.ASCII.GetString(img);
                context.Response.ContentType = "image/jpg";
                context.Response.BinaryWrite(img);

            }
        }


    }



    public bool IsReusable
    {
        get
        {
            return false;
        }
    }

}