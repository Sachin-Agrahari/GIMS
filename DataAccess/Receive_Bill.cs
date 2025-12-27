using EntityClass;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;

namespace DataAccess
{
    public class RecvBill
    {
        RichaERPDataContext db = new RichaERPDataContext();
        public List<Dictionary<string, object>> GetExportInvNo()
        {
            DataTable dt = new DataTable();
            string str = " ";
            str = "   Select Distinct SHP.InvNo ";
            str += " From SHP_Detail SHP ";
            str += " Inner Join Production P   On Shp.prod_Ref_ID = P.ID ";
            str += " Where isnull(SHP.InvNo,'') <> '' ";
            str += " And P.Ch_ord_DT >= '2023-04-01' ";
            str += " Union ";
            str += " Select Distinct InvNo ";
            str += " From ShipTab ";
            str += " Where Challan_Dt >= '2023-04-01' ";
            str += " and InvNo<> '' ";
            str += " Order By Shp.InvNo ";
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

        public string GenerateGrnNo(string Compcode, string Date)
        {
            string str = String.Empty;
            string NewGrnNo = String.Empty;
            str = "Select dbo.ol_GenrateBillGrnNo('" + Compcode + "','" + Date + "',338)";
            NewGrnNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

            return NewGrnNo;
        }

        public bool CheckDuplicateInvoiceNo(int VendorID, string GrnNo, DateTime? InvoiceDate, string InvoiceNo)
        {
            string strSQL = String.Empty;
            string NewGrnNo = String.Empty;
            DataTable dt = new DataTable();
            strSQL = "Select Distinct Grn_No, Grn_DT, Invoice_no, Invoice_DT, CompCode " +
                " From Receive_Bill " +
                " Where Vendor = " + VendorID + " " +
                " And Grn_no <> '" + GrnNo + "' " +
                " And   ( " +
                "           Invoice_no = '" + InvoiceNo.Trim() + "' " +
                "           Or dbo.SpecChar(Invoice_no) = dbo.SpecChar('" + InvoiceNo.Trim() + "') " +
                "           Or Replace(Replace(Invoice_no, 'INDL',''),'INLD','') = Replace(Replace('" + InvoiceNo.Trim() + "', 'INDL',''),'INLD','') " +
                "           Or dbo.SpecChar(Replace(Replace(Invoice_no, 'INDL',''),'INLD','')) = dbo.SpecChar(Replace(Replace('" + InvoiceNo.Trim() + "', 'INDL',''),'INLD','')) " +
                "       ) " +
                " And Invoice_DT >= '" + CommonModule.CreateFYFromDate(((DateTime)InvoiceDate).ToString("yyyy-MMM-dd")).ToString("yyyy-MMM-dd") + "' " +
                " And Invoice_DT <= '" + CommonModule.CreateFYToDate(((DateTime)InvoiceDate).ToString("yyyy-MMM-dd")).ToString("yyyy-MMM-dd") + "' " +
                " Order By Grn_no";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strSQL).Tables[0];

            return dt.Rows.Count > 0 ? true : false;
        }

        public bool CheckDuplicateReportNo(int VendorID, string GrnNo, DateTime? ReportDate, string ReportNo)
        {
            string strSQL = String.Empty;
            string NewGrnNo = String.Empty;
            DataTable dt = new DataTable();
            strSQL = "Select Distinct Grn_No, Grn_DT, Exp_Inv_No , Exp_Inv_Date, CompCode " +
                " From Receive_Bill " +
                " Where Vendor = " + VendorID + " " +
                " And Grn_no <> '" + GrnNo + "' " +
                " And   ( " +
                "           Exp_Inv_No  = '" + ReportNo.Trim() + "' " +
                "           Or dbo.SpecChar(Exp_Inv_No ) = dbo.SpecChar('" + ReportNo.Trim() + "') " +
                "           Or Replace(Replace(Exp_Inv_No , 'INDL',''),'INLD','') = Replace(Replace('" + ReportNo.Trim() + "', 'INDL',''),'INLD','') " +
                "           Or dbo.SpecChar(Replace(Replace(Exp_Inv_No , 'INDL',''),'INLD','')) = dbo.SpecChar(Replace(Replace('" + ReportNo.Trim() + "', 'INDL',''),'INLD','')) " +
                "       ) " +
                " And Exp_Inv_Date >= '" + CommonModule.CreateFYFromDate(((DateTime)ReportDate).ToString("yyyy-MMM-dd")).ToString("yyyy-MMM-dd") + "' " +
                " And Exp_Inv_Date <= '" + CommonModule.CreateFYToDate(((DateTime)ReportDate).ToString("yyyy-MMM-dd")).ToString("yyyy-MMM-dd") + "' " +
                " Order By Grn_no";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strSQL).Tables[0];

