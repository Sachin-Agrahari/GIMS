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
        var no = context.Request.QueryString["No"].ToString();

        string str = "Select Url_" + no + " from Ol_SampleDefect_and_Solution where id =" + id + " ";
        System.Data.DataTable dtImg = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dtImg.Rows.Count > 0)
        {
            if (dtImg.Rows[0][0].ToString().Trim() != "")
            {
                var imagepath = "http://" + HttpContext.Current.Request.Url.Authority + "/GIMS_DOCUMENTS/SampleDefectSolution/" + dtImg.Rows[0][0].ToString();
                // iTextSharp.text.Image imgURL = iTextSharp.text.Image.GetInstance(imagepath);

                var webClient = new System.Net.WebClient();
                byte[] img = webClient.DownloadData(imagepath);
                
                //context.Response.BinaryWrite((Byte[])dtImg.Rows[0][0]);
               // byte[] img = (byte[])dtImg.Rows[0]["Img"];

                System.IO.MemoryStream myMemStream = new System.IO.MemoryStream(img);
                System.Drawing.Image fullsizeImage = System.Drawing.Image.FromStream(myMemStream);
                System.Drawing.Image newImage = fullsizeImage.GetThumbnailImage(500, 500, null, IntPtr.Zero);
                System.IO.MemoryStream myResult = new System.IO.MemoryStream();
                newImage.Save(myResult, System.Drawing.Imaging.ImageFormat.Gif);  //Or whatever format you want.
                img = myResult.ToArray(); 
                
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