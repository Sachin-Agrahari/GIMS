using DataAccess;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class RequestForms_ChangeWidthRequest : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //  var CompCode = Request.QueryString["CompCode"].ToString();
        var KeyNumber = Request.QueryString["KeyNumber"].ToString();
        var UserName = Session["UID"].ToString();
        // var StyleID = Request.QueryString["StyleID"].ToString();
        var StyleNo = "";
        var BuyerID = "0";

        string str = " select * from Export_Order where KEY_NUMBER = '" + KeyNumber + "' ";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow row in dt.Rows)
        {
            BuyerID = row["BUYER_NAME"].ToString();
        }

        //string str = "Select StyleNo,Buyer from Style O where O.Id = " + StyleID;
        //DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        //foreach (DataRow row in dt.Rows)
        //{
        //    StyleNo = row["StyleNo"].ToString();
        //    BuyerID = row["Buyer"].ToString();
        //}

        //var ToStyleID = "0";
        //var TaskID = "0";
        //var PDMerchant = "";

        //string str = " select EOD.KEY_NUMBER,EOD.STYLE,isnull(T.id,0) TaskID ,isnull(T.ToStyle,EOD.STYLE) ToStyle ,Merch.[User] PDMerchant from Export_Order EO ";
        //str += " 	Left join Export_Order_Detail EOD on EOD.KEY_NUMBER = Eo.KEY_NUMBER ";
        //str += " 	Left join USER_RIGHT Merch on Merch.id = Eo.MERCHANDISER ";
        //str += " 	Left Join ol_PendingTask  T on T.FromKeynumber =   Eo.KEY_NUMBER and  T.FromStyle = EOD.STYLE and isnull(T.Status,0) = 0";
        //str += " where Eo.KEY_NUMBER = '" + KeyNumber + "'  ";
        //str += " Group by EOD.KEY_NUMBER,EOD.STYLE,T.id,isnull(T.ToStyle,EOD.STYLE),Merch.[User]  ";
        //DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        //foreach (DataRow row in dt.Rows)
        //{
        //    ToStyleID = row["ToStyle"].ToString();
        //    TaskID = row["TaskID"].ToString();
        //    PDMerchant = row["PDMerchant"].ToString();
        //}

        //ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallMethod('" + KeyNumber + "','" + StyleNo 
        //    + "'," + BuyerID + "," + ToStyleID + "," + TaskID + "," + PDMerchant + ");", true);

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallMethod('" + KeyNumber + "','" + UserName + "'," + BuyerID + ");", true);

    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] GetDataStyle(string KeyNumber, string StyleID)
    {
        List<CCommon> details = new List<CCommon>();

        string str = " select EOD.KEY_NUMBER,EOD.STYLE,isnull(T.id,0) TaskID ,isnull(T.ToStyle,EOD.STYLE) ToStyle ,Merch.[User] PDMerchant from Export_Order EO ";
        str += " 	Left join Export_Order_Detail EOD on EOD.KEY_NUMBER = Eo.KEY_NUMBER ";
        str += " 	Left join USER_RIGHT Merch on Merch.id = Eo.MERCHANDISER ";
        str += " 	Left Join ol_PendingTask  T on T.FromKeynumber =   Eo.KEY_NUMBER and  T.FromStyle = EOD.STYLE and isnull(T.Status,0) = 0";
        str += " where Eo.KEY_NUMBER = '" + KeyNumber + "'  and  Eod.Style = " + StyleID + "  ";
        str += " Group by EOD.KEY_NUMBER,EOD.STYLE,T.id,isnull(T.ToStyle,EOD.STYLE),Merch.[User]  ";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow row in dt.Rows)
        {
            CCommon Common = new CCommon();
            Common.STYLE = row["STYLE"].ToString();
            Common.TaskID = row["TaskID"].ToString();
            Common.PDMerchant = row["PDMerchant"].ToString();
            details.Add(Common);
        }
        return details.ToArray();

    }


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindActStyle(string KeyNumber)
    {
        List<CCommon> details = new List<CCommon>();

        string str = "  select S.STYLENO,S.id ";
        str += " from Export_Order EO ";
        str += " 	Left join Export_Order_Detail EOD on EOD.KEY_NUMBER = Eo.KEY_NUMBER ";
        str += " 	Left join Style S on S.id =EOD.STYLE ";
        str += " where Eo.KEY_NUMBER =  '" + KeyNumber + "'";
        str += " Group by  S.STYLENO,S.id ";

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon Common = new CCommon();
            Common.DataID = dtrow["id"].ToString();
            Common.DataValue = dtrow["STYLENO"].ToString();

            details.Add(Common);
        }

        return details.ToArray();
    }

    public class CCommon
    {
        public string DataID { get; set; }
        public string DataValue { get; set; }

        public string TaskID { get; set; }
        public string STYLE { get; set; }
        public string PDMerchant { get; set; }
    }

    #region Bind:Bind Edit Requisition
    [WebMethod]
    public static List<Dictionary<string, object>> BindRequisition(string Compcode, string UserId, string ReqNo, string Bind, string MatType, string StyleNo)
    {
        DataTable dt = new DataTable();
        string str = "OL_SPBindSearchRequisition '" + UserId + "','" + ReqNo.Trim() + "','" + Compcode + "','" + MatType + "','" + Bind + "','" + StyleNo + "'";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;

        int CheckFabric_Content = 0;
        string CurrItem = "";
        string CheckItem = "";
        int j = 0;
        float TotalRequired = 0;
        float TotalAlready = 0;
        float TotalBalQty = 0;
        int Arrindex = 0;
        float TotalCurrQty = 0;

        string MainRoundFactor = "";
        string GroupUniqueId = "";
        string STYLENO = "";
        string Item = "";
        int DECIMALS = 0;
        string Fabric_Content = "";
        string purchase_type = "";
        string PORaised = "";

        foreach (DataRow dr in dt.Rows)
        {
            if (Bind == "1")
            {
                MainRoundFactor = dr["Round_Factor"].ToString();
                GroupUniqueId = dr["GroupUniqueId"].ToString();
                STYLENO = dr["STYLENO"].ToString();
                Item = dr["Item"].ToString();
                DECIMALS = int.Parse(dr["DECIMALS"].ToString());
                Fabric_Content = "";// dr["Fabric_Content"].ToString();
                purchase_type = dr["purchase_type"].ToString();
                PORaised = dr["PORaised"].ToString();

                string NewUniqueName = STYLENO + Item;

                if (Fabric_Content == "Y")
                {
                    CheckFabric_Content = 1;
                }
                else if (CheckFabric_Content != 1)
                {
                    CheckFabric_Content = 0;
                }
                CurrItem = NewUniqueName;


                if (j != 0 && CheckItem != CurrItem)
                {
                    row = new Dictionary<string, object>();
                    foreach (DataColumn col in dt.Columns)
                    {
                        if (col.ColumnName == "cutting_avg")
                            row.Add(col.ColumnName, "<b>Total</b>");
                        else if (col.ColumnName == "GroupUniqueId")
                            row.Add(col.ColumnName, "Group$" + CheckItem);
                        else if (col.ColumnName == "Require_Qty")
                            row.Add(col.ColumnName, Math.Round(TotalRequired, DECIMALS));
                        else if (col.ColumnName == "Alreadymade")
                            row.Add(col.ColumnName, Math.Round(TotalAlready, DECIMALS));
                        else if (col.ColumnName == "BalQty")
                            row.Add(col.ColumnName, Math.Round(TotalBalQty, DECIMALS));
                        else if (col.ColumnName == "BalQtyWithExtra")
                            row.Add(col.ColumnName, Math.Round(TotalBalQty, DECIMALS));

                        else if (col.ColumnName == "Round_Factor")
                            row.Add(col.ColumnName, MainRoundFactor);
                        else if (col.ColumnName == "PORaised")
                            row.Add(col.ColumnName, PORaised);
                        else if (col.ColumnName == "Require_QtyWithExtra")
                            row.Add(col.ColumnName, Math.Round(TotalRequired, DECIMALS));
                        else if (col.ColumnName == "DECIMALS")
                            row.Add(col.ColumnName, DECIMALS);
                        else if (col.ColumnName == "CurrQty")
                            row.Add(col.ColumnName, Math.Round(TotalCurrQty, DECIMALS));

                        else if (col.DataType == typeof(string))
                            row.Add(col.ColumnName, "");
                        else if (col.DataType == typeof(int))
                            row.Add(col.ColumnName, 0);

                    }
                    rows.Add(row);

                    TotalAlready = 0;
                    TotalBalQty = 0;
                    TotalRequired = 0;
                    Arrindex += 1;
                }

                CheckItem = CurrItem;

                TotalRequired += float.Parse(dr["Require_Qty"].ToString());
                TotalAlready += float.Parse(dr["Alreadymade"].ToString());
                TotalBalQty += float.Parse(dr["BalQty"].ToString());
                TotalCurrQty = float.Parse(dr["CurrQty"].ToString());
            }



            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                row.Add(col.ColumnName, dr[col]);
            }
            rows.Add(row);
            Arrindex += 1;
            j += 1;
        }
        if (Bind == "1" && Arrindex > 0)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                if (col.ColumnName == "cutting_avg")
                    row.Add(col.ColumnName, "<b>Total</b>");
                else if (col.ColumnName == "GroupUniqueId")
                    row.Add(col.ColumnName, "Group$" + CheckItem);
                else if (col.ColumnName == "Require_Qty")
                    row.Add(col.ColumnName, Math.Round(TotalRequired, DECIMALS));
                else if (col.ColumnName == "Alreadymade")
                    row.Add(col.ColumnName, Math.Round(TotalAlready, DECIMALS));
                else if (col.ColumnName == "BalQty")
                    row.Add(col.ColumnName, Math.Round(TotalBalQty, DECIMALS));
                else if (col.ColumnName == "BalQtyWithExtra")
                    row.Add(col.ColumnName, Math.Round(TotalBalQty, DECIMALS));
                else if (col.ColumnName == "Round_Factor")
                    row.Add(col.ColumnName, MainRoundFactor);
                else if (col.ColumnName == "PORaised")
                    row.Add(col.ColumnName, PORaised);
                else if (col.ColumnName == "Require_QtyWithExtra")
                    row.Add(col.ColumnName, Math.Round(TotalRequired, DECIMALS));
                else if (col.ColumnName == "DECIMALS")
                    row.Add(col.ColumnName, DECIMALS);
                else if (col.ColumnName == "CurrQty")
                    row.Add(col.ColumnName, Math.Round(TotalCurrQty, DECIMALS));
                else if (col.DataType == typeof(string))
                    row.Add(col.ColumnName, "");
                else if (col.DataType == typeof(int))
                    row.Add(col.ColumnName, 0);
            }
            rows.Add(row);
        }
        return rows;


        //foreach (DataRow dr in dt.Rows)
        //{
        //    row = new Dictionary<string, object>();
        //    foreach (DataColumn col in dt.Columns)
        //    {
        //        row.Add(col.ColumnName, dr[col]);
        //    }
        //    rows.Add(row);
        //}
        //return rows;
    }
    #endregion


    [WebMethod]
    public static string SaveRequest(string KeyNumber, string Buyer, string OldStyle, string NewStyle, string UserName)
    {
        int ret = 0;

        string str = " select MERCHANDISER from Export_Order EO where Key_number = '" + KeyNumber + "'";
        var ApprovedBy  = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

        str = " insert into ol_PendingTask(FromBuyer,FromStyle,FromKeynumber,ToBuyer,ToStyle,ToKeynumber,EnterBy,EnterDt,UserNm) ";
        str += " values(" + Buyer + "," + OldStyle + ",'" + KeyNumber + "'," + Buyer + "," + NewStyle + ",'" + KeyNumber + "','" + UserName + "',getdate()," + ApprovedBy + ")";
        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        return ret.ToString();

    }

}