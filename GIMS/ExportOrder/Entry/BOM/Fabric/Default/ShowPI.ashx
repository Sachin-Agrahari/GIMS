<%@ WebHandler Language="C#" Class="ShowPI" %>
using System;
using System.Web;
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
using System.IO;
using System.Data.SqlClient;
using System.Data;


public class ShowPI : IHttpHandler
{


    public void ProcessRequest(HttpContext context)
    {
        var Style_Fab_ID = "0";
        if (context.Request.QueryString["ImgID"] != null)
            Style_Fab_ID = context.Request.QueryString["ImgID"].ToString();

        var Key_Number = "";
        if (context.Request.QueryString["Key_Number"] != null)
            Key_Number = context.Request.QueryString["Key_Number"].ToString();

        //  var FileExt = context.Request.QueryString["FileExtension"].ToString();

        string str = "";
        if (Key_Number == "")
            str = "Select Pdf_Data,FileExtension from Style_fabric_PI where Style_Fab_ID =" + Style_Fab_ID + " ";
        else
        {
            str = "  Select Pdf_Data,FileExtension from Style_fabric_PI  ";
            str += "  where isnull(cast(Pdf_Data as varchar),'')<>'0' and isnull(FileExtension,'')<>'' and Style_Fab_ID =(Select id from Style_fabric where  Style_Ref_id =( ";
            str += " Select top 1 Style_Ref_Id from Style_Ref_Key_Tag where Key_Number in(select item from dbo.split('" + Key_Number + "',',')))) ";
        }
        DataTable dtImg = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];




        if (dtImg.Rows.Count > 0)
        {
            var FileExt = dtImg.Rows[0]["FileExtension"];

            byte[] img = (byte[])dtImg.Rows[0]["Pdf_Data"];
            string s = System.Text.Encoding.ASCII.GetString(img);
            context.Response.ContentType = "application/" + FileExt;
            context.Response.AddHeader("Content-Disposition", "attachment; filename=myfile." + FileExt);
            context.Response.BinaryWrite(img);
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