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

public partial class Production_New_View_Palla_ProductionPallaEntryReceived : System.Web.UI.Page
{

    #region "Global" "Variable"

    CommanClass commanclass = new CommanClass();
    CommonProduction Prodclass = new CommonProduction();
    static int SaveCount = 0;

    #endregion
    public static string DeptID = "";
    #region "Pageload"
    GGWebService ggService = new GGWebService();
    protected void Page_Load(object sender, EventArgs e)
    {
        string dept_id = string.Empty;
        string edit = string.Empty;
        string Date = string.Empty;
        string StyleID = string.Empty;
        string ComcodePremises = string.Empty;
        string KeyNo = string.Empty;
        string StyleName = string.Empty;
        string ProcessName = string.Empty;
        string Buyer = string.Empty;
        string Jobber = string.Empty;
        string challanNo = string.Empty;
        string CompCode = string.Empty;
        string DeliveryDate = string.Empty;
        string LoginName = string.Empty;
        string EmbType = string.Empty;
        string OrderType = string.Empty;
        string ProcessType = string.Empty;
        string DConvertDate = string.Empty;

        if (Request.QueryString["edit"] != null)
        {
            edit = Request.QueryString["edit"].ToString();
        }
        if (Request.QueryString["StyleID"] != null)
        {
            StyleName = commanclass.GetStyleName(Request.QueryString["StyleID"].ToString());
            StyleID = Request.QueryString["StyleID"].ToString();
        }
        if (Request.QueryString["Date"] != null)
        {
            Date = Request.QueryString["Date"].ToString();
        }
        if (Request.QueryString["dept_id"] != null)
        {
            dept_id = Request.QueryString["dept_id"].ToString();
            DeptID = dept_id;
            OrderType = Prodclass.GetProcessType(dept_id);
        }
        if (Request.QueryString["KeyNo"] != null)
        {
            KeyNo = Request.QueryString["keyNo"].ToString();
        }

        if (Request.QueryString["Buyer"] != null)
        {
            Buyer = commanclass.GetBuyerName(Request.QueryString["Buyer"].ToString());
        }
        if (Request.QueryString["Premises"] != null)
        {
            ComcodePremises = Request.QueryString["Premises"].ToString();
        }

        if (Request.QueryString["ProcessName"] != null)
        {
            ProcessName = Request.QueryString["ProcessName"].ToString();
        }
        if (Request.QueryString["Jobber"] != null)
        {
            Jobber = Request.QueryString["Jobber"].ToString();
        }
        if (Request.QueryString["challanNo"] != null)
        {
            challanNo = Request.QueryString["challanNo"].ToString();
        }

        if (Request.QueryString["ActProType"].ToString() != "Palla")
        {
            EmbType = "";
        }
        else if (Request.QueryString["EmbType"] != null)
        {
            EmbType = Request.QueryString["EmbType"].ToString();
        }

        if (Request.QueryString["ProcessType"] != null)
        {
            ProcessType = Request.QueryString["ProcessType"].ToString();
        }

        if (Session["CookieConnection"] != null)
        {
            CompCode = Session["CookieConnection"].ToString();
        }
        if (Session["LoginName"] != null)
        {
            LoginName = Session["LoginName"].ToString();
        }

        if (edit.ToUpper() != "EDIT")
        {
            DeliveryDate = commanclass.GetDeliveryDateFun(KeyNo);
            DConvertDate = Convert.ToDateTime(DeliveryDate).ToString("dd-MMM-yyyy");
        }

        DataTable dtt = new DataTable();
        int SpecialPer = 0;

        dtt = ggService.GetPermissions("Production", LoginName);
        DataView BOMPermission = new DataView();
        BOMPermission = dtt.DefaultView;
        BOMPermission.RowFilter = "PermissionName = 'SPECIALPER' ";
        if (BOMPermission.Count > 0)
        {
            SpecialPer = 1;
        }
        var ApiPort = "http://localhost:50229/api/";
        ApiPort = ConfigurationManager.AppSettings["ApiPort"].ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "JSLoadMethod('" + edit + "','" + StyleName + "','" + StyleID + "','" + Date
              + "','" + dept_id + "','" + OrderType + "','" + KeyNo + "','" + Buyer + "','" + ComcodePremises + "','" + ProcessName
              + "','" + Jobber + "','" + challanNo + "','" + EmbType + "','" + ProcessType + "','" + CompCode + "','" + LoginName
              + "','" + DConvertDate + "','" + SpecialPer + "','" + ApiPort + "');", true);


    }
    #endregion
    #region "ADD" "Mode"

    #region "Bind" "Grid" "Production" "Palla"
    [WebMethod]
    public static List<Dictionary<string, object>> BindGridPallaOrder(string Dept, string StyleID, string Premises, string key_number, string EmbType, string ProcessType
        , string Vendor,string DDate)
    {

        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;

        DataTable dtRecipie = null;
        SqlParameter[] param = new SqlParameter[8];

        param[0] = new SqlParameter("@DeptId", SqlDbType.VarChar);
        param[0].Value = Dept;

        param[1] = new SqlParameter("@StyleId", SqlDbType.VarChar);
        param[1].Value = StyleID;

        param[2] = new SqlParameter("@key_number", SqlDbType.VarChar);
        param[2].Value = key_number;

        param[3] = new SqlParameter("@loginPremises", SqlDbType.VarChar);
        param[3].Value = Premises;

        param[4] = new SqlParameter("@EmbType", SqlDbType.VarChar);
        param[4].Value = EmbType;

        param[5] = new SqlParameter("@Prodtype", SqlDbType.VarChar);
        param[5].Value = ProcessType;

        param[6] = new SqlParameter("@Vendor", SqlDbType.VarChar);
        param[6].Value = Vendor;

        param[7] = new SqlParameter("@DDate", SqlDbType.VarChar);
        param[7].Value = DDate;

        dtRecipie = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString()
            , CommandType.StoredProcedure, "sp_Production_PallaBal", param).Tables[0];
        if (dtRecipie.Rows.Count > 0)
        {
            foreach (DataRow dr in dtRecipie.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dtRecipie.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
        }
        return rows;
    }
    #endregion

    #region "Bind" "Grid" "Header" "Text"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static ProReceived[] BindGridHeaderText(string edp_number, string Mode)
    {
        CommanClass commanclass = new CommanClass();
        DataTable dtsize = commanclass.GetSizeId(edp_number);
        string size_type = "";

        if (dtsize.Rows.Count > 0)
        {
            if (Mode.Trim().ToUpper() == "ADD MODE")
            {
                size_type = dtsize.Rows[0]["size_type"].ToString();
            }
            else
            {
                size_type = dtsize.Rows[0]["size_type"].ToString();
            }
        }

        string str = string.Empty;
        str = "select * from size_ma where id='" + size_type + "'";
        DataTable dtsize1 = new DataTable();
        dtsize1 = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        List<ProReceived> details = new List<ProReceived>();
        ProReceived HeaderText = new ProReceived();

        if (dtsize1.Rows.Count > 0)
        {

            HeaderText.s1 = dtsize1.Rows[0]["S1"].ToString();
            HeaderText.s2 = dtsize1.Rows[0]["S2"].ToString();
            HeaderText.s3 = dtsize1.Rows[0]["S3"].ToString();
            HeaderText.s4 = dtsize1.Rows[0]["S4"].ToString();
            HeaderText.s5 = dtsize1.Rows[0]["S5"].ToString();
            HeaderText.s6 = dtsize1.Rows[0]["S6"].ToString();
            HeaderText.s7 = dtsize1.Rows[0]["S7"].ToString();
            HeaderText.s8 = dtsize1.Rows[0]["S8"].ToString();
            HeaderText.s9 = dtsize1.Rows[0]["S9"].ToString();
            HeaderText.s10 = dtsize1.Rows[0]["S10"].ToString();
            HeaderText.s11 = dtsize1.Rows[0]["S11"].ToString();
            HeaderText.s12 = dtsize1.Rows[0]["S12"].ToString();
            HeaderText.s13 = dtsize1.Rows[0]["S13"].ToString();
            HeaderText.s14 = dtsize1.Rows[0]["S14"].ToString();
            HeaderText.s15 = dtsize1.Rows[0]["S15"].ToString();
            details.Add(HeaderText);

        }

        return details.ToArray();


    }

    #endregion
    #region "Bind" "Grid" "Production" "Palla" "Check balance"
    [WebMethod]
    public static List<Dictionary<string, object>> BindGridProdIssue(string KeyNumber, string CompCode, string StrParam_1, string StrParam
        , string StrParam_2, string Ch_Ord_No, string PartyID, string required_for, string DepTId, string StyleID)
    {
        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        DataTable dtRecipie = null;

        string str = "Select isnull(required_for,'') required_for  from JOBCODE  where Code = " + DepTId + " ";
        dtRecipie = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        if (dtRecipie.Rows[0]["required_for"] != "")
        {
            string firststr = ""; string SecondStr = "";
            firststr = "Select Edpno, Sum(s1+s2+s3+s4+s5+s6+s7+s8+s9+s10+s11+s12+s13+s14+s15) As Qty From Production";
            firststr += " Where keyno = '" + KeyNumber + "' And PoProcessType = " + DepTId + "  Group By EdpNo ";
            StrParam = firststr + StrParam;

            SecondStr = "Select Edpno, Sum(S1) As S1, Sum(S2) As S2,";
            SecondStr += "Sum(S3) As S3, Sum(S4) As S4, Sum(S5) As S5, Sum(S6) As S6, Sum(S7) As S7, Sum(S8)";
            SecondStr += "As S8, Sum(S9) As S9, Sum(S10) As S10, Sum(S11) As S11, Sum(S12) As S12, Sum(S13) ";
            SecondStr += "As S13, Sum(S14) As S14, Sum(S15) As S15 From Production Where keyno =  '" + KeyNumber + "'";
            SecondStr += "And PoProcessType = " + DepTId + "  Group By EdpNo";
            StrParam_2 = SecondStr + StrParam_2;


            SqlParameter[] param = new SqlParameter[10];
            param[0] = new SqlParameter("@key_number", SqlDbType.VarChar);
            param[0].Value = KeyNumber;
            param[1] = new SqlParameter("@CompCode", SqlDbType.VarChar);
            param[1].Value = CompCode;
            param[2] = new SqlParameter("@StrParam_1", SqlDbType.VarChar);
            param[2].Value = StrParam_1;
            param[3] = new SqlParameter("@StrParam", SqlDbType.VarChar);
            param[3].Value = StrParam;
            param[4] = new SqlParameter("@StrParam_2", SqlDbType.VarChar);
            param[4].Value = StrParam_2;
            param[5] = new SqlParameter("@Ch_Ord_No", SqlDbType.VarChar);
            param[5].Value = Ch_Ord_No;
            param[6] = new SqlParameter("@PartyID", SqlDbType.VarChar);
            param[6].Value = PartyID;
            param[7] = new SqlParameter("@required_for", SqlDbType.VarChar);
            param[7].Value = required_for;
            param[8] = new SqlParameter("@DeprtID", SqlDbType.VarChar);
            param[8].Value = DepTId;
            param[9] = new SqlParameter("@StyleID", SqlDbType.VarChar);
            param[9].Value = StyleID;
            
            dtRecipie = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "[Sp_Fabrication_Avg_Check_Accessory_new]", param).Tables[0];
            if (dtRecipie.Rows.Count > 0)
            {
                foreach (DataRow dr in dtRecipie.Rows)
                {
                    row = new Dictionary<string, object>();
                    foreach (DataColumn col in dtRecipie.Columns)
                    {
                        row.Add(col.ColumnName, dr[col]);
                    }
                    rows.Add(row);
                }
            }
        }

        return rows;
    }
    #endregion
    #region "Bind" "All" "DropDown"
    #region Bind Jobber :
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static ProReceived[] BindJobber(string KeyNo, string DeptID, string EmbType, string Premises)
    {

        List<ProReceived> details = new List<ProReceived>();
        CommanClass commanclass = new CommanClass();
        DataTable dt = new DataTable();
        string str = "";
        str = "sp_BindJobber '" + KeyNo + "', '" + DeptID + "','" + EmbType + "','" + Premises + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dtrow in dt.Rows)
            {
                ProReceived Obj = new ProReceived();
                Obj.NAME = dtrow["NAME"].ToString();
                Obj.ptyName = dtrow["Id"].ToString();
                Obj.UnitInHouse = dtrow["UnitInHouse"].ToString();
                details.Add(Obj);
            }
        }
        return details.ToArray();

    }

    #endregion
    #region Bind Alias :
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindAlias(string CompCode, string Jobber)
    {
        DataTable dt = new DataTable();
        CommanClass commanclass = new CommanClass();
        // string  jobtype= commanclass.GetJobberRec(Dep_id);
        string Alias = string.Empty;

        string str = string.Empty;
        str += "select top 1 Alias,NAME from Alias_Master left join PTY_MT on PTY_MT.Id=Alias_Master.Party   where CompCode='" + CompCode + "' and party='" + Jobber + "'  ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        if (dt.Rows.Count > 0)
        {
            Alias = dt.Rows[0]["Alias"].ToString();
        }
        else
        {
            Alias = "0";
        }
        return Alias;
    }
    #endregion
    #endregion
    #region "Bind" "Generate" "ChallanNo"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GenerateChallanNo(string compcode, string date, string Dept, string EmbType, string Jobber)
    {
        string lblchallanno = "";
        string str = string.Empty;
        str = "select [dbo].[OL_Fun_Generate_Chalan_Emp] ('" + compcode + "','" + date + "', '" + Dept + "','" + EmbType + "','" + Jobber + "') ChalanNo";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
            lblchallanno = dt.Rows[0]["ChalanNo"].ToString();
        return lblchallanno.ToString();
    }
    #endregion
    #region "Bind" "Job Work Cost" "Rate" :
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindJobCostRate(string ddlJobber)
    {

        string str = "Select UnitInHouse from PTY_MT where Id = " + ddlJobber;
        string rate = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0].Rows[0][0].ToString();
        return rate;

    }

    #endregion
    #region "Bind" "Check" "Session"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CountSession(string CompCode, string LoginName)
    {
        string retVal = "1";


        if (CompCode == "" || CompCode == null || LoginName == null || LoginName == "")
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
    #endregion
    #region "Save" "Add" "And" "Edit"
    [WebMethod]
    public static int InsertData(ProReceived[] GridJdata, string lblMode, string lblchallanno, string RPremises, string lblkeyNo, string RDate, string lbl_StyleID
        , string lbl_ColorID, string lbl_PrintID, string LoginName, string dep_id, string lbledpnumber, string ddlJobber, string txtremark, string DDLWorkType
        , string DDLCostType, string TxtCost, string lblProcessName, string EmbType, string InvoiceNo, string InvoiceDt
        , string Floor, string AliasCompany)
    {

        //if (SaveCount != 0)
        //    return 1;
        //SaveCount++;
        int ret = 0;
        DataTable dtchallan = new DataTable();

        CommanClass commanclass = new CommanClass();
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        conn.Open();

        if (lblMode.Trim().ToUpper() == "ADD MODE")
        {
            //string StrCheck = "Select * from Production where Ch_Ord_No='" + lblchallanno + "' ";
            //DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrCheck).Tables[0];
            //if (dt.Rows.Count > 0)
            //{
            //    lblchallanno = GenerateChallanNo(RPremises, RDate, dep_id, EmbType);
            //}

            try
            {
                //string StrCheck = " SELECT * FROM Production_M WHERE Ch_Ord_No = '" + lblchallanno + "' ";
                //DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrCheck).Tables[0];
                //if (dt.Rows.Count > 0)
                //{
                //    lblchallanno = GenerateChallanNo(RPremises, RDate, dep_id, EmbType);
                //}

                //StrCheck = " insert into Production_M(Ch_Ord_No,CompCode)  values('" + lblchallanno + "','" + RPremises + "')";
                //SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrCheck);

            }
            catch
            {
                return 0;
            }


            using (SqlTransaction trans = conn.BeginTransaction(IsolationLevel.ReadUncommitted))
            {
                try
                {
                    int ccount = 0;
                   // string StrCheck = " SELECT * FROM Production_M WHERE Ch_Ord_No = '" + lblchallanno + "' ";
                   // DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrCheck).Tables[0];
                   // if (dt.Rows.Count > 0)
                   // {
                        lblchallanno = GenerateChallanNo(RPremises, RDate, dep_id, EmbType, ddlJobber);
                    //}

                    if (GridJdata.ToList().Count > 0)
                    {
                        string StrCheck = " insert into Production_M(Ch_Ord_No,CompCode)  values('" + lblchallanno + "','" + RPremises + "')";
                        SqlHelper.ExecuteNonQuery(trans, CommandType.Text, StrCheck);
                    }

                    if (lblchallanno != "")
                    {
                        foreach (ProReceived row in GridJdata.ToList())
                        {
                            if (row.s1 != "0" || row.s2 != "0" || row.s3 != "0" || row.s4 != "0" || row.s5 != "0" || row.s6 != "0" || row.s7 != "0"
                                 || row.s8 != "0" || row.s9 != "0" || row.s10 != "0" || row.s11 != "0" || row.s12 != "0" || row.s13 != "0" || row.s14 != "0" || row.s15 != "0")
                            {
                                SqlParameter[] paramsToStore = new SqlParameter[39];
                                paramsToStore[0] = new SqlParameter("@Style", SqlDbType.NVarChar);
                                paramsToStore[0].Value = row.StyelID;

                                paramsToStore[1] = new SqlParameter("@ColorID", SqlDbType.Int);
                                paramsToStore[1].Value = int.Parse(row.ColorID == "" ? "0" : row.ColorID);

                                paramsToStore[2] = new SqlParameter("@PrintID", SqlDbType.Int);
                                paramsToStore[2].Value = int.Parse(row.PrintID == "" ? "0" : row.PrintID);

                                paramsToStore[3] = new SqlParameter("@ss1", SqlDbType.Int);
                                paramsToStore[3].Value = int.Parse(row.s1 == "" ? "0" : row.s1);

                                paramsToStore[4] = new SqlParameter("@ss2", SqlDbType.Int);
                                paramsToStore[4].Value = int.Parse(row.s2 == "" ? "0" : row.s2);

                                paramsToStore[5] = new SqlParameter("@ss3", SqlDbType.Int);
                                paramsToStore[5].Value = int.Parse(row.s3 == "" ? "0" : row.s3);

                                paramsToStore[6] = new SqlParameter("@ss4", SqlDbType.Int);
                                paramsToStore[6].Value = int.Parse(row.s4 == "" ? "0" : row.s4);

                                paramsToStore[7] = new SqlParameter("@ss5", SqlDbType.Int);
                                paramsToStore[7].Value = int.Parse(row.s5 == "" ? "0" : row.s5);

                                paramsToStore[8] = new SqlParameter("@ss6", SqlDbType.Int);
                                paramsToStore[8].Value = int.Parse(row.s6 == "" ? "0" : row.s6);

                                paramsToStore[9] = new SqlParameter("@ss7", SqlDbType.Int);
                                paramsToStore[9].Value = int.Parse(row.s7 == "" ? "0" : row.s7);

                                paramsToStore[10] = new SqlParameter("@ss8", SqlDbType.Int);
                                paramsToStore[10].Value = int.Parse(row.s8 == "" ? "0" : row.s8);

                                paramsToStore[11] = new SqlParameter("@ss9", SqlDbType.Int);
                                paramsToStore[11].Value = int.Parse(row.s9 == "" ? "0" : row.s9);

                                paramsToStore[12] = new SqlParameter("@ss10", SqlDbType.Int);
                                paramsToStore[12].Value = int.Parse(row.s10 == "" ? "0" : row.s10);

                                paramsToStore[13] = new SqlParameter("@ss11", SqlDbType.Int);
                                paramsToStore[13].Value = int.Parse(row.s11 == "" ? "0" : row.s11);

                                paramsToStore[14] = new SqlParameter("@ss12", SqlDbType.Int);
                                paramsToStore[14].Value = int.Parse(row.s12 == "" ? "0" : row.s12);

                                paramsToStore[15] = new SqlParameter("@ss13", SqlDbType.Int);
                                paramsToStore[15].Value = int.Parse(row.s13 == "" ? "0" : row.s13);

                                paramsToStore[16] = new SqlParameter("@ss14", SqlDbType.Int);
                                paramsToStore[16].Value = int.Parse(row.s14 == "" ? "0" : row.s14);

                                paramsToStore[17] = new SqlParameter("@ss15", SqlDbType.Int);
                                paramsToStore[17].Value = int.Parse(row.s15 == "" ? "0" : row.s15);

                                paramsToStore[18] = new SqlParameter("@Date", SqlDbType.NVarChar);
                                paramsToStore[18].Size = 50;
                                paramsToStore[18].Value = RDate;

                                paramsToStore[19] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                                paramsToStore[19].Size = 50;
                                paramsToStore[19].Value = RPremises;

                                paramsToStore[20] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                                paramsToStore[20].Size = 50;
                                paramsToStore[20].Value = LoginName;

                                paramsToStore[21] = new SqlParameter("@ComputerName", SqlDbType.NVarChar);
                                paramsToStore[21].Size = 50;
                                paramsToStore[21].Value = HttpContext.Current.Request.UserHostAddress;

                                paramsToStore[22] = new SqlParameter("@dep_id", SqlDbType.Int);
                                paramsToStore[22].Size = 50;
                                paramsToStore[22].Value = int.Parse(dep_id);

                                paramsToStore[23] = new SqlParameter("@KEyNo", SqlDbType.NVarChar);
                                paramsToStore[23].Value = lblkeyNo;

                                paramsToStore[24] = new SqlParameter("@EdpNo", SqlDbType.NVarChar);
                                paramsToStore[24].Value = row.EdpNO;

                                paramsToStore[25] = new SqlParameter("@party", SqlDbType.Int);
                                paramsToStore[25].Value = ddlJobber;

                                paramsToStore[26] = new SqlParameter("@NewOrderNo", SqlDbType.VarChar);
                                paramsToStore[26].Value = lblchallanno;

                                paramsToStore[27] = new SqlParameter("@mode", SqlDbType.VarChar);
                                paramsToStore[27].Value = "1";

                                paramsToStore[28] = new SqlParameter("@embType", SqlDbType.VarChar);
                                paramsToStore[28].Value = EmbType;


                                paramsToStore[29] = new SqlParameter("@remark", SqlDbType.VarChar);
                                paramsToStore[29].Value = txtremark;

                                paramsToStore[30] = new SqlParameter("@WorkType", SqlDbType.VarChar);
                                paramsToStore[30].Value = DDLWorkType;

                                paramsToStore[31] = new SqlParameter("@CostType", SqlDbType.VarChar);
                                paramsToStore[31].Value = DDLCostType;

                                paramsToStore[32] = new SqlParameter("@Cost", SqlDbType.VarChar);
                                paramsToStore[32].Value = TxtCost;

                                paramsToStore[33] = new SqlParameter("@FromParty", SqlDbType.VarChar);
                                paramsToStore[33].Value = "";//ddlFromParty.SelectedValue;

                                paramsToStore[34] = new SqlParameter("@orderNo", SqlDbType.VarChar);
                                paramsToStore[34].Value = row.OrderNo;

                                paramsToStore[35] = new SqlParameter("@InvoiceNo", SqlDbType.VarChar);
                                paramsToStore[35].Value = InvoiceNo;

                                paramsToStore[36] = new SqlParameter("@InvoiceDt", SqlDbType.VarChar);
                                paramsToStore[36].Value = InvoiceDt;

                                paramsToStore[37] = new SqlParameter("@Floor", SqlDbType.VarChar);
                                paramsToStore[37].Value = Floor;

                                paramsToStore[38] = new SqlParameter("@AliasCompany", SqlDbType.Int);
                                paramsToStore[38].Value = AliasCompany;

                                //  ret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_InsertProdOrder_Palla", paramsToStore);
                                ret += SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "sp_InsertProdOrder_Palla", paramsToStore);

                                ccount++;
                            }
                        }

                        if (ccount > 0)
                        {
                            trans.Commit();

                            string LogS = " GetProductionLogTransNo '" + RDate + "' ";
                            var TransNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, LogS);

                            LogS = " Sp_Production_log '" + lblchallanno + "','" + RDate + "','" + TransNo + "', 'After','" + LoginName + "', '" + HttpContext.Current.Request.UserHostAddress + "'";
                            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, LogS);


                        }
                        else
                        {
                            ret = 0;
                            trans.Rollback();
                        }


                        //trans.Commit();
                    }
                }
                catch
                {
                    trans.Rollback();
                    ret = 0;
                }
                finally
                {
                    conn.Close();

                    string StrCheck = " SELECT * FROM Production WHERE Ch_Ord_No = '" + lblchallanno + "' ";
                    DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrCheck).Tables[0];
                    if (dt.Rows.Count == 0)
                    {
                        StrCheck = " Delete FROM Production_M WHERE Ch_Ord_No = '" + lblchallanno + "' ";
                        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrCheck);
                    }

                }
            }

            return ret;

        }  //Add Mode Complete.
        //********************Edit Mode Start
        else
        {

            string LogS = " GetProductionLogTransNo '" + RDate + "' ";
            var TransNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, LogS);

            LogS = " Sp_Production_log '" + lblchallanno + "','" + RDate + "','" + TransNo + "', 'Before','" + LoginName + "', '" + HttpContext.Current.Request.UserHostAddress + "'";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, LogS);


            using (SqlTransaction trans = conn.BeginTransaction())
            {
                try
                {
                    foreach (ProReceived row in GridJdata.ToList())
                    {
                        SqlParameter[] paramsToStore = new SqlParameter[36];

                        paramsToStore[0] = new SqlParameter("@Style", SqlDbType.NVarChar);
                        paramsToStore[0].Size = 200;
                        paramsToStore[0].Value = row.StyelID;

                        paramsToStore[1] = new SqlParameter("@ColorID", SqlDbType.Int);
                        paramsToStore[1].Value = int.Parse(row.ColorID == "" ? "0" : row.ColorID);

                        paramsToStore[2] = new SqlParameter("@PrintID", SqlDbType.Int);
                        paramsToStore[2].Value = int.Parse(row.PrintID == "" ? "0" : row.PrintID);

                        paramsToStore[3] = new SqlParameter("@ss1", SqlDbType.Int);
                        paramsToStore[3].Value = int.Parse(row.s1 == "" ? "0" : row.s1);

                        paramsToStore[4] = new SqlParameter("@ss2", SqlDbType.Int);
                        paramsToStore[4].Value = int.Parse(row.s2 == "" ? "0" : row.s2);

                        paramsToStore[5] = new SqlParameter("@ss3", SqlDbType.Int);
                        paramsToStore[5].Value = int.Parse(row.s3 == "" ? "0" : row.s3);

                        paramsToStore[6] = new SqlParameter("@ss4", SqlDbType.Int);
                        paramsToStore[6].Value = int.Parse(row.s4 == "" ? "0" : row.s4);

                        paramsToStore[7] = new SqlParameter("@ss5", SqlDbType.Int);
                        paramsToStore[7].Value = int.Parse(row.s5 == "" ? "0" : row.s5);

                        paramsToStore[8] = new SqlParameter("@ss6", SqlDbType.Int);
                        paramsToStore[8].Value = int.Parse(row.s6 == "" ? "0" : row.s6);

                        paramsToStore[9] = new SqlParameter("@ss7", SqlDbType.Int);
                        paramsToStore[9].Value = int.Parse(row.s7 == "" ? "0" : row.s7);

                        paramsToStore[10] = new SqlParameter("@ss8", SqlDbType.Int);
                        paramsToStore[10].Value = int.Parse(row.s8 == "" ? "0" : row.s8);

                        paramsToStore[11] = new SqlParameter("@ss9", SqlDbType.Int);
                        paramsToStore[11].Value = int.Parse(row.s9 == "" ? "0" : row.s9);

                        paramsToStore[12] = new SqlParameter("@ss10", SqlDbType.Int);
                        paramsToStore[12].Value = int.Parse(row.s10 == "" ? "0" : row.s10);

                        paramsToStore[13] = new SqlParameter("@ss11", SqlDbType.Int);
                        paramsToStore[13].Value = int.Parse(row.s11 == "" ? "0" : row.s11);

                        paramsToStore[14] = new SqlParameter("@ss12", SqlDbType.Int);
                        paramsToStore[14].Value = int.Parse(row.s12 == "" ? "0" : row.s12);

                        paramsToStore[15] = new SqlParameter("@ss13", SqlDbType.Int);
                        paramsToStore[15].Value = int.Parse(row.s13 == "" ? "0" : row.s13);

                        paramsToStore[16] = new SqlParameter("@ss14", SqlDbType.Int);
                        paramsToStore[16].Value = int.Parse(row.s14 == "" ? "0" : row.s14);

                        paramsToStore[17] = new SqlParameter("@ss15", SqlDbType.Int);
                        paramsToStore[17].Value = int.Parse(row.s15 == "" ? "0" : row.s15);


                        paramsToStore[18] = new SqlParameter("@Date", SqlDbType.NVarChar);
                        paramsToStore[18].Value = RDate;

                        paramsToStore[19] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                        paramsToStore[19].Value = RPremises;


                        paramsToStore[20] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                        paramsToStore[20].Value = LoginName;

                        paramsToStore[21] = new SqlParameter("@ComputerName", SqlDbType.NVarChar);
                        paramsToStore[21].Value = HttpContext.Current.Request.UserHostAddress;

                        paramsToStore[22] = new SqlParameter("@dep_id", SqlDbType.Int);
                        paramsToStore[22].Value = int.Parse(dep_id);

                        paramsToStore[23] = new SqlParameter("@KEyNo", SqlDbType.NVarChar);
                        paramsToStore[23].Value = lblkeyNo;

                        paramsToStore[24] = new SqlParameter("@EdpNo", SqlDbType.NVarChar);
                        paramsToStore[24].Value = row.EdpNO;


                        paramsToStore[25] = new SqlParameter("@party", SqlDbType.Int);
                        paramsToStore[25].Value = ddlJobber;

                        paramsToStore[26] = new SqlParameter("@NewOrderNo", SqlDbType.VarChar);
                        paramsToStore[26].Value = lblchallanno;

                        paramsToStore[27] = new SqlParameter("@mode", SqlDbType.VarChar);
                        paramsToStore[27].Value = "2";

                        paramsToStore[28] = new SqlParameter("@embType", SqlDbType.VarChar);
                        paramsToStore[28].Value = EmbType;//drpCodes.SelectedValue;

                        paramsToStore[29] = new SqlParameter("@remark", SqlDbType.VarChar);
                        paramsToStore[29].Value = txtremark;

                        paramsToStore[30] = new SqlParameter("@WorkType", SqlDbType.VarChar);
                        paramsToStore[30].Value = DDLWorkType;

                        paramsToStore[31] = new SqlParameter("@CostType", SqlDbType.VarChar);
                        paramsToStore[31].Value = DDLCostType;

                        paramsToStore[32] = new SqlParameter("@Cost", SqlDbType.VarChar);
                        paramsToStore[32].Value = TxtCost;

                        paramsToStore[33] = new SqlParameter("@FromParty", SqlDbType.VarChar);
                        paramsToStore[33].Value = "";//ddlFromParty.SelectedValue;

                        paramsToStore[34] = new SqlParameter("@orderNo", SqlDbType.VarChar);
                        paramsToStore[34].Value = row.OrderNo;

                        paramsToStore[35] = new SqlParameter("@AliasCompany", SqlDbType.VarChar);
                        paramsToStore[35].Value = AliasCompany;

                        int ret2 = 0;
                        ret2 = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_InsertProdOrder_Palla", paramsToStore);
                        ret = ret + ret2;
                    }
                    
                    trans.Commit();
                    LogS = " Sp_Production_log '" + lblchallanno + "','" + RDate + "','" + TransNo + "', 'After','" + LoginName + "', '" + HttpContext.Current.Request.UserHostAddress + "'";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, LogS);
                                       
                }
                catch
                {
                    trans.Rollback();
                    ret = 0;
                }
                finally
                {
                    conn.Close();
                }
            }

            return ret;

        }
    }

    #endregion
    #region "Edit" "Mode"
    #region Bind Alleditfield
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static ProReceived[] Alleditfield(string DDLChalanNO, string Dept_Id, string EmbType)
    {
        CommanClass commanclass = new CommanClass();

        List<ProReceived> details = new List<ProReceived>();

        DataTable dt = new DataTable();

        SqlParameter[] param = new SqlParameter[3];
        param[0] = new SqlParameter("@ChallanNo", SqlDbType.VarChar);
        param[0].Value = DDLChalanNO;
        param[1] = new SqlParameter("@Deptid", SqlDbType.VarChar);
        param[1].Value = Dept_Id;
        param[2] = new SqlParameter("@EmbType", SqlDbType.VarChar);
        param[2].Value = EmbType;

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "[sp_BindChallanPalla]", param).Tables[0];

        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dtrow in dt.Rows)
            {
                ProReceived Obj = new ProReceived();

                Obj.Buyer = dt.Rows[0]["BuyerName"].ToString();
                Obj.KeyNo = dt.Rows[0]["KeyNo"].ToString();
                Obj.Style = dt.Rows[0]["StyleNo"].ToString();
                Obj.Date = dt.Rows[0]["Ch_Ord_Dt"].ToString();
                Obj.remark = dt.Rows[0]["remark"].ToString();
                Obj.embType = dt.Rows[0]["embType"].ToString();
                Obj.DeliveryDate = Convert.ToDateTime(commanclass.GetDeliveryDateFun(dt.Rows[0]["KeyNo"].ToString())).ToString("dd-MMM-yyyy");
                details.Add(Obj);

            }


        }
        return details.ToArray();
    }

    #endregion

    #region Bind Grid CommProductionGrdEdit
    [WebMethod]
    public static List<Dictionary<string, object>> BindGridPallaOrderEdit(string DDLChalanNO, string Dept_Id, string EmbType)
    {

        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        DataTable dt = new DataTable();
        SqlParameter[] param = new SqlParameter[3];
        param[0] = new SqlParameter("@ChallanNo", SqlDbType.VarChar);
        param[0].Value = DDLChalanNO;
        param[1] = new SqlParameter("@Deptid", SqlDbType.VarChar);
        param[1].Value = Dept_Id;
        param[2] = new SqlParameter("@EmbType", SqlDbType.VarChar);
        param[2].Value = EmbType;
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_BindChallanPalla", param).Tables[0];
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dr in dt.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }

        }
        return rows;
    }
    #endregion

    #endregion
    #region "All 'Pro_Received' "Class"
    public class ProReceived
    {

        public string StyelID { get; set; }
        public string ColorID { get; set; }
        public string PrintID { get; set; }
        public string s1 { get; set; }
        public string s2 { get; set; }
        public string s3 { get; set; }
        public string s4 { get; set; }
        public string s5 { get; set; }
        public string s6 { get; set; }
        public string s7 { get; set; }
        public string s8 { get; set; }
        public string s9 { get; set; }
        public string s10 { get; set; }
        public string s11 { get; set; }
        public string s12 { get; set; }
        public string s13 { get; set; }
        public string s14 { get; set; }
        public string s15 { get; set; }
        public string EdpNO { get; set; }
        public string OrderNo { get; set; }


        public string Buyer { get; set; }
        public string KeyNo { get; set; }
        public string Date { get; set; }
        public string remark { get; set; }
        public string DeliveryDate { get; set; }
        public string Style { get; set; }
        public string embType { get; set; }

        public string NAME { get; set; }
        public string ptyName { get; set; }
        public string UnitInHouse { get; set; }

    }
    #endregion
    #region Bind Challan Date
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CChallanDate[] BindChallanDate(string Party, string CompCode)
    {
        List<CChallanDate> details = new List<CChallanDate>();
        DataTable dt = new DataTable();
        string str = "";


        string dept_id = DeptID;// HttpContext.Current.Request.QueryString["dept_id"].ToString();
        //str = "Select top 2 convert(varchar(15),DDate,106) DDate1 from DaysList where Holiday = 0 and DDate <= GETDATE()";
        //str += " and (DDate >= ";
        //str += " (Select isnull(MAX(Ch_Ord_dt),convert(varchar(15),GETDATE(),106)) from Production where dbo.CalcInhouseFunda(party,Compcode) =  dbo.CalcInhouseFunda('" + Party + "','" + CompCode + "') ";
        //str += " and poProcessType = " + dept_id + " and CompCode =  '" + CompCode + "' ) or DDate = '30-Mar-2019') ";
        //str += " and	(Select Count(*) from LINKER..IE_Cst_Summary where PlanDate =DDate and Premises ='" + CompCode + "'  and Department = (Select Dept_Name  ";
        //str += " 	from LINKER..ol_tblIE_Department where " + dept_id + " in (Select item from dbo.Split(PoProcessCode,',')))) = 0 ";
        //str += " Order By DDate desc ";

        //str = "Select top 2 convert(varchar(15),DDate,106) DDate1 from DaysList where Holiday = 0 and DDate <= GETDATE()";
        //str += " and (DDate >= ";
        //str += " (Select isnull(MAX(Ch_Ord_dt),convert(varchar(15),GETDATE(),106)) from Production where dbo.CalcInhouseFunda(party,Compcode) =  dbo.CalcInhouseFunda('" + Party + "','" + CompCode + "') ";
        //str += " and poProcessType = " + dept_id + " and CompCode =  '" + CompCode + "' ) ) ";
        //str += " and	(Select Count(*) from LINKER..IE_Cst_Summary where PlanDate =DDate and Premises ='" + CompCode + "'  and Department = (Select Dept_Name  ";
        //str += " 	from LINKER..ol_tblIE_Department where " + dept_id + " in (Select item from dbo.Split(PoProcessCode,',')))) = 0 ";
        //str += " Order By DDate desc ";

        str = " Sp_GetProductionDate " + Party + ",'" + CompCode + "'," + dept_id + "";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        CChallanDate GSTDet = new CChallanDate();
        foreach (DataRow dtrow in dt.Rows)
        {
            GSTDet = new CChallanDate();
            GSTDet.DataId = dtrow["DDate1"].ToString();
            details.Add(GSTDet);
        }

        //GSTDet = new CChallanDate();
        //GSTDet.DataId = "21-Mar-2020";
        //details.Add(GSTDet);

        GSTDet = new CChallanDate();
        GSTDet.DataId = "31-Mar-2025";
        details.Add(GSTDet);

        return details.ToArray();
    }

    public class CChallanDate
    {
        public string DataId { get; set; }

    }

    #endregion

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CChallanDate[] BindFloor(string CompCode)
    {
        List<CChallanDate> details = new List<CChallanDate>();
        DataTable dt = new DataTable();
        string str = "";


        string dept_id = DeptID;
        str = "Select distinct [FLOOR] from [lineNo] where compcode ='" + CompCode + "' and Process =(Select JOBGroup from JOBCODE where Code = " + dept_id + ") and [Floor] <> ''";


        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        CChallanDate GSTDet = new CChallanDate();


        GSTDet = new CChallanDate();
        GSTDet.DataId = " ";
        details.Add(GSTDet);

        foreach (DataRow dtrow in dt.Rows)
        {
            GSTDet = new CChallanDate();
            GSTDet.DataId = dtrow["FLOOR"].ToString();
            details.Add(GSTDet);
        }




        return details.ToArray();
    }


}
