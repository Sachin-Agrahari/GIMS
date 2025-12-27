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

public partial class Production_Report_Master_Chart_Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        string LoginCompCode = "", LoginCompname = "", LoginUserName = "", Company = "", Factory = "", SoftUserName = "", CompanyUnit = ""
            , PurchaseType = "2", compname = "", UserId = "0", MatType = "F";
        if (Session["CookieConnection"] != null)
        {
            LoginCompCode = Session["CookieConnection"].ToString();
            LoginCompname = System.Net.Dns.GetHostName() + "-" + Request.UserHostAddress;
            Company = Session["CompanyID"].ToString();
            Factory = Session["PrmisesID"].ToString();
            SoftUserName = Session["LoginName"].ToString();
            LoginUserName = Environment.UserName;// System.Security.Principal.WindowsIdentity.GetCurrent().Name;

            compname = Session["CompanyName"].ToString();
            CompanyUnit = Session["CompanyUnit"].ToString();
            UserId = Session["UID"].ToString();

            if (Request.QueryString["PurchaseType"] != null)
                PurchaseType = Request.QueryString["PurchaseType"].ToString();

            if (Request.QueryString["MatType"] != null)
                MatType = Request.QueryString["MatType"].ToString();
        }


        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + LoginCompCode + "','" + LoginCompname + "','" + LoginUserName + "','" + Company + "' ,'" + Factory + "','" + SoftUserName + "' ,'" + PurchaseType + "' ,'" + UserId + "','" + MatType + "','" + compname + "' ,'" + CompanyUnit + "'  );", true);


    }

    #region Bind: DropDown
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindDropDown(string FromDate, string ToDate, string Buyer, string Style, string Units, string PoprocessType, string Bind)
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = " Ol_BindMasterChart '" + FromDate + "','" + ToDate + "','" + Buyer + "','" + Style + "','" + Units + "','" + PoprocessType + "','" + Bind + "'";
            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon Commn = new CCommon();
                    Commn.DataId = dtrow["DataId"].ToString();
                    Commn.DataValue = dtrow["DataValue"].ToString();
                    details.Add(Commn);
                }
            }
        }
        return details.ToArray();
    }

    #endregion
    #region Classses
    public class CCommon
    {

        public string DataId { get; set; }
        public string DataValue { get; set; }
    }
    #endregion
    #region Bind:Report
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindReport(string FromDate, string ToDate, string Buyer, string Style, string Units, string PoprocessType, string Jobwork, string Bind, string RepType)
    {
        StringBuilder str = new StringBuilder();

        try
        {
            DataTable dt = new DataTable();
            DataTable dt2 = new DataTable();
            DataTable dt3 = new DataTable();
            // DataTable dtFabric = new DataTable();
            //  DataTable dtOrder = new DataTable();
            int ReportStart = 4;

            if (RepType == "1")
                ReportStart = 2;

            string strQuery = " Sp_MasterChart '" + FromDate + "','" + ToDate + "','" + Buyer + "','" + Style + "','" + Units + "','" + PoprocessType + "','" + Jobwork + "'";
            strQuery += " ,'" + Bind + "','" + RepType + "'";
            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strQuery);
            dt = ds.Tables[0];
            dt2 = ds.Tables[1];
            dt3 = ds.Tables[2];
            //dtFabric = ds.Tables[3];
            //dtOrder = ds.Tables[4];


            if (dt2.Rows[0][0].ToString() == "0")
            {
                str.Append(" <table id='TblReport' width='100%'  border='1' cellspacing='0' cellpadding='0'");
                str.Append("style='font: normal 11px Arial, Helvetica, sans-serif;border-collapse: collapse; border-bottom: solid;'>");

                str.Append("<tr>");
                str.Append("<td style='text-align:center;font-size:14px;width:50px;border:0'>" + dt2.Rows[0][1] + "</td>");

                str.Append("</tr>");
                str.Append("</table>");
                return str.ToString();
            }


            str.Append(" <table id='TblReport' width='100%'  border='1' cellspacing='0' cellpadding='0'");
            str.Append("style='font: normal 11px Arial, Helvetica, sans-serif;border-collapse: collapse; border-bottom: solid;'>");
            str.Append("<thead>");

            str.Append("<tr>");
            str.Append("<th style='text-align:left;font-size:11px;width:50px;border:0' colspan=3>Dated :- " + FromDate + " to " + ToDate + "</th>");
            str.Append("<th style='text-align:left;font-size:14px;width:50px;border:0' colspan=" + (int.Parse(dt2.Columns.Count.ToString()) - 3).ToString() + ">MASTER CHART OF GROUP FOR THE M/O</th>");
            str.Append("</tr>");

            if (RepType == "1")
            {
                str.Append("<tr style='background: #c7c7c7;'>");
                str.Append("<th style='text-align:center;font-size:12px;width:100px;' colspan=5> Particular </th>");
                str.Append("<th style='text-align:center;font-size:12px;width:50px;' colspan=6>Fabric</th>");
                var RemSoan = dt2.Columns.Count - 11;
                str.Append("<th style='text-align:center;font-size:12px;width:50px;' colspan=" + RemSoan + ">WIP</th>");
                str.Append("</tr>");
            }
            else
            {
                str.Append("<tr style='background: #c7c7c7;'>");
                str.Append("<th style='text-align:center;font-size:12px;width:100px;' colspan=3> Particular </th>");
                str.Append("<th style='text-align:center;font-size:12px;width:50px;' colspan=6>Fabric</th>");
                var RemSoan = dt2.Columns.Count - 9;
                str.Append("<th style='text-align:center;font-size:12px;width:50px;' colspan=" + RemSoan + ">WIP</th>");
                str.Append("</tr>");
            }

            str.Append("<tr style='background: #c7c7c7;'>");

            for (int c = ReportStart; c < dt2.Columns.Count; c++)
            {
                if (c < 13)
                {
                    if (dt2.Columns[c].DataType == typeof(string))
                        str.Append("<th style='text-align:left;font-size:12px;width:50px;'  >" + dt2.Columns[c].ColumnName + "</th>");
                    else
                        str.Append("<th style='text-align:right;font-size:12px;width:50px;'  >" + dt2.Columns[c].ColumnName + "</th>");
                }
                else
                {
                    str.Append("<th style='text-align:left;font-size:12px;width:150px;'  >" + dt2.Columns[c].ColumnName + "</th>");
                }
            }

            str.Append("</tr>");

            str.Append("</thead>");

            int BuyerCol = 0;
            int StyleCol = 0;
            int OrderUnit = 0;
            int Unit = 0;
            int Type = 0;
            int UOM = 0;
            int rspan = 0;
            string _Rowspan = "";

            for (int i = 0; i < dt2.Rows.Count; i++)
            {
                int FabRowSpan = 0;

                str.Append("<tr style='height:25px;'>");
                for (int c = ReportStart; c < dt2.Columns.Count; c++)
                {
                    if (c < 13)
                    {

                        DataTable dtFilter = new DataTable();
                        string ColumnName = dt2.Columns[c].ColumnName.Trim();

                        if ((ColumnName == "Buyer") && BuyerCol == 0)
                        {
                            string _sqlWhere = "Buyer = '" + dt2.Rows[i]["Buyer"] + "'";

                            DataView dv = new DataView(dt2);
                            dv.RowFilter = _sqlWhere;
                            dtFilter = dv.ToTable();
                            if (dtFilter.Rows.Count > 0)
                                BuyerCol = dtFilter.Rows.Count;

                            if (BuyerCol == 1)
                            {
                                str.Append("<td style='text-align:left;font-size: 12px;width:100px;' >" + dt2.Rows[i][dt2.Columns[c].ColumnName].ToString() + "</td>");
                            }
                            else
                            {
                                str.Append("<td style='text-align:left;font-size: 12px;width:100px;' rowspan=" + BuyerCol + " >" + dt2.Rows[i][dt2.Columns[c].ColumnName].ToString() + "</td>");
                            }

                            BuyerCol--;
                        }
                        else
                        {
                            if (ColumnName == "Buyer")
                                BuyerCol--;
                        }

                        if ((ColumnName == "Style No.") && StyleCol == 0)
                        {
                            string _sqlWhere = "Buyer = '" + dt2.Rows[i]["Buyer"] + "'";
                            _sqlWhere += " and Style = '" + dt2.Rows[i]["Style"] + "'";
                            DataView dv = new DataView(dt2);
                            dv.RowFilter = _sqlWhere;
                            dtFilter = dv.ToTable();
                            if (dtFilter.Rows.Count > 0)
                                StyleCol = dtFilter.Rows.Count;

                            if (StyleCol == 1)
                            {
                                str.Append("<td style='text-align:left;font-size: 12px;width:80px;' >" + dt2.Rows[i][dt2.Columns[c].ColumnName].ToString() + "</td>");
                            }
                            else
                            {
                                str.Append("<td style='text-align:left;font-size: 12px;width:80px;' rowspan=" + StyleCol + " >" + dt2.Rows[i][dt2.Columns[c].ColumnName].ToString() + "</td>");
                            }

                            StyleCol--;
                        }
                        else
                        {
                            if (ColumnName == "Style No.")
                                StyleCol--;
                        }

                        if ((ColumnName == "Order Unit") && OrderUnit == 0)
                        {
                            string _sqlWhere = "KEY_NUMBER = '" + dt2.Rows[i]["KEY_NUMBER"] + "' and ";
                            _sqlWhere += "Style = '" + dt2.Rows[i]["Style"] + "' and ";
                            _sqlWhere += "[Order Unit] = '" + dt2.Rows[i]["Order Unit"] + "' ";

                            DataView dv = new DataView(dt2);
                            dv.RowFilter = _sqlWhere;
                            dtFilter = dv.ToTable();
                            if (dtFilter.Rows.Count > 0)
                                OrderUnit = dtFilter.Rows.Count;

                            if (OrderUnit == 1)
                            {
                                str.Append("<td style='text-align:left;font-size: 12px;width:80px;' >" + dt2.Rows[i][dt2.Columns[c].ColumnName].ToString() + "</td>");
                                str.Append("<td style='text-align:right;font-size: 12px;width:80px;' >" + dtFilter.Compute("Sum([Order Qty])", "").ToString() + "</td>");
                            }
                            else
                            {
                                str.Append("<td style='text-align:left;font-size: 12px;width:80px;' rowspan=" + OrderUnit + " >" + dt2.Rows[i][dt2.Columns[c].ColumnName].ToString() + "</td>");
                                str.Append("<td style='text-align:right;font-size: 12px;width:80px;' rowspan=" + OrderUnit + " >" + dtFilter.Compute("Sum([Order Qty])", "").ToString() + "</td>");
                            }

                            OrderUnit--;
                        }
                        else
                        {
                            if (ColumnName == "Order Unit")
                                OrderUnit--;
                        }


                        //if (dt2.Columns[c].ColumnName == "Order Qty")
                        //    str.Append("<td style='text-align:left;font-size: 12px;width:100px;' >" + dt2.Rows[i][dt2.Columns[c].ColumnName].ToString() + "</td>");

                        if (dt2.Columns[c].ColumnName == "FOB in FCR")
                            str.Append("<td style='text-align:left;font-size: 12px;width:80px;' >" + dt2.Rows[i][dt2.Columns[c].ColumnName].ToString() + "</td>");


                        if ((ColumnName == "Unit") && Unit == 0)
                        {
                            string _sqlWhere = "KEY_NUMBER = '" + dt2.Rows[i]["KEY_NUMBER"] + "' and ";
                            _sqlWhere += "Style = '" + dt2.Rows[i]["Style"] + "' and ";
                            _sqlWhere += "Unit = '" + dt2.Rows[i]["Unit"] + "' and ";
                            _sqlWhere += "[Order Unit] = '" + dt2.Rows[i]["Order Unit"] + "' ";

                            DataView dv = new DataView(dt2);
                            dv.RowFilter = _sqlWhere;
                            dtFilter = dv.ToTable();
                            if (dtFilter.Rows.Count > 0)
                                Unit = dtFilter.Rows.Count;

                            if (Unit == 0)
                                Unit = 1;

                            if (Unit == 1)
                            {
                                str.Append("<td style='text-align:left;font-size: 12px;width:80px;' >" + dt2.Rows[i][dt2.Columns[c].ColumnName].ToString() + "</td>");
                            }
                            else
                            {
                                str.Append("<td style='text-align:left;font-size: 12px;width:80px;' rowspan=" + Unit + " >" + dt2.Rows[i][dt2.Columns[c].ColumnName].ToString() + "</td>");
                            }

                            Unit--;
                        }
                        else
                        {
                            if (ColumnName == "Unit")
                                Unit--;
                        }
                        //if (dt2.Columns[c].ColumnName == "Unit")
                        //    str.Append("<td style='text-align:left;font-size: 12px;width:100px;' >" + dt2.Rows[i][dt2.Columns[c].ColumnName].ToString() + "</td>");

                        if ((ColumnName == "Type") && Type == 0)
                        {
                            string _sqlWhere = "KEY_NUMBER = '" + dt2.Rows[i]["KEY_NUMBER"] + "' and ";
                            _sqlWhere += "Style = '" + dt2.Rows[i]["Style"] + "' and ";
                            _sqlWhere += "Unit = '" + dt2.Rows[i]["Unit"] + "' and ";
                            _sqlWhere += "Type = '" + dt2.Rows[i]["Type"] + "' and ";
                            _sqlWhere += "[Order Unit] = '" + dt2.Rows[i]["Order Unit"] + "' ";

                            DataView dv = new DataView(dt2);
                            dv.RowFilter = _sqlWhere;
                            dtFilter = dv.ToTable();
                            if (dtFilter.Rows.Count > 0)
                                Type = dtFilter.Rows.Count;

                            if (Type == 0)
                                Type = 1;

                            if (Type == 1)
                            {
                                str.Append("<td style='text-align:left;font-size: 12px;width:80px;' >" + dt2.Rows[i][dt2.Columns[c].ColumnName].ToString() + "</td>");
                            }
                            else
                            {
                                str.Append("<td style='text-align:left;font-size: 12px;width:80px;' rowspan=" + Type + " >" + dt2.Rows[i][dt2.Columns[c].ColumnName].ToString() + "</td>");
                            }

                            Type--;
                        }
                        else
                        {
                            if (ColumnName == "Type")
                                Type--;
                        }
                        //if (dt2.Columns[c].ColumnName.Trim() == "Type")
                        //    str.Append("<td style='text-align:left;font-size: 12px;width:100px;' >" + dt2.Rows[i][dt2.Columns[c].ColumnName].ToString() + "</td>");

                        if ((ColumnName == "UOM") && UOM == 0)
                        {
                            string _sqlWhere = "KEY_NUMBER = '" + dt2.Rows[i]["KEY_NUMBER"] + "' and ";
                            _sqlWhere += "Style = '" + dt2.Rows[i]["Style"] + "' and ";
                            _sqlWhere += "Unit = '" + dt2.Rows[i]["Unit"] + "' and ";
                            _sqlWhere += "Type = '" + dt2.Rows[i]["Type"] + "' and ";
                            _sqlWhere += "UOM = '" + dt2.Rows[i]["UOM"] + "' and ";
                            _sqlWhere += "[Order Unit] = '" + dt2.Rows[i]["Order Unit"] + "' ";

                            DataView dv = new DataView(dt2);
                            dv.RowFilter = _sqlWhere;
                            dtFilter = dv.ToTable();
                            if (dtFilter.Rows.Count > 0)
                                UOM = dtFilter.Rows.Count;

                            if (UOM == 0)
                                UOM = 1;

                            float Rcvd = float.Parse(dtFilter.Compute("Sum([Rcvd. Qty])", "").ToString() == "" ? "0" : dtFilter.Compute("Sum([Rcvd. Qty])", "").ToString());
                            float issue = float.Parse(dtFilter.Compute("Sum([Issued Qty])", "").ToString() == "" ? "0" : dtFilter.Compute("Sum([Issued Qty])", "").ToString());
                            float Bal = float.Parse(dtFilter.Compute("Sum([Bal. Qty])", "").ToString() == "" ? "0" : dtFilter.Compute("Sum([Bal. Qty])", "").ToString());
                            if (UOM == 1)
                            {
                                str.Append("<td style='text-align:left;font-size: 12px;width:70px;' >" + dt2.Rows[i][dt2.Columns[c].ColumnName].ToString() + "</td>");                                
                                str.Append("<td style='text-align:right;font-size: 12px;width:70px;' >" + Rcvd.ToString("#####") + "</td>");
                                str.Append("<td style='text-align:right;font-size: 12px;width:70px;' >" + issue.ToString("#####") + "</td>");
                                str.Append("<td style='text-align:right;font-size: 12px;width:70px;' >" + Bal.ToString("#####") + "</td>");
                            }
                            else
                            {
                                str.Append("<td style='text-align:left;font-size: 12px;width:70px;' rowspan=" + UOM + " >" + dt2.Rows[i][dt2.Columns[c].ColumnName].ToString() + "</td>");
                                str.Append("<td style='text-align:right;font-size: 12px;width:70px;' rowspan=" + UOM + " >" + Rcvd.ToString("#####") + "</td>");
                                str.Append("<td style='text-align:right;font-size: 12px;width:70px;' rowspan=" + UOM + "  >" + issue.ToString("#####") + "</td>");
                                str.Append("<td style='text-align:right;font-size: 12px;width:70px;' rowspan=" + UOM + "  >" + Bal.ToString("#####") + "</td>");
                            }

                            UOM--;
                        }
                        else
                        {
                            if (ColumnName == "UOM")
                                UOM--;
                        }

                    }
                    else
                    {
                        string _sqlWhere = "";
                        DataView dv = new DataView();

                        if (c == 13)
                        {
                            if (rspan < 1)
                            {
                                _sqlWhere = "KEY_NUMBER = '" + dt2.Rows[i]["KEY_NUMBER"] + "' and ";
                                _sqlWhere += "Style = '" + dt2.Rows[i]["Style"] + "' and ";
                                _sqlWhere += "[Order Unit] = '" + dt2.Rows[i]["Order Unit"] + "' ";

                                DataTable dtSpan = new DataTable();
                                dv = new DataView(dt2);
                                dv.RowFilter = _sqlWhere;
                                dtSpan = dv.ToTable();
                                if (dtSpan.Rows.Count > 0)
                                    rspan = dtSpan.Rows.Count;

                                if (rspan > 1)
                                    _Rowspan = " rowspan = " + rspan;
                                else
                                    _Rowspan = "";
                                --rspan;

                                FabRowSpan++;

                            }
                            else
                            {
                                --rspan;
                                _Rowspan = "";
                                FabRowSpan = 0;
                            }
                        }

                        if (FabRowSpan > 0)
                        {
                            string ColumnName = dt2.Columns[c].ColumnName.Trim();

                            _sqlWhere = "KEY_NUMBER = '" + dt2.Rows[i]["KEY_NUMBER"] + "' and ";
                            _sqlWhere += "Style = '" + dt2.Rows[i]["Style"] + "' and ";
                            _sqlWhere += "MainJob = '" + ColumnName + "' and ";
                            _sqlWhere += "[OrderUnit] = '" + dt2.Rows[i]["Order Unit"] + "' ";

                            DataTable dtFilter = new DataTable();
                            dv = new DataView(dt3);
                            dv.RowFilter = _sqlWhere;
                            dtFilter = dv.ToTable();

                            if (dtFilter.Rows.Count == 0)
                                str.Append("<td style='text-align:right;font-size: 12px;width:150px;' " + _Rowspan + " ></td>");
                            else
                            {
                                int PCont = 0;
                                string Prod = "";
                                foreach (DataRow row in dtFilter.Rows)
                                {
                                    if (PCont > 0)
                                        Prod += "<hr/>";
                                    Prod += " <div style='width:100%;height:20px' > ";
                                    Prod += " <span style='Float:left'>" + row["Compcode"] + "</span> ";
                                    Prod += " <span style='Float:right'>" + row["Qty"] + "</span> ";
                                    Prod += "</div> ";
                                    PCont++;
                                }
                                str.Append("<td style='text-align:left;font-size: 12px;width:150px;'  " + _Rowspan + "  >" + Prod + "</td>");

                            }

                        }

                    }
                }

                str.Append("</tr>");


            }

            str.Append("</table>");
        }
        catch { }

        return str.ToString();
    }

    #endregion
}