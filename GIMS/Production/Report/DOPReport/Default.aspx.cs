
using DataAccess;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Production_Report_DOPReport_Default : System.Web.UI.Page
{
    void Page_PreInit(Object sender, EventArgs e)
    {
        if (Request.QueryString["ChangeMasterPage"] != null)
        {
            if (Request.QueryString["ChangeMasterPage"].ToString() == "true")
                this.MasterPageFile = "~/Dashboard/MasterPage_Blank.master";
        }
    }

    // static string Dept = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        string Dept = "";
        if (Request.QueryString["Dept"] != null)
            Dept = Request.QueryString["Dept"].ToString();
        else
            Dept = "SEWING";

        string Compcode = "";
        if (Request.QueryString["Compcode"] != null)
            Compcode = Request.QueryString["Compcode"].ToString();

        string Proddt = "";
        if (Request.QueryString["Proddt"] != null)
            Proddt = Request.QueryString["Proddt"].ToString();

        string ReportType = "";
        if (Request.QueryString["ReportType"] != null)
            ReportType = Request.QueryString["ReportType"].ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnloadQueryString('" + Dept.ToUpper() + "','" + Proddt.ToUpper() + "','" + Compcode.ToUpper() + "','" + ReportType + "');", true);

    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommanClass[] BindPremises(string Dept)
    {
        string str = "";
        DataTable dtPremises = new DataTable();
        List<CommanClass> details = new List<CommanClass>();

        str = " Select Compcode,N_Compcode from PREMISES where CompCode  in ( ";
        str += " Select Premises	From [LINKER]..IE_Cst_Summary Where  PlanDate >='01-Jan-2019' and Department = '" + Dept + "' Group by  Premises) Order by N_Compcode ";
        dtPremises = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dtPremises.Rows)
        {
            CommanClass user = new CommanClass();
            user.DataID = dtrow["Compcode"].ToString();
            user.DataName = dtrow["N_Compcode"].ToString();
            details.Add(user);
        }
        return details.ToArray();

    }

    #region Bind Line
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommanClass[] BindLine(string Compcode, string Dept)
    {
        string str = "";
        DataTable dtPremises = new DataTable();
        List<CommanClass> details = new List<CommanClass>();

        str = "Select id LineID,[lineNo] from [lineNo] where Process ='" + Dept + "' and isnull(LineClose,0) =0 and compcode ='" + Compcode + "'";
        dtPremises = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dtPremises.Rows)
        {
            CommanClass user = new CommanClass();
            user.DataID = dtrow["LineID"].ToString();
            user.DataName = dtrow["lineNo"].ToString();
            details.Add(user);
        }
        return details.ToArray();
    }
    public class CommanClass
    {
        public string DataID { get; set; }
        public string DataName { get; set; }
        public string StyleNo { get; set; }
        public string LineNo { get; set; }
        public string PlanDate { get; set; }
        public float Target { get; set; }
        public float Eff { get; set; }
    }
    #endregion

    public static float ConvertToFloat(string val)
    {
        if (val == "")
            return Convert.ToSingle(0);
        else
            return Convert.ToSingle(val);
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommanClass[] BindGraph(string ReportType, string Premises, string txtFdate, string txtTdate, string LineNo, string Dept)
    {
        DataTable dtPremises = new DataTable();
        List<CommanClass> details = new List<CommanClass>();
        string str = "";
        if (Dept.ToUpper() == "FINISHING")
            str = "Sp_StyleIEPlan_Data_Other '" + ReportType + "','" + Premises + "','" + txtFdate + "','" + txtTdate + "','" + LineNo.ToString() + "'";
        else
            str = "Sp_StyleIEPlan_Data_New '" + ReportType + "','" + Premises + "','" + txtFdate + "','" + txtTdate + "','" + LineNo.ToString() + "'";

        if (ReportType == "4" || ReportType == "5")
        {
            dtPremises = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[2];
            foreach (DataRow dtrow in dtPremises.Rows)
            {
                CommanClass user = new CommanClass();
                user.StyleNo = dtrow["StyleNo"].ToString();
                user.Target = ConvertToFloat(dtrow["Target_Eff_Style"].ToString());
                user.Eff = ConvertToFloat(dtrow["Efficiency_Style"].ToString());
                details.Add(user);
            }
        }
        else if (ReportType == "2")
        {
            dtPremises = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            foreach (DataRow dtrow in dtPremises.Rows)
            {
                CommanClass user = new CommanClass();
                user.PlanDate = dtrow["Plandate"].ToString();
                user.Target = ConvertToFloat(dtrow["Target_Eff_@193_Shift"].ToString());
                user.Eff = ConvertToFloat(dtrow["Efficiency_Shift"].ToString());
                details.Add(user);
            }
        }
        else
        {
            dtPremises = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[2];
            foreach (DataRow dtrow in dtPremises.Rows)
            {
                CommanClass user = new CommanClass();

                user.LineNo = dtrow["Line_no"].ToString();
                user.Target = ConvertToFloat(dtrow["Target_Eff_@193_Shift"].ToString());
                user.Eff = ConvertToFloat(dtrow["Efficiency_Shift"].ToString());

                details.Add(user);
            }
        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindReport(string ReportType, string Premises, string txtFdate, string txtTdate, string LineNo, string Dept, string shift, string Type)
    {
        string FDate = txtFdate, TDate = txtTdate;

        if (ReportType == "1")
            TDate = txtFdate;

        string str = "";
        if (Dept.ToUpper() == "FINISHING")
            str = "Sp_StyleIEPlan_Data_Other '" + ReportType + "','" + Premises + "','" + txtFdate + "','" + txtTdate + "','" + LineNo.ToString() + "'";
        else
            str = "[Sp_StyleIEPlan_Data_Desc] '" + ReportType + "','" + Premises + "','" + txtFdate + "','" + txtTdate + "','" + LineNo.ToString() + "'";
        //  str = "Sp_StyleIEPlan_Data_New_new '" + ReportType + "','" + Premises + "','" + txtFdate + "','" + txtTdate + "','" + LineNo.ToString() + "'";
        if (ReportType == "8")
        {
            if (Type.ToUpper().ToString() == "ROVING" || Type.ToUpper().ToString() == "FINISHING QC" || Type.ToUpper().ToString() == "FINISHING QA")
                str = "Sp_Stitch_RoamingData '" + Premises + "','" + txtFdate + "','" + LineNo.ToString() + "','" + Type.ToUpper().ToString() + "'";
            else
                str = "Sp_Daily_DHU_Summary '" + Premises + "','" + txtFdate + "','" + LineNo.ToString() + "','" + Type.ToUpper().ToString() + "'";
        }
        DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        DataView Dv = ds.Tables[0].DefaultView;

        if (shift != "")
        {
            Dv.RowFilter = " IEShift = '" + shift + "' ";
        }

        if (ReportType == "1")
            str = DOPReportNew(Dv.ToTable(), FDate, TDate, Dept);
        else if (ReportType == "3")
            str = DOPReportEff(ds, FDate, TDate);
        else if (ReportType == "4" || ReportType == "5")
            str = DOPReportDateStyleSummary(ds, FDate, TDate);
        else if (ReportType == "7")
            str = TimeLossReport(ds, FDate, TDate);
        else if (ReportType == "8")
        {
            if (Type.ToUpper().ToString() == "FINISHING QC" || Type.ToUpper().ToString() == "FINISHING QA")
                str = InspectionFinishingReport(ds, FDate, TDate, Type);
            else if (Type.ToUpper().ToString() == "ROVING")
                str = InspectionRoamingReport(ds, FDate, TDate);
            else
                str = InspectionReport(ds, FDate, TDate, Type);
        }
        else if (ReportType == "6")
            str = DailyUnitwiseEfficiencyReport(ds, FDate, TDate);
        else
            str = DOPReportDateSummary(ds, FDate, TDate);

        return str;
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string TimeLossReport(DataSet ds, string FDate, string TDate)
    {
        DataTable dt = ds.Tables[0];

        StringBuilder StrRep = new StringBuilder();
        StrRep.Append("<table id='Tblmain' border='1' cellspacing='0' class='cell-border tblGD' cellpadding='3' bordercolor='#7e7e7e' style='font-size:12px;border-collapse: collapse;width:1000px;' >");
        StrRep.Append("<thead>");

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
        StrRep.Append("<th style='text-align:left;' >Style</th>");
        StrRep.Append("<th style='text-align:left;' >Remark</th>");
        StrRep.Append("<th style='text-align:right;' > Plan Qty.</th>");
        StrRep.Append("<th style='text-align:right;' > Prod. Qty.</th>");
        StrRep.Append("<th style='text-align:right;' > Time Loss </th>");
        StrRep.Append("<th style='text-align:right;' > Revenue Loss </th>");
        StrRep.Append("</tr>");
        StrRep.Append("</thead>");
        StrRep.Append("<tbody>");

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            StrRep.Append("<tr>");
            StrRep.Append("<td style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["StyleNo"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["Remark"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["PlanQty"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["ProdQty"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["TimeLoss"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["RevenueLoss"].ToString() + "</td>");
            StrRep.Append("</tr>");

        }
        StrRep.Append("</tbody>");
        StrRep.Append("</table> <br/> <br/> ");


        StrRep.Append("<table id='TblmainSummary' border='1' cellspacing='0' class='cell-border tblGD' cellpadding='3' bordercolor='#7e7e7e' style='font-size:12px;border-collapse: collapse;width:1000px;' >");
        StrRep.Append("<thead>");
        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
        StrRep.Append("<th style='text-align:left;' >Remark</th>");
        StrRep.Append("<th style='text-align:right;' > Plan Qty.</th>");
        StrRep.Append("<th style='text-align:right;' > Prod. Qty.</th>");
        StrRep.Append("<th style='text-align:right;' > Time Loss </th>");
        StrRep.Append("<th style='text-align:right;' > Revenue Loss </th>");
        StrRep.Append("</tr>");
        StrRep.Append("</thead>");
        StrRep.Append("<tbody>");

        foreach (DataRow row in ds.Tables[1].Rows)
        {
            StrRep.Append("<tr>");
            StrRep.Append("<td style='text-align:left;border-top: 1px;'>" + row["Remark"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + row["PlanQty"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + row["ProdQty"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + row["TimeLoss"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + row["RevenueLoss"].ToString() + "</td>");
            StrRep.Append("</tr>");

        }
        StrRep.Append("</tbody>");
        StrRep.Append("</table>");

        return StrRep.ToString();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string InspectionFinishingReport(DataSet ds, string FDate, string TDate, string Type)
    {
        DataTable dt = ds.Tables[0];

        StringBuilder StrRep = new StringBuilder();
        StrRep.Append("<table id='Tblmain' border='1' cellspacing='3' class='cell-border tblGD' cellpadding='3' bordercolor='#7e7e7e' style='font-size:12px;border-collapse: collapse;width:1200px;' >");

        StrRep.Append("<tbody>");
        var GN = 0;
        var OP_Group = 0;
        float TotalPass = 0;
        float TotalAudit = 0;
        float TotalDefectPCS = 0;

        StrRep.Append("<tr>");
        StrRep.Append("<td style='text-align:center;border-top: 1px;font-weight: bold;padding: 5px;font-size:14px;' colspan=9 >   LINE AUDIT REPORT  <span style='float:right' >("+ Type + ")</span> </td>");
        StrRep.Append("</tr>");

        foreach (DataRow row in dt.Rows)
        {
            if (CommonModule.ConvertStringToInt(row["RowID"].ToString()) == 1)
            {
                if (TotalPass > 0)
                {
                    StrRep.Append("<tr>");
                    StrRep.Append("<td colspan=9 >");

                    StrRep.Append("<table id='Tblmain' border='1' cellspacing='3' class='cell-border tblGD' cellpadding='3' bordercolor='#7e7e7e' style='font-size:12px;border-collapse: collapse;width:500px;float:right' >");
                    StrRep.Append("<tr>");
                    StrRep.Append("<td style='text-align:left;border-top: 1px;font-weight: bold;'  > TOTAL PASS PCS  </td>");
                    StrRep.Append("<td style='text-align:left;border-top: 1px;font-weight: bold;'  > TOTAL AUDIT PCS  </td>");
                    StrRep.Append("<td style='text-align:left;border-top: 1px;font-weight: bold;'  > TOTAL DEFECTS PCS  </td>");
                    StrRep.Append("<td style='text-align:left;border-top: 1px;font-weight: bold;'  > DEFECTS %  </td>");
                    StrRep.Append("</tr>");
                    StrRep.Append("<tr>");
                    StrRep.Append("<td style='text-align:left;border-top: 1px;font-weight: bold;'  > " + TotalPass  + "  </td>");
                    StrRep.Append("<td style='text-align:left;border-top: 1px;font-weight: bold;'  > " + TotalAudit + "   </td>");
                    StrRep.Append("<td style='text-align:left;border-top: 1px;font-weight: bold;'  > " + TotalDefectPCS + "   </td>");
                    StrRep.Append("<td style='text-align:left;border-top: 1px;font-weight: bold;'  > " + (TotalDefectPCS > 0 ? (TotalDefectPCS*100/ TotalAudit).ToString("####.##") : "") + "%  </td>");
                    StrRep.Append("</tr>");
                    StrRep.Append("</table>");

                    StrRep.Append("</td>");
                    StrRep.Append("</tr>");
                    TotalPass = 0;
                    TotalAudit = 0;
                    TotalDefectPCS = 0;
                }


                StrRep.Append("<tr>");
                StrRep.Append("<td style='text-align:left;border-top: 1px;font-weight: bold;' colspan=2  > DEPARMENT :- FINISHING  </td>");
                StrRep.Append("<td style='text-align:left;border-top: 1px;font-weight: bold;' colspan=2  > DATE :- " + row["DT"].ToString() + "  </td>");
                if (Type.ToUpper() == "FINISHING QC")
                    StrRep.Append("<td style='text-align:left;border-top: 1px;font-weight: bold;' colspan=2  > Q.C. NAME :- " + row["OperatorName"].ToString() + "  </td>");
                else
                    StrRep.Append("<td style='text-align:left;border-top: 1px;font-weight: bold;' colspan=2  > Q.A. NAME :- " + row["OperatorName"].ToString() + "  </td>");
                StrRep.Append("<td style='text-align:left;border-top: 1px;font-weight: bold;' colspan=3  > SUPERVISOR NAME :-   </td>");
                StrRep.Append("</tr>");

                StrRep.Append("<tr>");
                StrRep.Append("<td style='text-align:left;border-top: 1px;font-weight: bold;' colspan=2  > LINE NO :- " + row["Line_no"].ToString() + " </td>");
                StrRep.Append("<td style='text-align:left;border-top: 1px;font-weight: bold;' colspan=2  > BUYER :- " + row["BUYER"].ToString() + "  </td>");
                StrRep.Append("<td style='text-align:left;border-top: 1px;font-weight: bold;' colspan=5 > AUDITOR NAME :- " + row["Auditor"].ToString() + "  </td>");
                StrRep.Append("</tr>");

                StrRep.Append("<tr>");
                StrRep.Append("<td style='text-align:left;border-top: 1px;font-weight: bold;'  > SR. NO. </td>");
                StrRep.Append("<td style='text-align:left;border-top: 1px;font-weight: bold;'  > STYLE </td>");
                StrRep.Append("<td style='text-align:left;border-top: 1px;font-weight: bold;'  > AUDIT OFFER PCS </td>");
                StrRep.Append("<td style='text-align:left;border-top: 1px;font-weight: bold;'  > AUDITOR AQL 20% </td>");
                StrRep.Append("<td style='text-align:left;border-top: 1px;font-weight: bold;'  > FAIL QTY. </td>");
                StrRep.Append("<td style='text-align:left;border-top: 1px;font-weight: bold;'  > PASS/FAIL </td>");
                StrRep.Append("<td style='text-align:left;border-top: 1px;font-weight: bold;'  > DEFECTS/REMARKS </td>");
                StrRep.Append("<td style='text-align:left;border-top: 1px;font-weight: bold;'  > ACTION TAKEN </td>");
                StrRep.Append("<td style='text-align:left;border-top: 1px;font-weight: bold;'  > SUPERVISOR SING. </td>");
                StrRep.Append("</tr>");
            }

            TotalPass += CommonModule.ConvertStringToFloat(row["AuditPCS"].ToString());
            TotalAudit += CommonModule.ConvertStringToFloat(row["AuditAql"].ToString());
            TotalDefectPCS += CommonModule.ConvertStringToFloat(row["FailQty"].ToString());

            StrRep.Append("<tr>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;' >" + row["SrNo"] + "  </td>");
            StrRep.Append("<td style='text-align:Left;border-top: 1px;'  >" + row["Styleno"] + "  </td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;' >" + row["AuditPCS"] + "  </td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;' >" + row["AuditAql"] + "  </td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;' >" + row["FailQty"] + "  </td>");
            StrRep.Append("<td style='text-align:left;border-top: 1px;'  >" + row["Pass_fail"] + "  </td>");
            StrRep.Append("<td style='text-align:Left;border-top: 1px;'  >" + row["DefectRemark"] + "  </td>");
            StrRep.Append("<td style='text-align:Left;border-top: 1px;'  >" + row["ActionTaken"] + "  </td>");
            StrRep.Append("<td style='text-align:Left;border-top: 1px;'  >   </td>");
            StrRep.Append("</tr>");



        }
        if (TotalPass > 0)
        {
            StrRep.Append("<tr>");
            StrRep.Append("<td colspan=9 >");
            StrRep.Append("<table id='Tblmain' border='1' cellspacing='3' class='cell-border tblGD' cellpadding='3' bordercolor='#7e7e7e' style='font-size:12px;border-collapse: collapse;width:500px;float:right' >");
            StrRep.Append("<tr>");
            StrRep.Append("<td style='text-align:left;border-top: 1px;font-weight: bold;'  > TOTAL PASS PCS  </td>");
            StrRep.Append("<td style='text-align:left;border-top: 1px;font-weight: bold;'  > TOTAL AUDIT PCS  </td>");
            StrRep.Append("<td style='text-align:left;border-top: 1px;font-weight: bold;'  > TOTAL DEFECTS PCS  </td>");
            StrRep.Append("<td style='text-align:left;border-top: 1px;font-weight: bold;'  > DEFECTS %  </td>");
            StrRep.Append("</tr>");
            StrRep.Append("<tr>");
            StrRep.Append("<td style='text-align:left;border-top: 1px;font-weight: bold;'  > " + TotalPass + "  </td>");
            StrRep.Append("<td style='text-align:left;border-top: 1px;font-weight: bold;'  > " + TotalAudit + "   </td>");
            StrRep.Append("<td style='text-align:left;border-top: 1px;font-weight: bold;'  > " + TotalDefectPCS + "   </td>");
            StrRep.Append("<td style='text-align:left;border-top: 1px;font-weight: bold;'  > " + (TotalDefectPCS > 0 ? (TotalDefectPCS * 100 / TotalAudit).ToString("####.##") : "") + "%  </td>");
            StrRep.Append("</tr>");
            StrRep.Append("</table>");
            StrRep.Append("</td>");
            StrRep.Append("</tr>"); 
        }

        StrRep.Append("</tbody>");
        StrRep.Append("</table>");

        return StrRep.ToString();
    }


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string InspectionRoamingReport(DataSet ds, string FDate, string TDate)
    {
        DataTable dt = ds.Tables[0];

        StringBuilder StrRep = new StringBuilder();
        StrRep.Append("<table id='Tblmain' border='1' cellspacing='0' class='cell-border tblGD' cellpadding='0' bordercolor='#7e7e7e' style='font-size:12px;border-collapse: collapse;width:1200px;' >");

        StrRep.Append("<tbody>");
        var GN = 0;
        var OP_Group = 0;
        float CheckPCS = 0;
        float DefectPCS = 0;
        foreach (DataRow row in dt.Rows)
        {
            if (CommonModule.ConvertStringToInt(row["GN"].ToString()) != GN)
            {
                GN = CommonModule.ConvertStringToInt(row["GN"].ToString());
                StrRep.Append("<tr>");
                StrRep.Append("<td style='text-align:left;border-top: 1px;font-weight: bold;padding: 5px;font-size:14px;' colspan=2 ><span style='width:200px;display: inline-block;'>Buyer : " + row["Buyer"]
                    + " </span> <span style='width:200px;display: inline-block;'> Style : " + row["StyleNo"] + "</span> <span style='display: inline-block;'>   Inspector : "
                    + row["Inspector"] + "</span> <span style='width:150px;display: inline-block;float:right'>   Date : " + row["DT"] + " </span>  <span style='width:150px;display: inline-block;float:right'>   Section : " + row["Line_No"] + " </span>    </td>");

            }

            if (CommonModule.ConvertStringToInt(row["Op_Group"].ToString()) % 2 == 1 && row["Srno"].ToString() == "1")
            {
                StrRep.Append("</tr>");
                StrRep.Append("<tr>");
            }

            if (row["Srno"].ToString() == "1")
            {
                StrRep.Append("<td style='text-align:right;border-top: 1px;'>");
                StrRep.Append("<table border='1' cellspacing='0' class='cell-border tblGD' cellpadding='3' bordercolor='#7e7e7e' style='font-size:12px;border-collapse: collapse;width:600px;' >");
                StrRep.Append("<tbody>");
                StrRep.Append("<tr>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;font-weight: bold;' colspan=7 ><span style='float:left'>Operator : " + row["OperatorName"] + "</span><span style='float:right'>  Operation : " + row["OBOperation"] + " </span> </td>");
                StrRep.Append("</tr>");
                CheckPCS = 0;
                DefectPCS = 0;
            }
            if (row["Srno"].ToString() == "2")
                CheckPCS = CommonModule.ConvertStringToFloat(row["Total"].ToString());
            if (row["Srno"].ToString() == "3")
                DefectPCS = CommonModule.ConvertStringToFloat(row["Total"].ToString());

            StrRep.Append("<tr>");
            StrRep.Append("<td style='text-align:left;border-top: 1px;font-weight: bold;'  >" + row["Col"] + "  </td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;width: 60px;'  >" + (row["1"].ToString() == "0" ? "" : row["1"]) + "  </td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;width: 60px;'  >" + (row["2"].ToString() == "0" ? "" : row["2"]) + "  </td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;width: 60px;'  >" + (row["3"].ToString() == "0" ? "" : row["3"]) + "  </td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;width: 60px;'  >" + (row["4"].ToString() == "0" ? "" : row["4"]) + "  </td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;width: 60px;'  >" + (row["5"].ToString() == "0" ? "" : row["5"]) + "  </td>");
            if (row["Srno"].ToString() == "4" && DefectPCS > 0)
                StrRep.Append("<td style='text-align:right;border-top: 1px;width: 60px;font-weight: bold;'  >" + (DefectPCS * 100 / CheckPCS).ToString("###0.0") + "%  </td>");
            else
                StrRep.Append("<td style='text-align:right;border-top: 1px;width: 60px;font-weight: bold;'  >" + (row["Total"].ToString() == "0" ? "" : row["Total"]) + "  </td>");
            StrRep.Append("</tr>");

            if (row["Srno"].ToString() == "5")
            {

                StrRep.Append("</tbody>");
                StrRep.Append("</table>");

                StrRep.Append("</td>");
            }


        }


        return StrRep.ToString();
    }


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string InspectionReport(DataSet ds, string FDate, string TDate, string Type)
    {
        DataTable dt = ds.Tables[0];

        StringBuilder StrRep = new StringBuilder();
        StrRep.Append("<table id='Tblmain' border='1' cellspacing='0' class='cell-border tblGD' cellpadding='3' bordercolor='#7e7e7e' style='font-size:12px;border-collapse: collapse;width:1000px;' >");
        StrRep.Append("<thead>");
        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
        StrRep.Append("<th style='text-align:right;' colspan='19' >" + FDate + " <span style='float:right' >(" + Type + ")</span> </th>");
        StrRep.Append("</tr>");
        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
        StrRep.Append("<th style='text-align:left;' >Line</th>");
        StrRep.Append("<th style='text-align:left;' >Style</th>");
        StrRep.Append("<th style='text-align:left;' >Remark</th>");
        StrRep.Append("<th style='text-align:right;' > 1 </th>");
        StrRep.Append("<th style='text-align:right;' > 2 </th>");
        StrRep.Append("<th style='text-align:right;' > 3 </th>");
        StrRep.Append("<th style='text-align:right;' > 4 </th>");
        StrRep.Append("<th style='text-align:right;' > 5 </th>");
        StrRep.Append("<th style='text-align:right;' > 6 </th>");
        StrRep.Append("<th style='text-align:right;' > 7 </th>");
        StrRep.Append("<th style='text-align:right;' > 8 </th>");
        StrRep.Append("<th style='text-align:right;' > 9 </th>");
        StrRep.Append("<th style='text-align:right;' > 10 </th>");
        StrRep.Append("<th style='text-align:right;' > 11 </th>");
        StrRep.Append("<th style='text-align:right;' > 12 </th>");
        StrRep.Append("<th style='text-align:right;' > 13 </th>");
        StrRep.Append("<th style='text-align:right;' > 14 </th>");
        StrRep.Append("<th style='text-align:right;' > 15 </th>");
        StrRep.Append("<th style='text-align:right;' > Total </th>");
        StrRep.Append("</tr>");
        StrRep.Append("</thead>");
        StrRep.Append("<tbody>");

        int Total_OUTPUT = 0;
        int Total_Defect = 0;

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            StrRep.Append("<tr>");
            var style = "";
            var Per = "";
            if (dt.Rows[i]["Style"].ToString() == "")
                style = "font-weight: bold;";
            if (dt.Rows[i]["AlterReason"].ToString() == "DHU")
                Per = "%";

            StrRep.Append("<td style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["Line_no"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["Style"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:left;border-top: 1px;" + style + "'>" + dt.Rows[i]["AlterReason"].ToString() + "</td>");
            if (dt.Rows[i]["AlterReason"].ToString() == "DHU" || dt.Rows[i]["Line_no"].ToString() == "")
            {
                StrRep.Append("<td style='text-align:right;border-top: 1px;" + style + "'>" + (dt.Rows[i]["1"].ToString() == "0" ? "" : dt.Rows[i]["1"].ToString() + Per) + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;" + style + "'>" + (dt.Rows[i]["2"].ToString() == "0" ? "" : dt.Rows[i]["2"].ToString() + Per) + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;" + style + "'>" + (dt.Rows[i]["3"].ToString() == "0" ? "" : dt.Rows[i]["3"].ToString() + Per) + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;" + style + "'>" + (dt.Rows[i]["4"].ToString() == "0" ? "" : dt.Rows[i]["4"].ToString() + Per) + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;" + style + "'>" + (dt.Rows[i]["5"].ToString() == "0" ? "" : dt.Rows[i]["5"].ToString() + Per) + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;" + style + "'>" + (dt.Rows[i]["6"].ToString() == "0" ? "" : dt.Rows[i]["6"].ToString() + Per) + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;" + style + "'>" + (dt.Rows[i]["7"].ToString() == "0" ? "" : dt.Rows[i]["7"].ToString() + Per) + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;" + style + "'>" + (dt.Rows[i]["8"].ToString() == "0" ? "" : dt.Rows[i]["8"].ToString() + Per) + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;" + style + "'>" + (dt.Rows[i]["9"].ToString() == "0" ? "" : dt.Rows[i]["9"].ToString() + Per) + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;" + style + "'>" + (dt.Rows[i]["10"].ToString() == "0" ? "" : dt.Rows[i]["10"].ToString() + Per) + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;" + style + "'>" + (dt.Rows[i]["11"].ToString() == "0" ? "" : dt.Rows[i]["11"].ToString() + Per) + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;" + style + "'>" + (dt.Rows[i]["12"].ToString() == "0" ? "" : dt.Rows[i]["12"].ToString() + Per) + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;" + style + "'>" + (dt.Rows[i]["13"].ToString() == "0" ? "" : dt.Rows[i]["13"].ToString() + Per) + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;" + style + "'>" + (dt.Rows[i]["14"].ToString() == "0" ? "" : dt.Rows[i]["14"].ToString() + Per) + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;" + style + "'>" + (dt.Rows[i]["15"].ToString() == "0" ? "" : dt.Rows[i]["15"].ToString() + Per) + "</td>");
            }
            else
            {
                StrRep.Append("<td style='text-align:right;border-top: 1px;" + style + "'>" + (dt.Rows[i]["1"].ToString() == "" ? "" : (dt.Rows[i]["1"].ToString() + "/" + RemoveDuplicateValue(dt.Rows[i]["1_RCode"].ToString()))) + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;" + style + "'>" + (dt.Rows[i]["2"].ToString() == "" ? "" : (dt.Rows[i]["2"].ToString() + "/" + RemoveDuplicateValue(dt.Rows[i]["2_RCode"].ToString()))) + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;" + style + "'>" + (dt.Rows[i]["3"].ToString() == "" ? "" : (dt.Rows[i]["3"].ToString() + "/" + RemoveDuplicateValue(dt.Rows[i]["3_RCode"].ToString()))) + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;" + style + "'>" + (dt.Rows[i]["4"].ToString() == "" ? "" : (dt.Rows[i]["4"].ToString() + "/" + RemoveDuplicateValue(dt.Rows[i]["4_RCode"].ToString()))) + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;" + style + "'>" + (dt.Rows[i]["5"].ToString() == "" ? "" : (dt.Rows[i]["5"].ToString() + "/" + RemoveDuplicateValue(dt.Rows[i]["5_RCode"].ToString()))) + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;" + style + "'>" + (dt.Rows[i]["6"].ToString() == "" ? "" : (dt.Rows[i]["6"].ToString() + "/" + RemoveDuplicateValue(dt.Rows[i]["6_RCode"].ToString()))) + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;" + style + "'>" + (dt.Rows[i]["7"].ToString() == "" ? "" : (dt.Rows[i]["7"].ToString() + "/" + RemoveDuplicateValue(dt.Rows[i]["7_RCode"].ToString()))) + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;" + style + "'>" + (dt.Rows[i]["8"].ToString() == "" ? "" : (dt.Rows[i]["8"].ToString() + "/" + RemoveDuplicateValue(dt.Rows[i]["8_RCode"].ToString()))) + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;" + style + "'>" + (dt.Rows[i]["9"].ToString() == "" ? "" : (dt.Rows[i]["9"].ToString() + "/" + RemoveDuplicateValue(dt.Rows[i]["9_RCode"].ToString()))) + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;" + style + "'>" + (dt.Rows[i]["10"].ToString() == "" ? "" : (dt.Rows[i]["10"].ToString() + "/" + RemoveDuplicateValue(dt.Rows[i]["10_RCode"].ToString()))) + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;" + style + "'>" + (dt.Rows[i]["11"].ToString() == "" ? "" : (dt.Rows[i]["11"].ToString() + "/" + RemoveDuplicateValue(dt.Rows[i]["11_RCode"].ToString()))) + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;" + style + "'>" + (dt.Rows[i]["12"].ToString() == "" ? "" : (dt.Rows[i]["12"].ToString() + "/" + RemoveDuplicateValue(dt.Rows[i]["12_RCode"].ToString()))) + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;" + style + "'>" + (dt.Rows[i]["13"].ToString() == "" ? "" : (dt.Rows[i]["13"].ToString() + "/" + RemoveDuplicateValue(dt.Rows[i]["13_RCode"].ToString()))) + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;" + style + "'>" + (dt.Rows[i]["14"].ToString() == "" ? "" : (dt.Rows[i]["14"].ToString() + "/" + RemoveDuplicateValue(dt.Rows[i]["14_RCode"].ToString()))) + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;" + style + "'>" + (dt.Rows[i]["15"].ToString() == "" ? "" : (dt.Rows[i]["15"].ToString() + "/" + RemoveDuplicateValue(dt.Rows[i]["15_RCode"].ToString()))) + "</td>");
            }
            var total = CommonModule.ConvertStringToInt(dt.Rows[i]["1"].ToString())
                 + CommonModule.ConvertStringToInt(dt.Rows[i]["2"].ToString())
                 + CommonModule.ConvertStringToInt(dt.Rows[i]["3"].ToString())
                 + CommonModule.ConvertStringToInt(dt.Rows[i]["4"].ToString())
                 + CommonModule.ConvertStringToInt(dt.Rows[i]["5"].ToString())
                 + CommonModule.ConvertStringToInt(dt.Rows[i]["6"].ToString())
                 + CommonModule.ConvertStringToInt(dt.Rows[i]["7"].ToString())
                 + CommonModule.ConvertStringToInt(dt.Rows[i]["8"].ToString())
                 + CommonModule.ConvertStringToInt(dt.Rows[i]["9"].ToString())
                 + CommonModule.ConvertStringToInt(dt.Rows[i]["10"].ToString())
                 + CommonModule.ConvertStringToInt(dt.Rows[i]["11"].ToString())
                 + CommonModule.ConvertStringToInt(dt.Rows[i]["12"].ToString())
                 + CommonModule.ConvertStringToInt(dt.Rows[i]["13"].ToString())
                 + CommonModule.ConvertStringToInt(dt.Rows[i]["14"].ToString())
                 + CommonModule.ConvertStringToInt(dt.Rows[i]["15"].ToString());

            if (dt.Rows[i]["AlterReason"].ToString() == "TOTAL OUTPUT")
                Total_OUTPUT = total;
            if (dt.Rows[i]["AlterReason"].ToString() == "TOTAL DEFECT")
                Total_Defect = total;


            if (dt.Rows[i]["AlterReason"].ToString() == "DHU")
                StrRep.Append("<td style='text-align:right;border-top: 1px;" + style + "'>" + (Total_Defect * 100.0 / Total_OUTPUT).ToString("###") + "%</td>");
            else
                StrRep.Append("<td style='text-align:right;border-top: 1px;" + style + "'>" + (total == 0 ? "" : total.ToString()) + "</td>");

            StrRep.Append("</tr>");

        }
        StrRep.Append("</tbody>");
        StrRep.Append("</table> <br/><br/><br/><br/> ");

        StrRep.Append("<table style='width:100%;font-weight: bold;text-align: center; '><tr> <td>QA Manager</td> <td>Prod. Manager</td> <td>G. Manager</td>  </tr> </table>");



        return StrRep.ToString();
    }

    static string RemoveDuplicateValue(string str)
    {
        List<string> uniques = str.Split(',').Reverse().Distinct().Take(2).Reverse().ToList();
        string newStr = string.Join(",", uniques);
        return newStr;
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string DOPReportDateStyleSummary(DataSet ds, string FDate, string TDate)
    {
        DataTable dt = ds.Tables[0];

        StringBuilder StrRep = new StringBuilder();
        StrRep.Append("<table id='Tblmain' border='1' cellspacing='0' class='cell-border tblGD' cellpadding='3' bordercolor='#7e7e7e' style='font-size:12px;border-collapse: collapse;width:1000px;' >");
        StrRep.Append("<thead>");

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
        StrRep.Append("<th style='text-align:Center;'> StyleNo </th>");
        StrRep.Append("<th style='text-align:left;' class='vertical-text' >  SAM </th>");
        StrRep.Append("<th style='text-align:right;' class='vertical-text'>  Act OP</th>");
        StrRep.Append("<th style='text-align:right;' class='vertical-text'>  DR MP</th>");
        StrRep.Append("<th style='text-align:right;' class='vertical-text'>  DR GW (Min)</th>");
        StrRep.Append("<th style='text-align:right;color: red;' class='vertical-text'>  Target PCS</th>");
        StrRep.Append("<th style='text-align:right;'class='vertical-text' >  Actual Out Pcs</th>");
        StrRep.Append("<th style='text-align:right;' class='vertical-text'>  Lost Pcs</th>");
        StrRep.Append("<th style='text-align:right;' class='vertical-text'>  Min Produce</th>");
        StrRep.Append("<th style='text-align:right;' class='vertical-text'>  Min Available </th>");
        StrRep.Append("<th style='text-align:right;color: red;' class='vertical-text'>  Target efficiency </th>");
        StrRep.Append("<th style='text-align:right;' class='vertical-text'>  Actual Efficiency </th>");
        StrRep.Append("<th style='text-align:right;' class='vertical-text'>  Target Cost /Pcs </th>");
        StrRep.Append("<th style='text-align:right;' class='vertical-text'>  Total Cost /Pcs </th>");
        StrRep.Append("<th style='text-align:right;' class='vertical-text'>  Cost Diff2</th>");
        StrRep.Append("<th style='text-align:right;' class='vertical-text'>  Cost/SAM </th>");
        StrRep.Append("<th style='text-align:right;display:none;' class='vertical-text'>  Cost/SAM </th>");
        StrRep.Append("</tr>");
        StrRep.Append("</thead>");

        StrRep.Append("<tbody>");

        string Style = "";
        for (int i = 0; i < dt.Rows.Count; i++)
        {

            if (Style != dt.Rows[i]["StyleNo"].ToString())
            {
                Style = dt.Rows[i]["StyleNo"].ToString();
                StrRep.Append("<tr>");
                StrRep.Append("<td style='text-align:Left;border-top: 1px;' class='details-control " + dt.Rows[i]["SMV_Style_Cnt"].ToString() + "' >" + dt.Rows[i]["StyleNo"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;' class='details-control' >" + dt.Rows[i]["SMV_Style"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;' class='details-control' >" + dt.Rows[i]["Act_OP_Style"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;' class='details-control' >" + dt.Rows[i]["DR_MP_Style"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;' class='details-control' >" + dt.Rows[i]["DR_GW_Min_Style"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;color: red;' class='details-control' >" + dt.Rows[i]["Target_Style"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;' class='details-control' >" + dt.Rows[i]["output_Style"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;" + SetColor(dt.Rows[i]["Lost_Pcs_Style"].ToString()) + "'>" + Math.Abs(ConvertToFloat(dt.Rows[i]["Lost_Pcs_Style"].ToString())) + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;' class='details-control' >" + dt.Rows[i]["Min_Produce_Style"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;' class='details-control' >" + dt.Rows[i]["Min_Available_Style"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;color: red;' class='details-control' >" + dt.Rows[i]["Target_Eff_Style"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;' class='details-control' >" + dt.Rows[i]["Efficiency_Style"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;' class='details-control' >" + dt.Rows[i]["Target_CostPcs_Style"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;' class='details-control' >" + dt.Rows[i]["Total_CostPcs_Style"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;" + SetColor(dt.Rows[i]["Cost_Diff_Style"].ToString()) + "'>" + Math.Abs(ConvertToFloat(dt.Rows[i]["Cost_Diff_Style"].ToString())) + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;' class='details-control' >" + dt.Rows[i]["Cost_SAM_Style"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;display:none;' class='details-control' >Style_Cnt-" + dt.Rows[i]["SMV_Style_Cnt"].ToString() + "</td>");
                StrRep.Append("</tr>");
            }

            StrRep.Append("<tr class='Style_Cnt-" + dt.Rows[i]["SMV_Style_Cnt"].ToString() + "' style='display:none;' >");
            StrRep.Append("<td style='text-align:Left;border-top: 1px;padding-left: 30px;' class='details-control' >" + dt.Rows[i]["Line_no"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;' class='details-control' >" + dt.Rows[i]["SMV_Style_Line"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;' class='details-control' >" + dt.Rows[i]["Act_OP_Style_Line"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;' class='details-control' >" + dt.Rows[i]["DR_MP_Style_Line"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;' class='details-control' >" + dt.Rows[i]["DR_GW_Min_Style_Line"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;color: red;' class='details-control' >" + dt.Rows[i]["Target_Style_Line"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;' class='details-control' >" + dt.Rows[i]["output_Style_Line"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;" + SetColor(dt.Rows[i]["Lost_Pcs_Style_Line"].ToString()) + "' >" + Math.Abs(ConvertToFloat(dt.Rows[i]["Lost_Pcs_Style_Line"].ToString())) + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;' class='details-control' >" + dt.Rows[i]["Min_Produce_Style_Line"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;' class='details-control' >" + dt.Rows[i]["Min_Available_Style_Line"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;color: red;' class='details-control' >" + dt.Rows[i]["Target_Eff_Style_Line"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;' class='details-control' >" + dt.Rows[i]["Efficiency_Style_Line"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;' class='details-control' >" + dt.Rows[i]["Target_CostPcs_Style_Line"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;' class='details-control' >" + dt.Rows[i]["Total_CostPcs_Style_Line"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;" + SetColor(dt.Rows[i]["Cost_Diff_Style_Line"].ToString()) + "' >" + Math.Abs(ConvertToFloat(dt.Rows[i]["Cost_Diff_Style_Line"].ToString())) + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;' class='details-control' >" + dt.Rows[i]["Cost_SAM_Style_Line"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;display:none;' class='details-control' ></td>");
            StrRep.Append("</tr>");

        }
        StrRep.Append("</tbody>");
        StrRep.Append("</table>");


        DataTable dt2 = ds.Tables[1];
        StringBuilder StrRep2 = new StringBuilder();
        StrRep2.Append("<table id='TblRemark' border='1' cellspacing='0' class='cell-border tblGD' cellpadding='3' bordercolor='#7e7e7e' style='font-size:12px;border-collapse: collapse;' >");
        StrRep2.Append("<thead>");
        StrRep2.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
        StrRep2.Append("<th style='text-align:left;' >Reason of Loss</th>");
        StrRep2.Append("<th style='text-align:right;' >Target</th>");
        StrRep2.Append("<th style='text-align:right;' >Output</th>");
        StrRep2.Append("<th style='text-align:right;' >Loss Pcs</th>");
        StrRep2.Append("</tr>");
        StrRep2.Append("</thead>");
        StrRep2.Append("<tbody>");
        decimal PlanQty = 0, outpc = 0;
        for (int i = 0; i < dt2.Rows.Count; i++)
        {
            StrRep2.Append("<tr style='font-size: 10px'>");
            StrRep2.Append("<td style='text-align:Left;border-top: 1px;'>" + dt2.Rows[i]["Remark"].ToString() + "</td>");
            PlanQty += Convert.ToDecimal(dt2.Rows[i]["PlanQty"].ToString());
            outpc += Convert.ToDecimal(dt2.Rows[i]["Output"].ToString());
            StrRep2.Append("<td style='text-align:right;border-top: 1px;'>" + dt2.Rows[i]["PlanQty"].ToString() + "</td>");
            StrRep2.Append("<td style='text-align:right;border-top: 1px;'>" + dt2.Rows[i]["Output"].ToString() + "</td>");
            StrRep2.Append("<td style='text-align:right;border-top: 1px;" + SetColor(dt2.Rows[i]["LosPcs"].ToString()) + "'>" + Math.Abs(ConvertToFloat(dt2.Rows[i]["LosPcs"].ToString())) + "</td>");
            StrRep2.Append("</tr>");
        }
        StrRep2.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
        StrRep2.Append("<td style='text-align:Left;border-top: 1px;'><b>Grand Total</b></td>");
        StrRep2.Append("<td style='text-align:right;border-top: 1px;'>" + PlanQty + "</td>");
        StrRep2.Append("<td style='text-align:right;border-top: 1px;'>" + outpc + "</td>");
        StrRep2.Append("<td style='text-align:right;border-top: 1px;" + SetColor((PlanQty - outpc).ToString()) + "'>" + Math.Abs(ConvertToFloat((PlanQty - outpc).ToString())) + "</td>");
        StrRep2.Append("</tr>");
        StrRep2.Append("</tbody>");
        StrRep2.Append("</table>");

        StringBuilder StrRep3 = new StringBuilder();
        StrRep3.Append("<table>");
        StrRep3.Append("<tr>");
        StrRep3.Append("<td style='vertical-align: top;'>");
        StrRep3.Append(StrRep.ToString());
        StrRep3.Append("</td>");
        StrRep3.Append("<td style='vertical-align: top;'>");
        StrRep3.Append(StrRep2.ToString());
        StrRep3.Append("</td>");
        StrRep3.Append("</tr>");

        StrRep3.Append("<tr>");
        StrRep3.Append("<td colspan=2> <div id='chart2b' style='width: 90%;' ></div>");
        StrRep3.Append("</td>");
        StrRep3.Append("</tr>");

        StrRep3.Append("</table>");

        return StrRep3.ToString();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string DOPReportDateSummary(DataSet ds, string FDate, string TDate)
    {
        DataTable dt = ds.Tables[0];

        StringBuilder StrRep = new StringBuilder();
        StrRep.Append("<table id='Tblmain' border='1' cellspacing='0' class='cell-border tblGD' cellpadding='3' bordercolor='#7e7e7e' style='font-size:12px;border-collapse: collapse;width:1000px;' >");
        StrRep.Append("<thead>");

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
        StrRep.Append("<th style='text-align:Center;' >Date</th>");
        StrRep.Append("<th style='text-align:Center;' >Shift</th>");
        StrRep.Append("<th style='text-align:left;'  class='vertical-text' >  SAM </th>");
        StrRep.Append("<th style='text-align:right;' class='vertical-text'>  Act OP</th>");
        StrRep.Append("<th style='text-align:right;' class='vertical-text'>  DR MP</th>");
        StrRep.Append("<th style='text-align:right;' class='vertical-text'>  DR GW (Min)</th>");
        StrRep.Append("<th style='text-align:right;color: red;' class='vertical-text'>  Target PCS</th>");
        StrRep.Append("<th style='text-align:right;' class='vertical-text' >  Actual Out Pcs</th>");
        StrRep.Append("<th style='text-align:right;' class='vertical-text'>  Lost Pcs</th>");
        StrRep.Append("<th style='text-align:right;' class='vertical-text'>  Min Produce</th>");
        StrRep.Append("<th style='text-align:right;' class='vertical-text'>  Min Available </th>");
        StrRep.Append("<th style='text-align:right;color: red;' class='vertical-text'>  Target efficiency </th>");
        StrRep.Append("<th style='text-align:right;' class='vertical-text'>  Actual Efficiency </th>");
        StrRep.Append("<th style='text-align:right;' class='vertical-text'>  Target Cost /Pcs </th>");
        StrRep.Append("<th style='text-align:right;' class='vertical-text'>  Total Cost /Pcs </th>");
        StrRep.Append("<th style='text-align:right;' class='vertical-text'>  Cost Diff2</th>");
        StrRep.Append("<th style='text-align:right;' class='vertical-text'>  Cost/SAM </th>");
        StrRep.Append("</tr>");
        StrRep.Append("</thead>");
        StrRep.Append("<tbody>");

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            StrRep.Append("<tr>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Plandate"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["IEShift"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["SMV_Shift"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Act_OP_Shift"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["DR_MP_Shift"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["DR_GW_Min_Shift"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;color: red;'>" + dt.Rows[i]["Target_@_193_Shift"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["OutPut_Shift"].ToString() + "</td>");
            //StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Lost_Pcs_Shift"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;" + SetColor(dt.Rows[i]["Lost_Pcs_Shift"].ToString()) + "'>" + Math.Abs(ConvertToFloat(dt.Rows[i]["Lost_Pcs_Shift"].ToString())) + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Min_Produce_Shift"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Min_Available_Shift"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;color: red;'>" + dt.Rows[i]["Target_Eff_@193_Shift"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Efficiency_Shift"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Target_CostPcs_Shift"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Total_CostPcs_Shift"].ToString() + "</td>");
            //StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Cost_Diff_Shift"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;" + SetColor(dt.Rows[i]["Cost_Diff_Shift"].ToString()) + "'>" + Math.Abs(ConvertToFloat(dt.Rows[i]["Cost_Diff_Shift"].ToString())) + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Cost_SAM_Shift"].ToString() + "</td>");
            StrRep.Append("</tr>");

            if (i == (dt.Rows.Count - 1))
            {
                StrRep.Append("<tr>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;' Colspan='2' > Total </td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["SMV_Unit"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Act_OP_Unit"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["DR_MP_Unit"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["DR_GW_Min_Unit"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;color: red;'>" + dt.Rows[i]["Target_@_193_Unit"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["OutPut_Unit"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;" + SetColor(dt.Rows[i]["Lost_Pcs_Unit"].ToString()) + "'>" + Math.Abs(ConvertToFloat(dt.Rows[i]["Lost_Pcs_Unit"].ToString())) + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Min_Produce_Unit"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Min_Available_Unit"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;color: red;'>" + dt.Rows[i]["Target_Eff_@193_Unit"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Efficiency_Unit"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Target_CostPcs_Unit"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Total_CostPcs_Unit"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;" + SetColor(dt.Rows[i]["Cost_Diff_Unit"].ToString()) + "'>" + Math.Abs(ConvertToFloat(dt.Rows[i]["Cost_Diff_Unit"].ToString())) + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Cost_SAM_Unit"].ToString() + "</td>");
                StrRep.Append("</tr>");
            }
        }
        StrRep.Append("</tbody>");
        StrRep.Append("</table>");

        DataTable dt2 = ds.Tables[1];
        StringBuilder StrRep2 = new StringBuilder();
        StrRep2.Append("<table id='TblRemark' border='1' cellspacing='0' class='cell-border tblGD' cellpadding='3' bordercolor='#7e7e7e' style='font-size:12px;border-collapse: collapse;' >");
        StrRep2.Append("<thead>");
        StrRep2.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
        StrRep2.Append("<th style='text-align:left;' >Reason of Loss</th>");
        StrRep2.Append("<th style='text-align:right;' >Target</th>");
        StrRep2.Append("<th style='text-align:right;' >Output</th>");
        StrRep2.Append("<th style='text-align:right;' >Loss Pcs</th>");
        StrRep2.Append("</tr>");
        StrRep2.Append("</thead>");
        StrRep2.Append("<tbody>");
        decimal PlanQty = 0, outpc = 0;
        for (int i = 0; i < dt2.Rows.Count; i++)
        {
            StrRep2.Append("<tr style='font-size: 10px'>");
            StrRep2.Append("<td style='text-align:Left;border-top: 1px;'>" + dt2.Rows[i]["Remark"].ToString() + "</td>");
            PlanQty += Convert.ToDecimal(dt2.Rows[i]["PlanQty"].ToString());
            outpc += Convert.ToDecimal(dt2.Rows[i]["Output"].ToString());
            StrRep2.Append("<td style='text-align:right;border-top: 1px;'>" + dt2.Rows[i]["PlanQty"].ToString() + "</td>");
            StrRep2.Append("<td style='text-align:right;border-top: 1px;'>" + dt2.Rows[i]["Output"].ToString() + "</td>");
            StrRep2.Append("<td style='text-align:right;border-top: 1px;" + SetColor(dt2.Rows[i]["LosPcs"].ToString()) + "'>" + Math.Abs(ConvertToFloat(dt2.Rows[i]["LosPcs"].ToString())) + "</td>");
            StrRep2.Append("</tr>");
        }
        StrRep2.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
        StrRep2.Append("<td style='text-align:Left;border-top: 1px;'><b>Grand Total</b></td>");
        StrRep2.Append("<td style='text-align:right;border-top: 1px;'>" + PlanQty + "</td>");
        StrRep2.Append("<td style='text-align:right;border-top: 1px;'>" + outpc + "</td>");
        StrRep2.Append("<td style='text-align:right;border-top: 1px;" + SetColor((PlanQty - outpc).ToString()) + "'>" + Math.Abs(ConvertToFloat((PlanQty - outpc).ToString())) + "</td>");
        StrRep2.Append("</tr>");
        StrRep2.Append("</tbody>");
        StrRep2.Append("</table>");

        StringBuilder StrRep3 = new StringBuilder();
        StrRep3.Append("<table>");
        StrRep3.Append("<tr>");
        StrRep3.Append("<td style='vertical-align: top;'>");
        StrRep3.Append(StrRep.ToString());
        StrRep3.Append("</td>");
        StrRep3.Append("<td style='vertical-align: top;'>");
        StrRep3.Append(StrRep2.ToString());
        StrRep3.Append("</td>");
        StrRep3.Append("</tr>");

        StrRep3.Append("<tr>");
        StrRep3.Append("<td colspan=2> <div id='chart1'  ></div>");
        StrRep3.Append("</td>");
        StrRep3.Append("</tr>");

        StrRep3.Append("</table>");

        return StrRep3.ToString();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string DOPReportEff(DataSet ds, string FDate, string TDate)
    {
        DataTable dt = ds.Tables[3];

        StringBuilder StrRep = new StringBuilder();
        StrRep.Append("<table id='Tblmain' border='1' cellspacing='0' class='cell-border tblGD' cellpadding='3' bordercolor='#7e7e7e' style='font-size:12px;border-collapse: collapse;width:1000px;' >");
        StrRep.Append("<thead>");

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
        StrRep.Append("<th style='text-align:left;' >Date</th>");
        foreach (DataColumn dc in dt.Columns)
        {
            if (dc.ColumnName.ToString().ToUpper() != "Plandate".ToUpper())
                StrRep.Append("<th style='text-align:right;'  >  " + dc.ColumnName + " </th>");
        }
        StrRep.Append("</tr>");
        StrRep.Append("</thead>");
        StrRep.Append("<tbody>");

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            StrRep.Append("<tr>");
            StrRep.Append("<td style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["Plandate"].ToString() + "</td>");
            foreach (DataColumn dc in dt.Columns)
            {
                if (dc.ColumnName.ToString().ToUpper() != "Plandate".ToUpper())
                    StrRep.Append("<td style='text-align:right;border-top: 1px;' > " + dt.Rows[i][dc.ColumnName] + "% </td>");
            }
            StrRep.Append("</tr>");
        }
        StrRep.Append("</tbody>");
        StrRep.Append("</table>");

        //StringBuilder StrRep3 = new StringBuilder();
        //StrRep3.Append("<table>");
        //StrRep3.Append("<tr>");
        //StrRep3.Append("<td>");
        //StrRep3.Append(StrRep.ToString());
        //StrRep3.Append("</td>");
        //StrRep3.Append("</tr>");

        //StrRep3.Append("<tr>");
        //StrRep3.Append("<td> <div id='chart1'  ></div>");
        //StrRep3.Append("</td>");
        //StrRep3.Append("</tr>");

        //StrRep3.Append("</table>");

        return StrRep.ToString();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string DailyUnitwiseEfficiencyReport(DataSet ds, string FDate, string TDate)
    {
        DataTable dt = ds.Tables[0];

        StringBuilder StrRep = new StringBuilder();
        StrRep.Append("<table id='Tblmain' border='1' cellspacing='0' class='cell-border tblGD' cellpadding='3' bordercolor='#7e7e7e' style='font-size:12px;border-collapse: collapse;' >");
        StrRep.Append("<thead>");

        StrRep.Append("<tr>");
        StrRep.Append("<th style='text-align:left;' Colspan=9 >Daily Unit Wise Efficiency Report</th>");
        StrRep.Append("<th style='text-align:right;'  >" + FDate + "</th>");
        StrRep.Append("</tr>");

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
        StrRep.Append("<th style='text-align:left;' >Unit</th>");
        StrRep.Append("<th style='text-align:right;'> Line </th>");
        StrRep.Append("<th style='text-align:right;'> Tailor </th>");
        StrRep.Append("<th style='text-align:right;'> Checker </th>");
        StrRep.Append("<th style='text-align:right;'> Helper </th>");
        StrRep.Append("<th style='text-align:right;'> Recutter </th>");
        StrRep.Append("<th style='text-align:right;'> Pcs Made </th>");
        StrRep.Append("<th style='text-align:right;'> Eff </th>");
        StrRep.Append("<th style='text-align:right;'> Months avg </th>");
        StrRep.Append("<th style='text-align:left;' >Remarks</th>");
        StrRep.Append("</tr>");

        StrRep.Append("</thead>");
        StrRep.Append("<tbody>");

        float Line_Shift = 0, tailor_Shift = 0, Checker_Shift = 0, Helper_Shift = 0, ReCutting_Shift = 0, ProdQty_Shift = 0, Effy_Shift = 0, Months_avg_Shift = 0, cnt_Shift = 0;
        float Line_Total = 0, tailor_Total = 0, Checker_Total = 0, Helper_Total = 0, ReCutting_Total = 0, ProdQty_Total = 0, Effy_Total = 0, Months_avg_Total = 0, cnt_Total = 0;
        string Shift = "";

        if (dt.Rows.Count > 0)
        {
            Shift = dt.Rows[1]["Shift"].ToString();
        }

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            if (Shift != dt.Rows[i]["Shift"].ToString())
            {
                StrRep.Append("<tr  style='background-color: #c0c0c0; border-bottom: solid 1px #000000;font-weight: bold;' >");
                StrRep.Append("<td style='text-align:left;border-top: 1px;'> Total " + Shift + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;' > " + Line_Shift.ToString() + " </td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;' > " + tailor_Shift.ToString() + " </td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;' > " + Checker_Shift.ToString() + " </td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;' > " + Helper_Shift.ToString() + " </td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;' > " + ReCutting_Shift.ToString() + " </td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;' > " + ProdQty_Shift.ToString() + " </td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;' > " + (Effy_Shift / cnt_Shift).ToString("#####") + " </td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;' > " + (Months_avg_Shift / cnt_Shift).ToString("#####") + " </td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;' > </td>");
                StrRep.Append("</tr>");

                Shift = dt.Rows[i]["Shift"].ToString();

                Line_Shift = 0;
                tailor_Shift = 0;
                Checker_Shift = 0;
                Helper_Shift = 0;
                ReCutting_Shift = 0;
                ProdQty_Shift = 0;
                Effy_Shift = 0;
                Months_avg_Shift = 0;
                cnt_Shift = 0;
            }

            cnt_Shift++;
            cnt_Total++;

            Line_Shift += ConvertToFloat(dt.Rows[i]["Line"].ToString());
            tailor_Shift += ConvertToFloat(dt.Rows[i]["tailor"].ToString());
            Checker_Shift += ConvertToFloat(dt.Rows[i]["Checker"].ToString());
            Helper_Shift += ConvertToFloat(dt.Rows[i]["Helper"].ToString());
            ReCutting_Shift += ConvertToFloat(dt.Rows[i]["ReCutting"].ToString());
            ProdQty_Shift += ConvertToFloat(dt.Rows[i]["ProdQty"].ToString());
            Effy_Shift += ConvertToFloat(dt.Rows[i]["Eff"].ToString());
            Months_avg_Shift += ConvertToFloat(dt.Rows[i]["Months_avg"].ToString());

            Line_Total += ConvertToFloat(dt.Rows[i]["Line"].ToString());
            tailor_Total += ConvertToFloat(dt.Rows[i]["tailor"].ToString());
            Checker_Total += ConvertToFloat(dt.Rows[i]["Checker"].ToString());
            Helper_Total += ConvertToFloat(dt.Rows[i]["Helper"].ToString());
            ReCutting_Total += ConvertToFloat(dt.Rows[i]["ReCutting"].ToString());
            ProdQty_Total += ConvertToFloat(dt.Rows[i]["ProdQty"].ToString());
            Effy_Total += ConvertToFloat(dt.Rows[i]["Eff"].ToString());
            Months_avg_Total += ConvertToFloat(dt.Rows[i]["Months_avg"].ToString());

            StrRep.Append("<tr>");
            StrRep.Append("<td style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["N_Compcode"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;' > " + dt.Rows[i]["Line"].ToString() + " </td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;' > " + dt.Rows[i]["tailor"].ToString() + " </td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;' > " + dt.Rows[i]["Checker"].ToString() + " </td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;' > " + dt.Rows[i]["Helper"].ToString() + " </td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;' > " + dt.Rows[i]["ReCutting"].ToString() + " </td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;' > " + dt.Rows[i]["ProdQty"].ToString() + " </td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;' > " + dt.Rows[i]["Eff"].ToString() + " </td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;' > " + dt.Rows[i]["Months_avg"].ToString() + " </td>");
            StrRep.Append("<td style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["Remark"].ToString() + "</td>");
            StrRep.Append("</tr>");
        }


        StrRep.Append("<tr  style='background-color: #c0c0c0; border-bottom: solid 1px #000000;font-weight: bold;' >");
        StrRep.Append("<td style='text-align:left;border-top: 1px;'> Total " + Shift + " </td>");
        StrRep.Append("<td style='text-align:right;border-top: 1px;' > " + Line_Shift.ToString() + " </td>");
        StrRep.Append("<td style='text-align:right;border-top: 1px;' > " + tailor_Shift.ToString() + " </td>");
        StrRep.Append("<td style='text-align:right;border-top: 1px;' > " + Checker_Shift.ToString() + " </td>");
        StrRep.Append("<td style='text-align:right;border-top: 1px;' > " + Helper_Shift.ToString() + " </td>");
        StrRep.Append("<td style='text-align:right;border-top: 1px;' > " + ReCutting_Shift.ToString() + " </td>");
        StrRep.Append("<td style='text-align:right;border-top: 1px;' > " + ProdQty_Shift.ToString() + " </td>");
        StrRep.Append("<td style='text-align:right;border-top: 1px;' > " + (Effy_Shift / cnt_Shift).ToString("#####") + " </td>");
        StrRep.Append("<td style='text-align:right;border-top: 1px;' > " + (Months_avg_Shift / cnt_Shift).ToString("#####") + " </td>");
        StrRep.Append("<td style='text-align:right;border-top: 1px;' > </td>");
        StrRep.Append("</tr>");

        StrRep.Append("<tr  style='background-color: #c0c0c0; border-bottom: solid 1px #000000;font-weight: bold;' >");
        StrRep.Append("<td style='text-align:left;border-top: 1px;'> Total </td>");
        StrRep.Append("<td style='text-align:right;border-top: 1px;' > " + Line_Total.ToString() + " </td>");
        StrRep.Append("<td style='text-align:right;border-top: 1px;' > " + tailor_Total.ToString() + " </td>");
        StrRep.Append("<td style='text-align:right;border-top: 1px;' > " + Checker_Total.ToString() + " </td>");
        StrRep.Append("<td style='text-align:right;border-top: 1px;' > " + Helper_Total.ToString() + " </td>");
        StrRep.Append("<td style='text-align:right;border-top: 1px;' > " + ReCutting_Total.ToString() + " </td>");
        StrRep.Append("<td style='text-align:right;border-top: 1px;' > " + ProdQty_Total.ToString() + " </td>");
        StrRep.Append("<td style='text-align:right;border-top: 1px;' > " + (Effy_Total / cnt_Total).ToString("#####") + " </td>");
        StrRep.Append("<td style='text-align:right;border-top: 1px;' > " + (Months_avg_Total / cnt_Total).ToString("#####") + " </td>");
        StrRep.Append("<td style='text-align:right;border-top: 1px;' > </td>");
        StrRep.Append("</tr>");

        StrRep.Append("</tbody>");
        StrRep.Append("</table>");


        return StrRep.ToString();
    }

    public static float ConvertFloat(string strValue)
    {
        float Value = 0;
        if (strValue != "")
            Value = Convert.ToSingle(strValue);
        return Value;
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string DOPReport(DataSet ds, string FDate, string TDate, string Dept)
    {
        DataTable dt = ds.Tables[0];

        StringBuilder StrRep = new StringBuilder();
        StringBuilder StrRep3 = new StringBuilder();
        try
        {
            StrRep.Append("<table id='Tblmain' border='1' cellspacing='0' class='cell-border tblGD' cellpadding='3' bordercolor='#7e7e7e' style='font-size:12px;border-collapse: collapse;width:1000px;' >");
            StrRep.Append("<thead>");
            //StrRep.Append("<tr>");
            //StrRep.Append("<th style='font-weight:bold;text-align:right;' colspan=23 > DOP Report -Sewing  </th>");
            //StrRep.Append("</tr>");

            StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
            StrRep.Append("<th style='text-align:left;' >Factory</th>");
            StrRep.Append("<th style='text-align:left;' >Floor</th>");
            StrRep.Append("<th style='text-align:left;' >Line</th>");
            StrRep.Append("<th style='text-align:left;' >Style</th>");
            StrRep.Append("<th style='text-align:left;' >Load Dt</th>");
            StrRep.Append("<th style='text-align:left;' >Day</th>");
            StrRep.Append("<th style='text-align:left;' class='vertical-text' >  SAM </th>");
            StrRep.Append("<th style='text-align:right;' class='vertical-text'>  Act OP</th>");
            StrRep.Append("<th style='text-align:right;' class='vertical-text'>  DR MP</th>");
            StrRep.Append("<th style='text-align:right;' class='vertical-text'>  DR GW (Min)</th>");
            StrRep.Append("<th style='text-align:right;color: red;' class='vertical-text'>  Target PCS</th>");
            StrRep.Append("<th style='text-align:right;'class='vertical-text' >  Actual Out Pcs</th>");
            StrRep.Append("<th style='text-align:right;' class='vertical-text'>  Lost Pcs</th>");
            StrRep.Append("<th style='text-align:right;' class='vertical-text'>  Min Produce</th>");
            StrRep.Append("<th style='text-align:right;' class='vertical-text'>  Min Available </th>");
            StrRep.Append("<th style='text-align:right;color: red;' class='vertical-text'>  Target efficiency </th>");
            StrRep.Append("<th style='text-align:right;' class='vertical-text'>  Actual Efficiency </th>");
            StrRep.Append("<th style='text-align:right;' class='vertical-text'>  Target Cost /Pcs </th>");
            StrRep.Append("<th style='text-align:right;' class='vertical-text'>  Total Cost /Pcs </th>");
            StrRep.Append("<th style='text-align:right;' class='vertical-text'>  Cost Diff2</th>");
            StrRep.Append("<th style='text-align:right;' class='vertical-text'>  Cost/SAM </th>");
            StrRep.Append("</tr>");
            StrRep.Append("</thead>");
            StrRep.Append("<tbody>");

            float ActOP = 0, DRMP = 0, DRGW = 0, Target = 0, OutPcs = 0, LostPcs = 0, MinProduce = 0, MinAvailable = 0, MultiLine = 0, Dtype = 0;

            if (Dept.ToUpper() == "SEWING")
                Dtype = 1;

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataView Dv = dt.DefaultView;
                Dv.RowFilter = " LineCount > 1 and LineRow = 1 ";

                StrRep.Append("<tr>");
                if (dt.Rows[i]["UnitRow"].ToString() == "1")
                {
                    int FixCnt = (dt.Rows[i]["Fixed_Count_OP"].ToString() != "0" && dt.Rows[i]["Fixed_Count_OP"].ToString() != "") ? 1 : 0;
                    StrRep.Append("<td style='text-align:left;border-top: 1px;' RowSpan='" + (Convert.ToInt32(dt.Rows[i]["UnitCount"].ToString()) + FixCnt + Dv.Count) + "' >" + dt.Rows[i]["Premises"].ToString() + "</td>");
                }

                DataView DvShift = dt.DefaultView;
                DvShift.RowFilter = " LineCount > 1 and LineRow = 1 and Shift ='" + dt.Rows[i]["Shift"].ToString() + "' ";

                if (dt.Rows[i]["ShiftRow"].ToString() == "1")
                    StrRep.Append("<td style='text-align:left;border-top: 1px;' RowSpan='" + (Convert.ToInt32(dt.Rows[i]["ShiftCount"].ToString()) + DvShift.Count) + "' >" + dt.Rows[i]["Shift"].ToString() + "</td>");

                StrRep.Append("<td style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["Line_no"].ToString() + "</td>");
                if (dt.Rows[i]["StyleRow"].ToString() == "1")
                    StrRep.Append("<td style='text-align:left;border-top: 1px;' RowSpan='" + dt.Rows[i]["StyleCount"].ToString() + "' >" + dt.Rows[i]["StyleNo"].ToString() + "</td>");

                StrRep.Append("<td style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["LoadDt"].ToString() + "</td>");

                StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Days"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["SMV"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Act OP"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["DR MP"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["DR GW (Min)"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;color: red;'>" + dt.Rows[i]["Target @"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Out Pcs"].ToString() + "</td>");

                StrRep.Append("<td style='text-align:right;border-top: 1px;'" + SetColor(dt.Rows[i]["Lost Pcs"].ToString()) + "'>" + Math.Abs(ConvertToFloat(dt.Rows[i]["Lost Pcs"].ToString())) + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Min Produce"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Min Available"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;color: red;'>" + dt.Rows[i]["Target Eff"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Efficiency"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Target Cost/Pcs"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Cost/Pcs"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;'" + SetColor(dt.Rows[i]["Cost Diff"].ToString()) + "'>" + Math.Abs(ConvertToFloat(dt.Rows[i]["Cost Diff"].ToString())) + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Cost/SAM"].ToString() + "</td>");

                StrRep.Append("</tr>");


                if (dt.Rows[i]["LineRow"].ToString() != "1")
                {
                    ActOP = 0;
                    DRMP = 0;
                    DRGW = 0;
                    Target = 0;
                    OutPcs = 0;
                    LostPcs = 0;
                    MinProduce = 0;
                    MinAvailable = 0;
                }

                ActOP += ConvertFloat(dt.Rows[i]["Act OP"].ToString());
                DRMP += ConvertFloat(dt.Rows[i]["DR MP"].ToString());
                DRGW += ConvertFloat(dt.Rows[i]["DR GW (Min)"].ToString());
                Target += ConvertFloat(dt.Rows[i]["Target @"].ToString());
                OutPcs = ConvertFloat(dt.Rows[i]["Out Pcs"].ToString());
                LostPcs = ConvertFloat(dt.Rows[i]["Lost Pcs"].ToString());
                MinProduce = ConvertFloat(dt.Rows[i]["Min Produce"].ToString());
                MinAvailable = ConvertFloat(dt.Rows[i]["Min Available"].ToString());

                if (dt.Rows[i]["LineRow"].ToString() == dt.Rows[i]["LineCount"].ToString() && dt.Rows[i]["LineRow"].ToString() != "1")
                {
                    MultiLine++;

                    StrRep.Append("<tr  style='border-bottom: solid 1px #000000;font-weight: bold;' >");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;padding-right:15px;' colspan=4>" + dt.Rows[i]["Line_no"].ToString() + " Total </td>");

                    //StrRep.Append("<td style='text-align:right;border-top: 1px;'></td>");
                    //StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + ActOP + "</td>");
                    //StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + DRMP + "</td>");
                    //StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + DRGW + "</td>");
                    //StrRep.Append("<td style='text-align:right;border-top: 1px;color: red;'>" + Target + "</td>");
                    //StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + OutPcs + "</td>");
                    //StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + LostPcs + "</td>");
                    //StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + MinProduce + "</td>");
                    //StrRep.Append("<td style='text-align:right;border-top: 1px;color: red;'>" + MinAvailable + "</td>");
                    //StrRep.Append("<td style='text-align:right;border-top: 1px;'></td>");
                    //StrRep.Append("<td style='text-align:right;border-top: 1px;'></td>");
                    //StrRep.Append("<td style='text-align:right;border-top: 1px;'></td>");
                    //StrRep.Append("<td style='text-align:right;border-top: 1px;'></td>");
                    //StrRep.Append("<td style='text-align:right;border-top: 1px;'></td>");
                    //StrRep.Append("<td style='text-align:right;border-top: 1px;'></td>");



                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["SMV_Line"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Act_OP_Line"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["DR_MP_Line"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["DR_GW_Min_Line"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;color: red;'>" + dt.Rows[i]["Target_@_193_Line"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["OutPut_Line"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;" + SetColor(dt.Rows[i]["Lost_Pcs_Line"].ToString()) + "'>" + Math.Abs(ConvertToFloat(dt.Rows[i]["Lost_Pcs_Line"].ToString())) + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Min_Produce_Line"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Min_Available_Line"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;color: red;'>" + dt.Rows[i]["Target_Eff_@193_Line"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Efficiency_Line"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Target_CostPcs_Line"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Total_CostPcs_Line"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;" + SetColor(dt.Rows[i]["Cost_Diff_Line"].ToString()) + "'>" + Math.Abs(ConvertToFloat(dt.Rows[i]["Cost_Diff_Line"].ToString())) + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Cost_SAM_Line"].ToString() + "</td>");

                    StrRep.Append("</tr>");

                }

                if (dt.Rows[i]["ShiftRow"].ToString() == dt.Rows[i]["ShiftCount"].ToString())
                {
                    int cospan = 5;

                    StrRep.Append("<tr  style='background-color: #c0c0c0; border-bottom: solid 1px #000000;font-weight: bold;' >");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;padding-right:15px;' colspan=" + cospan + ">" + dt.Rows[i]["Shift"].ToString() + " Total </td>");

                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["SMV_Shift"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Act_OP_Shift"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["DR_MP_Shift"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["DR_GW_Min_Shift"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;color: red;'>" + dt.Rows[i]["Target_@_193_Shift"].ToString() + "</td>");
                    //StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Target_Given_Shift"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["OutPut_Shift"].ToString() + "</td>");
                    // StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["OutPut_Shift"].ToString() + "</td>");
                    //StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Lost_Pcs_Shift"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;" + SetColor(dt.Rows[i]["Lost_Pcs_Shift"].ToString()) + "'>" + Math.Abs(ConvertToFloat(dt.Rows[i]["Lost_Pcs_Shift"].ToString())) + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Min_Produce_Shift"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Min_Available_Shift"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;color: red;' >" + dt.Rows[i]["Target_Eff_@193_Shift"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Efficiency_Shift"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Target_CostPcs_Shift"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Total_CostPcs_Shift"].ToString() + "</td>");
                    // StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Cost_Diff_Shift"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;" + SetColor(dt.Rows[i]["Cost_Diff_Shift"].ToString()) + "'>" + Math.Abs(ConvertToFloat(dt.Rows[i]["Cost_Diff_Shift"].ToString())) + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Cost_SAM_Shift"].ToString() + "</td>");
                    StrRep.Append("</tr>");

                }

                if (dt.Rows[i]["IEShiftRow"].ToString() == dt.Rows[i]["IEShiftCount"].ToString() && Dtype == 1
                    && dt.Rows[i]["Fixed_Count_OP"].ToString() != "0" && dt.Rows[i]["Fixed_Count_OP"].ToString() != "")
                {
                    StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;font-weight: bold;' >");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;padding-right:15px;' colspan=5>Fixed </td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'></td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Fixed_Count_OP"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'></td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'></td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;color: red;'></td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'></td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'></td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'></td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;color: red;'></td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'></td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'></td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'></td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'></td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'></td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'></td>");
                    StrRep.Append("</tr>");

                }

                if ((Convert.ToInt32(dt.Rows[i]["UnitCount"].ToString()) - (Convert.ToInt32(dt.Rows[i]["UnitShift"].ToString()))).ToString() == dt.Rows[i]["UnitRow"].ToString())
                {
                    StrRep.Append("<tr  style='background-color: #c0c0c0; border-bottom: solid 1px #000000;font-weight: bold;' >");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;padding-right:15px;' colspan=6>" + dt.Rows[i]["Premises"].ToString() + " Total </td>");

                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["SMV_Unit"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Act_OP_Unit"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["DR_MP_Unit"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["DR_GW_Min_Unit"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;color: red;'>" + dt.Rows[i]["Target_@_193_Unit"].ToString() + "</td>");
                    //StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Target_Given_Unit"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["OutPut_Unit"].ToString() + "</td>");
                    // StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["OutPut_Unit"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;" + SetColor(dt.Rows[i]["Lost_Pcs_Unit"].ToString()) + "'>" + Math.Abs(ConvertToFloat(dt.Rows[i]["Lost_Pcs_Unit"].ToString())) + "</td>");
                    //StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Lost_Pcs_Unit"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Min_Produce_Unit"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Min_Available_Unit"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;color: red;'>" + dt.Rows[i]["Target_Eff_@193_Unit"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Efficiency_Unit"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Target_CostPcs_Unit"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Total_CostPcs_Unit"].ToString() + "</td>");
                    //StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Cost_Diff_Unit"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;" + SetColor(dt.Rows[i]["Cost_Diff_Unit"].ToString()) + "'>" + Math.Abs(ConvertToFloat(dt.Rows[i]["Cost_Diff_Unit"].ToString())) + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Cost_SAM_Unit"].ToString() + "</td>");
                    StrRep.Append("</tr>");
                }

            }
            StrRep.Append("</tbody>");
            StrRep.Append("</table>");

            DataTable dt2 = ds.Tables[1];
            StringBuilder StrRep2 = new StringBuilder();
            StrRep2.Append("<table id='TblRemark' border='1' cellspacing='0' class='cell-border tblGD' cellpadding='3' bordercolor='#7e7e7e' style='font-size:12px;border-collapse: collapse;' >");
            StrRep2.Append("<thead>");
            StrRep2.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
            StrRep2.Append("<th style='text-align:left;' >Reason of Loss</th>");
            StrRep2.Append("<th style='text-align:right;' >Target</th>");
            StrRep2.Append("<th style='text-align:right;' >Output</th>");
            StrRep2.Append("<th style='text-align:right;' >Loss Pcs</th>");
            StrRep2.Append("</tr>");
            StrRep2.Append("</thead>");
            StrRep2.Append("<tbody>");
            decimal PlanQty = 0, outpc = 0;
            for (int i = 0; i < dt2.Rows.Count; i++)
            {
                StrRep2.Append("<tr style='font-size: 10px'>");
                StrRep2.Append("<td style='text-align:Left;border-top: 1px;'>" + dt2.Rows[i]["Remark"].ToString() + "</td>");
                PlanQty += Convert.ToDecimal(dt2.Rows[i]["PlanQty"].ToString());
                outpc += Convert.ToDecimal(dt2.Rows[i]["Output"].ToString());
                StrRep2.Append("<td style='text-align:right;border-top: 1px;'>" + dt2.Rows[i]["PlanQty"].ToString() + "</td>");
                StrRep2.Append("<td style='text-align:right;border-top: 1px;'>" + dt2.Rows[i]["Output"].ToString() + "</td>");
                StrRep2.Append("<td style='text-align:right;border-top: 1px;" + SetColor(dt2.Rows[i]["LosPcs"].ToString()) + "'>" + Math.Abs(ConvertToFloat(dt2.Rows[i]["LosPcs"].ToString())) + "</td>");
                StrRep2.Append("</tr>");
            }
            StrRep2.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
            StrRep2.Append("<td style='text-align:Left;border-top: 1px;'><b>Grand Total</b></td>");
            StrRep2.Append("<td style='text-align:right;border-top: 1px;'>" + PlanQty + "</td>");
            StrRep2.Append("<td style='text-align:right;border-top: 1px;'>" + outpc + "</td>");
            StrRep2.Append("<td style='text-align:right;border-top: 1px;" + SetColor((PlanQty - outpc).ToString()) + "'>" + Math.Abs(ConvertToFloat((PlanQty - outpc).ToString())) + "</td>");
            StrRep2.Append("</tr>");
            StrRep2.Append("</tbody>");
            StrRep2.Append("</table>");


            StrRep3.Append("<table>");
            StrRep3.Append("<tr>");
            StrRep3.Append("<td rowspan=2 style='vertical-align: top;'>");
            StrRep3.Append(StrRep.ToString());
            StrRep3.Append("</td>");
            StrRep3.Append("<td style='vertical-align: top;'>");
            StrRep3.Append(StrRep2.ToString());
            StrRep3.Append("</td>");
            StrRep3.Append("</tr>");

            StrRep3.Append("<tr>");
            StrRep3.Append("<td> <div id='chart2b' style='width: 200px; height: 450px;' ></div>");
            StrRep3.Append("</td>");
            StrRep3.Append("</tr>");

            StrRep3.Append("</table>");
        }
        catch { }

        return StrRep3.ToString();
    }


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string DOPReportNew(DataTable ds, string FDate, string TDate, string Dept)
    {
        DataTable dt = ds;//.Tables[0];

        StringBuilder StrRep = new StringBuilder();
        StringBuilder StrRep3 = new StringBuilder();
        try
        {
            string header = "";
            string header1 = "";
            if (dt.Rows.Count > 0)
            {
                header = "              Planning : " + dt.Rows[0]["PlanningPer"].ToString() + "%";
                header1 = " Factory: " + dt.Rows[0]["Premises"].ToString() + "";
                // StrRep.Append("<div style='Font-size:14px;' ><b>" + FDate + "    " + header1 + "</b><span style='float: right;'><b>" + header + "</b></span></div>");
                StrRep.Append("<table style='width:100%;font-weight:bold;font-size: 14px;' ><tr><td>" + FDate + "</td> <td>Factory : " + dt.Rows[0]["Premises"].ToString() + "</td> <td>Planning : " + dt.Rows[0]["PlanningPer"].ToString() + "%,</td> <td> Efficiency : " + dt.Rows[0]["Efficiency_Shift"].ToString() + "%</td></tr></table>");
            }

            StrRep.Append("<table id='Tblmain' border='1' cellspacing='0' class='cell-border tblGD' cellpadding='3' bordercolor='#7e7e7e' style='font-size:12px;border-collapse: collapse;width:1000px;' >");
            StrRep.Append("<thead>");
            //StrRep.Append("<tr>");
            //StrRep.Append("<th style='font-weight:bold;text-align:right;' colspan=23 > DOP Report -Sewing  </th>");
            //StrRep.Append("</tr>");

            StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
            StrRep.Append("<th style='text-align:left;width:20px;font-size:13px;' rowspan='2' ></th>");
            StrRep.Append("<th style='text-align:left;font-size:13px;'  rowspan='2'  >Line</th>");

            StrRep.Append("<th style='text-align:left;font-size:13px;'  rowspan='2' >Style(FR Style)</th>");
            StrRep.Append("<th style='text-align:left;font-size:13px;'  rowspan='2' >Desc</th>");
            //            StrRep.Append("<th style='text-align:left;font-size:13px;'  rowspan='2'  >  SAM </th>");
            StrRep.Append("<th style='text-align:left;font-size:13px;'  rowspan='2'  >  Work Hours </th>");
            StrRep.Append("<th style='text-align:left;font-size:13px;'  rowspan='2'  >  OT Hours </th>");

            StrRep.Append("<th style='text-align:right;font-size:13px;' rowspan='2'  >  Actual Tailor</th>");
            StrRep.Append("<th style='text-align:right;font-size:13px;' rowspan='2'  >  Actual Helper</th>");

            StrRep.Append("<th style='text-align:right;font-size:13px;' rowspan='2'  >  Target Pcs</th>");
            StrRep.Append("<th style='text-align:right;font-size:13px;' rowspan='2'  >  Output Pcs</th>");

            StrRep.Append("<th style='text-align:right;font-size:13px;' rowspan='2' > Variance </th>");
            StrRep.Append("<th style='text-align:left;font-size:13px;'  rowspan='2' > #Run Day</th>");

            StrRep.Append("<th style='text-align:right;font-size:13px;width:60px'  rowspan='2' >  Target<br/> Eff.<br/> Given by<br/> IE </th>");
            StrRep.Append("<th style='text-align:right;font-size:13px;width:60px'  rowspan='2' >  Actual <br/> Efficiency </th>");

            StrRep.Append("<th style='text-align:right;font-size:13px;'  rowspan='2'  >  Lost Eff.</th>");
            StrRep.Append("<th style='text-align:right;font-size:13px;'  rowspan='2'  >  Line Cost</th>");
            StrRep.Append("<th style='text-align:right;font-size:13px;' rowspan='2' > Lost Revenue </th>");


            StrRep.Append("<th style='text-align:left;font-size:13px;' rowspan='2'  >  Remark </th>");
            StrRep.Append("<th style='text-align:left;font-size:13px;' rowspan='2'  >  Ex-Factory(Min) </th>");
            StrRep.Append("</tr>");

            StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");



            //StrRep.Append("<th style='text-align:right;font-size:13px;width:60px' >  Target </th>");
            //StrRep.Append("<th style='text-align:right;font-size:13px;width:60px' >  Actual </th>");

            StrRep.Append("</tr>");

            StrRep.Append("</thead>");
            StrRep.Append("<tbody>");

            float ActOP = 0, DRMP = 0, DRGW = 0, Target = 0, OutPcs = 0, LostPcs = 0, MinProduce = 0, MinAvailable = 0, MultiLine = 0, Dtype = 0, Revenue = 0;

            if (Dept.ToUpper() == "SEWING")
                Dtype = 1;

            int Cnt = 1;
            var OtherCostNarration = "";
            decimal TotalPlanQty = 0;
            decimal TotalPlanDays = 0;
            decimal TotalActOP = 0;
            decimal TotalHelper = 0;
            decimal TotalPlanOP = 0;
            decimal TotalTargetPCS = 0;
            decimal TotalActOutPCS = 0;
            decimal TotalTarEff = 0;
            decimal TotalActEff = 0;
            decimal TotalRevenue = 0;
            decimal TotalLineCost = 0;
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataView Dv = dt.DefaultView;
                Dv.RowFilter = " LineCount > 1 and LineRow = 1 ";

                //if (i == 0 && dt.Rows[i]["Premises"].ToString().Trim() == "RC17/22" && dt.Rows[i]["Shift"].ToString().Trim() == "Knits-389")
                //{
                //    StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;font-weight: bold;' >");
                //    StrRep.Append("<td style='text-align:left;border-top: 1px;' colspan=20 >RC17/22 (1st Floor)</td>");
                //    StrRep.Append("</tr>");
                //}

                if (dt.Rows[i]["UnitRow"].ToString() == "1")
                {
                    StrRep.Append("<tr style='background-color: white; border-bottom: solid 1px #000000;font-weight: bold;' >");
                    StrRep.Append("<td style='text-align:left;border-top: 1px;' colspan=19 >" + dt.Rows[i]["Premises"].ToString() + "</td>");
                    StrRep.Append("</tr>");
                }


                StrRep.Append("<tr>");

                StrRep.Append("<td style='text-align:left;border-top: 1px;'>" + Cnt.ToString() + "</td>");

                if (dt.Rows[i]["UnitRow"].ToString() == "1")
                {
                    // + FixCnt + Dv.Count

                    int FixCnt = (dt.Rows[i]["Fixed_Count_OP"].ToString() != "0" && dt.Rows[i]["Fixed_Count_OP"].ToString() != "") ? 1 : 0;
                    // StrRep.Append("<td style='text-align:left;border-top: 1px;' RowSpan='" + (Convert.ToInt32(dt.Rows[i]["UnitCount"].ToString())) + "' >" + dt.Rows[i]["Premises"].ToString() + "</td>");

                }

                TotalPlanDays += Convert.ToDecimal(dt.Rows[i]["PlanDays"].ToString());
                TotalPlanQty += Convert.ToDecimal(dt.Rows[i]["TotalPlanQty"].ToString());


                TotalActOP += Convert.ToDecimal(dt.Rows[i]["Act OP"].ToString());
                TotalHelper += Convert.ToDecimal(dt.Rows[i]["helper"].ToString());
                TotalPlanOP += Convert.ToDecimal(dt.Rows[i]["No_Of_Operator"].ToString());
                TotalTargetPCS += Convert.ToDecimal(dt.Rows[i]["Target @"].ToString());
                TotalActOutPCS += Convert.ToDecimal(dt.Rows[i]["Out Pcs"].ToString());
                TotalTarEff = Convert.ToDecimal((dt.Rows[i]["Target_Eff_Shift"].ToString() == "" ? "0" : dt.Rows[i]["Target_Eff_Shift"].ToString()));
                TotalActEff = Convert.ToDecimal((dt.Rows[i]["Efficiency_Shift"].ToString() == "" ? "0" : dt.Rows[i]["Efficiency_Shift"].ToString()));
                //TotalActEff = Convert.ToDecimal((dt.Rows[i]["Planning_Eff_Shift"].ToString() == "" ? "0" : dt.Rows[i]["Planning_Eff_Shift"].ToString()));

                TotalRevenue += Convert.ToDecimal((dt.Rows[i]["Revenue"].ToString() == "" ? "0" : dt.Rows[i]["Revenue"].ToString()));
                TotalLineCost += Convert.ToDecimal((dt.Rows[i]["Total Cost"].ToString() == "" ? "0" : dt.Rows[i]["Total Cost"].ToString()));


                DataView DvShift = dt.DefaultView;
                DvShift.RowFilter = " LineCount > 1 and LineRow = 1 and Shift ='" + dt.Rows[i]["Shift"].ToString() + "' ";

                //  if (dt.Rows[i]["ShiftRow"].ToString() == "1")
                //       StrRep.Append("<td style='text-align:left;border-top: 1px;' RowSpan='" + (Convert.ToInt32(dt.Rows[i]["ShiftCount"].ToString()) + DvShift.Count) + "' >" + dt.Rows[i]["Shift"].ToString() + "</td>");

                StrRep.Append("<td style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["Line_no"].ToString() + "</td>");

                //if (dt.Rows[i]["StyleRow"].ToString() == "1")
                //    StrRep.Append("<td style='text-align:left;border-top: 1px;' RowSpan='" + dt.Rows[i]["StyleCount"].ToString() + "' >" + dt.Rows[i]["StyleNo"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:left;border-top: 1px;' >" + dt.Rows[i]["StyleNo"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:left;border-top: 1px;' >" + dt.Rows[i]["Description"].ToString() + "</td>");
                //StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + ((dt.Rows[i]["SMV"].ToString() == "" || dt.Rows[i]["SMV"].ToString() == "0") ? "" : Convert.ToSingle(dt.Rows[i]["SMV"].ToString()).ToString("#####.00")) + "</td>");

                StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + Convert.ToSingle(dt.Rows[i]["WH_Hrs"].ToString()).ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + Convert.ToSingle(dt.Rows[i]["OT_Hrs"].ToString()).ToString() + "</td>");

                StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + Convert.ToSingle(dt.Rows[i]["Act OP"].ToString()).ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + Convert.ToSingle(dt.Rows[i]["helper"].ToString()).ToString() + "</td>");

                StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + Convert.ToSingle(dt.Rows[i]["Target @"].ToString()).ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + Convert.ToSingle(dt.Rows[i]["Out pcs"].ToString()).ToString() + "</td>");

                var Style = "";
                if (ConvertToFloat(dt.Rows[i]["Target @"].ToString()) > 0)
                {
                    if (ConvertToFloat(dt.Rows[i]["Lost Pcs"].ToString()) > 0)
                    {
                        Style = "color: red;";
                        StrRep.Append("<td style='text-align:right;border-top: 1px;" + Style + "'" + SetColor(dt.Rows[i]["Lost Pcs"].ToString()) + "'>-" + Math.Abs((ConvertToFloat(dt.Rows[i]["Lost Pcs"].ToString()) < 0 ? 0 : ConvertToFloat(dt.Rows[i]["Lost Pcs"].ToString()))) + "</td>");
                    }
                    else
                    {
                        Style = "color: green;";
                        StrRep.Append("<td style='text-align:right;border-top: 1px;" + Style + "'" + SetColor(dt.Rows[i]["Lost Pcs"].ToString()) + "'>" + Math.Abs(ConvertToFloat(dt.Rows[i]["Lost Pcs"].ToString())) + "</td>");
                    }
                }
                else
                {
                    StrRep.Append("<td style='text-align:right;border-top: 1px;" + Style + "'" + SetColor(dt.Rows[i]["Lost Pcs"].ToString()) + "'> </td>");
                }

                StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + ((dt.Rows[i]["Days"].ToString() == "" || dt.Rows[i]["Days"].ToString() == "0") ? "" : dt.Rows[i]["Days"].ToString()) + "</td>");

                StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + ((dt.Rows[i]["Target Eff"].ToString() == "" || dt.Rows[i]["Target Eff"].ToString() == "0") ? "" : Convert.ToSingle(dt.Rows[i]["Target Eff"].ToString()).ToString("#####")) + "</td>");

                StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + ((dt.Rows[i]["Efficiency"].ToString() == "" || dt.Rows[i]["Efficiency"].ToString() == "0") ? "" : Convert.ToSingle(dt.Rows[i]["Efficiency"].ToString()).ToString()) + "</td>");


                if (CommonModule.ConvertStringToFloat(dt.Rows[i]["Target Eff"].ToString()) > CommonModule.ConvertStringToFloat(dt.Rows[i]["Efficiency"].ToString()))
                {
                    Style = "color: red;";
                    StrRep.Append("<td style='text-align:right;border-top: 1px;" + Style + "' >-" + Math.Abs((CommonModule.ConvertStringToFloat(dt.Rows[i]["Target Eff"].ToString()) - CommonModule.ConvertStringToFloat(dt.Rows[i]["Efficiency"].ToString()))) + "</td>");
                }
                else
                {
                    Style = "color: green;";
                    StrRep.Append("<td style='text-align:right;border-top: 1px;" + Style + "' >" + Math.Abs((CommonModule.ConvertStringToFloat(dt.Rows[i]["Target Eff"].ToString()) - CommonModule.ConvertStringToFloat(dt.Rows[i]["Efficiency"].ToString()))) + "</td>");
                }
                StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Total Cost"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;" + Style + "'> " + dt.Rows[i]["Revenue"].ToString() + "</td>");


                //string Seurl = "/Production/Report/ProductionDetails_IE/DefaultPopup.aspx?UserControlID=1&Key_Number=" + dt.Rows[i]["Act_KeyNo"].ToString() + "&Department=SEWING&IE=1&Buyer=0&ItemDesc=&CostShow=0&MainKey=1&LineNo=" + dt.Rows[i]["Line_no"].ToString();
                //StrRep.Append("<td style='text-align:right;border-top: 1px;'> ");
                //StrRep.Append("  <a herf=\"#\" onClick=\"javascript:window.open('" + Seurl + "','mywi2ndow','width=800,height=700,scrollbars=1')\"><u>" + dt.Rows[i]["CumProd"].ToString() + "</u> </a>  ");
                //StrRep.Append(" </td> ");


                StrRep.Append("<td style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["Remark"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:left;border-top: 1px;'>" + CommonModule.ConvertStringToDate(dt.Rows[i]["Min_First_Delivery_Date"].ToString()).ToString("dd-MMM-yyyy") + "</td>");

                StrRep.Append("</tr>");


                if (dt.Rows[i]["LineRow"].ToString() != "1")
                {
                    ActOP = 0;
                    DRMP = 0;
                    DRGW = 0;
                    Target = 0;
                    OutPcs = 0;
                    LostPcs = 0;
                    MinProduce = 0;
                    MinAvailable = 0;
                    Revenue = 0;
                }

                ActOP += ConvertFloat(dt.Rows[i]["Act OP"].ToString());
                DRMP += ConvertFloat(dt.Rows[i]["DR MP"].ToString());
                DRGW += ConvertFloat(dt.Rows[i]["DR GW (Min)"].ToString());
                Target += ConvertFloat(dt.Rows[i]["Target @"].ToString());
                OutPcs = ConvertFloat(dt.Rows[i]["Out Pcs"].ToString());
                LostPcs = ConvertFloat(dt.Rows[i]["Lost Pcs"].ToString());
                MinProduce = ConvertFloat(dt.Rows[i]["Min Produce"].ToString());
                MinAvailable = ConvertFloat(dt.Rows[i]["Min Available"].ToString());
                Revenue = ConvertFloat(dt.Rows[i]["Revenue"].ToString());




                if (dt.Rows[i]["IEShiftRow"].ToString() == dt.Rows[i]["IEShiftCount"].ToString() && Dtype == 1
                    && dt.Rows[i]["Fixed_Count_OP"].ToString() != "0" && dt.Rows[i]["Fixed_Count_OP"].ToString() != "")
                {
                    TotalActOP += Convert.ToDecimal(dt.Rows[i]["Fixed_Count_OP"].ToString()); //ConvertFloat(dt.Rows[i]["Fixed_Count_OP"].ToString());
                    TotalHelper += Convert.ToDecimal(dt.Rows[i]["Fixed_Count_HL"].ToString());
                    StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;font-weight: bold;' >");
                    StrRep.Append("<td style='text-align:left;border-top: 1px;'></td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;padding-right:15px;' colspan=3>Fixed </td>");//5
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'></td>");

                    StrRep.Append("<td style='text-align:right;border-top: 1px;'></td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Fixed_Count_OP"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Fixed_Count_HL"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'></td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'></td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'></td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'></td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;color: red;'></td>");


                    StrRep.Append("<td style='text-align:right;border-top: 1px;'></td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'></td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'></td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'></td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'></td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;color: red;'></td>");
                    StrRep.Append("</tr>");
                }

                if (dt.Rows[i]["IEShiftRow"].ToString() == dt.Rows[i]["IEShiftCount"].ToString() && Dtype == 1)
                {
                    StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;font-weight: bold;' >");

                    StrRep.Append("<td style='text-align:left;border-top: 1px;'></td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;padding-right:15px;' colspan=3>Total </td>");//5
                    StrRep.Append("<td style='text-align:left;border-top: 1px;'></td>");
                    StrRep.Append("<td style='text-align:left;border-top: 1px;'></td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + (TotalActOP == 0 ? "" : TotalActOP.ToString()) + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + (TotalHelper == 0 ? "" : TotalHelper.ToString()) + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + (TotalTargetPCS == 0 ? "" : TotalTargetPCS.ToString()) + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + (TotalActOutPCS == 0 ? "" : TotalActOutPCS.ToString()) + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + Math.Abs((TotalTargetPCS - TotalActOutPCS)) + "</td>");

                    StrRep.Append("<td style='text-align:left;border-top: 1px;'></td>");
                    StrRep.Append("<td style='text-align:left;border-top: 1px;'></td>");
                    StrRep.Append("<td style='text-align:left;border-top: 1px;'></td>");
                    StrRep.Append("<td style='text-align:left;border-top: 1px;'></td>");

                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + (TotalLineCost == 0 ? "" : TotalLineCost.ToString()) + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + (TotalRevenue == 0 ? "" : TotalRevenue.ToString()) + "</td>");

                    StrRep.Append("<td style='text-align:right;border-top: 1px;'></td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'></td>");


                    StrRep.Append("</tr>");

                    TotalPlanQty = 0;
                    TotalPlanDays = 0;
                    TotalActOP = 0;
                    TotalPlanOP = 0;
                    TotalTargetPCS = 0;
                    TotalActOutPCS = 0;
                    TotalTarEff = 0;
                    TotalActEff = 0;
                    TotalRevenue = 0;
                    TotalHelper = 0;
                    TotalLineCost = 0;
                    Cnt = 0;
                    if (dt.Rows[i]["Premises"].ToString().Trim() == "RC17/22" && dt.Rows[i]["Shift"].ToString().Trim() == "Knits-389")
                    {
                        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;font-weight: bold;' >");
                        StrRep.Append("<td style='text-align:left;border-top: 1px;' colspan=20>RC17/22 (2nd Floor)</td>");
                        StrRep.Append("</tr>");
                    }
                }

                Cnt++;

                if ((Convert.ToInt32(dt.Rows[i]["UnitCount"].ToString()) - (Convert.ToInt32(dt.Rows[i]["UnitShift"].ToString()))).ToString() == dt.Rows[i]["UnitRow"].ToString())
                {
                    StrRep.Append("<tr  style='background-color: #c0c0c0; border-bottom: solid 1px #000000;font-weight: bold;' >");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;padding-right:15px;' colspan=4>" + dt.Rows[i]["Premises"].ToString() + " Total </td>");//6

                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["SMV_Unit"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'> </td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["DR_MP_Unit"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Act_OP_Unit"].ToString() + "</td>");

                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Total_Cost_Shift"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["DR_GW_Min_Unit"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Target_@_193_Unit"].ToString() + "</td>");
                    //StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Target_Given_Unit"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["OutPut_Unit"].ToString() + "</td>");
                    // StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["OutPut_Unit"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;color: red;" + SetColor(dt.Rows[i]["Lost_Pcs_Unit"].ToString()) + "'>" + Math.Abs((ConvertToFloat(dt.Rows[i]["Lost_Pcs_Unit"].ToString()) > 0 ? 0 : ConvertToFloat(dt.Rows[i]["Lost_Pcs_Unit"].ToString()))) + "</td>");
                    //StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Lost_Pcs_Unit"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'></td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Min_Produce_Unit"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Min_Available_Unit"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Target_Eff_@193_Unit"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Efficiency_Unit"].ToString() + "</td>");
                    //StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Target_CostPcs_Unit"].ToString() + "</td>");
                    //StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Total_CostPcs_Unit"].ToString() + "</td>");
                    ////StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Cost_Diff_Unit"].ToString() + "</td>");
                    //StrRep.Append("<td style='text-align:right;border-top: 1px;" + SetColor(dt.Rows[i]["Cost_Diff_Unit"].ToString()) + "'>" + Math.Abs(ConvertToFloat(dt.Rows[i]["Cost_Diff_Unit"].ToString())) + "</td>");
                    //StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Cost_SAM_Unit"].ToString() + "</td>");
                    StrRep.Append("</tr>");
                }
            }

            StrRep.Append("</tbody>");
            //StrRep.Append("</table><div style='text-align: right;font-weight: bold;' >" + OtherCostNarration + "</div>");
            StrRep.Append("</table><div style='text-align: right;font-weight: bold;' >* As Per Salary<br/>** Manual Target<br/>***As Per Salary</div>");

            //DataTable dt2 = ds.Tables[1];
            //StringBuilder StrRep2 = new StringBuilder();
            //StrRep2.Append("<table id='TblRemark' border='1' cellspacing='0' class='cell-border tblGD' cellpadding='3' bordercolor='#7e7e7e' style='font-size:12px;border-collapse: collapse;' >");
            //StrRep2.Append("<thead>");
            //StrRep2.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
            //StrRep2.Append("<th style='text-align:left;' >Reason of Loss</th>");
            //StrRep2.Append("<th style='text-align:right;' >Target</th>");
            //StrRep2.Append("<th style='text-align:right;' >Output</th>");
            //StrRep2.Append("<th style='text-align:right;' >Loss Pcs</th>");
            //StrRep2.Append("</tr>");
            //StrRep2.Append("</thead>");
            //StrRep2.Append("<tbody>");
            //decimal PlanQty = 0, outpc = 0;
            //for (int i = 0; i < dt2.Rows.Count; i++)
            //{
            //    StrRep2.Append("<tr style='font-size: 10px'>");
            //    StrRep2.Append("<td style='text-align:Left;border-top: 1px;'>" + dt2.Rows[i]["Remark"].ToString() + "</td>");
            //    PlanQty += Convert.ToDecimal(dt2.Rows[i]["PlanQty"].ToString());
            //    outpc += Convert.ToDecimal(dt2.Rows[i]["Output"].ToString());
            //    StrRep2.Append("<td style='text-align:right;border-top: 1px;'>" + dt2.Rows[i]["PlanQty"].ToString() + "</td>");
            //    StrRep2.Append("<td style='text-align:right;border-top: 1px;'>" + dt2.Rows[i]["Output"].ToString() + "</td>");
            //    StrRep2.Append("<td style='text-align:right;border-top: 1px;" + SetColor(dt2.Rows[i]["LosPcs"].ToString()) + "'>" + Math.Abs(ConvertToFloat(dt2.Rows[i]["LosPcs"].ToString())) + "</td>");
            //    StrRep2.Append("</tr>");
            //}
            //StrRep2.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
            //StrRep2.Append("<td style='text-align:Left;border-top: 1px;'><b>Grand Total</b></td>");
            //StrRep2.Append("<td style='text-align:right;border-top: 1px;'>" + PlanQty + "</td>");
            //StrRep2.Append("<td style='text-align:right;border-top: 1px;'>" + outpc + "</td>");
            //StrRep2.Append("<td style='text-align:right;border-top: 1px;" + SetColor((PlanQty - outpc).ToString()) + "'>" + Math.Abs(ConvertToFloat((PlanQty - outpc).ToString())) + "</td>");
            //StrRep2.Append("</tr>");
            //StrRep2.Append("</tbody>");
            //StrRep2.Append("</table>");


            StrRep3.Append("<table>");
            StrRep3.Append("<tr>");
            StrRep3.Append("<td rowspan=2 style='vertical-align: top;'>");
            StrRep3.Append(StrRep.ToString());
            StrRep3.Append("</td>");
            //StrRep3.Append("<td style='vertical-align: top;'>");
            //StrRep3.Append(StrRep2.ToString());
            //StrRep3.Append("</td>");
            StrRep3.Append("</tr>");

            //StrRep3.Append("<tr>");
            //StrRep3.Append("<td> <div id='chart2b' style='width: 200px; height: 450px;' ></div>");
            //StrRep3.Append("</td>");
            //StrRep3.Append("</tr>");

            StrRep3.Append("</table>");
        }
        catch
        {
        }

        return StrRep3.ToString();
    }


    public static string SetColor(string Value)
    {
        float Curr = ConvertToFloat(Value);
        if (Curr < 0)
        {
            return "color: green;";
        }
        else
            return "color: red;";

    }

}