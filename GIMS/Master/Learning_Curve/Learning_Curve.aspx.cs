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

public partial class Production_Report_LearingCurve_Learning_Curve : System.Web.UI.Page
{
    private static string LoginName { get; set; }
    private static string compcode { get; set; }
    protected void Page_Load(object sender, EventArgs e)
    {
        // string compcode = string.Empty;
        compcode = Session["CookieConnection"].ToString();
        LoginName = Session["LoginName"].ToString();
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadDataCS('" + compcode + "');", true);

    }
    #region Bind:BindLCDescription
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static C_LCDescription[] BindLCDescription(string CompCode)
    {
        DataTable dt = new DataTable();
        List<C_LCDescription> details = new List<C_LCDescription>();

        string strbind = "Sp_LearningCurve '" + CompCode + "',0,0,'0',1";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strbind).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            C_LCDescription user = new C_LCDescription();
            user.LC_ID = dtrow["LC_ID"].ToString();
            user.LCDescription = dtrow["LCDescription"].ToString();
            details.Add(user);
        }


        return details.ToArray();
    }
    public class C_LCDescription
    {
        public string LC_ID { get; set; }
        public string LCDescription { get; set; }
    }
    #endregion
    #region Bind:BindBUYER_NAME
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static C_BUYER_NAME[] BindBUYER_NAME(string CompCode, string LC_ID, string JchekVal)
    {
        DataTable dt = new DataTable();
        List<C_BUYER_NAME> details = new List<C_BUYER_NAME>();
        string strbind = "";
        if (JchekVal != "1")
        {
            strbind = "Select Distinct EO.BUYER_NAME Id,P.Alias BUYER_NAME from EXPORT_ORDER EO Left Join PTY_MT P on EO.BUYER_NAME=P.Id where ORDER_DATE >'01-04-2014' group by EO.BUYER_NAME,P.Alias order by P.Alias Asc";
        }
        else
        {
            strbind = "Sp_LearningCurve '" + CompCode + "'," + LC_ID + ",0,'0',2";
        }
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strbind).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            C_BUYER_NAME user = new C_BUYER_NAME();
            user.ID = dtrow["Id"].ToString();
            user.BUYER_NAME = dtrow["BUYER_NAME"].ToString();
            details.Add(user);
        }

        return details.ToArray();
    }
    public class C_BUYER_NAME
    {
        public string ID { get; set; }
        public string BUYER_NAME { get; set; }
    }
    #endregion
    #region Bind:BindGarmentDescription
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static C_BindGarmentDescription[] BindGarmentDescription(string CompCode, string LC_ID, string BuyerID, string JchekVal)
    {
        DataTable dt = new DataTable();
        List<C_BindGarmentDescription> details = new List<C_BindGarmentDescription>();
        string strbind = "";
        if (JchekVal != "1")
        {
            strbind = " Select DESCRIPTION.DESC_1 GarmentDescription from DESCRIPTION group by DESC_1 order by DESC_1 asc";
        }
        else
        {
            strbind = "Sp_LearningCurve '" + CompCode + "'," + LC_ID + "," + BuyerID + ",'0',3";
        }
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strbind).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            C_BindGarmentDescription user = new C_BindGarmentDescription();
            user.GarmentDescription = dtrow["GarmentDescription"].ToString();
            details.Add(user);
        }



        return details.ToArray();
    }
    public class C_BindGarmentDescription
    {
        public string GarmentDescription { get; set; }
    }
    #endregion
    #region Bind:BindRemarks
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindRemarks(string CompCode, string LC_ID, string BuyerID, string GarmentDescription)
    {
        DataTable dt = new DataTable();
        string Remarks = "";

        string strbind = "Sp_LearningCurve '" + CompCode + "'," + LC_ID + "," + BuyerID + ",'" + GarmentDescription + "',4";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strbind).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            Remarks = dtrow["Remarks"].ToString();
        }

        return Remarks;
    }

    #endregion
    #region Bind:BindDayWiseEfficience
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static C_DayWiseEfficience[] BindDayWiseEfficience(string CompCode, string LC_ID, string BuyerID, string GarmentDescription)
    {
        DataTable dt = new DataTable();

        List<C_DayWiseEfficience> details = new List<C_DayWiseEfficience>();
        string strbind = "Sp_LearningCurve '" + CompCode + "'," + LC_ID + "," + BuyerID + ",'" + GarmentDescription + "',5";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strbind).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            C_DayWiseEfficience user = new C_DayWiseEfficience();
            user.DayName = dtrow["DayName"].ToString();
            user.Eff = dtrow["Eff"].ToString();
            details.Add(user);
        }

        return details.ToArray();
    }
    public class C_DayWiseEfficience
    {
        public string DayName { get; set; }
        public string Eff { get; set; }
    }
    #endregion
    #region InsertRecord
    [WebMethod]
    public static int InsertRecord(C_Learncurve[] SaveData, string LCD_IDD)
    {
        int ret = 0;
        if (LCD_IDD == "0")
        {
            string str = "select max(LC_ID)+1 from LearningCurve";

            LCD_IDD = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        }
        else
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "delete from LearningCurve where LC_ID=" + LCD_IDD + "");


        try
        {
            foreach (C_Learncurve row in SaveData.ToList())
            {
                string lSEff = row.Eff;
                if (lSEff == "LS")
                {
                    lSEff = "-1";
                }
                else
                {
                    lSEff = row.Eff;
                }
                SqlParameter[] paramsToStore = new SqlParameter[10];

                paramsToStore[0] = new SqlParameter("@LCDescription", SqlDbType.VarChar);
                paramsToStore[0].Value = row.LCDescription;

                paramsToStore[1] = new SqlParameter("@BuyerID", SqlDbType.Int);
                paramsToStore[1].Value = int.Parse(row.BuyerID);

                paramsToStore[2] = new SqlParameter("@GarmentDescription", SqlDbType.VarChar);
                paramsToStore[2].Value = row.GarmentDescription;

                paramsToStore[3] = new SqlParameter("@Remarks", SqlDbType.VarChar);
                paramsToStore[3].Value = row.Remarks;

                paramsToStore[4] = new SqlParameter("@DaysName", SqlDbType.VarChar);
                paramsToStore[4].Value = row.DaysName;

                paramsToStore[5] = new SqlParameter("@Eff", SqlDbType.Int);
                paramsToStore[5].Value = int.Parse(lSEff == "" ? "0" : lSEff);

                paramsToStore[6] = new SqlParameter("@CompName", SqlDbType.VarChar);
                paramsToStore[6].Value = HttpContext.Current.Request.UserHostAddress;


                paramsToStore[7] = new SqlParameter("@Usernmae", SqlDbType.VarChar);
                paramsToStore[7].Value = LoginName;

                paramsToStore[8] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                paramsToStore[8].Value = row.CompCode;

                paramsToStore[9] = new SqlParameter("@maxID", SqlDbType.Int);
                paramsToStore[9].Value = int.Parse(LCD_IDD);
                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "InsertLearningCurve", paramsToStore);

            }

        }
        catch { }

        return ret;
    }
    public class C_Learncurve
    {
        public string LCDescription { get; set; }
        public string BuyerID { get; set; }
        public string GarmentDescription { get; set; }
        public string Remarks { get; set; }
        public string DaysName { get; set; }
        public string Eff { get; set; }
        public string CompName { get; set; }
        public string Usernmae { get; set; }
        public string CompCode { get; set; }
    }
    #endregion

    #region Check Session
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CountSession()
    {
        string retVal = "1";


        if (LoginName == "" || LoginName == null || compcode == null || compcode == "")
        {
            retVal = "0";
        }
        else if (HttpContext.Current.Session.Count == 0)
        {
            retVal = "0";
        }

        else if (HttpContext.Current.Session.Count > 0)
        {
            retVal = "1";
        }

        return retVal;

    }
    #endregion
}