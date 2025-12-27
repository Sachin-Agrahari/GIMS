using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
//using System.Transactions;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_UpDation_Rate_Master_ImportDetails : System.Web.UI.Page
{
    #region Load Event
    protected void Page_Load(object sender, EventArgs e)
    {
        string Mattype = "A";

        string UserProfile = Session["UserProfile"].ToString().ToUpper();
        string PrmisesID = Session["PrmisesID"].ToString();

        string CompCode = Session["CookieConnection"].ToString();
        if (Request.QueryString["Mattype"] != null)
            Mattype = Request.QueryString["Mattype"].ToString();

        string Username = Session["LoginName"].ToString();
        string Compname = HttpContext.Current.Request.UserHostAddress;

        string Key_Number = "0";
        if (Request.QueryString["Key_Number"] != null)
        {
            Key_Number = Request.QueryString["Key_Number"].ToString();
        }

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallMethod('" + Key_Number + "','" + CompCode + "');", true);
    }
    #endregion

    [WebMethod]
    public static List<Dictionary<string, object>> BindGRidBOM(string Key_Number, string CompCode)
    {

        DataTable dt = new DataTable();

        SqlParameter[] paramsToStore = new SqlParameter[2];

        paramsToStore[0] = new SqlParameter("@Key_Number", SqlDbType.NVarChar);
        paramsToStore[0].Value = Key_Number;

        paramsToStore[1] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
        paramsToStore[1].Value = CompCode;

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "OL_SP_BomFab_Import", paramsToStore).Tables[0];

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

    #region  Save Record

    ///  [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    [WebMethod]
    public static int SaveRecord(GridJsonData[] GridJsonData)
    {
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        conn.Open();
        int Ret = 0;
        string str = "";
        try
        {

            string tableName = "";
            tableName = " Style_fabric ";

            //using (TransactionScope scope = new TransactionScope())
            //{
            using (SqlTransaction trans = conn.BeginTransaction(System.Data.IsolationLevel.ReadUncommitted))
            {
                try
                {
                    foreach (GridJsonData Items in GridJsonData.ToList())
                    {
                        {

                            str = " Update " + tableName + " set  ";
                            str += " gsm='" + Items.gsm + "' ";
                            str += " , gsm_to='" + Items.gsm_to + "' ";
                            str += " , B_ReqQty='" + Items.B_ReqQty + "' ";
                            str += " , cutting_wastage='" + Items.cutting_wastage + "' ";
                            str += " , B_TotalQty='" + Items.B_TotalQty + "' ";
                            str += " Where ID ='" + Items.Style_Fab_Acc_ID + "'";

                            Ret += SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str);


                        }

                    }

                    trans.Commit();
                }
                catch (SqlException ex)
                {
                    trans.Rollback();
                }
                //}
                // scope.Complete();
            }
        }
        catch (Exception ex)
        {

        }

        conn.Close();


        return Ret;
    }


    public class GridJsonData
    {
        public string Style_Fab_Acc_ID { get; set; }
        public string gsm { get; set; }
        public string gsm_to { get; set; }
        public string B_ReqQty { get; set; }
        public string cutting_wastage { get; set; }
        public string B_TotalQty { get; set; }
    }

    #endregion
}