using Microsoft.ApplicationBlocks.Data;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Test_StyleReportExcel : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        string Buyer = Request.QueryString["Buyer"].ToString();
        string Style = Request.QueryString["Style"].ToString();
        string Key_Number = Request.QueryString["Key_Number"].ToString();
        string Fabric = Request.QueryString["Fabric"].ToString();

        string Print = Request.QueryString["Print"].ToString();
        string Color = Request.QueryString["Color"].ToString();
        string Quality = Request.QueryString["Quality"].ToString();

        string ShippedStatus = Request.QueryString["ShippedStatus"].ToString();
        string Type = Request.QueryString["Type"].ToString();
        string Premises = Request.QueryString["Premises"].ToString();


        string DateFrom = Request.QueryString["DateFrom"].ToString();

        string DateTo = Request.QueryString["DateTo"].ToString();
        string PType = Request.QueryString["PType"].ToString();
        string Process = Request.QueryString["Process"].ToString();
        string Content = Request.QueryString["Content"].ToString();

        string withimg = "";
        if (Request.QueryString["withimg"] != null)
            withimg = Request.QueryString["withimg"].ToString();

        string F_Qty = "";
        if (Request.QueryString["F_Qty"] != null)
            F_Qty = Request.QueryString["F_Qty"].ToString();

        string F_Date = "";
        if (Request.QueryString["F_Date"] != null)
            F_Date = Request.QueryString["F_Date"].ToString();

        string Yarn = "0";
        if (Request.QueryString["Yarn"] != null)
            Yarn = Request.QueryString["Yarn"].ToString();

        string UOM = "0";
        if (Request.QueryString["UOM"] != null)
            UOM = Request.QueryString["UOM"].ToString();



        CreateInsentiveReport(Buyer, Style, Key_Number, Fabric, Print, Color, Quality, ShippedStatus, Type, Premises, DateFrom, DateTo, PType
            , Process, Content, withimg, F_Qty, F_Date, Yarn, UOM);
    }


    public void CreateInsentiveReport(string Buyer, string Style, string Key_Number, string Fabric, string Print, string Color, string Quality
        , string ShippedStatus, string Type, string Premises, string DateFrom, string DateTo, string PType, string Process, string Content
        , string withimg, string F_Qty, string F_Date, string Yarn, string UOM)
    {

        //HttpContext.Current.Response.Buffer = true;
        //HttpContext.Current.Response.ContentType = "application/ms-excel";
        //HttpContext.Current.Response.Write(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");
        //HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=StockReport.xls");
        //HttpContext.Current.Response.Charset = "utf-8";
        //HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250");

        DataTable dtable = new DataTable();
        string str = "OL_SpStockReportSummary " + (Buyer == "" ? "0" : Buyer) + "," + (Style == "" ? "0" : Style) + ",'" + Key_Number + "',"
            + (Fabric == "" ? "0" : Fabric) + "," + (Print == "" ? "0" : Print) + "," + (Color == "" ? "0" : Color) + "," + (Quality == "" ? "0" : Quality)
            + ",'" + ShippedStatus + "','" + Type + "','" + Premises + "','" + DateFrom + "','" + DateTo + "','" + PType + "','" + Process
            + "','" + Content + "',10," + Yarn + "," + UOM + "";

        dtable = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        DataView dv = dtable.AsDataView();
        string filter = "1=1";
        if (F_Qty != "" && F_Qty != "0")
            filter += " and Act_LeftOver  " + F_Qty;
        if (F_Date != "")
            filter += " and LastShippedDt   " + F_Date.Replace("@", "#") + " ";

        dv.RowFilter = filter;

        DataTable dt = new DataTable();
        dt = dv.ToTable();


        // Creating an instance
        // of ExcelPackage
        ExcelPackage excel = new ExcelPackage();

        // name of the sheet
        var workSheet = excel.Workbook.Worksheets.Add("Sheet1");

        // setting the properties
        // of the work sheet 
        workSheet.TabColor = System.Drawing.Color.Black;
        workSheet.DefaultRowHeight = 12;

        // Setting the properties
        // of the first row
        workSheet.Row(1).Height = 20;
        workSheet.Row(1).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
        workSheet.Row(1).Style.Font.Bold = true;

        //  workSheet.Column(1).Width = 80;

        int col = 0;
        // Header of the Excel sheet
        if (withimg == "1")
            workSheet.Cells[1, ++col].Value = "Image";
        workSheet.Cells[1, ++col].Value = "Buyer";
        workSheet.Cells[1, ++col].Value = "Style";
        workSheet.Cells[1, ++col].Value = "Key Number";
        workSheet.Cells[1, ++col].Value = "Premises";
        workSheet.Cells[1, ++col].Value = "Material";
        workSheet.Cells[1, ++col].Value = "Quality";
        workSheet.Cells[1, ++col].Value = "Process";
        workSheet.Cells[1, ++col].Value = "Print/Colour";
        workSheet.Cells[1, ++col].Value = "Last Shipped Date";
        workSheet.Cells[1, ++col].Value = "Order Qty ";
        workSheet.Cells[1, ++col].Value = "Shipped Qty ";
        workSheet.Cells[1, ++col].Value = "Qty";
        workSheet.Cells[1, ++col].Value = "UOM";

        // Inserting the article data into excel
        // sheet by using the for each loop
        // As we have values to the first row 
        // we will start with second row

        int recordIndex = 2;

        foreach (DataRow Row in dt.Rows)
        {
            //  using (System.Drawing.Image image = System.Drawing.Image.FromFile("http://192.168.41.4:89/test/SmallmageHandeler.ashx?ImgID=" + Row["ImgID"].ToString() ))
            //  {

            if (withimg == "1")
            {
                str = "Select Img from ol_StyleMaterialImage where id =" + Row["ImgID"].ToString() + " ";
                System.Data.DataTable dtImg = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
                if (dtImg.Rows.Count > 0)
                {
                    if (dtImg.Rows[0][0].ToString().Trim() != "")
                    {
                        workSheet.Row(recordIndex).Height = 80;

                        //context.Response.BinaryWrite((Byte[])dtImg.Rows[0][0]);
                        byte[] img = (byte[])dtImg.Rows[0]["Img"];

                        System.IO.MemoryStream myMemStream = new System.IO.MemoryStream(img);
                        System.Drawing.Image fullsizeImage = System.Drawing.Image.FromStream(myMemStream);
                        System.Drawing.Image newImage = fullsizeImage.GetThumbnailImage(300, 300, null, IntPtr.Zero);
                        System.IO.MemoryStream myResult = new System.IO.MemoryStream();
                        newImage.Save(myResult, System.Drawing.Imaging.ImageFormat.Jpeg);  //Or whatever format you want.      
                        //  Bitmap image = new Bitmap(myMemStream);
                        //myMemStream.Dispose();
                        //  System.Drawing.Image logo = System.Drawing.Image.FromStream(fullsizeImage);
                        var picture = workSheet.Drawings.AddPicture("Img" + recordIndex, newImage);
                        picture.From.Column = 0;
                        picture.From.Row = recordIndex - 1;
                        picture.To.Column = 0;//end cell value
                        picture.To.Row = recordIndex - 1;//end c

                        picture.SetSize(100, 100);
                        myMemStream.Dispose();
                        fullsizeImage.Dispose();
                        newImage.Dispose();

                        // myResult.Dispose();
                        //   image.Dispose();
                    }
                }

            }

            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", " updateProgress(" + recordIndex + ") ", true);




            //if (Row["ImgID"].ToString() != "0" && Row["ImgID"].ToString() != "" && withimg == "1")
            //{
            //    workSheet.Row(recordIndex).Height = 80;
            //    string ImagePath = "http://192.168.41.4:89/test/ImageHanderView.ashx?ImgID=" + Row["ImgID"].ToString();
            //    //  string ImagePath = Server.MapPath(str)+ "?ImgID=" + Row["ImgID"].ToString();
            //    HttpWebRequest request = (HttpWebRequest)WebRequest.Create(ImagePath);
            //    request.Method = "GET";
            //    request.Accept = "image/gif";
            //    HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            //    Stream img = response.GetResponseStream();
            //    Bitmap image = new Bitmap(img);

            //    //workSheet.Row(recordIndex * 5).Height = 39.00D;
            //    var picture = workSheet.Drawings.AddPicture("My Logo" + recordIndex, image);
            //    picture.From.Column = 0;
            //    picture.From.Row = recordIndex - 1;
            //    picture.To.Column = 0;//end cell value
            //    picture.To.Row = recordIndex - 1;//end c

            //    picture.SetSize(100, 100);

            //    //var excelImage = workSheet.Drawings.AddPicture("My Logo" + recordIndex, image);
            //    //excelImage.SetPosition(recordIndex, 0, 1, 0);
            //}


            //HttpWebRequest request = (HttpWebRequest)WebRequest.Create(ImagePath);
            //HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            //Bitmap image = response.GetResponseStream();



            //Bitmap image = new Bitmap(ImagePath);

            //var excelImage = workSheet.Drawings.AddPicture("My Logo", image);
            //excelImage.SetPosition(recordIndex, 0, 1, 0);
            //add the image to row 20, column E

            //   }

            col = 0;
            if (withimg == "1")
                workSheet.Cells[recordIndex, ++col].Value = "";
            workSheet.Cells[recordIndex, ++col].Value = Row["BuyerName"].ToString();
            workSheet.Cells[recordIndex, ++col].Value = Row["StyleNo"].ToString();
            workSheet.Cells[recordIndex, ++col].Value = Row["Key_number"].ToString();
            workSheet.Cells[recordIndex, ++col].Value = Row["Premises"].ToString();
            workSheet.Cells[recordIndex, ++col].Value = Row["Fabric"].ToString();

            var Cl = ++col;
            //  workSheet.Cells[recordIndex, Cl].Style.Numberformat.Format = "##0.0";
            workSheet.Cells[recordIndex, Cl].Value = Row["Quality"].ToString();

            workSheet.Cells[recordIndex, ++col].Value = Row["Process"].ToString();
            workSheet.Cells[recordIndex, ++col].Value = Row["Print"].ToString() + "" + Row["Color"].ToString();
            workSheet.Cells[recordIndex, ++col].Value = Row["LastShippedDt"].ToString();

           // Cl = ++col;
            //  workSheet.Cells[recordIndex, Cl].Style.Numberformat.Format = "##0.0";
            workSheet.Cells[recordIndex, ++col].Value = Convert.ToSingle(Row["OrderQty"].ToString() == "" ? "0" : Row["OrderQty"].ToString()); 

          //  Cl = ++col;
            //  workSheet.Cells[recordIndex, Cl].Style.Numberformat.Format = "##0.0";
            workSheet.Cells[recordIndex, ++col].Value = Convert.ToSingle(Row["act_Ship_qty"].ToString() == "" ? "0" : Row["act_Ship_qty"].ToString()); 

          //  Cl = ++col;
            // workSheet.Cells[recordIndex, Cl].Style.Numberformat.Format = "##0.0";
            workSheet.Cells[recordIndex, ++col].Value = Convert.ToSingle(Row["Act_LeftOver"].ToString() == "" ? "0" : Row["Act_LeftOver"].ToString());
            workSheet.Cells[recordIndex, ++col].Value = Row["UOM"].ToString();
            recordIndex++;
        }

        // By default, the column width is not 
        // set to auto fit for the content
        // of the range, so we are using
        // AutoFit() method here. 
        workSheet.Column(1).Width = 15;
        workSheet.Column(2).AutoFit();
        workSheet.Column(3).AutoFit();
        workSheet.Column(4).AutoFit();
        workSheet.Column(5).AutoFit();
        workSheet.Column(6).AutoFit();
        workSheet.Column(7).AutoFit();
        workSheet.Column(8).AutoFit();
        workSheet.Column(9).AutoFit();
        workSheet.Column(10).AutoFit();
        workSheet.Column(11).AutoFit();
        workSheet.Column(12).AutoFit();
        workSheet.Column(13).AutoFit();
        workSheet.Column(14).AutoFit();
        using (var memoryStream = new MemoryStream())
        {
            HttpContext.Current.Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            HttpContext.Current.Response.AddHeader("content-disposition", "attachment; filename=StockReport.xlsx");
            excel.SaveAs(memoryStream);
            memoryStream.WriteTo(Response.OutputStream);
            HttpContext.Current.Response.Flush();
            HttpContext.Current.Response.End();
        }
        excel.Dispose();
        //   Console.ReadKey();

        //// file name with .xlsx extension 
        //string p_strPath = "D:\\geeksforgeeks.xlsx";

        //if (File.Exists(p_strPath))
        //    File.Delete(p_strPath);




        //// Create excel file on physical disk 
        //FileStream objFileStrm = File.Create(p_strPath);
        //objFileStrm.Close();

        //// Write content to excel file 
        //File.WriteAllBytes(p_strPath, excel.GetAsByteArray());
        ////Close Excel package





        //string AllBorder = " border:solid 1px  #808080 ;  cellspacing=0;font-size:11px";

        //string Header = " border:solid 1px  #808080 ;  cellspacing=0;font-family:calibary;font-weight:bold;font-size:12px";

        //StringBuilder st = new StringBuilder();
        //st.Append("<table style='font-size:16px;' cellspacing=0; width='1000px' > ");

        //if (Session["LoginName"].ToString().ToUpper() == "AJAYGUPTA")
        //{
        //   st.Append("   <tr> <td style='font-size:20px; " + Header + "'  colspan=15 ><Storng>   <Center> Stock Report Detail  </Center> </Storng>  </td> </tr>");
        //}
        //else
        //{
        //   st.Append("   <tr> <td style='font-size:20px; " + Header + "'  colspan=14 ><Storng>   <Center> Stock Report Detail  </Center> </Storng>  </td> </tr>");
        //}




        //st.Append("  <tr>");
        //if (withimg == "1")
        //{
        //    st.Append("<td style='" + AllBorder + ");background-color:#cfcccc'' style='vertical-align:middle;text-align:center'>Image </td>");
        //}
        //st.Append("<td style='" + AllBorder + ");background-color:#cfcccc'' style='vertical-align:middle;text-align:center'>Buyer </td>");
        //st.Append("<td style='" + AllBorder + ");background-color:#cfcccc'' style='vertical-align:middle;text-align:center'>Style </td>");
        //st.Append("<td style='" + AllBorder + ");background-color:#cfcccc'' style='vertical-align:middle;text-align:center'>Key Number </td>");
        //st.Append("<td style='" + AllBorder + ");background-color:#cfcccc'' style='vertical-align:middle;text-align:center'>Premises </td>");

        //st.Append("<td style='" + AllBorder + ");background-color:#cfcccc'' style='vertical-align:middle;text-align:center'>Material </td>");
        //st.Append("<td style='" + AllBorder + ");background-color:#cfcccc'' style='vertical-align:middle;text-align:center'>Quality </td>");
        //st.Append("<td style='" + AllBorder + ");background-color:#cfcccc'' style='vertical-align:middle;text-align:center'>Process</td>");
        //st.Append("<td style='" + AllBorder + ");background-color:#cfcccc'' style='vertical-align:middle;text-align:center'>Print/Colour</td>");
        //if (Session["LoginName"].ToString().ToUpper() == "AJAYGUPTA")
        //{
        //    st.Append("<td style='" + AllBorder + ");background-color:#cfcccc'' style='vertical-align:middle;text-align:center'>Ship%</td>");
        //}
        //st.Append("<td style='" + AllBorder + ");background-color:#cfcccc'' style='vertical-align:middle;text-align:right'>Last Shipped Date</td>");
        //st.Append("<td style='" + AllBorder + ");background-color:#cfcccc'' style='vertical-align:middle;text-align:right'> Order Qty </td>");
        //st.Append("<td style='" + AllBorder + ");background-color:#cfcccc'' style='vertical-align:middle;text-align:right'> Shipped Qty </td>");
        //st.Append("<td style='" + AllBorder + ");background-color:#cfcccc'' style='vertical-align:middle;text-align:right'> Qty </td>");
        //st.Append("<td style='" + AllBorder + ");background-color:#cfcccc'' style='vertical-align:middle;text-align:right'> UOM </td>");
        //st.Append(" </tr>");
        //int id = 0;
        //foreach (DataRow Row in dt.Rows)
        //{
        //    id += 1;


        //   // string ImageSrc = "<img style='width:2%;height:2%'  id='GetImge" + id + "' src='' />");



        //    if (withimg == "1")
        //    {
        //        st.Append(" <tr style='Height:80px;'>  ");
        //        string ImageSrc = "<img style='width:2%;height:2%'  id='GetImge" + id + "' src=http://192.168.41.4:89/test/SmallmageHandeler.ashx?ImgID=" + Row["ImgID"].ToString() + " />";
        //        st.Append("<td style='" + AllBorder + "' style='text-align:Left; width:80px;'>" + ImageSrc + " </td>");
        //    }
        //    else
        //        st.Append(" <tr>  ");
        //    st.Append("<td style='" + AllBorder + "' style='text-align:Left'>  " + Row["BuyerName"].ToString() + " </td>");
        //    st.Append("<td style='" + AllBorder + "' style='text-align:Left'>  " + Row["StyleNo"].ToString() + " </td>");
        //    st.Append("<td style='" + AllBorder + "' style='text-align:Left'>  " + Row["Key_number"].ToString() + " </td>");
        //    st.Append("<td style='" + AllBorder + "' style='text-align:Left'>  " + Row["Premises"].ToString() + " </td>");

        //    st.Append("<td style='" + AllBorder + "' style='text-align:Left'>  " + Row["Fabric"].ToString() + " </td>");
        //    st.Append("<td style='" + AllBorder + "' style='text-align:Left'>  " + Row["Quality"].ToString() + " </td>");
        //    st.Append("<td style='" + AllBorder + "' style='text-align:Left'>  " + Row["Process"].ToString() + " </td>");
        //    st.Append("<td style='" + AllBorder + "' style='text-align:Left'> " + Row["Print"].ToString() + "" + Row["Color"].ToString() + " </td>");
        //    if (Session["LoginName"].ToString().ToUpper() == "AJAYGUPTA")
        //    {
        //        st.Append("<td style='" + AllBorder + "' style='text-align:right'> " + Row["Shipped_Quantity"].ToString() + " </td>");
        //    }
        //    st.Append("<td style='" + AllBorder + "' style='text-align:Left'>  " + Row["LastShippedDt"].ToString() + "   </td>");
        //    st.Append("<td style='" + AllBorder + "' style='text-align:right'>  " + Row["OrderQty"].ToString() + "   </td>");
        //    st.Append("<td style='" + AllBorder + "' style='text-align:right'>  " + Row["act_Ship_qty"].ToString() + "   </td>");
        //    st.Append("<td style='" + AllBorder + "' style='text-align:right'>  " + Row["Act_LeftOver"].ToString() + "   </td>");
        //    st.Append("<td style='" + AllBorder + "' style='text-align:right'>  " + Row["UOM"].ToString() + "   </td>");

        //    st.Append(" </tr>");


        //}
        //st.Append(" </table> ");
        //HttpContext.Current.Response.Write("<font style='font-family:Calibri;'>");
        //HttpContext.Current.Response.Write(st.ToString());
        //HttpContext.Current.Response.Write("</font>");
        //HttpContext.Current.Response.Flush();
        //HttpContext.Current.Response.End();

    }

}