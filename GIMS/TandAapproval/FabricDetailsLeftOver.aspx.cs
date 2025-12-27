using GIMS.Models;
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

public partial class TandAapproval_FabricDetailsLeftOver_JS : System.Web.UI.Page
{
    #region Load Event
    GGWebService WService = new GGWebService();

    protected void Page_Load(object sender, EventArgs e)
    {

        string MatType = "";

        string UserControlID = "";
        string KeyNumber = "";
        string PrintID = "0";
        string ColorID = "0";
        string MaterialID = "0";
        string Type = "0";

        string Compcode = "";
        string Username = "";
        string Compname = "";
        string UserId = "";

        if (Session["CookieConnection"] == null)
        {
            // ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Session Expired !');", true);
        }
        else
        {
            Compcode = Session["CookieConnection"].ToString();
            Username = Session["LoginName"].ToString();
            Compname = HttpContext.Current.Request.UserHostAddress;
            // UserId = Session["UID"].ToString();
        }


        DataTable dtt = WService.GetPermissions("ADMIN", Username);

        DataView Dv = dtt.DefaultView;
        Dv.RowFilter = " PermissionName = 'COSTING' ";
        if (Dv.Count == 0)
        {
            return;
        }

        if (Request.QueryString["UserControlID"] != null)
        {
            UserControlID = Request.QueryString["UserControlID"].ToString();
        }
        if (Request.QueryString["MatType"] != null)
        {
            MatType = Request.QueryString["MatType"].ToString();
        }

        if (Request.QueryString["KeyNumber"] != null)
        {
            KeyNumber = Request.QueryString["KeyNumber"].ToString();
        }
        if (Request.QueryString["Compcode"] != null)
        {
            Compcode = Request.QueryString["Compcode"].ToString();
        }
        if (Request.QueryString["PrintID"] != null && Request.QueryString["PrintID"] != "")
        {
            PrintID = Request.QueryString["PrintID"].ToString();
        }

        if (Request.QueryString["ColorID"] != null && Request.QueryString["ColorID"] != "")
        {
            ColorID = Request.QueryString["ColorID"].ToString();
        }
        if (Request.QueryString["MaterialID"] != null && Request.QueryString["MaterialID"] != "")
        {
            MaterialID = Request.QueryString["MaterialID"].ToString();
        }
        if (Request.QueryString["AccID"] != null && Request.QueryString["AccID"] != "")
        {
            MaterialID = Request.QueryString["AccID"].ToString();
        }
        if (Request.QueryString["Type"] != null && Request.QueryString["Type"] != "")
        {
            Type = Request.QueryString["Type"].ToString();
        }
        if (Type == "2")
            MatType = "A";

        string Query = "Select OrderQty from OrderCalcQty where KEY_NUMBER = '" + KeyNumber + "'";

        Query = " Select Case when EO.ShippedStatus=1 then 'Shipped' when EO.ShippedStatus=2 then 'Cancelled' when EO.ShippedStatus=0 then 'Un Shipped' end Status, ";
        Query += " O.ShippedQty,O.Descr,P.Alias Buyer,O.OrderQty ,";
        Query += "  EO.OCR_Fab,EO.OCR_acc,isnull(EO.OCR_ACC_USER,'') OCR_ACC_USER,isnull(EO.OCR_FAB_USER,'') OCR_FAB_USER,EO.OCR_Fab_Date,EO.OCR_ACC_Date";
        Query += "   from OrderCalcQty  O ";
        Query += " Left Join EXPORT_ORDER EO On O.KEY_NUMBER=EO.KEY_NUMBER";
        Query += " Left Join PTY_MT P On EO.BUYER_NAME=P.Id";
        Query += " where O.KEY_NUMBER = '" + KeyNumber + "'";


        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Query).Tables[0];

        string Status = dt.Rows[0]["Status"].ToString();
        string ShippedQty = dt.Rows[0]["ShippedQty"].ToString();
        string BOQty = dt.Rows[0]["OrderQty"].ToString();
        string Descr = dt.Rows[0]["Descr"].ToString();
        string Buyer = dt.Rows[0]["Buyer"].ToString();

