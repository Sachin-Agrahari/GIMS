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

public class GenEwb_csv : IHttpHandler
{

    public void ProcessRequest(HttpContext context)
    {

        //context.Response.ContentType = "text/plain";
        //context.Response.Write("Hello World");
        var ChallanNo = context.Request.QueryString["ChallanNo"].ToString();
        var Compcode = context.Request.QueryString["Compcode"].ToString();
        var Matype = context.Request.QueryString["Matype"].ToString();
        var UpdateType = context.Request.QueryString["UpdateType"].ToString();
        var EwayBill = context.Request.QueryString["EwayBillNo"].ToString();
        var FileName = context.Request.QueryString["FileName"].ToString();

        string str = "Sp_Challan_forEWayBill '" + ChallanNo + "','" + Compcode + "','" + Matype + "','" + UpdateType + "','" + EwayBill + "'";

       // str = " Sp_Challan_forEWayBill 'GI48JP1920000055','GG198','P','0',''";
        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

        string csv = string.Empty;

        csv = "{ \"Push_Data_List\":" + DataTableToJsonObj(dt) + ",\"Year\": \"2018\",\"Month\": \"10\",\"EFUserName\": \"05AAACD8069K1ZF\",\"EFPassword\": \"abc123@@\",\"CDKey\": \"1000687\" }";

        string userName = "/IalkRmh3z4=";
        string passWord = "ZH4TUvIeJ3A=";
        //try
        //{
        string Url = "http://ewayasp.webtel.in/EWayBill/v1.3/GenEWB";

        HttpWebRequest httpWReq = (HttpWebRequest)WebRequest.Create(Url);

        Encoding encoding = new UTF8Encoding();
        // string postData = "{\"data\":{\"number\":\"" + arrMobile + "\",\"text\":\"" + sms + "\"},\"port\":\"" + arrPort + "\"}}";  
        //string postData = "{\r\n\"Push_Data_List\": [\r\n{\r\n\"GSTIN\": \"05AAACD8069K1ZF\",\r\n\"Year\": 2018,\r\n\"Month\": 4,\r\n\"SupplyType\": \"O\",\r\n\"SubType\": \"1\",\r\n\"DocType\": \"INV\",\r\n\"DocNo\": \"340113\",\r\n\"DocDate\": \"20181008\",\r\n\"SupGSTIN\": \"05AAACD8069K1ZF\",\r\n\"SupName\": \"WEBTEL\",\r\n\"SupAdd1\": \"110-114 RATAN JYOTI\",\r\n\"SupAdd2\": \"BUILDING\",\r\n\"SupCity\": \"DELHI\",\r\n\"SupState\": \"05\",\r\n\"SupPincode\": \"262542\",\r\n\"RecGSTIN\": \"05AAACD5767E1ZT\",\r\n\"RecName\": \"AMIT\",\r\n\"RecAdd1\": \"110-114 RATAN JYOTI\",\r\n\"RecAdd2\": \"\",\r\n\"Reccity\": \"Amritsar\",\r\n\"RecState\": \"05\",\r\n\"Recpincode\": \"263640\",\r\n\"TransMode\": \"1\",\r\n\"TransporterId\": \"05AAACN1283H1ZQ\",\r\n\"TransporterName\": \"\",\r\n\"TransDistance\": \"200\",\r\n\"TransDocNo\": \"444468\",\r\n\"TransDocDate\": \"20181008\",\r\n\"VehicleType\": \"R\",\r\n\"VehicleNo\": \"\",\r\n\"ProductName\": \"Paint\",\r\n\"ProductDesc\": \"Paint\",\r\n\"HSNCode\": \"8538\",\r\n\"Quantity\": 100,\r\n\"QtyUnit\": \"NOS\",\r\n\"TaxableValue\":10000,\r\n\"TotalValue\": 0,\r\n\"SGSTRate\": 6,\r\n\"SGSTValue\": 600,\r\n\"CGSTRate\": 6,\r\n\"CGSTValue\": 600,\r\n\"IGSTRate\": 0,\r\n\"IGSTValue\": 0,\r\n\"CessRate\": 0,\r\n\"CessValue\": 0,\r\n\"EWBUserName\": \"05AAACD8069K1ZF\",\r\n\"EWBPassword\": \"abc123@@\",\r\n\"CessNonAdvol\":4006,\r\n\"SubSupplyDesc\": \"TestDescription\",\r\n\"ShipFromStateCode\": \"05\",\r\n\"ShipToStateCode\": \"05\",\r\n\"TotalInvoiceValue\": \"0\",\r\n\"CessNonAdvolValue\": 100,\r\n\"OtherValue\": 100,\r\n\"dispatchFromGSTIN \": \"05AAACD8069K1ZF\",\r\n\"dispatchFromTradeName\": \"WEBTEL\",\r\n\"ShipToGSTIN\": \"05AAACD5767E1ZT\",\r\n\"ShipToTradeName\": \"xyz limited\",\r\n\"IsBillFromShipFromSame\":\"1\",\r\n\"IsBillToShipToSame\":\"1\" ,\r\n\"IsGSTINSEZ\":0\r\n},\r\n{\r\n\"GSTIN\": \"05AAACD8069K1ZF\",\r\n\"Year\": 2018,\r\n\"Month\": 4,\r\n\"SupplyType\": \"O\",\r\n\"SubType\": \"1\",\r\n\"DocType\": \"INV\",\r\n\"DocNo\": \"340113\",\r\n\"DocDate\": \"20181008\",\r\n\"SupGSTIN\": \"05AAACD8069K1ZF\",\r\n\"SupName\": \"WEBTEL\",\r\n\"SupAdd1\": \"110-114 RATAN JYOTI\",\r\n\"SupAdd2\": \"BUILDING\",\r\n\"SupCity\": \"DELHI\",\r\n\"SupState\": \"05\",\r\n\"SupPincode\": \"262542\",\r\n\"RecGSTIN\": \"05AAACD5767E1ZT\",\r\n\"RecName\": \"AMIT\",\r\n\"RecAdd1\": \"110-114 RATAN JYOTI\",\r\n\"RecAdd2\": \"\",\r\n\"Reccity\": \"Amritsar\",\r\n\"RecState\": \"05\",\r\n\"Recpincode\": \"263640\",\r\n\"TransMode\": \"1\",\r\n\"TransporterId\": \"05AAACN1283H1ZQ\",\r\n\"TransporterName\": \"\",\r\n\"TransDistance\": \"200\",\r\n\"TransDocNo\": \"444468\",\r\n\"TransDocDate\": \"20181008\",\r\n\"VehicleType\": \"R\",\r\n\"VehicleNo\": \"\",\r\n\"ProductName\": \"Paint\",\r\n\"ProductDesc\": \"Paint\",\r\n\"HSNCode\": \"8538\",\r\n\"Quantity\": 100,\r\n\"QtyUnit\": \"NOS\",\r\n\"TaxableValue\":10000,\r\n\"TotalValue\": 0,\r\n\"SGSTRate\": 6,\r\n\"SGSTValue\": 600,\r\n\"CGSTRate\": 6,\r\n\"CGSTValue\": 600,\r\n\"IGSTRate\": 0,\r\n\"IGSTValue\": 0,\r\n\"CessRate\": 0,\r\n\"CessValue\": 0,\r\n\"EWBUserName\": \"05AAACD8069K1ZF\",\r\n\"EWBPassword\": \"abc123@@\",\r\n\"CessNonAdvol\":4006,\r\n\"SubSupplyDesc\": \"TestDescription\",\r\n\"ShipFromStateCode\": \"05\",\r\n\"ShipToStateCode\": \"05\",\r\n\"TotalInvoiceValue\": \"0\",\r\n\"CessNonAdvolValue\": 100,\r\n\"OtherValue\": 100,\r\n\"dispatchFromGSTIN \": \"05AAACD8069K1ZF\",\r\n\"dispatchFromTradeName\": \"WEBTEL\",\r\n\"ShipToGSTIN\": \"05AAACD5767E1ZT\",\r\n\"ShipToTradeName\": \"xyz limited\",\r\n\"IsBillFromShipFromSame\":\"1\",\r\n\"IsBillToShipToSame\":\"1\",\r\n\"IsGSTINSEZ\":0\r\n}\r\n],\r\n\"Year\": 2018,\r\n\"Month\": 10,\r\n\"EFUserName\": \"05AAACD8069K1ZF\",\r\n\"EFPassword\": \"abc123@@\",\r\n\"CDKey\": \"1000687\"\r\n}\r\n}";
        byte[] data = encoding.GetBytes(csv);

        httpWReq.ProtocolVersion = HttpVersion.Version11;
        httpWReq.Method = "POST";
        httpWReq.ContentType = "application/json"; //charset=UTF-8";  
  
        string _auth = string.Format("{0}:{1}", userName, passWord);
        string _enc = Convert.ToBase64String(Encoding.ASCII.GetBytes(_auth));
        string _cred = string.Format("{0} {1}", "Basic", _enc);
    

        httpWReq.Headers[HttpRequestHeader.Authorization] = _cred;
        httpWReq.ContentLength = data.Length;


        Stream stream = httpWReq.GetRequestStream();
        stream.Write(data, 0, data.Length);
        stream.Close();

        HttpWebResponse response = (HttpWebResponse)httpWReq.GetResponse();
        string s = response.ToString();
        StreamReader reader = new StreamReader(response.GetResponseStream());
        String jsonresponse = "";
        String temp = null;
        while ((temp = reader.ReadLine()) != null)
        {
            jsonresponse += temp;
        }
        
        
        //foreach (DataColumn column in dt.Columns)
        //{
        //    //Add the Header row for CSV file.
        //    csv += column.ColumnName + ',';
        //}

        ////Add new line.
        //csv += "\r\n";
        //foreach (DataRow row in dt.Rows)
        //{
        //    csv += "GSTIN:" + row["GST_NO"].ToString()+",";
        //    csv += "Year:" + row["GST_NO"].ToString() + ",";
        //    csv += "Month:" + row["GST_NO"].ToString() + ",";
        //    csv += "SupplyType:" + row["GST_NO"].ToString() + ",";
        //    csv += "SubType:" + row["GST_NO"].ToString() + ",";
        //    csv += "DocType:" + row["GST_NO"].ToString() + ",";
        //    csv += "DocNo:" + row["GST_NO"].ToString() + ",";
        //    csv += "DocDate:" + row["GST_NO"].ToString() + ",";
        //    csv += "SupGSTIN:" + row["GST_NO"].ToString() + ",";
        //    csv += "SupName:" + row["GST_NO"].ToString() + ",";
        //    csv += "SupAdd1:" + row["GST_NO"].ToString() + ",";
        //    csv += "SupAdd2:" + row["GST_NO"].ToString() + ",";
        //    csv += "SupCity:" + row["GST_NO"].ToString() + ",";
        //    csv += "SupState:" + row["GST_NO"].ToString() + ",";
        //    csv += "SupPincode:" + row["GST_NO"].ToString() + ",";
        //    csv += "RecGSTIN:" + row["GST_NO"].ToString() + ",";
        //    csv += "RecName:" + row["GST_NO"].ToString() + ",";
        //    csv += "RecAdd1:" + row["GST_NO"].ToString() + ",";
        //    csv += "RecAdd2:" + row["GST_NO"].ToString() + ",";
        //    csv += "Reccity:" + row["GST_NO"].ToString() + ",";
        //    csv += "RecGSTIN:" + row["GST_NO"].ToString() + ",";
        //    csv += "RecGSTIN:" + row["GST_NO"].ToString() + ",";
        //    csv += "RecGSTIN:" + row["GST_NO"].ToString() + ",";
        //    csv += "RecGSTIN:" + row["GST_NO"].ToString() + ",";
        //    csv += "RecGSTIN:" + row["GST_NO"].ToString() + ",";
        //    csv += "RecGSTIN:" + row["GST_NO"].ToString() + ",";

        //    foreach (DataColumn column in dt.Columns)
        //    {
        //        //Add the Data rows.
        //        csv += row[column.ColumnName].ToString().Replace(",", " ") + ',';
        //    }

        //    //Add new line.
        //    csv += "\r\n";
        //}

        //StringBuilder csv = new StringBuilder();
        //string[] columnNames = dt.Columns.Cast<DataColumn>().
        //                          Select(column => column.ColumnName).
        //                          ToArray();
        //csv.AppendLine(string.Join(",", columnNames));

        ////csv.AppendLine("\r\n");

        //foreach (DataRow row in dt.Rows)
        //{
        //    string[] fields = row.ItemArray.Select(field => field.ToString()).
        //                                    ToArray();

        //    csv.AppendLine(string.Join(",", fields.Replace(",", " ")));
        //    // csv.AppendLine("\r\n");
        //}


        //context.Response.Clear();
        //context.Response.Buffer = true;
        //context.Response.AddHeader("content-disposition", "attachment;filename=" + FileName + ".csv");
        //context.Response.Charset = "";
        //context.Response.ContentType = "application/text";
        //context.Response.Output.Write(csv.ToString());
        //context.Response.Flush();
        //context.Response.End();

    }

    public string DataTableToJsonObj(DataTable dt)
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

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }

}