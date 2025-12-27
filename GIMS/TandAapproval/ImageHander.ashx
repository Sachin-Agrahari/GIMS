<%@ WebHandler Language="C#" Class="ImageHander" %>

using System;
using System.Web;
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
using System.IO;
using System.Data.SqlClient;
using System.Data;

public class ImageHander : IHttpHandler {

   
    public void ProcessRequest(HttpContext context)
    {
        var id = context.Request.QueryString["ImgID"].ToString();

        string str = "Select Img from ol_StyleMaterialImage where id =" + id + " ";
        System.Data.DataTable dtImg = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dtImg.Rows.Count > 0)
        {
            if (dtImg.Rows[0][0].ToString().Trim() != "")
            {
                //context.Response.BinaryWrite((Byte[])dtImg.Rows[0][0]);
                byte[] img = (byte[])dtImg.Rows[0]["Img"];

                System.IO.MemoryStream myMemStream = new System.IO.MemoryStream(img);
                System.Drawing.Image fullsizeImage = System.Drawing.Image.FromStream(myMemStream);
                System.Drawing.Image newImage = fullsizeImage.GetThumbnailImage(160, 140, null, IntPtr.Zero);
                System.IO.MemoryStream myResult = new System.IO.MemoryStream();
                newImage.Save(myResult, System.Drawing.Imaging.ImageFormat.Gif);  //Or whatever format you want.
                img = myResult.ToArray();  //Returns a new byte array.

                //context.Response.ContentType = "image/Jpeg";
                //ImageResize ir = new ImageResize();

                //// Load your image and perform any resizing here
                //ir.File = fullsizeImage;
                //if (USE_SIZE_FOR_HEIGHT)
                //    ir.Height = THUMBNAIL_SIZE;
                //else
                //    ir.Width = THUMBNAIL_SIZE;
                ////get the thumbnail
                //ir.GetThumbnail().Save(Response.OutputStream,
                //    System.Drawing.Imaging.ImageFormat.Jpeg);
                
                // byte[] img = (byte[])dtImg.Rows[0][0];
                string s = System.Text.Encoding.ASCII.GetString(img);
                context.Response.ContentType = "image/jpg";
                context.Response.BinaryWrite(img);
                
            }
        }
    }

    
 
    public bool IsReusable {
        get {
            return false;
        }
    }

}