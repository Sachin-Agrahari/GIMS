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

public partial class ActVsPlanedSL : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // string Key_no = "15-8792";
        string Key_no = string.Empty;
        string FromDate = "";
        string ToDate = "";
        String UniQueID = "";
        if (Request.QueryString["Key_number"] != null)
        {
            Key_no = Request.QueryString["Key_number"].ToString();
        }

        if (Request.QueryString["FromDate"] != null)
        {
            FromDate = Request.QueryString["FromDate"].ToString();
        }

        if (Request.QueryString["ToDate"] != null)
        {
            ToDate = Request.QueryString["ToDate"].ToString();
        }

        if (Request.QueryString["UniQueID"] != null)
        {
            UniQueID = Request.QueryString["UniQueID"].ToString();
        }

        //else if (Request.QueryString["StyleNo"] != null)
        //{
        //    string str = "SELECT  STUFF((";
        //    str += " SELECT ',' + CAST(KEY_NUMBER AS VARCHAR(10)) [text()]";
        //    str += " FROM EXPORT_ORDER	EO   ";
        //    str += " left Join STYLE		S on  EO.Style=S.id ";
        //    str += " where S.STYLENO='" + Request.QueryString["StyleNo"].ToString() + "' and EO.Job_Buyer='B' and ORDER_DATE>='01-jan-2011'   ";
        //    str += " group by KEY_NUMBER ";
        //    str += " FOR XML PATH(''), TYPE)";
        //    str += ".value('.','NVARCHAR(MAX)'),1,1,' ') AllKeys";

           // string str = "Select KEY_NUMBER from EXPORT_ORDER  EO   left Join STYLE S on  EO.Style=S.id where S.STYLENO='" + Request.QueryString["StyleNo"].ToString() + "' and EO.Job_Buyer='B' and ORDER_DATE>='01-jan-2011'";
         //   Key_no = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        //}

        string LinenO = Request.QueryString["Lineno"].ToString();
        string Compcode = Request.QueryString["Compcode"].ToString();
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + Key_no.Trim() + "','" + LinenO + "','" + Compcode + "','" + FromDate + "','" + ToDate + "','" + UniQueID + "');", true);
    }

    #region Bind Report
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CActPlaned[] BindActvsPlaned(string Key_Number, string LineNo, string Compcode, string FromDate, string TDate, string HUniQueID)
    {
        DataSet ds = new DataSet();
        List<CActPlaned> details = new List<CActPlaned>();
        string str = "OL_SPActvsPlanedStyleLine '" + Key_Number + "','" + LineNo + "','" + Compcode + "','" + FromDate + "','" + TDate + "','" + HUniQueID + "'";
        ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        foreach (DataRow dtrow in ds.Tables[0].Rows)
        {
            CActPlaned ActPlaned = new CActPlaned();
            ActPlaned.DDate = dtrow["DDate"].ToString();
            ActPlaned.PlanQty = (dtrow["PlanQty"].ToString() == "" ? "0" : dtrow["PlanQty"].ToString());
            ActPlaned.Actual = (dtrow["ActualQty"].ToString() == "" ? "0" : dtrow["ActualQty"].ToString());
            ActPlaned.Remarks = dtrow["Remark"].ToString();
            ActPlaned.Unit = dtrow["CompCode"].ToString();
            ActPlaned.Line = dtrow["line"].ToString();
            ActPlaned.Machine = (dtrow["No_Of_Operator"].ToString() == "" ? "0" : dtrow["No_Of_Operator"].ToString());
            ActPlaned.Hours = (dtrow["No_OF_Hours"].ToString() == "" ? "0" : dtrow["No_OF_Hours"].ToString());
            ActPlaned.Style = dtrow["StyleNo"].ToString();
            ActPlaned.SAM = dtrow["SMV"].ToString();
            ActPlaned.Buyer = dtrow["Buyer"].ToString();
            ActPlaned.ActualHours = (dtrow["Actual_Hours"].ToString() == "" ? "0" : dtrow["Actual_Hours"].ToString());
            ActPlaned.Actual_hours = dtrow["Actual_hours"].ToString();
            ActPlaned.Actual_OP = dtrow["Actual_OP"].ToString();
            ActPlaned.UniQueID = dtrow["UniQueID"].ToString();
            ActPlaned.ReportFrom = dtrow["ReportFromDate"].ToString();
            ActPlaned.ReportTo = dtrow["ReportTODate"].ToString();
            ActPlaned.Work_Hrs_Per = dtrow["Work_Hrs_Per"].ToString();

            ActPlaned.FR_Style = ds.Tables[1].Rows[0][0].ToString();
            ActPlaned.TotalActual = ds.Tables[1].Rows[0][1].ToString();

            details.Add(ActPlaned);
        }

        return details.ToArray();
    }
    public class CActPlaned
    {

        public string DDate { get; set; }
        public string PlanQty { get; set; }
        public string Actual { get; set; }
        public string Remarks { get; set; }
        public string Unit { get; set; }
        public string Line { get; set; }
        public string Style { get; set; }
        public string SAM { get; set; }
        public string Buyer { get; set; }
        public string Machine { get; set; }
        public string Hours { get; set; }
        public string ActualHours { get; set; }
        public string FR_Style { get; set; }
        public string Actual_hours { get; set; }
        public string Actual_OP { get; set; }
        public string UniQueID { get; set; }
        public string ReportFrom { get; set; }
        public string ReportTo { get; set; }
        public string TotalActual { get; set; }
        public string Work_Hrs_Per { get; set; }
    }
    #endregion
}