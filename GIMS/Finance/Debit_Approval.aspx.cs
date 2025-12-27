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

public partial class Finance_Debit_Approval : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        var DatabaseName = "VFM_2021_22";
        var CompNo = "";
        var TC = "";
        var PartyID = "";
        DatabaseName = Request.QueryString["DatabaseName"];
        CompNo = Request.QueryString["CompNo"];
        TC = Request.QueryString["TC"];
        PartyID = Request.QueryString["PartyID"];

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallMethod('" + DatabaseName + "','" + CompNo + "','" + TC + "','" + PartyID + "');", true);
    }

    [WebMethod]
    public static List<Dictionary<string, object>> GrdDebitSummary(string DatabaseName, string CompNo, string TC, string PartyID)
    {
        DataTable dt = new DataTable();
        //string str = " Select P.W1_Name, P.V_NAME, D.INVOICE_NO,Convert(varchar, D.INVOICE_DT,106) INVOICE_DT,CH_BILL_NO,Convert(varchar, D.CH_BILL_DT,106) CH_BILL_DT ";
        //str += " ,P.AMOUNT+ isnull(P.Round_Off,0)  AMOUNT,'" + DatabaseName + "' DatabaseName, D.VOUCHER_NO , D.COMPNO , D.TC,isnull(P.DN_Accept_Flag,'') DN_Accept_Flag,isnull(P.DN_Accept_Remarks,'') DN_Accept_Remarks ";
        //str += " from " + DatabaseName + ".dbo.VwDebitNote D   ";
        //str += " 	left join " + DatabaseName + ".dbo.VwDebitParty P on D.VOUCHER_NO = P.VOUCHER_NO and  D.COMPNO = P.COMPNO and D.TC = P.TC ";
        //str += " where D.INVOICE_NO = 'DN/21-22/T/00649' ";

        string str = " SELECT c.W1_Name, E.V_NAME, E.v_gst_no, B.INVOICE_NO, Convert(varchar, B.INVOICE_DT,106) INVOICE_DT, q.CH_BILL_NO, Convert(varchar, q.CH_BILL_DT,106) CH_BILL_DT ";
        str += "          , sum(B.AMOUNT) AMOUNT, '" + DatabaseName + "' DatabaseName, B.VOUCHER_NO , B.COMPNO , B.TC   ";
        str += "          , B.DN_Accept_Flag, B.DN_Accept_DTTM ,isnull(B.DN_Accept_Remarks,'') DN_Accept_Remarks , E.V_ECODE ";
        str += " , B.DN_Accept_Status, B.DN_Accept_Cr_No, B.DN_Accept_Cr_Dt, B.DN_Accept_Cr_Amout ";
        str += "  FROM  " + DatabaseName + ".dbo.Books                      B ";
        str += " Left Join  " + DatabaseName + ".dbo.Voucher_type                 V On V.CompNo = B.CompNo And V.CBJ_NO = B.TC ";
        str += " Left Join  " + DatabaseName + ".dbo.Company           C On C.W1_Compno = V.CompNo             ";
        str += " Left Join  " + DatabaseName + ".dbo.Entity E On E.V_COMPNO = B.COMPNO AND E.V_ECODE = B.FAC_CODE ";
        str += " Left Join               (   ";
        str += "                                                  SELECT b1.COMPNO, TC, VOUCHER_NO, Max(CH_BILL_NO) CH_BILL_NO, Max(CH_BILL_DT) CH_BILL_DT   ";
        str += "                                                 From  " + DatabaseName + ".dbo.Books   b1 ";
        str += "                                                 Left Join  " + DatabaseName + ".dbo.Voucher_type                 V1 On V1.CompNo = B1.CompNo And V1.CBJ_NO = B1.TC ";
        str += "                                                 WHERE b1.DISP = 1 AND b1.D_C = 'C' And V1.TYPE = 'DN' ";
        str += "                                                 GROUP BY b1.COMPNO, TC, VOUCHER_NO   ";
        str += "                                ) q on B.CompNo = Q.CompNo And B.TC = Q.TC And B.Voucher_no = Q.Voucher_no       ";
        str += "  WHERE  isnull(B.DN_Accept_Status,'') = '' and  (B.D_C = 'D') AND (B.DISP = 0) AND (V.TYPE = 'DN')       ";
        str += "   And Isnull(B.FAC_CODE,0) <> 9013      ";
        str += "   And Isnull(B.FAC_CODE,0) <> 8937   ";
        str += "   And Isnull(B.FAC_CODE,0) <> 8938   ";
        str += "   And Isnull(B.FAC_CODE,0) <> 8939   ";
        str += "   And Isnull(B.FAC_CODE,0) <> 9123    ";
        str += "   And Isnull(B.FAC_CODE,0) <> 9187    ";
        str += "   And Isnull(B.FAC_CODE,0) <> 9188    ";
        str += "   And Isnull(B.FAC_CODE,0) <> 9189    ";
        //str += "   And b.COMPNO = '" + CompNo + "'  ";
        //  str += "   and b.TC= '" + TC + "' ";
        str += "   And  E.V_ECODE = " + PartyID + " ";
        str += " Group by c.W1_Name, E.V_NAME, E.v_gst_no, B.INVOICE_NO, B.INVOICE_DT, q.CH_BILL_NO,q.CH_BILL_DT ";
        str += "                    , B.VOUCHER_NO , B.COMPNO , B.TC       ";
        str += "                    , B.DN_Accept_Flag, B.DN_Accept_DTTM , B.DN_Accept_Remarks , E.V_ECODE, B.DN_Accept_Status, B.DN_Accept_Cr_No, B.DN_Accept_Cr_Dt, B.DN_Accept_Cr_Amout ";
        str += " Order by  B.INVOICE_DT, B.INVOICE_NO ";


        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                if (col.ColumnName == "AMOUNT")
                    row.Add(col.ColumnName, Convert.ToSingle(dr[col]).ToString("########.00"));
                else
                    row.Add(col.ColumnName, dr[col]);
            }
            rows.Add(row);
        }
        return rows;
    }
    public class Grddata
    {
        public string VOUCHER_NO { get; set; }
        public string COMPNO { get; set; }
        public string TC { get; set; }
        public string DatabaseName { get; set; }
        public string Reamrks { get; set; }
        public string Status { get; set; }
        public string CrNo { get; set; }
        public string CrDate { get; set; }
        public string CrAmount { get; set; }
    }

    [WebMethod]
    public static string SaveRecord(Grddata[] Grddata)
    {
        string ret = "0";
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        conn.Open();
        string str = " ";
        foreach (Grddata row in Grddata.ToList())
        {

            str = "insert into " + row.DatabaseName + ".dbo.DN_Accept(CompNo,TC,Voucher_No,DTTM,Remarks,Party_IP,DN_Accept_Status,DN_Accept_Cr_No,DN_Accept_Cr_Dt,DN_Accept_Cr_Amout) ";
            str += " values('" + row.COMPNO + "','" + row.TC + "','" + row.VOUCHER_NO + "',getdate(),'" + row.Reamrks + "','" + HttpContext.Current.Request.UserHostAddress
                + "','" + row.Status + "','" + row.CrNo + "'," + (row.CrDate == "" ? "null" : "'" + row.CrDate + "'") + ",'" + (row.CrAmount == "" ? "0" : row.CrAmount) + "')";
            SqlHelper.ExecuteNonQuery(conn, CommandType.Text, str);

            str = "update " + row.DatabaseName + ".dbo.BOOKS Set DN_Accept_Flag=1 ,DN_Accept_DTTM=GETDATE(), DN_Accept_Remarks='" + row.Reamrks
                + "' , DN_Accept_Status='" + row.Status + "' , DN_Accept_Cr_No='" + row.CrNo + "' , DN_Accept_Cr_Dt=" + (row.CrDate == "" ? "null" : "'" + row.CrDate + "'") + ", DN_Accept_Cr_Amout='" + (row.CrAmount == "" ? "0" : row.CrAmount) + "'  where COMPNO = '" + row.COMPNO
                + "' and TC ='" + row.TC + "' and VOUCHER_NO='" + row.VOUCHER_NO + "'";
            SqlHelper.ExecuteNonQuery(conn, CommandType.Text, str);
        }

        return ret;
    }

}