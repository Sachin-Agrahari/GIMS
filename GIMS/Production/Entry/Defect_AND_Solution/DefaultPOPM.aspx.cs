using CommonLogic;
using DataAccess;
using GIMS.Models;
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

public partial class Production_Entry_Defect_AND_Solution_DefaultPOPM : System.Web.UI.Page
{


    protected void Page_Load(object sender, EventArgs e)
    { 
        var ApiPort = "http://localhost:50229/api";
        string UserName = "Direct";
        if (Session["LoginName"] != null)
        {
            UserName = Session["LoginName"].ToString();
        }
        else
        {
            if (Session["CompanyName"] == null)
            {
                string AppPort = ConfigurationManager.AppSettings["AppPort"].ToString();
                Session["RedirectURL"] = Request.Url.AbsoluteUri.ToString();
                Response.Redirect("/LoginNew.aspx");
            }
        }
        string LastCompCode = "GG236", LastCallType = "IT";
        string str = " Select top 1 Compcode,CallType from Ol_Defect_and_Solution_Main where EnteredBy = '" + UserName + "' Order by 1 desc";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        foreach (DataRow row in dt.Rows)
        {
            LastCompCode = row["Compcode"].ToString();
            LastCallType = row["CallType"].ToString();
        }

        int MailRequired = 0;
        str = " Select * from USER_RIGHT where [LOGIN] =  '" + UserName + "' and isnull(mail1,'') = '' and isnull(hodmail,'') = ''   ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        if(dt.Rows.Count > 0)
        {
            MailRequired = 1;
        }


        ApiPort = ConfigurationManager.AppSettings["ApiPort"].ToString();
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadMethod('" + ApiPort + "','" + UserName + "','" + LastCompCode + "','" + LastCallType + "','" + MailRequired + "');", true);
    }

    [WebMethod]
    public static string SaveRecord(string DDate, string Compcode, string DType, string Style, string Problem, string Solution, string EnteredBy
        , string id, string Status, string CallType, string TargetDate, string ShowAssign, string TaskPriority,string Category,string TPriority)
    {
 
        //    //System.Web.Script.Serialization.JavaScriptSerializer js = new System.Web.Script.Serialization.JavaScriptSerializer();
        //    //var result = js.Deserialize<List<Inspection>>(TblData);
        string ret = "";
        string str = " Sp_InsertDefect_and_SolutionMain '" + DDate + "','" + Compcode + "','" + DType + "','" + Style + "','"
            + Problem.Replace("\n", "<br/>").Replace("'", "`") + "','" + Solution.Replace("\n", "<br/>").Replace("'", "`") + "','" + EnteredBy + "','"
            + id + "','" + Status + "','" + CallType + "','" + TargetDate + "','" + ShowAssign + "','" + TaskPriority + "','" + Category + "','" + TPriority + "'";
        ret = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
        //if ((id == "0" || id == "") && id != "8555" && EnteredBy != "NOC ALERTS")
        //{
        //    EMailSender objMail = new EMailSender();
        //    objMail.SendMail(ret);
        //}

        return ret.ToString();
    }

    //[WebMethod]
    //public static string SendMail(string id,string ret,string EnteredBy)
    //{ 
    //    if ((id == "0" || id == "") && id != "8555" && EnteredBy != "NOC ALERTS")
    //    {
    //        EMailSender objMail = new EMailSender();
    //        objMail.SendMail(id);
    //    }
    //    return ret.ToString();
    //}

    [WebMethod]
    public static string SaveFolllowUpRecord(int Prob_ID, string Remark)
    {
        General objGen = new General();
        string ret = "";
        string str = " insert into Ol_Defect_and_Solution_Main_FollowUp(Prob_ID,Remark,UserName,DTTM) values(" + Prob_ID + ",'" + Remark + "','" + (objGen.GetUser().ToUpper() == "DEVELOPER" ? "support" : objGen.GetUser().ToUpper()) + "',GETDATE()) ";
        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        str = " update Ol_Defect_and_Solution_Main Set LastFollowUp =GETDATE() where id = " + Prob_ID;
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        return ret.ToString();

    }


    [WebMethod]
    public static string DeleteRecord(string ID)
    {
        string ret = "";
        string str = "Delete from Ol_Defect_and_Solution_Main where id = '" + ID + "'";
        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
        return ret.ToString();
    }

