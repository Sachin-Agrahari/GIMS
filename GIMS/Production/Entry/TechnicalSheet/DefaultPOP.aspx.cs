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

public partial class Production_Entry_TechnicalSheet_DefaultPOP : System.Web.UI.Page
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
    public static string SaveRecord(string DDate, string Compcode, string DType, string Style, string Problem, string Solution
        , string EnteredBy, string id, string Fabric, string OrSolution, string C_Operation)
    {
        //    //System.Web.Script.Serialization.JavaScriptSerializer js = new System.Web.Script.Serialization.JavaScriptSerializer();
        //    //var result = js.Deserialize<List<Inspection>>(TblData);
        string ret = "";
        string str = " Sp_InsertTechnicalSheet '" + DDate + "','" + Compcode + "','" + DType + "','" + Style
            + "','" + Problem.Replace("\n", "<br/>") + "','" + Solution.Replace("\n", "<br/>") + "','" + EnteredBy + "','" + id + "','" + Fabric + "','" + C_Operation + "','" + OrSolution + "'";
        ret = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        return ret.ToString();

    }

    [WebMethod]
    public static string DeleteRecord(string ID)
    {
        string ret = "";
        string str = "Delete from Ol_TechnicalSheet where id = '" + ID + "'";
        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
        return ret.ToString();
    }


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Defect_and_Solution[] BindReport(string Compcode, string DDate)
    {

        DataTable dt = new DataTable();
        List<Defect_and_Solution> details = new List<Defect_and_Solution>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            string str = "Select D.id,Convert(varchar,DDate,106) DDate ,P.N_CompCode,DType,Style,Problem,Solution,Url_1,Url_2,Url_3,Url_4,MailFlag,fabric,Operation,OrSolution from Ol_TechnicalSheet D ";
            str += " Left Join PREMISES P on D.Compcode = P.CompCode where DDate = '" + DDate + "' "; // where DDate >= '20-Jun-2020' and DDate < '25-Jun-2020' "; //
            if (Compcode != "0")
                str += "   and  D.Compcode ='" + Compcode + "'  ";

            str += "   Order by DDate,P.N_CompCode ";
            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                foreach (DataRow dtrow in dt.Rows)
                {
                    Defect_and_Solution _defect = new Defect_and_Solution();
                    _defect.DDate = dtrow["DDate"].ToString();
                    _defect.Compcode = dtrow["N_CompCode"].ToString();
                    _defect.DType = dtrow["DType"].ToString();
                    _defect.Style = dtrow["Style"].ToString();
                    _defect.Problem = dtrow["Problem"].ToString();
                    _defect.Solution = dtrow["Solution"].ToString();
                    _defect.id = dtrow["id"].ToString();
                    _defect.Url = dtrow["Url_1"].ToString();
                    _defect.Url2 = dtrow["Url_2"].ToString();
                    _defect.Url3 = dtrow["Url_3"].ToString();
                    _defect.Url4 = dtrow["Url_4"].ToString();
                    _defect.MailFlag = dtrow["MailFlag"].ToString();

                    _defect.Operation = dtrow["Operation"].ToString();
                    _defect.fabric = dtrow["fabric"].ToString();
                    _defect.OrSolution = dtrow["OrSolution"].ToString();

                    details.Add(_defect);
                }
            }
        }
        return details.ToArray();
    }


    public class Defect_and_Solution
    {
        public string id { get; set; }
        public string DDate { get; set; }
        public string Compcode { get; set; }
        public string DType { get; set; }
        public string Style { get; set; }
        public string Problem { get; set; }
        public string Solution { get; set; }
        public string EnteredBy { get; set; }
        public string Entrydt { get; set; }
        public string dttm { get; set; }
        public string Url { get; set; }
        public string Url2 { get; set; }
        public string Url3 { get; set; }
        public string Url4 { get; set; }
        public string MailFlag { get; set; }

        public string Operation { get; set; }
        public string fabric { get; set; }
        public string OrSolution { get; set; }
    }

}