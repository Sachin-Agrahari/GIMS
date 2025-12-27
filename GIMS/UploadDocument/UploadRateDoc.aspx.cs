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

//http://localhost:65529/UploadDocument/UploadRateDoc.aspx?RequestId=16

public partial class UploadDocument_UploadRateDoc : System.Web.UI.Page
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

    #endregion
    #region PageLoad
    protected void Page_Load(object sender, EventArgs e)
    {
        var RequestId = "0";
        if (Request.QueryString["RequestId"] != null)
        {
            RequestId = Request.QueryString["RequestId"].ToString();
        }

        var MatType = "";
        if (Request.QueryString["MatType"] != null)
        {
            MatType = Request.QueryString["MatType"].ToString();
        }

        string LoginUser = Session["LoginName"].ToString();
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + RequestId + "','" + LoginUser + "','" + MatType + "');", true);
    }
    #endregion

    #region InsertMainData
    [WebMethod]
    public static string InsertMainData(string RequestId, string Vendor, string Rate, string UOM, string LoginUser, string UploadFile,
        string Remark, string MatType)
    {
        string str = "";
        string ret = "0";

        try
        {
            str = " insert into tblRateUpload(RequestId,rate,UOM,Vendor,AttachmentPath,Remark,UserName,DTTM) ";
            str += "  values(" + RequestId + ",'" + Rate + "'," + UOM + "," + Vendor + ",'" + UploadFile + "','" + Remark + "','" + LoginUser + "',GetDate()) ";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString
                , CommandType.Text, str);

            str = "  update tblrateRequest Set rate=" + Rate + ",vendor=" + Vendor + ",User_Name='" + LoginUser + "',DTTM=getdate() where id = " + RequestId;
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            if (MatType == "A")
            {
                str = "   update SA Set SA.rate= T.rate from tblrateRequest T ";
                str += " 	left join Style_Accessory SA on T.FabAccID = SA.Id ";
                str += "where T.ID = " + RequestId;
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            }


            if (MatType == "F")
            {
                str = "   update SA Set SA.rate= T.rate from tblrateRequest T ";
                str += " 	left join Style_fabric SA on T.FabAccID = SA.Id ";
                str += "where T.ID = " + RequestId;
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            }

            str = " Select Max(ID) from tblRateUpload where RequestId =  " + RequestId;
            ret = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString
                , CommandType.Text, str).ToString();
        }
        catch
        {
            ret = "0";
        }
        return ret.ToString();

    }
    #endregion

    #region Update Break
    [WebMethod]
    public static string Update(string RequestId, string id, string Vendor, string Rate, string UOM, string LoginUser, string UploadFile,
        string Remark, string MatType)
    {
        string str = "";
        int ret = 0;
        try
        {
            str = " update tblRateUpload Set  rate=" + Rate + ",Vendor=" + Vendor + ",Remark='" + Remark + "' where id = " + id + "  ";
            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString
                , CommandType.Text, str);

            str = "  update tblrateRequest Set rate=" + Rate + ",vendor=" + Vendor + ",User_Name='" + LoginUser + "',DTTM=getdate() where id = " + RequestId;
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            if (MatType == "A")
            {
                str = "   update SA Set SA.rate= T.rate from tblrateRequest T ";
                str += " 	left join Style_Accessory SA on T.FabAccID = SA.Id ";
                str += "where T.ID = " + RequestId;
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            }
            
            if (MatType == "F")
            {
                str = "   update SA Set SA.rate= T.rate from tblrateRequest T ";
                str += " 	left join Style_fabric SA on T.FabAccID = SA.Id ";
                str += "where T.ID = " + RequestId;
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            }
        }
        catch
        {
            ret = 0;
        }
        return ret.ToString();
    }
    #endregion

    #region Bindtable
    #region Bind Table
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Bind_table[] BindDatatable(string RequestId, string MatType)
    {
        DataTable dt = new DataTable();
        List<Bind_table> details = new List<Bind_table>();
        string str = "";

        if (MatType == "A")
        {
            str = "	Select PR.N_CompCode,FR.Buyer ptymt,FR.Styleno Styleno,R.Key_Number,A.ACCESSORY + ' '+ isnull(SE.SIZEs,'') + ' '+ isnull(T.[TYPE],'') + ' '+ isnull(C.NAME,'') MatName ";
            str += "		,RU.vendor,R.id RequestID 				  ";
            str += "		,RU.rate,RU.Remark,RU.Remark ,U.UNITS UOM,P.Alias VendorName,RU.AttachmentPath DocPath,RU.id ,OC.OrderQty ";
            str += "	from tblrateRequest R ";
            str += "		Left join VW_FR_Style FR on FR.Key_number = R.Key_Number ";
            str += "		Left join OrderCalcQty OC on OC.Key_number = R.Key_Number ";
            str += "		left join STYLE S on S.id = R.StyleID ";
            str += "		left join ACCESSORY A on A.id = R.MatID ";
            str += "		left join [TYPE] T on T.id = R.TypeID ";
            str += "		left join SIZE1 SE on SE.id = R.SizeID ";
            str += "		Left join COLOUR C on C.id = R.ColourID ";
            str += "		Left Join PREMISES PR on PR.CompCode = R.Compcode				  ";
            str += "		Left Join EXPORT_ORDER EO WITH (NOLOCK)  on EO.KEY_NUMBER=R.Key_Number			    	 ";
            str += "		Left Join tblRateUpload RU on RU.RequestId = R.id ";
            str += "		Left Join conv_unit CU on CU.id =  R.PUOM ";
            str += "		left Join UNIT U on U.id =  CU.Punit ";
            str += "		Left Join PTY_MT P on P.Id = RU.Vendor ";
            str += "	where R.id = " + RequestId;
        }
        if (MatType == "F")
        {
            str = "	Select PR.N_CompCode,FR.Buyer ptymt,FR.Styleno Styleno,R.Key_Number,F.FABRIC + ' '+ isnull(Q.QUALITY,'') + ' '+ isnull(T.Name,'') + ' '+ isnull(C.NAME,'') MatName ";
            str += "		,RU.vendor,R.id RequestID 				  ";
            str += "		,RU.rate,RU.Remark,RU.Remark ,U.UNITS UOM,P.Alias VendorName,RU.AttachmentPath DocPath,RU.id ,OC.OrderQty ";
            str += "	from tblrateRequest R ";
            str += "		Left join VW_FR_Style FR on FR.Key_number = R.Key_Number ";
            str += "		Left join OrderCalcQty OC on OC.Key_number = R.Key_Number ";
            str += "		left join STYLE S on S.id = R.StyleID ";
            str += "		left join FABRIC F on F.id = R.MatID ";
            str += "		left join [PRINT] T on T.id = R.PrintID  ";
            str += "		left join QUALITY Q on Q.id = R.QualityID ";
            str += "		Left join COLOUR C on C.id = R.ColourID ";
            str += "		Left Join PREMISES PR on PR.CompCode = R.Compcode				  ";
            str += "		Left Join EXPORT_ORDER EO WITH (NOLOCK)  on EO.KEY_NUMBER=R.Key_Number			    	 ";
            str += "		Left Join tblRateUpload RU on RU.RequestId = R.id ";
            str += "		Left Join conv_unit CU on CU.id =  R.PUOM ";
            str += "		left Join UNIT U on U.id =  CU.Punit ";
            str += "		Left Join PTY_MT P on P.Id = RU.Vendor ";
            str += "	where R.id = " + RequestId;
        }


        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            Bind_table tbl = new Bind_table();
            tbl.RequestID = dtrow["RequestID"].ToString();
            tbl.ID = dtrow["id"].ToString();
            tbl.Styleno = dtrow["Styleno"].ToString();
            tbl.Key_number = dtrow["Key_Number"].ToString();
            tbl.Item = dtrow["MatName"].ToString();
            tbl.rate = dtrow["rate"].ToString();
            tbl.UOM = dtrow["UOM"].ToString();
            tbl.Vendor = dtrow["Vendor"].ToString();
            tbl.VendorName = dtrow["VendorName"].ToString();
            tbl.DocPath = dtrow["DocPath"].ToString();
            tbl.Remark = dtrow["Remark"].ToString();
            tbl.OrderQty = dtrow["OrderQty"].ToString();
            details.Add(tbl);
        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindVendor()
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();
            str = " Select 0 id,''  Name union All Select ID,Alias from  PTY_MT where [TYPE] Like'Acces%' Order by NAME   ";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                         CommandType.Text, str);
            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.DataId = dtrow["id"].ToString();
                Common.DataValue = dtrow["Name"].ToString();

                details.Add(Common);
            }

        }
        return details.ToArray();
    }



    public class CCommon
    {
        public string DataId { get; set; }
        public string CompCode { get; set; }
        public string DataValue { get; set; }
    }
    public class Bind_table
    {
        public string RequestID { get; set; }
        public string ID { get; set; }
        public string Key_number { get; set; }
        public string Styleno { get; set; }
        public string Item { get; set; }
        public string DocumentType { get; set; }
        public string DocumentTitle { get; set; }
        public string DocumentTypeID { get; set; }
        public string DocPath { get; set; }
        public string Remark { get; set; }
        public string rate { get; set; }
        public string UOM { get; set; }
        public string Vendor { get; set; }
        public string VendorName { get; set; }
        public string OrderQty { get; set; }
    }
    #endregion
    #endregion


    #region Bind BindDocumentType
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static DoctType[] BindDocumentType(string Fillter)
    {
        DataTable dt = new DataTable();
        List<DoctType> details = new List<DoctType>();
        CommanClass commanclass = new CommanClass();


        string str = "select * from ol_tblStyleDocumentType where PermisionType   Like '%" + Fillter + "%'  order by Name ";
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



