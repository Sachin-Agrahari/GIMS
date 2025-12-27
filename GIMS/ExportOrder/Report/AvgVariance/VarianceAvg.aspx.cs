using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Report_AvgVariance_VarianceAvg : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommanClass[] BindBuyer(string BindType)
    {
        List<CommanClass> details = new List<CommanClass>();
        DataTable dt = new DataTable();
        string ReportType = "";

        string str = "";
        if (BindType != "")
            str = " Select NAME DataValue,Id DataId from PTY_MT where NAME Like '" + ReportType + "%' and [TYPE]= 'Buyer' Order by NAME ";
        else
        {
            str = "   Select NAME DataValue,Id DataId from PTY_MT where ";
            str += "  [TYPE]= 'Buyer' Order by NAME ";
        }

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CommanClass DropDownDet = new CommanClass();
            DropDownDet.DataID = dtrow["DataId"].ToString();
            DropDownDet.DataValue = dtrow["DataValue"].ToString();
            details.Add(DropDownDet);
        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommanClass[] BindStyle(int Buyer)
    {
        List<CommanClass> details = new List<CommanClass>();
        DataTable dt = new DataTable();
        string str = "Select StyleID DataId,Styleno DataValue from VW_FR_SubStyle  where BuyerID =" + Buyer + "  Order BY 2";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CommanClass DropDownDet = new CommanClass();
            DropDownDet.DataID = dtrow["DataId"].ToString();
            DropDownDet.DataValue = dtrow["DataValue"].ToString();
            details.Add(DropDownDet);
        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommanClass[] BindFabric(string FDate, string TDate, string Buyer, string StyleID, string KeyNo)
    {
        List<CommanClass> details = new List<CommanClass>();
        DataTable dt = new DataTable();
        string str = "Select Fabric DataValue,fab_ID DataId from ol_StyleFinalAvg F Left Join EXPORT_ORDER EO on F.Key_Number = EO.KEY_NUMBER ";
        str += " where EO.Final_Ship_Date Between '" + FDate + "' and '" + TDate + "' ";
        if (Buyer != "0" && Buyer != "")
            str += " and EO.BUYER_NAME = " + Buyer + "";

        if (StyleID != "0" && StyleID != "")
            str += " and F.StyleID = " + StyleID + "";

        if (KeyNo != "0" && KeyNo != "")
            str += " and F.Key_Number = '" + KeyNo + "' ";

        str += "Group by Fabric,fab_ID Order by 1";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CommanClass DropDownDet = new CommanClass();
            DropDownDet.DataID = dtrow["DataId"].ToString();
            DropDownDet.DataValue = dtrow["DataValue"].ToString();
            details.Add(DropDownDet);
        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommanClass[] BindQuality(string FDate, string TDate, string Buyer, string StyleID, string KeyNo, string Fabric)
    {
        List<CommanClass> details = new List<CommanClass>();
        DataTable dt = new DataTable();
        string str = "Select Quality DataValue,Qul_ID DataId from ol_StyleFinalAvg F Left Join EXPORT_ORDER EO on F.Key_Number = EO.KEY_NUMBER ";
        str += " where EO.Final_Ship_Date Between '" + FDate + "' and '" + TDate + "' ";
        if (Buyer != "0" && Buyer != "")
            str += " and EO.BUYER_NAME = " + Buyer + "";

        if (StyleID != "0" && StyleID != "")
            str += " and F.StyleID = " + StyleID + "";

        if (KeyNo != "0" && KeyNo != "")
            str += " and F.Key_Number = '" + KeyNo + "' ";

        if (Fabric != "0" && Fabric != "")
            str += " and F.Fab_ID = '" + Fabric + "' ";

        str += "Group by Quality,Qul_ID Order by 1";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CommanClass DropDownDet = new CommanClass();
            DropDownDet.DataID = dtrow["DataId"].ToString();
            DropDownDet.DataValue = dtrow["DataValue"].ToString();
            details.Add(DropDownDet);
        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommanClass[] BindPrint(string FDate, string TDate, string Buyer, string StyleID, string KeyNo, string Fabric)
    {
        List<CommanClass> details = new List<CommanClass>();
        DataTable dt = new DataTable();
        string str = "Select print DataValue,Prn_ID DataId from ol_StyleFinalAvg F Left Join EXPORT_ORDER EO on F.Key_Number = EO.KEY_NUMBER ";
        str += " where EO.Final_Ship_Date Between '" + FDate + "' and '" + TDate + "' ";
        if (Buyer != "0" && Buyer != "")
            str += " and EO.BUYER_NAME = " + Buyer + "";

        if (StyleID != "0" && StyleID != "")
            str += " and F.StyleID = " + StyleID + "";

        if (KeyNo != "0" && KeyNo != "")
            str += " and F.Key_Number = '" + KeyNo + "' ";

        if (Fabric != "0" && Fabric != "")
            str += " and F.Fab_ID = '" + Fabric + "' ";

        str += "Group by print,Prn_ID Order by 1";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CommanClass DropDownDet = new CommanClass();
            DropDownDet.DataID = dtrow["DataId"].ToString();
            DropDownDet.DataValue = dtrow["DataValue"].ToString();
            details.Add(DropDownDet);
        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommanClass[] BindColour(string FDate, string TDate, string Buyer, string StyleID, string KeyNo,string Fabric)
    {
        List<CommanClass> details = new List<CommanClass>();
        DataTable dt = new DataTable();
        string str = "Select Colour DataValue,Clr_ID DataId from ol_StyleFinalAvg F Left Join EXPORT_ORDER EO on F.Key_Number = EO.KEY_NUMBER ";
        str += " where EO.Final_Ship_Date Between '" + FDate + "' and '" + TDate + "' ";
        if (Buyer != "0" && Buyer != "")
            str += " and EO.BUYER_NAME = " + Buyer + "";

        if (StyleID != "0" && StyleID != "")
            str += " and F.StyleID = " + StyleID + "";

        if (KeyNo != "0" && KeyNo != "")
            str += " and F.Key_Number = '" + KeyNo + "' ";

        if (Fabric != "0" && Fabric != "")
            str += " and F.Fab_ID = '" + Fabric + "' ";

        str += "Group by Colour,Clr_ID Order by 1";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CommanClass DropDownDet = new CommanClass();
            DropDownDet.DataID = dtrow["DataId"].ToString();
            DropDownDet.DataValue = dtrow["DataValue"].ToString();
            details.Add(DropDownDet);
        }
        return details.ToArray();
    }

    public class CommanClass
    {
        public string DataID { get; set; }
        public string DataValue { get; set; }

    }

}