    [WebMethod]
    public static string DeleteFollowupRecord(string ID)
    {
        string ret = "";
        string str = "Delete from Ol_Defect_and_Solution_Main_FollowUp where id = '" + ID + "'";
        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
        return ret.ToString();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Defect_and_Solution[] BindReport(string Compcode, string FromDate, string ToDate, string FilterStatus, string CallType, string ShowAssign, string User)
    {
        General objGen = new General();
        DataTable dt = new DataTable();
        List<Defect_and_Solution> details = new List<Defect_and_Solution>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            var AllowUnit = "";
            string str = " Select AllowUnit from Enginfo where Status = 1 and[LoginType] = 'ENGINFO' and Engname = '" + objGen.GetUser() + "' ";
            DataTable dtAllowUnit = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            foreach (DataRow row in dtAllowUnit.Rows)
            {
                AllowUnit = row["AllowUnit"].ToString();
            }

            str = "   Select SupportRole from USER_RIGHT where [login]= '" + objGen.GetUser() + "' ";
            string SupportRole = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

            if (FilterStatus == "pending")
                FilterStatus += ",inprogress,Later";

            str = "Select ur.mail1,D.id,Convert(varchar,DDate,106) DDate,D.EnteredBy,Assign ,P.N_CompCode,DType,Style,Problem,Solution,Url_1,Url_2,Url_3,Url_4,TPriority,MailFlag,Left(Convert(varchar(50),Entrydt,113),17) DateTime, isnull(D.Status,'Pending') Status,Convert(varchar,TargetDate,106) TargetDate,Convert(varchar,LastFollowUp,0) LastFollowUp,TaskPriority ,Category from Ol_Defect_and_Solution_Main D ";
            str += " Left Join PREMISES P on D.Compcode = P.CompCode Left Join USER_RIGHT ur on ur.[LOGIN] = D.EnteredBy where 1=1  and  CallType ='" + CallType + "' "; // where DDate >= '20-Jun-2020' and DDate < '25-Jun-2020' "; //

            if (ShowAssign != "")
                str += "  and isnull(Assign,'') = '" + ShowAssign + "' ";

            if (User != "")
                str += "  and EnteredBy = '" + User + "' ";

            if (AllowUnit == "")
            {
                str += "  and ((TaskPriority = '" + SupportRole + "' and '" + SupportRole + "' <> '')  OR EnteredBy = '" + objGen.GetUser() + "'  OR isnull(Assign,'') = '" + objGen.GetUser() + "' OR '" + objGen.GetUser() + "'  in ('KUMAR ANIL','JITENDER KUMAR','AJAYGUPTA','MANJEET','SUBHENDU')) ";
                str += "  and  CallType ='" + CallType + "' ";
            }
            else if (AllowUnit != "All")
            {
                // str += "  and  CallType ='IT' ";
                str += "  and ((TaskPriority = '" + SupportRole + "' and '" + SupportRole + "' <> '') OR EnteredBy = '" + objGen.GetUser() + "' OR isnull(Assign,'') = '" + objGen.GetUser() + "' OR D.Compcode in (Select Item from dbo.split('" + AllowUnit + "',',')) )";
            }
            else
                str += "  and  CallType ='IT' ";

            if (FilterStatus == "pending,inprogress,Later" && objGen.GetUser().ToUpper() != "AJAYGUPTA")
                str += " and isnull(D.Status,'Pending') in (Select Item from dbo.split('" + FilterStatus + "',',')) ";
            else
                str += " and isnull(Convert(Date,LastFollowUp),DDate) between  '" + FromDate + "' and  '" + ToDate + "' ";

            if (FilterStatus != "")
            {
                str += " and isnull(D.Status,'Pending')  in (Select Item from dbo.split('" + FilterStatus + "',',')) ";
            }
            if (FilterStatus == "pending,inprogress,Later" && objGen.GetUser().ToUpper() != "DEVELOPER")
                str += "  Order by case when TPriority ='High' then 1 else  0 end desc ,case when isnull(D.Status,'') =  'closed' then 3 else 1 end,isnull(LastFollowUp,Entrydt)  ";
            else
                str += "  Order by case when TPriority ='High' then 1 else  0 end desc , case when isnull(D.Status,'') =  'closed' then 3 else 1 end,isnull(LastFollowUp,Entrydt) desc ";


            // str += "  and ( ( isnull(Convert(Date,LastFollowUp),DDate) = '" + DDate + "' and isnull(D.Status,'') =  'closed' ) OR isnull(D.Status,'') <>  'closed' OR  isnull(Convert(Date,dttm),DDate) = '" + DDate + "'    ) ";
            //if (Status == "closed")
            //    str += "  ";
            //else if (Status != "closed")
            //    str += " and D.Status <>  'closed' ";
            // str += "  and   DDate = '" + DDate + "' ";
            // if (Compcode != "0")
            //  str += "   and  D.Compcode ='" + Compcode + "'  ";
            //   str += "   Order by Entrydt desc ";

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
                    _defect.TaskPriority = dtrow["TaskPriority"].ToString();
                    _defect.Solution = dtrow["Solution"].ToString();
                    _defect.EnteredBy = (dtrow["EnteredBy"].ToString().ToUpper() == "DEVELOPER" || dtrow["EnteredBy"].ToString().ToUpper() == "AJAYGUPTA") ? "" : dtrow["EnteredBy"].ToString();
                    _defect.id = dtrow["id"].ToString();
                    _defect.Url = dtrow["Url_1"].ToString();
                    _defect.Url2 = dtrow["Url_2"].ToString();
                    _defect.Url3 = dtrow["Url_3"].ToString();
                    _defect.Url4 = dtrow["Url_4"].ToString();
                    _defect.Priority = dtrow["TPriority"].ToString();
                    _defect.MailFlag = (objGen.GetUser().ToUpper() == dtrow["EnteredBy"].ToString().ToUpper() || objGen.GetUser().ToUpper() == dtrow["Assign"].ToString().ToUpper() || objGen.GetUser().ToUpper() == "DEVELOPER" || objGen.GetUser().ToUpper() == "AJAYGUPTA" || objGen.GetUser().ToUpper() == "SUBHENDU" || objGen.GetUser().ToUpper() == "MANJEET" || objGen.GetUser().ToUpper() == "NOC ALERTS") ? "N" : dtrow["MailFlag"].ToString();
                    _defect.DateTime = dtrow["DateTime"].ToString();
                    _defect.mail1 = dtrow["mail1"].ToString();
                    _defect.Status = dtrow["Status"].ToString();
                    _defect.Assign = dtrow["Assign"].ToString();
                    _defect.LastFollowUp = dtrow["LastFollowUp"].ToString();
                    _defect.TargetDate = dtrow["TargetDate"].ToString();
                    _defect.admin = (objGen.GetUser().ToUpper() == "DEVELOPER" || objGen.GetUser().ToUpper() == "AJAYGUPTA" || objGen.GetUser().ToUpper() == "SUBHENDU" || objGen.GetUser().ToUpper() == "MANJEET") ? "1" : "0";
                    _defect.AllStatusChange = (objGen.GetUser().ToUpper() == dtrow["EnteredBy"].ToString().ToUpper() || objGen.GetUser().ToUpper() == dtrow["Assign"].ToString().ToUpper() || objGen.GetUser().ToUpper() == "DEVELOPER" || objGen.GetUser().ToUpper() == "AJAYGUPTA" || objGen.GetUser().ToUpper() == "SUBHENDU" || objGen.GetUser().ToUpper() == "SHYAM" || objGen.GetUser().ToUpper() == "KUMAR ANIL" || objGen.GetUser().ToUpper() == "JITENDER KUMAR" || AllowUnit != "" || objGen.GetUser().ToUpper() == "NOC ALERTS") ? "1" : "0";
                    _defect.ShowAssign = (objGen.GetUser().ToUpper() == "DEVELOPER" || objGen.GetUser().ToUpper() == "AJAYGUPTA") ? 1 : 0;
                    _defect.Category = dtrow["Category"].ToString();
                    //  _defect.SameUser = 
                    details.Add(_defect);
                }
            }
        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Defect_and_Solution[] BindUser()
    {
        DataTable dt = new DataTable();
        List<Defect_and_Solution> details = new List<Defect_and_Solution>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strbind = "Select EnteredBy from Ol_Defect_and_Solution_Main where EnteredBy not in ( 'AJAYGUPTA','Direct','DEVELOPER') Group by EnteredBy ";
            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    Defect_and_Solution UserDet = new Defect_and_Solution();
                    UserDet.EnteredBy = dtrow["EnteredBy"].ToString();
                    details.Add(UserDet);
                }
            }
        }
        return details.ToArray();
    }




    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Defect_and_Solution[] BindFollowUp(string Prob_ID)
    {
        General objGen = new General();
        DataTable dt = new DataTable();
        List<Defect_and_Solution> details = new List<Defect_and_Solution>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "Select convert(varchar, DTTM, 0) DDate,Remark,UserName,id, DATEDIFF(MINUTE,  DTTM,GETDATE())  AllowDelete from Ol_Defect_and_Solution_Main_FollowUp where Prob_ID = '" + Prob_ID + "' Order by DTTM ";
            //objGen.GetUser()
            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                foreach (DataRow dtrow in dt.Rows)
                {
                    Defect_and_Solution _defect = new Defect_and_Solution();
                    _defect.DDate = dtrow["DDate"].ToString();
                    _defect.Problem = objGen.GetUser().ToUpper() != dtrow["UserName"].ToString().ToUpper() ? dtrow["Remark"].ToString() : "";
                    _defect.Solution = objGen.GetUser().ToUpper() == dtrow["UserName"].ToString().ToUpper() ? dtrow["Remark"].ToString() : "";
                    _defect.EnteredBy = dtrow["UserName"].ToString();
                    _defect.id = dtrow["id"].ToString();
                    _defect.AllowDelete = (Conversion.ConvertStringToInt(dtrow["AllowDelete"].ToString()) > 15 && objGen.GetUser().ToUpper() == dtrow["UserName"].ToString().ToUpper()) ? 1 : 0;
                    details.Add(_defect);
                }
            }
        }
        return details.ToArray();
    }


    [WebMethod]
    public static string UpdateEmail(string Email, string UserName)
    {
        string ret = "";
        string str = "";
        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
        return ret.ToString();

    }

    public class Defect_and_Solution
    {
        public int ShowAssign { get; set; }
        public int AllowDelete { get; set; }
        public int SameUser { get; set; }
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
        public string DateTime { get; set; }
        public string mail1 { get; set; }
        public string admin { get; set; }
        public string AllStatusChange { get; set; }
        public string Status { get; set; }
        public string TargetDate { get; set; }
        public string LastFollowUp { get; set; }
        public string Assign { get; set; }
        public string TaskPriority { get; set; }
        public string Category { get; set; }
        public string Priority { get; set; }
    }


}