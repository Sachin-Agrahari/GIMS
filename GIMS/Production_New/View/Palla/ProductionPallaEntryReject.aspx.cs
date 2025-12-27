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

public partial class Production_New_View_Palla_ProductionPallaEntryReject : System.Web.UI.Page
{

    #region "Global" "Variable"
    CommanClass commanclass = new CommanClass();
    CommonProduction Prodclass = new CommonProduction();
    #endregion
    #region "Pageload"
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
              + "','" + Jobber + "','" + challanNo + "','" + EmbType + "','" + ProcessType + "','" + CompCode + "','" + LoginName + "','" + DConvertDate + "','" + SpecialPer + "');", true);
    }
    #endregion
    #region "ADD" "Mode"
    #region "Bind" "Grid" "Production" "Palla"
    [WebMethod]
    public static List<Dictionary<string, object>> BindGridPallaReject(string Dept, string StyleID, string Premises, string key_number
        , string EmbType, string ProcessType, string Vendor, string DDate)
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

        dtRecipie = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_Production_PallaBal", param).Tables[0];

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
    #region "Bind" "Grid" "Production" "Palla" "FabricRequiremnt"
    [WebMethod]
    public static List<Dictionary<string, object>> BindFabricRequiremnt(string KeyNumber, string DeptID)
    {

        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        DataTable dtRecipie = null;
        SqlParameter[] param = new SqlParameter[2];
        param[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
        param[0].Value = KeyNumber;
        param[1] = new SqlParameter("@DeptID", SqlDbType.VarChar);
        param[1].Value = DeptID;

        dtRecipie = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "[SP_OLPartReject]", param).Tables[0];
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
    public static C_Jobber[] BindJobber(string KeyNo, string DeptID, string EmbType, string Premises)
    {
        List<C_Jobber> details = new List<C_Jobber>();
        CommanClass commanclass = new CommanClass();
        DataTable dt = new DataTable();
        string str = "";
        str = "sp_BindJobber '" + KeyNo + "', '" + DeptID + "','" + EmbType + "','" + Premises + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dtrow in dt.Rows)
            {
                C_Jobber Obj = new C_Jobber();
                Obj.NAME = dtrow["NAME"].ToString();
                Obj.ptyName = dtrow["Id"].ToString();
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
        str = "select [dbo].[OL_Fun_Generate_Chalan_Emp] ('" + compcode + "','" + date + "', '" + Dept + "','" + EmbType + "','" + Jobber + "') ChalanNo";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
            Newchallanno = dt.Rows[0]["ChalanNo"].ToString();
        return Newchallanno.ToString();
    }
    #endregion
    #endregion
    #region "Save" "Add" "And" "Edit"
    [WebMethod]
    public static int InsertData(GridJdata[] GridJdata, PartRejects[] PartRejects, string lblMode, string challanno, string RPremises, string lblkeyNo, string RDate, string lbl_StyleID
        , string lbl_ColorID, string lbl_PrintID, string LoginName, string dep_id, string lbledpnumber, string ddlJobber, string txtremark, string DDLWorkType
        , string DDLCostType, string TxtCost, string lblProcessName, string EmbType, string RejectType)
    {

        int ret = 0;
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        conn.Open();

        if (lblMode.Trim().ToUpper() == "ADD MODE")
        {
            //string StrCheck = "Select * from Production where Ch_Ord_No='" + challanno + "' ";
            //DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrCheck).Tables[0];
            //if (dt.Rows.Count > 0)
            //{
            //    challanno = GenerateChallanNo(RPremises, RDate, dep_id, EmbType);
            //}

            try
            {
                string StrCheck = " SELECT * FROM Production_M WHERE Ch_Ord_No = '" + challanno + "' ";
                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrCheck).Tables[0];
                if (dt.Rows.Count > 0)
                {
                    challanno = GenerateChallanNo(RPremises, RDate, dep_id, EmbType, ddlJobber);
                }

                StrCheck = " insert into Production_M(Ch_Ord_No,CompCode)  values('" + challanno + "','" + RPremises + "')";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrCheck);

            }
            catch
            {
                return 0;
            }


            using (SqlTransaction trans = conn.BeginTransaction(IsolationLevel.ReadUncommitted))
            {
                try
                {
                    if (challanno != "")
                    {
                        foreach (GridJdata row in GridJdata.ToList())
                        {
                            if (row.s1 != "0" || row.s2 != "0" || row.s3 != "0" || row.s4 != "0" || row.s5 != "0" || row.s6 != "0" || row.s7 != "0"
                                || row.s8 != "0" || row.s9 != "0" || row.s10 != "0" || row.s11 != "0" || row.s12 != "0" || row.s13 != "0" || row.s14 != "0" || row.s15 != "0")
                            {

                                SqlParameter[] paramsToStore = new SqlParameter[36];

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

                                paramsToStore[34] = new SqlParameter("@RejectType", SqlDbType.VarChar);
                                paramsToStore[34].Value = RejectType;

                                paramsToStore[35] = new SqlParameter("@orderNo", SqlDbType.VarChar);
                                paramsToStore[35].Value = row.OrderNo;

                                ret += SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "sp_InsertProdOrder_Palla", paramsToStore);
                            }

                        }

                    }
                    if (PartRejects != null)
                    {
                        foreach (PartRejects row in PartRejects.ToList())
                        {
                            SqlParameter[] paramsToStore = new SqlParameter[16];
                            paramsToStore[0] = new SqlParameter("@Jobber_processor", SqlDbType.NVarChar);
                            paramsToStore[0].Value = "Jobber";
                            paramsToStore[1] = new SqlParameter("@PO_No", SqlDbType.NVarChar);
                            paramsToStore[1].Value = row.Po_no;
                            paramsToStore[2] = new SqlParameter("@Vendor", SqlDbType.NVarChar);
                            paramsToStore[2].Value = row.vendor;
                            paramsToStore[3] = new SqlParameter("@Buyer", SqlDbType.NVarChar);
                            paramsToStore[3].Value = row.buyer;
                            paramsToStore[4] = new SqlParameter("@Style", SqlDbType.NVarChar);
                            paramsToStore[4].Value = row.style;
                            paramsToStore[5] = new SqlParameter("@Key_Number", SqlDbType.NVarChar);
                            paramsToStore[5].Value = row.Key_Number;
                            paramsToStore[6] = new SqlParameter("@Fabric", SqlDbType.Int);
                            paramsToStore[6].Value = row.FabID;
                            paramsToStore[7] = new SqlParameter("@Print", SqlDbType.Int);
                            paramsToStore[7].Value = row.PrintID;
                            paramsToStore[8] = new SqlParameter("@Color", SqlDbType.Int);
                            paramsToStore[8].Value = row.ColorID;
                            paramsToStore[9] = new SqlParameter("@Quality", SqlDbType.Int);
                            paramsToStore[9].Value = row.QualityID;
                            paramsToStore[10] = new SqlParameter("@Qty", SqlDbType.Float);
                            paramsToStore[10].Value = row.Qty;
                            paramsToStore[11] = new SqlParameter("@Unit", SqlDbType.NVarChar);
                            paramsToStore[11].Value = row.UnitID;
                            paramsToStore[12] = new SqlParameter("@Process", SqlDbType.NVarChar);
                            paramsToStore[12].Value = row.Process;
                            paramsToStore[13] = new SqlParameter("@StyleFabiD", SqlDbType.Int);
                            paramsToStore[13].Value = row.Style_Ref_id;
                            paramsToStore[14] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
                            paramsToStore[14].Value = row.CompCode;
                            paramsToStore[15] = new SqlParameter("@Edp_number", SqlDbType.NVarChar);
                            paramsToStore[15].Value = row.EdpNO;

                           
                            ret += SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "SP_OLInsertPartReject_In_IssueFab", paramsToStore);
                        }
                    }
                    trans.Commit();
                    conn.Close();


                    string LogS = " GetProductionLogTransNo '" + RDate + "' ";
                    var TransNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, LogS);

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


        }  //Add Mode Complete.
        //********************Edit Mode Start
        else
        {
            string LogS = " GetProductionLogTransNo '" + RDate + "' ";
            var TransNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, LogS);

            LogS = " Sp_Production_log '" + challanno + "','" + RDate + "','" + TransNo + "', 'Before','" + LoginName + "', '" + HttpContext.Current.Request.UserHostAddress + "'";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, LogS);

            using (SqlTransaction trans = conn.BeginTransaction())
            {
                try
                {
                    foreach (GridJdata row in GridJdata.ToList())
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

                        paramsToStore[34] = new SqlParameter("@RejectType", SqlDbType.VarChar);
                        paramsToStore[34].Value = RejectType;

                        paramsToStore[35] = new SqlParameter("@orderNo", SqlDbType.VarChar);
                        paramsToStore[35].Value = row.OrderNo;

                        int ret2 = 0;
                        ret2 = SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "sp_InsertProdOrder_Palla", paramsToStore);
                        ret = ret + ret2;

                    }


                    if (PartRejects != null)
                    {
                        if (challanno != "")
                        {
                            string StrCheck = "delete issue_fab where po_no = '" + challanno + "'";
                            SqlHelper.ExecuteNonQuery(trans, CommandType.Text, StrCheck);
                        }

                        foreach (PartRejects row in PartRejects.ToList())
                        {  
                                SqlParameter[] paramsToStore = new SqlParameter[16];
                                paramsToStore[0] = new SqlParameter("@Jobber_processor", SqlDbType.NVarChar);
                                paramsToStore[0].Value = "Jobber";
                                paramsToStore[1] = new SqlParameter("@PO_No", SqlDbType.NVarChar);
                                paramsToStore[1].Value = row.Po_no;
                                paramsToStore[2] = new SqlParameter("@Vendor", SqlDbType.NVarChar);
                                paramsToStore[2].Value = row.vendor;
                                paramsToStore[3] = new SqlParameter("@Buyer", SqlDbType.NVarChar);
                                paramsToStore[3].Value = row.buyer;
                                paramsToStore[4] = new SqlParameter("@Style", SqlDbType.NVarChar);
                                paramsToStore[4].Value = row.style;
                                paramsToStore[5] = new SqlParameter("@Key_Number", SqlDbType.NVarChar);
                                paramsToStore[5].Value = row.Key_Number;
                                paramsToStore[6] = new SqlParameter("@Fabric", SqlDbType.Int);
                                paramsToStore[6].Value = row.FabID;
                                paramsToStore[7] = new SqlParameter("@Print", SqlDbType.Int);
                                paramsToStore[7].Value = row.PrintID;
                                paramsToStore[8] = new SqlParameter("@Color", SqlDbType.Int);
                                paramsToStore[8].Value = row.ColorID;
                                paramsToStore[9] = new SqlParameter("@Quality", SqlDbType.Int);
                                paramsToStore[9].Value = row.QualityID;
                                paramsToStore[10] = new SqlParameter("@Qty", SqlDbType.Float);
                                paramsToStore[10].Value = row.Qty;
                                paramsToStore[11] = new SqlParameter("@Unit", SqlDbType.NVarChar);
                                paramsToStore[11].Value = row.UnitID;
                                paramsToStore[12] = new SqlParameter("@Process", SqlDbType.NVarChar);
                                paramsToStore[12].Value = row.Process;
                                paramsToStore[13] = new SqlParameter("@StyleFabiD", SqlDbType.Int);
                                paramsToStore[13].Value = row.Style_Ref_id;
                                paramsToStore[14] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
                                paramsToStore[14].Value = row.CompCode;
                                paramsToStore[15] = new SqlParameter("@Edp_number", SqlDbType.NVarChar);
                                paramsToStore[15].Value = row.EdpNO;


                                ret += SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "SP_OLInsertPartReject_In_IssueFab", paramsToStore);
                                //ret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_OLInsertPartReject_In_IssueFab", paramsToStore);
                            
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
        public string OrderNo { get; set; }





    }
    public class PartRejects
    {
        public string EdpNO { get; set; }
        public string StyelID { get; set; }
        public string ColorID { get; set; }
        public string PrintID { get; set; }
        public string FabID { get; set; }
        public string QualityID { get; set; }
        public string UnitID { get; set; }
        public string Style_Ref_id { get; set; }
        public string Process { get; set; }
        public string Qty { get; set; }
        public string CompCode { get; set; }
        public string Key_Number { get; set; }
        public string vendor { get; set; }
        public string buyer { get; set; }
        public string style { get; set; }
        public string Po_no { get; set; }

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
                Obj.RejectType = dt.Rows[0]["RejectType"].ToString();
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
        public string RejectType { get; set; }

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
        str = "Select top 2 convert(varchar(15),DDate,106) DDate1 from DaysList where Holiday = 0 and DDate <= GETDATE()";
        str += " and DDate >= ";
        str += " (Select convert(varchar,isnull(MAX(Ch_Ord_dt),GETDATE()),106) from Production where dbo.CalcInhouseFunda(party,Compcode) =  dbo.CalcInhouseFunda('" + Party + "','" + CompCode + "') ";
        str += " and poProcessType = " + dept_id + " and CompCode =  '" + CompCode + "' ) Order By DDate Desc";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CChallanDate GSTDet = new CChallanDate();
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


}
