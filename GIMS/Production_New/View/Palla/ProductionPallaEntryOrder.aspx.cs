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

public partial class Production_New_CommonProduction_OrderEntry : System.Web.UI.Page
{

    #region "Global" "Variable"
    CommanClass commanclass = new CommanClass();
    CommonProduction Prodclass = new CommonProduction();
    static int SaveCount = 0;
    #endregion
    #region "Pageload"
    GGWebService ggService = new GGWebService();
    public static string DeptID = "";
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
        string RecCounter = "0";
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

        string SelectMultiRequiredfor = "", GST_BillNo = "", IRNNO = "";

        if (Request.QueryString["challanNo"] != null)
        {
            challanNo = Request.QueryString["challanNo"].ToString();

             string str = "Select count(*) from Production where orderNo='" + challanNo + "'";
             RecCounter = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

            string strData = " Select max(isnull(MaterialRequireFor,'')) MaterialRequireFor,isnull(max(GST_BillNo),'') GST_BillNo,isnull(max(IRN),'') IRN";
            strData += " from Production where Ch_Ord_No ='" + challanNo + "' ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strData).Tables[0];
                       
            SelectMultiRequiredfor = dt.Rows[0]["MaterialRequireFor"].ToString();
            GST_BillNo = dt.Rows[0]["GST_BillNo"].ToString();
            IRNNO = dt.Rows[0]["IRN"].ToString();
        
        }

        if (Request.QueryString["ActProType"].ToString() != "Palla" && Request.QueryString["ActProType"].ToString() != "Knitting")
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

