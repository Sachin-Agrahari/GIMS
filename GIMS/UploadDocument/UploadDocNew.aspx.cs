using Microsoft.ApplicationBlocks.Data;
//using Microsoft.SqlServer.Management.Smo;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;



public partial class UploadDocument_UploadDocNew : System.Web.UI.Page
{
    #region Global Variable
    public static string KeyNo { get; set; }
    public static string StyleNo { get; set; }
    public static string MatType { get; set; }
    public static string MID { get; set; }
    public static string PrintID { get; set; }
    public static string ColorID { get; set; }
    public static string QualityID { get; set; }
    public static string AccType { get; set; }
    public static string Size { get; set; }
    public static string Prccess { get; set; }
    public static string StyleName { get; set; }
    public static string GroupName { get; set; }
    #endregion
    #region PageLoad
    protected void Page_Load(object sender, EventArgs e)
    {
        KeyNo = Request.QueryString["KeyNo"].ToString();
        if (Request.QueryString["StyleNo"] != null)
        {
            StyleNo = Request.QueryString["StyleNo"].ToString();
        }
        if (Request.QueryString["MatType"] != null)
        {
            MatType = Request.QueryString["MatType"].ToString().Trim();
        }
        if (Request.QueryString["MID"] != null)
        {
            MID = Request.QueryString["MID"].ToString().Trim();
        }
        if (Request.QueryString["PrintID"] != null)
        {
            PrintID = Request.QueryString["PrintID"].ToString().Trim();
        }
        if (Request.QueryString["ColorID"] != null)
        {
            ColorID = Request.QueryString["ColorID"].ToString().Trim();
        }
        if (Request.QueryString["QualityID"] != null)
        {
            QualityID = Request.QueryString["QualityID"].ToString().Trim();
        }
        if (Request.QueryString["AccType"] != null)
        {
            AccType = Request.QueryString["AccType"].ToString().Trim();
        }
        if (Request.QueryString["Size"] != null)
        {
            Size = Request.QueryString["Size"].ToString().Trim();
        }
        if (Request.QueryString["Prccess"] != null)
        {
            Prccess = Request.QueryString["Prccess"].ToString().Trim();
        }
        if (Request.QueryString["StyleName"] != null)
        {
            StyleName = Request.QueryString["StyleName"].ToString().Trim();
        }
        string DocumentType = "";
        if (Request.QueryString["DocumentType"] != null)
        {
            DocumentType = Request.QueryString["DocumentType"].ToString().Trim();
        }
        GroupName = "";
        if (Request.QueryString["GroupName"] != null)
        {
            GroupName = Request.QueryString["GroupName"].ToString().Trim();
        }

        string PONumber = "";
        if (Request.QueryString["PONumber"] != null)
        {
            PONumber = Request.QueryString["PONumber"].ToString().Trim();
        }

        string LoginUser = Session["LoginName"].ToString();
        GGWebService ggService = new GGWebService();
        DataTable dtt = ggService.GetPermissions("DOCUMENT UPLOADER", LoginUser);

        string Fillter = "";
        foreach (DataRow row in dtt.Rows)
        {
            Fillter = row["PermissionName"].ToString();
        }

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + KeyNo + "','" + StyleNo + "','" + MatType + "','" + MID + "','" + PrintID
            + "','" + ColorID + "','" + QualityID + "','" + AccType + "','" + Size + "','" + Prccess + "','" + StyleName + "','" + LoginUser + "','" + Fillter
            + "','" + DocumentType + "','" + GroupName + "','" + PONumber + "');", true);

    }
    #endregion

    #region InsertMainData
    [WebMethod]
    public static string InsertMainData(string StyleID, string Keynumber, string DocumntType, string title, string UploadFile,
        string ID, string MatType, string MID, string PrintID, string ColorID, string QualityID, string AccType, string Size
        , string Prccess, string StyleSpefic, string LoginUser, string DocumentTypeID, string Remark,string PONumber)
    {

        string str = "select max(id) +1 from ol_tblStyleDocument";
        string MaxId = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

        int ret = 0;
        if (MaxId == "")
        {
            MaxId = "1";
        }

        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[20];
            paramsToStore[0] = new SqlParameter("@StyleID", SqlDbType.VarChar);
            paramsToStore[0].Value = StyleID;

            paramsToStore[1] = new SqlParameter("@Keynumber", SqlDbType.VarChar);
            paramsToStore[1].Value = Keynumber;

            paramsToStore[2] = new SqlParameter("@DocumentType", SqlDbType.NVarChar);
            paramsToStore[2].Value = DocumntType;

            paramsToStore[3] = new SqlParameter("@DocumentTitle", SqlDbType.NVarChar);
            paramsToStore[3].Value = title;

            paramsToStore[4] = new SqlParameter("@DocPath", SqlDbType.NVarChar);
            paramsToStore[4].Value = MaxId + "." + UploadFile;

            paramsToStore[5] = new SqlParameter("@ID", SqlDbType.NVarChar);
            paramsToStore[5].Value = ID;

            paramsToStore[6] = new SqlParameter("@MatType", SqlDbType.NVarChar);
            paramsToStore[6].Value = MatType;

            paramsToStore[7] = new SqlParameter("@MID", SqlDbType.Int);
            paramsToStore[7].Value = int.Parse(MID == "" ? "0" : MID);

            paramsToStore[8] = new SqlParameter("@PrintID", SqlDbType.Int);
            paramsToStore[8].Value = int.Parse(PrintID == "" ? "0" : PrintID);

            paramsToStore[9] = new SqlParameter("@ColorID", SqlDbType.Int);
            paramsToStore[9].Value = int.Parse(ColorID == "" ? "0" : ColorID);

            paramsToStore[10] = new SqlParameter("@QualityID", SqlDbType.Int);
            paramsToStore[10].Value = int.Parse(QualityID == "" ? "0" : QualityID);

            paramsToStore[11] = new SqlParameter("@AccType", SqlDbType.Int);
            paramsToStore[11].Value = int.Parse(AccType == "" ? "0" : AccType);

            paramsToStore[12] = new SqlParameter("@Size", SqlDbType.Int);
            paramsToStore[12].Value = int.Parse(Size == "" ? "0" : Size);

            paramsToStore[13] = new SqlParameter("@Proccess", SqlDbType.NVarChar);
            paramsToStore[13].Value = Prccess;

            paramsToStore[14] = new SqlParameter("@StyleSpefic", SqlDbType.Int);
            paramsToStore[14].Value = int.Parse(StyleSpefic == "" ? "0" : StyleSpefic);

            paramsToStore[15] = new SqlParameter("@FileName", SqlDbType.NVarChar);
            paramsToStore[15].Value = "." + UploadFile;

            paramsToStore[16] = new SqlParameter("@LoginUser", SqlDbType.NVarChar);
            paramsToStore[16].Value = LoginUser;

            paramsToStore[17] = new SqlParameter("@DocumentTypeID", SqlDbType.NVarChar);
            paramsToStore[17].Value = DocumentTypeID;

            paramsToStore[18] = new SqlParameter("@Remark", SqlDbType.NVarChar);
            paramsToStore[18].Value = Remark;

            paramsToStore[19] = new SqlParameter("@PONumber", SqlDbType.NVarChar);
            paramsToStore[19].Value = PONumber;

            ret = int.Parse(SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString
                , CommandType.StoredProcedure, "Sp_ol_tblStyleDocument", paramsToStore).ToString());

        }
        catch
        {
            ret = 0;
        }
        return ret.ToString();

    }
    #endregion

    #region Update Break
    [WebMethod]
    public static string Update(string StyleID, string Keynumber, string DocumntType, string title, string UploadFile, string ID)
    {
        int ret = 0;
        string MaxId = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString()
            , CommandType.Text, "select max(id) from ol_tblStyleDocument").ToString();

        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[6];
            paramsToStore[0] = new SqlParameter("@StyleID", SqlDbType.VarChar);
            paramsToStore[0].Value = StyleID;
            paramsToStore[1] = new SqlParameter("@Keynumber", SqlDbType.VarChar);
            paramsToStore[1].Value = Keynumber;

            paramsToStore[2] = new SqlParameter("@DocumentType", SqlDbType.NVarChar);
            paramsToStore[2].Value = DocumntType;

            paramsToStore[3] = new SqlParameter("@DocumentTitle", SqlDbType.NVarChar);
            paramsToStore[3].Value = title;

            paramsToStore[4] = new SqlParameter("@DocPath", SqlDbType.NVarChar);
            paramsToStore[4].Value = MaxId + UploadFile;


            paramsToStore[5] = new SqlParameter("@ID", SqlDbType.NVarChar);
            paramsToStore[5].Value = ID;


            ret = int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "Sp_ol_tblStyleDocument", paramsToStore).ToString());

        }
        catch
        {
        }
        return ret.ToString();
    }
    #endregion

    #region Bindtable
    #region Bind Table
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Bind_table[] BindDatatable(string Key_number, string StyleID,
        string MatType, string MID, string PrintID, string ColorID, string QualityID, string AccType, string Size, string Prccess
        , string Fillter, string FixDocumentType, string GroupName,string PO_Number)
    {
        DataTable dt = new DataTable();
        List<Bind_table> details = new List<Bind_table>();
        string str = "";

        if (MatType.Trim().ToUpper() == "F" || MatType.Trim().ToUpper() == "A")
        {
            str = "select isnull(DocPath2,DocPath) DocPathN, * from ol_tblStyleDocument where Key_number='" + Key_number + "' and StyleID='" + StyleID + "' and MaterialType='" + MatType
                + "'and MaterialId=" + MID + " and [Print]=" + PrintID + " and Color=" + ColorID + " and Quality=" + QualityID + " and AccType=" + AccType + " and Size=" + Size
                + " and Process='" + Prccess + "' ";
            if (FixDocumentType != "")
            {
                str += " and DocumentTypeID in (select ID from ol_tblStyleDocumentType where isnull(GroupName,'')  ='" + GroupName + "' and Name ='" + FixDocumentType + "') ";
            }
            str += " Order by DocumentType asc";

            //and (DocumentTypeID = " + FixDocumentType + " OR '" + FixDocumentType + "' ='') order by DocumentType asc";
        }
        else if (MatType.Trim().ToUpper() == "PO")
        {
            str = "select isnull(DocPath2,DocPath) DocPathN, * from ol_tblStyleDocument where Key_number='" + Key_number + "' and StyleID='" + StyleID + "' and PO_Number='" + PO_Number + "' ";            
            str += " Order by DocumentType asc";

            //and (DocumentTypeID = " + FixDocumentType + " OR '" + FixDocumentType + "' ='') order by DocumentType asc";
        } 
        else
        {
            str = "select isnull(DocPath2,DocPath) DocPathN, * from ol_tblStyleDocument where Key_number='" + Key_number + "' ";
            if (StyleID != "")
                str += " and StyleID='" + StyleID + "' ";

            if (FixDocumentType != "")
            {
                str += " and DocumentTypeID in (select ID from ol_tblStyleDocumentType where isnull(GroupName,'')  ='" + GroupName + "' and Name ='" + FixDocumentType + "') ";
            }
            str += " Order by DocumentType asc";
            //str += " and (DocumentTypeID = " + (FixDocumentType == "" ? "0" : FixDocumentType) + " OR '" + FixDocumentType + "' ='') order by DocumentType asc";
        }
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            Bind_table tbl = new Bind_table();
            tbl.ID = dtrow["ID"].ToString();
            tbl.Key_number = dtrow["Key_number"].ToString();
            tbl.DocumentType = dtrow["DocumentType"].ToString();
            tbl.DocumentTypeID = dtrow["DocumentTypeID"].ToString();
            tbl.DocumentTitle = dtrow["DocumentTitle"].ToString();
            tbl.DocPath = dtrow["DocPathN"].ToString();
            tbl.Remark = dtrow["Remark"].ToString();
            details.Add(tbl);
        }
        return details.ToArray();
    }
    public class Bind_table
    {
        public string ID { get; set; }
        public string Key_number { get; set; }
        public string DocumentType { get; set; }
        public string DocumentTitle { get; set; }
        public string DocumentTypeID { get; set; }
        public string DocPath { get; set; }
        public string Remark { get; set; }
    }
    #endregion
    #endregion


    #region Bind BindDocumentType
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static DoctType[] BindDocumentType(string Fillter,string GroupName,string FixDocumentType)
    {
        DataTable dt = new DataTable();
        List<DoctType> details = new List<DoctType>();
        CommanClass commanclass = new CommanClass();


        string str = "select * from ol_tblStyleDocumentType where (isnull(GroupName,'') = '"+ GroupName + "' and  PermisionType   Like '%" + Fillter + "%') OR (Name ='"+ FixDocumentType + "' and '' <> '" + FixDocumentType + "')  order by Name ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dtrow in dt.Rows)
            {
                DoctType Pobj = new DoctType();
                Pobj.NAME = dtrow["Name"].ToString();
                Pobj.NAMEID = dtrow["ID"].ToString();
                details.Add(Pobj);
            }
        }

        return details.ToArray();
    }
    public class DoctType
    {
        public string NAME { get; set; }
        public string NAMEID { get; set; }
    }
    #endregion

}



