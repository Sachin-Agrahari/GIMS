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
public partial class ExportOrder_Entry_Cad_Default : System.Web.UI.Page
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
            //using (SqlCommand cmd = new SqlCommand("Select Distinct styleno,S.Id from EXPORT_ORDER EO Left join Style S on EO.Style=S.Id where  EO.KEY_NUMBER like '" + Year + "-%' and EO.BUYER_NAME = " + Buyer + " ORder BY styleno", con))
            using (SqlCommand cmd = new SqlCommand("Select * from(Select '--Select--' styleno, 0 Id Union Select Distinct styleno,S.Id from EXPORT_ORDER EO Left join Style S on EO.Style=S.Id where  EO.KEY_NUMBER like '" + Year + "-%' and eo.ShippedStatus In (0,1) And EO.BUYER_NAME = " + Buyer + " )p ORder BY case when styleno ='--Select--' then 0 else 1 end ", con))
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
        {
            using (SqlCommand cmd = new SqlCommand("Select * from(Select '--Select--' KEY_NUMBER Union Select  Distinct EO.KEY_NUMBER from EXPORT_ORDER EO where  EO.KEY_NUMBER like '" + Year + "-%' and eo.ShippedStatus In (0,1) and EO.BUYER_NAME = " + Buyer + " and EO.Style = " + Style + " ) p ORder BY case when KEY_NUMBER ='--Select--' then 0 else 1 end   ", con))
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
    public static List<Dictionary<string, object>> GetJgird(string Year, string Buyer, string Style, string Keynumber)
    {



        DataTable dt = new DataTable();
        SqlParameter[] paramsToStore = new SqlParameter[6];
        paramsToStore[0] = new SqlParameter("@Premisses", SqlDbType.NVarChar);
        paramsToStore[0].Size = 20;
        paramsToStore[0].Value = Compcode;

        paramsToStore[1] = new SqlParameter("@Buyer", SqlDbType.NVarChar);
        paramsToStore[1].Size = 20;
        paramsToStore[1].Value = Buyer;

        paramsToStore[2] = new SqlParameter("@Style", SqlDbType.NVarChar);
        paramsToStore[2].Size = 20;
        paramsToStore[2].Value = (Style == "0" ? "" : Style);// ""; 

        paramsToStore[3] = new SqlParameter("@Key_NUmber", SqlDbType.NVarChar);
        paramsToStore[3].Size = 20;
        paramsToStore[3].Value = (Keynumber == "--Select--" ? "" : Keynumber);// "";

        paramsToStore[4] = new SqlParameter("@Year", SqlDbType.NVarChar);
        paramsToStore[4].Size = 20;
        paramsToStore[4].Value = Year; //"15-";

        paramsToStore[5] = new SqlParameter("@LoginUser", SqlDbType.NVarChar);
        paramsToStore[5].Size = 20;
        paramsToStore[5].Value = LoginUser; // "DEVELOPER";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_BuyerOrderFilterCase", paramsToStore).Tables[0];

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

