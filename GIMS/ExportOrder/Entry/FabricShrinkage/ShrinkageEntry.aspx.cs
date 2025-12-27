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
using System.Text;

public partial class ExportOrder_Entry_FabricShrinkage_ShrinkageEntry : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string Username = "", CompCode = "";

        Username = Session["LoginName"].ToString();
        CompCode = Session["CookieConnection"].ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + Username + "','" + CompCode + "');", true);
    }
    #region Generate GRN NO
    [WebMethod]
    public static string GenerateShrinkageNO(string Compcode)
    {

        string str = String.Empty;
        string NewPONo = String.Empty;
        str = "  select dbo.OL_GenerateShrinkageNO('" + Compcode + "')";
        NewPONo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        return NewPONo;

    }
    #endregion
    #region Bind:Supplier
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindSupplier(string KeyNo)
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strget = String.Empty;
            strget = " Select id,NAME from PTY_MT where id in (Select vendor  from po_fab where Key_Number ='" + KeyNo + "' Group by vendor)";

            CCommon user = new CCommon();
            user.DataId = "0";
            user.DataValue = "- Select -";
            details.Add(user);

            using (SqlCommand cmd = new SqlCommand(strget, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    user = new CCommon();
                    user.DataId = dtrow["id"].ToString();
                    user.DataValue = dtrow["NAME"].ToString();
                    details.Add(user);
                }
            }
        }
        return details.ToArray();
    }

    #endregion
    #region Bind:Colour
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindColour(string KeyNo, string FabID)
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strget = String.Empty;
            strget = " Select id,NAME from COLOUR where id in (Select Colour  from po_fab where Key_Number ='" + KeyNo + "' and fabric ='" + FabID + "' Group by Colour) Order by Name";
            CCommon user = new CCommon();
            user.DataId = "0";
            user.DataValue = "- Select -";
            details.Add(user);

            using (SqlCommand cmd = new SqlCommand(strget, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    user = new CCommon();
                    user.DataId = dtrow["id"].ToString();
                    user.DataValue = dtrow["NAME"].ToString();
                    details.Add(user);
                }
            }
        }
        return details.ToArray();
    }

    #endregion
    #region Bind:Quality
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindQuality(string KeyNo, string FabID)
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strget = String.Empty;
            strget = " Select id,Quality from Quality where id in (Select Quality  from po_fab where Key_Number ='" + KeyNo + "' and fabric ='" + FabID + "' Group by Quality) Order by Quality";
            CCommon user = new CCommon();
            user.DataId = "0";
            user.DataValue = "- Select -";
            details.Add(user);

            using (SqlCommand cmd = new SqlCommand(strget, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    user = new CCommon();
                    user.DataId = dtrow["id"].ToString();
                    user.DataValue = dtrow["Quality"].ToString();
                    details.Add(user);
                }
            }
        }
        return details.ToArray();
    }

    #endregion
    #region Bind:Fabric
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindFabric(string KeyNo, string vendor)
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strget = String.Empty;
            strget = " Select id,fabric from FABRIC where id in ( Select Fabric  from po_fab where Key_Number = '" + KeyNo + "' and  vendor = " + vendor + "  Group by Fabric) ";

            CCommon user = new CCommon();
            user.DataId = "0";
            user.DataValue = "- Select -";
            details.Add(user);

            using (SqlCommand cmd = new SqlCommand(strget, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    user = new CCommon();
                    user.DataId = dtrow["id"].ToString();
                    user.DataValue = dtrow["fabric"].ToString();
                    details.Add(user);
                }
            }
        }
        return details.ToArray();
    }

    #endregion
    #region Common Class
    public class CCommon
    {

        public string DataId { get; set; }
        public string DataValue { get; set; }
    }
    #endregion
    #region Save GridData
    [WebMethod]
    public static string SaveRecord(CMainGrid[] GridMaindata
        , string RecordNo, string RecordDate, string BuyerId, string StyleId, string KeyNo, string Supplier
        , string FabId, string Colour, string QualityId, string NoOfThan, string RequiredGSM, string TotalQuantity
        , string Mode, string Username, string CompCode, string PHLevel
         )
    {
        int ret = 0;
        int HeadId = 0;

        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        conn.Open();
        using (SqlTransaction trans = conn.BeginTransaction(IsolationLevel.ReadUncommitted))
        {

            try
            {

                if (Mode == "0")
                {
                    RecordNo = GenerateShrinkageNO("");
                }
                else
                {
                    string strdel1 = "Delete from ol_ShrinkageDetail where ShrinkageHeadid=(select id from ol_ShrinkageMain where RecordNo='" + RecordNo + "')";
                    strdel1 += "Delete from ol_ShrinkageMain where RecordNo='" + RecordNo + "'";
                    SqlHelper.ExecuteScalar(trans, CommandType.Text, strdel1.ToString());
                }

                StringBuilder strMain = new StringBuilder();

                strMain.Append("INSERT INTO ol_ShrinkageMain  (");
                strMain.Append(" RecordNo,RecordDate,StyleId,KeyNo,SupplierId,FabricId,ColourId,QualityId,RequiredGSM,NoOfThan,TotalQty ,CompCode,UserName,DTTM,PH)");
                strMain.Append(" values( ");
                strMain.Append("'" + RecordNo + "','" + RecordDate + "','" + StyleId + "','" + KeyNo + "','" + Supplier + "','" + FabId + "',");
                strMain.Append("'" + Colour + "','" + QualityId + "','" + RequiredGSM + "','" + NoOfThan + "','" + TotalQuantity + "' ");
                strMain.Append(",'" + CompCode + "','" + Username + "',GETDATE(),'" + PHLevel + "')");

                strMain.Append(" SELECT SCOPE_IDENTITY() ");

                HeadId = int.Parse(SqlHelper.ExecuteScalar(trans, CommandType.Text, strMain.ToString()).ToString());



          //      int iCount = 0;
                foreach (CMainGrid Mainrow in GridMaindata.ToList())
                {
                  //  string Approx = "1";

                    SqlParameter[] paramsToMain = new SqlParameter[21];

                    paramsToMain[0] = new SqlParameter("@ShrinkageHeadid", SqlDbType.Int);
                    paramsToMain[0].Value = HeadId;

                    paramsToMain[1] = new SqlParameter("@LT_Act_Before_Wash_Warp", SqlDbType.Float);
                    paramsToMain[1].Value = Mainrow.LT_Act_Before_Wash_Warp;

                    paramsToMain[2] = new SqlParameter("@LT_Act_Before_Wash_Weft", SqlDbType.Float);
                    paramsToMain[2].Value = Mainrow.LT_Act_Before_Wash_Weft;

                    paramsToMain[3] = new SqlParameter("@LT_Act_After_Wash_Warp", SqlDbType.Float);
                    paramsToMain[3].Value = Mainrow.LT_Act_After_Wash_Warp;

                    paramsToMain[4] = new SqlParameter("@LT_Act_After_Wash_Weft", SqlDbType.Float);
                    paramsToMain[4].Value = Mainrow.LT_Act_After_Wash_Weft;

                    paramsToMain[5] = new SqlParameter("@MD_Act_Before_Wash_Warp", SqlDbType.Float);
                    paramsToMain[5].Value = Mainrow.MD_Act_Before_Wash_Warp;

                    paramsToMain[6] = new SqlParameter("@MD_Act_Before_Wash_Weft", SqlDbType.Float);
                    paramsToMain[6].Value = Mainrow.MD_Act_Before_Wash_Weft;

                    paramsToMain[7] = new SqlParameter("@MD_Act_After_Wash_Warp", SqlDbType.Float);
                    paramsToMain[7].Value = Mainrow.MD_Act_After_Wash_Warp;

                    paramsToMain[8] = new SqlParameter("@MD_Act_After_Wash_Weft", SqlDbType.Float);
                    paramsToMain[8].Value = Mainrow.MD_Act_After_Wash_Weft;

                    paramsToMain[9] = new SqlParameter("@RB_Act_Before_Wash_Warp", SqlDbType.Float);
                    paramsToMain[9].Value = Mainrow.RB_Act_Before_Wash_Warp;

                    paramsToMain[10] = new SqlParameter("@RB_Act_Before_Wash_Weft", SqlDbType.Float);
                    paramsToMain[10].Value = Mainrow.RB_Act_Before_Wash_Weft;

                    paramsToMain[11] = new SqlParameter("@RB_Act_After_Wash_Warp", SqlDbType.Float);
                    paramsToMain[11].Value = Mainrow.RB_Act_After_Wash_Warp;

                    paramsToMain[12] = new SqlParameter("@RB_Act_After_Wash_Weft", SqlDbType.Float);
                    paramsToMain[12].Value = Mainrow.RB_Act_After_Wash_Weft;

                    paramsToMain[13] = new SqlParameter("@Avg_After_Wash_Warp", SqlDbType.Float);
                    paramsToMain[13].Value = Mainrow.Avg_After_Wash_Warp;

                    paramsToMain[14] = new SqlParameter("@Avg_After_Wash_Weft", SqlDbType.Float);
                    paramsToMain[14].Value = Mainrow.Avg_After_Wash_Weft;

                    paramsToMain[15] = new SqlParameter("@Avg_Shrinkage_Warp", SqlDbType.VarChar);
                    paramsToMain[15].Value = Mainrow.Avg_Shrinkage_Warp;

                    paramsToMain[16] = new SqlParameter("@Avg_Shrinkage_Weft", SqlDbType.VarChar);
                    paramsToMain[16].Value = Mainrow.Avg_Shrinkage_Weft;

                    paramsToMain[17] = new SqlParameter("@FabricWidth_BW", SqlDbType.Float);
                    paramsToMain[17].Value = Mainrow.FabricWidth_BW;

                    paramsToMain[18] = new SqlParameter("@FabricWidth_AW", SqlDbType.Float);
                    paramsToMain[18].Value = Mainrow.FabricWidth_AW;

                    paramsToMain[19] = new SqlParameter("@ActualGSM_BW", SqlDbType.Float);
                    paramsToMain[19].Value = Mainrow.ActualGSM_BW;

                    paramsToMain[20] = new SqlParameter("@ActualGSM_AW", SqlDbType.Float);
                    paramsToMain[20].Value = Mainrow.ActualGSM_AW;


                    ret += int.Parse(SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "Ol_SaveShrinkageDetail", paramsToMain).ToString());
                }


                trans.Commit();
            }
            catch (Exception ex)
            {
                Console.Write(ex.ToString());
                trans.Rollback();
                conn.Close();
                ret = 0;
            }
            finally
            {
                conn.Close();
            }
        }

        return RecordNo + "$" + ret.ToString();
    }

    public class CMainGrid
    {

        public string LT_Act_Before_Wash_Warp { get; set; }
        public string LT_Act_Before_Wash_Weft { get; set; }
        public string LT_Act_After_Wash_Warp { get; set; }
        public string LT_Act_After_Wash_Weft { get; set; }
        public string MD_Act_Before_Wash_Warp { get; set; }
        public string MD_Act_Before_Wash_Weft { get; set; }
        public string MD_Act_After_Wash_Warp { get; set; }
        public string MD_Act_After_Wash_Weft { get; set; }
        public string RB_Act_Before_Wash_Warp { get; set; }
        public string RB_Act_Before_Wash_Weft { get; set; }
        public string RB_Act_After_Wash_Warp { get; set; }
        public string RB_Act_After_Wash_Weft { get; set; }
        public string Avg_After_Wash_Warp { get; set; }
        public string Avg_After_Wash_Weft { get; set; }
        public string Avg_Shrinkage_Warp { get; set; }
        public string Avg_Shrinkage_Weft { get; set; }
        public string FabricWidth_BW { get; set; }
        public string FabricWidth_AW { get; set; }
        public string ActualGSM_BW { get; set; }
        public string ActualGSM_AW { get; set; }

    }


    #endregion
    #region Bind Editable Internal Shrinkage
    [WebMethod]
    public static List<Dictionary<string, object>> BindEditableGrid(string Bind, string RecordNo, string CompCode)
    {

        DataTable dt = null;
        string str = "";

        str = "Ol_Sp_BindInternalShrinkage '" + Bind + "','" + RecordNo + "','" + CompCode + "'";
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
    #region Bind:Edit Detail Record
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CDetail[] BindEditDetailRecord(string Bind, string RecordNo, string CompCode)
    {
        DataTable dt = new DataTable();
        List<CDetail> details = new List<CDetail>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = String.Empty;

            str = "Ol_Sp_BindInternalShrinkage '" + Bind + "','" + RecordNo + "','" + CompCode + "'";

            CDetail user = new CDetail();
            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    user = new CDetail();
                    user.ShrinkageHeadid = dtrow["ShrinkageHeadid"].ToString();
                    user.LT_Act_Before_Wash_Warp = dtrow["LT_Act_Before_Wash_Warp"].ToString();
                    user.LT_Act_Before_Wash_Weft = dtrow["LT_Act_Before_Wash_Weft"].ToString();
                    user.LT_Act_After_Wash_Warp = dtrow["LT_Act_After_Wash_Warp"].ToString();
                    user.LT_Act_After_Wash_Weft = dtrow["LT_Act_After_Wash_Weft"].ToString();
                    user.MD_Act_Before_Wash_Warp = dtrow["MD_Act_Before_Wash_Warp"].ToString();
                    user.MD_Act_Before_Wash_Weft = dtrow["MD_Act_Before_Wash_Weft"].ToString();
                    user.MD_Act_After_Wash_Warp = dtrow["MD_Act_After_Wash_Warp"].ToString();
                    user.MD_Act_After_Wash_Weft = dtrow["MD_Act_After_Wash_Weft"].ToString();
                    user.RB_Act_Before_Wash_Warp = dtrow["RB_Act_Before_Wash_Warp"].ToString();
                    user.RB_Act_Before_Wash_Weft = dtrow["RB_Act_Before_Wash_Weft"].ToString();
                    user.RB_Act_After_Wash_Warp = dtrow["RB_Act_After_Wash_Warp"].ToString();
                    user.RB_Act_After_Wash_Weft = dtrow["RB_Act_After_Wash_Weft"].ToString();
                    user.Avg_After_Wash_Warp = dtrow["Avg_After_Wash_Warp"].ToString();
                    user.Avg_After_Wash_Weft = dtrow["Avg_After_Wash_Weft"].ToString();
                    user.Avg_Shrinkage_Warp = dtrow["Avg_Shrinkage_Warp"].ToString();
                    user.Avg_Shrinkage_Weft = dtrow["Avg_Shrinkage_Weft"].ToString();
                    user.FabricWidth_BW = dtrow["FabricWidth_BW"].ToString();
                    user.FabricWidth_AW = dtrow["FabricWidth_AW"].ToString();
                    user.ActualGSM_BW = dtrow["ActualGSM_BW"].ToString();
                    user.ActualGSM_AW = dtrow["ActualGSM_AW"].ToString();

                    user.RequiredGSM = dtrow["RequiredGSM"].ToString();
                    user.NoOfThan = dtrow["NoOfThan"].ToString();
                    user.TotalQty = dtrow["TotalQty"].ToString();
                    user.Company = dtrow["Company"].ToString();
                    user.Address1 = dtrow["Address1"].ToString();
                    user.Address2 = dtrow["Address2"].ToString();
                    user.Address3 = dtrow["Address3"].ToString();
                    user.PH = dtrow["PH"].ToString();
                    user.RecordNo = dtrow["RecordNo"].ToString();
                    user.Recorddate = dtrow["Recorddate"].ToString();

                    user.KeyNo = dtrow["KeyNo"].ToString();
                    user.StyleNo = dtrow["StyleNo"].ToString();
                    user.Fabric = dtrow["Fabric"].ToString();
                    user.Colour = dtrow["Colour"].ToString();
                    user.Quality = dtrow["Quality"].ToString();
                    user.Buyer = dtrow["Buyer"].ToString();
                    user.Supplier = dtrow["Supplier"].ToString();

                    details.Add(user);
                }
            }
        }
        return details.ToArray();
    }

    public class CDetail
    {

        public string ShrinkageHeadid { get; set; }
        public string LT_Act_Before_Wash_Warp { get; set; }
        public string LT_Act_Before_Wash_Weft { get; set; }
        public string LT_Act_After_Wash_Warp { get; set; }
        public string LT_Act_After_Wash_Weft { get; set; }
        public string MD_Act_Before_Wash_Warp { get; set; }
        public string MD_Act_Before_Wash_Weft { get; set; }
        public string MD_Act_After_Wash_Warp { get; set; }
        public string MD_Act_After_Wash_Weft { get; set; }
        public string RB_Act_Before_Wash_Warp { get; set; }
        public string RB_Act_Before_Wash_Weft { get; set; }

        public string RB_Act_After_Wash_Warp { get; set; }
        public string RB_Act_After_Wash_Weft { get; set; }
        public string Avg_After_Wash_Warp { get; set; }
        public string Avg_After_Wash_Weft { get; set; }
        public string Avg_Shrinkage_Warp { get; set; }

        public string Avg_Shrinkage_Weft { get; set; }
        public string FabricWidth_BW { get; set; }
        public string FabricWidth_AW { get; set; }
        public string ActualGSM_BW { get; set; }
        public string ActualGSM_AW { get; set; }

        public string RequiredGSM { get; set; }
        public string NoOfThan { get; set; }
        public string TotalQty { get; set; }
        public string Company { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string Address3 { get; set; }
        public string PH { get; set; }
        public string RecordNo { get; set; }
        public string Recorddate { get; set; }
        public string KeyNo { get; set; }
        public string StyleNo { get; set; }
        public string Fabric { get; set; }
        public string Colour { get; set; }
        public string Quality { get; set; }
        public string Buyer { get; set; }
        public string Supplier { get; set; }

    }
    #endregion
    #region Check Duplicate Record
    [WebMethod]
    //    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CheckDuplicateRecord(string BuyerId, string StyleId, string KeyNo, string Supplier, string FabId, string Colour, string QualityId, string RecordNo)
    {
        DataTable dt = new DataTable();
        string Ret = "0";

        string str = String.Empty;

        str = "Select COUNT(*) from ol_ShrinkageMain where StyleId='" + StyleId + "' and KeyNo='" + KeyNo + "' and SupplierId='" + Supplier + "' ";
        str += " and FabricId='" + FabId + "' and ColourId='" + Colour + "' and QualityId='" + QualityId + "' and RecordNo<>'" + RecordNo + "'";
        Ret = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();


        return Ret;
    }


    #endregion

}