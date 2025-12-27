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

public partial class ExportOrder_Entry_Requsition_Fabric_Sample_Requisition : System.Web.UI.Page
{
    GGWebService ggService = new GGWebService();
    protected void Page_Load(object sender, EventArgs e)
    {
        string LoginCompCode = "", LoginCompname = "", LoginUserName = "", Company = "", Factory = "", SoftUserName = "", CompanyUnit = ""
           , PurchaseType = "2", compname = "", UserId = "0", MatType = "F";

        if (Session["CookieConnection"] != null)
        {
            LoginCompCode = Session["CookieConnection"].ToString();

            LoginCompname = System.Environment.MachineName + "-" + HttpContext.Current.Request.UserHostAddress;

            Company = Session["CompanyID"].ToString();
            Factory = Session["PrmisesID"].ToString();
            SoftUserName = Session["LoginName"].ToString();

            string[] UserNM = System.Security.Principal.WindowsIdentity.GetCurrent().Name.Split('\\');
            LoginUserName = UserNM[1];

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
        string OrderQtyIncRight = "0";

        dtt = ggService.GetPermissions("SAMPLEREQUISITION", SoftUserName);
        DataView DVreq = new DataView();
        DataView DVreqSave = new DataView();
        DataView DVreqOrderQty = new DataView();

        DVreq = dtt.DefaultView;
        DVreqSave = dtt.DefaultView;
        DVreqOrderQty = dtt.DefaultView;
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

        DVreqOrderQty.RowFilter = "PermissionName = 'ORDERQTYINC' ";

        if (DVreqOrderQty.Count > 0)
        {
            OrderQtyIncRight = "1";
        }
        string ActualDate = RetActualDate(DateTime.Now.ToString("dd-MMM-yyyy"));


        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + LoginCompCode + "','" + LoginCompname + "','" + LoginUserName + "','" + Company + "' ,'" + Factory + "','" + SoftUserName + "' ,'" + PurchaseType + "' ,'" + UserId + "','" + MatType + "','" + compname + "' ,'" + CompanyUnit + "'  ,'" + PrintRight + "','" + SaveRight + "' ,'" + OrderQtyIncRight + "','" + ActualDate + "'  );", true);
    }
    #region Generate Challan No
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GenerateReqNo(string CompCode, string PurchaseType, string process, string MatType, string Req_date)
    {
        string str = String.Empty;
        string NewReqNO = String.Empty;
        str = "Select dbo.OL_Fun_GenerateSampleReQNo('" + CompCode + "','" + PurchaseType + "','" + process + "','" + MatType + "','" + Req_date + "')";
        NewReqNO = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
        return NewReqNO;
    }
    #endregion
    #region All DropDown Bind
    #region Bind:Buyer
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindBuyer(string SelProcess, string SelPurchaseType, string Compcode, string MatType)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            string strbind = "Ol_BindAllSampleReq '" + MatType + "','" + SelProcess + "','" + SelPurchaseType + "','" + Compcode + "',0,0,1";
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
    #region Bind:Style
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindStyle(string SelProcess, string SelPurchaseType, string Compcode, string MatType, string BuyerId)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            string strbind = "Ol_BindAllSampleReq '" + MatType + "','" + SelProcess + "','" + SelPurchaseType + "','" + Compcode + "','" + BuyerId + "',0,2";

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
    #region Bind:Key  Number
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindKeyNumber(string SelProcess, string SelPurchaseType, string Compcode, string MatType, string BuyerId, string StyleId)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            string strbind = "Ol_BindAllSampleReq '" + MatType + "','" + SelProcess + "','" + SelPurchaseType + "','" + Compcode + "','" + BuyerId + "',2";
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
    #region Bind:Item
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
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
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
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
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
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
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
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
    #region Bind:Width
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindWidth(string Fabric, string Quality)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            string strbind = "Select id DataId, Width DataValue from fabricWidth where Fabric='" + Fabric + "' and Quality='" + Quality + "'";
            strbind += " Order by Width ";

            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon Style = new CCommon();
                    Style.DataId = dtrow["DataValue"].ToString();
                    Style.DataValue = dtrow["DataValue"].ToString();