            return dt.Rows.Count > 0 ? true : false;
        }


        public bool CheckDuplicateAwBNo(string GrnNo, string AWB_no)
        {
            string strSQL = String.Empty;
            string NewGrnNo = String.Empty;
            DataTable dt = new DataTable();
            strSQL = " Select Distinct Grn_No, Grn_DT, AWB_No, AWB_DT, P.N_CompCode  " +
                " From Receive_Bill_AWB G Left Join Premises                    P On g.CompCode = p.ComPCode  " +
                " Where  Grn_no <> '" + GrnNo + "' " +
                           " And   ( " +
                "           AWB_No = '" + AWB_no.Trim() + "' " +
                "           Or dbo.SpecChar(AWB_No) = dbo.SpecChar('" + AWB_no.Trim() + "') " +
                "           Or Replace(Replace(AWB_No, 'INDL',''),'INLD','') = Replace(Replace('" + AWB_no.Trim() + "', 'INDL',''),'INLD','') " +
                "           Or dbo.SpecChar(Replace(Replace(AWB_No, 'INDL',''),'INLD','')) = dbo.SpecChar(Replace(Replace('" + AWB_no.Trim() + "', 'INDL',''),'INLD','')) " +
                "       ) " +
                " Order By Grn_no";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strSQL).Tables[0];

