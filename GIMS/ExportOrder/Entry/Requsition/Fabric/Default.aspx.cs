using GIMS.Models;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Security.Principal;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class ExportOrder_Entry_Requsition_Accessory_Default : System.Web.UI.Page
{
    #region Load Event
    GGWebService ggService = new GGWebService();

    protected void Page_Load(object sender, EventArgs e)
    {


        string LoginCompCode = "", LoginCompname = "", LoginUserName = "", Company = "", Factory = "", SoftUserName = "", CompanyUnit = ""
            , PurchaseType = "2", compname = "", UserId = "0", MatType = "F";
        if (Session["CookieConnection"] != null)
        {
            LoginCompCode = Session["CookieConnection"].ToString();
            //  LoginCompname = System.Net.Dns.GetHostName() + "-" + Request.UserHostAddress;
            LoginCompname = System.Environment.MachineName + "-" + HttpContext.Current.Request.UserHostAddress;

            Company = Session["CompanyID"].ToString();
            Factory = Session["PrmisesID"].ToString();
            SoftUserName = Session["LoginName"].ToString();

            //  string[] UserNM = System.Security.Principal.WindowsIdentity.GetCurrent().Name.Split('\\');
            LoginUserName = SoftUserName;// UserNM[1];

            compname = Session["CompanyName"].ToString();
            CompanyUnit = Session["CompanyUnit"].ToString();
            UserId = Session["UID"].ToString();

            if (Request.QueryString["PurchaseType"] != null)
                PurchaseType = Request.QueryString["PurchaseType"].ToString();

            if (Request.QueryString["MatType"] != null)
                MatType = Request.QueryString["MatType"].ToString();
        }

        DataTable dtt = new DataTable();
        string PrintRight = "0";
        string SaveRight = "0";

        dtt = ggService.GetPermissions("REQUISITION", SoftUserName);
        DataView DVreq = new DataView();
        DataView DVreqSave = new DataView();

        DVreq = dtt.DefaultView;
        DVreqSave = dtt.DefaultView;
        if (MatType == "F")
        {
            DVreq.RowFilter = "PermissionName = 'FABRICPRINT' ";
            if (DVreq.Count > 0)
            {
                PrintRight = "1";
            }
            DVreqSave.RowFilter = "PermissionName = 'FABRICSAVEPRINT' ";
            if (DVreqSave.Count > 0)
            {
                SaveRight = "1";
            }
        }
        else
        {
            DVreq.RowFilter = "PermissionName = 'ACCESSORYPRINT' ";
            if (DVreq.Count > 0)
            {
                PrintRight = "1";
            }

            DVreqSave.RowFilter = "PermissionName = 'ACCESSORYSAVEPRINT' ";

            if (DVreqSave.Count > 0)
            {
                SaveRight = "1";
            }
        }

        string ActualDate = RetActualDate(DateTime.Now.ToString("dd-MMM-yyyy"));

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + LoginCompCode + "','" + LoginCompname + "','" + LoginUserName + "','" + Company + "' ,'" + Factory + "','" + SoftUserName + "' ,'" + PurchaseType + "' ,'" + UserId + "','" + MatType + "','" + compname + "' ,'" + CompanyUnit + "'  ,'" + PrintRight + "','" + SaveRight + "','" + ActualDate + "'  );", true);


        //  CreateStockMail("GG239", "sfsdg", "sdfdgfd", "PI18-65178", "22-Sep-2018", "Developer", "");

        // CreateLockingFabricBody("GG239", CompanyUnit, "Richa & COmpany", "PL19-67358", "17-Dec-2019", SoftUserName, "");

    }
    public string GetCurrentUserWindowsLogin()
    {
        System.Security.Principal.WindowsIdentity user = System.Security.Principal.WindowsIdentity.GetCurrent();
        return System.Security.Principal.WindowsIdentity.GetCurrent().User.ToString();
    }
    #endregion
    #region Generate Challan No
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GenerateReqNo(string CompCode, string PurchaseType, string process, string MatType, string Req_date)
    {
        string str = String.Empty;
        string NewReqNO = String.Empty;
        str = "Select dbo.OL_Fun_GenerateReQNo('" + CompCode + "','" + PurchaseType + "','" + process + "','" + MatType + "','" + Req_date + "')";
        NewReqNO = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
        return NewReqNO;
    }
    #endregion
    #region All DropDown Bind
    #region Bind:Buyer
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindBuyer(string Filtertext, string Compcode, string MatType)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            string strbind = "sp_PopulateBuyer_Req '" + Filtertext + "','" + MatType + "'  ,'" + Compcode + "'";
            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon user = new CCommon();
                    user.DataId = dtrow["Id"].ToString();
                    user.DataValue = dtrow["Buyer"].ToString();
                    details.Add(user);
                }
            }
        }
        return details.ToArray();
    }

    #endregion
    #region Bind:Style
    [WebMethod]
    //  [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindStyle(string Filtertext, string BuyerId, string MatType, string Compcode)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            string strbind = "sp_PopulateStyleNo_Req '" + BuyerId + "','" + Filtertext + "','" + MatType + "','" + Compcode + "'  ";
            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon Style = new CCommon();
                    Style.DataId = dtrow["Id"].ToString();
                    Style.DataValue = dtrow["StyleNo"].ToString();
                    details.Add(Style);
                }
            }
        }
        return details.ToArray();
    }
    #endregion
    #region Bind:Key  Number
    [WebMethod]
    // [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindKeyNumber(string Filtertext, string BuyerId, string StyleIds, string MatType, string Compcode)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            string strbind = "sp_PopulateKeyNumber_Req '" + BuyerId + "','" + StyleIds + "','" + MatType + "','" + Filtertext + "','" + Compcode + "'  ";
            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon Style = new CCommon();
                    Style.DataId = dtrow["Key_Number"].ToString();
                    Style.DataValue = dtrow["Key_Number"].ToString();
                    details.Add(Style);
                }
            }
        }
        return details.ToArray();
    }
    #endregion
    #region Bind:Process
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindProcess(string Filtertext, string BuyerId, string StyleIds, string Key_Numbers, string MatType, string Compcode,
        string PurchaseType, string FabricType)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            string strbind = "sp_PopulateProcess_Req '" + BuyerId + "','" + StyleIds + "','" + Key_Numbers + "','" + MatType + "','" + Filtertext + "'";
            strbind += ",'" + Compcode + "','" + PurchaseType + "' ,'" + FabricType + "'  ";

            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon Style = new CCommon();
                    Style.DataId = dtrow["DataId"].ToString();
                    Style.DataValue = dtrow["DataValue"].ToString();
                    details.Add(Style);
                }
            }
        }
        return details.ToArray();
    }
    #endregion
    #region Bind:Edp  Number
    [WebMethod]
    //  [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindEDPNumber(string Filtertext, string BuyerId, string StyleIds, string Key_Numbers, string MatType, string Compcode)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            string strbind = "sp_PopulateEDPNumber_Req '" + BuyerId + "','" + StyleIds + "','" + Key_Numbers + "','" + MatType + "','" + Filtertext + "','" + Compcode + "'  ";
            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon Style = new CCommon();
                    Style.DataId = dtrow["EDP_Number"].ToString();
                    Style.DataValue = dtrow["EDP_Number"].ToString();
                    details.Add(Style);
                }
            }
        }
        return details.ToArray();
    }
    #endregion
    #region Bind:Item
    [WebMethod]
    //  [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindItem(string Filtertext, string BuyerId, string StyleIds, string Key_Numbers, string Edp_Numbers, string MatType, string Compcode, string Type
        , string FabricType, string PurchaseType
        )
    {


        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            string strbind = "sp_PopulateFabric_Req '" + BuyerId + "','" + StyleIds + "','" + Key_Numbers + "','" + Edp_Numbers + "','" + MatType + "'";
            strbind += " ,'" + Compcode + "','" + FabricType + "','" + PurchaseType + "','" + Type + "'  ";

            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon Style = new CCommon();
                    Style.DataId = dtrow["DataId"].ToString();
                    Style.DataValue = dtrow["DataValue"].ToString();
                    details.Add(Style);
                }
            }
        }
        return details.ToArray();
    }
    #endregion
    #region Bind:Print
    [WebMethod]
    //   [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindPrint(string Filtertext, string BuyerId, string StyleIds, string Key_Numbers, string Edp_Numbers, string FabricS, string MatType
        , string Compcode, string Type, string FabricType, string PurchaseType)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            string strbind = "sp_PopulatePrint_Req '" + BuyerId + "','" + StyleIds + "','" + Key_Numbers + "','" + Edp_Numbers + "','" + FabricS + "'";
            strbind += "  ,'" + MatType + "','" + Compcode + "','" + FabricType + "','" + PurchaseType + "','" + Type + "'  ";

            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon Style = new CCommon();
                    Style.DataId = dtrow["DataId"].ToString();
                    Style.DataValue = dtrow["DataValue"].ToString();
                    details.Add(Style);
                }
            }
        }
        return details.ToArray();
    }
    #endregion
    #region Bind:Colour
    [WebMethod]
    //  [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindColour(string Filtertext, string BuyerId, string StyleIds, string Key_Numbers, string Edp_Numbers, string FabricS, string MatType
        , string Compcode, string Type, string FabricType, string PurchaseType)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            string strbind = "sp_PopulateColor_Req '" + BuyerId + "','" + StyleIds + "','" + Key_Numbers + "','" + Edp_Numbers + "','" + FabricS + "','" + MatType + "'";
            strbind += " ,'" + Compcode + "','" + FabricType + "','" + PurchaseType + "','" + Type + "'  ";

            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon Style = new CCommon();
                    Style.DataId = dtrow["ID"].ToString();
                    Style.DataValue = dtrow["Color"].ToString();
                    details.Add(Style);
                }
            }
        }
        return details.ToArray();
    }
    #endregion
    #region Bind:Quality
    [WebMethod]
    // [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindQuality(string Filtertext, string BuyerId, string StyleIds, string Key_Numbers, string Edp_Numbers, string Fabrics, string MatType, string Compcode, string FabricType, string PurchaseType)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            string strbind = "sp_PopulateQuality_Req '" + BuyerId + "','" + StyleIds + "','" + Key_Numbers + "','" + Edp_Numbers + "'";
            strbind += " ,'" + Fabrics + "','" + MatType + "','" + Compcode + "','" + FabricType + "','" + PurchaseType + "'  ";

            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon Style = new CCommon();
                    Style.DataId = dtrow["DataId"].ToString();
                    Style.DataValue = dtrow["DataValue"].ToString();
                    details.Add(Style);
                }
            }
        }
        return details.ToArray();
    }
    #endregion
    #region Bind:PO From
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindPOFrom(string Compcode)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            string strbind = "BindPOFRom '" + Compcode + "'";
            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon Style = new CCommon();
                    Style.DataId = dtrow["CompCode"].ToString();
                    Style.DataValue = dtrow["Premises"].ToString();
                    Style.Title = dtrow["Coordinator"].ToString();
                    details.Add(Style);
                }
            }
        }
        return details.ToArray();
    }
    #endregion
    #region Bind:PO Coordinator
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindPOCoordinator(string MatType, string Compcode, string PurchaseType, string PoCoordiantor, string POFrom)
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string newCompcode = POFrom;

            if (POFrom == "0")
            {
                newCompcode = Compcode;
            }

            string strbind = "";
            if (MatType == "F")
            {
                if (PoCoordiantor != "0")
                {
                    strbind = " if exists(select * from Ol_PO_CoordinatorMaster where MatType='F' and Compcode='" + newCompcode + "' ";
                    strbind += " and PurchaseType=" + PurchaseType + "  ) Select * from ( ";
                    strbind += " select U.id DataId,U.User_Display_Name DataValue from Ol_PO_CoordinatorMaster  PO ";
                    strbind += " left Join USER_RIGHT U on  U.id=PO.UserID  where MatType='F' and Compcode='" + newCompcode + "' and PurchaseType=" + PurchaseType + "  ";
                    strbind += " union ";
                    strbind += " SELECT Id DataId,User_Display_Name DataValue FROM USER_RIGHT WHERE PO_Fab_COORDINATOR = 'TRUE'   ";
                    strbind += " And Isnull(User_Display_Name,'') <> ''  ";
                    strbind += " ) P order by 2 else";
                    strbind += " SELECT Id DataId,User_Display_Name DataValue FROM USER_RIGHT WHERE PO_Fab_COORDINATOR = 'TRUE' ";
                    strbind += "  And Isnull(User_Display_Name,'') <> '' ORDER BY User_Display_Name ";

                }
                else
                {
                    strbind = " if exists(select * from Ol_PO_CoordinatorMaster where MatType='F' and Compcode='" + newCompcode + "' and PurchaseType=" + PurchaseType + "   )";
                    strbind += " select U.id DataId,U.User_Display_Name DataValue from Ol_PO_CoordinatorMaster  PO left Join USER_RIGHT U on  U.id=PO.UserID ";
                    strbind += " where MatType='F' and Compcode='" + newCompcode + "' and PurchaseType=" + PurchaseType + "    else";
                    strbind += " SELECT Id DataId,User_Display_Name DataValue FROM USER_RIGHT WHERE PO_Fab_COORDINATOR = 'TRUE' ";
                    strbind += "  And Isnull(User_Display_Name,'') <> '' ORDER BY User_Display_Name ";
                }
            }
            else if (MatType == "A")
            {

                if (PoCoordiantor != "0")
                {
                    strbind = " if exists(select * from Ol_PO_CoordinatorMaster where MatType='A' and Compcode='" + newCompcode + "' and PurchaseType=" + PurchaseType + "   )";
                    strbind += "  Select * from ( ";
                    strbind += " select U.id DataId,U.User_Display_Name DataValue from Ol_PO_CoordinatorMaster  PO ";
                    strbind += " left Join USER_RIGHT U on  U.id=PO.UserID  where MatType='A' and Compcode='" + newCompcode + "' and PurchaseType=" + PurchaseType + "    ";
                    strbind += " union ";
                    strbind += " SELECT Id DataId,User_Display_Name DataValue FROM USER_RIGHT WHERE PO_Acc_COORDINATOR = 'TRUE'   ";
                    strbind += " And Isnull(User_Display_Name,'') <> ''  ";
                    strbind += " ) P order by 2 else";
                    strbind += " SELECT Id DataId,User_Display_Name DataValue FROM USER_RIGHT WHERE PO_Acc_COORDINATOR = 'TRUE' ";
                    strbind += "  And Isnull(User_Display_Name,'') <> '' ORDER BY User_Display_Name ";

                }
                else
                {
                    strbind = " if exists(select * from Ol_PO_CoordinatorMaster where MatType='A' and Compcode='" + Compcode + "' and PurchaseType=" + PurchaseType + "   )";
                    strbind += " select U.id DataId,U.User_Display_Name DataValue from Ol_PO_CoordinatorMaster  PO left Join USER_RIGHT U on  U.id=PO.UserID ";
                    strbind += " where MatType='A' and Compcode='" + Compcode + "' and PurchaseType=" + PurchaseType + "   else";
                    strbind += " SELECT Id DataId,User_Display_Name DataValue FROM USER_RIGHT WHERE PO_Acc_COORDINATOR = 'TRUE' ";
                    strbind += "  And Isnull(User_Display_Name,'') <> '' ORDER BY User_Display_Name ";
                }

            }
            else if (MatType == "X")//Authorized by
                strbind = "SELECT Id DataId,User_Display_Name  DataValue FROM USER_RIGHT WHERE   Isnull(User_Display_Name,'') <> '' ORDER BY User_Display_Name";



            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon Style = new CCommon();
                    Style.DataId = dtrow["DataId"].ToString();
                    Style.DataValue = dtrow["DataValue"].ToString();
                    details.Add(Style);
                }
            }
        }
        return details.ToArray();
    }
    #endregion
    #region Bind:Supplier
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindSupplier(string MatType)
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strbind = "";

            if (MatType == "F")
            {
                strbind = " Select Distinct M.ID DataId, M.Name DataValue From Pty_Mt M Left Join Pty_Mt_type    S On M.ID = S.PTY_MTID ";
                strbind += " WHERE M.[TYPE]<>'NOT IN USE' and PImport=1 and (M.TYPE = 'Fabric Supplier' Or S.TYPE = 'Fabric Supplier' ) and M.PImport=1 Order By M.Name ";

                //   strbind = "Select Id DataId,NAME DataValue from PTY_MT  where [TYPE]<>'NOT IN USE' and [TYPE]='Fabric Supplier' and PImport=1 Order By NAME";
            }

            else if (MatType == "A")
            {
                strbind = " Select Distinct M.ID DataId, M.Name DataValue  From Pty_Mt M Left Join Pty_Mt_type   S On M.ID = S.PTY_MTID Left Join Jobberpro J On M.ID = J.ptyname ";
                strbind += " WHERE M.[TYPE]<>'NOT IN USE' and PImport=1 and (M.TYPE = 'Accessory Supplier' Or S.TYPE = 'Accessory Supplier') and M.PImport=1 Order By M.Name";

                //strbind = "Select Id DataId,NAME DataValue from PTY_MT  where [TYPE]<>'NOT IN USE' and [TYPE]='Accessory Supplier' and PImport=1  Order By NAME";
            }

            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon Style = new CCommon();
                    Style.DataId = dtrow["DataId"].ToString();
                    Style.DataValue = dtrow["DataValue"].ToString();
                    details.Add(Style);
                }
            }
        }
        return details.ToArray();
    }
    #endregion
    #region Bind:Master PO#
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindMasterPO(string StyleIds, string Key_Numbers, string Edp_numbers, string FabricIds, string PrintIds, string ColourIds, string QualityIds, string MatType, string Compcode, int Mode)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();
        string strbind = "";
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {


            strbind = "Select  Isnull(Eod.PoNumber,'') As PONUMBER,convert(varchar(15),max(PO_Date),106) PO_Date ";
            strbind += "  From vwBoBreakUp    EOD ";
            strbind += " Where Eod.Key_number in(select item from dbo.split('" + Key_Numbers + "',',')) and ISNULL(PONUMBER,'')<>''";
            strbind += "  And Isnull(Eod.PoNumber,'') <> '' ";
            if (Mode == 0)
            {
                strbind += "  And Isnull(STATUS,'') <> 'Cancelled' ";
            }
            strbind += "   Group by Isnull(Eod.PoNumber,'') ";
            strbind += " Order by 1";


            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon Style = new CCommon();
                    Style.DataId = dtrow["PONUMBER"].ToString();
                    Style.DataValue = dtrow["PO_Date"].ToString();

                    details.Add(Style);
                }
            }
        }
        return details.ToArray();
    }
    #endregion
    #region Bind:Libality Merchant
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] Bind_LibMerchant(string ReqNo, string MatType, string Compcode)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            //string strbind = "";

            //strbind = "Select prodMerchandiser, Merchandiser";
            //strbind += " into #EXPORT_ORDER ";
            //strbind += " from EXPORT_ORDER EO";
            //strbind += "  where Key_Number in( Select Distinct Key_Number from req_Acc Where Req_no='" + ReqNo + "' and Compcode='" + Compcode + "')";

            string strbind = "";
            if (MatType == "A")
            {
                strbind = "Select prodMerchandiser, Merchandiser";
                strbind += " into #EXPORT_ORDER ";
                strbind += " from EXPORT_ORDER EO";
                strbind += "  where Key_Number in( Select Distinct Key_Number from req_Acc Where Req_no='" + ReqNo + "' and Compcode='" + Compcode + "')";
            }
            else
            {
                strbind = "Select prodMerchandiser, Merchandiser";
                strbind += " into #EXPORT_ORDER ";
                strbind += " from EXPORT_ORDER EO";
                strbind += "  where Key_Number in( Select Distinct Key_Number from req_Fab Where Req_no='" + ReqNo + "' and Compcode='" + Compcode + "')";
            }

            strbind += " select distinct indicatorvalue DataId,U.[User] DataValue";
            strbind += " from #EXPORT_ORDER	";
            strbind += " unpivot";
            strbind += " (";
            strbind += " indicatorvalue";
            strbind += " for indicatorname in (prodMerchandiser,Merchandiser)";
            strbind += " ) unpiv";
            strbind += " Left Join User_Right U On 	unpiv.indicatorvalue=U.iD";



            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon user = new CCommon();
                    user.DataId = dtrow["DataId"].ToString();
                    user.DataValue = dtrow["DataValue"].ToString();
                    details.Add(user);
                }
            }
        }
        return details.ToArray();
    }

    #endregion
    public class CCommon
    {

        public string DataId { get; set; }
        public string DataValue { get; set; }
        public string Title { get; set; }
    }
    #endregion
    #region Bind:Requision Grid

    [WebMethod]
    public static List<Dictionary<string, object>> BindGrid(string purchaseType, string Buyer, string StyleIds, string Key_Numbers
        , string Edp_numbers, string FabricIds, string PrintIds, string ColourIds, string QualityIds, string MatType, string Compcode, string Bind
        , string AllProcess, string FabricType, string ReqStatus)
    {
        DataTable dt = new DataTable();

        string str = "";

        str = "OL_SPBindReqBalData '" + purchaseType + "','" + Compcode + "','" + Key_Numbers.Trim() + "','" + StyleIds.Trim() + "'";
        str += " ,'" + Edp_numbers + "' ,'" + FabricIds + "','" + PrintIds + "','" + ColourIds + "','" + QualityIds + "','" + MatType + "','" + Bind + "','" + AllProcess + "'";
        str += " ,'" + FabricType + "','" + ReqStatus + "' ";

        //str = "OL_SPBindReqBalData_EDPWISe '" + purchaseType + "','" + Compcode + "','" + Key_Numbers.Trim() + "','" + StyleIds.Trim() + "'";
        //str += " ,'" + Edp_numbers + "' ,'" + FabricIds + "','" + PrintIds + "','" + ColourIds + "','" + QualityIds + "','" + MatType + "','" + Bind + "','" + AllProcess + "'";
        //str += " ,'" + FabricType + "','" + ReqStatus + "' ";

        int CheckFabric_Content = 0;
        string CurrItem = "";
        string CheckItem = "";
        int j = 0;
        float TotalRequired = 0;
        float TotalAlready = 0;
        float TotalBalQty = 0;
        int Arrindex = 0;


        string MainRoundFactor = "";
        string GroupUniqueId = "";
        string STYLENO = "";
        string Item = "";
        int DECIMALS = 0;
        string Fabric_Content = "";
        string purchase_type = "";
        string PORaised = "";


        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in dt.Rows)
        {
            if (Bind == "1")
            {
                MainRoundFactor = dr["Round_Factor"].ToString();
                GroupUniqueId = dr["GroupUniqueId"].ToString();
                STYLENO = dr["STYLENO"].ToString();
                Item = dr["Item"].ToString();
                DECIMALS = int.Parse(dr["DECIMALS"].ToString());
                Fabric_Content = "N";// dr["Fabric_Content"].ToString();
                purchase_type = dr["purchase_type"].ToString();
                PORaised = dr["PORaised"].ToString();

                string NewUniqueName = STYLENO + Item;

                if (Fabric_Content == "Y")
                {
                    CheckFabric_Content = 1;
                }
                else if (CheckFabric_Content != 1)
                {
                    CheckFabric_Content = 0;
                }
                CurrItem = NewUniqueName;


                if (j != 0 && CheckItem != CurrItem)
                {
                    row = new Dictionary<string, object>();
                    foreach (DataColumn col in dt.Columns)
                    {
                        if (col.ColumnName == "cutting_avg")
                            row.Add(col.ColumnName, "<b>Total</b>");
                        else if (col.ColumnName == "GroupUniqueId")
                            row.Add(col.ColumnName, "Group$" + CheckItem);
                        else if (col.ColumnName == "Require_Qty")
                            row.Add(col.ColumnName, Math.Round(TotalRequired, DECIMALS));
                        else if (col.ColumnName == "Alreadymade")
                            row.Add(col.ColumnName, Math.Round(TotalAlready, DECIMALS));
                        else if (col.ColumnName == "BalQty")
                            row.Add(col.ColumnName, Math.Round(TotalBalQty, DECIMALS));
                        else if (col.ColumnName == "BalQtyWithExtra")
                            row.Add(col.ColumnName, Math.Round(TotalBalQty, DECIMALS));

                        else if (col.ColumnName == "Round_Factor")
                            row.Add(col.ColumnName, MainRoundFactor);
                        else if (col.ColumnName == "PORaised")
                            row.Add(col.ColumnName, PORaised);
                        else if (col.ColumnName == "Require_QtyWithExtra")
                            row.Add(col.ColumnName, Math.Round(TotalRequired, DECIMALS));
                        else if (col.ColumnName == "DECIMALS")
                            row.Add(col.ColumnName, DECIMALS);
                        else if (col.DataType == typeof(string))
                            row.Add(col.ColumnName, "");
                        else if (col.DataType == typeof(int))
                            row.Add(col.ColumnName, 0);

                    }
                    rows.Add(row);

                    TotalAlready = 0;
                    TotalBalQty = 0;
                    TotalRequired = 0;
                    Arrindex += 1;
                }
            }

            CheckItem = CurrItem;

            TotalRequired += float.Parse(dr["Require_Qty"].ToString());
            TotalAlready += float.Parse(dr["Alreadymade"].ToString());
            TotalBalQty += float.Parse(dr["BalQty"].ToString());

            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                row.Add(col.ColumnName, dr[col]);
            }
            rows.Add(row);
            Arrindex += 1;
            j += 1;
        }
        if (Bind == "1" && Arrindex > 0)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                if (col.ColumnName == "cutting_avg")
                    row.Add(col.ColumnName, "<b>Total</b>");
                else if (col.ColumnName == "GroupUniqueId")
                    row.Add(col.ColumnName, "Group$" + CheckItem);
                else if (col.ColumnName == "Require_Qty")
                    row.Add(col.ColumnName, Math.Round(TotalRequired, DECIMALS));
                else if (col.ColumnName == "Alreadymade")
                    row.Add(col.ColumnName, Math.Round(TotalAlready, DECIMALS));
                else if (col.ColumnName == "BalQty")
                    row.Add(col.ColumnName, Math.Round(TotalBalQty, DECIMALS));
                else if (col.ColumnName == "BalQtyWithExtra")
                    row.Add(col.ColumnName, Math.Round(TotalBalQty, DECIMALS));
                else if (col.ColumnName == "Round_Factor")
                    row.Add(col.ColumnName, MainRoundFactor);
                else if (col.ColumnName == "PORaised")
                    row.Add(col.ColumnName, PORaised);
                else if (col.ColumnName == "Require_QtyWithExtra")
                    row.Add(col.ColumnName, Math.Round(TotalRequired, DECIMALS));
                else if (col.ColumnName == "DECIMALS")
                    row.Add(col.ColumnName, DECIMALS);
                else if (col.DataType == typeof(string))
                    row.Add(col.ColumnName, "");
                else if (col.DataType == typeof(int))
                    row.Add(col.ColumnName, 0);
            }
            rows.Add(row);
        }

        if (Bind == "1")
        {
            CommanClass o = new CommanClass();
            o.CheckStatusT();
        }

        return rows;
    }
    #endregion
    #region Check Session
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CountSession()
    {

        string retVal = "1";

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

    #region Save Record
    [WebMethod]
    public static string SaveRecord(GridJdata[] GridJdata, GridJdata[] GridDetailJdata, GetFabricContent[] GetFabricContent,
                    string ReqNo, string ReqDate, string CompCode, string CUserName,
                    string SoftUserName, string Factory, string Company, string CompName, string PurchaseType, string POFrom, string DelAt,
                    string POCoordinator, string Remark, string FabricType, string Status, string Mode, string MatType, string ReOrderRemark,
                    string CompanyName, string CompanyUnit, string MstPONO, string MstPODate, string SupplierName, string authorizeBy, bool CheckEdit
                , GetPoTagData[] GetPOTag, string ReqMerge
        )
    {
        General objGen = new General();
        string StrLog = "";
        int ChekBudFound = 0;
        var TranNo = "";
        string StrBud = "Budgeting Not Found of these Items : \n";

        int ret = 0;
        try
        {
            string strDel = "";
            if (ReqMerge == "0")
            {
                if (Mode == "0" && CheckEdit == false)
                {
                    ReqNo = GenerateReqNo(CompCode, PurchaseType, FabricType, MatType, ReqDate);
                    //  var ReqType = ReqNo.Split('-');
                    //   ReqNo = CheckRequisition(ReqNo, ReqType[0], CompCode, ReqDate, MatType);
                }
                else
                {
                    if (MatType == "F")
                        strDel = " Delete from Req_Fab_Detail where Req_no='" + ReqNo + "'";
                    else
                        strDel = " Delete from Req_Acc_Detail where Req_no='" + ReqNo + "'";

                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strDel);
                }
            }

            string str = "";
            string OldExtraQty = "0";

            if (MatType == "F")
                str = "Select isnull(sum(Distinct Isnull([Extra%],0)),0)     From Req_fab  Where Req_No ='" + ReqNo + "' And CompCode ='" + CompCode + "'";
            else
                str = "Select isnull(sum(Distinct Isnull([Extra%],0)),0)     From Req_Acc  Where Req_No ='" + ReqNo + "' And CompCode ='" + CompCode + "'";

            OldExtraQty = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

            if (MatType == "F")
                str = " Select ISNULL(Max(TranNo),0) +1 from req_Fab_Log";
            else
                str = " Select ISNULL(Max(TranNo),0) +1 from req_Acc_Log";
            TranNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

            try
            {
                StrLog = "OL_CreateReq_Log '" + MatType + "','" + ReqNo + "','" + CompCode + "','" + objGen.GetUserIP() + "','" + objGen.GetUser() + "','Before'," + TranNo + "";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrLog).ToString();
            }
            catch { }

            string StrCheckBudgeting = "", BudChk = "", buyerbudCHk = "";
            int cnt = 0;
            foreach (GridJdata row in GridJdata.ToList())
            {

                str = "Select distinct  case when  isnull(Local_Sale,0) = 1 Or isnull(Allow_Budgeting,0) = 1 then 1 else 0 end Local_Sale from EXPORT_ORDER EO inner Join PTY_MT PM on EO.BUYER_NAME = PM.ID where EO.KEY_NUMBER = '" + row.Key_Number + "'";
                buyerbudCHk = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

                str = "Select Count(*) from Tbl_BuyerCheck TB Left Join EXPORT_ORDER EO on TB.Buyer = EO.BUYER_NAME  ";
                str += " where TB.CompCode ='" + CompCode + "' and TB.MatType = 'A' and TB.CheckType = 'Requisition' and TB.Req_BudCheck=1 and EO.KEY_NUMBER ='" + row.Key_Number + "' ";
                BudChk = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
                if (cnt == 0 && BudChk != "0")
                    StrBud = "Budgeting Not Found of these Items : \n";
                cnt++;

                if (MatType == "A")
                {
                    StrCheckBudgeting = "Select isnull(ItemRate,0) ItemRate from Export_Bom_Accessory Where Key_Number='" + row.Key_Number + "'";
                    StrCheckBudgeting += " and (Accessory='" + int.Parse(row.FabricID == "" ? "0" : row.FabricID) + "'";
                    StrCheckBudgeting += "  Or Accessory in ( Select GroupAccessory  from ACCESSORY where ID = '" + int.Parse(row.FabricID == "" ? "0" : row.FabricID) + "') )";
                }
                else
                {
                    StrCheckBudgeting = "Select isnull(ItemRate,0) ItemRate from Export_Bom_Fabric Where Key_Number='" + row.Key_Number + "'";
                    StrCheckBudgeting += " and Fabric='" + int.Parse(row.FabricID == "" ? "0" : row.FabricID) + "'";
                }
                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrCheckBudgeting).Tables[0];
                float ItemRate = 0;
                double CurrQty = Math.Round(float.Parse(row.CurrQty == "" ? "0" : row.CurrQty), row.DECIMALS);
                if (dt.Rows.Count > 0)
                {
                    ItemRate = float.Parse(dt.Rows[0]["ItemRate"].ToString());
                }

                if (ItemRate == 0 && CurrQty > 0)
                {
                    ChekBudFound += 1;

                    string StrBudtemp = "Key Number  -: " + row.Key_Number + "\n";
                    StrBudtemp += "Style#  -:   " + row.STYLENO + " \n";
                    StrBudtemp += "Item  -:   " + row.FABRIC + " \n\n";

                    if (!StrBud.Contains(StrBudtemp))
                    {

                        StrBud += "Key Number  -: " + row.Key_Number + "\n";
                        StrBud += "Style#  -:   " + row.STYLENO + " \n";
                        StrBud += "Item  -:   " + row.FABRIC + " \n\n";
                    }

                }
            }
            if (ChekBudFound >= 1 && BudChk != "0" && buyerbudCHk != "1")
            {
                StrBud += "Please Enter Budget Cost";
                return ReqNo + "$0$" + StrBud;
            }

            //if (MatType == "A" && PurchaseType == "1" && GetPOTag.ToList().Count == 0 && SupplierName != "338")
            //{
            //    StrBud = "Please Select Buyer PO#";
            //    return ReqNo + "$0$" + StrBud;
            //}

            if (MatType == "F" && buyerbudCHk != "1")
            {
                string StrCheckBudgeting_Lock = "", StrMail = "";
                foreach (GridJdata row in GridJdata.ToList())
                {
                    StrCheckBudgeting_Lock = "Select isnull(SMV,0) SMV,isnull(Bud_IE_Target,0) Bud_IE_Target from Export_Order Where Key_Number='" + row.Key_Number + "'";
                    DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrCheckBudgeting_Lock).Tables[0];

                    if (dt.Rows.Count > 0)
                    {
                        if (float.Parse(dt.Rows[0]["SMV"].ToString()) == 0 && float.Parse(dt.Rows[0]["Bud_IE_Target"].ToString()) == 0)
                        {
                            string StrData = "";
                            str = " Select * from Ol_mailFlag where ReportType = 'Req_BudLock' and KeyNumber ='" + row.Key_Number.ToString() + "' and MatType='" + MatType + "' ";
                            DataTable dt_mailFlag = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
                            if (dt_mailFlag.Rows.Count == 0)
                            {
                                str = " Select Min(FIRST_DELIVERY_DATE) from STYLE_SIZE_DELIVERY where STATUS <> 'Cancelled' and KEY_NUMBER ='" + row.Key_Number.ToString() + "' having Min(FIRST_DELIVERY_DATE) > '30-Apr-2020' ";
                                DataTable dt_DlChk = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
                                if (dt_DlChk.Rows.Count > 0)
                                {
                                    StrData = "Sewing target not entered for " + row.STYLENO.ToString() + ", please contact ie team ";

                                    StrMail = " insert into Ol_mailFlag (KeyNumber,DDate,Remark,Active,Compcode,Mail_Flag,ReportType,UserName,MatType)";
                                    StrMail += " values('" + row.Key_Number.ToString() + "',getdate(),'" + StrData + "',1,'" + CompCode + "','N','Req_BudLock','" + SoftUserName + "','" + MatType + "')";
                                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrMail);

                                }
                            }
                        }
                    }
                }
            }

            if (ReqMerge == "0")
            {
                if (Mode == "0" && CheckEdit == false)
                {
                    try
                    {
                        str = " insert into Req_Acc_Fab_M(Req_No,[Type],CompCode) values('" + ReqNo + "','" + (MatType == "A" ? "Accessory" : "Fabric") + "','" + CompCode + "') ";
                        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
                    }
                    catch
                    {
                        ReqNo = GenerateReqNo(CompCode, PurchaseType, FabricType, MatType, ReqDate);

                        str = " insert into Req_Acc_Fab_M(Req_No,[Type],CompCode) values('" + ReqNo + "','" + (MatType == "A" ? "Accessory" : "Fabric") + "','" + CompCode + "') ";
                        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
                    }

                }
            }

            foreach (GridJdata row in GridJdata.ToList())
            {
                //if (MatType == "A")
                //{
                //    StrCheckBudgeting = "Select isnull(ItemRate,0) ItemRate from Export_Bom_Accessory Where Key_Number='" + row.Key_Number + "'";
                //    StrCheckBudgeting += " and Accessory='" + int.Parse(row.FabricID == "" ? "0" : row.FabricID) + "'";
                //}
                //else
                //{
                //    StrCheckBudgeting = "Select isnull(ItemRate,0) ItemRate from Export_Bom_Fabric Where Key_Number='" + row.Key_Number + "'";
                //    StrCheckBudgeting += " and Fabric='" + int.Parse(row.FabricID == "" ? "0" : row.FabricID) + "'";
                //}
                //DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrCheckBudgeting).Tables[0];
                //float ItemRate = 0;
                //double CurrQty = Math.Round(float.Parse(row.CurrQty == "" ? "0" : row.CurrQty), row.DECIMALS);
                //if (dt.Rows.Count > 0)
                //{
                //    ItemRate = float.Parse(dt.Rows[0]["ItemRate"].ToString());
                //}

                //str = "Select Count(*) from Tbl_BuyerCheck TB Left Join EXPORT_ORDER EO on TB.Buyer = EO.BUYER_NAME  ";
                //str += " where TB.CompCode ='" + CompCode + "' and TB.MatType = 'A' and TB.Req_BudCheck=1 and EO.KEY_NUMBER ='" + row.Key_Number + "' ";
                //string BudChk = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

                //if (ItemRate == 0 && CurrQty > 0)
                //{
                //    ChekBudFound += 1;

                //    string StrBudtemp = "Key Number  -: " + row.Key_Number + "\n";
                //    StrBudtemp += "Style#  -:   " + row.STYLENO + " \n";
                //    StrBudtemp += "Item  -:   " + row.FABRIC + " \n\n";

                //    if (!StrBud.Contains(StrBudtemp))
                //    {

                //        StrBud += "Key Number  -: " + row.Key_Number + "\n";
                //        StrBud += "Style#  -:   " + row.STYLENO + " \n";
                //        StrBud += "Item  -:   " + row.FABRIC + " \n\n";
                //    }

                //}



                SqlParameter[] paramsToStore = new SqlParameter[69];
                paramsToStore[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                paramsToStore[0].Value = row.Key_Number;

                paramsToStore[1] = new SqlParameter("@Style", SqlDbType.Int);
                paramsToStore[1].Value = int.Parse(row.STYLE == "" ? "0" : row.STYLE);

                paramsToStore[2] = new SqlParameter("@FabricId", SqlDbType.Int);
                paramsToStore[2].Value = int.Parse(row.FabricID == "" ? "0" : row.FabricID);

                paramsToStore[3] = new SqlParameter("@PrintId", SqlDbType.Int);
                paramsToStore[3].Value = int.Parse(row.PrintID == "" ? "0" : row.PrintID);

                paramsToStore[4] = new SqlParameter("@ColourId", SqlDbType.Int);
                paramsToStore[4].Value = int.Parse(row.ColourId == "" ? "0" : row.ColourId);

                paramsToStore[5] = new SqlParameter("@QualityId", SqlDbType.Int);
                paramsToStore[5].Value = int.Parse(row.QualityId == "" ? "0" : row.QualityId);

                paramsToStore[6] = new SqlParameter("@Process", SqlDbType.VarChar);
                paramsToStore[6].Value = row.Process;

                paramsToStore[7] = new SqlParameter("@UOM", SqlDbType.Int);
                paramsToStore[7].Value = int.Parse(row.UnitId == "" ? "0" : row.UnitId);

                paramsToStore[8] = new SqlParameter("@Require_Qty", SqlDbType.Float);
                paramsToStore[8].Value = Math.Round(float.Parse(row.Require_Qty == "" ? "0" : row.Require_Qty), row.DECIMALS);

                paramsToStore[9] = new SqlParameter("@Alreadymade", SqlDbType.Float);
                paramsToStore[9].Value = float.Parse(row.Alreadymade == "" ? "0" : row.Alreadymade);

                paramsToStore[10] = new SqlParameter("@CurrRequired", SqlDbType.Float);
                paramsToStore[10].Value = Math.Round(float.Parse(row.CurrQty == "" ? "0" : row.CurrQty), row.DECIMALS);

                paramsToStore[11] = new SqlParameter("@Extraper", SqlDbType.Float);
                paramsToStore[11].Value = float.Parse(row.Extraper == "" ? "0" : row.Extraper);

                paramsToStore[12] = new SqlParameter("@Width", SqlDbType.Float);
                paramsToStore[12].Value = int.Parse(row.width == "" ? "0" : row.width);

                paramsToStore[13] = new SqlParameter("@FabricType", SqlDbType.VarChar);
                paramsToStore[13].Value = row.fabric_type;

                paramsToStore[14] = new SqlParameter("@PurchaseType", SqlDbType.VarChar);
                paramsToStore[14].Value = row.purchase_type;

                paramsToStore[15] = new SqlParameter("@Units", SqlDbType.Int);
                paramsToStore[15].Value = int.Parse(row.UnitId == "" ? "0" : row.UnitId);

                paramsToStore[16] = new SqlParameter("@Cutt_Avg", SqlDbType.Float);
                paramsToStore[16].Value = float.Parse(row.cutting_avg == "" ? "0" : row.cutting_avg);

                paramsToStore[17] = new SqlParameter("@Prod_Avg", SqlDbType.Float);
                paramsToStore[17].Value = 0;

                paramsToStore[18] = new SqlParameter("@Required_for", SqlDbType.VarChar);
                paramsToStore[18].Value = row.required_for;

                paramsToStore[19] = new SqlParameter("@DaysType", SqlDbType.VarChar);
                paramsToStore[19].Value = row.DaysType;

                paramsToStore[20] = new SqlParameter("@FabricDays", SqlDbType.Float);
                paramsToStore[20].Value = float.Parse(row.FabricDays == "" ? "0" : row.FabricDays);

                paramsToStore[21] = new SqlParameter("@Remarks", SqlDbType.VarChar);
                paramsToStore[21].Value = Remark;

                paramsToStore[22] = new SqlParameter("@Compcode", SqlDbType.VarChar);
                paramsToStore[22].Value = CompCode;

                paramsToStore[23] = new SqlParameter("@BuyerId", SqlDbType.Int);
                paramsToStore[23].Value = int.Parse(row.BuyerId == "" ? "0" : row.BuyerId);

                paramsToStore[24] = new SqlParameter("@Req_No", SqlDbType.VarChar);
                paramsToStore[24].Value = ReqNo;

                paramsToStore[25] = new SqlParameter("@Style_fab_Id", SqlDbType.Int);
                paramsToStore[25].Value = row.Style_Fab_id;

                paramsToStore[26] = new SqlParameter("@Vendor", SqlDbType.Int);
                paramsToStore[26].Value = SupplierName;

                paramsToStore[27] = new SqlParameter("@Pono", SqlDbType.VarChar);
                paramsToStore[27].Value = (MstPONO == "-Select-" ? "" : MstPONO);

                paramsToStore[28] = new SqlParameter("@PODate", SqlDbType.VarChar);
                paramsToStore[28].Value = MstPODate;

                paramsToStore[29] = new SqlParameter("@userRemarks", SqlDbType.VarChar);
                paramsToStore[29].Value = Remark;

                paramsToStore[30] = new SqlParameter("@CplRequired", SqlDbType.VarChar);
                paramsToStore[30].Value = (row.CPLrequired == "" ? "N" : row.CPLrequired);

                paramsToStore[31] = new SqlParameter("@ApporexRate", SqlDbType.Float);
                paramsToStore[31].Value = (row.ApproxRate == "" ? "0" : row.ApproxRate);

                paramsToStore[32] = new SqlParameter("@Approval", SqlDbType.VarChar);
                paramsToStore[32].Value = "N";

                paramsToStore[33] = new SqlParameter("@SmlQtyFit", SqlDbType.Float);
                paramsToStore[33].Value = (row.SampFIT == "" ? "0" : row.SampFIT);

                paramsToStore[34] = new SqlParameter("@TotalRequired", SqlDbType.Float);
                paramsToStore[34].Value = row.BalQtyWithExtra;

                paramsToStore[35] = new SqlParameter("@AuthorizeBy", SqlDbType.VarChar);
                paramsToStore[35].Value = authorizeBy;

                paramsToStore[36] = new SqlParameter("@Status", SqlDbType.VarChar);
                paramsToStore[36].Value = Status;

                paramsToStore[37] = new SqlParameter("@Delv_At", SqlDbType.VarChar);
                paramsToStore[37].Value = DelAt;

                paramsToStore[38] = new SqlParameter("@CPLShrinkage", SqlDbType.Float);
                paramsToStore[38].Value = (row.CPLShrinkage == "" ? "0" : row.CPLShrinkage);

                paramsToStore[39] = new SqlParameter("@ExtraPerchk", SqlDbType.Float);
                paramsToStore[39].Value = (row.ExtraPerchk == "" ? "0" : row.ExtraPerchk);

                paramsToStore[40] = new SqlParameter("@TwrdExtraCttng", SqlDbType.Float);
                paramsToStore[40].Value = (row.ExtraCutting == "" ? "0" : row.ExtraCutting);

                paramsToStore[41] = new SqlParameter("@UniqueId", SqlDbType.Int);
                paramsToStore[41].Value = string.IsNullOrEmpty(row.ReqID) ? "0" : row.ReqID;

                paramsToStore[42] = new SqlParameter("@ReqDate", SqlDbType.VarChar);
                paramsToStore[42].Value = ReqDate;

                paramsToStore[43] = new SqlParameter("@SoftUserName", SqlDbType.VarChar);
                paramsToStore[43].Value = SoftUserName;

                paramsToStore[44] = new SqlParameter("@CUserName", SqlDbType.VarChar);
                paramsToStore[44].Value = CUserName;

                paramsToStore[45] = new SqlParameter("@Factory", SqlDbType.VarChar);
                paramsToStore[45].Value = Factory;

                paramsToStore[46] = new SqlParameter("@Company", SqlDbType.VarChar);
                paramsToStore[46].Value = Company;

                paramsToStore[47] = new SqlParameter("@CompName", SqlDbType.VarChar);
                paramsToStore[47].Value = CompName;

                paramsToStore[48] = new SqlParameter("@POFrom", SqlDbType.VarChar);
                paramsToStore[48].Value = POFrom;

                paramsToStore[49] = new SqlParameter("@POCoordinator", SqlDbType.VarChar);
                paramsToStore[49].Value = POCoordinator;

                paramsToStore[50] = new SqlParameter("@ReOrderRemark", SqlDbType.VarChar);
                paramsToStore[50].Value = ReOrderRemark;

                paramsToStore[51] = new SqlParameter("@EDP_number", SqlDbType.VarChar);
                paramsToStore[51].Value = row.EDP_number;

                paramsToStore[52] = new SqlParameter("@ExtraRemarks", SqlDbType.VarChar);
                paramsToStore[52].Value = row.ExtraRemarks;

                paramsToStore[53] = new SqlParameter("@ApprovalRemarks", SqlDbType.VarChar);
                paramsToStore[53].Value = row.ApprovalRemarks;

                paramsToStore[54] = new SqlParameter("@LayerWastage", SqlDbType.Float);
                paramsToStore[54].Value = (row.LayerWastage == "" ? "0" : row.LayerWastage);

                paramsToStore[55] = new SqlParameter("@DebitParty", SqlDbType.Int);
                paramsToStore[55].Value = (row.DebitParty == "" ? "0" : row.DebitParty);

                paramsToStore[56] = new SqlParameter("@Processtype", SqlDbType.Int);
                paramsToStore[56].Value = row.Processtype;

                paramsToStore[57] = new SqlParameter("@DelDate", SqlDbType.VarChar);
                paramsToStore[57].Value = row.DelDate;

                paramsToStore[58] = new SqlParameter("@BOQty", SqlDbType.Float);
                paramsToStore[58].Value = (row.BOQty == "" ? "0" : row.BOQty);

                paramsToStore[59] = new SqlParameter("@CurrRowRound_FactorMod", SqlDbType.Float);
                paramsToStore[59].Value = (row.CurrRowRound_FactorMod == "" ? "0" : row.CurrRowRound_FactorMod);

                paramsToStore[60] = new SqlParameter("@pcd", SqlDbType.VarChar);
                paramsToStore[60].Value = row.pcd;

                paramsToStore[61] = new SqlParameter("@Mode", SqlDbType.Int);
                paramsToStore[61].Value = Mode;

                paramsToStore[62] = new SqlParameter("@MatType", SqlDbType.Char);
                paramsToStore[62].Value = MatType;

                paramsToStore[63] = new SqlParameter("@OrderSize", SqlDbType.VarChar);
                paramsToStore[63].Value = row.OrderSize;

                paramsToStore[64] = new SqlParameter("@Round_Factor", SqlDbType.Float);
                paramsToStore[64].Value = (row.Round_Factor == "" ? "0" : row.Round_Factor);

                paramsToStore[65] = new SqlParameter("@ThreadType", SqlDbType.Int);
                paramsToStore[65].Value = (row.ThreadType == "" ? "0" : row.ThreadType);

                paramsToStore[66] = new SqlParameter("@Allow_Per_CPL", SqlDbType.Float);

                if ((row.CPLrequired == "" ? "N" : row.CPLrequired) == "Y" || row.CPLrequired.ToUpper() == "YES")
                {
                    paramsToStore[66].Value = (row.CPL_PER == "" ? "0" : row.CPL_PER);
                }
                else
                {
                    paramsToStore[66].Value = (row.Shrinkage == "" ? "0" : row.Shrinkage);
                }

                paramsToStore[67] = new SqlParameter("@Finwidth", SqlDbType.VarChar);
                paramsToStore[67].Value = row.Fin_Width;
                paramsToStore[68] = new SqlParameter("@UV", SqlDbType.VarChar);
                paramsToStore[68].Value = row.UV;
                string CurrReqId = "0";
                CurrReqId = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "OL_SPInsertRequisition", paramsToStore).ToString();

                //  if (int.Parse(CurrReqId) > 0)
                ret = 1;
                float Samplefit = float.Parse(row.SampFIT == "" ? "0" : row.SampFIT);
                try
                {
                    // double GDetQty = 0;
                    // double GRoupQty = Math.Round(float.Parse(row.CurrQty == "" ? "0" : row.CurrQty), row.DECIMALS);

                    foreach (GridJdata rowDetail in GridDetailJdata.ToList())
                    {
                        // GDetQty += float.Parse(rowDetail.CurrQty);

                        if (row.GroupUniqueId == rowDetail.GroupUniqueId && CurrReqId != "0" && rowDetail.CurrQty != "0")
                        {
                            SqlParameter[] paramsToStoreDet = new SqlParameter[7];

                            paramsToStoreDet[0] = new SqlParameter("@ReqHeadId", SqlDbType.VarChar);
                            paramsToStoreDet[0].Value = CurrReqId;

                            paramsToStoreDet[1] = new SqlParameter("@EDP_Number", SqlDbType.VarChar);
                            paramsToStoreDet[1].Value = rowDetail.EDP_number;

                            paramsToStoreDet[2] = new SqlParameter("@Qty", SqlDbType.Float);
                            paramsToStoreDet[2].Value = rowDetail.CurrQty;

                            paramsToStoreDet[3] = new SqlParameter("@SmlQtyFit", SqlDbType.Float);
                            paramsToStoreDet[3].Value = Samplefit;// (MatType == "F" ? (rowDetail.SampFIT == "" ? "0" : rowDetail.SampFIT) : "0");

                            paramsToStoreDet[4] = new SqlParameter("@Mode", SqlDbType.Int);
                            paramsToStoreDet[4].Value = 0;

                            paramsToStoreDet[5] = new SqlParameter("@Mattype", SqlDbType.VarChar);
                            paramsToStoreDet[5].Value = MatType;

                            paramsToStoreDet[6] = new SqlParameter("@ReqNo", SqlDbType.VarChar);
                            paramsToStoreDet[6].Value = ReqNo;


                            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "OL_InsertReqDetail", paramsToStoreDet);
                        }
                    }
                }
                catch { }
            }

            if (ReqMerge == "0")
            {
                str = "if exists(Select * from Req_POTag where Req_no='" + ReqNo + "' and Compcode='" + CompCode + "') ";
                str += " delete  Req_POTag where Req_no='" + ReqNo + "' and Compcode='" + CompCode + "'";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
            }

            foreach (GetPoTagData row in GetPOTag.ToList())
            {
                str = "insert into Req_POTag(MatType,Req_No,Compcode,StyleID,EdpNo,Po_Number,UserName,DTTM) values('" + MatType + "','" + ReqNo
                    + "','" + CompCode + "','" + row.StyleId + "','" + row.EDP_NUMBER + "','" + row.PONUMBER + "','" + SoftUserName + "',getdate())";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
            }

            if (MatType == "A")
            {
                string strContent = "";
                if (ReqMerge == "0")
                {
                    strContent = "if exists(Select * from Req_Acc_Content where Req_no='" + ReqNo + "' and Compcode='" + CompCode + "') ";
                    strContent += " delete  Req_Acc_Content where Req_no='" + ReqNo + "' and Compcode='" + CompCode + "'";
                }

                foreach (GetFabricContent RowFabContent in GetFabricContent.ToList())
                {
                    if (RowFabContent.Content_Per != "0" && RowFabContent.Content_Per != "")
                    {
                        strContent += "insert into Req_Acc_Content(Req_no,CompCode,Fabric,Content_Per,Fab_Desc,GSM,Style,RefNo,LNo, Repeat_Style)";
                        strContent += " values('" + ReqNo + "','" + CompCode + "','" + RowFabContent.FabricId + "','" + RowFabContent.Content_Per + "',";
                        strContent += " '" + RowFabContent.Fab_Desc + "','" + RowFabContent.GSM + "','" + RowFabContent.Style + "',";
                        strContent += " '" + RowFabContent.RefNo + "','" + RowFabContent.LNo + "','" + (RowFabContent.Repeat_Style.Trim() == "0" ? "" : RowFabContent.Repeat_Style.Trim()) + "' )";

                        strContent += " Update ICONTENT Set Locked = 1, Locked_DTTM = Getdate(), Req_no = '" + ReqNo + "', CompCode = '" + CompCode + "' ";
                        strContent += " Where RefNo = '" + RowFabContent.RefNo + "' And Lno = '" + RowFabContent.LNo + "' ";
                    }
                }
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strContent);
            }

            try
            {

                string ExtraUpdate = "Ol_SPUpdateExtraReq '" + ReqNo + "','" + CompCode + "','" + MatType + "','" + FabricType + "','" + OldExtraQty + "','" + Mode + "'";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, ExtraUpdate);

                string StrCompany = "Select Count(DemoComp) from Company Where DemoComp='Y' ";
                int CountComp = int.Parse(SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrCompany).ToString());

                if (CountComp == 0 && SoftUserName != "DEVELOPER")
                {
                    if (MatType == "F")
                    {

                        CreateLockingFabricBody(CompCode, CompanyUnit, CompanyName, ReqNo, ReqDate, SoftUserName, "");
                        try
                        {
                            if (Mode == "0")
                            {
                                CreateStockMail(CompCode, CompanyUnit, CompanyName, ReqNo, ReqDate, SoftUserName, "");
                            }
                        }
                        catch
                        {

                        }

                    }
                    else if (MatType == "A")
                    {
                        CreateLockingAccessoryBody(CompCode, CompanyUnit, CompanyName, ReqNo, ReqDate, SoftUserName, "user");
                        //  CreateBudgetingBody(CompCode, CompanyUnit, CompanyName, ReqNo, ReqDate, SoftUserName, "user");
                    }

                }

            }
            catch { }

        }
        catch
        {
        }

        if (MatType == "A")
        {
            string Strbal = "";
            Strbal = "if ( Select  case when sum(R.Ordered_Qty)-sum(RD.Qty)=0  then 0 else 1 end   from  Req_Acc R ";
            Strbal += " left Join (select Req_No,ReqHeadId,sum(Qty) Qty from Req_Acc_Detail group by Req_No,ReqHeadId)  ";
            Strbal += " RD on R.Req_no=RD.Req_No and R.Id=RD.ReqHeadId where R.Req_no='" + ReqNo + "' )=1 Begin";

            Strbal += " insert into Req_BalanceCHeck (Req_No,Mattype) values('" + ReqNo + "','" + MatType + "')  End ";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Strbal);

            string strDelM = "if Not exists(Select * from Req_Acc where Req_no='" + ReqNo + "' and Compcode='" + CompCode + "')  Begin";
            strDelM += " delete  Req_Acc_Fab_M where Req_no='" + ReqNo + "' and Compcode='" + CompCode + "' and [Type]='Accessory'";
            strDelM += " delete  req_remark where Req_no='" + ReqNo + "' and Compcode='" + CompCode + "' and FabAcc='Accessory'   End";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strDelM);

        }
        else
        {
            string strDelMF = "if Not exists(Select * from Req_Fab where Req_no='" + ReqNo + "' and Compcode='" + CompCode + "')  Begin";
            strDelMF += " delete  Req_Acc_Fab_M where Req_no='" + ReqNo + "' and Compcode='" + CompCode + "' and [Type]='Fabric'";
            strDelMF += " delete  req_remark where Req_no='" + ReqNo + "' and Compcode='" + CompCode + "' and FabAcc='Fabric' End";

            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strDelMF);

        }

        // if (Mode == "0" && CheckEdit == false)
        //{
        try
        {
            StrLog = "OL_CreateReq_Log '" + MatType + "','" + ReqNo + "','" + CompCode + "','" + objGen.GetUserIP() + "','" + objGen.GetUser() + "','After'," + TranNo + "";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrLog).ToString();
        }
        catch { }
        //  }


        CommanClass o = new CommanClass();
        o.CheckStatusT();

        if (ChekBudFound == 0)
        {
            StrBud = "";
        }

        return ReqNo + "$" + ret.ToString() + "$" + StrBud;
    }

    public class GridJdata
    {
        public string FABRIC { get; set; }
        public string fabric_type { get; set; }
        public string cutting_avg { get; set; }
        public string Require_Qty { get; set; }
        public string Alreadymade { get; set; }
        public string BalQty { get; set; }
        public string Extraper { get; set; }
        public string CurrQty { get; set; }
        public string Process { get; set; }
        public string width { get; set; }
        public string Fin_Width { get; set; }
        public string UOM { get; set; }
        public string purchase_type { get; set; }
        public string required_for { get; set; }
        public string DaysType { get; set; }
        public string FabricID { get; set; }
        public string PrintID { get; set; }
        public string ColourId { get; set; }
        public string QualityId { get; set; }
        public string BalQtyWithExtra { get; set; }
        public string GroupUniqueId { get; set; }
        public string Round_Factor { get; set; }
        public string PORaised { get; set; }
        public string MatRecQty { get; set; }
        public string POBalance { get; set; }
        public string MatBalance { get; set; }
        public string PUOM { get; set; }
        public string Greywidth { get; set; }
        public string STYLE { get; set; }
        public string UnitId { get; set; }
        public string Key_Number { get; set; }
        public string FabricDays { get; set; }
        public string BuyerId { get; set; }

        public string SampFIT { get; set; }
        public string CPLShrinkage { get; set; }
        public string LayerWastage { get; set; }
        public string ExtraCutting { get; set; }
        public string CPLrequired { get; set; }
        public string ApprovalRemarks { get; set; }
        public string ExtraRemarks { get; set; }
        public string ApproxRate { get; set; }
        public string DebitParty { get; set; }
        public string Require_QtyWithExtra { get; set; }
        public string Shrinkage { get; set; }
        public string Style_Fab_id { get; set; }
        public string EDP_number { get; set; }
        public string ExtraPerchk { get; set; }
        public string Processtype { get; set; }
        public string ReqID { get; set; }
        public int DECIMALS { get; set; }
        public string DelDate { get; set; }
        public string BOQty { get; set; }
        public string CurrRowRound_FactorMod { get; set; }
        public string pcd { get; set; }
        public string OrderSize { get; set; }
        public string STYLENO { get; set; }
        public string ThreadType { get; set; }
        public string CPL_PER { get; set; }

        public string UV { get; set; }
    }
    public class GetFabricContent
    {
        public string FabricId { get; set; }
        public string Content_Per { get; set; }
        public string Fab_Desc { get; set; }
        public string GSM { get; set; }
        public string Style { get; set; }
        public string RefNo { get; set; }
        public string LNo { get; set; }
        public string Repeat_Style { get; set; }
    }

    public class GetPoTagData
    {
        public string EDP_NUMBER { get; set; }
        public string PONUMBER { get; set; }
        public string StyleId { get; set; }
    }

    #endregion

    #region Bind:Bind Edit Requisition
    [WebMethod]
    public static List<Dictionary<string, object>> BindSearchRequisition(string Compcode, string UserId, string ReqNo, string Bind, string MatType, string StyleNo)
    {
        DataTable dt = new DataTable();
        string str = "OL_SPBindSearchRequisition '" + UserId + "','" + ReqNo.Trim() + "','" + Compcode + "','" + MatType + "','" + Bind + "','" + StyleNo + "'";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;


        int CheckFabric_Content = 0;
        string CurrItem = "";
        string CheckItem = "";
        int j = 0;
        float TotalRequired = 0;
        float TotalAlready = 0;
        float TotalBalQty = 0;
        int Arrindex = 0;
        float TotalCurrQty = 0;

        string MainRoundFactor = "";
        string GroupUniqueId = "";
        string STYLENO = "";
        string Item = "";
        int DECIMALS = 0;
        string Fabric_Content = "";
        string purchase_type = "";
        string PORaised = "";

        foreach (DataRow dr in dt.Rows)
        {
            if (Bind == "1")
            {
                MainRoundFactor = dr["Round_Factor"].ToString();
                GroupUniqueId = dr["GroupUniqueId"].ToString();
                STYLENO = dr["STYLENO"].ToString();
                Item = dr["Item"].ToString();
                DECIMALS = int.Parse(dr["DECIMALS"].ToString());
                Fabric_Content = "";// dr["Fabric_Content"].ToString();
                purchase_type = dr["purchase_type"].ToString();
                PORaised = dr["PORaised"].ToString();

                string NewUniqueName = STYLENO + Item;

                if (Fabric_Content == "Y")
                {
                    CheckFabric_Content = 1;
                }
                else if (CheckFabric_Content != 1)
                {
                    CheckFabric_Content = 0;
                }
                CurrItem = NewUniqueName;


                if (j != 0 && CheckItem != CurrItem)
                {
                    row = new Dictionary<string, object>();
                    foreach (DataColumn col in dt.Columns)
                    {
                        if (col.ColumnName == "cutting_avg")
                            row.Add(col.ColumnName, "<b>Total</b>");
                        else if (col.ColumnName == "GroupUniqueId")
                            row.Add(col.ColumnName, "Group$" + CheckItem);
                        else if (col.ColumnName == "Require_Qty")
                            row.Add(col.ColumnName, Math.Round(TotalRequired, DECIMALS));
                        else if (col.ColumnName == "Alreadymade")
                            row.Add(col.ColumnName, Math.Round(TotalAlready, DECIMALS));
                        else if (col.ColumnName == "BalQty")
                            row.Add(col.ColumnName, Math.Round(TotalBalQty, DECIMALS));
                        else if (col.ColumnName == "BalQtyWithExtra")
                            row.Add(col.ColumnName, Math.Round(TotalBalQty, DECIMALS));

                        else if (col.ColumnName == "Round_Factor")
                            row.Add(col.ColumnName, MainRoundFactor);
                        else if (col.ColumnName == "PORaised")
                            row.Add(col.ColumnName, PORaised);
                        else if (col.ColumnName == "Require_QtyWithExtra")
                            row.Add(col.ColumnName, Math.Round(TotalRequired, DECIMALS));
                        else if (col.ColumnName == "DECIMALS")
                            row.Add(col.ColumnName, DECIMALS);
                        else if (col.ColumnName == "CurrQty")
                            row.Add(col.ColumnName, Math.Round(TotalCurrQty, DECIMALS));

                        else if (col.DataType == typeof(string))
                            row.Add(col.ColumnName, "");
                        else if (col.DataType == typeof(int))
                            row.Add(col.ColumnName, 0);

                    }
                    rows.Add(row);

                    TotalAlready = 0;
                    TotalBalQty = 0;
                    TotalRequired = 0;
                    Arrindex += 1;
                }

                CheckItem = CurrItem;

                TotalRequired += float.Parse(dr["Require_Qty"].ToString());
                TotalAlready += float.Parse(dr["Alreadymade"].ToString());
                TotalBalQty += float.Parse(dr["BalQty"].ToString());
                TotalCurrQty = float.Parse(dr["CurrQty"].ToString());
            }



            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                row.Add(col.ColumnName, dr[col]);
            }
            rows.Add(row);
            Arrindex += 1;
            j += 1;
        }
        if (Bind == "1" && Arrindex > 0)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                if (col.ColumnName == "cutting_avg")
                    row.Add(col.ColumnName, "<b>Total</b>");
                else if (col.ColumnName == "GroupUniqueId")
                    row.Add(col.ColumnName, "Group$" + CheckItem);
                else if (col.ColumnName == "Require_Qty")
                    row.Add(col.ColumnName, Math.Round(TotalRequired, DECIMALS));
                else if (col.ColumnName == "Alreadymade")
                    row.Add(col.ColumnName, Math.Round(TotalAlready, DECIMALS));
                else if (col.ColumnName == "BalQty")
                    row.Add(col.ColumnName, Math.Round(TotalBalQty, DECIMALS));
                else if (col.ColumnName == "BalQtyWithExtra")
                    row.Add(col.ColumnName, Math.Round(TotalBalQty, DECIMALS));
                else if (col.ColumnName == "Round_Factor")
                    row.Add(col.ColumnName, MainRoundFactor);
                else if (col.ColumnName == "PORaised")
                    row.Add(col.ColumnName, PORaised);
                else if (col.ColumnName == "Require_QtyWithExtra")
                    row.Add(col.ColumnName, Math.Round(TotalRequired, DECIMALS));
                else if (col.ColumnName == "DECIMALS")
                    row.Add(col.ColumnName, DECIMALS);
                else if (col.ColumnName == "CurrQty")
                    row.Add(col.ColumnName, Math.Round(TotalCurrQty, DECIMALS));
                else if (col.DataType == typeof(string))
                    row.Add(col.ColumnName, "");
                else if (col.DataType == typeof(int))
                    row.Add(col.ColumnName, 0);
            }
            rows.Add(row);
        }

        if (Bind == "5")
        {
            CommanClass o = new CommanClass();
            o.CheckStatusT();
        }


        return rows;


        //foreach (DataRow dr in dt.Rows)
        //{
        //    row = new Dictionary<string, object>();
        //    foreach (DataColumn col in dt.Columns)
        //    {
        //        row.Add(col.ColumnName, dr[col]);
        //    }
        //    rows.Add(row);
        //}
        //return rows;
    }
    #endregion

    #region Bind:ApprovRemark
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static ApprovRemark[] BindApprovRemark()
    {
        DataSet ds = new DataSet();
        //DataTable dt = new DataTable();
        List<ApprovRemark> details = new List<ApprovRemark>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strbind = "select extra_Reason as Extra_Remarks from Extra_Reason union select 'EXTRA' as Extra_Remarks union select 'REORDER' as Extra_Remarks order by Extra_Remarks ";
            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                foreach (DataRow dtrow in ds.Tables[0].Rows)
                {
                    ApprovRemark appremark = new ApprovRemark();
                    appremark.Extra_Remarks = dtrow["Extra_Remarks"].ToString();
                    details.Add(appremark);
                }
            }
        }
        return details.ToArray();
    }
    public class ApprovRemark
    {
        public string Extra_Remarks { get; set; }
    }

    #region Bind:Debit Party
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindDebitParty(string MatType)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strbind = "";
            if (MatType == "F")
            {
                //strbind = "Select Id DataId,NAME DataValue  from PTY_MT where TYPE='Fabric Supplier' order by NAME";

                strbind = " SELECT  Distinct P.ID DataId, P.NAME DataValue ";
                strbind += " From PTY_MT                   P ";
                strbind += " Left join pty_mt_type   T On P.ID = t.Pty_mtID ";
                strbind += " Left Join JobberPro         J On P.ID = j.Ptyname ";
                strbind += " Where (T.Type = 'Fabric Supplier' Or ( t.Type = 'Jobber' And J.JobType = 'Dyer/Printers')) And p.Type <> 'NOT IN USE' ";
                strbind += " ORDER BY 2 ";
            }

            else
            {
                strbind = " SELECT  Distinct P.ID DataId, P.NAME DataValue ";
                strbind += " From PTY_MT                   P ";
                strbind += " Left join pty_mt_type   T On P.ID = t.Pty_mtID ";
                strbind += " Left Join JobberPro         J On P.ID = j.Ptyname ";
                strbind += " Where (T.Type = 'Accessory Supplier' Or ( t.Type = 'Jobber' And J.JobType = 'Dyer/Printers')) And p.Type <> 'NOT IN USE' ";
                strbind += " ORDER BY 2 ";

                // strbind = "Select Id DataId,NAME DataValue  from PTY_MT where TYPE='Accessory Supplier' order by NAME";
            }

            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon user = new CCommon();
                    user.DataId = dtrow["DataId"].ToString();
                    user.DataValue = dtrow["DataValue"].ToString();
                    details.Add(user);
                }
            }
        }
        return details.ToArray();
    }

    #endregion
    #endregion
    #region Mailing Detail

    protected void SendMail()
    {
        MailMessage msg = new MailMessage();


        var fromAddress = "vermasanjay972@gmail.com";
        var toAddress = "vermasanjay972@gmail.com";
        // var toAddress = "developer@richagroup.com";

        const string fromPassword = "123";
        string subject = "testmail";

        //   string body = CreateLockingAccessoryBody("GG239", "RIcha", "Richa & COmpany", "PL17-69739", "06-Oct-2017", "Developer", "User");

        string body = CreateLockingFabricBody("GG239", "RIcha", "Richa & COmpany", "PL17-66591", "06-Oct-2017", "Developer", "User");

        var smtp = new System.Net.Mail.SmtpClient();
        {
            smtp.Host = "smtp.gmail.com";
            smtp.Port = 587;
            smtp.EnableSsl = true;
            smtp.DeliveryMethod = System.Net.Mail.SmtpDeliveryMethod.Network;
            smtp.Credentials = new NetworkCredential(fromAddress, fromPassword);

            smtp.Timeout = 20000;
        }

        msg = new MailMessage(fromAddress, toAddress, subject, body);

        msg.IsBodyHtml = true;

        smtp.Send(msg);

        //      smtp.Send(fromAddress, toAddress, subject, body);
    }
    protected void SendMailRichaserver()
    {
        MailMessage msg = new MailMessage();


        var fromAddress = "gimsmail@richagroup.com";
        var toAddress = "developer@richagroup.com";

        const string fromPassword = "gimsmail";
        string subject = "testmail";

        //   string body = CreateLockingAccessoryBody("GG239", "RIcha", "Richa & COmpany", "PL17-69739", "06-Oct-2017", "Developer", "User");
        //  string body = CreateLockingFabricBody("GG239", "RIcha", "Richa & COmpany", "PL17-66591", "06-Oct-2017", "Developer", "User");

        string body = CreateBudgetingBody("GG239", "RIcha", "Richa & COmpany", "PL17-66591", "06-Oct-2017", "Developer", "User");

        var smtp = new System.Net.Mail.SmtpClient();
        {
            smtp.Host = "192.168.41.11";
            smtp.Port = 25;
            smtp.EnableSsl = false;
            smtp.DeliveryMethod = System.Net.Mail.SmtpDeliveryMethod.Network;
            smtp.Credentials = new NetworkCredential(fromAddress, fromPassword);
            smtp.Timeout = 20000;
        }

        msg = new MailMessage(fromAddress, toAddress, subject, body);
        msg.IsBodyHtml = true;
        smtp.Send(msg);

    }

    public static string CreateLockingFabricBody(string CompCode, string PreHead, string ComHead, string ReqNo, string Req_Date, string UserName, string mvMailType)
    {
        string strHTML = "";
        string FromMail = "";
        string ToMail = "";
        string MsgSubject = "";
        string strQuery = "";


        string MvRowSpan = "";
        int mvRowCount = 0;
        string MvBuyerName = "";
        int mvRR = 0;

        string strHTMLAdmin1 = "";
        string strHTML2 = "";

        string MvRemarks = "";
        string MvExtraRemarks = "";
        string UserMailId = "";
        MsgSubject = "(" + (PreHead).Trim() + ") Fabric Requisition No. " + ReqNo.Trim() + " Is Locked";


        strQuery = "select * from user_right where user_right.[user]='" + UserName + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strQuery).Tables[0];

        if (dt.Rows.Count > 0)
        {

            UserMailId = dt.Rows[0]["mail1"].ToString().Trim();

            if (dt.Rows[0]["mail1"].ToString().Trim().Length == 0)
            {
                strQuery = "select * from user_right where user_right.[user]='Admin'";
                DataTable dt2 = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strQuery).Tables[0];

                if (dt2.Rows.Count > 0)
                {
                    FromMail = dt2.Rows[0]["mail1"].ToString();
                }
            }
            else
            {
                FromMail = dt.Rows[0]["mail1"].ToString();
            }

        }

        strHTML = "";
        strHTML = strHTML + "<html>";
        strHTML = strHTML + "<body>";
        strHTML = strHTML + "This is to inform you that Requisition No.  " + ReqNo + " is Locked<BR>";
        strHTML = strHTML + "<font size=4>" + " Company: " + "</font>" + ComHead;
        strHTML = strHTML + "<font size=4>" + "   Premises: " + "</font>" + PreHead;
        strHTML = strHTML + "<br><br>Details are:-";
        strHTML = strHTML + "<HR>";
        strHTML = strHTML + "<br>";

        strHTML = strHTML + "<table border=1 cellpadding=3 width=80% style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
        strHTML = strHTML + "<TR>";
        strHTML = strHTML + "<TH nowrap Rowspan=2>Req. No.<BR>Req. Date</TH>";
        strHTML = strHTML + "<TH nowrap Rowspan=2>Buyer</TH>";
        strHTML = strHTML + "<TH nowrap Rowspan=2>Style#<BR>Key#</TH>";
        strHTML = strHTML + "<TH Width = 200px Rowspan=2>Item</TH>";
        strHTML = strHTML + "<TH Width = 50px Rowspan=2>Process</TH>";
        strHTML = strHTML + "<TH Width = 50px Rowspan=2>Order Qty</TH>";
        strHTML = strHTML + "<TH Width = 50px Rowspan=2>Avg.</TH>";
        strHTML = strHTML + "<TH Width = 50px Rowspan=2>Required Qty</TH>";
        strHTML = strHTML + "<TH Width = 50px Rowspan=2>UOM</TH>";
        strHTML = strHTML + "<TH Width = 50px Rowspan=2>Type</TH>";
        strHTML = strHTML + "<TH Colspan=2>Extra Allowed</TH>";
        strHTML = strHTML + "<TH Colspan=4><Font color = red>Extra Above Prescribed Limit</Font></TH>";
        strHTML = strHTML + "<TH Width = 50px Rowspan=2>Sample Qty</TH>";
        strHTML = strHTML + "<TH Colspan=3>Requistion Qty</TH>";
        strHTML = strHTML + "<TH Width = 50px Rowspan=2>Reason</TH>";
        strHTML = strHTML + "<TH Width = 50px Rowspan=2>Remarks</TH>";
        strHTML = strHTML + "<TH Width = 50px Rowspan=2>CPL Required</TH>";
        strHTML = strHTML + "</TR>";
        strHTML = strHTML + "<TR>";
        strHTML = strHTML + "<Td align=Right Width = 50px ><b>%</b> </td>";
        strHTML = strHTML + "<Td align=right Width = 50px ><b>Qty</b> </td>";
        strHTML = strHTML + "<Td align=Right Width = 50px ><Font color = red><b>%</b></Font> </td>";
        strHTML = strHTML + "<Td align=right Width = 50px ><Font color = red><b>Qty</b></Font> </td>";
        strHTML = strHTML + "<Td align=right Width = 50px ><Font color = red><b>Approx Rate</b></Font> </td>";
        strHTML = strHTML + "<Td align=right Width = 50px ><Font color = red><b>Approx Value</b></Font></td>";
        strHTML = strHTML + "<Td align=Right Width = 50px ><b>Already Made</b></td>";
        strHTML = strHTML + "<Td align=right Width = 50px ><b>Current</b></td>";
        strHTML = strHTML + "<Td align=right Width = 50px ><b>Total</b> </td>";
        strHTML = strHTML + "</TR>";



        strQuery = "Select R.Req_no,convert(varchar(15),R.Req_date,103) Req_date, Bo.Name As Buyer, St.Styleno, R.Key_number, ";
        strQuery += " IsNull(FF.Fabric,'') + ' ' + IsNull(PP.[Print],'') + ' ' + IsNull(CC.Name,'') + ' ' + IsNull(QQ.Quality,'') As Item, ";
        strQuery += " Case When isnull(R.ProcessWf,'') = '' Then R.Process Else R.ProcessWf End Process, UU.Units, IsNull(R.Allow_per,0) As Allow_per, ";
        strQuery += " Sum(R.Consumption) As Consumption, R.[Extra%], Sum(r.Sample_qty) As Sample_qty, ";
        strQuery += " Sum(R.Ordered_Qty) As Ordered_Qty, R.QtyApproval, R.Bud_Rate, Sum(R.Edp_Qty) As Edp_Qty,  SF.Cutting_Avg As Cut_Avg, ";
        strQuery += " IU.Units As Cons_Unit, R.Fabric As Fab_ID, R.[Print] As Prn_ID, R.Colour As Clr_ID, R.Quality As Qul_ID, R.UOM As UOM_ID,";
        strQuery += " R.Process As Process_Qry, R.ProcessWf As ProcessWf_Qry, R.cplReq, Max(R.Remark) As Remark, R.CPL_Per, R.Extra_per, R.Lyr_per,";

        strQuery += " R.Allow_per_CPL, Max(R.Extra_Remarks) As Extra_Remarks ";
        strQuery += "  From Req_Fab R ";
        strQuery += "  Left Join Pty_mt            BO  On R.Buyer = Bo.ID ";
        strQuery += "  Left Join Style             ST  On R.Style = St.ID ";
        strQuery += "  Left Join Fabric            FF  On R.Fabric = FF.ID ";
        strQuery += "  Left Join [Print]           PP  On R.[Print] = PP.ID ";
        strQuery += " Left Join Colour            CC  On R.Colour = CC.ID ";
        strQuery += " Left Join Quality           QQ  On R.Quality = QQ.ID ";
        strQuery += "  Left Join UNIT              UU  On R.Uom = UU.ID ";
        strQuery += "  Left Join Style_Fabric      SF  On R.Style_Fab_ID = Sf.ID ";
        strQuery += "  Left Join UNIT              IU  On SF.IUnit = IU.ID ";
        strQuery += "  Where R.CompCode = '" + CompCode + "' ";
        strQuery += "  And R.Req_no = '" + ReqNo + "' ";
        strQuery += "  And R.QtyApproval In (7) ";
        strQuery += "  Group By R.Req_no, R.Req_date, Bo.Name, St.Styleno, R.Key_number, ";
        strQuery += "  IsNull(FF.Fabric,'') + ' ' + IsNull(PP.[Print],'') + ' ' + IsNull(CC.Name,'') + ' ' + IsNull(QQ.Quality,''), ";
        strQuery += "  Case When isnull(R.ProcessWf,'') = '' Then R.Process Else R.ProcessWf End, UU.Units, IsNull(R.Allow_per,0), R.[Extra%],";
        strQuery += "  R.QtyApproval, R.Bud_Rate, SF.Cutting_Avg, IU.Units, R.Fabric, R.[Print], R.Colour, R.Quality, R.UOM, R.Process, R.ProcessWf,";
        strQuery += "  R.cplReq, R.CPL_Per, R.Extra_per, R.Lyr_per, R.Allow_per_CPL ";
        strQuery += "  Order by Bo.Name, St.Styleno, R.Key_number, ";
        strQuery += "  IsNull(FF.Fabric,'') + ' ' + IsNull(PP.[Print],'') + ' ' + IsNull(CC.Name,'') + ' ' + IsNull(QQ.Quality,'') ";

        DataTable dt3 = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strQuery).Tables[0];

        if (dt3.Rows.Count <= 0)
        {
            return "0";
        }
        else if (dt3.Rows.Count > 0)
        {

            for (int i = 0; i < dt3.Rows.Count; i++)
            {
                if (dt3.Rows[i]["Process"].ToString().Trim().ToUpper() == "GREY")
                {

                    MvRowSpan = "";
                    mvRowCount = 1;
                }
                else
                {

                    MvRowSpan = "rowSpan=3 ";
                    mvRowCount = 3;

                }

                MvBuyerName = dt3.Rows[i]["Buyer"].ToString().Trim();


                strHTML = strHTML + "<TR>";
                strHTML = strHTML + "<TD " + MvRowSpan + "Nowrap>" + dt3.Rows[i]["Req_no"].ToString() + "<br/>" + dt3.Rows[i]["Req_Date"].ToString() + "</TD>";
                strHTML = strHTML + "<TD " + MvRowSpan + ">" + dt3.Rows[i]["Buyer"].ToString() + "</TD>";
                strHTML = strHTML + "<TD " + MvRowSpan + ">" + dt3.Rows[i]["Styleno"].ToString() + "<BR>";
                strHTML = strHTML + dt3.Rows[i]["Key_Number"].ToString() + "</TD>";
                strHTML = strHTML + "<TD " + MvRowSpan + ">" + dt3.Rows[i]["Item"].ToString() + "</TD>";
                strHTML = strHTML + "<TD " + MvRowSpan + ">" + dt3.Rows[i]["Process"].ToString() + "</TD>";
                strHTML = strHTML + "<TD " + MvRowSpan + "align=right>" + dt3.Rows[i]["Edp_Qty"].ToString() + "</TD>";
                strHTML = strHTML + "<TD " + MvRowSpan + " align=right>" + dt3.Rows[i]["Cut_Avg"].ToString() + " " + dt3.Rows[i]["Cons_Unit"].ToString() + "</TD>";
                strHTML = strHTML + "<TD " + MvRowSpan + " nowrap align=right>" + dt3.Rows[i]["Consumption"].ToString() + "</TD>";
                strHTML = strHTML + "<TD " + MvRowSpan + ">" + dt3.Rows[i]["Units"].ToString() + "</TD>";


                string strSQL = "";
                float mvAlr_Made = 0;

                strSQL = " SELECT isnull(Sum(R.Ordered_Qty),0) As Already_made ";
                strSQL += " From req_fab     R ";
                strSQL += " Left Join Unit U On R.Uom = u.ID ";
                strSQL += " Left Join Style_fabric S On R.Style_fab_ID = S.Id ";
                strSQL += " Where R.Order_type = 'Bo' ";
                strSQL += " And IsNull(R.Req_no,'') < '" + ReqNo + "' ";
                strSQL += " And IsNull(R.KEY_NUMBER,'') = '" + dt3.Rows[i]["Key_Number"].ToString() + "' ";
                strSQL += " And IsNull(R.Fabric,0) = " + dt3.Rows[i]["Fab_ID"].ToString() + " ";
                strSQL += " And IsNull(R.[Print],0) = " + dt3.Rows[i]["Prn_ID"].ToString() + " ";
                strSQL += " And IsNull(R.Colour,0) = " + dt3.Rows[i]["Clr_ID"].ToString() + " ";
                strSQL += " And IsNull(R.Quality,0) = " + dt3.Rows[i]["Qul_ID"].ToString() + " ";
                strSQL += " And IsNull(R.UOM,0) = " + dt3.Rows[i]["UOM_ID"].ToString() + " ";
                strSQL += " And (Case When Isnull(R.ProcessWf,'') = '' Then Isnull(R.Process,'') ";
                strSQL += " Else Isnull(R.ProcessWf,'') End) ='" + dt3.Rows[i]["Process"].ToString() + "'";


                strSQL += " And IsNull(R.CompCode,'') = '" + CompCode + "' ";
                strSQL += " And IsNull(S.Cutting_Avg,0) = '" + dt3.Rows[i]["Cut_Avg"].ToString() + "'";


                //strSQL += " And Isnull(R.Process,'') = '" + dt3.Rows[i]["Process_Qry"].ToString() + "' ";
                //strSQL += " And Isnull(R.ProcessWf,'') = '" + dt3.Rows[i]["ProcessWF_Qry"].ToString() + "' ";


                DataTable dt4 = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strSQL).Tables[0];

                string MvData = "";

                if (dt4.Rows.Count > 0)
                {
                    if (float.Parse(dt4.Rows[0]["Already_made"].ToString()) > 0)
                    {
                        mvAlr_Made = float.Parse(dt4.Rows[0]["Already_made"].ToString());
                    }
                }

                if (dt3.Rows[i]["Process"].ToString().Trim().ToUpper() == "GREY")
                {

                    strHTML = strHTML + "<TD><B>Grey</B></TD>";


                    if (float.Parse(dt3.Rows[i]["Extra%"].ToString()) - float.Parse(dt3.Rows[i]["Allow_per"].ToString()) > 0)
                    {

                        strHTML = strHTML + "<TD nowrap align=right>" + dt3.Rows[i]["Allow_per"].ToString() + " %" + "</TD>";
                        MvData = "";

                        MvData = Math.Round((float.Parse(dt3.Rows[i]["Consumption"].ToString()) * float.Parse(dt3.Rows[i]["Allow_per"].ToString())) / 100, 2).ToString();


                        if (float.Parse(MvData) == 0)
                            MvData = "";
                        else
                            strHTML = strHTML + "<TD nowrap align=right>" + MvData + "</TD>";
                    }
                    else
                    {
                        strHTML = strHTML + "<TD nowrap align=right>" + dt3.Rows[i]["Extra%"].ToString() + "</TD>";

                        MvData = "";

                        MvData = Math.Round((float.Parse(dt3.Rows[i]["Consumption"].ToString()) * float.Parse(dt3.Rows[i]["Extra%"].ToString())) / 100, 2).ToString();
                        if (float.Parse(MvData) == 0)
                            MvData = "";

                        strHTML = strHTML + "<TD nowrap align=right>" + MvData + "</TD>";
                    }

                    if (float.Parse(dt3.Rows[i]["Extra%"].ToString()) - float.Parse(dt3.Rows[i]["Allow_per"].ToString()) > 0)
                    {
                        strHTML = strHTML + "<TD nowrap align=right><Font color = red>";
                        strHTML = strHTML + (float.Parse(dt3.Rows[i]["Extra%"].ToString()) - float.Parse(dt3.Rows[i]["Allow_per"].ToString())).ToString() + "</Font></TD>";
                        MvData = "";

                        MvData = Math.Round((float.Parse(dt3.Rows[i]["Consumption"].ToString()) * (float.Parse(dt3.Rows[i]["Extra%"].ToString()) - float.Parse(dt3.Rows[i]["Allow_per"].ToString()))) / 100, 2).ToString();

                        if (float.Parse(MvData) == 0)
                            MvData = "";

                        strHTML = strHTML + "<TD nowrap align=right><Font color = red>" + MvData + "</Font></TD>";
                        strHTML = strHTML + "<TD nowrap align=right><Font color = red>" + dt3.Rows[i]["bud_Rate"].ToString() + "</Font></TD>";

                        strHTML = strHTML + "<TD nowrap align=right><Font color = red>";
                        strHTML = strHTML + Math.Round((float.Parse(MvData) * float.Parse(dt3.Rows[i]["bud_Rate"].ToString())), 2) + "</Font></TD>";
                        MvRemarks = dt3.Rows[i]["Remark"].ToString();
                        MvExtraRemarks = dt3.Rows[i]["Extra_Remarks"].ToString();
                    }
                    else
                    {

                        strHTML = strHTML + "<TD nowrap align=right>" + "" + "</TD>";
                        strHTML = strHTML + "<TD nowrap align=right>" + "" + "</TD>";
                        strHTML = strHTML + "<TD nowrap><B>" + "" + "</B></TD>";
                        strHTML = strHTML + "<TD nowrap><B>" + "" + "</B></TD>";
                        MvRemarks = "";
                        MvExtraRemarks = "";

                    }



                    strHTML = strHTML + "<TD " + MvRowSpan + "nowrap align=right>" + dt3.Rows[i]["Sample_qty"].ToString() + "</TD>";
                    strHTML = strHTML + "<TD " + MvRowSpan + "nowrap align=right>" + mvAlr_Made + "</TD>";
                    strHTML = strHTML + "<TD " + MvRowSpan + "nowrap align=right>" + dt3.Rows[i]["Ordered_Qty"].ToString() + "</TD>";

                    MvData = (mvAlr_Made + float.Parse(dt3.Rows[i]["Ordered_Qty"].ToString())).ToString();

                    if (float.Parse(MvData) == 0)
                        MvData = "";

                    strHTML = strHTML + "<TD " + MvRowSpan + "nowrap align=right>" + MvData + "</TD>";
                    strHTML = strHTML + "<TD " + MvRowSpan + "nowrap><B>" + MvExtraRemarks + "</B></TD>";
                    strHTML = strHTML + "<TD " + MvRowSpan + "><B>" + MvRemarks + "</B></TD>";



                    if (dt3.Rows[i]["CPLREQ"].ToString().ToUpper() == "YES")
                        strHTML = strHTML + "<TD " + MvRowSpan + "nowrap><B>Yes</B></TD>";
                    else
                        strHTML = strHTML + "<TD " + MvRowSpan + "nowrap><B>No</B></TD>";

                    strHTML = strHTML + "</TR>";

                }

                for (mvRR = 1; mvRR <= mvRowCount; mvRR++)
                {

                    MvRemarks = dt3.Rows[i]["Remark"].ToString();
                    MvExtraRemarks = dt3.Rows[i]["Extra_Remarks"].ToString();

                    if (mvRR == 1)
                    {
                        strHTML = strHTML + "<TD><B>Extra<BR>Cut</B></TD>";
                        if ((float.Parse(dt3.Rows[i]["Extra_per"].ToString()) - float.Parse(dt3.Rows[i]["Allow_per"].ToString())) > 0)
                        {
                            strHTML = strHTML + "<TD nowrap align=right>" + dt3.Rows[i]["Allow_per"].ToString() + "</TD>";
                            MvData = "";
                            MvData = Math.Round((float.Parse(dt3.Rows[i]["Consumption"].ToString()) * float.Parse(dt3.Rows[i]["Allow_per"].ToString())) / 100, 2).ToString();

                            if (float.Parse(MvData) == 0)
                                MvData = "";
                            strHTML = strHTML + "<TD nowrap align=right>" + MvData + "</TD>";
                        }

                        else
                        {
                            strHTML = strHTML + "<TD nowrap align=right>" + dt3.Rows[i]["Extra_per"].ToString() + "</TD>";
                            MvData = "";

                            MvData = Math.Round((float.Parse(dt3.Rows[i]["Consumption"].ToString()) * float.Parse(dt3.Rows[i]["Extra_per"].ToString()) / 100), 2).ToString();


                            if (float.Parse(MvData) == 0)
                                MvData = "";

                            strHTML = strHTML + "<TD nowrap align=right>" + MvData + "</TD>";
                        }


                        if (float.Parse(dt3.Rows[i]["Extra_per"].ToString()) - float.Parse(dt3.Rows[i]["Allow_per"].ToString()) > 0)
                        {
                            strHTML = strHTML + "<TD nowrap align=right><Font color = red>";
                            strHTML = strHTML + (float.Parse(dt3.Rows[i]["Extra_per"].ToString()) - float.Parse(dt3.Rows[i]["Allow_per"].ToString())).ToString() + "</Font></TD>";

                            MvData = "";
                            MvData = Math.Round((((float.Parse(dt3.Rows[i]["Consumption"].ToString()) * float.Parse(dt3.Rows[i]["Extra_per"].ToString())) - float.Parse(dt3.Rows[i]["Allow_per"].ToString())) / 100), 2).ToString();



                            if (float.Parse(MvData) == 0)
                                MvData = "";
                            strHTML = strHTML + "<TD nowrap align=right><Font color = red>" + MvData + "</Font></TD>";
                            strHTML = strHTML + "<TD nowrap align=right><Font color = red>" + dt3.Rows[i]["bud_Rate"].ToString() + "</Font></TD>";

                            strHTML = strHTML + "<TD nowrap align=right><Font color = red>" + float.Parse(MvData) * float.Parse(dt3.Rows[i]["bud_Rate"].ToString()) + "</Font></TD>";
                        }
                        else
                        {

                            strHTML = strHTML + "<TD nowrap align=right>" + "" + "</TD>";
                            strHTML = strHTML + "<TD nowrap align=right>" + "" + "</TD>";
                            strHTML = strHTML + "<TD nowrap><B>" + "" + "</B></TD>";
                            strHTML = strHTML + "<TD nowrap><B>" + "" + "</B></TD>";

                        }

                        strHTML = strHTML + "<TD " + MvRowSpan + "nowrap align=right>" + dt3.Rows[i]["Sample_qty"].ToString() + "</TD>";
                        strHTML = strHTML + "<TD " + MvRowSpan + "nowrap align=right>" + mvAlr_Made + "</TD>";

                        strHTML = strHTML + "<TD " + MvRowSpan + "nowrap align=right>" + dt3.Rows[i]["Ordered_Qty"].ToString() + "</TD>";

                        MvData = (mvAlr_Made + float.Parse(dt3.Rows[i]["Ordered_Qty"].ToString())).ToString();

                        if (float.Parse(MvData) == 0)
                            MvData = "";

                        strHTML = strHTML + "<TD " + MvRowSpan + "nowrap align=right>" + MvData + "</TD>";
                        strHTML = strHTML + "<TD " + MvRowSpan + "nowrap><B>" + MvExtraRemarks + "</B></TD>";
                        strHTML = strHTML + "<TD " + MvRowSpan + "><B>" + MvRemarks + "</B></TD>";

                        if (dt3.Rows[0]["CPLREQ"].ToString() == "YES")
                            strHTML = strHTML + "<TD " + MvRowSpan + "nowrap><B>Yes</B></TD>";
                        else
                            strHTML = strHTML + "<TD " + MvRowSpan + "nowrap><B>No</B></TD>";

                        strHTML = strHTML + "</TR>";

                    }

                    if (mvRR == 2)
                    {
                        strHTML = strHTML + "<TR>";
                        strHTML = strHTML + "<TD><B>CPL /<BR>Shrinkage</B></TD>";


                        if (float.Parse(dt3.Rows[i]["Cpl_per"].ToString()) - float.Parse(dt3.Rows[i]["Allow_per_CPL"].ToString()) > 0)
                        {
                            strHTML = strHTML + "<TD nowrap align=right>" + dt3.Rows[i]["Allow_per_CPL"].ToString() + "</TD>";

                            MvData = "";
                            MvData = Math.Round((float.Parse(dt3.Rows[i]["Consumption"].ToString()) * float.Parse(dt3.Rows[i]["Allow_per_CPL"].ToString())) / 100, 2).ToString();

                            if (float.Parse(MvData) == 0)
                                MvData = "";
                            strHTML = strHTML + "<TD nowrap align=right>" + MvData + "</TD>";
                        }
                        else
                        {
                            strHTML = strHTML + "<TD nowrap align=right>" + dt3.Rows[i]["Cpl_per"].ToString() + "</TD>";
                            MvData = "";

                            MvData = Math.Round(((float.Parse(dt3.Rows[i]["Consumption"].ToString()) * float.Parse(dt3.Rows[i]["Cpl_per"].ToString())) / 100), 2).ToString();

                            if (float.Parse(MvData) == 0)
                                MvData = "";

                            strHTML = strHTML + "<TD nowrap align=right>" + MvData + "</TD>";
                        }


                        if ((float.Parse(dt3.Rows[i]["Cpl_per"].ToString()) - float.Parse(dt3.Rows[i]["Allow_per_CPL"].ToString())) > 0)
                        {
                            strHTML = strHTML + "<TD nowrap align=right><Font color = red>";
                            strHTML = strHTML + (float.Parse(dt3.Rows[i]["Cpl_per"].ToString()) - float.Parse(dt3.Rows[i]["Allow_per_CPL"].ToString())).ToString() + "</Font></TD>";

                            MvData = "";
                            MvData = Math.Round(((float.Parse(dt3.Rows[i]["Consumption"].ToString()) * float.Parse(dt3.Rows[i]["Cpl_per"].ToString())) - float.Parse(dt3.Rows[i]["Allow_per_CPL"].ToString())) / 100, 2).ToString();


                            if (float.Parse(MvData) == 0)
                                MvData = "";

                            MvData = "";
                            float ExtraCPL = float.Parse(dt3.Rows[i]["Cpl_per"].ToString()) - float.Parse(dt3.Rows[i]["Allow_per_CPL"].ToString());

                            MvData = Math.Round(((float.Parse(dt3.Rows[i]["Consumption"].ToString()) * ExtraCPL)) / 100, 2).ToString();

                            strHTML = strHTML + "<TD nowrap align=right><Font color = red>" + MvData + "</Font></TD>";



                            strHTML = strHTML + "<TD nowrap align=right><Font color = red>" + dt3.Rows[i]["bud_Rate"].ToString() + "</Font></TD>";

                            strHTML = strHTML + "<TD nowrap align=right><Font color = red>" + float.Parse(MvData) * float.Parse(dt3.Rows[i]["bud_Rate"].ToString()) + "</Font></TD>";
                        }
                        else
                        {
                            strHTML = strHTML + "<TD nowrap align=right>" + "" + "</TD>";
                            strHTML = strHTML + "<TD nowrap align=right>" + "" + "</TD>";
                            strHTML = strHTML + "<TD nowrap><B>" + "" + "</B></TD>";
                            strHTML = strHTML + "<TD nowrap><B>" + "" + "</B></TD>";
                        }

                        strHTML = strHTML + "</TR>";
                    }


                    if (mvRR == 3)
                    {
                        strHTML = strHTML + "<TR>";
                        strHTML = strHTML + "<TD><B>Layer<BR>Wastage</B></TD>";

                        if ((float.Parse(dt3.Rows[i]["Lyr_per"].ToString()) - 2) > 0)
                        {
                            strHTML = strHTML + "<TD nowrap align=right>" + ("2.00 %") + "</TD>";
                            MvData = "";
                            MvData = Math.Round((float.Parse(dt3.Rows[i]["Consumption"].ToString()) * 2) / 100, 2).ToString();

                            if (float.Parse(MvData) == 0)
                                MvData = "";
                            strHTML = strHTML + "<TD nowrap align=right>" + MvData + "</TD>";
                        }
                        else
                        {
                            strHTML = strHTML + "<TD nowrap align=right>" + dt3.Rows[i]["Lyr_per"].ToString() + "</TD>";
                            MvData = "";
                            MvData = Math.Round((float.Parse(dt3.Rows[i]["Consumption"].ToString()) * float.Parse(dt3.Rows[i]["Lyr_per"].ToString()) / 100), 2).ToString();
                            if (float.Parse(MvData) == 0)
                                MvData = "";
                            strHTML = strHTML + "<TD nowrap align=right>" + MvData + "</TD>";
                        }


                        if ((float.Parse(dt3.Rows[i]["Lyr_per"].ToString()) - 2) > 0)
                        {
                            strHTML = strHTML + "<TD nowrap align=right>" + dt3.Rows[i]["Lyr_per"].ToString() + "</TD>";
                            MvData = "";
                            MvData = Math.Round(((float.Parse(dt3.Rows[i]["Consumption"].ToString()) * float.Parse(dt3.Rows[i]["Lyr_per"].ToString())) - 2) / 100, 2).ToString();

                            if (float.Parse(MvData) == 0)
                                MvData = "";
                            strHTML = strHTML + "<TD nowrap align=right>" + MvData + "</TD>";

                            strHTML = strHTML + "<TD nowrap align=right><Font color = red>" + dt3.Rows[i]["bud_Rate"].ToString() + "</Font></TD>";

                            strHTML += "<TD nowrap align=right><Font color = red>" + (float.Parse(MvData) * float.Parse(dt3.Rows[i]["bud_Rate"].ToString())).ToString() + "</Font></TD>";
                        }
                        else
                        {
                            strHTML = strHTML + "<TD nowrap align=right>" + "" + "</TD>";
                            strHTML = strHTML + "<TD nowrap align=right>" + "" + "</TD>";
                            strHTML = strHTML + "<TD nowrap><B>" + "" + "</B></TD>";
                            strHTML = strHTML + "<TD nowrap><B>" + "" + "</B></TD>";
                        }

                        strHTML = strHTML + "</TR>";

                    }
                }
            }





            strHTML = strHTML + "</table><BR><BR>";


            strHTMLAdmin1 = "For Approve Click Below....<BR>";
            //strHTMLAdmin1 += "http://192.168.41.4:89/ExportOrder/Redirect/Default.aspx?CompCode=" + CompCode + "&ApprovalType=6&Req_no=" + ReqNo + "";
            strHTMLAdmin1 += "  <a href=\"http://192.168.41.4:89/PendingDashboard.aspx\">Approval</a> ";
            strHTMLAdmin1 += "<BR><BR>";
            strHTMLAdmin1 += "</body>";
            strHTMLAdmin1 += "<br><hr>";
            strHTMLAdmin1 += "Note : This is a GIMS Generated Message , please don't Reply to it ";
            strHTMLAdmin1 += "</html>";


            strHTML2 = "</body>";
            strHTML2 += "<br><hr>";
            strHTML2 += "Note : This is a GIMS Generated Message , please don't Reply to it ";
            strHTML2 += "</html>";

        }

        string MvQry = "Select Distinct Buyer, Key_number From Req_fab Where  CompCode = '" + CompCode + "' And  Req_no = '" + ReqNo + "'";
        DataTable dt5 = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, MvQry).Tables[0];

        ToMail = UserMailId;
        if (dt5.Rows.Count > 0)
        {
            for (int M = 0; M < dt5.Rows.Count; M++)
            {
                string strSQL = " Select Isnull(Pd.Mail1,'') + ';' + Isnull(Pm.Mail1,'')  As mail ";
                strSQL += " From Export_order   Eo ";
                strSQL += " Left Join User_right    PD On Eo.Merchandiser = PD.ID ";
                strSQL += " Left Join User_right    PM On Eo.ProdMerchandiser = Pm.ID ";
                strSQL += " Where Eo.Key_number = '" + dt5.Rows[M]["Key_number"].ToString() + "'";

                DataTable dt6 = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strSQL).Tables[0];
                if (dt6.Rows[0]["mail"].ToString() != "")
                {
                    ToMail = ToMail + ";" + dt6.Rows[0]["mail"].ToString().Trim();
                }

            }

        }


        string body = "";
        for (int k = 0; k < 2; k++)
        {

            MailMessage msg = new MailMessage();
            var fromAddress = "";// "gimsmail@richagroup.com";
            fromAddress = ConfigurationManager.AppSettings["GIMSMail"].ToString();

            //  var toAddress = ToMail;// "developer@richagroup.com";

            var toAddress = "";
            string fromPassword = ConfigurationManager.AppSettings["GIMSMailPassword"].ToString();// "gimsmail";
            //fromPassword = ConfigurationManager.AppSettings["GIMSMailPassword"].ToString();
            string subject = MsgSubject;
            if (k == 0)
            {
                body = strHTML + strHTMLAdmin1;
                // toAddress = "developer@richagroup.com";
                toAddress = "jasvinder@richagroup.com";
            }
            else
            {
                body = strHTML + strHTMLAdmin1;// strHTML2;
                ToMail = string.Join(",", ToMail.Split(';').Distinct().ToArray()).TrimStart(',').TrimEnd(',');
                toAddress = ToMail;

                //  toAddress = "developer@richagroup.com";
            }

            var smtp = new System.Net.Mail.SmtpClient();
            {
                smtp.Host = "192.168.41.11";
                smtp.Port = 25;
                smtp.EnableSsl = false;
                smtp.DeliveryMethod = System.Net.Mail.SmtpDeliveryMethod.Network;
                smtp.Credentials = new NetworkCredential(fromAddress, fromPassword);
                smtp.Timeout = 20000;
            }

            msg = new MailMessage(fromAddress, toAddress, subject, body);

            // MailAddress bcc1 = new MailAddress("developer@richagroup.com");
            MailAddress bcc2 = new MailAddress("pnagar@richagroup.com");
            //   msg.Bcc.Add(bcc1);
            msg.Bcc.Add(bcc2);

            msg.IsBodyHtml = true;
            smtp.Send(msg);
        }

        return strHTML;

    }

    public static string CreateLockingAccessoryBody(string CompCode, string PreHead, string ComHead, string ReqNo, string Req_Date, string UserName, string mvMailType)
    {

        string strHTML = "";
        string FromMail = "";
        string ToMail = "";
        string MsgSubject = "";
        string strQuery = "";

        string strHTMLAdmin1 = "";
        string strHTML2 = "";

        MsgSubject = "(" + (PreHead).Trim() + ") Accessory Requisition No. " + ReqNo + " Is Locked";


        strQuery = "select * from user_right where user_right.[user]='" + UserName + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strQuery).Tables[0];

        if (dt.Rows.Count > 0)
        {
            if (dt.Rows[0]["mail1"].ToString().Trim().Length == 0)
            {
                strQuery = "select * from user_right where user_right.[user]='Admin'";
                DataTable dt2 = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strQuery).Tables[0];

                if (dt2.Rows.Count > 0)
                {
                    FromMail = dt2.Rows[0]["mail1"].ToString();
                }

            }
            else
            {
                ToMail = dt.Rows[0]["mail1"].ToString();
                FromMail = dt.Rows[0]["mail1"].ToString();
            }
        }

        strHTML = strHTML + "<html>";
        strHTML = strHTML + "<body>";
        strHTML = strHTML + "This is to inform you that Requisition No. " + ReqNo + " is Locked<br/>";
        strHTML = strHTML + "<font size=4>" + " Company: " + "</font>" + ComHead;
        strHTML = strHTML + "<font size=4>" + "   Premises: " + "</font>" + PreHead;
        strHTML = strHTML + "<br/><br>Details are:-";
        strHTML = strHTML + "<hr/>";
        strHTML = strHTML + "<br/>";
        strHTML = strHTML + "<table border=1 cellpadding=3 width=80% style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
        strHTML = strHTML + "<tr>";
        strHTML = strHTML + "<Th nowrap Rowspan=2>Req. No.<Br/>Req. Date</Th>";
        strHTML = strHTML + "<Th nowrap Rowspan=2>Buyer</Th>";
        strHTML = strHTML + "<Th nowrap Rowspan=2>Style#<BR>Key#</Th>";
        strHTML = strHTML + "<Th Width = 200px Rowspan=2>Item</Th>";
        strHTML = strHTML + "<Th Width = 50px Rowspan=2>Process</Th>";
        strHTML = strHTML + "<Th Width = 50px Rowspan=2>Order Qty</Th>";
        strHTML = strHTML + "<Th Width = 50px Rowspan=2>Avg.</Th>";
        strHTML = strHTML + "<Th Width = 50px Rowspan=2>Required Qty</th>";
        strHTML = strHTML + "<Th Width = 50px Rowspan=2>UOM</Th>";
        strHTML = strHTML + "<Th Colspan=2>Extra Allowed</Th>";
        strHTML = strHTML + "<Th Colspan=4><Font color = red>Extra Above Prescribed Limit</Font></Th>";
        strHTML = strHTML + "<Th Width = 50px Rowspan=2>Sample Qty</Th>";
        strHTML = strHTML + "<Th Colspan=3>Requistion Qty</Th>";
        strHTML = strHTML + "<Th Width = 50px Rowspan=2>Reason</Th>";
        strHTML = strHTML + "<Th Width = 50px Rowspan=2>Remarks</Th>";
        strHTML = strHTML + "</tr>";
        strHTML = strHTML + "<tr>";
        strHTML = strHTML + "<td align=Right Width = 50px ><b>%</b></td>";
        strHTML = strHTML + "<td align=right Width = 50px ><b>Qty</b></td>";
        strHTML = strHTML + "<td align=Right Width = 50px ><Font color = red><b>%</b></Font></td>";
        strHTML = strHTML + "<td align=right Width = 50px ><Font color = red><b>Qty</b></Font></td>";
        strHTML = strHTML + "<td align=right Width = 50px ><Font color = red><b>Approx Rate</b></Font></td>";
        strHTML = strHTML + "<Td align=right Width = 50px ><Font color = red><b>Approx Value</b></Font></td>";
        strHTML = strHTML + "<Td align=Right Width = 50px ><b>Already Made</b></td>";
        strHTML = strHTML + "<Td align=right Width = 50px ><b>Current</b></td>";
        strHTML = strHTML + "<Td align=right Width = 50px ><b>Total</b></td>";
        strHTML = strHTML + "</TR>";


        strQuery = "Select R.req_no,convert(varchar(15),R.Req_date,103) Req_date, Bo.Name As Buyer, St.Styleno, R.Key_number, ";
        strQuery += " IsNull(AA.Accessory,'') + ' ' + IsNull(TT.Type,'') + ' ' + IsNull(SS.Sizes,'') + ' ' + IsNull(CC.Name,'') As Item, ";
        strQuery += " R.Process, UU.Units, IsNull(R.Allow_per,0) As Allow_per, Sum(R.Consumption) As Consumption, R.[Extra%], Sum(r.Sample_qty) As Sample_qty, ";
        strQuery += " Sum(R.Ordered_Qty) As Ordered_Qty, R.QtyApproval, R.Bud_Rate, Sum(R.Edp_Qty) As Edp_Qty, Sa.Consumption As Cut_Avg, Sa.Consumption_on As Cut_Avg_On, ";
        strQuery += " IU.Units As Cons_Unit, R.Accessory As Acc_ID, R.Type As Typ_ID, R.Size As Siz_ID, R.Colour As Clr_ID";
        strQuery += " , R.Uom As UOM_ID, Max(R.Remark) As Remark, Max(R.Extra_Remarks) As Extra_Remarks ";
        strQuery += " From Req_Acc R ";
        strQuery += " Left Join Pty_mt            BO  On R.Buyer = Bo.ID ";
        strQuery += " Left Join Style             ST  On R.Style = St.ID ";
        strQuery += " Left Join Accessory         AA  On R.Accessory = AA.ID ";
        strQuery += " Left Join Type              TT  On R.Type = TT.ID ";
        strQuery += " Left Join Size1             SS  On R.Size = SS.ID ";
        strQuery += " Left Join Colour            CC  On R.COlour = CC.ID ";
        strQuery += " Left Join UNIT              UU  On R.Uom = UU.ID ";
        strQuery += " Left Join Style_Accessory   SA  On R.Style_Fab_ID = Sa.ID ";
        strQuery += " Left Join UNIT              IU  On Sa.IUnit = IU.ID ";
        strQuery += " Where R.CompCode = '" + CompCode + "' ";
        strQuery += " And R.Req_no = '" + ReqNo + "' ";
        strQuery += " And R.QtyApproval In (7) ";
        strQuery += " Group By R.Req_no, R.Req_date, Bo.Name, St.Styleno, R.Key_number, ";
        strQuery += " IsNull(AA.Accessory,'') + ' ' + IsNull(TT.Type,'') + ' ' + IsNull(SS.Sizes,'') + ' ' + IsNull(CC.Name,''), ";
        strQuery += " R.Process, UU.Units, IsNull(R.Allow_per,0), R.[Extra%], R.QtyApproval, R.Bud_Rate, Sa.Consumption, Sa.Consumption_on, ";
        strQuery += " IU.Units, R.Accessory, R.Type, R.Size, R.Colour, R.Uom ";
        strQuery += " Order by Bo.Name, St.Styleno, R.Key_number, ";
        strQuery += " IsNull(AA.Accessory,'') + ' ' + IsNull(TT.Type,'') + ' ' + IsNull(SS.Sizes,'') + ' ' + IsNull(CC.Name,'') ";


        DataTable dt3 = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strQuery).Tables[0];
        if (dt3.Rows.Count <= 0)
        {
            return "0";
        }
        else if (dt3.Rows.Count > 0)
        {

            for (int i = 0; i < dt3.Rows.Count; i++)
            {


                strHTML = strHTML + "<Tr>";
                strHTML = strHTML + "<td Nowrap>" + dt3.Rows[i]["Req_no"].ToString() + "<br/>" + dt3.Rows[i]["Req_Date"].ToString() + "</td>";
                strHTML = strHTML + "<td>" + dt3.Rows[i]["Buyer"].ToString() + "</td>";
                strHTML = strHTML + "<Td>" + dt3.Rows[i]["Styleno"].ToString() + "<br/>" + dt3.Rows[i]["Key_Number"].ToString() + "</td>";
                strHTML = strHTML + "<Td>" + dt3.Rows[i]["Item"].ToString() + "</td>";
                strHTML = strHTML + "<Td>" + dt3.Rows[i]["Process"].ToString() + "</td>";
                strHTML = strHTML + "<Td align=right>" + dt3.Rows[i]["Edp_Qty"].ToString() + "</td>";

                if (float.Parse(dt3.Rows[i]["Cut_Avg_On"].ToString()) > 1)
                {
                    strHTML = strHTML + "<Td align=right>" + dt3.Rows[i]["Cut_Avg_On"].ToString() + "  " + dt3.Rows[i]["Cons_Unit"].ToString() + "";
                    strHTML = strHTML + "  / " + dt3.Rows[i]["Cut_Avg_On"].ToString() + " PCS" + "</TD>";
                }
                else
                {

                    strHTML = strHTML + "<td align=right>" + dt3.Rows[i]["Cut_Avg"].ToString() + " " + dt3.Rows[i]["Cons_Unit"].ToString() + "</td>";
                }

                strHTML = strHTML + "<td nowrap align=right>" + dt3.Rows[i]["Consumption"].ToString() + "</td>";
                strHTML = strHTML + "<td>" + dt3.Rows[i]["Units"].ToString() + "</td>";



                string strSQL = "";
                float mvAlr_Made = 0;


                strSQL = " SELECT isnull(Sum(R.Ordered_Qty),0) As Already_made ";
                strSQL += " From req_Acc     R ";
                strSQL += " Left Join Unit U On R.Uom = u.ID ";
                strSQL += " Left Join Style_Accessory S On R.Style_fab_ID = S.Id ";
                strSQL += " Where R.Order_type = 'Bo' ";
                strSQL += " And IsNull(R.Req_no,'') < '" + dt3.Rows[i]["Req_No"].ToString() + "' ";
                strSQL += " And IsNull(R.KEY_NUMBER,'') = '" + dt3.Rows[i]["Key_number"].ToString() + "' ";
                strSQL += " And IsNull(R.Accessory,0) = '" + dt3.Rows[i]["Acc_ID"].ToString() + "' ";
                strSQL += " And IsNull(R.Type,0) = '" + dt3.Rows[i]["Typ_ID"].ToString() + "'  ";
                strSQL += " And IsNull(R.Size,0) = '" + dt3.Rows[i]["Siz_ID"].ToString() + "'  ";
                strSQL += " And IsNull(R.Colour,0) ='" + dt3.Rows[i]["Clr_ID"].ToString() + "'  ";
                strSQL += " And IsNull(R.UOM,0) = '" + dt3.Rows[i]["UOM_ID"].ToString() + "'  ";
                strSQL += " And IsNull(R.Process,'') = '" + dt3.Rows[i]["Process"].ToString() + "'  ";
                strSQL += " And IsNull(R.CompCode,'') = '" + CompCode + "'  ";
                strSQL += " And IsNull(S.Consumption,0) = '" + dt3.Rows[i]["Cut_Avg"].ToString() + "'  ";
                strSQL += " And IsNull(S.Consumption_on,0) = '" + dt3.Rows[i]["Cut_Avg_on"].ToString() + "'  ";

                DataTable dt4 = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strSQL).Tables[0];

                string MvData = "";

                if (dt4.Rows.Count > 0)
                {
                    if (float.Parse(dt4.Rows[0]["Already_made"].ToString()) > 0)
                    {
                        mvAlr_Made = float.Parse(dt4.Rows[0]["Already_made"].ToString());
                    }

                    if (float.Parse(dt3.Rows[i]["Extra%"].ToString()) - float.Parse(dt3.Rows[i]["Allow_per"].ToString()) > 0)
                    {
                        strHTML = strHTML + "<Td nowrap align=right>" + dt3.Rows[i]["Allow_per"].ToString() + "</Td>";
                        MvData = Math.Round((float.Parse(dt3.Rows[i]["Consumption"].ToString()) * float.Parse(dt3.Rows[i]["Allow_per"].ToString())) / 100, 2).ToString();

                        if (float.Parse(MvData) == 0)
                            MvData = "";

                        strHTML = strHTML + "<TD nowrap align=right>" + MvData + "</TD>";
                    }
                    else
                    {

                        strHTML = strHTML + "<td nowrap align=right>" + dt3.Rows[i]["Extra%"].ToString() + "</td>";
                        MvData = "";
                        MvData = Math.Round((float.Parse(dt3.Rows[i]["Consumption"].ToString()) * float.Parse(dt3.Rows[i]["Extra%"].ToString())) / 100, 2).ToString();
                        if (float.Parse(MvData) == 0)
                            MvData = "";

                        strHTML = strHTML + "<TD nowrap align=right>" + MvData + "</TD>";
                    }

                    if ((float.Parse(dt3.Rows[i]["Extra%"].ToString()) - float.Parse(dt3.Rows[i]["Allow_per"].ToString())) > 0)
                    {
                        string Consumption = dt3.Rows[i]["Consumption"].ToString();
                        string ExtraPer = dt3.Rows[i]["Extra%"].ToString();


                        strHTML = strHTML + "<TD nowrap align=right><Font color = red>";

                        strHTML = strHTML + Math.Round(float.Parse(ExtraPer) - float.Parse(dt3.Rows[i]["Allow_per"].ToString()), 2) + "</Font></TD>";

                        string AllowedQty = (MvData == "" ? "0" : MvData);

                        MvData = "";
                        MvData = Math.Round(((float.Parse(Consumption) * float.Parse(ExtraPer)) / 100)
                            - float.Parse(AllowedQty), 2).ToString();


                        if (float.Parse(MvData) == 0)
                            MvData = "";

                        strHTML = strHTML + "<TD nowrap align=right><Font color = red>" + MvData + "</Font></TD>";

                        strHTML = strHTML + "<TD nowrap align=right><Font color = red>" + dt3.Rows[i]["bud_Rate"].ToString() + "</Font></TD>";
                        strHTML = strHTML + "<TD nowrap align=right><Font color = red>";
                        strHTML = strHTML + (Math.Round(float.Parse(MvData) * float.Parse(dt3.Rows[i]["bud_Rate"].ToString())).ToString()) + "</Font></TD>";
                        strHTML = strHTML + "<td nowrap align=right>" + dt3.Rows[i]["Sample_qty"].ToString() + "</TD>";
                        strHTML = strHTML + "<TD nowrap align=right>" + mvAlr_Made + "</TD>";
                        strHTML = strHTML + "<TD nowrap align=right>" + dt3.Rows[i]["Ordered_Qty"].ToString() + "</TD>";

                        MvData = (mvAlr_Made + float.Parse(dt3.Rows[i]["Ordered_Qty"].ToString())).ToString();


                        if (float.Parse(MvData) == 0)
                            MvData = "";

                        strHTML = strHTML + "<TD nowrap align=right>" + MvData + "</TD>";

                        strHTML = strHTML + "<Td nowrap><B>" + dt3.Rows[i]["Extra_Remarks"].ToString() + "</B></Td>";
                        strHTML = strHTML + "<TD><B>" + dt3.Rows[i]["Remark"].ToString() + "</B></TD>";


                        strHTML = strHTML + "</TR>";

                    }
                    else
                    {
                        strHTML = strHTML + "<TD nowrap align=right>" + "" + "</TD>";
                        strHTML = strHTML + "<TD nowrap align=right>" + "" + "</TD>";
                        strHTML = strHTML + "<TD nowrap><B>" + "" + "</B></TD>";
                        strHTML = strHTML + "<TD nowrap><B>" + "" + "</B></TD>";
                        strHTML = strHTML + "<TD nowrap align=right>" + dt3.Rows[i]["Sample_qty"].ToString() + "</TD>";
                        strHTML = strHTML + "<TD nowrap align=right>" + mvAlr_Made + "</TD>";
                        strHTML = strHTML + "<TD nowrap align=right>" + dt3.Rows[i]["Ordered_Qty"].ToString() + "</TD>";

                        MvData = (mvAlr_Made + float.Parse(dt3.Rows[i]["Ordered_Qty"].ToString())).ToString();

                        if (float.Parse(MvData) == 0)
                            MvData = "";

                        strHTML = strHTML + "<TD nowrap align=right>" + MvData + "</TD>";

                        strHTML = strHTML + "<TD nowrap align=right>" + "" + "</TD>";
                        strHTML = strHTML + "<TD nowrap align=right>" + "" + "</TD>";
                        strHTML = strHTML + "</TR>";

                    }
                }
            }

            strHTML = strHTML + "</table><BR><BR>";



            strHTMLAdmin1 += "For Approve Click Below....<BR>";
            // strHTMLAdmin1 += "http://192.168.41.4:89/ExportOrder/Redirect/Default.aspx?CompCode=" + CompCode + "&ApprovalType=7&Req_no=" + ReqNo + "";
            strHTMLAdmin1 += " <a href=\"http://192.168.41.4:89/PendingDashboard.aspx\">Approval</a>";
            strHTMLAdmin1 += "<BR><BR>";
            strHTMLAdmin1 += "</body>";
            strHTMLAdmin1 += "<br><hr>";
            strHTMLAdmin1 += "Note : This is a GIMS Generated Message , please don't Reply to it ";
            strHTMLAdmin1 += "</html>";

            strHTML2 += "</body>";
            strHTML2 += "<br><hr>";
            strHTML2 += "Note : This is a GIMS Generated Message , please don't Reply to it ";
            strHTML2 += "</html>";


        }

        string MvQry = "Select Distinct Buyer, Key_number From Req_Acc Where  CompCode = '" + CompCode + "' And  Req_no = '" + ReqNo + "'";
        DataTable dt5 = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, MvQry).Tables[0];


        if (dt5.Rows.Count > 0)
        {
            for (int M = 0; M < dt5.Rows.Count; M++)
            {
                string strSQL = " Select Isnull(Pd.Mail1,'') + ';' + Isnull(Pm.Mail1,'')  As mail ";
                strSQL += " From Export_order   Eo ";
                strSQL += " Left Join User_right    PD On Eo.Merchandiser = PD.ID ";
                strSQL += " Left Join User_right    PM On Eo.ProdMerchandiser = Pm.ID ";
                strSQL += " Where Eo.Key_number = '" + dt5.Rows[M]["Key_number"].ToString() + "'";

                DataTable dt6 = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strSQL).Tables[0];
                if (dt6.Rows[0]["mail"].ToString() != "")
                {
                    ToMail = ToMail + ";" + dt6.Rows[0]["mail"].ToString().Trim();
                }

            }

        }
        string body = "";
        for (int k = 0; k < 2; k++)
        {

            MailMessage msg = new MailMessage();
            var fromAddress = ConfigurationManager.AppSettings["GIMSMail"].ToString(); //"gimsmail@richagroup.com";
            //var toAddress = ToMail;//
            var toAddress = "developer@richagroup.com";
            // const string fromPassword = "gimsmail";
            string fromPassword = ConfigurationManager.AppSettings["GIMSMailPassword"].ToString();
            string subject = MsgSubject;

            if (k == 0)
            {
                body = strHTML + strHTMLAdmin1;
                //   toAddress = "developer@richagroup.com";
                toAddress = "jasvinder@richagroup.com";
            }
            else
            {
                body = strHTML + strHTMLAdmin1;// +strHTML2;

                ToMail = string.Join(",", ToMail.Split(';').Distinct().ToArray()).TrimStart(',').TrimEnd(',');
                toAddress = ToMail;

                //toAddress = "developer@richagroup.com";
            }


            var smtp = new System.Net.Mail.SmtpClient();
            {
                smtp.Host = "192.168.41.11";
                smtp.Port = 25;
                smtp.EnableSsl = false;
                smtp.DeliveryMethod = System.Net.Mail.SmtpDeliveryMethod.Network;
                smtp.Credentials = new NetworkCredential(fromAddress, fromPassword);
                smtp.Timeout = 20000;
            }

            msg = new MailMessage(fromAddress, toAddress, subject, body);

            //  MailAddress bcc1 = new MailAddress("developer@richagroup.com");
            MailAddress bcc2 = new MailAddress("pnagar@richagroup.com");
            //    msg.Bcc.Add(bcc1);
            msg.Bcc.Add(bcc2);

            msg.IsBodyHtml = true;
            smtp.Send(msg);

        }

        return strHTML;
    }
    public static string CreateBudgetingBody(string CompCode, string PreHead, string ComHead, string ReqNo, string Req_Date, string UserName, string mvMailType)
    {
        string strHTML = "";
        string FromMail = "";
        string EDP_Mail = "";
        string ToMail = "";
        string strQuery = "";
        string MvQry = "";
        string MsgSubject = "";

        MsgSubject = "(" + (PreHead).Trim() + ") Accessory Requisition No. " + ReqNo.Trim() + " Is Locked";


        strQuery = "select * from user_right where user_right.[user]='" + UserName + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strQuery).Tables[0];

        if (dt.Rows.Count > 0)
        {

            if (dt.Rows[0]["mail1"].ToString().Trim().Length == 0)
            {
                strQuery = "select * from user_right where user_right.[user]='Admin'";
                DataTable dt2 = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strQuery).Tables[0];

                if (dt2.Rows.Count > 0)
                {
                    FromMail = dt2.Rows[0]["mail1"].ToString();
                    EDP_Mail = dt2.Rows[0]["CCMail"].ToString();

                }

            }
            else
            {
                FromMail = dt.Rows[0]["mail1"].ToString();
                EDP_Mail = dt.Rows[0]["CCMail"].ToString();
            }

        }

        strHTML = "";
        strHTML = strHTML + "<html>";
        strHTML = strHTML + "<body>";
        strHTML = strHTML + "This is to inform you that Requisition No. " + ReqNo + " is Locked<BR>";
        strHTML = strHTML + "<font size=4>" + " Company: " + "</font>" + ComHead;
        strHTML = strHTML + "<font size=4>" + "   Premises: " + "</font>" + PreHead;
        strHTML = strHTML + "<br><br>Details are:-";
        strHTML = strHTML + "<HR>";
        strHTML = strHTML + "<br>";
        strHTML = strHTML + "<table border=1 cellpadding=10>";
        strHTML = strHTML + "<TR>";
        strHTML = strHTML + "<TH nowrap><Font size='2'> Buyer </Font>";
        strHTML = strHTML + "<TH nowrap><Font size='2'> Style No </Font>";
        strHTML = strHTML + "<TH><Font size='2'> Item </Font>";
        strHTML = strHTML + "<TH><Font size='2'> Quantity </Font>";
        strHTML = strHTML + "<TH><Font size='2'> Reason </Font>";
        strHTML = strHTML + "</TR>";


        MvQry = "Select Bo.Name As Buyer, St.Styleno, R.Key_number, ";
        MvQry += " IsNull(AA.Accessory,'') + ' ' + IsNull(TT.Type,'') + ' ' + IsNull(SS.Sizes,'') + ' ' + IsNull(CC.Name,'') As Item, ";
        MvQry += " Sum(R.Ordered_Qty) As Ordered_Qty, UU.Units, R.QtyApproval ";
        MvQry += " From Req_Acc R ";
        MvQry += " Left Join Pty_mt            BO On R.Buyer = Bo.ID ";
        MvQry += " Left Join Style             ST On R.Style = St.ID ";
        MvQry += " Left Join Accessory         AA On R.Accessory = AA.ID ";
        MvQry += " Left Join Type              TT On R.Type = TT.ID ";
        MvQry += " Left Join Size1             SS On R.Size = SS.ID ";
        MvQry += " Left Join Colour            CC On R.COlour = CC.ID ";
        MvQry += " Left Join UNIT              UU On R.Uom = UU.ID ";
        MvQry += " Where R.CompCode = '" + CompCode + "' ";
        MvQry += " And R.Req_no = '" + ReqNo + "' ";
        MvQry += " And R.QtyApproval In (9) ";
        MvQry += " Group By Bo.Name, St.Styleno, R.Key_number, ";
        MvQry += " IsNull(AA.Accessory,'') + ' ' + IsNull(TT.Type,'') + ' ' + IsNull(SS.Sizes,'') + ' ' + IsNull(CC.Name,''), ";
        MvQry += " UU.Units, R.QtyApproval ";

        DataTable dt3 = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, MvQry).Tables[0];

        if (dt3.Rows.Count <= 0)
        {
            return "0";

        }
        else if (dt3.Rows.Count > 0)
        {
            for (int i = 0; i < dt3.Rows.Count; i++)
            {

                strHTML = strHTML + "<TR>";
                strHTML = strHTML + "<TD><Font size='2'>" + dt3.Rows[i]["Buyer"].ToString() + "</Font>";
                strHTML = strHTML + "<TD><Font size='2'>" + dt3.Rows[i]["Styleno"].ToString() + "</Font>";
                strHTML = strHTML + "<TD><Font size='2'>" + dt3.Rows[i]["Item"].ToString() + "</Font>";
                strHTML = strHTML + "<TD nowrap><Font size='2'>" + dt3.Rows[i]["Ordered_Qty"].ToString() + " " + dt3.Rows[i]["Units"].ToString() + "</Font>";
                strHTML = strHTML + "<TD nowrap><Font size='2'><B>Extra Order</B></Font>";
                strHTML = strHTML + "</TR>";
            }

            strHTML = strHTML + "</table>";
            strHTML = strHTML + "</body>";
            strHTML = strHTML + "<br><hr>";
            strHTML = strHTML + "Note : This is a GIMS Generated Message , please don't Reply to it ";
            strHTML = strHTML + "</html>";
        }


        MvQry = "Select Distinct Buyer, Key_number From Req_Acc Where  CompCode = '" + CompCode + "' And  Req_no = '" + ReqNo + "'";
        DataTable dt4 = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, MvQry).Tables[0];


        if (dt4.Rows.Count > 0)
        {
            for (int M = 0; M < dt4.Rows.Count; M++)
            {
                string strSQL = " Select Isnull(Pd.Mail1,'') + ';' + Isnull(Pm.Mail1,'')  As mail ";
                strSQL += " From Export_order   Eo ";
                strSQL += " Left Join User_right    PD On Eo.Merchandiser = PD.ID ";
                strSQL += " Left Join User_right    PM On Eo.ProdMerchandiser = Pm.ID ";
                strSQL += " Where Eo.Key_number = '" + dt4.Rows[M]["Key_number"].ToString() + "'";

                DataTable dt5 = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strSQL).Tables[0];
                if (dt5.Rows[0]["mail"].ToString() != "")
                {
                    ToMail = ToMail + ";" + dt5.Rows[0]["mail"].ToString().Trim();
                }

            }

        }

        // ToMail = ";developer@richagroup.com;developer@richagroup.com;";
        ToMail = string.Join(",", ToMail.Split(';').Distinct().ToArray()).TrimStart(',').TrimEnd(',');




        MailMessage msg = new MailMessage();
        var fromAddress = ConfigurationManager.AppSettings["GIMSMail"].ToString(); //"gimsmail@richagroup.com";
        var toAddress = ToMail;// "developer@richagroup.com";
        //const string fromPassword = "gimsmail";
        string fromPassword = ConfigurationManager.AppSettings["GIMSMailPassword"].ToString();

        string subject = MsgSubject;
        string body = strHTML;

        var smtp = new System.Net.Mail.SmtpClient();
        {
            smtp.Host = "192.168.41.11";
            smtp.Port = 25;
            smtp.EnableSsl = false;
            smtp.DeliveryMethod = System.Net.Mail.SmtpDeliveryMethod.Network;
            smtp.Credentials = new NetworkCredential(fromAddress, fromPassword);
            smtp.Timeout = 20000;
        }

        msg = new MailMessage(fromAddress, toAddress, subject, body);
        msg.IsBodyHtml = true;
        smtp.Send(msg);

        return "1";
    }

    public static string CreateStockMail(string CompCode, string PreHead, string ComHead, string ReqNo, string Req_Date, string UserName, string mvMailType)
    {

        string MvQry = "Ol_SPGetRequisitionStockMail '" + ReqNo + "','" + CompCode + "','" + PreHead + "','" + ComHead + "'";

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, MvQry).Tables[0];

        string MsgSubject = "Reusable Fabric available in store against Requisition No." + ReqNo + " (" + PreHead + ")";



        string body = dt.Rows[0][0].ToString();
        if (body.Trim() != "")
        {
            //MvQry = " update Req_Fab Set Reusable_Mail='N' where Req_no ='" + ReqNo + "' and CompCode ='" + CompCode + "' ";
            //SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, MvQry);

            //MailMessage msg = new MailMessage();
            ////var fromAddress = "gimsmail@richagroup.com";
            //var fromAddress = ConfigurationManager.AppSettings["fabricapprovalMail"].ToString(); //"fabricapproval@richagroup.com";
            //var toAddress = "";
            //string fromPassword = ConfigurationManager.AppSettings["fabricapprovalPassword"].ToString(); //"gimsmail";
            //string subject = MsgSubject;
            ////toAddress = "pnagar@richagroup.com;developer@richagroup.com";            

            ////  toAddress = "pnagar@richagroup.com;ajaygims@richagroup.com;dillip@richagroup.com;raman@richagroup.com;developer@richagroup.com";
            //toAddress = dt.Rows[0][1].ToString(); //"dillip@richagroup.com;raman@richagroup.com";

            //toAddress = string.Join(",", toAddress.Split(';').Distinct().ToArray()).TrimStart(',').TrimEnd(',');
            //// toAddress = "developer@richagroup.com";


            //var smtp = new System.Net.Mail.SmtpClient();
            //{
            //    smtp.Host = "192.168.41.11";
            //    smtp.Port = 25;
            //    smtp.EnableSsl = false;
            //    smtp.DeliveryMethod = System.Net.Mail.SmtpDeliveryMethod.Network;
            //    smtp.Credentials = new NetworkCredential(fromAddress, fromPassword);
            //    smtp.Timeout = 20000;
            //}

            //msg = new MailMessage(fromAddress, toAddress, subject, body);

            //var toCC = string.Join(",", dt.Rows[0][2].ToString().Split(';').Distinct().ToArray()).TrimStart(',').TrimEnd(',');

            //if (toCC != "")
            //{
            //    MailAddress cc = new MailAddress(toCC);
            //    msg.CC.Add(cc);
            //}
            //MailAddress cc2 = new MailAddress("ajay@richagroup.com");
            //MailAddress cc3 = new MailAddress("jitender.kumar@richagroup.com");
            //MailAddress cc4 = new MailAddress("kumar.anil@richagroup.com");
            //MailAddress cc5 = new MailAddress("raman@richagroup.com");

            //msg.CC.Add(cc2);
            //msg.CC.Add(cc3);
            //msg.CC.Add(cc4);
            //msg.CC.Add(cc5);

            ////MailAddress bcc1 = new MailAddress("ajay@richagroup.com");
            //MailAddress bcc2 = new MailAddress("pnagar@richagroup.com");
            //MailAddress bcc3 = new MailAddress("dagarwal@richagroup.com");
            ////  msg.Bcc.Add(bcc1);
            //msg.Bcc.Add(bcc2);
            //msg.Bcc.Add(bcc3);


            //msg.IsBodyHtml = true;
            //smtp.Send(msg);

        }

        return "";
    }
    #endregion
    #region Check Requisition Lock
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CheckReqLock(string Compcode, string ReqNo, string MatType)
    {
        string CheckReqstr = "";
        string str = "";
        string CountRec = "0";
        int CountReq = 0;
        string AlertMsg = "";

        if (MatType == "F")
        {
            CheckReqstr = "select count(*) Count from Req_Fab where Req_No='" + ReqNo + "' and Compcode='" + Compcode + "' and  Web_flag=1";
            str = "select count(*) Count from Req_Fab where Req_No='" + ReqNo + "' and QtyApproval=7";
        }
        else
        {
            CheckReqstr = "select count(*) Count from Req_Acc where Req_No='" + ReqNo + "' and Compcode='" + Compcode + "' and Web_flag=1";
            str = "select count(*) Count from Req_Acc where Req_No='" + ReqNo + "' and QtyApproval=7";
        }

        CountReq = int.Parse(SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, CheckReqstr).ToString());
        if (CountReq > 0)
        {
            CountRec = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
        }
        else
        {
            return "Please check.  Requisition No. ( " + ReqNo + " ) not found !";
        }

        if (CountRec == "0")
        {
            if (MatType == "A")
            {
                return "";
            }

            if (MatType == "F")
            {
                str = "Select Distinct Req_NO, isnull(Width,0) Width,isnull(ACP_Width,0) ACP_Width,Isnull(ACP_Width_Confirm, '')  ACP_Width_Confirm ";
                str += " ,case when isnull(ProcessWF,'')=''  then Process else isnull(ProcessWF,'')   end Process From Req_Fab R";
                str += " Left Join Fabric F On R.Fabric=F.Id ";
                str += "  Where CompCode = '" + Compcode + "' and  R.UOM not in (2,5,14,6)"; //(ISNULL(CUtWidthCheck,0)=1 or
                str += "  And Req_no = '" + ReqNo + "'   ";//and ISNULL(Cut_WidthReq,'')<>'N'  
            }

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {
                if ((dt.Rows[0]["ACP_Width_Confirm"].ToString() != "Y" || (dt.Rows[0]["Width"].ToString() != "" && dt.Rows[0]["ACP_Width"].ToString() != "" && dt.Rows[0]["Width"].ToString() != dt.Rows[0]["ACP_Width"].ToString())) && dt.Rows[0]["Process"].ToString() != "Grey")
                {
                    AlertMsg = "Requisition NO ( " + ReqNo + " )  Are Pending For Confirmation of Cuttable Width.\n\n Width:-" + dt.Rows[0]["Width"].ToString() + " \n";
                    AlertMsg += " ACP Width :- " + dt.Rows[0]["ACP_Width"].ToString();

                }
                else
                    if (dt.Rows[0]["Width"].ToString() == "")
                {
                    AlertMsg = "Requisition NO ( " + ReqNo + " )  Are Pending For Confirmation of Cuttable Width. \n\n";
                    AlertMsg += " ACP Width :- " + dt.Rows[0]["ACP_Width"].ToString();
                }
                else if (dt.Rows[0]["ACP_Width"].ToString() == "")
                {
                    AlertMsg = "Requisition NO ( " + ReqNo + " )  Are Pending For Confirmation of Cuttable Width.\n\n Width:-" + dt.Rows[0]["Width"].ToString() + " ";
                }
            }
        }
        else
        {
            AlertMsg = "Given Below Requisition  ( " + ReqNo + " ) Are Locked Due To (Extra %).";
        }
        return AlertMsg;
    }
    #endregion
    #region Bind:Bind Fabric Content
    [WebMethod]
    public static List<Dictionary<string, object>> BindFabricContent(string Compcode, string ReqNo, string Mode, string StyleIds, string mvRepeat_Style)
    {
        DataTable dt = new DataTable();
        string str = "";
        if (StyleIds == "")
        {
            StyleIds = "0";
        }

        if (Mode == "0")
            //str = "Select '' Req_no,'" + Compcode + "' CompCode,0 FabricId,'' FABRIC ,0 Content_Per ";
            str = "SP_Fabric_Content '" + Compcode + "', '" + StyleIds + "', '" + mvRepeat_Style + "'";
        else
        {
            str = "Select C.Req_no,C.CompCode,C.Fabric FabricId,F.FABRIC ,C.Content_Per, C.Fab_Desc, C.GSM, C.Style, C.RefNo, C.LNo, Isnull(C.Repeat_Style,'') Repeat_Style from Req_Acc_Content C ";
            str += " left Join FABRIC F on C.Fabric=F.id  where C.Req_no='" + ReqNo + "' ";
            str += " order by C.ID desc";
        }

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
    #region Bind:Content Fabric
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindContentFabric()
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strbind = "Select ID DataId,Fabric DataValue from fabric order by Fabric ";

            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon Style = new CCommon();
                    Style.DataId = dtrow["DataId"].ToString();
                    Style.DataValue = dtrow["DataValue"].ToString();
                    details.Add(Style);
                }
            }
        }
        return details.ToArray();
    }
    #endregion
    #region Check Duplicate Requisition
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CheckRequisition(string Req_No, string ReqType, string Compcode, string Req_Date, string MatType, string BuyerId)
    {
        string RetVal = "0", ActualDate = "", Type = ""; ;

        DataTable dt = new DataTable();

        List<CCommon> details = new List<CCommon>();
        General objGen = new General();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strbind = "OL_CheckBlakReqNo '" + Req_No + "','" + Req_Date + "','" + ReqType + "','" + Compcode + "','" + MatType + "','" + objGen.GetUser() + "'," + (BuyerId == "" ? "0" : BuyerId) + "";

            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    RetVal = dt.Rows[0][0].ToString();
                    ActualDate = dt.Rows[0][1].ToString();
                    Type = dt.Rows[0][2].ToString();
                }
                else
                {
                    RetVal = "";
                    if (RetVal == "")
                    {
                        ActualDate = RetActualDate(Req_Date);
                        Type = "2";
                    }
                }
            }
        }
        return RetVal + '$' + ActualDate + '$' + Type;
    }

    #endregion
    #region Bind All Printing DropDown
    #region Bind:Print Buyer
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindPrintBuyer_Cs(string Filtertext, string Compcode, string MatType)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strbind = "";
            if (MatType == "A")
            {
                strbind = "Select P.id DataId,P.Alias DataValue from Req_Acc R Left Join Pty_Mt P on R.Buyer=P.Id ";
                strbind += " where Compcode='" + Compcode + "' and Web_flag=1 Group by P.id,P.Alias Order by 2";
            }
            else
            {
                strbind = "Select P.id DataId,P.Alias DataValue from Req_Fab R Left Join Pty_Mt P on R.Buyer=P.Id ";
                strbind += " where Compcode='" + Compcode + "' and Web_flag=1 Group by P.id,P.Alias Order by 2";
            }

            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon user = new CCommon();
                    user.DataId = dtrow["DataId"].ToString();
                    user.DataValue = dtrow["DataValue"].ToString();
                    details.Add(user);
                }
            }
        }
        return details.ToArray();
    }

    #endregion
    #region Bind: Print Style
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindStyle_Cs(string Filtertext, string BuyerId, string MatType, string Compcode)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            string strbind = "";
            if (MatType == "A")
            {
                strbind = "Select S.id DataId,S.Styleno DataValue from Req_Acc R Left Join Style S on R.Style=S.Id  ";
                strbind += " where Compcode='" + Compcode + "' and R.Buyer='" + BuyerId + "' and Web_flag=1 Group by S.id,S.Styleno Order by 2";
            }
            else
            {
                strbind = "Select S.id DataId,S.Styleno DataValue from Req_Fab R Left Join Style S on R.Style=S.Id ";
                strbind += " where Compcode='" + Compcode + "' and R.Buyer='" + BuyerId + "' and Web_flag=1 Group by S.id,S.Styleno Order by 2";
            }

            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon Style = new CCommon();
                    Style.DataId = dtrow["DataId"].ToString();
                    Style.DataValue = dtrow["DataValue"].ToString();
                    details.Add(Style);
                }
            }
        }
        return details.ToArray();
    }
    #endregion
    #region Bind:Print Key  Number
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindKeyNumber_Cs(string Filtertext, string BuyerId, string StyleIds, string MatType, string Compcode)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            string strbind = "";
            if (MatType == "A")
            {
                strbind = "Select R.Key_Number from Req_Acc R";
                strbind += " where Compcode='" + Compcode + "' and Style in (Select Item from dbo.Split('" + StyleIds + "',',')) and Web_flag=1 Group by R.Key_Number Order by 1";
            }
            else
            {
                strbind = "Select R.Key_Number from Req_Fab R  ";
                strbind += " where Compcode='" + Compcode + "'  and Style in (Select Item from dbo.Split('" + StyleIds + "',',')) and Web_flag=1 Group by R.Key_Number Order by 1";
            }

            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon Style = new CCommon();
                    Style.DataId = dtrow["Key_Number"].ToString();
                    Style.DataValue = dtrow["Key_Number"].ToString();
                    details.Add(Style);
                }
            }
        }
        return details.ToArray();
    }
    #endregion
    #endregion
    #region Get All Locked And Unlocked Requisition
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] GetAllTypeReqistion(string Buyer, string Style, string Key_Number, string MatType, string Compcode)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strbind = "";
            if (MatType == "A")
            {
                strbind = " Select Key_number,Req_No,Case when QtyApproval=7  ";
                strbind += "  then '1' else '0' end 'Locked'  into #TempReq  ";
                strbind += " from Req_Acc where Key_number in(Select item from dbo.Split('" + Key_Number + "',',')) and Order_Type='Bo' ";

                strbind += " Select Distinct  STUFF(( SELECT ',' + Req_No FROM #TempReq T1 where Locked='1' group by T1.Req_No FOR XML PATH('')), 1, 1, '') LockedReq ";
                strbind += " ,STUFF((SELECT ',' + Req_No FROM #TempReq T2 where Locked='0' group by T2.Req_No FOR XML PATH('')), 1, 1, '')  NormalReq from #TempReq M";

            }
            else
            {
                strbind = " Select Key_number,Req_No,Case when  Process != 'Grey' AND (QtyApproval=7 or (isnull(Width,0) <>isnull(ACP_Width,0))  ";
                strbind += " or Isnull(ACP_Width_Confirm, '')='N') then '1' else '0' end 'Locked'  into #TempReq  ";
                strbind += " from Req_Fab where Key_number in(Select item from dbo.Split('" + Key_Number + "',',')) and Order_Type='Bo' ";

                strbind += " Select Distinct  STUFF(( SELECT ',' + Req_No FROM #TempReq T1 where Locked='1' group by T1.Req_No FOR XML PATH('')), 1, 1, '') LockedReq ";
                strbind += " ,STUFF((SELECT ',' + Req_No FROM #TempReq T2 where Locked='0' group by T2.Req_No FOR XML PATH('')), 1, 1, '')  NormalReq from #TempReq M";

            }

            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon user = new CCommon();
                    user.DataId = dtrow["LockedReq"].ToString();
                    user.DataValue = dtrow["NormalReq"].ToString();
                    details.Add(user);
                }
            }
        }
        return details.ToArray();
    }

    #endregion
    #region Save Liability

    [WebMethod]
    public static string SaveLiabilityRecord(GridLibJdata[] GridLibJdata, string Compcode, string UserId, string ReqNo, string MatType, string CUserName, string SoftUserName, string CompName)
    {

        string str = String.Empty;

        if (MatType == "F")
            str = " Select ISNULL(Max(TranNo),0) +1 from req_Fab_Log";
        else
            str = " Select ISNULL(Max(TranNo),0) +1 from req_Acc_Log";
        var TranNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

        try
        {
            str = "OL_CreateReq_Log '" + MatType + "','" + ReqNo + "','" + Compcode + "','" + CompName + "','" + SoftUserName + "','Before'," + TranNo + "";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        }
        catch { }


        int Ret = 0;
        if (MatType == "F")
        {

            foreach (GridLibJdata row in GridLibJdata.ToList())
            {
                if (Convert.ToSingle(row.Lib_Qty == "" ? "0" : row.Lib_Qty) > 0)
                {
                    if (row.Lib_date != "")
                    {
                        str = "Update req_fab set Lib_Qty='" + row.Lib_Qty + "',Lib_date='" + row.Lib_date + "',Lib_type='" + row.LibType + "',Lib_Reason='" + row.Lib_Reason + "',Lib_Entry_DTTM=GetDate() ";
                        str += " ,Lib_Merchant='" + row.LibMerchant + "' ";
                    }
                    else
                    {
                        str = "Update req_fab set Lib_Qty='" + row.Lib_Qty + "',Lib_date=NULL,Lib_type='" + row.LibType + "',Lib_Reason='" + row.Lib_Reason + "',Lib_Entry_DTTM=GetDate() ";
                        str += " ,Lib_Merchant='" + row.LibMerchant + "' ";
                    }
                    str += "  where req_no='" + ReqNo + "' and Compcode='" + Compcode + "' and id='" + row.ReqID + "' ";
                    Ret += int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString());

                    if (Convert.ToSingle(row.ApproxRate == "" ? "0" : row.ApproxRate) > 0 && (Convert.ToSingle(row.ApproxRate == "" ? "0" : row.ApproxRate) * Convert.ToSingle(row.Lib_Qty == "" ? "0" : row.Lib_Qty)) < 10000)
                    {
                        str = "Update P Set ";
                        str += " P.Lib_Qty = R.Lib_Qty";
                        str += " From PO_fab                     p";
                        str += " Left Join Req_Fab           r On P.Req_ID = R.ID And P.Req_No = R.Req_No ";
                        str += " Where r.Req_no = '" + ReqNo + "'";
                        str += " And R.CompCode = '" + Compcode + "' and  P.Req_ID ='" + row.ReqID + "'  ";
                        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
                    }
                    else
                    {
                        EntryForApproval(row.ReqID, MatType, ReqNo, row.Lib_date, row.Lib_Qty, CUserName);
                    }
                }
            }

            //if (CheckForApproval == 0)
            //{
            //    str = "Update P Set ";
            //    str += " P.Lib_Qty = R.Lib_Qty";
            //    str += " From PO_fab                     p";
            //    str += " Left Join Req_Fab           r On P.Req_ID = R.ID And P.Req_No = R.Req_No ";
            //    str += " Where r.Req_no = '" + ReqNo + "'";
            //    str += " And R.CompCode = '" + Compcode + "'";
            //    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
            //}

        }
        else
        {
            foreach (GridLibJdata row in GridLibJdata.ToList())
            {
                if (Convert.ToSingle(row.Lib_Qty == "" ? "0" : row.Lib_Qty) > 0)
                {
                    if (row.Lib_date != "")
                    {
                        str = "Update req_acc set Lib_Qty='" + row.Lib_Qty + "' ,Lib_date='" + row.Lib_date + "',Lib_type='" + row.LibType + "',Lib_Entry_DTTM=GetDate()   ";
                        str += " ,Lib_Merchant='" + row.LibMerchant + "' ";
                    }
                    else
                    {
                        str = "Update req_acc set Lib_Qty='" + row.Lib_Qty + "' ,Lib_date=NULL,Lib_type='" + row.LibType + "',Lib_Entry_DTTM=GetDate()   ";
                        str += " ,Lib_Merchant='" + row.LibMerchant + "' ";
                    }
                    str += "  where req_no='" + ReqNo + "' and Compcode='" + Compcode + "' and id='" + row.ReqID + "'";
                    Ret += int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString());

                    if (Convert.ToSingle(row.ApproxRate == "" ? "0" : row.ApproxRate) > 0 && (Convert.ToSingle(row.ApproxRate == "" ? "0" : row.ApproxRate) * Convert.ToSingle(row.Lib_Qty == "" ? "0" : row.Lib_Qty)) < 10000)
                    {
                        str = "Update P Set ";
                        str += " P.Lib_Qty = R.Lib_Qty";
                        str += " From PO_Acc                     p";
                        str += " Left Join Req_Acc            r On P.Req_ID = R.ID And P.Req_No = R.Req_No ";
                        str += " Where r.Req_no = '" + ReqNo + "'";
                        str += " And R.CompCode = '" + Compcode + "'";
                        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
                    }
                    else
                    {
                        EntryForApproval(row.ReqID, MatType, ReqNo, row.Lib_date, row.Lib_Qty, CUserName);
                    }
                }

            }

            //if (CheckForApproval == 0)
            //{
            //    str = "Update P Set ";
            //    str += " P.Lib_Qty = R.Lib_Qty";
            //    str += " From PO_Acc                     p";
            //    str += " Left Join Req_Acc            r On P.Req_ID = R.ID And P.Req_No = R.Req_No ";
            //    str += " Where r.Req_no = '" + ReqNo + "'";
            //    str += " And R.CompCode = '" + Compcode + "'";
            //    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
            //}

        }


        //foreach (GridLibJdata row in GridLibJdata.ToList())
        //{
        //    if (Convert.ToSingle(row.Lib_Qty == "" ? "0" : row.Lib_Qty) > 0)
        //    {
        //        str = " Select * from Ol_lib_Pending where Req_id = " + row.ReqID + " and Mat_Type = '" + MatType + "' and isnull(ApprovedBY,'') =''";
        //        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        //        if (dt.Rows.Count == 0)
        //        {
        //            str = " insert into Ol_lib_Pending(Mat_Type,Req_no,Req_id,lib_Date,lib_Qty,EnterBy,Enterdt,Dttm) ";
        //            str += "  values('" + MatType + "','" + ReqNo + "','" + row.ReqID + "','" + (row.Lib_date == "" ? null : row.Lib_date) + "','" + row.Lib_Qty + "','" + CUserName + "',Getdate(),Getdate()) ";
        //            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
        //        }
        //        else
        //        {
        //            str = " Update Ol_lib_Pending Set lib_Qty='" + row.Lib_Qty + "',lib_Date='" + (row.Lib_date == "" ? null : row.Lib_date)
        //                + "',UpdateBy='" + CUserName + "',Dttm=getdate() where Req_id = " + row.ReqID + " and Mat_Type = '" + MatType + "' and isnull(ApprovedBY,'') ='' ";
        //            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
        //        }
        //    }
        //}

        string StrLog = "OL_CreateReq_Log '" + MatType + "','" + ReqNo + "','" + Compcode + "','" + CompName + "','" + SoftUserName + "','After'," + TranNo + "";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrLog).ToString();


        return Ret.ToString();

    }

    public static void EntryForApproval(string ReqID, string MatType, string ReqNo, string Lib_date, string Lib_Qty, string CUserName)
    {
        string str = " Select * from Ol_lib_Pending where Req_id = " + ReqID + " and Mat_Type = '" + MatType + "' and isnull(ApprovedBY,'') =''";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        if (dt.Rows.Count == 0)
        {
            str = " insert into Ol_lib_Pending(Mat_Type,Req_no,Req_id,lib_Date,lib_Qty,EnterBy,Enterdt,Dttm) ";
            str += "  values('" + MatType + "','" + ReqNo + "','" + ReqID + "','" + (Lib_date == "" ? null : Lib_date) + "','" + Lib_Qty + "','" + CUserName + "',Getdate(),Getdate()) ";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
        }
        else
        {
            str = " Update Ol_lib_Pending Set lib_Qty='" + Lib_Qty + "',lib_Date='" + (Lib_date == "" ? null : Lib_date)
                + "',UpdateBy='" + CUserName + "',Dttm=getdate() where Req_id = " + ReqID + " and Mat_Type = '" + MatType + "' and isnull(ApprovedBY,'') ='' ";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
        }
    }

    public class GridLibJdata
    {
        public string ReqID { get; set; }
        public string Lib_Qty { get; set; }
        public string Lib_date { get; set; }
        public string CurrQty { get; set; }
        public string LibType { get; set; }
        public string LibMerchant { get; set; }
        public string Lib_Reason { get; set; }
        public string ApproxRate { get; set; }

    }
    #endregion
    #region Bind:Bind Liability  Stock Detail
    [WebMethod]
    public static List<Dictionary<string, object>> BindLiabilityDetail(string StockType, string purchaseType, string Compcode, string UserId, string MatType, string FabAccId, string PrintTypeId, string ColourId, string QualitySizeId, string Process, string UOMID)
    {
        DataTable dt = new DataTable();
        string str = "OL_SPBindMaterialStock '" + StockType + "','" + Compcode + "','" + UserId + "','" + MatType + "','" + purchaseType + "','" + FabAccId + "'";
        str += " ,'" + PrintTypeId + "','" + ColourId + "', '" + QualitySizeId + "', '" + Process + "', '" + UOMID + "'";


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
    #region Bind:LiabilityFlashData
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindLiabilityFlashDetail(string StockType, string purchaseType, string Compcode, string UserId, string MatType, string FabAccId
        , string PrintTypeId, string ColourId, string QualitySizeId, string Process, string UOMID)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "OL_SPBindMaterialStock  '" + StockType + "','" + Compcode + "','" + UserId + "','" + MatType + "','" + purchaseType + "','" + FabAccId + "'";
            str += " ,'" + PrintTypeId + "','" + ColourId + "', '" + QualitySizeId + "', '" + Process + "', '" + UOMID + "'";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon Style = new CCommon();
                    Style.DataId = dtrow["Liability"].ToString();
                    Style.DataValue = dtrow["StoreData"].ToString();
                    Style.Title = dtrow["ReusableData"].ToString();
                    details.Add(Style);
                }
            }
        }
        return details.ToArray();
    }
    #endregion
    #region Get Actual date
    public static string RetActualDate(string PODate)
    {
        string retActDate = "";
        string str = "  Select top 1 replace(convert(varchar(15),DDate,106),' ','-') PODate from DaysList ";
        str += "  where  Holiday=0 and DDate <= '" + PODate + "' order by DDate desc ";
        retActDate = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        return retActDate;
    }
    #endregion
    #region CheckBudgettingLock
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CheckBudgettingLock(string MatType, string PurchaseType, string CompCode, string Key_Numbers, string StyleIds
        , string CUserName, string Fabrics, string PrintIds, string ColourIds, string QualityIds,string Edp_numbers, string process)
    {


        string StrBud = "";
        int CntThreadLock = 0;
        int CntElasticLock = 0;
        int cnt_Lock = 0;
        string ThreadLockMsg = "", ThreadLockStyle = "";
        string ElasticLockMsg = "";
        if (PurchaseType == "2" && MatType == "A")
        {
            string sql = " Select distinct case when  isnull(Local_Sale,0) = 1 Or isnull(Allow_Budgeting,0) = 1 then 1 else 0 end Local_Sale from EXPORT_ORDER EO inner Join PTY_MT PM on EO.BUYER_NAME = PM.ID where EO.KEY_NUMBER  in  (Select item from dbo.split('" + Key_Numbers + "',','))";
            string BuyerbudChk = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, sql).ToString();

            if (BuyerbudChk == "1")
                return "";

            string BudChk_Lock = "", str = "";
            //and isnull(EO.SMV,0) = 0     //As per Ajay Sir Check Removed on 16-12-2024 for Sweater
            str = " Select KEY_NUMBER,S.STYLENO from EXPORT_ORDER EO Left Join Style S on EO.Style = S.id where isnull(EO.ShippedStatus,0) = 0 and EO.Segments <> 'Sweater'  and isnull(EO.Bud_IE_Target,0) = 0  and EO.KEY_NUMBER in  (Select item from dbo.split('" + Key_Numbers + "',','))";
            DataTable dtKey = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            string StrMail = "";
            foreach (DataRow row in dtKey.Rows)
            {
                //str = "Select Count(*) from Tbl_BuyerCheck TB Left Join EXPORT_ORDER EO on TB.Buyer = EO.BUYER_NAME  ";
                //str += " where TB.CompCode ='" + CompCode + "' and TB.MatType = 'A' and TB.CheckType = 'Requisition_BudLock' and TB.Req_BudCheck=1 and EO.KEY_NUMBER ='" + row["KEY_NUMBER"].ToString() + "' ";
                //BudChk_Lock = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

                BudChk_Lock = "1";
                if (BudChk_Lock != "0")
                {
                    //StrCheckBudgeting_Lock = "Select Max(isnull(Budget_Lock,0)) Budget_Lock from Export_Bom_Accessory Where Key_Number='" + row["KEY_NUMBER"].ToString() + "'";
                    //DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrCheckBudgeting_Lock).Tables[0];

                    //if (dt.Rows.Count > 0)
                    //{
                    //if (float.Parse(dt.Rows[0]["Budget_Lock"].ToString()) == 0)
                    //{

                    string StrData = "Sewing target not entered for " + StrBud.TrimEnd() + ", please contact ie team ";

                    //str = " Select Min(FIRST_DELIVERY_DATE) from STYLE_SIZE_DELIVERY where STATUS <> 'Cancelled' and KEY_NUMBER ='" + row["KEY_NUMBER"].ToString() + "' having Min(FIRST_DELIVERY_DATE) >= DATEADD(dd,45, Convert(Date,GETDATE())) and Min(FIRST_DELIVERY_DATE) > '30-Apr-2020' ";
                    //DataTable dt_DlChk = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
                    //if (dt_DlChk.Rows.Count > 0)
                    //{
                    str = " Select * from Ol_mailFlag where ReportType = 'Req_BudLock' and KeyNumber ='" + row["KEY_NUMBER"].ToString() + "' and MatType ='" + MatType + "' ";
                    DataTable dt_mailFlag = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
                    if (dt_mailFlag.Rows.Count > 0)
                    {
                        StrBud += row["STYLENO"].ToString() + ",";
                        cnt_Lock++;
                    }
                    else
                    {
                        StrData = "Sewing target not entered for " + row["STYLENO"].ToString() + ", please contact ie team ";

                        StrMail = " insert into Ol_mailFlag (KeyNumber,DDate,Remark,Active,Compcode,Mail_Flag,ReportType,UserName,MatType)";
                        StrMail += " values('" + row["KEY_NUMBER"].ToString() + "',getdate(),'" + StrData + "',1,'" + CompCode + "','N','Req_BudLock','" + CUserName + "','" + MatType + "')";
                        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrMail);

                        StrBud += row["STYLENO"].ToString() + ",";


                        cnt_Lock++;
                    }
                    // }

                    //    }
                    //}
                }
            }

            if (cnt_Lock > 0)
            {
                
                StrBud = "Sewing target not entered for " + StrBud.TrimEnd() + ", please contact ie team \n  \n";

                //As per Ajay Sir Check Removed on 16-12-2024
                //cnt_Lock = 0;
                //StrBud = "";

            }

            var MatArray = Fabrics.Split(',');

            int index1 = Array.FindIndex(MatArray, item => item == "19");
            int index2 = Array.FindIndex(MatArray, item => item == "21");

            if (index1 > -1 || index2 > -1)
            {
                //As per Ajay Sir Check Removed on 04-01-2025 for Sweater
                str = " Select Distinct EO.KEY_NUMBER,S.STYLENO,S.id StyleID from EXPORT_ORDER EO left Join  EXPORT_ORDER_Detail EOD on EOD.KEY_NUMBER = EO.KEY_NUMBER ";
                str += "  Left Join Style S on EOD.Style = S.id where isnull(EO.ShippedStatus,0) = 0  and EO.Segments <> 'Sweater' and EO.KEY_NUMBER in  (Select item from dbo.split('" + Key_Numbers + "',',')) ";
                str += " and EOD.Style in  (Select item from dbo.split('" + StyleIds + "',','))";

                DataTable dtGKey = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

                int EmbChk = 0;
                foreach (DataRow row in dtGKey.Rows)
                {
                    str = "    select Count(*) from Ol_Material_Requirement M 	Left join Style_Accessory SA on M.Fab_Acc_ID = SA.Id where  M.Key_Number =  '" + row["KEY_NUMBER"].ToString() + "' and required_for <> 'Beading Order' ";
                    str += " and M.MatType ='A' and M.ACCESSORY in (19,21)  ";//and required_for != 'Embroidery Order'
                    if (Fabrics != "")
                        str += " and  M.ACCESSORY in  (Select item from dbo.split('" + Fabrics + "',','))";
                    if (PrintIds != "")
                        str += " and  M.AccType in  (Select item from dbo.split('" + PrintIds + "',','))";
                    if (ColourIds != "")
                        str += " and M.colour in  (Select item from dbo.split('" + ColourIds + "',','))";
                    if (QualityIds != "")
                        str += " and M.SizeID in  (Select item from dbo.split('" + QualityIds + "',','))";

                    EmbChk = Convert.ToInt32(SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str));

                    if (EmbChk > 0)
                    {
                        str = " Select * from ThreadCalMaster where Style Like '%" + row["StyleID"].ToString() + "%' ";
                        str += " and KeyNumber = '" + row["KEY_NUMBER"].ToString() + "' ";
                        DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
                        if (ds.Tables[0].Rows.Count == 0)
                        {
                            str = " Select * from Ol_mailFlag where ReportType = 'Req_ThreadLock' and KeyNumber ='" + row["KEY_NUMBER"].ToString() + "' and MatType ='" + MatType + "' ";
                            DataTable dt_mailFlag = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
                            if (dt_mailFlag.Rows.Count > 0)
                            {
                                ThreadLockStyle += row["STYLENO"].ToString() + ",";
                                CntThreadLock++;
                            }
                            else
                            {
                                ThreadLockMsg = "Thread calculation pending for below style " + row["STYLENO"].ToString() + ", please contact ie team ";

                                StrMail = " insert into Ol_mailFlag (KeyNumber,DDate,Remark,Active,Compcode,Mail_Flag,ReportType,UserName,MatType,StyleID)";
                                StrMail += " values('" + row["KEY_NUMBER"].ToString() + "',getdate(),'" + ThreadLockMsg + "',1,'" + CompCode + "','N','Req_ThreadLock','" + CUserName + "','" + MatType + "'," + row["StyleID"].ToString() + ")";
                                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrMail);

                                ThreadLockStyle += row["STYLENO"].ToString() + ",";


                                CntThreadLock++;
                            }

                           
                        }
                    }

                }
                ThreadLockMsg = "";
                if (CntThreadLock > 0)
                    ThreadLockMsg = " Thread consumption locking pending from IE Deptt  \n \n Style# " + ThreadLockStyle;

                //As per Ajay Sir Check Removed on 04-01-2025
                //CntThreadLock = 0;
                //ThreadLockStyle = "";
            }

            //int index3 = Array.FindIndex(MatArray, item => item == "7");
            //if (index3 > -1 && DateTime.Now >= Convert.ToDateTime("10-Sep-2020"))
            //{
            //    str = " Select Distinct EO.KEY_NUMBER,S.STYLENO,S.id StyleID from EXPORT_ORDER EO left Join  EXPORT_ORDER_Detail EOD on EOD.KEY_NUMBER = EO.KEY_NUMBER ";
            //    str += "  Left Join Style S on EOD.Style = S.id where isnull(EO.ShippedStatus,0) = 0 and EO.KEY_NUMBER in  (Select item from dbo.split('" + Key_Numbers + "',',')) ";
            //    str += " and EOD.Style in  (Select item from dbo.split('" + StyleIds + "',','))";

            //    DataTable dtGKey = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            //    foreach (DataRow row in dtGKey.Rows)
            //    {
            //        str = " Select * from ElasticCalMaster where Style Like '%" + row["StyleID"].ToString() + "%' ";
            //        str += " and KeyNumber = '" + row["KEY_NUMBER"].ToString() + "' ";
            //        DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            //        if (ds.Tables[0].Rows.Count == 0)
            //        {
            //            str = " Select * from Ol_mailFlag where ReportType = 'Req_ElasticLock' and KeyNumber ='" + row["KEY_NUMBER"].ToString() + "' and MatType ='" + MatType + "' ";
            //            DataTable dt_mailFlag = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            //            if (dt_mailFlag.Rows.Count > 0)
            //            {
            //                ElasticLockStyle += row["STYLENO"].ToString() + ",";
            //                CntElasticLock++;
            //            }
            //            else
            //            {
            //                ElasticLockMsg = "Elastic calculation pending for below style " + row["STYLENO"].ToString() + ", please contact ie team ";

            //                StrMail = " insert into Ol_mailFlag (KeyNumber,DDate,Remark,Active,Compcode,Mail_Flag,ReportType,UserName,MatType,StyleID)";
            //                StrMail += " values('" + row["KEY_NUMBER"].ToString() + "',getdate(),'" + ThreadLockMsg + "',1,'" + CompCode + "','N','Req_ElasticLock','" + CUserName + "','" + MatType + "'," + row["StyleID"].ToString() + ")";
            //                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrMail);

            //                ElasticLockStyle += row["STYLENO"].ToString() + ",";
            //                CntElasticLock++;
            //            }
            //        }
            //    }

            //    ElasticLockMsg = "";
            //    if (CntElasticLock > 0)
            //        ElasticLockMsg = " Elastic consumption locking pending from IE Deptt  \n \n Style# " + ElasticLockStyle;
            //}

        }

        string FMsg = "";
        if (cnt_Lock > 0)
            FMsg = StrBud;

        if (cnt_Lock > 0 && CntThreadLock > 0)
            FMsg += "@" + ThreadLockMsg;

        if (cnt_Lock == 0 && CntThreadLock > 0)
            FMsg += ThreadLockMsg;

        if (FMsg == "" && CntElasticLock > 0)
            FMsg += ElasticLockMsg;

        if (FMsg != "" && CntElasticLock > 0)
            FMsg += "@" + ElasticLockMsg;


        if (MatType == "A" && FMsg == "")
        {
            //string sql = " Select   EO.KEY_NUMBER,S.STYLENO,S.id StyleID,min(EOD.PO_Confirm) PO_Confirm from EXPORT_ORDER EO left Join  EXPORT_ORDER_Detail EOD on EOD.KEY_NUMBER = EO.KEY_NUMBER ";
            //sql += "  Left Join Style S on EOD.Style = S.id where isnull(EO.ShippedStatus,0) = 0 and EO.KEY_NUMBER in  (Select item from dbo.split('" + Key_Numbers + "',',')) ";
            //sql += " and EOD.Style in  (Select item from dbo.split('" + StyleIds + "',',')) Group by EO.KEY_NUMBER,S.STYLENO,S.id ";

            string sql = "  Select EOD.KEY_NUMBER,S.STYLENO,S.id StyleID, min(EOD.PO_Confirm) PO_Confirm ";
            sql += " from   EXPORT_ORDER_Detail EOD ";
            sql += "         Left Join STYLE_SIZE_DELIVERY SSD on EOD.EDP_NUMBER = SSD.EDP_NUMBER ";
            sql += "         Left Join Style S on EOD.Style = S.id "; 
            sql += " where EOD.KEY_NUMBER in  (Select item from dbo.split('" + Key_Numbers + "', ','))  ";
            sql += "          and EOD.Style in  (Select item from dbo.split('" + StyleIds + "', ',')) ";
            sql += "          and SSD.Status <> 'Cancelled' and S.Buyer =  3282  ";
            sql += " Group by EOD.KEY_NUMBER,S.STYLENO,S.id ";
            sql += " having ISNULL(min(EOD.PO_Confirm), 0) = 0 ";

            // DataTable dtPO_Summary = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, sql).Tables[0];
            //if (dtPO_Summary.Rows.Count > 0)
            //{
            //    FMsg = "<b>Breakup confirmation pending</b> <br/>";
            //    //FMsg += "Please send a signed copy of the PO Summary report to rishma#richagroup.com.<br/><br/>";
            //    FMsg += "Please upload signed order summary (sign to upload ).<br/><br/>";
            //    FMsg += " You can download summary of ";
            //    foreach (DataRow row in dtPO_Summary.Rows)
            //    {
            //        FMsg += " <a href ='/Reports/ReportGetData.aspx?KeyNo=" + row["KEY_NUMBER"] + "&StyleID=" + row["StyleID"] + "&ReportName=BuyerOrder&Option=0&PrintCopy=0' target='_blank' > " + row["STYLENO"] + " </a>, ";
            //    }
            //    FMsg += " (pdf sign)";
            //}

        }
        else if (MatType == "F" && FMsg == "")
        {
            string sql = "   Select Ol.Key_Number from Ol_Material_Requirement Ol ";
            sql += " Left join Final_Cutting_Avg_Detail CD on Ol.Fab_Acc_ID = CD.Style_Ref_Id ";
            sql += " Left join Final_Cutting_Avg FA on FA.MasterId = CD.MasterId ";
            sql += "   Left Join Export_Order EO on OL.Key_Number = EO.KEY_NUMBER ";
            sql += " where OL.Key_Number in (Select item from dbo.Split('" + Key_Numbers + "', ','))   and isnull(EO.Exclude_Chk_Cad_Marker,0) = 0 and  Ol.MatType = 'F' and Fabric not in (1928) ";
            sql += "     and Fabric in  (Select item from dbo.Split('" + Fabrics + "', ','))   ";
            if(PrintIds != "")
                sql += "     and Ol.[Print] in  (Select item from dbo.Split('" + PrintIds + "', ','))   ";
            if (ColourIds != "")
                sql += "     and Ol.Colour in  (Select item from dbo.Split('" + ColourIds + "', ','))   ";
            if (QualityIds != "")
                sql += "     and Ol.Quality in  (Select item from dbo.Split('" + QualityIds + "', ','))   ";
            if (Edp_numbers != "")
                sql += "     and Ol.EDp_number in  (Select item from dbo.Split('" + Edp_numbers + "', ','))   ";
            if (process != "")
                sql += "     and Ol.Process in  (Select item from dbo.Split('" + process + "', ','))   ";
            sql += "     and isnull(FA.FileName,'') = ''  ";
            sql += " Group by Ol.Key_Number  ";
            DataTable dtPO_Summary = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, sql).Tables[0];
            if (dtPO_Summary.Rows.Count > 0)
            {
                FMsg = "<b>Cad Marker Attachment Pending</b> <br/>";
                //FMsg += "Please send a signed copy of the PO Summary report to rishma#richagroup.com.<br/><br/>";
                FMsg += "Please upload Cad Marker.<br/><br/>";
                foreach (DataRow row in dtPO_Summary.Rows)
                {
                    FMsg += " <a href ='javascript:void(0)' onclick=OpenCadMarker('" + row["KEY_NUMBER"] + "')   > Click here</a>  For Upload  ";
                }
                //  FMsg += " (pdf sign)";
            }

        }


        return FMsg;

    }
    #endregion

    #region Bind:BindTagPO
    [WebMethod]
    public static List<Dictionary<string, object>> BindTagPO(string ReqNo, string Compcode, string MatType, string Key_Numbers, string StyleIds)
    {
        DataTable dt = new DataTable();

        string str = " sp_BindPOTag '" + ReqNo + "','" + Compcode + "','" + Key_Numbers + "','" + StyleIds + "','" + MatType + "' ";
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

    #region Bind: Repeat Style
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindRepeatStyle_Cs(string BuyerId, string Req_No, string CompCode)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            string strbind = "";
            if (BuyerId == "0" || BuyerId == "")
                strbind = "Select Distinct Style DataId, Style DataValue From IContent Where Style <> '' And Buyer_ID In (Select Buyer From Req_Acc Where Req_no = '" + Req_No + "' And COmpCode = '" + CompCode + "' ) order by 1";
            else
                strbind = "Select Distinct Style DataId, Style DataValue From IContent Where Style <> '' And Buyer_ID = '" + BuyerId + "' order by 1";
            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon Style = new CCommon();
                    Style.DataId = dtrow["DataId"].ToString();
                    Style.DataValue = dtrow["DataValue"].ToString();
                    details.Add(Style);
                }
            }
        }
        return details.ToArray();
    }
    #endregion
}

