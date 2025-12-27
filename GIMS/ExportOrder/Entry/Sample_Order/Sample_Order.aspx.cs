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

public partial class ExportOrder_Entry_Sample_Order_Sample_Order : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string LoginCompCode = "";
        string LoginCompname = "";
        string LoginUserName = "";
        string Company = "";
        string Factory = "";
        string SoftUserName = "";
        string UID = "";
        string Template_User_ID = "0";
        string PType = "";

        SoftUserName = Session["LoginName"].ToString();
        //LoginCompname = System.Windows.Forms.SystemInformation.ComputerName + "-" + Request.UserHostAddress;
        LoginCompname = Request.UserHostAddress;
        LoginCompCode = Session["CookieConnection"].ToString();
        Company = Session["CompanyID"].ToString();
        Factory = Session["PrmisesID"].ToString();
        UID = Session["UID"].ToString();
        LoginUserName = SoftUserName;// System.Security.Principal.WindowsIdentity.GetCurrent().Name.ToString().Substring(11, System.Security.Principal.WindowsIdentity.GetCurrent().Name.Length - 11);

        PType = "SO";
        if (Request.QueryString["PType"] != null)
            PType = Request.QueryString["PType"].ToString();

        string str = "Select Sample_Key_number_Start from PREMISES where CompCode ='" + LoginCompCode + "' and ISNULL(Sample_Key_number_Start,0) = 0";
        if (SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0].Rows.Count > 0)
        {
            str = "0";
        }
        else
            str = "1";

        //Template_User_ID = "Select isnull(Template_User_ID,0) Template_User_ID From StyleCheck where CompCode ='" + LoginCompCode + "'";
        //Template_User_ID = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Template_User_ID).ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + LoginCompCode + "','" + LoginCompname + "','" +
            LoginUserName + "','" + Company + "','" + Factory + "','" + SoftUserName + "','" + str + "','" + UID + "','" + Template_User_ID + "','" + PType + "');", true);


    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static BuyerName[] BindTagStyle(string PType, string CompCode)
    {
        string str = "";
        List<BuyerName> details = new List<BuyerName>();

        if (PType == "E")
        {
            str = "  Select D_StyleNo StyleNO, KEY_NUMBER from EXPORT_ORDER  where Job_Buyer = 'D' and CompCode = '" + CompCode + "' and Key_Number not in (Select isnull(SO_Key_Number, '') from EXPORT_ORDER where Job_Buyer = 'E' and CompCode =  '" + CompCode + "')";

            str = " SELECT DISTINCT eo.D_StyleNo StyleNO, eo.KEY_NUMBER ";
            str += "  FROM EXPORT_ORDER eo ";
            str += "  LEFT JOIN( ";
            str += "      SELECT ISNULL(SO_Key_Number, '') AS SO_Key_Number ";
            str += "      FROM EXPORT_ORDER ";
            str += "      WHERE Job_Buyer = 'E' ";
            str += "        AND CompCode = '" + CompCode + "' ";
            str += "  ) sub ON eo.KEY_NUMBER = sub.SO_Key_Number ";
            str += "  WHERE eo.Job_Buyer = 'D' ";
            str += "    AND eo.CompCode = '" + CompCode + "' ";
            str += "    AND sub.SO_Key_Number IS NULL   and eo.ORDER_DATE >= DateAdd(YYYY,-1,GETDATE()) ";


        }
        else
        {
            str = " Select isnull(SO_Key_Number, '') SO_Key_Number into #TempSO from EXPORT_ORDER where Job_Buyer = 'S' and CompCode =  '" + CompCode + "' ";

            str += "  Select S.StyleNO, KEY_NUMBER from EXPORT_ORDER EO left join Style S on S.id = EO.Style  where  EO.ORDER_DATE >='2023-07-20' and Job_Buyer = 'P' and CompCode = '" + CompCode + "' and Key_Number not in (Select SO_Key_Number from #TempSO) Order by 1 ";

        }

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            BuyerName user = new BuyerName();
            user.Id = dtrow["KEY_NUMBER"].ToString();
            user.Buyer = dtrow["StyleNO"].ToString();
            details.Add(user);
        }

        return details.ToArray();
    }

    #region Bind Buyer
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static BuyerName[] BindBuyer(string SelBuyer)
    {
        string str = "";
        List<BuyerName> details = new List<BuyerName>();

        if (SelBuyer == "")
        {
            str = "SELECT ID, PTY_MT.Alias Buyer FROM pty_mt where [type]='Buyer' Order by 2";
        }
        else
        {
            str = "SELECT ID, PTY_MT.Alias Buyer FROM pty_mt where [type]='Buyer' and PTY_MT.Alias like '" + SelBuyer + "%' Order by 2";

        }

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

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
    public static Brand[] BindBrand(string BuyerID, string SelBrand)
    {

        DataTable dt = new DataTable();
        List<Brand> details = new List<Brand>();
        string str = "";
        if (SelBrand == "")
        {
            str = " Select  id,brand from Brand where buyer='" + BuyerID + "' order by brand asc";
        }
        else
        {
            str = "Select id,brand from Brand where buyer='" + BuyerID + "'  and brand like '" + SelBrand + "%' order by brand asc";

        }

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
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
    #region Bind Style
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Style[] BindStyle(string BuyerID, string SelStyle)
    {

        DataTable dt = new DataTable();
        List<Style> details = new List<Style>();

        string str = "";

        if (SelStyle == "")
        {
            str = " Select  id,STYLENO from Style  WHERE Buyer='" + BuyerID + "'   Order bY STYLENO asc ";

        }
        else
        {
            str = "Select id,STYLENO from Style  WHERE Buyer='" + BuyerID + "'  and STYLENO like '" + SelStyle + "%'  Order bY STYLENO asc";
        }

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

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
    #region Bind Fabric
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Fabric[] BindFabricDet(string SelFabric)
    {

        DataTable dt = new DataTable();
        List<Fabric> details = new List<Fabric>();

        string str = "";
        if (SelFabric == "")
            str = " Select  id,Fabric from fabric order by Fabric asc";
        else
            str = " Select id,Fabric from fabric where Fabric like '" + SelFabric + "%' order by Fabric asc";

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
    #region Bind GarmetsDesc
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static GarmetsDesc[] BindGarmetsDescription(string SelGDesc, string PType)
    {

        DataTable dt = new DataTable();
        List<GarmetsDesc> details = new List<GarmetsDesc>();
        string str = "";
        if (SelGDesc == "")
            str = "SELECT   Desc_1 ID, Desc_1  From Description Where IsNull(Locked,'') <> 'Y'   ";
        else
            str = "SELECT Desc_1 ID, Desc_1  From Description Where IsNull(Locked,'') <> 'Y'    and Desc_1 like '" + SelGDesc + "%' ";
        if (PType == "E")
            str += " and   Sampling = 1 ";

        str += " Order By Desc_1 asc";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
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
    #region Bind Size Type
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CSizeType[] BindSizeType(string SelSizeType, string PType)
    {

        DataTable dt = new DataTable();
        List<CSizeType> details = new List<CSizeType>();
        string str = "";

        //str = "Select ID,Size_type from Size_ma where [Type]='S' and  Size_type like '" + SelSizeType + "%' order by Size_type";

        str += "  Select ID,Size_type,";
        str += "'<div style=''padding: 0px; margin: 0px; height: 70px; float: left;''><div style=''margin-top: 10px; font-size: 13px;''><b>Size Type</b> ' +Size_type + ' </div> <div >' +  ";
        str += "'<table style=''border-collapse: collapse; border-color: rgb(10, 10, 11); display: table; font-size: 13px;'' cellspacing=''3'' cellpadding=''3'' border=''1''><tr>'+ ";
        str += " case when S1 <> '' then '<td>'+S1+'</td>' else ''  end + ";
        str += " case when S2  <> '' then '<td>'+ S2 +'</td>' else ''  end + ";
        str += " case when S3  <> '' then '<td>'+ S3 +'</td>' else '' end + ";
        str += " case when S4  <> '' then '<td>'+ S4 +'</td>' else ''  end + ";
        str += " case when S5  <> '' then '<td>'+ S5 +'</td>' else '' end + ";
        str += " case when S6  <> '' then '<td>'+ S6 +'</td>' else '' end + ";
        str += " case when S7  <> '' then '<td>'+ S7 +'</td>' else '' end + ";
        str += " case when S8  <> '' then '<td>'+ S8 +'</td>' else '' end + ";
        str += " case when S9  <> '' then '<td>'+ S9 +'</td>' else '' end + ";
        str += " case when S10 <> '' then '<td>'+ S10 +'</td>' else '' end + ";
        str += " case when S11 <> '' then '<td>'+ S11 +'</td>' else '' end + ";
        str += " case when S12 <> '' then '<td>'+ S12 +'</td>' else '' end + ";
        str += " case when S13 <> '' then '<td>'+ S13 +'</td>' else '' end + ";
        str += " case when S14 <> '' then '<td>'+ S14 +'</td>' else '' end + ";
        str += " case when S15 <> '' then '<td>'+ S15 +'</td>' else '' end + '</tr></table></div></div>' SType from Size_ma  where  Size_type like '" + SelSizeType + "%' ";
        if (PType == "E")
            str += " and   Sampling = 1 ";
        else
            str += " and  [Type]='S'   ";
        str += "     order by Size_type ";

        //str += "  Select ID,Size_type,";
        //str += "'<div style=''padding: 0px; margin: 0px; height:30px; float: left;''><div style=''font-size: 13px;''><span style=''float:left;padding-top:6px;''><b>Size Type</b> ' +Size_type + '  </span>  ";
        //str += "<table style=''border-collapse: collapse; border-color: rgb(10, 10, 11); display: table; font-size: 13px;float:left;margin-left:10px;margin-top:0px;'' cellspacing=''3'' cellpadding=''3'' border=''1''><tr>'+ ";
        //str += " case when S1 <> '' then '<td>'+S1+'</td>' else ''  end + ";
        //str += " case when S2  <> '' then '<td>'+ S2 +'</td>' else ''  end + ";
        //str += " case when S3  <> '' then '<td>'+ S3 +'</td>' else '' end + ";
        //str += " case when S4  <> '' then '<td>'+ S4 +'</td>' else ''  end + ";
        //str += " case when S5  <> '' then '<td>'+ S5 +'</td>' else '' end + ";
        //str += " case when S6  <> '' then '<td>'+ S6 +'</td>' else '' end + ";
        //str += " case when S7  <> '' then '<td>'+ S7 +'</td>' else '' end + ";
        //str += " case when S8  <> '' then '<td>'+ S8 +'</td>' else '' end + ";
        //str += " case when S9  <> '' then '<td>'+ S9 +'</td>' else '' end + ";
        //str += " case when S10 <> '' then '<td>'+ S10 +'</td>' else '' end + ";
        //str += " case when S11 <> '' then '<td>'+ S11 +'</td>' else '' end + ";
        //str += " case when S12 <> '' then '<td>'+ S12 +'</td>' else '' end + ";
        //str += " case when S13 <> '' then '<td>'+ S13 +'</td>' else '' end + ";
        //str += " case when S14 <> '' then '<td>'+ S14 +'</td>' else '' end + ";
        //str += " case when S15 <> '' then '<td>'+ S15 +'</td>' else '' end + '</tr></table></div></div>' SType from Size_ma  where [Type]='S'  and  Size_type like '" + SelSizeType + "%' order by Size_type ";


        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CSizeType DescDetail = new CSizeType();
            DescDetail.title = dtrow["Size_type"].ToString();
            DescDetail.html = dtrow["SType"].ToString();
            DescDetail.ID = dtrow["ID"].ToString();
            details.Add(DescDetail);
        }


        return details.ToArray();
    }
    public class CSizeType
    {
        public string title { get; set; }
        public string html { get; set; }
        public string ID { get; set; }
    }
    #endregion
    #region Bind All SizeType
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CAllSizetype[] BindAllSizeType(string SizeId)
    {

        DataTable dt = new DataTable();
        List<CAllSizetype> details = new List<CAllSizetype>();
        string str = "";

        str = "Select * from Size_ma where ID='" + SizeId + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CAllSizetype DescDetail = new CAllSizetype();
            DescDetail.S1 = dtrow["S1"].ToString();
            DescDetail.S2 = dtrow["S2"].ToString();
            DescDetail.S3 = dtrow["S3"].ToString();
            DescDetail.S4 = dtrow["S4"].ToString();
            DescDetail.S5 = dtrow["S5"].ToString();
            DescDetail.S6 = dtrow["S6"].ToString();
            DescDetail.S7 = dtrow["S7"].ToString();
            DescDetail.S8 = dtrow["S8"].ToString();
            DescDetail.S9 = dtrow["S9"].ToString();
            DescDetail.S10 = dtrow["S10"].ToString();
            DescDetail.S11 = dtrow["S11"].ToString();
            DescDetail.S12 = dtrow["S12"].ToString();
            DescDetail.S13 = dtrow["S13"].ToString();
            DescDetail.S14 = dtrow["S14"].ToString();
            DescDetail.S15 = dtrow["S15"].ToString();

            details.Add(DescDetail);
        }


        return details.ToArray();
    }
    public class CAllSizetype
    {
        public string S1 { get; set; }
        public string S2 { get; set; }
        public string S3 { get; set; }
        public string S4 { get; set; }
        public string S5 { get; set; }
        public string S6 { get; set; }
        public string S7 { get; set; }
        public string S8 { get; set; }
        public string S9 { get; set; }
        public string S10 { get; set; }
        public string S11 { get; set; }
        public string S12 { get; set; }
        public string S13 { get; set; }
        public string S14 { get; set; }
        public string S15 { get; set; }

    }
    #endregion
    #region Bind GarmentType
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static GarmentType[] BindGarmentType()
    {

        DataTable dt = new DataTable();
        List<GarmentType> details = new List<GarmentType>();
        string str = "";
        str = " Select id,GarmentType from GarmentType where GarmentType is not null order by GarmentType asc";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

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

    #region Bind PDForTnA
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static PDForTnA[] BindPDForTnA(string SelMerchandiser, string SelVal)
    {
        if (SelVal == "")
            SelVal = "0";

        DataTable dt = new DataTable();
        List<PDForTnA> details = new List<PDForTnA>();
        string str = "";
        if (SelMerchandiser == "")
            str = "SELECT  id,[User] FROM   USER_RIGHT where DEPT='12' and (isnull([user_status],0) = 0 or  id =" + SelVal + ")  Order by [User] asc";
        else
            str = "SELECT id,[User] FROM   USER_RIGHT where DEPT='12' and  [User] like '" + SelMerchandiser + "%' and (isnull([user_status],0) = 0 or  id =" + SelVal + ")  Order by [User] asc";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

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

    #region Bind Sample T & A
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static PDForTnA[] BindSampleTA(string SelMerchandiser)
    {
        DataTable dt = new DataTable();
        List<PDForTnA> details = new List<PDForTnA>();
        string str = "";
        if (SelMerchandiser == "")
            str = "SELECT id,[User] FROM   USER_RIGHT where DEPT='12'  Order by [User] asc";
        else
            str = "SELECT id,[User] FROM   USER_RIGHT where DEPT='12' and  [User] like '" + SelMerchandiser + "%'  Order by [User] asc";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            PDForTnA PDForTnADetail = new PDForTnA();
            PDForTnADetail.Id = dtrow["Id"].ToString();
            PDForTnADetail.User = dtrow["User"].ToString();
            details.Add(PDForTnADetail);
        }


        return details.ToArray();
    }

    #endregion
    #region Bind Colour
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Colour[] BinColour(string FilterText)
    {
        DataTable dt = new DataTable();
        List<Colour> details = new List<Colour>();
        string str = "";
        if (FilterText == "")
            str = "Select id,NAME as 'Colour' from COLOUR where Active= 1";
        else
            str = "Select id,NAME as 'Colour' from COLOUR where [NAME] like '" + FilterText + "%' order by [NAME]";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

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

    #region Bind UOM
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static UOM[] BindUOM()
    {
        DataTable dt = new DataTable();
        List<UOM> details = new List<UOM>();
        string str = "";
        str = "Select ID, Units From Unit Order by 2";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            UOM UOMDetail = new UOM();
            UOMDetail.id = dtrow["Id"].ToString();
            UOMDetail.Units = dtrow["Units"].ToString();
            details.Add(UOMDetail);
        }

        return details.ToArray();
    }
    public class UOM
    {
        public string id { get; set; }
        public string Units { get; set; }
    }
    #endregion

    #region Bind Pattern Master
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CPattern[] BindPatternMaster(string FilterText)
    {
        DataTable dt = new DataTable();
        List<CPattern> details = new List<CPattern>();
        string str = "";
        str = "Select U.id,U.[User] From User_Right U Left Join Department D On U.Dept = D.ID ";
        str += " Where (D.Department = 'Pattern' Or D.Department = 'Sampling' Or D.Department = 'Sample')";
        str += " And IsNull(U.User_Status,0) = 0  and U.[User] like '" + FilterText + "%' Order By U.[User] ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CPattern PatternDetail = new CPattern();
            PatternDetail.Id = dtrow["id"].ToString();
            PatternDetail.PatternName = dtrow["User"].ToString();
            details.Add(PatternDetail);
        }
        return details.ToArray();
    }
    public class CPattern
    {
        public string Id { get; set; }
        public string PatternName { get; set; }
    }
    #endregion

    #region Bind Activity Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindActivity(string SampleTA, string Buyer, string CompCode, string Merchandiser)
    {

        DataTable dt = new DataTable();
        string str = "";
        //  str = " Select T.ACT_NM,A.Act_Name,'' TargetDate,A.Approvable,T.Days,isnull(T.ActMust,0) ActMust from TEMPLATE T  left join Activity  A on T.ACT_NM=A.id where T.TEM_NM ='" + SampleTA + "'   ORder By T.sLNO  ";
        str = "   Select T.ACT_NM,A.Act_Name,'' TargetDate,A.Approvable,T.Days,isnull(T.ActMust,0) ActMust ";
        str += "    ,L.USER_NM,isnull(L.LOGIN,'Select') LOGIN ,cast('1' as varchar(50)) OrderWiseID,'" + CompCode + "' O_CompCode  ";
        str += " from TEMPLATE T ";
        str += " 	Left join Activity  A on T.ACT_NM=A.id  ";
        str += "    Left Join (Select USER_NM,I.[LOGIN],OW.ACT_NAME from ORDERWISE OW  ";
        str += " 		left join USER_RIGHT I on OW.USER_NM = I.id ";
        str += " 		where OW.ID in ( ";
        str += " 			Select Max(O.id)  from  Export_Order Eo  ";
        str += " 				inner join Orderwise O on Eo.Key_Number = O.Key_no  and Eo.CompCode = O.CompCode  ";
        str += " 			where  Job_BUyer = 'S' and  Eo.CompCode ='" + CompCode + "' and Buyer_Name = " + Buyer + " and O.ACT_NAME = OW.ACT_NAME and EO.MERCHANDISER = " + Merchandiser;
        str += " 		)) L on L.ACT_NAME = T.ACT_NM ";
        str += " where T.TEM_NM ='" + SampleTA + "' and A.id not in (390,1165)    ";
        str += " Order By T.sLNO  ";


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
    #region Generate  Referance Number
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetRefNumber(string Compcode, string PType)
    {
        DataTable dt = new DataTable();

        string RefNo = "";
        string str = "";
        if (PType == "E")
        {
            str = "Select dbo.[OL_Fun_GenerateDesignSampleKeyNo] ('" + Compcode + "')";
        }
        else
        {
            str = "Select dbo.[OL_Fun_GenerateSampleKeyNo] ('" + Compcode + "')";
        }
        RefNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();


        return RefNo;
    }

    #endregion
    #region Bind Sampling Type
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CSamplingType[] BindSamplingType(int style, int EditMode, int Redo, string Sampling_Type, string PType)
    {
        DataTable dt = new DataTable();
        List<CSamplingType> details = new List<CSamplingType>();
        string str = "";
        //str = "Select Id,Sampling_type from sampling_Type where [Type]='S' order by Sampling_type"; [Type]='S' and

        if (Redo == 1)
            EditMode = 1;

        str = " Select Id,Sampling_type from sampling_Type where  ";
        str += " (Sampling_type not in (Select  EO.Sampling_type from EXPORT_ORDER EO ";

        if (PType == "E")
            str += " where EO.Job_Buyer ='E' ";
        else
            str += " where EO.Job_Buyer ='S' ";

        str += " and  EO.Style = " + style + ") OR 1 =" + EditMode + ") OR Sampling_type = '" + Sampling_Type + "' ";
        str += " order by Sampling_type ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CSamplingType SampleDet = new CSamplingType();
            SampleDet.Id = dtrow["Id"].ToString();
            SampleDet.Sampling_type = dtrow["Sampling_type"].ToString();
            details.Add(SampleDet);
        }

        return details.ToArray();
    }
    public class CSamplingType
    {
        public string Id { get; set; }
        public string Sampling_type { get; set; }
    }
    #endregion
    #region Bind TrimsAccessory
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CtrimAccessory[] BintrimsAccessory()
    {
        DataTable dt = new DataTable();
        List<CtrimAccessory> details = new List<CtrimAccessory>();
        string str = "";
        str = "Select Id,ACCESSORY from ACCESSORY  order by ACCESSORY";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CtrimAccessory SampleDet = new CtrimAccessory();
            SampleDet.Id = dtrow["Id"].ToString();
            SampleDet.ACCESSORY = dtrow["ACCESSORY"].ToString();
            details.Add(SampleDet);
        }

        return details.ToArray();
    }
    public class CtrimAccessory
    {
        public string Id { get; set; }
        public string ACCESSORY { get; set; }
    }
    #endregion
    #region Bind TrimsType
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CTrimType[] BintrimsType(string AccId)
    {
        DataTable dt = new DataTable();
        List<CTrimType> details = new List<CTrimType>();
        string str = "";
        str = "Select id,[TYPE] from [Type] where ACCESSORY='" + AccId + "' order by [TYPE]";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CTrimType SampleDet = new CTrimType();
            SampleDet.Id = dtrow["Id"].ToString();
            SampleDet.TYPE = dtrow["TYPE"].ToString();
            details.Add(SampleDet);
        }

        return details.ToArray();
    }
    public class CTrimType
    {
        public string Id { get; set; }
        public string TYPE { get; set; }
    }
    #endregion
    #region Bind GFabric
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CGFabric[] BindGFabric()
    {
        DataTable dt = new DataTable();
        List<CGFabric> details = new List<CGFabric>();
        string str = "";
        str = "Select id,FABRIC from fabric order by FABRIC";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CGFabric SampleDet = new CGFabric();
            SampleDet.Id = dtrow["Id"].ToString();
            SampleDet.FABRIC = dtrow["FABRIC"].ToString();
            details.Add(SampleDet);
        }

        return details.ToArray();
    }
    public class CGFabric
    {
        public string Id { get; set; }
        public string FABRIC { get; set; }
    }
    #endregion
    #region Bind Quality
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CFQuality[] BindGQuality(string FabId)
    {
        DataTable dt = new DataTable();
        List<CFQuality> details = new List<CFQuality>();
        string str = "";
        str = "Select id,Quality from QUALITY where FABRIC='" + FabId + "' order by QUALITY";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CFQuality SampleDet = new CFQuality();
            SampleDet.Id = dtrow["Id"].ToString();
            SampleDet.Quality = dtrow["Quality"].ToString();
            details.Add(SampleDet);
        }

        return details.ToArray();
    }
    public class CFQuality
    {
        public string Id { get; set; }
        public string Quality { get; set; }
    }
    #endregion

    #region "SAVE::UPDATE
    [WebMethod]
    public static string SaveRecord(CGActivity[] CGActivity, CGTrims[] CGTrims, CFabric[] CFabric
       , string RefNo, string OrderDate, string Buyer, string Brand, string Style, string Fabric, string GarDesc, string SizeType
        , string S1, string S2, string S3, string S4, string S5, string S6, string S7, string S8, string S9, string S10, string S11, string S12
        , string S13, string S14, string S15, string Quantity, string PatternMaster, string TypeGarments, string NoOfDays, string FreeOfCost
        , string SampleDeldate, string SampleMerchant, string SampleTA, string SamplingType, string Redo, string Colour, string Remark
        , string Compcode, string LoginCompname, string LoginUserName, string Company, string Factory, string SoftUser, string AddEdit
        , string Segments, string sPriority, string sPattRecvDate, string sPatternStage, string sGSSDate, string sLastCounter
        , string sWashing, string sFabricRemarks, string sTrimRemarks, string PType, string D_Styleno, string SO_Key_number)
    {


        int ret = 0;
        string ip = "";
        string strHostName = "";
        strHostName = System.Net.Dns.GetHostName();
        IPHostEntry ipEntry = System.Net.Dns.GetHostEntry(strHostName);
        IPAddress[] addr = ipEntry.AddressList;
        string CUserName = Environment.UserName;
        ip = addr[1].ToString();


        string str = "";


        int FlagDate = 0;
        int FlagTargetActDate = 0;
        foreach (CGActivity row in CGActivity.ToList())
        {
            if (row.Selected == "1" && row.ACT_NM != "1163")
            {
                if (Convert.ToDateTime(row.TargetDate) > Convert.ToDateTime(SampleDeldate))
                {
                    FlagDate++;
                }

                if (Convert.ToDateTime(row.TargetDate) != Convert.ToDateTime(SampleDeldate) && row.ACT_NM == "1164")
                {
                    FlagTargetActDate++;
                }
            }
        }

        if (FlagDate > 0)
            return "0*" + RefNo + "*Target Date Can't greater than Delv. Date";

        if (FlagTargetActDate > 0)
            return "0*" + RefNo + "*SAMPLING QA Target Date must be equal to Delv. Date";

        if (Style == "" || Style == "0")
        {
            return "0" + "*" + "";
        }


        if (AddEdit == "0")
        {
            if (PType == "E")
            {
                str = "Select dbo.[OL_Fun_GenerateDesignSampleKeyNo] ('" + Compcode + "')";
            }
            else
            {
                str = "Select dbo.[OL_Fun_GenerateSampleKeyNo] ('" + Compcode + "')";
            }
            RefNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();


            try
            {
                str = " Insert Into Export_Order_M (Key_Number, CompCode) values('" + RefNo.Trim() + "','" + Compcode + "') ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
            }
            catch
            {

                if (PType == "E")
                {
                    str = "Select dbo.[OL_Fun_GenerateDesignSampleKeyNo] ('" + Compcode + "')";
                }
                else
                {
                    str = "Select dbo.[OL_Fun_GenerateSampleKeyNo] ('" + Compcode + "')";
                }
                RefNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

                str = " Insert Into Export_Order_M (Key_Number, CompCode) values ('" + RefNo.Trim() + "','" + Compcode + "') ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
            }


        }


        try
        {

            string DelStr = "";
            //  if (AddEdit == "1")
            // {
            DelStr = "Delete from Sampling_Activity where Key_number='" + RefNo + "' and Compcode='" + Compcode + "'";
            ret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, DelStr);
            //}

            foreach (CGActivity row in CGActivity.ToList())
            {
                str = "OL_SPSaveSampleActivity '" + RefNo + "','" + Compcode + "','" + row.SrNo + "','" + row.ACT_NM + "'";
                str += "  ,'" + row.Selected + "','" + row.TargetDate + "','" + row.ActType + "','" + row.Type + "','" + row.USER_NM + "','" + row.O_CompCode + "'";
                ret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            }

            SqlParameter[] paramsToStoreD = new SqlParameter[53];
            paramsToStoreD[0] = new SqlParameter("@KEY_NUMBER", SqlDbType.VarChar);
            paramsToStoreD[0].Value = RefNo;

            paramsToStoreD[1] = new SqlParameter("@OrderDate", SqlDbType.VarChar);
            paramsToStoreD[1].Value = OrderDate;

            paramsToStoreD[2] = new SqlParameter("@Buyer", SqlDbType.VarChar);
            paramsToStoreD[2].Value = Buyer;

            paramsToStoreD[3] = new SqlParameter("@Brand", SqlDbType.VarChar);
            paramsToStoreD[3].Value = Brand;

            paramsToStoreD[4] = new SqlParameter("@Style", SqlDbType.VarChar);
            paramsToStoreD[4].Value = Style;

            paramsToStoreD[5] = new SqlParameter("@Fabric", SqlDbType.VarChar);
            paramsToStoreD[5].Value = Fabric;

            paramsToStoreD[6] = new SqlParameter("@GarDesc", SqlDbType.VarChar);
            paramsToStoreD[6].Value = GarDesc;

            paramsToStoreD[7] = new SqlParameter("@SizeType", SqlDbType.VarChar);
            paramsToStoreD[7].Value = SizeType;

            paramsToStoreD[8] = new SqlParameter("@S1", SqlDbType.VarChar);
            paramsToStoreD[8].Value = (S1 == "" ? "0" : S1);

            paramsToStoreD[9] = new SqlParameter("@S2", SqlDbType.VarChar);
            paramsToStoreD[9].Value = (S2 == "" ? "0" : S2);

            paramsToStoreD[10] = new SqlParameter("@S3", SqlDbType.VarChar);
            paramsToStoreD[10].Value = (S3 == "" ? "0" : S3);


            paramsToStoreD[11] = new SqlParameter("@S4", SqlDbType.VarChar);
            paramsToStoreD[11].Value = (S4 == "" ? "0" : S4);

            paramsToStoreD[12] = new SqlParameter("@S5", SqlDbType.VarChar);
            paramsToStoreD[12].Value = (S5 == "" ? "0" : S5);

            paramsToStoreD[13] = new SqlParameter("@S6", SqlDbType.VarChar);
            paramsToStoreD[13].Value = (S6 == "" ? "0" : S6);

            paramsToStoreD[14] = new SqlParameter("@S7", SqlDbType.VarChar);
            paramsToStoreD[14].Value = (S7 == "" ? "0" : S7);

            paramsToStoreD[15] = new SqlParameter("@S8", SqlDbType.VarChar);
            paramsToStoreD[15].Value = (S8 == "" ? "0" : S8);

            paramsToStoreD[16] = new SqlParameter("@S9", SqlDbType.VarChar);
            paramsToStoreD[16].Value = (S9 == "" ? "0" : S9);

            paramsToStoreD[17] = new SqlParameter("@S10", SqlDbType.VarChar);
            paramsToStoreD[17].Value = (S10 == "" ? "0" : S10);


            paramsToStoreD[18] = new SqlParameter("@S11", SqlDbType.VarChar);
            paramsToStoreD[18].Value = (S11 == "" ? "0" : S11);

            paramsToStoreD[19] = new SqlParameter("@S12", SqlDbType.VarChar);
            paramsToStoreD[19].Value = (S12 == "" ? "0" : S12);

            paramsToStoreD[20] = new SqlParameter("@S13", SqlDbType.VarChar);
            paramsToStoreD[20].Value = (S13 == "" ? "0" : S13);

            paramsToStoreD[21] = new SqlParameter("@S14", SqlDbType.VarChar);
            paramsToStoreD[21].Value = (S14 == "" ? "0" : S14);

            paramsToStoreD[22] = new SqlParameter("@S15", SqlDbType.VarChar);
            paramsToStoreD[22].Value = (S15 == "" ? "0" : S15);

            paramsToStoreD[23] = new SqlParameter("@Quantity", SqlDbType.VarChar);
            paramsToStoreD[23].Value = Quantity;

            paramsToStoreD[24] = new SqlParameter("@PatternMaster", SqlDbType.VarChar);
            paramsToStoreD[24].Value = PatternMaster;

            paramsToStoreD[25] = new SqlParameter("@TypeGarments", SqlDbType.VarChar);
            paramsToStoreD[25].Value = TypeGarments;

            paramsToStoreD[26] = new SqlParameter("@NoOfDays", SqlDbType.VarChar);
            paramsToStoreD[26].Value = NoOfDays;

            paramsToStoreD[27] = new SqlParameter("@FreeOfCost", SqlDbType.VarChar);
            paramsToStoreD[27].Value = FreeOfCost;

            paramsToStoreD[28] = new SqlParameter("@SampleDeldate", SqlDbType.VarChar);
            paramsToStoreD[28].Value = SampleDeldate;

            paramsToStoreD[29] = new SqlParameter("@SampleMerchant", SqlDbType.VarChar);
            paramsToStoreD[29].Value = SampleMerchant;

            paramsToStoreD[30] = new SqlParameter("@SampleTA", SqlDbType.VarChar);
            paramsToStoreD[30].Value = SampleTA;

            paramsToStoreD[31] = new SqlParameter("@SamplingType", SqlDbType.VarChar);
            paramsToStoreD[31].Value = SamplingType;

            paramsToStoreD[32] = new SqlParameter("@Redo", SqlDbType.VarChar);
            paramsToStoreD[32].Value = (Redo == "True" ? "Y" : "N");

            paramsToStoreD[33] = new SqlParameter("@Colour", SqlDbType.VarChar);
            paramsToStoreD[33].Value = Colour;

            paramsToStoreD[34] = new SqlParameter("@Remark", SqlDbType.VarChar);
            paramsToStoreD[34].Value = Remark;

            paramsToStoreD[35] = new SqlParameter("@CompCode", SqlDbType.VarChar);
            paramsToStoreD[35].Value = Compcode;

            paramsToStoreD[36] = new SqlParameter("@COMPANY", SqlDbType.VarChar);
            paramsToStoreD[36].Value = Company;

            paramsToStoreD[37] = new SqlParameter("@UserName", SqlDbType.VarChar);
            paramsToStoreD[37].Value = LoginUserName;

            paramsToStoreD[38] = new SqlParameter("@CompName", SqlDbType.VarChar);
            paramsToStoreD[38].Value = LoginCompname;

            paramsToStoreD[39] = new SqlParameter("@SoftUser", SqlDbType.VarChar);
            paramsToStoreD[39].Value = SoftUser;

            paramsToStoreD[40] = new SqlParameter("@AddEdit", SqlDbType.VarChar);
            paramsToStoreD[40].Value = AddEdit;

            paramsToStoreD[41] = new SqlParameter("@Segment", SqlDbType.VarChar);
            paramsToStoreD[41].Value = Segments;

            paramsToStoreD[42] = new SqlParameter("@sPriority", SqlDbType.VarChar);
            paramsToStoreD[42].Value = sPriority;

            paramsToStoreD[43] = new SqlParameter("@sPattRecvDate", SqlDbType.VarChar);
            paramsToStoreD[43].Value = sPattRecvDate;

            paramsToStoreD[44] = new SqlParameter("@sPatternStage", SqlDbType.VarChar);
            paramsToStoreD[44].Value = sPatternStage;

            paramsToStoreD[45] = new SqlParameter("@sGSSDate", SqlDbType.VarChar);
            paramsToStoreD[45].Value = sGSSDate;

            paramsToStoreD[46] = new SqlParameter("@sLastCounter", SqlDbType.VarChar);
            paramsToStoreD[46].Value = sLastCounter;

            paramsToStoreD[47] = new SqlParameter("@sWashing", SqlDbType.VarChar);
            paramsToStoreD[47].Value = sWashing;

            paramsToStoreD[48] = new SqlParameter("@sFabricRemarks", SqlDbType.VarChar);
            paramsToStoreD[48].Value = sFabricRemarks;

            paramsToStoreD[49] = new SqlParameter("@sTrimRemarks", SqlDbType.VarChar);
            paramsToStoreD[49].Value = sTrimRemarks;

            paramsToStoreD[50] = new SqlParameter("@job_buyer", SqlDbType.VarChar);
            if (PType == "E")
                paramsToStoreD[50].Value = "E";
            else
                paramsToStoreD[50].Value = "S";

            paramsToStoreD[51] = new SqlParameter("@D_StyleNo", SqlDbType.VarChar);
            paramsToStoreD[51].Value = D_Styleno;

            paramsToStoreD[52] = new SqlParameter("@SO_Key_number", SqlDbType.VarChar);
            paramsToStoreD[52].Value = SO_Key_number;


            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure
                , "OL_SPSaveSampleOrder", paramsToStoreD);

            //if (AddEdit == "1")
            //{
            DelStr = "Delete from Sampling_Accessory where Key_number='" + RefNo + "' and Compcode='" + Compcode + "'";
            ret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, DelStr);
            // }

            foreach (CGTrims row in CGTrims.ToList())
            {

                str = "OL_SPSaveSampleTrims '" + RefNo + "','" + Compcode + "','" + row.SrNo + "','" + row.Accessory + "'";
                str += "  ,'" + row.Act_Dummy + "','" + row.Type + "','" + row.Remarks + "','" + row.Selected + "'";
                str += "  ,'" + row.ColourID + "','" + row.YY + "','" + row.Width + "','" + row.Qty + "'";
                str += "  ,'" + row.UOMID + "','" + row.Marker + "','" + row.PreShrink + "'";

                ret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            }

            //if (AddEdit == "1")
            //{
            DelStr = "Delete from Sampling_Fabric where Key_number='" + RefNo + "' and Compcode='" + Compcode + "'";
            ret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, DelStr);
            //}

            foreach (CFabric row in CFabric.ToList())
            {

                str = "OL_SPSaveSampleFabric '" + RefNo + "','" + Compcode + "','" + row.SrNo + "','" + row.Fabric + "'";
                str += "  ,'" + row.Quality + "','" + row.Remarks + "','" + row.Selected + "'";
                str += "  ,'" + row.ColourID + "','" + row.YY + "','" + row.Width + "','" + row.Qty + "'";
                str += "  ,'" + row.UOMID + "','" + row.Marker + "','" + row.PreShrink + "'";

                ret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            }

        }
        catch (Exception e)
        {
            string Log = "insert into ol_ProductionLOg(TransType,ChallanNo,Detail,UserName,DTTM,Party) ";
            Log += " values('Sample Order','" + RefNo + "','" + e.Message + "','" + LoginUserName + "',getdate(),'0')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Log);
        }
        return ret.ToString() + "*" + RefNo;

    }


    public class CGActivity
    {
        public string TargetDate { get; set; }
        public string ACT_NM { get; set; }
        public string SrNo { get; set; }
        public string Selected { get; set; }
        public string ActType { get; set; }
        public string Type { get; set; }
        public string USER_NM { get; set; }
        public string O_CompCode { get; set; }
    }
    public class CGTrims
    {
        public string Accessory { get; set; }
        public string Act_Dummy { get; set; }
        public string Type { get; set; }
        public string ColourID { get; set; }
        public string YY { get; set; }
        public string Width { get; set; }
        public string Qty { get; set; }
        public string UOMID { get; set; }
        public string Marker { get; set; }
        public string PreShrink { get; set; }
        public string Remarks { get; set; }
        public string SrNo { get; set; }
        public string Selected { get; set; }
    }
    public class CFabric
    {

        public string Fabric { get; set; }
        public string Quality { get; set; }
        public string ColourID { get; set; }
        public string YY { get; set; }
        public string Width { get; set; }
        public string Qty { get; set; }
        public string UOMID { get; set; }
        public string Marker { get; set; }
        public string PreShrink { get; set; }

        public string Remarks { get; set; }
        public string SrNo { get; set; }
        public string Selected { get; set; }
    }

    #endregion
    #region Bind Edit DropDown Bind
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static BuyerName[] BindSearchBuyer(string SelBuyer, string PType)
    {
        string str = "";
        List<BuyerName> details = new List<BuyerName>();

        if (SelBuyer == "")
        {
            str = "Select EO.BUYER_NAME Id,P.NAME Buyer from EXPORT_ORDER EO Left Join PTY_MT P on EO.BUYER_NAME=P.Id ";

            if (PType == "E")
                str += " WHERE Job_Buyer='E'";
            else
                str += " WHERE Job_Buyer='S'";

            str += " Group by  EO.BUYER_NAME,P.NAME order by P.NAME";
        }
        else
        {
            str = "Select  EO.BUYER_NAME Id,P.NAME Buyer from EXPORT_ORDER EO Left Join PTY_MT P on EO.BUYER_NAME=P.Id ";
            if (PType == "E")
                str += " WHERE Job_Buyer='E'";
            else
                str += " WHERE Job_Buyer='S'";
            str += " and P.name like '" + SelBuyer + "%' Group by  EO.BUYER_NAME,P.NAME order by P.NAME";
        }

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            BuyerName user = new BuyerName();
            user.Id = dtrow["Id"].ToString();
            user.Buyer = dtrow["Buyer"].ToString();
            details.Add(user);
        }

        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Style[] BindSearchStyle(string BuyerID, string SelStyle, string PType)
    {
        DataTable dt = new DataTable();
        List<Style> details = new List<Style>();

        string str = "";

        if (SelStyle == "")
        {
            str = " Select EO.Style Id,S.STYLENO  from EXPORT_ORDER EO Left Join Style S on EO.Style=S.Id ";
            if (PType == "E")
                str += " WHERE Job_Buyer='E'";
            else
                str += " WHERE Job_Buyer='S'";
            str += " and EO.BUYER_NAME='" + BuyerID + "'  Group by  EO.Style,S.STYLENO  order by S.STYLENO";
        }
        else
        {
            str = " Select EO.Style Id,S.STYLENO  from EXPORT_ORDER EO Left Join Style S on EO.Style=S.Id ";

            if (PType == "E")
                str += " WHERE Job_Buyer='E'";
            else
                str += " WHERE Job_Buyer='S'";

            str += " and EO.BUYER_NAME='" + BuyerID + "' and S.STYLENO like '" + SelStyle + "%'  Group by  EO.Style,S.STYLENO  order by S.STYLENO";
        }
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            Style StyleDetail = new Style();
            StyleDetail.Id = dtrow["Id"].ToString();
            StyleDetail.StyleNo = dtrow["StyleNo"].ToString();
            details.Add(StyleDetail);
        }


        return details.ToArray();
    }


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CRefNo[] BindSearchKey_Numbers(string Compcode, string SelBuyer, string SelStyle, string Colour, string SamlingType, string SelKeyNos, string PType)
    {

        DataTable dt = new DataTable();
        List<CRefNo> details = new List<CRefNo>();

        string str = "";

        if (SelKeyNos == "")
            str = "Select top 100 EO.Key_Number from EXPORT_ORDER EO";
        else
            str = "Select  EO.Key_Number from EXPORT_ORDER EO";

        str += " where EO.CompCode='" + Compcode + "' ";
        if (PType == "E")
            str += " and Eo.Job_Buyer='E'";
        else
            str += " and Eo.Job_Buyer='S'";

        str += " and('" + SelBuyer + "'='0' or '" + SelBuyer + "'='' or EO.BUYER_NAME='" + SelBuyer + "')";
        str += " and ('" + SelStyle + "'='0' or '" + SelStyle + "'='' or EO.Style='" + SelStyle + "' )";
        str += " and ('" + SamlingType + "' ='' or EO.Sampling_Type ='" + SamlingType + "')";
        str += " and ('" + Colour + "'='0' or '" + Colour + "'='' or KEY_NUMBER in (Select distinct  KEY_NUMBER from Export_Order_Detail where COLOUR='" + Colour + "'))";
        str += " and EO.Key_Number like '%" + SelKeyNos + "%'";
        str += " order by Eo.Order_date Desc, EO.Key_Number Desc";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CRefNo RefDetail = new CRefNo();
            RefDetail.Key_Number = dtrow["Key_Number"].ToString();
            details.Add(RefDetail);
        }


        return details.ToArray();
    }

    public class CRefNo
    {
        public string Key_Number { get; set; }
    }
    #endregion
    #region Bind Edit Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindEditOrder(string ChallanNo, string LoginCompCode, string Style, string PType)
    {

        DataTable dt = new DataTable();
        string str = "";

        str = "Select EO.Key_Number,convert(varchar(15),EO.Order_Date,106) Order_Date, P.Name Buyer,B.Brand, Case When Isnull(Eo.D_Styleno,'') = '' Then S.StyleNo Else Eo.D_Styleno End  StyleNo,F.Fabric, C.Name Colour,";
        str += " EO.Total_Quantity ";
        str += " from Export_order EO";
        str += " Left Join Pty_mt P on EO.Buyer_Name=P.id";
        str += " Left Join Style S on EO.Style=S.id";
        str += " Left Join Brand B on EO.Brand=B.id";
        str += " Left Join (Select  Fabric,Colour,Key_Number,CompCode from Export_order_detail) EOD on EO.Key_Number=EOD.Key_Number and";
        str += " EO.CompCode=EOD.CompCode";
        str += " left join Fabric F on isnull(EOD.Fabric,0)=F.id";
        str += " left join Colour C on isnull(EOD.colour,0)=C.id";
        str += " where   EO.Compcode='" + LoginCompCode + "'";

        if (PType == "E")
            str += " And Eo.Job_Buyer='E'";
        else
            str += " And Eo.Job_Buyer='S'";

        if (ChallanNo != "" && ChallanNo != "0")
            str += " and EO.key_number = '" + ChallanNo + "'";
        if (Style != "" && Style != "0")
            str += " and EO.Style = " + Style;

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
    #region Bind Editable Fields
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CEditOrder[] BindEditableFields(string KeyNumber, string Compcode)
    {

        DataTable dt = new DataTable();
        List<CEditOrder> details = new List<CEditOrder>();
        string str = "";

        str = "OL_SPBindEditSampleOrder '" + KeyNumber + "','" + Compcode + "',0";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CEditOrder EditDetail = new CEditOrder();
            EditDetail.Key_Number = dtrow["Key_Number"].ToString();
            EditDetail.Order_Date = dtrow["Order_Date"].ToString();
            EditDetail.BuyerId = dtrow["BuyerId"].ToString();
            EditDetail.Buyer = dtrow["Buyer"].ToString();
            EditDetail.BrandId = dtrow["BrandId"].ToString();
            EditDetail.Brand = dtrow["Brand"].ToString();
            EditDetail.StyleId = dtrow["StyleId"].ToString();
            EditDetail.StyleNo = dtrow["StyleNo"].ToString();
            EditDetail.FabricId = dtrow["FabricId"].ToString();
            EditDetail.Fabric = dtrow["Fabric"].ToString();
            EditDetail.long_description = dtrow["long_description"].ToString();
            EditDetail.Total_Quantity = dtrow["Total_Quantity"].ToString();
            EditDetail.SIZE_TYPE = dtrow["SIZE_TYPE"].ToString();
            EditDetail.SizeName = dtrow["SizeName"].ToString();
            EditDetail.S1 = dtrow["S1"].ToString();
            EditDetail.S2 = dtrow["S2"].ToString();
            EditDetail.S3 = dtrow["S3"].ToString();
            EditDetail.S4 = dtrow["S4"].ToString();
            EditDetail.S5 = dtrow["S5"].ToString();
            EditDetail.S6 = dtrow["S6"].ToString();
            EditDetail.S7 = dtrow["S7"].ToString();
            EditDetail.S8 = dtrow["S8"].ToString();
            EditDetail.S9 = dtrow["S9"].ToString();
            EditDetail.S10 = dtrow["S10"].ToString();
            EditDetail.S11 = dtrow["S11"].ToString();
            EditDetail.S12 = dtrow["S12"].ToString();
            EditDetail.S13 = dtrow["S13"].ToString();
            EditDetail.S14 = dtrow["S14"].ToString();
            EditDetail.S15 = dtrow["S15"].ToString();
            EditDetail.Pattern_Master = dtrow["Pattern_Master"].ToString();
            EditDetail.PatternmasterName = dtrow["PatternmasterName"].ToString();
            EditDetail.LstUpDatedDate = dtrow["LstUpDatedDate"].ToString();
            EditDetail.GarmentType = dtrow["GarmentType"].ToString();
            EditDetail.NoOfDays = dtrow["NoOfDays"].ToString();
            EditDetail.FOC_Chargeable = dtrow["FOC_Chargeable"].ToString();
            EditDetail.FIRST_DELIVERY_DATE = dtrow["FIRST_DELIVERY_DATE"].ToString();
            EditDetail.MERCHANDISER = dtrow["MERCHANDISER"].ToString();
            EditDetail.MerchantName = dtrow["MerchantName"].ToString();
            EditDetail.Sample_TNA = dtrow["Sample_TNA"].ToString();
            EditDetail.Sampling_Type = dtrow["Sampling_Type"].ToString();
            EditDetail.REDO = dtrow["REDO"].ToString();
            EditDetail.ColourId = dtrow["ColourId"].ToString();
            EditDetail.Colour = dtrow["Colour"].ToString();
            EditDetail.Remark = dtrow["Remark"].ToString();
            EditDetail.SEGMENTS = dtrow["SEGMENTS"].ToString();

            EditDetail.sPriority = dtrow["sPriority"].ToString();
            EditDetail.sPattRecvDate = dtrow["sPattRecvDate"].ToString();
            EditDetail.sPatternStage = dtrow["sPatternStage"].ToString();
            EditDetail.sGSSDate = dtrow["sGSSDate"].ToString();
            EditDetail.sLastCounter = dtrow["sLastCounter"].ToString();
            EditDetail.sWashing = dtrow["sWashing"].ToString();
            EditDetail.sFabricRemarks = dtrow["sFabricRemarks"].ToString();
            EditDetail.sTrimRemarks = dtrow["sTrimRemarks"].ToString();
            EditDetail.D_Styleno = dtrow["D_Styleno"].ToString();
            EditDetail.SO_Key_number = dtrow["SO_Key_number"].ToString();
            EditDetail.DocumentName = dtrow["DocumentName"].ToString();

            details.Add(EditDetail);
        }


        return details.ToArray();
    }
    public class CEditOrder
    {
        public string Key_Number { get; set; }
        public string Order_Date { get; set; }
        public string BuyerId { get; set; }
        public string Buyer { get; set; }
        public string BrandId { get; set; }
        public string Brand { get; set; }
        public string StyleId { get; set; }
        public string StyleNo { get; set; }
        public string FabricId { get; set; }
        public string Fabric { get; set; }
        public string long_description { get; set; }
        public string Total_Quantity { get; set; }
        public string SIZE_TYPE { get; set; }
        public string SizeName { get; set; }
        public string S1 { get; set; }
        public string S2 { get; set; }
        public string S3 { get; set; }
        public string S4 { get; set; }
        public string S5 { get; set; }
        public string S6 { get; set; }
        public string S7 { get; set; }
        public string S8 { get; set; }
        public string S9 { get; set; }
        public string S10 { get; set; }
        public string S11 { get; set; }
        public string S12 { get; set; }
        public string S13 { get; set; }
        public string S14 { get; set; }
        public string S15 { get; set; }
        public string Pattern_Master { get; set; }
        public string PatternmasterName { get; set; }
        public string LstUpDatedDate { get; set; }
        public string NoOfDays { get; set; }
        public string FOC_Chargeable { get; set; }
        public string FIRST_DELIVERY_DATE { get; set; }
        public string MERCHANDISER { get; set; }
        public string MerchantName { get; set; }
        public string REDO { get; set; }
        public string Sample_TNA { get; set; }
        public string Sampling_Type { get; set; }
        public string ColourId { get; set; }
        public string Colour { get; set; }
        public string Remark { get; set; }
        public string GarmentType { get; set; }
        public string SEGMENTS { get; set; }
        public string sPriority { get; set; }
        public string sPattRecvDate { get; set; }
        public string sPatternStage { get; set; }
        public string sGSSDate { get; set; }
        public string sLastCounter { get; set; }
        public string sWashing { get; set; }
        public string sFabricRemarks { get; set; }
        public string sTrimRemarks { get; set; }
        public string D_Styleno { get; set; }
        public string SO_Key_number { get; set; }
        public string DocumentName { get; set; }
    }


    [WebMethod]
    public static List<Dictionary<string, object>> BindEditActivity(string KeyNumber, string Compcode, string Bind)
    {

        DataTable dt = new DataTable();
        string str = "";
        str = "OL_SPBindEditSampleOrder '" + KeyNumber + "','" + Compcode + "','" + Bind + "'";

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
    #region  Creating a new style
    [WebMethod]
    public static string CreateNewStyle(string Style, string BuyerId)
    {
        string ret = "0";

        if (BuyerId != "0")
        {
            SqlParameter[] paramsToStore = new SqlParameter[2];

            paramsToStore[0] = new SqlParameter("@StyleNo", SqlDbType.VarChar);
            paramsToStore[0].Value = Style.Trim();
            paramsToStore[1] = new SqlParameter("@BuyerID", SqlDbType.VarChar);
            paramsToStore[1].Value = BuyerId;

            ret = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_Ol_InsertStyle", paramsToStore).ToString();
        }
        return ret;
    }
    #endregion

}