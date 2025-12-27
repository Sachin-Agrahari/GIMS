using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MailSender : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void btnSend_Click(object sender, EventArgs e)
    {
        ///string str = " Select CODE,EMPL_NAME,MailID,1 CompanyID from Pads..Employee where Status = 1 and MailID Like '%@richagroup.com%'  and MailID Like '%nehasaluja@richagroup.com%'    ";
        string str = " Select CODE,EMPL_NAME,MailID,2 CompanyID from Pads_richa..Employee where Status = 1 and MailID Like '%@richagroup.com%' and Code <> 'AS0242' Order by Code  ";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow row in dt.Rows)
        {
            MailMessage msg = new MailMessage();

            //var toAddress = "dagarwal@richagroup.com";
            //  var toAddress = "ajay@richagroup.com";

            const string fromPassword = "gimsmail";
            string subject = "Update Your Vaccination Detail ";
            string body = " " + row["EMPL_NAME"].ToString() + "<br/>";
            body += "Update your Vaccination Detail. click below Link.<br/><br/>";
            body += " http://192.168.41.4:236//Dashboard/Vaccination.aspx?Paycode=" + row["CODE"].ToString() + "&CompanyID=" + row["CompanyID"].ToString() + "";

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

            fromAddress = "padsmail@richagroup.com";

            msg = new MailMessage(fromAddress, row["MailID"].ToString(), subject, body);

            //MailAddress CC = new MailAddress(Email);
            //msg.CC.Add(CC);


            MailAddress bcc1 = new MailAddress("dagarwal@richagroup.com");
            msg.Bcc.Add(bcc1);

            msg.IsBodyHtml = true;
           // smtp.Send(msg);

        }

    }
}