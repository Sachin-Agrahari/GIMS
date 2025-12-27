using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;

public partial class Merchandising_SMVUpdationNew : System.Web.UI.Page
{
    public static string Key_No { get; set; }
    protected void Page_Load(object sender, EventArgs e)
    {
        string Company = Session["CompanyID"].ToString();
        string Factory = Session["PrmisesID"].ToString();
        string Username = Session["LoginName"].ToString();
        string Compname = HttpContext.Current.Request.UserHostAddress;
        string CompCode = Session["CookieConnection"].ToString();
        string UserId = Session["UID"].ToString();
        Key_No = "";
        if (Request.QueryString["Key_Number"] != null)
        {
            Key_No = Request.QueryString["Key_Number"].ToString();
        }

       var DataType = "";
        if (Request.QueryString["DataType"] != null)
        {
            DataType = Request.QueryString["DataType"].ToString();
        }


        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + CompCode + "','" + Company + "','" + Factory + "','"
            + Username + "','" + Compname + "','" + DataType + "');", true);
    }
    #region Bind Grid  data
    [WebMethod]
    public static List<Dictionary<string, object>> BindGrid(string CompCode, string PendingType, string Key_Number, string FromDate, string ToDate, string DataType)
    {
        if (Key_No != "" && Key_No != null)
        {
            Key_Number = Key_No;
        }

        DataTable dt = null;
        string str = "";
        str = "USP_BIND_SMV_UPDATION_NEW '" + CompCode + "'," + PendingType + ",'" + Key_Number + "','" + FromDate + "','" + ToDate + "','" + DataType + "'";
        //_Test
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
    #region Save Goods Receiving  GridData
    [WebMethod]
    public static string SaveRecord(CMainGrid[] GridMaindata, string CompCode, string Username, string Compname)
    {

        int Mainret = 0;
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        conn.Open();

        using (SqlTransaction trans = conn.BeginTransaction(IsolationLevel.ReadUncommitted))
        {
            string str = "";
            try
            {

                foreach (CMainGrid Mainrow in GridMaindata.ToList())
                {
                    str = " Sp_CreateBudgetingLog 'Before','" + CompCode + "','" + Username + "','" + Compname + "','" + Mainrow.key_number + "'";
                    SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str);
                    
                    str = "usp_update_SMVAccessory_On_KeyNo_NEW '" + Mainrow.key_number + "','CUTTING',''," + Mainrow.CUTTING + " ";
                    str += ",'" + Username + "','" + Username + "','" + Compname + "'";

                    Mainret += int.Parse(SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str).ToString());

                    str = "usp_update_SMVAccessory_On_KeyNo_NEW '" + Mainrow.key_number + "','SEWING',''," + Mainrow.SEWING + " ";
                    str += ",'" + Username + "','" + Username + "','" + Compname + "','" + Mainrow.Remark + "','" + Mainrow.description + "'";
                    Mainret += int.Parse(SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str).ToString());

                    str = "usp_update_SMVAccessory_On_KeyNo_NEW '" + Mainrow.key_number + "','FINISHING',''," + Mainrow.FINISHING + " ";
                    str += ",'" + Username + "','" + Username + "','" + Compname + "'";
                    Mainret += int.Parse(SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str).ToString());

                    str = "usp_update_SMVAccessory_On_KeyNo_NEW '" + Mainrow.key_number + "','WASHING',''," + Mainrow.WASHING + " ";
                    str += ",'" + Username + "','" + Username + "','" + Compname + "'";
                    Mainret += int.Parse(SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str).ToString());

                    str = "usp_update_SMVAccessory_On_KeyNo_NEW '" + Mainrow.key_number + "','PACKING',''," + Mainrow.PACKING + " ";
                    str += ",'" + Username + "','" + Username + "','" + Compname + "'";
                    Mainret += int.Parse(SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str).ToString());

                    str = "usp_update_SMVAccessory_On_KeyNo_NEW '" + Mainrow.key_number + "','EMBROIDERY (MACHINE)',''," + Mainrow.EMBROIDERY_MACHINE + " ";
                    str += ",'" + Username + "','" + Username + "','" + Compname + "'";
                    Mainret += int.Parse(SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str).ToString());

                    str = "usp_update_SMVAccessory_On_KeyNo_NEW '" + Mainrow.key_number + "','EMBROIDERY (HAND)',''," + Mainrow.EMBROIDERY_HAND + " ";
                    str += ",'" + Username + "','" + Username + "','" + Compname + "'";
                    Mainret += int.Parse(SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str).ToString());

                    str = "usp_update_SMVAccessory_On_KeyNo_NEW '" + Mainrow.key_number + "','EMBROIDERY (COMPUTER)',''," + Mainrow.EMBROIDERY_COMPUTER + " ";
                    str += ",'" + Username + "','" + Username + "','" + Compname + "'";
                    Mainret += int.Parse(SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str).ToString());

                    str = " update Export_Bom_Accessory Set U_SUserName='" + Username + "',U_CUserName='" + Username + "' where Key_Number= '" + Mainrow.key_number + "'";
                    SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str);

                    str = " Sp_CreateBudgetingLog 'After','" + CompCode + "','" + Username + "','" + Compname + "','" + Mainrow.key_number + "'";
                    SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str);

                }
                trans.Commit();

                foreach (CMainGrid Mainrow in GridMaindata.ToList())
                {
                    str = " Sp_UpdateBudgeting '" + Mainrow.key_number + "'";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

                }
            }
            catch
            {
                trans.Rollback();
            }
            finally
            {
                conn.Close();
            }
        }


        return Mainret.ToString();
    }

    public class CMainGrid
    {

        public string key_number { get; set; }
        public string description { get; set; }
        public string EFFQty { get; set; }
        public string IE_Cost { get; set; }
        public string CUTTING { get; set; }
        public string SEWING { get; set; }

        public string FINISHING { get; set; }
        public string WASHING { get; set; }
        public string PACKING { get; set; }

        public string EMBROIDERY_MACHINE { get; set; }
        public string EMBROIDERY_HAND { get; set; }
        public string EMBROIDERY_COMPUTER { get; set; }
        public string Remark { get; set; }

    }

    #endregion

    #region History Budgeting
    [WebMethod]
    public static string HistoryBudgeting(string Key_number, string Type, string CurrQty, string description)
    {
        DataTable dt = new DataTable();
        StringBuilder StrRep = new StringBuilder();
        string str = "";

        if (Type == "")
        {

            str = "Sp_BudLogDetail '" + Key_number + "'";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            StrRep.Append("<table id='Tblmain' border='1' cellspacing='0' class='cell-border tblGD' cellpadding='3' bordercolor='#7e7e7e' style='font-size:12px;border-collapse: collapse;width:100%' >");
            StrRep.Append("<thead>");
            StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
            StrRep.Append("<td style='font-weight:bold;text-align:Left;' > Date </td>");
            StrRep.Append("<td style='font-weight:bold;text-align:Left;' > User </td>");
            for (int i = 2; i < dt.Columns.Count; i++)
            {
                StrRep.Append("<td style='font-weight:bold;text-align:right;' > " + dt.Columns[i].ColumnName.ToString() + " </td>");
            }
            StrRep.Append("</tr>");
            StrRep.Append("</thead>");
            StrRep.Append("<tbody>");

            foreach (DataRow Row in dt.Rows)
            {
                StrRep.Append("<tr >");
                StrRep.Append("<td style='text-align:Left;' > " + Convert.ToDateTime(Row["Tran_Date"]).ToString("dd-MMM-yyyy") + " </td>");
                StrRep.Append("<td style='text-align:Left;' > " + Row["U_SUserName"].ToString() + " </td>");
                for (int i = 2; i < dt.Columns.Count; i++)
                {
                    StrRep.Append("<td style='text-align:right;' > " + Row[dt.Columns[i].ColumnName].ToString() + " </td>");
                }
                StrRep.Append("</tr>");
            }

            StrRep.Append("</tbody>");
            StrRep.Append("</table>");
        }
        else
        {
            str = "SP_BUD_MISData '" + Key_number + "','" + description + "','" + Type + "','" + CurrQty + "'";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            StrRep.Append("<span style='Font-size:13px;float:right;color:red'>* ( Included Fixed cost=11 )</span>");

            StrRep.Append("<table id='Tblmain' border='1' cellspacing='0' class='cell-border tblGD' cellpadding='3' bordercolor='#7e7e7e' style='font-size:12px;border-collapse: collapse;width:100%' >");
            StrRep.Append("<thead>");

            StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
            StrRep.Append("<td style='font-weight:bold;text-align:Left;' rowspan='2'> Key Number </td>");
            StrRep.Append("<td style='font-weight:bold;text-align:Left;' rowspan='2'> Style No. </td>");
            StrRep.Append("<td style='font-weight:bold;text-align:Left;' rowspan='2'> Final ship Date </td>");
            StrRep.Append("<td style='font-weight:bold;text-align:center;' colspan='2'>Cutting  </td>");
            StrRep.Append("<td style='font-weight:bold;text-align:center;' colspan='2'>Sewing  </td>");
            StrRep.Append("<td style='font-weight:bold;text-align:center;' colspan='2'>Finishing  </td>");
            StrRep.Append("<td style='font-weight:bold;text-align:center;' colspan='2'>Washing  </td>");
            StrRep.Append("<td style='font-weight:bold;text-align:center;' colspan='2'>Packing  </td>");
            StrRep.Append("</tr>");


            StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");

            StrRep.Append("<td style='font-weight:bold;text-align:right;' >Budgeting </td>");
            StrRep.Append("<td style='font-weight:bold;text-align:right;' >Actual </td>");

            StrRep.Append("<td style='font-weight:bold;text-align:right;' >Budgeting</td>");
            StrRep.Append("<td style='font-weight:bold;text-align:right;' >Actual </td>");

            StrRep.Append("<td style='font-weight:bold;text-align:right;' >Budgeting </td>");
            StrRep.Append("<td style='font-weight:bold;text-align:right;min-width:50px;' >Actual <span style='color:red;'>*</span></td>");

            StrRep.Append("<td style='font-weight:bold;text-align:right;' > Budgeting</td>");
            StrRep.Append("<td style='font-weight:bold;text-align:right;' > Actual </td>");

            StrRep.Append("<td style='font-weight:bold;text-align:right;' > Budgeting </td>");
            StrRep.Append("<td style='font-weight:bold;text-align:right;' > Actual </td>");
            StrRep.Append("</tr>");

            StrRep.Append("</thead>");
            StrRep.Append("<tbody>");

            foreach (DataRow Row in dt.Rows)
            {
                StrRep.Append("<tr >");
                StrRep.Append("<td style='text-align:Left;width:80px;'> " + Row["Key_Number"].ToString() + " </td>");
                StrRep.Append("<td style='text-align:Left;width:100px;'> " + Row["StyleNo"].ToString() + " </td>");
                StrRep.Append("<td style='text-align:Left;width:75px;'> " + Row["ShipDate"].ToString() + " </td>");
                StrRep.Append("<td style='text-align:right;width:40px;'> " + Row["Cutting_Bud"].ToString() + " </td>");
                StrRep.Append("<td style='text-align:right;width:40px;'> " + Row["Cutting_Act"].ToString() + " </td>");
                StrRep.Append("<td style='text-align:right;width:40px;'> " + Row["Sewing_Bud"].ToString() + " </td>");
                StrRep.Append("<td style='text-align:right;width:40px;'> " + Row["Sewing_Act"].ToString() + " </td>");
                StrRep.Append("<td style='text-align:right;width:40px;'> " + Row["Finish_Bud"].ToString() + " </td>");
                StrRep.Append("<td style='text-align:right;width:40px;'> " + Row["Finish_Act"].ToString() + " </td>");
                StrRep.Append("<td style='text-align:right;width:40px;'> " + Row["Washing_Bud"].ToString() + " </td>");
                StrRep.Append("<td style='text-align:right;width:40px;'> " + Row["Washing_Act"].ToString() + " </td>");
                StrRep.Append("<td style='text-align:right;width:40px;'> " + Row["Packing_Bud"].ToString() + " </td>");
                StrRep.Append("<td style='text-align:right;width:40px;'> " + Row["Packing_Act"].ToString() + " </td>");


                StrRep.Append("</tr>");
            }

            StrRep.Append("</tbody>");
            StrRep.Append("</table>");


        }
        return StrRep.ToString();
    }
    #endregion

    #region WiseHistory Budgeting
    [WebMethod]
    public static string WiseHistory(string Key_number, string Type, string description, string BuyerID, string Avg_Rate_Nu, string quantity)
    {
        DataTable dt = new DataTable();
        StringBuilder StrRep = new StringBuilder();
        string str = "", QtyRange = "";

        str = " Select cast( case when (floor((" + quantity + "-500) / 100) * 100) < 0 then 0 else (floor((" + quantity + "-500) / 100) * 100) end  as varchar) + ' To ' + cast((floor((" + quantity + "+500) / 100) * 100) as varchar) QtyRange ";
        QtyRange = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();


        str = "  Select Key_number, StyleNO,DESCRIPTION,ShipDate,Rate,ActRate,OrderQty ";
        str += " from Vw_CostRange where FabAcc = '" + Type + "' and  Key_number <> '" + Key_number + "'  ";
        str += " 	and Buyer_name =" + BuyerID + " and DESCRIPTION ='" + description + "'  ";
        str += " 	and " + Avg_Rate_Nu + " Between Min_Range and Max_Range   ";
        str += " 	and OrderQty between (floor((" + quantity + "-500) / 100) * 100) and (floor((" + quantity + "+500) / 100) * 100) ";
        str += " Order by ActRate Desc  ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        //  StrRep.Append("<span style='Font-size:13px;float:right;color:red'>* ( Included Fixed cost=11 )</span>");

        StrRep.Append("<table id='Tblmain' border='1' cellspacing='5' class='cell-border tblGD' cellpadding='5' bordercolor='#7e7e7e' style='font-size:11px;border-collapse: collapse;width:100%' >");
        StrRep.Append("<thead>");

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
        StrRep.Append("<td style='font-weight:bold;text-align:right;' Colspan=7 > Quantity Range : " + QtyRange + " </td>");
        StrRep.Append("</tr>");
        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
        StrRep.Append("<td style='font-weight:bold;text-align:Left;' > Key # </td>");
        StrRep.Append("<td style='font-weight:bold;text-align:Left;' > Style # </td>");
        StrRep.Append("<td style='font-weight:bold;text-align:Left;' > Desc </td>");
        StrRep.Append("<td style='font-weight:bold;text-align:Left;' > Ship Date </td>");
        StrRep.Append("<td style='font-weight:bold;text-align:right;' >OrderQty  </td>");
        StrRep.Append("<td style='font-weight:bold;text-align:right;' >Budgeting  </td>");
        StrRep.Append("<td style='font-weight:bold;text-align:right;' >Actual  </td>");
        StrRep.Append("</tr>");

        StrRep.Append("</thead>");
        StrRep.Append("<tbody>");

        foreach (DataRow Row in dt.Rows)
        {
            StrRep.Append("<tr >");
            StrRep.Append("<td style='text-align:Left;width:50px;'> " + Row["Key_Number"].ToString() + " </td>");
            StrRep.Append("<td style='text-align:Left;width:80px;'> " + Row["StyleNo"].ToString() + " </td>");
            StrRep.Append("<td style='text-align:Left;width:60px;'> " + Row["DESCRIPTION"].ToString() + " </td>");
            StrRep.Append("<td style='text-align:Left;width:60px;'> " + Row["ShipDate"].ToString() + " </td>");
            StrRep.Append("<td style='text-align:right;width:40px;'> " + Row["OrderQty"].ToString() + " </td>");
            StrRep.Append("<td style='text-align:right;width:40px;'> " + Row["Rate"].ToString() + " </td>");
            StrRep.Append("<td style='text-align:right;width:40px;'> " + Row["ActRate"].ToString() + " </td>");
            StrRep.Append("</tr>");
        }

        StrRep.Append("</tbody>");
        StrRep.Append("</table>");

        return StrRep.ToString();
    }
    #endregion

    #region Locked Budgeting
    [WebMethod]
    public static string _LockedBudget(CMainGrid[] GridMaindata, string CompCode, string Username, string Compname)
    {

        int Mainret = 0;
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        conn.Open();

        using (SqlTransaction trans = conn.BeginTransaction(IsolationLevel.ReadUncommitted))
        {

            try
            {

                foreach (CMainGrid Mainrow in GridMaindata.ToList())
                {
                    string str = "";
                    str = " Sp_CreateBudgetingLog 'Before','" + CompCode + "','" + Username + "','" + Compname + "','" + Mainrow.key_number + "'";
                    SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str);

                    str = "  update EO Set EO.Bud_IE_Target = EBA.Rate from EXPORT_ORDER EO ";
                    str += "    Left Join Export_BOM_Accessory EBA on EO.KEY_NUMBER = EBA.Key_Number and EBA.Accessory = 857  ";
                    str += "  where EO.Key_Number = '" + Mainrow.key_number + "' and isnull(EO.Bud_IE_Target,0) = 0   ";
                    SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str);

                    str = " Update Export_Bom_Accessory set Budget_Lock=1	,Entry_Mail_flag= (case when ISNULL(Entry_Mail_flag,'') = '' then 'S' else  Entry_Mail_flag end ) ";
                    str += " ,Entry_Mail_DTTM= (case when ISNULL(Entry_Mail_flag,'') = '' then GETDATE() else  Entry_Mail_DTTM end ) where Key_Number='" + Mainrow.key_number + "' and Accessory in(931,857,858,859,854)";
                    SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str);

                    str = " Sp_CreateBudgetingLog 'After','" + CompCode + "','" + Username + "','" + Compname + "','" + Mainrow.key_number + "'";
                    SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str);

                }

                trans.Commit();
            }
            catch
            {
                trans.Rollback();
            }
            finally
            {
                conn.Close();
            }
        }


        return Mainret.ToString();
    }



    #endregion
}
