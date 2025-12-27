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

public partial class Master_Eo_issue_Stack_Transfer : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    #region Bind  Buyer
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CGenBuyer[] BindMBuyer()
    {

        List<CGenBuyer> details = new List<CGenBuyer>();
        DataTable dt = new DataTable();

        string str = "Select Buyer BuyerId,P.Alias BuyerName from Style  S Inner  Join PTY_MT P on P.Id=S.Buyer  Group By S.Buyer,P.Alias order by P.Alias";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CGenBuyer BuyerDet = new CGenBuyer();
            BuyerDet.BuyerID = dtrow["BuyerId"].ToString();
            BuyerDet.BuyerName = dtrow["BuyerName"].ToString();

            details.Add(BuyerDet);
        }

        return details.ToArray();
    }
    public class CGenBuyer
    {
        public string BuyerID { get; set; }
        public string BuyerName { get; set; }

    }
    #endregion
    #region Bind Style
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CMStyle[] BindMStyle(string Buyerid)
    {

        List<CMStyle> details = new List<CMStyle>();
        DataTable dt = new DataTable();

        string str = "select EO.Style StyleId ,S.STYLENO from EXPORT_ORDER EO left join STYLE S on s.id=EO.Style Where EO.BUYER_NAME=" + Buyerid + " and KEY_NUMBER not like 'SO%' AND ORDER_DATE >= '01-JAN-2016' group by EO.Style,S.STYLENO order by S.STYLENO desc";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CMStyle BuyerDet = new CMStyle();
            BuyerDet.StyleId = dtrow["StyleId"].ToString();
            BuyerDet.STYLENO = dtrow["STYLENO"].ToString();

            details.Add(BuyerDet);
        }

        return details.ToArray();
    }
    public class CMStyle
    {
        public string StyleId { get; set; }
        public string STYLENO { get; set; }

    }
    #endregion
    #region Bind KeyNumber
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CMKey[] BindMKeyNumber(string StyleID)
    {

        List<CMKey> details = new List<CMKey>();
        DataTable dt = new DataTable();

        string str = "select KEY_NUMBER  from EXPORT_ORDER EO where EO.Style=" + StyleID + " and KEY_NUMBER not like 'SO%' AND ORDER_DATE >= '01-JAN-2016'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CMKey BuyerDet = new CMKey();
            BuyerDet.Keynumber = dtrow["KEY_NUMBER"].ToString();
            details.Add(BuyerDet);
        }

        return details.ToArray();
    }
    public class CMKey
    {
        public string Keynumber { get; set; }
    }
    #endregion
    #region Bind Grid
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CMGrid[] BindMGrid(string FTStyle, string FKeynumber)
    {

        List<CMGrid> details = new List<CMGrid>();
        DataTable dt = new DataTable();

        string str = "select EoI.Id,EoI.Style,FS.STYLENO FSTYLENO,EoI.Key_Number,EoI.To_Style,TS.STYLENO TSTYLENO,EoI.To_Key_Number from EO_Issue_Acc EoI";
        str += " left join STYLE FS on FS.id=EoI.Style";
        str += " left join STYLE TS on TS.id=EoI.To_Style";
        str += " where EoI.Style=" + FTStyle + " and ('" + FKeynumber + "'='' or isnull(EoI.Key_Number,'')='" + FKeynumber + "') ";
        str += " group by EoI.Style,EoI.Key_Number,EoI.To_Style,EoI.To_Key_Number,FS.STYLENO,TS.STYLENO,EoI.Id";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CMGrid BuyerDet = new CMGrid();
            BuyerDet.FStyle = dtrow["FSTYLENO"].ToString();
            BuyerDet.FKeynumber = dtrow["Key_Number"].ToString();
            BuyerDet.TStyle = dtrow["TSTYLENO"].ToString();
            BuyerDet.TKeynumber = dtrow["To_Key_Number"].ToString();
            BuyerDet.ID = dtrow["Id"].ToString();

            details.Add(BuyerDet);
        }
        return details.ToArray();
    }
    public class CMGrid
    {
        public string FKeynumber { get; set; }
        public string TKeynumber { get; set; }
        public string FStyle { get; set; }
        public string TStyle { get; set; }
        public string ID { get; set; }
    }
    #endregion
    [WebMethod]
    public static string SavedStackTransFer(string FStyle, string FKeynumber, string TStyle, string TKeynumber)
    {
        int ret = 0;
        DataTable dt = new DataTable();
        try
        {

            SqlParameter[] paramsToStore = new SqlParameter[5];

            paramsToStore[0] = new SqlParameter("@FStyle", SqlDbType.VarChar);
            paramsToStore[0].Value = FStyle;

            paramsToStore[1] = new SqlParameter("@FKeynumber", SqlDbType.VarChar);
            paramsToStore[1].Value = FKeynumber;

            paramsToStore[2] = new SqlParameter("@TStyle", SqlDbType.VarChar);
            paramsToStore[2].Value = TStyle;

            paramsToStore[3] = new SqlParameter("@TKeynumber", SqlDbType.VarChar);
            paramsToStore[3].Value = TKeynumber;

            paramsToStore[4] = new SqlParameter("@ID", SqlDbType.VarChar);
            paramsToStore[4].Value = "0";

            ret = int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "InsertEO_Issue_Acc", paramsToStore).ToString());

        }
        catch
        {
        }
        return ret.ToString();
    }
    [WebMethod]
    public static string Delete(string RowId)
    {
        int ret = 0;
        DataTable dt = new DataTable();
        try
        {
            string DelID = " delete from  EO_Issue_Acc where Id=" + RowId + "";
            ret = int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, DelID).ToString());
        }
        catch
        {
        }
        return ret.ToString();

    }
    [WebMethod]
    public static string ValidateRecord(string FStyle, string FKeynumber, string TStyle, string TKeynumber)
    {
        int ret = 0;
        DataTable dt = new DataTable();
        try
        {
            string DelID = "Select count(*) Count from EO_Issue_Acc where Key_Number='" + FKeynumber + "' and STYLE='" + FStyle + "' and To_Style='" + TStyle + "' and To_Key_Number='" + TKeynumber + "' ";
            ret = int.Parse(SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, DelID).ToString());
        }

        catch
        {
        }
        return ret.ToString();

    }

}