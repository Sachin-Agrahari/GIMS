<%@ WebHandler Language="C#" Class="GenEwb_csv" %>

using System;
using System.Web;
using System.Data;
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
using System.Linq;
using System.Text;
using System.IO;
using System.Net;
using System.Web.UI;
using System.Web.UI.WebControls;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using OfficeOpenXml.Drawing;
using System.Drawing;

public class GenEwb_csv : IHttpHandler
{

    public void ProcessRequest(HttpContext context)
    {
        var CompanyID = context.Request.QueryString["CompanyID"].ToString();
        var AccountHead = context.Request.QueryString["AccountHead"].ToString();
        var ReportType = context.Request.QueryString["ReportType"].ToString();
        var ExportType = context.Request.QueryString["ExportType"].ToString();
        var DateType = context.Request.QueryString["DateType"].ToString();
        var FromDate = context.Request.QueryString["FromDate"].ToString();
        var ToDate = context.Request.QueryString["ToDate"].ToString();

        var chkGSTInvoice = context.Request.QueryString["chkGSTInvoice"].ToString();
        var chkInvoice = context.Request.QueryString["chkInvoice"].ToString();
        var ddlInvoiceDate = context.Request.QueryString["ddlInvoiceDate"].ToString();
        var InvoiceFrom = context.Request.QueryString["InvoiceFrom"].ToString();
        var InvoiceTo = context.Request.QueryString["InvoiceTo"].ToString();
        var chkGRN = context.Request.QueryString["chkGRN"].ToString();
        var ddlGrnDate = context.Request.QueryString["ddlGrnDate"].ToString();
        var GrnFrom = context.Request.QueryString["GrnFrom"].ToString();
        var GrnTo = context.Request.QueryString["GrnTo"].ToString();
        var chkVoucher = context.Request.QueryString["chkVoucher"].ToString();
        var ddlVoucherDate = context.Request.QueryString["ddlVoucherDate"].ToString();
        var VoucherFrom = context.Request.QueryString["VoucherFrom"].ToString();
        var VoucherTo = context.Request.QueryString["VoucherTo"].ToString();

        string str = "";

        if (ReportType == "0" || ReportType == "6")
        {
            string Company = "", Mattype = "0";
            if (CompanyID == "1")
                Company = "RC";
            if (CompanyID == "2")
                Company = "GI";
            if (CompanyID == "3")
                Company = "RCD";

            if (ExportType == "1")
                Mattype = "F";
            if (ExportType == "2")
                Mattype = "A";
            if (ExportType == "3")
                Mattype = "P";
            if (ExportType == "4")
                Mattype = "T";

            var tablename = "Vw_Inv_AllData";
            if (ReportType == "6" || ExportType == "7")
                tablename = "Vw_INV_AllData_AfterPur_Sep";

            str = "Select * from " + tablename + " where Company ='" + Company + "'  ";
            if (ExportType != "5" && ExportType != "7" && ReportType != "6")
                str += " and Material_type ='" + Mattype + "'";
            if (AccountHead != "")
                str += " and Accounts_Head ='" + AccountHead.Replace("*", "&") + "'";

            //if (ReportType == "6")
            //{
                str += "and  ( 1= 1";
                if (chkGSTInvoice == "1")
                {
                    if (DateType == "1")
                    {
                        str += " and ( (From_Export_GST_Invoice_date >= '" + FromDate + "' And From_Export_GST_Invoice_date <= '" + ToDate + "' )  ";
                        str += "	Or (TO_Export_Gst_Invoice_Date >= '" + FromDate + "' And TO_Export_Gst_Invoice_Date <= '" + ToDate + "' ) ";
                        str += "	Or (From_Export_GST_Invoice_date < '" + FromDate + "' And TO_Export_Gst_Invoice_Date > '" + ToDate + "' )) ";
                    }
                    else
                    {
                        str += " and  ( (From_SB_Date >= '" + FromDate + "' And From_SB_Date <= '" + ToDate + "' )  ";
                        str += "	Or (To_SB_Date >= '" + FromDate + "' And To_SB_Date <= '" + ToDate + "' ) ";
                        str += "	Or (From_SB_Date < '" + FromDate + "' And To_SB_Date > '" + ToDate + "' )) ";
                    }
                }

                if (chkGRN == "1" && ddlGrnDate == "1")
                    str += " and (grn_dt >= '" + GrnFrom + "' And grn_dt <= '" + GrnTo + "') ";

                if (chkGRN == "1" && ddlGrnDate == "0")
                    str += " OR (grn_dt >= '" + GrnFrom + "' And grn_dt <= '" + GrnTo + "') ";

                if (chkInvoice == "1" && ddlInvoiceDate == "1")
                    str += " and ([Invoice Date] >= '" + InvoiceFrom + "' And [Invoice Date] <= '" + InvoiceTo + "' ) ";

                if (chkInvoice == "1" && ddlInvoiceDate == "0")
                    str += " OR ([Invoice Date] >= '" + InvoiceFrom + "' And [Invoice Date] <= '" + InvoiceTo + "' ) ";

                if (chkVoucher == "1" && ddlVoucherDate == "1")
                    str += " and (Books_Voucher_DT >= '" + VoucherFrom + "' And Books_Voucher_DT <='" + VoucherTo + "' ) ";

                if (chkVoucher == "1" && ddlVoucherDate == "0")
                    str += " Or (Books_Voucher_DT >= '" + VoucherFrom + "' And Books_Voucher_DT <='" + VoucherTo + "' ) ";

                str += " )";
           // }

            //Set @AccountHead = REPLACE(@AccountHead,'*','&') 

        }
        else
        {
            if (DateType == "1")
                str = "Sp_RC_GST_Detail_New_New_date_FLT " + CompanyID + ",'" + AccountHead + "','" + ReportType + "'," + ExportType + ",'" + FromDate + "','"
                       + ToDate + "','" + GrnFrom + "','" + GrnTo + "','"
                       + InvoiceFrom + "','" + InvoiceTo + "','" + VoucherFrom + "','" + VoucherTo + "','"
                       + chkGSTInvoice + "','" + chkGRN + "','" + chkInvoice + "','" + chkVoucher + "','"
                       + ddlGrnDate + "','" + ddlInvoiceDate + "','" + ddlVoucherDate + "'";
            else
                str = "Sp_RC_GST_Detail_Ship_New_date_FLT " + CompanyID + ",'" + AccountHead + "','" + ReportType + "'," + ExportType + ",'" + FromDate + "','"
                    + ToDate + "','" + GrnFrom + "','" + GrnTo + "','"
                    + InvoiceFrom + "','" + InvoiceTo + "','" + VoucherFrom + "','" + VoucherTo + "','"
                    + chkGSTInvoice + "','" + chkGRN + "','" + chkInvoice + "','" + chkVoucher + "','"
                    + ddlGrnDate + "','" + ddlInvoiceDate + "','" + ddlVoucherDate + "'";

            //if (DateType == "1")
            //    str = "Sp_RC_GST_Detail_New " + CompanyID + ",'" + AccountHead + "','" + ReportType + "'," + ExportType + "";
            //else
            //    str = "Sp_RC_GST_Detail_Ship " + CompanyID + ",'" + AccountHead + "','" + ReportType + "'," + ExportType + "";
        }


        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

        var filename = "";

        if (CompanyID == "1")
            filename = "RC_";
        if (CompanyID == "2")
            filename = "GI_";
        if (CompanyID == "3")
            filename = "RCD_";

        if (ReportType == "0")
        {
            if (ExportType == "1")
                filename += "Fabric_Data";

            if (ExportType == "2")
                filename += "Accessory_Data";

            if (ExportType == "3")
                filename += "Production_Data";

            if (ExportType == "4")
                filename += "Testing_Data";

            if (ExportType == "5")
                filename += "All_Data";
        }
        else
        {
            filename += "Filter_Data";
        }

        // StringBuilder csv = new StringBuilder();

        //if (ExportType == "0")
        //{
        //    csv.Append(@"<style> .textmode { mso-number-format:\@; } </style>");
        //    csv.Append("<table border='1' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e' style='border-collapse: collapse;width:100%;' ><tr>");
        //    foreach (DataColumn column in dt.Columns)
        //    {

        //        csv.Append("<td  style='font-weight: bold;'>");
        //        csv.Append(column.ColumnName);
        //        csv.Append("</td>");

        //    }
        //    csv.Append("</tr>");

        //    foreach (DataRow row in dt.Rows)
        //    {
        //        csv.Append("<tr>");
        //        foreach (DataColumn column in dt.Columns)
        //        {
        //            if (column.DataType == typeof(float) || column.DataType == typeof(double))
        //            {
        //                csv.Append("<td style='text-align:right;'>");
        //                csv.Append(row[column.ColumnName]);
        //                csv.Append("</td>");
        //            }
        //            else if (column.DataType == typeof(string))
        //            {
        //                csv.Append("<td style='text-align:Left;white-space: nowrap;' class='textmode' >");
        //                csv.Append(row[column.ColumnName]);
        //                csv.Append("</td>");
        //            }
        //            else if (column.DataType == typeof(DateTime))
        //            {
        //                csv.Append("<td>");
        //                if (row[column.ColumnName] != DBNull.Value)
        //                    csv.Append(Convert.ToDateTime(row[column.ColumnName]).ToString("dd-MM-yyyy"));
        //                csv.Append("</td>");
        //            }
        //            else
        //            {
        //                csv.Append("<td>");
        //                csv.Append(row[column.ColumnName]);
        //                csv.Append("</td>");
        //            }
        //        }
        //        csv.Append("</tr>");
        //    }
        //    csv.Append("</table>");
        //}


        //context.Response.Clear();
        //context.Response.Buffer = true;
        //context.Response.AddHeader("content-disposition", "attachment;filename=GST.xls");
        //context.Response.Charset = "";
        //context.Response.ContentType = "application/text";
        //context.Response.Output.Write(csv.ToString());
        //context.Response.Flush();
        //context.Response.End();

        string excelpath = "";
        //excelpath = @"C:\Excels\abc.xlsx";//Server.MapPath("~/UploadExcel/" + DateTime.UtcNow.Date.ToString() + ".xlsx");  
        excelpath = "NewFile.xlsx";
        FileInfo finame = new FileInfo(excelpath);
        if (System.IO.File.Exists(excelpath))
        {
            System.IO.File.Delete(excelpath);
        }
        if (!System.IO.File.Exists(excelpath))
        {
            ExcelPackage excel = new ExcelPackage(finame);
            var sheetcreate = excel.Workbook.Worksheets.Add("Sheet1");
            if (dt.Rows.Count > 0)
            {
                int Countback = 0;
                if (ExportType == "5")
                    Countback = 2;

                for (int j = 0; j < dt.Columns.Count - Countback; j++)
                {
                    sheetcreate.Cells[1, j + 1].Value = dt.Columns[j].ColumnName.ToString();
                }
                //sheetcreate.Cells["A:XFD" + 1].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                //sheetcreate.Cells["A:XFD" + 1].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                //sheetcreate.Cells["A:XFD" + 1].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                //sheetcreate.Cells["A:XFD" + 1].Style.Border.Left.Style = ExcelBorderStyle.Thin;

                for (int i = 0; i < dt.Rows.Count; )
                {
                    for (int j = 0; j < dt.Columns.Count - Countback; j++)
                    {
                        if (dt.Columns[j].DataType == typeof(float) || dt.Columns[j].DataType == typeof(double))
                        {
                            if (dt.Rows[i][j] != DBNull.Value)
                                sheetcreate.Cells[i + 2, j + 1].Value = Convert.ToDouble(dt.Rows[i][j].ToString());
                        }
                        else if (dt.Columns[j].DataType == typeof(DateTime))
                        {
                            if (dt.Rows[i][j] != DBNull.Value)
                                sheetcreate.Cells[i + 2, j + 1].Value = Convert.ToDateTime(dt.Rows[i][j].ToString()).ToString("dd-MM-yyyy");
                        }
                        else
                        {
                            sheetcreate.Cells[i + 2, j + 1].Value = dt.Rows[i][j].ToString();
                        }
                        //  sheetcreate.Cells.AutoFitColumns();

                    }

                    //sheetcreate.Cells["A:XFD" + (i + 1)].Style.Border.Top.Style = ExcelBorderStyle.Thin;

                    //sheetcreate.Cells["A:XFD" + (i + 2)].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    //sheetcreate.Cells["A:XFD" + (i + 2)].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    //sheetcreate.Cells["A:XFD" + (i + 2)].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    //sheetcreate.Cells["A:XFD" + (i + 2)].Style.Border.Left.Style = ExcelBorderStyle.Thin;

                    i++;
                }
            }
            sheetcreate.Cells["A:XFD2"].AutoFitColumns();

            using (ExcelRange objRange = sheetcreate.Cells["A1:XFD1"])
            {
                objRange.Style.Font.Bold = true;
                objRange.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                //   objRange.Style.VerticalAlignment = ExcelVerticalAlignment.Center;    
                //  objRange.Style.Fill.PatternType = ExcelFillStyle.Solid;    
                // objRange.Style.Fill.BackgroundColor.SetColor(Color.Gray);    
            }

            //sheetcreate.Cells[1, 1, 1, 25].Style.Font.Bold = true;  
            //excel.Save();  

            var workSheet = excel.Workbook.Worksheets.Add("Sheet2");
            //workSheet.Cells[1, 1].LoadFromCollection(data, true);  
            using (var memoryStream = new MemoryStream())
            {
                context.Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                context.Response.AddHeader("content-disposition", "attachment;  filename=" + filename + ".xlsx");
                excel.SaveAs(memoryStream);
                memoryStream.WriteTo(context.Response.OutputStream);
                context.Response.Flush();
                context.Response.End();
            }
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