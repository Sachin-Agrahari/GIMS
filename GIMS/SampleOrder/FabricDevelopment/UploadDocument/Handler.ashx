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
        try
        {
            var id = context.Request.QueryString["Tbid"].ToString();
            string str = "";
            str = "Select Img from VGEMS_LOG.dbo.Receive_Bill_Images  where id = " + id + " ";

            DataTable dtImg = new DataTable();
            dtImg = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            if (dtImg.Rows.Count > 0)
            {
                if (dtImg.Rows[0][0].ToString().Trim() != "")
                {
                    //context.Response.BinaryWrite((Byte[])dtImg.Rows[0][0]);
                    byte[] img = (byte[])dtImg.Rows[0]["Img"];
                    // byte[] img = (byte[])dtImg.Rows[0][0];
                    string s = System.Text.Encoding.ASCII.GetString(img);
                    context.Response.ContentType = "image/jpg";
                    context.Response.BinaryWrite(img);

                }
            }
        }
        catch { }

    }

    public bool IsReusable
    {
        get
        {
            return false;
        }

    }




}

