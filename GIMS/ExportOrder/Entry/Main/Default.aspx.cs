using DataAccess;
using GIMS.Models;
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


public partial class ExportOrder_Entry_Main_Default : System.Web.UI.Page
{
    #region Load Event
    public int CountLoad = 0;
    public static string StyleEntryPermission = "Yes";
    public static string LoginCompCode { get; set; }
    public static string LoginCompname { get; set; }
    public static string LoginUserName { get; set; }
    public static string RedirectKey_Number { get; set; }

    public static string FinId { get; set; }
    public static string Qty { get; set; }

    GGWebService ggService = new GGWebService();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {

            LoginUserName = Session["LoginName"].ToString();
            // LoginCompname = System.Windows.Forms.SystemInformation.ComputerName + "-" + Request.UserHostAddress;
            LoginCompname = Request.UserHostAddress;
            LoginCompCode = Session["CookieConnection"].ToString();

            DataTable dtt = new DataTable();
            int BOMPer = 0;
            int ORDERBreakupPer = 0;
            int SizeBreakupPer = 0;
            int ShippedStatusPer = 0;

            var AutoOpenStyleID = "";
            var AutoOpenStyle_Type = "";

            dtt = ggService.GetPermissions("BUYERORDER SEARCH", LoginUserName);
            DataView BOMPermission = new DataView();
            BOMPermission = dtt.DefaultView;
            BOMPermission.RowFilter = "PermissionName = 'BOM' ";

            if (BOMPermission.Count > 0)
            {
                BOMPer = 1;
            }
            BOMPermission.RowFilter = "PermissionName = 'ORDERBREAKUP'";

            if (BOMPermission.Count > 0)
            {
                ORDERBreakupPer = 1;
            }
            BOMPermission.RowFilter = "PermissionName = 'SIZEBREAKUP'";

            if (BOMPermission.Count > 0)
            {
                SizeBreakupPer = 1;
            }

            BOMPermission.RowFilter = "PermissionName = 'SHIPPEDSTATUSUPDATION'";
            if (BOMPermission.Count > 0)
            {
                ShippedStatusPer = 1;
            }

            if (Request.QueryString["StyleId"] != null)
                AutoOpenStyleID = Request.QueryString["StyleId"].ToString();

            if (Request.QueryString["StyleType"] != null)
                AutoOpenStyle_Type = Request.QueryString["StyleType"].ToString();



            if (Request.QueryString["Qty"] != null)
            {
                Qty = Request.QueryString["Qty"].ToString();
            }
            else
            {
                Qty = "0";
            }

            if (Request.QueryString["SessionUnit"] != null)
            {
                Session["CompanyUnit"] = Request.QueryString["SessionUnit"].ToString();
            }
            if (Request.QueryString["SessionCompCode"] != null)
            {
                Session["CookieConnection"] = Request.QueryString["SessionCompCode"].ToString();
            }

            string Fabric_Cordinator = "0";
            string Acc_Cordinator = "0";
            DataTable dt = new DataTable();
            string str = "Select isnull(Fabric_Cordinator,0) Fabric_Cordinator,ISNULL(Acc_Cordinator,0) Acc_Cordinator from PREMISES where CompCode = '" + LoginCompCode + "'";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {
                Fabric_Cordinator = dt.Rows[0][0].ToString();
                Acc_Cordinator = dt.Rows[0][1].ToString();
            }

            var PerMinCost = "0";
            var CSMV = "0";
            string ProjectFlag = "1";

            if (Request.QueryString["Key_Number"] != null)
            {
                RedirectKey_Number = Request.QueryString["Key_Number"].ToString();
                str = "Select Count(*) from STYLE_SIZE_DELIVERY where KEY_NUMBER = '" + RedirectKey_Number + "' and [STATUS] <> 'Projected' ";
                ProjectFlag = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
            }



            //if (Request.QueryString["Key_Number"] != null && Request.QueryString["FinId"] != null)
            //{
            //    RedirectKey_Number = Request.QueryString["Key_Number"].ToString();
            //    FinId = Request.QueryString["FinId"].ToString();
            //    ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + RedirectKey_Number + "','" + FinId + "','" +
            //       Qty + "','" + LoginUserName + "','" + LoginCompname + "','" + LoginCompCode + "','" + BOMPer + "','" + ORDERBreakupPer + "','" + SizeBreakupPer + "','" + ShippedStatusPer + "');", true);
            //}
            //else if (Request.QueryString["FinId"] != null)
            //{
            //    FinId = Request.QueryString["FinId"].ToString();
            //    ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('','" + FinId + "','" + Qty + "','" + LoginUserName + "','" + LoginCompname + "','" + LoginCompCode + "','" + BOMPer + "','" + ORDERBreakupPer + "','" + SizeBreakupPer + "','" + ShippedStatusPer + "');", true);
            //}

            if (Request.QueryString["Key_Number"] != null && Request.QueryString["FinId"] != null)
            {
                str = "Select dbo.Fun_GetPerMinCost( '" + RedirectKey_Number + "','') PERMINCOST, isnull(SMV,0) CSMV from EXPORT_ORDER where KEY_NUMBER = '" + RedirectKey_Number + "' ";
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
                if (dt.Rows.Count > 0)
                {
                    PerMinCost = dt.Rows[0][0].ToString();
                    CSMV = dt.Rows[0][1].ToString();
                }

                RedirectKey_Number = Request.QueryString["Key_Number"].ToString();
                FinId = Request.QueryString["FinId"].ToString();

                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + RedirectKey_Number + "','" + FinId + "','" +
                   Qty + "','" + LoginUserName + "','" + LoginCompname + "','" + LoginCompCode + "','" + BOMPer + "','" + ORDERBreakupPer + "','"
                   + SizeBreakupPer + "','" + ShippedStatusPer + "','" + AutoOpenStyleID + "','" + AutoOpenStyle_Type + "','" + Fabric_Cordinator
                   + "','" + Acc_Cordinator + "','" + PerMinCost + "','" + CSMV + "'," + ProjectFlag + ");", true);

            }
            else if (Request.QueryString["FinId"] != null)
            {
                str = "Select isnull(dbo.Fun_GetPerMinCost('','" + LoginCompCode + "'),0) ";
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
                if (dt.Rows.Count > 0)
                {
                    PerMinCost = dt.Rows[0][0].ToString();
                }

                FinId = Request.QueryString["FinId"].ToString();
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('','" + FinId + "','" + Qty + "','" + LoginUserName + "','"
                    + LoginCompname + "','" + LoginCompCode + "','" + BOMPer + "','" + ORDERBreakupPer + "','" + SizeBreakupPer + "','" + ShippedStatusPer + "','"
                    + AutoOpenStyleID + "','" + AutoOpenStyle_Type + "','" + Fabric_Cordinator + "','" + Acc_Cordinator
                    + "','" + PerMinCost + "','" + CSMV + "'," + ProjectFlag + ");", true);
            }
        }
    }
    #endregion
    #region Per Min Cost
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetPerMinCost(string Compcode)
    {
        string Return = "";
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataTable dt = new DataTable();
            str = "Select isnull(dbo.Fun_GetPerMinCost('','" + Compcode + "'),0) ";
            Return = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

        }
        return Return;
    }
    #endregion
    #region    Jquery Detail
    #region Bind Buyer
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]

    public static BuyerName[] BindBuyer()
    {

        DataTable dt = new DataTable();
        List<BuyerName> details = new List<BuyerName>();

        SqlParameter[] paramsToStore = new SqlParameter[1];
        paramsToStore[0] = new SqlParameter("@Permises", SqlDbType.NVarChar);
        paramsToStore[0].Size = 15;
        paramsToStore[0].Value = LoginCompCode;
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_Ol_PopulateBuyer", paramsToStore).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            BuyerName user = new BuyerName();
            user.Id = dtrow["Id"].ToString();
            user.Buyer = dtrow["Buyer"].ToString();
            details.Add(user);
        }

        return details.ToArray();
    }
    public class BuyerName
    {
        public string Id { get; set; }
        public string Buyer { get; set; }
    }
    #endregion
    #region Bind Brand
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Brand[] BindBrand(string BuyerID)
    {

        DataTable dt = new DataTable();
        List<Brand> details = new List<Brand>();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from ( Select '0' as id,'- Select -' as brand  UNION   Select id,brand from Brand where buyer='" + BuyerID + "') p order by brand asc").Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            Brand BrandDetail = new Brand();
            BrandDetail.Id = dtrow["Id"].ToString();
            BrandDetail.BrandName = dtrow["brand"].ToString();
            details.Add(BrandDetail);
        }


        return details.ToArray();
    }
    public class Brand
    {
        public string Id { get; set; }
        public string BrandName { get; set; }
    }
    #endregion
    #region Bind Division
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Division[] BindDivision(string BuyerID)
    {

        DataTable dt = new DataTable();
        List<Division> details = new List<Division>();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from ( Select '0' as id,'- Select -' as Division  UNION   Select id,Division from Division where Division is not null AND buyer='" + BuyerID + "') p order by Division asc").Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            Division DiviDetail = new Division();
            DiviDetail.Id = dtrow["Id"].ToString();
            DiviDetail.DivisionName = dtrow["Division"].ToString();
            details.Add(DiviDetail);
        }


        return details.ToArray();
    }
    public class Division
    {
        public string Id { get; set; }
        public string DivisionName { get; set; }
    }
    #endregion

    #region Bind season
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Season[] BindSeason(int FID)
    {
        DataTable dt = new DataTable();
        List<Season> details = new List<Season>();
        string str = "OL_SPBindSeason " + FID + ",'" + RedirectKey_Number + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            Season SeasonDetail = new Season();
            SeasonDetail.Id = dtrow["Id"].ToString();
            SeasonDetail.season = dtrow["season"].ToString();
            details.Add(SeasonDetail);
        }
        return details.ToArray();
    }
    public class Season
    {
        public string Id { get; set; }
        public string season { get; set; }
    }
    #endregion

    #region Bind GarmetsDesc
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static GarmetsDesc[] BindGarmetsDescription()
    {

        DataTable dt = new DataTable();
        List<GarmetsDesc> details = new List<GarmetsDesc>();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from (Select '0' as id,'- Select -' as Desc_1 UNION SELECT Desc_1 ID, Desc_1  From Description Where IsNull(Locked,'') <> 'Y')P Order By Desc_1").Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            GarmetsDesc DescDetail = new GarmetsDesc();
            DescDetail.Id = dtrow["Id"].ToString();
            DescDetail.Desc_1 = dtrow["Desc_1"].ToString();
            details.Add(DescDetail);
        }


        return details.ToArray();
    }
    public class GarmetsDesc
    {
        public string Id { get; set; }
        public string Desc_1 { get; set; }
    }
    #endregion

    #region Bind BomPremises
    [WebMethod(EnableSession = true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static BomPremises[] BindBomPremises()
    {

        DataTable dt = new DataTable();
        List<BomPremises> details = new List<BomPremises>();

        string str = " Select '0' as 'id', '- Select -' as PREMISES, '0' as CompCode    union   Select id,PREMISES,RTRIM(LTRIM(CompCode)) CompCode from Premises   where  Work_Online = 'Y' order by PREMISES asc";

        String value = (String)HttpContext.Current.Session["CookieConnection"];

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            BomPremises PremisesDetail = new BomPremises();
            PremisesDetail.CompCode = dtrow["CompCode"].ToString();
            PremisesDetail.PREMISES = dtrow["PREMISES"].ToString();
            details.Add(PremisesDetail);
        }


        return details.ToArray();
    }
    public class BomPremises
    {
        public string CompCode { get; set; }
        public string PREMISES { get; set; }
    }
    #endregion
    #region Bind Style
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Style[] BindStyle(string BuyerID, string FilterText, string KeyNO)
    {

        DataTable dt = new DataTable();
        List<Style> details = new List<Style>();

        try
        {

            SqlParameter[] paramsToStore = new SqlParameter[5];

            paramsToStore[0] = new SqlParameter("@BuyerID", SqlDbType.NVarChar);
            paramsToStore[0].Value = BuyerID;

            paramsToStore[1] = new SqlParameter("@FilterText", SqlDbType.NVarChar);
            paramsToStore[1].Value = FilterText;

            paramsToStore[2] = new SqlParameter("@KeyNO", SqlDbType.NVarChar);
            paramsToStore[2].Value = KeyNO;

            paramsToStore[3] = new SqlParameter("@MainStyle", SqlDbType.Int);
            paramsToStore[3].Value = 0;

            paramsToStore[4] = new SqlParameter("@StyleId", SqlDbType.Int);
            paramsToStore[4].Value = 0;


            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_Ol_PopulateStyle", paramsToStore).Tables[0];

            foreach (DataRow dtrow in dt.Rows)
            {
                Style StyleDetail = new Style();
                StyleDetail.Id = dtrow["Id"].ToString();
                StyleDetail.StyleNo = dtrow["StyleNo"].ToString();
                details.Add(StyleDetail);
            }
        }
        catch { }

        return details.ToArray();
    }
    public class Style
    {
        public string Id { get; set; }
        public string StyleNo { get; set; }
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Style[] BindMainStyleAndKey(string BuyerID, string FilterText, string KeyNO, string MainStyle, string StyleID)
    {

        DataTable dt = new DataTable();
        List<Style> details = new List<Style>();

        SqlParameter[] paramsToStore = new SqlParameter[5];

        paramsToStore[0] = new SqlParameter("@BuyerID", SqlDbType.NVarChar);
        paramsToStore[0].Value = BuyerID;

        paramsToStore[1] = new SqlParameter("@FilterText", SqlDbType.NVarChar);
        paramsToStore[1].Value = FilterText;

        paramsToStore[2] = new SqlParameter("@KeyNO", SqlDbType.NVarChar);
        paramsToStore[2].Value = KeyNO;

        paramsToStore[3] = new SqlParameter("@MainStyle", SqlDbType.NVarChar);
        paramsToStore[3].Value = MainStyle;

        paramsToStore[4] = new SqlParameter("@StyleId", SqlDbType.NVarChar);
        paramsToStore[4].Value = StyleID;

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_Ol_PopulateStyle", paramsToStore).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            Style StyleDetail = new Style();
            StyleDetail.Id = dtrow[0].ToString();
            StyleDetail.StyleNo = dtrow[1].ToString();
            details.Add(StyleDetail);
        }


        return details.ToArray();
    }


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string UpdateMainStyle(string KeyNo, string MainKeyNo)
    {

        string ret = "";
        string str = "";
        try
        {
            str = "Select Count(*) from EXPORT_ORDER where Key_Number='" + MainKeyNo + "'";

            if (SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString() != "0")
            {
                str = "update EXPORT_ORDER Set Main_Key_Number='" + MainKeyNo + "' where KEY_NUMBER = '" + KeyNo + "'";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
                ret = "Update Successfully";
            }
            else
                ret = "Key Number Not Exist !";
        }
        catch { }

        return ret.ToString();
    }


    #endregion
    #region Bind AGDesc
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static AGDesc[] BindAGDesc()
    {

        DataTable dt = new DataTable();
        List<AGDesc> details = new List<AGDesc>();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from ( Select '0' as id,'- Select -' as AGDesc  UNION   Select id,AGDesc from ageGroup where AGDesc is not null ) p order by AGDesc asc").Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            AGDesc AGDescDetail = new AGDesc();
            AGDescDetail.Id = dtrow["Id"].ToString();
            AGDescDetail.AGDescName = dtrow["AGDesc"].ToString();
            details.Add(AGDescDetail);
        }


        return details.ToArray();
    }
    public class AGDesc
    {
        public string Id { get; set; }
        public string AGDescName { get; set; }
    }
    #endregion
    #region Bind GarmentType
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static GarmentType[] BindGarmentType()
    {

        DataTable dt = new DataTable();
        List<GarmentType> details = new List<GarmentType>();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from ( Select '0' as id,'- Select -' as GarmentType  UNION   Select id,GarmentType from GarmentType where GarmentType is not null ) p order by GarmentType asc").Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            GarmentType GarmentTypeDetail = new GarmentType();
            GarmentTypeDetail.Id = dtrow["Id"].ToString();
            GarmentTypeDetail.GarmentTypeName = dtrow["GarmentType"].ToString();
            details.Add(GarmentTypeDetail);
        }


        return details.ToArray();
    }
    public class GarmentType
    {
        public string Id { get; set; }
        public string GarmentTypeName { get; set; }
    }
    #endregion
    #region Bind CatForPCDCal
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static description[] BindCatForPCDCal()
    {

        DataTable dt = new DataTable();
        List<description> details = new List<description>();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from ( Select '0' as id,'- Select -' as 'description'  UNION   Select id,[description] from styledesc where [description] is not null ) p order by [description] asc").Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            description descriptionDetail = new description();
            descriptionDetail.Id = dtrow["Id"].ToString();
            descriptionDetail.descriptionName = dtrow["description"].ToString();
            details.Add(descriptionDetail);
        }


        return details.ToArray();
    }
    public class description
    {
        public string Id { get; set; }
        public string descriptionName { get; set; }
    }
    #endregion
    #region Bind Fabric
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Fabric[] BindFabricDet(string Buyer)
    {

        DataTable dt = new DataTable();
        List<Fabric> details = new List<Fabric>();

        //string str = "Select top (case when '" + FilterText + "'='' then 100 else 10000 end)  * from (Select '0' as id,'- Select -' as Fabric ";
        //str += " Union Select id,Fabric from fabric) p where Fabric like '" + FilterText + "%'  order by Fabric asc";

        //string str = "Select   * from (Select '0' as id,'- Select -' as Fabric ";
        //str += " Union Select id,Fabric from fabric) p where Fabric like '" + FilterText + "%'  order by Fabric asc";

        //string str = "Select   * from (Select '0' as id,'- Select -' as Fabric ,1 cnt";
        //str += " Union Select distinct F.id,F.FABRIC,case when isnull(SF.id,0) = 0 then 0 else 1 end cnt ";
        //str += " from Fabric F ";
        //str += "     Left join Style_fabric SF on SF.Fabric = F.id ";
        //str += "     Left join Style_Ref_Key_Tag SR on SR.Style_Ref_Id = SF.Style_Ref_id  ";
        //str += "     Left Join EXPORT_ORDER EO  on EO.KEY_NUMBER = SR.Key_Number and Eo.BUYER_NAME = '" + Buyer + "' and ORDER_DATE >='2021-01-01' and Eo.Job_Buyer ='B'  ";
        //str += " ) p   Order by 3 desc,2  ";

        string str = "  with EO_fab ";
        str += " as ";
        str += "    ( ";
        str += "        Select distinct SF.fabric from EXPORT_ORDER EO  ";
        str += " 	        Left join Style_Ref_Key_Tag SR on EO.KEY_NUMBER = SR.Key_Number  ";
        str += " 	        Left Join  Style_fabric SF on  SR.Style_Ref_Id = SF.Style_Ref_id	";
        str += "        where Eo.BUYER_NAME = '" + Buyer + "' and Eo.Job_Buyer ='B' and ORDER_DATE >='2021-01-01'  and SF.id is not null ";
        str += "     ) ";

        str += "  Select  F.id,F.FABRIC,case when isnull(E.fabric,0) = 0 then 0 else 1 end ";
        str += "  from Fabric F ";
        str += "     Left Join EO_fab E on F.id = E.fabric ";
        str += " ORder by 3 desc,2 ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            Fabric FabricDetail = new Fabric();
            FabricDetail.Id = dtrow["Id"].ToString();
            FabricDetail.FabricName = dtrow["Fabric"].ToString();
            details.Add(FabricDetail);
        }


        return details.ToArray();
    }
    public class Fabric
    {
        public string Id { get; set; }
        public string FabricName { get; set; }
    }
    #endregion
    #region Bind Print
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Print[] BindPrint(string FilterText, string ActiveSearch)
    {

        DataTable dt = new DataTable();
        List<Print> details = new List<Print>();
        string str = "";
        if (FilterText == "")
        {
            str = "Select id,[Print],active from [PRINT] where active = 1 Order By 2 ";
        }
        else
            str = "Select  id,[Print],active from [PRINT] where [Print] like '" + FilterText + "%'  order by [Print]";

        if (ActiveSearch != "")
            str = "Select  id,[Print],active from [PRINT] where [Print] like '" + ActiveSearch + "' order by 2";


        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        if (FilterText != "")
        {
            str = "Update [Print] Set active = 1 where [Print] = '" + FilterText + "' ";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        }

        //    "Select * from ( Select '0' as id,'- Select -' as 'Print'  UNION   Select id,LTRIM(RTRIM([PRINT])) as 'Print' from [PRINT]  where [PRINT]<> '-'   ) p order by [PRINT] asc").Tables[0];
        Print PrintDetail = new Print();

        if (FilterText == "")
        {
            PrintDetail.Id = "0";
            PrintDetail.PrintName = "- Select -";
            details.Add(PrintDetail);
        }

        foreach (DataRow dtrow in dt.Rows)
        {
            PrintDetail = new Print();
            PrintDetail.Id = dtrow["Id"].ToString();
            PrintDetail.PrintName = dtrow["Print"].ToString();
            details.Add(PrintDetail);
        }

        return details.ToArray();
    }
    public class Print
    {
        public string Id { get; set; }
        public string PrintName { get; set; }
    }
    #endregion
    #region Bind Colour
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Colour[] BinColour(string Search, string ActiveSearch)
    {
        DataTable dt = new DataTable();
        List<Colour> details = new List<Colour>();
        string str = "";
        if (Search == "")
        {
            //str = " Select '0' as 'id','- Select -' as 'Colour',0 active  UNION ALL  ";
            str = "Select  id,NAME as 'Colour',active from COLOUR where active = 1 Order By 2";
        }
        else
            str = "Select  top 500 id,NAME as 'Colour',active from COLOUR where [NAME] like '" + Search + "%' order by [NAME]";

        if (ActiveSearch != "")
            str = "Select  top 500 id,NAME as 'Colour',active from COLOUR where [NAME] like '" + ActiveSearch + "' and active = 1  order by [NAME]";


        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (Search != "")
        {
            str = "Update [COLOUR] Set active = 1 where [NAME] = '" + Search + "' ";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        }

        Colour ColourDetail = new Colour();

        if (Search == "")
        {
            ColourDetail.Id = "0";
            ColourDetail.ColourName = "- Select -";
            details.Add(ColourDetail);
        }

        foreach (DataRow dtrow in dt.Rows)
        {
            ColourDetail = new Colour();
            ColourDetail.Id = dtrow["Id"].ToString();
            ColourDetail.ColourName = dtrow["Colour"].ToString();
            details.Add(ColourDetail);
        }

        return details.ToArray();
    }

    public class Colour
    {
        public string Id { get; set; }
        public string ColourName { get; set; }
    }
    #endregion
    #region Bind QUALITY
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static QUALITY[] BindQuality(string Fabric)
    {

        DataTable dt = new DataTable();
        List<QUALITY> details = new List<QUALITY>();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select id,QUALITY from (Select '0' as id,'- Select -' as 'QUALITY'  UNION   Select id,QUALITY from QUALITY   where FABRIC='" + Fabric + "' ) q  Order By case when id = 0 then 1 else 2 end,2 ").Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            QUALITY QUALITYDetail = new QUALITY();
            QUALITYDetail.Id = dtrow["Id"].ToString();
            QUALITYDetail.QUALITYName = dtrow["QUALITY"].ToString();
            details.Add(QUALITYDetail);
        }


        return details.ToArray();
    }
    public class QUALITY
    {
        public string Id { get; set; }
        public string QUALITYName { get; set; }
    }
    #endregion
    #region Bind Colour_Type
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Colour_Type[] BinColour_Type()
    {

        DataTable dt = new DataTable();
        List<Colour_Type> details = new List<Colour_Type>();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from (Select '0' as id,'- Select -' as 'Colour_Type'  UNION   select ID,Colour_Type from Colour_Type where ID<>1) p order by Colour_Type asc").Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            Colour_Type Colour_TypeDetail = new Colour_Type();
            Colour_TypeDetail.Id = dtrow["Id"].ToString();
            Colour_TypeDetail.Colour_TypeName = dtrow["Colour_Type"].ToString();
            details.Add(Colour_TypeDetail);
        }


        return details.ToArray();
    }
    public class Colour_Type
    {
        public string Id { get; set; }
        public string Colour_TypeName { get; set; }
    }
    #endregion
    #region Bind Width
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Width[] BinWidth(string Fabric, string Quality)
    {

        DataTable dt = new DataTable();
        List<Width> details = new List<Width>();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from (Select '0' as id,'- Select -' as 'Width'  UNION   select ID,Cast(Width as nvarchar(50)) as Width from fabricWidth where Fabric='" + Fabric + "' AND Quality='" + Quality + "') p order by Width asc").Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            Width WidthDetail = new Width();
            WidthDetail.Id = dtrow["Id"].ToString();
            WidthDetail.Widthname = dtrow["Width"].ToString();
            details.Add(WidthDetail);
        }


        return details.ToArray();
    }
    public class Width
    {
        public string Id { get; set; }
        public string Widthname { get; set; }
    }
    #endregion
    #region Bind ConsuptionUnit
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static ConsuptionUnit[] BindConsuptionUnit()
    {

        DataTable dt = new DataTable();
        List<ConsuptionUnit> details = new List<ConsuptionUnit>();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text,
            " Select * from (Select '0' as id,'- Select -' as 'UNITS'  UNION select id,UNITS from Unit where MatType = 'B' and id <> 14 )P order by id").Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            ConsuptionUnit ConsuptionUnitDetail = new ConsuptionUnit();
            ConsuptionUnitDetail.Id = dtrow["Id"].ToString();
            ConsuptionUnitDetail.UNITS = dtrow["UNITS"].ToString();
            details.Add(ConsuptionUnitDetail);
        }


        return details.ToArray();
    }
    public class ConsuptionUnit
    {
        public string Id { get; set; }
        public string UNITS { get; set; }
    }
    #endregion
    #region Bind Purchase Unit
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static PurchaseUnit[] BindPurchaseUnit(string CUnitID)
    {
        DataTable dt = new DataTable();
        List<PurchaseUnit> details = new List<PurchaseUnit>();
        string str = " select * from conv_unit where iunit = " + CUnitID;
        str = " Select * from (Select '0' as id,'- Select -' as 'Description'  UNION select  min(id) id,[Description] from conv_unit where iunit = '"
            + CUnitID + "' and  [Description] in (Select UNITS from Unit where MatType = 'B')  Group by [Description] )P order by id";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            PurchaseUnit PurchaseUnittDetail = new PurchaseUnit();
            PurchaseUnittDetail.Id = dtrow["Id"].ToString();
            PurchaseUnittDetail.PUNIT = dtrow["Description"].ToString();
            details.Add(PurchaseUnittDetail);
        }
        return details.ToArray();
    }
    public class PurchaseUnit
    {
        public string Id { get; set; }
        public string PUNIT { get; set; }
    }
    #endregion

    #region Bind Process_Type
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Process_Type[] BindProcess_Type()
    {

        DataTable dt = new DataTable();
        List<Process_Type> details = new List<Process_Type>();
        string str = "SELECT * FROM ( SELECT '0' AS id, '- Select -' AS 'Process_Type' 	UNION select id,Process_Type from Process) p ORDER BY Process_Type ASC";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            Process_Type Process_TypeDetail = new Process_Type();
            Process_TypeDetail.Id = dtrow["Id"].ToString();
            Process_TypeDetail.Process_TypeName = dtrow["Process_Type"].ToString();
            details.Add(Process_TypeDetail);
        }


        return details.ToArray();
    }
    public class Process_Type
    {
        public string Id { get; set; }
        public string Process_TypeName { get; set; }
    }
    #endregion

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Process_Type[] BindWash_Process()
    {

        DataTable dt = new DataTable();
        List<Process_Type> details = new List<Process_Type>();
        string str = "SELECT * FROM ( SELECT '0' AS id, '- Select -' AS 'WashName' 	UNION Select id,WashName  from Wash_Process) p ORDER BY WashName ASC";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            Process_Type Process_TypeDetail = new Process_Type();
            Process_TypeDetail.Id = dtrow["id"].ToString();
            Process_TypeDetail.Process_TypeName = dtrow["WashName"].ToString();
            details.Add(Process_TypeDetail);
        }


        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Process_Type[] BindStyle_Cordinator()
    {

        DataTable dt = new DataTable();
        List<Process_Type> details = new List<Process_Type>();
        string str = "SELECT * FROM (Select  id,[LOGIN] from USER_RIGHT where User_Type =  'PPC' and USER_STATUS = 0) p ORDER BY 2 ASC";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            Process_Type Process_TypeDetail = new Process_Type();
            Process_TypeDetail.Id = dtrow["id"].ToString();
            Process_TypeDetail.Process_TypeName = dtrow["LOGIN"].ToString();
            details.Add(Process_TypeDetail);
        }


        return details.ToArray();
    }

    #region Bind PrefferedSupplier
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static PrefferedSupplier[] BindPrefferedSupplier()
    {

        DataTable dt = new DataTable();
        List<PrefferedSupplier> details = new List<PrefferedSupplier>();

        string str = "SELECT * FROM ( SELECT '0' AS id, '- Select -' AS 'Alias' UNION 	SELECT DISTINCT P.id,P.NAME as 'Alias' 	FROM PTY_MT p 	LEFT JOIN Pty_mt_type m ON p.ID = M.Pty_mtID WHERE ( 	Isnull(p.Type, '') = 'Fabric Supplier' OR Isnull(m.Type, '') = 'Fabric Supplier' ) AND P.Pimport = 1 ) q ORDER BY Alias ASC  ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            PrefferedSupplier PrefferedSupplierDetail = new PrefferedSupplier();
            PrefferedSupplierDetail.Id = dtrow["Id"].ToString();
            PrefferedSupplierDetail.Alias = dtrow["Alias"].ToString();
            details.Add(PrefferedSupplierDetail);
        }


        return details.ToArray();
    }
    public class PrefferedSupplier
    {
        public string Id { get; set; }
        public string Alias { get; set; }
    }
    #endregion
    #region Bind COUNTRY
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static COUNTRY[] BindCOUNTRY()
    {

        DataTable dt = new DataTable();
        List<COUNTRY> details = new List<COUNTRY>();

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from (Select 0 as 'id','- Select -' as COUNTRY Union Select id,COUNTRY from COUNTRY) p  Order by p.COUNTRY").Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            COUNTRY COUNTRYDetail = new COUNTRY();
            COUNTRYDetail.Id = dtrow["Id"].ToString();
            COUNTRYDetail.COUNTRYName = dtrow["COUNTRY"].ToString();
            details.Add(COUNTRYDetail);
        }


        return details.ToArray();
    }
    public class COUNTRY
    {
        public string Id { get; set; }
        public string COUNTRYName { get; set; }
    }
    #endregion
    #region Bind PREMISES
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static PREMISES[] BindPREMISES()
    {

        DataTable dt = new DataTable();
        List<PREMISES> details = new List<PREMISES>();
        string str = " Select '0' as 'id', '- Select -' as PREMISES, '0' as CompCode    union   Select id,PREMISES,RTRIM(LTRIM(CompCode)) CompCode from Premises   where  Work_Online = 'Y' order by PREMISES asc ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            PREMISES PREMISESDetail = new PREMISES();
            PREMISESDetail.Id = dtrow["Id"].ToString();
            PREMISESDetail.PREMISESName = dtrow["PREMISES"].ToString();
            PREMISESDetail.CompCode = dtrow["CompCode"].ToString();
            details.Add(PREMISESDetail);
        }


        return details.ToArray();
    }
    public class PREMISES
    {
        public string Id { get; set; }
        public string PREMISESName { get; set; }
        public string CompCode { get; set; }
    }
    #endregion
    #region Bind SamplingMerchant
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static SamplingMerchant[] BindSamplingMerchant(string BuyerID)
    {

        string str = " with EO_fab ";
        str += " as ";
        str += "    ( ";
        str += "  Select distinct EO.MERCHANDISER from EXPORT_ORDER EO   ";
        str += "   where Eo.BUYER_NAME = " + BuyerID + " and Eo.Job_Buyer ='B' and ORDER_DATE >='2021-01-01'   ";
        str += "  ) ";

        str += "  Select  u.id,u.[User],case when isnull(E.MERCHANDISER,0) = 0 then 0 else 1 end ";
        str += "  from user_right u ";
        str += "       Left Join EO_fab E on u.id = E.MERCHANDISER ";
        str += "  ORder by 3 desc,2 ";

        DataTable dt = new DataTable();
        List<SamplingMerchant> details = new List<SamplingMerchant>();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        // "Select * from (Select '0' as 'id','- Select -' as 'User' UNION Select id,[User] from user_right where Dept = 12  ) p order by [User] asc"
        foreach (DataRow dtrow in dt.Rows)
        {
            SamplingMerchant SamplingMerchantDetail = new SamplingMerchant();
            SamplingMerchantDetail.Id = dtrow["Id"].ToString();
            SamplingMerchantDetail.User = dtrow["User"].ToString();
            details.Add(SamplingMerchantDetail);
        }
        return details.ToArray();
    }
    public class SamplingMerchant
    {
        public string Id { get; set; }
        public string User { get; set; }
    }
    #endregion
    #region Bind FabricCoordinationForTnA
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static FabricCoordinationForTnA[] BindFabricCoordinationForTnA(string PreValue)
    {

        DataTable dt = new DataTable();
        List<FabricCoordinationForTnA> details = new List<FabricCoordinationForTnA>();

        //  if (PreValue == "0")
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from (Select '0' as 'id','- Select -' as 'User' Union SELECT  id,[USER] FROM USER_RIGHT WHERE PO_Fab_COORDINATOR = 1 And Isnull([User],'') <> ''  ) p Order by [User] asc").Tables[0];
        //  else
        //     dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from (Select '0' as 'id','- Select -' as 'User' Union SELECT  id,[USER] FROM USER_RIGHT WHERE id=" + PreValue + " ) p Order by [User] asc").Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            FabricCoordinationForTnA FabricCoordinationForTnADetail = new FabricCoordinationForTnA();
            FabricCoordinationForTnADetail.Id = dtrow["Id"].ToString();
            FabricCoordinationForTnADetail.User = dtrow["User"].ToString();
            details.Add(FabricCoordinationForTnADetail);
        }


        return details.ToArray();
    }
    public class FabricCoordinationForTnA
    {
        public string Id { get; set; }
        public string User { get; set; }
    }
    #endregion
    #region Bind ProductionMerchandiser
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static ProductionMerchandiser[] BindProductionMerchandiser(string BuyerID)
    {

        DataTable dt = new DataTable();
        List<ProductionMerchandiser> details = new List<ProductionMerchandiser>();

        string str = " with EO_fab ";
        str += " as ";
        str += "    ( ";
        str += "  Select distinct EO.PRODMERCHANDISER from EXPORT_ORDER EO   ";
        str += "   where Eo.BUYER_NAME = " + BuyerID + " and Eo.Job_Buyer ='B' and ORDER_DATE >='2021-01-01'   ";
        str += "  ) ";

        str += "  Select  u.id,u.[User],case when isnull(E.PRODMERCHANDISER,0) = 0 then 0 else 1 end ";
        str += "  from user_right u ";
        str += "       Left Join EO_fab E on u.id = E.PRODMERCHANDISER ";
        str += "  ORder by 3 desc,2 ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text,
           str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            ProductionMerchandiser ProductionMerchandiserDetail = new ProductionMerchandiser();
            ProductionMerchandiserDetail.Id = dtrow["Id"].ToString();
            ProductionMerchandiserDetail.User = dtrow["User"].ToString();
            details.Add(ProductionMerchandiserDetail);
        }


        return details.ToArray();
    }
    public class ProductionMerchandiser
    {
        public string Id { get; set; }
        public string User { get; set; }
    }
    #endregion
    #region Bind AccCoordinationForTnA
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static AccCoordinationForTnA[] BindAccCoordinationForTnA(string PreValue)
    {

        DataTable dt = new DataTable();
        List<AccCoordinationForTnA> details = new List<AccCoordinationForTnA>();

        // if (PreValue == "0")
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from (Select '0' as 'id','- Select -' as 'User' Union SELECT  id,[USER] FROM USER_RIGHT WHERE PO_ACC_COORDINATOR = 1 And Isnull([User],'') <> ''   ) p Order by [User] asc").Tables[0];
        // else
        //     dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from (Select '0' as 'id','- Select -' as 'User' Union SELECT  id,[USER] FROM USER_RIGHT WHERE id=" + PreValue + " ) p Order by [User] asc").Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            AccCoordinationForTnA AccCoordinationForTnADetail = new AccCoordinationForTnA();
            AccCoordinationForTnADetail.Id = dtrow["Id"].ToString();
            AccCoordinationForTnADetail.User = dtrow["User"].ToString();
            details.Add(AccCoordinationForTnADetail);
        }


        return details.ToArray();
    }
    public class AccCoordinationForTnA
    {
        public string Id { get; set; }
        public string User { get; set; }
    }
    #endregion
    #region Bind PDForTnA
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static PDForTnA[] BindPDForTnA()
    {

        DataTable dt = new DataTable();
        List<PDForTnA> details = new List<PDForTnA>();

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from (Select '0' as 'id','- Select -' as 'User' Union SELECT id,[User] FROM   USER_RIGHT where DEPT='12') p Order by [User] asc").Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            PDForTnA PDForTnADetail = new PDForTnA();
            PDForTnADetail.Id = dtrow["Id"].ToString();
            PDForTnADetail.User = dtrow["User"].ToString();
            details.Add(PDForTnADetail);
        }


        return details.ToArray();
    }
    public class PDForTnA
    {
        public string Id { get; set; }
        public string User { get; set; }
    }
    #endregion
    #region Bind Manufacturing PREMISES
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static ManPREMISES[] BindManuPremises()
    {

        DataTable dt = new DataTable();
        List<ManPREMISES> details = new List<ManPREMISES>();

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            CommandType.Text, "Select '0' as 'id', '- Select -' as PREMISES, '0' as CompCode    union   Select id,PREMISES,RTRIM(LTRIM(CompCode)) CompCode from Premises   where  Work_Prod = 'Y' Or  ID=59 order by PREMISES asc ").Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            ManPREMISES PREMISESDetail = new ManPREMISES();
            PREMISESDetail.Id = dtrow["Id"].ToString();
            PREMISESDetail.PREMISES = dtrow["PREMISES"].ToString();
            PREMISESDetail.CompCode = dtrow["CompCode"].ToString();
            details.Add(PREMISESDetail);
        }


        return details.ToArray();
    }
    public class ManPREMISES
    {
        public string Id { get; set; }
        public string PREMISES { get; set; }
        public string CompCode { get; set; }
    }
    #endregion
    #region Bind MainStyleNo
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static MainStyleNo[] BindMainStyleNo(string BuyerID, string StyleNo)
    {

        DataTable dt = new DataTable();
        List<MainStyleNo> details = new List<MainStyleNo>();

        string str = "sp_PopulateMainStyleNo '" + BuyerID + "', '" + StyleNo + "', '" + LoginCompCode + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            MainStyleNo MainStyleNoDetail = new MainStyleNo();
            MainStyleNoDetail.Id = dtrow["Id"].ToString();
            MainStyleNoDetail.StyleNo = dtrow["StyleNo"].ToString();
            details.Add(MainStyleNoDetail);
        }


        return details.ToArray();
    }
    public class MainStyleNo
    {
        public string Id { get; set; }
        public string StyleNo { get; set; }
    }
    #endregion
    #region Bind MaiKeyNumber
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static MaiKeyNumber[] BindMaiKeyNumber(string StyleNo)
    {

        DataTable dt = new DataTable();
        List<MaiKeyNumber> details = new List<MaiKeyNumber>();

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, " Select * from (Select '0' as 'id','- Select -' as 'KEY_NUMBER'  UNION select id,KEY_NUMBER  from export_order where KEY_NUMBER not like 'SO%' AND KEY_NUMBER not like 'JO%'   AND Style='" + StyleNo + "') p   Order By KEY_NUMBER asc").Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            MaiKeyNumber MaiKeyNumberDetail = new MaiKeyNumber();
            MaiKeyNumberDetail.Id = dtrow["Id"].ToString();
            MaiKeyNumberDetail.KEY_NUMBER = dtrow["KEY_NUMBER"].ToString();
            details.Add(MaiKeyNumberDetail);
        }


        return details.ToArray();
    }
    public class MaiKeyNumber
    {
        public string Id { get; set; }
        public string KEY_NUMBER { get; set; }
    }
    #endregion
    #region Bind TemplateName
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static TemplateName[] BindTemplateName()
    {

        DataTable dt = new DataTable();
        List<TemplateName> details = new List<TemplateName>();

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, " select * from (select '-Select-' as 'TEM_NM' union all SELECT DISTINCT TEM_NM FROM Template Where Tem_Type = 'P' And Isnull(MV_Active,'') In ('Y','') ) p Order By TEM_NM").Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            TemplateName TemplateNameDetail = new TemplateName();
            TemplateNameDetail.TEM_NM = dtrow["TEM_NM"].ToString();
            details.Add(TemplateNameDetail);
        }


        return details.ToArray();
    }
    public class TemplateName
    {

        public string TEM_NM { get; set; }
    }
    #endregion
    #region Bind Currency
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Currency[] BindCurrency()
    {

        DataTable dt = new DataTable();
        List<Currency> details = new List<Currency>();

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from (Select  '- Select -' as 'Currency' Union  select distinct Currency from COUNTRY where Currency <>'' ) p Order by Currency asc").Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            Currency CurrencyDetail = new Currency();
            CurrencyDetail.CurrencyName = dtrow["Currency"].ToString();
            details.Add(CurrencyDetail);
        }


        return details.ToArray();
    }
    public class Currency
    {

        public string CurrencyName { get; set; }
    }
    #endregion

    #region save main record
    [WebMethod]
    public static string Insert(string OrderType, string OrderRecDate, string GarmentDesc, string Quantity, string QuantityUnit
        , string QuantitySet, string GarmentDress, string Buyer, string Brand,
        string Division, string Season, string Style, string Segment, string ActSegments, string WashProcess, string SegmentType, string AgeGroup, string TypeOfGarment, string CatForPCDCal, string Fabric, string Print, string Colour,
        string Quality, string ColourType, string CostingSMV, string BOMPremises, string Width, string CuttingAvg, string PurchaseType, string ConUOM, string PurUOM, string GarmentDesc_Text,
        string Process, string GSM, string ReqQty, string WastageClaimed, string MarkerWastage, string TotalQty, string DlvTerms, string PaymentTerms, string ShippedMode, string InHouseDate,
        string PreferredSupplier, string FabriRemarks, string Country, string Quantity_DeliveryPlan, string Mode, string Premises, string DeliveryDate, string PCD, string OrderPrice,
        string OrderPriceType, string Currency, string CurrencyConvRate, string CostingConvRate, string DlvTermsPriceDetail, string SampMerch, string ProdMerch, string PDForTA,
        string FabCoordinatror, string AccCoordinator, string ManufacturingUnit, string MainStyleNo, string StyleType, string MainKeyNo, string TemplateName, string PaymentCoordinator,
        string PaymentPhone, string PaymnetEmail, string MerchCoordinator, string MerchPhone, string MerchEmail, string FabricCost, string AccCost, string ProdCost, string OtherCost,
        string Total, string Prod_IDs, string Prod_Types, string Prod_Cost, string Other_IDs, string Other_Types, string Other_Cost, string savetype, string OldKeyNumber, string BuyerName, string StyleQty, string LoginUserName, string LoginCompname, string LoginCompCode,
        string StyleBud1_ID, string StyleBud1_Fabric, string StyleBud1_Acc, string StyleBud1_Prod, string StyleBud1_Other,
        string StyleBud2_ID, string StyleBud2_Fabric, string StyleBud2_Acc, string StyleBud2_Prod, string StyleBud2_Other,
        string StyleBud3_ID, string StyleBud3_Fabric, string StyleBud3_Acc, string StyleBud3_Prod, string StyleBud3_Other,
        string StyleBud4_ID, string StyleBud4_Fabric, string StyleBud4_Acc, string StyleBud4_Prod, string StyleBud4_Other,
        string StyleBud5_ID, string StyleBud5_Fabric, string StyleBud5_Acc, string StyleBud5_Prod, string StyleBud5_Other,
        string EmbCost, string BulkFabricExpected, string DocketHO, string RateConfirm_date, string Approxstitches,
        string TxtFinWidth, string ddlLab_Test, string ddlJapan_PO, string ddlLining_Used, string GSM_to, string EmbroideryType, string KI_Number, string StyleCoOrdinator 
        )
    {
        //LoginUserName = HttpContext.Current.Session["LoginName"].ToString();
        //LoginCompname = HttpContext.Current.Session["CookieConnection"].ToString() + "-" + HttpContext.Current.Request.UserHostAddress;
        //LoginCompCode = HttpContext.Current.Session["CookieConnection"].ToString();
        General objGen = new General();
        DataTable dt = new DataTable();
        try
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            string str = "", NewEODLogID="";
            if (OldKeyNumber != "")
            {
                str = "Sp_CreateExportOrder_OldLog '" + OldKeyNumber + "','BuyerOrder','" + LoginUserName + "'";
                SqlHelper.ExecuteNonQuery(con, CommandType.Text, str);
            }

            str = " Select isnull(max(TranNo),0)+1 from Export_order_LOG ";
            NewEODLogID = SqlHelper.ExecuteScalar(con, CommandType.Text, str).ToString();

            str = "Sp_BOOrder_Log '" + OldKeyNumber + "','" + NewEODLogID + "','Before','" + objGen.GetUser() + "','" + objGen.GetUserIP() + "','BOOrder'";
            SqlHelper.ExecuteNonQuery(con, CommandType.Text, str).ToString();

            SqlCommand cmd = new SqlCommand("sp_InsertBuyerOrder_Consolidate", con);
            cmd.CommandType = CommandType.StoredProcedure;
            if (con.State == ConnectionState.Closed)
                con.Open();

            cmd.Parameters.AddWithValue("@OrderType", Convert.ToInt32((OrderType == "" ? "0" : OrderType)));
            cmd.Parameters.AddWithValue("@OrderRecDate", OrderRecDate);
            cmd.Parameters.AddWithValue("@GarmentDesc", GarmentDesc);
            cmd.Parameters.AddWithValue("@Quantity", Convert.ToInt32((Quantity == "" ? "0" : Quantity)));
            cmd.Parameters.AddWithValue("@QuantityUnit", QuantityUnit.ToUpper());
            cmd.Parameters.AddWithValue("@QuantitySet", Convert.ToInt32((QuantitySet.Trim() == "") ? "1" : QuantitySet));
            cmd.Parameters.AddWithValue("@GarmentDress", GarmentDress);

            cmd.Parameters.AddWithValue("@Buyer", Buyer);
            cmd.Parameters.AddWithValue("@Brand", Brand);
            cmd.Parameters.AddWithValue("@Division", Division);
            cmd.Parameters.AddWithValue("@Season", Season);
            cmd.Parameters.AddWithValue("@Style", Style);
            cmd.Parameters.AddWithValue("@Segment", Segment);
            cmd.Parameters.AddWithValue("@ActSegments", ActSegments);
            cmd.Parameters.AddWithValue("@SegmentType", SegmentType);
            cmd.Parameters.AddWithValue("@WashProcess", WashProcess);
            cmd.Parameters.AddWithValue("@Approxstitches", Approxstitches);

            cmd.Parameters.AddWithValue("@EmbroideryType", EmbroideryType);

            cmd.Parameters.AddWithValue("@AgeGroup", AgeGroup);
            cmd.Parameters.AddWithValue("@TypeOfGarment", TypeOfGarment);
            cmd.Parameters.AddWithValue("@CatForPCDCal", CatForPCDCal);
            //BuyerName.Substring(BuyerName.Length - 3) == "(Y)" &&
            if (Convert.ToInt32((OrderType == "" ? "0" : OrderType)) == 1)
            {
                cmd.Parameters.AddWithValue("@Missy", 0);
                cmd.Parameters.AddWithValue("@MissyQty", 0);

                cmd.Parameters.AddWithValue("@Mama", 0);
                cmd.Parameters.AddWithValue("@MamaQty", 0);

                cmd.Parameters.AddWithValue("@Petite", 0);
                cmd.Parameters.AddWithValue("@PetiteQty", 0);

                cmd.Parameters.AddWithValue("@Tale", 0);
                cmd.Parameters.AddWithValue("@TaleQty", 0);
            }
            cmd.Parameters.AddWithValue("@Fabric", Fabric);
            cmd.Parameters.AddWithValue("@Print", Print);
            cmd.Parameters.AddWithValue("@Colour", Colour);
            cmd.Parameters.AddWithValue("@Quality", Quality);
            cmd.Parameters.AddWithValue("@ColourType", ColourType);
            cmd.Parameters.AddWithValue("@CostingSMV", CostingSMV);
            cmd.Parameters.AddWithValue("@BOMPremises", BOMPremises);
            if (Convert.ToInt32((OrderType == "" ? "0" : OrderType)) == 1)
            {
                cmd.Parameters.AddWithValue("@Width", Width);
                cmd.Parameters.AddWithValue("@CuttingAvg", CuttingAvg);
                cmd.Parameters.AddWithValue("@PurchaseType", PurchaseType);
                cmd.Parameters.AddWithValue("@ConUOM", ConUOM);
                cmd.Parameters.AddWithValue("@PurUOM", PurUOM);
                if (PurchaseType == "1")
                {
                    cmd.Parameters.AddWithValue("@GarmentDesc_Text", GarmentDesc_Text);
                    cmd.Parameters.AddWithValue("@Process", Process);
                    cmd.Parameters.AddWithValue("@GSM", GSM);
                    cmd.Parameters.AddWithValue("@ReqQty", ReqQty);
                    cmd.Parameters.AddWithValue("@WastageClaimed", WastageClaimed);
                    cmd.Parameters.AddWithValue("@MarkerWastage", MarkerWastage);
                    cmd.Parameters.AddWithValue("@TotalQty", TotalQty);
                    cmd.Parameters.AddWithValue("@DlvTerms", ((DlvTerms == "0") ? "" : DlvTerms));
                    cmd.Parameters.AddWithValue("@PaymentTerms", PaymentTerms);
                    cmd.Parameters.AddWithValue("@ShippedMode", ((ShippedMode == "0") ? "" : ShippedMode));
                    cmd.Parameters.AddWithValue("@InHouseDate", InHouseDate);
                    cmd.Parameters.AddWithValue("@PreferredSupplier", PreferredSupplier);
                    cmd.Parameters.AddWithValue("@FabriRemarks", FabriRemarks);
                    cmd.Parameters.AddWithValue("@TxtFinWidth", TxtFinWidth);
                    cmd.Parameters.AddWithValue("@ddlLab_Test", ddlLab_Test);
                    cmd.Parameters.AddWithValue("@ddlJapan_PO", ddlJapan_PO);
                    cmd.Parameters.AddWithValue("@ddlLining_Used", ddlLining_Used);
                    cmd.Parameters.AddWithValue("@GSM_to", GSM_to);
                }
            }
            cmd.Parameters.AddWithValue("@Country", Convert.ToInt32(Country));
            cmd.Parameters.AddWithValue("@Quantity_DeliveryPlan", Quantity_DeliveryPlan);
            cmd.Parameters.AddWithValue("@Mode", Mode);
            cmd.Parameters.AddWithValue("@Premises", Premises);
            cmd.Parameters.AddWithValue("@DeliveryDate", DeliveryDate);
            cmd.Parameters.AddWithValue("@PCD", PCD);

            cmd.Parameters.AddWithValue("@OrderPrice", Convert.ToDecimal((OrderPrice.Trim() == "") ? "0" : OrderPrice));
            cmd.Parameters.AddWithValue("@OrderPriceType", Convert.ToInt32(OrderPriceType == "" ? "0" : OrderPriceType));
            cmd.Parameters.AddWithValue("@Currency", Currency);
            cmd.Parameters.AddWithValue("@CurrencyConvRate", Convert.ToDecimal((CurrencyConvRate == "" ? "0" : CurrencyConvRate)));
            cmd.Parameters.AddWithValue("@CostingConvRate", Convert.ToDecimal((CostingConvRate.Trim() == "") ? "0" : CostingConvRate));
            cmd.Parameters.AddWithValue("@DlvTermsPriceDetail", DlvTermsPriceDetail);

            cmd.Parameters.AddWithValue("@SampMerch", Convert.ToInt32((SampMerch == "" ? "0" : SampMerch)));
            cmd.Parameters.AddWithValue("@ProdMerch", Convert.ToInt32((ProdMerch == "" ? "0" : ProdMerch)));
            cmd.Parameters.AddWithValue("@PDForTA", Convert.ToInt32((PDForTA == "" ? "0" : PDForTA)));
            cmd.Parameters.AddWithValue("@FabCoordinatror", Convert.ToInt32((FabCoordinatror == "" ? "0" : FabCoordinatror)));
            cmd.Parameters.AddWithValue("@AccCoordinator", Convert.ToInt32((AccCoordinator == "" ? "0" : AccCoordinator)));
            cmd.Parameters.AddWithValue("@ManufacturingUnit", Convert.ToInt32((ManufacturingUnit == "" ? "0" : ManufacturingUnit)));
            if (MainStyleNo == "0")
                cmd.Parameters.AddWithValue("@MainStyleNo", null);
            else
                cmd.Parameters.AddWithValue("@MainStyleNo", MainStyleNo);

            if (StyleType == "0")
                cmd.Parameters.AddWithValue("@StyleType", null);
            else
                cmd.Parameters.AddWithValue("@StyleType", StyleType);

            if (MainKeyNo == "0")
                cmd.Parameters.AddWithValue("@MainKeyNo", null);
            else
                cmd.Parameters.AddWithValue("@MainKeyNo", MainKeyNo);

            if (TemplateName == "0")
                cmd.Parameters.AddWithValue("@TemplateName", null);
            else
                cmd.Parameters.AddWithValue("@TemplateName", TemplateName);

            cmd.Parameters.AddWithValue("@PaymentCoordinator", PaymentCoordinator);
            cmd.Parameters.AddWithValue("@PaymentPhone", PaymentPhone);
            cmd.Parameters.AddWithValue("@PaymnetEmail", PaymnetEmail);
            cmd.Parameters.AddWithValue("@MerchCoordinator", MerchCoordinator);
            cmd.Parameters.AddWithValue("@MerchPhone", MerchPhone);
            cmd.Parameters.AddWithValue("@MerchEmail", MerchEmail);

            if (Convert.ToInt32((OrderType == "" ? "0" : OrderType)) == 1)
            {
                cmd.Parameters.AddWithValue("@FabricCost", FabricCost);
                cmd.Parameters.AddWithValue("@AccCost", AccCost);
                cmd.Parameters.AddWithValue("@ProdCost", ProdCost);
                cmd.Parameters.AddWithValue("@OtherCost", OtherCost);
                cmd.Parameters.AddWithValue("@Total", Total);
                //  GetProdCostGridData();
                cmd.Parameters.AddWithValue("@Prod_IDs", Prod_IDs);
                cmd.Parameters.AddWithValue("@Prod_Types", Prod_Types);
                cmd.Parameters.AddWithValue("@Prod_Cost", Prod_Cost);
                // GetOtherCostGridData();
                cmd.Parameters.AddWithValue("@Other_IDs", Other_IDs);
                cmd.Parameters.AddWithValue("@Other_Types", Other_Types);
                cmd.Parameters.AddWithValue("@Other_Cost", Other_Cost);
            }

            cmd.Parameters.AddWithValue("@UserName", LoginUserName);
            cmd.Parameters.AddWithValue("@ComputerName", LoginCompname);
            cmd.Parameters.AddWithValue("@SoftUser", LoginUserName);
            cmd.Parameters.AddWithValue("@CompCode", LoginCompCode);

            //********************Add New Fields addedfor Update
            cmd.Parameters.AddWithValue("@CheckType", savetype);
            cmd.Parameters.AddWithValue("@OldKey_Number", OldKeyNumber);
            cmd.Parameters.AddWithValue("@StyleQty", StyleQty);

            cmd.Parameters.AddWithValue("@StyleBud1_ID", StyleBud1_ID);
            cmd.Parameters.AddWithValue("@StyleBud1_Fabric", StyleBud1_Fabric);
            cmd.Parameters.AddWithValue("@StyleBud1_Acc", StyleBud1_Acc);
            cmd.Parameters.AddWithValue("@StyleBud1_Prod", StyleBud1_Prod);
            cmd.Parameters.AddWithValue("@StyleBud1_Other", StyleBud1_Other);

            cmd.Parameters.AddWithValue("@StyleBud2_ID", StyleBud2_ID);
            cmd.Parameters.AddWithValue("@StyleBud2_Fabric", StyleBud2_Fabric);
            cmd.Parameters.AddWithValue("@StyleBud2_Acc", StyleBud2_Acc);
            cmd.Parameters.AddWithValue("@StyleBud2_Prod", StyleBud2_Prod);
            cmd.Parameters.AddWithValue("@StyleBud2_Other", StyleBud2_Other);

            cmd.Parameters.AddWithValue("@StyleBud3_ID", StyleBud3_ID);
            cmd.Parameters.AddWithValue("@StyleBud3_Fabric", StyleBud3_Fabric);
            cmd.Parameters.AddWithValue("@StyleBud3_Acc", StyleBud3_Acc);
            cmd.Parameters.AddWithValue("@StyleBud3_Prod", StyleBud3_Prod);
            cmd.Parameters.AddWithValue("@StyleBud3_Other", StyleBud3_Other);

            cmd.Parameters.AddWithValue("@StyleBud4_ID", StyleBud4_ID);
            cmd.Parameters.AddWithValue("@StyleBud4_Fabric", StyleBud4_Fabric);
            cmd.Parameters.AddWithValue("@StyleBud4_Acc", StyleBud4_Acc);
            cmd.Parameters.AddWithValue("@StyleBud4_Prod", StyleBud4_Prod);
            cmd.Parameters.AddWithValue("@StyleBud4_Other", StyleBud4_Other);

            cmd.Parameters.AddWithValue("@StyleBud5_ID", StyleBud5_ID);
            cmd.Parameters.AddWithValue("@StyleBud5_Fabric", StyleBud5_Fabric);
            cmd.Parameters.AddWithValue("@StyleBud5_Acc", StyleBud5_Acc);
            cmd.Parameters.AddWithValue("@StyleBud5_Prod", StyleBud5_Prod);
            cmd.Parameters.AddWithValue("@StyleBud5_Other", StyleBud5_Other);

            cmd.Parameters.AddWithValue("@EmbCost", EmbCost);
            cmd.Parameters.AddWithValue("@BulkFabricExpected", (BulkFabricExpected == "" ? null : BulkFabricExpected));
            cmd.Parameters.AddWithValue("@DocketHO", (DocketHO == "" ? null : DocketHO));
            cmd.Parameters.AddWithValue("@RateConfirm_date", (RateConfirm_date == "" ? null : RateConfirm_date));

            cmd.Parameters.AddWithValue("@KI_Number", KI_Number);
            cmd.Parameters.AddWithValue("@StyleCoOrdinator", StyleCoOrdinator);
         //  cmd.Parameters.AddWithValue("@PackingType", PackingType);
            // int ret = 0;

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);

            if (OldKeyNumber != "")
            {
                string str4 = "Sp_UpdateBudgeting '" + OldKeyNumber + "'";
                SqlHelper.ExecuteNonQuery(con, CommandType.Text, str4);

                str4 = " if( (Select Count(distinct ord_rate) from STYLE_SIZE_DELIVERY  where KEY_NUMBER = '" + OldKeyNumber + "') = 1) ";
                str4 += " begin ";
                str4 += " 	update STYLE_SIZE_DELIVERY Set ord_rate = (Select Avg_Rate  from EXPORT_ORDER  where KEY_NUMBER = '" + OldKeyNumber + "') where KEY_NUMBER = '" + OldKeyNumber + "'";
                str4 += " end";
                SqlHelper.ExecuteNonQuery(con, CommandType.Text, str4);

                str4 = "GenerateBOMail '" + OldKeyNumber + "','" + LoginUserName + "','" + OldKeyNumber + "'";
                SqlHelper.ExecuteNonQuery(con, CommandType.Text, str4);

                str = "Sp_BOOrder_Log '" + OldKeyNumber + "','" + NewEODLogID + "','After','" + objGen.GetUser() + "','" + objGen.GetUserIP() + "','BOOrder'";
                SqlHelper.ExecuteNonQuery(con, CommandType.Text, str).ToString();

            }

     

            return dt.Rows[0][0].ToString();
        }
        catch (Exception e)
        {

            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            con.Open();
            string error = "insert into ErrorLog(Msg,Report,DTTM,username) values(@error,'Buyer Order',Getdate(),'" + LoginUserName + "')";
            SqlCommand insertCommand = new SqlCommand(error, con);
            SqlParameter tvpParamError = insertCommand.Parameters.AddWithValue("@error", e.Message);
            insertCommand.ExecuteNonQuery();
            con.Close();

            return "SomeError";
        }

    }

    #endregion
    #region Bind Editable fields
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CEditableData[] BindDataOnEdit(string Key)
    {
        LoginUserName = HttpContext.Current.Session["LoginName"].ToString();
        LoginCompname = HttpContext.Current.Session["CookieConnection"].ToString() + "-" + HttpContext.Current.Request.UserHostAddress;
        LoginCompCode = HttpContext.Current.Session["CookieConnection"].ToString();

        DataTable dt = new DataTable();
        List<CEditableData> details = new List<CEditableData>();

        SqlParameter[] paramsToStore = new SqlParameter[3];

        paramsToStore[0] = new SqlParameter("@Key_Number", SqlDbType.NVarChar);
        paramsToStore[0].Size = 15;
        paramsToStore[0].Value = Key;
        paramsToStore[1] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
        paramsToStore[1].Size = 20;
        paramsToStore[1].Value = LoginCompCode;

        paramsToStore[2] = new SqlParameter("@LoginUser", SqlDbType.NVarChar);
        paramsToStore[2].Size = 20;
        paramsToStore[2].Value = LoginUserName;

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_OLMainBuyerOrderDataForFill", paramsToStore).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CEditableData editfieldDetail = new CEditableData();

            editfieldDetail.OrderType = dtrow["OrderType"].ToString();
            editfieldDetail.STATUS = dtrow["STATUS"].ToString();
            editfieldDetail.ORDER_DATE = dtrow["ORDER_DATE"].ToString();
            editfieldDetail.BUYER_NAME = dtrow["BUYER_NAME"].ToString();
            editfieldDetail.brand = dtrow["brand"].ToString();
            editfieldDetail.Division = dtrow["Division"].ToString();
            editfieldDetail.season = dtrow["season"].ToString();
            editfieldDetail.TOTAL_QUANTITY = dtrow["TOTAL_QUANTITY"].ToString();
            editfieldDetail.DESCRIPTION = dtrow["DESCRIPTION"].ToString();
            editfieldDetail.TYPE = dtrow["TYPE"].ToString().ToUpper().Trim();
            editfieldDetail.QuantitySet = dtrow["QuantitySet"].ToString();
            editfieldDetail.Style = dtrow["Style"].ToString();
            editfieldDetail.SEGMENTS = dtrow["SEGMENTS"].ToString();
            editfieldDetail.ACTSEGMENTS = dtrow["ACTSEGMENTS"].ToString();
            editfieldDetail.AGType = dtrow["AGType"].ToString();
            editfieldDetail.ageGroup = dtrow["ageGroup"].ToString();
            editfieldDetail.GarmentType = dtrow["GarmentType"].ToString();
            editfieldDetail.Style_Category = dtrow["Style_Category"].ToString();
            editfieldDetail.Fabric = dtrow["Fabric"].ToString();
            editfieldDetail.PRINT = dtrow["PRINT"].ToString();
            editfieldDetail.COLOUR = dtrow["COLOUR"].ToString();
            editfieldDetail.QUALTITY = dtrow["QUALTITY"].ToString();
            editfieldDetail.Colour_Type = dtrow["Colour_Type"].ToString();
            editfieldDetail.P_CompCode = dtrow["P_CompCode"].ToString();
            editfieldDetail.width = dtrow["width"].ToString();
            editfieldDetail.cutting_avg = dtrow["cutting_avg"].ToString();
            editfieldDetail.purchase_type = dtrow["purchase_type"].ToString();
            editfieldDetail.Iunit = dtrow["Iunit"].ToString();
            editfieldDetail.Punit = dtrow["Punit"].ToString();
            editfieldDetail.GSM = dtrow["GSM"].ToString();
            editfieldDetail.Supplier = dtrow["Supplier"].ToString();
            editfieldDetail.Fab_Remark = dtrow["Fab_Remark"].ToString();
            editfieldDetail.b_dlv_trm = dtrow["b_dlv_trm"].ToString();
            editfieldDetail.b_pmt_trm = dtrow["b_pmt_trm"].ToString();
            editfieldDetail.b_shp_mod = dtrow["b_shp_mod"].ToString();
            editfieldDetail.b_mrk_wst = dtrow["b_mrk_wst"].ToString();
            editfieldDetail.process = dtrow["process"].ToString();
            editfieldDetail.IHDate = dtrow["IHDate"].ToString();
            editfieldDetail.Fabric_Cost = dtrow["Fabric_Cost"].ToString();
            editfieldDetail.Accessory_Cost = dtrow["Accessory_Cost"].ToString();
            editfieldDetail.Production_Cost = dtrow["Production_Cost"].ToString();
            editfieldDetail.Other_Cost = dtrow["Other_Cost"].ToString();
            editfieldDetail.COUNTRY = dtrow["COUNTRY"].ToString();
            editfieldDetail.FIRST_MODE = dtrow["FIRST_MODE"].ToString();
            editfieldDetail.del_term = dtrow["del_term"].ToString();
            editfieldDetail.CompCode = dtrow["CompCode"].ToString();
            editfieldDetail.BUYER_DELIVERY_DATE = dtrow["BUYER_DELIVERY_DATE"].ToString();
            editfieldDetail.pcd = dtrow["pcd"].ToString();
            editfieldDetail.ENDPCD = dtrow["ENDPCD"].ToString();
            editfieldDetail.MERCHANDISER = dtrow["MERCHANDISER"].ToString();
            editfieldDetail.prodMerchandiser = dtrow["prodMerchandiser"].ToString();
            editfieldDetail.PD_TNA = dtrow["PD_TNA"].ToString();
            editfieldDetail.Fab_Cor = dtrow["Fab_Cor"].ToString();
            editfieldDetail.Acc_Cor = dtrow["Acc_Cor"].ToString();
            editfieldDetail.Manu_From = dtrow["Manu_From"].ToString();
            editfieldDetail.MainStyleNo = dtrow["MainStyleNo"].ToString();
            editfieldDetail.Main_Key_Number = dtrow["Main_Key_Number"].ToString();
            editfieldDetail.Style_Type = dtrow["Style_Type"].ToString();
            editfieldDetail.Sample_TNA = dtrow["Sample_TNA"].ToString();
            editfieldDetail.Avg_Rate = dtrow["Avg_Rate"].ToString();
            editfieldDetail.Approx = dtrow["Approx"].ToString();
            editfieldDetail.Currency_Type = dtrow["Currency_Type"].ToString();
            editfieldDetail.CCurr_Conv = dtrow["CCurr_Conv"].ToString();
            editfieldDetail.DELVERY_TERM = dtrow["DELVERY_TERM"].ToString();
            editfieldDetail.pay_cord = dtrow["pay_cord"].ToString();
            editfieldDetail.pay_phone = dtrow["pay_phone"].ToString();
            editfieldDetail.pay_email = dtrow["pay_email"].ToString();
            editfieldDetail.mer_cord = dtrow["mer_cord"].ToString();
            editfieldDetail.mer_phone = dtrow["mer_phone"].ToString();
            editfieldDetail.mer_email = dtrow["mer_email"].ToString();
            editfieldDetail.Consumption = dtrow["Consumption"].ToString();
            editfieldDetail.Total_Qty = dtrow["Total_Qty"].ToString();
            editfieldDetail.Compcode = dtrow["Compcode"].ToString();
            editfieldDetail.CurrncyConv = dtrow["CurrncyConv"].ToString();
            editfieldDetail.Costing_Sam = dtrow["Costing_Sam"].ToString();
            editfieldDetail.FabricName = dtrow["FabricName"].ToString();
            editfieldDetail.PrintName = dtrow["PrintName"].ToString();
            editfieldDetail.ColourName = dtrow["ColourName"].ToString();
            editfieldDetail.StyleBreak = dtrow["StyleBreak"].ToString();
            editfieldDetail.FRStyleNo = dtrow["FRStyleNo"].ToString();
            editfieldDetail.ProdCompCode = dtrow["ProdCompCode"].ToString();
            editfieldDetail.EmbCost = dtrow["EmbCost"].ToString();
            editfieldDetail.Approxstitches = dtrow["Approxstitches"].ToString();
            editfieldDetail.BulkFabricExpected = dtrow["BulkFabricExpected"].ToString();
            editfieldDetail.DocketHO = dtrow["DocketHO"].ToString();
            editfieldDetail.RateConfirm_date = dtrow["RateConfirm_date"].ToString();
            editfieldDetail.Wash_Process = dtrow["Wash_Process"].ToString();

            editfieldDetail.FFin_Width = dtrow["FFin_Width"].ToString();
            editfieldDetail.Lab_test = dtrow["Lab_test"].ToString();
            editfieldDetail.Japan_PO = dtrow["Japan_PO"].ToString();
            editfieldDetail.b_lin_usd = dtrow["b_lin_usd"].ToString();
            editfieldDetail.B_ReqQty = dtrow["B_ReqQty"].ToString();
            editfieldDetail.B_TotalQty = dtrow["B_TotalQty"].ToString();
            editfieldDetail.GSM_to = dtrow["GSM_to"].ToString();
            editfieldDetail.EmbroideryType = dtrow["EmbroideryType"].ToString();
            editfieldDetail.KI_Number = dtrow["KI_Number"].ToString();
            editfieldDetail.HandOver = dtrow["transferDate"].ToString() == "" ? 0 : 1;
            editfieldDetail.StyleCoOrdinator = dtrow["Style_Cor"].ToString();
            details.Add(editfieldDetail);
        }
        return details.ToArray();
    }

    public class CEditableData
    {
        public string RateConfirm_date { get; set; }
        public string BulkFabricExpected { get; set; }
        public string DocketHO { get; set; }
        public string Wash_Process { get; set; }
        public string OrderType { get; set; }
        public string STATUS { get; set; }
        public string ORDER_DATE { get; set; }
        public string BUYER_NAME { get; set; }
        public string KI_Number { get; set; }
        public string brand { get; set; }
        public string Division { get; set; }
        public string season { get; set; }
        public string TOTAL_QUANTITY { get; set; }
        public string DESCRIPTION { get; set; }
        public string TYPE { get; set; }
        public string QuantitySet { get; set; }
        public string Style { get; set; }
        public string SEGMENTS { get; set; }
        public string ACTSEGMENTS { get; set; }
        public string AGType { get; set; }
        public string ageGroup { get; set; }
        public string GarmentType { get; set; }
        public string Style_Category { get; set; }
        public string Fabric { get; set; }
        public string PRINT { get; set; }
        public string COLOUR { get; set; }
        public string QUALTITY { get; set; }
        public string Colour_Type { get; set; }
        public string P_CompCode { get; set; }
        public string width { get; set; }
        public string cutting_avg { get; set; }
        public string purchase_type { get; set; }
        public string Iunit { get; set; }
        public string Punit { get; set; }
        public string GSM { get; set; }
        public string Supplier { get; set; }
        public string Fab_Remark { get; set; }
        public string b_dlv_trm { get; set; }
        public string b_pmt_trm { get; set; }
        public string b_shp_mod { get; set; }
        public string b_mrk_wst { get; set; }
        public string process { get; set; }
        public string IHDate { get; set; }
        public string Fabric_Cost { get; set; }
        public string Accessory_Cost { get; set; }
        public string Production_Cost { get; set; }
        public string Other_Cost { get; set; }
        public string COUNTRY { get; set; }
        public string FIRST_MODE { get; set; }
        public string del_term { get; set; }
        public string CompCode { get; set; }
        public string BUYER_DELIVERY_DATE { get; set; }
        public string pcd { get; set; }
        public string ENDPCD { get; set; }
        public string MERCHANDISER { get; set; }
        public string prodMerchandiser { get; set; }
        public string PD_TNA { get; set; }
        public string Fab_Cor { get; set; }
        public string Acc_Cor { get; set; }
        public string Manu_From { get; set; }
        public string MainStyleNo { get; set; }
        public string Main_Key_Number { get; set; }
        public string Style_Type { get; set; }
        public string Sample_TNA { get; set; }
        public string Avg_Rate { get; set; }
        public string Approx { get; set; }
        public string Currency_Type { get; set; }
        public string CCurr_Conv { get; set; }
        public string DELVERY_TERM { get; set; }
        public string pay_cord { get; set; }
        public string pay_phone { get; set; }
        public string pay_email { get; set; }
        public string mer_cord { get; set; }
        public string mer_phone { get; set; }
        public string mer_email { get; set; }
        public string Consumption { get; set; }
        public string Total_Qty { get; set; }
        public string Compcode { get; set; }
        public string CurrncyConv { get; set; }
        public string Costing_Sam { get; set; }
        public string FabricName { get; set; }
        public string PrintName { get; set; }
        public string ColourName { get; set; }
        public string StyleBreak { get; set; }
        public string FRStyleNo { get; set; }
        public string ProdCompCode { get; set; }
        public string EmbCost { get; set; }
        public string Approxstitches { get; set; }
        public string FFin_Width { get; set; }
        public string Lab_test { get; set; }
        public string Japan_PO { get; set; }
        public string b_lin_usd { get; set; }
        public string B_ReqQty { get; set; }
        public string B_TotalQty { get; set; }
        public string GSM_to { get; set; }
        public string EmbroideryType { get; set; }
        public int HandOver { get; set; }
        public string StyleCoOrdinator { get; set; }
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CStyleDet[] BindStyleDetail(string Key)
    {
        LoginUserName = HttpContext.Current.Session["LoginName"].ToString();
        LoginCompname = HttpContext.Current.Session["CookieConnection"].ToString() + "-" + HttpContext.Current.Request.UserHostAddress;
        LoginCompCode = HttpContext.Current.Session["CookieConnection"].ToString();

        DataTable dt = new DataTable();
        List<CStyleDet> details = new List<CStyleDet>();

        SqlParameter[] paramsToStore = new SqlParameter[3];

        paramsToStore[0] = new SqlParameter("@Key_Number", SqlDbType.NVarChar);
        paramsToStore[0].Size = 15;
        paramsToStore[0].Value = Key;
        paramsToStore[1] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
        paramsToStore[1].Size = 20;
        paramsToStore[1].Value = LoginCompCode;

        paramsToStore[2] = new SqlParameter("@LoginUser", SqlDbType.NVarChar);
        paramsToStore[2].Size = 20;
        paramsToStore[2].Value = LoginUserName;

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_OLMainBuyerOrderDataForFill", paramsToStore).Tables[1];
        foreach (DataRow dtrow in dt.Rows)
        {
            CStyleDet editStyleDetail = new CStyleDet();

            editStyleDetail.STYLE = dtrow["STYLE"].ToString();
            editStyleDetail.Style_Type = dtrow["Style_Type"].ToString();
            editStyleDetail.TYPE = dtrow["TYPE"].ToString().Trim().ToUpper();
            editStyleDetail.QUANTITY = dtrow["QUANTITY"].ToString();
            editStyleDetail.MainStyle = dtrow["MainStyle"].ToString();
            editStyleDetail.NoOfSet = dtrow["NoOfSet"].ToString();
            details.Add(editStyleDetail);
        }

        return details.ToArray();
    }

    public class CStyleDet
    {
        public string STYLE { get; set; }
        public string Style_Type { get; set; }
        public string TYPE { get; set; }
        public string QUANTITY { get; set; }
        public string MainStyle { get; set; }
        public string NoOfSet { get; set; }

    }

    #endregion
    #region Fill Buyer Order Summary
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CFillBuyerOrderStyleSummary[] FillBuyerOrderStyleSummary(string Key_Number)
    {
        string str = string.Empty;
        DataTable dt = new DataTable();
        str += "sp_SelectBuyerOrderStatus '" + Key_Number + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        List<CFillBuyerOrderStyleSummary> details = new List<CFillBuyerOrderStyleSummary>();

        foreach (DataRow dtrow in dt.Rows)
        {
            CFillBuyerOrderStyleSummary CFillBuyerOrderStyleSummaryDetail = new CFillBuyerOrderStyleSummary();
            CFillBuyerOrderStyleSummaryDetail.ShippedQty = dtrow["Shipped"].ToString();
            CFillBuyerOrderStyleSummaryDetail.UnShippedQty = dtrow["UnShipped"].ToString();
            CFillBuyerOrderStyleSummaryDetail.CancelQty = dtrow["Cancelled"].ToString();
            CFillBuyerOrderStyleSummaryDetail.Status = dtrow["STATUS"].ToString();
            CFillBuyerOrderStyleSummaryDetail.Hold = dtrow["Hold"].ToString();
            details.Add(CFillBuyerOrderStyleSummaryDetail);
        }
        return details.ToArray();
    }

    public class CFillBuyerOrderStyleSummary
    {
        public string ShippedQty { get; set; }
        public string UnShippedQty { get; set; }
        public string CancelQty { get; set; }
        public string Status { get; set; }
        public string Hold { get; set; }
    }
    #endregion
    #region CheckNewStyle
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    // string Buyer, string Style
    public static CCheckNewStyle[] CheckNewStyle(string Buyer, string Stylenew)
    {
        DataTable dt = new DataTable();
        string str = "Select isnull(ID,0) ID from Style where Buyer=" + Buyer + " and STYLENO='" + Stylenew + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        List<CCheckNewStyle> details = new List<CCheckNewStyle>();

        CCheckNewStyle CCheckNewStyleDetail = new CCheckNewStyle();
        if (dt.Rows.Count > 0)
        {
            CCheckNewStyleDetail.RecordCount = dt.Rows[0]["ID"].ToString();
        }
        else
            CCheckNewStyleDetail.RecordCount = "0";
        details.Add(CCheckNewStyleDetail);

        return details.ToArray();
    }
    public class CCheckNewStyle
    {
        public string RecordCount { get; set; }
    }
    #endregion
    #region  Creating a new style
    [WebMethod]
    public static string CreateNewStyle(string Style, string BuyerId)
    {
        string ret = "";

        if (BuyerId != "0")
        {
            SqlParameter[] paramsToStore = new SqlParameter[2];

            paramsToStore[0] = new SqlParameter("@StyleNo", SqlDbType.VarChar);
            paramsToStore[0].Size = 100;
            paramsToStore[0].Value = Style.Trim();
            paramsToStore[1] = new SqlParameter("@BuyerID", SqlDbType.VarChar);
            paramsToStore[1].Size = 10;
            paramsToStore[1].Value = BuyerId;

            ret = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_Ol_InsertStyle", paramsToStore).ToString();
        }
        return ret;
    }
    #endregion
    #region Bind Production Budgeting Grid
    [WebMethod]
    public static List<Dictionary<string, object>> GetProdGridData(string Key_Number)
    {
        //string Key_Number = "13-5001";
        DataTable dt = new DataTable();
        string str = "OL_SPBindBudgetedDetail " + Key_Number + ",P";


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
    #region Bind Accessory Budgeting Grid
    [WebMethod]
    public static List<Dictionary<string, object>> GetAccGridData(string Key_Number)
    {
        //  string Key_Number = "13-5001";
        DataTable dt = new DataTable();

        string str = "OL_SPBindBudgetedDetail " + Key_Number + ",A";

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
    #region Bind Other Budgeting Grid
    [WebMethod]

    public static List<Dictionary<string, object>> GetOtherGridData(string Key_Number)
    {

        DataTable dt = new DataTable();

        string str = "OL_SPBindBudgetedDetail " + Key_Number + ",O";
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

    #region Bind: SaveBuyerStyledetail
    [WebMethod]
    public static void SaveBuyerStyledetail(Styledata[] StyleTableJdata, string LoginUserName, string LoginCompname, string LoginCompCode)
    {
        //LoginUserName = HttpContext.Current.Session["LoginName"].ToString();
        //LoginCompname = HttpContext.Current.Session["CookieConnection"].ToString() + "-" + HttpContext.Current.Request.UserHostAddress;
        //LoginCompCode = HttpContext.Current.Session["CookieConnection"].ToString();

        foreach (Styledata row in StyleTableJdata.ToList())
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
                SqlCommand cmd = new SqlCommand("sp_InsertBuyerOrder_Style", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                cmd.Parameters.AddWithValue("@OrderType", Convert.ToInt32((row.OrderType == "" ? "0" : row.OrderType)));
                cmd.Parameters.AddWithValue("@OrderRecDate", row.OrderRecDate);
                cmd.Parameters.AddWithValue("@GarmentDesc", row.GarmentDesc);
                cmd.Parameters.AddWithValue("@Quantity", Convert.ToInt32((row.TotalQty == "" ? "0" : row.TotalQty)));
                cmd.Parameters.AddWithValue("@QuantityUnit", row.QuantityUnit.ToUpper());
                cmd.Parameters.AddWithValue("@QuantitySet", Convert.ToInt32((row.QuantitySet.Trim() == "") ? "1" : row.QuantitySet));
                cmd.Parameters.AddWithValue("@GarmentDress", row.GarmentDress);
                cmd.Parameters.AddWithValue("@Buyer", row.Buyer);
                cmd.Parameters.AddWithValue("@Brand", row.Brand);
                cmd.Parameters.AddWithValue("@Division", row.Division);
                cmd.Parameters.AddWithValue("@Season", row.Season);
                cmd.Parameters.AddWithValue("@Style", row.Style);
                cmd.Parameters.AddWithValue("@Segment", row.Segment);
                cmd.Parameters.AddWithValue("@SegmentType", row.SegmentType);
                cmd.Parameters.AddWithValue("@AgeGroup", row.AgeGroup);
                cmd.Parameters.AddWithValue("@TypeOfGarment", row.TypeOfGarment);
                cmd.Parameters.AddWithValue("@CatForPCDCal", row.CatForPCDCal);
                //row.BuyerName.Substring(row.BuyerName.Length - 3) == "(Y)" &&
                if (Convert.ToInt32((row.OrderType == "" ? "0" : row.OrderType)) == 1)
                {
                    cmd.Parameters.AddWithValue("@Missy", 0);
                    cmd.Parameters.AddWithValue("@MissyQty", 0);
                    cmd.Parameters.AddWithValue("@Mama", 0);
                    cmd.Parameters.AddWithValue("@MamaQty", 0);
                    cmd.Parameters.AddWithValue("@Petite", 0);
                    cmd.Parameters.AddWithValue("@PetiteQty", 0);
                    cmd.Parameters.AddWithValue("@Tale", 0);
                    cmd.Parameters.AddWithValue("@TaleQty", 0);
                }
                cmd.Parameters.AddWithValue("@Fabric", row.Fabric);
                cmd.Parameters.AddWithValue("@Print", row.Print);
                cmd.Parameters.AddWithValue("@Colour", row.Colour);
                cmd.Parameters.AddWithValue("@Quality", row.Quality);
                cmd.Parameters.AddWithValue("@ColourType", row.ColourType);
                cmd.Parameters.AddWithValue("@CostingSMV", row.CostingSMV);
                cmd.Parameters.AddWithValue("@BOMPremises", row.BOMPremises);

                if (Convert.ToInt32((row.OrderType == "" ? "0" : row.OrderType)) == 1)
                {
                    cmd.Parameters.AddWithValue("@Width", row.Width);
                    cmd.Parameters.AddWithValue("@CuttingAvg", row.CuttingAvg);
                    cmd.Parameters.AddWithValue("@PurchaseType", row.PurchaseType);
                    cmd.Parameters.AddWithValue("@ConUOM", row.ConUOM);
                    cmd.Parameters.AddWithValue("@PurUOM", row.PurUOM);
                    if (row.PurchaseType == "1")
                    {
                        cmd.Parameters.AddWithValue("@GarmentDesc_Text", row.GarmentDesc_Text);
                        cmd.Parameters.AddWithValue("@Process", row.Process);
                        cmd.Parameters.AddWithValue("@GSM", row.GSM);
                        cmd.Parameters.AddWithValue("@ReqQty", row.ReqQty);
                        cmd.Parameters.AddWithValue("@WastageClaimed", row.WastageClaimed);
                        cmd.Parameters.AddWithValue("@MarkerWastage", row.MarkerWastage);
                        cmd.Parameters.AddWithValue("@TotalQty", row.TotalQty);
                        cmd.Parameters.AddWithValue("@DlvTerms", ((row.DlvTerms == "0") ? "" : row.DlvTerms));
                        cmd.Parameters.AddWithValue("@PaymentTerms", row.PaymentTerms);
                        cmd.Parameters.AddWithValue("@ShippedMode", ((row.ShippedMode == "0") ? "" : row.ShippedMode));
                        cmd.Parameters.AddWithValue("@InHouseDate", row.InHouseDate);
                        cmd.Parameters.AddWithValue("@PreferredSupplier", row.PreferredSupplier);
                        cmd.Parameters.AddWithValue("@FabriRemarks", row.FabriRemarks);
                    }
                }
                cmd.Parameters.AddWithValue("@Country", Convert.ToInt32(row.Country));
                cmd.Parameters.AddWithValue("@Quantity_DeliveryPlan", row.Quantity_DeliveryPlan);
                cmd.Parameters.AddWithValue("@Mode", row.Mode);
                cmd.Parameters.AddWithValue("@Premises", row.Premises);
                cmd.Parameters.AddWithValue("@DeliveryDate", row.DeliveryDate);
                cmd.Parameters.AddWithValue("@PCD", row.PCD);
                cmd.Parameters.AddWithValue("@OrderPrice", Convert.ToDecimal((row.OrderPrice.Trim() == "") ? "0" : row.OrderPrice));
                cmd.Parameters.AddWithValue("@OrderPriceType", Convert.ToInt32(row.OrderPriceType == "" ? "0" : row.OrderPriceType));
                cmd.Parameters.AddWithValue("@Currency", row.Currency);
                cmd.Parameters.AddWithValue("@CurrencyConvRate", Convert.ToDecimal((row.CurrencyConvRate == "" ? "0" : row.CurrencyConvRate)));
                cmd.Parameters.AddWithValue("@CostingConvRate", Convert.ToDecimal((row.CostingConvRate.Trim() == "") ? "0" : row.CostingConvRate));
                cmd.Parameters.AddWithValue("@DlvTermsPriceDetail", row.DlvTermsPriceDetail);
                cmd.Parameters.AddWithValue("@SampMerch", Convert.ToInt32((row.SampMerch == "" ? "0" : row.SampMerch)));
                cmd.Parameters.AddWithValue("@ProdMerch", Convert.ToInt32((row.ProdMerch == "" ? "0" : row.ProdMerch)));
                cmd.Parameters.AddWithValue("@PDForTA", Convert.ToInt32((row.PDForTA == "" ? "0" : row.PDForTA)));
                cmd.Parameters.AddWithValue("@FabCoordinatror", Convert.ToInt32((row.FabCoordinatror == "" ? "0" : row.FabCoordinatror)));
                cmd.Parameters.AddWithValue("@AccCoordinator", Convert.ToInt32((row.AccCoordinator == "" ? "0" : row.AccCoordinator)));
                cmd.Parameters.AddWithValue("@ManufacturingUnit", Convert.ToInt32((row.ManufacturingUnit == "" ? "0" : row.ManufacturingUnit)));
                if (row.MainStyleNo == "0")
                    cmd.Parameters.AddWithValue("@MainStyleNo", null);
                else
                    cmd.Parameters.AddWithValue("@MainStyleNo", row.MainStyleNo);
                if (row.StyleType == "0")
                    cmd.Parameters.AddWithValue("@StyleType", null);
                else
                    cmd.Parameters.AddWithValue("@StyleType", row.StyleType);
                if (row.MainKeyNo == "0")
                    cmd.Parameters.AddWithValue("@MainKeyNo", null);
                else
                    cmd.Parameters.AddWithValue("@MainKeyNo", row.MainKeyNo);
                if (row.TemplateName == "0")
                    cmd.Parameters.AddWithValue("@TemplateName", null);
                else
                    cmd.Parameters.AddWithValue("@TemplateName", row.TemplateName);
                cmd.Parameters.AddWithValue("@PaymentCoordinator", row.PaymentCoordinator);
                cmd.Parameters.AddWithValue("@PaymentPhone", row.PaymentPhone);
                cmd.Parameters.AddWithValue("@PaymnetEmail", row.PaymnetEmail);
                cmd.Parameters.AddWithValue("@MerchCoordinator", row.MerchCoordinator);
                cmd.Parameters.AddWithValue("@MerchPhone", row.MerchPhone);
                cmd.Parameters.AddWithValue("@MerchEmail", row.MerchEmail);
                if (row.OrderType == "1")
                {
                    cmd.Parameters.AddWithValue("@FabricCost", row.FabricCost);
                    cmd.Parameters.AddWithValue("@AccCost", row.AccCost);
                    cmd.Parameters.AddWithValue("@ProdCost", row.ProdCost);
                    cmd.Parameters.AddWithValue("@OtherCost", row.OtherCost);
                    cmd.Parameters.AddWithValue("@Total", row.Total);
                    //  GetProdCostGridData();
                    cmd.Parameters.AddWithValue("@Prod_IDs", row.Prod_IDs);
                    cmd.Parameters.AddWithValue("@Prod_Types", row.Prod_Types);
                    cmd.Parameters.AddWithValue("@Prod_Cost", row.Prod_Cost);
                    // GetOtherCostGridData();
                    cmd.Parameters.AddWithValue("@Other_IDs", row.Other_IDs);
                    cmd.Parameters.AddWithValue("@Other_Types", row.Other_Types);
                    cmd.Parameters.AddWithValue("@Other_Cost", row.Other_Cost);
                }
                cmd.Parameters.AddWithValue("@UserName", LoginUserName);
                cmd.Parameters.AddWithValue("@ComputerName", LoginCompname);
                cmd.Parameters.AddWithValue("@SoftUser", LoginUserName);
                cmd.Parameters.AddWithValue("@CompCode", LoginCompCode);
                //********************Add New Fields addedfor Update
                cmd.Parameters.AddWithValue("@CheckType", row.savetype);//
                cmd.Parameters.AddWithValue("@OldKey_Number", row.OldKeyNumber);
                cmd.Parameters.AddWithValue("@RateConfirm_date", row.RateConfirm_date);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
                con.Open();
                string error = "Select Report,Msg,DTTM,username,IP,Remark from ErrorLog values('BUYER ORDER',@error,getdate(),'"
                    + LoginUserName + "','" + LoginCompname + "','')";
                SqlCommand insertCommand = new SqlCommand(error, con);
                SqlParameter tvpParamError = insertCommand.Parameters.AddWithValue("@error", ex.Message);
                insertCommand.ExecuteNonQuery();
                con.Close();

            }
            // return dt.Rows[0][0].ToString();                        
        }
    }
    public class Styledata
    {
        public string OrderType { get; set; }
        public string OrderRecDate { get; set; }
        public string GarmentDesc { get; set; }
        public string Quantity { get; set; }
        public string QuantityUnit { get; set; }
        public string QuantitySet { get; set; }
        public string GarmentDress { get; set; }
        public string Buyer { get; set; }
        public string Brand { get; set; }
        public string Division { get; set; }

        public string Season { get; set; }
        public string Style { get; set; }
        public string Segment { get; set; }
        public string SegmentType { get; set; }
        public string AgeGroup { get; set; }
        public string TypeOfGarment { get; set; }
        public string CatForPCDCal { get; set; }
        public string Fabric { get; set; }
        public string Print { get; set; }
        public string Colour { get; set; }

        public string Quality { get; set; }
        public string ColourType { get; set; }
        public string CostingSMV { get; set; }
        public string BOMPremises { get; set; }
        public string Width { get; set; }
        public string CuttingAvg { get; set; }
        public string PurchaseType { get; set; }
        public string ConUOM { get; set; }
        public string PurUOM { get; set; }
        public string GarmentDesc_Text { get; set; }

        public string Process { get; set; }
        public string GSM { get; set; }
        public string ReqQty { get; set; }
        public string WastageClaimed { get; set; }
        public string MarkerWastage { get; set; }
        public string TotalQty { get; set; }
        public string DlvTerms { get; set; }
        public string PaymentTerms { get; set; }
        public string ShippedMode { get; set; }
        public string InHouseDate { get; set; }

        public string PreferredSupplier { get; set; }
        public string FabriRemarks { get; set; }
        public string Country { get; set; }
        public string Quantity_DeliveryPlan { get; set; }
        public string Mode { get; set; }
        public string Premises { get; set; }
        public string DeliveryDate { get; set; }
        public string PCD { get; set; }
        public string OrderPrice { get; set; }
        public string OrderPriceType { get; set; }

        public string Currency { get; set; }
        public string CurrencyConvRate { get; set; }
        public string CostingConvRate { get; set; }
        public string DlvTermsPriceDetail { get; set; }
        public string SampMerch { get; set; }
        public string ProdMerch { get; set; }
        public string PDForTA { get; set; }
        public string FabCoordinatror { get; set; }
        public string AccCoordinator { get; set; }
        public string ManufacturingUnit { get; set; }

        public string MainStyleNo { get; set; }
        public string StyleType { get; set; }
        public string MainKeyNo { get; set; }
        public string TemplateName { get; set; }
        public string PaymentCoordinator { get; set; }
        public string PaymentPhone { get; set; }
        public string PaymnetEmail { get; set; }
        public string MerchCoordinator { get; set; }
        public string MerchPhone { get; set; }
        public string MerchEmail { get; set; }

        public string FabricCost { get; set; }
        public string AccCost { get; set; }
        public string ProdCost { get; set; }
        public string OtherCost { get; set; }
        public string Total { get; set; }
        public string Prod_IDs { get; set; }
        public string Prod_Types { get; set; }
        public string Prod_Cost { get; set; }
        public string Other_IDs { get; set; }
        public string Other_Types { get; set; }

        public string Other_Cost { get; set; }
        public string savetype { get; set; }
        public string OldKeyNumber { get; set; }
        public string BuyerName { get; set; }
        public string RateConfirm_date { get; set; }
    }
    #endregion
    #region Check Session
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CountSession()
    {
        string retVal = "1";


        if (LoginCompCode == "" || LoginCompname == "" || LoginUserName == "" || LoginCompCode == null || LoginCompname == null || LoginUserName == null)
        {
            retVal = "0";
        }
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
    #region CheckNew Buyer Order Price
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    // string Buyer, string Style
    public static CCheckOldBuyerPrice[] CheckOldBuyerPrice(string Buyer, string Desc)
    {
        LoginUserName = HttpContext.Current.Session["LoginName"].ToString();
        LoginCompname = HttpContext.Current.Session["CookieConnection"].ToString() + "-" + HttpContext.Current.Request.UserHostAddress;
        LoginCompCode = HttpContext.Current.Session["CookieConnection"].ToString();

        DataTable dt = new DataTable();
        string str = "sp_Ol_StyleBrandDivisionMaxRate " + Buyer + ",'" + LoginCompCode + "','" + Desc + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        List<CCheckOldBuyerPrice> details = new List<CCheckOldBuyerPrice>();

        CCheckOldBuyerPrice CCheckOldBuyerPriceDetail = new CCheckOldBuyerPrice();

        CCheckOldBuyerPriceDetail.Avg_Rate = dt.Rows[0]["Avg_Rate"].ToString();
        CCheckOldBuyerPriceDetail.Ord_rate = dt.Rows[0]["Ord_rate"].ToString();
        CCheckOldBuyerPriceDetail.Stand_SMV = dt.Rows[0]["SMV"].ToString();
        details.Add(CCheckOldBuyerPriceDetail);
        return details.ToArray();
    }
    public class CCheckOldBuyerPrice
    {
        public string Avg_Rate { get; set; }
        public string Ord_rate { get; set; }
        public string Stand_SMV { get; set; }
    }
    #endregion
    #region Bind CurencyDetail
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    // string Buyer, string Style
    public static CCurencyDetail[] BindCurencyDetail(string CurrencyName)
    {
        DataTable dt = new DataTable();
        string str = "select CostingRate,Rate from currencyConv where LTRIM(RTRIM(currency))='" + CurrencyName.Trim() + "' Order by id desc ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        List<CCurencyDetail> details = new List<CCurencyDetail>();

        CCurencyDetail CCurencyDetailDetail = new CCurencyDetail();

        CCurencyDetailDetail.Rate = dt.Rows[0]["Rate"].ToString();
        CCurencyDetailDetail.CostingRate = dt.Rows[0]["Rate"].ToString();
        details.Add(CCurencyDetailDetail);
        return details.ToArray();
    }
    public class CCurencyDetail
    {
        public string Rate { get; set; }
        public string CostingRate { get; set; }
    }
    #endregion

    #region Cancel Style
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CancelStyle(string Key_Number)
    {
        string ret = "";
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataTable dt = new DataTable();
            str = "update STYLE_SIZE_DELIVERY Set [STATUS]='Cancelled' where KEY_NUMBER = '" + Key_Number + "' ";
            str = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

            ret = "Style Cancel Successfully";

        }
        return ret;
    }
    #endregion

    #region Save Accessory CostGrid
    [WebMethod]
    public static string SaveAccCostGridData(string Key_Number, string MatId, string Costs, string Mattype, string Types)
    {
        LoginUserName = HttpContext.Current.Session["LoginName"].ToString();
        LoginCompname = HttpContext.Current.Session["CookieConnection"].ToString() + "-" + HttpContext.Current.Request.UserHostAddress;
        LoginCompCode = HttpContext.Current.Session["CookieConnection"].ToString();

        int ret = 0;

        if (Costs != "")
        {
            SqlParameter[] param = new SqlParameter[8];

            param[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
            param[0].Value = Key_Number;

            param[1] = new SqlParameter("@Mat_ID", SqlDbType.NVarChar);
            param[1].Value = MatId;

            param[2] = new SqlParameter("@Mat_Type", SqlDbType.NVarChar);
            param[2].Value = "A";

            param[3] = new SqlParameter("@Types", SqlDbType.NVarChar);
            param[3].Value = Types;

            param[4] = new SqlParameter("@Costs", SqlDbType.NVarChar);
            param[4].Value = Costs;

            param[5] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
            param[5].Value = LoginCompCode;

            param[6] = new SqlParameter("@LoginUserName", SqlDbType.NVarChar);
            param[6].Value = LoginUserName;

            param[7] = new SqlParameter("@CompName", SqlDbType.NVarChar);
            param[7].Value = LoginCompname;

            ret += int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_OLInsertFabAccCost", param).ToString());
        }
        return ret.ToString();
    }

    [WebMethod]
    public static int GetAccData(GridJdata[] GridJdata, string Key_number)
    {
        var LoginUserName = HttpContext.Current.Session["LoginName"].ToString();
        var LoginCompname = HttpContext.Current.Session["CookieConnection"].ToString() + "-" + HttpContext.Current.Request.UserHostAddress;
        var LoginCompCode = HttpContext.Current.Session["CookieConnection"].ToString();

        string str = " Sp_CreateBudgetingLog 'Before','" + LoginCompCode + "','" + LoginUserName + "','" + LoginCompname + "','" + Key_number + "'";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        foreach (GridJdata row in GridJdata.ToList())
        {
            SaveAccCostGridData(Key_number.Replace("'", ""), row.Id, row.Rate, "A", row.Accessory);
        }
        str = " Sp_CreateBudgetingLog 'After','" + LoginCompCode + "','" + LoginUserName + "','" + LoginCompname + "','" + Key_number + "'";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);


        DataTable dt = new DataTable();
        return 1;
    }
    public class GridJdata
    {

        public string Accessory { get; set; }
        public string Id { get; set; }
        public string Rate { get; set; }
        public string Srno { get; set; }


    }
    #endregion

    #region Save Production CostGrid
    [WebMethod]
    public static string SaveProdCostGridData(string Key_Number, string MatId, string Costs, string Mattype, string Types, string LoginUserName, string LoginCompname, string LoginCompCode)
    {
        // LoginUserName = HttpContext.Current.Session["LoginName"].ToString();
        // LoginCompname = HttpContext.Current.Session["CookieConnection"].ToString() + "-" + HttpContext.Current.Request.UserHostAddress;
        //LoginCompCode = HttpContext.Current.Session["CookieConnection"].ToString();

        int ret = 0;

        if (Costs != "" && Costs != "0")
        {
            SqlParameter[] param = new SqlParameter[7];

            param[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
            param[0].Value = Key_Number;

            param[1] = new SqlParameter("@Prod_IDs", SqlDbType.NVarChar);
            param[1].Value = MatId;


            param[2] = new SqlParameter("@Prod_Types", SqlDbType.NVarChar);
            param[2].Value = Types;

            param[3] = new SqlParameter("@Prod_Costs", SqlDbType.NVarChar);
            param[3].Value = Costs;

            param[4] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
            param[4].Value = LoginCompCode;

            param[5] = new SqlParameter("@LoginUserName", SqlDbType.NVarChar);
            param[5].Value = LoginUserName;

            param[6] = new SqlParameter("@CompName", SqlDbType.NVarChar);
            param[6].Value = LoginCompname;

            ret += int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_OLInsertProDuctionCost", param).ToString());
        }

        return ret.ToString();

    }
    [WebMethod]
    public static int GetprodData(GridJdata[] GridJdata, string Key_number, string LoginUserName, string LoginCompname, string LoginCompCode)
    {
        string str = " Sp_CreateBudgetingLog 'Before','" + LoginCompCode + "','" + LoginUserName + "','" + LoginCompname + "','" + Key_number + "'";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);


        foreach (GridJdata row in GridJdata.ToList())
        {
            SaveProdCostGridData(Key_number, row.Id, row.Rate, "P", row.Accessory, LoginUserName, LoginCompname, LoginCompCode);
        }
        str = " Sp_CreateBudgetingLog 'After','" + LoginCompCode + "','" + LoginUserName + "','" + LoginCompname + "','" + Key_number + "'";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);


        DataTable dt = new DataTable();
        return 1;
    }
    #endregion

    #region Save Other CostGrid
    [WebMethod]
    public static string SaveOtherCostGridData(string Key_Number, string MatId, string Costs, string Mattype, string Types, string LoginUserName, string LoginCompname, string LoginCompCode)
    {
        //LoginUserName = HttpContext.Current.Session["LoginName"].ToString();
        //LoginCompname = HttpContext.Current.Session["CookieConnection"].ToString() + "-" + HttpContext.Current.Request.UserHostAddress;
        //LoginCompCode = HttpContext.Current.Session["CookieConnection"].ToString();
        int ret = 0;

        // if (Costs != "" && Costs != "0")
        //  {
        SqlParameter[] param = new SqlParameter[7];

        param[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
        param[0].Value = Key_Number;

        param[1] = new SqlParameter("@Other_IDs", SqlDbType.NVarChar);
        param[1].Value = MatId;

        param[2] = new SqlParameter("@Other_Types", SqlDbType.NVarChar);
        param[2].Value = Types;

        param[3] = new SqlParameter("@Other_Costs", SqlDbType.NVarChar);
        param[3].Value = Costs;

        param[4] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
        param[4].Value = LoginCompCode;

        param[5] = new SqlParameter("@LoginUserName", SqlDbType.NVarChar);
        param[5].Value = LoginUserName;

        param[6] = new SqlParameter("@CompName", SqlDbType.NVarChar);
        param[6].Value = LoginCompname;


        ret += int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_OLInsertOtherCost", param).ToString());
        //   }

        return ret.ToString();

    }
    [WebMethod]
    public static int GetOtherData(GridJdata[] GridJdata, string Key_number, string LoginUserName, string LoginCompname, string LoginCompCode)
    {
        string str = " Sp_CreateBudgetingLog 'Before','" + LoginCompCode + "','" + LoginUserName + "','" + LoginCompname + "','" + Key_number + "'";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        foreach (GridJdata row in GridJdata.ToList())
        {
            SaveOtherCostGridData(Key_number, row.Id, row.Rate, "O", row.Accessory, LoginUserName, LoginCompname, LoginCompCode);
        }
        str = " Sp_CreateBudgetingLog 'After','" + LoginCompCode + "','" + LoginUserName + "','" + LoginCompname + "','" + Key_number + "'";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        DataTable dt = new DataTable();
        return 1;
    }

    #endregion
    #region Find PCD Days
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetPCDDays(string Compcode, string PCDType, string OrderQty)
    {
        string CalDays = "0";
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataTable dt = new DataTable();
            str = "SELECT dbo.OL_FUN_GetPCDValues ('" + Compcode + "'," + PCDType + "," + OrderQty + ") as AddDays";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                         CommandType.Text, str).Tables[0];
            CalDays = dt.Rows[0]["AddDays"].ToString();
        }
        return CalDays;
    }
    #endregion

    #region Check Delivery Date
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CheckDeliveryDate(string OrderDt, string PCDDt, string DeliveryDt)
    {
        string Return = "";
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataTable dt = new DataTable();
            str = "Select case when DATEDIFF(dd, Convert(DateTime,'" + OrderDt + "'),Convert(DateTime,'" + DeliveryDt + "')) <= 10  then 0 else 1 end";
            str = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
            if (str == "0")
            {
                Return = "Delivery date Can't be less than (Order date + 10)";
                return Return;
            }

            str = "Select case when DATEDIFF(dd, Convert(DateTime,'" + PCDDt + "'),Convert(DateTime,'" + DeliveryDt + "')) < 0  then 0 else 1 end";
            str = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
            if (str == "0")
            {
                Return = "Delivery date Can't be less than PCD date";
                return Return;
            }
        }
        return Return;
    }
    #endregion

    #region Check Budgeting
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CheckBudgeting(string Key_Number)
    {
        string Check = "0";
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataTable dt = new DataTable();
            str = "OL_SPCheckBudgeting '" + Key_Number + "'";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                         CommandType.Text, str).Tables[0];
            Check = dt.Rows[0]["RecortCheck"].ToString();
        }
        return Check;
    }
    #endregion

    public class StylewiseBud
    {
        public string Style1 { get; set; }
        public string Style2 { get; set; }
        public string Style3 { get; set; }
        public string Style4 { get; set; }
        public string Style5 { get; set; }
    }

    #region Check Budgeting
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static StylewiseBud[] GetBudgetingStylewise(string Key_Number, string MatType)
    {
        StringBuilder StyleReport = new StringBuilder();
        List<StylewiseBud> details = new List<StylewiseBud>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";

            DataTable dt = new DataTable();
            str = "Sp_GetStyleBudData '" + Key_Number + "','" + MatType + "'";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                         CommandType.Text, str).Tables[0];
            foreach (DataRow dtrow in dt.Rows)
            {
                StylewiseBud user = new StylewiseBud();
                user.Style1 = dtrow[0].ToString();
                user.Style2 = dtrow[1].ToString();
                user.Style3 = dtrow[2].ToString();
                user.Style4 = dtrow[3].ToString();
                user.Style5 = dtrow[4].ToString();
                details.Add(user);
            }

            //foreach (DataRow Row in dt.Rows)
            //{
            //    string[] Style1 = Row[0].ToString().Split('?');
            //    string[] Style2 = Row[1].ToString().Split('?');
            //    string[] Style3 = Row[2].ToString().Split('?');
            //    string[] Style4 = Row[3].ToString().Split('?');
            //    StyleReport.Append("<table>");

            //StyleReport.Append("<tr>");
            //StyleReport.Append("<td Style='width:100px;text-align: center;'>");
            //StyleReport.Append(" <Label>" + Style1[1] + "</Label>");
            //StyleReport.Append("</td>");
            //if (Style2[1] != "")
            //{
            //    StyleReport.Append("<td Style='width:100px;text-align: center;'>");
            //    StyleReport.Append("<Label>" + Style2[1] + "</Label>");
            //    StyleReport.Append("</td>");
            //}
            //StyleReport.Append("</tr>");


            //    StyleReport.Append("<tr>");
            //    StyleReport.Append("<td>");
            //    StyleReport.Append(" <input type='text' Style='width:40px;' value='" + Style1[2] + "' />");
            //    StyleReport.Append("</td>");
            //    if (Style2[1] != "")
            //    {
            //        StyleReport.Append("<td>");
            //        StyleReport.Append(" <input type='text' Style='width:40px' value='" + Style2[2] + "' />");
            //        StyleReport.Append("</td>");
            //    }
            //    StyleReport.Append("</tr>");

            //    StyleReport.Append("</table>");
            //}

        }
        return details.ToArray();
    }
    #endregion

    #endregion
    #region Split Style
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string SplitStyle(string KeyNo, string StyleID_1, string Qty_1, string StyleType_1,
        string StyleID_2, string Qty_2, string StyleType_2,
        string StyleID_3, string Qty_3, string StyleType_3,
        string StyleID_4, string Qty_4, string StyleType_4,
        string StyleID_5, string Qty_5, string StyleType_5)
    {
        string ret = "";
        string str = "Sp_SplitStyle '" + KeyNo + "','" + StyleID_1 + "','" + Qty_1 + "','" + StyleType_1 + "'";
        str += ",'" + StyleID_2 + "','" + Qty_2 + "','" + StyleType_2 + "'";
        str += ",'" + StyleID_3 + "','" + Qty_3 + "','" + StyleType_3 + "'";
        str += ",'" + StyleID_4 + "','" + Qty_4 + "','" + StyleType_4 + "'";
        ret = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        return ret;
    }
    #endregion
}