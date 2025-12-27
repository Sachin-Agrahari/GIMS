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
        var PicNo = context.Request.QueryString["PicNo"].ToString();
        string str = "";
        if (PicNo == "1")
            str = "Select Pic1 Img from OL_TblSampleBuyerOrder where id =" + id + " ";
        else if (PicNo == "2")
            str = "Select Pic2 Img from OL_TblSampleBuyerOrder where id =" + id + " ";
        else
            str = "Select Pic3 Img from OL_TblSampleBuyerOrder where id =" + id + " ";

        System.Data.DataTable dtImg = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        if (dtImg.Rows.Count > 0)
        {
            if (dtImg.Rows[0][0].ToString().Trim() != "")
            {
                //context.Response.BinaryWrite((Byte[])dtImg.Rows[0][0]);
                byte[] img = (byte[])dtImg.Rows[0]["Img"];
                // byte[] img = (byte[])dtImg.Rows[0][0];

                //System.IO.MemoryStream myMemStream = new System.IO.MemoryStream(img);
                //System.Drawing.Image fullsizeImage = System.Drawing.Image.FromStream(myMemStream);
                //System.Drawing.Image newImage = fullsizeImage.GetThumbnailImage(1000, 1000, null, IntPtr.Zero);
                //System.IO.MemoryStream myResult = new System.IO.MemoryStream();
                //newImage.Save(myResult, System.Drawing.Imaging.ImageFormat.Gif);  //Or whatever format you want.
                //img = myResult.ToArray(); 
                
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