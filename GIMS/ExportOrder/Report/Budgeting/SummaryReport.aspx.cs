using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TNA_DefaultTNAGraph : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string DDate = DateTime.Now.AddDays(180).ToString("dd-MMM-yyyy");
        string CompCode = HttpContext.Current.Session["CookieConnection"].ToString();
        var ApiPort = "";
        ApiPort = ConfigurationManager.AppSettings["ApiPort"].ToString();
        
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + DDate + "','" + ApiPort + "');", true);

    }

    #region Bind Common Drop Down
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindCommonDropDown(string BindType, string IsBuyer, string Compcode, string FromDate,
        string ToDate, string DateFillter, string ShippedStatus, string BuyerID, string BrandID, string StyleNo)
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            if (BindType == "1")
            {
                string CompCode = HttpContext.Current.Session["CookieConnection"].ToString();
                str = "Select ID DataId, PREMISES Datavalue  from PREMISES ";
                if (HttpContext.Current.Session["UserGroupPremises"] != null && HttpContext.Current.Session["UserGroupPremises"].ToString() != "")
                    str = "select id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1'  and id in ("
                        + HttpContext.Current.Session["UserGroupPremises"].ToString() + ") order by case when Compcode = '" + CompCode + "' then 0 else 1 end, [select] desc";
                else
                    str = "select id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1'   order by case when Compcode = '" + CompCode + "' then 0 else 1 end, [select] desc";
                using (SqlCommand cmd = new SqlCommand(str, con))
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }

            if (BindType == "2")
            {
                if (HttpContext.Current.Session["UserProfile"].ToString().ToUpper() == "ADMIN")
                {
                    SqlParameter[] paramsToStore = new SqlParameter[6];
                    paramsToStore[0] = new SqlParameter("IsBuyer", SqlDbType.Int);
                    paramsToStore[0].Value = IsBuyer;
                    paramsToStore[1] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                    paramsToStore[1].Size = 500;
                    paramsToStore[1].Value = Compcode;
                    paramsToStore[2] = new SqlParameter("@DateFrom", SqlDbType.VarChar);
                    paramsToStore[2].Value = FromDate;
                    paramsToStore[3] = new SqlParameter("@DateTo", SqlDbType.VarChar);
                    paramsToStore[3].Value = ToDate;
                    paramsToStore[4] = new SqlParameter("@DateFilter", SqlDbType.Int);
                    paramsToStore[4].Value = DateFillter;
                    paramsToStore[5] = new SqlParameter("@ShippedStatus", SqlDbType.Int);
                    paramsToStore[5].Value = ShippedStatus;
                    dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                        CommandType.StoredProcedure, "sp_SelectBuyerMarchant", paramsToStore).Tables[0];
                }
                //else
                //{
                //    dt = GetBuyerwiseDtls_DropDown();
                //}        
            }

            if (BindType == "3")
            {
                SqlParameter[] paramsToStore = new SqlParameter[7];

                paramsToStore[0] = new SqlParameter("IsBuyer", SqlDbType.Int);
                paramsToStore[0].Value = IsBuyer;
                paramsToStore[1] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                paramsToStore[1].Size = 500;
                paramsToStore[1].Value = Compcode;
                paramsToStore[2] = new SqlParameter("@DateFrom", SqlDbType.DateTime);
                paramsToStore[2].Value = FromDate;
                paramsToStore[3] = new SqlParameter("@DateTo", SqlDbType.DateTime);
                paramsToStore[3].Value = ToDate;
                paramsToStore[4] = new SqlParameter("@DateFilter", SqlDbType.Int);
                paramsToStore[4].Value = DateFillter;
                paramsToStore[5] = new SqlParameter("@ShippedStatus", SqlDbType.Int);
                paramsToStore[5].Value = ShippedStatus;
                paramsToStore[6] = new SqlParameter("@BuyerMarchantID", SqlDbType.NVarChar);
                paramsToStore[6].Size = 1000;
                paramsToStore[6].Value = BuyerID;

                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                    CommandType.StoredProcedure, "sp_SelectBrandForBuyerWise", paramsToStore).Tables[0];

            }
            if (BindType == "4")
            {
                SqlParameter[] paramsToStore = new SqlParameter[8];
                paramsToStore[0] = new SqlParameter("IsBuyer", SqlDbType.Int);
                paramsToStore[0].Value = IsBuyer;
                paramsToStore[1] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                paramsToStore[1].Size = 500;
                paramsToStore[1].Value = Compcode;
                paramsToStore[2] = new SqlParameter("@DateFrom", SqlDbType.DateTime);
                paramsToStore[2].Value = FromDate;
                paramsToStore[3] = new SqlParameter("@DateTo", SqlDbType.DateTime);
                paramsToStore[3].Value = ToDate;
                paramsToStore[4] = new SqlParameter("@DateFilter", SqlDbType.Int);
                paramsToStore[4].Value = DateFillter;
                paramsToStore[5] = new SqlParameter("@ShippedStatus", SqlDbType.Int);
                paramsToStore[5].Value = ShippedStatus;
                paramsToStore[6] = new SqlParameter("@BuyerMarchantID", SqlDbType.NVarChar);
                paramsToStore[6].Size = 1000;
                paramsToStore[6].Value = BuyerID;
                paramsToStore[7] = new SqlParameter("@BrandID", SqlDbType.NVarChar);
                paramsToStore[7].Value = BrandID;
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                    CommandType.StoredProcedure, "sp_SelectStyleForBuyerWise", paramsToStore).Tables[0];
            }

            if (BindType == "5")
            {
                SqlParameter[] paramsToStore = new SqlParameter[9];

                paramsToStore[0] = new SqlParameter("IsBuyer", SqlDbType.Int);
                paramsToStore[0].Value = IsBuyer;
                paramsToStore[1] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                paramsToStore[1].Size = 500;
                paramsToStore[1].Value = Compcode;
                paramsToStore[2] = new SqlParameter("@DateFrom", SqlDbType.VarChar);
                paramsToStore[2].Value = FromDate;
                paramsToStore[3] = new SqlParameter("@DateTo", SqlDbType.VarChar);
                paramsToStore[3].Value = ToDate;
                paramsToStore[4] = new SqlParameter("@DateFilter", SqlDbType.Int);
                paramsToStore[4].Value = DateFillter;
                paramsToStore[5] = new SqlParameter("@ShippedStatus", SqlDbType.Int);
                paramsToStore[5].Value = ShippedStatus;
                paramsToStore[6] = new SqlParameter("@BuyerMarchantID", SqlDbType.NVarChar);
                paramsToStore[6].Size = 1000;
                paramsToStore[6].Value = BuyerID;
                paramsToStore[7] = new SqlParameter("@BrandID", SqlDbType.NVarChar);
                paramsToStore[7].Value = BrandID;
                paramsToStore[8] = new SqlParameter("@Style", SqlDbType.NVarChar);
                paramsToStore[8].Size = 50;
                paramsToStore[8].Value = StyleNo;
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                    CommandType.StoredProcedure, "sp_SelectKey_NumberForBuyerWise", paramsToStore).Tables[0];
            }


            foreach (DataRow dtrow in dt.Rows)
            {
                CCommon Common = new CCommon();
                Common.DataId = dtrow[0].ToString();
                Common.DataValue = dtrow[1].ToString();

                details.Add(Common);
            }

        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetKeyNumber(string ShippedStatus, string RadioBtn_Buyer, string Compcode, string txt_DateFrom, string txt_DateTo, string RadioBtn_Dates
        , string BuyerID, string BrandID, string StyleID)
    {
        string Key_Nos = String.Empty;
       
            try
            {
               
                SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
                SqlCommand cmd = new SqlCommand("sp_SelectKeyNumber", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                DataTable dt = new DataTable();

                cmd.Parameters.AddWithValue("@ShippedStatus", ShippedStatus);
                cmd.Parameters.AddWithValue("@Premisses", Compcode);
                cmd.Parameters.AddWithValue("@Date", txt_DateFrom);
                // if (span_DateFrom.Visible == true)
                cmd.Parameters.AddWithValue("@DateFrom", "");
                //   else
                //  cmd.Parameters.AddWithValue("@DateFrom", null);
                if (RadioBtn_Dates == "0")
                    cmd.Parameters.AddWithValue("@IsPCD", 3);
                else if (RadioBtn_Dates == "3")
                    cmd.Parameters.AddWithValue("@IsPCD", 1);
                else if (RadioBtn_Dates == "1")
                    cmd.Parameters.AddWithValue("@IsPCD", 2);

                if (BuyerID != null && BuyerID != "0")
                    cmd.Parameters.AddWithValue("@Buyer", BuyerID);
                else
                    cmd.Parameters.AddWithValue("@Buyer", "");
                if (BrandID != null && BrandID != "0" && BrandID != "-Select-")
                    cmd.Parameters.AddWithValue("@Brand", BrandID);
                else
                    cmd.Parameters.AddWithValue("@Brand", "");

                if ((StyleID != "" && StyleID != " - Select -" && StyleID != "0"))
                    cmd.Parameters.AddWithValue("@Style", StyleID);
                else
                    cmd.Parameters.AddWithValue("@Style", "");
          
                    cmd.Parameters.AddWithValue("@Key_NUmber", "");

                cmd.Parameters.AddWithValue("@ProductionPremises", "");
                cmd.Parameters.AddWithValue("@Description", "");
                cmd.Parameters.AddWithValue("@Fabric", "");
                cmd.Parameters.AddWithValue("@IDType", 1);
                Key_Nos = cmd.ExecuteScalar().ToString();
                con.Close();
                
            }
            catch
            {
            }
       
        return Key_Nos.TrimEnd(',');
    }

    public class CCommon
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }
    }
    #endregion
 

   
}