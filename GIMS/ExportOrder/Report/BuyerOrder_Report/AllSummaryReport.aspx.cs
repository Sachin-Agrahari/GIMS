using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Report_BuyerOrder_Report_AllSummaryReport : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            var Export = "0";
            if (Request.QueryString["Export"] != null)
                Export = Request.QueryString["Export"].ToString();

            var FactoryReportType = "0";
            if (Request.QueryString["FactoryReportType"] != null)
                FactoryReportType = Request.QueryString["FactoryReportType"].ToString();

            var DateType = "2";
            if (Request.QueryString["DateType"] != null)
                DateType = Request.QueryString["DateType"].ToString();


            if (Export == "1")
                Timer1.Enabled = true;
            else
                Timer1.Enabled = false;

            string URL1 = Server.MapPath("~/ExportOrder/Report/BuyerOrder_Report/") + "Unshipped.pdf";
            string URL2 = Server.MapPath("~/ExportOrder/Report/BuyerOrder_Report/") + "Cancelled.pdf";
            string URL3 = Server.MapPath("~/ExportOrder/Report/BuyerOrder_Report/") + "Hold.pdf";
            string URL4 = Server.MapPath("~/ExportOrder/Report/BuyerOrder_Report/") + "Order_Status.xls";
            if (File.Exists(URL1)) //check if exit
            {
                File.Delete(URL1); // if exit then delete this file
            }

            if (File.Exists(URL2)) //check if exit
            {
                File.Delete(URL2); // if exit then delete this file
            }

            if (File.Exists(URL3)) //check if exit
            {
                File.Delete(URL3); // if exit then delete this file
            }
            if (File.Exists(URL4)) //check if exit
            {
                File.Delete(URL4); // if exit then delete this file
            }


            URL4 = Server.MapPath("~/ExportOrder/Report/BuyerOrder_Report/") + "Order_Status.xls";
            File.WriteAllText(URL4, BindOrderStatusReport(DateType));


            string URL = "/Reports/ReportGetData.aspx?ReportType=0&ReportGroup=Premises&Premises=0&BuyerIds=&Fromdate=01-Mar-2020&ToDate=12-May-2021&Status=2&SegmentText=Accessories,Home%20Furnishing,Knitted,Woven%20,&Brand=0&Division=0&SMerchandiser=0&ProdMerchandiser=0&GroupDate=1&ReportName=BindBOReportMulti&DataGroupBy=&WithData=0&ReportTypeSelecor=0&DelDateType=" + DateType + "&Season=0&QC_Qty=0&Login=DEVELOPER&CompName=GAURAV%20INTERNATIONAL&CookieConnection=GG225&FactoryReportType=" + FactoryReportType;
            OpenNewBrowserWindow(URL, this, "Unshipped");

            URL = "/Reports/ReportGetData.aspx?ReportType=0&ReportGroup=Premises&Premises=0&BuyerIds=&Fromdate=01-Mar-2020&ToDate=12-May-2021&Status=9&SegmentText=Accessories,Home%20Furnishing,Knitted,Woven%20,&Brand=0&Division=0&SMerchandiser=0&ProdMerchandiser=0&GroupDate=1&ReportName=BindBOReportMulti&DataGroupBy=&WithData=0&ReportTypeSelecor=0&DelDateType=" + DateType + "&Season=0&QC_Qty=0&Login=DEVELOPER&CompName=GAURAV%20INTERNATIONAL&CookieConnection=GG225&FactoryReportType=" + FactoryReportType;
            OpenNewBrowserWindow(URL, this, "Hold");

            URL = "/Reports/ReportGetData.aspx?ReportType=0&ReportGroup=Premises&Premises=0&BuyerIds=&Fromdate=01-Mar-2020&ToDate=12-May-2021&Status=10&SegmentText=Accessories,Home%20Furnishing,Knitted,Woven%20,&Brand=0&Division=0&SMerchandiser=0&ProdMerchandiser=0&GroupDate=1&ReportName=BindBOReportMulti&DataGroupBy=&WithData=0&ReportTypeSelecor=0&DelDateType=" + DateType + "&Season=0&QC_Qty=0&Login=DEVELOPER&CompName=GAURAV%20INTERNATIONAL&CookieConnection=GG225&FactoryReportType=" + FactoryReportType;
            OpenNewBrowserWindow(URL, this, "Cancelled");

            URL4 ="/ExportOrder/Report/BuyerOrder_Report/Order_Status.xls";
            OpenNewBrowserWindow(URL4, this, "Order_Status");
           
        }

        // return;
    }

    protected void Timer1_Tick(object sender, EventArgs e)
    {
        string URL1 = "~/ExportOrder/Report/BuyerOrder_Report/" + "Unshipped.pdf";
        string URL2 = "~/ExportOrder/Report/BuyerOrder_Report/" + "Cancelled.pdf";
        string URL3 = "~/ExportOrder/Report/BuyerOrder_Report/" + "Hold.pdf";
        AddAttachment();
        //    Timer1.Enabled = false;
        if (File.Exists(URL1) && File.Exists(URL2) && File.Exists(URL3))
        {
            //     AddAttachment();

        }
    }

    public void OpenNewBrowserWindow(string Url, Control control, string Name)
    {

        ScriptManager.RegisterStartupScript(control, control.GetType(), Name, "window.open('" + Url + "');", true);
    }

 //   int i = 0;
    void AddAttachment()
    {


        //try
        //{
        //    Microsoft.Office.Interop.Outlook.Application objApp = new Microsoft.Office.Interop.Outlook.Application();
        //    Microsoft.Office.Interop.Outlook.MailItem mail = null;
        //    mail = (Microsoft.Office.Interop.Outlook.MailItem)objApp.CreateItem(Microsoft.Office.Interop.Outlook.OlItemType.olMailItem);
        //    //The CreateItem method returns an object which has to be typecast to MailItem 
        //    //before using it.
        //    string URL = Server.MapPath("~/ExportOrder/Report/BuyerOrder_Report/") + "Unshipped.pdf";
        //    mail.Attachments.Add((object)URL, Microsoft.Office.Interop.Outlook.OlAttachmentType.olEmbeddeditem, 1, (object)"Attachment");

        //    URL = Server.MapPath("~/ExportOrder/Report/BuyerOrder_Report/") + "Cancelled.pdf";
        //    mail.Attachments.Add((object)URL, Microsoft.Office.Interop.Outlook.OlAttachmentType.olEmbeddeditem, 2, (object)"Attachment");

        //    URL = Server.MapPath("~/ExportOrder/Report/BuyerOrder_Report/") + "Hold.pdf";
        //    mail.Attachments.Add((object)URL, Microsoft.Office.Interop.Outlook.OlAttachmentType.olEmbeddeditem, 3, (object)"Attachment");

        //    URL = Server.MapPath("~/ExportOrder/Report/BuyerOrder_Report/") + "Order_Status.xls";
        //    mail.Attachments.Add((object)URL, Microsoft.Office.Interop.Outlook.OlAttachmentType.olEmbeddeditem, 4, (object)"Attachment");

        //    mail.Display(true);
        //    Timer1.Enabled = false;
        //}
        //catch(Exception e)
        //{
        //    lblerror.Text = e.Message.ToString();

        //}


        //Microsoft.Office.Interop.Outlook.Application oApp = new Microsoft.Office.Interop.Outlook.Application();

        //Outlook.MailItem mail =
        //    this.Application.CreateItem
        //    (Outlook.OlItemType.olMailItem)
        //    as Outlook.MailItem;

        //mail.Subject = "An attachment for you!";

        //OpenFileDialog attachment = new OpenFileDialog();

        //attachment.Title = "Select a file to send";
        //attachment.ShowDialog();

        //if (attachment.FileName.Length > 0)
        //{
        //    mail.Attachments.Add(
        //        attachment.FileName,
        //        Outlook.OlAttachmentType.olByValue,
        //        1,
        //        attachment.FileName);
        //    mail.Recipients.Add("Armando Pinto ");
        //    ((Outlook._MailItem)mail).Send();
        //}
    }


    public String BindOrderStatusReport(string DelDateType)
    {
        DataSet ds = new DataSet();
        string TScript = string.Empty;

        string strQry = "";

        strQry = "Sp_FabAccReport 0,'','',3,'','','','','','','','" + DelDateType + "','0'";
        ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strQry);

       // string statusType = "";
        StringBuilder str = new StringBuilder();
        str.Append(@"<style> .textmode { mso-number-format:\@; } </style>");
        str.Append("<table  id='personDataTable' border='1' bgColor='#ffffff' " +
          "borderColor='#000000' cellSpacing='0' cellPadding='4' " +
          "style='font-size:10.0pt; font-family:Calibri; background:white;width:100%'> ");
        str.Append("<thead><tr>");
        str.Append("<th Style='text-align:left;'><b>Buyer</b></th>");
        str.Append("<th Style='text-align:left;'><b>Style#</b></th>");
        str.Append("<th Style='text-align:left;'><b>Key#</b></th>");
        str.Append("<th Style='text-align:left;'><b>PO Number</b></th>");
        str.Append("<th Style='text-align:right;'><b>Qty</b></th>");
        str.Append("<th Style='text-align:left;'><b>Description</b></th>");
        str.Append("<th Style='text-align:right;'><b>FOB</b></th>");
        str.Append("<th Style='text-align:left;'><b>Currency</b></th>");
        str.Append("<th Style='text-align:left;'><b>Ex-Factory</b></th>");
        str.Append("<th Style='text-align:left;'><b>Ex-Country</b></th>");
        str.Append("<th Style='text-align:left;'><b>Mode</b></th>");
        str.Append("<th Style='text-align:left;'><b>Country</b></th>");
        str.Append("<th Style='text-align:left;'><b>Store</b></th>");
        str.Append("<th Style='text-align:left;'><b>Prod. Premises</b></th>");
        str.Append("<th Style='text-align:left;'><b>Status</b></th>");
        str.Append("<th Style='text-align:left;background-color:yellow'><b>Status New</b></th>");
        str.Append("<th Style='text-align:left;background-color:yellow'><b>Ex-Factory New</b></th>");
        str.Append("<th Style='text-align:left;background-color:yellow'><b>Ex-Country New</b></th>");
        str.Append("<th Style='text-align:left;background-color:yellow'><b>Qty New</b></th>");
        str.Append("<th Style='text-align:left;background-color:yellow'><b>Mode New</b></th>");
        str.Append("<th Style='text-align:left;background-color:yellow'><b>Prod. Premises New</b></th>");
        str.Append("<th Style='text-align:left;background-color:yellow'><b>Remarks</b></th>");
        str.Append("<th Style='text-align:left;'><b>Fabric</b></th>");
        str.Append("<th Style='text-align:left;'><b>Print</b></th>");
        str.Append("<th Style='text-align:left;'><b>Colour</b></th>");
        str.Append("<th Style='text-align:left;'><b>Quality</b></th>");
        str.Append("<th Style='text-align:left;'><b>Season</b></th>");
        str.Append("<th Style='text-align:left;'><b>Seagment</b></th>");
        str.Append("</tr></thead><tbody>");
        foreach (DataRow row in ds.Tables[0].Rows)
        {
            str.Append("<tr>");
            str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["ptymt"].ToString() + "</td>");
            str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["StyleNo"].ToString() + "</td>");
            str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Key_Number"].ToString() + "</td>");
            str.Append("<td Style='text-align:left;padding-left:5px;' class='textmode'  >" + row["PoNumber"].ToString() + "</td>");
            str.Append("<td Style='text-align:right;padding-right:5px;'>" + row["Qty"].ToString() + "</td>");
            str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Description"].ToString() + "</td>");
            str.Append("<td Style='text-align:right;padding-right:5px;'>" + row["EDP_Wise_Rate"].ToString() + "</td>");
            str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Currency_Type"].ToString() + "</td>");
            str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["FIRST_DELIVERY_DATE"].ToString() + "</td>");
            str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["SECOND_DELIVERY_DATE"].ToString() + "</td>");
            str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["First_mode"].ToString() + "</td>");
            str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Country"].ToString() + "</td>");
            str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Store"].ToString() + "</td>");
            str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Premises"].ToString() + "</td>");
            str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Status"].ToString() + "</td>");
            str.Append("<td Style='text-align:left;padding-left:5px;background-color:yellow'></td>");
            str.Append("<td Style='text-align:left;padding-left:5px;background-color:yellow'></td>");
            str.Append("<td Style='text-align:left;padding-left:5px;background-color:yellow'></td>");
            str.Append("<td Style='text-align:left;padding-left:5px;background-color:yellow'></td>");
            str.Append("<td Style='text-align:left;padding-left:5px;background-color:yellow'></td>");
            str.Append("<td Style='text-align:left;padding-left:5px;background-color:yellow'></td>");
            str.Append("<td Style='text-align:left;padding-left:5px;background-color:yellow'>" + row["Remarks1"].ToString() + "</td>");
            str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Fabric"].ToString() + "</td>");
            str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Print"].ToString() + "</td>");
            str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Colour"].ToString() + "</td>");
            str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Quality"].ToString() + "</td>");
            str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Season"].ToString() + "</td>");
            str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Segments"].ToString() + "</td>");
            str.Append("</tr>");
        }
        str.Append("</tbody></table>");

        return str.ToString();
    }

}