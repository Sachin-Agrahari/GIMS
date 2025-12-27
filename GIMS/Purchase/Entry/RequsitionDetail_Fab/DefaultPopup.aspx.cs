using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Purchase_Entry_RequsitionDetail_Fab_DefaultPopup : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    [WebMethod]
    public static List<Dictionary<string, object>> BindGrid(string compcode, string UID, string Buyer, string Style, string Process, string Key_Number, string FabID,
    string PrintID, string ColorID, string QualityID)
    {

        string str = "sp_SelectRequsitionDetail_Fab_Popup '" + Buyer + "','" + Style + "','" + compcode + "','" + Process + "','" + Key_Number + "','" + FabID + "','" + PrintID + "','" + ColorID + "','" + QualityID + "'";


        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();

        Dictionary<string, object> row;

        foreach (DataRow Dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn Cols in dt.Columns)
            {
                row.Add(Cols.ColumnName, Dr[Cols]);
            }

            rows.Add(row);
        }

        return rows;

    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static GridMaindata[] BindFabric()
    {

        List<GridMaindata> details = new List<GridMaindata>();
        DataTable dt = new DataTable();
        string str = "SELECT ID DataId,Fabric DataValue From Fabric Order By Fabric";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            GridMaindata VendorDet = new GridMaindata();
            VendorDet.DataId = dtrow["DataId"].ToString();
            VendorDet.DataValue = dtrow["DataValue"].ToString();
            details.Add(VendorDet);
        }

        return details.ToArray();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static GridMaindata[] BindPrint()
    {

        List<GridMaindata> details = new List<GridMaindata>();
        DataTable dt = new DataTable();
        string str = "Select Id DataId,[Print] DataValue from [Print] where ISNULL(Active,0)=1";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            GridMaindata VendorDet = new GridMaindata();
            VendorDet.DataId = dtrow["DataId"].ToString();
            VendorDet.DataValue = dtrow["DataValue"].ToString();
            details.Add(VendorDet);
        }

        return details.ToArray();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static GridMaindata[] BindQuality(string Fabric)
    {

        List<GridMaindata> details = new List<GridMaindata>();
        DataTable dt = new DataTable();
        string str = "Select Id DataId,QUALITY DataValue from QUALITY where Fabric='" + Fabric + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            GridMaindata VendorDet = new GridMaindata();
            VendorDet.DataId = dtrow["DataId"].ToString();
            VendorDet.DataValue = dtrow["DataValue"].ToString();
            details.Add(VendorDet);
        }

        return details.ToArray();
    }
    [WebMethod]
    public static string SaveRecord(string Key_Numbers, string ItemNames, string Colors, string Prints, string Quality, string Consumptions, string PrintReq, string ColorReq, string ReqNos)
    {

        Key_Numbers = Key_Numbers.TrimEnd(',');
        ItemNames = ItemNames.TrimEnd(',');
        Colors = Colors.TrimEnd(',');
        Prints = Prints.TrimEnd(',');
        Quality = Quality.TrimEnd(',');
        Consumptions = Consumptions.TrimEnd(',');
        PrintReq = PrintReq.TrimEnd(',');
        ColorReq = ColorReq.TrimEnd(',');
        ReqNos = ReqNos.TrimEnd(',');


        int ret = 0;
        string str = "sp_UpdateFabReq '" + Key_Numbers + "','" + ItemNames + "','" + Colors + "','" + Prints + "','" + Quality + "','" + Consumptions + "','" + PrintReq + "','" + ColorReq + "','" + ReqNos + "'";

        ret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);


        //foreach (GridMaindata Mainrow in GridMaindata.ToList())
        //{
        //    string str = "Update po_fab set Shrinkage='" + Mainrow.Shrinkage + "',Shrink_remarks='" + Mainrow.Shrink_remarks + "' where po_no='" + Mainrow.PO_nO + "'";
        //    str += " and CompCode='" + Mainrow.CompCode + "'";

        //    int ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);


        //}


        return ret.ToString();
    }
    public class GridMaindata
    {
        public string PO_nO { get; set; }
        public string CompCode { get; set; }
        public string Key_Number { get; set; }
        public string Po_Date { get; set; }
        public string processwf { get; set; }
        public string process { get; set; }
        public string Punitid { get; set; }
        public string StyleID { get; set; }
        public string BuyerID { get; set; }
        public string QualityID { get; set; }
        public string ColorID { get; set; }
        public string PrintID { get; set; }
        public string ItemID { get; set; }
        public string Remark2 { get; set; }
        public string remarks { get; set; }
        public string ItemRemark { get; set; }
        public string PORemarks { get; set; }
        public string ItemWiseComment { get; set; }
        public string RevSup_EndDate { get; set; }
        public string RevStartDt { get; set; }
        public string ClosePO { get; set; }
        public string RateCheck { get; set; }
        public string Rate { get; set; }
        public string LockFOCRate { get; set; }
        public string Balance_Qty { get; set; }
        public string Shrinkage { get; set; }
        public string Shrink_remarks { get; set; }
        public string DataId { get; set; }
        public string DataValue { get; set; }


    }
}