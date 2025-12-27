using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

public partial class ExportOrder_BuyerOrder_consolidate_Change : System.Web.UI.Page
{
    #region Global
    BuyerOrder buyer_order = new BuyerOrder();

    DataTable dt_GarmentDress = new DataTable();

    public int CountLoad = 0;
    public static string StyleEntryPermission = "Yes";
    public static string LoginCompCode = "";
    public static string LoginCompname = "";
    public static string LoginUserName = "";
    public static string RedirectKey_Number = "";
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {

            if (Request.QueryString["Key_Number"] != null)
            {
                //RedirectKey_Number = "15-3180";// Request.QueryString["Key_Number"].ToString();
                RedirectKey_Number = Request.QueryString["Key_Number"].ToString();
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + RedirectKey_Number + "');", true);
            }
            // ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Code behind');", true);
            //LoginUserName = Session["LoginName"].ToString();
            //LoginCompname = Session["CookieConnection"].ToString() + "-" + Session["CurrentIP"].ToString();
            //LoginCompCode = Session["CookieConnection"].ToString();


            LoginUserName = "Developer";
            LoginCompname = "GG236" + "-" + "192.168.41.15";
            LoginCompCode = "GG236";
        }


    }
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
    public static Season[] BindSeason()
    {

        DataTable dt = new DataTable();
        List<Season> details = new List<Season>();

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "select * from (Select '0' as id,'- Select -' as season  UNION   Select id,season from season where season is not null AND season<>'') p order by season").Tables[0];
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
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static BomPremises[] BindBomPremises()
    {

        DataTable dt = new DataTable();
        List<BomPremises> details = new List<BomPremises>();

        string str = " Select '0' as 'id', '- Select -' as PREMISES, '0' as CompCode    union   Select id,PREMISES,RTRIM(LTRIM(CompCode)) CompCode from Premises   where  Work_Online = 'Y' order by PREMISES asc";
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
    public static Style[] BindStyle(string BuyerID)
    {

        DataTable dt = new DataTable();
        List<Style> details = new List<Style>();

        SqlParameter[] paramsToStore = new SqlParameter[1];

        paramsToStore[0] = new SqlParameter("@BuyerID", SqlDbType.NVarChar);
        paramsToStore[0].Size = 15;
        paramsToStore[0].Value = BuyerID;

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_Ol_PopulateStyle", paramsToStore).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            Style StyleDetail = new Style();
            StyleDetail.Id = dtrow["Id"].ToString();
            StyleDetail.StyleNo = dtrow["StyleNo"].ToString();
            details.Add(StyleDetail);
        }


        return details.ToArray();
    }
    public class Style
    {
        public string Id { get; set; }
        public string StyleNo { get; set; }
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
    public static Fabric[] BindFabricDet()
    {

        DataTable dt = new DataTable();
        List<Fabric> details = new List<Fabric>();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from (Select '0' as id,'- Select -' as Fabric Union Select id,Fabric from fabric) p order by Fabric asc").Tables[0];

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
    public static Print[] BinPrint()
    {

        DataTable dt = new DataTable();
        List<Print> details = new List<Print>();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from ( Select '0' as id,'- Select -' as 'Print'  UNION   Select id,LTRIM(RTRIM([PRINT])) as 'Print' from [PRINT]  where [PRINT]<> '-'   ) p order by [PRINT] asc").Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            Print PrintDetail = new Print();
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
    public static Colour[] BinColour()
    {

        DataTable dt = new DataTable();
        List<Colour> details = new List<Colour>();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select '0' as id,'- Select -' as 'Colour'  UNION  all Select id,NAME as 'Colour' from COLOUR").Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            Colour ColourDetail = new Colour();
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
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select '0' as id,'- Select -' as 'QUALITY'  UNION   Select id,QUALITY from QUALITY   where FABRIC='" + Fabric + "'").Tables[0];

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
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from (Select '0' as id,'- Select -' as 'Colour_Type'  UNION   select ID,Colour_Type from Colour_Type) p order by Colour_Type asc").Tables[0];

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
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, " Select * from (Select '0' as id,'- Select -' as 'UNITS'  UNION select id,UNITS from Unit)P order by id").Tables[0];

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
    public static PurchaseUnit[] BindPurchaseUnit()
    {

        DataTable dt = new DataTable();
        List<PurchaseUnit> details = new List<PurchaseUnit>();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "  Select * from (Select '0' as id,'- Select -' as 'Description'  UNION select id,[Description] from conv_unit)P order by id").Tables[0];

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
        string str = " Select '0' as 'id', '- Select -' as PREMISES, '0' as CompCode    union   Select id,PREMISES,RTRIM(LTRIM(CompCode)) CompCode from Premises   where  Work_Online = 'Y' order by PREMISES asc";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            PREMISES PREMISESDetail = new PREMISES();
            PREMISESDetail.Id = dtrow["Id"].ToString();
            PREMISESDetail.PREMISESName = dtrow["PREMISES"].ToString();
            details.Add(PREMISESDetail);
        }


        return details.ToArray();
    }
    public class PREMISES
    {
        public string Id { get; set; }
        public string PREMISESName { get; set; }
    }
    #endregion
    #region Bind SamplingMerchant
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static SamplingMerchant[] BindSamplingMerchant()
    {

        DataTable dt = new DataTable();
        List<SamplingMerchant> details = new List<SamplingMerchant>();

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from (Select '0' as 'id','- Select -' as 'User' UNION Select id,[User] from user_right where mFlag='S' ) p order by [User] asc").Tables[0];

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

        if (PreValue == "0")
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from (Select '0' as 'id','- Select -' as 'User' Union SELECT  id,[USER] FROM USER_RIGHT WHERE PO_Fab_COORDINATOR = 1 And Isnull([User],'') <> '' And IsNull(User_Status,0) = 0  ) p Order by [User] asc").Tables[0];
        else
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from (Select '0' as 'id','- Select -' as 'User' Union SELECT  id,[USER] FROM USER_RIGHT WHERE id=" + PreValue + " ) p Order by [User] asc").Tables[0];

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
    public static ProductionMerchandiser[] BindProductionMerchandiser(string PreValue)
    {

        DataTable dt = new DataTable();
        List<ProductionMerchandiser> details = new List<ProductionMerchandiser>();

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from (Select '0' as 'id','- Select -' as 'User' UNION Select id,[User] from user_right where mFlag='P' ) p order by [User] asc").Tables[0];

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

        if (PreValue == "0")
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from (Select '0' as 'id','- Select -' as 'User' Union SELECT  id,[USER] FROM USER_RIGHT WHERE PO_ACC_COORDINATOR = 1 And Isnull([User],'') <> '' And IsNull(User_Status,0) = 0  ) p Order by [User] asc").Tables[0];
        else
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from (Select '0' as 'id','- Select -' as 'User' Union SELECT  id,[USER] FROM USER_RIGHT WHERE id=" + PreValue + " ) p Order by [User] asc").Tables[0];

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

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select '0' as 'id', '- Select -' as PREMISES, '0' as CompCode    union   Select id,PREMISES,RTRIM(LTRIM(CompCode)) CompCode from Premises   where  Work_Online = 'Y' order by PREMISES asc ").Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            ManPREMISES PREMISESDetail = new ManPREMISES();
            PREMISESDetail.Id = dtrow["Id"].ToString();
            PREMISESDetail.PREMISES = dtrow["PREMISES"].ToString();
            details.Add(PREMISESDetail);
        }


        return details.ToArray();
    }
    public class ManPREMISES
    {
        public string Id { get; set; }
        public string PREMISES { get; set; }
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
    #region inserting Record
    [WebMethod]
    public static string Insert(string OrderType, string OrderRecDate, string GarmentDesc, string Quantity, string QuantityUnit
        , string QuantitySet, string GarmentDress, string Buyer, string Brand,
        string Division, string Season, string Style, string Segment, string SegmentType, string AgeGroup, string TypeOfGarment, string CatForPCDCal, string Fabric, string Print, string Colour,
        string Quality, string ColourType, string CostingSMV, string BOMPremises, string Width, string CuttingAvg, string PurchaseType, string ConUOM, string PurUOM, string GarmentDesc_Text,
        string Process, string GSM, string ReqQty, string WastageClaimed, string MarkerWastage, string TotalQty, string DlvTerms, string PaymentTerms, string ShippedMode, string InHouseDate,
        string PreferredSupplier, string FabriRemarks, string Country, string Quantity_DeliveryPlan, string Mode, string Premises, string DeliveryDate, string PCD, string OrderPrice,
        string OrderPriceType, string Currency, string CurrencyConvRate, string CostingConvRate, string DlvTermsPriceDetail, string SampMerch, string ProdMerch, string PDForTA,
        string FabCoordinatror, string AccCoordinator, string ManufacturingUnit, string MainStyleNo, string StyleType, string MainKeyNo, string TemplateName, string PaymentCoordinator,
        string PaymentPhone, string PaymnetEmail, string MerchCoordinator, string MerchPhone, string MerchEmail, string FabricCost, string AccCost, string ProdCost, string OtherCost,
        string Total, string Prod_IDs, string Prod_Types, string Prod_Cost, string Other_IDs, string Other_Types, string Other_Cost, string savetype, string OldKeyNumber, string BuyerName
        )
    {
        DataTable dt = new DataTable();
        try
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            SqlCommand cmd = new SqlCommand("sp_InsertBuyerOrder_Consolidate", con);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();


            cmd.Parameters.AddWithValue("@OrderType", Convert.ToInt32((OrderType == "" ? "0" : OrderType)));
            cmd.Parameters.AddWithValue("@OrderRecDate", OrderRecDate);
            cmd.Parameters.AddWithValue("@GarmentDesc", GarmentDesc);
            cmd.Parameters.AddWithValue("@Quantity", Convert.ToInt32((Quantity == "" ? "0" : Quantity)));
            cmd.Parameters.AddWithValue("@QuantityUnit", QuantityUnit);
            cmd.Parameters.AddWithValue("@QuantitySet", Convert.ToInt32((QuantitySet.Trim() == "") ? "1" : QuantitySet));
            cmd.Parameters.AddWithValue("@GarmentDress", GarmentDress);

            cmd.Parameters.AddWithValue("@Buyer", Buyer);
            cmd.Parameters.AddWithValue("@Brand", Brand);
            cmd.Parameters.AddWithValue("@Division", Division);
            cmd.Parameters.AddWithValue("@Season", Season);
            cmd.Parameters.AddWithValue("@Style", Style);
            cmd.Parameters.AddWithValue("@Segment", Segment);
            cmd.Parameters.AddWithValue("@SegmentType", SegmentType);
            cmd.Parameters.AddWithValue("@AgeGroup", AgeGroup);
            cmd.Parameters.AddWithValue("@TypeOfGarment", TypeOfGarment);
            cmd.Parameters.AddWithValue("@CatForPCDCal", CatForPCDCal);
            if (BuyerName.Substring(BuyerName.Length - 3) == "(Y)" && Convert.ToInt32((OrderType == "" ? "0" : OrderType)) == 1)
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
                if (PurUOM == "Imported")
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
                }
            }
            cmd.Parameters.AddWithValue("@Country", Convert.ToInt32(Country));
            cmd.Parameters.AddWithValue("@Quantity_DeliveryPlan", Quantity_DeliveryPlan);
            cmd.Parameters.AddWithValue("@Mode", Mode);
            cmd.Parameters.AddWithValue("@Premises", Premises);
            cmd.Parameters.AddWithValue("@DeliveryDate", DeliveryDate);
            cmd.Parameters.AddWithValue("@PCD", "");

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

        //    int ret = 0;
            // ret = cmd.ExecuteNonQuery();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);

            //if (dt.Rows.Count > 0)
            //{
            //    if (savetype == "1")
            //    {


            //        ScriptManager.RegisterStartupScript(this, GetType(), "scriptKey", " var x;  if (confirm('Data with key Number " + dt.Rows[0][0].ToString() + " Submitted Successfully. Are You Want to Add More Order?') == true) { window.location='/ExportOrder/entry/main/BuyerOrder_consolidate.aspx';} else {window.location='/ExportOrder/Search/BuyerOrder_consolidateManage.aspx';   }", true);
            //        try
            //        {
            //            lbl_GenerateKEyNo.Text = "Generated Key Number : " + dt.Rows[0][0].ToString() + "";
            //            if (lbl_GenerateKEyNo.Text != "")
            //            {
            //                //btn_Save.Text = "Update";
            //                //  btn_Save.Enabled = false;
            //            }

            //        }
            //        catch
            //        {
            //        }
            //    }
            //    else
            //    {
            //        ScriptManager.RegisterStartupScript(this, GetType(), "scriptKey", " var x;  if (confirm('Data  with key Number " + dt.Rows[0][0].ToString() + " Updated Successfully. Are You Want to Add More Order?') == true) { window.location='/ExportOrder/entry/main/BuyerOrder_consolidate.aspx';} else {window.location='/ExportOrder/Search/BuyerOrder_consolidateManage.aspx';   }", true);
            //    }

            //}
            //else
            //{
            //    ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Some Error Occured, Please Try Again.');", true);
            //}

        }
        catch
        {
        }

        return dt.Rows[0][0].ToString();

    }
    #endregion
    #region EditBinding
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CEditableData[] BindDataOnEdit(string Key)
    {

        DataTable dt = new DataTable();
        List<CEditableData> details = new List<CEditableData>();

        SqlParameter[] paramsToStore = new SqlParameter[3];

        paramsToStore[0] = new SqlParameter("@Key_Number", SqlDbType.NVarChar);
        paramsToStore[0].Size = 15;
        paramsToStore[0].Value = Key;
        paramsToStore[1] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
        paramsToStore[1].Size = 20;
        paramsToStore[1].Value = "GG236";

        paramsToStore[2] = new SqlParameter("@LoginUser", SqlDbType.NVarChar);
        paramsToStore[2].Size = 20;
        paramsToStore[2].Value = "Developer";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectBuyerOrderDataForFill2", paramsToStore).Tables[0];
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
            editfieldDetail.TYPE = dtrow["TYPE"].ToString();
            editfieldDetail.QuantitySet = dtrow["QuantitySet"].ToString();
            editfieldDetail.Style = dtrow["Style"].ToString();
            editfieldDetail.SEGMENTS = dtrow["SEGMENTS"].ToString();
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


            details.Add(editfieldDetail);
        }

        return details.ToArray();

    }


    public class CEditableData
    {
        public string OrderType { get; set; }
        public string STATUS { get; set; }
        public string ORDER_DATE { get; set; }
        public string BUYER_NAME { get; set; }
        public string brand { get; set; }
        public string Division { get; set; }
        public string season { get; set; }
        public string TOTAL_QUANTITY { get; set; }
        public string DESCRIPTION { get; set; }
        public string TYPE { get; set; }
        public string QuantitySet { get; set; }
        public string Style { get; set; }
        public string SEGMENTS { get; set; }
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

    }
    #endregion
    #region Fill Buyer Order Summary
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    // string Buyer, string Style
    public static CCheckNewStyle[] CheckNewStyle(string Buyer, string Stylenew)
    {
        DataTable dt = new DataTable();
        string str = "Select Count(*) CountRecord  from Style where Buyer=" + Buyer + " and STYLENO='" + Stylenew + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        List<CCheckNewStyle> details = new List<CCheckNewStyle>();

        CCheckNewStyle CCheckNewStyleDetail = new CCheckNewStyle();

        CCheckNewStyleDetail.RecordCount = dt.Rows[0]["CountRecord"].ToString();
        details.Add(CCheckNewStyleDetail);
        return details.ToArray();
    }
    public class CCheckNewStyle
    {
        public string RecordCount { get; set; }
    }
    #endregion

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

            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_Ol_InsertStyle", paramsToStore).ToString();
        }
        return ret;
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CheckUnit()
    {
        string ret = "1";

        string str = "Select Key_Number_Start from PREMISES where CompCode ='" + HttpContext.Current.Session["CookieConnection"].ToString() + "' and ISNULL(Key_Number_Start,0) = 0";
        if (SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0].Rows.Count > 0)
        {
            ret = "0";
        }

        return ret;
    }

    #endregion
}
