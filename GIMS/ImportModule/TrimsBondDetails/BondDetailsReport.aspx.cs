using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ImportModule_TrimsBondDetails_BondDetailsReport : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CComman[] BindCINO(string Vendor, string FDate, string TDate)
    {
        DataTable dt = new DataTable();
        List<CComman> details = new List<CComman>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            // string UID = HttpContext.Current.Session["Id"].ToString();
            string CompID = HttpContext.Current.Session["CompanyID"].ToString();

            string CompCode = HttpContext.Current.Session["CookieConnection"].ToString();

            string str = " Select C.CINo ";
            str += " from Commercial_Invoice C ";
            //  str += " 	Left Join PTY_MT PM on C.Vendor = PM.Id ";
            str += " 	Left Join PREMISES PR on PR.CompCode = C.CompCode ";
            str += " where PR.companyid = " + CompID;
            // str += " where C.CompCode = '" + CompCode + "'";
            if (Vendor != "" && Vendor != "0")
            {
                str += " and C.Vendor = " + Vendor;
            }
            if (FDate != "")
            {
                str += " and C.CIDt Between '" + FDate + "' and '" + TDate + "' ";
            }
            str += " Group by C.CINo ";
            str += " Order by C.CINo Desc";
            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CComman _CCOMMAN = new CComman();
                    _CCOMMAN.DataID = dtrow["CINo"].ToString();
                    _CCOMMAN.DataValue = dtrow["CINo"].ToString();

                    details.Add(_CCOMMAN);
                }
            }
        }
        return details.ToArray();
    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CComman[] BindVendor()
    {
        DataTable dt = new DataTable();
        List<CComman> details = new List<CComman>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            // string UID = HttpContext.Current.Session["Id"].ToString();
            string CompID = HttpContext.Current.Session["CompanyID"].ToString();

            string str = " Select PM.Alias,PM.Id ";
            str += " from Commercial_Invoice C ";
            str += " 	Left Join PTY_MT PM on C.Vendor = PM.Id ";
            str += " 	Left Join PREMISES PR on PR.CompCode = C.CompCode ";
            str += " where PR.companyid = " + CompID;
            str += " Group by PM.Alias,PM.Id  ";
            str += " Order by PM.Alias ";
            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CComman _CCOMMAN = new CComman();
                    _CCOMMAN.DataID = dtrow["Id"].ToString();
                    _CCOMMAN.DataValue = dtrow["Alias"].ToString();

                    details.Add(_CCOMMAN);
                }
            }
        }
        return details.ToArray();
    }
    public class CComman
    {
        public string DataID { get; set; }
        public string DataValue { get; set; }
    }

    public class Grddata
    {
        public string CINo { get; set; }
        public string paymentType { get; set; }
        public string CertificateNo { get; set; }
        public string Accessory { get; set; }
        public string Dated { get; set; }
        public string TransporterID { get; set; }
        public string AliasName { get; set; }
        public string VendorCountry { get; set; }
        
    }

    [WebMethod]
    public static string SaveRecord(Grddata[] Grddata,int MasterUpdate)
    {
        int ret = 0;
        string str = "";
        var UserName = HttpContext.Current.Session["LoginName"].ToString();
        string CompID = HttpContext.Current.Session["CompanyID"].ToString();
        string CINo = "";
        foreach (Grddata row in Grddata.ToList())
        {
            str = "  update C Set C.Paymentmode ='" + row.paymentType + "',  C.CertificateNo ='" + row.CertificateNo + "' ,C.DocumentDate='" + row.Dated
                + "',TransporterID='" + row.TransporterID + "',AliasName='" + row.AliasName + "',COO='" + row.VendorCountry + "' from Commercial_Invoice C ";
            str += "    Left join PREMISES PR on C.CompCode = PR.CompCode ";
            str += "    Left Join ImportAccessory            AA On C.Accessory = AA.ID ";
            str += " where C.CINo = '" + row.CINo + "' and  PR.companyid = " + CompID + " and AA.Accessory = '" + row.Accessory + "' ";

            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

            CINo = row.CINo;
        }

        if (CINo != "" && MasterUpdate== 0)
        {
            str = "  Select count(*) ";
            str += " from Commercial_Invoice CI  ";
            str += " 	Left join PREMISES PR on CI.CompCode = PR.CompCode ";
            str += " 	Left Join PTY_MT B on CI.Vendor = B.Id  ";
            str += " where CI.CINo = '" + CINo + "'  and  PR.companyid = " + CompID + " and CI.COO <> B.Country ";
            return SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
        }
        else
        {
            if (MasterUpdate == 1)
            {
                str = "  update B Set B.Country = CI.COO   ";
                str += " from Commercial_Invoice CI  ";
                str += " 	Left join PREMISES PR on CI.CompCode = PR.CompCode ";
                str += " 	Left Join PTY_MT B on CI.Vendor = B.Id  ";
                str += " where CI.CINo = '" + CINo + "'  and  PR.companyid = " + CompID + " and CI.COO <> B.Country ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            }
        }

        return ret.ToString();
    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindReport(string CINO)
    {
        StringBuilder rept = new StringBuilder();

        string CompID = HttpContext.Current.Session["CompanyID"].ToString();
        string CompCode = HttpContext.Current.Session["CookieConnection"].ToString();

        DataSet ds = new DataSet();
        string str = " Sp_Import_BondDetail '" + CINO + "','" + CompCode + "'," + CompID + "";
        ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

        DataTable dt = new DataTable();
        dt = ds.Tables[0];

        rept.Append("<br/><br/> ");

        rept.Append("<table> ");
        rept.Append("<tr> ");
        rept.Append("<td> ");

        if (ds.Tables[2].Rows.Count > 0)
        {
            rept.Append("<table border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='width:520px;font: normal 12px Arial, Helvetica, sans-serif; border-collapse: collapse;'>");
            rept.Append("<tr>");
            rept.Append("<td style='width: 115px;' ><label> Dated </label></td> <td  style='width: 90px;'> <input id='txtDated' type='text' style='width: 80px;' value='" + ds.Tables[2].Rows[0]["DocumentDate"].ToString() + "'  /> </td>  <td  style='text-align: right;' > </td>  ");
            rept.Append("</tr>");
            rept.Append("<tr>");
            rept.Append("<td colspan='2'> <input id='txtCertificateNo' type='text' style='width: 135px;background-color: pink;' PlaceHolder='Certificate No.' value='" + ds.Tables[2].Rows[0]["CertificateNo"].ToString() + "'  /> </td> <td> <div id='dvTransporter' ></div>  ");
            rept.Append(" <input id='hdVendor' type='hidden' style='width: 80px;' value='" + ds.Tables[2].Rows[0]["Vendor"].ToString() + "'  />  ");
            rept.Append(" <input id='hdTrans' type='hidden' style='width: 80px;' value='" + ds.Tables[2].Rows[0]["TransporterID"].ToString() + "'  />   </td>  ");
            rept.Append("</tr>");
            rept.Append("</table>");
        }

        rept.Append("<table id='tblEditReport' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='width:520px;font: normal 12px Arial, Helvetica, sans-serif; border-collapse: collapse;'>");
        rept.Append("<thead> <tr style='font-weight: bold;'>");
        rept.Append("<td  style='width: 50px;'> Sr. No. </td>");
        rept.Append("<td  style='width: 90px;'>  Item Name </td>");
        rept.Append("<td> Item Qty </td>");
        rept.Append("<td> UOM </td>");
        rept.Append("<td>  </td>");
        rept.Append("<td> Alias Name  </td>");
        rept.Append("</tr> </thead> <tbody>  ");
        int cnt = 0;
        foreach (DataRow row in ds.Tables[2].Rows)
        {
            ++cnt;
            rept.Append("<tr>");
            rept.Append("<td> " + cnt + " </td>");
            rept.Append("<td> <label  id='lblAccessory-" + cnt + "'>" + row["Accessory"].ToString() + "</label> </td>");
            rept.Append("<td> " + row["Qty"].ToString() + " </td>");
            rept.Append("<td> " + row["Uom"].ToString() + " </td>");
            rept.Append("<td> <select id='ddlpaymentType-" + cnt + "' ><option></option> ");
            if (row["Paymentmode"].ToString() == "BOND")
                rept.Append(" <option selected='selected' >BOND</option> ");
            else
                rept.Append(" <option>BOND</option> ");

            if (row["Paymentmode"].ToString() == "I.C.")
                rept.Append(" <option selected='selected' >I.C.</option> ");
            else
                rept.Append(" <option>I.C.</option> ");

            if (row["Paymentmode"].ToString() == "DUTY")
                rept.Append(" <option selected='selected' >DUTY</option> ");
            else
                rept.Append(" <option>DUTY</option>");

            if (row["Paymentmode"].ToString() == "DUTY")
                rept.Append(" <option selected='selected' >DUTY FREE</option> ");
            else
                rept.Append(" <option>DUTY FREE</option>");
            rept.Append("</select> </td>");
            rept.Append("<td > <input id='txtAliasName-" + cnt + "' type='text' style='width: 100px;' PlaceHolder='AliasName' value='" + row["AliasName"].ToString() + "'   /> </td> ");
            rept.Append("</tr>");
        }
        rept.Append("</tbody></table>");
        rept.Append("</td> ");

        rept.Append("<td> ");
        rept.Append("<table style='font-weight: bold;' > ");
        foreach (DataRow row in ds.Tables[3].Rows)
        {
            rept.Append("<tr> ");
            rept.Append("<td Colspan='2' style='text-align: center;' > The SCHEDULE ABOVE REFFERED TO: </td>");
            rept.Append("</tr> ");

            rept.Append("<tr> ");
            rept.Append("<td>1. Name & Address of Importer </td> ");
            rept.Append("<td>: " + row["company"].ToString() + " </td> ");
            rept.Append("</tr> ");

            rept.Append("<tr> ");
            rept.Append("<td> </td> ");
            rept.Append("<td>: " + row["ADDRESS1"].ToString() + " </td> ");
            rept.Append("</tr> ");

            rept.Append("<tr> ");
            rept.Append("<td> </td> ");
            rept.Append("<td>: " + row["ADDRESS2"].ToString() + " </td> ");
            rept.Append("</tr> ");

            rept.Append("<tr> ");
            rept.Append("<td>2. IGM No. and Dated</td> ");
            rept.Append("<td>:  </td> ");
            rept.Append("</tr> ");

            rept.Append("<tr> ");
            rept.Append("<td>3. Country Of Origin</td> ");
            rept.Append("<td>: <input id='txtVendorCountry' type='text' style='background-color: pink;' value='" + ds.Tables[2].Rows[0]["Country"].ToString() + "' /> </td> ");
            rept.Append("</tr> ");

            rept.Append("<tr> ");
            rept.Append("<td>4. Supply Invoice No.</td> ");
            rept.Append("<td>: " + ds.Tables[1].Rows[0]["CINo"].ToString() + " DT " + Convert.ToDateTime(ds.Tables[1].Rows[0]["CIDt"].ToString()).ToString("dd-MMM-yyyy") + "  </td> ");
            rept.Append("</tr> ");

            rept.Append("<tr> ");
            rept.Append("<td>5. Descriptions of Goods</td> ");
            rept.Append("<td>:  GARMENT ACCESSORIES (" + row["Descr"].ToString() + ")  </td> ");
            rept.Append("</tr> ");

            rept.Append("<tr> ");
            rept.Append("<td>6. Quantity </td> ");
            rept.Append("<td>:  " + row["Quan"].ToString() + " </td> ");
            rept.Append("</tr> ");

            rept.Append("<tr> ");
            rept.Append("<td>7. MAWB/HAWB No. and Date </td> ");
            rept.Append("<td>:  " + ds.Tables[0].Rows[0]["AWB"].ToString() + " DT." + ds.Tables[0].Rows[0]["AWBDt"].ToString() + "<br/>" + ds.Tables[0].Rows[0]["HAWB"].ToString() + " DT." + ds.Tables[0].Rows[0]["HAWBDt"].ToString() + "</td> ");
            rept.Append("</tr> ");

            rept.Append("<tr> ");
            rept.Append("<td>8. Bill of Entry no. and Date </td> ");
            rept.Append("<td>:  " + ds.Tables[0].Rows[0]["BOE"].ToString() + " DT." + ds.Tables[0].Rows[0]["BOE_DT"].ToString() + "</td> ");
            rept.Append("</tr> ");

            rept.Append("<tr> ");
            rept.Append("<td>9. Accessable Value</td> ");
            rept.Append("<td>:  RS. " + ds.Tables[0].Rows[0]["Ass_Value"].ToString() + "</td> ");
            rept.Append("</tr> ");

            rept.Append("<tr> ");
            rept.Append("<td>10. Total Band Value</td> ");
            rept.Append("<td>:  RS. " + ds.Tables[0].Rows[0]["BOND_Value"].ToString() + "</td> ");
            rept.Append("</tr> ");

        }
        rept.Append("</table> ");

        rept.Append("</td> ");


        rept.Append("</tr> ");

        rept.Append("</table> ");

        rept.Append("<br/><br/> -Split- <table border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='width:1300px;font: normal 12px Arial, Helvetica, sans-serif; border-collapse: collapse;'>");
        int i = 0;
        foreach (DataRow row in dt.Rows)
        {
            if (i == 0)
            {
                // rept.Append("<thead>");
                rept.Append("<tr style='font-weight: bold;'>");
                rept.Append("<td colspan='8' > Import Trims Bond Details (" + "Richa & Co." + ") </td>");
                rept.Append("<td> Date </td>");
                rept.Append("<td> " + DateTime.Now.ToShortDateString() + " </td>");
                rept.Append("</tr>");

                rept.Append("<tr style='font-weight: bold;'>");
                rept.Append("<td colspan='3' > BOND DETAILS </td>");
                rept.Append("<td colspan='2' > Import Invoice Details </td>");
                rept.Append("<td colspan='5' style='text-algin:center;' > BOE Detail </td>");
                rept.Append("</tr>");

                rept.Append("<tr style='font-weight: bold;'>");
                rept.Append("<td colspan='2' style='width: 150px;' > Bond Number </td>");
                rept.Append("<td style='width: 150px;'> Bond Value </td>");
                rept.Append("<td style='width: 150px;' > Inv Number </td>");
                rept.Append("<td style='width: 150px;'> Inv date </td>");
                rept.Append("<td style='width: 150px;'> IGM No </td>");
                rept.Append("<td style='width: 150px;'>  MAWB/HAWB </td>");
                rept.Append("<td style='width: 80px;'> BOE number </td>");
                rept.Append("<td colspan='2' > Assesable value </td>");
                rept.Append("</tr>");

                rept.Append("<tr style='font-weight: bold;'>");
                rept.Append("<td rowspan='4' colspan='2'  > " + row["BOND"].ToString() + " </td>");
                rept.Append("<td rowspan='4'> INR " + row["BOND_Value"].ToString() + " </td>");
                rept.Append("<td rowspan='4'> " + row["CINo"].ToString() + " </td>");
                rept.Append("<td rowspan='4'> " + Convert.ToDateTime(row["CIDt"].ToString()).ToString("dd-MMM-yyyy") + " </td>");
                rept.Append("<td> IGM Date </td>");
                rept.Append("<td> Date </td>");
                rept.Append("<td> BOE Date </td>");
                rept.Append("<td colspan='2' > INR </td>");
                rept.Append("</tr>");

                rept.Append("<tr>");
                rept.Append("<td> " + row["IGM"].ToString() + " </td>");
                rept.Append("<td> " + row["AWB"].ToString() + "/" + row["HAWB"].ToString() + " </td>");
                rept.Append("<td rowspan='2'> " + row["BOE"].ToString() + " </td>");
                rept.Append("<td rowspan='3' colspan='2' > " + row["Ass_Value"].ToString() + " </td>");
                rept.Append("</tr>");

                rept.Append("<tr>");
                rept.Append("<td> " + row["IGM2"].ToString() + " </td>");
                rept.Append("<td> " + row["AWB2"].ToString() + "/" + row["HAWB2"].ToString() + " </td>");
                rept.Append("</tr>");

                rept.Append("<tr>");
                if (row["IGM_DT"].ToString() != "")
                    rept.Append("<td> " + Convert.ToDateTime(row["IGM_DT"].ToString()).ToString("dd-MMM-yyyy") + " </td>");
                else
                    rept.Append("<td> </td>");
                rept.Append("<td> " + row["AWBDt"].ToString() + " </td>");
                rept.Append("<td> " + row["BOE_DT"].ToString() + " </td>");
                rept.Append("</tr>");

                rept.Append("<tr>");
                rept.Append("<td colspan='10' >&nbsp;</td>");
                rept.Append("</tr>");


                rept.Append("<tr style='font-weight: bold;'>");
                rept.Append("<td rowspan='2' style='width: 35px;' > S. No. </td>");
                rept.Append("<td rowspan='2' > Buyer Name </td>");
                rept.Append("<td rowspan='2' colspan='3' > Styles </td>");
                rept.Append("<td  style='text-align:center;' colspan='" + (dt.Columns.Count - 23) + "'> Item Name </td>");
                rept.Append("<td> UOM </td>");
                rept.Append("</tr>");

                rept.Append("<tr>");

                for (int iCnt = 22; iCnt < dt.Columns.Count; iCnt++)
                {
                    rept.Append("<td> " + dt.Columns[iCnt].ColumnName + " </td>");
                }
                rept.Append("</tr>");

            }
            i++;

            rept.Append("<tr>");
            rept.Append("<td  style='text-align:right;'  > " + i + " </td>");
            rept.Append("<td> " + row["BuyerName"].ToString() + " </td>");
            rept.Append("<td colspan='3'> " + row["Styles"].ToString() + " </td>");
            for (int iCnt = 22; iCnt < dt.Columns.Count; iCnt++)
            {
                rept.Append("<td> " + row[iCnt].ToString() + " </td>");
            }
            rept.Append("</tr>");

            rept.Append("<tr>");
            rept.Append("<td  style='text-align:right;'  > &nbsp; </td>");
            rept.Append("<td>   </td>");
            rept.Append("<td colspan='3'>  </td>");
            rept.Append("<td colspan='" + (dt.Columns.Count - 22) + "' >  </td>");
            rept.Append("</tr>");

            rept.Append("<tr>");
            rept.Append("<td  style='text-align:right;'  >  </td>");
            rept.Append("<td> PO Numbers </td>");
            rept.Append("<td colspan='3'> " + row["PONumber"].ToString() + " </td>");
            rept.Append("<td colspan='" + (dt.Columns.Count - 22) + "' >  </td>");

            rept.Append("</tr>");

            rept.Append("<tr>");
            rept.Append("<td  style='text-align:right;'  > &nbsp; </td>");
            rept.Append("<td>   </td>");
            rept.Append("<td colspan='3'>  </td>");
            rept.Append("<td colspan='" + (dt.Columns.Count - 22) + "' >  </td>");
            rept.Append("</tr>");

        }
        rept.Append("</table>");

        rept.Append("<br/><br/><table border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='width:800px;font: normal 12px Arial, Helvetica, sans-serif; border-collapse: collapse;'>");
        rept.Append("<tr style='font-weight: bold;'>");
        rept.Append("<td> Sr. No. </td>");
        rept.Append("<td> Buyer </td>");
        rept.Append("<td> Invoice No </td>");
        rept.Append("<td> Inv Date </td>");
        rept.Append("<td> Item Name </td>");
        rept.Append("<td> Item Qty </td>");
        rept.Append("<td> UOM </td>");
        rept.Append("<td> Unit </td>");
        rept.Append("</tr>");

        cnt = 0;
        foreach (DataRow row in ds.Tables[1].Rows)
        {
            rept.Append("<tr>");
            rept.Append("<td> " + ++cnt + " </td>");
            rept.Append("<td> " + row["alias"].ToString() + " </td>");
            rept.Append("<td> " + row["Cino"].ToString() + " </td>");
            rept.Append("<td> " + row["CiDt"].ToString() + " </td>");
            rept.Append("<td> " + row["Accessory"].ToString() + " </td>");
            rept.Append("<td> " + row["Qty"].ToString() + " </td>");
            rept.Append("<td> " + row["Uom"].ToString() + " </td>");
            rept.Append("<td> " + row["N_CompCode"].ToString() + " </td>");
            rept.Append("</tr>");
        }
        rept.Append("</table>");

        rept.Append("<br/><br/><table border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='width:400px;font: normal 12px Arial, Helvetica, sans-serif; border-collapse: collapse;'>");
        rept.Append("<tr style='font-weight: bold;'>");
        rept.Append("<td> Sr. No. </td>");
        rept.Append("<td> Item Name </td>");
        rept.Append("<td> Item Qty </td>");
        rept.Append("<td> UOM </td>");
        rept.Append("</tr>");
        cnt = 0;
        foreach (DataRow row in ds.Tables[2].Rows)
        {
            rept.Append("<tr>");
            rept.Append("<td> " + ++cnt + " </td>");
            rept.Append("<td> " + row["Accessory"].ToString() + " </td>");
            rept.Append("<td> " + row["Qty"].ToString() + " </td>");
            rept.Append("<td> " + row["Uom"].ToString() + " </td>");
            rept.Append("</tr>");


        }
        rept.Append("</table>");

        return rept.ToString();
    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CComman[] BindTransporter()
    {
        DataTable dt = new DataTable();
        List<CComman> details = new List<CComman>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            // string UID = HttpContext.Current.Session["Id"].ToString();
            string CompID = HttpContext.Current.Session["CompanyID"].ToString();

            string str = "";
            str = "  Select ID,Alias from PTY_MT where id in (Select PTY_MTID from PTY_MT_Type where [TYPE] in ('Transporter')) Order by Name ";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CComman _CCOMMAN = new CComman();
                    _CCOMMAN.DataID = dtrow["Id"].ToString();
                    _CCOMMAN.DataValue = dtrow["Alias"].ToString();

                    details.Add(_CCOMMAN);
                }
            }
        }
        return details.ToArray();
    }


}