        string MultiRequiredfor = " Select isnull(MultiRequiredfor,0)  from JOBCODE where Code = " + dept_id + "";
        MultiRequiredfor = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, MultiRequiredfor).ToString();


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



        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "JSLoadMethod('" + edit + "','" + StyleName + "','" + StyleID + "','" + Date
            + "','" + dept_id + "','" + OrderType + "','" + KeyNo + "','" + Buyer + "','" + ComcodePremises + "','" + ProcessName
            + "','" + Jobber + "','" + challanNo + "','" + EmbType + "','" + ProcessType + "','" + CompCode + "','" + LoginName
            + "','" + DConvertDate + "','" + RecCounter + "','" + MultiRequiredfor + "','" + SelectMultiRequiredfor
            + "','" + SpecialPer + "','" + GST_BillNo + "','" + IRNNO + "' );", true);


    }
    #endregion
    #region "ADD" "Mode"
    #region "Bind" "Grid" "Production" "Palla"
    [WebMethod]
    public static List<Dictionary<string, object>> BindGridPallaOrder(string Dept, string StyleID, string Premises, string key_number
        , string EmbType, string ProcessType)
    {

        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;

        DataTable dtRecipie = null;
        SqlParameter[] param = new SqlParameter[6];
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

        //string str = " select isnull(InterTransfer,0) from ol_ProcessTab  where ProcessCode = " + Dept;
        //str = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

        DataTable Dt = new DataTable();
        string str = " select isnull(InterTransfer,0) InterTransfer ,isnull(UnitFree,0) UnitFree from ol_ProcessTab  where ProcessCode = " + Dept;
        Dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        if (Dt.Rows[0][0].ToString() == "1" && Dt.Rows[0][1].ToString() == "0")
            dtRecipie = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_Production_PallaOrderCompanyBal", param).Tables[0];
        else if (Dt.Rows[0][1].ToString() == "1")
            dtRecipie = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_Production_PallaOrderAllBal", param).Tables[0];
        else
            dtRecipie = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_Production_PallaOrderBal_Filter", param).Tables[0];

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
    public static CHeaderText[] BindGridHeaderText(string edp_number, string Mode)
    {
        CommanClass commanclass = new CommanClass();

        DataTable dtsize = GetSizeID(edp_number);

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

        List<CHeaderText> details = new List<CHeaderText>();
        CHeaderText HeaderText = new CHeaderText();

        if (dtsize1.Rows.Count > 0)
        {

            HeaderText.S1 = dtsize1.Rows[0]["S1"].ToString();
            HeaderText.S2 = dtsize1.Rows[0]["S2"].ToString();
            HeaderText.S3 = dtsize1.Rows[0]["S3"].ToString();
            HeaderText.S4 = dtsize1.Rows[0]["S4"].ToString();
            HeaderText.S5 = dtsize1.Rows[0]["S5"].ToString();
            HeaderText.S6 = dtsize1.Rows[0]["S6"].ToString();
            HeaderText.S7 = dtsize1.Rows[0]["S7"].ToString();
            HeaderText.S8 = dtsize1.Rows[0]["S8"].ToString();
            HeaderText.S9 = dtsize1.Rows[0]["S9"].ToString();
            HeaderText.S10 = dtsize1.Rows[0]["S10"].ToString();
            HeaderText.S11 = dtsize1.Rows[0]["S11"].ToString();
            HeaderText.S12 = dtsize1.Rows[0]["S12"].ToString();
            HeaderText.S13 = dtsize1.Rows[0]["S13"].ToString();
            HeaderText.S14 = dtsize1.Rows[0]["S14"].ToString();
            HeaderText.S15 = dtsize1.Rows[0]["S15"].ToString();
            details.Add(HeaderText);

        }

        return details.ToArray();


    }

    public static DataTable GetSizeID(string Edp_Number)
    {
        CommanClass commanclass = new CommanClass();
        DataTable dt = commanclass.GetSizeId(Edp_Number);
        return dt;
    }

    #endregion
    #region "Bind" "All" "DropDown"
    #region Bind Jobber :
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static C_Jobber[] BindJobber(string Dep_id)
    {
        List<C_Jobber> details = new List<C_Jobber>();
        CommanClass commanclass = new CommanClass();

        string Dep_id1 = commanclass.GetJobber(int.Parse(Dep_id));

        //if (HttpContext.Current.Request.QueryString["dept_id"] == null)
        //    Dep_id1 = "MIS";

        SqlParameter[] param = new SqlParameter[2];
        param[0] = new SqlParameter("@jobtype", SqlDbType.VarChar);
        //param[0].Value = "Embro";
        param[0].Value = Dep_id1;

        param[1] = new SqlParameter("@compcode", SqlDbType.VarChar);
        //param[0].Value = "Embro";
        param[1].Value = HttpContext.Current.Session["CookieConnection"].ToString();


        DataTable dt = new DataTable();

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_FillJobber", param).Tables[0];

        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dtrow in dt.Rows)
            {
                C_Jobber Obj = new C_Jobber();
                Obj.NAME = dtrow["NAME"].ToString();
                Obj.ptyName = dtrow["ptyName"].ToString();
                Obj.ptytitle = dtrow["ptytitle"].ToString();
                Obj.PartyType = dtrow["PartyType"].ToString();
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
        List<C_Jobber> details = new List<C_Jobber>();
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
        string Newchallanno = "";
        string str = string.Empty;

        if (Dept == "31")
            str = " Select dbo.[OL_Fun_Generate_Chalan_ShippedOrder] ('" + compcode + "','" + date + "','',31) ChalanNo";
        else
            str = "select [dbo].[OL_Fun_Generate_Chalan_Emp] ('" + compcode + "','" + date + "', '" + Dept + "','" + EmbType + "','" + Jobber + "') ChalanNo";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
            Newchallanno = dt.Rows[0]["ChalanNo"].ToString();

        return Newchallanno.ToString();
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
    #endregion
    #region  BindProcessFor
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static C_Jobber[] BindProcessFor()
    {
        DataTable dt = new DataTable();
        List<C_Jobber> details = new List<C_Jobber>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strget = String.Empty;
            strget = "Select required_for  from JOBCODE  where Process_type = 'ORder' and isnull(required_for,'') <> ''  and required_for <> 'Cutting Order' Group by required_for";
            using (SqlCommand cmd = new SqlCommand(strget, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                C_Jobber user = new C_Jobber();
                foreach (DataRow dtrow in dt.Rows)
                {
                    user = new C_Jobber();
                    user.NAME = dtrow["required_for"].ToString();
                    details.Add(user);
                }
                //user = new C_Jobber();
                //user.NAME = "Kaj Button Order";
                //details.Add(user);

            }
        }
        return details.ToArray();
    }
    #endregion
    #region "Save" "Add" "And" "Edit"
    [WebMethod]
    public static int InsertData(GridJdata[] GridJdata, string lblMode, string challanno, string RPremises, string lblkeyNo, string RDate, string lbl_StyleID
        , string lbl_ColorID, string lbl_PrintID, string LoginName, string dep_id, string lbledpnumber, string ddlJobber, string txtremark, string DDLWorkType
        , string DDLCostType, string TxtCost, string lblProcessName, string EmbType, string GST_BillNo, string GST_ApproxVal, string GST_Bill_Type
        , string Req_TaxInvoice, string MRequired, string ApproxRate, string HSN_CODE)
    {

        //  if (SaveCount != 0)
        //      return 1;

        //  SaveCount++;

        int ret = 0;

        int chktot_qty = 0;
        foreach (GridJdata row in GridJdata.ToList())
        {
            chktot_qty = ((row.s1 == "") ? 0 : int.Parse(row.s1))
                 + ((row.s2 == "") ? 0 : int.Parse(row.s2)) + ((row.s3 == "") ? 0 : int.Parse(row.s3))
                 + ((row.s4 == "") ? 0 : int.Parse(row.s4)) + ((row.s5 == "") ? 0 : int.Parse(row.s5))
                 + ((row.s6 == "") ? 0 : int.Parse(row.s6))
                 + ((row.s7 == "") ? 0 : int.Parse(row.s7))
                 + ((row.s8 == "") ? 0 : int.Parse(row.s8))
                 + ((row.s9 == "") ? 0 : int.Parse(row.s9))
                 + ((row.s10 == "") ? 0 : int.Parse(row.s10))
                 + ((row.s11 == "") ? 0 : int.Parse(row.s11))
                 + ((row.s12 == "") ? 0 : int.Parse(row.s12))
                 + ((row.s13 == "") ? 0 : int.Parse(row.s13))
                 + ((row.s14 == "") ? 0 : int.Parse(row.s14))
                 + ((row.s15 == "") ? 0 : int.Parse(row.s15));
        }

        if (chktot_qty == 0)
        {
            return 0;
        }

        CommanClass commanclass = new CommanClass();
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        conn.Open();

        if (lblMode.Trim().ToUpper() == "ADD MODE")
        {
            using (SqlTransaction trans = conn.BeginTransaction(IsolationLevel.ReadUncommitted))
            {
                try
                {
                    int ccount = 0;
                    if (challanno != "" && GridJdata.ToList().Count > 0)
                    {
                        //string StrCheck = " SELECT * FROM Production_M WHERE Ch_Ord_No = '" + challanno + "' ";
                        //DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrCheck).Tables[0];
                        //if (dt.Rows.Count > 0)
                        //{
                        string Log = "insert into ol_ProductionLOg(TransType,ChallanNo,Detail,UserName,DTTM,Party) values('Order Generate Challan No','" + challanno + "','','" + LoginName + "',getdate(),'" + ddlJobber + "')";
                        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Log);

                        challanno = GenerateChallanNo(RPremises, RDate, dep_id, EmbType, ddlJobber);

                        Log = "insert into ol_ProductionLOg(TransType,ChallanNo,Detail,UserName,DTTM,Party) values('Order Generated Challan No','" + challanno + "','','" + LoginName + "',getdate(),'" + ddlJobber + "')";
                        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Log);

                        //}

                        string StrCheck = " insert into Production_M(Ch_Ord_No,CompCode)  values('" + challanno + "','" + RPremises + "')";
                        SqlHelper.ExecuteNonQuery(trans, CommandType.Text, StrCheck);

                        Log = "insert into ol_ProductionLOg(TransType,ChallanNo,Detail,UserName,DTTM,Party) values('Order Insert in Prod_M','" + challanno + "','" + RPremises + "','" + LoginName + "',getdate(),'" + ddlJobber + "')";
                        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Log);

                        foreach (GridJdata row in GridJdata.ToList())
                        {
                            if (row.s1 != "0" || row.s2 != "0" || row.s3 != "0" || row.s4 != "0" || row.s5 != "0" || row.s6 != "0" || row.s7 != "0"
                                || row.s8 != "0" || row.s9 != "0" || row.s10 != "0" || row.s11 != "0" || row.s12 != "0" || row.s13 != "0" || row.s14 != "0" || row.s15 != "0")
                            {
                                SqlParameter[] paramsToStore = new SqlParameter[41];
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
                                paramsToStore[18].Value = RDate;

                                paramsToStore[19] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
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
                                paramsToStore[26].Value = challanno;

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

                                paramsToStore[34] = new SqlParameter("@GST_BillNo", SqlDbType.VarChar);
                                paramsToStore[34].Value = GST_BillNo;

                                paramsToStore[35] = new SqlParameter("@GST_ApproxVal", SqlDbType.VarChar);
                                paramsToStore[35].Value = ((GST_ApproxVal == "" || GST_ApproxVal == "NaN") ? "0" : GST_ApproxVal);

                                paramsToStore[36] = new SqlParameter("@GST_Bill_Type", SqlDbType.VarChar);
                                paramsToStore[36].Value = GST_Bill_Type;

                                paramsToStore[37] = new SqlParameter("@Req_TaxInvoice", SqlDbType.VarChar);
                                paramsToStore[37].Value = Req_TaxInvoice;

                                paramsToStore[38] = new SqlParameter("@MaterialRequireFor", SqlDbType.VarChar);
                                paramsToStore[38].Value = MRequired;

                                paramsToStore[39] = new SqlParameter("@GarmentRate", SqlDbType.Float);
                                paramsToStore[39].Value = (ApproxRate == "" ? 0 : float.Parse(ApproxRate));

                                paramsToStore[40] = new SqlParameter("@HSN_CODE", SqlDbType.VarChar);
                                paramsToStore[40].Value = HSN_CODE;
                                //ret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_InsertProdOrder_Palla", paramsToStore);
                                ret += SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "sp_InsertProdOrder_Palla", paramsToStore);

                                ccount++;
                            }

                        }
                    }

                    string LogS = "insert into ol_ProductionLOg(TransType,ChallanNo,Detail,UserName,DTTM,Party) values('Order Save','" + challanno + "','" + RPremises + "','" + LoginName + "',getdate(),'" + ddlJobber + "')";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, LogS);

                    if (ccount == 0)
                    {

                        ret = 0;
                        trans.Rollback();
                    }
                    else
                    {
                        if (dep_id != "31")
                        {
                            //End Production Entry
                            string str = "select top 1  Ch_Ord_No,CompCode, convert(varchar(15),Ch_Ord_Dt,110)ch_Ord_Dt,party,edpno,factoryPrefix,keyno,poprocessType from Production  where Ch_Ord_No='" + challanno + "'  ";
                            DataTable dtchallan = SqlHelper.ExecuteDataset(trans, CommandType.Text, str).Tables[0];

                            // DataTable dtchallan = commanclass.GetChallanDetail(challanno);  //Mat Type-Fabric
                            if (dtchallan.Rows.Count > 0)
                            {
                                SqlParameter[] param = new SqlParameter[9];
                                param[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                                param[0].Value = dtchallan.Rows[0]["keyno"].ToString();
                                param[1] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                                param[1].Value = dtchallan.Rows[0]["CompCode"].ToString();
                                param[2] = new SqlParameter("@poprocessType", SqlDbType.VarChar);
                                param[2].Value = dtchallan.Rows[0]["poprocessType"].ToString();
                                param[3] = new SqlParameter("@challan_number", SqlDbType.VarChar);
                                param[3].Value = dtchallan.Rows[0]["Ch_Ord_No"].ToString();
                                param[4] = new SqlParameter("@Order_name", SqlDbType.VarChar);
                                param[4].Value = lblProcessName;
                                param[5] = new SqlParameter("@challan_date", SqlDbType.VarChar);
                                param[5].Value = dtchallan.Rows[0]["ch_Ord_Dt"].ToString();
                                param[6] = new SqlParameter("@vender", SqlDbType.Int);
                                param[6].Value = dtchallan.Rows[0]["party"].ToString();
                                param[7] = new SqlParameter("@MODE", SqlDbType.VarChar);
                                param[7].Value = 1;
                                param[8] = new SqlParameter("@premises", SqlDbType.VarChar);
                                param[8].Value = dtchallan.Rows[0]["factoryPrefix"].ToString();

                                int ret2 = 0;
                                //ret2 += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_ol_IssueFab", param);
                                ret2 += SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "sp_ol_IssueFab", param);
                                ret += ret + ret2;
                            }

                            //dtchallan = commanclass.GetChallanDetail(challanno);  //Mat Type-Accessory
                            if (dtchallan.Rows.Count > 0)
                            {
                                SqlParameter[] param = new SqlParameter[10];
                                param[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                                param[0].Value = dtchallan.Rows[0]["keyno"].ToString();
                                param[1] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                                param[1].Value = dtchallan.Rows[0]["CompCode"].ToString();
                                param[2] = new SqlParameter("@poprocessType", SqlDbType.VarChar);
                                param[2].Value = dtchallan.Rows[0]["poprocessType"].ToString();
                                param[3] = new SqlParameter("@challan_number", SqlDbType.VarChar);
                                param[3].Value = dtchallan.Rows[0]["Ch_Ord_No"].ToString();
                                param[4] = new SqlParameter("@Order_name", SqlDbType.VarChar);
                                param[4].Value = lblProcessName;
                                param[5] = new SqlParameter("@challan_date", SqlDbType.VarChar);
                                param[5].Value = dtchallan.Rows[0]["ch_Ord_Dt"].ToString();
                                param[6] = new SqlParameter("@vender", SqlDbType.Int);
                                param[6].Value = dtchallan.Rows[0]["party"].ToString();
                                param[7] = new SqlParameter("@MODE", SqlDbType.VarChar);
                                param[7].Value = 1;
                                param[8] = new SqlParameter("@premises", SqlDbType.VarChar);
                                param[8].Value = dtchallan.Rows[0]["factoryPrefix"].ToString();
                                param[9] = new SqlParameter("@MaterialRequireFor", SqlDbType.VarChar);
                                param[9].Value = MRequired;
                                int ret2 = 0;
                                //ret2 += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_ol_IssueAcc", param);
                                ret2 += SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "sp_ol_IssueAcc", param);
                                ret += ret + ret2;
                            }
                        }

                        trans.Commit();
                        conn.Close();


                        LogS = " GetProductionLogTransNo '" + RDate + "' ";
                        var TransNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, LogS);

                        LogS = " Sp_Production_log '" + challanno + "','" + RDate + "','" + TransNo + "', 'After','" + LoginName + "', '" + HttpContext.Current.Request.UserHostAddress + "'";
                        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, LogS);

                    }

                }
                catch (Exception ex)
                {
                    string Log = "insert into ol_ProductionLOg(TransType,ChallanNo,Detail,UserName,DTTM,Party) values('Order Error','" + challanno + "','" + ex.ToString() + "','" + LoginName + "',getdate(),'" + ddlJobber + "')";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Log);


                    trans.Rollback();
                    conn.Close();
                    ret = 0;
                }
                finally
                {
                    string StrCheck = " SELECT * FROM Production WHERE Ch_Ord_No = '" + challanno + "' ";
                    DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrCheck).Tables[0];
                    if (dt.Rows.Count == 0)
                    {
                        StrCheck = " Delete FROM Production_M WHERE Ch_Ord_No = '" + challanno + "' ";
                        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrCheck);
                    }
                }
            }

            return ret;

        }  //Add Mode Complete.
        //********************Edit Mode Start
        else
        {


            string  LogS = " GetProductionLogTransNo '" + RDate + "' ";
            var TransNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, LogS);

            LogS = " Sp_Production_log '" + challanno + "','" + RDate + "','" + TransNo + "', 'Before','" + LoginName + "', '" + HttpContext.Current.Request.UserHostAddress + "'";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, LogS);


            using (SqlTransaction trans = conn.BeginTransaction())
            {
                try
                {
                    foreach (GridJdata row in GridJdata.ToList())
                    {
                        SqlParameter[] paramsToStore = new SqlParameter[41];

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
                        paramsToStore[26].Value = challanno;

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

                        paramsToStore[34] = new SqlParameter("@GST_BillNo", SqlDbType.VarChar);
                        paramsToStore[34].Value = GST_BillNo;

                        paramsToStore[35] = new SqlParameter("@GST_ApproxVal", SqlDbType.VarChar);
                        paramsToStore[35].Value = ((GST_ApproxVal == "" || GST_ApproxVal == "NaN") ? "0" : GST_ApproxVal); ;

                        paramsToStore[36] = new SqlParameter("@GST_Bill_Type", SqlDbType.VarChar);
                        paramsToStore[36].Value = GST_Bill_Type;

                        paramsToStore[37] = new SqlParameter("@Req_TaxInvoice", SqlDbType.VarChar);
                        paramsToStore[37].Value = Req_TaxInvoice;

                        paramsToStore[38] = new SqlParameter("@MaterialRequireFor", SqlDbType.VarChar);
                        paramsToStore[38].Value = MRequired;

                        paramsToStore[39] = new SqlParameter("@GarmentRate", SqlDbType.Float);
                        paramsToStore[39].Value = (ApproxRate == "" ? 0 : float.Parse(ApproxRate));

                        paramsToStore[40] = new SqlParameter("@HSN_CODE", SqlDbType.VarChar);
                        paramsToStore[40].Value = HSN_CODE;

                        int ret2 = 0;
                        //ret2 = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_InsertProdOrder_Palla", paramsToStore);
                        ret2 = SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "sp_InsertProdOrder_Palla", paramsToStore);
                        ret = ret + ret2;

                    }

                    if (dep_id != "31")
                    {
                        string str = "select top 1  Ch_Ord_No,CompCode, convert(varchar(15),Ch_Ord_Dt,110)ch_Ord_Dt,party,edpno,factoryPrefix,keyno,poprocessType from Production  where Ch_Ord_No='" + challanno + "'  ";
                        DataTable dtchallan = SqlHelper.ExecuteDataset(trans, CommandType.Text, str).Tables[0];
                        //DataTable dtchallan = commanclass.GetChallanDetail(challanno);  //Mat Type-Fabric
                        if (dtchallan.Rows.Count > 0)
                        {
                            SqlParameter[] param = new SqlParameter[9];
                            param[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                            param[0].Value = dtchallan.Rows[0]["keyno"].ToString();
                            param[1] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                            param[1].Value = dtchallan.Rows[0]["CompCode"].ToString();
                            param[2] = new SqlParameter("@poprocessType", SqlDbType.VarChar);
                            param[2].Value = dtchallan.Rows[0]["poprocessType"].ToString();
                            param[3] = new SqlParameter("@challan_number", SqlDbType.VarChar);
                            param[3].Value = dtchallan.Rows[0]["Ch_Ord_No"].ToString();
                            param[4] = new SqlParameter("@Order_name", SqlDbType.VarChar);
                            param[4].Value = lblProcessName;
                            param[5] = new SqlParameter("@challan_date", SqlDbType.VarChar);
                            param[5].Value = dtchallan.Rows[0]["ch_Ord_Dt"].ToString();
                            param[6] = new SqlParameter("@vender", SqlDbType.Int);
                            param[6].Value = dtchallan.Rows[0]["party"].ToString();
                            param[7] = new SqlParameter("@MODE", SqlDbType.VarChar);
                            param[7].Value = 2;
                            param[8] = new SqlParameter("@premises", SqlDbType.VarChar);
                            param[8].Value = dtchallan.Rows[0]["factoryPrefix"].ToString();

                            int ret2 = 0;
                            //ret2 += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_ol_IssueFab", param);
                            ret2 += SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "sp_ol_IssueFab", param);
                            ret += ret + ret2;
                        }

                        //dtchallan = commanclass.GetChallanDetail(challanno);  //Mat Type-Accessory
                        if (dtchallan.Rows.Count > 0)
                        {
                            SqlParameter[] param = new SqlParameter[10];
                            param[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                            param[0].Value = dtchallan.Rows[0]["keyno"].ToString();
                            param[1] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                            param[1].Value = dtchallan.Rows[0]["CompCode"].ToString();
                            param[2] = new SqlParameter("@poprocessType", SqlDbType.VarChar);
                            param[2].Value = dtchallan.Rows[0]["poprocessType"].ToString();
                            param[3] = new SqlParameter("@challan_number", SqlDbType.VarChar);
                            param[3].Value = dtchallan.Rows[0]["Ch_Ord_No"].ToString();
                            param[4] = new SqlParameter("@Order_name", SqlDbType.VarChar);
                            param[4].Value = lblProcessName;
                            param[5] = new SqlParameter("@challan_date", SqlDbType.VarChar);
                            param[5].Value = dtchallan.Rows[0]["ch_Ord_Dt"].ToString();
                            param[6] = new SqlParameter("@vender", SqlDbType.Int);
                            param[6].Value = dtchallan.Rows[0]["party"].ToString();
                            param[7] = new SqlParameter("@MODE", SqlDbType.VarChar);
                            param[7].Value = 2;
                            param[8] = new SqlParameter("@premises", SqlDbType.VarChar);
                            param[8].Value = dtchallan.Rows[0]["factoryPrefix"].ToString();
                            param[9] = new SqlParameter("@MaterialRequireFor", SqlDbType.VarChar);
                            param[9].Value = MRequired;

                            int ret2 = 0;
                            //   ret2 += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_ol_IssueAcc", param);
                            ret2 += SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "sp_ol_IssueAcc", param);
                            ret += ret + ret2;
                        }
                    }

                    trans.Commit();
                    conn.Close();


                    LogS = " Sp_Production_log '" + challanno + "','" + RDate + "','" + TransNo + "', 'After','" + LoginName + "', '" + HttpContext.Current.Request.UserHostAddress + "'";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, LogS);
                }
                catch
                {
                    trans.Rollback();
                    conn.Close();
                    ret = 0;
                }
            }


            return ret;


        }

    }

    public class GridJdata
    {
        //  public string colorName { get; set; }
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

    }
    #endregion
    #region "Edit" "Mode"
    #region Bind Alleditfield
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static C_Alleditfield[] Alleditfield(string DDLChalanNO, string Dept_Id, string EmbType)
    {
        CommanClass commanclass = new CommanClass();
        List<C_Alleditfield> details = new List<C_Alleditfield>();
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
                C_Alleditfield Obj = new C_Alleditfield();

                Obj.Buyer = dt.Rows[0]["BuyerName"].ToString();
                Obj.KeyNo = dt.Rows[0]["KeyNo"].ToString();
                Obj.Style = dt.Rows[0]["StyleNo"].ToString();
                Obj.Date = dt.Rows[0]["Ch_Ord_Dt"].ToString();
                Obj.remark = dt.Rows[0]["remark"].ToString();
                Obj.embType = dt.Rows[0]["embType"].ToString();
                Obj.GarmentRate = dt.Rows[0]["GarmentRate"].ToString();
                Obj.Cost = dt.Rows[0]["Cost"].ToString();
                Obj.DeliveryDate = Convert.ToDateTime(commanclass.GetDeliveryDateFun(dt.Rows[0]["KeyNo"].ToString())).ToString("dd-MMM-yyyy");
                Obj.HSN_CODE = dt.Rows[0]["HSN_CODE"].ToString();
                Obj.GST_BillNo = dt.Rows[0]["GST_BillNo"].ToString();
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
        List<C_Alleditfield> details = new List<C_Alleditfield>();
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
    #region "Bind" "Check" "Session"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CountSession(string CompCode, string LoginName)
    {
        string retVal = "1";
        if (CompCode == "" || CompCode == null || LoginName == null || LoginName == "" || HttpContext.Current.Session.Count <= 0)
        {
            retVal = "0";
        }
        else
        {
            retVal = "1";
        }

        return retVal;
    }
    #endregion
    #region "All" Class
    public class CHeaderText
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
    public class C_Jobber
    {
        public string NAME { get; set; }
        public string ptyName { get; set; }
        public string ptytitle { get; set; }
        public string PartyType { get; set; }
    }

    public class C_Alleditfield
    {
        public string Buyer { get; set; }
        public string KeyNo { get; set; }
        public string Date { get; set; }
        public string remark { get; set; }
        public string DeliveryDate { get; set; }
        public string Style { get; set; }
        public string embType { get; set; }
        public string Cost { get; set; }
        public string GarmentRate { get; set; }
        public string GST_BillNo { get; set; }
        public string HSN_CODE { get; set; }
    }
    #endregion
    #region Bind GST ChallanType
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static GSTChallanType[] BindGST_ChallanType()
    {
        List<GSTChallanType> details = new List<GSTChallanType>();
        DataTable dt = new DataTable();
        string str = "Select Challan_Type,ID from GSTChallan_Type";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            GSTChallanType GSTDet = new GSTChallanType();
            GSTDet.Id = dtrow["Challan_Type"].ToString();
            GSTDet.Challan_Type = dtrow["Challan_Type"].ToString();
            details.Add(GSTDet);
        }
        return details.ToArray();
    }

    public class GSTChallanType
    {
        public string Id { get; set; }
        public string Challan_Type { get; set; }
    }

    #endregion
    #region GetGST_BillHead
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetGST_BillHead(string compcode, int partyid)
    {
        string str = " Select dbo.GetGST_Bill_HeadNAme('" + compcode + "'," + partyid + ")";
        str = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        return str;
    }
    #endregion
    #region GetMaxRate
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetMaxRate(string vendor, int PoProcessType)
    {
        string str = "  Select isnull(MAX(Rate),0) Rate from Production_Bill ";
        str += "    where Grn_no  in (   ";
        str += " 		     Select Ch_Ord_No from Production  where orderNo in (Select Ch_Ord_No from Production  where Party =" + vendor + "  and  PoProcessType = " + PoProcessType + " )  ";
        str += " 	     )  ";
        str = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        return str;
    }
    #endregion
    #region GetProduction_TaxInvoiceYN
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetProduction_TaxInvoiceYN(string compcode, int partyid)
    {
        string str = " Select dbo.GetProduction_TaxInvoiceYN('" + compcode + "'," + partyid + ")";
        str = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        return str;
    }
    #endregion
    #region Bind Challan Date
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CChallanDate[] BindChallanDate(string Party, string CompCode, string dept_id)
    {
        List<CChallanDate> details = new List<CChallanDate>();
        DataTable dt = new DataTable();
        string str = "";

        //  string dept_id = HttpContext.Current.Request.QueryString["dept_id"].ToString(); //DeptID;
        // string dept_id = DeptID;
        //str = "Select top 2 convert(varchar(15),DDate,106) DDate1 from DaysList where Holiday = 0 and DDate <= GETDATE()";
        //str += " and DDate >= ";
        //str += " (Select isnull(MAX(Ch_Ord_dt),convert(varchar(15),GETDATE(),106))  from Production where dbo.CalcInhouseFunda(party,Compcode) =  dbo.CalcInhouseFunda('" + Party + "','" + CompCode + "') ";
        //str += " and ( dbo.CalcInhouseFunda(party,Compcode) = 'External' OR ( dbo.CalcInhouseFunda(party,Compcode) <> 'External' and poProcessType = " + dept_id + ")) and CompCode =  '" + CompCode + "' ) Order By DDate Desc ";

        str = "Sp_GetProductionDate " + Party + ",'" + CompCode + "'," + dept_id + "";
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

}
