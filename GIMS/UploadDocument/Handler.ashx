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
using System.Drawing;

public class Handler : IHttpHandler
{


    public void ProcessRequest(HttpContext context)
    {

        //  var abc = HttpContext.Current.Request.QueryString["id"].ToString(); //
        string str = "";
        var id = HttpContext.Current.Request.QueryString["id"].ToString();
        var Keynumber = "";
        if (HttpContext.Current.Request.QueryString["Keynumber"] != null)
            Keynumber = HttpContext.Current.Request.QueryString["Keynumber"].ToString();

        var RequestID = "0";
        if (HttpContext.Current.Request.QueryString["RequestID"] != null)
            RequestID = HttpContext.Current.Request.QueryString["RequestId"].ToString();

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
                if (RequestID == "0")
                {

                    URL = context.Server.MapPath("~/UploadDocument/Uploadfile/") + "/" + Keynumber;
                    bool exists = System.IO.Directory.Exists(URL);

                    if (!exists)
                        System.IO.Directory.CreateDirectory(URL);

                    str = "update ol_tblStyleDocument Set DocPath='" + Actualfilename + "'  where ID  = " + id + "";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

                }
                else
                {

                    URL = context.Server.MapPath("~/GIMS_DOCUMENTS/ItemRate/");// +"/" + Keynumber;
                    bool exists = System.IO.Directory.Exists(URL);

                    if (!exists)
                        System.IO.Directory.CreateDirectory(URL);

                    str = "update tblRateUpload Set AttachmentPath='" + Actualfilename + "'  where ID  = " + id + "";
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



                str = "  Select PR.N_CompCode,S.Buyer,S.Styleno,S.OrderQty,S.Shipped_Quantity,C.Fresh_First_Audit,C.Fresh_Second_Audit,D.StyleID,D.Key_number,D.DocPath,D.ID,C.Reject_Audit ";
                str += " From ol_tblStyleDocument D ";
                str += "    Left Join Costing_Surplus C on C.Key_Number = D.Key_number and C.Style = D.StyleID ";
                str += "    Left Join VW_FR_SubStyle S on S.Key_number = D.Key_number and S.StyleID = D.StyleID ";
                str += "    Left Join PREMISES PR on PR.CompCode = C.CompCode ";
                str += " Where D.ID =  " + id + " and D.DocumentType = 'Surplus Image'";
                // str += " Where EntryDt >= '2023-05-01' and D.DocumentType = 'Surplus Image'";
                DataTable dt_surp = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

                if (dt_surp.Rows.Count > 0)
                {
                    foreach (DataRow row in dt_surp.Rows)
                    {
                        URL = context.Server.MapPath("~/UploadDocument/Uploadfile/") + row["Key_number"].ToString();
                        MaxId = row["ID"].ToString();
                        fname = System.IO.Path.Combine(URL, row["DocPath"].ToString());

                        Bitmap bitmap = (Bitmap)Image.FromFile(fname);//load the image file

                        using (Graphics graphics = Graphics.FromImage(bitmap))
                        {
                            using (Font arialFont = new Font("Arial", 16, FontStyle.Bold))
                            {

                                str = "      Select EOD.STYLE,SUM(P.s1+P.s2+P.s3+P.s4+P.s5+P.s6+P.s7+P.s8+P.s9+P.s10+P.s11+P.s12+P.s13+P.s14+P.s15) CutQty  ";
                                str += " from Production P Left join Export_Order_Detail EOD on P.edpNo = EOD.EDP_NUMBER ";
                                str += "     where P.poProcessType = 3 and EOD.STYLE ='" + row["StyleID"].ToString() + "' and EOD.KEY_NUMBER ='" + row["Key_number"].ToString() + "' ";
                                str += "    Group by EOD.STYLE ";
                                DataTable dt_cut = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
                                // Brushes.GreenYellow


                                var brush1 = System.Drawing.ColorTranslator.FromHtml("#000");// System.Drawing.Color.FromArgb("#39ff14");39ff14
                                SolidBrush brush = new SolidBrush(brush1);

                                //graphics.DrawString(row["N_CompCode"].ToString(), arialFont, brush, new PointF(400f, 130f));
                                //graphics.DrawString(row["Buyer"].ToString(), arialFont, brush, new PointF(400f, 180f));
                                //graphics.DrawString(row["Styleno"].ToString(), arialFont, brush, new PointF(400f, 230f));
                                //graphics.DrawString("Order Qty - " + row["OrderQty"].ToString(), arialFont, brush, new PointF(400f, 280f));
                                //if (dt_cut.Rows.Count > 0)
                                //{
                                //    graphics.DrawString("Cut Qty - " + dt_cut.Rows[0]["CutQty"].ToString(), arialFont, brush, new PointF(400f, 330f));
                                //}
                                //graphics.DrawString("Shipped Qty - " + row["Shipped_Quantity"].ToString(), arialFont, brush, new PointF(400f, 380f));
                                //graphics.DrawString("Fresh First Qty - " + row["Fresh_First_Audit"].ToString(), arialFont, brush, new PointF(400f, 430f));
                                //if (row["Fresh_Second_Audit"].ToString() != "0")
                                //    graphics.DrawString("Fresh Second Qty - " + row["Fresh_Second_Audit"].ToString(), arialFont, brush, new PointF(400f, 480f));

                                RectangleF rectF1 = new RectangleF(30, 10, 100, 122);
                                //graphics.DrawRectangle(Pens.White, Rectangle.Round(rectF1));

                                graphics.FillRectangle(Brushes.White, new Rectangle(0, bitmap.Height - 120, (int)(bitmap.Width * 1), 120));

                                graphics.DrawString(row["N_CompCode"].ToString() + "            " + row["Buyer"].ToString() + "                   " + row["Styleno"].ToString(), arialFont, brush, new PointF(20, bitmap.Height - 110));

                                var strip = "Order: " + row["OrderQty"].ToString() + "         Cut: " + dt_cut.Rows[0]["CutQty"].ToString() + "         Shipped: " + row["Shipped_Quantity"].ToString();

                                graphics.DrawString(strip, arialFont, brush, new PointF(20, bitmap.Height - 75));

                                strip = "";
                                if (row["Fresh_First_Audit"].ToString() != "0")
                                    strip = "Fresh First - " + row["Fresh_First_Audit"].ToString() + "    ";
                                if (row["Fresh_Second_Audit"].ToString() != "0")
                                    strip += "Fresh Second: " + row["Fresh_Second_Audit"].ToString()+ "    ";
                                if (row["Reject_Audit"].ToString() != "0")
                                    strip += "Reject: " + row["Reject_Audit"].ToString()  + "    ";
                                graphics.DrawString(strip, arialFont, brush, new PointF(20, bitmap.Height - 40));


                            }
                        }
                        Actualfilename = MaxId + "Edit" + extension;
                        fname = System.IO.Path.Combine(URL, Actualfilename);

                        if (File.Exists(fname)) //check if exit
                        {
                            File.Delete(fname); // if exit then delete this file
                        }

                        bitmap.Save(fname);//save the image file

                        str = "update ol_tblStyleDocument Set DocPath2='" + Actualfilename + "'  where ID  = " + row["ID"].ToString() + "";
                        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
                    }
                }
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

