using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public class Requisition_Data
    {

        public List<Dictionary<string, object>> GetRequisitionDataResuable(string UserName, string MatType)
        {
            DataTable dt = new DataTable();
            string str = " ";
            if (MatType == "A")
            {
                str = " Select ra.Req_no,ra.Req_date,PM.Alias Buyer,S.STYLENO,ra.Key_Number ";
                str += " 	,Merch.[Login] Merchant,PDMerch.[Login] PDMerchant ";
                str += " 	,A.ACCESSORY + ' ' + T.[TYPE] + ' ' + isnull(SZ.SIZEs, '') + ' ' + isnull(C.[NAME], '') Material";
                str += " 	,sum(ra.Ordered_Qty) Quantity,U.UNITS ";
                str += " 	,ra.Accessory AccessoryID, ra.[TYPE] AccTypeID,ra.Size SizeID, ra.Colour ColourID, EO.MERCHANDISER MerchantID, EO.prodMerchandiser ProdMerchantID, ra.Import,ra.UOM ";
                str += " from req_acc ra ";
                str += "    Left Join PTY_MT PM on PM.id = ra.Buyer ";
                str += "    Left Join Style S on S.id = ra.Style ";
                str += "    Left Join ACCESSORY A on A.id = ra.Accessory ";
                str += "    Left Join [TYPE] T on T.id = ra.[Type] ";
                str += "    Left Join SIZE1 SZ on SZ.id = ra.Size ";
                str += "    Left Join COLOUR C on C.id = ra.Colour ";
                str += "    Left Join EXPORT_ORDER EO on EO.KEY_NUMBER = ra.Key_Number ";
                str += "    Left Join User_right Merch on Merch.id = EO.MERCHANDISER ";
                str += "    Left Join User_right PDMerch on PDMerch.id = EO.prodMerchandiser ";
                str += "    left Join UNIT U on U.id = ra.UOM ";
                str += " where ra.Req_date >= '2024-05-11' and ra.Order_Type = 'BO' and A.ID = 46 ";
                str += " Group by  ra.Req_no, ra.Req_date, PM.Alias , S.STYLENO, ra.Key_Number ";
                str += "    , Merch.[Login] , PDMerch.[Login], U.UNITS ";
                str += "    , A.ACCESSORY, T.[TYPE], SZ.SIZEs, C.[NAME], ra.Accessory, ra.[TYPE], ra.Size, ra.Colour, EO.MERCHANDISER, EO.prodMerchandiser, ra.Import,ra.UOM  ";
                str += " Order by ra.Req_date, PM.Alias, ra.Req_no ";
            }

            if (MatType == "F")
            {
                str = " Select ra.Req_no,ra.Req_date,PM.Alias Buyer,S.STYLENO,ra.Key_Number ";
                str += " 	,Merch.[Login] Merchant,PDMerch.[Login] PDMerchant ";
                str += " 	,'' Material";
                str += " 	,sum(ra.Ordered_Qty) Quantity  ";
                str += " 	,ra.CompCode";
                str += " from req_fab ra ";
                str += "    Left Join PTY_MT PM on PM.id = ra.Buyer ";
                str += "    Left Join Style S on S.id = ra.Style ";
                str += "    Left Join Fabric f on f.id = ra.Fabric ";
                str += "    Left Join [Print] P on P.id = ra.[Print] ";
                str += "    Left Join COLOUR C on C.id = ra.Colour ";
                str += "    Left Join Quality Q on Q.id = ra.Quality ";
                str += "    Left Join EXPORT_ORDER EO on EO.KEY_NUMBER = ra.Key_Number ";
                str += "    Left Join User_right Merch on Merch.id = EO.MERCHANDISER ";
                str += "    Left Join User_right PDMerch on PDMerch.id = EO.prodMerchandiser ";
                str += "    left Join UNIT U on U.id = ra.UOM ";
                str += " where  isnull(ra.Reusable_Mail,'') ='N' and ra.Order_Type = 'BO' ";
                str += " Group by  ra.Req_no, ra.Req_date, PM.Alias , S.STYLENO, ra.Key_Number ";
                str += "    , Merch.[Login] , PDMerch.[Login] ";
                //,f.Fabric , P.[Print] , C.Name ,Q.[Quality] ";
                str += "    , ra.CompCode  ";
                str += " Order by ra.Req_date, PM.Alias, ra.Req_no ";
            }


            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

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

        public List<Dictionary<string, object>> GetRequisitionStock_Resuable(string Req_No, string CompCode)
        {
            DataTable dt = new DataTable();
            string str = " Ol_SPGetRequisitionStock_Resuable  '" + Req_No + "','" + CompCode + "' ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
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

        public List<Dictionary<string, object>> GetDataResuable(string MatType, int purchaseType, int FabAccId, int? PrintTypeId, int? ColourId, int? QualitySizeId, string Process, int UOMID)
        {
            DataTable dt = new DataTable();
            string str = " OL_SPBindMaterialStock '4','GG239','1019','" + MatType + "','" + purchaseType + "','" + FabAccId + "' ,'" + PrintTypeId + "','" + ColourId + "', '" + QualitySizeId + "', '" + Process + "', '" + UOMID + "'  ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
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

        public string CreateStockMail(string CompCode, string ReqNo, string MatData, string UserName)
        {
            string PreHead = string.Empty, ComHead = string.Empty;

            string MvQry = " Select  PR.PREMISES,  C.COMPANY from PREMISES PR left Join company C on PR.companyid = C.id where PR.compcode = '" + CompCode + "'";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, MvQry).Tables[0];
            foreach (DataRow row in dt.Rows)
            {
                PreHead = row["PREMISES"].ToString();
                ComHead = row["COMPANY"].ToString();
            }


            MvQry = "Ol_SPGetRequisitionStockMail_New '" + ReqNo + "','" + CompCode + "','" + PreHead + "','" + ComHead + "','" + MatData + "'";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, MvQry).Tables[0];
            string MsgSubject = "Reusable Fabric available in store against Requisition No." + ReqNo + " (" + PreHead + ")";

            string body = dt.Rows[0][0].ToString();
            MvQry = " update Req_Fab Set Reusable_Mail='Y',Reusable_Mail_DTTM=GetDate(),Reusable_Mail_User='" + UserName + "' where Req_no ='" + ReqNo + "' and CompCode ='" + CompCode + "' ";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, MvQry);

            if (body.Trim() != "")
            {
               

                MailMessage msg = new MailMessage();

                var fromAddress = ConfigurationManager.AppSettings["fabricapprovalMail"].ToString(); //"fabricapproval@richagroup.com";
                var toAddress = "";
                string fromPassword = ConfigurationManager.AppSettings["fabricapprovalPassword"].ToString(); //"gimsmail";
                string subject = MsgSubject;

                toAddress = dt.Rows[0][1].ToString(); //"dillip@richagroup.com;raman@richagroup.com";

                toAddress = string.Join(",", toAddress.Split(';').Distinct().ToArray()).TrimStart(',').TrimEnd(',');

              //  toAddress = "dagarwal@richagroup.com";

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

                var toCC = string.Join(",", dt.Rows[0][2].ToString().Split(';').Distinct().ToArray()).TrimStart(',').TrimEnd(',');
             //   toCC = "dagarwal@richagroup.com";

                if (toCC != "")
                {
                    MailAddress cc = new MailAddress(toCC);
                    msg.CC.Add(cc);
                }
                MailAddress cc2 = new MailAddress("ajay@richagroup.com");
                MailAddress cc3 = new MailAddress("jitender.kumar@richagroup.com");
                MailAddress cc4 = new MailAddress("kumar.anil@richagroup.com");
                MailAddress cc5 = new MailAddress("raman@richagroup.com");

                msg.CC.Add(cc2);
                msg.CC.Add(cc3);
                msg.CC.Add(cc4);
                msg.CC.Add(cc5);

                //MailAddress bcc1 = new MailAddress("ajay@richagroup.com");
                MailAddress bcc2 = new MailAddress("pnagar@richagroup.com");
                MailAddress bcc3 = new MailAddress("dagarwal@richagroup.com");
                //  msg.Bcc.Add(bcc1);
                msg.Bcc.Add(bcc2);
                msg.Bcc.Add(bcc3);


                msg.IsBodyHtml = true;
                smtp.Send(msg);

            }

            return "";
        }


    }
}
