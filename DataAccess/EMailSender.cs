using EntityClass;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;

namespace DataAccess
{
    public class EMailSender
    {
        public  void SendMail(string id)
        {
            string str = "Select CONVERT(varchar,DDate,106)  DDate,Style,Problem,EnteredBy,isnull(URL_1,'') URL_1,isnull(URL_2,'') URL_2,isnull(URL_3,'') URL_3 from Ol_Defect_and_Solution_Main where id =   " + id;
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
           
            foreach (DataRow row in dt.Rows)
            {

                MailMessage msg = new MailMessage();
                var fromAddress = "";// "gimsmail@richagroup.com";
                fromAddress = ConfigurationManager.AppSettings["erpsupportMail"].ToString();

                //  var toAddress = ToMail;// "developer@richagroup.com";

                var toAddress = "pnagar@richagroup.com,dagarwal@richagroup.com";
                string fromPassword = ConfigurationManager.AppSettings["erpsupportMailPassword"].ToString();// "gimsmail";
                                                                                                      //fromPassword = ConfigurationManager.AppSettings["GIMSMailPassword"].ToString();
                string subject = " Call logged on portal by " + row["EnteredBy"].ToString();
                string body = " <b>Date :</b> " + row["DDate"].ToString() + "<br/><br/>";
              
                body += " <b>Problem :</b> <p>" + row["Problem"].ToString() + "</p><br/><br/>";
                if (row["URL_1"].ToString() != "")
                    body += " <img src='http://192.168.41.4:89/GIMS_DOCUMENTS/DefectSolutionGIMS/" + row["URL_1"].ToString() + "' >";
                if (row["URL_2"].ToString() != "")
                    body += " <img src='http://192.168.41.4:89/GIMS_DOCUMENTS/DefectSolutionGIMS/" + row["URL_2"].ToString() + "' >";
                if (row["URL_3"].ToString() != "")
                    body += " <img src='http://192.168.41.4:89/GIMS_DOCUMENTS/DefectSolutionGIMS/" + row["URL_3"].ToString() + "' >";
                var smtp = new System.Net.Mail.SmtpClient();
                {
                    smtp.Host = "192.168.41.11";
                    smtp.Port = 25;
                    smtp.EnableSsl = false;
                    smtp.DeliveryMethod = System.Net.Mail.SmtpDeliveryMethod.Network;
                    smtp.Credentials = new NetworkCredential(fromAddress, fromPassword);
                    smtp.Timeout = 20000;
                }

                msg = new MailMessage(fromAddress, toAddress, subject, body);

                MailAddress cc1 = new MailAddress("ajay@richagroup.com");
                msg.CC.Add(cc1);
                // MailAddress bcc2 = new MailAddress("pnagar@richagroup.com");
                //   msg.Bcc.Add(bcc1);
                //   msg.Bcc.Add(bcc2);

                msg.IsBodyHtml = true;
                smtp.Send(msg);

            }

        }
    }

}