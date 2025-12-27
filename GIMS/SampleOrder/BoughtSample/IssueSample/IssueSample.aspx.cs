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

public partial class ExportOrder_Entry_IssueChallan_IssueSample : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {
        string Fabric = string.Empty;
        string Ref_No = string.Empty;
        string Buyer = string.Empty;
        string Style = string.Empty;
        string LoginName = string.Empty;
        string ComPcode = string.Empty;
        if (Request.QueryString["Fabric"] != null)
        {
            Fabric = Request.QueryString["Fabric"].ToString();
        }

        if (Request.QueryString["RefNo"] != null)
        {
            Ref_No = Request.QueryString["RefNo"].ToString().Trim();
        }

        if (Request.QueryString["Buyer"] != null)
        {
            Buyer = Request.QueryString["Buyer"].ToString().Replace("@", "&");
        }

        if (Request.QueryString["Style"] != null)
        {
            Style = Request.QueryString["Style"].ToString();
        }
        if (Session["LoginName"] != null)
            LoginName = Session["LoginName"].ToString();

        if (Session["CookieConnection"] != null)
            ComPcode = Session["CookieConnection"].ToString();
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadcallJs('" + Fabric + "','" + LoginName + "','" + ComPcode + "','" + Ref_No + "','" + Buyer + "','" + Style + "');", true);
    }

    #region Bind Party
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CDropDown[] BindParty()
    {

        List<CDropDown> details = new List<CDropDown>();
        DataTable dt = new DataTable();

        string str = "Select Id DataId,Name DataValue from PTY_MT where (TYPE  in('Buyer','Store') or (UnitInHouse=1 and UnitInterTransfer=1) ) and Type not in('NOT IN USE','Fabric Supplier') order by Alias";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CDropDown DropDownDet = new CDropDown();
            DropDownDet.DataId = dtrow["DataId"].ToString();
            DropDownDet.DataValue = dtrow["DataValue"].ToString();

            details.Add(DropDownDet);
        }

        return details.ToArray();
    }
    public class CDropDown
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }
        public string RefEmail { get; set; }
    }
    #endregion
    #region Bind Ref By
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CDropDown[] BindRefBy()
    {

        List<CDropDown> details = new List<CDropDown>();
        DataTable dt = new DataTable();

        string str = "Select id DataId,[User] DataValue,mail1 from USER_RIGHT where DEPT=12 and isnull(USER_STATUS,0)=0 order by 2";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CDropDown DropDownDet = new CDropDown();
            DropDownDet.DataId = dtrow["DataId"].ToString();
            DropDownDet.DataValue = dtrow["DataValue"].ToString();
            DropDownDet.RefEmail = dtrow["mail1"].ToString();
            details.Add(DropDownDet);
        }

        return details.ToArray();
    }

    #endregion
    #region Save Sample GridData
    [WebMethod]
    public static string SaveIssueChallan(string Party, string IssueDate, string RefBy, string EmailId, string retvalue, string RetDate, string Remarks, string LoginName, string ComPcode, string ChallanNo, string RefNo)
    {
        string ret = "0";

        DataTable dt = new DataTable();

        try
        {

            SqlParameter[] paramsToStore = new SqlParameter[12];

            paramsToStore[0] = new SqlParameter("@ChallanNo", SqlDbType.VarChar);
            paramsToStore[0].Value = ChallanNo;

            paramsToStore[1] = new SqlParameter("@Party", SqlDbType.VarChar);
            paramsToStore[1].Value = Party;

            paramsToStore[2] = new SqlParameter("@Issue_Date", SqlDbType.VarChar);
            paramsToStore[2].Value = IssueDate;

            paramsToStore[3] = new SqlParameter("@Ref_By", SqlDbType.VarChar);
            paramsToStore[3].Value = RefBy;

            paramsToStore[4] = new SqlParameter("@Returnable", SqlDbType.VarChar);
            paramsToStore[4].Value = retvalue;

            paramsToStore[5] = new SqlParameter("@RetDate", SqlDbType.VarChar);
            paramsToStore[5].Value = (RetDate == "" ? null : RetDate);

            paramsToStore[6] = new SqlParameter("@Remarks", SqlDbType.VarChar);
            paramsToStore[6].Value = Remarks;

            paramsToStore[7] = new SqlParameter("@UserName", SqlDbType.VarChar);
            paramsToStore[7].Value = LoginName;

            paramsToStore[8] = new SqlParameter("@IPAddress", SqlDbType.VarChar);
            paramsToStore[8].Value = HttpContext.Current.Request.UserHostAddress;

            paramsToStore[9] = new SqlParameter("@Compcode", SqlDbType.VarChar);
            paramsToStore[9].Value = ComPcode;

            paramsToStore[10] = new SqlParameter("@EmailId", SqlDbType.VarChar);
            paramsToStore[10].Value = EmailId;

            paramsToStore[11] = new SqlParameter("@RefNo", SqlDbType.VarChar);
            paramsToStore[11].Value = RefNo;


            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "OL_SPinsertIssueChallan", paramsToStore).ToString();



        }
        catch
        {
        }
        return ret.ToString();

    }

    #endregion
    #region Bind Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindIssueChallan(string RefNo)
    {
        DataTable dt = null;
        string str = "OL_SPBindSampleIssue '" + RefNo + "','B'";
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
    #region Save Receiving
    [WebMethod]
    public static string SaveRecChallan(string MainChallanNo, string RecDate, string RecRemarks, string MainId)
    {
        string ret = "0";
        try
        {
            string str = "update Ol_SampleIssue set Rec_Remarks='" + RecRemarks + "',Rec_date='" + RecDate + "' where Id='" + MainId + "'";
            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        }
        catch
        {
        }
        return ret.ToString();

    }

    #endregion
    #region Generate Challan No
    [WebMethod]
    public static string GenerateChallanNo()
    {

        string str = String.Empty;
        string NewRefNo = String.Empty;
        str = "Select dbo.ol_GenrateSampleIssueChallan('B')";
        NewRefNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        return NewRefNo;

    }
    #endregion



}