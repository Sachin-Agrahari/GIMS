using DataAccess;
using EntityClass;
using GIMS.Models;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
//using System.Windows.Forms;

public partial class Purchase_POEntry_AccPurchaseOrder : System.Web.UI.Page
{
   
    #region Load EVent
    GGWebService ggService = new GGWebService();
    protected void Page_Load(object sender, EventArgs e)
    {
        string Knits_Flag = "";////This is used for knighting/Woven etc 0 For kniting 1 Woven        
        string MatType = "";
        string Company = "0";
        string Factory = "0";
        string Username = "";
        string CompCode = "";
        string Compname = "";
        string POType = "BO";
        string StockPO = "N";
        string UserId = "0";
        string MOQBreakup = "0";

        if (!IsPostBack)
        {

        }

        if (Request.QueryString["Knits_Flag"] != null)
            Knits_Flag = Request.QueryString["Knits_Flag"].ToString();

        if (Request.QueryString["MatType"] != null)
            MatType = Request.QueryString["MatType"].ToString();
        if (Request.QueryString["POType"] != null)
            POType = Request.QueryString["POType"].ToString();

        if (Request.QueryString["StockPO"] != null)
            StockPO = Request.QueryString["StockPO"].ToString();

        Company = Session["CompanyID"].ToString();
        Factory = Session["PrmisesID"].ToString();
        Username = Session["LoginName"].ToString();
        Compname = HttpContext.Current.Request.UserHostAddress;
        CompCode = Session["CookieConnection"].ToString();
        UserId = Session["UID"].ToString();

        // if ( Username != "PARMINDER")
        //    Response.Redirect("Validate.aspx");

        string ret = "0";
        string str = " Delete from Grn_Acc_Reuse_Buffer where ";
        str += " IPAddress='" + HttpContext.Current.Request.UserHostAddress + "' ";
        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        string PrintRights = "0", SaveRights = "0", IssueRights = "0";
        DataTable dtt = ggService.GetPermissions("PO", Username);
        DataView DVPrint = new DataView();
        DVPrint = dtt.DefaultView;
        DVPrint.RowFilter = "PermissionName = 'ACC_PRINT' ";
        if (DVPrint.Count > 0)
        {
            PrintRights = "1";
        }

        DataView DVSave = new DataView();
        DVSave = dtt.DefaultView;
        DVSave.RowFilter = "PermissionName = 'ACC_SAVE' ";
        if (DVSave.Count > 0)
        {
            SaveRights = "1";
        }

        DataView DVIssue = new DataView();
        DVIssue = dtt.DefaultView;
        DVIssue.RowFilter = "PermissionName = 'ACC_ISSUE' ";
        if (DVIssue.Count > 0)
        {
            IssueRights = "1";
        }

        DVIssue = dtt.DefaultView;
        DVIssue.RowFilter = "PermissionName = 'ACC_MOQBREAKUP' ";
        if (DVIssue.Count > 0)
        {
            MOQBreakup = "1";
        }


        //SaveRights = "0";
        //  IssueRights = "0"; 
        string ActualDate = RetActualDate(DateTime.Now.ToString("dd-MMM-yyyy"));

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + Knits_Flag + "','" + CompCode + "','" + MatType
            + "','" + StockPO + "','" + Company + "','" + Factory + "','" + Username + "','" + Compname + "','" + POType + "','" + UserId
            + "','" + PrintRights + "','" + SaveRights + "','" + ActualDate + "','" + IssueRights + "','" + MOQBreakup + "' );", true);



    }
    #endregion
    #region Generate PO NO
    [WebMethod]
    public static string GeneratePONo(string Process, string PurchaseType, string Compcode, string Knits_Flag, string PurchaseStatus, string MatType, string StockType, string Date)
    {

        string str = String.Empty;
        string NewPONo = String.Empty;
        str = "Select dbo.ol_GenratePO_No('" + Process + "','" + PurchaseType + "','" + Compcode + "','" + Knits_Flag + "','" + PurchaseStatus + "','" + MatType + "','" + StockType + "','" + Date + "')";
        NewPONo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();


        return NewPONo;

    }
    #endregion

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static tblPTY_MT BindPartyDetail(int partyid)
    {
        PTY_MTData objpty = new PTY_MTData();
        return objpty.GetPartyDetail(partyid);
    }

    #region Bind Party
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CParty[] BindParty(string PurchaseType, string Mattype, string StockType)
    {
        DataTable dt = new DataTable();
        List<CParty> details = new List<CParty>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strbind = "";
            if (StockType == "N")
                strbind = "OL_SP_BindParty '" + PurchaseType + "','" + Mattype + "'";
            else
                strbind = "Select id,Alias Party from PTY_MT where Alias like '%Stock%' and Id in(338)"; //2516 DeadStock Remove BY Dillip and Pawan sir

            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CParty Party = new CParty();
                    Party.id = dtrow["id"].ToString();
                    Party.Party = dtrow["Party"].ToString();

                    details.Add(Party);
                }
            }
        }
        return details.ToArray();
    }
    public class CParty
    {
        public string id { get; set; }
        public string Party { get; set; }
    }
    #endregion
    #region Bind Po Coordinator
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCordinator[] BindPOCordinator(string MatType, string PoCoordiantor, string Compcode, string PurchaseType)
    {
        DataTable dt = new DataTable();
        List<CCordinator> details = new List<CCordinator>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            //  string strbind = "OL_SP_FabricPOCordinator '" + UserId + "','" + MatType + "'";

            string strbind = "OL_SP_FabricPOCordinator '" + MatType + "','" + PoCoordiantor + "','" + Compcode + "','" + PurchaseType + "'";
            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCordinator Cordinator = new CCordinator();
                    Cordinator.id = dtrow["DataId"].ToString();
                    Cordinator.UserName = dtrow["DataValue"].ToString();

                    details.Add(Cordinator);
                }
            }
        }
        return details.ToArray();
    }
    public class CCordinator
    {
        public string id { get; set; }
        public string UserName { get; set; }
    }
    #endregion
    #region Bind Common DropDown Accessory
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommonDDDL[] BindCommonDropDown(string Bind, string Accessory, string FabricType, string Buyer, string style, string Size, string POType)
    {
        DataTable dt = new DataTable();
        List<CCommonDDDL> details = new List<CCommonDDDL>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strbind = "OL_SPBindPOAllDropDownAcc '" + Bind + "','" + Accessory + "','" + FabricType + "','" + Buyer + "','" + style + "','" + Size + "','" + POType + "'";
            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);


                //CommonDDL.Dataid = "0";
                //CommonDDL.DataValue = "";
                //CommonDDL.Title = "";
                //details.Add(CommonDDL);

                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommonDDDL CommonDDL = new CCommonDDDL();
                    CommonDDL.Dataid = dtrow["DataId"].ToString();
                    CommonDDL.DataValue = dtrow["Datavalue"].ToString();
                    CommonDDL.Title = dtrow["Title"].ToString();

                    details.Add(CommonDDL);
                }
            }
        }
        return details.ToArray();
    }
    public class CCommonDDDL
    {
        public string Dataid { get; set; }
        public string DataValue { get; set; }
        public string Title { get; set; }
    }
    #endregion
    #region Bind Common DropDown
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommonDDDL[] BindCommonDropDownFab(string Bind, string Fabric, string FabricType, string Buyer, string style, string Quality, string POType)
    {
        DataTable dt = new DataTable();
        List<CCommonDDDL> details = new List<CCommonDDDL>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strbind = "OL_SPBindPOAllDropDown '" + Bind + "','" + Fabric + "','" + FabricType + "','" + Buyer + "','" + style + "','" + Quality + "','" + POType + "'";
            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                CCommonDDDL CommonDDL = new CCommonDDDL();
                //CommonDDL.Dataid = "0";
                //CommonDDL.DataValue = "--";
                //CommonDDL.Title = "";

                //details.Add(CommonDDL);

                foreach (DataRow dtrow in dt.Rows)
                {
                    CommonDDL = new CCommonDDDL();
                    CommonDDL.Dataid = dtrow["DataId"].ToString();
                    CommonDDL.DataValue = dtrow["Datavalue"].ToString();
                    CommonDDL.Title = dtrow["Title"].ToString();

                    details.Add(CommonDDL);
                }
            }
        }
        return details.ToArray();
    }

    #endregion
    #region Bind Type
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CColour[] BindType(string Search, string IDVal)
    {
        DataTable dt = new DataTable();
        List<CColour> details = new List<CColour>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            if ((IDVal == "0" || IDVal == "") && Search.Trim() == "")
                str = "Select top 100 id,[Type] from [Type] order by [Type]";
            else if (Search.Trim() == "" && (IDVal != "0" || IDVal != ""))
            {
                str = " Select * from ( Select top 10  id,[Type] from [Type] union Select  id,[Type] from [Type] where id='" + IDVal + "' ) P order by 2 ";
            }
            else if (Search.Trim() != "")
                str = "Select  id,[Type] from [Type]  where [Type] like '" + Search + "%' order by [Type]";
            else
            {
                str = "Select  id,[Type] from [Type]  order by [Type]";
            }

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                CColour LType = new CColour();
                LType.DataId = "0";
                LType.DataValue = "";

                details.Add(LType);

                foreach (DataRow dtrow in dt.Rows)
                {
                    LType = new CColour();
                    LType.DataId = dtrow["id"].ToString();
                    LType.DataValue = dtrow["Type"].ToString();

                    details.Add(LType);
                }
            }
        }
        return details.ToArray();
    }

    #endregion
    #region Bind Colour
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CColour[] BindColour(string Search, string IDVal)
    {
        DataTable dt = new DataTable();
        List<CColour> details = new List<CColour>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";

            if ((IDVal == "0" || IDVal == "") && Search.Trim() == "")
                str = "Select  top 100 id,name Colour from [Colour] order by name";

            else if (Search.Trim() == "" && (IDVal != "0" || IDVal != ""))
            {
                str = " Select * from ( Select top 10  id,name Colour from [Colour] union Select  id,name Colour from  [Colour]  where id='" + IDVal + "' ) P order by 2 ";
            }
            else if (Search.Trim() != "")
                str = "Select  id,name Colour from [Colour]  where name like '" + Search + "%' order by name";
            else
            {
                str = "Select  id,name Colour from [Colour]  order by name";
            }


            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                CColour LColour = new CColour();
                LColour.DataId = "0";
                LColour.DataValue = " ";
                details.Add(LColour);

                foreach (DataRow dtrow in dt.Rows)
                {
                    LColour = new CColour();
                    LColour.DataId = dtrow["id"].ToString();
                    LColour.DataValue = dtrow["Colour"].ToString();

                    details.Add(LColour);
                }
            }
        }
        return details.ToArray();
    }
    public class CColour
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }
    }
    #endregion
    #region Bind Purchase type
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CPurchaseType[] BindPurchaseType()
    {
        DataTable dt = new DataTable();
        List<CPurchaseType> details = new List<CPurchaseType>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";

            str = "Select * from Purchase_type order by  Purchase_type";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CPurchaseType LPurchaseType = new CPurchaseType();
                    LPurchaseType.id = dtrow["id"].ToString();
                    LPurchaseType.Purchase_type = dtrow["Purchase_type"].ToString();

                    details.Add(LPurchaseType);
                }
            }
        }
        return details.ToArray();
    }
    public class CPurchaseType
    {
        public string id { get; set; }
        public string Purchase_type { get; set; }
    }
    #endregion
    #region Bind Purchase Status
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CPurchaseStatus[] BindPurchaseStatus()
    {
        DataTable dt = new DataTable();
        List<CPurchaseStatus> details = new List<CPurchaseStatus>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";

            str = "Select id,PurchaseStatus from fabpurstat order by PurchaseStatus";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CPurchaseStatus LPurchaseStatus = new CPurchaseStatus();
                    LPurchaseStatus.id = dtrow["id"].ToString();
                    LPurchaseStatus.PurchaseStatus = dtrow["PurchaseStatus"].ToString();

                    details.Add(LPurchaseStatus);
                }
            }
        }
        return details.ToArray();
    }
    public class CPurchaseStatus
    {
        public string id { get; set; }
        public string PurchaseStatus { get; set; }
    }
    #endregion
    #region Validate Po. No.
    [WebMethod]
    public static string CheckPONo(string POno, string Compcode, string PO_Date, string POType, string Type, string ManualPO)
    {

        string RetVal = "", strbind = "";
        DataTable dt = new DataTable();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            strbind = "OL_CheckBlakPO '" + POno + "','" + PO_Date + "','" + POType + "','" + Compcode + "','A','" + Type + "'," + ManualPO + "";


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
                }



            }
        }
        return RetVal;
    }
    #endregion
    #region Save GridData
    [WebMethod]
    public static string SaveRecord(CMainGrid[] GridMaindata, CIssueGrid[] GridIssuedata, CAccIssueGrid[] GridIssuedataAcc, string Fabrictype
        , string PurchaseType
        , string PurStatus
        , string PONo
        , string POdate
        , string DelDate, string Party, string DelEndDate
        , string PoCoordinator, string Knits_Flag
        , string Compcode
        , string Company
        , string Factory
        , string Username
        , string Compname
        , string PoConcernPerson
        , string BulkDate
        , string PoRefRemarks
        , string POType
        , string AddEdit
        , string DelAtPremises
        , string Discount
        , string GSTPer
        , string FreightTaxable
        , string FreightNonTaxable
        , string FormType
        , string PINO
        , string PIDate
        , string StockType
        , string ChkPONO

        , string ImportDlvTerm
        , string ImportCurrency
        , string ImportAttention
        , string ImportFrom
        , string ImportShipmentMode
        , string TCSPer
          , string PaymentTerms
         )
    {
        string ret = "0", MsgBudLock = "";
        General objGen = new General();
        string NewqGRnNo = "";
        string ret2 = "0";
        int PoMaxId = 0;
        int MaxPo_log = 0;
        var Mainret = 0;

        Mainret = 10;
        MsgBudLock = "";
        NewqGRnNo = "";

        if (AddEdit == "0")
        {
            if (POType.ToUpper() != "BO" && (DateTime.Now.Year > 2024 || DateTime.Now.Month > 7))
            {
                if (!objGen.ValidForPO(Compcode))
                    return ("0$PO Not Allowed").ToString();
            }
            else
            {
                string ChkKey_number = "";
                foreach (CMainGrid Mainrow in GridMaindata.ToList())
                {
                    if (!ChkKey_number.Contains(Mainrow.Key_number))
                    {
                        if (!objGen.ValidKeyForPO(Mainrow.Key_number))
                        {
                            return ("0$PO Not Allowed").ToString();
                        }
                        ChkKey_number += Mainrow.Key_number + ",";
                    }
                }
            }
        }


        try
        {
            if (AddEdit == "0")
            {
                string CheckPONo = GeneratePONo(Fabrictype, PurchaseType, Compcode, Knits_Flag, PurStatus, "A", StockType, POdate).Substring(0, 4);
                string CurrPOLeft = PONo.Substring(0, 4);
                if (CheckPONo != CurrPOLeft)
                {
                    return ("0" + "$$" + MsgBudLock + "$" + NewqGRnNo).ToString();
                }
            }
            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            conn.Open();

            if (ChkPONO == "1")
            {

                string strDupPO = "Select * from PO_Acc where  po_no='" + PONo + "' and CompCode='" + Compcode + "'";
                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strDupPO).Tables[0];
                if (dt.Rows.Count > 0)
                {
                    MsgBudLock = "Record Already Exist..!";
                    return ("0" + "$" + PONo + "$" + MsgBudLock + "$" + NewqGRnNo).ToString();
                }


            }

            using (SqlTransaction trans = conn.BeginTransaction(IsolationLevel.ReadUncommitted))
            {
                try
                {

                    string str = "Select dbo.ol_GenrateGRN_NoN('" + Fabrictype + "','" + Compcode + "','A','','',338)";
                    NewqGRnNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

                    string strpo_M = "", OldPONo = PONo;

                    if (AddEdit == "0" && ChkPONO == "0")
                    {
                        try
                        {
                            strpo_M = " insert into PO_Acc_M(ChallanNo,CompCode)   values('" + PONo + "','" + Compcode + "')";
                            ret = SqlHelper.ExecuteNonQuery(trans, CommandType.Text, strpo_M).ToString();
                        }
                        catch
                        {
                            PONo = GeneratePONo(Fabrictype, PurchaseType, Compcode, Knits_Flag, PurStatus, "A", StockType, POdate);

                            string strCheck = "";
                            if (OldPONo == PONo)
                            {
                                strCheck = "if(exists( Select * from PO_ACC_M  POM";
                                strCheck += " Left Join  PO_Acc PO on POM.ChallanNo=PO.po_no  and POM.CompCode=PO.CompCode ";
                                strCheck += " where POM.ChallanNo='" + PONo + "' AND POM.Compcode='" + Compcode + "' and PO.po_no is null ))";
                                strCheck += " Begin ";
                                strCheck += " Delete PO_Acc_M where  ChallanNo='" + PONo + "' AND Compcode='" + Compcode + "' End";
                                ret = SqlHelper.ExecuteNonQuery(trans, CommandType.Text, strCheck).ToString();

                            }

                            PONo = GeneratePONo(Fabrictype, PurchaseType, Compcode, Knits_Flag, PurStatus, "A", StockType, POdate);
                            strpo_M = " insert into PO_Acc_M(ChallanNo,CompCode)   values('" + PONo + "','" + Compcode + "')";
                            ret = SqlHelper.ExecuteNonQuery(trans, CommandType.Text, strpo_M).ToString();
                        }
                    }
                    else if (ChkPONO == "1")
                    {
                        try
                        {
                            strpo_M = " insert into PO_Acc_M(ChallanNo,CompCode)   values('" + PONo + "','" + Compcode + "')";
                            ret = SqlHelper.ExecuteNonQuery(trans, CommandType.Text, strpo_M).ToString();
                        }
                        catch
                        {
                            MsgBudLock = "Record Already Exist..!";
                            return ("0" + "$" + PONo + "$" + MsgBudLock + "$" + NewqGRnNo).ToString();

                        }
                    }

                    #region Main Grid DataSaving ***************1


                    string qry = " Select ISNULL(Max(TranNo),0) +1 from Po_AccLog";
                    var TranNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, qry).ToString();

                    qry = "Sp_PoLog '" + PONo + "','" + Compcode + "','Before','PO ACC','" + Username + "','A','" + objGen.GetUserIP() + "','" + TranNo + "' ";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, qry);

                    foreach (CMainGrid Mainrow in GridMaindata.ToList())
                    {
                        int IAccIdId = 0;
                        int ITypeId = 0;
                        int IColourId = 0;
                        int ISizeId = 0;
                        string IProcess = "";
                        int IUOMId = 0;
                        decimal IOrderQty = 0;
                        decimal ITotalQty = 0;
                        decimal IShrinkage = 0;
                        decimal IQtyPer = 0;
                        int iCount = 0;



                        var UniQuitemMain = Mainrow.ACCESSORY + Mainrow.Type + Mainrow.Size + Mainrow.Colour + Mainrow.Process + Mainrow.Style + Mainrow.Key_number + Mainrow.UOM;

                        foreach (CAccIssueGrid issuerow in GridIssuedataAcc.ToList())
                        {
                            if (issuerow.UniQueItem.ToString() == UniQuitemMain)
                            {
                                if (Knits_Flag == "N" && Fabrictype == "Process" && Mainrow.WithFab == "N")
                                {
                                    IAccIdId = int.Parse(issuerow.AccId.ToString());
                                    ITypeId = int.Parse(issuerow.TypeId.ToString());
                                    IColourId = int.Parse(issuerow.ColourId.ToString());
                                    ISizeId = int.Parse(issuerow.SizeId.ToString());
                                    IProcess = issuerow.Process.ToString();
                                    IUOMId = int.Parse(issuerow.UOMId.ToString());
                                    IOrderQty = decimal.Parse(issuerow.OrderQty.ToString());
                                    ITotalQty = decimal.Parse(issuerow.TotalQty.ToString());
                                    IShrinkage = decimal.Parse(issuerow.Shrinkage.ToString());
                                    IQtyPer = decimal.Parse(issuerow.QtyPer.ToString());

                                    break;

                                    //  iCount += 1;
                                }
                            }
                        }

                        //Addedit=0  this means insert mode 

                        if (AddEdit == "0" && ((Mainrow.CurrentPO == "0" && POType == "BO") || (Mainrow.OrderQty == "0" && POType == "Ge")))
                            continue;


                        string Approx = "1";
                        if (Mainrow.Approx == "" || Mainrow.Approx == "false" || Mainrow.Approx == "0")
                            Approx = "0";

                        SqlParameter[] paramsToMain = new SqlParameter[81];

                        paramsToMain[0] = new SqlParameter("@Po_no", SqlDbType.VarChar);
                        paramsToMain[0].Value = PONo;

                        paramsToMain[1] = new SqlParameter("@Po_date", SqlDbType.VarChar);
                        paramsToMain[1].Value = POdate;

                        paramsToMain[2] = new SqlParameter("@Buyer", SqlDbType.Int);
                        paramsToMain[2].Value = Mainrow.BuyerId;

                        paramsToMain[3] = new SqlParameter("@Style", SqlDbType.Int);
                        paramsToMain[3].Value = Mainrow.StyleId;

                        paramsToMain[4] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                        paramsToMain[4].Value = Mainrow.Key_number;

                        paramsToMain[5] = new SqlParameter("@Accesssory", SqlDbType.Int);
                        paramsToMain[5].Value = (Mainrow.AccId == "" ? "0" : Mainrow.AccId);

                        paramsToMain[6] = new SqlParameter("@Type", SqlDbType.Int);
                        paramsToMain[6].Value = (Mainrow.TypeId == "" ? "0" : Mainrow.TypeId);

                        paramsToMain[7] = new SqlParameter("@Size", SqlDbType.Int);
                        paramsToMain[7].Value = (Mainrow.SizeId == "" ? "0" : Mainrow.SizeId);

                        paramsToMain[8] = new SqlParameter("@Colour", SqlDbType.Int);
                        paramsToMain[8].Value = (Mainrow.ColourId == "" ? "0" : Mainrow.ColourId);

                        paramsToMain[9] = new SqlParameter("@Vendor", SqlDbType.Int);
                        paramsToMain[9].Value = Party;

                        paramsToMain[10] = new SqlParameter("@OrderedQty", SqlDbType.Decimal);
                        paramsToMain[10].Value = Mainrow.OrderQty;

                        paramsToMain[11] = new SqlParameter("@Totrecvd_qty", SqlDbType.Decimal);
                        paramsToMain[11].Value = 0;

                        paramsToMain[12] = new SqlParameter("@Rate", SqlDbType.Decimal);
                        paramsToMain[12].Value = Mainrow.Rate;

                        paramsToMain[13] = new SqlParameter("@With_Accessory", SqlDbType.Bit);
                        paramsToMain[13].Value = (Mainrow.WithFab == "N" ? 0 : 1);

                        paramsToMain[14] = new SqlParameter("@Del_date", SqlDbType.VarChar);
                        paramsToMain[14].Value = DelDate;

                        paramsToMain[15] = new SqlParameter("@Process", SqlDbType.VarChar);
                        paramsToMain[15].Value = Mainrow.Process;

                        paramsToMain[16] = new SqlParameter("@Total_qty", SqlDbType.Decimal);
                        paramsToMain[16].Value = Mainrow.OrderQty;

                        paramsToMain[17] = new SqlParameter("@Grn_Balance", SqlDbType.Decimal);
                        paramsToMain[17].Value = Mainrow.OrderQty;

                        paramsToMain[18] = new SqlParameter("@Iss_Balance", SqlDbType.Decimal);
                        paramsToMain[18].Value = 0;

                        paramsToMain[19] = new SqlParameter("@Remark", SqlDbType.VarChar);
                        paramsToMain[19].Value = Mainrow.Remarks;

                        paramsToMain[20] = new SqlParameter("@Uom", SqlDbType.Int);
                        paramsToMain[20].Value = Mainrow.UOMId;

                        paramsToMain[21] = new SqlParameter("@Shrink_per", SqlDbType.Decimal);
                        paramsToMain[21].Value = 0;

                        paramsToMain[22] = new SqlParameter("@Purchase_type", SqlDbType.Int);
                        paramsToMain[22].Value = PurchaseType;

                        paramsToMain[23] = new SqlParameter("@STATUS", SqlDbType.VarChar);
                        paramsToMain[23].Value = PurStatus;

                        paramsToMain[24] = new SqlParameter("@Company", SqlDbType.Int);
                        paramsToMain[24].Value = Company;

                        paramsToMain[25] = new SqlParameter("@Factory", SqlDbType.Int);
                        paramsToMain[25].Value = Factory;

                        string[] UserNM = System.Security.Principal.WindowsIdentity.GetCurrent().Name.Split('\\');

                        paramsToMain[26] = new SqlParameter("@USERNM", SqlDbType.VarChar);
                        paramsToMain[26].Value = UserNM[1];

                        paramsToMain[27] = new SqlParameter("@Username", SqlDbType.VarChar);
                        paramsToMain[27].Value = Username;

                        paramsToMain[28] = new SqlParameter("@Compname", SqlDbType.VarChar);
                        paramsToMain[28].Value = Compname;

                        paramsToMain[29] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                        paramsToMain[29].Value = Compcode;

                        paramsToMain[30] = new SqlParameter("@Po_Coordinator", SqlDbType.VarChar);
                        paramsToMain[30].Value = PoCoordinator;

                        paramsToMain[31] = new SqlParameter("@Knits_Flag", SqlDbType.Char);
                        paramsToMain[31].Value = Knits_Flag;

                        paramsToMain[32] = new SqlParameter("@Fabric_type", SqlDbType.VarChar);
                        paramsToMain[32].Value = Fabrictype;

                        paramsToMain[33] = new SqlParameter("@POId", SqlDbType.Int);
                        paramsToMain[33].Value = Mainrow.POId;

                        paramsToMain[34] = new SqlParameter("@DelEndDate", SqlDbType.VarChar);
                        paramsToMain[34].Value = DelEndDate;

                        paramsToMain[35] = new SqlParameter("@Approx", SqlDbType.Int);
                        paramsToMain[35].Value = Approx;// (Mainrow.Approx == "" ? "0" : Mainrow.Approx);

                        paramsToMain[36] = new SqlParameter("@Currency", SqlDbType.VarChar);
                        paramsToMain[36].Value = Mainrow.Currency;

                        paramsToMain[37] = new SqlParameter("@CurrencyType", SqlDbType.VarChar);
                        paramsToMain[37].Value = Mainrow.CurrencyType;

                        paramsToMain[38] = new SqlParameter("@FOC", SqlDbType.Char);
                        paramsToMain[38].Value = Mainrow.FOC;

                        paramsToMain[39] = new SqlParameter("@PoConcernPerson", SqlDbType.Int);
                        paramsToMain[39].Value = PoConcernPerson;

                        paramsToMain[40] = new SqlParameter("@BulkDate", SqlDbType.VarChar);
                        paramsToMain[40].Value = BulkDate;

                        paramsToMain[41] = new SqlParameter("@IAccessoryId", SqlDbType.Int);
                        paramsToMain[41].Value = IAccIdId;

                        paramsToMain[42] = new SqlParameter("@ITypeId", SqlDbType.Int);
                        paramsToMain[42].Value = ITypeId;

                        paramsToMain[43] = new SqlParameter("@ISizeId", SqlDbType.Int);
                        paramsToMain[43].Value = ISizeId;

                        paramsToMain[44] = new SqlParameter("@IColourId", SqlDbType.Int);
                        paramsToMain[44].Value = IColourId;

                        paramsToMain[45] = new SqlParameter("@IProcess", SqlDbType.VarChar);
                        paramsToMain[45].Value = IProcess;

                        paramsToMain[46] = new SqlParameter("@IUOMId", SqlDbType.Int);
                        paramsToMain[46].Value = IUOMId;

                        paramsToMain[47] = new SqlParameter("@IOrderQty", SqlDbType.Decimal);
                        paramsToMain[47].Value = IOrderQty;

                        paramsToMain[48] = new SqlParameter("@ITotalQty", SqlDbType.Decimal);
                        paramsToMain[48].Value = ITotalQty;

                        paramsToMain[49] = new SqlParameter("@IShrinkage", SqlDbType.Decimal);
                        paramsToMain[49].Value = IShrinkage;

                        paramsToMain[50] = new SqlParameter("@IQtyPer", SqlDbType.Decimal);
                        paramsToMain[50].Value = IQtyPer;

                        paramsToMain[51] = new SqlParameter("@DelFlag", SqlDbType.Int);
                        paramsToMain[51].Value = Mainrow.DelFlag;

                        paramsToMain[52] = new SqlParameter("@PoRefRemarks", SqlDbType.VarChar);
                        paramsToMain[52].Value = PoRefRemarks;

                        paramsToMain[53] = new SqlParameter("@MaxPoId_log", SqlDbType.Int);
                        paramsToMain[53].Value = MaxPo_log;

                        paramsToMain[54] = new SqlParameter("@Alreadymade", SqlDbType.Decimal);
                        paramsToMain[54].Value = Mainrow.Alreadymade;

                        paramsToMain[55] = new SqlParameter("@POToBeMade", SqlDbType.Decimal);
                        paramsToMain[55].Value = Mainrow.POToBeMade;

                        paramsToMain[56] = new SqlParameter("@CurrentPO", SqlDbType.Decimal);
                        paramsToMain[56].Value = Mainrow.CurrentPO;

                        paramsToMain[57] = new SqlParameter("@MOQ", SqlDbType.Decimal);
                        paramsToMain[57].Value = Mainrow.MOQ;

                        paramsToMain[58] = new SqlParameter("@ReqId", SqlDbType.Int);
                        paramsToMain[58].Value = Mainrow.ReqId;

                        paramsToMain[59] = new SqlParameter("@POType", SqlDbType.VarChar);
                        paramsToMain[59].Value = POType;

                        paramsToMain[60] = new SqlParameter("@AddEdit", SqlDbType.Int);
                        paramsToMain[60].Value = AddEdit;

                        paramsToMain[61] = new SqlParameter("@DelAtPremises", SqlDbType.VarChar);
                        paramsToMain[61].Value = DelAtPremises;

                        paramsToMain[62] = new SqlParameter("@Req_No", SqlDbType.VarChar);
                        paramsToMain[62].Value = Mainrow.Req_No;

                        paramsToMain[63] = new SqlParameter("@Discount", SqlDbType.Float);
                        paramsToMain[63].Value = (Discount == "" ? "0" : Discount);

                        paramsToMain[64] = new SqlParameter("@GSTPer", SqlDbType.Float);
                        paramsToMain[64].Value = (GSTPer == "" ? "0" : GSTPer);

                        paramsToMain[65] = new SqlParameter("@FreightTaxable", SqlDbType.Float);
                        paramsToMain[65].Value = (FreightTaxable == "" ? "0" : FreightTaxable);

                        paramsToMain[66] = new SqlParameter("@FreightNonTaxable", SqlDbType.Float);
                        paramsToMain[66].Value = (FreightNonTaxable == "" ? "0" : FreightNonTaxable);

                        paramsToMain[67] = new SqlParameter("@FormType", SqlDbType.VarChar);
                        paramsToMain[67].Value = FormType;

                        paramsToMain[68] = new SqlParameter("@PINO", SqlDbType.VarChar);
                        paramsToMain[68].Value = PINO;

                        paramsToMain[69] = new SqlParameter("@PIDate", SqlDbType.VarChar);
                        paramsToMain[69].Value = PIDate;

                        paramsToMain[70] = new SqlParameter("@Edp_No", SqlDbType.VarChar);
                        paramsToMain[70].Value = Mainrow.Edp_No;

                        paramsToMain[71] = new SqlParameter("@Ratetype", SqlDbType.VarChar);
                        paramsToMain[71].Value = Mainrow.Ratetype;

                        paramsToMain[72] = new SqlParameter("@Style_fab_id", SqlDbType.VarChar);
                        paramsToMain[72].Value = Mainrow.Style_fab_id;

                        paramsToMain[73] = new SqlParameter("@ImportDlvTerm", SqlDbType.VarChar);
                        paramsToMain[73].Value = ImportDlvTerm;

                        paramsToMain[74] = new SqlParameter("@ImportCurrency", SqlDbType.VarChar);
                        paramsToMain[74].Value = ImportCurrency;

                        paramsToMain[75] = new SqlParameter("@ImportAttention", SqlDbType.VarChar);
                        paramsToMain[75].Value = ImportAttention;

                        paramsToMain[76] = new SqlParameter("@ImportFrom", SqlDbType.VarChar);
                        paramsToMain[76].Value = ImportFrom;

                        paramsToMain[77] = new SqlParameter("@ImportShipmentMode", SqlDbType.VarChar);
                        paramsToMain[77].Value = ImportShipmentMode;

                        paramsToMain[78] = new SqlParameter("@ThreadType", SqlDbType.VarChar);
                        paramsToMain[78].Value = Mainrow.ThreadType;

                        paramsToMain[79] = new SqlParameter("@TCSPer", SqlDbType.Float);
                        paramsToMain[79].Value = TCSPer;

                        paramsToMain[80] = new SqlParameter("@PaymentTerms", SqlDbType.VarChar);
                        paramsToMain[80].Value = PaymentTerms;

                        PoMaxId = int.Parse(SqlHelper.ExecuteScalar(trans, CommandType.StoredProcedure, "Ol_SPCreatePO_Acc", paramsToMain).ToString());

                        ret = PoMaxId.ToString();
                        #region Rate Type Updation
                        try
                        {

                            string StrRateType = "";
                            if (Mainrow.Ratetype == "N")
                                StrRateType = "OL_Find_PO_Rate '" + PONo + "','" + AddEdit + "','" + Compcode + "','" + Mainrow.Ratetype + "'";
                            else if (Mainrow.Ratetype == "Y")
                                StrRateType = "OL_Find_PO_Rate_Vendor '" + PONo + "','" + AddEdit + "','" + Compcode + "','" + Mainrow.Ratetype + "'";
                            else if (Mainrow.Ratetype == "B")
                                StrRateType = "OL_Find_PO_Rate_Buyer '" + PONo + "','" + AddEdit + "','" + Compcode + "','" + Mainrow.Ratetype + "'";

                            SqlHelper.ExecuteNonQuery(trans, CommandType.Text, StrRateType).ToString();
                        }
                        catch { }
                        #endregion
                        if (PoMaxId > 0)
                            Mainret = 1;

                        #region Issue Grid DataSaving ***************2

                        foreach (CAccIssueGrid issuerow in GridIssuedataAcc.ToList())
                        {
                            if (UniQuitemMain == issuerow.UniQueItem)
                            {
                                SqlParameter[] paramsIssue = new SqlParameter[20];

                                paramsIssue[0] = new SqlParameter("@Accessory", SqlDbType.Int);
                                paramsIssue[0].Value = issuerow.AccId;

                                paramsIssue[1] = new SqlParameter("@Type", SqlDbType.Int);
                                paramsIssue[1].Value = issuerow.TypeId;

                                paramsIssue[2] = new SqlParameter("@Size", SqlDbType.Int);
                                paramsIssue[2].Value = issuerow.SizeId;

                                paramsIssue[3] = new SqlParameter("@Colour", SqlDbType.Int);
                                paramsIssue[3].Value = issuerow.ColourId;

                                paramsIssue[4] = new SqlParameter("@Process", SqlDbType.VarChar);
                                paramsIssue[4].Value = issuerow.Process;

                                paramsIssue[5] = new SqlParameter("@UOM", SqlDbType.VarChar);
                                paramsIssue[5].Value = issuerow.UOMId;


                                paramsIssue[6] = new SqlParameter("@Qty", SqlDbType.Decimal);
                                paramsIssue[6].Value = issuerow.OrderQty;

                                paramsIssue[7] = new SqlParameter("@Total_Qty", SqlDbType.Decimal);
                                paramsIssue[7].Value = issuerow.TotalQty;

                                paramsIssue[8] = new SqlParameter("@Balance_Qty", SqlDbType.Decimal);
                                paramsIssue[8].Value = issuerow.TotalQty;

                                paramsIssue[9] = new SqlParameter("@Shrink", SqlDbType.Decimal);
                                paramsIssue[9].Value = issuerow.Shrinkage;

                                paramsIssue[10] = new SqlParameter("@Po_no", SqlDbType.VarChar);
                                paramsIssue[10].Value = PONo;

                                paramsIssue[11] = new SqlParameter("@PO_ID", SqlDbType.VarChar);
                                paramsIssue[11].Value = PoMaxId;

                                paramsIssue[12] = new SqlParameter("@ord_qty_per", SqlDbType.Decimal);
                                paramsIssue[12].Value = issuerow.QtyPer;

                                paramsIssue[13] = new SqlParameter("@IssueId", SqlDbType.VarChar);
                                paramsIssue[13].Value = issuerow.IssueId;

                                paramsIssue[14] = new SqlParameter("@DelFlag", SqlDbType.Int);
                                paramsIssue[14].Value = issuerow.DelFlag;

                                paramsIssue[15] = new SqlParameter("@IssueCheck", SqlDbType.Char);
                                paramsIssue[15].Value = issuerow.IssueCheck;

                                paramsIssue[16] = new SqlParameter("@Mattype", SqlDbType.Char);
                                paramsIssue[16].Value = "A";

                                paramsIssue[17] = new SqlParameter("@OrderQtyWithConv", SqlDbType.VarChar);
                                paramsIssue[17].Value = (issuerow.OrderQtyWithConv == "" ? "0" : issuerow.OrderQtyWithConv);

                                paramsIssue[18] = new SqlParameter("@UnitConv", SqlDbType.VarChar);
                                paramsIssue[18].Value = (issuerow.UnitConv == "" ? "0" : issuerow.UnitConv);

                                paramsIssue[19] = new SqlParameter("@Width", SqlDbType.VarChar);
                                paramsIssue[19].Value = 0;


                                ret2 = SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "OL_SPInsertPOAccIssue", paramsIssue).ToString();
                            }
                        }

                        if (int.Parse(ret2) > 0)
                            Mainret += 1;

                        #endregion
                        #region Issue Grid DataSaving ***************3
                        foreach (CIssueGrid issuerow in GridIssuedata.ToList())
                        {
                            if (UniQuitemMain == issuerow.UniQueItem)
                            {
                                SqlParameter[] paramsIssue = new SqlParameter[20];

                                paramsIssue[0] = new SqlParameter("@Accessory", SqlDbType.Int);
                                paramsIssue[0].Value = (issuerow.FabricId == "" ? "0" : issuerow.FabricId);

                                paramsIssue[1] = new SqlParameter("@Type", SqlDbType.Int);
                                paramsIssue[1].Value = (issuerow.PrintId == "" ? "0" : issuerow.PrintId);

                                paramsIssue[2] = new SqlParameter("@Size", SqlDbType.Int);
                                paramsIssue[2].Value = (issuerow.QualityId == "" ? "0" : issuerow.QualityId);

                                paramsIssue[3] = new SqlParameter("@Colour", SqlDbType.Int);
                                paramsIssue[3].Value = (issuerow.ColourId == "" ? "0" : issuerow.ColourId);

                                paramsIssue[4] = new SqlParameter("@Process", SqlDbType.VarChar);
                                paramsIssue[4].Value = issuerow.Process;

                                paramsIssue[5] = new SqlParameter("@UOM", SqlDbType.VarChar);
                                paramsIssue[5].Value = issuerow.UOMId;

                                paramsIssue[6] = new SqlParameter("@Qty", SqlDbType.Decimal);
                                paramsIssue[6].Value = issuerow.OrderQty;

                                paramsIssue[7] = new SqlParameter("@Total_Qty", SqlDbType.Decimal);
                                paramsIssue[7].Value = issuerow.TotalQty;

                                paramsIssue[8] = new SqlParameter("@Balance_Qty", SqlDbType.Decimal);
                                paramsIssue[8].Value = issuerow.TotalQty;

                                paramsIssue[9] = new SqlParameter("@Shrink", SqlDbType.Decimal);
                                paramsIssue[9].Value = issuerow.Shrinkage;

                                paramsIssue[10] = new SqlParameter("@Po_no", SqlDbType.VarChar);
                                paramsIssue[10].Value = PONo;

                                paramsIssue[11] = new SqlParameter("@PO_ID", SqlDbType.VarChar);
                                paramsIssue[11].Value = PoMaxId;

                                paramsIssue[12] = new SqlParameter("@ord_qty_per", SqlDbType.Decimal);
                                paramsIssue[12].Value = issuerow.QtyPer;

                                paramsIssue[13] = new SqlParameter("@IssueId", SqlDbType.VarChar);
                                paramsIssue[13].Value = issuerow.IssueId;

                                paramsIssue[14] = new SqlParameter("@DelFlag", SqlDbType.Int);
                                paramsIssue[14].Value = issuerow.DelFlag;

                                paramsIssue[15] = new SqlParameter("@IssueCheck", SqlDbType.Char);
                                paramsIssue[15].Value = issuerow.IssueCheck;

                                paramsIssue[16] = new SqlParameter("@Mattype", SqlDbType.Char);
                                paramsIssue[16].Value = "F";

                                paramsIssue[17] = new SqlParameter("@OrderQtyWithConv", SqlDbType.VarChar);
                                paramsIssue[17].Value = (issuerow.OrderQtyWithConv == "" ? "0" : issuerow.OrderQtyWithConv);

                                paramsIssue[18] = new SqlParameter("@UnitConv", SqlDbType.VarChar);
                                paramsIssue[18].Value = (issuerow.UnitConv == "" ? "0" : issuerow.UnitConv);

                                paramsIssue[19] = new SqlParameter("@Width", SqlDbType.VarChar);
                                paramsIssue[19].Value = 0;

                                ret2 = SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "OL_SPInsertPOAccIssue", paramsIssue).ToString();
                            }
                        }

                        if (int.Parse(ret2) > 0)
                            Mainret += 1;

                        // }

                        #endregion


                    }

                    #region Stock Transfer
                    if (StockType == "Y")
                    {
                        //string strStock = " Select * from Grn_Fab_Reuse_Buffer where Po_No='" + PONo + "' and po_CompCode='" + Compcode + "'";
                        //strStock += " and IPAddress='" + HttpContext.Current.Request.UserHostAddress + "' ";

                        //DataTable Dtstock = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strStock).Tables[0];


                        string GrnId = "0";
                        string StrGrn = "SP_OlStockTrasferGrn 'A','" + PONo + "','" + NewqGRnNo + "',";
                        StrGrn += " '" + Compcode + "','" + HttpContext.Current.Request.UserHostAddress + "' ";
                        GrnId = SqlHelper.ExecuteScalar(trans, CommandType.Text, StrGrn).ToString();


                        //string GrnId = "0";
                        //string StrGrn = "SP_OlStockTrasferGrn 'A','" + PONo + "','" + NewqGRnNo + "'";
                        //GrnId = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, StrGrn).ToString();

                        //string StrReuse = " insert into Grn_Acc_Reuse (Iss_ChallanNo,Iss_CompCode,Iss_ID,Grn_No,Grn_CompCode,Grn_ID,Grn_Qty) ";

                        //StrReuse += " Select Iss_ChallanNo,Iss_CompCode,Iss_ID,'" + NewqGRnNo + "','" + Compcode + "','" + GrnId + "',Issue_Qty from Grn_Acc_Reuse_Buffer ";
                        //StrReuse += " where Po_No='" + PONo + "' and po_CompCode='" + Compcode + "'";
                        //StrReuse += " and IPAddress='" + HttpContext.Current.Request.UserHostAddress + "' ";

                        //ret2 = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, StrReuse).ToString();


                        str = " Delete from Grn_Acc_Reuse_Buffer where Po_No='" + PONo + "' and po_CompCode='" + Compcode + "'";
                        str += " and IPAddress='" + HttpContext.Current.Request.UserHostAddress + "' ";

                        ret = SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str).ToString();

                    }
                    #endregion
                    #endregion
                    #region PO Locking
                    if (POType == "BO" && StockType != "Y") // Budgeting Lock 
                    {
                        string strLock = "ol_POLock 'A','" + PONo + "','" + Compcode + "','" + AddEdit + "'";
                        ret = SqlHelper.ExecuteNonQuery(trans, CommandType.Text, strLock).ToString();

                        strLock = "Sp_PoLock '" + PONo + "','" + Compcode + "','A'";
                        MsgBudLock = SqlHelper.ExecuteScalar(trans, CommandType.Text, strLock).ToString();
                    }
                    #endregion

                    string strDelM = "if(not exists(select * from po_Acc where PO_No ='" + PONo + "' and compcode='" + Compcode + "'))   begin";
                    strDelM += "  Delete PO_Acc_M where ChallanNo ='" + PONo + "' and compcode='" + Compcode + "'";
                    strDelM += "  Delete PO_Acc_Issue where PO_No ='" + PONo + "' ";
                    strDelM += "  Delete Po_Reference where PO_No ='" + PONo + "' and compcode='" + Compcode + "' and Fab_Acc='Accessory'  End";
                    ret = SqlHelper.ExecuteNonQuery(trans, CommandType.Text, strDelM).ToString();

                    trans.Commit();
                    conn.Close();

                    qry = "Sp_PoLog '" + PONo + "','" + Compcode + "','After','PO ACC','" + Username + "','A','" + objGen.GetUserIP() + "','" + TranNo + "' ";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, qry);

                    CommanClass o = new CommanClass();
                    o.CheckStatusT();
                    //#region PO Mail
                    //if (AddEdit == "0" && Username.Trim().ToUpper() != "SUBHENDU" && Username.Trim().ToUpper() != "DEVELOPER")
                    //    POMailSend(Compcode, PONo, POdate, Username);

                    //#endregion



                }
                catch
                {
                    trans.Rollback();
                    conn.Close();

                }
            }
        }
        catch
        {
        }

        return (Mainret + "$" + PONo + "$" + MsgBudLock + "$" + NewqGRnNo).ToString();
    }

    public class CMainGrid
    {

        public string ACCESSORY { get; set; }
        public string Type { get; set; }
        public string Colour { get; set; }
        public string Size { get; set; }
        public string Process { get; set; }
        public string Rate { get; set; }
        public string OrderQty { get; set; }
        public string UOM { get; set; }
        public string Remarks { get; set; }
        public string Buyer { get; set; }
        public string Style { get; set; }
        public string Key_number { get; set; }
        public string Width { get; set; }
        public string L_Size { get; set; }
        public string WithFab { get; set; }
        public string AccId { get; set; }
        public string TypeId { get; set; }
        public string ColourId { get; set; }
        public string SizeId { get; set; }
        public string UOMId { get; set; }
        public string BuyerId { get; set; }
        public string StyleId { get; set; }
        public string POId { get; set; }
        public string Approx { get; set; }
        public string Currency { get; set; }
        public string CurrencyType { get; set; }
        public string FOC { get; set; }
        public string DelFlag { get; set; }
        public string Alreadymade { get; set; }
        public string POToBeMade { get; set; }
        public string CurrentPO { get; set; }
        public string MOQ { get; set; }
        public string ReqId { get; set; }
        public string Req_No { get; set; }
        public string Edp_No { get; set; }
        public string Ratetype { get; set; }
        public string Style_fab_id { get; set; }
        public string ThreadType { get; set; }

    }
    public class CAccIssueGrid
    {

        public string Accessory { get; set; }
        public string AccId { get; set; }
        public string Size { get; set; }
        public string SizeId { get; set; }
        public string Process { get; set; }
        public string UOM { get; set; }
        public string UOMId { get; set; }
        public string QtyPer { get; set; }
        public string OrderQty { get; set; }
        public string Shrinkage { get; set; }
        public string TotalQty { get; set; }
        public string UniQueItem { get; set; }
        public string Type { get; set; }
        public string TypeId { get; set; }
        public string Colour { get; set; }
        public string ColourId { get; set; }
        public string IssueCheck { get; set; }
        public string IssueId { get; set; }
        public string DelFlag { get; set; }
        public string OrderQtyWithConv { get; set; }
        public string UnitConv { get; set; }


    }
    public class CIssueGrid
    {

        public string Fabric { get; set; }
        public string FabricId { get; set; }
        public string Quality { get; set; }
        public string QualityId { get; set; }
        public string Width { get; set; }
        public string Process { get; set; }
        public string UOM { get; set; }
        public string UOMId { get; set; }
        public string QtyPer { get; set; }
        public string OrderQty { get; set; }
        public string Shrinkage { get; set; }
        public string TotalQty { get; set; }
        public string UniQueItem { get; set; }
        public string Print { get; set; }
        public string PrintId { get; set; }
        public string Colour { get; set; }
        public string ColourId { get; set; }
        public string IssueCheck { get; set; }
        public string IssueId { get; set; }
        public string DelFlag { get; set; }
        public string OrderQtyWithConv { get; set; }
        public string UnitConv { get; set; }
    }

    #endregion
    #region Bind Editable Po
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CPONumber[] BindPO(string CompCode, string Buyer, string Party, string Style, string Key_No, string PO_No, string Knits_Flag, string MatType, string Bind, string POType, string UserId)
    {
        DataTable dt = new DataTable();
        List<CPONumber> details = new List<CPONumber>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            //str = "OL_SPBindSearchPO_Acc '" + CompCode + "','" + Buyer + "','" + Style + "','" + Key_No + "','" + PO_No.Trim() + "','" + Knits_Flag + "','" + MatType + "'," + Bind + ",'" + POType + "'";

            str = "OL_SPBindSearchPO_Acc '" + CompCode + "','" + Party + "','" + Buyer + "','" + Style + "','" + Key_No + "','" + PO_No.Trim() + "','" + Knits_Flag + "',";
            str += " '" + MatType + "'," + Bind + ",'" + POType + "','" + UserId + "'";


            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                foreach (DataRow dtrow in dt.Rows)
                {
                    CPONumber LPONumber = new CPONumber();
                    LPONumber.DataId = dtrow["DataId"].ToString();
                    LPONumber.DataValue = dtrow["DataValue"].ToString();
                    details.Add(LPONumber);
                }
            }
        }

        CommanClass o = new CommanClass();
        o.CheckStatusT();
        return details.ToArray();
    }
    public class CPONumber
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }

    }
    #endregion
    #region Bind Editable PO  Search
    [WebMethod]
    public static List<Dictionary<string, object>> GetPOEditableData(string CompCode, string Buyer, string Party, string Style, string Key_No, string PO_No, string Knits_Flag, string MatType, string Bind, string POType, string UserId, string StockType)
    {

        DataTable dt = null;
        string str = "";

        str = "OL_SPBindSearchPO_Acc '" + CompCode + "','" + Party + "','" + Buyer + "','" + Style + "','" + Key_No + "','" + PO_No.Trim() + "','" + Knits_Flag + "',";
        str += " '" + MatType + "'," + Bind + ",'" + POType + "','" + UserId + "','" + StockType + "'";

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
    #region Bind Editable PO Main Grid
    [WebMethod]
    public static List<Dictionary<string, object>> GetPOMainGriddataEdit(string CompCode, string PO_No, string Knits_Flag, string MatType, string POType, string ReqNos, string GroupType, string Party, string PODate, string StockType)
    {

        DataTable dt = null;
        string str = "";
        if (POType == "Ge")
        {
            str = "OL_SPBindMainPOEdit_Acc '" + CompCode + "','" + PO_No.Trim() + "','" + Knits_Flag + "','" + MatType + "'";
        }
        else if (POType == "BO" || POType == "St")
        {
            str = "OL_SPBindReqData_Acc '" + CompCode + "','" + ReqNos.Trim() + "','" + PO_No + "','" + GroupType + "' ";
            str += ",'" + Knits_Flag + "','" + Party + "','" + POType + "','" + PODate + "','" + StockType + "'";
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

        CommanClass o = new CommanClass();
        o.CheckStatusT();
        return rows;
    }
    #endregion
    #region Bind Editable PO Issue Data
    [WebMethod]
    public static List<Dictionary<string, object>> GetPOIssueGriddataEdit(string CompCode, string PO_No, string Knits_Flag, string MatType, string BindType)
    {

        DataTable dt = null;
        string str = "";
        str = "Ol_SPBindIssuePOEdit_Acc '" + CompCode + "','" + PO_No.Trim() + "','" + Knits_Flag + "','" + MatType + "','" + BindType + "'";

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
    #region Validate Po. No. for Editable
    [WebMethod]
    public static string CheckPONoDaysValid(string POno, string PODate, string Compcode, string Username, string Mattype, string Form_Type)
    {
        string str = String.Empty;
        int Count = 0;
        int check = 0;
        str = "Ol_SPGetEditRecordDays '" + Form_Type + "','" + Mattype + "', '" + Compcode + "', '" + Username + "'";
        Count = int.Parse(SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString());

        string CalDate = DateTime.Now.AddDays(-Count).ToString("dd-MMM-yyyy");
        string ActualPODate = RetActualDate(PODate);

        if (Convert.ToDateTime(PODate) >= Convert.ToDateTime(CalDate))
        {
            check = 1;
            if (Convert.ToDateTime(PODate) != Convert.ToDateTime(ActualPODate))
            {
                check = 0;
            }
        }
        else
        {
            check = 0;
        }


        CommanClass o = new CommanClass();
        o.CheckStatusT();

        return check + "$" + ActualPODate;

    }
    #endregion
    #region Bind Currency
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Currency[] BindCurrency()
    {

        DataTable dt = new DataTable();
        List<Currency> details = new List<Currency>();

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from (Select  '-Select-' as 'Currency' Union all  select distinct Currency from COUNTRY where Currency <>'' ) p ").Tables[0];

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
    #region CheckNew Buyer Order Price
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCheckOldBuyerPrice[] CheckOldBuyerPrice(string Buyer, string LoginCompCode)
    {
        DataTable dt = new DataTable();
        string str = "sp_Ol_StyleBrandDivisionMaxRate " + Buyer + " , '" + LoginCompCode + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        List<CCheckOldBuyerPrice> details = new List<CCheckOldBuyerPrice>();

        CCheckOldBuyerPrice CCheckOldBuyerPriceDetail = new CCheckOldBuyerPrice();

        CCheckOldBuyerPriceDetail.Avg_Rate = dt.Rows[0]["Avg_Rate"].ToString();
        CCheckOldBuyerPriceDetail.Ord_rate = dt.Rows[0]["Ord_rate"].ToString();
        details.Add(CCheckOldBuyerPriceDetail);
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCheckOldBuyerPrice[] CheckOldItemWiseVendorPrice(string Compcode, string Vendor, string BuyerID, string StyleId
        , string Key_number, string Item
        , string PrintType, string SizeQuality, string Colour, string UOM, string Currency, string RateType, string PONo, string CurrRate
        , string Username

        )
    {
        DataTable dt = new DataTable();
        string str = "sp_Ol_MaterialWiseMaxRate 'PO_Acc','" + Compcode + "','" + BuyerID + "' ,'" + Vendor + "'";
        str += ",'" + Item + "','" + PrintType + "' ,'" + SizeQuality + "','" + Colour + "','" + UOM + "','" + Currency + "','" + RateType + "'";
        str += ",'" + StyleId + "','" + Key_number + "','" + CurrRate + "','" + PONo + "','" + Username + "'";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        List<CCheckOldBuyerPrice> details = new List<CCheckOldBuyerPrice>();

        CCheckOldBuyerPrice CCheckOldBuyerPriceDetail = new CCheckOldBuyerPrice();

        CCheckOldBuyerPriceDetail.Avg_Rate = dt.Rows[0]["MaxPerAllowed"].ToString();
        CCheckOldBuyerPriceDetail.Ord_rate = dt.Rows[0]["MaxRate"].ToString();
        details.Add(CCheckOldBuyerPriceDetail);
        return details.ToArray();
    }
    public class CCheckOldBuyerPrice
    {
        public string Avg_Rate { get; set; }
        public string Ord_rate { get; set; }
    }
    #endregion
    #region Check Session
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CountSession()
    {
        string retVal = "1";

        if (HttpContext.Current.Session["CompanyID"] == null || HttpContext.Current.Session["PrmisesID"] == null || HttpContext.Current.Session["LoginName"] == null || HttpContext.Current.Session["CookieConnection"] == null)
        {
            retVal = "0";
        }

        else if (HttpContext.Current.Session.Count == 0)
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
    #region Bind Instruction Remarks
    [WebMethod]
    public static List<Dictionary<string, object>> GetInstructionRemarks(string CompCode, string InstType, string MatType, string Vendor, string PO_no)
    {
        DataTable dt = null;
        string str = "";
        str = " Ol_SPBindInstruction '" + CompCode + "','" + PO_no + "','" + MatType + "'," + Vendor + "";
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
    #region Save GridData
    [WebMethod]
    public static string SaveInstructionRemarks(CInstruction[] GridMaindata, string MatType, string PONo, string Compcode)
    {
        string ret = "0";
        string str = " Delete from po_order_view where Po_No='" + PONo + "' and CompCode='" + Compcode + "' and MatType='" + MatType + "'";
        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        foreach (CInstruction Mainrow in GridMaindata.ToList())
        {
            str = "insert into po_order_view(Po_No,po_desc,CompCode,MatType,Sr_no)";
            str += "  values('" + PONo + "','" + Mainrow.Remarks + "','" + Compcode + "','" + MatType + "','" + Mainrow.SrNo + "')";
            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        }

        return ret.ToString();
    }

    public class CInstruction
    {
        public string id { get; set; }
        public string Remarks { get; set; }
        public string SrNo { get; set; }

    }

    #endregion
    #region Bind Print For
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CPrintCriteria[] BindPrintCriteria()
    {
        DataTable dt = new DataTable();
        List<CPrintCriteria> details = new List<CPrintCriteria>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            str = "  Select * From Print_Type Where Print_For = 'Po_Acc' And Isnull(CompCode,'') = '' Order by Top_Down";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CPrintCriteria LPrintCriteria = new CPrintCriteria();
                    LPrintCriteria.Sel = dtrow["Sel"].ToString();
                    LPrintCriteria.Print_Type = dtrow["Print_Type"].ToString();

                    details.Add(LPrintCriteria);
                }
            }
        }
        return details.ToArray();
    }
    public class CPrintCriteria
    {
        public string Sel { get; set; }
        public string Print_Type { get; set; }
    }
    #endregion
    #region Bind Print
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CPrint[] BindPrint(string Search)
    {
        DataTable dt = new DataTable();
        List<CPrint> details = new List<CPrint>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            if (Search.Trim() == "")
                str = "Select  id,[Print] from [PRINT] WHERE Active=1 order by [Print]";
            else
            {
                str = " Update  [PRINT] set Active=1 where [Print] like '" + Search.Trim() + "%'";
                str += " Select  id,[Print] from [PRINT] WHERE Active=1 order by [Print] ";
            }

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

            //using (SqlCommand cmd = new SqlCommand(str, con))
            //{
            //    con.Open();
            //    SqlDataAdapter da = new SqlDataAdapter(cmd);
            //    da.Fill(dt);

            CPrint LPrint = new CPrint();
            LPrint.DataId = "0";
            LPrint.DataValue = " ";
            details.Add(LPrint);

            foreach (DataRow dtrow in dt.Rows)
            {
                LPrint = new CPrint();
                LPrint.DataId = dtrow["id"].ToString();
                LPrint.DataValue = dtrow["Print"].ToString();

                details.Add(LPrint);
            }
            //}
        }
        return details.ToArray();
    }
    public class CPrint
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }
    }
    #endregion
    #region Bind Requisition No
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CReqNo[] BindRequisitionNo(string FilterReqNo, string CompCode, string PurchaseType, string FabricType, string POType, string Mattype
        , string Mode, string PO_Number, string vendor)
    {
        DataTable dt = new DataTable();
        List<CReqNo> details = new List<CReqNo>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            str = "Ol_SpBindReqNo '" + CompCode + "','" + POType + "'," + PurchaseType + ",'" + Mattype + "','Process','" + Mode + "','" + PO_Number + "','" + vendor + "'";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CReqNo DReqNo = new CReqNo();
                    DReqNo.DataId = dtrow["Req_no"].ToString();
                    DReqNo.DataValue = dtrow["Req_no"].ToString();
                    details.Add(DReqNo);
                }
            }
        }
        return details.ToArray();
    }
    public class CReqNo
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }
    }
    #endregion
    #region Bind Delivery Premises
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CDelPremises[] BindDelPremises(string Company)
    {
        DataTable dt = new DataTable();
        List<CDelPremises> details = new List<CDelPremises>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            //str = "select id,PREMISES,RTRIM(LTRIM(CompCode)) CompCode from Premises where Work_Online = 'Y' Order by PREMISES ";
            str = "   select id,PREMISES,RTRIM(LTRIM(CompCode)) CompCode from Premises where Work_Online = 'Y' ";
            str += "   and companyid='" + Company + "' and isnull(Delv_At,'N')='Y' Order by PREMISES  ";


            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CDelPremises LDelPremises = new CDelPremises();
                    LDelPremises.PREMISES = dtrow["PREMISES"].ToString();
                    LDelPremises.CompCode = dtrow["CompCode"].ToString();

                    details.Add(LDelPremises);
                }
            }
        }
        return details.ToArray();
    }
    public class CDelPremises
    {
        public string PREMISES { get; set; }
        public string CompCode { get; set; }
    }
    #endregion
    #region Bind Taxes
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CTaxt[] BindTaxtField(string PODate, string Fields)
    {
        DataTable dt = new DataTable();
        List<CTaxt> details = new List<CTaxt>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            if (Fields != "")
            {
                str = "Select PerType Id,PerType Datatext from Tax_Per where CONVERT(date,'" + PODate + "') between  FromDate   and ToDate and TAXTYPE='" + Fields + "' ";
                str += " group by PerType,PerType  order by PerType";
            }
            else
                str = "Select Id,Form_Type Datatext from PO_Form_Type  order by Form_Type";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CTaxt LTaxt = new CTaxt();

                    LTaxt.DataId = dtrow["Id"].ToString();
                    LTaxt.Datavalue = dtrow["Datatext"].ToString();

                    details.Add(LTaxt);
                }
            }
        }
        return details.ToArray();
    }
    public class CTaxt
    {
        public string DataId { get; set; }
        public string Datavalue { get; set; }
    }
    #endregion
    #region Bind Stock Data
    [WebMethod]
    public static List<Dictionary<string, object>> GetStockData(string CompCode, string Fabric, string Print, string Colour, string Quality, string UOM, string Process, string Buyer, string Style, string Party)
    {

        DataTable dt = null;
        string str = "";

        str = "Ol_BindStockData '" + CompCode + "','" + Fabric + "','" + Print + "','" + Colour + "','" + Quality + "','" + UOM + "'";
        str += " ,'" + Process + "','" + Buyer + "','" + Style + "','" + Party + "','A'";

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
    #region Save Stock in Buffer
    [WebMethod]
    public static string SaveStockBuffer(CStock[] GridMaindata, string MatType)
    {
        string ret = "0";
        string str = " Delete from Grn_Acc_Reuse_Buffer where Po_No='" + GridMaindata[0].Po_No + "' and po_CompCode='" + GridMaindata[0].PO_Compcode + "'";
        str += " and Accessory='" + GridMaindata[0].Fabric_ID + "' and [Type]='" + GridMaindata[0].print_ID + "' and  Size='" + GridMaindata[0].Quality_ID + "' ";
        str += " and Colour='" + GridMaindata[0].Colour_ID + "' and UOM='" + GridMaindata[0].Uom_ID + "'";
        str += " and  Buyer='" + GridMaindata[0].Buyer_ID + "' and Style='" + GridMaindata[0].Style_ID + "' ";
        str += " and IPAddress='" + HttpContext.Current.Request.UserHostAddress + "' ";

        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        foreach (CStock Mainrow in GridMaindata.ToList())
        {
            str = "insert into Grn_Acc_Reuse_Buffer(Iss_ChallanNo,Iss_CompCode,Iss_ID,PO_No,PO_CompCode,PO_Qty,Accessory,[Type],Size,Colour";
            str += " ,Uom,Buyer,Style,IPAddress,Process,Issue_Qty )";

            str += "  values('" + Mainrow.Challanno + "','" + Mainrow.IssueCompcode + "','" + Mainrow.IssueId + "','" + Mainrow.Po_No + "','" + Mainrow.PO_Compcode + "' ";
            str += " ,'" + Mainrow.PO_Qty + "','" + Mainrow.Fabric_ID + "','" + Mainrow.print_ID + "','" + Mainrow.Quality_ID + "','" + Mainrow.Colour_ID + "'";
            str += " ,'" + Mainrow.Uom_ID + "','" + Mainrow.Buyer_ID + "','" + Mainrow.Style_ID + "','" + HttpContext.Current.Request.UserHostAddress + "' ";
            str += " ,'" + Mainrow.Process + "','" + Mainrow.Issue_Qty + "')";

            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        }

        return ret.ToString();
    }
    public class CStock
    {
        public string Challanno { get; set; }
        public string IssueCompcode { get; set; }
        public string IssueId { get; set; }
        public string Po_No { get; set; }
        public string PO_Compcode { get; set; }
        public string PO_Qty { get; set; }
        public string Fabric_ID { get; set; }
        public string print_ID { get; set; }
        public string Colour_ID { get; set; }
        public string Quality_ID { get; set; }
        public string Uom_ID { get; set; }
        public string Buyer_ID { get; set; }
        public string Style_ID { get; set; }
        public string Process { get; set; }
        public string Issue_Qty { get; set; }
        public string Key_Number { get; set; }
        public string Req_No { get; set; }
    }
    #endregion
    #region Send Mail  after Save
    public static void POMailSend(string CompCode, string PO_No, string PO_Date, string UserName)
    {
        string body = "", ToMail = "", toAddress = "", subject = "", BCC = "", BCCAddress = "";
        string fromAddress = "gimsmail@richagroup.com";
        string fromPassword = "gimsmail";


        fromAddress = ConfigurationManager.AppSettings["GIMSMail"].ToString();
        fromPassword = ConfigurationManager.AppSettings["GIMSMailPassword"].ToString();


        string str = "OL_POMail '" + UserName + "','A','" + CompCode + "','" + PO_No + "'";
        //string str ="OL_POMail 'Developer','A','GG225','PL18-25106'";
        DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        MailMessage msg = new MailMessage();
        if (ds.Tables[1].Rows[0]["DemoComp"].ToString() == "Y")
            return;

        body = ds.Tables[0].Rows[0][0].ToString();
        ToMail = ds.Tables[1].Rows[0][1].ToString();
        BCC = ds.Tables[1].Rows[0][2].ToString();
        subject = ds.Tables[2].Rows[0][0].ToString();

        if (body.Trim() == "")
            return;

        toAddress = ToMail.Replace(';', ',');
        toAddress = toAddress.TrimStart(',').TrimEnd(',').Replace(",,", ",").Replace(",,,", ",");

        BCC = BCC + "developer@richagroup.com,Pnagar@richagroup.com";


        BCCAddress = BCC.Replace(';', ',');
        BCCAddress = BCCAddress.TrimStart(',').TrimEnd(',').Replace(",,", ",").Replace(",,,", ",");


        // BCCAddress = "developer@richagroup.com";
        // toAddress = "developer@richagroup.com";
        // BCCAddress = "subhendu@richagroup.com,dagarwal@richagroup.com,developer@richagroup.com";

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
        string[] AllBcc = BCCAddress.Split(',');
        for (int i = 0; i < AllBcc.Length; i++)
        {
            MailAddress bcc1 = new MailAddress(AllBcc[i]);
            msg.Bcc.Add(bcc1);
        }


        msg.IsBodyHtml = true;
        smtp.Send(msg);


    }
    #endregion
    #region Bind Help Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindHelpGrid(string Compcode, string ItemId, string Style, string StyleFlag, string MatType)
    {

        DataTable dt = null;
        string str = "";

        str = "OL_SpBindPOHelp '" + ItemId + "','" + Style + "','" + StyleFlag + "','" + MatType + "'";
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
    #region Bind Party Address
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CTaxt[] BindPartyAddress(string Vendor)
    {
        DataTable dt = new DataTable();
        List<CTaxt> details = new List<CTaxt>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            str = " Select top 1 isnull(P.ADDRESS_1,'') +' ' + isnull(P.ADDRESS_2,'') +' '+ isnull(P.ADDRESS_3,'') +'</br>' + isnull(City,'')  ";
            str += "  +' '+ isnull([State],'') +' '+ isnull(Country,'')  ";
            str += "  +'</br>  Phone:- '+ isnull(TELEPHONE,'') ";
            str += " +'</br>  Email:- '+ isnull(EMAIL,'') ";
            str += " +'</br>  GSTIN:- '+ isnull(GST_No,'') VendorAddress  from PTY_MT P where  P.id='" + Vendor + "'";


            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CTaxt LTaxt = new CTaxt();

                    LTaxt.Datavalue = dtrow["VendorAddress"].ToString();

                    details.Add(LTaxt);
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
                strbind = "Select P.id DataId,P.Alias DataValue from PO_Acc R Left Join Pty_Mt P on R.Buyer=P.Id ";
                strbind += " where Compcode='" + Compcode + "' Group by P.id,P.Alias Order by 2";
            }
            else
            {
                strbind = "Select P.id DataId,P.Alias DataValue from Req_Fab R Left Join Pty_Mt P on R.Buyer=P.Id ";
                strbind += " where Compcode='" + Compcode + "'  Group by P.id,P.Alias Order by 2";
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
                strbind = "Select S.id DataId,S.Styleno DataValue from PO_Acc R Left Join Style S on R.Style=S.Id  ";
                strbind += " where Compcode='" + Compcode + "' and R.Buyer='" + BuyerId + "'  Group by S.id,S.Styleno Order by 2";
            }
            else
            {
                strbind = "Select S.id DataId,S.Styleno DataValue from PO_Acc R Left Join Style S on R.Style=S.Id ";
                strbind += " where Compcode='" + Compcode + "' and R.Buyer='" + BuyerId + "'  Group by S.id,S.Styleno Order by 2";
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
                strbind = "Select R.Key_Number from PO_Acc R";
                strbind += " where Compcode='" + Compcode + "' and Style='" + StyleIds + "'  Group by R.Key_Number Order by 1";
            }
            else
            {
                strbind = "Select R.Key_Number from PO_Acc R  ";
                strbind += " where Compcode='" + Compcode + "'  and Style='" + StyleIds + "'  Group by R.Key_Number Order by 1";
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

    public class CCommon
    {

        public string DataId { get; set; }
        public string DataValue { get; set; }
        public string Title { get; set; }
    }
    #endregion
    #endregion
    #region Get All Locked And Unlocked PO
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] GetAllTypePO(string Buyer, string Style, string Key_Number, string MatType, string Compcode)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strbind = "";

            strbind = "	 Select Distinct Po_No, IsNull(p.RateApproval,0) RateApproval ";
            strbind += " Into #TempPO ";
            strbind += "       From PO_Acc         p ";
            strbind += " Left Join Export_order  Eo On P.Key_number = eo.Key_number  ";
            strbind += " Left Join User_right    Sm On Eo.Merchandiser = sm.id  ";
            strbind += " Where p.CompCode = '" + Compcode + "' and p.Key_Number='" + Key_Number + "' ";
            strbind += "  Select Distinct  STUFF(( SELECT ',' + Po_No FROM #TempPO T1 where RateApproval='1' group by T1.Po_No FOR XML PATH('')), 1, 1, '') LockedPO ";
            strbind += " ,STUFF((SELECT ',' + Po_No FROM #TempPO T2 where RateApproval='0' group by T2.Po_No FOR XML PATH('')), 1, 1, '')  NormalPO from #TempPO M ";

            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon user = new CCommon();
                    user.DataId = dtrow["LockedPO"].ToString();
                    user.DataValue = dtrow["NormalPO"].ToString();
                    details.Add(user);
                }
            }
        }
        return details.ToArray();
    }

    #endregion
    #region Get All Locked And Unlocked PO Vendor And date wise
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] GetAllTypeVendorWisePO(string Printvendor, string FromDate, string ToDate, string MatType, string Compcode)
    {


        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strbind = "";

            strbind = "	 Select Distinct Po_No, IsNull(p.RateApproval,0) RateApproval ";
            strbind += " Into #TempPO ";
            strbind += "       From PO_Acc         p ";
            strbind += " Left Join Export_order  Eo On P.Key_number = eo.Key_number  ";
            strbind += " Left Join User_right    Sm On Eo.Merchandiser = sm.id  ";
            strbind += " Where p.CompCode = '" + Compcode + "' and p.Vendor=" + Printvendor + " ";
            strbind += " and p.Po_date between '" + FromDate + "' and  '" + ToDate + "' ";


            strbind += "  Select Distinct  STUFF(( SELECT ',' + Po_No FROM #TempPO T1 where RateApproval='1' group by T1.Po_No FOR XML PATH('')), 1, 1, '') LockedPO ";
            strbind += " ,STUFF((SELECT ',' + Po_No FROM #TempPO T2 where RateApproval='0' group by T2.Po_No FOR XML PATH('')), 1, 1, '')  NormalPO from #TempPO M ";

            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon user = new CCommon();
                    user.DataId = dtrow["LockedPO"].ToString();
                    user.DataValue = dtrow["NormalPO"].ToString();
                    details.Add(user);
                }
            }
        }
        return details.ToArray();
    }

    #endregion
    #region Check PO Lock
    [WebMethod]
    // [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CheckReqLock(string Compcode, string PONo, string MatType, string AllPrintType)
    {

        string str = "", AlertMsg = "";
        str = "Ol_SPCheckPOLock '" + PONo + "','" + PONo + "','" + Compcode + "','" + MatType + "'";
        AlertMsg = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        if (AlertMsg == "" && (AllPrintType.IndexOf("Purchase Copy") > -1 || AllPrintType.IndexOf("Accounts Copy") > -1))
        {
            str = "Ol_SPCheckPOLockRateApproval '" + PONo + "','" + PONo + "','" + Compcode + "','" + MatType + "'";
            AlertMsg = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
        }



        return AlertMsg;
    }
    #endregion
    #region Save MOQ Split Data
    [WebMethod]
    public static string QuerySender(string Query, string DBMSName)
    {
        StringBuilder strTable = new StringBuilder();
        string ConnName = "ConnectionString";

        if (DBMSName.ToUpper().IndexOf("GAURAV") > -1)
        {
            ConnName = "ConnectionStringSaviorGaurav";
        }
        else if (DBMSName.ToUpper().IndexOf("RICHA") > -1)
        {
            ConnName = "ConnectionStringSaviorRicha";
        }

        if (Query.ToUpper().IndexOf("SELECT") > -1)
        {
            try
            {
                DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings[ConnName].ToString(), CommandType.Text, Query);

                for (int T = 0; T < ds.Tables.Count; T++)
                {
                    strTable.Append("<table id='Tblmain" + T + "'  border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse; '>");
                    strTable.Append("<thead>");
                    strTable.Append("<tr>");
                    for (int CN = 0; CN < ds.Tables[T].Columns.Count; CN++)
                    {
                        strTable.Append("<th>");
                        strTable.Append(ds.Tables[T].Columns[CN].ColumnName);
                        strTable.Append("</th>");
                    }
                    strTable.Append("</tr>");
                    strTable.Append("</thead>");
                    strTable.Append("<tbody>");
                    for (int R = 0; R < ds.Tables[T].Rows.Count; R++)
                    {
                        strTable.Append("<tr>");
                        for (int C = 0; C < ds.Tables[T].Columns.Count; C++)
                        {

                            if (ds.Tables[T].Columns[C].DataType == typeof(float) || ds.Tables[T].Columns[C].DataType == typeof(int) || ds.Tables[T].Columns[C].DataType == typeof(double))
                            {
                                strTable.Append("<td style='text-align:right'>");
                            }
                            else
                            {
                                strTable.Append("<td style='text-align:left'>");
                            }


                            strTable.Append(ds.Tables[T].Rows[R][C].ToString());
                            strTable.Append("</td>");
                        }
                        strTable.Append("</tr>");
                    }
                    strTable.Append("</tbody>");
                    strTable.Append("</table>");

                }
            }
            catch (Exception e)
            {
                strTable.Append("<span style='color:red'> Some problem in Query ! <span>");
            }
        }
        else
        {
            try
            {
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings[ConnName].ToString(), CommandType.Text, Query);
                strTable.Append("Commond Executed Successfully !");
            }
            catch (Exception e)
            {
                strTable.Append("<span style='color:red'> Some problem in Query ! <span>");
            }
        }

        return strTable.ToString();
    }

    #endregion
    #region Bind issue Width
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CPrint[] BindIssueWidth(string Fabric, string Quality)
    {
        DataTable dt = new DataTable();
        List<CPrint> details = new List<CPrint>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            str = "Select Id,Width from fabricWidth where Fabric='" + Fabric + "' and Quality='" + Quality + "'  Order by Width";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                foreach (DataRow dtrow in dt.Rows)
                {
                    CPrint LPrint = new CPrint();
                    LPrint.DataId = dtrow["id"].ToString();
                    LPrint.DataValue = dtrow["Width"].ToString();

                    details.Add(LPrint);
                }
            }
        }
        return details.ToArray();
    }

    #endregion
    #region Check Account Copy Print
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string LockAccountCopy(string Compcode, string PONo, string MatType)
    {

        string str = "", Ret = "1";
        str = "update  po_acc set AccountCopy='Y'  where po_no in(select item from dbo.split('" + PONo + "',','))  and Compcode='" + Compcode + "'";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

        return Ret;
    }
    #endregion
    #region Get Auto FIll Data FOr General Po
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CPrint[] GetGeneralDet(string Accessory, string TypeId, string Size, string Colour, string FabricType,
        string Process, string UOM, string PurchaseType, string Buyer, string Vendor, string PO_Date)
    {
        Buyer = "0";

        string PORate = "0", PORateType = "";
        DataTable dt = new DataTable();
        List<CPrint> details = new List<CPrint>();

        string str = "", str1 = "";
        str = "Select dbo.OL_FUNGetPORate('" + FabricType + "','" + Accessory + "','" + TypeId + "','" + Size + "','" + Colour + "'";
        str += " ,'" + Process + "','" + UOM + "','" + PurchaseType + "','" + Buyer + "','" + Vendor + "','" + PO_Date + "')";


        str1 = "Select dbo.OL_FUNGetPORateType('" + FabricType + "','" + Accessory + "','" + TypeId + "','" + Size + "','" + Colour + "'";
        str1 += " ,'" + Process + "','" + UOM + "','" + PurchaseType + "','" + Buyer + "','" + Vendor + "')";


        PORate = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        PORateType = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str1).ToString();

        //PORateType = "B";
        //PORate = "5125.23";

        CPrint LPrint = new CPrint();
        LPrint.DataId = PORate.ToString();
        LPrint.DataValue = PORateType.ToString();
        details.Add(LPrint);


        return details.ToArray();
    }

    #endregion
    #region Bind Previous Rate Detail
    [WebMethod]
    public static List<Dictionary<string, object>> BindPreviousRateDet(int AccId, int TypeId, int SizeId, int ColourId, int VendorId, string SelItems, string Compcode)
    {

        DataTable dt = null;
        string str = "";

        str = " Select A.Accessory,T.[Type],S.Sizes Size,C.Name Colour,PMT.Alias Vendor,P.Rate,convert(varchar(15),p.PO_date,106) PO_date,P.Po_no";
        str += " from po_acc        P ";
        str += " Left Join Accessory        A     on P.Accessory=A.id";
        str += " Left Join [Type]            T     on P.[Type]=T.id";
        str += " Left Join SIZE1            S     on P.[Size]=S.id";
        str += " Left Join Colour            C     on P.[Colour]=C.id";
        str += " Left Join Pty_mt            PMT  on P.Vendor=PMT.id";
        str += " where P.Compcode='" + Compcode + "' and P.Accessory='" + AccId + "'";

        if (SelItems.IndexOf('1') > -1)
            str += " and P.[Type]='" + TypeId + "' ";
        if (SelItems.IndexOf('2') > -1)
            str += " and P.Size='" + SizeId + "' ";
        if (SelItems.IndexOf('3') > -1)
            str += " and P.COlour='" + ColourId + "' ";
        if (SelItems.IndexOf('4') > -1)
            str += " and P.Vendor='" + VendorId + "' ";


        str += " group by  A.Accessory,T.[Type],S.Sizes,C.Name ,PMT.Alias ,P.Rate,p.PO_date,P.Po_no";
        str += " Order by convert(date,p.PO_date,103) Desc,A.Accessory,T.[Type],S.Sizes,C.Name ,PMT.Alias";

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
    #region PO Exists Or Not
    [WebMethod]
    public static string CheckPOExists(string POno, string Compcode, string PO_Date, string POType, string Type)
    {

        //  POno = "PL18-68668";

        string RetVal = "0", strbind = "";
        strbind = "Select count(*) from po_Acc where po_no='" + POno + "' and CompCode='" + Compcode + "'";
        RetVal = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strbind).ToString();


        return RetVal;
    }
    #endregion
    #region Auto Select UOM
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CPrint[] SelectUOM(string Accessory, string TypeId, string Size, string Colour)
    {
        DataTable dt = new DataTable();
        List<CPrint> details = new List<CPrint>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            string str = "";
            str = "   Select A.UOM from   Accessory A  ";
            str += " where A.id='" + Accessory + "' ";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                foreach (DataRow dtrow in dt.Rows)
                {
                    CPrint LPrint = new CPrint();
                    LPrint.DataId = dtrow["UOM"].ToString();
                    LPrint.DataValue = dtrow["UOM"].ToString();
                    details.Add(LPrint);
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
    #region Bind MOQ Split Data
    [WebMethod]
    public static List<Dictionary<string, object>> GetMOQSplitData(string AccId, string TypeId, string SizeId, string ColourId
       , string UOMId, string BuyerId, string StyleId, string Key_number
        , string Process, string PONo, string Req_No
                )
    {

        DataTable dt = null;
        string str = "";

        str = "OL_ProcBindMOQSplitData 'A','" + AccId + "','" + TypeId + "','" + ColourId + "','" + SizeId + "','" + UOMId + "',";
        str += "'0','" + Process + "'," + BuyerId + ",'" + StyleId + "','" + Key_number + "','" + PONo + "','" + Req_No + "'";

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
    #region Save MOQ Split Data
    [WebMethod]
    public static string SaveMOQSplitData(CStock[] GridMaindata)
    {
        string str = "";
        int ret = 0;


        foreach (CStock Mainrow in GridMaindata.ToList())
        {
            str = " if not exists(select * from Ol_MOQ_SplitAcc where Req_No='" + Mainrow.Req_No + "' and Style='" + Mainrow.Style_ID + "' ";
            str += " and Key_Number='" + Mainrow.Key_Number + "' and AccId='" + Mainrow.Fabric_ID + "' and TypeId='" + Mainrow.print_ID + "' ";
            str += " and ColourId='" + Mainrow.Colour_ID + "'and SizeId='" + Mainrow.Quality_ID + "' and UOMID='" + Mainrow.Uom_ID + "' ";
            str += "  and Process='" + Mainrow.Process + "')";

            str += " Begin";
            str += " insert into Ol_MOQ_SplitAcc(Req_No,Style,Key_Number,AccId,TypeId,ColourId,SizeId,UOMID,Process,MOQ_Qty)";

            str += "  values('" + Mainrow.Req_No + "','" + Mainrow.Style_ID + "','" + Mainrow.Key_Number + "','" + Mainrow.Fabric_ID + "'";
            str += "  ,'" + Mainrow.print_ID + "','" + Mainrow.Colour_ID + "' ";
            str += " ,'" + Mainrow.Quality_ID + "','" + Mainrow.Uom_ID + "','" + Mainrow.Process + "','" + Mainrow.Issue_Qty + "')";
            str += " End";
            str += " else";

            str += " Begin";
            str += " Update  Ol_MOQ_SplitAcc set MOQ_Qty='" + Mainrow.Issue_Qty + "'";
            str += " where Req_No='" + Mainrow.Req_No + "' and Style='" + Mainrow.Style_ID + "' and Key_Number='" + Mainrow.Key_Number + "'";
            str += " and AccId='" + Mainrow.Fabric_ID + "' and TypeId='" + Mainrow.print_ID + "' and ColourId='" + Mainrow.Colour_ID + "'";
            str += " and SizeId='" + Mainrow.Quality_ID + "' and UOMID='" + Mainrow.Uom_ID + "' ";
            str += " and Process='" + Mainrow.Process + "'";

            str += " End";

            ret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

        }

        return ret.ToString();
    }

    #endregion
}