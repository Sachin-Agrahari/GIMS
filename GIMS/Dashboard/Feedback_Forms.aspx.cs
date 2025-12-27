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

public partial class Dashboard_Feedback_Forms : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    [WebMethod]
    public static int SaveRecord(string Name, string Email, string Ddate, string AllRelatedTopicsYN, string AllRelatedTopics
            , string MoreSessionYN, string MoreSession, string WeShouldShiftToWFX, string FriendlyFoundWFX, string WFX_FeaturesLike, string AddFeaturesInGIMS, string Suggestions)
    {
        int ret = 0;
        int update = 0;
        string IP_NO = HttpContext.Current.Request.UserHostAddress;

        //try
        //{
        //    CommanClass obj = new CommanClass();
        //    IP_NO = obj.GetComputer_LanIP();
        //}
        //catch { }

        DataSet ds = new DataSet();
        string str = " Select * from ol_tblFeedback_WFX where Email = '" + Email + "' ";
        ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                   CommandType.Text, str);
        if (ds.Tables[0].Rows.Count > 0)
        {
            str = " update ol_tblFeedback_WFX Set ";
            str += " Name =  '" + Name + "',AllRelatedTopicsYN =  '" + AllRelatedTopicsYN + "',AllRelatedTopics =  '" + AllRelatedTopics + "',MoreSessionYN =  '"
                + MoreSessionYN + "',MoreSession =  '" + MoreSession + "',WeShouldShiftToWFX =  '" + WeShouldShiftToWFX + "',FriendlyFoundWFX =  '" + FriendlyFoundWFX
                + "',WFX_FeaturesLike =  '" + WFX_FeaturesLike + "',AddFeaturesInGIMS =  '" + AddFeaturesInGIMS + "',Suggestions =  '" + Suggestions + "',IP_NO =  '" + IP_NO + "',EditDate=Getdate()";
            str += " where  Email =  '" + Email + "'";

            update = 1;
        }
        else
        {
            str = " insert into ol_tblFeedback_WFX(Name,Email,DDate,AllRelatedTopicsYN,AllRelatedTopics,MoreSessionYN,MoreSession,WeShouldShiftToWFX,";
            str += "  FriendlyFoundWFX,WFX_FeaturesLike,AddFeaturesInGIMS,Suggestions,IP_NO) ";
            str += "  values('" + Name + "','" + Email + "',getdate(),'" + AllRelatedTopicsYN.Replace("'", "`") + "','" + AllRelatedTopics.Replace("'", "`") + "','" + MoreSessionYN.Replace("'", "`") + "','"
                + MoreSession.Replace("'", "`") + "','" + WeShouldShiftToWFX.Replace("'", "`") + "','" + FriendlyFoundWFX.Replace("'", "`") + "','" + WFX_FeaturesLike.Replace("'", "`") + "','" + AddFeaturesInGIMS.Replace("'", "`") + "','" + Suggestions.Replace("'", "`") + "','" + IP_NO + "')";
        }
        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        MailMessage msg = new MailMessage();

        //var toAddress = "dagarwal@richagroup.com";
        //  var toAddress = "ajay@richagroup.com";

        const string fromPassword = "gimsmail";
        string subject = (update == 1 ? "Edit " : "") + "WFX Feedback"; // (update == 1 ? "Edit " : "") +
        string body = "<table border=2 cellpadding=3 width=50% style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
        body += "<tr>";
        body += "<td> Email </td> <td> " + Email + "</td>";
        body += "</tr>";
        body += "<tr>";
        body += "<td> Name </td> <td> " + Name + "</td>";
        body += "</tr>";
        body += "<tr>";
        body += "<td> Demo covered all related topics </td> <td> " + AllRelatedTopicsYN + "</td>";
        body += "</tr>";
        body += "<tr>";
        body += "<td> if no what was not covered  </td> <td> " + AllRelatedTopics + "</td>";
        body += "</tr>";

        body += "<tr>";
        body += "<td> Do you want one more session </td> <td> " + MoreSessionYN + "</td>";
        body += "</tr>";
        body += "<tr>";
        body += "<td> which topic you want to see </td> <td> " + MoreSession + "</td>";
        body += "</tr>";

        body += "<tr>";
        body += "<td> How soon you think we should shift to WFX  </td> <td> " + WeShouldShiftToWFX + "</td>";
        body += "</tr>";

        body += "<tr>";
        body += "<td>how friendly you found wfx for you & your team to work on it </td> <td> " + FriendlyFoundWFX + "</td>";
        body += "</tr>";

        body += "<tr>";
        body += "<td>WFX features you liked most </td> <td> " + WFX_FeaturesLike + "</td>";
        body += "</tr>";

        body += "<tr>";
        body += "<td>Additional features required </td> <td> " + AddFeaturesInGIMS + "</td>";
        body += "</tr>";

        body += "<tr>";
        body += "<td>Suggestions </td> <td> " + Suggestions + "</td>";
        body += "</tr>";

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

        fromAddress = "wfx@richagroup.com";
        msg = new MailMessage(fromAddress, "ajay@richagroup.com", subject, body);

        MailAddress CC = new MailAddress(Email);
        msg.CC.Add(CC);

        CC = new MailAddress("rajiv@richagroup.com");
        msg.CC.Add(CC);
        CC = new MailAddress("karanuppal@richagroup.com");
        msg.CC.Add(CC);
        CC = new MailAddress("raghav@richagroup.com");
        msg.CC.Add(CC);
      

        MailAddress bcc1 = new MailAddress("dagarwal@richagroup.com");
        msg.Bcc.Add(bcc1);

        msg.IsBodyHtml = true;

        if (Email != "dagarwal@richagroup.com")
            smtp.Send(msg);



        //msg = new MailMessage(fromAddress, Email, subject, body);
        //bcc1 = new MailAddress("dagarwal@richagroup.com");
        //msg.Bcc.Add(bcc1);
        //msg.IsBodyHtml = true;
        //smtp.Send(msg);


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
            strvalt = " Select * from ol_tblFeedback_WFX where Email = '" + Email + "' ";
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
                details.Add(Common);
            }

        }
        return details.ToArray();
    }

    [WebMethod]
    public static int CheckMail(string Email)
    {
        int ret=0;
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            DataSet ds = new DataSet();
            string strvalt = string.Empty;
            strvalt = "Select * from tblGIMSMail_ID where MAILID = '" + Email + "' ";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                       CommandType.Text, strvalt);

            ret = ds.Tables[0].Rows.Count;

        }
        return ret;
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

    }

}