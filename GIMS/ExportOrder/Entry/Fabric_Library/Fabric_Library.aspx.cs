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

public partial class ExportOrder_Entry_Import_licence_Import_licence : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string LoginName = string.Empty;
        string Compcode = string.Empty;
        string CompanyName = string.Empty;
        string softUserName = string.Empty;
        string CompID = string.Empty;

        Compcode = Session["CookieConnection"].ToString();
        LoginName = System.Security.Principal.WindowsIdentity.GetCurrent().Name.ToString().Substring(11, System.Security.Principal.WindowsIdentity.GetCurrent().Name.Length - 11);
        CompanyName = Session["CompanyName"].ToString() + Request.UserHostAddress;
        softUserName = Session["LoginName"].ToString();
        CompID = Session["CompanyID"].ToString();


        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + Compcode + "','" + LoginName + "','" + CompanyName + "','" + softUserName + "','" + CompID + "');", true);


    }
    #region Generate Ref No
    [WebMethod]
    public static string GenerateRefNo(string Compcode)
    {
        string str = String.Empty;
        string NewrefNo = String.Empty;
        str = "Select dbo.[OL_FabricLibrary_RefNo]('" + Compcode + "')";
        NewrefNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        return NewrefNo;

    }
    #endregion
    #region Save GridData
    [WebMethod]
    public static string SaveData(Gridmaindata[] Gridmaindata, string RefNo, string RefDate, string Compcode, string LoginName
        , string CompanyName, string softUserName, string CompID, string Mode)
    {
        string ret = "0";

        try
        {
            string str = string.Empty;

            if (Mode == "1")
            {
                str = "Delete  from  Fabric_Library where Ref_No='" + RefNo + "' and Compcode='" + Compcode + "' ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            }
            else
            {
                str = "Select dbo.[OL_FabricLibrary_RefNo]('" + Compcode + "')";
                RefNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
            }

            foreach (Gridmaindata row in Gridmaindata.ToList())
            {
                SqlParameter[] paramsToStore = new SqlParameter[22];

                paramsToStore[0] = new SqlParameter("@Ref_No", SqlDbType.VarChar);
                paramsToStore[0].Value = RefNo;

                paramsToStore[1] = new SqlParameter("@Ref_date", SqlDbType.VarChar);
                paramsToStore[1].Value = RefDate;

                paramsToStore[2] = new SqlParameter("@Count", SqlDbType.VarChar);
                paramsToStore[2].Value = row.Count;

                paramsToStore[3] = new SqlParameter("@Construction", SqlDbType.VarChar);
                paramsToStore[3].Value = row.Construction;

                paramsToStore[4] = new SqlParameter("@Content", SqlDbType.VarChar);
                paramsToStore[4].Value = row.Content;

                paramsToStore[5] = new SqlParameter("@Full_Width", SqlDbType.VarChar);
                paramsToStore[5].Value = row.Full_Width;

                paramsToStore[6] = new SqlParameter("@Cuttable_Width", SqlDbType.VarChar);
                paramsToStore[6].Value = row.Cuttable_Width;

                paramsToStore[7] = new SqlParameter("@Supplier_Name", SqlDbType.VarChar);
                paramsToStore[7].Value = row.Supplier_Name;

                paramsToStore[8] = new SqlParameter("@Contact_Group", SqlDbType.VarChar);
                paramsToStore[8].Value = row.Contact_Group;

                paramsToStore[9] = new SqlParameter("@Bulk_LeadTime", SqlDbType.VarChar);
                paramsToStore[9].Value = row.Bulk_LeadTime;

                paramsToStore[10] = new SqlParameter("@Bulk_Min", SqlDbType.VarChar);
                paramsToStore[10].Value = row.Bulk_Min;

                paramsToStore[11] = new SqlParameter("@Sampling_LeadTime", SqlDbType.VarChar);
                paramsToStore[11].Value = row.Sampling_LeadTime;

                paramsToStore[12] = new SqlParameter("@Sampling_Min", SqlDbType.VarChar);
                paramsToStore[12].Value = row.Sampling_Min;

                paramsToStore[13] = new SqlParameter("@Unit", SqlDbType.VarChar);
                paramsToStore[13].Value = row.Unit;

                paramsToStore[14] = new SqlParameter("@Approx_Price", SqlDbType.VarChar);
                paramsToStore[14].Value = row.Approx_Price;

                paramsToStore[15] = new SqlParameter("@CallOut", SqlDbType.VarChar);
                paramsToStore[15].Value = row.CallOut.ToUpper();

                paramsToStore[16] = new SqlParameter("@Compcode", SqlDbType.VarChar);
                paramsToStore[16].Value = Compcode;

                paramsToStore[17] = new SqlParameter("@LoginName", SqlDbType.VarChar);
                paramsToStore[17].Value = LoginName;

                paramsToStore[18] = new SqlParameter("@CompanyName", SqlDbType.VarChar);
                paramsToStore[18].Value = CompanyName;

                paramsToStore[19] = new SqlParameter("@softUserName", SqlDbType.VarChar);
                paramsToStore[19].Value = softUserName;

                paramsToStore[20] = new SqlParameter("@CompID", SqlDbType.VarChar);
                paramsToStore[20].Value = CompID;

                paramsToStore[21] = new SqlParameter("@ConstructionId", SqlDbType.VarChar);
                paramsToStore[21].Value = row.ConstructionId;



                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "OL_SPSaveFabric_Library", paramsToStore).ToString();
            }
        }

        catch
        {
        }



        return ret.ToString();
    }

    public class Gridmaindata
    {

        public string SrNo { get; set; }
        public string Count { get; set; }
        public string Construction { get; set; }
        public string Content { get; set; }
        public string Full_Width { get; set; }
        public string Cuttable_Width { get; set; }
        public string Supplier_Name { get; set; }
        public string Contact_Group { get; set; }
        public string Bulk_LeadTime { get; set; }
        public string Bulk_Min { get; set; }
        public string Sampling_LeadTime { get; set; }
        public string Sampling_Min { get; set; }
        public string Unit { get; set; }
        public string Approx_Price { get; set; }
        public string CallOut { get; set; }
        public string ConstructionId { get; set; }

    }
    #endregion
    #region Bind Open Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindopenGrid(string Compcode, string RefNo, string BindType)
    {
        DataTable dt = null;
        string str = "";
        str = "OL_SPOpenFabricLibrary '" + Compcode + "','" + RefNo.Trim() + "'," + BindType + "";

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
    #region Bind All Editable DropDown
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonBind[] BindBuyer()
    {
        List<CommonBind> details = new List<CommonBind>();
        DataTable dt = new DataTable();
        string str = "";

        str = "select R.buyer DataId,P.Name DataValue from req_fab  R Left Join Pty_mt P on R.Buyer=P.Id";
        str += " group by R.buyer,P.Name Order by P.Name";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CommonBind CommanDet = new CommonBind();
            CommanDet.DataId = dtrow["DataId"].ToString();
            CommanDet.DataValue = dtrow["DataValue"].ToString();
            details.Add(CommanDet);
        }

        return details.ToArray();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonBind[] BindStyle(string Buyer)
    {
        List<CommonBind> details = new List<CommonBind>();
        DataTable dt = new DataTable();
        string str = "";

        str = "select R.Style DataId,S.StyleNo DataValue from req_fab  R Left Join Style S on R.Style=S.Id";
        str += " where R.Buyer=" + Buyer + " group by R.Style,S.StyleNo Order by S.StyleNo";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CommonBind CommanDet = new CommonBind();
            CommanDet.DataId = dtrow["DataId"].ToString();
            CommanDet.DataValue = dtrow["DataValue"].ToString();
            details.Add(CommanDet);
        }

        return details.ToArray();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonBind[] BindSupplier(string Buyer, string Style)
    {
        List<CommonBind> details = new List<CommonBind>();
        DataTable dt = new DataTable();
        string str = "";

        str = " Select P.vendor DataId,PMT.NAME DataValue from req_fab R ";
        str += " Left Join PO_fab P on P.req_id=R.id  ";
        str += " Left Join Pty_mt PMT on P.vendor=PMT.Id ";
        str += " Where R.Buyer='" + Buyer + "' and R.Style='" + Style + "'";
        str += "  Group by P.vendor,PMT.NAME  Order by PMT.NAME ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CommonBind CommanDet = new CommonBind();
            CommanDet.DataId = dtrow["DataId"].ToString();
            CommanDet.DataValue = dtrow["DataValue"].ToString();
            details.Add(CommanDet);
        }

        return details.ToArray();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonBind[] BindConstruction(string Supplier, string Style, string FilterText)
    {
        List<CommonBind> details = new List<CommonBind>();
        DataTable dt = new DataTable();
        string str = "";
        if (Style != "0")
        {
            str = " Select R.Fabric DataId,F.FABRIC DataValue from req_fab R  Left Join  PO_fab P on P.req_id=R.id  ";
            str += " Left Join Pty_mt PMT on P.vendor=PMT.Id Left Join FABRIC F on R.Fabric=F.id  ";
            //str += "  Where PMT.NAME like '" + Supplier + "%' and R.style='" + Style + "'  and F.FABRIC<>'' ";
            str += "  Where  R.style='" + Style + "'  and F.FABRIC<>'' ";
            str += " Group by R.Fabric,F.FABRIC order by F.FABRIC ";
        }
        else
        {
            str = " Select id DataId,FABRIC DataValue from FABRIC where FABRIC like '" + FilterText + "%' group by id,FABRIC order by FABRIC ";
        }

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CommonBind CommanDet = new CommonBind();
            CommanDet.DataId = dtrow["DataId"].ToString();
            CommanDet.DataValue = dtrow["DataValue"].ToString();
            details.Add(CommanDet);
        }

        return details.ToArray();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonBind[] BindContent(string Construction, string ConstructionId, string Style)
    {
        List<CommonBind> details = new List<CommonBind>();
        DataTable dt = new DataTable();
        string str = "";

        str = " Select R.Quality DataId,Q.QUALITY DataValue from req_fab R   ";
        str += " Left Join QUALITY Q on R.Quality=Q.id   Where R.style='" + Style + "' and  R.FABRIC ='" + ConstructionId + "'   and Q.QUALITY<>''  ";
        str += "   Group by R.Quality,Q.QUALITY ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CommonBind CommanDet = new CommonBind();
            CommanDet.DataId = dtrow["DataId"].ToString();
            CommanDet.DataValue = dtrow["DataValue"].ToString();
            details.Add(CommanDet);
        }

        return details.ToArray();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonBind[] BindFullWidth(string Construction, string Style)
    {
        List<CommonBind> details = new List<CommonBind>();
        DataTable dt = new DataTable();
        string str = "";

        str = " Select Fin_Width DataId,Fin_Width DataValue from req_fab R Left Join FABRIC F on R.Fabric=F.id   ";
        str += "  Where R.style='" + Style + "' and F.FABRIC like '" + Construction + "%'  and Fin_Width<>'' Group by Fin_Width   ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CommonBind CommanDet = new CommonBind();
            CommanDet.DataId = dtrow["DataId"].ToString();
            CommanDet.DataValue = dtrow["DataValue"].ToString();
            details.Add(CommanDet);
        }

        return details.ToArray();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonBind[] BindCuttableWidth(string Construction, string Style)
    {
        List<CommonBind> details = new List<CommonBind>();
        DataTable dt = new DataTable();
        string str = "";

        str = " Select Acp_Width DataId,Acp_Width DataValue from req_fab R Left Join FABRIC F on R.Fabric=F.id   ";
        str += "  Where R.style='" + Style + "' and F.FABRIC like '" + Construction + "%'  and Fin_Width<>'' Group by Acp_Width   ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CommonBind CommanDet = new CommonBind();
            CommanDet.DataId = dtrow["DataId"].ToString();
            CommanDet.DataValue = dtrow["DataValue"].ToString();
            details.Add(CommanDet);
        }

        return details.ToArray();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonBind[] BindContactGroup(string Supplier, string Style)
    {
        List<CommonBind> details = new List<CommonBind>();
        DataTable dt = new DataTable();
        string str = "";

        str = " Select PMT.ADDRESS_1 DataId,PMT.ADDRESS_1 DataValue from PO_fab P  Left Join req_fab R on P.req_id=R.id  Left Join Pty_mt PMT on P.vendor=PMT.Id   ";
        str += "  Where R.style='" + Style + "' and PMT.name like '" + Supplier + "%' Group by PMT.ADDRESS_1  ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CommonBind CommanDet = new CommonBind();
            CommanDet.DataId = dtrow["DataId"].ToString();
            CommanDet.DataValue = dtrow["DataValue"].ToString();
            details.Add(CommanDet);
        }

        return details.ToArray();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonBind[] BindUnit(string Style)
    {
        List<CommonBind> details = new List<CommonBind>();
        DataTable dt = new DataTable();
        string str = "";

        str = " Select P.uom DataId,U.UNITS DataValue from PO_fab P Left Join UNIT U on P.uom=U.id  Where p.style='" + Style + "'  ";
        str += "  Group by P.uom,U.UNITS order by U.UNITS ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CommonBind CommanDet = new CommonBind();
            CommanDet.DataId = dtrow["DataId"].ToString();
            CommanDet.DataValue = dtrow["DataValue"].ToString();
            details.Add(CommanDet);
        }

        return details.ToArray();
    }
    public class CommonBind
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }
    }
    #endregion
    #region Bind View Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindViewGrid(string Compcode, string RefNo, string BindType)
    {
        DataTable dt = null;
        string str = "";
        str = "OL_SPOpenFabricLibrary '" + Compcode + "','" + RefNo.Trim() + "'," + BindType + "";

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
}