                    details.Add(Style);
                }
            }
        }
        return details.ToArray();
    }
    #endregion
    #region Bind:UOM
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindUOM(string MatType)
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strbind = "";
            if (MatType == "F")
                strbind = "Select id DataId, UNITS DataValue from UNIT where MatType='B'";
            else
                strbind = "Select id DataId, UNITS DataValue from UNIT where isnull(MatType,'')<>'F'";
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
                    strbind += " where MatType='F' and Compcode='" + newCompcode + "' and PurchaseType=" + PurchaseType + "     ORDER BY User_Display_Name  else";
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
                    strbind += " where MatType='A' and Compcode='" + Compcode + "' and PurchaseType=" + PurchaseType + "    ORDER BY User_Display_Name   else";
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
            }

            else if (MatType == "A")
            {
                strbind = " Select Distinct M.ID DataId, M.Name DataValue  From Pty_Mt M Left Join Pty_Mt_type   S On M.ID = S.PTY_MTID Left Join Jobberpro J On M.ID = J.ptyname ";
                strbind += " WHERE M.[TYPE]<>'NOT IN USE' and PImport=1 and (M.TYPE = 'Accessory Supplier' Or S.TYPE = 'Accessory Supplier') and M.PImport=1 Order By M.Name";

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
    public class CCommon
    {

        public string DataId { get; set; }
        public string DataValue { get; set; }
        public string Title { get; set; }

        public string FabricType { get; set; }
        public string PurchaseType { get; set; }
        public string PO_From { get; set; }
        public string Del_At { get; set; }
        public string Sample_Type { get; set; }
        public string Buyer { get; set; }
        public string Style { get; set; }
        public string Key_Number { get; set; }
        public string POCoordinator { get; set; }
        public string Merchandiser { get; set; }
        public string BigRemark { get; set; }

    }
    #endregion
    #region Save Record
    [WebMethod]
    public static string SaveRecord(GridJdata[] GridJdata,
                    string ReqNo, string ReqDate, string CompCode, string CUserName,
                    string SoftUserName, string Factory, string Company, string CompName, string PurchaseType, string POFrom, string DelAt,
                    string POCoordinator, string Remark, string FabricType, string Status, string Mode, string MatType,
                    string CompanyName, string CompanyUnit, string BuyerId, string StyleId, string KeyNumber, string SamplingType, string Merchandiser, string CheckEdit
        )
    {

        var TranNo = "";
        int ret = 0;
        try
        {
            if (BuyerId == "0" || BuyerId == "")
                return ReqNo + "$" + "3333".ToString();

            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            conn.Open();

            string ReqM = "";
            if (Mode == "0" && CheckEdit == "0")
            {

                ReqNo = GenerateReqNo(CompCode, PurchaseType, FabricType, MatType, ReqDate);

                try
                {

                    if (MatType == "F")
                    {
                        ReqM = " insert into Req_Acc_Fab_M(Req_No,[Type],CompCode)  ";
                        ReqM += "  values('" + ReqNo + "','Fabric','" + CompCode + "')   ";
                    }
                    else
                    {
                        ReqM = " insert into Req_Acc_Fab_M(Req_No,[Type],CompCode)  ";
                        ReqM += "  values('" + ReqNo + "','Accessory','" + CompCode + "')   ";
                    }

                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, ReqM).ToString();
                }
                catch
                {
                    ReqNo = GenerateReqNo(CompCode, PurchaseType, FabricType, MatType, ReqDate);

                    if (MatType == "F")
                    {
                        ReqM = " insert into Req_Acc_Fab_M(Req_No,[Type],CompCode)  ";
                        ReqM += "  values('" + ReqNo + "','Fabric','" + CompCode + "')   ";
                    }
                    else
                    {
                        ReqM = " insert into Req_Acc_Fab_M(Req_No,[Type],CompCode)  ";
                        ReqM += "  values('" + ReqNo + "','Accessory','" + CompCode + "')   ";
                    }

                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, ReqM).ToString();

                }
            }
            else if (CheckEdit == "1")
            {
                if (MatType == "F")
                {
                    ReqM = " if not exists(Select * from Req_Acc_Fab_M where Req_no='" + ReqNo + "' and CompCode='" + CompCode + "' and [Type]='Fabric')";
                    ReqM += "  Begin ";
                    ReqM += " insert into Req_Acc_Fab_M(Req_No,[Type],CompCode)  ";
                    ReqM += "  values('" + ReqNo + "','Fabric','" + CompCode + "')   ";
                    ReqM += "End ";
                }
                else
                {
                    ReqM = " if not exists(Select * from Req_Acc_Fab_M where Req_no='" + ReqNo + "' and CompCode='" + CompCode + "' and [Type]='Accessory')";
                    ReqM += "  Begin ";
                    ReqM += " insert into Req_Acc_Fab_M(Req_No,[Type],CompCode)  ";
                    ReqM += "  values('" + ReqNo + "','Accessory','" + CompCode + "')   ";
                    ReqM += "End ";
                }

                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, ReqM).ToString();
            }


            using (SqlTransaction trans = conn.BeginTransaction(IsolationLevel.ReadUncommitted))
            {
                string StrLog = "";

                if (MatType == "F")
                    StrLog = " Select ISNULL(Max(TranNo),0) +1 from req_Fab_Log";
                else
                    StrLog = " Select ISNULL(Max(TranNo),0) +1 from req_Acc_Log";
                TranNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrLog).ToString();
                
                try
                {
                    StrLog = "OL_CreateReq_Log '" + MatType + "','" + ReqNo + "','" + CompCode + "','" + CompName + "','" + CUserName + "','Before'," + TranNo + "";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrLog).ToString();
                }
                catch { }

                try
                {

                    foreach (GridJdata row in GridJdata.ToList())
                    {
                        SqlParameter[] paramsToStore = new SqlParameter[38];

                        paramsToStore[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                        paramsToStore[0].Value = (KeyNumber == "0" ? "" : KeyNumber);

                        paramsToStore[1] = new SqlParameter("@Style", SqlDbType.Int);
                        paramsToStore[1].Value = StyleId;

                        paramsToStore[2] = new SqlParameter("@FabricId", SqlDbType.Int);
                        paramsToStore[2].Value = int.Parse(row.FabricId == "" ? "0" : row.FabricId);

                        paramsToStore[3] = new SqlParameter("@PrintId", SqlDbType.Int);
                        paramsToStore[3].Value = int.Parse(row.PrintId == "" ? "0" : row.PrintId);

                        paramsToStore[4] = new SqlParameter("@ColourId", SqlDbType.Int);
                        paramsToStore[4].Value = int.Parse(row.ColourId == "" ? "0" : row.ColourId);

                        paramsToStore[5] = new SqlParameter("@QualityId", SqlDbType.Int);
                        paramsToStore[5].Value = int.Parse(row.QualityId == "" ? "0" : row.QualityId);

                        paramsToStore[6] = new SqlParameter("@Process", SqlDbType.VarChar);
                        paramsToStore[6].Value = row.Process;

                        paramsToStore[7] = new SqlParameter("@UOM", SqlDbType.Int);
                        paramsToStore[7].Value = int.Parse(row.UOMId == "" ? "0" : row.UOMId);

                        paramsToStore[8] = new SqlParameter("@TotalRequired", SqlDbType.Float);
                        paramsToStore[8].Value = Math.Round(float.Parse(row.OrderQty == "" ? "0" : row.OrderQty), 3);

                        paramsToStore[9] = new SqlParameter("@Width", SqlDbType.Float);
                        paramsToStore[9].Value = int.Parse(row.Width == "" ? "0" : row.Width);

                        paramsToStore[10] = new SqlParameter("@FabricType", SqlDbType.VarChar);
                        paramsToStore[10].Value = FabricType;

                        paramsToStore[11] = new SqlParameter("@PurchaseType", SqlDbType.VarChar);
                        paramsToStore[11].Value = PurchaseType;

                        paramsToStore[12] = new SqlParameter("@Remarks", SqlDbType.VarChar);
                        paramsToStore[12].Value = row.Remarks;

                        paramsToStore[13] = new SqlParameter("@Compcode", SqlDbType.VarChar);
                        paramsToStore[13].Value = CompCode;

                        paramsToStore[14] = new SqlParameter("@Delv_At", SqlDbType.VarChar);
                        paramsToStore[14].Value = DelAt;

                        paramsToStore[15] = new SqlParameter("@BuyerId", SqlDbType.Int);
                        paramsToStore[15].Value = BuyerId;

                        paramsToStore[16] = new SqlParameter("@Req_No", SqlDbType.VarChar);
                        paramsToStore[16].Value = ReqNo;

                        paramsToStore[17] = new SqlParameter("@Vendor", SqlDbType.Int);
                        paramsToStore[17].Value = row.VendorId;

                        paramsToStore[18] = new SqlParameter("@userRemarks", SqlDbType.VarChar);
                        paramsToStore[18].Value = Remark;

                        paramsToStore[19] = new SqlParameter("@Status", SqlDbType.VarChar);
                        paramsToStore[19].Value = Status;

                        paramsToStore[20] = new SqlParameter("@UniqueId", SqlDbType.Int);
                        paramsToStore[20].Value = 0;

                        paramsToStore[21] = new SqlParameter("@ReqDate", SqlDbType.VarChar);
                        paramsToStore[21].Value = ReqDate;

                        paramsToStore[22] = new SqlParameter("@SoftUserName", SqlDbType.VarChar);
                        paramsToStore[22].Value = SoftUserName;

                        paramsToStore[23] = new SqlParameter("@CUserName", SqlDbType.VarChar);
                        paramsToStore[23].Value = CUserName;

                        paramsToStore[24] = new SqlParameter("@Factory", SqlDbType.VarChar);
                        paramsToStore[24].Value = Factory;

                        paramsToStore[25] = new SqlParameter("@Company", SqlDbType.VarChar);
                        paramsToStore[25].Value = Company;

                        paramsToStore[26] = new SqlParameter("@CompName", SqlDbType.VarChar);
                        paramsToStore[26].Value = CompName;

                        paramsToStore[27] = new SqlParameter("@POFrom", SqlDbType.VarChar);
                        paramsToStore[27].Value = POFrom;

                        paramsToStore[28] = new SqlParameter("@POCoordinator", SqlDbType.VarChar);
                        paramsToStore[28].Value = POCoordinator;

                        paramsToStore[29] = new SqlParameter("@Mode", SqlDbType.Int);
                        paramsToStore[29].Value = Mode;

                        paramsToStore[30] = new SqlParameter("@MatType", SqlDbType.Char);
                        paramsToStore[30].Value = MatType;

                        paramsToStore[31] = new SqlParameter("@ReqId", SqlDbType.Int);
                        paramsToStore[31].Value = row.ReqId;

                        paramsToStore[32] = new SqlParameter("@DelFlag", SqlDbType.Int);
                        paramsToStore[32].Value = row.DelFlag;

                        paramsToStore[33] = new SqlParameter("@SamplingType", SqlDbType.Int);
                        paramsToStore[33].Value = SamplingType;

                        paramsToStore[34] = new SqlParameter("@Merchandiser", SqlDbType.VarChar);
                        paramsToStore[34].Value = Merchandiser;

                        paramsToStore[35] = new SqlParameter("@WithFab", SqlDbType.VarChar);
                        paramsToStore[35].Value = row.WithFab;

                        paramsToStore[36] = new SqlParameter("@ThreadType", SqlDbType.VarChar);
                        paramsToStore[36].Value = row.ThreadType;

                        paramsToStore[37] = new SqlParameter("@BlankCheck", SqlDbType.Int);
                        paramsToStore[37].Value = CheckEdit;

                        string CurrReqId = "0";

                        CurrReqId = SqlHelper.ExecuteScalar(trans, CommandType.StoredProcedure, "OL_SPInsertSamplingRequisition", paramsToStore).ToString();
                        if (CurrReqId != "0")
                        {
                            ret += 1;
                        }

                    }

                    trans.Commit();
                    conn.Close();
                    string strDelMF = "";
                    if (MatType == "F")
                    {
                        strDelMF = "if Not exists(Select * from Req_Fab where Req_no='" + ReqNo + "' and Compcode='" + CompCode + "')  Begin";
                        strDelMF += " delete  Req_Acc_Fab_M where Req_no='" + ReqNo + "' and Compcode='" + CompCode + "' and [Type]='Fabric'";
                        strDelMF += " End";
                    }
                    else
                    {
                        strDelMF = "if Not exists(Select * from Req_Acc where Req_no='" + ReqNo + "' and Compcode='" + CompCode + "')  Begin";
                        strDelMF += " delete  Req_Acc_Fab_M where Req_no='" + ReqNo + "' and Compcode='" + CompCode + "' and [Type]='Accessory'";
                        strDelMF += " End";
                    }

                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strDelMF);


                    try
                    {
                        StrLog = "OL_CreateReq_Log '" + MatType + "','" + ReqNo + "','" + CompCode + "','" + CompName + "','" + CUserName + "','After'," + TranNo + "";
                        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrLog).ToString();
                    }
                    catch { }

                }
                catch (Exception ex)
                {
                    Console.Write(ex.ToString());
                    trans.Rollback();
                    conn.Close();
                    ret = 0;
                }
            }

        }
        catch
        {
        }
        return ReqNo + "$" + ret.ToString();
    }
    public class GridJdata
    {
        public string FabricId { get; set; }
        public string PrintId { get; set; }
        public string ColourId { get; set; }
        public string QualityId { get; set; }
        public string VendorId { get; set; }
        public string UOMId { get; set; }
        public string Width { get; set; }
        public string OrderQty { get; set; }
        public string Remarks { get; set; }
        public string Process { get; set; }
        public string WithFab { get; set; }
        public string ReqId { get; set; }
        public string DelFlag { get; set; }
        public string ThreadType { get; set; }
    }

    #endregion
    #region Bind:Bind Edit Requisition
    [WebMethod]
    public static List<Dictionary<string, object>> BindSearchRequisition(string Compcode, string UserId, string ReqNo, string Bind, string MatType, string StyleNo)
    {
        DataTable dt = new DataTable();
        string str = "OL_SPBindEditSampleRequisition '" + UserId + "','" + ReqNo.Trim() + "','" + Compcode + "','" + MatType + "','" + Bind + "','" + StyleNo + "'";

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
    #region Bind:Editable fields
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindEditableFields(string Req_No, string Compcode, string MatType)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            string strbind = "OL_SPBindEditSampleRequisition 0,'" + Req_No + "','" + Compcode + "','" + MatType + "',1,''";

            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {


                    CCommon Style = new CCommon();

                    Style.FabricType = dtrow["FabricType"].ToString();
                    Style.PurchaseType = dtrow["PurchaseType"].ToString();
                    Style.PO_From = dtrow["PO_From"].ToString();
                    Style.Del_At = dtrow["Del_At"].ToString();
                    Style.Sample_Type = dtrow["Sample_Type"].ToString();
                    Style.Buyer = dtrow["BuyerId"].ToString();
                    Style.Style = dtrow["StyleId"].ToString();
                    Style.Key_Number = dtrow["Key_Number"].ToString();
                    Style.POCoordinator = dtrow["Po_Coordinator"].ToString();
                    Style.Merchandiser = dtrow["Merchandiser"].ToString();
                    Style.BigRemark = dtrow["BigRemark"].ToString();
                    details.Add(Style);
                }
            }
        }
        return details.ToArray();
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
                strbind += " where Compcode='" + Compcode + "'  and Order_type='St' and Web_flag=1 Group by P.id,P.Alias Order by 2";
            }
            else
            {
                strbind = "Select P.id DataId,P.Alias DataValue from Req_Fab R Left Join Pty_Mt P on R.Buyer=P.Id ";
                strbind += " where Compcode='" + Compcode + "'  and Order_type='St' and Web_flag=1 Group by P.id,P.Alias Order by 2";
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
                strbind += " where Compcode='" + Compcode + "' and R.Buyer='" + BuyerId + "'  and Order_type='St' and Web_flag=1 Group by S.id,S.Styleno Order by 2";
            }
            else
            {
                strbind = "Select S.id DataId,S.Styleno DataValue from Req_Fab R Left Join Style S on R.Style=S.Id ";
                strbind += " where Compcode='" + Compcode + "' and R.Buyer='" + BuyerId + "'  and Order_type='St' and Web_flag=1 Group by S.id,S.Styleno Order by 2";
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
                strbind += " where Compcode='" + Compcode + "' and Style='" + StyleIds + "' and Order_type='St' and Web_flag=1 Group by R.Key_Number Order by 1";
            }
            else
            {
                strbind = "Select R.Key_Number from Req_Fab R  ";
                strbind += " where Compcode='" + Compcode + "'  and Style='" + StyleIds + "'  and Order_type='St' and Web_flag=1 Group by R.Key_Number Order by 1";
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
                //  strbind = " Select Key_number,Req_No,Case when max(QtyApproval)=7    then '1' else '0' end 'Locked'  ";
                strbind = " Select Key_number,Req_No,'0' 'Locked'  ";
                strbind += "    into #TempReq  ";
                strbind += " from Req_Acc where  Compcode='" + Compcode + "' and  style in('" + Style + "') and Order_Type='St' ";
                if (Key_Number != "")
                    strbind += " and  Key_Number in('" + Key_Number + "')  ";
                strbind += "  Group by Key_number,Req_No ";

                strbind += " Select Distinct  STUFF(( SELECT ',' + Req_No FROM #TempReq T1 where Locked='1' group by T1.Req_No FOR XML PATH('')), 1, 1, '') LockedReq ";
                strbind += " ,STUFF((SELECT ',' + Req_No FROM #TempReq T2 where Locked='0' group by T2.Req_No FOR XML PATH('')), 1, 1, '')  NormalReq from #TempReq M";

            }
            else
            {
                //strbind = " Select Key_number,Req_No,Case when max(QtyApproval)=7 or (isnull(max(Width),0) <>isnull(max(ACP_Width),0))    ";
                //strbind += "  or Isnull(max(ACP_Width_Confirm), '')='N' then '1' else '0' end 'Locked'  into #TempReq  ";
                strbind = " Select Key_number,Req_No,   ";
                strbind += "  '0' 'Locked'  into #TempReq  ";

                strbind += " from Req_Fab where  Compcode='" + Compcode + "' and  style in('" + Style + "')  and Order_Type='St' ";
                if (Key_Number != "")
                    strbind += " and  Key_Number in('" + Key_Number + "')  ";

                strbind += "  Group by Key_number,Req_No ";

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
    #region Check Requisition Lock
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CheckReqLock(string Compcode, string ReqNo, string MatType)
    {
        string CheckReqstr = "";
        //   string str = "";
        //   string CountRec = "0";
        int CountReq = 0;
        string AlertMsg = "";

        if (MatType == "F")
        {
            CheckReqstr = "select count(*) Count from Req_Fab where Req_No='" + ReqNo + "' and Compcode='" + Compcode + "' ";
            // str = "select count(*) Count from Req_Fab where Req_No='" + ReqNo + "' and QtyApproval=7";
        }
        else
        {
            CheckReqstr = "select count(*) Count from Req_Acc where Req_No='" + ReqNo + "' and Compcode='" + Compcode + "' ";
            // str = "select count(*) Count from Req_Acc where Req_No='" + ReqNo + "' and QtyApproval=7";
        }

        CountReq = int.Parse(SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, CheckReqstr).ToString());
        if (CountReq > 0)
        {
            // CountRec = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
        }
        else
        {
            return "Please check.  Requisition No. ( " + ReqNo + " ) not found !";
        }

        //if (CountRec == "0")
        //{
        //    if (MatType == "A")
        //    {
        //        return "";
        //    }

        //    if (MatType == "F")
        //    {
        //        str = "Select Distinct Req_NO, isnull(Width,0) Width,isnull(ACP_Width,0) ACP_Width,Isnull(ACP_Width_Confirm, '')  ACP_Width_Confirm ";
        //        str += " ,case when isnull(ProcessWF,'')=''  then Process else isnull(ProcessWF,'')   end Process From Req_Fab ";
        //        str += "  Where CompCode = '" + Compcode + "'   and UOM<>5";
        //        str += "  And Req_no = '" + ReqNo + "'";
        //    }

        //    DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        //    if (dt.Rows.Count > 0)
        //    {
        //        if ((dt.Rows[0]["ACP_Width_Confirm"].ToString() != "Y" || (dt.Rows[0]["Width"].ToString() != "" && dt.Rows[0]["ACP_Width"].ToString() != "" && dt.Rows[0]["Width"].ToString() != dt.Rows[0]["ACP_Width"].ToString())) && dt.Rows[0]["Process"].ToString() != "Grey")
        //        {
        //            AlertMsg = "Requisition NO ( " + ReqNo + " )  Are Pending For Confirmation of Cuttable Width.\n\n Width:-" + dt.Rows[0]["Width"].ToString() + " \n";
        //            AlertMsg += " ACP Width :- " + dt.Rows[0]["ACP_Width"].ToString();

        //        }
        //        else if (dt.Rows[0]["Width"].ToString() == "")
        //        {
        //            AlertMsg = "Requisition NO ( " + ReqNo + " )  Are Pending For Confirmation of Cuttable Width. \n\n";
        //            AlertMsg += " ACP Width :- " + dt.Rows[0]["ACP_Width"].ToString();
        //        }
        //        else if (dt.Rows[0]["ACP_Width"].ToString() == "")
        //        {
        //            AlertMsg = "Requisition NO ( " + ReqNo + " )  Are Pending For Confirmation of Cuttable Width.\n\n Width:-" + dt.Rows[0]["Width"].ToString() + " ";
        //        }
        //    }
        //}
        //else
        //{
        //    AlertMsg = "Given Below Requisition  ( " + ReqNo + " ) Are Locked Due To (Extra %).";
        //}
        return AlertMsg;
    }
    #endregion
    #region Check Duplicate Requisition
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CheckRequisition(string Req_No, string ReqType, string Compcode, string Req_Date, string MatType)
    {
        string RetVal = "0", ActualDate = "";

        DataTable dt = new DataTable();

        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strbind = "OL_CheckBlakReqNo '" + Req_No + "','" + Req_Date + "','" + ReqType + "','" + Compcode + "','" + MatType + "'";

            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    RetVal = dt.Rows[0][0].ToString();
                }
                else
                {
                    RetVal = "";
                    if (RetVal == "")
                    {
                        ActualDate = RetActualDate(Req_Date);
                    }
                }



            }
        }
        return RetVal + '$' + ActualDate;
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

    #region Bind: Get MAx Allowed Ordered Qty
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static float _GetMaxAllowedQty(string MatType, string Compcode, string Item)
    {

        float Max_AllowedQty = 0;
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            string strbind = "";
            if (MatType == "A")
            {
                strbind = "Select  isnull(Max_AllowedQty,0) Max_AllowedQty from Accessory where id=" + Item + " ";

            }
            else
            {
                strbind = "Select  isnull(Max_AllowedQty,0) Max_AllowedQty from Fabric where id=" + Item + " ";
            }

            Max_AllowedQty = float.Parse(SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strbind).ToString());

        }
        return Max_AllowedQty;
    }
    #endregion
}
