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

public partial class Production_Entry_InspectionSheet_Entry : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        var ApiPort = "http://localhost:50229/api";
        string UserName = "";
        if (Session["LoginName"] != null)
        {
            UserName = Session["LoginName"].ToString();
        }

        ApiPort = ConfigurationManager.AppSettings["ApiPort"].ToString();
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadMethod('" + ApiPort + "','" + UserName + "');", true);
    }
    [WebMethod]
    public static string SaveRecord(Inspection[] result, string UserName)
    {
        //    //System.Web.Script.Serialization.JavaScriptSerializer js = new System.Web.Script.Serialization.JavaScriptSerializer();
        //    //var result = js.Deserialize<List<Inspection>>(TblData);
        int ret = 0;

        var strDel = "Delete from  ol_Inspection_Sheet where Compcode='" + result[0].Compcode + "' and DDate='" + result[0].Date + "'";
        strDel += " and InchargeName='" + result[0].InchargeName + "' and QA='" + result[0].QA + "' and LineID=" + result[0].LineID + "";

        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strDel);

        for (var i = 0; i < result.Length; i++)
        {


            SqlParameter[] paramsToStore = new SqlParameter[20];

            paramsToStore[0] = new SqlParameter("@Compcode", SqlDbType.VarChar);
            paramsToStore[0].Value = result[i].Compcode;

            paramsToStore[1] = new SqlParameter("@DDate", SqlDbType.VarChar);
            paramsToStore[1].Value = result[i].Date;

            paramsToStore[2] = new SqlParameter("@KeyNumber", SqlDbType.VarChar);
            paramsToStore[2].Value = result[i].Key_Number;

            paramsToStore[3] = new SqlParameter("@StyleID", SqlDbType.Int);
            paramsToStore[3].Value = result[i].StyleID;

            paramsToStore[4] = new SqlParameter("@LineID", SqlDbType.Int);
            paramsToStore[4].Value = result[i].LineID;

            paramsToStore[5] = new SqlParameter("@InchargeName", SqlDbType.VarChar);
            paramsToStore[5].Value = result[i].InchargeName;

            paramsToStore[6] = new SqlParameter("@QA", SqlDbType.VarChar);
            paramsToStore[6].Value = result[i].QA;

            paramsToStore[7] = new SqlParameter("@K_P", SqlDbType.VarChar);
            paramsToStore[7].Value = result[i].K_P;

            paramsToStore[8] = new SqlParameter("@Audit_Qty", SqlDbType.VarChar);
            paramsToStore[8].Value = result[i].Audit_Qty;

            paramsToStore[9] = new SqlParameter("@Audit_Pull", SqlDbType.VarChar);
            paramsToStore[9].Value = result[i].Audit_Pull;

            paramsToStore[10] = new SqlParameter("@Spec", SqlDbType.VarChar);
            paramsToStore[10].Value = result[i].Spec;

            paramsToStore[11] = new SqlParameter("@Result_Pass", SqlDbType.VarChar);
            paramsToStore[11].Value = result[i].Result_Pass;

            paramsToStore[12] = new SqlParameter("@Fail", SqlDbType.VarChar);
            paramsToStore[12].Value = result[i].Fail;

            paramsToStore[13] = new SqlParameter("@ALT", SqlDbType.VarChar);
            paramsToStore[13].Value = result[i].ALT;

            paramsToStore[14] = new SqlParameter("@Visual", SqlDbType.VarChar);
            paramsToStore[14].Value = result[i].Visual;

            paramsToStore[15] = new SqlParameter("@ReAudit", SqlDbType.VarChar);
            paramsToStore[15].Value = result[i].ReAudit;


            paramsToStore[16] = new SqlParameter("@PassQty", SqlDbType.VarChar);
            paramsToStore[16].Value = result[i].PassQty;

            paramsToStore[17] = new SqlParameter("@TypeOfDefect", SqlDbType.VarChar);
            paramsToStore[17].Value = result[i].TypeOfDefect;

            paramsToStore[18] = new SqlParameter("@CommonDefectOfTheDay", SqlDbType.VarChar);
            paramsToStore[18].Value = "";

            paramsToStore[19] = new SqlParameter("@UserName", SqlDbType.VarChar);
            paramsToStore[19].Value = UserName;

            ret += int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "OL_SPSaveInspectionSheet", paramsToStore).ToString());
        }


        return ret.ToString();

    }
    public class Inspection
    {
        public string BuyerName { get; set; }
        public string BuyerID { get; set; }
        public string StyleName { get; set; }
        public string StyleID { get; set; }
        public string Lineno { get; set; }
        public string LineID { get; set; }
        public string Qty { get; set; }
        public string InchargeName { get; set; }
        public string QA { get; set; }
        public string K_P { get; set; }
        public string Audit_Qty { get; set; }
        public string Audit_Pull { get; set; }
        public string Spec { get; set; }
        public string Result_Pass { get; set; }
        public string Fail { get; set; }
        public string ALT { get; set; }
        public string Visual { get; set; }
        public string ReAudit { get; set; }
        public string PassQty { get; set; }
        public string TypeOfDefect { get; set; }
        public string CommonDefectOfTheDay { get; set; }
        public string Date { get; set; }
        public string Compcode { get; set; }
        public string Key_Number { get; set; }

    }


}