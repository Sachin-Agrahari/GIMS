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
using System.Web.Script.Serialization;
using System.Dynamic;
using System.Web.Script.Services;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
//using BusinessRefinery.Barcode;
using System.Drawing.Imaging;
using QRCoder;
using System.Drawing;
//using QRCoder;


public partial class Forms_GIMS_eInvoice_Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string ChallanNo = "", CompCode = "", MatType = "", ChallanType = "0", EwayBillNo = "", TaskType = "1", LoginName = "";



        //DataSet dt = new DataSet();
        //string str = "Select RecieveData1 from Vgems2005..Ol_TblClearTaxLog where Id = 7822";
        //dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
        //DataTable dt1 = JsonStringToDataTable(dt.Tables[0].Rows[0][0].ToString());

        //  var obj = JsonConvert.DeserializeObject<dynamic>(dt.Tables[0].Rows[0][0].ToString());
        //  string dtg = obj["govt_response"]["error_message"].ToString();

        //   string dtg = jsonToDataTable(dt.Tables[0].Rows[0][0].ToString());
        //   DataTable dt1 = JsonStringToDataTable(dt.Tables[0].Rows[0][0].ToString());

        //QRCodeGenerator qrGenerator = new QRCodeGenerator();
        //QRCodeGenerator.QRCode qrCodeData = qrGenerator.CreateQrCode("The text which should be encoded.", QRCodeGenerator.ECCLevel.Q);
        //using (Bitmap bitmap = qrCodeData.GetGraphic(20))
        //{
        //    using (MemoryStream stream = new MemoryStream())
        //    {
        //        bitmap.Save(stream, ImageFormat.Png);
        //        byte[] BuyteImg =  stream.ToArray();
        //    }
        //}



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


    public class MyArray
    {
        [JsonProperty("custom_fields")]
        public object CustomFields { get; set; }

        [JsonProperty("deleted")]
        public bool Deleted { get; set; }

        [JsonProperty("document_status")]
        public string DocumentStatus { get; set; }

        [JsonProperty("error_response")]
        public object ErrorResponse { get; set; }

        [JsonProperty("errors")]
        public object Errors { get; set; }

        [JsonProperty("govt_response")]
        public GovtResponse GovtResponse { get; set; }


        [JsonProperty("group_id")]
        public object GroupId { get; set; }

        [JsonProperty("gstin")]
        public string Gstin { get; set; }

        [JsonProperty("is_deleted")]
        public bool IsDeleted { get; set; }

        [JsonProperty("owner_id")]
        public object OwnerId { get; set; }

        [JsonProperty("tag_identifier")]
        public string TagIdentifier { get; set; }

        //[JsonProperty("transaction")]
        //public Transaction Transaction { get; set; }

        [JsonProperty("transaction_id")]
        public string TransactionId { get; set; }

        [JsonProperty("transaction_metadata")]
        public object TransactionMetadata { get; set; }
    }

    public class GovtResponse
    {
        [JsonProperty("ErrorDetails")]
        public List<ErrorDetail> ErrorDetails { get; set; }
    }

    public class ErrorDetail
    {
        [JsonProperty("error_message")]
        public string ErrorMessage { get; set; }

        [JsonProperty("error_source")]
        public string ErrorSource { get; set; }
    }

    public class Einvoice
    {
        public Govt_response govt_response;
    }

    public class Govt_response
    {
        public Error_Details ErrorDetails;
    }

    public class Error_Details
    {
        public string error_message;
    }


    [WebMethod]
    public static List<Dictionary<string, object>> GetChallanDetail(string ChallanNo, string Compcode, string Matype, string ChallanType)
    {
        DataTable dt = null;
        string str = "";
        str = "Sp_Challan_forEInvoice_ClearTax '" + ChallanNo + "','" + Compcode + "','" + Matype + "','" + ChallanType + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionStringGIMS"].ToString(), CommandType.Text, str).Tables[0];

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
        , string RemDistance, string ExtendValidRemark, string Reject, string UpdateVehicleNo, string EwayBillNo, int ChallanType
        , string LoginName
        )
    {

        try
        {
            string str = " Sp_Challan_forEInvoice_ClearTax '" + ChallanNo + "','" + Compcode + "','" + Matype + "','" + ChallanType + "','' ";

            DataSet ds = new DataSet();
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            StringBuilder df = new StringBuilder();
            var URL = "";
            string IRN = "";

            var request = new RestRequest();
            if (ChallanType == 5)
            {
                request = new RestRequest(Method.POST);
                URL = geturl("cancel", "ewaybill/cancel");
                IRN = ds.Tables[0].Rows[0]["GST_BillNo"].ToString();
                df.Append("{\"ewbNo\":" + IRN + ",\"cancelRsnCode\":\"" + cancellationReason + "\",\"cancelRmrk\":\"" + CancelledRemark + "\" }");
            }
            else
            {
                request = new RestRequest(Method.PUT);
                URL = geturl("cancel", "cancel");
                IRN = ds.Tables[0].Rows[0]["IRN"].ToString();
                df.Append("[{\"irn\":\n\"" + IRN + "\"\n,\"CnlRsn\":\"" + cancellationReason + "\",\"CnlRem\":\"" + CancelledRemark + "\" }]");
            }
            var owner_id = ds.Tables[2].Rows[0]["owner_id_GSTIN"].ToString();
            var Token = ds.Tables[2].Rows[0]["EInvoiceToken"].ToString();
            var gstin = ds.Tables[2].Rows[0]["gstin"].ToString();
            var client = new RestClient(URL);
            client.Timeout = -1;


            request.AddHeader("X-ClearTax-Auth-Token", Token);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("gstin", gstin);
            request.AddHeader("owner_id", owner_id);
            request.AddParameter("application/json", df.ToString(), ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);

            CreateLog((ChallanType == 5 ? "Cancel IRN EwayBill" : "eInvoice"), df.ToString(), response.Content, "Cancelled", LoginName);

            Forms_GIMS_eInvoice_Default foo = new Forms_GIMS_eInvoice_Default();
            DataTable dt1 = foo.JsonStringToDataTable(response.Content);

            string Success = "";
            if (dt1.Columns.Contains("govt_response") && ChallanType != 5)
            {
                Success = dt1.Rows[0]["govt_response"].ToString();
                if (Success == "Success:Y")
                {
                    str = " Ol_SPGenCancelled '" + LoginName + "','" + IRN + "','" + Matype + "','" + cancellationReason + "','" + CancelledRemark + "',1";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
                    return "Cancelled Successfully";
                }
            }
            if (dt1.Columns.Contains("ewbStatus") && ChallanType == 5)
            {
                Success = dt1.Rows[0]["ewbStatus"].ToString();
                if (Success == "CANCELLED")
                {
                    str = " Ol_SPGenCancelled '" + LoginName + "','" + IRN + "','" + Matype + "','" + cancellationReason + "','" + CancelledRemark + "',4";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
                    return "Cancelled Successfully";
                }
                else
                {
                    return dt1.Rows[0]["error_message"].ToString();
                }
            }
            if (dt1.Columns.Contains("error_message"))
            {
                return dt1.Rows[0]["error_message"].ToString();
            }
            else if (response.ErrorMessage != null)
                return response.ErrorMessage;
            else
            {
                return response.Content;
            }

        }

        catch (Exception e)
        {
            return e.Message;
        }


    }

    static string DataTableToJsonObjClearTax_eInvoice(DataSet ds)
    {

        StringBuilder JsonString = new StringBuilder();
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            JsonString.Append("[{");
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {

                JsonString.Append("\"transaction\": { ");
                JsonString.Append("\"Version\":" + "\"1.03\",");

                JsonString.Append("\"TranDtls\": { ");
                JsonString.Append("\"TaxSch\":" + "\"GST\",");
                JsonString.Append("\"SupTyp\":" + "\"" + ds.Tables[0].Rows[i]["Trans_SupTyp"].ToString() + "\",");
                JsonString.Append("\"RegRev\":" + "\"N\",");
                // JsonString.Append("\"EcmGstin\":" + "\"null\",");
                JsonString.Append("\"IgstOnIntra\":" + "\"N\"");
                JsonString.Append(" }, ");

                JsonString.Append("\"DocDtls\": { ");
                JsonString.Append("\"Typ\":" + "\"INV\",");
                // JsonString.Append("\"No\":" + "\"test5\",");
                JsonString.Append("\"No\":" + "\"" + ds.Tables[0].Rows[i]["InvNo"].ToString() + "\",");
                JsonString.Append("\"Dt\":" + "\"" + ds.Tables[0].Rows[i]["Invdate"].ToString() + "\"");
                JsonString.Append(" }, ");

                JsonString.Append("\"SellerDtls\": { ");
                JsonString.Append("\"Gstin\":" + "\"" + ds.Tables[0].Rows[i]["seller_gstin"].ToString() + "\",");
                JsonString.Append("\"LglNm\":" + "\"" + ds.Tables[0].Rows[i]["seller_name"].ToString() + "\",");
                JsonString.Append("\"TrdNm\":" + "\"" + ds.Tables[0].Rows[i]["seller_name"].ToString() + "\",");
                JsonString.Append("\"Addr1\":" + "\"" + ds.Tables[0].Rows[i]["seller_address1"].ToString() + "\",");
                if (ds.Tables[0].Rows[i]["seller_address2"].ToString() != "")
                    JsonString.Append("\"Addr2\":" + "\"" + ds.Tables[0].Rows[i]["seller_address2"].ToString() + "\",");
                if (ds.Tables[0].Rows[i]["seller_city"].ToString() != "")
                    JsonString.Append("\"Loc\":" + "\"" + ds.Tables[0].Rows[i]["seller_city"].ToString() + "\",");
                if (ds.Tables[0].Rows[i]["seller_zip_code"].ToString() != "")
                    JsonString.Append("\"Pin\":" + "\"" + ds.Tables[0].Rows[i]["seller_zip_code"].ToString() + "\",");
                JsonString.Append("\"Stcd\":" + "\"" + ds.Tables[0].Rows[i]["seller_Stcd"].ToString() + "\"");

                if (ds.Tables[0].Rows[i]["Seller_ph"].ToString() != "" || ds.Tables[0].Rows[i]["Seller_Email"].ToString() != "")
                    JsonString.Append(",");

                if (ds.Tables[0].Rows[i]["Seller_ph"].ToString() != "")
                    JsonString.Append("\"Ph\":" + "\"" + ds.Tables[0].Rows[i]["Seller_ph"].ToString() + "\"");

                if (ds.Tables[0].Rows[i]["Seller_Email"].ToString() != "")
                {
                    JsonString.Append(",");
                    JsonString.Append("\"Em\":" + "\"" + ds.Tables[0].Rows[i]["Seller_Email"].ToString() + "\"");
                }

                JsonString.Append(" }, ");

                //,I.Seller_ph,I.Seller_Email,I.Buyer_Ph,I.Buyer_Email


                JsonString.Append("\"BuyerDtls\": { ");
                JsonString.Append("\"Gstin\":" + "\"" + ds.Tables[0].Rows[i]["receiver_gstin"].ToString() + "\",");
                JsonString.Append("\"LglNm\":" + "\"" + ds.Tables[0].Rows[i]["receiver_name"].ToString() + "\",");
                JsonString.Append("\"TrdNm\":" + "\"" + ds.Tables[0].Rows[i]["receiver_name"].ToString() + "\",");
                JsonString.Append("\"Pos\":" + "\"" + ds.Tables[0].Rows[i]["POS"].ToString() + "\",");
                JsonString.Append("\"Addr1\":" + "\"" + ds.Tables[0].Rows[i]["receiver_address1"].ToString() + "\",");
                if (ds.Tables[0].Rows[i]["receiver_address2"].ToString() != "")
                    JsonString.Append("\"Addr2\":" + "\"" + ds.Tables[0].Rows[i]["receiver_address2"].ToString() + "\",");
                if (ds.Tables[0].Rows[i]["receiver_city"].ToString() != "")
                    JsonString.Append("\"Loc\":" + "\"" + ds.Tables[0].Rows[i]["receiver_city"].ToString() + "\",");
                if (ds.Tables[0].Rows[i]["receiver_zip_code"].ToString() != "")
                    JsonString.Append("\"Pin\":" + "\"" + ds.Tables[0].Rows[i]["receiver_zip_code"].ToString() + "\",");
                JsonString.Append("\"Stcd\":" + "\"" + ds.Tables[0].Rows[i]["POS"].ToString() + "\"");

                if (ds.Tables[0].Rows[i]["Buyer_Ph"].ToString() != "" || ds.Tables[0].Rows[i]["Buyer_Email"].ToString() != "")
                    JsonString.Append(",");

                if (ds.Tables[0].Rows[i]["Buyer_Ph"].ToString() != "")
                    JsonString.Append("\"Ph\":" + "\"" + ds.Tables[0].Rows[i]["Buyer_Ph"].ToString() + "\"");

                if (ds.Tables[0].Rows[i]["Buyer_Email"].ToString() != "")
                {
                    JsonString.Append(",");
                    JsonString.Append("\"Em\":" + "\"" + ds.Tables[0].Rows[i]["Buyer_Email"].ToString() + "\"");
                }

                JsonString.Append(" }, ");


                JsonString.Append("\"DispDtls\": { ");
                JsonString.Append("\"Nm\":" + "\"" + ds.Tables[0].Rows[i]["disp_nm"].ToString() + "\",");
                JsonString.Append("\"Addr1\":" + "\"" + ds.Tables[0].Rows[i]["Disp_Addr1"].ToString() + "\",");
                if (ds.Tables[0].Rows[i]["Disp_Addr2"].ToString() != "")
                    JsonString.Append("\"Addr2\":" + "\"" + ds.Tables[0].Rows[i]["Disp_Addr2"].ToString() + "\",");
                JsonString.Append("\"Loc\":" + "\"" + ds.Tables[0].Rows[i]["Disp_Loc"].ToString() + "\",");
                if (ds.Tables[0].Rows[i]["Disp_Pin"].ToString() != "")
                    JsonString.Append("\"Pin\":" + "\"" + ds.Tables[0].Rows[i]["Disp_Pin"].ToString() + "\",");
                JsonString.Append("\"Stcd\":" + "\"" + ds.Tables[0].Rows[i]["Disp_Stcd"].ToString() + "\"");
                JsonString.Append(" }, ");

                JsonString.Append("\"ShipDtls\": { ");
                JsonString.Append("\"Gstin\":" + "\"" + ds.Tables[0].Rows[i]["ShipGST"].ToString() + "\",");
                JsonString.Append("\"LglNm\":" + "\"" + ds.Tables[0].Rows[i]["ShipName"].ToString() + "\",");
                JsonString.Append("\"TrdNm\":" + "\"" + ds.Tables[0].Rows[i]["ShipName"].ToString() + "\",");
                JsonString.Append("\"Addr1\":" + "\"" + ds.Tables[0].Rows[i]["ShipAdd1"].ToString() + "\",");
                if (ds.Tables[0].Rows[i]["ShipAdd2"].ToString() != "")
                    JsonString.Append("\"Addr2\":" + "\"" + ds.Tables[0].Rows[i]["ShipAdd2"].ToString() + "\",");
                if (ds.Tables[0].Rows[i]["ShipCity"].ToString() != "")
                    JsonString.Append("\"Loc\":" + "\"" + ds.Tables[0].Rows[i]["ShipCity"].ToString() + "\",");
                if (ds.Tables[0].Rows[i]["ShipPinCode"].ToString() != "")
                    JsonString.Append("\"Pin\":" + "\"" + ds.Tables[0].Rows[i]["ShipPinCode"].ToString() + "\",");
                JsonString.Append("\"Stcd\":" + "\"" + ds.Tables[0].Rows[i]["ShipStcd"].ToString() + "\"");
                JsonString.Append(" }, ");

                JsonString.Append("\"ItemList\": [ ");
                for (int j = 0; j < ds.Tables[1].Rows.Count; j++)
                {
                    JsonString.Append(" { ");
                    JsonString.Append("\"SlNo\":" + "\"" + (j + 1).ToString() + "\",");
                    if (ds.Tables[1].Rows[j]["description"].ToString() != "")
                        JsonString.Append("\"PrdDesc\":" + "\"" + ds.Tables[1].Rows[j]["description"].ToString() + "\",");
                    JsonString.Append("\"IsServc\":" + "\"" + ds.Tables[1].Rows[j]["IsServc"].ToString() + "\",");
                    JsonString.Append("\"HsnCd\":" + "\"" + ds.Tables[1].Rows[j]["HSN_CODE"].ToString() + "\",");
                    // JsonString.Append("\"Barcde\":" + "\"\",");
                    JsonString.Append("\"Qty\":" + "\"" + ds.Tables[1].Rows[j]["quantity"].ToString() + "\",");
                    JsonString.Append("\"FreeQty\":" + "\"0\",");
                    JsonString.Append("\"Unit\":" + "\"" + ds.Tables[1].Rows[j]["UNITS"].ToString() + "\",");
                    JsonString.Append("\"UnitPrice\":" + "\"" + ds.Tables[1].Rows[j]["rate"].ToString() + "\",");
                    JsonString.Append("\"TotAmt\":" + "\"" + ds.Tables[1].Rows[j]["TotAmt"].ToString() + "\",");
                    JsonString.Append("\"Discount\":" + "\"" + ds.Tables[1].Rows[j]["Discount"].ToString() + "\",");
                    // JsonString.Append("\"Discount\":" + "\"0\",");
                    JsonString.Append("\"PreTaxVal\":" + "\"0\",");
                    // JsonString.Append("\"PreTaxVal\":" + "\"" + ds.Tables[1].Rows[j]["taxable_val"].ToString() + "\",");
                    JsonString.Append("\"AssAmt\":" + "\"" + ds.Tables[1].Rows[j]["taxable_val"].ToString() + "\",");
                    JsonString.Append("\"GstRt\":" + "\"" + ds.Tables[1].Rows[j]["GST_Per"].ToString() + "\",");
                    JsonString.Append("\"IgstAmt\":" + "\"" + ds.Tables[1].Rows[j]["igst_val"].ToString() + "\",");
                    JsonString.Append("\"CgstAmt\":" + "\"" + ds.Tables[1].Rows[j]["cgst_val"].ToString() + "\",");
                    JsonString.Append("\"SgstAmt\":" + "\"" + ds.Tables[1].Rows[j]["sgst_val"].ToString() + "\",");

                    JsonString.Append("\"CesRt\":" + "\"" + ds.Tables[1].Rows[j]["cess_rate"].ToString() + "\",");
                    JsonString.Append("\"CesAmt\":" + "\"" + ds.Tables[1].Rows[j]["cess_val"].ToString() + "\",");

                    JsonString.Append("\"CesNonAdvlAmt\":" + "\"0\",");
                    JsonString.Append("\"StateCesRt\":" + "\"0\",");
                    JsonString.Append("\"StateCesAmt\":" + "\"0\",");
                    JsonString.Append("\"StateCesNonAdvlAmt\":" + "\"0\",");
                    //JsonString.Append("\"OthChrg\":" + "\"0\",");
                    JsonString.Append("\"OthChrg\":" + "\"" + ds.Tables[1].Rows[j]["OthChrg"].ToString() + "\",");
                    JsonString.Append("\"TotItemVal\":" + "\"" + ds.Tables[1].Rows[j]["TotItemVal"].ToString() + "\"");

                    if (ds.Tables[1].Rows.Count - 1 == j)
                        JsonString.Append(" } ");
                    else
                        JsonString.Append(" }, ");
                }
                JsonString.Append(" ], ");

                JsonString.Append("\"ValDtls\": { ");
                JsonString.Append("\"AssVal\":" + "\"" + ds.Tables[0].Rows[i]["taxable_val"].ToString() + "\",");
                JsonString.Append("\"CgstVal\":" + "\"" + ds.Tables[0].Rows[i]["cgst_val"].ToString() + "\",");
                JsonString.Append("\"SgstVal\":" + "\"" + ds.Tables[0].Rows[i]["sgst_val"].ToString() + "\",");
                JsonString.Append("\"IgstVal\":" + "\"" + ds.Tables[0].Rows[i]["igst_val"].ToString() + "\",");
                JsonString.Append("\"CesVal\":" + "\"0\",");
                JsonString.Append("\"StCesVal\":" + "\"0\",");
                //  JsonString.Append("\"Discount\":" + "\"0\",");
                JsonString.Append("\"Discount\":" + "\"" + ds.Tables[0].Rows[i]["Discount"].ToString() + "\",");
                JsonString.Append("\"OthChrg\":" + "\"" + ds.Tables[0].Rows[i]["OthChrg"].ToString() + "\",");
                //JsonString.Append("\"RndOffAmt\":" + "\"0\",");
                JsonString.Append("\"RndOffAmt\":" + "\"" + ds.Tables[0].Rows[i]["RoundAmt"].ToString() + "\",");
                JsonString.Append("\"TotInvVal\":" + "\"" + ds.Tables[0].Rows[i]["TotItemVal"].ToString() + "\" ");
                //JsonString.Append("\"TotInvValFc\":" + "\"" + ds.Tables[0].Rows[i]["receiver_zip_code"].ToString() + "\" ");
                JsonString.Append(" } ");



                if (ds.Tables[0].Rows[i]["PayDtls_name"].ToString() != "")
                {
                    JsonString.Append(" , ");
                    JsonString.Append("\"PayDtls\": { ");
                    JsonString.Append("\"Nm\":" + "\"" + ds.Tables[0].Rows[i]["PayDtls_name"].ToString() + "\",");
                    JsonString.Append("\"AcctDet\":" + "\"" + ds.Tables[0].Rows[i]["PayDtls_AccDet"].ToString() + "\",");
                    JsonString.Append("\"Mode\":" + "\"" + ds.Tables[0].Rows[i]["PayDtls_mode"].ToString() + "\",");
                    JsonString.Append("\"FinInsBr\":" + "\"" + ds.Tables[0].Rows[i]["PayDtls_FininsBr"].ToString() + "\"");

                    if (ds.Tables[0].Rows[i]["PayDtls_Payterm"].ToString() != "")
                        JsonString.Append("\"PayTerm\":" + "\"" + ds.Tables[0].Rows[i]["PayDtls_Payterm"].ToString() + "\",");
                    if (ds.Tables[0].Rows[i]["PayDtls_PayInstr"].ToString() != "")
                        JsonString.Append("\"PayInstr\":" + "\"" + ds.Tables[0].Rows[i]["PayDtls_PayInstr"].ToString() + "\",");

                    if (ds.Tables[0].Rows[i]["PayDtls_CrTrn"].ToString() != "")
                        JsonString.Append("\"CrTrn\":" + "\"" + ds.Tables[0].Rows[i]["PayDtls_CrTrn"].ToString() + "\",");
                    if (ds.Tables[0].Rows[i]["PayDtls_DirDr"].ToString() != "")
                        JsonString.Append("\"DirDr\":" + "\"" + ds.Tables[0].Rows[i]["PayDtls_DirDr"].ToString() + "\",");
                    if (ds.Tables[0].Rows[i]["PayDtls_CrDay"].ToString() != "")
                        JsonString.Append("\"CrDay\":" + "\"" + ds.Tables[0].Rows[i]["PayDtls_CrDay"].ToString() + "\",");
                    if (ds.Tables[0].Rows[i]["PayDtls_PaidAmt"].ToString() != "")
                        JsonString.Append("\"PaidAmt\":" + "\"" + ds.Tables[0].Rows[i]["PayDtls_PaidAmt"].ToString() + "\",");
                    if (ds.Tables[0].Rows[i]["PayDtls_PaymtDue"].ToString() != "")
                        JsonString.Append("\"PaymtDue\":" + "\"" + ds.Tables[0].Rows[i]["PayDtls_PaymtDue"].ToString() + "\" ");

                    JsonString.Append(" } ");
                }

                if (ds.Tables[0].Rows[i]["ExportDetails_ShipBNo"].ToString() != "")
                {
                    JsonString.Append(" , ");
                    JsonString.Append("\"EwbDtls\": { ");
                    JsonString.Append("\"ShipBNo\":" + "\"" + ds.Tables[0].Rows[i]["ExportDetails_ShipBNo"].ToString() + "\",");
                    JsonString.Append("\"ShipBDt\":" + "\"" + ds.Tables[0].Rows[i]["ExportDetails_ShipBDt"].ToString() + "\",");
                    JsonString.Append("\"Port\":" + "\"" + ds.Tables[0].Rows[i]["ExportDetails_Port"].ToString() + "\",");
                    JsonString.Append("\"RefClm\":" + "\"" + ds.Tables[0].Rows[i]["ExportDetails_RefClm"].ToString() + "\",");
                    JsonString.Append("\"ForCur\":" + "\"" + ds.Tables[0].Rows[i]["Exp_ForCur"].ToString() + "\",");
                    JsonString.Append("\"CntCode\":" + "\"" + ds.Tables[0].Rows[i]["Exp_CntCode"].ToString() + "\",");
                    JsonString.Append(" } ");
                }

                if (ds.Tables[0].Rows[i]["distance"].ToString() != "" || (ds.Tables[0].Rows[i]["transport_mode"].ToString() != "" && ds.Tables[0].Rows[i]["transport_mode"].ToString() != "0")
                    || ds.Tables[0].Rows[i]["vehicle_number"].ToString() != "" || ds.Tables[0].Rows[i]["VehicleType"].ToString() != "")
                {
                    JsonString.Append(" , ");
                    JsonString.Append("\"EwbDtls\": { ");
                    JsonString.Append("\"Distance\":" + "\"" + ds.Tables[0].Rows[i]["distance"].ToString() + "\",");
                    JsonString.Append("\"TransMode\":" + "\"" + ds.Tables[0].Rows[i]["transport_mode"].ToString() + "\",");

                    if (ds.Tables[0].Rows[i]["TransporterId"].ToString() != "")
                        JsonString.Append("\"TransId\":" + "\"" + ds.Tables[0].Rows[i]["TransporterId"].ToString() + "\",");

                    if (ds.Tables[0].Rows[i]["TransporterName"].ToString() != "")
                        JsonString.Append("\"TransName\":" + "\"" + ds.Tables[0].Rows[i]["TransporterName"].ToString() + "\",");

                    if (ds.Tables[0].Rows[i]["TransDocNo"].ToString() != "")
                        JsonString.Append("\"TransDocNo\":" + "\"" + ds.Tables[0].Rows[i]["TransDocNo"].ToString() + "\",");

                    if (ds.Tables[0].Rows[i]["TransDocDate"].ToString() != "")
                        JsonString.Append("\"TransDocDt\":" + "\"" + ds.Tables[0].Rows[i]["TransDocDate"].ToString() + "\",");

                    if (ds.Tables[0].Rows[i]["vehicle_number"].ToString() != "")
                        JsonString.Append("\"VehNo\":" + "\"" + ds.Tables[0].Rows[i]["vehicle_number"].ToString() + "\",");

                    //if (ds.Tables[0].Rows[i]["VehicleType"].ToString() != "")
                    //    JsonString.Append("\"VehType\":" + "\"" + ds.Tables[0].Rows[i]["VehicleType"].ToString() + "\",");

                    //if (ds.Tables[0].Rows[i]["vehicle_number"].ToString() != "")
                    //    JsonString.Append("\"VehNo\":" + "\"" + ds.Tables[0].Rows[i]["vehicle_number"].ToString() + "\",");

                    if (ds.Tables[0].Rows[i]["VehicleType"].ToString() != "")
                        JsonString.Append("\"VehType\":" + "\"" + ds.Tables[0].Rows[i]["VehicleType"].ToString() + "\",");

                    JsonString.Length = JsonString.Length - 1;

                    JsonString.Append(" } ");
                }


                JsonString.Append(" } ");

            }
            JsonString.Append("}]");

            return JsonString.ToString();
        }
        else
        {
            return null;
        }
    }

    static string DataTableToJsonObjClearTax_EwayBillUpdate(DataSet ds, int UpdateType)
    {

        StringBuilder JsonString = new StringBuilder();
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            JsonString.Append("{");
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                JsonString.Append("\"EwbNumber\":" + "\"" + ds.Tables[0].Rows[i]["GST_BillNo"].ToString() + "\",");

                if (ds.Tables[0].Rows[i]["vehicle_number"].ToString() != "" && (UpdateType == 1 || UpdateType == 2 || UpdateType == 4))
                    JsonString.Append("\"VehNo\":" + "\"" + ds.Tables[0].Rows[i]["vehicle_number"].ToString() + "\",");

                if (ds.Tables[0].Rows[i]["ExpShipDtls_Loc"].ToString() != "" && (UpdateType == 1 || UpdateType == 2 || UpdateType == 4))
                    JsonString.Append("\"FromPlace\":" + "\"" + ds.Tables[0].Rows[i]["ExpShipDtls_Loc"].ToString() + "\",");

                if (ds.Tables[0].Rows[i]["ExpShipDtls_Stcd"].ToString() != "" && (UpdateType == 1 || UpdateType == 2 || UpdateType == 4))
                    JsonString.Append("\"FromState\":" + "\"" + ds.Tables[0].Rows[i]["ExpShipDtls_Stcd"].ToString() + "\",");

                if (ds.Tables[0].Rows[i]["EwayUpdateReasonCode"].ToString() != "" && (UpdateType == 1 || UpdateType == 2 || UpdateType == 4))
                    JsonString.Append("\"ReasonCode\":" + "\"" + ds.Tables[0].Rows[i]["EwayUpdateReasonCode"].ToString() + "\",");

                if (ds.Tables[0].Rows[i]["EwayUpdateReasonRemark"].ToString() != "" && (UpdateType == 1 || UpdateType == 2 || UpdateType == 4))
                    JsonString.Append("\"ReasonRemark\":" + "\"" + ds.Tables[0].Rows[i]["EwayUpdateReasonRemark"].ToString() + "\",");

                if (ds.Tables[0].Rows[i]["TransDocNo"].ToString() != "" && (UpdateType == 1 || UpdateType == 2 || UpdateType == 4))
                    JsonString.Append("\"TransDocNo\":" + "\"" + ds.Tables[0].Rows[i]["TransDocNo"].ToString() + "\",");

                if (ds.Tables[0].Rows[i]["TransDocDate"].ToString() != "" && (UpdateType == 1 || UpdateType == 2 || UpdateType == 4))
                    JsonString.Append("\"TransDocDt\":" + "\"" + ds.Tables[0].Rows[i]["TransDocDate"].ToString() + "\",");

                if (ds.Tables[0].Rows[i]["transport_mode"].ToString() != "" && (UpdateType == 1 || UpdateType == 2 || UpdateType == 4))
                    JsonString.Append("\"TransMode\":" + "\"" + (ds.Tables[0].Rows[i]["transport_mode"].ToString() == "1" ? "ROAD" : ds.Tables[0].Rows[i]["transport_mode"].ToString()) + "\",");

                //ROAD,RAIL,AIR,SHIP,IN_TRANSIT

                if (ds.Tables[0].Rows[i]["VehicleType"].ToString() != "" && UpdateType == 1)
                    JsonString.Append("\"VehType\":" + "\"" + ds.Tables[0].Rows[i]["VehicleType"].ToString() + "\",");

                if (ds.Tables[0].Rows[i]["TransporterId"].ToString() != "" && UpdateType == 3)
                    JsonString.Append("\"TransporterId\":" + "\"" + ds.Tables[0].Rows[i]["TransporterId"].ToString() + "\",");//TransId

                if (ds.Tables[0].Rows[i]["Distance"].ToString() != "" && UpdateType == 2 || UpdateType == 4)
                    JsonString.Append("\"RemainingDistance\":" + "\"" + ds.Tables[0].Rows[i]["Distance"].ToString() + "\",");

                if (ds.Tables[0].Rows[i]["ExpShipDtls_Pin"].ToString() != "" && UpdateType == 2 || UpdateType == 4)
                    JsonString.Append("\"FromPincode\":" + "\"" + ds.Tables[0].Rows[i]["ExpShipDtls_Pin"].ToString() + "\",");

                if (ds.Tables[0].Rows[i]["ConsignmentStatus"].ToString() != "" && UpdateType == 2 || UpdateType == 4)
                    JsonString.Append("\"ConsignmentStatus\":" + "\"" + ds.Tables[0].Rows[i]["ConsignmentStatus"].ToString() + "\",");

                if (ds.Tables[0].Rows[i]["TransitType"].ToString() != "" && UpdateType == 2 || UpdateType == 4)
                    JsonString.Append("\"TransitType\":" + "\"" + ds.Tables[0].Rows[i]["TransitType"].ToString() + "\",");

                if (ds.Tables[0].Rows[i]["ExpShipDtls_Addr1"].ToString() != "" && UpdateType == 2 || UpdateType == 4)
                    JsonString.Append("\"AddressLine1\":" + "\"" + ds.Tables[0].Rows[i]["ExpShipDtls_Addr1"].ToString() + "\",");

                if (ds.Tables[0].Rows[i]["ExpShipDtls_Addr2"].ToString() != "" && UpdateType == 2 || UpdateType == 4)
                    JsonString.Append("\"AddressLine2\":" + "\"" + ds.Tables[0].Rows[i]["ExpShipDtls_Addr2"].ToString() + "\",");

                if (UpdateType == 4)
                {
                    if (ds.Tables[0].Rows[i]["TotalQty"].ToString() != "0")
                        JsonString.Append("\"TotalQuantity\":" + "\"" + ds.Tables[0].Rows[i]["TotalQty"].ToString() + "\",");
                    else
                        JsonString.Append("\"TotalQuantity\":" + "\"" + ds.Tables[0].Rows[i]["Qty"].ToString() + "\",");

                    JsonString.Append("\"UnitOfMeasurement\":" + "\"" + ds.Tables[0].Rows[i]["UnitOfMeasurement"].ToString() + "\",");
                    JsonString.Append("\"GroupNumber\":" + "\"0\",");
                    JsonString.Append("\"VehicleListDetails\":[");

                    JsonString.Append("{");
                    JsonString.Append("\"VehicleNo_1\":" + "\"" + ds.Tables[0].Rows[i]["VehicleNo_1"].ToString() + "\",");
                    if (ds.Tables[0].Rows[i]["DocumentNo_1"].ToString() != "")
                    {
                        JsonString.Append("\"DocumentNo_1\":" + "\"" + ds.Tables[0].Rows[i]["DocumentNo_1"].ToString() + "\",");
                        JsonString.Append("\"DocumentDate_1\":" + "\"" + ds.Tables[0].Rows[i]["DocumentDate_1"].ToString() + "\",");
                    }
                    JsonString.Append("\"Quantity_1\":" + "\"" + ds.Tables[0].Rows[i]["Quantity_1"].ToString() + "\"");
                    JsonString.Append("}");

                    if (ds.Tables[0].Rows[i]["VehicleNo_2"].ToString() != "")
                    {
                        JsonString.Append(",{");
                        JsonString.Append("\"VehicleNo_2\":" + "\"" + ds.Tables[0].Rows[i]["VehicleNo_2"].ToString() + "\",");
                        if (ds.Tables[0].Rows[i]["DocumentNo_2"].ToString() != "")
                        {
                            JsonString.Append("\"DocumentNo_2\":" + "\"" + ds.Tables[0].Rows[i]["DocumentNo_2"].ToString() + "\",");
                            JsonString.Append("\"DocumentDate_2\":" + "\"" + ds.Tables[0].Rows[i]["DocumentDate_2"].ToString() + "\",");
                        }
                        JsonString.Append("\"Quantity_2\":" + "\"" + ds.Tables[0].Rows[i]["Quantity_2"].ToString() + "\"");
                        JsonString.Append("}");
                    }

                    if (ds.Tables[0].Rows[i]["VehicleNo_3"].ToString() != "")
                    {
                        JsonString.Append(",{");
                        JsonString.Append("\"VehicleNo_3\":" + "\"" + ds.Tables[0].Rows[i]["VehicleNo_3"].ToString() + "\",");
                        if (ds.Tables[0].Rows[i]["DocumentNo_3"].ToString() != "")
                        {
                            JsonString.Append("\"DocumentNo_3\":" + "\"" + ds.Tables[0].Rows[i]["DocumentNo_3"].ToString() + "\",");
                            JsonString.Append("\"DocumentDate_3\":" + "\"" + ds.Tables[0].Rows[i]["DocumentDate_3"].ToString() + "\",");
                        }
                        JsonString.Append("\"Quantity_3\":" + "\"" + ds.Tables[0].Rows[i]["Quantity_3"].ToString() + "\"");
                        JsonString.Append("}");
                    }

                    if (ds.Tables[0].Rows[i]["VehicleNo_4"].ToString() != "")
                    {
                        JsonString.Append(",{");
                        JsonString.Append("\"VehicleNo_4\":" + "\"" + ds.Tables[0].Rows[i]["VehicleNo_4"].ToString() + "\",");
                        if (ds.Tables[0].Rows[i]["DocumentNo_4"].ToString() != "")
                        {
                            JsonString.Append("\"DocumentNo_4\":" + "\"" + ds.Tables[0].Rows[i]["DocumentNo_4"].ToString() + "\",");
                            JsonString.Append("\"DocumentDate_4\":" + "\"" + ds.Tables[0].Rows[i]["DocumentDate_4"].ToString() + "\",");
                        }
                        JsonString.Append("\"Quantity_4\":" + "\"" + ds.Tables[0].Rows[i]["Quantity_4"].ToString() + "\"");
                        JsonString.Append("}");
                    }

                    JsonString.Append("],");
                }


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

    static string DataTableToJsonObjClearTax_EwayBill(DataSet ds)
    {

        StringBuilder JsonString = new StringBuilder();
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            JsonString.Append("{");
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                JsonString.Append("\"Irn\":" + "\"" + ds.Tables[0].Rows[i]["IRN"].ToString() + "\",");
                JsonString.Append("\"Distance\":" + "\"" + ds.Tables[0].Rows[i]["distance"].ToString() + "\",");
                JsonString.Append("\"TransMode\":" + "\"" + ds.Tables[0].Rows[i]["transport_mode"].ToString() + "\",");

                if (ds.Tables[0].Rows[i]["TransporterId"].ToString() != "")
                    JsonString.Append("\"TransId\":" + "\"" + ds.Tables[0].Rows[i]["TransporterId"].ToString() + "\",");

                if (ds.Tables[0].Rows[i]["TransporterName"].ToString() != "")
                    JsonString.Append("\"TransName\":" + "\"" + ds.Tables[0].Rows[i]["TransporterName"].ToString() + "\",");

                if (ds.Tables[0].Rows[i]["TransDocNo"].ToString() != "")
                    JsonString.Append("\"TransDocNo\":" + "\"" + ds.Tables[0].Rows[i]["TransDocNo"].ToString() + "\",");

                if (ds.Tables[0].Rows[i]["TransDocDate"].ToString() != "")
                    JsonString.Append("\"TransDocDt\":" + "\"" + ds.Tables[0].Rows[i]["TransDocDate"].ToString() + "\",");

                if (ds.Tables[0].Rows[i]["vehicle_number"].ToString() != "")
                    JsonString.Append("\"VehNo\":" + "\"" + ds.Tables[0].Rows[i]["vehicle_number"].ToString() + "\",");

                //if (ds.Tables[0].Rows[i]["VehicleType"].ToString() != "")
                //    JsonString.Append("\"VehType\":" + "\"" + ds.Tables[0].Rows[i]["VehicleType"].ToString() + "\"");

                //if (ds.Tables[0].Rows[i]["vehicle_number"].ToString() != "")
                //    JsonString.Append("\"VehNo\":" + "\"" + ds.Tables[0].Rows[i]["vehicle_number"].ToString() + "\",");

                JsonString.Append("\"VehType\":" + "\"" + ds.Tables[0].Rows[i]["VehicleType"].ToString() + "\"");


                if (ds.Tables[0].Rows[i]["ExpShipDtls_Addr1"].ToString() != "")
                {
                    JsonString.Append(",");
                    JsonString.Append("\"ExpShipDtls\": {");
                    JsonString.Append("\"Addr1\":" + "\"" + ds.Tables[0].Rows[i]["ExpShipDtls_Addr1"].ToString() + "\",");
                    if (ds.Tables[0].Rows[i]["ExpShipDtls_Addr2"].ToString() != "")
                        JsonString.Append("\"Addr2\":" + "\"" + ds.Tables[0].Rows[i]["ExpShipDtls_Addr2"].ToString() + "\",");
                    JsonString.Append("\"Loc\":" + "\"" + ds.Tables[0].Rows[i]["ExpShipDtls_Loc"].ToString() + "\",");
                    JsonString.Append("\"Pin\":" + "\"" + ds.Tables[0].Rows[i]["ExpShipDtls_Pin"].ToString() + "\",");
                    JsonString.Append("\"Stcd\":" + "\"" + ds.Tables[0].Rows[i]["ExpShipDtls_Stcd"].ToString() + "\"");
                    JsonString.Append("}");
                }

            }
            JsonString.Append("}");

            return JsonString.ToString();
        }
        else
        {
            return null;
        }
    }

    static string geturl(string AType, string activity_type)
    {
        var URL = "";

        URL = "https://api-einv.cleartax.in";
        // URL = "https://einvoicing.internal.cleartax.co";
        URL = URL + "/v2/eInvoice/" + activity_type;

        //if (AType == "generate")
        //{
        //    URL = URL +activity_type;
        //}
        //if (AType == "cancel")
        //{
        //    URL = URL + activity_type;
        //}

        return URL;


    }

    static string DataTableToJsonObjClearTax_eEwayBill_PartA(DataSet ds)
    {

        StringBuilder JsonString = new StringBuilder();
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            JsonString.Append("[{");
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                JsonString.Append("\"id\":" + "\"" + ds.Tables[0].Rows[i]["id"].ToString() + "\",");
                JsonString.Append("\"irn\":" + "\"" + ds.Tables[0].Rows[i]["irn"].ToString() + "\",");
                JsonString.Append("\"transaction_date\":" + "\"" + ds.Tables[0].Rows[i]["TransDocDate"].ToString() + "\",");
                JsonString.Append("\"source\":" + "\"USER\",");

                JsonString.Append("\"total_taxable_val\":" + "\"" + ds.Tables[0].Rows[i]["taxable_val"].ToString() + "\",");
                JsonString.Append("\"total_igst_val\":" + "\"" + ds.Tables[0].Rows[i]["igst_val"].ToString() + "\",");
                JsonString.Append("\"total_cgst_val\":" + "\"" + ds.Tables[0].Rows[i]["cgst_val"].ToString() + "\",");
                JsonString.Append("\"total_sgst_val\":" + "\"" + ds.Tables[0].Rows[i]["sgst_val"].ToString() + "\",");
                JsonString.Append("\"TotInvVal\":" + "\"" + ds.Tables[0].Rows[i]["TotItemVal"].ToString() + "\",");

                //JsonString.Append("\"place_of_supply\":" + "\"" + ds.Tables[0].Rows[i]["TotInvVal"].ToString() + "\",");//Need To Enter

                JsonString.Append("\"document_number\":" + "\"" + ds.Tables[0].Rows[i]["InvNo"].ToString() + "\",");
                JsonString.Append("\"type\":" + "\"SALE\",");

                JsonString.Append("\"seller\": { ");
                JsonString.Append("\"gstin\":" + "\"" + ds.Tables[0].Rows[i]["seller_gstin"].ToString() + "\",");
                JsonString.Append("\"address1\":" + "\"" + ds.Tables[0].Rows[i]["seller_address1"].ToString() + "\",");
                if (ds.Tables[0].Rows[i]["seller_address2"].ToString() != "")
                    JsonString.Append("\"address2\":" + "\"" + ds.Tables[0].Rows[i]["seller_address2"].ToString() + "\",");
                JsonString.Append("\"seller_city\":" + "\"" + ds.Tables[0].Rows[i]["seller_city"].ToString() + "\",");
                JsonString.Append("\"seller_State\":" + "\"" + ds.Tables[0].Rows[i]["seller_State"].ToString() + "\",");
                JsonString.Append("\"zip_code\":" + "\"" + ds.Tables[0].Rows[i]["seller_zip_code"].ToString() + "\"");
                JsonString.Append(" }, ");

                JsonString.Append("\"receiver\": { ");
                JsonString.Append("\"name\":" + "\"" + ds.Tables[0].Rows[i]["receiver_name"].ToString() + "\",");
                JsonString.Append("\"gstin\":" + "\"" + ds.Tables[0].Rows[i]["receiver_gstin"].ToString() + "\",");
                JsonString.Append("\"address1\":" + "\"" + ds.Tables[0].Rows[i]["receiver_address1"].ToString() + "\",");
                if (ds.Tables[0].Rows[i]["receiver_address2"].ToString() != "")
                    JsonString.Append("\"address2\":" + "\"" + ds.Tables[0].Rows[i]["receiver_address2"].ToString() + "\",");

                JsonString.Append("\"city\":" + "\"" + ds.Tables[0].Rows[i]["receiver_city"].ToString() + "\",");
                JsonString.Append("\"state\":" + "\"" + ds.Tables[0].Rows[i]["receiver_stateName"].ToString() + "\",");
                JsonString.Append("\"zip_code\":" + "\"" + ds.Tables[0].Rows[i]["receiver_zip_code"].ToString() + "\"");
                JsonString.Append(" }, ");

                JsonString.Append("\"consignee\": { ");
                JsonString.Append("\"name\":" + "\"" + ds.Tables[0].Rows[i]["ShipName"].ToString() + "\",");
                JsonString.Append("\"gstin\":" + "\"" + ds.Tables[0].Rows[i]["ShipGST"].ToString() + "\",");
                JsonString.Append("\"address1\":" + "\"" + ds.Tables[0].Rows[i]["ShipAdd1"].ToString() + "\",");
                if (ds.Tables[0].Rows[i]["ShipAdd2"].ToString() != "")
                    JsonString.Append("\"address2\":" + "\"" + ds.Tables[0].Rows[i]["ShipAdd2"].ToString() + "\",");

                JsonString.Append("\"city\":" + "\"" + ds.Tables[0].Rows[i]["ShipCity"].ToString() + "\",");
                JsonString.Append("\"zip_code\":" + "\"" + ds.Tables[0].Rows[i]["ShipPinCode"].ToString() + "\",");
                JsonString.Append("\"state\":" + "\"" + ds.Tables[0].Rows[i]["Ship_stateName"].ToString() + "\"");
                JsonString.Append(" }, ");

                JsonString.Append("\"transport_mode\":" + "\"" + ds.Tables[0].Rows[i]["transport_mode"].ToString() + "\",");//Can Blank
                JsonString.Append("\"transporter_gstin\":" + "\"" + ds.Tables[0].Rows[i]["TransporterId"].ToString() + "\",");

                //   JsonString.Append("\"transporter_from_place\":" + "\"" + ds.Tables[0].Rows[i]["transporter_from_place"].ToString() + "\",");
                //    JsonString.Append("\"transporter_from_state\":" + "\"" + ds.Tables[0].Rows[i]["transporter_from_state"].ToString() + "\",");

                JsonString.Append("\"dispatch_from_state\":" + "\"" + ds.Tables[0].Rows[i]["Disp_stateName"].ToString() + "\",");
                JsonString.Append("\"sub_supply\":" + "\"" + ds.Tables[0].Rows[i]["SubType"].ToString() + "\",");


                JsonString.Append("\"line_items\": [ ");
                for (int j = 0; j < ds.Tables[1].Rows.Count; j++)
                {
                    JsonString.Append(" { ");
                    JsonString.Append("\"item_code\":" + "\"" + ds.Tables[1].Rows[j]["item_code"].ToString() + "\",");
                    JsonString.Append("\"gst_code\":" + "\"" + ds.Tables[1].Rows[j]["HSN_CODE"].ToString() + "\",");
                    JsonString.Append("\"gst_type\":" + "\"" + ds.Tables[1].Rows[j]["gst_type"].ToString() + "\",");
                    JsonString.Append("\"description\":" + "\"" + ds.Tables[1].Rows[j]["description"].ToString() + "\",");
                    JsonString.Append("\"unit_price\":" + "\"" + ds.Tables[1].Rows[j]["rate"].ToString() + "\",");
                    JsonString.Append("\"unit_of_measurement\":" + "\"" + ds.Tables[1].Rows[j]["UNITS"].ToString() + "\",");
                    JsonString.Append("\"serial_number\":" + "\"" + (j + 1).ToString() + "\",");
                    JsonString.Append("\"quantity\":" + "\"" + ds.Tables[1].Rows[j]["quantity"].ToString() + "\",");
                    JsonString.Append("\"discount\":" + "\"" + ds.Tables[0].Rows[i]["Discount"].ToString() + "\",");
                    JsonString.Append("\"taxable_val\":" + "\"" + ds.Tables[1].Rows[j]["taxable_val"].ToString() + "\",");

                    JsonString.Append("\"cgst_rate\":" + "\"" + ds.Tables[1].Rows[j]["cgst_rate"].ToString() + "\",");
                    JsonString.Append("\"cgst_val\":" + "\"" + ds.Tables[1].Rows[j]["cgst_val"].ToString() + "\",");

                    JsonString.Append("\"sgst_rate\":" + "\"" + ds.Tables[1].Rows[j]["sgst_rate"].ToString() + "\",");
                    JsonString.Append("\"sgst_val\":" + "\"" + ds.Tables[1].Rows[j]["sgst_val"].ToString() + "\",");

                    JsonString.Append("\"igst_rate\":" + "\"" + ds.Tables[1].Rows[j]["igst_rate"].ToString() + "\",");
                    JsonString.Append("\"igst_val\":" + "\"" + ds.Tables[1].Rows[j]["igst_val"].ToString() + "\",");

                    JsonString.Append("\"cess_rate\":" + "\"" + ds.Tables[1].Rows[j]["cess_rate"].ToString() + "\",");
                    JsonString.Append("\"cess_val\":" + "\"" + ds.Tables[1].Rows[j]["cess_val"].ToString() + "\",");

                    JsonString.Append("\"total_val\":" + "\"" + ds.Tables[1].Rows[j]["TotItemVal"].ToString() + "\"");

                    if (ds.Tables[1].Rows.Count - 1 == j)
                        JsonString.Append(" } ");
                    else
                        JsonString.Append(" }, ");
                }
                JsonString.Append(" ], ");

                JsonString.Append("\"distance\":" + "\"" + ds.Tables[0].Rows[i]["distance"].ToString() + "\",");
                JsonString.Append("\"vehicle_number\":" + "\"" + ds.Tables[0].Rows[i]["vehicle_number"].ToString() + "\",");
                JsonString.Append("\"document_type\":" + "\"" + ds.Tables[0].Rows[i]["DocumentType"].ToString() + "\"");
                // JsonString.Append("\"transport_doc_number\":" + "\"" + ds.Tables[0].Rows[i]["transport_doc_number"].ToString() + "\",");//Can Blank
                // JsonString.Append("\"transport_date\":" + "\"" + ds.Tables[0].Rows[i]["TransDocDate"].ToString() + "\",");
            }
            JsonString.Append("}]");

            return JsonString.ToString();
        }
        else
        {
            return null;
        }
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

    static string GetError(string JSONData)
    {
        var currentObject = JsonConvert.DeserializeObject<dynamic>(JSONData);
        while (currentObject is JArray)
            currentObject = currentObject[0];
        var foundObject = currentObject as JObject;
        var convertLocal = foundObject.ToObject<MyArray>();
        var Retmsg = "";

        if (convertLocal.GovtResponse.ErrorDetails != null)
        {
            for (var i = 0; i < convertLocal.GovtResponse.ErrorDetails.Count; i++)
            {
                Retmsg += convertLocal.GovtResponse.ErrorDetails[i].ErrorMessage + " / ";
            }
        }

        return Retmsg;
    }

    [WebMethod]
    public static string GenerateEwayBill(string ChallanNo, string Compcode, string Matype, string TransMode
        , string TransporterId, string TransporterName, string TransDistance, string TransDocNo, string TransDocDate, string VehicleType, string SUBSUPPLYDESC
        , string UpdateReason, string UpdateRemark, int UpdateType, string cancellationReason, string CancelledRemark, string ExtendValidReason
        , string RemDistance, string ExtendValidRemark, string Reject, string UpdateVehicleNo, string EwayBillNo, int ChallanType, string LoginName
        , string SupplyType, string SubType, string DocumentType
        )
    {
        try
        {
            Forms_GIMS_eInvoice_Default foo = new Forms_GIMS_eInvoice_Default();
            string str = "";
            if (Matype == "A")
            {
                str = "update issueA Set TransMode ='" + TransMode + "',TransporterId ='" + TransporterId + "',TransporterName='" + TransporterName + "',";
                str += "TransDistance='" + TransDistance + "' ,TransDocNo='" + TransDocNo + "'";
                str += " ,TransDocDate=(case when '" + TransDocDate + "'='' then NUll else '" + TransDocDate + "' end ) ";
                str += " ,Vehicle_No='" + UpdateVehicleNo + "',VehicleType='" + VehicleType + "',SUBSUPPLYDESC='" + SUBSUPPLYDESC + "'";
                str += " ,SupplyType='" + SupplyType + "',SubType='" + SubType + "'";
                //  str += " ,WebTelEwayBillStatus=1,WebTelEwayBilldatetime=getdate()  ";
                str += " ,EwayUpdateReasonCode='" + UpdateReason + "',EwayUpdateReasonRemark='" + UpdateRemark + "'";
                str += " ,DocumentType='" + DocumentType + "' ";
                str += "  where Tax_Invoice_No = '" + ChallanNo + "' ";
            }
            else if (Matype == "F")
            {
                str = "update issueF Set TransMode ='" + TransMode + "',TransporterId ='" + TransporterId + "',TransporterName='" + TransporterName + "',";
                str += "TransDistance='" + TransDistance + "' ,TransDocNo='" + TransDocNo + "'";
                str += " ,TransDocDate=(case when '" + TransDocDate + "'='' then NUll else '" + TransDocDate + "' end ) ";
                str += " ,Vehicle_No='" + UpdateVehicleNo + "',VehicleType='" + VehicleType + "',SUBSUPPLYDESC='" + SUBSUPPLYDESC + "'";
                str += " ,SupplyType='" + SupplyType + "',SubType='" + SubType + "'";
                ///  str += " ,WebTelEwayBillStatus=1,WebTelEwayBilldatetime=getdate()  ";
                str += " ,EwayUpdateReasonCode='" + UpdateReason + "',EwayUpdateReasonRemark='" + UpdateRemark + "'";
                str += " ,DocumentType='" + DocumentType + "' ";
                str += "  where Tax_Invoice_No = '" + ChallanNo + "' ";
            }
            else if (Matype == "P")
            {
                str = "update Production Set TransMode ='" + TransMode + "',TransporterId ='" + TransporterId + "',TransporterName='" + TransporterName + "',";
                str += "TransDistance='" + TransDistance + "' ,TransDocNo='" + TransDocNo + "'";
                str += " ,TransDocDate=(case when '" + TransDocDate + "'='' then NUll else '" + TransDocDate + "' end ) ";
                str += " ,Vehicle_No='" + UpdateVehicleNo + "',VehicleType='" + VehicleType + "',SUBSUPPLYDESC='" + SUBSUPPLYDESC + "'";
                str += " ,SupplyType='" + SupplyType + "',SubType='" + SubType + "'";
                // str += " ,WebTelEwayBillStatus=1,WebTelEwayBilldatetime=getdate()  ";
                str += " ,EwayUpdateReasonCode='" + UpdateReason + "',EwayUpdateReasonRemark='" + UpdateRemark + "'";
                str += " ,DocumentType='" + DocumentType + "' ";
                str += "  where Tax_Invoice_No = '" + ChallanNo + "' ";
            }
            else if (Matype == "T")
            {
                str = "update tblGst_Inv Set transport_mode ='" + TransMode + "',TransporterId ='" + TransporterId + "',TransporterName='" + TransporterName + "',";
                str += "Distance='" + TransDistance + "' ,TransDocNo='" + TransDocNo + "'";
                str += " ,TransDocDate=(case when '" + TransDocDate + "'='' then NUll else '" + TransDocDate + "' end ) ";
                str += " ,vehicle_number='" + UpdateVehicleNo + "',VehicleType='" + VehicleType + "',SUBSUPPLYDESC='" + SUBSUPPLYDESC + "'";
                str += " ,SupplyType='" + SupplyType + "',SubType='" + SubType + "'";
                str += " ,DocumentType='" + DocumentType + "' ";
                // str += " ,WebTelEwayBillStatus=1,WebTelEwayBilldatetime=getdate()  ";
                //  str += " ,EwayUpdateReasonCode='" + UpdateReason + "',EwayUpdateReasonRemark='" + UpdateRemark + "'";
                str += "  where InvNo = '" + ChallanNo + "' ";
            }
            else if (Matype == "S")
            {
                str = "update SampleOrderChallan Set TransMode ='" + TransMode + "',TransporterId ='" + TransporterId + "',TransporterName='" + TransporterName + "',";
                str += "TransDistance='" + TransDistance + "' ,TransDocNo='" + TransDocNo + "'";
                str += " ,TransDocDate=(case when '" + TransDocDate + "'='' then NUll else '" + TransDocDate + "' end ) ";
                str += " ,Vehicle_No='" + UpdateVehicleNo + "',VehicleType='" + VehicleType + "',SUBSUPPLYDESC='" + SUBSUPPLYDESC + "'";
                str += " ,SupplyType='" + SupplyType + "',SubType='" + SubType + "'";
                str += " ,EwayUpdateReasonCode='" + UpdateReason + "',EwayUpdateReasonRemark='" + UpdateRemark + "'";
                str += "  where Tax_Invoice_No = '" + ChallanNo + "' ";
            }

            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

            str = " Sp_Challan_forEInvoice_ClearTax '" + ChallanNo + "','" + Compcode + "','" + Matype + "','0','' ";
            DataSet dt = new DataSet();
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);


            var owner_id = dt.Tables[2].Rows[0]["owner_id"].ToString();
            var Token = "";
            //  Token = "1.a62ca56b-a75e-4a7b-abcd-3ddcad804071_4e2f09d502f431d76e3f45b837d8a4e88d0667e7f47dd32db7aeab1c8b3c89cc";
            var gstin = dt.Tables[2].Rows[0]["gstin"].ToString();
            var taxable_entities_id = dt.Tables[2].Rows[0]["Taxable_entity_name"].ToString(); ;

            string jsonContent = "";
            var URL = "";
            if (ChallanType == 6)
            {
                URL = "https://ewb.cleartax.in";
                URL = URL + "/api/v0.1/taxable_entities/" + taxable_entities_id + "/ewaybill/" + dt.Tables[0].Rows[0]["id"].ToString() + "?activity_type=GENERATE_EWB";
                jsonContent = DataTableToJsonObjClearTax_eEwayBill_PartA(dt);
                Token = dt.Tables[2].Rows[0]["EwayBillToken"].ToString();
            }
            else
            {
                URL = "https://api-einv.cleartax.in";
                URL = URL + "/v1/govt/api/einvewb/ewaybill";
                jsonContent = DataTableToJsonObjClearTax_EwayBill(dt);
                Token = dt.Tables[2].Rows[0]["EInvoiceToken"].ToString();
            }

            var client = new RestClient(URL);
            client.Timeout = -1;
            var request = new RestRequest();

            if (ChallanType != 6)
            {
                request = new RestRequest(Method.POST);
                request.AddHeader("gstin", gstin);
                request.AddHeader("owner_id", owner_id);
            }
            else
            {
                request = new RestRequest(Method.PUT);

            }

            request.AddHeader("X-Cleartax-Auth-Token", Token);

            request.AddHeader("Content-Type", "application/json");

            request.AddParameter("application/json", jsonContent, ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);

            CreateLog("IRNEwayBill", jsonContent, response.Content, "Generate", LoginName);

            DataTable dt1 = foo.JsonStringToDataTable(response.Content);


            string MSG = "";
            if (dt1.Columns.Contains("Success"))
            {
                string document_status = dt1.Rows[0]["Success"].ToString();
                if (document_status == "Y")
                {
                    string EwbNo = dt1.Rows[0]["EwbNo"].ToString();
                    string EwbDt = dt1.Rows[0]["EwbDt"].ToString();
                    string NewEwayBillNo = "";
                    MSG = "EwayBill Generated successfully ! EwayBill# " + EwbNo;

                    str = " OL_SPUpdateChallan '" + ChallanNo + "','" + Compcode + "','" + Matype + "'";
                    str += ",'" + EwbNo + "','',2,'" + LoginName + "','','',''";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
                    return "1@" + MSG;
                }
            }
            if (dt1.Columns.Contains("ewb_status"))
            {
                string document_status = dt1.Rows[0]["ewb_status"].ToString();
                if (document_status == "GENERATED")
                {
                    string EwbNo = dt1.Rows[0]["ewb_number"].ToString();
                    string EwbDt = dt1.Rows[0]["ewb_generated_date"].ToString();
                    string NewEwayBillNo = "";
                    MSG = "EwayBill Generated successfully ! EwayBill# " + EwbNo;

                    str = " OL_SPUpdateChallan '" + ChallanNo + "','" + Compcode + "','" + Matype + "'";
                    str += ",'" + EwbNo + "','',2,'" + LoginName + "','','',''";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
                    return "1@" + MSG;
                }
            }
            //string Error = GetError(response.Content);
            //if (Error != "")
            //{
            //    return "0@" + Error;
            //}

            if (dt1.Columns.Contains("error_message"))
            {
                if (dt1.Rows[0]["error_message"].ToString() != "" && dt1.Rows[0]["error_message"].ToString() != "null")
                    return "0@" + dt1.Rows[0]["error_message"].ToString();
            }
            // if (response.ErrorMessage != null)
            return "0@" + response.ErrorMessage;
        }
        catch (Exception e)
        {
            return "0@" + e.Message;
        }
    }

    [WebMethod]
    public static string GenerateEinvoiceBill(string ChallanNo, string Compcode, string Matype, string TransMode
        , string TransporterId, string TransporterName, string TransDistance, string TransDocNo, string TransDocDate, string VehicleType, string SUBSUPPLYDESC
        , string UpdateReason, string UpdateRemark, int UpdateType, string cancellationReason, string CancelledRemark, string ExtendValidReason
        , string RemDistance, string ExtendValidRemark, string Reject, string UpdateVehicleNo, string EwayBillNo, int ChallanType, string LoginName
        , string SupplyType, string SubType
        )
    {

        try
        {

            Forms_GIMS_eInvoice_Default foo = new Forms_GIMS_eInvoice_Default();


            string str = "";
            if (Matype == "A")
            {
                if (UpdateType == 1)
                {
                    str = "update issueA Set TransMode ='" + TransMode + "',TransporterId ='" + TransporterId + "',TransporterName='" + TransporterName + "',";
                    str += "TransDistance='" + TransDistance + "' ,TransDocNo='" + TransDocNo + "'";
                    str += " ,TransDocDate=(case when '" + TransDocDate + "'='' then NUll else '" + TransDocDate + "' end ) ";
                    str += " ,Vehicle_No='" + UpdateVehicleNo + "',VehicleType='" + VehicleType + "',SUBSUPPLYDESC='" + SUBSUPPLYDESC + "'";
                    str += " ,SupplyType='" + SupplyType + "',SubType='" + SubType + "'";
                    //  str += " ,WebTelEwayBillStatus=1,WebTelEwayBilldatetime=getdate()  ";
                    str += " ,EwayUpdateReasonCode='" + UpdateReason + "',EwayUpdateReasonRemark='" + UpdateRemark + "'";
                    str += "  where Tax_Invoice_No = '" + ChallanNo + "' ";
                }
                else if (UpdateType == 2)
                {
                    str = "update issueA Set EwayBillCancelCode =" + cancellationReason + ",EwayBillCancelRemark ='" + CancelledRemark + "'";
                    str += "  where Tax_Invoice_No = '" + ChallanNo + "' ";
                }

                else if (UpdateType == 3)
                {
                    str = "update issueA Set EwayExtnReasonCode =" + ExtendValidReason + ",EwayRemainingDistance =" + RemDistance + " ";
                    str += " ,EwayExtnRemark ='" + ExtendValidRemark + "'";
                    str += "  where Tax_Invoice_No = '" + ChallanNo + "' ";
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
                    str = "update issueF Set TransMode ='" + TransMode + "',TransporterId ='" + TransporterId + "',TransporterName='" + TransporterName + "',";
                    str += "TransDistance='" + TransDistance + "' ,TransDocNo='" + TransDocNo + "'";
                    str += " ,TransDocDate=(case when '" + TransDocDate + "'='' then NUll else '" + TransDocDate + "' end ) ";
                    str += " ,Vehicle_No='" + UpdateVehicleNo + "',VehicleType='" + VehicleType + "',SUBSUPPLYDESC='" + SUBSUPPLYDESC + "'";
                    str += " ,SupplyType='" + SupplyType + "',SubType='" + SubType + "'";
                    ///  str += " ,WebTelEwayBillStatus=1,WebTelEwayBilldatetime=getdate()  ";
                    str += " ,EwayUpdateReasonCode='" + UpdateReason + "',EwayUpdateReasonRemark='" + UpdateRemark + "'";
                    str += "  where Tax_Invoice_No = '" + ChallanNo + "' ";
                }

                else if (UpdateType == 2)
                {
                    str = "update issueF Set EwayBillCancelCode =" + cancellationReason + ",EwayBillCancelRemark ='" + CancelledRemark + "'";
                    str += "  where Tax_Invoice_No = '" + ChallanNo + "' ";
                }

                else if (UpdateType == 3)
                {
                    str = "update issueF Set EwayExtnReasonCode =" + ExtendValidReason + ",EwayRemainingDistance =" + RemDistance + " ";
                    str += " ,EwayExtnRemark ='" + ExtendValidRemark + "'";
                    str += "  where Tax_Invoice_No = '" + ChallanNo + "' ";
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
                    str = "update Production Set TransMode ='" + TransMode + "',TransporterId ='" + TransporterId + "',TransporterName='" + TransporterName + "',";
                    str += "TransDistance='" + TransDistance + "' ,TransDocNo='" + TransDocNo + "'";
                    str += " ,TransDocDate=(case when '" + TransDocDate + "'='' then NUll else '" + TransDocDate + "' end ) ";
                    str += " ,Vehicle_No='" + UpdateVehicleNo + "',VehicleType='" + VehicleType + "',SUBSUPPLYDESC='" + SUBSUPPLYDESC + "'";
                    str += " ,SupplyType='" + SupplyType + "',SubType='" + SubType + "'";
                    // str += " ,WebTelEwayBillStatus=1,WebTelEwayBilldatetime=getdate()  ";
                    str += " ,EwayUpdateReasonCode='" + UpdateReason + "',EwayUpdateReasonRemark='" + UpdateRemark + "'";
                    str += "  where Tax_Invoice_No = '" + ChallanNo + "' ";
                }

                else if (UpdateType == 2)
                {
                    str = "update Production Set EwayBillCancelCode =" + cancellationReason + ",EwayBillCancelRemark ='" + CancelledRemark + "' ";
                    str += "  where Tax_Invoice_No = '" + ChallanNo + "' ";
                }

                else if (UpdateType == 3)
                {
                    str = "update Production Set EwayExtnReasonCode =" + ExtendValidReason + ",EwayRemainingDistance =" + RemDistance + " ";
                    str += " ,EwayExtnRemark ='" + ExtendValidRemark + "'";
                    str += "  where Tax_Invoice_No = '" + ChallanNo + "' ";
                }
                //else if (UpdateType == 4)
                //{
                //    return UpdateCSV(ChallanNo, Compcode, Matype, UpdateType, EwayBillNo);
                //}
            }
            else if (Matype == "T")
            {
                str = "update tblGst_Inv Set transport_mode ='" + TransMode + "',TransporterId ='" + TransporterId + "',TransporterName='" + TransporterName + "',";
                str += "Distance='" + TransDistance + "' ,TransDocNo='" + TransDocNo + "'";
                str += " ,TransDocDate=(case when '" + TransDocDate + "'='' then NUll else '" + TransDocDate + "' end ) ";
                str += " ,vehicle_number='" + UpdateVehicleNo + "',VehicleType='" + VehicleType + "',SUBSUPPLYDESC='" + SUBSUPPLYDESC + "'";
                str += " ,SupplyType='" + SupplyType + "',SubType='" + SubType + "'";
                // str += " ,WebTelEwayBillStatus=1,WebTelEwayBilldatetime=getdate()  ";
                //  str += " ,EwayUpdateReasonCode='" + UpdateReason + "',EwayUpdateReasonRemark='" + UpdateRemark + "'";
                str += "  where InvNo = '" + ChallanNo + "' ";

            }
            else if (Matype == "S")
            {
                if (UpdateType == 1)
                {
                    str = "update SampleOrderChallan Set TransMode ='" + TransMode + "',TransporterId ='" + TransporterId + "',TransporterName='" + TransporterName + "',";
                    str += "TransDistance='" + TransDistance + "' ,TransDocNo='" + TransDocNo + "'";
                    str += " ,TransDocDate=(case when '" + TransDocDate + "'='' then NUll else '" + TransDocDate + "' end ) ";
                    str += " ,Vehicle_No='" + UpdateVehicleNo + "',VehicleType='" + VehicleType + "',SUBSUPPLYDESC='" + SUBSUPPLYDESC + "'";
                    str += " ,SupplyType='" + SupplyType + "',SubType='" + SubType + "'";
                    str += " ,EwayUpdateReasonCode='" + UpdateReason + "',EwayUpdateReasonRemark='" + UpdateRemark + "'";
                    str += "  where Tax_Invoice_No = '" + ChallanNo + "' ";
                }
            }

            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

            str = " Sp_Challan_forEInvoice_ClearTax '" + ChallanNo + "','" + Compcode + "','" + Matype + "','0','' ";


            //  str = " Vgems2005..Sp_Challan_forEInvoice_ClearTax 'RCG-20-0156','RCMAN25','A','0',''  ";

            DataSet dt = new DataSet();
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

            //var IRN = dt.Tables[1].Rows[0]["gstin"].ToString();

            string jsonContent = "";//dt.Tables[0].Rows[0][0].ToString();//
            //if()
            jsonContent = DataTableToJsonObjClearTax_eInvoice(dt);


            var owner_id = dt.Tables[2].Rows[0]["owner_id"].ToString();
            var Token = dt.Tables[2].Rows[0]["EInvoiceToken"].ToString();
            // Token = "1.a62ca56b-a75e-4a7b-abcd-3ddcad804071_4e2f09d502f431d76e3f45b837d8a4e88d0667e7f47dd32db7aeab1c8b3c89cc";
            var gstin = dt.Tables[2].Rows[0]["gstin"].ToString();

            var client = new RestClient(geturl("generate", "generate"));
            client.Timeout = -1;
            var request = new RestRequest(Method.PUT);
            request.AddHeader("X-ClearTax-Auth-Token", Token);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("gstin", gstin);
            request.AddHeader("owner_id", owner_id);

            request.AddParameter("application/json", jsonContent, ParameterType.RequestBody);

            IRestResponse response = client.Execute(request);


            CreateLog("eInvoice", jsonContent, response.Content, "Generate", LoginName);

            DataTable dt1 = foo.JsonStringToDataTable(response.Content);


            string MSG = "";
            if (dt1.Columns.Contains("document_status"))
            {
                string document_status = dt1.Rows[0]["document_status"].ToString();

                if (document_status == "IRN_GENERATED")
                {
                    string IRN = dt1.Rows[0]["IRN"].ToString();
                    string SignedQRCode = dt1.Rows[0]["SignedQRCode"].ToString();
                    string AckNo = dt1.Rows[0]["AckNo"].ToString();
                    string AckDt = dt1.Rows[0]["AckDt"].ToString();

                    string NewEwayBillNo = "";
                    MSG = "E-Invoice Generated successfully ! E-Invoice# " + IRN;

                    if (dt1.Columns.Contains("EwbNO"))
                    {
                        NewEwayBillNo = dt1.Rows[0]["ewbNO"].ToString();
                        MSG += ",E-WayBill # " + NewEwayBillNo;
                    }
                    else
                    {
                        if (dt1.Columns.Contains("error_message"))
                        {
                            if (dt1.Rows[0]["error_message"].ToString() != "" && dt1.Rows[0]["error_message"].ToString() != "null")
                                MSG += ", " + dt1.Rows[0]["error_message"].ToString();
                        }
                        if (dt1.Columns.Contains("ErrorMessage"))
                        {
                            if (dt1.Rows[0]["ErrorMessage"].ToString() != "" && dt1.Rows[0]["ErrorMessage"].ToString() != "null")
                                MSG += ", " + dt1.Rows[0]["ErrorMessage"].ToString();
                        }
                    }

                    str = " OL_SPUpdateChallan '" + ChallanNo + "','" + Compcode + "','" + Matype + "'";
                    str += ",'" + NewEwayBillNo + "','" + IRN + "',1,'" + LoginName + "','" + SignedQRCode + "','" + AckNo + "','" + AckDt + "'";

                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

                    return "1@" + MSG;
                }

            }
            string Error = GetError(response.Content);

            if (Error != "")
            {
                return "0@" + Error;
            }

            if (dt1.Columns.Contains("error_message"))
            {
                if (dt1.Rows[0]["error_message"].ToString() != "" && dt1.Rows[0]["error_message"].ToString() != "null")
                    return "0@" + dt1.Rows[0]["error_message"].ToString();
            }

            if (dt1.Columns.Contains("govt_response"))
            {
                if (dt1.Rows[0]["govt_response"].ToString() != "" && dt1.Rows[0]["govt_response"].ToString() != "null")
                    return "0@" + dt1.Rows[0]["govt_response"].ToString();
            }



            if (response.ErrorMessage != null)
                return "0@" + response.ErrorMessage;
            else
            {
                string document_status = dt1.Rows[0]["document_status"].ToString();

                if (document_status == "IRN_GENERATED")
                {
                    string IRN = dt1.Rows[0]["IRN"].ToString();
                    string NewEwayBillNo = dt1.Rows[0]["ewbNO"].ToString();
                    string SignedQRCode = dt1.Rows[0]["SignedQRCode"].ToString();

                    str = " OL_SPUpdateChallan '" + ChallanNo + "','" + Compcode + "','" + Matype + "'";
                    str = ",'" + NewEwayBillNo + "','" + IRN + "',1,'" + LoginName + "','" + SignedQRCode + "'";

                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

                    return "1@Eway Bill Generated successfully ! Eway Bill# " + NewEwayBillNo;
                }
                else
                {
                    return "1@Something wrong with eInvoice !";
                }
            }

        }
        catch (Exception e)
        {
            return "0@" + e.Message;
        }

    }

    [WebMethod]
    public static List<Dictionary<string, object>> BindUnit()
    {
        DataTable dt = null;
        string str = "";
        str = "  Select GST_UNIT from UNIT where isnull(GST_UNIT,'') <> '' group by GST_UNIT Order by 1 ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionStringGIMS"].ToString(), CommandType.Text, str).Tables[0];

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

        var sentences = new List<String>();

        int position = len;
        int start = 0;
        int TotLength = str.Length;

        if (TotLength < position)
            sentences.Add(str);

        while (TotLength >= position && start <= TotLength)
        {
            if (TotLength >= (start + position))
            {
                sentences.Add(str.Substring(start, position).Trim());
                start = (start + position);

            }
            else
            {
                sentences.Add(str.Substring(start, (TotLength - start)).Trim());
                start = (start + position);
            }

        }
        return sentences.ToArray();
    }

    [WebMethod]
    public static List<Dictionary<string, object>> BindFromState()
    {
        DataTable dt = null;
        string str = "";
        str = "  Select State,Cast(State_Code as int) State_Code from State_Code Order by 1 ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionStringGIMS"].ToString(), CommandType.Text, str).Tables[0];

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
    public static List<Dictionary<string, object>> BindDocumentType(string Transaction_Type, string Transaction_Sub_Type)
    {
        DataTable dt = null;
        string str = "";
        str = "Select Document_Type,Inv_Document_Type_val from TBlSupplyTypeDOCMap where  Transaction_Type='" + Transaction_Type + "' and  Transaction_Sub_Type='" + Transaction_Sub_Type + "' Order by Srno ";
        if (Transaction_Sub_Type == "")
            str = "Select distinct Transaction_Sub_Type from TBlSupplyTypeDOCMap where  Transaction_Type='" + Transaction_Type + "'  ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionStringGIMS"].ToString(), CommandType.Text, str).Tables[0];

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


    #region Update EwayBill
    [WebMethod]
    public static string UpdateEwayBill(string ChallanNo, string Compcode, string Matype, string TransMode
        , string TransporterId, string TransporterName, string TransDistance, string TransDocNo, string TransDocDate, string VehicleType, string SUBSUPPLYDESC
        , string UpdateReason, string UpdateRemark, int UpdateType, string cancellationReason, string CancelledRemark, string ExtendValidReason
        , string RemDistance, string ExtendValidRemark, string Reject, string UpdateVehicleNo, string EwayBillNo, int ChallanType, string LoginName
        , string SupplyType, string SubType, string FromPlace, string FromState, string FromPincode, string ConsignmentStatus
        , string TransitType, string Add1, string Add2, string Add3
        , string txtVehicleNo_1, string txtDocumentNo_1, string txtDocumentDate_1, string txtQuantity_1
        , string txtVehicleNo_2, string txtDocumentNo_2, string txtDocumentDate_2, string txtQuantity_2
        , string txtVehicleNo_3, string txtDocumentNo_3, string txtDocumentDate_3, string txtQuantity_3
        , string txtVehicleNo_4, string txtDocumentNo_4, string txtDocumentDate_4, string txtQuantity_4, string UOM, string TotalQty
        )
    {

        try
        {
            Forms_GIMS_eInvoice_Default foo = new Forms_GIMS_eInvoice_Default();
            string str = "";
            if (Matype == "A")
            {
                str = "update issueA Set TransMode ='" + TransMode + "',TransporterId ='" + TransporterId + "',TransporterName='" + TransporterName + "',";
                str += "TransDistance='" + TransDistance + "' ,TransDocNo='" + TransDocNo + "'";
                str += " ,TransDocDate=(case when '" + TransDocDate + "'='' then NUll else '" + TransDocDate + "' end ) ";
                str += " ,Vehicle_No='" + UpdateVehicleNo + "',VehicleType='" + VehicleType + "',SUBSUPPLYDESC='" + SUBSUPPLYDESC + "'";
                str += " ,SupplyType='" + SupplyType + "',SubType='" + SubType + "'";
                //  str += " ,WebTelEwayBillStatus=1,WebTelEwayBilldatetime=getdate()  ";
                str += " ,EwayUpdateReasonCode='" + UpdateReason + "',EwayUpdateReasonRemark='" + UpdateRemark + "'";

                str += " ,Transporter_from_place='" + FromPlace + "',Transporter_from_State='" + FromState + "'";
                str += " ,FromPincode='" + FromPincode + "',ConsignmentStatus='" + ConsignmentStatus + "'";
                str += " ,TransitType='" + TransitType + "',EwayBill_Add_1='" + Add1 + "'";
                str += " ,EwayBill_Add_2='" + Add2 + "',EwayBill_Add_3='" + Add3 + "'";

                str += "  where Tax_Invoice_No = '" + ChallanNo + "' ";
            }
            else if (Matype == "F")
            {
                str = "update issueF Set TransMode ='" + TransMode + "',TransporterId ='" + TransporterId + "',TransporterName='" + TransporterName + "',";
                str += "TransDistance='" + TransDistance + "' ,TransDocNo='" + TransDocNo + "'";
                str += " ,TransDocDate=(case when '" + TransDocDate + "'='' then NUll else '" + TransDocDate + "' end ) ";
                str += " ,Vehicle_No='" + UpdateVehicleNo + "',VehicleType='" + VehicleType + "',SUBSUPPLYDESC='" + SUBSUPPLYDESC + "'";
                str += " ,SupplyType='" + SupplyType + "',SubType='" + SubType + "'";
                ///  str += " ,WebTelEwayBillStatus=1,WebTelEwayBilldatetime=getdate()  ";
                str += " ,EwayUpdateReasonCode='" + UpdateReason + "',EwayUpdateReasonRemark='" + UpdateRemark + "'";

                str += " ,Transporter_from_place='" + FromPlace + "',Transporter_from_State='" + FromState + "'";
                str += " ,FromPincode='" + FromPincode + "',ConsignmentStatus='" + ConsignmentStatus + "'";
                str += " ,TransitType='" + TransitType + "',EwayBill_Add_1='" + Add1 + "'";
                str += " ,EwayBill_Add_2='" + Add2 + "',EwayBill_Add_3='" + Add3 + "'";

                str += "  where Tax_Invoice_No = '" + ChallanNo + "' ";
            }
            else if (Matype == "P")
            {
                str = "update Production Set TransMode ='" + TransMode + "',TransporterId ='" + TransporterId + "',TransporterName='" + TransporterName + "',";
                str += "TransDistance='" + TransDistance + "' ,TransDocNo='" + TransDocNo + "'";
                str += " ,TransDocDate=(case when '" + TransDocDate + "'='' then NUll else '" + TransDocDate + "' end ) ";
                str += " ,Vehicle_No='" + UpdateVehicleNo + "',VehicleType='" + VehicleType + "',SUBSUPPLYDESC='" + SUBSUPPLYDESC + "'";
                str += " ,SupplyType='" + SupplyType + "',SubType='" + SubType + "'";
                // str += " ,WebTelEwayBillStatus=1,WebTelEwayBilldatetime=getdate()  ";
                str += " ,EwayUpdateReasonCode='" + UpdateReason + "',EwayUpdateReasonRemark='" + UpdateRemark + "'";

                str += " ,Transporter_from_place='" + FromPlace + "',Transporter_from_State='" + FromState + "'";
                str += " ,FromPincode='" + FromPincode + "',ConsignmentStatus='" + ConsignmentStatus + "'";
                str += " ,TransitType='" + TransitType + "',EwayBill_Add_1='" + Add1 + "'";
                str += " ,EwayBill_Add_2='" + Add2 + "',EwayBill_Add_3='" + Add3 + "'";

                str += "  where Tax_Invoice_No = '" + ChallanNo + "' ";
            }
            else if (Matype == "T")
            {
                str = "update tblGst_Inv Set transport_mode ='" + TransMode + "',TransporterId ='" + TransporterId + "',TransporterName='" + TransporterName + "',";
                str += "Distance='" + TransDistance + "' ,TransDocNo='" + TransDocNo + "'";
                str += " ,TransDocDate=(case when '" + TransDocDate + "'='' then NUll else '" + TransDocDate + "' end ) ";
                str += " ,vehicle_number='" + UpdateVehicleNo + "',VehicleType='" + VehicleType + "',SUBSUPPLYDESC='" + SUBSUPPLYDESC + "'";
                str += " ,SupplyType='" + SupplyType + "',SubType='" + SubType + "'";

                if (UpdateType == 2 || UpdateType == 1)
                {
                    str += " ,ExpShipDtls_Loc='" + FromPlace + "',ExpShipDtls_Stcd='" + FromState + "'";
                    str += " ,ExpShipDtls_Pin='" + FromPincode + "',ConsignmentStatus='" + ConsignmentStatus + "'";
                    str += " ,TransitType='" + TransitType + "',ExpShipDtls_Addr1='" + Add1 + "'";
                    str += " ,ExpShipDtls_Addr2='" + Add2 + "'";//,EwayBill_Add_3='" + Add3 + "'

                }
                // str += " ,WebTelEwayBillStatus=1,WebTelEwayBilldatetime=getdate()  ";
                str += " ,EwayUpdateReasonCode='" + UpdateReason + "',EwayUpdateReasonRemark='" + UpdateRemark + "'";

                if (UpdateType == 4)
                {
                    str += " ,UnitOfMeasurement='" + UOM + "',TotalQty='" + TotalQty + "'";
                    str += " ,VehicleNo_1='" + txtVehicleNo_1 + "',DocumentNo_1='" + txtDocumentNo_1 + "',DocumentDate_1='" + txtDocumentDate_1 + "',Quantity_1='" + txtQuantity_1 + "'";
                    str += " ,VehicleNo_2='" + txtVehicleNo_2 + "',DocumentNo_2='" + txtDocumentNo_2 + "',DocumentDate_2='" + txtDocumentDate_2 + "',Quantity_2='" + txtQuantity_2 + "'";
                    str += " ,VehicleNo_3='" + txtVehicleNo_3 + "',DocumentNo_3='" + txtDocumentNo_3 + "',DocumentDate_3='" + txtDocumentDate_3 + "',Quantity_3='" + txtQuantity_3 + "'";
                    str += " ,VehicleNo_4='" + txtVehicleNo_4 + "',DocumentNo_4='" + txtDocumentNo_4 + "',DocumentDate_4='" + txtDocumentDate_4 + "',Quantity_4='" + txtQuantity_4 + "'";
                }


                str += "  where InvNo = '" + ChallanNo + "' ";
            }
            else if (Matype == "S")
            {
                str = "update SampleOrderChallan Set TransMode ='" + TransMode + "',TransporterId ='" + TransporterId + "',TransporterName='" + TransporterName + "',";
                str += "TransDistance='" + TransDistance + "' ,TransDocNo='" + TransDocNo + "'";
                str += " ,TransDocDate=(case when '" + TransDocDate + "'='' then NUll else '" + TransDocDate + "' end ) ";
                str += " ,Vehicle_No='" + UpdateVehicleNo + "',VehicleType='" + VehicleType + "',SUBSUPPLYDESC='" + SUBSUPPLYDESC + "'";
                str += " ,SupplyType='" + SupplyType + "',SubType='" + SubType + "'";
                str += " ,EwayUpdateReasonCode='" + UpdateReason + "',EwayUpdateReasonRemark='" + UpdateRemark + "'";
                str += " ,Transporter_from_place='" + FromPlace + "',Transporter_from_State='" + FromState + "'";
                str += " ,FromPincode='" + FromPincode + "',ConsignmentStatus='" + ConsignmentStatus + "'";
                str += " ,TransitType='" + TransitType + "',EwayBill_Add_1='" + Add1 + "'";
                str += " ,EwayBill_Add_2='" + Add2 + "',EwayBill_Add_3='" + Add3 + "'";

                str += "  where Tax_Invoice_No = '" + ChallanNo + "' ";
            }

            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

            str = " Sp_Challan_forEInvoice_ClearTax '" + ChallanNo + "','" + Compcode + "','" + Matype + "','" + ChallanType + "','' ";
            DataSet dt = new DataSet();
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

            string jsonContent = "";
            jsonContent = DataTableToJsonObjClearTax_EwayBillUpdate(dt, UpdateType);

            var owner_id = dt.Tables[2].Rows[0]["owner_id"].ToString();
            var Token = dt.Tables[2].Rows[0]["EInvoiceToken"].ToString();
            //  Token = "1.a62ca56b-a75e-4a7b-abcd-3ddcad804071_4e2f09d502f431d76e3f45b837d8a4e88d0667e7f47dd32db7aeab1c8b3c89cc";
            var gstin = dt.Tables[2].Rows[0]["gstin"].ToString();

            var URL = "https://api-einv.cleartax.in";
            if (UpdateType == 1)
                URL = URL + "/v1/ewaybill/update?action=PARTB";
            if (UpdateType == 2)
                URL = URL + "/v1/ewaybill/update?action=EXTEND_VALIDITY";
            if (UpdateType == 3)
                URL = URL + "/v1/ewaybill/update?action=UPDATE_TRANSPORTER_ID";
            if (UpdateType == 4)
                URL = URL + "/v1/ewaybill/multi-vehicle";

            var client = new RestClient(URL);
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("X-Cleartax-Auth-Token", Token);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("gstin", gstin);
            request.AddHeader("owner_id", owner_id);

            request.AddParameter("application/json", jsonContent, ParameterType.RequestBody);

            IRestResponse response = client.Execute(request);
            CreateLog("IRNEwayBill", jsonContent, response.Content, "Generate", LoginName);
            DataTable dt1 = foo.JsonStringToDataTable(response.Content);

            string MSG = "";
            if (dt1.Columns.Contains("Success"))
            {
                string document_status = dt1.Rows[0]["Success"].ToString();

                if (document_status == "Y")
                {
                    string EwbNo = dt1.Rows[0]["EwbNo"].ToString();
                    string EwbDt = dt1.Rows[0]["EwbDt"].ToString();

                    string NewEwayBillNo = "";
                    MSG = "EwayBill Generated successfully ! EwayBill# " + EwbNo;

                    str = " OL_SPUpdateChallan '" + ChallanNo + "','" + Compcode + "','" + Matype + "'";
                    str += ",'" + EwbNo + "','',2,'" + LoginName + "','','',''";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

                    return "1@" + MSG;
                }
            }

            //string Error = GetError(response.Content);
            //if (Error != "")
            //{
            //    return "0@" + Error;
            //}

            if (dt1.Columns.Contains("error_message"))
            {
                if (dt1.Rows[0]["error_message"].ToString() != "" && dt1.Rows[0]["error_message"].ToString() != "null")
                    return "0@" + dt1.Rows[0]["error_message"].ToString();
            }

            // if (response.ErrorMessage != null)
            return "0@" + response.ErrorMessage;


        }
        catch (Exception e)
        {
            return "0@" + e.Message;
        }

    }
    #endregion

    //[ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    //[WebMethod]
    //public static string InvoicePreview(string ChallanNo, string Compcode, string Matype)
    //{
    //    string str = " Vgems2005..Sp_Challan_forEInvoice_ClearTax '" + ChallanNo + "','" + Compcode + "','" + Matype + "','0','' ";
    //    DataSet ds = new DataSet();
    //    ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

    //    StringBuilder StrRep = new StringBuilder();
    //    StrRep.Append("<table id='Tblmain'  cellspacing='0' cellpadding='3' style='font-size:12px;border-collapse: collapse;width:100%' >");

    //    StrRep.Append("<tr>");
    //    StrRep.Append("<td style='font-weight:bold;text-align:center;' colspan=4 > TAX INVOICE </td>");
    //    StrRep.Append("</tr>");

    //    StrRep.Append("<tr>");
    //    StrRep.Append("<td style='font-weight:bold;'  > Invoice Date </td>");
    //    StrRep.Append("<td style='font-weight:bold;'  > " + ds.Tables[0].Rows[0]["Invdate"].ToString() + "</td>");
    //    StrRep.Append("<td style='font-weight:bold;'  > </td>");
    //    StrRep.Append("<td style='font-weight:bold;'  > </td>");
    //    StrRep.Append("</tr>");

    //    StrRep.Append("<tr>");
    //    StrRep.Append("<td style='font-weight:bold;'  > Invoice No. </td>");
    //    StrRep.Append("<td style='font-weight:bold;'  > " + ds.Tables[0].Rows[0]["InvNo"].ToString() + "</td>");
    //    StrRep.Append("<td style='font-weight:bold;'  > </td>");
    //    StrRep.Append("<td style='font-weight:bold;'  > </td>");
    //    StrRep.Append("</tr>");

    //    StrRep.Append("<tr>");
    //    StrRep.Append("<td style='font-weight:bold;'  > </td>");
    //    StrRep.Append("<td style='font-weight:bold;'  > </td>");
    //    StrRep.Append("<td style='font-weight:bold;'  > </td>");
    //    StrRep.Append("<td style='font-weight:bold;'  > </td>");
    //    StrRep.Append("</tr>");

    //    StrRep.Append("<tr>");
    //    StrRep.Append("<td style='font-weight:bold;' colspan=2 > Details of Supplier: </td>");
    //    StrRep.Append("<td style='font-weight:bold;' colspan=2 > Details of Customer (Bill to): </td>");
    //    StrRep.Append("</tr>");

    //    StrRep.Append("<tr>");
    //    StrRep.Append("<td style='font-weight:bold;'> Name: </td>");
    //    StrRep.Append("<td>" + ds.Tables[0].Rows[0]["seller_name"].ToString() + " </td>");
    //    StrRep.Append("<td style='font-weight:bold;'> Name: </td>");
    //    StrRep.Append("<td>" + ds.Tables[0].Rows[0]["receiver_name"].ToString() + " </td>");
    //    StrRep.Append("</tr>");

    //    StrRep.Append("<tr>");
    //    StrRep.Append("<td style='font-weight:bold;'> Address: </td>");
    //    StrRep.Append("<td> " + ds.Tables[0].Rows[0]["seller_address1"].ToString() + "</td>");
    //    StrRep.Append("<td style='font-weight:bold;'> Address: </td>");
    //    StrRep.Append("<td> " + ds.Tables[0].Rows[0]["receiver_address1"].ToString() + " </td>");
    //    StrRep.Append("</tr>");

    //    StrRep.Append("<tr>");
    //    StrRep.Append("<td style='font-weight:bold;'> </td>");
    //    StrRep.Append("<td> " + ds.Tables[0].Rows[0]["seller_address2"].ToString() + "</td>");
    //    StrRep.Append("<td style='font-weight:bold;'> </td>");
    //    StrRep.Append("<td> " + ds.Tables[0].Rows[0]["receiver_address2"].ToString() + "  </td>");
    //    StrRep.Append("</tr>");

    //    //StrRep.Append("<tr>");
    //    //StrRep.Append("<td style='font-weight:bold;'> State Name: </td>");
    //    //StrRep.Append("<td> </td>");
    //    //StrRep.Append("<td style='font-weight:bold;'> State Name: </td>");
    //    //StrRep.Append("<td> </td>");
    //    //StrRep.Append("</tr>");

    //    StrRep.Append("<tr>");
    //    StrRep.Append("<td style='font-weight:bold;'> State Code: </td>");
    //    StrRep.Append("<td> " + ds.Tables[0].Rows[0]["seller_Stcd"].ToString() + "</td>");
    //    StrRep.Append("<td style='font-weight:bold;'> State Code: </td>");
    //    StrRep.Append("<td>" + ds.Tables[0].Rows[0]["POS"].ToString() + " </td>");
    //    StrRep.Append("</tr>");

    //    StrRep.Append("<tr>");
    //    StrRep.Append("<td style='font-weight:bold;'> GSTIN: </td>");
    //    StrRep.Append("<td>" + ds.Tables[0].Rows[0]["seller_gstin"].ToString() + " </td>");
    //    StrRep.Append("<td style='font-weight:bold;'> GSTIN: </td>");
    //    StrRep.Append("<td>" + ds.Tables[0].Rows[0]["receiver_gstin"].ToString() + " </td>");
    //    StrRep.Append("</tr>");



    //    StrRep.Append("<tr>");
    //    StrRep.Append("<td colspan='4'>");

    //    StrRep.Append("<table id='Tblmain' border='1' cellspacing='0' class='cell-border tblGD' cellpadding='3' bordercolor='#7e7e7e' style='font-size:12px;border-collapse: collapse;width:100%' >");
    //    StrRep.Append("<thead>");
    //    StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
    //    StrRep.Append("<th style='text-align:right;font-weight:bold;' >Sr No.</th>");
    //    StrRep.Append("<th style='text-align:left;font-weight:bold;' >Description of Goods/Service</th>");
    //    StrRep.Append("<th style='text-align:left;font-weight:bold;' >HSN Code/SAC</th>");
    //    StrRep.Append("<th style='text-align:right;font-weight:bold;' >Qty.</th>");
    //    StrRep.Append("<th style='text-align:left;font-weight:bold;' >Unit</th>");
    //    StrRep.Append("<th style='text-align:right;font-weight:bold;' >Qty.</th>");
    //    StrRep.Append("<th style='text-align:right;font-weight:bold;' >Rate (per item)</th>");
    //    StrRep.Append("<th style='text-align:right;font-weight:bold;' >Total</th>");
    //    StrRep.Append("<th style='text-align:right;font-weight:bold;' >Discount</th>");
    //    StrRep.Append("<th style='text-align:right;font-weight:bold;' >Taxable Value</th>");
    //    StrRep.Append("<th style='text-align:right;font-weight:bold;' >GST</th>");
    //    StrRep.Append("<th style='text-align:right;font-weight:bold;' >Central Tax</th>");
    //    StrRep.Append("<th style='text-align:right;font-weight:bold;' >State/UT Tax</th>");
    //    StrRep.Append("<th style='text-align:right;font-weight:bold;' >Integrated Tax</th>");
    //    StrRep.Append("<th style='text-align:right;font-weight:bold;' >Other Charges</th>");
    //    StrRep.Append("<th style='text-align:right;font-weight:bold;' >Total Value</th>");
    //    StrRep.Append("</tr");

    //    StrRep.Append("</thead>");
    //    StrRep.Append("<tbody>");

    //    foreach (DataRow row in ds.Tables[1].Rows)//  (int j = 0; j < ds.Tables[1].Rows.Count; j++)
    //    {
    //        StrRep.Append(" <tr> ");
    //        StrRep.Append("<td style='text-align:right;' >" + row["serial_number"].ToString() + "</td>");
    //        StrRep.Append("<td style='text-align:left;' >" + row["description"].ToString() + "</td>");
    //        StrRep.Append("<td style='text-align:left;' >" + row["HSN_CODE"].ToString() + "</td>");
    //        StrRep.Append("<td style='text-align:right;' >" + row["quantity"].ToString() + "</td>");
    //        StrRep.Append("<td style='text-align:left;' >" + row["UNITS"].ToString() + "</td>");
    //        StrRep.Append("<td style='text-align:right;' >" + row["rate"].ToString() + "</td>");
    //        StrRep.Append("<td style='text-align:right;' >" + row["TotAmt"].ToString() + "</td>");
    //        StrRep.Append("<td style='text-align:right;' >" + row["Discount"].ToString() + "</td>");
    //        StrRep.Append("<td style='text-align:right;' >" + row["taxable_val"].ToString() + "</td>");
    //        StrRep.Append("<td style='text-align:right;' >" + row["GST_Per"].ToString() + "</td>");
    //        StrRep.Append("<td style='text-align:right;' >" + row["cgst_val"].ToString() + "</td>");
    //        StrRep.Append("<td style='text-align:right;' >" + row["sgst_val"].ToString() + "</td>");
    //        StrRep.Append("<td style='text-align:right;' >" + row["igst_val"].ToString() + "</td>");
    //        StrRep.Append("<td style='text-align:right;' >" + row["OthChrg"].ToString() + "</td>");
    //        StrRep.Append("<td style='text-align:right;' >" + row["TotItemVal"].ToString() + "</td>");
    //        StrRep.Append(" </tr> ");
    //    }

    //    StrRep.Append(" <tr> ");
    //    StrRep.Append("<td style='text-align:right;' ></td>");
    //    StrRep.Append("<td style='text-align:left;' ></td>");
    //    StrRep.Append("<td style='text-align:left;' ></td>");
    //    StrRep.Append("<td style='text-align:right;' ></td>");
    //    StrRep.Append("<td style='text-align:left;' ></td>");
    //    StrRep.Append("<td style='text-align:right;' ></td>");
    //    StrRep.Append("<td style='text-align:right;' >Total :</td>");
    //    StrRep.Append("<td style='text-align:right;' ></td>");
    //    StrRep.Append("<td style='text-align:right;' >" +  ds.Tables[1].Rows[0]["receiver_gstin"].ToString() row["taxable_val"].ToString() + "</td>");
    //    StrRep.Append("<td style='text-align:right;' >" + row["GST_Per"].ToString() + "</td>");
    //    StrRep.Append("<td style='text-align:right;' >" + row["cgst_val"].ToString() + "</td>");
    //    StrRep.Append("<td style='text-align:right;' >" + row["sgst_val"].ToString() + "</td>");
    //    StrRep.Append("<td style='text-align:right;' >" + row["igst_val"].ToString() + "</td>");
    //    StrRep.Append("<td style='text-align:right;' >" + row["OthChrg"].ToString() + "</td>");
    //    StrRep.Append("<td style='text-align:right;' >" + row["TotItemVal"].ToString() + "</td>");
    //    StrRep.Append(" </tr> ");

    //    StrRep.Append("</tbody>");
    //    StrRep.Append("</table>");

    //    StrRep.Append("</td>");
    //    StrRep.Append("</tr>");

    //    StrRep.Append("</table>");

    //    return StrRep.ToString();
    //}

    //static string[] SplitByLength(string str, int len)
    //{
    //    //  string[] result1 = null;
    //    Regex r = new Regex(string.Format("^(.{{1,{0}}})*$", len));
    //    Match m = r.Match(str);

    //    if (m.Groups.Count <= 1)
    //    {
    //        string[] result1 = new string[1];
    //        result1[0] = str;
    //        return result1;
    //    }

    //    string[] result = new string[m.Groups[1].Captures.Count];
    //    int ix = 0;
    //    foreach (Capture c in m.Groups[1].Captures)
    //    {
    //        result[ix++] = c.Value;
    //    }
    //    return result;
    //}

}