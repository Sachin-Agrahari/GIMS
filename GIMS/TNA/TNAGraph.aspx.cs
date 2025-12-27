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

public partial class TNA_TNAGraph : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string DDate = DateTime.Now.AddDays(180).ToString("dd-MMM-yyyy");
        string CompCode = HttpContext.Current.Session["CookieConnection"].ToString();
        //ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod(\"" + DDate + "\");", true);

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + DDate + "');", true);

    }
    #region Bind Common Drop Down
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindCommonDropDown(string BindType, string IsBuyer, string Compcode, string FromDate,
        string ToDate, string DateFillter, string ShippedStatus, string BuyerID, string BrandID, string StyleNo)
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            if (BindType == "1")
            {
                string CompCode = HttpContext.Current.Session["CookieConnection"].ToString();
                str = "Select ID DataId, PREMISES Datavalue  from PREMISES ";
                if (HttpContext.Current.Session["UserGroupPremises"] != null && HttpContext.Current.Session["UserGroupPremises"].ToString() != "")
                    str = "select id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1'  and id in ("
                        + HttpContext.Current.Session["UserGroupPremises"].ToString() + ") order by case when Compcode = '" + CompCode + "' then 0 else 1 end, [select] desc";
                else
                    str = "select id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1'   order by case when Compcode = '" + CompCode + "' then 0 else 1 end, [select] desc";
                using (SqlCommand cmd = new SqlCommand(str, con))
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            if (BindType == "2")
            {
                if (HttpContext.Current.Session["UserProfile"].ToString().ToUpper() == "ADMIN")
                {
                    SqlParameter[] paramsToStore = new SqlParameter[10];
                    paramsToStore[0] = new SqlParameter("@PremisesID", SqlDbType.NVarChar);
                    paramsToStore[0].Value = Compcode;

                    paramsToStore[1] = new SqlParameter("@ShippedStatus", SqlDbType.Int);
                    paramsToStore[1].Value = ShippedStatus;

                    paramsToStore[2] = new SqlParameter("@GroupType", SqlDbType.Int);
                    paramsToStore[2].Value = IsBuyer;

                    paramsToStore[3] = new SqlParameter("@BuyerMerchID", SqlDbType.VarChar);
                    paramsToStore[3].Value = 0;

                    paramsToStore[4] = new SqlParameter("@BrandID", SqlDbType.VarChar);
                    paramsToStore[4].Value = 0;

                    paramsToStore[5] = new SqlParameter("@StyleID", SqlDbType.VarChar);
                    paramsToStore[5].Value = 0;

                    paramsToStore[6] = new SqlParameter("@KeyNo", SqlDbType.VarChar);
                    paramsToStore[6].Value = "";

                    paramsToStore[7] = new SqlParameter("@DateType", SqlDbType.VarChar);
                    paramsToStore[7].Value = DateFillter;

                    paramsToStore[8] = new SqlParameter("@DDate", SqlDbType.VarChar);
                    paramsToStore[8].Value = FromDate;

                    paramsToStore[9] = new SqlParameter("@BindType", SqlDbType.Int);
                    paramsToStore[9].Value = (IsBuyer == "1" ? 2 : 1);

                    dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                        CommandType.StoredProcedure, "Sp_TNA_Fillter", paramsToStore).Tables[0];
                }

            }

            if (BindType == "3")
            {
                SqlParameter[] paramsToStore = new SqlParameter[10];
                paramsToStore[0] = new SqlParameter("@PremisesID", SqlDbType.NVarChar);
                paramsToStore[0].Value = Compcode;

                paramsToStore[1] = new SqlParameter("@ShippedStatus", SqlDbType.Int);
                paramsToStore[1].Value = ShippedStatus;

                paramsToStore[2] = new SqlParameter("@GroupType", SqlDbType.Int);
                paramsToStore[2].Value = IsBuyer;

                paramsToStore[3] = new SqlParameter("@BuyerMerchID", SqlDbType.VarChar);
                paramsToStore[3].Value = BuyerID;

                paramsToStore[4] = new SqlParameter("@BrandID", SqlDbType.VarChar);
                paramsToStore[4].Value = 0;

                paramsToStore[5] = new SqlParameter("@StyleID", SqlDbType.VarChar);
                paramsToStore[5].Value = 0;

                paramsToStore[6] = new SqlParameter("@KeyNo", SqlDbType.VarChar);
                paramsToStore[6].Value = "";

                paramsToStore[7] = new SqlParameter("@DateType", SqlDbType.VarChar);
                paramsToStore[7].Value = DateFillter;

                paramsToStore[8] = new SqlParameter("@DDate", SqlDbType.VarChar);
                paramsToStore[8].Value = FromDate;

                paramsToStore[9] = new SqlParameter("@BindType", SqlDbType.Int);
                paramsToStore[9].Value = 3;

                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                    CommandType.StoredProcedure, "Sp_TNA_Fillter", paramsToStore).Tables[0];

            }
            if (BindType == "4")
            {
                SqlParameter[] paramsToStore = new SqlParameter[10];
                paramsToStore[0] = new SqlParameter("@PremisesID", SqlDbType.NVarChar);
                paramsToStore[0].Value = Compcode;

                paramsToStore[1] = new SqlParameter("@ShippedStatus", SqlDbType.Int);
                paramsToStore[1].Value = ShippedStatus;

                paramsToStore[2] = new SqlParameter("@GroupType", SqlDbType.Int);
                paramsToStore[2].Value = IsBuyer;

                paramsToStore[3] = new SqlParameter("@BuyerMerchID", SqlDbType.VarChar);
                paramsToStore[3].Value = BuyerID;

                paramsToStore[4] = new SqlParameter("@BrandID", SqlDbType.VarChar);
                paramsToStore[4].Value = BrandID;

                paramsToStore[5] = new SqlParameter("@StyleID", SqlDbType.VarChar);
                paramsToStore[5].Value = 0;

                paramsToStore[6] = new SqlParameter("@KeyNo", SqlDbType.VarChar);
                paramsToStore[6].Value = "";

                paramsToStore[7] = new SqlParameter("@DateType", SqlDbType.VarChar);
                paramsToStore[7].Value = DateFillter;

                paramsToStore[8] = new SqlParameter("@DDate", SqlDbType.VarChar);
                paramsToStore[8].Value = FromDate;

                paramsToStore[9] = new SqlParameter("@BindType", SqlDbType.Int);
                paramsToStore[9].Value = 4;

                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                    CommandType.StoredProcedure, "Sp_TNA_Fillter", paramsToStore).Tables[0];
            }

            if (BindType == "5")
            {
                SqlParameter[] paramsToStore = new SqlParameter[10];
                paramsToStore[0] = new SqlParameter("@PremisesID", SqlDbType.NVarChar);
                paramsToStore[0].Value = Compcode;

                paramsToStore[1] = new SqlParameter("@ShippedStatus", SqlDbType.Int);
                paramsToStore[1].Value = ShippedStatus;

                paramsToStore[2] = new SqlParameter("@GroupType", SqlDbType.Int);
                paramsToStore[2].Value = IsBuyer;

                paramsToStore[3] = new SqlParameter("@BuyerMerchID", SqlDbType.VarChar);
                paramsToStore[3].Value = BuyerID;

                paramsToStore[4] = new SqlParameter("@BrandID", SqlDbType.VarChar);
                paramsToStore[4].Value = BrandID;

                paramsToStore[5] = new SqlParameter("@StyleID", SqlDbType.VarChar);
                paramsToStore[5].Value = StyleNo;

                paramsToStore[6] = new SqlParameter("@KeyNo", SqlDbType.VarChar);
                paramsToStore[6].Value = "";

                paramsToStore[7] = new SqlParameter("@DateType", SqlDbType.VarChar);
                paramsToStore[7].Value = DateFillter;

                paramsToStore[8] = new SqlParameter("@DDate", SqlDbType.VarChar);
                paramsToStore[8].Value = FromDate;

                paramsToStore[9] = new SqlParameter("@BindType", SqlDbType.Int);
                paramsToStore[9].Value = 5;

                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                    CommandType.StoredProcedure, "Sp_TNA_Fillter", paramsToStore).Tables[0];
            }


            foreach (DataRow dtrow in dt.Rows)
            {
                CCommon Common = new CCommon();
                Common.DataId = dtrow[0].ToString();
                Common.DataValue = dtrow[1].ToString();

                details.Add(Common);
            }

        }
        return details.ToArray();
    }
    public class CCommon
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }
    }
    #endregion
    [WebMethod]
    public static string GetBuyerGraph(string CompCode, string GraphType, string ShippedStatus, string GroupType,
        string BuyerMerchID, string BrandID, string StyleID, string KeyNo, string DateType,
        string DDate)
    {
        DataTable dt = new DataTable();
        string LoginID = HttpContext.Current.Session["UID"].ToString();
        string str = "Sp_TNA_Graph " + LoginID + ",'" + CompCode + "'," + ShippedStatus + "," + GraphType + ",'" + BuyerMerchID + "','"
                    + BrandID + "','" + StyleID + "','" + KeyNo + "','" + DateType + "','" + DDate + "'";
         dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.Text, str).Tables[0];
        StringBuilder sb = new StringBuilder();


        sb.Append("<table border='1px solid grey;' Style='width:100%;border-collapse:collapse;table-layout:auto;'>");//#56605f
        sb.Append("<tr>");
        sb.Append("<td Colspan=2>");
        //sb.Append("<span>BUYERWISE FORM</span>");
        sb.Append("<div style='text-align:center'>");
        sb.Append("<img src='/TandAapproval/images/green-dot.png' style='border-width:0px;margin: 0px 3px 0px 9px;' '/> Complete ");
        sb.Append("<img src='/TandAapproval/images/OrangeDot.png' style='border-width:0px;margin: 0px 3px 0px 9px;' '/> Due ");
        sb.Append("<img src='/TandAapproval/images/red-dot.png' style='border-width:0px;margin: 0px 3px 0px 9px;' '/> Delayed ");
        sb.Append("</div>");
        sb.Append("</td>");
        sb.Append("</tr>");

        sb.Append("<tr Class='tblHeader'>");
        sb.Append("<td >");
        if (GraphType == "1")
            sb.Append("Merchant");
        else
            sb.Append("Buyer");
        sb.Append("</td>");
        sb.Append("<td Style='width: 600px;' >");
        sb.Append("Performance");
        sb.Append("</td>");
        sb.Append("</tr>");
        sb.Append("<tr><td>&nbsp;</td><td>&nbsp;</td></tr>");

        int rowid = 0;
        foreach (DataRow row in dt.Rows)
        {
            rowid++;
            sb.Append("<tr>");
            sb.Append("<td style='padding-left:10px;' > <label id='lblBuyer-'" + rowid + ">");
            sb.Append(row[0].ToString());
            sb.Append("</label> </td>");
            sb.Append("<td>");

            float CompleteCount = float.Parse(row["CompleteCount"].ToString());
            float DueCount = float.Parse(row["DueCount"].ToString());
            float PendingCount = float.Parse(row["PendingCount"].ToString());
            float Total = CompleteCount + DueCount + PendingCount;

            float CompletePer = (CompleteCount * 100 / Total);
            float DuePer = (DueCount * 100 / Total);
            float PendingPer = (PendingCount * 100 / Total);

            sb.Append("<table Style='width:100%;text-align:center;'>");

            sb.Append("<tr>");
            if (CompleteCount > 0)
            {
                sb.Append("<td Style='background-color:#61c419;cursor:default;width:" + CompletePer + "%' Class='DashDiv' onClick='ActivityLink(\"Completed\",\"" + row[0].ToString() + "\")' >");
                sb.Append(Math.Round(CompletePer) + "%(" + CompleteCount.ToString() + ")");
                sb.Append("</td>");
            }
            if (DueCount > 0)
            {
                sb.Append("<td Style='background-color:#FFA500;cursor:default;width:" + DuePer + "%' Class='DashDiv' onClick='ActivityLink(\"Due\",\"" + row[0].ToString() + "\")' >");
                sb.Append(Math.Round(DuePer) + "%(" + DueCount.ToString() + ")");
                sb.Append("</td>");
            }
            if (PendingCount > 0)
            {
                sb.Append("<td Style='background-color:#ED2C12;cursor:default;width:" + PendingPer + "%' Class='DashDiv' onClick='ActivityLink(\"Delayed\",\"" + row[0].ToString() + "\")' >");
                sb.Append(Math.Round(PendingPer) + "%(" + PendingCount.ToString() + ")");
                sb.Append("</td>");
            }

            sb.Append("</tr>");
            sb.Append("</table>");
            sb.Append("</td>");
            sb.Append("</tr>");
        }
        sb.Append("</table>");


        return sb.ToString();

    }

    [WebMethod]
    public static string CreateSession(string Buyer, string TNAType, string style)
    {
        if( style.Trim()  != "- Select -")
        HttpContext.Current.Session["Style"] = style;

        HttpContext.Current.Session["Buyer"] = Buyer;
        HttpContext.Current.Session["TNAType"] = TNAType;
        return "1";
    }
    //void FillGrid(string Type)
    //{
    //    try
    //    {

    //        RadComboBox RCB_ShippedStatus = (RadComboBox)this.Parent.FindControl("RCB_ShippedStatus");
    //        RadComboBox RCB_Buyer = (RadComboBox)this.Parent.FindControl("RCB_Buyer");
    //        TextBox txt_DateFrom = (TextBox)this.Parent.FindControl("txt_DateFrom");
    //        TextBox txt_DateTo = (TextBox)this.Parent.FindControl("txt_DateTo");
    //        RadioButtonList RadioBtn_Dates = (RadioButtonList)this.Parent.FindControl("RadioBtn_Dates");
    //        RadComboBox RCB_Style = (RadComboBox)this.Parent.FindControl("RCB_Style");
    //        RadComboBox RCB_Brand = (RadComboBox)this.Parent.FindControl("RCB_Brand");
    //        RadComboBox RCB_Status = (RadComboBox)this.Parent.FindControl("RCB_Status");
    //        DataTable dt1 = new DataTable();
    //        DataTable dt2 = new DataTable();
    //        DataTable newDT = new DataTable();

    //        string strStyle = "";
    //        if (RCB_Style.SelectedValue != "0")
    //        {
    //            for (int i = 0; i <= RCB_Style.Items.Count - 1; i++)
    //            {
    //                if (RCB_Style.Items[i].Value != "All" && RCB_Style.Items[i].Value != "0")
    //                {
    //                    strStyle += RCB_Style.Items[i].Value + ",";
    //                }
    //            }
    //            if (strStyle != "")
    //                strStyle = strStyle.Trim(',');
    //        }


    //        if (Type == "TNA")
    //        {
    //            dt1 = GetAll(Session["CookieConnection"].ToString(), RCB_ShippedStatus.SelectedValue.ToString(), RCB_Buyer.SelectedValue.ToString(), RCB_Brand.SelectedValue.ToString(), strStyle, txt_DateFrom.Text == "" ? DateTime.Now.AddMonths(3) : Convert.ToDateTime(txt_DateFrom.Text), RCB_Status.Text);
    //            if (RCB_ShippedStatus.Text == "Completed")
    //            {
    //                var query = from r in dt1.AsEnumerable()
    //                            where r.Field<string>("Status") == "Complete"
    //                            select r;
    //                if (query != null || query.Count() != 0)
    //                    newDT = query.CopyToDataTable();
    //            }
    //            else if (RCB_ShippedStatus.Text == "Delayed")
    //            {
    //                var query = from r in dt1.AsEnumerable()
    //                            where r.Field<int>("Delayed Days") < 0
    //                            select r;
    //                if (query != null || query.Count() != 0)
    //                    newDT = query.CopyToDataTable();
    //            }
    //            else if (RCB_ShippedStatus.Text == "Due")
    //            {
    //                var query = from r in dt1.AsEnumerable()
    //                            //where r.Field<DateTime>("first_delivery_date") <= Convert.ToDateTime(DP_Date.SelectedDate.Value)
    //                            where r.Field<int>("Delayed Days") > 0 && r.Field<string>("Status") != "Complete"
    //                            select r;
    //                if (query != null || query.Count() != 0)
    //                    newDT = query.CopyToDataTable();
    //            }
    //            else
    //            {
    //                var query = from r in dt1.AsEnumerable()
    //                            select r;
    //                if (query != null || query.Count() != 0)
    //                    newDT = query.CopyToDataTable();
    //            }

    //            if (Session["UserProfile"].ToString().ToUpper().Trim() != "ADMIN")
    //            {
    //                DataRow[] foundRows;
    //                foundRows = newDT.Select(" Responsible = '" + Session["LoginName"].ToString() + "'", "Responsible");
    //                newDT.Clear();
    //                foreach (DataRow row in foundRows)
    //                {
    //                    newDT.ImportRow(row);
    //                }
    //            }

    //            DataGrid1.DataSource = newDT;
    //            DataGrid1.DataBind();
    //        }
    //        else if (Type == "LIP")
    //        {
    //            dt2 = GetAll_LABDIP(Session["CookieConnection"].ToString(), RCB_ShippedStatus.SelectedValue.ToString(), RCB_Buyer.SelectedValue.ToString(), RCB_Brand.SelectedValue.ToString(), strStyle, txt_DateFrom.Text == "" ? DateTime.Now.AddMonths(1) : Convert.ToDateTime(txt_DateFrom.Text));
    //            dt1 = dt2.Copy();
    //            if (Session["UserProfile"].ToString().ToUpper().Trim() != "ADMIN")
    //            {
    //                string sd = Session["LoginName"].ToString().ToUpper().Trim();
    //                var query = from r in dt2.AsEnumerable()
    //                            where r.Field<string>("Responsible").ToUpper().Trim() == Session["LoginName"].ToString().ToUpper().Trim()
    //                            select r;
    //                dt1.Clear();
    //                if (query != null || query.Count() != 0)
    //                    dt1 = query.CopyToDataTable();
    //            }
    //            DataGrid2.DataSource = dt1;
    //            DataGrid2.DataBind();
    //        }
    //        else if (Type == "WIP")
    //        {
    //            DataGrid3.DataSource = GetWIPReport();
    //            DataGrid3.DataBind();
    //        }
    //    }
    //    catch { }
    //}
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string LabDIP_Report(string Compcode, string ShippedStatus, string GraphType, string BuyerID, string brandID, string StyleList, string FromDate, string DateFillter)
    {
        SqlParameter[] paramsToStore = new SqlParameter[9];

        paramsToStore[0] = new SqlParameter("@Date", SqlDbType.DateTime);
        paramsToStore[0].Value = DateTime.Now.ToString("dd-MMM-yyyy");
        paramsToStore[1] = new SqlParameter("@CompCode", SqlDbType.VarChar);
        paramsToStore[1].Value = Compcode;

        if (ShippedStatus == "0")
            ShippedStatus = "Unshipped";
        else
            ShippedStatus = "Shipped";

        paramsToStore[2] = new SqlParameter("@ShipedType", SqlDbType.VarChar);
        paramsToStore[2].Value = ShippedStatus;

        paramsToStore[3] = new SqlParameter("@BuyerID", SqlDbType.VarChar);
        paramsToStore[3].Value = BuyerID;
        paramsToStore[4] = new SqlParameter("@brand", SqlDbType.VarChar);
        paramsToStore[4].Value = brandID;

        paramsToStore[5] = new SqlParameter("@StyleList", SqlDbType.VarChar);
        paramsToStore[5].Value = StyleList;

        paramsToStore[6] = new SqlParameter("@FirstDelDate", SqlDbType.VarChar);
        paramsToStore[6].Value = FromDate;
        paramsToStore[7] = new SqlParameter("@Action", SqlDbType.Int);
        paramsToStore[7].Value = DateFillter;

        paramsToStore[8] = new SqlParameter("@FitterType", SqlDbType.VarChar);
        paramsToStore[8].Value = GraphType;


        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
          CommandType.StoredProcedure, "[USP_GET_T_AND_A_BuyerWiseAllNewNew]", paramsToStore).Tables[0];

        StringBuilder sb = new StringBuilder();

        sb.Append("<table border='1px solid grey;' Style='width:100%;border-collapse:collapse;table-layout:auto;'>");//#56605f

        sb.Append("<tr>");
        foreach (DataColumn col in dt.Columns)
        {
            sb.Append("<td style='font-weight:bold;vertical-align:top'>");
            sb.Append(col.ColumnName);
            sb.Append("</td>");
        }
        sb.Append("</tr>");
        int ColumnCount = dt.Columns.Count;
        foreach (DataRow row in dt.Rows)
        {
            sb.Append("<tr>");
            for (int c = 0; c < ColumnCount; c++)
            {
                sb.Append("<td>");
                sb.Append(row[c].ToString());
                sb.Append("</td>");
            }
            sb.Append("</tr>");
        }
        sb.Append("</table>");
        return sb.ToString();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetWIPReport(string Compcode, string ShippedStatus, string GraphType, string BuyerID, string brandID, string StyleList, string FromDate, string DateFillter)
    {
        StringBuilder sb = new StringBuilder();

        DataTable dt = new DataTable();
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[9];

            paramsToStore[0] = new SqlParameter("@Date", SqlDbType.DateTime);
            paramsToStore[0].Value = DateTime.Now.ToString("dd-MMM-yyyy");
            paramsToStore[1] = new SqlParameter("@CompCode", SqlDbType.VarChar);
            paramsToStore[1].Value = Compcode;

            if (ShippedStatus == "0")
                ShippedStatus = "Unshipped";
            else
                ShippedStatus = "Shipped";

            paramsToStore[2] = new SqlParameter("@ShipedType", SqlDbType.VarChar);
            paramsToStore[2].Value = ShippedStatus;

            paramsToStore[3] = new SqlParameter("@BuyerID", SqlDbType.VarChar);
            paramsToStore[3].Value = BuyerID;
            paramsToStore[4] = new SqlParameter("@brand", SqlDbType.VarChar);
            paramsToStore[4].Value = brandID;

            paramsToStore[5] = new SqlParameter("@StyleList", SqlDbType.VarChar);
            paramsToStore[5].Value = StyleList;

            paramsToStore[6] = new SqlParameter("@FirstDelDate", SqlDbType.VarChar);
            paramsToStore[6].Value = FromDate;
            paramsToStore[7] = new SqlParameter("@Action", SqlDbType.Int);
            paramsToStore[7].Value = DateFillter;
            paramsToStore[8] = new SqlParameter("@FitterType", SqlDbType.VarChar);
            paramsToStore[8].Value = GraphType;



            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.StoredProcedure, "[USP_GET_T_AND_A_BuyerWiseAll_WIP]", paramsToStore);

            if (HttpContext.Current.Session["UserProfile"].ToString().ToUpper().Trim() == "ADMIN")
            {
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                    CommandType.StoredProcedure, "WIPReport ").Tables[0];
            }
            else
            {
                SqlParameter[] paramsToStore1 = new SqlParameter[1];
                paramsToStore1[0] = new SqlParameter("@Merchant", SqlDbType.VarChar);
                paramsToStore1[0].Size = 50;
                paramsToStore1[0].Value = HttpContext.Current.Session["LoginName"];
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                    CommandType.StoredProcedure, "WIPReportMerchant ", paramsToStore1).Tables[0];
            }


            sb.Append("<table border='1' Style='width:100%;border-collapse:collapse;table-layout:auto;'>");//#56605f

            sb.Append("<tr>");
            foreach (DataColumn col in dt.Columns)
            {
                sb.Append("<td style='font-weight:bold;vertical-align:top'>");
                sb.Append(col.ColumnName);
                sb.Append("</td>");
            }
            sb.Append("</tr>");
            int ColumnCount = dt.Columns.Count;
          //  int countSpan = 0;
          //  string GroupStyle = "";
          //  int numberOfRecords = 1;
            foreach (DataRow row in dt.Rows)
            {

                //if (GroupStyle != row["Style Number"].ToString())
                //{
                //    GroupStyle = row["Style Number"].ToString();
                //    numberOfRecords = dt.Select("[Style Number] = '" + GroupStyle + "'").Length;
                //}
                //else
                //    numberOfRecords = 1;

                sb.Append("<tr>");

                for (int c = 0; c < ColumnCount; c++)
                {
                    //if (dt.Columns[c].ColumnName == "Style Number" && numberOfRecords > 1)
                    //{
                    //    sb.Append("<td rowspan='" + numberOfRecords + "'>");
                    //    sb.Append(row[c].ToString());
                    //    sb.Append("</td>");

                    //}
                    //else
                    //{
                    sb.Append("<td>");
                    sb.Append(row[c].ToString());
                    sb.Append("</td>");

                    // }

                }

                sb.Append("</tr>");
            }
            sb.Append("</table>");


        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
        }
        return sb.ToString();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetViewData(string Compcode, string ShippedStatus, string GraphType, string BuyerID, string brandID, string StyleList, string FromDate, string DateFillter)
    {
        StringBuilder sb = new StringBuilder();

        DataTable dt = new DataTable();
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[9];

            paramsToStore[0] = new SqlParameter("@Date", SqlDbType.DateTime);
            paramsToStore[0].Value = DateTime.Now.ToString("dd-MMM-yyyy");
            paramsToStore[1] = new SqlParameter("@CompCode", SqlDbType.VarChar);
            paramsToStore[1].Value = Compcode;

            if (ShippedStatus == "0")
                ShippedStatus = "Unshipped";
            else
                ShippedStatus = "Shipped";

            paramsToStore[2] = new SqlParameter("@ShipedType", SqlDbType.VarChar);
            paramsToStore[2].Value = ShippedStatus;

            paramsToStore[3] = new SqlParameter("@BuyerID", SqlDbType.VarChar);
            paramsToStore[3].Value = BuyerID;
            paramsToStore[4] = new SqlParameter("@brand", SqlDbType.VarChar);
            paramsToStore[4].Value = brandID;

            paramsToStore[5] = new SqlParameter("@StyleList", SqlDbType.VarChar);
            paramsToStore[5].Value = StyleList;

            paramsToStore[6] = new SqlParameter("@FirstDelDate", SqlDbType.VarChar);
            paramsToStore[6].Value = FromDate;
            paramsToStore[7] = new SqlParameter("@Action", SqlDbType.Int);
            paramsToStore[7].Value = DateFillter;
            paramsToStore[8] = new SqlParameter("@FitterType", SqlDbType.VarChar);
            paramsToStore[8].Value = GraphType;

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.StoredProcedure, "[USP_GET_T_AND_A_BuyerWiseAll_WIP]", paramsToStore).Tables[0];


            sb.Append("<table border='1px solid grey;' Style='width:100%;border-collapse:collapse;table-layout:auto;'>");//#56605f

            sb.Append("<tr>");
            foreach (DataColumn col in dt.Columns)
            {
                sb.Append("<td style='font-weight:bold;vertical-align:top'>");
                sb.Append(col.ColumnName);
                sb.Append("</td>");
            }
            sb.Append("</tr>");
            int ColumnCount = dt.Columns.Count;
            foreach (DataRow row in dt.Rows)
            {
                sb.Append("<tr>");
                for (int c = 0; c < ColumnCount; c++)
                {
                    sb.Append("<td>");
                    sb.Append(row[c].ToString());
                    sb.Append("</td>");
                }
                sb.Append("</tr>");
            }
            sb.Append("</table>");


        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
        }
        return sb.ToString();
    }

    #region Bind StyelGrid
    [WebMethod]
    public static List<Dictionary<string, object>> GridStyle(string StyleID, string CustomStyle, string Fabric)
    {
        DataTable dt = new DataTable();
        string str = "sp_SelectOnStyleEntering '" + StyleID + "',0,'" + Fabric + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        DataView dv = new DataView();
        string Condition = "STYLENO like '" + CustomStyle.Trim() + "%'";

        if (CustomStyle != "")
        {
            dv = dt.DefaultView;
            dv.RowFilter = Condition;
            dt = dv.ToTable();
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
    #endregion

}