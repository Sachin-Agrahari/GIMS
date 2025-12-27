using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.ApplicationBlocks.Data;
using System.Data;
using System.Configuration;
using Telerik.Web.UI;
using System.Data.SqlClient;
using System.Web.Services;
using System.Web.Script.Services;
using Microsoft.Ajax.Utilities;

[System.Web.Script.Services.ScriptService]
public partial class ExportOrder_Entry_CADApproval : System.Web.UI.Page
{
    public static string Compcode;
    public static string LoginUser;
    protected void Page_Load(object sender, EventArgs e)
    {
        Compcode = Session["CookieConnection"].ToString();
        LoginUser = Session["LoginName"].ToString();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static BuyerName[] BindDatatable(string Year)
    {
        DataTable dt = new DataTable();
        List<BuyerName> details = new List<BuyerName>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            using (SqlCommand cmd = new SqlCommand("Select Distinct PM.Alias BUYER_NAME ,PM.Id  from EXPORT_ORDER PF Left join PTY_MT  PM on PF.BUYER_NAME=PM.Id where PF.ShippedStatus In (0,1) And PF.KEY_NUMBER like '" + Year + "-%' ORder By PM.Alias ", con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    BuyerName user = new BuyerName();
                    user.Id = dtrow["Id"].ToString();
                    user.Buyer_Name = dtrow["Buyer_Name"].ToString();
                    details.Add(user);
                }
            }
        }
        return details.ToArray();
    }
    public class BuyerName
    {
        public string Id { get; set; }
        public string Buyer_Name { get; set; }

    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CStyle[] BindDataStyle(string Year, string Buyer)
    {
        DataTable dt = new DataTable();
        List<CStyle> details = new List<CStyle>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            //using (SqlCommand cmd = new SqlCommand("Select Distinct styleno,S.Id from EXPORT_ORDER EO Left join Style S on EO.Style=S.Id where  EO.KEY_NUMBER like '" + Year + "-%' and EO.BUYER_NAME = " + Buyer + " ORder BY styleno", con))/EO.KEY_NUMBER like '" + Year + "-%' and
            using (SqlCommand cmd = new SqlCommand("Select * from(Select '--Select--' styleno, 0 Id Union Select Distinct styleno,S.Id from EXPORT_ORDER EO Left join Style S on EO.Style=S.Id where   eo.ShippedStatus In (0,1) And EO.BUYER_NAME = " + Buyer + " )p ORder BY case when styleno ='--Select--' then 0 else 1 end ", con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CStyle user = new CStyle();
                    user.Id = dtrow["Id"].ToString();
                    user.Style = dtrow["styleno"].ToString();
                    details.Add(user);
                }
            }
        }
        return details.ToArray();
    }
    public class CStyle
    {
        public string Id { get; set; }
        public string Style { get; set; }
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CKeyNum[] bindKeynum(string Year, string Buyer, string Style)
    {
        DataTable dt = new DataTable();
        List<CKeyNum> details = new List<CKeyNum>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {//EO.KEY_NUMBER like '" + Year + "-%' and
            using (SqlCommand cmd = new SqlCommand("Select * from(Select '--Select--' KEY_NUMBER Union Select  Distinct EO.KEY_NUMBER from EXPORT_ORDER EO where   eo.ShippedStatus In (0,1) and EO.BUYER_NAME = " + Buyer + " and EO.Style = " + Style + " ) p ORder BY case when KEY_NUMBER ='--Select--' then 0 else 1 end   ", con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CKeyNum user = new CKeyNum();
                    user.Id = dtrow["KEY_NUMBER"].ToString();
                    user.Keynumber = dtrow["KEY_NUMBER"].ToString();
                    details.Add(user);
                }
            }
        }
        return details.ToArray();
    }
    public class CKeyNum
    {
        public string Id { get; set; }
        public string Keynumber { get; set; }
    }
    //[WebMethod]
    //public static List<Dictionary<string, object>> GetDataFromDB()
    //{
    //    DataTable dt = new DataTable();
    //    using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
    //    {
    //        using (SqlCommand cmd = new SqlCommand("Select top 500 Id,KEY_NUMBER,BUYER_NAME,Style,Brand from EXPORT_ORDER group by Id,KEY_NUMBER,BUYER_NAME,Style,Brand", con))
    //        {
    //            con.Open();
    //            SqlDataAdapter da = new SqlDataAdapter(cmd);
    //            da.Fill(dt);
    //            System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
    //            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
    //            Dictionary<string, object> row;
    //            foreach (DataRow dr in dt.Rows)
    //            {
    //                row = new Dictionary<string, object>();
    //                foreach (DataColumn col in dt.Columns)
    //                {
    //                    row.Add(col.ColumnName, dr[col]);
    //                }
    //                rows.Add(row);
    //            }
    //            return rows;
    //        }
    //    }
    //}
    [WebMethod]
    public static List<Dictionary<string, object>> GetJgird(int Approvaltype, string fromDate, string toDate, string Style, string Keynumber)
    {
        DataTable dt = new DataTable();

        string str = "";
        str = " Select Key_Number into #ReqFab from req_fab rf where Req_date Between '" + fromDate + "' and '" + toDate + "' and Buyer <> 246 Group by Key_Number ";

        str += " SELECT  Row_Number() OVER(ORDER BY PTY_MT.Alias Desc) Srno, PTY_MT.Alias BuyerName,";
        str += "       S.STYLENO, brand.brand, EO.KEY_NUMBER,Convert(varchar(15), EO.ORDER_DATE, 106) ORDER_DATE";
        str += " 		,Convert(varchar(15), EO.Final_Ship_Date, 106)  Final_Ship_Date, (Sum(SSD.FIRST_QUANTITY)) OrderQty, ";
        str += "         (Sum(SSD.Shipped_Quantity)) ShippedQty,";
        str += "         Sum(CASE";
        str += "         WHEN((SSD.FIRST_QUANTITY) - isnull((SSD.Shipped_Quantity), 0)) < 0";
        str += "                 Or SSD.STATUS in ('Short Shipped', 'Shipped')";
        str += "         THEN 0";
        str += "         ELSE(SSD.FIRST_QUANTITY) - isnull((SSD.Shipped_Quantity), 0)   END) UnShippedQty       ";
        str += "  FROM EXPORT_ORDER AS EO";
        str += "      Left Join Export_Order_Detail EOD on EOD.Key_number = EO.KEY_NUMBER";
        str += "     INNER JOIN PTY_MT ON PTY_MT.ID = EO.BUYER_NAME";
        str += "     LEFT OUTER JOIN STYLE S ON EOD.STYLE = S.id";
        str += "     LEFT OUTER JOIN brand ON EO.brand = brand.id";
        str += "     LEFT JOIN STYLE_SIZE_DELIVERY SSD ON SSD.KEY_NUMBER = EO.KEY_NUMBER AND SSD.CompCode = EO.CompCode and SSD.STATUS <> 'Cancelled'  and EOD.EDP_NUMBER = SSD.EDP_NUMBER";
        str += "     Inner join Final_Cutting_Avg_Detail FC on FC.Key_Number = EO.KEY_NUMBER and FC.StyleId = EOD.STYLE ";
        str += " WHERE EO.Job_Buyer = 'B'  and isnull(FC.Approved_Status,0) = " + Approvaltype;
        if (Keynumber != "")
        {
            str += "          And EO.KEY_NUMBER = '" + Keynumber + "'";
        }
        else
            str += "          And EO.KEY_NUMBER in (Select KEY_NUMBER from #ReqFab)		  ";
        str += " GROUP BY PTY_MT.Alias, S.STYLENO ,brand.brand, EO.KEY_NUMBER ,";
        str += "         EO.ORDER_DATE,EO.Final_Ship_Date";
        str += " ORder BY EO.Final_Ship_Date Desc";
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
}

