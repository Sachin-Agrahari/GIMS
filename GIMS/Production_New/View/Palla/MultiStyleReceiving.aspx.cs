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

public partial class Production_New_View_Palla_MultiStyleReceiving : System.Web.UI.Page
{
    #region Load Event
    CommanClass commanclass = new CommanClass();
    CommonProduction Prodclass = new CommonProduction();
    static int SaveCount = 0;
    public static string DeptID = "";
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

        dept_id = "";
        StyleID = "";
        CompCode = "";
        ComcodePremises = "";
        KeyNo = "";
        Date = "";
        EmbType = "";
        ProcessType = "Order";
        edit = "add";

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

        if (Request.QueryString["ProcessType"] != null)
        {
            ProcessType = Request.QueryString["ProcessType"].ToString();
        }

        if (Session["CookieConnection"] != null)
        {
            CompCode = Session["CookieConnection"].ToString();
            ComcodePremises = Session["CookieConnection"].ToString();
        }
        if (Session["LoginName"] != null)
        {
            LoginName = Session["LoginName"].ToString();
        }

        if (edit.ToUpper() != "EDIT")
        {
            //DeliveryDate = commanclass.GetDeliveryDateFun(KeyNo);
            //  DConvertDate = Convert.ToDateTime(DeliveryDate).ToString("dd-MMM-yyyy");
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

        string str = "Select MainProcess from ol_ProcessTab where ProcessCode='" + dept_id + "'";
        ProcessName = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "JSLoadMethod('" + edit + "','" + StyleName + "','" + StyleID + "','" + Date
              + "','" + dept_id + "','" + OrderType + "','" + KeyNo + "','" + Buyer + "','" + ComcodePremises + "','" + ProcessName
              + "','" + Jobber + "','" + challanNo + "','" + EmbType + "','" + ProcessType + "','" + CompCode + "','" + LoginName + "','"
              + DConvertDate + "','" + SpecialPer + "');", true);

    }
    #endregion
    #region "Bind" "Grid" "Production" "Palla"
    [WebMethod]
    public static List<Dictionary<string, object>> BindGridPallaOrder(string Dept, string StyleID, string Premises, string key_number, string EmbType, string ProcessType
        , string Vendor, string DDate, string ChallanNo)
    {

        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        if (key_number == "" && ChallanNo == "")
            return rows;

        DataTable dtRecipie = null;
        SqlParameter[] param = new SqlParameter[9];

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
        param[8] = new SqlParameter("@ChallanNo", SqlDbType.VarChar);
        param[8].Value = ChallanNo;

        dtRecipie = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure
            , "sp_Production_MultiPallaBal", param).Tables[0];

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
    #region Bind Jobber :
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static ProReceived[] BindJobber(string KeyNo, string DeptID, string EmbType, string Premises, string challanNo)
    {

        List<ProReceived> details = new List<ProReceived>();
        CommanClass commanclass = new CommanClass();
        DataTable dt = new DataTable();
        string str = "";
        str = "sp_BindJobber '" + KeyNo + "', '" + DeptID + "','" + EmbType + "','" + Premises + "','" + challanNo + "'";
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
    #region Bind ToParty :
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static ProReceived[] BindToParty(string Dept_id, string party, string Compcode)
    {
        DataTable dt = new DataTable();
        List<ProReceived> details = new List<ProReceived>();
        string str = string.Empty;

        str += "  select * from (select '0' as ptyName, '- Select -' as NAME union select    ptyName,NAME from jobberPro left join  PTY_MT on PTY_MT.Id=jobberPro.ptyName  ";
        str += "  where NAME is not null and NAME <> '' and (( Isnull(PTY_MT.UnitInHouse,0) = 1  and dbo.calcInhouseFunda(" + party + ",'"
            + Compcode + "') <> 'External') Or (dbo.calcInhouseFunda(" + party + ",'" + Compcode + "')= 'External' and PTY_MT.id = "
            + party + ")) and isnull([Type],'') not in ('NOT IN USE','BANK','Buyer','Loan and Advance','Freight','Store','Pkg and Forwarding Supplier' ";
        str += " ,'Fabric Supplier','Accessory Supplier') ) p order by NAME";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dtrow in dt.Rows)
            {
                ProReceived Obj = new ProReceived();
                Obj.NAME = dtrow["NAME"].ToString();
                Obj.ptyName = dtrow["ptyName"].ToString();
                details.Add(Obj);
            }
        }
        return details.ToArray();
    }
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

        public string Ch_ord_dt { get; set; }
        public string FromParty { get; set; }
        public string ToParty { get; set; }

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


        str = "Sp_GetProductionDate " + Party + ",'" + CompCode + "'," + dept_id + "";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        CChallanDate GSTDet = new CChallanDate();
        foreach (DataRow dtrow in dt.Rows)
        {
            GSTDet = new CChallanDate();
            GSTDet.DataId = dtrow["DDate1"].ToString();
            details.Add(GSTDet);
        }


        return details.ToArray();
    }

    public class CChallanDate
    {
        public string DataId { get; set; }

    }

    #endregion
    #region "Save" "Add" "And" "Edit"
    [WebMethod]

    public static int InsertData(ProReceived[] GridJdata, string lblMode, string lblchallanno, string RPremises, string lblkeyNo, string RDate, string lbl_StyleID
        , string lbl_ColorID, string lbl_PrintID, string LoginName, string dep_id, string lbledpnumber, string ddlJobber, string txtremark, string DDLWorkType
        , string DDLCostType, string TxtCost, string lblProcessName, string EmbType, string InvoiceNo, string InvoiceDt, string ToParty)
    {


        int ret = 0;
        DataTable dtchallan = new DataTable();

        CommanClass commanclass = new CommanClass();
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        conn.Open();
        string Keys = "";
        if (lblMode.Trim().ToUpper() == "ADD MODE")
        {
            using (SqlTransaction trans = conn.BeginTransaction(IsolationLevel.ReadUncommitted))
            {
                try
                {
                    int ccount = 0;

                    lblchallanno = GenerateChallanNo(RPremises, RDate, dep_id, EmbType, ddlJobber);


                    if (GridJdata.ToList().Count > 0)
                    {
                        string StrCheck = "   if not exists(select * from Production_M where Ch_Ord_No='" + lblchallanno + "' and CompCode='" + RPremises + "') ";
                        StrCheck += " insert into Production_M(Ch_Ord_No,CompCode)  values('" + lblchallanno + "','" + RPremises + "') ";

                        //string StrCheck = " insert into Production_M(Ch_Ord_No,CompCode)  values('" + lblchallanno + "','" + RPremises + "')";
                        SqlHelper.ExecuteNonQuery(trans, CommandType.Text, StrCheck);
                    }

                    if (lblchallanno != "")
                    {
                        foreach (ProReceived row in GridJdata.ToList())
                        {
                            if (row.s1 != "0" || row.s2 != "0" || row.s3 != "0" || row.s4 != "0" || row.s5 != "0" || row.s6 != "0" || row.s7 != "0"
                                 || row.s8 != "0" || row.s9 != "0" || row.s10 != "0" || row.s11 != "0" || row.s12 != "0" || row.s13 != "0" || row.s14 != "0" || row.s15 != "0")
                            {
                                if (!Keys.Contains(row.KeyNo + ","))
                                    Keys += row.KeyNo + ",";

                                SqlParameter[] paramsToStore = new SqlParameter[37];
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
                                paramsToStore[23].Value = row.KeyNo;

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
                                paramsToStore[33].Value = ToParty;

                                paramsToStore[34] = new SqlParameter("@orderNo", SqlDbType.VarChar);
                                paramsToStore[34].Value = row.OrderNo;

                                paramsToStore[35] = new SqlParameter("@InvoiceNo", SqlDbType.VarChar);
                                paramsToStore[35].Value = InvoiceNo;

                                paramsToStore[36] = new SqlParameter("@InvoiceDt", SqlDbType.VarChar);
                                paramsToStore[36].Value = InvoiceDt;

                                ret += SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "sp_InsertProdOrder_Palla", paramsToStore);

                                ccount++;
                            }
                        }

                        if (ccount > 0)
                        {
                            trans.Commit();

                        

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

                    if (dep_id == "187")
                    {
                        String StrQry = " SP_UpdateShippedStatus '" + Keys + "','',1";
                        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrQry);
                    }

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

            using (SqlTransaction trans = conn.BeginTransaction())
            {
                try
                {
                    foreach (ProReceived row in GridJdata.ToList())
                    {
                        if (!Keys.Contains(row.KeyNo + ","))
                            Keys += row.KeyNo + ",";

                        SqlParameter[] paramsToStore = new SqlParameter[35];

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
                        paramsToStore[23].Value = row.KeyNo;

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
                        paramsToStore[33].Value = ToParty;

                        paramsToStore[34] = new SqlParameter("@orderNo", SqlDbType.VarChar);
                        paramsToStore[34].Value = row.OrderNo;

                        int ret2 = 0;
                        ret2 = SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "sp_InsertProdOrder_Palla", paramsToStore);
                        ret = ret + ret2;
                    }


                    trans.Commit();

                 
                }

                catch
                {
                    trans.Rollback();
                    ret = 0;
                }
                finally
                {
                    conn.Close();
                    if (dep_id == "187")
                    {
                        String StrQry = " SP_UpdateShippedStatus '" + Keys + "','',1 ";
                        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrQry);
                    }
                }
            }


            return ret;

        }
    }

    #endregion
    #region Bind Edit Drop Down
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static ProReceived[] BindEditDropDown(string JDeptID, string JPremises, string PartyEdit, string BuyerEdit, string StyleEdit, string Key_numberEdit, string ChallanNoEdit, int Type)
    {
        DataTable dt = new DataTable();
        List<ProReceived> details = new List<ProReceived>();
        string str = string.Empty;
        if (Type == 0)
        {
            str = "   select P.Party DataId ,PMT.Alias DataValue  from  Production P ";
            str += "  Left  join PTY_MT PMT on PMT.Id=P.Party ";
            str += " where poProcessType=" + JDeptID + " and P.Compcode='" + JPremises + "' ";
            str += "  Group by P.Party ,PMT.Alias ";
        }

        else if (Type == 1)
        {
            str = "   select EO.BUYER_NAME DataId ,PMT.Alias DataValue  from  Production P ";
            str += " Left  join EXPORT_ORDER EO on P.keyNo=EO.KEY_NUMBER ";
            str += "  Left  join PTY_MT PMT on PMT.Id=EO.BUYER_NAME ";
            str += " where poProcessType=" + JDeptID + "  and P.Compcode='" + JPremises + "'  ";
            if (PartyEdit != "0")
                str += " and  P.party='" + PartyEdit + "'   ";

            str += "  Group by EO.BUYER_NAME ,PMT.Alias ";
        }
        else if (Type == 2)
        {
            str = "   select EOD.Style DataId,S.StyleNo DataValue from  Production P ";
            str += " Left  join EXPORT_ORDER EO on P.keyNo=EO.KEY_NUMBER ";
            str += " Left  join EXPORT_ORDER_Detail EOD on P.keyNo=EOD.KEY_NUMBER ";
            str += "  Left  join Style S on S.Id=EOD.Style ";
            str += " where poProcessType='" + JDeptID + "'  and P.Compcode='" + JPremises + "' ";


            str += "  Group by EOD.Style ,S.StyleNo";
        }

        else if (Type == 3)
        {
            str = "   select P.KeyNo DataId,P.KeyNo DataValue from  Production P ";
            str += " Left  join EXPORT_ORDER_Detail EOD on P.keyNo=EOD.KEY_NUMBER ";
            str += " where poProcessType=" + JDeptID + " and P.Compcode='" + JPremises + "'  ";
            if (StyleEdit != "0")
                str += " and  EOD.Style='" + StyleEdit + "'   ";

            str += "  Group by  P.KeyNo";
        }

        else if (Type == 4)
        {
            str = " select P.Ch_Ord_No DataId,P.Ch_Ord_No DataValue from  Production P ";
            str += " where poProcessType=" + JDeptID + " and P.Compcode='" + JPremises + "'  ";
            if (Key_numberEdit != "0")
                str += " and  P.keyNo='" + Key_numberEdit + "'   ";
            else
                str += " and Convert(Date,Entry_dt) = Convert(Date,GETDATE()) ";
            str += "  Group By P.Ch_Ord_No ";
        }

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dtrow in dt.Rows)
            {
                ProReceived Obj = new ProReceived();
                Obj.NAME = dtrow["DataValue"].ToString();
                Obj.ptyName = dtrow["DataId"].ToString();
                details.Add(Obj);
            }
        }
        return details.ToArray();
    }
    #endregion
    #region Bind Grid CommProductionGrdEdit
    [WebMethod]
    public static List<Dictionary<string, object>> BindGridPallaOrderEdit(string DDLChalanNO, string Dept_Id, string EmbType, string PartyId, string Premises)
    {

        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        DataTable dt = new DataTable();
        SqlParameter[] param = new SqlParameter[4];
        //param[0] = new SqlParameter("@ChallanNo", SqlDbType.VarChar);
        //param[0].Value = DDLChalanNO;
        //param[1] = new SqlParameter("@Deptid", SqlDbType.VarChar);
        //param[1].Value = Dept_Id;
        //param[2] = new SqlParameter("@EmbType", SqlDbType.VarChar);
        //param[2].Value = EmbType;
        //param[3] = new SqlParameter("@PartyId", SqlDbType.VarChar);
        //param[3].Value = PartyId;
        //dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_BindMultiChallanPalla", param).Tables[0];



        string str = "sp_Production_MultiPallaBal " + Dept_Id + ",0,'','" + Premises + "','','',0,'','" + DDLChalanNO + "',2";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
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
    #region Bind Editable Fields
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static ProReceived[] BindEditableFields(string Dep_id, string CompCode, string ChallanNo)
    {
        DataTable dt = new DataTable();
        List<ProReceived> details = new List<ProReceived>();
        string str = string.Empty;

        str += " Select top 1 party,From_Party,Ch_Ord_No, convert(varchar(15),Ch_Ord_Dt,106) Ch_Ord_Dt ";
        str += "  from Production where Ch_Ord_No='" + ChallanNo + "' ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dtrow in dt.Rows)
            {
                ProReceived Obj = new ProReceived();
                Obj.Ch_ord_dt = dtrow["Ch_Ord_Dt"].ToString();
                Obj.FromParty = dtrow["party"].ToString();
                Obj.ToParty = dtrow["From_Party"].ToString();

                details.Add(Obj);
            }
        }
        return details.ToArray();
    }
    #endregion
    #region Bind Challan No :
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static ProReceived[] BindChallanNo(string KeyNos, string DeptID, string Premises)
    {

        List<ProReceived> details = new List<ProReceived>();
        CommanClass commanclass = new CommanClass();
        DataTable dt = new DataTable();
        string str = "";
        if (KeyNos == "")
        {
            str = "select Ch_Ord_No from Production where Compcode='" + Premises + "' and Ch_Ord_dt >= DateAdd(d,-30,getdate()) ";
            str += " and poProcessType=(Select item from dbo.split((select OrderAdd from ol_ProcessTab where ProcessCode=" + DeptID
                + "),','))  Group by Ch_Ord_No  Order by Ch_Ord_No desc";
        }
        else
        {
            str = "select Ch_Ord_No from Production where Compcode='" + Premises + "' and keyNo in(select item from dbo.split('" + KeyNos + "',',')) ";
            str += " and poProcessType=(Select item from dbo.split((select OrderAdd from ol_ProcessTab where ProcessCode=" + DeptID
                + "),','))  Group by Ch_Ord_No  Order by Ch_Ord_No";
        }

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        if (dt.Rows.Count > 0)
        {
            ProReceived Obj = new ProReceived();
            Obj.NAME = "";
            Obj.ptyName = "";
            details.Add(Obj);

            foreach (DataRow dtrow in dt.Rows)
            {
                Obj = new ProReceived();

                Obj.NAME = dtrow["Ch_Ord_No"].ToString();
                Obj.ptyName = dtrow["Ch_Ord_No"].ToString();

                details.Add(Obj);
            }
        }
        return details.ToArray();
    }
    #endregion
}