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

public partial class Forms_GIMSEWAYBILL_DownloadEwayBill : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // Doc_Id = "RC83SF2021000019";
        //var URL = "https://ewbfrontend-preprodpub-http.internal.cleartax.co";
        //var Token = "4a2ae598-48de-456d-9f4b-ca2a89097078";
        //var taxable_entities_id = "110d438c-fbd5-4333-bacb-54cfa0b109fb";
        //   var Token = "54383f75-5896-455e-a6f6-dc1d4fe7889d";
        // var taxable_entities_id = "7c9e746e-853f-47ec-85d6-7923968b7d64";


        string ChallanNo = Request.QueryString["ChallanNo"].ToString();
        string CompCode = Request.QueryString["CompCode"].ToString();
        string MatType = Request.QueryString["MatType"].ToString();
        string PrintType = Request.QueryString["PrintType"].ToString();

        string str = " Sp_Challan_forEWayBill_ClearTax '" + ChallanNo + "','" + CompCode + "','" + MatType + "','0','' ";
        DataSet ds = new DataSet();
        ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

        //if (MatType == "T")
        //{
            string GST_BillNo = ds.Tables[0].Rows[0]["GST_BillNo"].ToString();
            var GST_NO = ds.Tables[2].Rows[0]["GST_NO"].ToString();
            var owner_id = ds.Tables[2].Rows[0]["Eway_Owner_ID"].ToString();
            //var owner_id = ds.Tables[2].Rows[0]["owner_id"].ToString();
            var EInvoiceToken = ds.Tables[2].Rows[0]["EInvoiceToken"].ToString();

            var URL = "https://api-einv.cleartax.in/";
            var client = new RestClient(URL + "/v2/eInvoice/ewaybill/print?format=PDF");
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);

            request.AddHeader("X-ClearTax-Auth-Token", EInvoiceToken); 
            request.AddHeader("x-cleartax-product", "EInvoice");
            request.AddHeader("gstin", GST_NO);
            request.AddHeader("owner_id", owner_id);

            request.AddHeader("Content-Type", "application/pdf");
            StringBuilder df = new StringBuilder();
            df.Append("{ \"ewb_numbers\": [ \"" + GST_BillNo + "\" ],\"print_type\":\"" + PrintType + "\"  }");
            request.AddParameter("application/json", df.ToString(), ParameterType.RequestBody);
            byte[] response = client.DownloadData(request);

            Response.ClearContent();
            Response.ClearHeaders();
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(response.ToArray());
            Response.Flush();
        //}
        //else
        //{
        //    string Doc_Id = ds.Tables[0].Rows[0]["Id"].ToString();

        //    var taxable_entities_id = ds.Tables[2].Rows[0]["Taxable_entity_name"].ToString();
        //    var Token = ds.Tables[2].Rows[0]["EwayBillToken"].ToString();
        //    var URL = "https://ewb.cleartax.in/";
        //    var client = new RestClient(URL + "/api/v0.1/taxable_entities/" + taxable_entities_id + "/ewaybill/download?print_type=" + PrintType + "");
        //    client.Timeout = -1;
        //    var request = new RestRequest(Method.POST);
        //    request.AddHeader("X-ClearTax-Auth-Token", Token);
        //    request.AddHeader("Content-Type", "application/pdf");
        //    StringBuilder df = new StringBuilder();
        //    df.Append("[ \"" + Doc_Id + "\" ]");
        //    request.AddParameter("application/json", df.ToString(), ParameterType.RequestBody);
        //    IRestResponse responsge = client.Execute(request);
        //    byte[] response = client.DownloadData(request);

        //    Response.ClearContent();
        //    Response.ClearHeaders();
        //    Response.ContentType = "application/pdf";
        //    Response.BinaryWrite(response.ToArray());
        //    Response.Flush();

        //}

    }
}