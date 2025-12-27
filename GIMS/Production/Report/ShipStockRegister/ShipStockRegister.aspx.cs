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

public partial class Production_Report_ShipStockRegister : System.Web.UI.Page
{
    static string ReportType = "0";
    protected void Page_Load(object sender, EventArgs e)
    {
        string Type = "0";
        if (Request.QueryString["Type"] != null)
            Type = Request.QueryString["Type"].ToString();



        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallMethod('" + Type + "');", true);

    }

    #region Bind Report
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindReport(string FromDate, string ToDate, string Company, string Party, string Type, string Opening)
    {
        string strbind = "", StrRep = "";
        DataSet dt = new DataSet();

        //strbind = "Sp_SurplusRegister '" + Company + "','01-Apr-2018','" + DateTime.Now.ToString("dd-MMM-yyyy") + "'";
        //SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strbind);

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            //strbind = "Ol_SpBindAccountBook '" + FromDate + "','" + ToDate + "','" + Company + "','" + Party + "',0";

            if (Type == "1")
                strbind = "Sp_SurplusRegister '" + Company + "','" + FromDate + "','" + ToDate + "'";
            else if (Type == "2")
                strbind = "Sp_ShipStockRegisterNew '" + Company + "','" + FromDate + "','" + ToDate + "','" + Opening + "'";
            else
                strbind = "Sp_ShipStockRegister_TExt '" + Company + "','" + FromDate + "','" + ToDate + "','" + Opening + "'";
          //  strbind = "Sp_ShipStockRegister_Close '" + Company + "','" + FromDate + "','" + ToDate + "','" + Opening + "'";
            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                if (Type == "1")
                    StrRep = GetSurplusReportString(dt, FromDate, ToDate);
                else
                    StrRep = GetReportString(dt, FromDate, ToDate, 1, Company);
            }
        }
        return StrRep;
    }
    #endregion

    #region Get Report String
    public static string GetReportString(DataSet ds, string FromDate, string ToDate, int Edit, string compcode)
    {
        DataTable dt = ds.Tables[0];

        StringBuilder StrRep = new StringBuilder();

        StrRep.Append("<table id='Tblmain'  border='1' cellspacing='0' class='cell-border tblGD' cellpadding='0' bordercolor='#7e7e7e' style='border-collapse: collapse;width:100%;' >");

        StrRep.Append("<thead>");
        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
        StrRep.Append("<th colspan='5' style='Font-size:bold;font-size:15px;'> DAILY STOCK REGISTER </h>");
        StrRep.Append("<th colspan='3' style='Font-size:bold;font-size:12px;'>" + FromDate.ToUpper() + " To " + ToDate.ToUpper() + " </h>");
        StrRep.Append("</tr>");

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;min-width:40px;' colspan=2 >NAME & ADDRESS</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;max-width:80px;' colspan=6> ");
        StrRep.Append(ds.Tables[1].Rows[0]["Addre"].ToString().ToUpper());
        StrRep.Append("</th>");
        StrRep.Append("</tr>");

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;min-width:40px;' colspan=3 >GST NO.</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;max-width:80px;' colspan=5 > ");
        StrRep.Append(ds.Tables[1].Rows[0]["GST_NO"].ToString().ToUpper());
        StrRep.Append("</th>");
        StrRep.Append("</tr>");

        //StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
        //StrRep.Append("<th style='text-align:Center;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;min-width:40px;' colspan=3 >PARTICULARS</th>");
        //StrRep.Append("<th style='text-align:Center;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;min-width:40px;' colspan=3 >WIP</th>");
        //StrRep.Append("<th style='text-align:Center;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;min-width:40px;' colspan=4 >DISPATCH</th>");
        //StrRep.Append("<th style='text-align:Center;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;min-width:40px;'  >STOCK </th>");
        //StrRep.Append("<th style='text-align:Center;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;min-width:40px;'  > </th>");
        //StrRep.Append("</tr>");

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;min-width:40px;'>S.NO</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;max-width:80px;'>DATE</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;max-width:200px;'>PARTICULARS  </th>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;max-width:60px;'>OPENING BALANCE </th>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;max-width:70px;'>QUANTITY PRODUCED  </th>");
        //StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;max-width:80px;'>Total Packed Goods </th>");
        StrRep.Append("<th style='text-align:Right;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;max-width:70px;'>SALE / TRANSFER </th>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;max-width:70px;'>CLOSING BALANCE </th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>INV.NO / REF. NO. </th>");
        StrRep.Append("</tr>");

        StrRep.Append("</thead>");
        StrRep.Append("<tbody>");
        int cnt = 0;
        float PackQty = 0;
        float ShipQty = 0;
        float BalQty = 0;

        float LastBal = 0;

        string desc = "";
        string RowSpan = "";
        string Date = "";

        string ChangeGroup = "";
        for (int i = 0; i < dt.Rows.Count; i++)
        {

            if (dt.Rows[i]["Chorddt"].ToString() != "Opening")
            {
                RowSpan = dt.Rows[i]["MaxRow"].ToString() == "1" ? "" : " rowspan='" + dt.Rows[i]["MaxRow"].ToString() + "'";

                StrRep.Append("<tr  style='height:25px;' >");
                if (dt.Rows[i]["Chorddt"].ToString() == "Opening")
                {
                    cnt = 0;
                    StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;' ></td>");
                    StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;' ><b>" + dt.Rows[i]["Chorddt"].ToString() + "</b></td>");
                }
                else
                {
                    int Rowno = ++cnt;
                    StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;' >" + Rowno + "</td>");
                    if (dt.Rows[i]["GroupRow"].ToString() == "1")
                        StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;' " + RowSpan + ">" + dt.Rows[i]["Chorddt"].ToString().ToUpper() + "</td>");
                    else
                        StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;display:none;' >" + dt.Rows[i]["Chorddt"].ToString().ToUpper() + "</td>");
                }

                StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["DESCRIPTION"].ToString() + "</td>");



                if (dt.Rows[i]["GroupRow"].ToString() == "1")
                {
                    StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;' " + RowSpan + ">" + LastBal + "</td>");
                    StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;' " + RowSpan + ">" + dt.Rows[i]["GroupPackQty"].ToString() + "</td>");
                    //  StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;' " + RowSpan + ">" + (LastBal + float.Parse(dt.Rows[i]["GroupPackQty"].ToString())) + "</td>");
                }
                else
                {
                    StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;display:none;' ></td>");
                    StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;display:none;' ></td>");
                    // StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;display:none;' ></td>");
                }



                if (dt.Rows[i]["DESCRIPTION"].ToString() == "TRANSFER TO SURPLUS")
                    BalQty = 0;

                PackQty = BalQty + float.Parse(dt.Rows[i]["PackQty"].ToString());
                // StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;' >" + dt.Rows[i]["PackQty"].ToString() + "</td>");
                // StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;' >" + PackQty.ToString() + "</td>");
                StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;' >" + dt.Rows[i]["ShipQty"].ToString() + "</td>");

                if (dt.Rows[i]["DESCRIPTION"].ToString() == "TRANSFER TO SURPLUS" || dt.Rows[i]["DESCRIPTION"].ToString() == "OPENING")
                {
                    if (dt.Rows[i]["GroupRow"].ToString() == "1")
                    {
                        StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;' >"
                            + ((LastBal + float.Parse(dt.Rows[i]["GroupPackQty"].ToString())) - float.Parse(dt.Rows[i]["GroupShipQty"].ToString())) + "</td>");
                    }
                    else
                        StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;display:none;' > </td>");
                }
                else
                {
                    StrRep.Append("<td style='text-align:right;font-size:12px;padding-right:2px;'>"
                          + (float.Parse(dt.Rows[i]["MaxPacking"].ToString()) - float.Parse(dt.Rows[i]["SumShip"].ToString())) + "</td>");
                }

                // else
                //    StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;display:none;' > </td>");

                //Commented BySanjay

                //if (dt.Rows[i]["GroupRow"].ToString() == "1")
                //{
                //    StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;' " + RowSpan + ">"
                //        + ((LastBal + float.Parse(dt.Rows[i]["GroupPackQty"].ToString())) - float.Parse(dt.Rows[i]["GroupShipQty"].ToString())) + "</td>");
                //}
                //else
                //    StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;display:none;' > </td>");

                if (Edit == 0)
                    StrRep.Append("<td style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["InvNo"].ToString() + "</td>");
                else
                {
                    StrRep.Append("<td style='text-align:left;font-size:12px;padding-left:2px;'>");
                    StrRep.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + compcode + "\",\"" + dt.Rows[i]["InvNo"].ToString()
                        + "\",\"" + dt.Rows[i]["Chorddt"].ToString() + "\",\"" + dt.Rows[i]["PackQty"].ToString() + "\",\"" + dt.Rows[i]["ShipQty"].ToString() + "\");'>");
                    StrRep.Append(" " + dt.Rows[i]["InvNo"].ToString() + "</a></td>");
                }

                StrRep.Append("</tr>");
            }

            BalQty = float.Parse(dt.Rows[i]["Bal"].ToString());
            LastBal = BalQty;

        }

        StrRep.Append("</tbody>");

        StrRep.Append("</table>");

        return StrRep.ToString();
    }
    #endregion
    #region Get Report String
    public static string GetSurplusReportString(DataSet ds, string FromDate, string ToDate)
    {
        DataTable dt = ds.Tables[2];

        StringBuilder StrRep = new StringBuilder();

        StrRep.Append("<table id='Tblmain'  border='1' cellspacing='0' class='cell-border tblGD' cellpadding='0' bordercolor='#7e7e7e' style='border-collapse: collapse;width:100%;' >");

        StrRep.Append("<thead>");
        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
        StrRep.Append("<th colspan='5' style='Font-size:bold;font-size:15px;'> SURPLUS GARMENT REGISTER </h>");
        StrRep.Append("<th colspan='3' style='Font-size:bold;font-size:12px;'>" + FromDate + " To " + ToDate + " </h>");
        StrRep.Append("</tr>");

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;min-width:40px;' colspan=2 >Name & Address</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;max-width:80px;' colspan=6> ");
        StrRep.Append(ds.Tables[1].Rows[0]["Addre"].ToString());
        StrRep.Append("</th>");
        StrRep.Append("</tr>");

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;min-width:40px;' colspan=2 >GST NO.</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;max-width:80px;' colspan=6 > ");
        StrRep.Append(ds.Tables[1].Rows[0]["GST_NO"].ToString());
        StrRep.Append("</th>");
        StrRep.Append("</tr>");

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;min-width:40px;'>S.No</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;max-width:80px;'>Date</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Inv. No.</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Particulars  </th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;max-width:30px;'>UOM</th>");

        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;max-width:50px;'>Quantity Received </th>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;max-width:50px;'>Quantity Issue </th>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;max-width:50px;'>Closing Balance</th>");


        StrRep.Append("</tr>");

        StrRep.Append("</thead>");
        StrRep.Append("<tbody>");
        int cnt = 0;
        float PackQty = 0;
        float ShipQty = 0;
        float BalQty = 0;
        string desc = "";

        for (int i = 0; i < dt.Rows.Count; i++)
        {

            StrRep.Append("<tr  style='height:25px;' >");
            if (dt.Rows[i]["Chorddt"].ToString() == "Opening")
            {
                cnt = 0;
                StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;' ></td>");
                StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;' ><b>" + dt.Rows[i]["Chorddt"].ToString() + "</b></td>");
            }
            else
            {

                int Rowno = ++cnt;
                StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;' >" + Rowno + "</td>");
                if (dt.Rows[i]["GroupRow"].ToString() == "1")
                    StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;' rowspan='" + dt.Rows[i]["MaxRow"].ToString() + "'>" + dt.Rows[i]["Chorddt"].ToString() + "</td>");
                else
                    StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;display:none;' >" + dt.Rows[i]["Chorddt"].ToString() + "</td>");
            }

            string URL_EmpDetail = "javascript:BindReport('" + dt.Rows[i]["Compcode"].ToString() + "','" + dt.Rows[i]["MinDate"].ToString()
                + "','" + dt.Rows[i]["Chorddt"].ToString() + "','" + dt.Rows[i]["Opening"].ToString() + "')";

            if (dt.Rows[i]["taxInvoice"].ToString() == "Y")
                StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'> " + dt.Rows[i]["InvNo"].ToString() + " </td>");
            else
                StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'><u><a herf=\"#\" onClick=\"" + URL_EmpDetail + "\"> " + dt.Rows[i]["InvNo"].ToString() + " </a></u></td>");

            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["DESCRIPTION"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>PCS</td>");

            PackQty = PackQty + float.Parse(dt.Rows[i]["RQty"].ToString()) - float.Parse((dt.Rows[i]["taxInvoice"].ToString() == "Y" ? dt.Rows[i]["ShipQty"].ToString() : "0")); ;
            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;' >" + dt.Rows[i]["RQty"].ToString() + "</td>");
            //  StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;' >" + PackQty.ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;' >" + (dt.Rows[i]["taxInvoice"].ToString() == "Y" ? dt.Rows[i]["ShipQty"].ToString() : "") + "</td>");

            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;' >" + dt.Rows[i]["bal"].ToString() + "</td>");
            //StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;' >" + PackQty + "</td>");

            //BalQty = float.Parse(dt.Rows[i]["RQty"].ToString());

            StrRep.Append("</tr>");

        }

        StrRep.Append("</tbody>");

        StrRep.Append("</table>");

        return StrRep.ToString();
    }
    #endregion

    #region Bind Company
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Company[] BindCompany(string Type)
    {
        List<Company> details = new List<Company>();
        DataTable dt = new DataTable();
        string str = " ";
        //if (Type=="1")
        //    str = "Select id Compcode,COMPANY N_Compcode from company where ShowInLoginForm = 1";
        //else
        str = "Select distinct N_Compcode, Compcode  from PREMISES where Work_Prod  ='Y' ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            Company GSTDet = new Company();
            GSTDet.Id = dtrow["Compcode"].ToString();
            GSTDet.CompanyName = dtrow["N_Compcode"].ToString();
            details.Add(GSTDet);
        }
        return details.ToArray();
    }
    public class Company
    {
        public string Id { get; set; }
        public string CompanyName { get; set; }
    }

    #endregion


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string SaveData(string InvNo, string DDate, string Compcode, string PackQty, string ShipQty, string chkProd, string chkShip, string chkCancel)
    {
        string str = " ";
        str = "Select count(*) from ol_ShipStockOpening where InvNo ='" + InvNo + "' and DDate= '" + DDate + "' and Compcode ='" + Compcode + "' ";
        str = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

        if (str != "0")
        {
            str = " update  ol_ShipStockOpening Set ";
            if (chkProd == "1")
                str += "  PackQty = " + PackQty;
            else
                str += "  PackQty = null";

            if (chkShip == "1")
                str += "  ,ShipQty = " + ShipQty + ",ShipTaken=1";
            else
                str += "  ,ShipQty = null" + ",ShipTaken=0";

            if (chkCancel == "1")
                str += "  ,Cancel = 1";
            else
                str += "  ,Cancel = 0";

            str += "  where InvNo ='" + InvNo + "' and DDate= '" + DDate + "' and Compcode ='" + Compcode + "' ";

            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        }
        else
        {
            if (chkShip == "1" || chkProd == "1" || chkCancel == "1")
            {
                str = "  insert into ol_ShipStockOpening(DDate,Compcode,Descript,Qty,InvNo,ShipQty,Packing,ShipTaken,Cancel) ";
                str += " values('" + DDate + "','" + Compcode + "','GARMENT',0,'" + InvNo + "'," + (chkShip == "1" ? ShipQty : "0") + "," + (chkProd == "1" ? PackQty : "0") + "," + chkShip + "," + chkCancel + ")  ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
            }
        }

        return str;
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommanClass[] GetEdit(string InvNo, string DDate, string Compcode)
    {
        List<CommanClass> details = new List<CommanClass>();
        DataTable dt = new DataTable();
        string str = " ";
        str = "Select ShipQty,isnull(Packing,0) Packing,ShipTaken,Cancel from ol_ShipStockOpening where InvNo ='" + InvNo + "' and DDate= '" + DDate + "' and Compcode ='" + Compcode + "' ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CommanClass _data = new CommanClass();
            _data.ShipQty = dtrow["ShipQty"].ToString();
            _data.Packing = dtrow["Packing"].ToString();
            _data.ShipTaken = dtrow["ShipTaken"].ToString();
            _data.Cancel = dtrow["Cancel"].ToString();
            details.Add(_data);
        }
        return details.ToArray();
    }
    public class CommanClass
    {
        public string ShipQty { get; set; }
        public string Packing { get; set; }
        public string ShipTaken { get; set; }
        public string Cancel { get; set; }
    }

    #region Bind Party
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Cparty[] BindParty(string FromDate, string ToDate, string Company)
    {
        List<Cparty> details = new List<Cparty>();
        DataTable dt = new DataTable();
        string str = "Ol_SpBindAccountBook '" + FromDate + "','" + ToDate + "','" + Company + "',0,1";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        Cparty GSTDet = new Cparty();
        GSTDet.Id = "0";
        GSTDet.Vendor = "";
        details.Add(GSTDet);

        foreach (DataRow dtrow in dt.Rows)
        {
            GSTDet = new Cparty();
            GSTDet.Id = dtrow["DataId"].ToString();
            GSTDet.Vendor = dtrow["DataValue"].ToString();
            details.Add(GSTDet);
        }
        return details.ToArray();
    }
    public class Cparty
    {
        public string Id { get; set; }
        public string Vendor { get; set; }
    }

    #endregion
    #region Bind Invoice Detail
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    //alert(Datatype);
    //                 alert(Vendor);
    //                 alert(CompCode);
    public static CInvoiceDet[] BindInvoiceDetail(string Datatype, string Vendor, string CompCode, string Tax_Invoice_No)
    {
        List<CInvoiceDet> details = new List<CInvoiceDet>();
        DataTable dt = new DataTable();
        string str = "";
        if (Datatype == "Fabric")
        {
            str = "Select Challanno,sum(isnull(Qty_issue*rate,0)+isnull(IGST_VAlue,0)+ isnull(SGST_VAlue,0)+isnull(CGST_VAlue,0) ) Amount";
            str += "  from issueF where Tax_Invoice_No='" + Tax_Invoice_No + "' Group by Challanno ";
        }
        else if (Datatype == "Accessory")
        {
            str = "Select Challanno,sum(isnull(Qty_issue*rate,0)+isnull(IGST_VAlue,0)+ isnull(SGST_VAlue,0)+isnull(CGST_VAlue,0) ) Amount";
            str += "  from issueA where Tax_Invoice_No='" + Tax_Invoice_No + "' Group by Challanno ";
        }

        else if (Datatype == "Production")
        {
            str = "Select Ch_ord_No Challanno,SUM(((P.S1+P.S2+P.S3+P.S4+P.S5+P.S6+P.S7+P.S8+P.S9+P.S10+P.S11+P.S12+P.S13+P.S14+P.S15)*P.Cost)+isnull(IGST_VAlue,0)";
            str += "  + isnull(SGST_VAlue,0)+isnull(CGST_VAlue,0) ) Amount from Production P where Tax_Invoice_No='" + Tax_Invoice_No + "' Group by Ch_ord_No  ";
        }

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CInvoiceDet GSTDet = new CInvoiceDet();
            GSTDet.ChallanNo = dtrow["Challanno"].ToString();
            GSTDet.Amount = float.Parse(dtrow["Amount"].ToString()).ToString("####.00");
            details.Add(GSTDet);
        }
        return details.ToArray();
    }
    public class CInvoiceDet
    {
        public string ChallanNo { get; set; }
        public string Amount { get; set; }
    }

    #endregion
}