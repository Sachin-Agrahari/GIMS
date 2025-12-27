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

public partial class Master_AliasMaster_AliasMaster : System.Web.UI.Page
{
    GGWebService WService = new GGWebService();
    protected void Page_Load(object sender, EventArgs e)
    {
    }

    #region Bind All Dropdown
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CDropDown[] BindCommonDownControl(string BindType, string FilterValue, string Dependval, string Compcode)
    {

        List<CDropDown> details = new List<CDropDown>();
        DataTable dt = new DataTable();

        string str = "Ol_SPBindAliasMaster " + BindType + ",'" + FilterValue + "','" + Dependval + "','" + Compcode + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CDropDown DropDownDet = new CDropDown();
            DropDownDet.DataId = dtrow["DataId"].ToString();
            DropDownDet.DataValue = dtrow["DataValue"].ToString();
            DropDownDet.Title = dtrow["title"].ToString();
            details.Add(DropDownDet);
        }

        return details.ToArray();
    }
    public class CDropDown
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }
        public string Title { get; set; }

    }
    #endregion


    #region Bind Common Drop Down
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindCommonDropDown(string Compcode, string Type, string PurStatus, string PurchaseType, string IssueTo, string Party, string Buyer, string Style, string Key_Number, string Bind, string FabIds, string Printids, string colourids, string Qualityids
        , string Process, string Mattype)
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";

            if (IssueTo == "Processor")
            {
                str = "OL_SPCommonIssueJobber '" + Compcode + "','" + Type + "','" + PurStatus + "','" + PurchaseType + "','" + IssueTo + "','" + Party + "','" + Buyer + "','" + Style + "','" + Key_Number + "','','" + FabIds + "','" + Printids + "','" + colourids + "','" + Qualityids + "','" + Process + "','', " + Bind + ",0";
            }
            else
            {
                str = "OL_SPFabricBindChallan_Jobber '" + Compcode + "','" + Type + "','" + PurStatus + "','" + PurchaseType + "','" + IssueTo + "','" + Party + "','" + Buyer + "','" + Style + "','" + Key_Number + "','','" + FabIds + "','" + Printids + "','" + colourids + "','" + Qualityids + "','" + Process + "', " + Bind + "";
            }

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon Common = new CCommon();
                    Common.DataId = dtrow["DataId"].ToString();
                    Common.DataValue = dtrow["Datavalue"].ToString();

                    details.Add(Common);
                }
            }
        }
        return details.ToArray();
    }
    public class CCommon
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }
    }
    #endregion
    #region Bind Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindGrid(string Compcode)
    {
        DataTable dt = null;
        string str = "";
        str = "Ol_SPBindAliasMaster 4,'','" + Compcode + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                row.Add(col.ColumnName, dr[col]);
            }
            rows.Add(row);
        }
        return rows;
    }
    #endregion

    #region Save 
    [WebMethod]
    public static string SaveRecord(string Compcode, string Buyer, string BuyerTo, string Style, string StyleTo, string Party, string PartyTo)
    {
        string ret = "0";

        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());        
        string str = " Select *  from Alias_Master where CompCode = '" + Compcode + "' and Buyer= '" + Buyer
            + "' and Style = '" + Style + "'and Party = '" + Party + "'and Party_Alias = '" + PartyTo + "' and Buyer_Alias = '"
            + BuyerTo + "' and Style_Alias = '" + StyleTo + "' ";

        DataTable dt = SqlHelper.ExecuteDataset(conn, CommandType.Text, str).Tables[0];
        if (dt.Rows.Count == 0)
        {
            str = " insert into Alias_Master(CompCode,Buyer,Style,PoProcessType,Party,Style_Alias,Party_Alias,PoProcessType_Alias,Buyer_Alias) ";
            str += " values('" + Compcode + "','" + Buyer + "','" + Style + "',0,'" + Party + "','" + StyleTo + "','" + PartyTo + "',0,'" + BuyerTo + "')";
            SqlHelper.ExecuteNonQuery(conn, CommandType.Text, str);
            ret = "Record Save Successfully";
        }
        else
            ret = "Record Already Exist";
        return ret;
    }
    #endregion

    #region Update
    [WebMethod]
    public static string UpdateRecord(string Compcode, string Buyer, string BuyerTo, string Style, string StyleTo, string Party, string PartyTo, string AliasID)
    {
        string ret = "0";

        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        string str = " Select *  from Alias_Master where CompCode = '" + Compcode + "' and Buyer= '" + Buyer
            + "' and Style = '" + Style + "'and Party = '" + Party + "'and Party_Alias = '" + PartyTo + "' and Buyer_Alias = '"
            + BuyerTo + "' and Style_Alias = '" + StyleTo + "' and id <> " + AliasID + " ";

        DataTable dt = SqlHelper.ExecuteDataset(conn, CommandType.Text, str).Tables[0];
        if (dt.Rows.Count == 0)
        {
            str = " update Alias_Master Buyer= '" + Buyer + "' and Style = '" + Style + "' and Party = '" + Party + "'and Party_Alias = '" 
                + PartyTo + "' and Buyer_Alias = '" + BuyerTo + "' and Style_Alias = '" + StyleTo + "' where id = " + AliasID + " ";
            SqlHelper.ExecuteNonQuery(conn, CommandType.Text, str);
            ret = "Record Update Successfully";
        }
        else
            ret = "Record Already Exist";
        return ret;
    }
    #endregion
  
 
}


