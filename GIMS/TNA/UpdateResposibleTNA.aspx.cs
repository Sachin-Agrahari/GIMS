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

public partial class TNA_UpdateResposibleTNA : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //var KeyNo = Request.QueryString["KeyNo"].ToString();
        var CompCode = Request.QueryString["CompCode"].ToString();
        var Activity = Request.QueryString["Activity"].ToString();
        //  var Style = Request.QueryString["Style"].ToString();
        var OrderWiseID = Request.QueryString["OrderWiseID"].ToString();

        var UserID = "0";
        var Responsible = "0";
        if (Request.QueryString["UserID"] != null)
        {
            UserID = Request.QueryString["UserID"].ToString();
        }

        string str = "Select O.USER_NM,U.[Login] from Orderwise O left join USER_RIGHT U on O.USER_NM = U.id where O.Id = " + OrderWiseID;
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow row in dt.Rows)
        {
            UserID = row["USER_NM"].ToString();
            Responsible = row["Login"].ToString();
        }
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallMethod('" + CompCode + "','" + Activity + "'," + UserID + ",'" + Responsible + "'," + OrderWiseID + ");", true);

    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindActResposible(string UserID, string ActivityID)
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();

            if (UserID == "")
                UserID = "0";

            str = "Select U.id,U.[User] From User_Right U Left Join Department D On U.Dept = D.ID ";
            str += " Where ( (D.Department = 'Pattern' Or D.Department = 'Sampling' Or D.Department = 'Sample')  And IsNull(U.User_Status,0) = 0) OR U.id =  " + UserID;
            str += "   Order By U.[User] ";


            if (ActivityID == "390")
            {
                str = "Select U.id,U.[User] From User_Right U Left Join Department D On U.Dept = D.ID ";
                str += " Where (D.Department = 'Pattern' Or D.Department = 'Sampling' Or D.Department = 'Sample')";
                str += "  Order By U.[User] ";
            }
            else if (ActivityID == "1163")
            {
                str = " Select U.id,U.[User] from USer_right U where U.DEPT = 12 and U.USER_STATUS = 0 Order by U.[LOGIN] ";
            }
            else
                str = " Select U.id,U.[User] From User_Right U where SampleReq_TNA= 1  Order By U.[User] ";
            //str = " Select id,[User] from  USER_RIGHT where id in (Select User_NM from ORDERWISE where CompCode = 'GG239' and ACT_NAME = 390) ";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                         CommandType.Text, str);
            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.DataID = dtrow["id"].ToString();
                Common.DataValue = dtrow["User"].ToString();

                details.Add(Common);
            }
        }
        return details.ToArray();
    }

    public class CCommon
    {
        public string DataID { get; set; }
        public string DataValue { get; set; }
    }

    [WebMethod]
    public static string Updaterecord(int OrderWiseID, int UserID, int ActivityID)
    {
        int ret = 0;
        if (UserID != 0)
        {
            string str = "update Orderwise Set USER_NM = " + UserID + "  where id = " + OrderWiseID;
            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            if (ActivityID == 390)
            {

                str = "update EO Set EO.Pattern_Master =" + UserID + " from Orderwise O left join Export_order EO on EO.KEY_NUMBER = O.Key_No and  EO.CompCode = O.CompCode where O.ID = " + OrderWiseID;
                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            }
        }
        return ret.ToString();

    }

}