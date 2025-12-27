<%@ WebHandler Language="C#" Class="UploadMaterialDocHandler" %>

using System;
using System.Web;
using System.IO;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Script.Services;
using System.Web.Services;
using Microsoft.ApplicationBlocks.Data;
using System.Drawing;

public class UploadMaterialDocHandler : IHttpHandler
{


    public void ProcessRequest(HttpContext context)
    {

        //  var abc = HttpContext.Current.Request.QueryString["id"].ToString(); //
        string str = "";
        var id = HttpContext.Current.Request.QueryString["ID"].ToString();
        var Key_Number = "";
        if (HttpContext.Current.Request.QueryString["Key_Number"] != null)
            Key_Number = HttpContext.Current.Request.QueryString["Key_Number"].ToString();


        DataTable dt = new DataTable();
        // Get tabele ID base create upload file rename
        //string MaxId = (SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text
        //    , "select max(id) from ol_tblStyleDocument")).ToString();

        string MaxId = id;
        if (context.Request.Files.Count > 0)
        {
            HttpFileCollection files = context.Request.Files;
            for (int i = 0; i < files.Count; i++)
            {
                HttpPostedFile file = files[i];
                string fname;
                if (HttpContext.Current.Request.Browser.Browser.ToUpper() == "IE" || HttpContext.Current.Request.Browser.Browser.ToUpper() == "INTERNETEXPLORER")
                {
                    string[] testfiles = file.FileName.Split(new char[] { '\\' });
                    fname = testfiles[testfiles.Length - 1];
                }
                else
                {
                    fname = file.FileName;
                }
                HttpPostedFile PostedFile = files[i];

                string extension = Path.GetExtension(file.FileName);
                var Actualfilename = MaxId + extension;

                var URL = "";


                URL = context.Server.MapPath("~/UploadDocument/Uploadfile/") + "/" + Key_Number;
                bool exists = System.IO.Directory.Exists(URL);

                if (!exists)
                    System.IO.Directory.CreateDirectory(URL);


                //  var Actualfilename = MaxId + fname; // upload file rename 
                //create file path
                fname = System.IO.Path.Combine(URL, Actualfilename);
                if (File.Exists(fname)) //check if exit
                {
                    File.Delete(fname); // if exit then delete this file
                }
                file.SaveAs(fname); // then save this file

                str = "update Ol_OrderSpecification Set ImageFileName='" + Actualfilename + "'  where ID  = " + id + "";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

                var MaterialID = "";
                if (HttpContext.Current.Request.QueryString["MaterialID"] != null)
                    MaterialID = HttpContext.Current.Request.QueryString["MaterialID"].ToString();

                var MaterialType = "";
                if (HttpContext.Current.Request.QueryString["MaterialType"] != null)
                    MaterialType = HttpContext.Current.Request.QueryString["MaterialType"].ToString();

                var PrintID = "";
                if (HttpContext.Current.Request.QueryString["PrintID"] != null)
                    PrintID = HttpContext.Current.Request.QueryString["PrintID"].ToString();

                var ColorID = "";
                if (HttpContext.Current.Request.QueryString["ColorID"] != null)
                    ColorID = HttpContext.Current.Request.QueryString["ColorID"].ToString();

                var Size = "";
                if (HttpContext.Current.Request.QueryString["Size"] != null)
                    Size = HttpContext.Current.Request.QueryString["Size"].ToString();

                var AccType = "";
                if (HttpContext.Current.Request.QueryString["AccType"] != null)
                    AccType = HttpContext.Current.Request.QueryString["AccType"].ToString();


                var QualityID = "";
                if (HttpContext.Current.Request.QueryString["QualityID"] != null)
                    QualityID = HttpContext.Current.Request.QueryString["QualityID"].ToString();

                var Process = "";
                if (HttpContext.Current.Request.QueryString["Process"] != null)
                    Process = HttpContext.Current.Request.QueryString["Process"].ToString();


                if (MaterialType == "A")
                {
                    str = " update Grn_acc set ImageFileName = '" + Actualfilename + "' where Key_NUmber = '" + Key_Number + "' and Accessory = " + MaterialID + " ";
                    str += " and [Type] = " + AccType + " and [Size] = " + Size + " and [Colour] = " + ColorID + "  ";
                    str += " and Process  = '" + Process + "'";
                }
                else
                {
                    str = " update Grn_Fab set ImageFileName = '" + Actualfilename + "' where Key_NUmber = '" + Key_Number + "' and Fabric = " + MaterialID + " ";
                    str += " and [Print] = " + PrintID + " and [Colour] = " + ColorID + " and [Quality] = " + QualityID + "  ";
                    str += " and case when isnull(ProcessWF,'') = '' then Process else ProcessWF end = '" + Process + "'";
                }
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            }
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



}

