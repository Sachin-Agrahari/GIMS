<%@ WebHandler Language="C#" Class="ImageHander" %>

using System;
using System.Web;
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
using System.IO;
using System.Data.SqlClient;
using System.Data;
using System.Drawing;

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
                System.Drawing.Image newImage = fullsizeImage.GetThumbnailImage(300, 300, null, IntPtr.Zero);
                System.IO.MemoryStream myResult = new System.IO.MemoryStream();
                newImage.Save(myResult, System.Drawing.Imaging.ImageFormat.Jpeg);  //Or whatever format you want.
                img = myResult.ToArray(); 
                
                // byte[] img = (byte[])dtImg.Rows[0][0];
                string s = System.Text.Encoding.ASCII.GetString(img);
                context.Response.ContentType = "image/jpg";
                context.Response.BinaryWrite(img);
                
            }

            //if (dtImg.Rows[0][0].ToString().Trim() != "")
            //{
            //    Bitmap original, resizedImage;

            //    try
            //    {
            //        using (FileStream fs = new System.IO.FileStream(imageLabel.Text, System.IO.FileMode.Open))
            //        {
            //            original = new Bitmap(fs);
            //        }

            //        byte[] img = (byte[])dtImg.Rows[0]["Img"];
            //        original = img;
            //        int rectHeight = 180;
            //        int rectWidth = 180;

            //        //if the image is squared set it's height and width to the smallest of the desired dimensions (our box). In the current example rectHeight<rectWidth
            //        if (original.Height == original.Width)
            //        {
            //            resizedImage = new Bitmap(original, rectHeight, rectHeight);
            //        }
            //        else
            //        {
            //            //calculate aspect ratio
            //            float aspect = original.Width / (float)original.Height;
            //            int newWidth, newHeight;

            //            //calculate new dimensions based on aspect ratio
            //            newWidth = (int)(rectWidth * aspect);
            //            newHeight = (int)(newWidth / aspect);

            //            //if one of the two dimensions exceed the box dimensions
            //            if (newWidth > rectWidth || newHeight > rectHeight)
            //            {
            //                //depending on which of the two exceeds the box dimensions set it as the box dimension and calculate the other one based on the aspect ratio
            //                if (newWidth > newHeight)
            //                {
            //                    newWidth = rectWidth;
            //                    newHeight = (int)(newWidth / aspect);
            //                }
            //                else
            //                {
            //                    newHeight = rectHeight;
            //                    newWidth = (int)(newHeight * aspect);
            //                }
            //            }
            //            resizedImage = new Bitmap(original, newWidth, newHeight);
            //        }
            //    }
            //    catch (Exception ex)
            //    {
                    
            //    }
            //}

        }
        
        
    }



    
 
    public bool IsReusable {
        get {
            return false;
        }
    }

}