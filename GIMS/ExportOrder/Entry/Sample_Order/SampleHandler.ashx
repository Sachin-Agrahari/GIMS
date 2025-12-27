<%@ WebHandler Language="C#" Class="SampleHandler" %>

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

public class SampleHandler : IHttpHandler
{


    public void ProcessRequest(HttpContext context)
    {

        //  var abc = HttpContext.Current.Request.QueryString["id"].ToString(); //
        string str = "";

        var Keynumber = "";
        if (HttpContext.Current.Request.QueryString["KeyNumber"] != null)
            Keynumber = HttpContext.Current.Request.QueryString["KeyNumber"].ToString();

        var SrNo = "";
        if (HttpContext.Current.Request.QueryString["SrNo"] != null)
            SrNo = HttpContext.Current.Request.QueryString["SrNo"].ToString();

        DataTable dt = new DataTable();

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
                var Actualfilename = Keynumber + extension;
                if (SrNo != "")
                    Actualfilename = Keynumber + "_" + SrNo + extension;

                var URL = "";
                if (Keynumber != "")
                {
                    URL = context.Server.MapPath("~/GIMS_DOCUMENTS/SamplePattern/");// +"/" + Keynumber;
                    bool exists = System.IO.Directory.Exists(URL);

                    if (!exists)
                        System.IO.Directory.CreateDirectory(URL);
                    if (SrNo == "")
                        str = "update Export_Order Set DocumentName='" + Actualfilename + "'  where KEY_NUMBER  = '" + Keynumber + "'";
                    else if (SrNo == "1")
                        str = "update Export_Order Set DocumentName='" + Actualfilename + "'  where KEY_NUMBER  = '" + Keynumber + "'";
                    else if (SrNo == "2")
                        str = "update Export_Order Set DocumentName_2='" + Actualfilename + "'  where KEY_NUMBER  = '" + Keynumber + "'";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
                }
                //  var Actualfilename = MaxId + fname; // upload file rename 
                //create file path
                fname = System.IO.Path.Combine(URL, Actualfilename);
                if (File.Exists(fname)) //check if exit
                {
                    File.Delete(fname); // if exit then delete this file
                }
                file.SaveAs(fname); // then save this file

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

