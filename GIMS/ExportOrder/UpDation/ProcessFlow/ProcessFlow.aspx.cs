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

public partial class ExportOrder_UpDation_ProcessFlow_ProcessFlow : System.Web.UI.Page
{
    #region Load Event
    protected void Page_Load(object sender, EventArgs e)
    {
        string Buyer = null;
        string Style = null;
        string BuyerName = null;
        string StyleNo = null;

        if (Request.QueryString["Buyer"] != null)
            Buyer = Request.QueryString["Buyer"].ToString();

        if (Request.QueryString["Style"] != null)
            Style = Request.QueryString["Style"].ToString();

        if (Request.QueryString["BuyerName"] != null)
            BuyerName = Request.QueryString["BuyerName"].ToString();

        if (Request.QueryString["StyleNo"] != null)
            StyleNo = Request.QueryString["StyleNo"].ToString();


        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadEvent('" + Buyer + "','" + Style + "','" + BuyerName + "','" + StyleNo + "');", true);
    }
    #endregion
    #region Bind All Grid
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static MainProcess[] BindMainTable(string style, string Key_Number)
    {
        string str = "SP_OLProcessFlow " + style + ",'" + Key_Number + "'";

        List<MainProcess> details = new List<MainProcess>();

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            MainProcess Procesdet = new MainProcess();
            Procesdet.ProcessId = dtrow["ProcessID"].ToString().Trim();
            Procesdet.Process = dtrow["Process"].ToString();
            Procesdet.TargetCost = dtrow["TargetCost"].ToString();
            Procesdet.StyleId = dtrow["StyleID"].ToString();
            Procesdet.RowNo = dtrow["RowNumber"].ToString();
            Procesdet.SrNO = dtrow["Srno"].ToString();
            Procesdet.Dependent = dtrow["Dependancy"].ToString();

            details.Add(Procesdet);
        }

        return details.ToArray();
    }

    public class MainProcess
    {
        public string ProcessId { get; set; }
        public string Process { get; set; }
        public string TargetCost { get; set; }
        public string StyleId { get; set; }
        public string RowNo { get; set; }
        public string SrNO { get; set; }
        public string Dependent { get; set; }
    }
    #endregion
    #region Bind Dependant DropDown
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CDependant[] BindDependantDropdown()
    {
        List<CDependant> details = new List<CDependant>();

        string str = string.Empty;
        str = "Select code id, JOB process,* From JobCode Where  Code in(select processcode from ol_ProcessTab ) and ((code in(31,286,1,2) or Process_type in ('Received','Dispatch') ))   Order by 1";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CDependant Procesdet = new CDependant();
            Procesdet.Id = dtrow["id"].ToString();
            Procesdet.Process = dtrow["process"].ToString();
            details.Add(Procesdet);
        }
        return details.ToArray();
    }
    public class CDependant
    {
        public string Id { get; set; }
        public string Process { get; set; }
    }
    #endregion
    #region Save Process Flow
    [WebMethod]
    public static string SaveProcessFlow(GridJdata[] GridJdata,string KeyNo)
    {
        int ret = 0;
        try
        {

            string str = "Delete from ol_processTabKeywise where keyNo='" + KeyNo + "'";
            
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

            foreach (GridJdata row in GridJdata.ToList())
            {

                SqlParameter[] paramsToStore = new SqlParameter[6];

                paramsToStore[0] = new SqlParameter("@ProcessCode", SqlDbType.VarChar);
                paramsToStore[0].Value = row.ProcessId;

                paramsToStore[1] = new SqlParameter("@Process", SqlDbType.VarChar);
                paramsToStore[1].Value = row.Process;

                paramsToStore[2] = new SqlParameter("@TargetCost", SqlDbType.Float);
                paramsToStore[2].Value = row.TargetCost;

                paramsToStore[3] = new SqlParameter("@DependantProcess", SqlDbType.VarChar);
                paramsToStore[3].Value = row.DependantProcess;

                paramsToStore[4] = new SqlParameter("@Style", SqlDbType.Int);
                paramsToStore[4].Value = row.Style;

                paramsToStore[5] = new SqlParameter("@KeyNo", SqlDbType.VarChar);
                paramsToStore[5].Value = row.Key_Number;

                ret = int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "OL_SPInsertProcess", paramsToStore).ToString());
            }
        }
        catch
        {
        }

        return ret.ToString();
    }
    public class GridJdata
    {
        public string RowNo { get; set; }
        public string ProcessId { get; set; }
        public string Process { get; set; }
        public string TargetCost { get; set; }
        public string DependantProcess { get; set; }
        public string Style { get; set; }
        public string Key_Number { get; set; }
    }

    #endregion
    #region BindProcess DropDown
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CProcess[] BindProcessDropdown()
    {
        List<CProcess> details = new List<CProcess>();

        string str = string.Empty; 
        str = "Select code id, JOB process From JobCode Where ProcessFlow = 'Y' or Process_type = 'Dispatch' Order by 2 ";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CProcess Procesdet = new CProcess();
            Procesdet.Id = dtrow["id"].ToString();
            Procesdet.Process = dtrow["process"].ToString();
            details.Add(Procesdet);
        }
        return details.ToArray();
    }
    public class CProcess
    {
        public string Id { get; set; }
        public string Process { get; set; }

    }
    #endregion
    #region BindKey Number DropDown
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CKeyDetail[] BindKeyNoDropdown(string Style)
    {
        List<CKeyDetail> details = new List<CKeyDetail>();


        string str = "  Select eod.KEY_NUMBER, (case when Final_Ship_Date > DATEADD(dd,-(Select top 1 [Days] from ol_ProductionEntrydays),GetDate()) ";
        str += "  then 0 else ShippedStatus end) ShippedStatus from Export_order Eo inner Join Export_Order_Detail EOD on EO.Key_Number = EOD.KEY_NUMBER ";
        str += " where eod.style='" + Style + "' and Job_Buyer='B' Group BY EOD.KEY_NUMBER,Final_Ship_Date,ShippedStatus ";
        //string str = "  Select KEY_NUMBER,ShippedStatus from Export_order  where style='" + Style + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CKeyDetail Keydet = new CKeyDetail();
            Keydet.KeyNO = dtrow["KEY_NUMBER"].ToString();
            Keydet.ShippedStatus = dtrow["ShippedStatus"].ToString();
            details.Add(Keydet);
        }
        return details.ToArray();
    }
    public class CKeyDetail
    {
        public string KeyNO { get; set; }
        public string ShippedStatus { get; set; }
    }
    #endregion

}