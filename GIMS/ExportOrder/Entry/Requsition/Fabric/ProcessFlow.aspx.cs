using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Entry_Requsition_Fabric_ProcessFlow : System.Web.UI.Page
{
    #region Load Event
    protected void Page_Load(object sender, EventArgs e)
    {

        string LoginCompCode = "", LoginCompname = "", LoginUserName = "", Company = "", Factory = "", SoftUserName = "", CompanyUnit = ""
            , PurchaseType = "2", compname = "", UserId = "0", MatType = "F", Style = "0", KeyNo = "";
        if (Session["CookieConnection"] != null)
        {
            LoginCompCode = Session["CookieConnection"].ToString();
            LoginCompname = System.Net.Dns.GetHostName() + "-" + Request.UserHostAddress;
            Company = Session["CompanyID"].ToString();
            Factory = Session["PrmisesID"].ToString();
            SoftUserName = Session["LoginName"].ToString();
            LoginUserName = Environment.UserName;// System.Security.Principal.WindowsIdentity.GetCurrent().Name;

            compname = Session["CompanyName"].ToString();
            CompanyUnit = Session["CompanyUnit"].ToString();
            UserId = Session["UID"].ToString();

            if (Request.QueryString["PurchaseType"] != null)
                PurchaseType = Request.QueryString["PurchaseType"].ToString();

            if (Request.QueryString["MatType"] != null)
                MatType = Request.QueryString["MatType"].ToString();

            if (Request.QueryString["Style"] != null)
                Style = Request.QueryString["Style"].ToString();

            if (Request.QueryString["KeyNo"] != null)
                KeyNo = Request.QueryString["KeyNo"].ToString();

        }


        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + LoginCompCode + "','" + LoginCompname
            + "','" + LoginUserName + "','" + Company + "' ,'" + Factory + "','" + SoftUserName + "' ,'" + PurchaseType
            + "' ,'" + UserId + "','" + MatType + "','" + compname + "' ,'" + CompanyUnit + "' ,'" + Style + "','" + KeyNo + "');", true);

    }
    #endregion
    #region Generate Challan No
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GenerateReqNo(string CompCode, string PurchaseType, string process, string MatType)
    {
        string str = String.Empty;
        string NewReqNO = String.Empty;
        str = "Select dbo.OL_Fun_GenerateReQNo('" + CompCode + "','" + PurchaseType + "','" + process + "','" + MatType + "')";
        NewReqNO = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
        return NewReqNO;
    }
    #endregion
    #region All DropDown Bind
    #region Bind:Buyer
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindBuyer(string Filtertext, string Compcode, string MatType)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            string strbind = "sp_PopulateBuyer_Req '" + Filtertext + "','" + MatType + "'  ,'" + Compcode + "'";
            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon user = new CCommon();
                    user.DataId = dtrow["Id"].ToString();
                    user.DataValue = dtrow["Buyer"].ToString();
                    details.Add(user);
                }
            }
        }
        return details.ToArray();
    }

    #endregion
    #region Bind:ReqNo
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindReqNo(string StyleId, string KeyNo)
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = " Select Distinct R.Req_no ";
            str += " From Req_fab R Inner Join EXPORT_ORDER EO on R.Key_Number = EO.KEY_NUMBER  ";
            str += " Where IsNull(R.Process_Attach,'') In ('', 'P', 'Y')  ";
            str += " And R.Process <> 'Grey'  ";
            str += " And Len(R.Req_no) = 10  ";
            str += " And Isnull(Main_req_No,'') = ''  ";
            str += " And IsNull(QtyApproval,0) <> 7  ";
            str += " and EO.ShippedStatus = 0 ";
            str += " and R.Req_date >= CONVERT(varchar,DateAdd(m,-6,GETDATE()),106) ";
            str += " and ('" + StyleId + "'=0 or  R.Style='" + StyleId + "' )";
            str += " and ('" + KeyNo + "'='' or R.Key_Number='" + KeyNo + "') ";
            str += " ORDER BY 1 desc ";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon Style = new CCommon();
                    Style.DataId = dtrow["Req_no"].ToString();
                    Style.DataValue = dtrow["Req_no"].ToString();
                    details.Add(Style);
                }
            }
        }
        return details.ToArray();
    }

    #endregion
    #region Bind:Process
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindProcess(string Search, string IDVal, string BindType)
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();
        string str = "";

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            if (BindType == "1")
            {
                str = " Select Process_Type from Process where Process_Type <> 'Grey' Order by Process_Type ";
            }
            else
            {
                str = " Select Process_Type from Process Order by Process_Type ";
            }
            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon Style = new CCommon();
                    Style.DataId = dtrow["Process_Type"].ToString();
                    Style.DataValue = dtrow["Process_Type"].ToString();
                    details.Add(Style);
                }
            }
        }
        return details.ToArray();
    }
    #endregion
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindPrint(string Search, string IDVal)
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            // string str = " Select Id,Name From Colour order by Name";

            string str = " Select * from ( ";
            str += " Select top 50 id,[Print] from [Print] where [Print] Like '%" + Search + "%' ";
            str += "  Union All";
            str += " Select  id,[Print]  from [Print] where id in (Select item from dbo.Split('" + IDVal + "',','))) d ORder By 2 ";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon Style = new CCommon();
                    Style.DataId = dtrow["ID"].ToString();
                    Style.DataValue = dtrow["Print"].ToString();
                    details.Add(Style);
                }
            }
        }
        return details.ToArray();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindColour(string Search, string IDVal)
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            // string str = " Select Id,Name From Colour order by Name";

            string str = " Select * from ( ";
            str += " Select top 50 id,Name from [COLOUR] where Name Like '%" + Search + "%' ";
            str += "  Union All";
            str += " Select  id,Name from [COLOUR] where id in (Select item from dbo.Split('" + IDVal + "',','))) d ORder By 2 ";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon Style = new CCommon();
                    Style.DataId = dtrow["ID"].ToString();
                    Style.DataValue = dtrow["Name"].ToString();
                    details.Add(Style);
                }
            }
        }
        return details.ToArray();
    }

    #region Bind:PO From
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindPOFrom()
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = " Select Compcode ID,Premises from Premises where delv_at='Y' ";
            str += " and GroupCompanyId =(select GroupCompanyId from Premises where Compcode='GG239') Order by Premises ";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon Style = new CCommon();
                    Style.DataId = dtrow["ID"].ToString();
                    Style.DataValue = dtrow["Premises"].ToString();
                    details.Add(Style);
                }
            }
        }
        return details.ToArray();
    }
    #endregion
    #region Bind:Flow Template Name
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindFlowTemplateName(string Req_No)
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = " Sp_BindProcessFlowData 4,'" + Req_No + "'";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon Style = new CCommon();
                    Style.DataId = dtrow["ProcessCode"].ToString();
                    Style.DataValue = dtrow["ProcessCode"].ToString();
                    details.Add(Style);
                }
            }
        }
        return details.ToArray();
    }
    #endregion
    public class CCommon
    {

        public string DataId { get; set; }
        public string DataValue { get; set; }
    }
    #endregion
    #region Bind:Requision Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindGrid(string BindType, string Req_No, string KeyNo, string FabricID, string PrintID, string ColorID, string QualityID, string Process)
    {
        DataTable dt = new DataTable();
        string str = "";
        str = "   Sp_BindProcessFlowData " + BindType + ",'" + Req_No + "','" + KeyNo + "','" + FabricID + "','" + PrintID + "','" + ColorID + "','" + QualityID + "','" + Process + "' ";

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
    #region Check Session
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CountSession()
    {

        string retVal = "1";

        if (HttpContext.Current.Session.Count == 0)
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
    #region Bind:Yarn Detail
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindYarnFabric()
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = " Select ID,Fabric from fabric order by Fabric";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon Style = new CCommon();
                    Style.DataId = dtrow["ID"].ToString();
                    Style.DataValue = dtrow["Fabric"].ToString();
                    details.Add(Style);
                }
            }
        }
        return details.ToArray();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindQuality(string Fabric)
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = " Select ID,Quality from Quality where Fabric= '" + Fabric + "'";
            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon Style = new CCommon();
                    Style.DataId = dtrow["ID"].ToString();
                    Style.DataValue = dtrow["Quality"].ToString();
                    details.Add(Style);
                }
            }
        }
        return details.ToArray();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindYarnProcess(string ProcessTempname, string BindType)
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            if (BindType == "1")
                str = " Select Process from ProcessFlow_Template where ProcessCode='" + ProcessTempname + "'order by id";
            else
                str = "Select  Process from ProcessFlow_Template where Process in('Grey','DYED') group by Process  order by Process";


            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon Style = new CCommon();
                    Style.DataId = dtrow["Process"].ToString().ToUpper();
                    Style.DataValue = dtrow["Process"].ToString();
                    details.Add(Style);
                }
            }
        }
        return details.ToArray();
    }
    #endregion
    #region Save Process Flow Yarn Record
    [WebMethod]
    public static string SaveRecord(GridJdataProcessflow[] GridJdataProcessflow, string CompCode, string CUserName, string SoftUserName, string Factory, string Company, string CompName, string CompanyName, string CompanyUnit

        )
    {
        int ret = 0;
        int CountYarnDel = 0;
        try
        {
            string strDel = "Delete from ProcessFlow where key_number='" + GridJdataProcessflow[0].Key_Number + "' and  req_no='" + GridJdataProcessflow[0].Req_No + "'";
            strDel += " and req_fabric='" + GridJdataProcessflow[0].Req_Fabric + "' and Req_Print ='" + GridJdataProcessflow[0].Req_Print + "'";
            strDel += "  and Req_Colour ='" + GridJdataProcessflow[0].Req_Colour + "' and Req_Quality  ='" + GridJdataProcessflow[0].Req_Quality + "' ";


            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strDel);


            foreach (GridJdataProcessflow row in GridJdataProcessflow.ToList())
            {
                SqlParameter[] paramsToStore = new SqlParameter[25];

                paramsToStore[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                paramsToStore[0].Value = row.Key_Number;

                paramsToStore[1] = new SqlParameter("@ProcessCode", SqlDbType.VarChar);
                paramsToStore[1].Value = row.ProcessCode.Trim();

                paramsToStore[2] = new SqlParameter("@Process", SqlDbType.VarChar);
                paramsToStore[2].Value = row.Process;

                paramsToStore[3] = new SqlParameter("@Wastage", SqlDbType.VarChar);
                paramsToStore[3].Value = row.Wastage;

                paramsToStore[4] = new SqlParameter("@Width", SqlDbType.VarChar);
                paramsToStore[4].Value = row.Width;

                paramsToStore[5] = new SqlParameter("@Colour", SqlDbType.VarChar);
                paramsToStore[5].Value = row.Colour;

                paramsToStore[6] = new SqlParameter("@grn_Req", SqlDbType.VarChar);
                paramsToStore[6].Value = (row.grn_Req.ToUpper() == "TRUE" ? "Y" : "N");

                paramsToStore[7] = new SqlParameter("@Total_Qty", SqlDbType.VarChar);
                paramsToStore[7].Value = row.Total_Qty;

                paramsToStore[8] = new SqlParameter("@Req_Qty", SqlDbType.VarChar);
                paramsToStore[8].Value = row.Req_Qty;

                paramsToStore[9] = new SqlParameter("@Fin_Width", SqlDbType.VarChar);
                paramsToStore[9].Value = row.Fin_Width;

                paramsToStore[10] = new SqlParameter("@Fab_Type", SqlDbType.VarChar);
                paramsToStore[10].Value = row.Fab_Type;

                paramsToStore[11] = new SqlParameter("@Print", SqlDbType.VarChar);
                paramsToStore[11].Value = row.Print;

                paramsToStore[12] = new SqlParameter("@Req_No", SqlDbType.VarChar);
                paramsToStore[12].Value = row.Req_No;

                paramsToStore[13] = new SqlParameter("@New_Req_no", SqlDbType.VarChar);
                paramsToStore[13].Value = row.New_Req_no;

                paramsToStore[14] = new SqlParameter("@Req_Fabric", SqlDbType.VarChar);
                paramsToStore[14].Value = row.Req_Fabric;

                paramsToStore[15] = new SqlParameter("@Req_Print", SqlDbType.VarChar);
                paramsToStore[15].Value = row.Req_Print;

                paramsToStore[16] = new SqlParameter("@Req_Colour", SqlDbType.VarChar);
                paramsToStore[16].Value = row.Req_Colour;

                paramsToStore[17] = new SqlParameter("@Req_Quality", SqlDbType.VarChar);
                paramsToStore[17].Value = row.Req_Quality;

                paramsToStore[18] = new SqlParameter("@Old_Print", SqlDbType.VarChar);
                paramsToStore[18].Value = row.Old_Print;

                paramsToStore[19] = new SqlParameter("@Old_Colour", SqlDbType.VarChar);
                paramsToStore[19].Value = row.Old_Colour;

                paramsToStore[20] = new SqlParameter("@Yarn_Process", SqlDbType.VarChar);
                paramsToStore[20].Value = (row.Process.ToUpper() == "GREY" ? "1" : "0");

                paramsToStore[21] = new SqlParameter("@Cost", SqlDbType.VarChar);
                paramsToStore[21].Value = row.Cost;

                paramsToStore[22] = new SqlParameter("@Delv_at", SqlDbType.VarChar);
                paramsToStore[22].Value = row.Delv_at;

                paramsToStore[23] = new SqlParameter("@Yarn_Process_Data", SqlDbType.VarChar);
                paramsToStore[23].Value = (row.YarnDetail == "" ? "0" : "1");

                paramsToStore[24] = new SqlParameter("@ReqdDays", SqlDbType.Float);
                paramsToStore[24].Value = (row.ReqdDays == "" ? "0" : row.ReqdDays);


                ret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Ol_SaveProcessFlow", paramsToStore);

                string[] Splitdet = row.YarnDetail.Split('@');

                if (Splitdet[0] == "")
                    continue;


                string[] FirstItemsDet = Splitdet[0].Split('~');
                if (CountYarnDel == 0)
                {
                    string strDelYarn = "Delete from ProcessFlow_Yarn where key_number='" + FirstItemsDet[0] + "' and  req_no='" + row.Req_No + "'";
                    strDelYarn += " and req_fabric='" + row.Req_Fabric + "' and Req_Print ='" + row.Req_Print + "'";
                    strDelYarn += "  and Req_Colour ='" + row.Req_Colour + "' and Req_Quality  ='" + row.Req_Quality + "' ";

                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strDelYarn);
                }

                CountYarnDel += 1;

                for (var j = 0; j < Splitdet.Length; j++)
                {
                    string[] ItemsDet = Splitdet[j].Split('~');

                    string Key_Number = ItemsDet[0];
                    string ProcessCode = ItemsDet[1];
                    string Req_No = ItemsDet[2];
                    string Req_Fabric = ItemsDet[3];
                    string Req_Print = ItemsDet[4];
                    string Req_Colour = ItemsDet[5];
                    string Req_Quality = ItemsDet[6];
                    string Fabric = ItemsDet[7];
                    string Print = ItemsDet[8];
                    string Colour = ItemsDet[9];
                    string Quality = ItemsDet[10];
                    string Yarn_per = ItemsDet[11];
                    string Cost = ItemsDet[12];
                    string Process = ItemsDet[13];
                    string ProcessFlow_Process = ItemsDet[14];
                    string FabricId = ItemsDet[7];
                    string PrintId = ItemsDet[8];
                    string ColourId = ItemsDet[9];
                    string QualityId = ItemsDet[10];
                    string Processval = ItemsDet[13];
                    string UsedByVendor = ItemsDet[15];

                    SqlParameter[] paramsToStoreYarn = new SqlParameter[16];

                    paramsToStoreYarn[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                    paramsToStoreYarn[0].Value = Key_Number;

                    paramsToStoreYarn[1] = new SqlParameter("@ProcessCode", SqlDbType.VarChar);
                    paramsToStoreYarn[1].Value = ProcessCode.Trim();

                    paramsToStoreYarn[2] = new SqlParameter("@Req_No", SqlDbType.VarChar);
                    paramsToStoreYarn[2].Value = row.Req_No;

                    paramsToStoreYarn[3] = new SqlParameter("@Req_Fabric", SqlDbType.VarChar);
                    paramsToStoreYarn[3].Value = Req_Fabric;

                    paramsToStoreYarn[4] = new SqlParameter("@Req_Print", SqlDbType.VarChar);
                    paramsToStoreYarn[4].Value = Req_Print;

                    paramsToStoreYarn[5] = new SqlParameter("@Req_Colour", SqlDbType.VarChar);
                    paramsToStoreYarn[5].Value = Req_Colour;

                    paramsToStoreYarn[6] = new SqlParameter("@Req_Quality", SqlDbType.VarChar);
                    paramsToStoreYarn[6].Value = Req_Quality;

                    paramsToStoreYarn[7] = new SqlParameter("@Fabric", SqlDbType.VarChar);
                    paramsToStoreYarn[7].Value = Fabric;

                    paramsToStoreYarn[8] = new SqlParameter("@Print", SqlDbType.VarChar);
                    paramsToStoreYarn[8].Value = Print;

                    paramsToStoreYarn[9] = new SqlParameter("@Colour", SqlDbType.VarChar);
                    paramsToStoreYarn[9].Value = Colour;

                    paramsToStoreYarn[10] = new SqlParameter("@Quality", SqlDbType.VarChar);
                    paramsToStoreYarn[10].Value = Quality;

                    paramsToStoreYarn[11] = new SqlParameter("@Yarn_per", SqlDbType.VarChar);
                    paramsToStoreYarn[11].Value = Yarn_per;

                    paramsToStoreYarn[12] = new SqlParameter("@Cost", SqlDbType.VarChar);
                    paramsToStoreYarn[12].Value = Cost;

                    paramsToStoreYarn[13] = new SqlParameter("@Process", SqlDbType.VarChar);
                    paramsToStoreYarn[13].Value = Process;

                    paramsToStoreYarn[14] = new SqlParameter("@ProcessFlow_Process", SqlDbType.VarChar);
                    paramsToStoreYarn[14].Value = ProcessFlow_Process;

                    paramsToStoreYarn[15] = new SqlParameter("@UsedByVendor", SqlDbType.VarChar);
                    paramsToStoreYarn[15].Value = UsedByVendor;


                    ret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Ol_SaveYarnCompositionProcessFlow", paramsToStoreYarn);

                }

            }

            string StrFLow = "";

            if (GridJdataProcessflow[0].Item == "Fabric")
            {
                StrFLow = "SP_Save_Process_Flow_Fabric '" + GridJdataProcessflow[0].Req_No + "','" + GridJdataProcessflow[0].Compcode + "'";
                StrFLow += " ,'" + GridJdataProcessflow[0].BuyerId + "','" + GridJdataProcessflow[0].StyleID + "','" + GridJdataProcessflow[0].Key_Number + "'";
                StrFLow += " ,'" + GridJdataProcessflow[0].Req_Fabric + "','" + GridJdataProcessflow[0].Req_Print + "','" + GridJdataProcessflow[0].Req_Colour + "'";
                StrFLow += " ,'" + GridJdataProcessflow[0].Req_Quality + "' ,'" + GridJdataProcessflow[0].UOM + "'";
                StrFLow += " ,'" + GridJdataProcessflow[0].MainProcess + "','" + GridJdataProcessflow[0].ProcessWF + "','" + GridJdataProcessflow[0].MainProcessType + "'";
                StrFLow += " ,'" + GridJdataProcessflow[0].ProcessCode.Trim() + "','" + SoftUserName + "','" + GridJdataProcessflow[0].ProcessCode.Trim() + "'";
            }
            else
            {

                string strProcessYarn = "OL_UpdateYarnProcess '" + GridJdataProcessflow[0].Req_No + "','" + GridJdataProcessflow[0].Req_Fabric + "'";
                strProcessYarn += " ,'" + GridJdataProcessflow[0].Req_Print + "','" + GridJdataProcessflow[0].Req_Colour + "','" + GridJdataProcessflow[0].Req_Quality + "'";

                ret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strProcessYarn);


                StrFLow = "SP_Save_Process_Flow_Yarn '" + GridJdataProcessflow[0].Req_No + "','" + GridJdataProcessflow[0].Compcode + "','" + GridJdataProcessflow[0].BuyerId + "'";
                StrFLow += "  ,'" + GridJdataProcessflow[0].StyleID + "','" + GridJdataProcessflow[0].Key_Number + "'";
                StrFLow += " ,'" + GridJdataProcessflow[0].Req_Fabric + "','" + GridJdataProcessflow[0].Req_Print + "','" + GridJdataProcessflow[0].Req_Colour + "'";
                StrFLow += " ,'" + GridJdataProcessflow[0].Req_Quality + "' ,'" + GridJdataProcessflow[0].UOM + "'";
                StrFLow += " ,'" + GridJdataProcessflow[0].MainProcess + "','" + GridJdataProcessflow[0].ProcessWF + "','" + GridJdataProcessflow[0].MainProcessType + "'";
                StrFLow += " ,'" + GridJdataProcessflow[0].ProcessCode.Trim() + "','" + SoftUserName + "','" + GridJdataProcessflow[0].ProcessCode.Trim() + "'";
            }


            ret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrFLow);


            string str = "Sp_Ol_GenrateMaterialRequirment '" + GridJdataProcessflow[0].Key_Number + "','F'";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        }
        catch
        {
        }


        return ret.ToString();
    }
    public class GridJdataProcessflow
    {
        public string Key_Number { get; set; }
        public string ProcessCode { get; set; }
        public string Process { get; set; }
        public string Wastage { get; set; }
        public string Width { get; set; }
        public string Colour { get; set; }
        public string grn_Req { get; set; }
        public string Total_Qty { get; set; }
        public string Req_Qty { get; set; }
        public string Fin_Width { get; set; }
        public string Fab_Type { get; set; }
        public string Print { get; set; }
        public string Req_No { get; set; }
        public string New_Req_no { get; set; }
        public string Req_Fabric { get; set; }
        public string Req_Print { get; set; }
        public string Req_Colour { get; set; }
        public string Req_Quality { get; set; }
        public string Old_Print { get; set; }
        public string Old_Colour { get; set; }
        public string Yarn_Process { get; set; }
        public string ReqdDays { get; set; }
        public string Cost { get; set; }
        public string Delv_at { get; set; }
        public string Yarn_Process_Data { get; set; }
        public string YarnDetail { get; set; }
        public string BuyerId { get; set; }
        public string StyleID { get; set; }
        public string UOM { get; set; }
        public string ProcessWF { get; set; }
        public string MainProcess { get; set; }
        public string MainProcessType { get; set; }
        public string Item { get; set; }
        public string Compcode { get; set; }
    }

    #endregion
    #region Save Requisition Record
    [WebMethod]
    public static string SaveReqRecord(GridJdataRequisition[] GridJdataRequisition, string CompCode, string CUserName, string SoftUserName, string Factory, string Company, string CompName, string CompanyName, string CompanyUnit

        )
    {
        int ret = 0;
        try
        {


            foreach (GridJdataRequisition row in GridJdataRequisition.ToList())
            {
                SqlParameter[] paramsToStore = new SqlParameter[14];

                paramsToStore[0] = new SqlParameter("@Col_Req_no", SqlDbType.VarChar);
                paramsToStore[0].Value = row.Req_no;

                paramsToStore[1] = new SqlParameter("@Col_CompCode", SqlDbType.VarChar);
                paramsToStore[1].Value = CompCode;

                paramsToStore[2] = new SqlParameter("@Col_Buy_Save", SqlDbType.VarChar);
                paramsToStore[2].Value = row.BuyerId;

                paramsToStore[3] = new SqlParameter("@Col_Sty_Save", SqlDbType.VarChar);
                paramsToStore[3].Value = row.StyleID;

                paramsToStore[4] = new SqlParameter("@Col_Key_Save", SqlDbType.VarChar);
                paramsToStore[4].Value = row.Key_Number;

                paramsToStore[5] = new SqlParameter("@Col_Fab_Save", SqlDbType.VarChar);
                paramsToStore[5].Value = row.FabID;

                paramsToStore[6] = new SqlParameter("@Col_Prn_Save", SqlDbType.VarChar);
                paramsToStore[6].Value = row.PrintID;

                paramsToStore[7] = new SqlParameter("@Col_Clr_Save", SqlDbType.VarChar);
                paramsToStore[7].Value = row.ColourID;

                paramsToStore[8] = new SqlParameter("@Col_Qul_Save", SqlDbType.VarChar);
                paramsToStore[8].Value = row.QualityID;

                paramsToStore[9] = new SqlParameter("@Col_UOM_Save", SqlDbType.VarChar);
                paramsToStore[9].Value = row.UOM;

                paramsToStore[10] = new SqlParameter("@Col_Process_Save", SqlDbType.VarChar);
                paramsToStore[10].Value = row.Process;

                paramsToStore[11] = new SqlParameter("@Col_ProcessWf_Save", SqlDbType.VarChar);
                paramsToStore[11].Value = row.ProcessWF;

                paramsToStore[12] = new SqlParameter("@Col_ProcessType", SqlDbType.VarChar);
                paramsToStore[12].Value = row.ProcessType.Trim();

                paramsToStore[13] = new SqlParameter("@Col_ProcessCode", SqlDbType.VarChar);
                paramsToStore[13].Value = row.ProcessCode.Trim();


                ret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_Save_Process_Flow_Main", paramsToStore);



            }

        }
        catch
        {
        }


        return ret.ToString();
    }
    public class GridJdataRequisition
    {
        public string Req_no { get; set; }
        public string BuyerId { get; set; }
        public string StyleID { get; set; }
        public string Key_Number { get; set; }
        public string FabID { get; set; }
        public string PrintID { get; set; }
        public string ColourID { get; set; }
        public string QualityID { get; set; }
        public string UOM { get; set; }
        public string Process { get; set; }
        public string ProcessWF { get; set; }
        public string ProcessType { get; set; }
        public string ProcessCode { get; set; }

    }

    #endregion
    #region Check Requisition Lock
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CheckReqLock(string Compcode, string ReqNo, string MatType)
    {
        string str = "";
        string CountRec = "0";
        string AlertMsg = "";
        if (MatType == "F")
            str = "select count(*) Count from Req_Fab where Req_No='" + ReqNo + "' and QtyApproval=7";
        else
            str = "select count(*) Count from Req_Acc where Req_No='" + ReqNo + "' and QtyApproval=7";

        CountRec = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();


        if (CountRec == "0")
        {
            if (MatType == "F")
                str = "Select Distinct Req_NO, Width,ACP_Width   From Req_Fab  Where CompCode = '" + Compcode + "' ";
            str += " And Not Isnull(ACP_Width_Confirm, '') In ('Y','') And Req_no >= '" + ReqNo + "'";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0]["Width"].ToString() != "" && dt.Rows[0]["ACP_Width"].ToString() != "" && dt.Rows[0]["Width"].ToString() != dt.Rows[0]["ACP_Width"].ToString())
                {
                    AlertMsg = "Requisition NO ( " + ReqNo + " )  Are Pending For Confirmation of Cuttable Width.\n\n Width:-" + dt.Rows[0]["Width"].ToString() + " \n";
                    AlertMsg += " ACP Width :- " + dt.Rows[0]["ACP_Width"].ToString();

                }
                else if (dt.Rows[0]["Width"].ToString() == "")
                {
                    AlertMsg = "Requisition NO ( " + ReqNo + " )  Are Pending For Confirmation of Cuttable Width. \n\n";
                    AlertMsg += " ACP Width :- " + dt.Rows[0]["ACP_Width"].ToString();
                }
                else if (dt.Rows[0]["ACP_Width"].ToString() == "")
                {
                    AlertMsg = "Requisition NO ( " + ReqNo + " )  Are Pending For Confirmation of Cuttable Width.\n\n Width:-" + dt.Rows[0]["Width"].ToString() + " ";
                }
            }
        }
        else
        {
            AlertMsg = "Given Below Requisition Are Locked Due To (Extra %).";
        }
        return AlertMsg;
    }
    #endregion
    #region Bind:Req Remarks
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindReqRemarks(string Req_No, string Compcode)
    {
        DataTable dt = new DataTable();
        string strRemarks = "";//and CompCode='" + Compcode + "' 
        string str = " Select isnull(Remark,'') Remark from  req_remark  where Req_no = '" + Req_No + "' and FabAcc='Fabric' ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
            strRemarks = dt.Rows[0]["Remark"].ToString();

        return strRemarks;
    }

    #endregion
    #region Save Requisition Remarks
    [WebMethod]
    public static string SaveReqRemarks(string CompCode, string CUserName, string SoftUserName, string Factory, string Company, string CompName, string CompanyName, string CompanyUnit, string ReqRemarks, string ReqNo

        )
    {
        int ret = 0;
        ReqNo = ReqNo.Trim();

        string strQuery = "";
        strQuery = " if exists(Select Remark from  req_remark  where Req_no = '" + ReqNo + "' and FabAcc='Fabric')";
        strQuery += " update req_remark set Remark='" + ReqRemarks.Replace("'", "''") + "' where Req_no = '" + ReqNo + "' and FabAcc='Fabric'";
        strQuery += " else ";
        strQuery += "  begin";
        strQuery += " insert into req_remark(REQ_NO,remark,FabAcc,Against,CompCode)	";
        strQuery += "  values('" + ReqNo + "','" + ReqRemarks.Replace("'", "''") + "','Fabric','0','" + CompCode + "')";
        strQuery += " end";

        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strQuery);


        return ret.ToString();

    }
    #endregion
    #region Bind:Style
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindStyle(string Filtertext, string BuyerId, string MatType, string Compcode)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            string strbind = "sp_PopulateStyleNo_Req '" + BuyerId + "','" + Filtertext + "','" + MatType + "','" + Compcode + "'  ";
            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon Style = new CCommon();
                    Style.DataId = dtrow["Id"].ToString();
                    Style.DataValue = dtrow["StyleNo"].ToString();
                    details.Add(Style);
                }
            }
        }
        return details.ToArray();
    }
    #endregion
    #region Bind:Key  Number
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindKeyNumber(string Filtertext, string BuyerId, string StyleIds, string MatType, string Compcode)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strbind = "sp_PopulateKeyNumber_Req '" + BuyerId + "','" + StyleIds + "','" + MatType + "','" + Filtertext + "','" + Compcode + "'  ";
            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon Style = new CCommon();
                    Style.DataId = dtrow["Key_Number"].ToString();
                    Style.DataValue = dtrow["Key_Number"].ToString();
                    details.Add(Style);
                }
            }
        }
        return details.ToArray();
    }
    #endregion
    #region Bind:Requisition  Summary
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindReqSummary(string Req_No, string StyleId, string Compcode, string KeyNo)
    {
        DataTable dt = new DataTable();

        string str = "SP_ReqSummary '" + StyleId + "','" + Req_No + "','" + KeyNo + "'";

        // string str = "SP_ReqSummary";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        StringBuilder st = new StringBuilder();

        // st.AppendLine(" <label id='LblMainHead'> Requisition Summary</label>");

        st.AppendLine("  <table id='Tblmain'  border='0' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='width: 97%;font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse; '> ");
        st.AppendLine("<tr id='TRHeader' style='Display:none'>");
        st.AppendLine("<td align='center' colspan='11' style='font-weight:bold;font-size:15px;'>Requisition Summary</td>");
        st.AppendLine("</tr> ");

        st.AppendLine(" <tr style='background-color: #C0C0C0;border-bottom: 2px solid #000;' class='tablehead'> ");

        st.AppendLine(" <th align='left' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;' rowspan='2'>Main Req.#</th>");

        st.AppendLine("<th align='left' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;min-width:200px; width=200px' rowspan='2'>Item</th>");

        st.AppendLine("<th align='left' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;min-width:20px; width=220px' rowspan='2'>UOM</th>");


        st.AppendLine("<th align='left' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black; width=60px' rowspan='2'>Process</th>");



        st.AppendLine("<th align='center' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black; width:60px' colspan='2'>Loss</th>");

        st.AppendLine("<th align='right' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black; width:60px' rowspan='2'>Total Required</th>");

        st.AppendLine("<th align='left' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;' rowspan='2'>Req.#</th>");

        st.AppendLine("<th align='left' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;' rowspan='2'>Sub Item</th>");

        st.AppendLine("<th align='left' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;' rowspan='2'>Process</th>");

        st.AppendLine("<th align='left' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;' rowspan='2'>Yarn%</th>");

        st.AppendLine("<th align='right' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;' rowspan='2'>Req Qty</th>");

        st.AppendLine("<th align='right' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;' rowspan='2'>PO Qty</th>");

        st.AppendLine("<th align='right' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;' rowspan='2'>Rec. Qty</th>");

        st.AppendLine("<th align='right' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;' rowspan='2'>Rate</th>");

        st.AppendLine("</tr> ");

        st.AppendLine("<tr style='background-color: #C0C0C0;border-bottom: 2px solid #000;' class='tablehead'>");
        st.AppendLine("<th align='right' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;'>%</th>");
        st.AppendLine("<th align='right' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;'>Qty</th>");

        st.AppendLine("</tr>");


        string MainProcess = "", MainReqNO = "", MainItem = "", MainUOM = ""; int CountReqNoSpan = 0, CountProcessSpan = 0, CountItemSpan = 0, CountUOMSpan = 0;

        for (int k = 0; k < dt.Rows.Count; k++)
        {
            st.AppendLine("<tr> ");

            if (MainReqNO != dt.Rows[k]["Req_No"].ToString())
            {
                st.Replace("ReqnoSpan", "rowspan='" + CountReqNoSpan + "'");
                CountReqNoSpan = 0;
                if (dt.Rows[k]["Req_No"].ToString() != "")
                {
                    st.AppendLine("<td style='border: 1px solid black;' ReqnoSpan><span onclick='OpenReqReport(\"" + dt.Rows[k]["Req_No"].ToString() + "\");' >");
                    st.AppendLine("<a href='javascript:void(0);' name='AncherReq' class='AncherTagClass'>" + dt.Rows[k]["Req_No"].ToString() + "</a></span></td>");
                }
                else
                    st.AppendLine("<td style='border: 1px solid black;' ReqnoSpan>" + dt.Rows[k]["Req_No"].ToString() + "</td>");
            }

            if (MainItem != dt.Rows[k]["Item"].ToString())
            {
                st.Replace("ItemSpan", "rowspan='" + CountItemSpan + "'");
                CountItemSpan = 0;

                st.AppendLine("<td style='border: 1px solid black;' ItemSpan>" + dt.Rows[k]["Item"].ToString() + "</td>");

            }

            if (MainUOM != dt.Rows[k]["Units"].ToString() || dt.Rows[k]["Units"].ToString() == "")
            {
                st.Replace("UOMSpan", "rowspan='" + CountUOMSpan + "'");
                CountUOMSpan = 0;

                st.AppendLine("<td style='border: 1px solid black;' UOMSpan>" + dt.Rows[k]["Units"].ToString() + "</td>");

            }


            if (MainProcess != dt.Rows[k]["Req_Process"].ToString())
            {

                st.Replace("ProcessSpan", "rowspan='" + CountProcessSpan + "'");
                CountProcessSpan = 0;

                // st.AppendLine("<td style='border: 1px solid black;' ProcessSpan>" + dt.Rows[k]["Req_No"].ToString() + "</td>");
                // st.AppendLine("<td style='border: 1px solid black;' ProcessSpan>" + dt.Rows[k]["Item"].ToString() + "</td>");
                st.AppendLine("<td style='border: 1px solid black;' ProcessSpan>" + dt.Rows[k]["Req_Process"].ToString() + "</td>");

            }

            st.AppendLine("<td style='border: 1px solid black;text-align:right'>" + (dt.Rows[k]["WastagePer"].ToString() == "0" ? "" : dt.Rows[k]["WastagePer"].ToString()) + "</td>");
            st.AppendLine("<td style='border: 1px solid black;text-align:right'>" + (dt.Rows[k]["WastageQty"].ToString() == "0" ? "" : dt.Rows[k]["WastageQty"].ToString()) + "</td>");

            st.AppendLine("<td style='border: 1px solid black;text-align:right'>" + dt.Rows[k]["TotalReq"].ToString() + "</td>");


            CountReqNoSpan += 1;
            CountItemSpan += 1;
            CountProcessSpan += 1;
            CountUOMSpan += 1;

            MainItem = dt.Rows[k]["Item"].ToString();
            MainReqNO = dt.Rows[k]["Req_No"].ToString();
            MainProcess = dt.Rows[k]["Req_Process"].ToString();
            MainUOM = dt.Rows[k]["Units"].ToString();



            //if (dt.Rows[k]["SubReqNo"].ToString() != "")
            //{
            //    st.AppendLine("<td style='border: 1px solid black;'><span onclick='OpenReqReport(\"" + dt.Rows[k]["SubReqNo"].ToString() + "\");' >");
            //    st.AppendLine("<a href='javascript:void(0);'>" + dt.Rows[k]["SubReqNo"].ToString() + "</a></span></td>");
            //}          
            //else
            //    st.AppendLine("<td style='border: 1px solid black;'>" + dt.Rows[k]["SubReqNo"].ToString() + "</td>");


            if (dt.Rows[k]["Req_Process"].ToString() != "Grey")
                st.AppendLine("<td style='border: 1px solid black;'>" + dt.Rows[k]["SubReqNo"].ToString() + "</td>");
            else
                st.AppendLine("<td style='border: 1px solid black;'></td>");

            if (dt.Rows[k]["Item"].ToString() == dt.Rows[k]["SubItem"].ToString() && dt.Rows[k]["Req_Process"].ToString() == dt.Rows[k]["Process"].ToString())
            {
                st.AppendLine("<td style='border: 1px solid black;'></td>");
                st.AppendLine("<td style='border: 1px solid black;'></td>");
            }
            else
            {
                st.AppendLine("<td style='border: 1px solid black;'>" + dt.Rows[k]["SubItem"].ToString() + "</td>");
                st.AppendLine("<td style='border: 1px solid black;'>" + dt.Rows[k]["Process"].ToString() + "</td>");
            }
            st.AppendLine("<td style='border: 1px solid black;text-align:right'>" + dt.Rows[k]["Yarnper"].ToString() + "</td>");

           // if (dt.Rows[k]["Req_Process"].ToString() != "Grey")
                st.AppendLine("<td style='border: 1px solid black;text-align:right'>" + dt.Rows[k]["ReqQty"].ToString() + "</td>");
            //else
            //    st.AppendLine("<td style='border: 1px solid black;text-align:right'></td>");

           // if (dt.Rows[k]["Req_Process"].ToString() != "Grey")
                st.AppendLine("<td style='border: 1px solid black;text-align:right'>" + dt.Rows[k]["POQTY"].ToString() + "</td>");
            //else
            //    st.AppendLine("<td style='border: 1px solid black;text-align:right'></td>");

            float GrnQty = dt.Rows[k]["GRNQTY"].ToString() == "" ? 0 : float.Parse(dt.Rows[k]["GRNQTY"].ToString());
            st.AppendLine("<td style='border: 1px solid black;text-align:right'>" + GrnQty.ToString("######") + "</td>");
            if (dt.Rows[k]["Req_Process"].ToString() != "Grey")
                st.AppendLine("<td style='border: 1px solid black;text-align:right'>" + dt.Rows[k]["Rate"].ToString() + "</td>");
            else
                st.AppendLine("<td style='border: 1px solid black;text-align:right'></td>");
            st.AppendLine(" </tr>");

        }

        st.Replace("ReqnoSpan", "rowspan='" + CountReqNoSpan + "'");
        st.Replace("ItemSpan", "rowspan='" + CountItemSpan + "'");
        st.Replace("ProcessSpan", "rowspan='" + CountProcessSpan + "'");
        st.Replace("UOMSpan", "rowspan='" + CountUOMSpan + "'");

        st.AppendLine(" </table>");

        return st.ToString();
    }
    #endregion
}