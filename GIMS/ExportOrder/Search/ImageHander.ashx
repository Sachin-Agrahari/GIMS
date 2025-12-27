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
        var id = "";
        var StyleID = "";
        if (context.Request.QueryString["ImgID"] != null)
        {
            id = context.Request.QueryString["ImgID"].ToString();
        }
        if (context.Request.QueryString["StyleID"] != null)
        {
            StyleID = context.Request.QueryString["StyleID"].ToString();
        }
        string str = "select isnull(spec_sheet2,spec_sheet) spec_sheet from style_specsheet where id=" + id + "";
        if (StyleID != "")
            str = "select isnull(spec_sheet2,spec_sheet) spec_sheet from style_specsheet where StyleID=" + StyleID + "";
        System.Data.DataTable dtImg = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dtImg.Rows.Count > 0)
        {
            if (dtImg.Rows[0][0].ToString().Trim() != "")
            {
                //context.Response.BinaryWrite((Byte[])dtImg.Rows[0][0]);
                byte[] img = (byte[])dtImg.Rows[0]["spec_sheet"];
                // byte[] img = (byte[])dtImg.Rows[0][0];
                string s = System.Text.Encoding.ASCII.GetString(img);
                context.Response.ContentType = "image/jpg";
                context.Response.BinaryWrite(img);

            }
            else
            {
                context.Response.Write("Image Not Found");
            }
        }
        else
        {
            context.Response.Write("Image Not Found");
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