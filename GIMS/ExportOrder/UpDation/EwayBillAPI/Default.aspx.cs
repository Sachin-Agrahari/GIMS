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
using Newtonsoft.Json;


public partial class ExportOrder_UpDation_EwayBillAPI_Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string ChallanNo = "", CompCode = "", MatType = "", ChallanType = "0", EwayBillNo = "";
        ChallanNo = Request.QueryString["ChallanNo"].ToString();
        CompCode = Request.QueryString["CompCode"].ToString();
        MatType = Request.QueryString["MatType"].ToString();
        ChallanType = Request.QueryString["ChallanType"].ToString();
        EwayBillNo = Request.QueryString["EwayBillNo"].ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallMethod('" + ChallanNo + "','" + CompCode
            + "','" + MatType + "','" + ChallanType + "','" + EwayBillNo + "');", true);


        //string ftp = ConfigurationManager.AppSettings["ftp"].ToString();
        ////FTP Folder name. Leave blank if you want to upload to root folder.
        //string ftpFolder = ConfigurationManager.AppSettings["ftpFolder"].ToString();
        //string URL = ftp + ftpFolder + "/response_EWB_files/";
        //string Username = ConfigurationManager.AppSettings["ftpUserName"].ToString()
        //    , Password = ConfigurationManager.AppSettings["ftpPassword"].ToString();

        //var request = (FtpWebRequest)WebRequest.Create(URL);
        //request.Method = WebRequestMethods.Ftp.ListDirectory;
        //request.Credentials = new NetworkCredential(Username, Password);        

        //FtpWebResponse response = (FtpWebResponse)request.GetResponse();
        //Stream responseStream = response.GetResponseStream();
        //StreamReader reader = new StreamReader(responseStream);
        //List<string> directories = new List<string>();

        //string line = reader.ReadLine();

        //while (!string.IsNullOrEmpty(line))
        //{
        //    directories.Add(line);
        //    line = reader.ReadLine();
        //}
        //reader.Close();


        //WebClient request = new WebClient();

        //string url = ftp + ftpFolder + "Response_GETEWBbyOtherPartyBulk.csv";
        //request.Credentials = new NetworkCredential(ConfigurationManager.AppSettings["ftpUserName"].ToString()
        //    , ConfigurationManager.AppSettings["ftpPassword"].ToString());
        //byte[] newFileData = request.DownloadData(url);

        //string fileString = Encoding.UTF8.GetString(newFileData);             

        //string[] fileRow = fileString.Split(new[] { Environment.NewLine }, StringSplitOptions.None);

    }

    public static string GetFileName(string ChallanNo, string Compcode, string Matype, int UpdateType, string EwayBillNo)
    {
       // string ret = "";
        string fileName = "Gen_EWB.csv";
        try
        {


            if (UpdateType == 0)
                fileName = "Gen_EWB.csv";
            else if (UpdateType == 1)
                fileName = "Up_Veh.csv";
            else if (UpdateType == 2)
                fileName = "CancelEWB.csv";
            else if (UpdateType == 3)
                fileName = "ExtendValidity.csv";
            else if (UpdateType == 4)
                fileName = "Reject.csv";
        }
        catch { }

        return fileName;
    }

    //public static string UpdateCSV(string ChallanNo, string Compcode, string Matype, int UpdateType, string EwayBillNo)
    //{
    //    string ret = "";
    //    try
    //    {
    //        string fileName = "Gen_EWB.csv";

    //        if (UpdateType == 0)
    //            fileName = "Gen_EWB.csv";
    //        else if (UpdateType == 1)
    //            fileName = "Up_Veh.csv";
    //        else if (UpdateType == 2)
    //            fileName = "CancelEWB.csv";
    //        else if (UpdateType == 3)
    //            fileName = "ExtendValidity.csv";
    //        else if (UpdateType == 4)
    //            fileName = "Reject.csv";

    //        string ftp = ConfigurationManager.AppSettings["ftp"].ToString();
    //        //FTP Folder name. Leave blank if you want to upload to root folder.
    //        string ftpFolder = ConfigurationManager.AppSettings["ftpFolder"].ToString();
    //        // string url = "http://localhost:52762/ExportOrder/UpDation/EwayBillAPI/GenEwb_csv.ashx?ChallanNo=" + ChallanNo + "&Compcode=" + Compcode + "&Matype=" + Matype;

    //        string path = HttpContext.Current.Request.Url.AbsolutePath;
    //        string authority = HttpContext.Current.Request.Url.Authority;

    //        string url = "http://" + authority + "/ExportOrder/UpDation/EwayBillAPI/GenEwb_csv.ashx?ChallanNo=" + ChallanNo + "&UpdateType=" + UpdateType + "&EwayBillNo=" + EwayBillNo + "";
    //        url += "&Compcode=" + Compcode + "&Matype=" + Matype;

    //        WebClient client = new WebClient();
    //        byte[] fileBytes = client.DownloadData(url);


    //        //Create FTP Request.
    //        FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftp + ftpFolder + fileName);
    //        request.Method = WebRequestMethods.Ftp.UploadFile;

    //        //Enter FTP Server credentials.
    //        request.Credentials = new NetworkCredential(ConfigurationManager.AppSettings["ftpUserName"].ToString()
    //            , ConfigurationManager.AppSettings["ftpPassword"].ToString());
    //        request.ContentLength = fileBytes.Length;
    //        request.UsePassive = true;
    //        request.UseBinary = true;
    //        request.ServicePoint.ConnectionLimit = fileBytes.Length;
    //        request.EnableSsl = false;

    //        using (Stream requestStream = request.GetRequestStream())
    //        {
    //            requestStream.Write(fileBytes, 0, fileBytes.Length);
    //            requestStream.Close();
    //        }

    //        FtpWebResponse response = (FtpWebResponse)request.GetResponse();

    //        ret += fileName + " uploaded.";
    //        response.Close();

    //    }
    //    catch (WebException ex)
    //    {
    //        throw new Exception((ex.Response as FtpWebResponse).StatusDescription);
    //        ret = ex.Message.ToString();
    //    }
    //    return ret;
    //}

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

    //public void AppendData(string ChallanNo, string CompCode, string MatType)
    //{
    //    string ftp = ConfigurationManager.AppSettings["ftp"].ToString();
    //    //FTP Folder name. Leave blank if you want to upload to root folder.
    //    string ftpFolder = ConfigurationManager.AppSettings["ftpFolder"].ToString();

    //    string path = HttpContext.Current.Request.Url.AbsolutePath;
    //    string authority = HttpContext.Current.Request.Url.Authority;

    //    string url = "http://" + authority + "/ExportOrder/UpDation/EwayBillAPI/GenEwb_csv.ashx?ChallanNo=" + ChallanNo + "";
    //    url += "&Compcode=" + CompCode + "&Matype=" + MatType;

    //    // Get the object used to communicate with the server.
    //    FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftp + ftpFolder + "/Gen_EWB.csv");
    //    request.Method = WebRequestMethods.Ftp.AppendFile;

    //    // This example assumes the FTP site uses anonymous logon.
    //    request.Credentials = new NetworkCredential(ConfigurationManager.AppSettings["ftpUserName"].ToString()
    //      , ConfigurationManager.AppSettings["ftpPassword"].ToString());

    //    // Copy the contents of the file to the request stream.
    //    // StreamReader sourceStream = new StreamReader("testfile.txt");

    //    WebClient client = new WebClient();
    //    byte[] fileContents = client.DownloadData(url);

    //    //byte[] fileContents = Encoding.UTF8.GetBytes(sourceStream.ReadToEnd());
    //    //  sourceStream.Close();
    //    request.ContentLength = fileContents.Length;

    //    Stream requestStream = request.GetRequestStream();
    //    requestStream.Write(fileContents, 0, fileContents.Length);
    //    requestStream.Close();

    //    FtpWebResponse response = (FtpWebResponse)request.GetResponse();

    //    Console.WriteLine("Upload File Complete, status {0}", response.StatusDescription);

    //    response.Close();
    //}

    [WebMethod]
    public static string GenrateEwayBill(string ChallanNo, string Compcode, string Matype, string TransMode
        , string TransporterId, string TransporterName, string TransDistance, string TransDocNo, string TransDocDate, string VehicleType, string SUBSUPPLYDESC
        , string UpdateReason, string UpdateRemark, int UpdateType, string cancellationReason, string CancelledRemark, string ExtendValidReason
        , string RemDistance, string ExtendValidRemark, string Reject, string UpdateVehicleNo, string EwayBillNo, int ChallanType
        )
    {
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
                str += "  where ChallanNo = '" + ChallanNo + "' and  Compcode = '" + Compcode + "'";
            }
            else if (UpdateType == 2)
            {
                str = "update issueA Set EwayBillCancelCode =" + cancellationReason + ",EwayBillCancelRemark ='" + CancelledRemark + "'";
                str += "  where ChallanNo = '" + ChallanNo + "' and  Compcode = '" + Compcode + "'";
            }

            else if (UpdateType == 3)
            {
                str = "update issueA Set EwayExtnReasonCode =" + ExtendValidReason + ",EwayRemainingDistance =" + RemDistance + " ";
                str += " ,EwayExtnRemark ='" + ExtendValidRemark + "'";
                str += "  where ChallanNo = '" + ChallanNo + "' and  Compcode = '" + Compcode + "'";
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
                str = "update issueF Set TransMode =" + TransMode + ",TransporterId ='" + TransporterId + "',TransporterName='" + TransporterName + "',";
                str += "TransDistance='" + TransDistance + "' ,TransDocNo='" + TransDocNo + "'";
                str += " ,TransDocDate=(case when '" + TransDocDate + "'='' then NUll else '" + TransDocDate + "' end ) ";
                str += " ,Vehicle_No='" + UpdateVehicleNo + "',VehicleType='" + VehicleType + "',SUBSUPPLYDESC='" + SUBSUPPLYDESC + "'";
                ///  str += " ,WebTelEwayBillStatus=1,WebTelEwayBilldatetime=getdate()  ";
                str += " ,EwayUpdateReasonCode='" + UpdateReason + "',EwayUpdateReasonRemark='" + UpdateRemark + "'";
                str += "  where ChallanNo = '" + ChallanNo + "' and  Compcode = '" + Compcode + "'";
            }

            else if (UpdateType == 2)
            {
                str = "update issueF Set EwayBillCancelCode =" + cancellationReason + ",EwayBillCancelRemark ='" + CancelledRemark + "'";
                str += "  where ChallanNo = '" + ChallanNo + "' and  Compcode = '" + Compcode + "'";
            }

            else if (UpdateType == 3)
            {
                str = "update issueF Set EwayExtnReasonCode =" + ExtendValidReason + ",EwayRemainingDistance =" + RemDistance + " ";
                str += " ,EwayExtnRemark ='" + ExtendValidRemark + "'";
                str += "  where ChallanNo = '" + ChallanNo + "' and  Compcode = '" + Compcode + "'";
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
                str += " ,EwayUpdateReasonCode='" + UpdateReason + "',EwayUpdateReasonRemark='" + UpdateRemark + "'";
                str += "  where Ch_ord_No = '" + ChallanNo + "' and  Compcode = '" + Compcode + "'";
            }

            else if (UpdateType == 2)
            {
                str = "update Production Set EwayBillCancelCode =" + cancellationReason + ",EwayBillCancelRemark ='" + CancelledRemark + "' ";
                str += "  where ChallanNo = '" + ChallanNo + "' and  Compcode = '" + Compcode + "'";
            }

            else if (UpdateType == 3)
            {
                str = "update Production Set EwayExtnReasonCode =" + ExtendValidReason + ",EwayRemainingDistance =" + RemDistance + " ";
                str += " ,EwayExtnRemark ='" + ExtendValidRemark + "'";
                str += "  where ChallanNo = '" + ChallanNo + "' and  Compcode = '" + Compcode + "'";
            }
            //else if (UpdateType == 4)
            //{
            //    return UpdateCSV(ChallanNo, Compcode, Matype, UpdateType, EwayBillNo);
            //}
        }

     //   SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        return CallWebtel(ChallanNo, Compcode, Matype, "0", EwayBillNo, "");
        //if (ChallanType == 0)
        //{
        //    UpdateType = 0;
        //    return CallWebtel(ChallanNo, Compcode, Matype, "0", EwayBillNo, "");
        //}
        //else
        //{
        //    return GetFileName(ChallanNo, Compcode, Matype, UpdateType, EwayBillNo);
        //}

    }

    static string CallWebtel(string ChallanNo, string Compcode, string Matype, string UpdateType, string EwayBill, string FileName)
    {
        string str = "Sp_Challan_forEWayBill '" + ChallanNo + "','" + Compcode + "','" + Matype + "','" + UpdateType + "','" + EwayBill + "'";
        str = " Sp_Challan_forEWayBill_ClearTax 'P2001-83-I-W-0034','RCMAN25','F','0','' ";
        DataSet dt = new DataSet();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
        string csv = string.Empty;
     //   string mnth = "", Year = "";



        csv = DataTableToJsonObjClearTax(dt);
        return csv;

        //try
        //{
        //    using (WebClient webClient = new WebClient())
        //    {
        //        webClient.BaseAddress = "https://ewb.cleartax.in/api/";
        //        var url = "v0.1/taxable_entities/933664d4-7fb0-4104-8fca-0acc3089785c/ewaybills_v2?activity_type=GENERATE_EWB/";
        //        webClient.Headers.Add("user-agent", "Mozilla/4.0 (compatible; MSIE 6.0; Windows NT 5.2; .NET CLR 1.0.3705;)");
        //        webClient.Headers[HttpRequestHeader.ContentType] = "application/json";
        //        string data = JsonConvert.SerializeObject(csv);
        //        var response = webClient.UploadString(url, data);
                
        //    }
        //}
        //catch (Exception ex)
        //{
        //    throw ex;
        //}  

        //try
        //{         

        //    string Url = "https://ewb.cleartax.in/api/v0.1/taxable_entities/933664d4-7fb0-4104-8fca-0acc3089785c/ewaybills_v2?activity_type=GENERATE_EWB/";
        //    System.Net.WebClient client = new System.Net.WebClient();
        //    client.Headers[HttpRequestHeader.ContentType] = "application/json";
        //    // client.BaseAddress = "ENDPOINT URL";
        //    //string response = client.DownloadString(string.Format("{0}?{1}", Url, csv));

        //    client.Headers.Add("content-type", "application/json");//set your header here, you can add multiple headers
        //    string s = Encoding.ASCII.GetString(client.UploadData(Url, "POST", Encoding.Default.GetBytes(csv)));
        //}
        //catch(Exception e){

        //}
        //string userName = "/IalkRmh3z4=";
        //string passWord = "ZH4TUvIeJ3A=";

        //csv = "{ \"Push_Data_List\":" + DataTableToJsonObjClearTax(dt) + ",\"Year\": \"" + Year + "\",\"Month\": \"" + mnth
        //   + "\",\"EFUserName\": \"05AAACD8069K1ZF\",\"EFPassword\": \"abc123@@\",\"CDKey\": \"1000687\" }";
        //try
        //{
        //string Url = "http://ewayasp.webtel.in/EWayBill/v1.3/GenEWB";

        //HttpWebRequest httpWReq = (HttpWebRequest)WebRequest.Create(Url);

        //Encoding encoding = new UTF8Encoding();
        //byte[] data = encoding.GetBytes(csv);

        //httpWReq.ProtocolVersion = HttpVersion.Version11;
        //httpWReq.Method = "POST";
        //httpWReq.ContentType = "application/json"; //charset=UTF-8";  

        //string _auth = string.Format("{0}:{1}", userName, passWord);
        //string _enc = Convert.ToBase64String(Encoding.ASCII.GetBytes(_auth));
        //string _cred = string.Format("{0} {1}", "Basic", _enc);

        //httpWReq.Headers[HttpRequestHeader.Authorization] = _cred;
        //httpWReq.ContentLength = data.Length;

        //Stream stream = httpWReq.GetRequestStream();
        //stream.Write(data, 0, data.Length);
        //stream.Close();

        //HttpWebResponse response = (HttpWebResponse)httpWReq.GetResponse();
        //string s = response.ToString();
        //StreamReader reader = new StreamReader(response.GetResponseStream());
        //String jsonresponse = "";
        //String temp = null;
        //while ((temp = reader.ReadLine()) != null)
        //{
        //    jsonresponse += temp;
        //}

        ////  Dictionary<string, string> values = JsonConvert.DeserializeObject<Dictionary<string, string>>(jsonresponse);



        //var stuff = JsonConvert.DeserializeObject(jsonresponse);

        //List<EwayReturnData> products = JsonConvert.DeserializeObject<List<EwayReturnData>>(stuff.ToString());

        //string RValue = "";
        //foreach (EwayReturnData ER in products)
        //{
        //    if (ER.IsSuccess == "true")
        //    {
        //        if (Matype == "A")
        //        {
        //            str = "update issueA Set ";
        //            str += " WebTelEwayBillStatus=1,WebTelEwayBilldatetime=getdate()  ";
        //            str += "  where ChallanNo = '" + ChallanNo + "' and  Compcode = '" + Compcode + "'";
        //        }
        //        else if (Matype == "F")
        //        {
        //            str = "update issueF Set ";
        //            str += " WebTelEwayBillStatus=1,WebTelEwayBilldatetime=getdate()  ";
        //            str += "  where ChallanNo = '" + ChallanNo + "' and  Compcode = '" + Compcode + "'";
        //        }
        //        else if (Matype == "P")
        //        {
        //            str = "update Production Set ";
        //            str += " WebTelEwayBillStatus=1,WebTelEwayBilldatetime=getdate()  ";
        //            str += "  where Ch_ord_No = '" + ChallanNo + "' and  Compcode = '" + Compcode + "'";
        //        }
        //        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        //        RValue = " EwayBill No. " + ER.EWayBill + " generated";
        //    }
        //    else
        //    {
        //        RValue = ER.ErrorMessage;
        //    }
        //}


        //return "";
    }

    public class EwayReturnData
    {
        public string ErrorMessage { get; set; }
        public string GSTIN { get; set; }
        public string DocNo { get; set; }
        public string Date { get; set; }
        public string Old_EWayBill { get; set; }
        public string EWayBill { get; set; }
        public string ValidUpTo { get; set; }
        public string IsSuccess { get; set; }
        public string ErrorCode { get; set; }
        public string VehicleNo { get; set; }
        public string SupplierState { get; set; }
        public string EWBDetails { get; set; }
    }

    static string DataTableToJsonObjClearTax(DataSet ds)
    {
   
        StringBuilder JsonString = new StringBuilder();
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            JsonString.Append("{");
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                JsonString.Append("\"id\":" + "\"" + ds.Tables[0].Rows[i]["id"].ToString() + "\",");
                JsonString.Append("\"transaction_date\":" + "\"" + ds.Tables[0].Rows[i]["transaction_date"].ToString() + "\",");
                JsonString.Append("\"source\":" + "\"" + ds.Tables[0].Rows[i]["source"].ToString() + "\",");
                JsonString.Append("\"document_number\":" + "\"" + ds.Tables[0].Rows[i]["document_number"].ToString() + "\",");
                JsonString.Append("\"type\":" + "\"" + ds.Tables[0].Rows[i]["type"].ToString() + "\",");
                JsonString.Append("\"transport_mode\":" + "\"" + ds.Tables[0].Rows[i]["transport_mode"].ToString() + "\",");
                JsonString.Append("\"dispatch_from_state\":" + "\"" + ds.Tables[0].Rows[i]["dispatch_from_state"].ToString() + "\",");
                JsonString.Append("\"sub_supply\":" + "\"" + ds.Tables[0].Rows[i]["sub_supply"].ToString() + "\",");
                JsonString.Append("\"distance\":" + "\"" + ds.Tables[0].Rows[i]["distance"].ToString() + "\",");
                JsonString.Append("\"vehicle_number\":" + "\"" + ds.Tables[0].Rows[i]["vehicle_number"].ToString() + "\",");
                JsonString.Append("\"document_type\":" + "\"" + ds.Tables[0].Rows[i]["document_type"].ToString() + "\",");

                JsonString.Append("\"seller\": { ");
                JsonString.Append("\"address1\":" + "\"" + ds.Tables[0].Rows[i]["seller_address1"].ToString() + "\",");
                JsonString.Append("\"address2\":" + "\"" + ds.Tables[0].Rows[i]["seller_address2"].ToString() + "\",");
                JsonString.Append("\"city\":" + "\"" + ds.Tables[0].Rows[i]["seller_city"].ToString() + "\",");
                JsonString.Append("\"gstin\":" + "\"" + ds.Tables[0].Rows[i]["seller_gstin"].ToString() + "\",");
                JsonString.Append("\"name\":" + "\"" + ds.Tables[0].Rows[i]["seller_name"].ToString() + "\",");
                JsonString.Append("\"state\":" + "\"" + ds.Tables[0].Rows[i]["seller_state"].ToString() + "\",");
                JsonString.Append("\"zip_code\":" + "\"" + ds.Tables[0].Rows[i]["seller_zip_code"].ToString() + "\" ");
                JsonString.Append(" }, ");

                JsonString.Append("\"receiver\": { ");
                JsonString.Append("\"address1\":" + "\"" + ds.Tables[0].Rows[i]["receiver_address1"].ToString() + "\",");
                JsonString.Append("\"address2\":" + "\"" + ds.Tables[0].Rows[i]["receiver_address2"].ToString() + "\",");
                JsonString.Append("\"city\":" + "\"" + ds.Tables[0].Rows[i]["receiver_city"].ToString() + "\",");
                JsonString.Append("\"gstin\":" + "\"" + ds.Tables[0].Rows[i]["receiver_gstin"].ToString() + "\",");
                JsonString.Append("\"name\":" + "\"" + ds.Tables[0].Rows[i]["receiver_name"].ToString() + "\",");
                JsonString.Append("\"state\":" + "\"" + ds.Tables[0].Rows[i]["receiver_state"].ToString() + "\",");
                JsonString.Append("\"zip_code\":" + "\"" + ds.Tables[0].Rows[i]["receiver_zip_code"].ToString() + "\" ");
                JsonString.Append(" }, ");

                JsonString.Append("\"consignee\": { ");
                JsonString.Append("\"name\":" + "\"" + ds.Tables[0].Rows[i]["receiver_name"].ToString() + "\",");
                JsonString.Append("\"address1\":" + "\"" + ds.Tables[0].Rows[i]["receiver_address1"].ToString() + "\",");
                JsonString.Append("\"address2\":" + "\"" + ds.Tables[0].Rows[i]["receiver_address2"].ToString() + "\",");
                JsonString.Append("\"city\":" + "\"" + ds.Tables[0].Rows[i]["consignee_City"].ToString() + "\",");
                JsonString.Append("\"state\":" + "\"" + ds.Tables[0].Rows[i]["consignee_State"].ToString() + "\",");
                JsonString.Append("\"zip_code\":" + "\"" + ds.Tables[0].Rows[i]["consignee_zip_code"].ToString() + "\" ");
                JsonString.Append("\"gstin\":" + "\"" + ds.Tables[0].Rows[i]["receiver_gstin"].ToString() + "\",");
                JsonString.Append(" }, ");

                JsonString.Append("\"line_items\": { ");
                for (int j = 0; j < ds.Tables[1].Rows.Count; j++)
                {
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
                }
                JsonString.Append(" } ");
            }
            JsonString.Append("}");

            return JsonString.ToString();
        }
        else
        {
            return null;
        }
    }

    static string DataTableToJsonObj(DataTable dt)
    {
        DataSet ds = new DataSet();
        ds.Merge(dt);
        StringBuilder JsonString = new StringBuilder();
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            JsonString.Append("[");
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                JsonString.Append("{");
                for (int j = 0; j < ds.Tables[0].Columns.Count; j++)
                {
                    if (j < ds.Tables[0].Columns.Count - 1)
                    {
                        JsonString.Append("\"" + ds.Tables[0].Columns[j].ColumnName.ToString() + "\":" + "\"" + ds.Tables[0].Rows[i][j].ToString() + "\",");
                    }
                    else if (j == ds.Tables[0].Columns.Count - 1)
                    {
                        JsonString.Append("\"" + ds.Tables[0].Columns[j].ColumnName.ToString() + "\":" + "\"" + ds.Tables[0].Rows[i][j].ToString() + "\"");
                    }
                }
                if (i == ds.Tables[0].Rows.Count - 1)
                {
                    JsonString.Append("}");
                }
                else
                {
                    JsonString.Append("},");
                }
            }
            JsonString.Append("]");
            return JsonString.ToString();
        }
        else
        {
            return null;
        }
    }

    static string geturl(string AType)
    {
        if (AType == "Generate")
            return "http://ewayasp.webtel.in/EWayBill/v1.3/GenEWB";
        else if (AType == "UpdateVehicle")
            return "http://ewayasp.webtel.in/EWayBill/v1.3/UpdateVehicle";
        else if (AType == "Cancel E-WAY BILL")
            return "http://ewayasp.webtel.in/EWayBill/v1.3/CancelEWB";
        else if (AType == "Reject E-WAY BILL")
            return "http://ewayasp.webtel.in/EWayBill/v1.3/RejectEWB";
        else if (AType == "Generate Consolidated E-Way Bill")
            return "http://ewayasp.webtel.in/EWayBill/v1.3/GenConsolidatedEWB";
        else if (AType == "GET E-WAY BILL DETAIL")
            return "http://ewayasp.webtel.in/EWayBill/v1.3/GetEWB";
        else if (AType == "Get Consolidated E-WAY BILL")
            return "http://ewayasp.webtel.in/EWayBill/v1.3/GetConsolidatedEWB";
        else if (AType == "Update Transporter Id")
            return "http://ewayasp.webtel.in/EWayBill/v1.3/UpdateTransporter";
        else if (AType == "Extend Validity")
            return "http://ewayasp.webtel.in/EWayBill/v1.3/ExtendValidity";
        else if (AType == "Regenerate Consolidated EWB")
            return "http://ewayasp.webtel.in/EWayBill/v1.3/ReGenConsolidatedEWB";
        else if (AType == "GET E-WAY BILL FOR TRANSPORTER")
            return "http://ewayasp.webtel.in/EWayBill/v1.3/GetEWBForTransporter";
        else if (AType == "GET E-WAY BILL BY GSTIN AND DATE")
            return "http://ewayasp.webtel.in/EWayBill/v1.3/GetEWBbyGSTINandDate";
        else if (AType == "GET E-WAY BILLS GENERATED BY OTHER PARTY")
            return "http://ewayasp.webtel.in/EWayBill/v1.3/GetEWBOtherParty";
        else if (AType == "GET DISTANCE")
            return "http://ewayasp.webtel.in/EWayBill/v1.3/GetDistance";
        else if (AType == "Initiate Multiple Vehicle Movement")
            return "http://ewayasp.webtel.in/EWayBill/v1.3/MultiVehInt";
        else if (AType == "Add Vehicle Detail In Multiple Vehicle Movement")
            return "http://ewayasp.webtel.in/EWayBill/v1.3/MultiVehAdd";
        else if (AType == "Change Vehicle Detail In Multiple Vehicle Movement")
            return "http://ewayasp.webtel.in/EWayBill/v1.3/MultiVehUpd";
        else
            return "";

    }

}