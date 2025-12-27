using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_UpDation_Company_Issue_Transfer : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        string FromDate = string.Empty;
        string ToDate = string.Empty;
        string GroupBy = string.Empty;
        string Party = string.Empty;
        string Fabric = string.Empty;
        string Quality = string.Empty;
        string Process = string.Empty;
        string CompCode = string.Empty;
        string WithZero = string.Empty;
        string PO_No = string.Empty;
        string SortPONo = string.Empty;
        string Key_Number = string.Empty;
        string Knits_Flag = "N";

        if (Request.QueryString["FromDate"] != null)
        {
            FromDate = Request.QueryString["FromDate"].ToString();
        }
        if (Request.QueryString["ToDate"] != null)
        {
            ToDate = Request.QueryString["ToDate"].ToString();
        }
        if (Request.QueryString["GroupBy"] != null)
        {
            GroupBy = Request.QueryString["GroupBy"].ToString();
        }
        if (Request.QueryString["Party"] != null)
        {
            Party = Request.QueryString["Party"].ToString();
        }
        if (Request.QueryString["Fabric"] != null)
        {
            Fabric = Request.QueryString["Fabric"].ToString();
        }
        if (Request.QueryString["Quality"] != null)
        {
            Quality = Request.QueryString["Quality"].ToString();
        }
        if (Request.QueryString["Process"] != null)
        {
            Process = Request.QueryString["Process"].ToString();
        }
        if (Request.QueryString["CompCode"] != null)
        {
            CompCode = Request.QueryString["CompCode"].ToString();
        }
        if (Request.QueryString["WithZero"] != null)
        {
            WithZero = Request.QueryString["WithZero"].ToString();
        }
        if (Request.QueryString["PO_No"] != null)
        {
            PO_No = Request.QueryString["PO_No"].ToString();
        }
        if (Request.QueryString["SortPONo"] != null)
        {
            SortPONo = Request.QueryString["SortPONo"].ToString();
        }
        if (Request.QueryString["Key_Number"] != null)
        {
            Key_Number = Request.QueryString["Key_Number"].ToString();
        }

        if (Request.QueryString["Knits_Flag"] != null)
        {
            Knits_Flag = Request.QueryString["Knits_Flag"].ToString();
        }
        var ApiPort = ConfigurationManager.AppSettings["ApiPort"].ToString();

        string PartyName = "";
        if (Party != "0")
        {
            string str = "Select Name from PTY_MT where id =" + Party;
            PartyName = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        }

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnloadJs('" + FromDate + "','" + ToDate + "','" + GroupBy.Replace("'", "~") + "','"
            + Party + "','" + Fabric + "','" + Quality + "','" + Process + "','" + CompCode + "','" + WithZero + "','" + PO_No + "','" + SortPONo
            + "','" + Key_Number + "','" + PartyName + "','" + Knits_Flag + "');", true);

    }

    public static string GenerateGrnNo(string Process, string Compcode, string PartyId, string MatType, string Date, string Knits_Flag, string Type)
    {

        string str = String.Empty;
        string NewGrnNo = String.Empty;
        if (Type == "GRN")
        {
            str = "Select dbo.ol_GenrateGRN_NoN('" + Process + "','" + Compcode + "','" + MatType + "','" + Knits_Flag + "','" + Date + "','" + PartyId + "')";
            NewGrnNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
        }
        if (Type == "Issue")
        {
            str = "Select dbo.OL_GenrateIssueChallan('" + Process + "','" + Compcode + "','" + MatType + "','N','','" + Knits_Flag + "'," + PartyId + ")";
            NewGrnNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
        }

        return NewGrnNo;
    }

    #region "SAVE::UPDATE
    [WebMethod]
    public static string SaveData(Fabric_Yarn_Ledger[] QtyClass, string PartyID, string Knits_Flag)
    {
        string ret = "0";
        string ip = "";
        string strHostName = "";
        strHostName = System.Net.Dns.GetHostName();
        IPHostEntry ipEntry = System.Net.Dns.GetHostEntry(strHostName);
        IPAddress[] addr = ipEntry.AddressList;
        ip = addr[1].ToString();
        if (HttpContext.Current.Session["LoginName"].ToString() == "")
        {
            ret = "88";
            return ret;
        }
        var CompCode = HttpContext.Current.Session["CookieConnection"].ToString();

        try
        {
           
            var Grndt = DateTime.Now.ToString("dd-MMM-yyyy");
            var Process = "Grey";
            
            if (Knits_Flag == "Y")
            {
                CompCode = "GG239";             
            }
            else
            {
                CompCode = "RCMAN25";             
            }

            var Grn_No = GenerateGrnNo(Process, CompCode, PartyID, "F", Grndt, Knits_Flag, "GRN");
            var LoginName = HttpContext.Current.Session["LoginName"].ToString();
            string StrQry = "";
            foreach (Fabric_Yarn_Ledger row in QtyClass.ToList())
            {


                StrQry = " insert into  GRN_FAB (Grn_no,Vendor,Challanno,Challandt,geno,Invoice_no,invoice_dt,inv_amt,Po_no,po_dt,Fabric,[Print],Colour,quality, ";
                StrQry += " Recvd_qty,Grn_dt,Order_Type,Buyer,Style,Key_Number,Edp_no,Process,Style_fab_id,width,l_size,rate,uom,remark, ";
                StrQry += " bill_in,status,sname,chno,Import,GENERAL,Company, ";
                StrQry += " factory,USERNM,DTTM,STATUS2,username,compname,ProcessWF,pounit,InvID,accountcopy, ";
                StrQry += " CompCode,Challan_No,SNo,CUOM,Conv,Cqty,SHORTNAME,DProcess,Challan_Qty, ";
                StrQry += " Conv_Qty,BILL_QTY,SALESTAX,OTHERS,Gross_Qty,chtype,KFABRIC, ";
                StrQry += " billable,FREIGHT,Isu_ID,QC_FLAG, ";
                StrQry += " ExtraQtyLock,EXTRA_REASON,FOC_Qty,Entry_dt, ";
                StrQry += " D_Qty,f_qty,Currency,ConvRate,PO_Rate,Knits_Flag,C_Qty,GEdate, ";
                StrQry += " HSN_CODE,SAC_CODE,GST_Per,SGST_VAlue,CGST_VAlue,IGST_VAlue,SGST_Per,CGST_Per,IGST_Per,Discount,Others_NT,Round_Off, ";
                StrQry += " Web_flag,Add_userName,AliasCompany) ";

                StrQry += " SELECT '" + Grn_No + "'," + row.Vendor + ",null,null,'','',null,0,'',null," + row.FabricId + ",0,0," + row.QualityId + ", ";
                StrQry += " " + row.Qty + ",'" + Grndt + "','Ge',246,322,'1111111111',null,'" + Process + "',null,'" + row.Width + "',0," + row.Rate + "," + row.UnitId + ",'', ";
                StrQry += " " + row.Vendor + ",'Returned',0,null,2,'G',7,83,'" + LoginName + "',getdate(),'','" + LoginName + "','" + ip + "',null,0,null,'N', ";
                StrQry += " '" + CompCode + "','',0,0,0,0,0,0,0, ";
                StrQry += " 0,null,null,null," + row.Qty + ",0,0,'Y' ";
                StrQry += " ,null,null,null,null,null,null,Getdate(), ";
                StrQry += " null,null,null,null,null,'" + Knits_Flag + "',null,null, ";
                StrQry += " null,null,null,null,null,null,null,null,null,null,null,null, ";
                StrQry += " 1,'" + LoginName + "',31 ";

                //string Avg = "Sp_Cutting_Mean_Avg '" + row.ChallanNo + "','FOR_AVG'";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrQry);
            }

            var Challan = GenerateGrnNo(Process, CompCode, PartyID, "F", Grndt, "N", "Issue");

            StrQry = " insert into issueF(Po_No,Vendor,Buyer,Style,Key_number,Fabric,[Print],Colour,Quality";
            StrQry += "	,Total_qty,Qty_issue,Qty_recvd,Po_id,Challanno,ChallanDt,Width";
            StrQry += "	,L_size,UOM,Process,Sname,rate,Style_Fab_Id,Pcqy,otype";
            StrQry += "	,Supp_no,Order_type,import,General,Status,company,factory,USERNM,DTTM,LSize,username,compname";
            StrQry += "	,Grn_no,CompCode,Extra,SNo,App_Qty";
            StrQry += "	,SHORTNAME,Conv_Qty,Merchant,chtype,KFABRIC,Entry_dt";
            StrQry += "	,Web_Flag,Knits_Flag";
            StrQry += "	,Grn_ID	,SGST_VAlue,CGST_VAlue,IGST_VAlue,SGST_Per,CGST_Per,IGST_Per,GST_BillNo)";

            StrQry += "select '',Vendor,Buyer,Style,Key_Number,Fabric,[Print],Colour,QUALITY,Recvd_qty,Recvd_qty,Recvd_qty,0,'" + Challan + "','" + Grndt + "',width,l_size,UOM,Process,";
            StrQry += "	0,rate,0,0,'Ge',0,'Ge',Import,'','Fresh',7,83,'" + LoginName + "',GETDATE(),100,'" + LoginName + "','" + ip + "',Grn_No,CompCode,'N',0,0,";
            StrQry += "	0,0,0,0,0,GETDATE(),1,'" + Knits_Flag + "',id,0,0,0,0,0,0,'N/A'";
            StrQry += "from GRN_FAB where  Grn_no = '" + Grn_No + "'";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrQry);

            ret = "\nGRN# " + Grn_No + "\n Challan# " + Challan;
        }
        catch
        {
            ret = "0";
        }

        return ret;

    }

    #endregion


    public class Fabric_Yarn_Ledger
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string GroupBy { get; set; }
        public string Party { get; set; }
        public string Fabric { get; set; }
        public string Quality { get; set; }
        public string Process { get; set; }
        public string CompCode { get; set; }
        public string Type { get; set; }
        public string WithZero { get; set; }
        public string ItemType { get; set; }
        public string Status { get; set; }
        public string PO_No { get; set; }
        public string SortPONo { get; set; }
        public string WithoutLiability { get; set; }
        public string Key_Number { get; set; }
        public string Liability { get; set; }
        public string Width { get; set; }

        public int Vendor { get; set; }
        public int FabricId { get; set; }
        public int QualityId { get; set; }
        public int UnitId { get; set; }
        public float Qty { get; set; }
        public float Rate { get; set; }

    }


    [WebMethod]
    public static List<Dictionary<string, object>> BindReportGrid(string modal, string Knits_Flag)
    //string FromDate, string ToDate, string GroupBy, string Party, string Fabric
    //, string Quality, string Process, string CompCode, string WithZero, string PO_No, string SortPONo, string Key_Number)
    {
        // string modal = "";
        System.Web.Script.Serialization.JavaScriptSerializer js = new System.Web.Script.Serialization.JavaScriptSerializer();
        var result = js.Deserialize<List<Fabric_Yarn_Ledger>>(modal);
        DataTable dt = new DataTable();
        string str = "";

        if (Knits_Flag != "Y")
        {
            str = "ol_SPBindFabricLedger  0,'" + result[0].FromDate + "','" + result[0].ToDate + "','" + result[0].GroupBy.Replace("*", "+").Replace("~", "'") + "'";
            str += "  ,'" + result[0].Party + "','" + result[0].Fabric + "','" + result[0].Quality + "'";
            str += "  ,'" + result[0].Process + "','" + result[0].CompCode + "','" + result[0].WithZero + "'";
            str += "  ,'" + result[0].PO_No + "','" + result[0].SortPONo + "','" + result[0].Key_Number + "'";
        }

        if (Knits_Flag.ToString() == "Y")
        {
            str = "ol_SPBindYarnLedger 0,'" + result[0].FromDate + "','" + result[0].ToDate + "','" + result[0].GroupBy.Replace("*", "+").Replace("~", "'") + "'";
            str += "  ,'" + result[0].Party + "','" + result[0].Fabric + "','" + result[0].Quality + "'";
            str += "  ,'" + result[0].Process + "','" + result[0].CompCode + "','" + result[0].WithZero + "'";
            str += "  ,'" + result[0].PO_No + "','" + result[0].SortPONo + "','" + result[0].Key_Number + "'";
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



}