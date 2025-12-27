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

        //  var Style_Fab_Acc_ID = HttpContext.Current.Request.QueryString["Style_Fab_Acc_ID"].ToString();
        //  var Fileextension = HttpContext.Current.Request.QueryString["extension"].ToString();

        string RetVal = "0";
        if (context.Request.Files.Count > 0)
        {
            HttpFileCollection files = context.Request.Files;
            for (int i = 0; i < files.Count; i++)
            {
                HttpPostedFile file = files[i];
                string[] fname;
                fname = file.FileName.Split('$');

                var Keyno = fname[0];
                var fabric = fname[1];
                var print = fname[2];
                var Colour = fname[3];
                var quality = fname[4];
                var width = fname[5];
                var fabric_type = fname[6];
                var cutting_avg = fname[7];
                var fabric_process = fname[8];
                var ProcessVal = fname[9];
                var ConsumptionUnit = fname[10];
                var Punitval = fname[11];
                var Iunit = fname[12];
                var Purchase_Type = fname[13];
                var required_FOR = fname[14];
                var ProcessId = fname[15];
                var Style_Fab_Acc_ID = fname[16];
                var Fileextension = fname[17];

                HttpPostedFile PostedFile = files[i];

                //  string extension = Path.GetExtension(file.FileName);
                int length = 0;
                length = file.ContentLength;
                byte[] imgbyte = new byte[length];

                file.InputStream.Read(imgbyte, 0, length);

                string strcon = ConfigurationManager.ConnectionStrings["ConnectionString"].ToString();
                SqlConnection connection = new SqlConnection(strcon);
                connection.Open();
                SqlCommand cmd = new SqlCommand("Ol_AttachPI", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@KeyNo", Keyno);
                cmd.Parameters.AddWithValue("@fabric", fabric);
                cmd.Parameters.AddWithValue("@print", print);
                cmd.Parameters.AddWithValue("@Colour", Colour);
                cmd.Parameters.AddWithValue("@quality", quality);
                cmd.Parameters.AddWithValue("@width", width);
                cmd.Parameters.AddWithValue("@fabric_type", fabric_type);
                cmd.Parameters.AddWithValue("@cutting_avg", cutting_avg);
                cmd.Parameters.AddWithValue("@fabric_process", fabric_process);
                cmd.Parameters.AddWithValue("@ProcessVal", ProcessVal);
                cmd.Parameters.AddWithValue("@ConsumptionUnit", ConsumptionUnit);
                cmd.Parameters.AddWithValue("@Punitval", Punitval);
                cmd.Parameters.AddWithValue("@Iunit", Iunit);
                cmd.Parameters.AddWithValue("@Purchase_Type", Purchase_Type);
                cmd.Parameters.AddWithValue("@required_FOR", required_FOR);
                cmd.Parameters.AddWithValue("@ProcessId", ProcessId);
                cmd.Parameters.AddWithValue("@Style_Fab_Acc_ID", Style_Fab_Acc_ID);
                cmd.Parameters.AddWithValue("@extension", Fileextension);
                cmd.Parameters.AddWithValue("@imgbyte", imgbyte);
                RetVal = cmd.ExecuteScalar().ToString();
                connection.Close();


                //    context.Response.Write(imgbyte);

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

