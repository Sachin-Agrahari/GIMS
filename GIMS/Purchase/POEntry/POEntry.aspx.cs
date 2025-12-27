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

public partial class Purchase_POEntry_POEntry : System.Web.UI.Page
{
    public static string Compcode = string.Empty;
    #region Load Event
    protected void Page_Load(object sender, EventArgs e)
    {
        Compcode = "GG239";
    }
    #endregion
    #region Bind Unit
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CUnits[] BindUnits()
    {
        DataTable dt = new DataTable();
        List<CUnits> details = new List<CUnits>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strbind = "OL_SPBindUnits";
            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CUnits Units = new CUnits();
                    Units.id = dtrow["ID"].ToString();
                    Units.Premises = dtrow["Premises"].ToString();
                    details.Add(Units);
                }
            }
        }
        return details.ToArray();
    }
    public class CUnits
    {
        public string id { get; set; }
        public string Premises { get; set; }
    }
    #endregion

    #region Bind Requision No
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CReqNo[] BindRequisition(string ReqNumbers)
    {
        DataTable dt = new DataTable();
        List<CReqNo> details = new List<CReqNo>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strbind = "OL_SPBindRequision '" + Compcode + "','" + ReqNumbers + "'";
            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CReqNo Units = new CReqNo();
                    Units.ReqNo = dtrow["req_no"].ToString();
                    details.Add(Units);
                }
            }
        }
        return details.ToArray();
    }
    public class CReqNo
    {
        public string ReqNo { get; set; }
    }
    #endregion

    #region Bind Vendors
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CVendor[] BindVendors()
    {
        DataTable dt = new DataTable();
        List<CVendor> details = new List<CVendor>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strbind = "OL_SP_BindParty";
            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CVendor Units = new CVendor();
                    Units.Id = dtrow["id"].ToString();
                    Units.Vendor = dtrow["Party"].ToString();
                    details.Add(Units);
                }
            }
        }
        return details.ToArray();
    }
    public class CVendor
    {
        public string Id { get; set; }
        public string Vendor { get; set; }
    }
    #endregion
    #region Bind PO Coordinator
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CPOCoordinator[] BindPOcoordinator()
    {
        DataTable dt = new DataTable();
        List<CPOCoordinator> details = new List<CPOCoordinator>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strbind = "OL_SPBindPOCoordinator";
            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CPOCoordinator UserDet = new CPOCoordinator();
                    UserDet.Id = dtrow["id"].ToString();
                    UserDet.User = dtrow["User"].ToString();
                    details.Add(UserDet);
                }
            }
        }
        return details.ToArray();
    }
    public class CPOCoordinator
    {
        public string Id { get; set; }
        public string User { get; set; }
    }
    #endregion
    #region Bind Contact Person
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CContactPerson[] BindContactPerson()
    {
        DataTable dt = new DataTable();
        List<CContactPerson> details = new List<CContactPerson>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strbind = "OL_SPBindContactPerson";
            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CContactPerson UserDet = new CContactPerson();
                    UserDet.Id = dtrow["id"].ToString();
                    UserDet.User = dtrow["User"].ToString();
                    details.Add(UserDet);
                }
            }
        }
        return details.ToArray();
    }
    public class CContactPerson
    {
        public string Id { get; set; }
        public string User { get; set; }
    }
    #endregion
    #region Get Main Grid data
    [WebMethod]
    public static List<Dictionary<string, object>> GetmainGridData(string Req_no)
    {

        DataTable dt = new DataTable();
  
        string  str = "OL_SPBindMainGrid  '" + Compcode + "','" + Req_no + "'";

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
    #region Bind Buyer
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CBuyerPopup[] BindBuyer()
    {
        DataTable dt = new DataTable();
        List<CBuyerPopup> details = new List<CBuyerPopup>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strbind = "OL_SPBindBuyer '" + Compcode + "'";
            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CBuyerPopup BuyerDet = new CBuyerPopup();
                    BuyerDet.Id = dtrow["id"].ToString();
                    BuyerDet.Buyer = dtrow["Buyer"].ToString();
                    details.Add(BuyerDet);
                }
            }
        }
        return details.ToArray();
    }
    public class CBuyerPopup
    {
        public string Id { get; set; }
        public string Buyer { get; set; }
    }
    #endregion
    #region Bind Style
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CStylePopup[] BindStyles(int Buyer)
    {
        DataTable dt = new DataTable();
        List<CStylePopup> details = new List<CStylePopup>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strbind = "OL_SPBindStyles '" + Compcode + "', " + Buyer + "";
            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CStylePopup StyleDet = new CStylePopup();
                    StyleDet.Id = dtrow["id"].ToString();
                    StyleDet.Styleno = dtrow["StyleNo"].ToString();
                    details.Add(StyleDet);
                }
            }
        }
        return details.ToArray();
    }
    public class CStylePopup
    {
        public string Id { get; set; }
        public string Styleno { get; set; }
    }
    #endregion
    #region Bind Key Number
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CKeyNoPopup[] BindKeyNumber(int Buyer, string styles)
    {
        DataTable dt = new DataTable();
        List<CKeyNoPopup> details = new List<CKeyNoPopup>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strbind = "OL_SPBindKeyNos '" + Compcode + "'," + Buyer + ",'" + styles + "'";
            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CKeyNoPopup KeynoDet = new CKeyNoPopup();
                    KeynoDet.KeyNo = dtrow["Key_Number"].ToString();
                    details.Add(KeynoDet);
                }
            }
        }
        return details.ToArray();
    }
    public class CKeyNoPopup
    {

        public string KeyNo { get; set; }
    }
    #endregion
    #region Bind Req No
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CPopupReqNo[] BindPopReqNo(string Keynos)
    {
        DataTable dt = new DataTable();
        List<CPopupReqNo> details = new List<CPopupReqNo>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strbind = "OL_SPBindReqNos '" + Compcode + "','" + Keynos.Trim() + "'";
            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CPopupReqNo ReqnoDet = new CPopupReqNo();
                    ReqnoDet.ReqNo = dtrow["Req_no"].ToString();
                    details.Add(ReqnoDet);
                }
            }
        }
        return details.ToArray();
    }
    public class CPopupReqNo
    {

        public string ReqNo { get; set; }
    }
    #endregion
    #region Bind Fabric
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CFabricPopup[] BindPopupFabric()
    {
        DataTable dt = new DataTable();
        List<CFabricPopup> details = new List<CFabricPopup>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strbind = "OL_SPBindFabric";
            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CFabricPopup FabDet = new CFabricPopup();
                    FabDet.Id = dtrow["id"].ToString();
                    FabDet.Fabric = dtrow["FABRIC"].ToString();
                    details.Add(FabDet);
                }
            }
        }
        return details.ToArray();
    }
    public class CFabricPopup
    {
        public string Id { get; set; }
        public string Fabric { get; set; }
    }
    #endregion
    #region Bind Print
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CPrintPopup[] BindPopupPrint(int fabric)
    {
        DataTable dt = new DataTable();
        List<CPrintPopup> details = new List<CPrintPopup>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strbind = "OL_SPBindPrint '" + Compcode + "'," + fabric + "";
            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CPrintPopup PrintDet = new CPrintPopup();
                    PrintDet.Id = dtrow["id"].ToString();
                    PrintDet.Print = dtrow["Print"].ToString();
                    details.Add(PrintDet);
                }
            }
        }
        return details.ToArray();
    }
    public class CPrintPopup
    {
        public string Id { get; set; }
        public string Print { get; set; }
    }
    #endregion
    #region Bind Colour
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CColourPopup[] BindPopupColour(int fabric, int PrintId)
    {
        DataTable dt = new DataTable();
        List<CColourPopup> details = new List<CColourPopup>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strbind = "OL_SPBindColour '" + Compcode + "'," + fabric + "," + PrintId + "";
            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CColourPopup ColorDet = new CColourPopup();
                    ColorDet.Id = dtrow["id"].ToString();
                    ColorDet.Colour = dtrow["Colour"].ToString();
                    details.Add(ColorDet);
                }
            }
        }
        return details.ToArray();
    }
    public class CColourPopup
    {
        public string Id { get; set; }
        public string Colour { get; set; }
    }
    #endregion
    #region Bind Quality
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CQualityPopup[] BindPopupQuality(int fabric, int PrintId, int ColorId)
    {
        DataTable dt = new DataTable();
        List<CQualityPopup> details = new List<CQualityPopup>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strbind = "OL_SPBindQuality '" + Compcode + "'," + fabric + "," + PrintId + "," + ColorId + "";
            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CQualityPopup QualityDet = new CQualityPopup();
                    QualityDet.Id = dtrow["id"].ToString();
                    QualityDet.Quality = dtrow["QUALITY"].ToString();
                    details.Add(QualityDet);
                }
            }
        }
        return details.ToArray();
    }
    public class CQualityPopup
    {
        public string Id { get; set; }
        public string Quality { get; set; }
    }
    #endregion
    #region Get Req Search Grid data
    [WebMethod]
    public static List<Dictionary<string, object>> GetReqSearchGridData(int Buyer, string Styles, string KeyNos, string ReqNos, int Fabric, int Print, int color, int Quality)
    {

        DataTable dt = new DataTable();


        string str = "OL_SPBindReqSearch '" + Compcode + "'," + Buyer + " ,'" + Styles + "','" + KeyNos + "','" + ReqNos + "'," + Fabric + " ," + Print + " ," + color + ", " + Quality + "";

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