        string OCR_Fab = dt.Rows[0]["OCR_Fab"].ToString();
        string OCR_acc = dt.Rows[0]["OCR_acc"].ToString();
        string OCR_FAB_USER = dt.Rows[0]["OCR_FAB_USER"].ToString();
        string OCR_ACC_USER = dt.Rows[0]["OCR_ACC_USER"].ToString();
        string OCR_Fab_Date = dt.Rows[0]["OCR_Fab_Date"].ToString();
        string OCR_ACC_Date = dt.Rows[0]["OCR_ACC_Date"].ToString();
        string OCRMSG = "";


        if (OCR_Fab == "Y" && MatType == "F")
        {
            OCRMSG = "OCR Updated By :- " + dt.Rows[0]["OCR_FAB_USER"].ToString() + " (" + dt.Rows[0]["OCR_Fab_Date"].ToString() + ")";
        }
        if (OCR_acc == "Y" && MatType == "A")
        {
            OCRMSG = "OCR Updated By :- " + dt.Rows[0]["OCR_acc_USER"].ToString() + " (" + dt.Rows[0]["OCR_acc_Date"].ToString() + ")";
        }


        dtt = WService.GetPermissions("OCR", Username);

        int ImgConfirm = 0, btn_Fabric = 0, btn_Accessory = 0, btn_Both = 0, FabricationAvg = 0, FinalRateUpdation = 0, MRCAPrint = 0, ActLeftOverUpdation = 0;

        Dv = dtt.DefaultView;
        Dv.RowFilter = " PermissionName = 'UPDATION' ";
        ImgConfirm = Dv.Count == 0 ? 0 : 1;

        Dv.RowFilter = " PermissionName = 'FABRICUPDATION' ";
        btn_Fabric = Dv.Count == 0 ? 0 : 1;

        Dv.RowFilter = " PermissionName = 'ACCESSORYUPDATION' ";
        btn_Accessory = Dv.Count == 0 ? 0 : 1;

        Dv.RowFilter = " PermissionName = 'BOTHUPDATION' ";
        btn_Both = Dv.Count == 0 ? 0 : 1;

        Dv.RowFilter = " PermissionName = 'FABRICATIONAVG' ";
        FabricationAvg = Dv.Count == 0 ? 0 : 1;

        Dv.RowFilter = " PermissionName = 'FINALRATEUPDATION' ";
        FinalRateUpdation = Dv.Count == 0 ? 0 : 1;

        Dv.RowFilter = " PermissionName = 'MRCA' ";
        MRCAPrint = Dv.Count == 0 ? 0 : 1;

