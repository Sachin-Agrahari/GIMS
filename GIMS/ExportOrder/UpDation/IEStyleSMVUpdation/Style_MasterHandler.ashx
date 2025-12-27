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

        var Buyer = HttpContext.Current.Request.QueryString["Buyer"].ToString();
        var Style = HttpContext.Current.Request.QueryString["Style"].ToString();
        var StyleDesc = HttpContext.Current.Request.QueryString["StyleDesc"].ToString();
        var StyleDesign = HttpContext.Current.Request.QueryString["StyleDesign"].ToString();
        var StyleAlias = HttpContext.Current.Request.QueryString["StyleAlias"].ToString();
        var StyleCat = HttpContext.Current.Request.QueryString["StyleCat"].ToString();
        var PCDDays = HttpContext.Current.Request.QueryString["PCDDays"].ToString();
        var GroupName = HttpContext.Current.Request.QueryString["GroupName"].ToString();
        var SamplingMerchant = HttpContext.Current.Request.QueryString["SamplingMerchant"].ToString();
        var ProductionMerchant = HttpContext.Current.Request.QueryString["ProductionMerchant"].ToString();

        byte[] imgbyte1 = new byte[0];
        byte[] imgbyte2 = new byte[0];
        imgbyte1 = null;
        imgbyte2 = null;
        int length1 = 0, length2 = 0;
        if (context.Request.Files.Count > 0)
        {
            HttpFileCollection files = context.Request.Files;
            HttpPostedFile file1 = null;
            HttpPostedFile file2 = null;


            string fname1, fname2;

            file1 = files[0];
            if (file1 != null)
            {
                if (file1.FileName.ToUpper() == "FILES1")
                {
                    if (HttpContext.Current.Request.Browser.Browser.ToUpper() == "IE" || HttpContext.Current.Request.Browser.Browser.ToUpper() == "INTERNETEXPLORER")
                    {
                        string[] testfiles1 = file1.FileName.Split(new char[] { '\\' });
                        fname1 = testfiles1[testfiles1.Length - 1];
                    }
                    else
                    {
                        fname1 = file1.FileName;
                    }

                    HttpPostedFile PostedFile1 = files[0];
                    string extension1 = Path.GetExtension(file1.FileName);


                    length1 = file1.ContentLength;

                    imgbyte1 = new byte[length1];
                    file1.InputStream.Read(imgbyte1, 0, length1);

                    //System.IO.MemoryStream myMemStream1 = new System.IO.MemoryStream(imgbyte1);
                    //System.Drawing.Image fullsizeImage1 = System.Drawing.Image.FromStream(myMemStream1);
                    //System.Drawing.Image newImage1 = fullsizeImage1.GetThumbnailImage(720, 700, null, IntPtr.Zero);
                    //System.IO.MemoryStream myResult1 = new System.IO.MemoryStream();
                    //newImage1.Save(myResult1, System.Drawing.Imaging.ImageFormat.Gif);  //Or whatever format you want.
                    //imgbyte1 = myResult1.ToArray();


                }

                file2 = files[0];

                if (file2 != null)
                {
                    if (file2.FileName.ToUpper() == "FILES2")
                    {

                        if (HttpContext.Current.Request.Browser.Browser.ToUpper() == "IE" || HttpContext.Current.Request.Browser.Browser.ToUpper() == "INTERNETEXPLORER")
                        {
                            string[] testfiles2 = file2.FileName.Split(new char[] { '\\' });
                            fname2 = testfiles2[testfiles2.Length - 1];
                        }
                        else
                        {
                            fname2 = file2.FileName;

                        }

                        HttpPostedFile PostedFile2 = files[0];
                        string extension2 = Path.GetExtension(file2.FileName);
                        length2 = file2.ContentLength;
                        imgbyte2 = new byte[length2];
                        file2.InputStream.Read(imgbyte2, 0, length2);

                        //System.IO.MemoryStream myMemStream2 = new System.IO.MemoryStream(imgbyte2);
                        //System.Drawing.Image fullsizeImage2 = System.Drawing.Image.FromStream(myMemStream2);
                        //System.Drawing.Image newImage2 = fullsizeImage2.GetThumbnailImage(720, 700, null, IntPtr.Zero);
                        //System.IO.MemoryStream myResult2 = new System.IO.MemoryStream();
                        //newImage2.Save(myResult2, System.Drawing.Imaging.ImageFormat.Gif);  //Or whatever format you want.
                        //imgbyte2 = myResult2.ToArray();


                    }
                }


            }
            if (files.Count > 1)
            {
                file2 = files[1];

                if (file2 != null)
                {
                    if (file2.FileName.ToUpper() == "FILES2")
                    {

                        if (HttpContext.Current.Request.Browser.Browser.ToUpper() == "IE" || HttpContext.Current.Request.Browser.Browser.ToUpper() == "INTERNETEXPLORER")
                        {
                            string[] testfiles2 = file2.FileName.Split(new char[] { '\\' });
                            fname2 = testfiles2[testfiles2.Length - 1];
                        }
                        else
                        {
                            fname2 = file2.FileName;

                        }

                        HttpPostedFile PostedFile2 = files[1];
                        string extension2 = Path.GetExtension(file2.FileName);
                        length2 = file2.ContentLength;
                        imgbyte2 = new byte[length2];
                        file2.InputStream.Read(imgbyte2, 0, length2);

                        //System.IO.MemoryStream myMemStream2 = new System.IO.MemoryStream(imgbyte2);
                        //System.Drawing.Image fullsizeImage2 = System.Drawing.Image.FromStream(myMemStream2);
                        //System.Drawing.Image newImage2 = fullsizeImage2.GetThumbnailImage(720, 700, null, IntPtr.Zero);
                        //System.IO.MemoryStream myResult2 = new System.IO.MemoryStream();
                        //newImage2.Save(myResult2, System.Drawing.Imaging.ImageFormat.Gif);  //Or whatever format you want.
                        //imgbyte2 = myResult2.ToArray();
                    }
                }

            }




            //if (file1 != null)
            //{
            //    if (file1.FileName.ToUpper() == "FILES2")
            //    {

            //        file2 = files[1];
            //        if (HttpContext.Current.Request.Browser.Browser.ToUpper() == "IE" || HttpContext.Current.Request.Browser.Browser.ToUpper() == "INTERNETEXPLORER")
            //        {
            //            string[] testfiles2 = file2.FileName.Split(new char[] { '\\' });
            //            fname2 = testfiles2[testfiles2.Length - 1];
            //        }
            //        else
            //        {
            //            fname2 = file2.FileName;

            //        }

            //        if (fname2.ToUpper() == "FILES2")
            //        {
            //            HttpPostedFile PostedFile2 = files[1];
            //            string extension2 = Path.GetExtension(file2.FileName);
            //            length2 = file2.ContentLength;
            //            imgbyte2 = new byte[length2];
            //            file2.InputStream.Read(imgbyte2, 0, length2);
            //        }
            //        //System.IO.MemoryStream myMemStream2 = new System.IO.MemoryStream(imgbyte2);
            //        //System.Drawing.Image fullsizeImage2 = System.Drawing.Image.FromStream(myMemStream2);
            //        //System.Drawing.Image newImage2 = fullsizeImage2.GetThumbnailImage(720, 700, null, IntPtr.Zero);
            //        //System.IO.MemoryStream myResult2 = new System.IO.MemoryStream();
            //        //newImage2.Save(myResult2, System.Drawing.Imaging.ImageFormat.Gif);  //Or whatever format you want.
            //        //imgbyte2 = myResult2.ToArray();
            //    }
            //}
        }

        string strcon = ConfigurationManager.ConnectionStrings["ConnectionString"].ToString();
        SqlConnection connection = new SqlConnection(strcon);
        connection.Open();

        int count = 0;

        SqlCommand cmd = new SqlCommand("OL_SPInser_Style", connection);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@BuyerId", Buyer);
        cmd.Parameters.AddWithValue("@StyleNo", Style);
        cmd.Parameters.AddWithValue("@StyleDesc", StyleDesc);
        cmd.Parameters.AddWithValue("@StyleDesign", StyleDesign);
        cmd.Parameters.AddWithValue("@StyleAlias", StyleAlias);
        cmd.Parameters.AddWithValue("@StyleCat", StyleCat);
        cmd.Parameters.AddWithValue("@Days", PCDDays);
        cmd.Parameters.AddWithValue("@GrpName", GroupName);
        cmd.Parameters.AddWithValue("@SampMName", SamplingMerchant);
        cmd.Parameters.AddWithValue("@ProdMName", ProductionMerchant);
        cmd.Parameters.AddWithValue("@Image1", imgbyte1);
        cmd.Parameters.AddWithValue("@Image2", imgbyte2);
        cmd.Parameters.AddWithValue("@noOfDays", PCDDays);
        cmd.Parameters.AddWithValue("@ImageOnly", 1);
        count = cmd.ExecuteNonQuery();

        connection.Close();

        context.Response.ContentType = "text/plain";
        context.Response.Write(count);

    }
    public bool IsReusable
    {
        get
        {
            return false;
        }

    }



}

