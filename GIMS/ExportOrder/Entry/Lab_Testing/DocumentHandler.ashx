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
        string RetVal = "0";
        string NewFileName = "";
        string virtualFolder = "";

        if (context.Request.Files.Count > 0)
        {
            HttpFileCollection files = context.Request.Files;

            for (int i = 0; i < files.Count; i++)
            {
                HttpPostedFile file = files[i];
                string[] fname;
                fname = file.FileName.Split('$');

                var RequestNo = fname[0];
                NewFileName = RequestNo;
                // virtualFolder = "~//ExportOrder/Entry/Lab_Testing/Doc//";

                virtualFolder = "~//GIMS_DOCUMENTS/LAB_Testing_Result//";
                HttpPostedFile PostedFile = files[i];

                string physicalFolder = HttpContext.Current.Server.MapPath(virtualFolder);

                string extension = Path.GetExtension(context.Request.Files.AllKeys[i]);
                string Filestring = string.Empty;
                if (File.Exists(physicalFolder + NewFileName + extension))
                {
                    File.Delete(physicalFolder + NewFileName + extension);

                    PostedFile.SaveAs(physicalFolder + NewFileName + extension);
                    Filestring = string.Empty;
                    Filestring = NewFileName + extension;
                    RetVal = "1";
                }
                if (extension != "")
                {
                    PostedFile.SaveAs(physicalFolder + NewFileName + extension);
                    Filestring = string.Empty;
                    Filestring = NewFileName + extension;
                    RetVal = "1";
                }
                else
                {
                    Filestring = "";
                }

            }
        }
        context.Response.ContentType = "text/plain";

        context.Response.Write(RetVal);
    }
    public bool IsReusable
    {
        get
        {
            return false;
        }

    }



}

