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
            var ReportType = "0";
            var MatType = "A";

            if (context.Request.QueryString["ReportType"] != null)
            {
                ReportType = context.Request.QueryString["ReportType"];
            }
            if (context.Request.QueryString["MatType"] != null)
            {
                MatType = context.Request.QueryString["MatType"];
            }

            for (int i = 0; i < files.Count; i++)
            {
                HttpPostedFile file = files[i];
                string[] fname;
                fname = file.FileName.Split('$');



                if (ReportType == "0")
                {
                    var PO_no = fname[0];
                    var Keyno = fname[1];
                    var BuyerID = fname[2];
                    var StyleID = fname[3];
                    var ItemID = fname[4];
                    var TypeID = fname[5];
                    var SizeID = fname[6];
                    var ColorID = fname[7];


                    NewFileName = PO_no + Keyno + ItemID + TypeID + SizeID + ColorID;
                    if (MatType == "A")
                        virtualFolder = "~//GIMS_DOCUMENTS//Budgeting_PO_Approval//"; // ~//ApprovalPO_Bud//";
                    else
                        virtualFolder = "~//GIMS_DOCUMENTS//Budgeting_POfab_Approval//"; //"~//ApprovalPO_BudFab//";

                }
                else if (ReportType == "1")
                {
                    var GrnNo = fname[0];
                    var PO_NO = fname[1];
                    var StyleNo = fname[2];
                    var buyer = fname[3];
                    //   var Item = fname[4];

                    NewFileName = GrnNo + PO_NO + StyleNo + buyer;
                    virtualFolder = "~//GIMS_DOCUMENTS//Budgeting_GRN_Approval//"; //"~//ApprovalGRN_Bud//";
                }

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

