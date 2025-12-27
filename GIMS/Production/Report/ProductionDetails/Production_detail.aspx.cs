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

public partial class Production_Report_ProductionDetails_Production_detail : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        ReportHeader_UC1.BindReportHeader(Session["CookieConnection"].ToString(), "Production Detail");
    }

    #region Bind Buyer

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CParty[] BindBuyer(string DefaultKeyNo)
    {

        DataSet ds = new DataSet();
        DataTable dt = new DataTable();
        List<CParty> details = new List<CParty>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";

            str = "select id DataId,BuyerID DataValue from (Select 0 id,'- Select -' BuyerID union Select PTY_MT.id BuyerID,";
            str += " PTY_MT.Alias BuyerName from EXPORT_ORDER inner Join PTY_MT on EXPORT_ORDER.BUYER_NAME = PTY_MT.ID where ";
            str += " Export_ORder.Job_Buyer = 'B' Group By PTY_MT.id ,PTY_MT.Alias ) p Order By 2";
            if (DefaultKeyNo != "")
            {
                str += " Select KEY_NUMBER,BUYER_NAME,P.Alias,S.STYLENO,Style from EXPORT_ORDER  EO left join PTY_MT P on P.id=EO.BUYER_NAME ";
                str += " left join style S on s.id=EO.Style where KEY_NUMBER ='" + DefaultKeyNo + "'";
            }
            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                dt = ds.Tables[0];


                CParty Party = new CParty();
                Party.DataId = "0";
                Party.DataValue = " ";
                if (DefaultKeyNo != "")
                {
                    Party.StyleNo = ds.Tables[1].Rows[0]["STYLENO"].ToString();
                    Party.Key_Number = ds.Tables[1].Rows[0]["KEY_NUMBER"].ToString();
                }
                details.Add(Party);

                foreach (DataRow dtrow in dt.Rows)
                {
                    Party = new CParty();
                    Party.DataId = dtrow["DataId"].ToString();
                    Party.DataValue = dtrow["DataValue"].ToString();

                    details.Add(Party);
                }

            }
        }
        return details.ToArray();
    }
    #endregion

    #region Bind From Style
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CParty[] BindStyle(string BuyerId)
    {

        DataTable dt = new DataTable();
        List<CParty> details = new List<CParty>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            //str = "select Id DataId,STYLENO DataValue  from (Select 0 id,'- Select -' STYLENO union Select Id,STYLENO from Style";
            //str += " Where ISNULL(active,'N')='Y' and Buyer=" + BuyerId + "   )P  order by (case when id=0 then 1 else 2 end)";

            str = "select Id DataId,STYLENO  DataValue from (Select 0 id,'- Select -' STYLENO union Select Id,STYLENO from Style";
            str += " where Buyer=" + BuyerId + " )P  order by (case when id=0 then 1 else 2 end) ";


            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                CParty Party = new CParty();
                foreach (DataRow dtrow in dt.Rows)
                {
                    Party = new CParty();
                    Party.DataId = dtrow["DataId"].ToString();
                    Party.DataValue = dtrow["DataValue"].ToString();

                    details.Add(Party);
                }
            }
        }
        return details.ToArray();
    }

    public class CParty
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }

        public string Key_Number { get; set; }
        public string StyleNo { get; set; }
    }
    #endregion

    #region Bind Key Number
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CParty[] BindKeyNumber(string BuyerId, string StyleNo)
    {

        DataTable dt = new DataTable();
        List<CParty> details = new List<CParty>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            str = "sp_SelectKey_NumberForProduction '" + BuyerId + "','" + StyleNo + "' ";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                CParty Party = new CParty();

                foreach (DataRow dtrow in dt.Rows)
                {
                    Party = new CParty();
                    Party.DataId = dtrow["KEY_NUMBER"].ToString();
                    Party.DataValue = dtrow["KEY_NUMBER"].ToString();

                    details.Add(Party);
                }
            }
        }
        return details.ToArray();
    }
    #endregion

    #region Bind Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindGrid(string Key_number, string BuyerID, string StyleID)
    {
        string str = "";

        str = " [Sp_ProdutionDetail] '" + Key_number + "'";

        str += "  Select BUYER_NAME,P.Alias,S.STYLENO,Style from EXPORT_ORDER  EO left join PTY_MT P on P.id=EO.BUYER_NAME ";
        str += "  left join style S on s.id=EO.Style where KEY_NUMBER ='" + Key_number + "'";

        DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        DataTable dt = new DataTable();
        dt = ds.Tables[0];
        dt.Columns.Add("BuyerId", typeof(System.Int32));
        dt.Columns.Add("StyleId", typeof(System.Int32));

        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;

        foreach (DataRow Dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn Cols in dt.Columns)
            {
                if (Cols.ColumnName != "BuyerId" && Cols.ColumnName != "StyleId")
                {
                    if (Cols.DataType == typeof(int) || Cols.DataType == typeof(float) || Cols.DataType == typeof(decimal))
                    {
                        row.Add(Cols.ColumnName, Convert.ToDecimal(Dr[Cols]).ToString("0.00"));
                    }
                    else
                    {
                        row.Add(Cols.ColumnName, Dr[Cols]);
                    }
                }
                else
                {
                    if (Cols.ColumnName == "BuyerId")
                    {
                        row.Add("BuyerId", ds.Tables[1].Rows[0]["BUYER_NAME"].ToString());
                    }
                    if (Cols.ColumnName == "StyleId")
                    {
                        row.Add("StyleId", ds.Tables[1].Rows[0]["Style"].ToString());
                    }
                }
            }

            rows.Add(row);
        }

        return rows;

    }
    #endregion

    #region Save Record
    [WebMethod]
    public static string SaveRecord(string Key_Number)
    {

        string str = " if not exists(Select * from POSTShipment_Mail where Key_Number ='" + Key_Number + "' ) ";
        str += "  insert into POSTShipment_Mail(Key_Number,[TYPE],RptType) values('" + Key_Number + "','','S') ";

        int ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);


        return ret.ToString();
    }
    #endregion

    #region Class
    public class GridMaindata
    {
        public string Grn_no { get; set; }
        public string Invoice_no { get; set; }
        public string UNITS { get; set; }
        public string vendor { get; set; }
        public string Fabric { get; set; }
        public string Print { get; set; }
        public string Colour { get; set; }
        public string quality { get; set; }
        public string StyleQty1 { get; set; }
        public string StyleQty2 { get; set; }
        public string StyleID1 { get; set; }
        public string Accessory { get; set; }
        public string Type { get; set; }
        public string Size { get; set; }
        public string BillIn { get; set; }
        public string CompCode { get; set; }
        public string Key_Number { get; set; }

    }
    #endregion
}