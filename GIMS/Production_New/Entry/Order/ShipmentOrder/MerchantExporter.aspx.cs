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

public partial class Production_New_Entry_Order_MerchantExporter_MerchantExporter : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string DeptID = string.Empty;
        string Compcode = string.Empty;
        string UserName = string.Empty;
        if (Request.QueryString["Dept_Id"] != null && Session["CookieConnection"] != null)
        {
           // DropDownList DDL_Premisis = this.Master.FindControl("DDL_Premisis") as DropDownList;

            Compcode = Session["CookieConnection"].ToString();

            //if (DDL_Premisis.SelectedValue != Compcode && DDL_Premisis.SelectedValue != "")
            //{
            //    Compcode = GetCompCode_PremisesID(DDL_Premisis.SelectedValue);
            //}
            //else if (DDL_Premisis.SelectedValue == "")
            //{
               // Compcode = Session["CookieConnection"].ToString();// "GG225";
            //}

            DeptID = Request.QueryString["Dept_Id"].ToString();
           
            UserName = Session["LoginName"].ToString();
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Session Expired');", true);
            return;
        }

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + Compcode + "','" + DeptID + "','" + UserName + "');", true);
    }


    #region Bind Grid
    [WebMethod]
    public static List<Dictionary<string, object>> GetShipMentDetaildata(string KeyNumber, string Depid, string PoNumber)
    {
        string str = "";
        DataTable dt = new DataTable();
        str = "Ol_ShipmentOrderFillData '" + KeyNumber + "','" + Depid + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        if (PoNumber != "0")
        {
            string query = "PoNumber in (" + PoNumber + ")";
            DataView view = new DataView(dt);
            view.RowFilter = query;

            dt = view.ToTable();
        }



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
    #region Bind Jobber
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static JobberName[] BindJobber()
    {
        string str = "";
        DataTable dt = new DataTable();
        List<JobberName> details = new List<JobberName>();
        str = " Select * from (Select 0 Id,'-Select-' Alias Union ";
        str += "SELECT PTY_MT.ID,PTY_MT.Alias FROM PTY_MT INNER JOIN jobberPro ON PTY_MT.Id = jobberPro.ptyName INNER JOIN PTY_MT_Type ";
        str += " ON PTY_MT.Id = PTY_MT_Type.PTY_MTID WHERE jobberPro.jobType = 'Packer' AND (PTY_MT.TYPE = 'Jobber' Or Pty_Mt_Type.Type= 'Jobber') ";
        str += " GROUP BY PTY_MT.ID,PTY_MT.Alias)P  Order by CASE WHEN Id <> 0 then Alias end  ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];



        foreach (DataRow dtrow in dt.Rows)
        {

            JobberName user = new JobberName();
            user.Id = dtrow["Id"].ToString();
            user.Jobber = dtrow["Alias"].ToString();
            details.Add(user);
        }

        return details.ToArray();
    }
    public class JobberName
    {
        public string Id { get; set; }
        public string Jobber { get; set; }
    }
    #endregion
    #region Generate Challan
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetChallan(string CompCode, string ChDate, string Buyer, string Dept_Id)
    {
        string str = "";
        DataTable dt = new DataTable();

        string Newchallan = "";
        str = "Select dbo.[OL_Fun_Generate_Chalan_ShippedOrder] ('" + CompCode + "','" + ChDate + "','" + Buyer + "'," + int.Parse(Dept_Id) + ",0) ChalanNo";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        if (dt.Rows.Count > 0)
            Newchallan = dt.Rows[0]["ChalanNo"].ToString();


        return Newchallan;
    }

    #endregion
    #region Bind Prod Premises
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static ProdPremisesName[] BindProdPremises()
    {
        string str = "";
        DataTable dtPremises = new DataTable();
        List<ProdPremisesName> details = new List<ProdPremisesName>();

        str = "Select * from (Select '0' Id,'-Select-' PREMISES,'0' CompCode union Select Id,PREMISES,ltrim(rtrim(CompCode))CompCode from PREMISES where Work_Online='Y') P";
        dtPremises = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dtPremises.Rows)
        {

            ProdPremisesName user = new ProdPremisesName();
            user.Premises = dtrow["PREMISES"].ToString();
            user.Compcode = dtrow["CompCode"].ToString();
            details.Add(user);
        }

        return details.ToArray();
    }
    public class ProdPremisesName
    {
        public string Premises { get; set; }
        public string Compcode { get; set; }
    }
    #endregion
    #region Bind Buyer
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static BuyerNameDet[] BindBuyer(string Shipped, string Challanno)
    {
        string str = "";
        DataTable dtPremises = new DataTable();
        List<BuyerNameDet> details = new List<BuyerNameDet>();

        str = "OL_BindShipmentDropDown '','',''," + Shipped + ",'" + Challanno + "'";
        dtPremises = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        DataView dv = dtPremises.DefaultView;
        dv.Sort = "BuyerName";
        dtPremises = dv.ToTable(true, "BuyerId", "BuyerName", "Jobber");

        foreach (DataRow dtrow in dtPremises.Rows)
        {

            BuyerNameDet user = new BuyerNameDet();
            user.Id = dtrow["BuyerId"].ToString();
            user.BuyerName = dtrow["BuyerName"].ToString();
            user.Jobber = dtrow["Jobber"].ToString();
            details.Add(user);
        }

        return details.ToArray();
    }
    public class BuyerNameDet
    {
        public string Id { get; set; }
        public string BuyerName { get; set; }
        public string Jobber { get; set; }
    }
    #endregion
    #region Bind Style
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static StyleNameDet[] BindStyle(string BuyerId, string Shipped, string Challanno)
    {
        string str = "";
        DataTable dtPremises = new DataTable();
        List<StyleNameDet> details = new List<StyleNameDet>();

        str = "OL_BindShipmentDropDown '" + BuyerId + "','',''," + Shipped + ",'" + Challanno + "'";
        dtPremises = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        DataView dv = dtPremises.DefaultView;
        dv.Sort = "STYLENO";
        dtPremises = dv.ToTable(true, "StyleID", "STYLENO");

        foreach (DataRow dtrow in dtPremises.Rows)
        {

            StyleNameDet user = new StyleNameDet();
            user.Id = dtrow["StyleID"].ToString();
            user.Style = dtrow["STYLENO"].ToString();
            details.Add(user);
        }

        return details.ToArray();
    }
    public class StyleNameDet
    {
        public string Id { get; set; }
        public string Style { get; set; }
    }
    #endregion
    #region Bind Key Number
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static KeyNoDet[] BindKeyNumber(string BuyerId, string StyleId, string Shipped, string Challanno)
    {
        string str = "";
        DataTable dtPremises = new DataTable();
        List<KeyNoDet> details = new List<KeyNoDet>();

        str = "OL_BindShipmentDropDown '" + BuyerId + "','" + StyleId + "',''," + Shipped + ",'" + Challanno + "'";
        dtPremises = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        DataView dv = dtPremises.DefaultView;
        dv.Sort = "KEY_NUMBER";
        dtPremises = dv.ToTable(true, "KEY_NUMBER");

        foreach (DataRow dtrow in dtPremises.Rows)
        {
            KeyNoDet user = new KeyNoDet();
            user.KeyNumber = dtrow["KEY_NUMBER"].ToString();
            details.Add(user);
        }

        return details.ToArray();
    }
    public class KeyNoDet
    {
        public string KeyNumber { get; set; }
    }
    #endregion
    #region Bind Jobber Address
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetJobberAddress(string jobber)
    {
        string str = "";
        string JobberAddress = "";

        str = "GetJobberAddress " + jobber + "";
        JobberAddress = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        return JobberAddress;
    }

    #endregion
    #region Bind Party
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static PartyName[] BindParty(string CompCode)
    {
        DataTable dt = new DataTable();
        List<PartyName> details = new List<PartyName>();
        string str = "Sp_BindParty_ShipmentChallan '" + CompCode + "','1'";
        //string str = "Sp_BindParty_ShipmentChallan '' ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];


        foreach (DataRow dtrow in dt.Rows)
        {

            PartyName Party = new PartyName();
            Party.Id = dtrow["Id"].ToString();
            Party.Name = dtrow["Name"].ToString();
            details.Add(Party);
        }

        return details.ToArray();
    }
    public class PartyName
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }
    #endregion
    #region Bind Challan
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static ChallanNo[] BindChallanNo(string CompCode, string PartyId, string PoProcessType)
    {

        DataTable dt = new DataTable();
        List<ChallanNo> details = new List<ChallanNo>();

        string str = "SP_BindCh_OrdNo '" + CompCode + "'," + PartyId + "," + PoProcessType + ",'1'";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];


        foreach (DataRow dtrow in dt.Rows)
        {

            ChallanNo ChOrdNo = new ChallanNo();
            ChOrdNo.ChordNo = dtrow["Ch_ORd_No"].ToString();

            details.Add(ChOrdNo);
        }

        return details.ToArray();
    }
    public class ChallanNo
    {
        public string ChordNo { get; set; }

    }
    #endregion
    #region Bind Main Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindJquerySearchGrid(string Ch_ordNo, string CompCode, string POProcessType, string PartyId, string Ch_ordDate, string PopupType)
    {


        DataTable dt = new DataTable();
        string str = "";
        //if (PopupType == "0")
        //    str = "OL_SPSearchBindSHipmentOrder '" + Ch_ordNo.Trim() + "','" + CompCode.Trim() + "','31','" + Ch_ordDate + "','" + (PartyId == "0" ? "" : PartyId) + "'";
        //else
        //    str = "OL_SPSearchBindSHipmentOrder '" + Ch_ordNo.Trim() + "','" + CompCode.Trim() + "','" + POProcessType.Trim() + "','" + Ch_ordDate + "','" + (PartyId == "0" ? "" : PartyId) + "'";

        if (PopupType == "0")
            str = "OL_SPSearchBindSHipmentOrder '" + Ch_ordNo.Trim() + "','" + CompCode.Trim() + "','31','" + Ch_ordDate + "','" + (PartyId == "0" ? "" : PartyId) + "'";
        else
            str = "OL_SPSearchBindSHipmentOrder '" + Ch_ordNo.Trim() + "','','" + POProcessType.Trim() + "','" + Ch_ordDate + "','" + (PartyId == "0" ? "" : PartyId) + "'";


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
    #region Bind Currency
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CurrencyDet[] BindCurrency()
    {

        DataTable dt = new DataTable();
        List<CurrencyDet> details = new List<CurrencyDet>();

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, " select distinct Currency from COUNTRY where Currency <>''  Order by Currency asc").Tables[0];



        foreach (DataRow dtrow in dt.Rows)
        {

            CurrencyDet CurrDet = new CurrencyDet();
            CurrDet.Currency = dtrow["Currency"].ToString();

            details.Add(CurrDet);
        }

        return details.ToArray();
    }
    public class CurrencyDet
    {
        public string Currency { get; set; }

    }
    #endregion
    #region Bind Currency Rate
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindCurrRate(string CurrName)
    {

        DataTable dt = new DataTable();


        string str = "Select top 1 Rate from currencyConv where currency='" + CurrName + "' and  toDate< GETDATE() order by toDate desc";
        string MaxRate = "";
        MaxRate = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

        return MaxRate;
    }

    #endregion
    #region Bind Po Number
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static PoNo[] BindPoNumber(string KeyNo, string Shipped)
    {
        DataTable dt = new DataTable();
        List<PoNo> details = new List<PoNo>();

        string str = "OL_BindShipmentDropDown '','','" + KeyNo + "'," + Shipped + "";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];



        foreach (DataRow dtrow in dt.Rows)
        {

            PoNo PONUMBER = new PoNo();
            PONUMBER.PONUMBER = dtrow["PONUMBER"].ToString();

            details.Add(PONUMBER);
        }

        return details.ToArray();
    }

    public class PoNo
    {
        public string PONUMBER { get; set; }

    }
    #endregion
    #region Bind Buyer Address
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static BuyerAddressDet[] BindBuyerAddress()
    {

        DataTable dt = new DataTable();
        List<BuyerAddressDet> details = new List<BuyerAddressDet>();

        string str = "SELECT Distinct M.ID, M.NAME FROM PTY_MT m Left JOIN PTY_MT_Type  d ON m.Id = D.PTY_MTID    Where D.type = 'Store' Order by 2";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            BuyerAddressDet BuyerAdd = new BuyerAddressDet();
            BuyerAdd.Id = dtrow["ID"].ToString();
            BuyerAdd.NAME = dtrow["NAME"].ToString();

            details.Add(BuyerAdd);
        }

        return details.ToArray();
    }
    public class BuyerAddressDet
    {
        public string Id { get; set; }
        public string NAME { get; set; }

    }
    #endregion
    #region Bind Final destination Country
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CountryName[] BindCountry()
    {

        DataTable dt = new DataTable();
        List<CountryName> details = new List<CountryName>();

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select Id,Country from Country order by COUNTRY").Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CountryName Countryname = new CountryName();
            Countryname.Id = dtrow["ID"].ToString();
            Countryname.Country = dtrow["Country"].ToString();

            details.Add(Countryname);
        }

        return details.ToArray();
    }
    public class CountryName
    {
        public string Id { get; set; }
        public string Country { get; set; }

    }
    #endregion
    #region Save GridData
      public class GridJdata
    {

        public string KeyNo { get; set; }
        public string Print { get; set; }
        public string Colour { get; set; }
        public string ChallanNo { get; set; }
        public string CurrQty1 { get; set; }
        public string CurrQty2 { get; set; }
        public string CurrQty3 { get; set; }
        public string CurrQty4 { get; set; }
        public string CurrQty5 { get; set; }
        public string CurrQty6 { get; set; }
        public string CurrQty7 { get; set; }
        public string CurrQty8 { get; set; }
        public string CurrQty9 { get; set; }
        public string CurrQty10 { get; set; }
        public string CurrQty11 { get; set; }
        public string CurrQty12 { get; set; }
        public string CurrQty13 { get; set; }
        public string CurrQty14 { get; set; }
        public string CurrQty15 { get; set; }
        public string Rate { get; set; }
        public string CartnFrom { get; set; }
        public string CartnTo { get; set; }
        public string InvoiceNo { get; set; }
        public string Status { get; set; }
        public string PoProcessType { get; set; }
        public string Remarks { get; set; }
        public string OrderDate { get; set; }
        public string CompCode { get; set; }
        public string Jobber { get; set; }
        public string ComputerName { get; set; }
        public string LoginName { get; set; }
        public string VehicleNo { get; set; }
        public string Currency { get; set; }
        public string CurrRate { get; set; }
        public string BuyerAddress { get; set; }
        public string Duty { get; set; }
        public string Stax { get; set; }
        public string Disc_Per { get; set; }
        public string Freight { get; set; }
        public string Penalty { get; set; }
        public string ShippedMode { get; set; }
        public string ContainerNo { get; set; }
        public string DriverName { get; set; }
        public string DriverID { get; set; }
        public string FinalDestination { get; set; }
        public string OwnVehicle { get; set; }
        public string FreightType { get; set; }
        public string ActCompcode { get; set; }
        public string BalCurrent { get; set; }
        public string PoNumber { get; set; }
        public string DESCRIPTION { get; set; }

    }
    #endregion
    #region Save Carton Detail
    [WebMethod]
    public static string InsertData(GridCatondata[] GridJdata, string CartonChallanNo, string Compcode)
    {

        int ret = 0;

        foreach (GridCatondata row in GridJdata.ToList())
        {

            SqlParameter[] paramsToStore = new SqlParameter[14];

            paramsToStore[0] = new SqlParameter("@ChallanNo", SqlDbType.NVarChar);
            paramsToStore[0].Value = CartonChallanNo;

            paramsToStore[1] = new SqlParameter("@InvNo", SqlDbType.NVarChar);
            paramsToStore[1].Value = row.InvoiceNO;

            paramsToStore[2] = new SqlParameter("@Type", SqlDbType.NVarChar);
            paramsToStore[2].Value = row.Type;

            paramsToStore[3] = new SqlParameter("@Description", SqlDbType.NVarChar);
            paramsToStore[3].Value = row.Desc;

            paramsToStore[4] = new SqlParameter("@Length", SqlDbType.Float);
            paramsToStore[4].Value = (row.Length == "" ? "0" : row.Length);

            paramsToStore[5] = new SqlParameter("@Width", SqlDbType.Float);
            paramsToStore[5].Value = (row.Width == "" ? "0" : row.Width);

            paramsToStore[6] = new SqlParameter("@Height", SqlDbType.Float);
            paramsToStore[6].Value = (row.Height == "" ? "0" : row.Height);

            paramsToStore[7] = new SqlParameter("@UOM", SqlDbType.NVarChar);
            paramsToStore[7].Value = row.Uom;

            paramsToStore[8] = new SqlParameter("@Ctns", SqlDbType.Float);
            paramsToStore[8].Value = (row.Cartns == "" ? "0" : row.Cartns);

            paramsToStore[9] = new SqlParameter("@Volweight", SqlDbType.Float);
            paramsToStore[9].Value = (row.VolWeight == "" ? "0" : row.VolWeight);

            paramsToStore[10] = new SqlParameter("@Grossweight", SqlDbType.Float);
            paramsToStore[10].Value = (row.GrossWeight == "" ? "0" : row.GrossWeight);

            paramsToStore[11] = new SqlParameter("@Netweight", SqlDbType.Float);
            paramsToStore[11].Value = (row.NetWeight == "" ? "0" : row.NetWeight);

            paramsToStore[12] = new SqlParameter("@NetNetweight", SqlDbType.Float);
            paramsToStore[12].Value = (row.NetNetWeight == "" ? "0" : row.NetNetWeight);

            paramsToStore[13] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
            paramsToStore[13].Value = Compcode;

            ret += int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Ol_SPInsertCartonDetail", paramsToStore).ToString());

        }


        return CartonChallanNo;
    }

    public class GridCatondata
    {

        public string InvoiceNO { get; set; }
        public string Type { get; set; }
        public string Desc { get; set; }
        public string Length { get; set; }
        public string Width { get; set; }
        public string Height { get; set; }
        public string Uom { get; set; }
        public string Cartns { get; set; }
        public string VolWeight { get; set; }
        public string GrossWeight { get; set; }
        public string NetWeight { get; set; }
        public string NetNetWeight { get; set; }

    }

    #endregion
    #region Bind EditDetail 1
    [WebMethod]//, string Deptid,string TypeFlag
    public static List<Dictionary<string, object>> BindEditChallan1(string Ch_ordNo, string Dept_id, string TypeFlag)
    {
        string str = "";
        DataTable dt = new DataTable();       
        str = "OL_SPBindShippedOrderOnEdit '" + Ch_ordNo + "' ,'" + Dept_id + "'";
       
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[3];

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
    #region Bind EditDetail 2
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static List<Dictionary<string, object>> BindEditChallan2(string Ch_ordNo, string Dept_id, string TypeFlag)
    {
        string str = "";
        DataTable dt = new DataTable();
        if (TypeFlag == "0")
        {
            str = "OL_SPBindShippedOrderOnEdit '" + Ch_ordNo + "' ,'" + Dept_id + "'";
        }
        else
        {
            str = "OL_SPBindShippedOrderOnEdit '" + Ch_ordNo + "' ,'31'";
        }

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[1];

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
    #region Bind EditDetail 3
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static List<Dictionary<string, object>> BindEditChallan3(string Ch_ordNo, string Dept_id, string TypeFlag)
    {
        string str = "";
        DataTable dt = new DataTable();
        if (TypeFlag == "0")
        {
            str = "OL_SPBindShippedOrderOnEdit '" + Ch_ordNo + "' ,'" + Dept_id + "'";
        }
        else
        {
            str = "OL_SPBindShippedOrderOnEdit '" + Ch_ordNo + "' ,'31'";
        }

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[2];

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
    #region Bind EditDetail 4
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static List<Dictionary<string, object>> BindEditChallan4(string Ch_ordNo, string Dept_id, string TypeFlag)
    {
        string str = "";
        DataTable dt = new DataTable();
        if (TypeFlag == "0")
        {
            str = "OL_SPBindShippedOrderOnEdit '" + Ch_ordNo + "' ,'" + Dept_id + "'";
        }
        else
        {
            str = "OL_SPBindShippedOrderOnEdit '" + Ch_ordNo + "' ,'31'";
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
    #region Set Permission
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Permission[] GetPermission(string LoginName)
    {
        GGWebService WService = new GGWebService();
        DataTable dt = new DataTable();
        List<Permission> details = new List<Permission>();
        Permission Permision = new Permission();
        dt = WService.GetPermissions("SHIPMENTORDER", LoginName);

        DataView Dv = dt.DefaultView;
        Dv.RowFilter = " PermissionName = 'DELETESHIPMETCHALLAN' ";
        Permision.DELETE = Dv.Count == 0 ? "0" : "1";

        Dv.RowFilter = "PermissionName = 'DELETESHIPMETCHALLAN' ";
        Permision.DELETE = Dv.Count == 0 ? "0" : "1";

        Dv.RowFilter = "PermissionName = 'IMPORT' ";
        Permision.IMPORT = Dv.Count == 0 ? "0" : "1";

        Dv.RowFilter = "PermissionName = 'UPDATE' ";
        Permision.SAVE = Dv.Count == 0 ? "0" : "1";

        Dv.RowFilter = "PermissionName = 'PRINT' ";
        Permision.PRINT = Dv.Count == 0 ? "1" : "1";

        details.Add(Permision);

        return details.ToArray();
    }

    public class Permission
    {
        public string SAVE { get; set; }
        public string IMPORT { get; set; }
        public string DELETE { get; set; }
        public string PRINT { get; set; }

    }
    #endregion
    #region Delete Challan
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string DeleteChallan(string challanNo, string DeptId)
    {
        int ret = 0;
        try
        {
            string StrDel = "SP_OLDeleteShP_Merchant '" + challanNo + "'," + DeptId + " ";
            ret = int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrDel).ToString());
        }
        catch { }


        return ret.ToString();
    }


    #endregion
    #region Validate Challan
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string ValiDateCurrChallanExist(string ChallaNo)
    {
        string Exist = "0";
        string StrDel = "Select * from Production where Ch_Ord_No='" + ChallaNo + "' ";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrDel).Tables[0];

        if (dt.Rows.Count > 0 && ChallaNo != "")
        {
            Exist = "1";
        }

        return Exist;
    }


    #endregion
    public static string GetCompCode_PremisesID(string premisesid)
    {
        string strget = "select id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1' and id='" + premisesid + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
        return dt.Rows[0]["CompCode"].ToString();

    }

 

    #region Save Merchant  Exporter
    [WebMethod]
    public static string SaveMerchantExporter(string ShipChallan, string MerexportChallan, string Compcode, string ManuFrom)
    {
        string ret = "";
        string strget = "select * from Production where ch_ord_no ='" + MerexportChallan + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];

        if (dt.Rows.Count == 0)
        {            
            string str = "Ol_Insert_ship_MerchantOrder '" + MerexportChallan + "','" + ShipChallan + "','" + Compcode + "','" + ManuFrom + "'";
            ret = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        }

        return ret.ToString();
    }
    #endregion
    #region Get Challan Date
    [WebMethod]
    public static string GetDateWholidaydate(string NewDate)
    {
        string ret = "";
      //  string str = "Select top 1 REPLACE(convert(varchar(20),DDate, 106), ' ', '-')  CDate from DaysList where Holiday=0  and DDate<=convert(varchar(30),'" + NewDate + "',106) order by DDate desc";
        string str = "Select top 1 convert(varchar(20),DDate, 106)  CDate from DaysList where Holiday=0  and DDate<=convert(varchar(30),'" + NewDate + "',106) order by DDate desc";
        ret = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        return ret.ToString();
    }
    #endregion

    #region Set Confirm Permission
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string ConfirmStatus(string ChallanDate)
    {
        string Count = "0";
        string str = "Select Count(*) from Shipment_Confirm  where isnull([Status],'')<>'Confirm' and Challan_Date='" + ChallanDate + "'";

        str = "if exists (Select * from Shipment_Confirm  where  Challan_Date='" + ChallanDate + "')";
        str += " Select Count(*) from Shipment_Confirm  where isnull([Status],'')<>'Confirm' and Challan_Date='" + ChallanDate + "' ";
        str += " else ";
        str += " Select 2";
        Count = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

        return Count;
    }


    #endregion


}