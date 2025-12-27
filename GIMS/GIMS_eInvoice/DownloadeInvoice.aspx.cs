using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using Microsoft.ApplicationBlocks.Data;
using System.Text.RegularExpressions;
using System.Text;
using RestSharp;
//using BusinessRefinery.Barcode;
using System.Drawing.Imaging;
using QRCoder;
using System.Drawing;
using System.ComponentModel;
using iTextSharp.text.pdf;
using iTextSharp.text;

public partial class Forms_GIMSeInvoice_DownloadeInvoice : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["InvNo"] != null)
        {
            string str = " Select PrintPDF from tblGst_Inv_Print where InvNo = '" + Request.QueryString["InvNo"].ToString() + "' ";
            DataSet ds = new DataSet();
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

            byte[] bytes = (byte[])ds.Tables[0].Rows[0]["PrintPDF"];
            Response.ClearContent();
            Response.ClearHeaders();
            Response.ContentType = "application/pdf";// "image/gif";
            Response.BinaryWrite(bytes.ToArray());
            Response.Flush();


        }
        else
        {
            string ChallanNo = Request.QueryString["ChallanNo"].ToString();
            string CompCode = Request.QueryString["CompCode"].ToString();
            string MatType = Request.QueryString["MatType"].ToString();
            string PrintType = Request.QueryString["PrintType"].ToString();
            string Type = Request.QueryString["Type"].ToString();
            string str = " Sp_Challan_forEInvoice_ClearTax '" + ChallanNo + "','" + CompCode + "','" + MatType + "','" + Type + "','' ";


            //string str = "Select SignedQRCode from Vgems2005..tblGst_Inv where id =  518 ";
            //  string str = " Vgems2005..Sp_Get_eInvoiceDate '" + ChallanNo + "','25-Sep-2020','25-Sep-2020',''," + Type + ",'All','DEVELOPER','" + CompCode + "' ";

            DataSet ds = new DataSet();
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);



            //QRCodeGenerator qrGenerator = new QRCodeGenerator();
            //QRCodeGenerator.QRCode qrCodeData = qrGenerator.CreateQrCode(ds.Tables[0].Rows[0]["SignedQRCode"].ToString(), QRCodeGenerator.ECCLevel.Q);
            //using (Bitmap bitmap = qrCodeData.GetGraphic(20))
            //{
            //    using (MemoryStream stream = new MemoryStream())
            //    {
            //        bitmap.Save(stream, ImageFormat.Png);
            //        byte[] response = stream.ToArray();
            //        Response.ClearContent();
            //        Response.ClearHeaders();
            //        Response.ContentType = "image/gif";
            //        Response.BinaryWrite(response.ToArray());
            //        Response.Flush();
            //    }
            //}

            var owner_id = ds.Tables[2].Rows[0]["owner_id"].ToString();
            var Token = ds.Tables[2].Rows[0]["EInvoiceToken"].ToString();
            var gstin = ds.Tables[2].Rows[0]["gstin"].ToString();
            var URL = "https://api-einv.cleartax.in";

            if (Type == "5")
            {
                owner_id = ds.Tables[2].Rows[0]["Eway_Owner_ID"].ToString();
                string Doc_Id = ds.Tables[0].Rows[0]["GST_BillNo"].ToString();
                URL = URL + "/v2/eInvoice/ewaybill/print";
                //URL = "https://api-einv.cleartax.in/v2/eInvoice/ewaybill/print";
                var client = new RestClient(URL);

                client.Timeout = -1;
                var request = new RestRequest(Method.POST);

                request.AddHeader("X-ClearTax-Auth-Token", Token);
                request.AddHeader("gstin", gstin);
                request.AddHeader("owner_id", owner_id);

                request.AddHeader("Content-Type", "application/zip");
                StringBuilder df = new StringBuilder();
                df.Append("{\"ewb_numbers\":[" + Doc_Id + "],\"print_type\":\"" + PrintType + "\",\"format\":\"PDF\"}");

                //  request.AddParameter("ewb_numbers", Doc_Id);
                // request.AddParameter("print_type", PrintType);

                // request.AddBody("{\"ewb_numbers\":[" + Doc_Id + "],\"print_type\":\"" + PrintType + "\"}");

                request.AddParameter("application/json", df.ToString(), ParameterType.RequestBody);

                var resp = client.Post(request);

                // IRestResponse response = client.Execute(request);
                byte[] response = resp.RawBytes; //client.DownloadData(request);
                Response.ClearContent();
                Response.ClearHeaders();
                Response.AddHeader("content-disposition", @"attachment;filename=" + Doc_Id + ".zip");
                Response.ContentType = "application/zip";
                //  HttpContext.Current.Response.ContentType = "application/octet-stream"; 
                Response.BinaryWrite(response.ToArray());
                Response.Flush();
            }
            else
            {
                string Doc_Id = ds.Tables[0].Rows[0]["IRN"].ToString();
                URL = URL + "/v2/eInvoice/download";
                var client = new RestClient(URL);

                client.Timeout = -1;
                var request = new RestRequest(Method.GET);

                request.AddHeader("X-ClearTax-Auth-Token", Token);
                request.AddHeader("Content-Type", "application/pdf");
                request.AddHeader("gstin", gstin);
                request.AddHeader("owner_id", owner_id);

                request.AddParameter("irns", Doc_Id);
                //  request.AddParameter("template", PrintType);
                if (PrintType == "TEMPLATE3")
                    request.AddParameter("template", "fa767bf5-aeee-4c6c-9239-e6c7ee724a74");
                else if (PrintType == "TEMPLATE1")
                    request.AddParameter("template", "b91a628f-11e7-47a8-8eeb-833b5bd9a660");
                else if (PrintType == "TEMPLATE4")
                    request.AddParameter("template", "62cfd0a9-d1ed-47b0-b260-fe21f57e9c5e");//Cleartax Master Template Invoice/CDN/DBN");
                else
                    request.AddParameter("template", PrintType);

                var resp = client.Get(request);

                byte[] response = resp.RawBytes;// client.DownloadData(request);

                //List<byte[]> files = new List<byte[]>();
                //files.Add(response);

                //request = new RestRequest(Method.GET);
                //request.AddHeader("X-ClearTax-Auth-Token", Token);
                //request.AddHeader("Content-Type", "application/pdf");
                //request.AddHeader("gstin", gstin);
                //request.AddHeader("owner_id", owner_id);

                //request.AddParameter("irns", "ee6f75b99cd7d3eaf8a770cff468c8793160020459c2fa36d54959d90bd63b88");
                ////  request.AddParameter("template", PrintType);
                //if (PrintType == "TEMPLATE3")
                //    request.AddParameter("template", "fa767bf5-aeee-4c6c-9239-e6c7ee724a74");
                //else if (PrintType == "TEMPLATE1")
                //    request.AddParameter("template", "b91a628f-11e7-47a8-8eeb-833b5bd9a660");
                //else if (PrintType == "TEMPLATE4")
                //    request.AddParameter("template", "62cfd0a9-d1ed-47b0-b260-fe21f57e9c5e");//Cleartax Master Template Invoice/CDN/DBN");
                //else
                //    request.AddParameter("template", PrintType);
                //byte[] response1 = client.DownloadData(request);
                //files.Add(response1);
                //byte[] response2 = MergeReports(files, "Order Status").ToArray();

                Response.ClearContent();
                Response.ClearHeaders();                
                Response.ContentType = "application/pdf";                
                Response.BinaryWrite(response.ToArray());
                Response.Flush();
            }

        }

    }

    private MemoryStream MergeReports(List<byte[]> files, string pdfName)
    {

        if (files.Count > 1)
        {
            PdfReader pdfFile;
            Document doc;
            PdfWriter pCopy;
            MemoryStream msOutput = new MemoryStream();

            pdfFile = new PdfReader(files[0]);

            doc = new Document();
            pCopy = new PdfSmartCopy(doc, msOutput);
            doc.AddTitle(pdfName);
            doc.Open();

            for (int k = 0; k < files.Count; k++)
            {
                pdfFile = new PdfReader(files[k]);
                for (int i = 1; i <= pdfFile.NumberOfPages; i++)
                {
                    ((PdfSmartCopy)pCopy).AddPage(pCopy.GetImportedPage(pdfFile, i));
                }
                pCopy.FreeReader(pdfFile);
            }


            pdfFile.Close();
            pCopy.Close();
            doc.Close();


            return msOutput;
        }
        else if (files.Count == 1)
        {

            return new MemoryStream(files[0]);
        }

        return null;
    }

    //public void qrcode(string code)
    //{
    //    string code1 = orderid;
    //    QRCodeGenerator qrGenerator = new QRCodeGenerator();
    //    QRCodeGenerator.QRCode qrCode = qrGenerator.CreateQrCode(code, QRCodeGenerator.ECCLevel.Q);
    //    System.Web.UI.WebControls.Image imgBarCode = new System.Web.UI.WebControls.Image();
    //    imgBarCode.Height = 150;
    //    imgBarCode.Width = 150;
    //    using (Bitmap bitMap = qrCode.GetGraphic(20))
    //    {
    //        using (MemoryStream ms = new MemoryStream())
    //        {
    //            bitMap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
    //            byteimage = ms.ToArray();
    //            imgBarCode.ImageUrl = "data:image/png;base64," + Convert.ToBase64String(byteimage);
    //        }
    //        PlaceHolder1.Controls.Add(imgBarCode);
    //    }

    //}

}