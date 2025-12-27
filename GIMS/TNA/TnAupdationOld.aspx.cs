using DataAccess;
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

public partial class ExportOrder_Search_TimeAction : System.Web.UI.Page
{
    public static string Compcode;
    public static string LoginUser;
    public static string LoginID;

    protected void Page_Load(object sender, EventArgs e)
    {
        Compcode = Session["CookieConnection"].ToString();
        LoginID = Session["UID"].ToString();
        LoginUser = Session["LoginName"].ToString(); 
    }
    [WebMethod]
    public static List<Dictionary<string, object>> Bindtimeaction(int Status, int OrderTypeSelected, int TypeSelected)
    {
        DataTable dt = new DataTable();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "[USP_GET_T_AND_A_REPORT_FOR_ADMIN] '" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + Compcode + "'," + LoginID + "," + TypeSelected + "," + Status + "," + OrderTypeSelected + " ";
            using (SqlCommand cmd = new SqlCommand(str, con))

            //using (SqlCommand cmd = new SqlCommand("OL_SPBindRequisition", con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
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
        }
    }
    [WebMethod]
    public static void Updaterecord(string KeyNo, string ExpDate, string CurrentStatus, string Statusremark, string completionDt, string ClosureRemark, string activId, string RID)
    //public void Updaterecord()//string KeyNo, string ExpDate, string CurrentStatus, string Statusremark, string completionDt, string ClosureRemark, string activId, string RID
        {
      //  string KeyNo = "", ExpDate = "", CurrentStatus = "", Statusremark = "", completionDt = "", ClosureRemark = "", activId = "", RID = "";
         string str = " Select isnull(Fit_Lock,'N')  from Export_ORder Where Key_NUmber = '" + KeyNo + "'";

        if (SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0].Rows[0][0].ToString() == "N" && activId == "1124")
        {
           // ScriptManager.RegisterStartupScript(Page, typeof(Page), "RadAlertScript", "openwindow('First Complete FIT Closure Avg. Activity on KeyNumber " + KeyNo + "')", true);
            //  return 2;
        }

        if (SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0].Rows[0][0].ToString() == "N" && activId == "1137")
        {
            //ScriptManager.RegisterStartupScript(Page, typeof(Page), "RadAlertScript", "openwindow('Enter FIT Closure Avg. on KeyNumber " + KeyNo + "')", true);
            // return 2;
        }


        int LogID = 0;
        int outresult = 0;

        outresult = ReviseTandAWithoutDate(Convert.ToInt32(RID), Convert.ToDateTime("01-Jan-2000"), Convert.ToDateTime(completionDt.ToString()), Statusremark, ClosureRemark.ToUpper(), CurrentStatus, Statusremark, false, "");


        ///////////get Logid/////////////////////////////
        if (outresult > 0)
        {
            LogID = outresult;
            /////////////////////////////////////////////////
            // TimeNAction.LogCollection(Session["LoginName"].ToString());
            if (CurrentStatus == "Complete")
                TimeNAction.Update_Orderwise_On_Complete(Convert.ToInt32(RID), DateTime.Parse(ExpDate), CurrentStatus, Statusremark, LogID, ClosureRemark);
            else if (CurrentStatus == "N/A")
                TimeNAction.Update_Orderwise_On_Complete(Convert.ToInt32(RID), DateTime.Parse("01-Jan-2000"), CurrentStatus, Statusremark, LogID, ClosureRemark);
            else
            {
                if (ExpDate != "")
                    TimeNAction.Update_Orderwise_Table(Convert.ToInt32(RID), DateTime.Parse("01-Jan-2000"), DateTime.Parse(ExpDate), CurrentStatus, Statusremark.ToUpper(), LogID, ClosureRemark.ToUpper());
            }
        }
      //  else
        //    ScriptManager.RegisterStartupScript(Page, typeof(Page), "RadAlertScript", "openwindow('Error in updation!!')", true);


   //     return 1;
        //DataTable dt = new DataTable();
        //using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        //{
        //    string strupdater = "[USP_Update_Orderwise_On_Complete_NEW1] " + RID + ",'" + ExpDate + "','" + CurrentStatus + "','" + Statusremark + "',0,'" + ClosureRemark + "'";
        //    using (SqlCommand cmd = new SqlCommand(strupdater, con))

        //    //using (SqlCommand cmd = new SqlCommand("OL_SPBindRequisition", con))
        //    {
        //        con.Open();
        //        cmd.ExecuteNonQuery();
        //        //SqlDataAdapter da = new SqlDataAdapter(cmd);
        //        //da.Fill(dt);
        //        //System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
        //        //List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        //        // Dictionary<string, object> row;
        //        //foreach (DataRow dr in dt.Rows)
        //        //{
        //        //    row = new Dictionary<string, object>();
        //        //    foreach (DataColumn col in dt.Columns)
        //        //    {
        //        //        row.Add(col.ColumnName, dr[col]);
        //        //    }
        //        //    rows.Add(row);
        //        //}

        //    }
        //}
    }
    public static int ReviseTandAWithoutDate(int orderWiseID, DateTime TarGetDate, DateTime ReviseDate, string StatusRemark, string APDReason, string CurrentStatus, string CurrentUpdatedStatus, bool StatusChanged, string compcode)
    {

        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[15];

            paramsToStore[0] = new SqlParameter("@OrderWiseID", SqlDbType.Int);
            paramsToStore[0].Value = orderWiseID;
            paramsToStore[1] = new SqlParameter("@BuyerID", SqlDbType.Int);
            paramsToStore[1].Value = 0;
            paramsToStore[2] = new SqlParameter("@StyleID", SqlDbType.Int);
            paramsToStore[2].Value = 0;
            paramsToStore[3] = new SqlParameter("@KeyNumber", SqlDbType.VarChar);
            paramsToStore[3].Size = 30;
            paramsToStore[3].Value = "";
            paramsToStore[4] = new SqlParameter("@PoNumber", SqlDbType.VarChar);
            paramsToStore[4].Size = 30;
            paramsToStore[4].Value = "";
            paramsToStore[5] = new SqlParameter("@TarGetDate", SqlDbType.SmallDateTime);
            paramsToStore[5].Value = TarGetDate;

            paramsToStore[6] = new SqlParameter("@ReviseDate", SqlDbType.SmallDateTime);
            paramsToStore[6].Value = ReviseDate;
            paramsToStore[7] = new SqlParameter("@ActivityID", SqlDbType.Int);
            paramsToStore[7].Value = 0;
            paramsToStore[8] = new SqlParameter("@StatusRemark", SqlDbType.VarChar);
            paramsToStore[8].Size = 500;
            paramsToStore[8].Value = StatusRemark.Replace("'", "''");
            paramsToStore[9] = new SqlParameter("@APDReason", SqlDbType.VarChar);
            paramsToStore[9].Size = 500;
            paramsToStore[9].Value = APDReason.Replace("'", "''");
            paramsToStore[10] = new SqlParameter("@CurrentStatus", SqlDbType.VarChar);
            paramsToStore[10].Size = 50;
            paramsToStore[10].Value = CurrentStatus.Replace("'", "''");
            paramsToStore[11] = new SqlParameter("@CurrentUpdatedStatus", SqlDbType.VarChar);
            paramsToStore[11].Size = 50;
            paramsToStore[11].Value = CurrentUpdatedStatus.Replace("'", "''");
            paramsToStore[12] = new SqlParameter("@StatusChanged", SqlDbType.Bit);
            paramsToStore[12].Value = StatusChanged;
            paramsToStore[13] = new SqlParameter("@compcode", SqlDbType.VarChar);
            paramsToStore[13].Size = 50;
            paramsToStore[13].Value = compcode.Replace("'", "''");
            paramsToStore[14] = new SqlParameter("@id", SqlDbType.Int);
            paramsToStore[14].Direction = ParameterDirection.Output;

            int a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "USP_InsertRevised_T_and_A_NEW_WithoutRevDate", paramsToStore);
            if (a > 0)
            {
                int i = Convert.ToInt32(paramsToStore[14].Value.ToString());
                return i;
            }
            else
                return 0;
        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
            return 0;
        }

    }
    [WebMethod]
    public static void DeleteExCloseDate(string RID, string targetDate, string ExpDate, string CurrentStatus, string Statusremark, string ClosureRemark)
    {
        int outresult = 0;
        int LogID;
        outresult = TimeNAction.ReviseTandA(Convert.ToInt32(RID), Convert.ToDateTime(ExpDate), Convert.ToDateTime(targetDate.ToString()), Convert.ToDateTime("01-Jan-2014"), Statusremark, ClosureRemark.ToUpper(), CurrentStatus, CurrentStatus, false, Compcode);
        ///////////get Logid/////////////////////////////
        if (outresult > 0)
        {
            LogID = outresult;
            /////////////////////////////////////////////////
            TimeNAction.LogCollection(LoginUser);
            TimeNAction.USP_Update_In_Orderwise_ExClosure(Convert.ToInt32(RID), DateTime.Parse(targetDate.ToString()), DateTime.Parse("01-Jan-2014"), CurrentStatus, Statusremark.ToUpper(), LogID, ClosureRemark.ToUpper());
        }     
    }
    [WebMethod]
    public static void DeleteCompltionDate(string RID, string targetDate, string ExpDate, string CurrentStatus, string Statusremark, string ClosureRemark)
    {
        int outresult = 0;
        int LogID;
        outresult = TimeNAction.ReviseTandA(Convert.ToInt32(RID), Convert.ToDateTime(ExpDate), Convert.ToDateTime(targetDate.ToString()), Convert.ToDateTime("01-Jan-2014"), Statusremark, ClosureRemark.ToUpper(), CurrentStatus, CurrentStatus,false, Compcode);
        ///////////get Logid/////////////////////////////
        if (outresult > 0)
        {
            LogID = outresult;
            /////////////////////////////////////////////////
            TimeNAction.LogCollection(LoginUser);
            TimeNAction.USP_Update_In_Orderwise_ExClosure(Convert.ToInt32(RID), DateTime.Parse(targetDate.ToString()), DateTime.Parse("01-Jan-2014"), CurrentStatus, Statusremark.ToUpper(), LogID, ClosureRemark.ToUpper());
        }
    }

}