        Dv.RowFilter = " PermissionName = 'ACTLEFTOVERUPDATION' ";
        ActLeftOverUpdation = Dv.Count == 0 ? 0 : 1;

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + MatType + "','" + Compcode + "','" + Username + "','" + Compname +
            "','" + UserId + "','" + UserControlID + "','" + KeyNumber + "','" + PrintID + "','" + ColorID + "','" + MaterialID + "','" + Type + "','" + BOQty +
            "','" + ImgConfirm + "','" + btn_Fabric + "','" + btn_Accessory + "','" + btn_Both + "','" + FabricationAvg + "','" + FinalRateUpdation +
            "','" + Descr + "','" + Buyer + "','" + ShippedQty + "','" + Status + "','" + OCRMSG + "','" + MRCAPrint + "','" + ActLeftOverUpdation + "');", true);
    }
    #endregion
    #region Bind Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindGrid(string stage, string KeyNumber, string MatType, string MatID, string ColorId, string PrintID, string ItemType)
    {

        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        SqlCommand cmd = new SqlCommand("sp_SelectFabAccStatus_Test", con);
        cmd.CommandType = CommandType.StoredProcedure;
        con.Open();
        DataSet ds = new DataSet();

        cmd.Parameters.AddWithValue("@KeyNumber", KeyNumber);
        //=============================================================
        if (stage == "5")
            cmd.Parameters.AddWithValue("@Stage", 3);
        else if (stage == "6")
            cmd.Parameters.AddWithValue("@Stage", 4);
        else
            cmd.Parameters.AddWithValue("@Stage", stage);
        //=============================================================
        cmd.Parameters.AddWithValue("@MaterialType", MatType);
        if (MatID == "0")
            cmd.Parameters.AddWithValue("@MaterialID", "");
        else
            cmd.Parameters.AddWithValue("@MaterialID", MatID);
        if (ColorId == "0")
            cmd.Parameters.AddWithValue("@ColorID", "");
        else
            cmd.Parameters.AddWithValue("@ColorID", ColorId);
        if (PrintID == "0")
            cmd.Parameters.AddWithValue("@PrintID", "");
        else
            cmd.Parameters.AddWithValue("@PrintID", PrintID);

        cmd.Parameters.AddWithValue("@ItemType", ItemType);
        SqlDataAdapter da = new SqlDataAdapter(cmd);

        da.Fill(ds);

        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in ds.Tables[0].Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in ds.Tables[0].Columns)
            {
                row.Add(col.ColumnName, dr[col]);
            }

            rows.Add(row);
        }
        return rows;
    }
    #endregion
    #region Refresh Data
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static int RefreshData(string KeyNumber)
    {
        int Ret = 0;


        SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        SqlConnectionStringBuilder connectionStringBuilder = new SqlConnectionStringBuilder(connection.ConnectionString);
        DataSet ds = new DataSet();

        connectionStringBuilder.ConnectTimeout = 0;
        connection.ConnectionString = connectionStringBuilder.ConnectionString;
        connection.Open();
        string Query = "TriggerKeyNoUpDatetion '" + KeyNumber + "'";

        SqlCommand command = new SqlCommand(Query, connection);
        command.CommandType = CommandType.Text;
        command.CommandTimeout = connection.ConnectionTimeout;
        try
        {
            Ret = command.ExecuteNonQuery();
        }
        catch (Exception e)
        {
            Ret = 0;
        }
        connection.Close();


        return Ret;
    }
    #endregion
    #region Confirm OCR
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static int Confirm_OCR(string KeyNumber, string Username, string UserId, string MatType)
    {
        int Ret = 0;
        string Query = "";
        if (MatType == "F")
        {
            Query = "Update Export_Order Set OCR_Fab = 'Y',OCR_Fab_Date=getdate(),OCR_FAB_USER='" + Username + "'   where Key_Number ='" + KeyNumber + "'";
        }
        else
        {
            Query = "Update Export_Order Set OCR_acc = 'Y',OCR_acc_Date=getdate(),OCR_ACC_USER='" + Username + "'  where Key_Number ='" + KeyNumber + "'";
        }

        Ret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, Query);

        Query = "Update export_order Set OCR_Mail_Flag='Y', OCR_Mail_Flag_Date = Getdate() Where Isnull(OCR_Mail_Flag,'') <> 'Y' And OCR_Fab = 'Y' And OCR_Acc = 'Y' And OCR_IE = 'Y' And OCR_Prod = 'Y' And Key_number ='" + KeyNumber + "' ";

        Ret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, Query);

        return Ret;
    }
    #endregion
    #region Update Rate
    [WebMethod]
    public static int UpdateFabRate(CGriddata[] CGriddata, int UpdateType)
    {
        General objgen = new General();

        string str = "";
        int Ret = 0;
        foreach (CGriddata Item in CGriddata.ToList())
        {
            if (Item.MaterialType == "A")
            {
                if (UpdateType == 0)
                {
                    if (Item.FinalRate != "" && Item.FinalRate != "0")
                    {
                        str = " update Grn_acc set FinalRate = '" + Item.FinalRate + "' where Key_NUmber = '" + Item.Key_Number + "' and Accessory = " + Item.MaterialID + " ";
                        str += " and [Type] = " + Item.AccType + " and [Size] = " + Item.Size + " and [Colour] = " + Item.ColorID + "  ";
                        str += " and Process  = '" + Item.Process + "'";
                    }
                    else
                    {
                        str = " update Grn_acc set FinalRate =null where Key_NUmber = '" + Item.Key_Number + "' and Fabric = " + Item.MaterialID + " ";
                        str += " and [Print] = " + Item.AccType + " and [Colour] = " + Item.Size + " and [Colour] = " + Item.QualityID + "  ";
                        str += " and Process  = '" + Item.Process + "'";
                    }
                    Ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
                }
                else if (UpdateType == 1)
                {
                    if ((Item.ActLeftOver != "" && Item.ActLeftOver != "0") || Item.Mat_Remarks != "")
                    {
                        str = " update Ol_OrderSpecification Set  ActLeftOver='" + (Item.ActLeftOver == "" ? "0" : Item.ActLeftOver) + "',Mat_Remarks='" + Item.Mat_Remarks + "' where id = " + Item.ID;
                        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

                        str = " update Grn_acc set ActLeftOver = '" + (Item.ActLeftOver == "" ? "0" : Item.ActLeftOver) + "',ActLeftOver_User='" + objgen.GetUser() + "',ActLeftOver_DTTM=getdate(),Mat_Remarks='" + Item.Mat_Remarks + "' where Key_NUmber = '" + Item.Key_Number + "' and Accessory = " + Item.MaterialID + " ";
                        str += " and [Type] = " + Item.AccType + " and [Size] = " + Item.Size + " and [Colour] = " + Item.ColorID + "  ";
                        str += " and Process  = '" + Item.Process + "'";
                    }
                    else
                    {
                        str = " update Grn_acc set ActLeftOver =  null,ActLeftOver_User='" + objgen.GetUser() + "',ActLeftOver_DTTM=getdate() where Key_NUmber = '" + Item.Key_Number + "' and Accessory = " + Item.MaterialID + " ";
                        str += " and [Type] = " + Item.AccType + " and [Size] = " + Item.Size + " and [Colour] = " + Item.ColorID + "  ";
                        str += " and Process  = '" + Item.Process + "'";
                    }
                    Ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);


                }
            }
            else
            {
                if (UpdateType == 0)
                {
                    if (Item.FinalRate != "" && Item.FinalRate != "0")
                    {
                        str = " update Grn_Fab set FinalRate = '" + Item.FinalRate + "' where Key_NUmber = '" + Item.Key_Number + "' and Fabric = " + Item.MaterialID + " ";
                        str += " and [Print] = " + Item.PrintID + " and [Colour] = " + Item.ColorID + " and [Quality] = " + Item.QualityID + "  ";
                        str += " and case when isnull(ProcessWF,'') = '' then Process else ProcessWF end = '" + Item.Process + "'";
                    }
                    else
                    {
                        str = " update Grn_Fab set FinalRate =null where Key_NUmber = '" + Item.Key_Number + "' and Fabric = " + Item.MaterialID + " ";
                        str += " and [Print] = " + Item.PrintID + " and [Colour] = " + Item.ColorID + " and [Quality] = " + Item.QualityID + "  ";
                        str += " and case when isnull(ProcessWF,'') = '' then Process else ProcessWF end = '" + Item.Process + "'";
                    }
                    Ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
                }
                else if (UpdateType == 1)
                {
                    if ((Item.ActLeftOver != "" && Item.ActLeftOver != "0") || Item.Mat_Remarks != "")
                    {
                        str = " update Ol_OrderSpecification Set  ActLeftOver='" + (Item.ActLeftOver == "" ? "0" : Item.ActLeftOver) + "',Mat_Remarks='" + Item.Mat_Remarks + "' where id = " + Item.ID;
                        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

                        str = " update Grn_Fab set ActLeftOver = '" + (Item.ActLeftOver == "" ? "0" : Item.ActLeftOver) + "',ActLeftOver_User='" + objgen.GetUser() + "',ActLeftOver_DTTM=getdate(),Mat_Remarks='" + Item.Mat_Remarks + "'  where Key_NUmber = '" + Item.Key_Number + "' and Fabric = " + Item.MaterialID + " ";
                        str += " and [Print] = " + Item.PrintID + " and [Colour] = " + Item.ColorID + " and [Quality] = " + Item.QualityID + "  ";
                        str += " and case when isnull(ProcessWF,'') = '' then Process else ProcessWF end = '" + Item.Process + "'";
                    }
                    else
                    {
                        str = " update Grn_Fab set ActLeftOver =null where Key_NUmber = '" + Item.Key_Number + "' and Fabric = " + Item.MaterialID + " ";
                        str += " and [Print] = " + Item.PrintID + " and [Colour] = " + Item.ColorID + " and [Quality] = " + Item.QualityID + "  ";
                        str += " and case when isnull(ProcessWF,'') = '' then Process else ProcessWF end = '" + Item.Process + "'";
                    }
                    Ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
                }
            }



        }

        return Ret;
    }
    public class CGriddata
    {
        public string MaterialType { get; set; }
        public string MaterialID { get; set; }
        public string PrintID { get; set; }
        public string ColorID { get; set; }
        public string Size { get; set; }
        public string AccType { get; set; }
        public string QualityID { get; set; }
        public string Style { get; set; }
        public string BuyerID { get; set; }
        public string Process { get; set; }
        public string Key_Number { get; set; }
        public string FinalRate { get; set; }
        public string ItemType { get; set; }
        public string ChallanNo { get; set; }
        public string Challandt { get; set; }
        public string Type { get; set; }

        public string Debit_Mark_CLR { get; set; }
        public string FOC_CLR { get; set; }
        public string CutAndWaste_CLR { get; set; }
        public string Debit_Qty { get; set; }
        public string FOC { get; set; }
        public string CutAndWaste { get; set; }
        public string ID { get; set; }
        public string ActLeftOver { get; set; }
        public string Mat_Remarks { get; set; }
    }
    #endregion
    #region Bind CommandData
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CGriddata[] BindCommandData(string Key_Number, string MatType)
    {

        DataSet ds = new DataSet();
        List<CGriddata> details = new List<CGriddata>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            string strbind = "";
            strbind = "[sp_SelectFabAccStatus_Test] '" + Key_Number + "',5,'" + MatType + "','','','',0";

            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);

                foreach (DataRow dtrow in ds.Tables[0].Rows)
                {
                    CGriddata DataLst = new CGriddata();
                    DataLst.ItemType = dtrow["ItemType"].ToString();
                    DataLst.ChallanNo = dtrow["ChallanNo"].ToString();
                    DataLst.Challandt = dtrow["Challandt"].ToString();
                    DataLst.Process = dtrow["Process"].ToString();
                    DataLst.Type = dtrow["Type"].ToString();

                    details.Add(DataLst);
                }
            }
        }
        return details.ToArray();
    }
    #endregion
    #region Bind FOC Detail
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CGriddata[] BindFOCDetails(string Key_Number, string MatType, string MatId, string PrintId, string ColourId, string QualitId, string Process)
    {

        DataSet ds = new DataSet();
        List<CGriddata> details = new List<CGriddata>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            string strbind = "";
            strbind = "[sp_SelectFabAccStatus_Test] '" + Key_Number + "',5,'" + MatType + "','','','',0";

            strbind = "select max(isnull(Debit_Mark_CLR,'')) Debit_Mark_CLR, max(Isnull(FOC_CLR,'')) FOC_CLR, max(Isnull(CutAndWaste_CLR,'')) CutAndWaste_CLR,";
            strbind += "(Cast(Round(Isnull(sum(Debit_Mark),0),0) as int)) Debit_Qty, (Cast(Round(Isnull(SUM(FOC),0),0) as int)) FOC";
            strbind += " , (Cast(Round(isnull(Sum(CutAndWaste),0),0) as int)) CutAndWaste from OL_OrderSpecification ";
            strbind += " where Key_Number='" + Key_Number + "' ";
            strbind += " AND MaterialID='" + MatId + "'";
            strbind += " AND ColorID='" + ColourId + "' ";
            strbind += " AND PrintID='" + PrintId + "' ";
            strbind += " AND QualityID='" + QualitId + "'";
            strbind += " AND Process='" + Process + "' ";
            strbind += " AND materialType='" + MatType + "'";


            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);

                foreach (DataRow dtrow in ds.Tables[0].Rows)
                {
                    CGriddata DataLst = new CGriddata();
                    DataLst.Debit_Mark_CLR = dtrow["Debit_Mark_CLR"].ToString();
                    DataLst.FOC_CLR = dtrow["FOC_CLR"].ToString();
                    DataLst.CutAndWaste_CLR = dtrow["CutAndWaste_CLR"].ToString();
                    DataLst.Debit_Qty = dtrow["Debit_Qty"].ToString();
                    DataLst.FOC = dtrow["FOC"].ToString();
                    DataLst.CutAndWaste = dtrow["CutAndWaste"].ToString();

                    details.Add(DataLst);
                }
            }
        }
        return details.ToArray();
    }
    #endregion
}