            return dt.Rows.Count > 0 ? true : false;
        }


        public List<Dictionary<string, object>> GetCIGRN_Detail(string ItemType, string CINO_GRN_NO)
        {


            DataTable dt = new DataTable();
            string str = " ";
            if (ItemType == "CI")
            {
                str = "  Select Distinct c.CiNo, C.CiDt, C.Buyer, C.Style, IsNull(po.Key_number,'') As Key_number, C.Qty, C.Amount, C.TotAmount, Bo.Merchant, P.Name As Buyer_Name, St.StyleNo, C.PINO, 1 As CIPI  ";
                str += " From( ";
                str += "                       Select CiNo, CiDt, Buyer, Style, po_no, CompCode, Sum(qty) As Qty, Sum(Amount) As Amount, TotAmount, Max(PINO) As PINO ";
                str += "                       From Commercial_Invoice ";
                str += "                       Group By CiNo, CiDt, Buyer, Style, po_no, CompCode, TotAmount ";
                str += "               ) As C ";
                str += " Left join( ";
                str += "                       Select PO_No, Style, Max(Key_number) As Key_Number, CompCode ";
                str += "                       From PO_Acc ";
                str += "                       Group by PO_No, Style, CompCode ";
                str += "               ) As Po On C.PO_no = po.PO_no And C.Style = po.Style And C.CompCode = po.CompCode ";
                str += " Left Join( ";
                str += "                       Select Eod.Key_Number, Sum(Eod.Quantity) As Qty, Pm.[User] As Merchant ";
                str += "                       From Export_order_Detail Eod ";
                str += "                       Left Join Export_Order Eo  On Eod.Key_number = Eo.key_number And Eod.CompCode = Eo.CompCode ";
                str += "                       Left join Style_Size_Delivery SSD     On Eod.Key_number = SSD.key_number And Eod.Edp_number = SSD.Edp_number And Eod.CompCode = SSD.CompCode ";
                str += "                       Left Join User_Right PM      On EO.ProdMerchandiser = PM.ID ";
                str += "                       where Eod.EDP_NUMBER = Eod.Group_nm ";
                str += "                       And Not Ssd.Status In ('Cancelled')  ";
                str += "                       Group By Eod.Key_Number, Pm.[User] ";
                str += "               ) As Bo On Po.Key_number = Bo.Key_number ";
                str += " Left Join Pty_mt P   On C.Buyer = P.ID ";
                str += " Left Join Style ST  On C.Style = St.ID ";
                str += " Where C.CiNo In('" + CINO_GRN_NO + "')   ";
            }
            if (ItemType == "GRN_ACC")
            {
                str = "     SELECT DISTINCT c.Grn_No AS CiNo, C.Grn_Dt AS CiDt, C.Buyer, C.Style, IsNull(C.Key_number, '') AS Key_number, 0 As Qty, C.Amount, C.TotAmount, Bo.Merchant, P.NAME AS Buyer_Name, St.StyleNo, C.PINO, 2 As CIPi ";
                str += " FROM(SELECT Grn_no, Grn_dt, Buyer, Style, po_no, compcode, Sum(rate * recvd_qty) AS Amount, Key_Number, (";
                str += " SELECT sum(a.rate * a.recvd_qty) AS TotAmt FROM Grn_Acc A WHERE A.Grn_no = Grn_Acc.Grn_no and  A.Buyer = Grn_Acc.Buyer And A.Style = Grn_Acc.Style and A.Key_Number = Grn_Acc.Key_Number GROUP BY A.Grn_no, A.Buyer, A.Style, A.Key_number) AS TotAmount, '' AS PINO";
                str += "   FROM Grn_Acc GROUP BY Grn_No, Grn_Dt, Buyer, Style, Po_no, compcode, Key_Number) AS C";
                str += " LEFT JOIN(SELECT Eod.Key_Number, Sum(Eod.Quantity) AS Qty, Pm.[User] AS Merchant FROM Export_order_Detail Eod";
                str += " LEFT JOIN Export_Order Eo ON Eod.Key_number = Eo.key_number AND Eod.CompCode = Eo.CompCode";
                str += " LEFT JOIN Style_Size_Delivery SSD ON Eod.Key_number = SSD.key_number AND Eod.Edp_number = SSD.Edp_number AND Eod.CompCode = SSD.CompCode";
                str += " LEFT JOIN User_Right PM ON EO.ProdMerchandiser = PM.ID WHERE Eod.EDP_NUMBER = Eod.Group_nm AND NOT Ssd.STATUS IN ('Cancelled') GROUP BY Eod.Key_Number, Pm.[User] ) AS Bo";
                str += " ON C.Key_number = Bo.Key_number";
                str += " LEFT JOIN Pty_mt P ON C.Buyer = P.ID";
                str += " LEFT JOIN Style ST ON C.Style = St.ID";
                str += " Where C.Grn_No In('" + CINO_GRN_NO + "')";
            }

            if (ItemType == "GRN_FAB")
            {
                str = "  SELECT DISTINCT c.Grn_No AS CiNo, C.Grn_Dt AS CiDt, C.Buyer, C.Style, IsNull(C.Key_number, '') AS Key_number, 0 As Qty, C.Amount, C.TotAmount, Bo.Merchant, P.NAME AS Buyer_Name, St.StyleNo, C.PINO, 3 As CIPi ";
                str += " FROM(SELECT Grn_no, Grn_dt, Buyer, Style, po_no, compcode, Sum(rate * recvd_qty) AS Amount, Key_Number, (";
                str += " SELECT sum(a.rate * a.recvd_qty) AS TotAmt FROM Grn_Fab A WHERE A.Grn_no = Grn_Fab.Grn_no and  A.Buyer = Grn_Fab.Buyer And A.Style = Grn_Fab.Style and A.Key_Number = Grn_Fab.Key_Number GROUP BY A.Grn_no, A.Buyer, A.Style, A.Key_number) AS TotAmount, '' AS PINO";
                str += "   FROM Grn_Fab GROUP BY Grn_No, Grn_Dt, Buyer, Style, Po_no, compcode, Key_Number) AS C";
                str += " LEFT JOIN(SELECT Eod.Key_Number, Sum(Eod.Quantity) AS Qty, Pm.[User] AS Merchant FROM Export_order_Detail Eod";
                str += " LEFT JOIN Export_Order Eo ON Eod.Key_number = Eo.key_number AND Eod.CompCode = Eo.CompCode";
                str += " LEFT JOIN Style_Size_Delivery SSD ON Eod.Key_number = SSD.key_number AND Eod.Edp_number = SSD.Edp_number AND Eod.CompCode = SSD.CompCode";
                str += " LEFT JOIN User_Right PM ON EO.ProdMerchandiser = PM.ID WHERE Eod.EDP_NUMBER = Eod.Group_nm AND NOT Ssd.STATUS IN ('Cancelled') GROUP BY Eod.Key_Number, Pm.[User] ) AS Bo";
                str += " ON C.Key_number = Bo.Key_number";
                str += " LEFT JOIN Pty_mt P ON C.Buyer = P.ID";
                str += " LEFT JOIN Style ST ON C.Style = St.ID ";
                str += " Where C.Grn_No In('" + CINO_GRN_NO + "') ";
            }
            if (ItemType != null)
            {
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            }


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

        public int GetBackDateAllowed(string UserName)
        {
            int ret = 0;
            string str = " ";
            str = " Select  isnull(Rec_Bill_Days, 1) from USER_RIGHT where Login = '" + UserName + "'  ";
            ret = CommonModule.ConvertStringToInt(SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString());
            return ret;
        }

        public List<Dictionary<string, object>> GetReceive_BillNo(string CompCode, string UserName)
        {
            DataTable dt = new DataTable();
            var Allowdays = GetBackDateAllowed(UserName);
            string str = " ";
            str += " Select Grn_no from Receive_Bill where CompCode = '" + CompCode + "' and Grn_dt >= DATEADD(d, -" + Allowdays + ", GETDATE()) Group by Grn_no Order by Grn_no desc ";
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

        public List<Dictionary<string, object>> GetReceive_BillDetail(string CompCode, string GrnNo)
        {
            DataTable dt = new DataTable();
            string str = " ";
            str = " Select * from Receive_Bill where Grn_no= '" + GrnNo + "' and CompCode = '" + CompCode + "'  ";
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


        public List<Dictionary<string, object>> GetReceive_BillDetailAWB(string CompCode, string GrnNo)
        {
            DataTable dt = new DataTable();
            string str = " ";
            str = " Select * from Receive_Bill_AWB where Grn_no= '" + GrnNo + "' and CompCode = '" + CompCode + "'  ";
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

        //public void SaveReceive_BillAWB(Receive_Bill_AWB[] _Receive_Bill_AWB)
        //{
        //    string CompCode = string.Empty, GrnNo = string.Empty;
        //    foreach (Receive_Bill_AWB item in _Receive_Bill_AWB)
        //    {
        //        GrnNo = item.Grn_no;
        //        CompCode = item.CompCode;
        //    }
        //    DeleteReceive_BillDetailAWB(CompCode, GrnNo);

        //    foreach (Receive_Bill_AWB item in _Receive_Bill_AWB)
        //    {
        //        db.Receive_Bill_AWBs.InsertOnSubmit(item);
        //        db.SubmitChanges();

        //    }
        //}


        public string SaveReceive_Bill(int mode, string GrnNo, string grnDt, List<Receive_Bill> _Receive_Bill, Receive_Bill_AWB[] _Receive_Bill_AWB, string UserName, string IP, int UserID, int LoginCompanyID, string CompCode)
        {
            string InvoiceNo = "", ReportNo = "";
            int VendorID = 0;
            if (mode == 1)
                GrnNo = GenerateGrnNo(CompCode, grnDt);

            DateTime? InvoiceDate = null, ReportDate = null;
            foreach (Receive_Bill item in _Receive_Bill)
            {
            
                item.Grn_no = GrnNo;
                VendorID = (int)(item.Vendor == null ? 0 : item.Vendor);
                InvoiceNo = item.Invoice_no;
                ReportNo = item.Exp_Inv_no;
                InvoiceDate = item.invoice_dt;
                ReportDate = item.Exp_Inv_Date;

                if (CheckDuplicateInvoiceNo(VendorID, GrnNo, InvoiceDate, InvoiceNo))
                    return "Duplicate Invoice No. ";

                if (CheckDuplicateReportNo(VendorID, GrnNo, ReportDate, ReportNo))
                    return "Duplicate Report No. ";

            }


            foreach (Receive_Bill_AWB item in _Receive_Bill_AWB)
            {
                item.Grn_DT = CommonModule.ConvertStringToDate(grnDt);
                item.Grn_no = GrnNo;
                item.CompCode = CompCode;
                if (CheckDuplicateAwBNo(GrnNo, item.AWB_No))
                    return "Duplicate AWB No.";
            }


            DeleteReceive_BillDetail(CompCode, GrnNo);

            foreach (Receive_Bill item in _Receive_Bill)
            {
                item.Add_UserName = UserName;
                item.DTTM = DateTime.Now;
                item.Web_Flag = 1;
                item.CompName = IP;
                item.Company = LoginCompanyID;
                item.CUserName = UserName;
                item.SUserName = UserName;
                item.CompCode = CompCode;

                item.PassDt = item.Grn_dt;
                item.inv_amt = (float)item.Bill_Amount;
                item.PASS_DTTM = DateTime.Now;
                item.PASS_CUserName = UserName;
                item.PASS_SUserName = UserName;
                item.PASS_CompName = IP;
                item.User_ID = UserID;
                item.Entry_Type = "S";
                item.Forward = 'N';
                item.Export_Sale_Flag = 0;
                item.Dn_Dt = item.Dn_Amt > 0 ? item.Dn_Dt : null;
                //   if (item.ID == null)
                //  {
                db.Receive_Bills.InsertOnSubmit(item);
                db.SubmitChanges();
                //  }
                //else
                //{
                //    db.Entry(_Receive_Bill).State = System.Data.EntityState.Modified;
                //    db.SaveChanges();
                //}
            }

            DeleteReceive_BillDetailAWB(CompCode, GrnNo);

            foreach (Receive_Bill_AWB item in _Receive_Bill_AWB)
            {
                db.Receive_Bill_AWBs.InsertOnSubmit(item);
                db.SubmitChanges();

            }

            return "Record Saved";
        }

        public void DeleteReceive_BillDetail(string CompCode, string GrnNo)
        {

            string str = " ";

            str = " Delete from Receive_Bill where Grn_no= '" + GrnNo + "' and CompCode = '" + CompCode + "'  ";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        }

        public void DeleteReceive_BillDetailAWB(string CompCode, string GrnNo)
        {

            string str = " ";

            str = " Delete from Receive_Bill_AWB where Grn_no= '" + GrnNo + "' and CompCode = '" + CompCode + "'  ";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        }

    }
}
