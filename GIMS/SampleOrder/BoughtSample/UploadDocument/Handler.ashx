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

        DataTable dt = new DataTable();

        string RefNo = context.Request.QueryString["RefNo"];
        string RefID = context.Request.QueryString["RefID"];

        string Desc = context.Request.QueryString["Desc"];
        string MainPic = context.Request.QueryString["MainPic"];

        string Type = "S", Uploderid = "0", DeleteFlag = "0";
        if (context.Request.QueryString["DeleteFlag"] != null)
            DeleteFlag = context.Request.QueryString["DeleteFlag"];

        if (context.Request.QueryString["Type"] != null)
            Type = context.Request.QueryString["Type"];

        if (context.Request.QueryString["Uploderid"] != null)
            Uploderid = context.Request.QueryString["Uploderid"];

        string ImgeNo = "";// context.Request.QueryString["ImgeNo"];
        int PicNo = 0;

        if (context.Request.Files.Count > 0)
        {
            HttpFileCollection files = context.Request.Files;
            for (int i = 0; i < files.Count; i++)
            {
                HttpPostedFile file = files[i];
                PicNo = i + 1;
                Update(file, RefNo, ImgeNo, RefID, Type, Uploderid, Desc, MainPic, 0, DeleteFlag);
            }
        }
        else
        {
            HttpPostedFile file = null;
            PicNo = PicNo + 1;
            Update(file, RefNo, ImgeNo, RefID, Type, Uploderid, Desc, MainPic, 1, DeleteFlag);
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

    #region Update Break
    [WebMethod]
    public static string Update(HttpPostedFile file, string RefNo, string PicNo, string RefID, string Type
        , string Uploderid, string Desc, string MainPic, int SaveType, string DeleteFlag)
    {
        int ret = 0;
        string str = "";
        try
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString);

            if (DeleteFlag == "1")
            {
                str = " Delete from Ol_SampleStyleImage where id =" + RefID + " ";
                SqlCommand cmd1 = new SqlCommand(str, con);
                con.Open();
                cmd1.ExecuteNonQuery();
                con.Close();
            }
            else
            {
                if (SaveType == 0)
                {
                    int length = file.ContentLength;

                    byte[] imgbyte = new byte[length];

                    HttpPostedFile img = file;

                    img.InputStream.Read(imgbyte, 0, length);

                    System.IO.MemoryStream myMemStream = new System.IO.MemoryStream(imgbyte);
                    System.Drawing.Image fullsizeImage = System.Drawing.Image.FromStream(myMemStream);
                    System.Drawing.Image newImage = fullsizeImage.GetThumbnailImage(720, 700, null, IntPtr.Zero);
                    System.IO.MemoryStream myResult = new System.IO.MemoryStream();
                    newImage.Save(myResult, System.Drawing.Imaging.ImageFormat.Gif);
                    imgbyte = myResult.ToArray();
                    if (Type == "B" && MainPic == "1")
                    {
                        str = " if not exists(Select * from style_specsheet where StyleId = " + RefNo + " ) ";
                        str += " insert into style_specsheet(StyleId,spec_sheet2,imageType,DTTM) values(" + RefNo + ",@pic,'I',GETDATE()) ";
                        str += " else update style_specsheet Set spec_sheet2 = @pic  where  StyleId = " + RefNo + " ";


                        SqlCommand cmd = new SqlCommand(str, con);
                        cmd.Parameters.Add(new SqlParameter("@pic", imgbyte));
                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }



                    if (RefID == "0")
                        str = " insert into Ol_SampleStyleImage(RefID,Pic,IType,Description) values(" + RefNo + ",@pic,'" + Type + "','" + Desc + "') ";
                    else
                    {
                        str = " update Ol_SampleStyleImage Set Pic=@pic,Description='" + Desc + "' where id =" + RefID + " ";
                    }

                    //str = "Update OL_TblSampleBuyerOrder set Pic" + PicNo + "=@pic  where Ref_No='" + RefNo + "'";
                    SqlCommand cmd1 = new SqlCommand(str, con);
                    cmd1.Parameters.Add(new SqlParameter("@pic", imgbyte));
                    con.Open();
                    cmd1.ExecuteNonQuery();
                    con.Close();
                }
                else
                {
                    str = " update Ol_SampleStyleImage Set Description='" + Desc + "' where id =" + RefID + " ";
                    SqlCommand cmd1 = new SqlCommand(str, con);
                    con.Open();
                    cmd1.ExecuteNonQuery();
                    con.Close();

                }
            }

        }
        catch
        {
        }
        return ret.ToString();
    }
    #endregion



}

