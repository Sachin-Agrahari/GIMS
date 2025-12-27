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

public partial class Dashboard_Feedback_Forms_GIMS : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    [WebMethod]
    public static int SaveRecord(string Name, string Email, string Ddate, string AllRelatedTopicsYN, string AllRelatedTopics
            , string MoreSessionYN, string MoreSession, string WeShouldShiftToWFX, string FriendlyFoundWFX, string WFX_FeaturesLike, string AddFeaturesInGIMS
            , string Suggestions, string Suggestions_GIMS, string Problem_GIMS, string FeedbackType
            , string Suggestions_PADS, string Problem_PADS, string Suggestions_VFM, string Problem_VFM)
    {
        int ret = 0;
        int update = 0;
        string IP_NO = HttpContext.Current.Request.UserHostAddress;

        DataSet ds = new DataSet();
        string str = " Select * from ol_tblFeedback_GIMS where Email = '" + Email + "' ";
        ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                   CommandType.Text, str);
        if (ds.Tables[0].Rows.Count > 0)
        {
            str = " update ol_tblFeedback_GIMS Set ";
            str += " Name =  '" + Name + "',AllRelatedTopicsYN =  '" + AllRelatedTopicsYN + "',AllRelatedTopics =  '" + AllRelatedTopics + "',MoreSessionYN =  '"
                + MoreSessionYN + "',MoreSession =  '" + MoreSession + "',WeShouldShiftToWFX =  '" + WeShouldShiftToWFX + "',FriendlyFoundWFX =  '" + FriendlyFoundWFX
                + "',WFX_FeaturesLike =  '" + WFX_FeaturesLike + "',AddFeaturesInGIMS =  '" + AddFeaturesInGIMS + "',Suggestions =  '"
                + Suggestions + "',IP_NO =  '" + IP_NO + "',EditDate=Getdate(),Suggestions_GIMS =  '" + Suggestions_GIMS + "',Problem_GIMS =  '" + Problem_GIMS + "',FeedbackType =  '" + FeedbackType
                + "',Suggestions_PADS =  '" + Suggestions_PADS + "',Problem_PADS =  '" + Problem_PADS + "',Suggestions_VFM =  '" + Suggestions_VFM + "',Problem_VFM =  '" + Problem_VFM + "'";
            str += " where  Email =  '" + Email + "'";

            update = 1;
        }
        else
        {
            str = " insert into ol_tblFeedback_GIMS(Name,Email,DDate,AllRelatedTopicsYN,AllRelatedTopics,MoreSessionYN,MoreSession,WeShouldShiftToWFX,";
            str += "  FriendlyFoundWFX,WFX_FeaturesLike,AddFeaturesInGIMS,Suggestions,IP_NO,Suggestions_GIMS,Problem_GIMS,FeedbackType,Suggestions_PADS,Problem_PADS,Suggestions_VFM,Problem_VFM) ";
            str += "  values('" + Name + "','" + Email + "',getdate(),'" + AllRelatedTopicsYN + "','" + AllRelatedTopics + "','" + MoreSessionYN + "','"
                + MoreSession + "','" + WeShouldShiftToWFX + "','" + FriendlyFoundWFX + "','" + WFX_FeaturesLike + "','" + AddFeaturesInGIMS + "','"
                + Suggestions + "','" + IP_NO + "','" + Suggestions_GIMS + "','" + Problem_GIMS + "','" + FeedbackType
                + "','" + Suggestions_PADS + "','" + Problem_PADS + "','" + Suggestions_VFM + "','" + Problem_VFM + "')";
        }
        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        MailMessage msg = new MailMessage();


        const string fromPassword = "gimsmail";
        string subject = (update == 1 ? "Edit " : "") + (FeedbackType == "2" ? " Feedback" : "Feedback"); // (update == 1 ? "Edit " : "") +
        string body = "<table border=2 cellpadding=3 width=50% style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
        body += "<tr>";
        body += "<td> Email </td> <td> " + Email + "</td>";
        body += "</tr>";
        body += "<tr>";
        body += "<td> Name </td> <td> " + Name + "</td>";
        body += "</tr>";



        string strvalt = string.Empty;
        strvalt = "Select *  from tblGIMSMail_ID where MAILID = '" + Email + "' ";
        ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                   CommandType.Text, strvalt);
        foreach (DataRow dtrow in ds.Tables[0].Rows)
        {
            if (dtrow["GIMS_Flag"].ToString() == "1" || Suggestions_GIMS != "" || Problem_GIMS != "")
            {
                body += "<tr>";
                body += "<td>Suggestions For GIMS </td> <td> " + Suggestions_GIMS + "</td>";
                body += "</tr>";
                body += "<tr>";
                body += "<td>Problem In GIMS</td> <td> " + Problem_GIMS + "</td>";
                body += "</tr>";
            }
            if (dtrow["PADS_Flag"].ToString() == "1")
            {
                body += "<tr>";
                body += "<td>Suggestions For PADS </td> <td> " + Suggestions_PADS + "</td>";
                body += "</tr>";
                body += "<tr>";
                body += "<td>Problem In PADS</td> <td> " + Problem_PADS + "</td>";
                body += "</tr>";
            }

            if (dtrow["VFM_Flag"].ToString() == "1")
            {
                body += "<tr>";
                body += "<td>Suggestions For VFM </td> <td> " + Suggestions_VFM + "</td>";
                body += "</tr>";
                body += "<tr>";
                body += "<td>Problem In VFM</td> <td> " + Problem_VFM + "</td>";
                body += "</tr>";
            }
        }

        body += "</table>";


        var fromAddress = "GimsMail@richagroup.com";
        var smtp = new System.Net.Mail.SmtpClient();
        {
            smtp.Host = "192.168.41.11";
            smtp.Port = 25;
            smtp.EnableSsl = false;
            smtp.DeliveryMethod = System.Net.Mail.SmtpDeliveryMethod.Network;
            smtp.Credentials = new NetworkCredential(fromAddress, fromPassword);
            smtp.Timeout = 20000;
        }

      
        msg = new MailMessage(fromAddress, "ajay@richagroup.com", subject, body);
        MailAddress CC = new MailAddress(Email);
        msg.CC.Add(CC);
        CC = new MailAddress("Poonam@richagroup.com");
        msg.CC.Add(CC);
        MailAddress bcc1 = new MailAddress("dagarwal@richagroup.com");
        msg.Bcc.Add(bcc1);
        msg.IsBodyHtml = true;
        if (Email != "dagarwal@richagroup.com")
            smtp.Send(msg);

        ////msg = new MailMessage(fromAddress, "dagarwal@richagroup.com", subject, body);
        ////msg.IsBodyHtml = true;
        //////if (Email != "dagarwal@richagroup.com")
        ////smtp.Send(msg);

        return ret;
    }


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] GetData(string Email)
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            DataSet ds = new DataSet();
            string strvalt = string.Empty;
            strvalt = " Select * from ol_tblFeedback_GIMS where Email = '" + Email + "' ";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                       CommandType.Text, strvalt);

            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.Name = dtrow["Name"].ToString();
                Common.Email = dtrow["Email"].ToString();
                Common.AllRelatedTopicsYN = dtrow["AllRelatedTopicsYN"].ToString();
                Common.AllRelatedTopics = dtrow["AllRelatedTopics"].ToString();
                Common.MoreSessionYN = dtrow["MoreSessionYN"].ToString();
                Common.MoreSession = dtrow["MoreSession"].ToString();
                Common.WeShouldShiftToWFX = dtrow["WeShouldShiftToWFX"].ToString();
                Common.FriendlyFoundWFX = dtrow["FriendlyFoundWFX"].ToString();
                Common.WFX_FeaturesLike = dtrow["WFX_FeaturesLike"].ToString();
                Common.AddFeaturesInGIMS = dtrow["AddFeaturesInGIMS"].ToString();
                Common.Suggestions = dtrow["Suggestions"].ToString();

                Common.Suggestions_GIMS = dtrow["Suggestions_GIMS"].ToString();
                Common.Problem_GIMS = dtrow["Problem_GIMS"].ToString();
                Common.Suggestions_PADS = dtrow["Suggestions_PADS"].ToString();
                Common.Problem_PADS = dtrow["Problem_PADS"].ToString();
                Common.Suggestions_VFM = dtrow["Suggestions_VFM"].ToString();
                Common.Problem_VFM = dtrow["Problem_VFM"].ToString();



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
                Common.GIMS_Flag = dtrow["GIMS_Flag"].ToString();
                Common.PADS_Flag = dtrow["PADS_Flag"].ToString();
                Common.VFM_Flag = dtrow["VFM_Flag"].ToString();
                Common.Flag_Su = dtrow["Flag_Su"].ToString();
                details.Add(Common);
            }

        }
        return details.ToArray();
    }


    public class CCommon
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string AllRelatedTopicsYN { get; set; }
        public string AllRelatedTopics { get; set; }
        public string MoreSessionYN { get; set; }
        public string MoreSession { get; set; }
        public string WeShouldShiftToWFX { get; set; }
        public string FriendlyFoundWFX { get; set; }
        public string WFX_FeaturesLike { get; set; }
        public string AddFeaturesInGIMS { get; set; }
        public string Suggestions { get; set; }
        public string GIMS_Flag { get; set; }
        public string PADS_Flag { get; set; }
        public string VFM_Flag { get; set; }
        public string Flag_Su { get; set; }

        public string Suggestions_GIMS { get; set; }
        public string Problem_GIMS { get; set; }
        public string Suggestions_PADS { get; set; }
        public string Problem_PADS { get; set; }
        public string Suggestions_VFM { get; set; }
        public string Problem_VFM { get; set; }
    }

}