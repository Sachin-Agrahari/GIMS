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

public partial class Reports_Production_CheckListDefault : System.Web.UI.Page
{
    #region "Page"-"Load"
    protected void Page_Load(object sender, EventArgs e)
    {
        string compcode = string.Empty, ReportType = "0";
        compcode = Session["CookieConnection"].ToString();
        if (Request.QueryString["ReportType"] != null)
            ReportType = Request.QueryString["ReportType"].ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadDataJS('" + compcode + "','" + ReportType + "');", true);
    }
    #endregion
    #region "Bind"-"JOb"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindJob(string FDate, string TDate, string Compcode, string buyerID, string Style, string Keynumber, int ReportType)
    {

        List<CommonClass> details = new List<CommonClass>();
        CommanClass cobj = new CommanClass();
        DataTable dt = FillJob_CheckList(FDate, TDate, Compcode, buyerID, Style, Keynumber.Trim(), ReportType);
        foreach (DataRow dtrow in dt.Rows)
        {
            if (dt.Rows.Count > 0)
            {
                CommonClass Obj = new CommonClass();
                Obj.Id = dtrow["COde"].ToString();
                Obj.Value = dtrow["JOB"].ToString();
                details.Add(Obj);

            }
        }

        return details.ToArray();
    }

    #endregion
    #region "All"-"DropDown List"-"Bind"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindBuyer(string FDate, string TDate, string CompCode)
    {

        List<CommonClass> details = new List<CommonClass>();
        CommanClass cobj = new CommanClass();
        string str = string.Empty;
        //str = "select pty_mt.Id,NAME,Alias from Production inner join EXPORT_ORDER eo on Production.keyNo=eo.KEY_NUMBER inner join PTY_MT  on eo.BUYER_NAME=PTY_MT.Id  ";
        //str += " where    Job_Buyer in ('B','J') and eo.ORDER_DATE >= '01-Apr-2016' and Production.CompCode in (select item from dbo.split('" + CompCode + "',','))";
        //str += " and ('" + FDate + "'='' or Production.ch_ord_dt between '" + FDate + "' and '" + TDate + "') ";
        //str += "group by NAME,pty_mt.Id,Alias order by name";

        str = "sp_BindCheckListItem '" + CompCode + "',0,0,0,0,0,0,14,'','" + FDate + "','" + TDate + "'";
        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            if (dt.Rows.Count > 0)
            {
                CommonClass Obj = new CommonClass();
                Obj.Id = dtrow["Id"].ToString();
                Obj.Value = dtrow["Alias"].ToString();
                details.Add(Obj);

            }
        }

