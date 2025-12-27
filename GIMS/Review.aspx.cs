using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class GIMS_Review : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["LoginName"] == null)
        {
            string AppPort = ConfigurationManager.AppSettings["AppPort"].ToString();
            Session["RedirectURL"] = AppPort + Request.RawUrl.ToString();
            Response.Redirect("/LoginNew.aspx");
        }
        else
        {
            if (Session["LoginName"].ToString().ToUpper() != "AJAYGUPTA" && Session["LoginName"].ToString().ToUpper() != "DEVELOPER"
                && Session["LoginName"].ToString().ToUpper() != "DILLIP" && Session["LoginName"].ToString().ToUpper() != "SHYAM")
            {
                Response.Redirect("/LoginNew.aspx");
            }
        }

    }

    [WebMethod]
    public static int SaveRecord(string Name, string email_id, string ReviewType, string ReviewSrNo, string Review_Function, string Review_Action, string WFX_Transcation
            , string Review_Role, string Review_Frequency, string Review_Time_Taken_per_Tansaction, string Review_CurrentProcess
            , string Review_Challenges_CurrentProcess, string Review_ToBeProcess
            , string Review_Advantages_ToBeProcess, string Review_Additional_Requirements, string Review_Time_Estimated_WFX_Application
            , string Review_Savings_In_Min)
    {

        //Name:" + JSON.stringify(Name) + ",Email:" + JSON.stringify(email_id) + ",ReviewType:" + JSON.stringify(ReviewType) + ",ReviewSrNo:" + JSON.stringify(SrNo) + ",Review_Function:" + JSON.stringify(Review_Function) +
        //                 ",Review_Action:" + JSON.stringify(Review_Action) + ",WFX_Transcation:" + JSON.stringify(WFX_Transcation) + ",Review_Role:" + JSON.stringify(Review_Role) +
        //                 ",Review_Frequency:" + JSON.stringify(Review_Frequency) + ",Review_Time_Taken_per_Tansaction:" + JSON.stringify(Review_Time_Taken_per_Tansaction)
        //                 + ",Review_CurrentProcess:" + JSON.stringify(Review_CurrentProcess) + ",Review_Challenges_CurrentProcess:" + JSON.stringify(Review_Challenges_CurrentProcess)
        //                 + ",Review_ToBeProcess:" + JSON.stringify(Review_ToBeProcess) + ",Review_Advantages_ToBeProcess:" + JSON.stringify(Review_Advantages_ToBeProcess)
        //                 + ",Review_Additional_Requirements:" + JSON.stringify(Review_Additional_Requirements) + ",Review_Time_Estimated_WFX_Application:" + JSON.stringify(Review_Time_Estimated_WFX_Application)
        //                 + ",Review_Savings_In_Min:" + JSON.stringify(Review_Savings_In_Min)


        int ret = 0;
        int update = 0;
        string IP_NO = HttpContext.Current.Request.UserHostAddress;

        DataSet ds = new DataSet();
        string str = " Select * from ol_tblReviewUser where Email = '" + email_id + "' and  ReviewType = '" + ReviewType + "' and  ReviewSrNo = '" + ReviewSrNo + "'";
        ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                   CommandType.Text, str);
        if (ds.Tables[0].Rows.Count > 0)
        {
            str = " update ol_tblReviewUser Set ";
            str += " Name =  '" + Name + "',Review_Function =  '" + Review_Function + "',Review_Action =  '" + Review_Action + "',WFX_Transcation =  '"
                + WFX_Transcation + "',Review_Role =  '" + Review_Role + "',Review_Frequency =  '" + Review_Frequency + "',Review_Time_Taken_per_Tansaction =  '" + Review_Time_Taken_per_Tansaction
                + "',Review_CurrentProcess =  '" + Review_CurrentProcess + "',Review_Challenges_CurrentProcess =  '" + Review_Challenges_CurrentProcess + "',Review_ToBeProcess =  '"
                + Review_ToBeProcess + "',IPNO =  '" + IP_NO + "',DTTM=Getdate(),Review_Advantages_ToBeProcess =  '" + Review_Advantages_ToBeProcess + "',Review_Additional_Requirements =  '"
                + Review_Additional_Requirements + "',Review_Time_Estimated_WFX_Application =  '" + Review_Time_Estimated_WFX_Application + "',Review_Savings_In_Min =  '" + Review_Savings_In_Min + "'";
            str += " where  Email =  '" + email_id + "'  and  ReviewType = '" + ReviewType + "' and  ReviewSrNo = '" + ReviewSrNo + "'";

            update = 1;
        }
        else
        {
            str = " insert into ol_tblReviewUser(Email,Name,ReviewType,ReviewSrNo,Review_Function,Review_Action,WFX_Transcation,Review_Role ";
            str += " ,Review_Frequency,Review_Time_Taken_per_Tansaction,Review_CurrentProcess,Review_Challenges_CurrentProcess,Review_ToBeProcess ";
            str += " ,Review_Advantages_ToBeProcess,Review_Additional_Requirements,Review_Time_Estimated_WFX_Application,Review_Savings_In_Min,IPNO,EntryDt) ";
            str += "  values('" + email_id + "','" + Name + "','" + ReviewType + "','" + ReviewSrNo + "','" + Review_Function + "','" + Review_Action + "','" + WFX_Transcation + "','"
                + Review_Role + "','" + Review_Frequency + "','" + Review_Time_Taken_per_Tansaction + "','" + Review_CurrentProcess + "','" + Review_Challenges_CurrentProcess + "','"
                + Review_ToBeProcess + "','" + Review_Advantages_ToBeProcess + "','" + Review_Additional_Requirements + "','" + Review_Time_Estimated_WFX_Application + "','" + Review_Savings_In_Min + "','" + IP_NO
                + "',getdate())";
        }
        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        //MailMessage msg = new MailMessage();

        int Next_SrNo = 0;
        str = "  Select isnull(min(Srno),0) Srno from ol_tblReviewMaster where ReviewType='" + ReviewType + "' and SrNo >  " + ReviewSrNo + " ";
        DataTable Dt_Sr = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow row in Dt_Sr.Rows)
        {
            Next_SrNo = Convert.ToInt32(row["Srno"].ToString());
        }

        //const string fromPassword = "gimsmail";
        //string subject = (update == 1 ? "Edit " : "") + (FeedbackType == "2" ? " Feedback" : "Feedback"); // (update == 1 ? "Edit " : "") +
        //string body = "<table border=2 cellpadding=3 width=50% style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
        //body += "<tr>";
        //body += "<td> Email </td> <td> " + Email + "</td>";
        //body += "</tr>";
        //body += "<tr>";
        //body += "<td> Name </td> <td> " + Name + "</td>";
        //body += "</tr>";



        //string strvalt = string.Empty;
        //strvalt = "Select *  from tblGIMSMail_ID where MAILID = '" + Email + "' ";
        //ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
        //           CommandType.Text, strvalt);
        //foreach (DataRow dtrow in ds.Tables[0].Rows)
        //{
        //    if (dtrow["GIMS_Flag"].ToString() == "1" || Suggestions_GIMS != "" || Problem_GIMS != "")
        //    {
        //        body += "<tr>";
        //        body += "<td>Suggestions For GIMS </td> <td> " + Suggestions_GIMS + "</td>";
        //        body += "</tr>";
        //        body += "<tr>";
        //        body += "<td>Problem In GIMS</td> <td> " + Problem_GIMS + "</td>";
        //        body += "</tr>";
        //    }
        //    if (dtrow["PADS_Flag"].ToString() == "1")
        //    {
        //        body += "<tr>";
        //        body += "<td>Suggestions For PADS </td> <td> " + Suggestions_PADS + "</td>";
        //        body += "</tr>";
        //        body += "<tr>";
        //        body += "<td>Problem In PADS</td> <td> " + Problem_PADS + "</td>";
        //        body += "</tr>";
        //    }

        //    if (dtrow["VFM_Flag"].ToString() == "1")
        //    {
        //        body += "<tr>";
        //        body += "<td>Suggestions For VFM </td> <td> " + Suggestions_VFM + "</td>";
        //        body += "</tr>";
        //        body += "<tr>";
        //        body += "<td>Problem In VFM</td> <td> " + Problem_VFM + "</td>";
        //        body += "</tr>";
        //    }
        //}

        //body += "</table>";


        //var fromAddress = "GimsMail@richagroup.com";
        //var smtp = new System.Net.Mail.SmtpClient();
        //{
        //    smtp.Host = "192.168.41.11";
        //    smtp.Port = 25;
        //    smtp.EnableSsl = false;
        //    smtp.DeliveryMethod = System.Net.Mail.SmtpDeliveryMethod.Network;
        //    smtp.Credentials = new NetworkCredential(fromAddress, fromPassword);
        //    smtp.Timeout = 20000;
        //}


        //msg = new MailMessage(fromAddress, "ajay@richagroup.com", subject, body);
        //MailAddress CC = new MailAddress(Email);
        //msg.CC.Add(CC);
        //CC = new MailAddress("Poonam@richagroup.com");
        //msg.CC.Add(CC);
        //MailAddress bcc1 = new MailAddress("dagarwal@richagroup.com");
        //msg.Bcc.Add(bcc1);
        //msg.IsBodyHtml = true;
        //if (Email != "dagarwal@richagroup.com")
        //    smtp.Send(msg);

        ////msg = new MailMessage(fromAddress, "dagarwal@richagroup.com", subject, body);
        ////msg.IsBodyHtml = true;
        //////if (Email != "dagarwal@richagroup.com")
        ////smtp.Send(msg);

        return Next_SrNo;
    }


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] GetData(string Email, string ReviewType, int SrNo)
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            DataSet ds = new DataSet();
            string strvalt = string.Empty;
            strvalt = " Select U.Email,isnull((Select top 1 EMPL_NAME from Pads..View_EmpPersonalDetail where E_MAIL= '" + Email + "' ),U.Name) Name,isnull(M.Review_Function,M.Review_Function) Review_Function,isnull(M.Review_Action,M.Review_Action) Review_Action ";
            strvalt += " ,isnull(M.WFX_Transcation,M.WFX_Transcation) WFX_Transcation,isnull(M.Review_Role,M.Review_Role) Review_Role ";
            strvalt += " ,isnull(U.Review_Frequency,M.Review_Frequency) Review_Frequency,isnull(U.Review_Time_Taken_per_Tansaction,M.Review_Time_Taken_per_Tansaction) Review_Time_Taken_per_Tansaction ";
            strvalt += " ,isnull(m.Review_CurrentProcess,M.Review_CurrentProcess) Review_CurrentProcess ";
            strvalt += " ,isnull(m.Review_Challenges_CurrentProcess,M.Review_Challenges_CurrentProcess) Review_Challenges_CurrentProcess ";
            strvalt += " ,isnull(m.Review_ToBeProcess,M.Review_ToBeProcess) Review_ToBeProcess ";

            strvalt += " ,isnull(M.Review_Advantages_ToBeProcess,M.Review_Advantages_ToBeProcess) Review_Advantages_ToBeProcess ";
            strvalt += " ,isnull(U.Review_Additional_Requirements,'') Review_Additional_Requirements ";
            strvalt += " ,isnull(U.Review_Time_Estimated_WFX_Application,M.Review_Time_Estimated_WFX_Application) Review_Time_Estimated_WFX_Application ";
            strvalt += " ,isnull(U.Review_Savings_In_Min,M.Review_Savings_In_Min) Review_Savings_In_Min ";
            strvalt += " from ol_tblReviewMaster M  ";
            strvalt += " Left Join [ol_tblReviewUser] U  on U.ReviewType = M.ReviewType and  U.ReviewSrNo = M.SrNo and Email = '" + Email + "' ";
            strvalt += " where isnull(M.DeActive,0) = 0 and M.ReviewType ='" + ReviewType + "' and M.SrNo = " + SrNo;
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                       CommandType.Text, strvalt);

            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.Name = dtrow["Name"].ToString();
                Common.Email = dtrow["Email"].ToString();
                Common.Review_Function = dtrow["Review_Function"].ToString();
                Common.Review_Action = dtrow["Review_Action"].ToString();
                Common.WFX_Transcation = dtrow["WFX_Transcation"].ToString();
                Common.Review_Role = dtrow["Review_Role"].ToString();
                Common.Review_Frequency = dtrow["Review_Frequency"].ToString();

                Common.Review_Time_Taken_per_Tansaction = dtrow["Review_Time_Taken_per_Tansaction"].ToString();
                Common.Review_CurrentProcess = dtrow["Review_CurrentProcess"].ToString();
                Common.Review_Challenges_CurrentProcess = dtrow["Review_Challenges_CurrentProcess"].ToString();
                Common.Review_ToBeProcess = dtrow["Review_ToBeProcess"].ToString();
                Common.Review_Advantages_ToBeProcess = dtrow["Review_Advantages_ToBeProcess"].ToString();
                Common.Review_Additional_Requirements = dtrow["Review_Additional_Requirements"].ToString();
                Common.Review_Time_Estimated_WFX_Application = dtrow["Review_Time_Estimated_WFX_Application"].ToString();
                Common.Review_Savings_In_Min = dtrow["Review_Savings_In_Min"].ToString();
                details.Add(Common);

            }

        }
        return details.ToArray();
    }

    [WebMethod]
    public static string CheckMail(string Email)
    {
        string ret = "0";
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            DataSet ds = new DataSet();
            string strvalt = string.Empty;
            strvalt = "Select isnull(Flag_Su,0) Flag from tblGIMSMail_ID where MAILID = '" + Email + "' ";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                       CommandType.Text, strvalt);
            if (ds.Tables[0].Rows.Count > 0)
            {
                ret = ds.Tables[0].Rows[0]["Flag"].ToString() == "0" ? "2" : ds.Tables[0].Rows[0]["Flag"].ToString();
            }

        }
        return ret;
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] EnableMail(string Email)
    {
        string ret = "0";
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            DataSet ds = new DataSet();
            string strvalt = string.Empty;
            strvalt = "Select *  from tblGIMSMail_ID where MAILID = '" + Email + "' ";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                       CommandType.Text, strvalt);
            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.Fabric_W = dtrow["Fabric_W"].ToString();
                Common.Fabric_k = dtrow["Fabric_k"].ToString();
                Common.M_Sample = dtrow["M_Sample"].ToString();
                Common.M_Bulk = dtrow["M_Bulk"].ToString();
                Common.Shpping = dtrow["Shpping"].ToString();
                Common.Finance = dtrow["Finance"].ToString();
                Common.Acc = dtrow["Acc"].ToString();
                Common.Production = dtrow["Production"].ToString();
                Common.Import = dtrow["Import"].ToString();
                Common.PPC = dtrow["PPC"].ToString();
                Common.QA_QC = dtrow["QA_QC"].ToString();
                Common.Inventory = dtrow["Inventory"].ToString();
                details.Add(Common);
            }

        }
        return details.ToArray();
    }


    public class CCommon
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Review_Function { get; set; }
        public string Review_Action { get; set; }
        public string WFX_Transcation { get; set; }
        public string Review_Role { get; set; }
        public string Review_Frequency { get; set; }
        public string Review_Time_Taken_per_Tansaction { get; set; }
        public string Review_CurrentProcess { get; set; }
        public string Review_Challenges_CurrentProcess { get; set; }
        public string Review_ToBeProcess { get; set; }
        public string Review_Advantages_ToBeProcess { get; set; }
        public string Review_Additional_Requirements { get; set; }
        public string Review_Time_Estimated_WFX_Application { get; set; }
        public string Review_Savings_In_Min { get; set; }
        public string Fabric_W { get; set; }
        public string Fabric_k { get; set; }
        public string M_Sample { get; set; }
        public string M_Bulk { get; set; }
        public string Shpping { get; set; }
        public string Finance { get; set; }
        public string Acc { get; set; }
        public string Production { get; set; }
        public string Import { get; set; }
        public string PPC { get; set; }
        public string QA_QC { get; set; }
        public string Inventory { get; set; }
    }

}