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
using System.Data.SqlClient;
using System.ComponentModel;
using System.Web.Script.Serialization;
using System.Xml;
using System.Dynamic;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
//using Newtonsoft.Json;
//using Newtonsoft.Json.Linq;


public partial class ExportOrder_UpDation_EwayBillAPI_Default2 : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //ExportOrder_UpDation_EwayBillAPI_Default2 foo = new ExportOrder_UpDation_EwayBillAPI_Default2();
        //DataSet dt = new DataSet();
        //string str = "Select RecieveData1 from Ol_TblClearTaxLog where Id = 78405";
        //dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
        //DataTable dt1 = foo.JsonStringToDataTable(dt.Tables[0].Rows[0][0].ToString());
        //if (GetResponse(dt.Tables[0].Rows[0][0].ToString(), "Error") != "")
        //{
        //    var t = GetResponse(dt.Tables[0].Rows[0][0].ToString(), "Error");
        //}

        //if (VaildColumn(dt1, "error_message", ""))
        //{
        //    var y = dt1.Rows[0]["error_message"].ToString();
        //}
        
        //string ty = GetResponse(dt.Tables[0].Rows[0][0].ToString());
        //DataTable dt1 = foo.JsonStringToDataTable(dt.Tables[0].Rows[0][0].ToString());
        ////jsonToDataTable(dt.Tables[0].Rows[0][0].ToString());
        //// jsonStringToCSV(dt.Tables[0].Rows[0][0].ToString());        

        string ChallanNo = "", CompCode = "", MatType = "", ChallanType = "0", EwayBillNo = "", TaskType = "1", LoginName = "";

        ChallanNo = Request.QueryString["ChallanNo"].ToString();
        CompCode = Request.QueryString["CompCode"].ToString();
        MatType = Request.QueryString["MatType"].ToString();
        ChallanType = Request.QueryString["ChallanType"].ToString();
        EwayBillNo = Request.QueryString["EwayBillNo"].ToString();
        TaskType = Request.QueryString["TaskType"].ToString();
        LoginName = Request.QueryString["LoginName"].ToString();
        string ApiPort = ConfigurationManager.AppSettings["ApiPort"].ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallMethod('" + ChallanNo + "','" + CompCode
            + "','" + MatType + "','" + ChallanType + "','" + EwayBillNo + "','" + TaskType + "','" + LoginName + "','" + ApiPort + "');", true);

    }

    [WebMethod]
    public static List<Dictionary<string, object>> BindDispatchFrom(string CompanyID)
    {
        DataTable dt = null;
        string str = "";
        str = "  Select PREMISES,Compcode from PREMISES where companyid = " + CompanyID + " and Delv_At ='Y' Order by PREMISES";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                if (col.DataType == typeof(DateTime))
                {
                    if (dr[col] != DBNull.Value)
                        row.Add(col.ColumnName, Convert.ToDateTime(dr[col]).ToString("dd-MMM-yyyy"));
                    else
                        row.Add(col.ColumnName, null);
                }
                else
                    row.Add(col.ColumnName, dr[col]);
            }
            rows.Add(row);
        }
        return rows;
    }

    [WebMethod]
    public static List<Dictionary<string, object>> BindShipTo(string PartyID)
    {
        DataTable dt = null;
        string str = "";
        str = "  Select Id DataID,Name DataValue from PTY_MT  where [TYPE] not in ('Buyer','NOT IN USE','Loan and Advance','Freight','BANK','Order Debtor','Others','Store') or id = " + PartyID + " Order by 2";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                if (col.DataType == typeof(DateTime))
                {
                    if (dr[col] != DBNull.Value)
                        row.Add(col.ColumnName, Convert.ToDateTime(dr[col]).ToString("dd-MMM-yyyy"));
                    else
                        row.Add(col.ColumnName, null);
                }
                else
                    row.Add(col.ColumnName, dr[col]);
            }
            rows.Add(row);
        }
        return rows;
    }


    [WebMethod]
    public static List<Dictionary<string, object>> BindDocumentType(string Transaction_Type, string Transaction_Sub_Type, string Matype)
    {
        DataTable dt = null;
        string str = "";
        str = "Select case when '" + Matype + "' = 'T' then Inv_Document_Type_val else  Document_Type End Document_Type from TBlSupplyTypeDOCMap where  Transaction_Type='" + Transaction_Type + "' and  Transaction_Sub_Type='" + Transaction_Sub_Type + "' Order by Srno ";
        if (Transaction_Sub_Type == "")
            str = "Select distinct Transaction_Sub_Type from TBlSupplyTypeDOCMap where  Transaction_Type='" + Transaction_Type + "'  ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                if (col.DataType == typeof(DateTime))
                {
                    if (dr[col] != DBNull.Value)
                        row.Add(col.ColumnName, Convert.ToDateTime(dr[col]).ToString("dd-MMM-yyyy"));
                    else
                        row.Add(col.ColumnName, null);
                }
                else
                    row.Add(col.ColumnName, dr[col]);
            }
            rows.Add(row);
        }
        return rows;
    }



    [WebMethod]
    public static List<Dictionary<string, object>> GetChallanDetail(string ChallanNo, string Compcode, string Matype)
    {
        DataTable dt = null;
        string str = "";
        str = "Sp_Challan_forEWayBill '" + ChallanNo + "','" + Compcode + "','" + Matype + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                if (col.DataType == typeof(DateTime))
                {
                    if (dr[col] != DBNull.Value)
                        row.Add(col.ColumnName, Convert.ToDateTime(dr[col]).ToString("dd-MMM-yyyy"));
                    else
                        row.Add(col.ColumnName, null);
                }
                else
                    row.Add(col.ColumnName, dr[col]);
            }
            rows.Add(row);
        }
        return rows;
    }

    [WebMethod]
    public static string CancelEwayBill(string ChallanNo, string Compcode, string Matype, string TransMode
        , string TransporterId, string TransporterName, string TransDistance, string TransDocNo, string TransDocDate, string VehicleType, string SUBSUPPLYDESC
        , string UpdateReason, string UpdateRemark, int UpdateType, string cancellationReason, string CancelledRemark, string ExtendValidReason
        , string RemDistance, string ExtendValidRemark, string Reject, string UpdateVehicleNo, string EwayBillNo, int ChallanType, string LoginName
        )
    {

        try
        {

            string str = " Sp_Challan_forEWayBill_ClearTax '" + ChallanNo + "','" + Compcode + "','" + Matype + "','0','' ";

            DataSet ds = new DataSet();
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

            var client = new RestClient();
            var request = new RestRequest(Method.PUT);
            StringBuilder df = new StringBuilder();
            string Doc_Id = "";
            if (Matype != "T")
            {
                Doc_Id = ds.Tables[0].Rows[0]["Id"].ToString();
                var taxable_entities_id = ds.Tables[2].Rows[0]["Taxable_entity_name"].ToString();
                var Token = ds.Tables[2].Rows[0]["EwayBillToken"].ToString();
                var URL = "https://ewb.cleartax.in/";
                client = new RestClient(URL + "/api/v0.1/taxable_entities/" + taxable_entities_id + "/ewb_activity/CANCEL_EWB");

                request.AddHeader("X-ClearTax-Auth-Token", Token);
                request.AddHeader("Content-Type", "application/json");

                // df.Append("[ \"RC83SF2021000019\" ]");
                df.Append("{\"ewb_client_ids\":[\n\"" + Doc_Id + "\"\n],\"cancel_reason\":\"" + cancellationReason + "\",\"remark\":\"" + CancelledRemark + "\" }");
            }
            else
            {
                Doc_Id = ds.Tables[0].Rows[0]["GST_BillNo"].ToString();
                var GST_NO = ds.Tables[2].Rows[0]["GST_NO"].ToString();
                var owner_id = ds.Tables[2].Rows[0]["owner_id"].ToString();
                var EInvoiceToken = ds.Tables[2].Rows[0]["EInvoiceToken"].ToString();

                var URL = "https://api-einv.cleartax.in/";
                client = new RestClient(URL + "/v2/eInvoice/ewaybill/cancel");

                request.AddHeader("X-ClearTax-Auth-Token", EInvoiceToken);
                request.AddHeader("gstin", GST_NO);
                request.AddHeader("owner_id", owner_id);
                request.AddHeader("Content-Type", "application/json");
                df.Append("{\"ewbNo\":[\n\"" + Doc_Id + "\"\n],\"cancelRsnCode\":\"" + cancellationReason + "\",\"cancelRmrk\":\"" + CancelledRemark + "\" }");

            }
            client.Timeout = -1;

            request.AddParameter("application/json", df.ToString(), ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);

            CreateLog("Eway Bill", df.ToString(), response.Content, "Cancelled", LoginName);


            if (response.ErrorMessage != null)
                return response.ErrorMessage;
            else
            {
                //if (Matype == "P")
                //    str = "update Production Set EwayBillStatus ='Cancelled'   where DocumentId = '" + Doc_Id + "' ";
                //if (Matype == "F")
                //    str = "update issueF Set EwayBillStatus ='Cancelled'   where DocumentId = '" + Doc_Id + "' ";
                //if (Matype == "A")
                //    str = "update issueA Set EwayBillStatus ='Cancelled'   where DocumentId = '" + Doc_Id + "' ";

                str = "  Ol_SPGenCancelled '" + LoginName + "','" + Doc_Id + "','" + Matype + "','" + cancellationReason + "','" + CancelledRemark + "'";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);


                return "2";
            }
        }
        catch (Exception e)
        {
            return e.Message;
        }

    }


    static string DataTableToJsonObjClearTax_Update(DataSet ds)
    {

        StringBuilder JsonString = new StringBuilder();
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            JsonString.Append("[{");
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                JsonString.Append("\"transport_mode\":" + "\"" + ds.Tables[0].Rows[i]["transport_mode"].ToString() + "\",");
                JsonString.Append("\"transporter_gstin\":" + "\"" + ds.Tables[0].Rows[i]["TransporterId"].ToString() + "\",");
                JsonString.Append("\"transporter_name\":" + "\"" + ds.Tables[0].Rows[i]["transporterName"].ToString() + "\",");
                //JsonString.Append("\"transporter_from_place\":" + "\"\",");
                JsonString.Append("\"transporter_from_place\":" + "\"" + ds.Tables[0].Rows[i]["PlaceOfChange"].ToString() + "\",");
                JsonString.Append("\"transporter_from_state\":" + "\"" + ds.Tables[0].Rows[i]["dispatch_from_state"].ToString() + "\",");
                JsonString.Append("\"transport_doc_number\":" + "\"" + ds.Tables[0].Rows[i]["TransDocNo"].ToString() + "\",");
                JsonString.Append("\"transport_date\":" + "\"" + ds.Tables[0].Rows[i]["TransDocDate"].ToString() + "\",");
                JsonString.Append("\"vehicle_number\":" + "\"" + ds.Tables[0].Rows[i]["vehicle_number"].ToString() + "\",");
                JsonString.Append("\"vehicle_type\":" + "\"" + ds.Tables[0].Rows[i]["VehicleType"].ToString() + "\",");
                JsonString.Append("\"update_reason\":" + "\"" + ds.Tables[0].Rows[i]["EwayUpdateReasonCode"].ToString() + "\",");
                JsonString.Append("\"update_remarks\":" + "\"" + ds.Tables[0].Rows[i]["EwayUpdateReasonRemark"].ToString() + "\",");
                JsonString.Append("\"id\":" + "\"" + ds.Tables[0].Rows[i]["document_number"].ToString() + "\"");
            }
            JsonString.Append("}]");


            return JsonString.ToString();
        }
        else
        {
            return null;
        }
    }

    static string DataTableToJsonObjClearTax(DataSet ds)
    {

        StringBuilder JsonString = new StringBuilder();
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            JsonString.Append("[{");
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                JsonString.Append("\"id\":" + "\"" + ds.Tables[0].Rows[i]["id"].ToString() + "\",");
                JsonString.Append("\"transaction_date\":" + "\"" + ds.Tables[0].Rows[i]["transaction_date"].ToString() + "\",");
                JsonString.Append("\"source\":\"USER\",");
                JsonString.Append("\"document_number\":" + "\"" + ds.Tables[0].Rows[i]["document_number"].ToString() + "\",");
                JsonString.Append("\"type\":" + "\"" + ds.Tables[0].Rows[i]["type"].ToString() + "\",");
                JsonString.Append("\"transport_mode\":" + "\"" + ds.Tables[0].Rows[i]["transport_mode"].ToString() + "\",");

                if (ds.Tables[0].Rows[i]["TransporterId"].ToString() != "")
                    JsonString.Append("\"transporter_gstin\":" + "\"" + ds.Tables[0].Rows[i]["TransporterId"].ToString() + "\",");

                if (ds.Tables[0].Rows[i]["TransporterName"].ToString() != "")
                    JsonString.Append("\"transporter_name\":" + "\"" + ds.Tables[0].Rows[i]["TransporterName"].ToString() + "\",");

                if (ds.Tables[0].Rows[i]["Transporter_from_place"].ToString() != "")
                    JsonString.Append("\"transporter_from_place\":" + "\"" + ds.Tables[0].Rows[i]["Transporter_from_place"].ToString() + "\",");
                if (ds.Tables[0].Rows[i]["Transporter_from_State"].ToString() != "")
                    JsonString.Append("\"transporter_from_state\":" + "\"" + ds.Tables[0].Rows[i]["Transporter_from_State"].ToString() + "\",");
                if (ds.Tables[0].Rows[i]["TransDocNo"].ToString() != "")
                    JsonString.Append("\"transport_doc_number\":" + "\"" + ds.Tables[0].Rows[i]["TransDocNo"].ToString() + "\",");
                if (ds.Tables[0].Rows[i]["TransDocDate"].ToString() != "")
                    JsonString.Append("\"transport_date\":" + "\"" + ds.Tables[0].Rows[i]["TransDocDate"].ToString() + "\",");


                JsonString.Append("\"dispatch_from_state\":" + "\"" + ds.Tables[0].Rows[i]["dispatch_from_state"].ToString() + "\",");
                JsonString.Append("\"sub_supply\":" + "\"" + ds.Tables[0].Rows[i]["sub_supply"].ToString() + "\",");
                JsonString.Append("\"sub_supply_desc\":" + "\"" + ds.Tables[0].Rows[i]["SUBSUPPLYDESC"].ToString() + "\",");
                JsonString.Append("\"distance\":" + "\"" + ds.Tables[0].Rows[i]["distance"].ToString() + "\",");
                JsonString.Append("\"vehicle_number\":" + "\"" + ds.Tables[0].Rows[i]["vehicle_number"].ToString() + "\",");
                JsonString.Append("\"document_type\":" + "\"" + ds.Tables[0].Rows[i]["document_type"].ToString() + "\",");

                JsonString.Append("\"seller\": { ");
                JsonString.Append("\"address1\":" + "\"" + ds.Tables[0].Rows[i]["seller_address1"].ToString() + "\",");
                if (ds.Tables[0].Rows[i]["seller_address2"].ToString() != "")
                    JsonString.Append("\"address2\":" + "\"" + ds.Tables[0].Rows[i]["seller_address2"].ToString() + "\",");
                JsonString.Append("\"city\":" + "\"" + ds.Tables[0].Rows[i]["seller_city"].ToString() + "\",");
                JsonString.Append("\"gstin\":" + "\"" + ds.Tables[0].Rows[i]["seller_gstin"].ToString() + "\",");
                JsonString.Append("\"name\":" + "\"" + ds.Tables[0].Rows[i]["seller_name"].ToString() + "\",");
                JsonString.Append("\"state\":" + "\"" + ds.Tables[0].Rows[i]["seller_state"].ToString() + "\",");
                JsonString.Append("\"zip_code\":" + "\"" + ds.Tables[0].Rows[i]["seller_zip_code"].ToString() + "\" ");
                JsonString.Append(" }, ");

                JsonString.Append("\"receiver\": { ");
                JsonString.Append("\"address1\":" + "\"" + ds.Tables[0].Rows[i]["receiver_address1"].ToString() + "\",");
                if (ds.Tables[0].Rows[i]["receiver_address2"].ToString() != "")
                    JsonString.Append("\"address2\":" + "\"" + ds.Tables[0].Rows[i]["receiver_address2"].ToString() + "\",");
                JsonString.Append("\"city\":" + "\"" + ds.Tables[0].Rows[i]["receiver_city"].ToString() + "\",");
                JsonString.Append("\"gstin\":" + "\"" + ds.Tables[0].Rows[i]["receiver_gstin"].ToString() + "\",");
                JsonString.Append("\"name\":" + "\"" + ds.Tables[0].Rows[i]["receiver_name"].ToString() + "\",");
                JsonString.Append("\"state\":" + "\"" + ds.Tables[0].Rows[i]["receiver_state"].ToString() + "\",");
                JsonString.Append("\"zip_code\":" + "\"" + ds.Tables[0].Rows[i]["receiver_zip_code"].ToString() + "\" ");
                JsonString.Append(" }, ");

                JsonString.Append("\"consignee\": { ");
                JsonString.Append("\"address1\":" + "\"" + ds.Tables[0].Rows[i]["consignee_Address1"].ToString() + "\",");
                if (ds.Tables[0].Rows[i]["consignee_Address2"].ToString() != "")
                    JsonString.Append("\"address2\":" + "\"" + ds.Tables[0].Rows[i]["consignee_Address2"].ToString() + "\",");
                JsonString.Append("\"name\":" + "\"" + ds.Tables[0].Rows[i]["consignee_Name"].ToString() + "\",");
                JsonString.Append("\"gstin\":" + "\"" + ds.Tables[0].Rows[i]["consignee_gstin"].ToString() + "\",");
                JsonString.Append("\"city\":" + "\"" + ds.Tables[0].Rows[i]["consignee_City"].ToString() + "\",");
                JsonString.Append("\"state\":" + "\"" + ds.Tables[0].Rows[i]["consignee_State"].ToString() + "\",");
                JsonString.Append("\"zip_code\":" + "\"" + ds.Tables[0].Rows[i]["consignee_zip_code"].ToString() + "\" ");
                JsonString.Append(" }, ");

                JsonString.Append("\"line_items\": [ ");
                for (int j = 0; j < ds.Tables[1].Rows.Count; j++)
                {
                    JsonString.Append(" { ");
                    JsonString.Append("\"cess_rate\":" + "\"" + ds.Tables[1].Rows[j]["cess_rate"].ToString() + "\",");
                    JsonString.Append("\"cess_val\":" + "\"" + ds.Tables[1].Rows[j]["cess_val"].ToString() + "\",");
                    JsonString.Append("\"cgst_rate\":" + "\"" + ds.Tables[1].Rows[j]["cgst_rate"].ToString() + "\",");
                    JsonString.Append("\"cgst_val\":" + "\"" + ds.Tables[1].Rows[j]["cgst_val"].ToString() + "\",");
                    JsonString.Append("\"description\":" + "\"" + ds.Tables[1].Rows[j]["description"].ToString() + "\",");
                    JsonString.Append("\"gst_code\":" + "\"" + ds.Tables[1].Rows[j]["gst_code"].ToString() + "\",");
                    JsonString.Append("\"igst_rate\":" + "\"" + ds.Tables[1].Rows[j]["igst_rate"].ToString() + "\",");
                    JsonString.Append("\"igst_val\":" + "\"" + ds.Tables[1].Rows[j]["igst_val"].ToString() + "\",");
                    JsonString.Append("\"item_code\":" + "\"" + ds.Tables[1].Rows[j]["item_code"].ToString() + "\",");
                    JsonString.Append("\"quantity\":" + "\"" + ds.Tables[1].Rows[j]["quantity"].ToString() + "\",");
                    JsonString.Append("\"serial_number\":" + "\"" + ds.Tables[1].Rows[j]["serial_number"].ToString() + "\",");
                    JsonString.Append("\"sgst_rate\":" + "\"" + ds.Tables[1].Rows[j]["sgst_rate"].ToString() + "\",");
                    JsonString.Append("\"sgst_val\":" + "\"" + ds.Tables[1].Rows[j]["sgst_val"].ToString() + "\",");
                    JsonString.Append("\"taxable_val\":" + "\"" + ds.Tables[1].Rows[j]["taxable_val"].ToString() + "\",");
                    JsonString.Append("\"unit_of_measurement\":" + "\"" + ds.Tables[1].Rows[j]["unit_of_measurement"].ToString() + "\" ");
                    if (ds.Tables[1].Rows.Count - 1 == j)
                        JsonString.Append(" } ");
                    else
                        JsonString.Append(" }, ");
                }
                JsonString.Append(" ], ");
                JsonString.Append("\"other_val\":" + "\"" + ds.Tables[0].Rows[i]["TCS_Value"].ToString() + "\",");

                JsonString.Append("\"total_taxable_val\":" + "\"" + ds.Tables[0].Rows[i]["total_taxable_val"].ToString() + "\",");
                JsonString.Append("\"total_cgst_val\":" + "\"" + ds.Tables[0].Rows[i]["total_cgst_val"].ToString() + "\",");
                JsonString.Append("\"total_sgst_val\":" + "\"" + ds.Tables[0].Rows[i]["total_sgst_val"].ToString() + "\",");
                JsonString.Append("\"total_igst_val\":" + "\"" + ds.Tables[0].Rows[i]["total_igst_val"].ToString() + "\",");
                JsonString.Append("\"total_val\":" + "\"" + ds.Tables[0].Rows[i]["total_val"].ToString() + "\"");
            }
            JsonString.Append("}]");

            return JsonString.ToString();
        }
        else
        {
            return null;
        }
    }

    static string DataTableToJsonObjClearTax_ExportInv(DataSet ds)
    {

        StringBuilder JsonString = new StringBuilder();
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            JsonString.Append("{");
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {

                JsonString.Append("\"DocumentNumber\":" + "\"" + ds.Tables[0].Rows[i]["DocumentNumber"].ToString() + "\",");
                JsonString.Append("\"DocumentType\":" + "\"" + ds.Tables[0].Rows[i]["DocumentType"].ToString() + "\",");
                JsonString.Append("\"DocumentDate\":" + "\"" + ds.Tables[0].Rows[i]["DocumentDate"].ToString() + "\",");
                //   JsonString.Append("\"source\":\"USER\",");
                JsonString.Append("\"SupplyType\":" + "\"" + ds.Tables[0].Rows[i]["SupplyType"].ToString() + "\",");
                JsonString.Append("\"SubSupplyType\":" + "\"" + ds.Tables[0].Rows[i]["SubSupplyType"].ToString() + "\",");
                JsonString.Append("\"SubSupplyTypeDesc\":" + "\"" + ds.Tables[0].Rows[i]["SubSupplyTypeDesc"].ToString() + "\",");
                JsonString.Append("\"TransactionType\":" + "\"" + ds.Tables[0].Rows[i]["TransactionType"].ToString() + "\",");

                JsonString.Append("\"BuyerDtls\": { ");
                JsonString.Append("\"Gstin\":" + "\"" + ds.Tables[0].Rows[i]["Buyer_Gstin"].ToString() + "\",");
                JsonString.Append("\"LglNm\":" + "\"" + ds.Tables[0].Rows[i]["Buyer_LglNm"].ToString() + "\",");
                JsonString.Append("\"TrdNm\":" + "\"" + ds.Tables[0].Rows[i]["Buyer_TrdNm"].ToString() + "\",");
                JsonString.Append("\"Addr1\":" + "\"" + ds.Tables[0].Rows[i]["Buyer_Addr1"].ToString() + "\",");
                if (ds.Tables[0].Rows[i]["Buyer_Addr2"].ToString() != "")
                    JsonString.Append("\"Addr2\":" + "\"" + ds.Tables[0].Rows[i]["Buyer_Addr2"].ToString() + "\",");
                JsonString.Append("\"Loc\":" + "\"" + ds.Tables[0].Rows[i]["Buyer_Loc"].ToString() + "\",");
                JsonString.Append("\"Pin\":" + "\"" + ds.Tables[0].Rows[i]["Buyer_Pin"].ToString() + "\",");
                JsonString.Append("\"Stcd\":" + "\"" + ds.Tables[0].Rows[i]["Buyer_Statecd"].ToString() + "\" ");
                JsonString.Append(" }, ");

                JsonString.Append("\"SellerDtls\": { ");
                JsonString.Append("\"Gstin\":" + "\"" + ds.Tables[0].Rows[i]["seller_gstin"].ToString() + "\",");
                JsonString.Append("\"LglNm\":" + "\"" + ds.Tables[0].Rows[i]["Seller_LglNm"].ToString() + "\",");
                JsonString.Append("\"TrdNm\":" + "\"" + ds.Tables[0].Rows[i]["Seller_TrdNm"].ToString() + "\",");
                JsonString.Append("\"Addr1\":" + "\"" + ds.Tables[0].Rows[i]["Seller_Addr1"].ToString() + "\",");
                if (ds.Tables[0].Rows[i]["Seller_Addr2"].ToString() != "")
                    JsonString.Append("\"Addr2\":" + "\"" + ds.Tables[0].Rows[i]["Seller_Addr2"].ToString() + "\",");
                JsonString.Append("\"Loc\":" + "\"" + ds.Tables[0].Rows[i]["seller_Loc"].ToString() + "\",");
                JsonString.Append("\"Pin\":" + "\"" + ds.Tables[0].Rows[i]["Seller_Pin"].ToString() + "\",");
                JsonString.Append("\"Stcd\":" + "\"" + ds.Tables[0].Rows[i]["Seller_Statecd"].ToString() + "\" ");
                JsonString.Append(" }, ");


                JsonString.Append("\"ExpShipDtls\": { ");
                JsonString.Append("\"LglNm\":" + "\"" + ds.Tables[0].Rows[i]["ExpShipDtls_LglNm"].ToString() + "\", ");
                JsonString.Append("\"Addr1\":" + "\"" + ds.Tables[0].Rows[i]["ExpShipDtls_Addr1"].ToString() + "\",");
                if (ds.Tables[0].Rows[i]["ExpShipDtls_Addr2"].ToString() != "")
                    JsonString.Append("\"Addr2\":" + "\"" + ds.Tables[0].Rows[i]["ExpShipDtls_Addr2"].ToString() + "\",");
                JsonString.Append("\"Loc\":" + "\"" + ds.Tables[0].Rows[i]["ExpShipDtls_Loc"].ToString() + "\",");
                JsonString.Append("\"Pin\":" + "\"" + ds.Tables[0].Rows[i]["ExpShipDtls_Pin"].ToString() + "\",");
                JsonString.Append("\"Stcd\":" + "\"" + ds.Tables[0].Rows[i]["ExpShipDtls_Stcd"].ToString() + "\" ");
                JsonString.Append(" }, ");

                JsonString.Append("\"DispDtls\": { ");
                JsonString.Append("\"Nm\":" + "\"" + ds.Tables[0].Rows[i]["Disp_Nm"].ToString() + "\",");
                JsonString.Append("\"Addr1\":" + "\"" + ds.Tables[0].Rows[i]["Disp_Addr1"].ToString() + "\",");
                if (ds.Tables[0].Rows[i]["Disp_Addr2"].ToString() != "")
                    JsonString.Append("\"Addr2\":" + "\"" + ds.Tables[0].Rows[i]["Disp_Addr2"].ToString() + "\",");
                JsonString.Append("\"Loc\":" + "\"" + ds.Tables[0].Rows[i]["Disp_Loc"].ToString() + "\",");
                JsonString.Append("\"Pin\":" + "\"" + ds.Tables[0].Rows[i]["Disp_Pin"].ToString() + "\",");
                JsonString.Append("\"Stcd\":" + "\"" + ds.Tables[0].Rows[i]["Disp_Stcd"].ToString() + "\" ");
                JsonString.Append(" }, ");

                JsonString.Append("\"ItemList\": [ ");
                for (int j = 0; j < ds.Tables[1].Rows.Count; j++)
                {
                    JsonString.Append(" { ");

                    JsonString.Append("\"PrdDesc\":" + "\"" + ds.Tables[1].Rows[j]["PrdDesc"].ToString() + "\",");
                    JsonString.Append("\"HsnCd\":" + "\"" + ds.Tables[1].Rows[j]["HsnCd"].ToString() + "\",");
                    JsonString.Append("\"Qty\":" + "\"" + ds.Tables[1].Rows[j]["Qty"].ToString() + "\",");
                    JsonString.Append("\"Unit\":" + "\"" + ds.Tables[1].Rows[j]["Unit"].ToString() + "\",");
                    JsonString.Append("\"AssAmt\":" + "\"" + ds.Tables[1].Rows[j]["AssAmt"].ToString() + "\",");
                    JsonString.Append("\"CgstRt\":" + "\"" + ds.Tables[1].Rows[j]["cgst_per"].ToString() + "\",");
                    JsonString.Append("\"CgstAmt\":" + "\"" + ds.Tables[1].Rows[j]["cgst_val"].ToString() + "\",");
                    JsonString.Append("\"SgstRt\":" + "\"" + ds.Tables[1].Rows[j]["sgst_per"].ToString() + "\",");
                    JsonString.Append("\"SgstAmt\":" + "\"" + ds.Tables[1].Rows[j]["sgst_val"].ToString() + "\",");

                    JsonString.Append("\"IgstRt\":" + "\"" + ds.Tables[1].Rows[j]["igst_per"].ToString() + "\",");
                    JsonString.Append("\"IgstAmt\":" + "\"" + ds.Tables[1].Rows[j]["igst_val"].ToString() + "\",");

                    //  JsonString.Append("\"CesRt\":" + "\"" + ds.Tables[1].Rows[j]["cess_rate"].ToString() + "\",");
                    //  JsonString.Append("\"CesAmt\":" + "\"" + ds.Tables[1].Rows[j]["cess_val"].ToString() + "\",");
                    // JsonString.Append("\"OthChrg\":" + "\"" + ds.Tables[1].Rows[j]["OthChrg"].ToString() + "\",");
                    //  JsonString.Append("\"CesNonAdvAmt\":" + "\"" + ds.Tables[1].Rows[j]["CesNonAdvAmt"].ToString() + "\" ");

                    JsonString.Length = JsonString.Length - 1;

                    if (ds.Tables[1].Rows.Count - 1 == j)
                        JsonString.Append(" } ");
                    else
                        JsonString.Append(" }, ");
                }
                JsonString.Append(" ], ");

                JsonString.Append("\"TotalInvoiceAmount\":" + "\"" + ds.Tables[0].Rows[i]["TotInvVal"].ToString() + "\",");
                if (ds.Tables[0].Rows[i]["TotalCgstAmount"].ToString() != "" && ds.Tables[0].Rows[i]["TotalCgstAmount"].ToString() != "0")
                    JsonString.Append("\"TotalCgstAmount\":" + "\"" + ds.Tables[0].Rows[i]["TotalCgstAmount"].ToString() + "\",");
                if (ds.Tables[0].Rows[i]["TotalSgstAmount"].ToString() != "" && ds.Tables[0].Rows[i]["TotalSgstAmount"].ToString() != "0")
                    JsonString.Append("\"TotalSgstAmount\":" + "\"" + ds.Tables[0].Rows[i]["TotalSgstAmount"].ToString() + "\",");
                if (ds.Tables[0].Rows[i]["TotalIgstAmount"].ToString() != "" && ds.Tables[0].Rows[i]["TotalIgstAmount"].ToString() != "0")
                    JsonString.Append("\"TotalIgstAmount\":" + "\"" + ds.Tables[0].Rows[i]["TotalIgstAmount"].ToString() + "\",");
                JsonString.Append("\"TotalAssessableAmount\":" + "\"" + ds.Tables[0].Rows[i]["AssVal"].ToString() + "\", ");

                if (ds.Tables[0].Rows[i]["TransId"].ToString() != "")
                    JsonString.Append("\"TransId\":" + "\"" + ds.Tables[0].Rows[i]["TransId"].ToString() + "\",");

                if (ds.Tables[0].Rows[i]["TransName"].ToString() != "")
                    JsonString.Append("\"TransName\":" + "\"" + ds.Tables[0].Rows[i]["TransName"].ToString() + "\",");

                if (ds.Tables[0].Rows[i]["TransMode"].ToString() != "")
                    JsonString.Append("\"TransMode\":" + "\"" + ds.Tables[0].Rows[i]["TransMode"].ToString() + "\",");

                JsonString.Append("\"distance\":" + "\"" + ds.Tables[0].Rows[i]["distance"].ToString() + "\",");

                if (ds.Tables[0].Rows[i]["TransDocNo"].ToString() != "")
                    JsonString.Append("\"TransDocNo\":" + "\"" + ds.Tables[0].Rows[i]["TransDocNo"].ToString() + "\",");

                if (ds.Tables[0].Rows[i]["TransDocDate"].ToString() != "")
                    JsonString.Append("\"TransDocDate\":" + "\"" + ds.Tables[0].Rows[i]["TransDocDate"].ToString() + "\",");

                if (ds.Tables[0].Rows[i]["VehNo"].ToString() != "")
                    JsonString.Append("\"VehNo\":" + "\"" + ds.Tables[0].Rows[i]["VehNo"].ToString() + "\",");

                if (ds.Tables[0].Rows[i]["VehType"].ToString() != "")
                    JsonString.Append("\"VehType\":" + "\"" + ds.Tables[0].Rows[i]["VehType"].ToString() + "\",");

                JsonString.Length = JsonString.Length - 1;

            }
            JsonString.Append("}");

            return JsonString.ToString();
        }
        else
        {
            return null;
        }
    }

    static string geturl(string AType, string taxable_entities_id, string activity_type)
    {
        var URL = "";
        //if (AType == "Generate")
        //{
        URL = "https://ewb.cleartax.in/";
        // URL = "https://ewbbackend-preprodpub-http.internal.cleartax.co/";
        //if (activity_type == "update_transporter")
        //    URL = URL + "/gst/v0.1/taxable_entities/" + taxable_entities_id;
        //else
        URL = URL + "/api/v0.1/taxable_entities/" + taxable_entities_id;
        // var client = new RestClient(URL + "/api/v0.1/taxable_entities/" + taxable_entities_id + "/ewaybills_v2?activity_type=" + activity_type + "");
        // }
        return URL;
    }


    public DataTable JsonStringToDataTable(string jsonString)
    {
        DataTable dt = new DataTable();
        string[] jsonStringArray = Regex.Split(jsonString.Replace("[", "").Replace("]", ""), "},{");
        List<string> ColumnsName = new List<string>();
        foreach (string jSA in jsonStringArray)
        {
            string[] jsonStringData = Regex.Split(jSA.Replace("{", "").Replace("}", ""), ",");
            foreach (string ColumnsNameData in jsonStringData)
            {
                try
                {
                    int idx = ColumnsNameData.IndexOf(":");
                    string ColumnsNameString = "";
                    try
                    {
                        ColumnsNameString = ColumnsNameData.Substring(0, idx - 1).Replace("\"", "");
                    }
                    catch { }
                    if (!ColumnsName.Contains(ColumnsNameString))
                    {
                        ColumnsName.Add(ColumnsNameString);
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception(string.Format("Error Parsing Column Name : {0}", ColumnsNameData));
                }
            }
            break;
        }
        foreach (string AddColumnName in ColumnsName)
        {
            dt.Columns.Add(AddColumnName);
        }
        foreach (string jSA in jsonStringArray)
        {
            string[] RowData = Regex.Split(jSA.Replace("{", "").Replace("}", ""), ",");
            DataRow nr = dt.NewRow();
            foreach (string rowData in RowData)
            {
                try
                {
                    int idx = rowData.IndexOf(":");
                    string RowColumns = rowData.Substring(0, idx - 1).Replace("\"", "");
                    string RowDataString = rowData.Substring(idx + 1).Replace("\"", "");
                    nr[RowColumns] = RowDataString;
                }
                catch (Exception ex)
                {
                    continue;
                }
            }
            dt.Rows.Add(nr);
        }
        return dt;
    }


    static string GetResponse(string JSONData, string Type)
    {
        var currentObject = JsonConvert.DeserializeObject<dynamic>(JSONData);
        while (currentObject is JArray)
            currentObject = currentObject[0];
        var foundObject = currentObject as JObject;
        var convertLocal = foundObject.ToObject<MyArray>();
        var Retmsg = "";


        if (convertLocal.ewb_status == null && Type == "Error")
        {
            if (convertLocal.GovtResponse.EwbNo == null)
            {
                for (var i = 0; i < convertLocal.GovtResponse.ErrorDetails.Count; i++)
                {
                    Retmsg += convertLocal.GovtResponse.ErrorDetails[i].ErrorMessage + " / ";
                }
            }
        }
        if (Type != "Error")
        {
            Retmsg = convertLocal.GovtResponse.EwbNo;
        }

        return Retmsg;
    }

    public class MyArray
    {
        [JsonProperty("custom_fields")]
        public object CustomFields { get; set; }

        [JsonProperty("ewb_status")]
        public string ewb_status { get; set; }

        [JsonProperty("document_status")]
        public string DocumentStatus { get; set; }

        [JsonProperty("error_response")]
        public object ErrorResponse { get; set; }

        [JsonProperty("errors")]
        public object Errors { get; set; }

        [JsonProperty("govt_response")]
        public GovtResponse GovtResponse { get; set; }
    }



    public class ErrorDetail
    {
        [JsonProperty("error_message")]
        public string ErrorMessage { get; set; }

        [JsonProperty("error_source")]
        public string ErrorSource { get; set; }
    }

    public class GovtResponse
    {
        [JsonProperty("EwbNo")]
        public string EwbNo { get; set; }

        [JsonProperty("ErrorDetails")]
        public List<ErrorDetail> ErrorDetails { get; set; }
    }


    public string jsonToDataTable(string jsonString)
    {
        JavaScriptSerializer jss = new JavaScriptSerializer();
        var JsonData = jss.Deserialize<dynamic>(jsonString);
        string ewb_number = "", ewb_status = "", error_msgs = "", govt_response = "";

        var result = new ExpandoObject();
        var dicData = result as IDictionary<String, object>;
        var govt_responseData = result as IDictionary<String, object>;

        string Id = "", message = ""; ;
        bool Status = false;

        try
        {
            Id = JsonData[0]["id"];
        }
        catch
        {

        }
        try
        {
            Status = JsonData[0]["status"];
        }
        catch
        {

        }
        try
        {
            error_msgs = (JsonData[0]["error_msgs"] == null ? "" : JsonData[0]["error_msgs"].ToString());
        }
        catch
        {

        }
        try
        {

            dicData = JsonData[0]["data"];

            foreach (var kvp in dicData)
            {
                if (kvp.Key == "ewb_number")
                {
                    ewb_number = (kvp.Value == null ? "" : kvp.Value.ToString());
                }

                if (kvp.Key == "ewb_status")
                {
                    ewb_status = (kvp.Value == null ? "" : kvp.Value.ToString());
                }
                if (kvp.Key == "ewb_status")
                {
                    ewb_status = (kvp.Value == null ? "" : kvp.Value.ToString());
                }
            }
        }
        catch
        {

        }
        try
        {
            foreach (var kvpRoot in JsonData)
            {
                foreach (var kvp in kvpRoot["govt_response"])
                {
                    if (kvp.Key == "EwbNo")
                    {
                        ewb_number = (kvp.Value == null ? "" : kvp.Value.ToString());
                    }

                }
            }

        }
        catch
        {

        }

        if (error_msgs == "")
        {
            try
            {
                dynamic d = JObject.Parse(jsonString);
                error_msgs = d.errors.err_1["message"];
            }
            catch
            {

            }

        }
        return error_msgs;
    }



    static bool VaildColumn(DataTable dt, string col, string matchString)
    {
        bool ret = false;
        if (dt.Columns.Contains(col))
        {
            if (dt.Rows[0][col].ToString() != "" && dt.Rows[0][col].ToString() != "null" && matchString == "")
            {
                ret = true;
            }

            if (dt.Rows[0][col].ToString() != "" && dt.Rows[0][col].ToString() != "null" && matchString == dt.Rows[0][col].ToString())
            {
                ret = true;
            }

        }
        return ret;
    }

    [WebMethod]
    public static string GenrateEwayBill(string ChallanNo, string Compcode, string Matype, string TransMode
        , string TransporterId, string TransporterName, string TransDistance, string TransDocNo, string TransDocDate, string VehicleType, string SUBSUPPLYDESC
        , string UpdateReason, string UpdateRemark, int UpdateType, string cancellationReason, string CancelledRemark, string ExtendValidReason
        , string RemDistance, string ExtendValidRemark, string Reject, string UpdateVehicleNo, string EwayBillNo, int ChallanType, string LoginName
        , string Cost, string GST_PER, string SupplyType, string SubType, string DocumentType, string DispatchFrom, string PlaceOfChange
        , string Transpoter_from_State, string Transpoter_from_place, string ShipTo
        )
    {
        var Error = "Data Error";
        try
        {
            ExportOrder_UpDation_EwayBillAPI_Default2 foo = new ExportOrder_UpDation_EwayBillAPI_Default2();


            string str = "";
            if (Matype == "A")
            {
                if (UpdateType == 1)
                {
                    str = "update issueA Set TransMode =" + TransMode + ",TransporterId ='" + TransporterId + "',TransporterName='" + TransporterName + "',";
                    str += "TransDistance='" + TransDistance + "' ,TransDocNo='" + TransDocNo + "'";
                    str += " ,TransDocDate=(case when '" + TransDocDate + "'='' then NUll else '" + TransDocDate + "' end ) ";
                    str += " ,Vehicle_No='" + UpdateVehicleNo + "',VehicleType='" + VehicleType + "',SUBSUPPLYDESC='" + SUBSUPPLYDESC + "'";
                    //  str += " ,WebTelEwayBillStatus=1,WebTelEwayBilldatetime=getdate()  ";
                    str += " ,EwayUpdateReasonCode='" + UpdateReason + "',EwayUpdateReasonRemark='" + UpdateRemark + "'";
                    str += " ,SupplyType='" + SupplyType + "',SubType='" + SubType + "',DocumentType='" + DocumentType + "',DisptachFrom='" + DispatchFrom
                        + "',PlaceOfChange='" + PlaceOfChange + "'";
                    str += " ,Transporter_from_place='" + Transpoter_from_place + "',Transporter_from_State='" + Transpoter_from_State + "'";
                    str += " ,ShipTo=" + ShipTo + "";
                    str += "  where ChallanNo   in (select item from dbo.Split('" + ChallanNo + "',','))  and  Compcode = '" + Compcode + "'";
                }
                else if (UpdateType == 2)
                {
                    str = "update issueA Set EwayBillCancelCode =" + cancellationReason + ",EwayBillCancelRemark ='" + CancelledRemark + "'";
                    str += "  where ChallanNo   in (select item from dbo.Split('" + ChallanNo + "',',')) and  Compcode = '" + Compcode + "'";
                }
                else if (UpdateType == 3)
                {
                    str = "update issueA Set EwayExtnReasonCode =" + ExtendValidReason + ",EwayRemainingDistance =" + RemDistance + " ";
                    str += " ,EwayExtnRemark ='" + ExtendValidRemark + "'";
                    str += "  where ChallanNo   in (select item from dbo.Split('" + ChallanNo + "',',')) and  Compcode = '" + Compcode + "'";
                }
                //else if (UpdateType == 4)
                //{
                //    return UpdateCSV(ChallanNo, Compcode, Matype, UpdateType, EwayBillNo);
                //}
            }

            else if (Matype == "F")
            {
                if (UpdateType == 1)
                {
                    str = "update IssueF_Return Set TransMode =" + TransMode + ",TransporterId ='" + TransporterId + "',TransporterName='" + TransporterName + "',";
                    str += "TransDistance='" + TransDistance + "' ,TransDocNo='" + TransDocNo + "'";
                    str += " ,TransDocDate=(case when '" + TransDocDate + "'='' then NUll else '" + TransDocDate + "' end ) ";
                    str += " ,Vehicle_No='" + UpdateVehicleNo + "',VehicleType='" + VehicleType + "',SUBSUPPLYDESC='" + SUBSUPPLYDESC + "'";
                    ///  str += " ,WebTelEwayBillStatus=1,WebTelEwayBilldatetime=getdate()  ";
                    str += " ,EwayUpdateReasonCode='" + UpdateReason + "',EwayUpdateReasonRemark='" + UpdateRemark + "'";
                    str += " ,SupplyType='" + SupplyType + "',SubType='" + SubType + "',DocumentType='" + DocumentType
                        + "',DisptachFrom='" + DispatchFrom + "',PlaceOfChange='" + PlaceOfChange + "'";
                    str += " ,Transporter_from_place='" + Transpoter_from_place + "',Transporter_from_State='" + Transpoter_from_State + "'";
                    str += " ,ShipTo=" + ShipTo + "";
                    str += "  where ChallanNo   in (select item from dbo.Split('" + ChallanNo + "',',')) and  Compcode = '" + Compcode + "'";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

                    str = "update issueF Set TransMode =" + TransMode + ",TransporterId ='" + TransporterId + "',TransporterName='" + TransporterName + "',";
                    str += "TransDistance='" + TransDistance + "' ,TransDocNo='" + TransDocNo + "'";
                    str += " ,TransDocDate=(case when '" + TransDocDate + "'='' then NUll else '" + TransDocDate + "' end ) ";
                    str += " ,Vehicle_No='" + UpdateVehicleNo + "',VehicleType='" + VehicleType + "',SUBSUPPLYDESC='" + SUBSUPPLYDESC + "'";
                    ///  str += " ,WebTelEwayBillStatus=1,WebTelEwayBilldatetime=getdate()  ";
                    str += " ,EwayUpdateReasonCode='" + UpdateReason + "',EwayUpdateReasonRemark='" + UpdateRemark + "'";
                    str += " ,SupplyType='" + SupplyType + "',SubType='" + SubType + "',DocumentType='" + DocumentType
                        + "',DisptachFrom='" + DispatchFrom + "',PlaceOfChange='" + PlaceOfChange + "'";
                    str += " ,Transporter_from_place='" + Transpoter_from_place + "',Transporter_from_State='" + Transpoter_from_State + "'";
                    str += " ,ShipTo=" + ShipTo + "";
                    str += "  where ChallanNo   in (select item from dbo.Split('" + ChallanNo + "',',')) and  Compcode = '" + Compcode + "'";

                }

                else if (UpdateType == 2)
                {
                    str = "update issueF Set EwayBillCancelCode =" + cancellationReason + ",EwayBillCancelRemark ='" + CancelledRemark + "'";
                    str += "  where ChallanNo   in (select item from dbo.Split('" + ChallanNo + "',',')) and  Compcode = '" + Compcode + "'";
                }

                else if (UpdateType == 3)
                {
                    str = "update issueF Set EwayExtnReasonCode =" + ExtendValidReason + ",EwayRemainingDistance =" + RemDistance + " ";
                    str += " ,EwayExtnRemark ='" + ExtendValidRemark + "'";
                    str += "  where ChallanNo   in (select item from dbo.Split('" + ChallanNo + "',',')) and  Compcode = '" + Compcode + "'";
                }
                //else if (UpdateType == 4)
                //{
                //    return UpdateCSV(ChallanNo, Compcode, Matype, UpdateType, EwayBillNo);
                //}


            }
            else if (Matype == "P")
            {
                if (UpdateType == 1)
                {
                    str = "update Production Set TransMode =" + TransMode + ",TransporterId ='" + TransporterId + "',TransporterName='" + TransporterName + "',";
                    str += "TransDistance='" + TransDistance + "' ,TransDocNo='" + TransDocNo + "'";
                    str += " ,TransDocDate=(case when '" + TransDocDate + "'='' then NUll else '" + TransDocDate + "' end ) ";
                    str += " ,Vehicle_No='" + UpdateVehicleNo + "',VehicleType='" + VehicleType + "',SUBSUPPLYDESC='" + SUBSUPPLYDESC + "'";
                    // str += " ,WebTelEwayBillStatus=1,WebTelEwayBilldatetime=getdate()  ";
                    str += " ,EwayUpdateReasonCode='" + UpdateReason + "',EwayUpdateReasonRemark='" + UpdateRemark + "',GarmentRate=" + Cost + ",Challan_GST_Per=" + GST_PER + " ";
                    str += " ,SupplyType='" + SupplyType + "',SubType='" + SubType + "',DocumentType='" + DocumentType
                        + "',DisptachFrom='" + DispatchFrom + "',PlaceOfChange='" + PlaceOfChange + "'";
                    str += " ,Transporter_from_place='" + Transpoter_from_place + "',Transporter_from_State='" + Transpoter_from_State + "'";
                    str += " ,ShipTo=" + ShipTo + "";
                    str += "  where Ch_ord_No   in (select item from dbo.Split('" + ChallanNo + "',','))  and  Compcode = '" + Compcode + "'";

                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

                    //str = "	Update G Set ";
                    //str += " SGST_Per = Case When Left(isNull(C.Gst_no,''),2) = Left(Isnull(V.StateCode,''),2) Then Isnull(G.Gst_per,0) / 2.0 Else 0 End, ";
                    //str += " CGST_Per = Case When Left(isNull(C.Gst_no,''),2) = Left(Isnull(V.StateCode,''),2) Then Isnull(G.Gst_per,0) / 2.0 Else 0 End, ";
                    //str += " IGST_Per = Case When Left(isNull(C.Gst_no,''),2) <> Left(Isnull(V.StateCode,''),2) Then Isnull(G.Gst_per,0) Else 0 End, ";
                    //str += " SGST_VAlue = Case When Left(isNull(C.Gst_no,''),2) = Left(Isnull(V.StateCode,''),2) Then ((((S1+S2+S3+S4+S5+S6+S7+S8+S9+S10+S11+S12+S13+S14+S15) * COST) * Isnull(G.Gst_per,0)) / 100) / 2 Else 0 End, ";
                    //str += " CGST_VAlue = Case When Left(isNull(C.Gst_no,''),2) = Left(Isnull(V.StateCode,''),2) Then ((((S1+S2+S3+S4+S5+S6+S7+S8+S9+S10+S11+S12+S13+S14+S15) * COST) * Isnull(G.Gst_per,0)) / 100) / 2 Else 0 End, ";
                    //str += " IGST_VAlue = Case When Left(isNull(C.Gst_no,''),2) <> Left(Isnull(V.StateCode,''),2) Then ((((S1+S2+S3+S4+S5+S6+S7+S8+S9+S10+S11+S12+S13+S14+S15) * COST) * Isnull(G.Gst_per,0)) / 100) Else 0 End	 ";
                    //str += " From Production	g ";
                    //str += " Left Join Premises	p On G.CompCode = P.CompCode ";
                    //str += " Left Join Company	c on P.CompanyID = C.ID ";
                    //str += " Left Join Pty_mt 	v on V.Id = G.party ";
                    //str += "  where g.Ch_ord_No   in (select item from dbo.Split('" + ChallanNo + "',','))  and  g.Compcode = '" + Compcode + "'";

                    str = "  sp_Calculate_ISS_GST 'P', '', '" + ChallanNo + "' ";

                }
                else if (UpdateType == 2)
                {
                    str = "update Production Set EwayBillCancelCode =" + cancellationReason + ",EwayBillCancelRemark ='" + CancelledRemark + "' ";
                    str += "  where ChallanNo   in (select item from dbo.Split('" + ChallanNo + "',',')) and  Compcode = '" + Compcode + "'";
                }
                else if (UpdateType == 3)
                {
                    str = "update Production Set EwayExtnReasonCode =" + ExtendValidReason + ",EwayRemainingDistance =" + RemDistance + " ";
                    str += " ,EwayExtnRemark ='" + ExtendValidRemark + "'";
                    str += "  where ChallanNo   in (select item from dbo.Split('" + ChallanNo + "',',')) and  Compcode = '" + Compcode + "'";
                }
                //else if (UpdateType == 4)
                //{
                //    return UpdateCSV(ChallanNo, Compcode, Matype, UpdateType, EwayBillNo);
                //}
            }
            else if (Matype == "T")
            {
                str = "update tblGst_Inv Set transport_mode ='" + TransMode + "',TransporterId ='" + TransporterId + "',TransporterName='" + TransporterName + "', ";
                str += " Distance='" + TransDistance + "' ,TransDocNo='" + TransDocNo + "'";
                str += " ,TransDocDate=(case when '" + TransDocDate + "'='' then NUll else '" + TransDocDate + "' end ) ";
                str += " ,vehicle_number='" + UpdateVehicleNo + "',VehicleType='" + VehicleType + "',SUBSUPPLYDESC='" + SUBSUPPLYDESC + "'";
                str += " ,SupplyType='" + SupplyType + "',SubType='" + SubType + "'";
                str += " ,DocumentType='" + DocumentType + "' ";
                str += "  where InvNo = '" + ChallanNo + "' ";
            }

            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

            Error = "";

            str = " Sp_Challan_forEWayBill_ClearTax '" + ChallanNo + "','" + Compcode + "','" + Matype + "','0','' ";
            //str = " Sp_Challan_forEWayBill_ClearTax 'RC83SF2021000019','RCMAN25','F','0','' ";
            DataSet dt = new DataSet();
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

            var taxable_entities_id = dt.Tables[2].Rows[0]["Taxable_entity_name"].ToString();
            var Token = dt.Tables[2].Rows[0]["EwayBillToken"].ToString();
            var GST_NO = dt.Tables[2].Rows[0]["GST_NO"].ToString();
            var owner_id = dt.Tables[2].Rows[0]["owner_id"].ToString();
            var EInvoiceToken = dt.Tables[2].Rows[0]["EInvoiceToken"].ToString();

            var request = new RestRequest(Method.PUT);
            if (Matype != "T")
                request.AddHeader("X-ClearTax-Auth-Token", Token);
            request.AddHeader("Content-Type", "application/json");

            if (ChallanType == 0)
            {
                string jsonContent = "";

                var client = new RestClient();

                if (Matype == "T")
                {
                    client = new RestClient("https://api-einv.cleartax.in/v3/ewaybill/generate");
                    request.AddHeader("X-ClearTax-Auth-Token", EInvoiceToken);
                    request.AddHeader("gstin", GST_NO);
                    request.AddHeader("owner_id", owner_id);
                    jsonContent = DataTableToJsonObjClearTax_ExportInv(dt);
                }
                else
                {
                    client = new RestClient(geturl("GENERATE_EWB", taxable_entities_id, "GENERATE_EWB") + "/ewaybills_v2?activity_type=GENERATE_EWB");
                    jsonContent = DataTableToJsonObjClearTax(dt);
                }
                client.Timeout = -1;

                request.AddParameter("application/json", jsonContent, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);

                DataTable dt1 = foo.JsonStringToDataTable(response.Content);
                CreateLog("Eway Bill", jsonContent, response.Content, "Generate", LoginName);

                if (Matype == "T")
                {
                    if (GetResponse(response.Content, "Error") != "")
                    {
                        return "0@" + GetResponse(response.Content, "Error");
                    }
                }

                if (VaildColumn(dt1, "error_message", ""))
                {
                    return "0@" + dt1.Rows[0]["error_message"].ToString();
                }
                else if (VaildColumn(dt1, "status", "true") || VaildColumn(dt1, "ewb_status", "GENERATED"))//dt1.Rows[0]["status"].ToString() == "true")
                {
                    string NewEwayBillNo = "";
                    if (Matype == "T")
                    {
                        NewEwayBillNo = GetResponse(response.Content, "");
                        str = " OL_SPUpdateChallan '" + ChallanNo + "','" + Compcode + "','" + Matype + "','" + NewEwayBillNo + "','',2";
                    }
                    else
                    {
                        NewEwayBillNo = VaildColumn(dt1, "ewb_number", "") ? dt1.Rows[0]["ewb_number"].ToString() : dt1.Rows[0]["EwbNo"].ToString();
                        string NewDocumentId = dt.Tables[0].Rows[0]["id"].ToString();
                        str = " OL_SPUpdateChallan '" + ChallanNo + "','" + Compcode + "','" + Matype + "','" + NewEwayBillNo + "','" + NewDocumentId + "'";
                    }
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
                    return "1@Eway Bill Generated successfully ! Eway Bill# " + NewEwayBillNo;
                }
                //else if (dt1.Rows[0]["status"].ToString() == "true")
                //{
                //    string NewDocumentId = dt.Tables[0].Rows[0]["id"].ToString();
                //    string NewEwayBillNo = dt1.Rows[0]["ewb_number"].ToString();
                //    str = " OL_SPUpdateChallan '" + ChallanNo + "','" + Compcode + "','" + Matype + "','" + NewEwayBillNo + "','" + NewDocumentId + "'";
                //    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
                //    return "1@Eway Bill Generated successfully ! Eway Bill# " + NewEwayBillNo;
                //}
                else if (dt1.Columns[1].Caption == "message")
                    return "0@" + dt1.Rows[0]["message"].ToString();
                else if (foo.jsonToDataTable(response.Content) != "")
                    return "0@" + foo.jsonToDataTable(response.Content);
                else if (VaildColumn(dt1, "error_msgs", ""))//else if (dt1.Rows[0]["error_msgs"].ToString() != "" && dt1.Rows[0]["error_msgs"].ToString() != "null")
                    return "0@" + dt1.Rows[0]["error_msgs"].ToString();
                else if (VaildColumn(dt1, "ewb_errors", ""))//else if (dt1.Rows[0]["ewb_errors"].ToString() != "" && dt1.Rows[0]["ewb_errors"].ToString() != "null")
                    return "0@" + dt1.Rows[0]["ewb_errors"].ToString();
                else if (response.ErrorMessage != null)
                    return "0@" + response.ErrorMessage;
                else
                {
                    string NewDocumentId = dt.Tables[0].Rows[0]["id"].ToString();
                    string NewEwayBillNo = VaildColumn(dt1, "ewb_number", "") ? dt1.Rows[0]["ewb_number"].ToString() : dt1.Rows[0]["EwbNo"].ToString();
                    str = " OL_SPUpdateChallan '" + ChallanNo + "','" + Compcode + "','" + Matype + "','" + NewEwayBillNo + "','" + NewDocumentId + "'";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
                    return "1@Eway Bill Generated successfully ! Eway Bill# " + NewEwayBillNo;
                }

            }
            else
            {

                var client = new RestClient(geturl("GENERATE_EWB", taxable_entities_id, "update_transporter") + "/ewaybills/update_transporter?activity_type=UPDATE_EWB");
                client.Timeout = -1;
                string jsonContent = DataTableToJsonObjClearTax_Update(dt);
                //request.AddBody(jsonContent);
                request.AddParameter("application/json", jsonContent, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);

                DataTable dt1 = foo.JsonStringToDataTable(response.Content);
                CreateLog("Eway Bill", jsonContent, response.Content, "Update", LoginName);
                if (dt1.Columns[1].Caption == "message")
                    return "0@" + dt1.Rows[0]["message"].ToString();
                else if (VaildColumn(dt1, "error_msgs", ""))
                    return "0@" + dt1.Rows[0]["error_msgs"].ToString();
                else if (VaildColumn(dt1, "ewb_errors", ""))
                    return "0@" + dt1.Rows[0]["ewb_errors"].ToString();
                else if (response.ErrorMessage != null)
                    return "0@" + response.ErrorMessage;
                else
                {
                    // string NewDocumentId = dt.Tables[0].Rows[0]["id"].ToString();
                    string NewEwayBillNo = dt1.Rows[0]["ewb_number"].ToString();
                    // str = " OL_SPUpdateChallan '" + ChallanNo + "','" + Compcode + "','" + Matype + "','" + NewEwayBillNo + "','" + NewDocumentId + "'";
                    //   SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
                    return "1@Eway Bill Updated successfully ! Eway Bill# " + NewEwayBillNo;
                }

            }


        }
        catch (Exception e)
        {
            if (Error == "")
                Error = e.Message;
            CreateLog("Eway Bill", ChallanNo, Error, (ChallanType == 0 ? "Generate" : "Update"), LoginName);
            return "0@" + Error;

        }
    }


    public static void CreateLog(string Type, string SendData, string RecieveData, string EventType, string UserName)
    {
        //    string UserName = HttpContext.Current.Session["USER_NAME"].ToString();
        string IPAddress = HttpContext.Current.Request.UserHostAddress;

        string[] ArrSendData = null;
        ArrSendData = SplitByLength(SendData, 7500);

        string[] ArrRecieveData = null;
        ArrRecieveData = SplitByLength(RecieveData, 7500);

        string str = "";
        str = "insert into Ol_TblClearTaxLog (Type,EventType";
        for (int i = 0; i < ArrSendData.Length; i++)
        {
            str += ",SendData" + (i + 1);
        }
        for (int i = 0; i < ArrRecieveData.Length; i++)
        {
            str += ",RecieveData" + (i + 1);
        }
        str += ",DTTM,EntryDate,UserName,IPAddress) ";


        str += " values('" + Type + "','" + EventType + "'";
        for (int i = 0; i < ArrSendData.Length; i++)
        {
            str += ",@SendData" + (i + 1);
        }
        for (int i = 0; i < ArrRecieveData.Length; i++)
        {
            str += ",@RecieveData" + (i + 1);
        }
        str += ",getdate(),getdate(),'" + UserName + "','" + IPAddress + "'";
        str += ")";

        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        con.Open();
        SqlCommand insertCommand = new SqlCommand(str, con);
        for (int i = 0; i < ArrSendData.Length; i++)
        {
            insertCommand.Parameters.AddWithValue("@SendData" + (i + 1), ArrSendData[i]);
        }
        for (int i = 0; i < ArrRecieveData.Length; i++)
        {
            insertCommand.Parameters.AddWithValue("@RecieveData" + (i + 1), ArrRecieveData[i]);
        }
        insertCommand.ExecuteNonQuery();
        con.Close();

    }

    static string[] SplitByLength(string str, int len)
    {
        string[] result = null;
        try
        {
            //  string[] result1 = null;
            Regex r = new Regex(string.Format("^(.{{1,{0}}})*$", len));
            Match m = r.Match(str);
            if (m.Groups.Count <= 1)
            {
                string[] result1 = new string[1];
                result1[0] = str;
                return result1;
            }

            result = new string[m.Groups[1].Captures.Count];
            int ix = 0;
            foreach (Capture c in m.Groups[1].Captures)
            {
                result[ix++] = c.Value;
            }
            return result;
        }
        catch (Exception e)
        {
        }
        return result;
    }


}