        return details.ToArray();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindStyle(string FDate, string TDate, string Compcode, string Buyer)
    {

        List<CommonClass> details = new List<CommonClass>();
        CommanClass cobj = new CommanClass();

        string str = string.Empty;
        //str = " select  STYLENO,[STYLE].id ";
        //str += " from Production p inner join export_order  eo on eo.key_number=p.keyno inner join [STYLE] on eo.[STYLE]=[STYLE].id  ";
        //str += " where Job_Buyer in ('B','J') and eo.ORDER_DATE >= '01-Apr-2016'  and [Buyer]='" + Buyer + "' and  P.CompCode in (select item from dbo.split('" + Compcode + "',','))  and ('" + FDate + "'='' or P.ch_ord_dt between '" + FDate + "' and '" + TDate + "')";
        //str += " group by STYLENO,[STYLE].id order by styleno";

        str = "sp_BindCheckListItem '" + Compcode + "',0,'" + Buyer + "',0,0,0,0,13,'','" + FDate + "','" + TDate + "'";
        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        //DataTable dt = cobj.FillStyle(Buyer);
        foreach (DataRow dtrow in dt.Rows)
        {
            if (dt.Rows.Count > 0)
            {

                CommonClass Obj = new CommonClass();
                Obj.Id = dtrow["id"].ToString();
                Obj.Value = dtrow["STYLENO"].ToString();
                details.Add(Obj);

            }
        }

        return details.ToArray();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindKeyNumber(string Compcode, string Buyer, string Style, string Fabric, string Print, string Colour, string Quality)
    {
        List<CommonClass> details = new List<CommonClass>();
        CommanClass cobj = new CommanClass();




        DataTable dt = FillAdvanceDropDown(Compcode, Style, Buyer, Fabric, Print, Colour, Quality, 5, "", "", "");
        foreach (DataRow dtrow in dt.Rows)
        {
            if (dt.Rows.Count > 0)
            {
                CommonClass Obj = new CommonClass();
                Obj.Id = dtrow["KEY_NUMBER"].ToString();
                Obj.Value = dtrow["KEY_NUMBER"].ToString();
                details.Add(Obj);

            }
        }

        return details.ToArray();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindFabric(string Compcode, string Buyer, string Style, string Fabric, string Print, string Colour, string Quality, string KeyNumber)
    {


        List<CommonClass> details = new List<CommonClass>();
        CommanClass cobj = new CommanClass();
        DataTable dtfabric = FillAdvanceDropDown(Compcode, Style, Buyer, Fabric, Print, Colour, Quality, 1, KeyNumber, "", "");
        foreach (DataRow dtrow in dtfabric.Rows)
        {
            if (dtfabric.Rows.Count > 0)
            {
                CommonClass Obj = new CommonClass();
                Obj.Id = dtrow["id"].ToString();
                Obj.Value = dtrow["FABRIC"].ToString();
                details.Add(Obj);

            }
        }

        return details.ToArray();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindPrint(string Compcode, string Buyer, string Style, string Fabric, string Print, string Colour, string Quality, string KeyNumber)
    {

        List<CommonClass> details = new List<CommonClass>();
        CommanClass cobj = new CommanClass();
        DataTable dtPrint = FillAdvanceDropDown(Compcode, Style, Buyer, Fabric, Print, Colour, Quality, 2, KeyNumber, "", "");
        foreach (DataRow dtrow in dtPrint.Rows)
        {
            if (dtPrint.Rows.Count > 0)
            {
                CommonClass Obj = new CommonClass();
                Obj.Id = dtrow["id"].ToString();
                Obj.Value = dtrow["Name"].ToString();
                details.Add(Obj);

            }
        }

        return details.ToArray();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindColour(string Compcode, string Buyer, string Style, string Fabric, string Print, string Colour, string Quality, string KeyNumber)
    {

        List<CommonClass> details = new List<CommonClass>();
        CommanClass cobj = new CommanClass();
        DataTable dt = FillAdvanceDropDown(Compcode, Style, Buyer, Fabric, Print, Colour, Quality, 3, KeyNumber, "", "");
        foreach (DataRow dtrow in dt.Rows)
        {
            if (dt.Rows.Count > 0)
            {
                CommonClass Obj = new CommonClass();
                Obj.Id = dtrow["id"].ToString();
                Obj.Value = dtrow["Name"].ToString();
                details.Add(Obj);

            }
        }

        return details.ToArray();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindQuality(string Compcode, string Buyer, string Style, string Fabric, string Print, string Colour, string Quality, string KeyNumber)
    {

        List<CommonClass> details = new List<CommonClass>();
        CommanClass cobj = new CommanClass();
        DataTable dt = FillAdvanceDropDown(Compcode, Style, Buyer, Fabric, Print, Colour, Quality, 4, KeyNumber, "", "");
        foreach (DataRow dtrow in dt.Rows)
        {
            if (dt.Rows.Count > 0)
            {
                CommonClass Obj = new CommonClass();
                Obj.Id = dtrow["id"].ToString();
                Obj.Value = dtrow["QUALITY"].ToString();
                details.Add(Obj);

            }
        }

        return details.ToArray();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindEdpnuber(string Compcode, string Buyer, string Style, string Fabric, string Print, string Colour, string Quality, string KeyNo)
    {

        List<CommonClass> details = new List<CommonClass>();
        CommanClass cobj = new CommanClass();
        DataTable dt = FillAdvanceDropDown(Compcode, Style, Buyer, Fabric, Print, Colour, Quality, 6, KeyNo, "", "");
        foreach (DataRow dtrow in dt.Rows)
        {
            if (dt.Rows.Count > 0)
            {
                CommonClass Obj = new CommonClass();
                Obj.Id = dtrow["EDP_NUMBER"].ToString();
                Obj.Value = dtrow["EDP_NUMBER"].ToString();
                details.Add(Obj);

            }
        }

        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindDescription(string Compcode, string Buyer, string Style, string Fabric, string Print, string Colour
        , string Quality, string KeyNo, string FDate, string TDate)
    {

        List<CommonClass> details = new List<CommonClass>();
        CommanClass cobj = new CommanClass();
        DataTable dt = FillAdvanceDropDown(Compcode, Style, Buyer, Fabric, Print, Colour, Quality, 15, KeyNo, FDate, TDate);
        foreach (DataRow dtrow in dt.Rows)
        {
            if (dt.Rows.Count > 0)
            {
                CommonClass Obj = new CommonClass();
                Obj.Id = dtrow["DESCRIPTION"].ToString();
                Obj.Value = dtrow["DESCRIPTION"].ToString();
                details.Add(Obj);

            }
        }

        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindParty(string FDate, string TDate, string Compcode, string Buyer, string Style, string Fabric,
        string Print, string Colour, string Quality, string KeyNumber)
    {

        List<CommonClass> details = new List<CommonClass>();
        CommanClass cobj = new CommanClass();
        DataTable dt = new DataTable();


        dt = FillAdvanceDropDown(Compcode, Style, Buyer, Fabric, Print, Colour, Quality, 8, KeyNumber, FDate, TDate);
        foreach (DataRow dtrow in dt.Rows)
        {
            if (dt.Rows.Count > 0)
            {
                CommonClass Obj = new CommonClass();
                Obj.Id = dtrow["id"].ToString();
                Obj.Value = dtrow["NAME"].ToString();
                details.Add(Obj);

            }
        }


        return details.ToArray();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonUnitClass[] Bindunit()
    {

        List<CommonUnitClass> details = new List<CommonUnitClass>();

        // string str = "Select '0' as 'id', 'All' as PREMISES, 'All' as CompCode union Select id,PREMISES,RTRIM(LTRIM(CompCode)) CompCode  from Premises where  Work_Prod = 'Y' ";
        string str = "Select id,PREMISES,RTRIM(LTRIM(CompCode)) CompCode  from Premises where  Work_Prod = 'Y' ";

        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            if (dt.Rows.Count > 0)
            {
                CommonUnitClass Obj = new CommonUnitClass();
                Obj.DataId = dtrow["CompCode"].ToString();
                Obj.DataValue = dtrow["PREMISES"].ToString();
                details.Add(Obj);

            }
        }

        return details.ToArray();
    }

    public class CommonUnitClass
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }
    }

    #endregion
    #region "Advance"-"Search"-" StyleWise"-"Grid"
    [WebMethod]
    public static List<Dictionary<string, object>> GridStyle(string StyleID, string CustomStyle)
    {
        DataTable dt = new DataTable();

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "sp_SelectOnStyleEntering '" + StyleID + "'").Tables[0];
        DataView dv = new DataView();
        string Condition = "STYLENO like '" + CustomStyle.Trim() + "%'";

        if (CustomStyle != "")
        {
            dv = dt.DefaultView;
            dv.RowFilter = Condition;
            dt = dv.ToTable();
        }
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
    #region "All"-"field"-"Bind"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CGetAllFields[] BindAllFields(string KeyNO)
    {

        List<CGetAllFields> details = new List<CGetAllFields>();
        CGetAllFields cobj = new CGetAllFields();
        DataTable dt = new DataTable();

        string str = "Select EO.BUYER_NAME BuyerId,P.Alias Buyer,EO.Style,S.StyleNo,Prod.party from EXPORT_ORDER Eo";
        str += " Left Join PTY_MT P on Eo.BUYER_NAME=P.Id";
        str += " Left Join STYLE S on EO.Style=S.id";
        str += " Left Join (Select top 1 * from Production  where keyNo='" + KeyNO + "') Prod on isnull(Eo.KEY_NUMBER,'')=isnull(Prod.keyNo,'')";
        str += " where EO.KEY_NUMBER='" + KeyNO + "'";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            if (dt.Rows.Count > 0)
            {
                CGetAllFields Obj = new CGetAllFields();
                Obj.BuyerId = dtrow["BuyerId"].ToString();
                Obj.Style = dtrow["Style"].ToString();
                Obj.StyleNo = dtrow["StyleNo"].ToString();
                Obj.Party = dtrow["party"].ToString();
                details.Add(Obj);

            }
        }

        return details.ToArray();
    }
    #endregion
    #region "All"-"Class"
    public class CGetAllFields
    {
        public string BuyerId { get; set; }
        public string Style { get; set; }
        public string StyleNo { get; set; }
        public string Party { get; set; }

    }
    public class CommonClass
    {
        public string Id { get; set; }
        public string Value { get; set; }
    }
    #endregion
    #region "Common"-"Service"
    public static DataTable FillJob_CheckList(string FDate, string TDate, string Compcode, string buyerID, string Style, string Keynumber, int ReportType)
    {
        string str = string.Empty;
        if (ReportType != 2)
        {
            str = "OL_SPBindCheckListProcess '" + FDate + "','" + TDate + "','" + Compcode + "','" + buyerID + "','" + Style + "','" + Keynumber + "','" + ReportType + "'";
        }
        else
        {
            str = "Select Code,Job from LINKER..ol_tblIE_Department1  LI ";
            str += "   Left Join JOBCODE J On LI.PoProcessCode=J.CODE ";
            str += " where LI.LineWise=1 and isnull(Job,'')<>''";
        }

        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return dt;
    }

    public static DataTable FillAdvanceDropDown(string compcode, string style, string Buyer, string Fabric, string Print, string COlour
        , string Quality, int mode, string KeyNumber, string FDate, string TDate)
    {
        SqlParameter[] param = new SqlParameter[11];
        param[0] = new SqlParameter("@compcode", SqlDbType.VarChar);
        param[0].Value = compcode;
        param[1] = new SqlParameter("@style", SqlDbType.VarChar);
        param[1].Value = style;
        param[2] = new SqlParameter("@buyer", SqlDbType.VarChar);
        param[2].Value = Buyer;
        param[3] = new SqlParameter("@Fabric", SqlDbType.VarChar);
        param[3].Value = Fabric;
        param[4] = new SqlParameter("@print", SqlDbType.VarChar);
        param[4].Value = Print;
        param[5] = new SqlParameter("@colour", SqlDbType.VarChar);
        param[5].Value = COlour;
        param[6] = new SqlParameter("@quality", SqlDbType.VarChar);
        param[6].Value = Quality;
        param[7] = new SqlParameter("@mode", SqlDbType.Int);
        param[7].Value = mode;
        param[8] = new SqlParameter("@KeyNumber", SqlDbType.VarChar);
        param[8].Value = KeyNumber;
        param[9] = new SqlParameter("@FDate", SqlDbType.VarChar);
        param[9].Value = FDate;
        param[10] = new SqlParameter("@TDate", SqlDbType.VarChar);
        param[10].Value = TDate;
        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_BindCheckListItem", param).Tables[0];

        string StrArr = "";
        for (int i = 0; i < param.Length; i++)
        {
            if (param[i].SqlDbType == SqlDbType.Float || param[i].SqlDbType == SqlDbType.Int)
                StrArr += param[i].SqlValue + ",";
            else
                StrArr += "'" + param[i].SqlValue + "',";
        }
        StrArr = "sp_BindCheckListItem " + StrArr;
        StrArr = StrArr.Remove(StrArr.Length - 1);
        
        return dt;
    }

    #endregion
    #region Bind Style Detail
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CGetAllStyleFields[] BindStyleDetail(string KeyNo)
    {

        List<CGetAllStyleFields> details = new List<CGetAllStyleFields>();
        CommanClass cobj = new CommanClass();
        DataTable dt = new DataTable();

        string str = "Select top 1 Convert(varchar(15),min(P.Ch_Ord_dt),106) minCh_Ord_dt,Convert(varchar(15),Max(P.Ch_Ord_dt),106) MaxCh_Ord_dt ";
        str += "  ,EO.Buyer_Name, EO.Style , P.KeyNo from Production P  ";
        str += " Left Join Export_Order EO On P.KeyNo=EO.Key_Number ";
        str += "where P.KeyNo='" + KeyNo + "' ";
        str += " Group by EO.Buyer_Name, EO.Style , P.KeyNo ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            if (dt.Rows.Count > 0)
            {
                CGetAllStyleFields Obj = new CGetAllStyleFields();
                Obj.Compcode = "";// dtrow["Compcode"].ToString();
                Obj.minCh_Ord_dt = dtrow["minCh_Ord_dt"].ToString();
                Obj.MaxCh_Ord_dt = dtrow["MaxCh_Ord_dt"].ToString();
                Obj.Buyer_Name = dtrow["Buyer_Name"].ToString();
                Obj.Style = dtrow["Style"].ToString();
                Obj.KeyNo = dtrow["KeyNo"].ToString();
                details.Add(Obj);

            }
        }


        return details.ToArray();
    }
    public class CGetAllStyleFields
    {
        public string Compcode { get; set; }
        public string minCh_Ord_dt { get; set; }
        public string MaxCh_Ord_dt { get; set; }
        public string Buyer_Name { get; set; }
        public string Style { get; set; }
        public string KeyNo { get; set; }

    }
    #endregion

}