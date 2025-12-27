using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Report_Budgetting_BudgetingReport : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try
            {
                string str = "select Item from dbo.Split( '" + Session["KeyNumbers"] + "',',')";
                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                      CommandType.Text, str).Tables[0];
                DataList1.DataSource = dt;
                DataList1.DataBind();
                bindData(dt.Rows[0]["Item"].ToString());
            }
            catch { }
        }

    }

    protected void DataList1_ItemCommand(object source, DataListCommandEventArgs e)
    {
        try
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                LinkButton LnkKey_Number = (LinkButton)e.Item.FindControl("LnkKey_Number");
                if (e.CommandName == "Item")
                {
                    bindData(LnkKey_Number.Text);
                }
            }
        }
        catch { }
    }

    public void bindData(string Key_number)
    {
        string str = "", str1 = "", qry = "";
        str = "Select Company.company,Premises.add1,Premises.city from Premises inner Join Company on Premises.companyid = Company.id inner Join Export_Order on Export_Order.CompCode = PREMISES.CompCode where Export_Order.KEY_NUMBER ='" + Key_number + "' ";
        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        lblCmpName.Text = dt.Rows[0][0].ToString();
        lblCmpAddress.Text = dt.Rows[0][1].ToString();
        lblCmpCity.Text = dt.Rows[0][2].ToString();

        //str = " Select  COnvert(varchar(15),Order_Date,106) Order_Date ,BuyerAlias,STYLENO,brand,AGDesc,SEGMENTS,ProdMerchant,Merchant,FABRIC,isnull(FabPrint,'')+isnull(FabColor,'') FabColor,QUALITY,Season,long_description, ";
        //str += " Avg_Rate_Nu,Ccurr_conv,COnvert(varchar(15),PCD,106) PCD,COnvert(varchar(15),First_delivery_date,106) First_delivery_date,COnvert(varchar(15),SECOND_DELIVERY_DATE,106) SECOND_DELIVERY_DATE,Shipped_Mode,COUNTRY,Premises,sum(FIRST_QUANTITY) FIRST_QUANTITY,SpecSheetID, Currency_Type,DELVERY_TERM,Qty_Unit  from vwConsolidate_Export_Order where KEy_NUmber = '" + Key_number + "' ";
        //str += " Group By Order_Date,BuyerAlias,STYLENO,brand,AGDesc,SEGMENTS,ProdMerchant,Merchant,FABRIC,FabPrint,FabColor,QUALITY,Season,long_description, ";
        //str += " Avg_Rate_Nu,Ccurr_conv,PCD,First_delivery_date,SECOND_DELIVERY_DATE,Shipped_Mode,COUNTRY,Premises,SpecSheetID, Currency_Type,DELVERY_TERM,Qty_Unit ";

        str = " Delete from Ol_FabActual  where Key_NUmber = '" + Key_number + "'  ";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        str = " insert into Ol_FabActual  Select *  from ViewFabActual   where Key_NUmber = '" + Key_number + "' ";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        str = " Delete from Ol_AccActual  where Key_NUmber = '" + Key_number + "' ";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        str = " insert into Ol_AccActual  Select * from ViewAccessoryActual  where  Key_NUmber = '" + Key_number + "' ";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        str = "  Delete from OL_ProductionActual  where Key_NUmber = '" + Key_number + "' ";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        str = " insert into OL_ProductionActual  exec('[Sp_ProductionActual] ''" + Key_number + "''') ";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        str = "  Delete from Ol_ProdutionData  where Key_NUmber = '" + Key_number + "' ";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        str = " insert into Ol_ProdutionData  exec('[Sp_ProdutionDetail] ''" + Key_number + "''') ";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        str = " Delete from OL_OtherActual  where  Key_NUmber = '" + Key_number + "' ";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        str = "  insert into OL_OtherActual  Select * from dbo.ViewOtherActual  where Key_NUmber = '" + Key_number + "' ";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        //dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        SqlParameter[] paramsToStore = new SqlParameter[1];

        paramsToStore[0] = new SqlParameter("@Key_Number", SqlDbType.NVarChar);
        paramsToStore[0].Size = 20;
        paramsToStore[0].Value = Key_number;

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "OL_SP_BudgetingReport", paramsToStore).Tables[0];

        str = " <br/>   <table width='950px' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'> ";
        str += "           <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'> ";
        str += "               <td align='center' valign='top' style='font-weight: bold'>S.No. </td> ";
        str += "               <td align='center' valign='top' style='font-weight: bold; text-align: left' >Style</td> ";
        str += "               <td align='center' valign='top' style='font-weight: bold; text-align: left' >Ex-Factory</td> ";
        str += "               <td align='center' valign='top' style='font-weight: bold; text-align: left' >Ex-Country</td> ";
        str += "               <td align='center' valign='top' style='font-weight: bold; text-align: left' >PCD</td> ";
        str += "               <td align='left' valign='top' style='font-weight: bold; text-align: left' >Print / Color</td> ";
        str += "               <td align='left' valign='top' style='font-weight: bold; text-align: left' >Mode</td> ";
        str += "               <td align='left' valign='top' style='font-weight: bold; text-align: left' >Country</td> ";
        str += "              <td align='left' valign='top' style='font-weight: bold; text-align: Right' >Qty</td> ";
        str += "               <td align='left' valign='top' style='font-weight: bold; text-align: left' >Premises</td> ";
        str += "           </tr> ";

        long Qty = 0; long ActQty = 0;
        long can_Qty = 0;
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            str += "           <tr> ";
            str += "               <td align='left' valign='top'>" + (i + 1) + "</td> ";
            str += "               <td align='left' valign='top'>" + dt.Rows[i]["StyleNo"].ToString() + "</td> ";
            str += "               <td align='left' valign='top'>" + dt.Rows[i]["First_delivery_date"].ToString() + "</td> ";
            str += "               <td align='left' valign='top'>" + dt.Rows[i]["SECOND_DELIVERY_DATE"].ToString() + "</td> ";
            str += "               <td align='left' valign='top'>" + dt.Rows[i]["PCD"].ToString() + "</td> ";
            str += "               <td align='left' valign='top'>" + dt.Rows[i]["FabColor"].ToString() + "</td> ";
            str += "               <td align='left' valign='top'>" + dt.Rows[i]["Shipped_Mode"].ToString() + "</td> ";
            str += "               <td align='left' valign='top' width='150px'>" + dt.Rows[i]["COUNTRY"].ToString() + "</td> ";
            str += "               <td align='right' valign='top'>" + dt.Rows[i]["FIRST_QUANTITY"].ToString() + "</td> ";
            str += "               <td align='left' valign='top'>" + dt.Rows[i]["Premises"].ToString() + "</td> ";
            str += "           </tr> ";
            ActQty += Convert.ToInt64(dt.Rows[i]["Act_Qty"].ToString());
            Qty += Convert.ToInt64(dt.Rows[i]["FIRST_QUANTITY"].ToString());
            can_Qty += Convert.ToInt64(dt.Rows[i]["Cancelled_Qty"].ToString());
        }
        str += "   <tr> <td align='right' colspan='8'><strong>Total Qty :</strong></td> ";
        str += "   <td align='right'><strong>" + Qty.ToString() + "</strong></td><td></td> </tr>";
        str += "   </table> ";

        #region Order

        if (dt.Rows[0]["SpecSheetID"].ToString() == "" || dt.Rows[0]["SpecSheetID"].ToString()=="0"){
           // Image1.ImageUrl = "../../../images/No_Image_Available.png";
            Image1.ImageUrl = "../../../images/NoImageAvailable.jpg";
            Image2.ImageUrl = "../../../images/NoImageAvailable.jpg";
        }
        else{
            Image1.ImageUrl = "/ImageGenerator/getBOMimg.aspx?id=" + dt.Rows[0]["SpecSheetID"].ToString() + "";
            Image2.ImageUrl = "/ImageGenerator/getBOMimg2.aspx?id=" + dt.Rows[0]["SpecSheetID"].ToString() + "";
        }
        

        //str1 += " <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'><td align='center' valign='top' style='font-weight: bold'>S.No.</td> ";
        //str1 += " <td align='center' valign='top' style='font-weight: bold; text-align: left'>Parts</td><td align='center' valign='top' style='font-weight: bold; text-align: left'>Operation</td> ";
        //str1 += " <td align='center' valign='top' style='font-weight: bold; text-align: center'>M/c<br />SMV</td><td align='left' valign='top' style='font-weight: bold; text-align: center'>Req.<br />Mc</td></tr>";
        //str1 += " <tr> ";
        str1 += "<table border='1' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;width:100%;height:150px'><tr> <td align='left' valign='top'><strong>Our Ref. No.</strong></td> ";
        str1 += "           <td align='left' valign='top'>" + Key_number + "    Initail / " + dt.Rows[0]["Order_Date"].ToString() + "</td> ";
        str1 += "           <td align='left' valign='top'><b>Fabric</b></td> ";
        str1 += "           <td align='left' valign='top'>" + dt.Rows[0]["FABRIC"].ToString() + " </td> ";
        str1 += "       </tr> ";
        str1 += "       <tr> ";
        str1 += "           <td align='left' valign='top'><b>Buyer</b></td> ";
        str1 += "           <td align='left' valign='top'>" + dt.Rows[0]["BuyerAlias"].ToString() + " </td> ";
        str1 += "           <td align='left' valign='top'><b>Print / Colour</b></td> ";
        str1 += "           <td align='left' valign='top'>" + dt.Rows[0]["FabColor"].ToString() + " </td> ";
        str1 += "       </tr> ";
        str1 += "       <tr> ";
        str1 += "           <td align='left' valign='top'><b>Style</b></td> ";
        str1 += "           <td align='left' valign='top'>" + dt.Rows[0]["FR_STYLENO"].ToString() + " </td> ";
        str1 += "          <td align='left' valign='top'><b>Quality</b></td> ";
        str1 += "           <td align='left' valign='top'>" + dt.Rows[0]["QUALITY"].ToString() + "  </td> ";
        str1 += "       </tr> ";
        str1 += "       <tr> ";
        str1 += "           <td align='left' valign='top'><b>Brand</b></td> ";
        str1 += "           <td align='left' valign='top'>" + dt.Rows[0]["brand"].ToString() + " </td> ";
        str1 += "           <td align='left' valign='top'><b>Garment Desc.</b></td> ";
        str1 += "           <td align='left' valign='top'>" + dt.Rows[0]["long_description"].ToString() + " </td> ";
        str1 += "       </tr> ";
        str1 += "       <tr> ";
        str1 += "           <td align='left' valign='top'><b>Season</b></td> ";
        str1 += "           <td align='left' valign='top'>" + dt.Rows[0]["Season"].ToString() + "</td> ";
        str1 += "           <td align='left' valign='top'><b>Total Quantity</b></td> ";
        str1 += "           <td align='left' valign='top'>" + ActQty.ToString() + "&nbsp;" + dt.Rows[0]["Qty_Unit"].ToString() + " <span style='Padding-left:30px;'> <b>Cancelled Qty   </b> " + can_Qty.ToString() + " </span> </td> ";
        str1 += "       </tr> ";
        str1 += "       <tr> ";
        str1 += "           <td align='left' valign='top'><b>Age Group</b></td> ";
        str1 += "           <td align='left' valign='top'>" + dt.Rows[0]["AGDesc"].ToString() + " </td> ";
        str1 += "           <td align='left' valign='top'><b>Avg. Rate</b></td> ";
        str1 += "           <td align='left' valign='top'>" + dt.Rows[0]["Avg_Rate_Nu"].ToString() + " &nbsp;" + dt.Rows[0]["Currency_Type"].ToString() + "&nbsp;" + dt.Rows[0]["DELVERY_TERM"].ToString() + " </td> ";
        str1 += "       </tr> ";
        str1 += "       <tr> ";
        str1 += "           <td align='left' valign='top'><b>Samp / Prod.</b></td> ";
        str1 += "           <td align='left' valign='top'>" + dt.Rows[0]["Merchant"].ToString() + "/ " + dt.Rows[0]["ProdMerchant"].ToString() + "</td> ";
        str1 += "           <td align='left' valign='top'><b>Costing Conv. Rt.</b></td> ";
        str1 += "           <td align='left' valign='top'>" + dt.Rows[0]["Ecurr_conv"].ToString() + " </td> ";
        str1 += "       </tr> ";
        str1 += "       </table> ";
        #endregion

        string ReportType = "0";
        if (Request.QueryString["ReportType"] != null)
        {
            ReportType = Request.QueryString["ReportType"].ToString();
        }

        Double FabricTotal = 0, AccTotal = 0, ProdutionTotal = 0, OtherTotal = 0;

        if (ReportType == "0")
        {
            #region FabricAccDetail

            str += "<br/> <strong style='Font-family:Arial;Font-size:15px'>Budgeting Cost Detail &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; First PCD : " + ((dt.Rows.Count > 0) ? dt.Rows[0]["PCD"].ToString() : "-") + "</strong>";

            str += "<table width='950px' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'> ";
            str += "   <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'> ";
            str += "   <td align='center' valign='top' style='font-weight: bold' rowspan='2' >Fabric / Accessory </td> ";
            str += "   <td align='left' valign='top' style='font-weight: bold'  rowspan='2' >Purchase Type</td> ";
            str += "   <td align='right' valign='top' style='font-weight: bold'  rowspan='2' >Qty</td> ";
            str += "   <td align='left' valign='top' style='font-weight: bold'  rowspan='2'>UOM</td> ";
            str += "   <td align='left' valign='top' style='font-weight: bold'  rowspan='2'>Rate</td> ";
            str += "   <td align='left' valign='top' style='font-weight: bold; text-align: center;' colspan='2'  >Budgeted</td> ";
            str += "   <td align='left' valign='top' style='font-weight: bold' rowspan='2' >Production / Others</td> ";
            str += "   <td align='left' valign='top' style='font-weight: bold; text-align: center;' colspan='2'  >Budgeted</td> ";
            str += "   </tr> ";
            str += "   <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'> ";
            str += "   <td align='right' valign='top' style='font-weight: bold' >Value</td> ";
            str += "   <td align='right' valign='top' style='font-weight: bold' >%</td> ";
            str += "   <td align='right' valign='top' style='font-weight: bold' >Value</td> ";
            str += "   <td align='right' valign='top' style='font-weight: bold' >%</td> ";
            str += "   </tr> ";

            qry = " Sp_SelectBugetingMaterial '" + Key_number + "' ";
            DataTable dtFabric = new DataTable();
            string  StrStyle = "";

            dtFabric = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, qry).Tables[0];
            for (int i = 0; i < dtFabric.Rows.Count; i++)
            {
                if (dtFabric.Rows[i]["Type"].ToString() == "F")
                {
                    if (dtFabric.Rows[i]["Rate"].ToString() != "")
                        FabricTotal = Convert.ToDouble(dtFabric.Rows[i]["Rate"].ToString());
                }
                if (dtFabric.Rows[i]["Type"].ToString() == "A")
                {
                    if (dtFabric.Rows[i]["Rate"].ToString() != "")
                        AccTotal = Convert.ToDouble(dtFabric.Rows[i]["Rate"].ToString());
                }
                if (dtFabric.Rows[i]["PType"].ToString() == "P")
                {
                    if (dtFabric.Rows[i]["ProdRate"].ToString() != "")
                        ProdutionTotal = Convert.ToDouble(dtFabric.Rows[i]["ProdRate"].ToString());
                }
                if (dtFabric.Rows[i]["PType"].ToString() == "O")
                {
                    if (dtFabric.Rows[i]["ProdRate"].ToString() != "")
                        OtherTotal = Convert.ToDouble(dtFabric.Rows[i]["ProdRate"].ToString());
                }
                StrStyle = "";
                if (dtFabric.Rows[i]["Prod"].ToString() == "ProductionTotal" || dtFabric.Rows[i]["Prod"].ToString() == "OtherTotal")
                {
                    StrStyle = "style='background-color: #c0c0c0;font-weight: bold;'";
                }

                if (dtFabric.Rows[i]["Material"].ToString() == "Fabric Total")
                {
                    str += "   <tr> <td align='right' style='background-color: #c0c0c0;' colspan='5'><strong>" + dtFabric.Rows[i]["Material"].ToString() + "</strong></td> ";
                    str += "   <td align='right' valign='top' style='background-color: #c0c0c0;font-weight: bold;' >" + FabricTotal.ToString() + " </td> ";
                    str += "   <td align='right' valign='top' style='background-color: #c0c0c0;font-weight: bold;' >" + Math.Round((FabricTotal / (Convert.ToDouble(dt.Rows[0]["Avg_Rate_Nu"].ToString()) * Convert.ToDouble(dt.Rows[0]["Ecurr_conv"].ToString()))) * 100, 2) + " </td> ";
                    str += "   <td align='left' " + StrStyle + " valign='top'>" + dtFabric.Rows[i]["Prod"].ToString() + " </td> ";
                    str += "   <td align='right' " + StrStyle + " valign='top'>" + dtFabric.Rows[i]["ProdRate"].ToString() + " </td> ";
                    str += "   <td align='right' " + StrStyle + " valign='top'>" + dtFabric.Rows[i]["ProdCost"].ToString() + " </td> ";
                    str += "   </tr> ";
                }
                else if (dtFabric.Rows[i]["Material"].ToString() == "Accessory Total")
                {
                    str += "   <tr> <td align='right' style='background-color: #c0c0c0;' colspan='5'><strong>" + dtFabric.Rows[i]["Material"].ToString() + "</strong></td> ";
                    str += "   <td align='right' valign='top' style='background-color: #c0c0c0;font-weight: bold;' >" + AccTotal.ToString() + " </td> ";
                    str += "   <td align='right' valign='top' style='background-color: #c0c0c0;font-weight: bold;' >" + Math.Round((AccTotal / (Convert.ToDouble(dt.Rows[0]["Avg_Rate_Nu"].ToString()) * Convert.ToDouble(dt.Rows[0]["Ecurr_conv"].ToString()))) * 100, 2) + " </td> ";
                    str += "   <td align='left' " + StrStyle + " valign='top'>" + dtFabric.Rows[i]["Prod"].ToString() + " </td> ";
                    str += "   <td align='right' " + StrStyle + " valign='top'>" + dtFabric.Rows[i]["ProdRate"].ToString() + " </td> ";
                    str += "   <td align='right' " + StrStyle + " valign='top'>" + dtFabric.Rows[i]["ProdCost"].ToString() + " </td> ";
                    str += "   </tr> ";
                }
                else
                {
                    str += "   <tr> ";
                    str += "   <td align='left' valign='top'>" + dtFabric.Rows[i]["Material"].ToString() + " </td> ";
                    str += "   <td align='left' valign='top'>" + dtFabric.Rows[i]["Imported"].ToString() + "</td> ";
                    str += "   <td align='right' valign='top'>" + dtFabric.Rows[i]["Consumption"].ToString() + "</td> ";
                    str += "   <td align='right' valign='top'>" + dtFabric.Rows[i]["UNITS"].ToString() + " </td> ";
                    str += "   <td align='right' valign='top'>" + dtFabric.Rows[i]["itemRate"].ToString() + " </td> ";
                    str += "   <td align='right' valign='top'>" + dtFabric.Rows[i]["Rate"].ToString() + " </td> ";
                    str += "   <td align='right' valign='top'>" + Math.Round((Convert.ToDouble(dtFabric.Rows[i]["Rate"].ToString()) / (Convert.ToDouble(dt.Rows[0]["Avg_Rate_Nu"].ToString()) * Convert.ToDouble(dt.Rows[0]["Ecurr_conv"].ToString()))) * 100, 2) + " </td> ";
                    str += "   <td align='left' " + StrStyle + " valign='top'>" + dtFabric.Rows[i]["Prod"].ToString() + " </td> ";
                    str += "   <td align='right' " + StrStyle + " valign='top'>" + dtFabric.Rows[i]["ProdRate"].ToString() + " </td> ";
                    str += "   <td align='right' " + StrStyle + " valign='top'>" + dtFabric.Rows[i]["ProdCost"].ToString() + " </td> ";
                    str += "   </tr> ";
                }
            }
            str += "   </table> ";
            #endregion
        }
        else if (ReportType == "1")
        {
            qry = " [sp_SelectUserFebricSummary]  1,'" + Key_number + "'";
            DataSet dsFabric = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, qry);

            qry = " [usp_GetBOMAccFab] '" + Key_number + "','A'";
            DataSet dsAccessory = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, qry);


            DataTable dtBugeting = new DataTable();

            qry = " Sp_SelectBugetingMaterial '" + Key_number + "' ";
            dtBugeting = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, qry).Tables[0];

            if (dsFabric.Tables[4].Rows.Count > 0)
            {
                str += "<br/> <strong style='Font-family:Arial;Font-size:15px'>Budgeting Cost Detail &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; First PCD : " + ((dt.Rows.Count > 0) ? dt.Rows[0]["PCD"].ToString() : "-") + "</strong>";
                str += "<table cellspacing='0' cellpadding='0'><tr>";

                str += "<td valign='top'><table width='700px;' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'> ";

                str += "   <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'> ";
                str += "   <td align='left' valign='top' style='font-weight: bold;width:400px;' rowspan='2' >Fabric / Accessory </td> ";
                str += "   <td align='center' valign='top' style='font-weight: bold;' colspan='2'>Allocated</td> ";
                str += "   <td align='center' valign='top' style='font-weight: bold;' colspan='2'   >PO</td> ";
                str += "   <td align='center' valign='top' style='font-weight: bold' colspan='2' >GRN</td> ";
                str += "   </tr> ";
                str += "   <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'> ";
                str += "   <td align='right' valign='top' style='font-weight: bold' >Value </td> ";
                str += "   <td align='right' valign='top' style='font-weight: bold' >% </td> ";
                str += "   <td align='right' valign='top' style='font-weight: bold' >Value </td> ";
                str += "   <td align='right' valign='top' style='font-weight: bold' >% </td> ";
                str += "   <td align='right' valign='top' style='font-weight: bold' >Value </td> ";
                str += "   <td align='right' valign='top' style='font-weight: bold' >% </td> ";
                str += "   </tr> ";

                str += "   <tr> ";
                str += "   <td colspan='7' style='Font-weight:bold;font-size:12px;'>Fabric Budgeting </td> ";
                str += "   </tr> ";
                float TotalFAllocateValue = 0;
                float TotalFAllocatePer = 0;

                float TotalFPOValue = 0;
                float TotalFPOPer = 0;
                float TotalFGRNValue = 0;
                float TotalFGRNPer = 0;

                for (int F = 0; F < dsFabric.Tables[4].Rows.Count; F++)
                {

                    str += "   <tr> ";
                    str += "   <td align='left' valign='top' >" + dsFabric.Tables[4].Rows[F]["FABRIC"].ToString() + " </td> ";


                    float BudRate = float.Parse(dsFabric.Tables[4].Rows[F]["BudRate"].ToString() == "" ? "0" : dsFabric.Tables[4].Rows[F]["BudRate"].ToString().ToString());
                    str += "   <td align='right' valign='top' >" + (BudRate == 0 ? "" : (BudRate).ToString("###0.00")) + " </td> ";
                    TotalFAllocateValue += BudRate;

                    float BudPer = float.Parse(dsFabric.Tables[4].Rows[F]["BudPer"].ToString() == "" ? "0" : dsFabric.Tables[4].Rows[F]["BudPer"].ToString().ToString());
                    str += "   <td align='right' valign='top' >" + (BudPer == 0 ? "" : (BudPer).ToString("###0.00")) + "  </td> ";
                    TotalFAllocatePer += BudPer;

                    float PORate = float.Parse(dsFabric.Tables[4].Rows[F]["PORate"].ToString() == "" ? "0" : dsFabric.Tables[4].Rows[F]["PORate"].ToString().ToString());
                    str += "<td align='right' valign='top' >" + (PORate == 0 ? "" : (PORate).ToString("####.00")) + " </td> ";
                    TotalFPOValue += PORate;

                    float POPer = float.Parse(dsFabric.Tables[4].Rows[F]["POPer"].ToString() == "" ? "0" : dsFabric.Tables[4].Rows[F]["POPer"].ToString().ToString());
                    str += "   <td align='right' valign='top' >" + (POPer == 0 ? "" : (POPer).ToString("####.00")) + " </td> ";

                    TotalFPOPer += POPer;

                    float GRNRate = float.Parse(dsFabric.Tables[4].Rows[F]["GRNRate"].ToString() == "" ? "0" : dsFabric.Tables[4].Rows[F]["GRNRate"].ToString().ToString());
                    str += "   <td align='right' valign='top' >" + (GRNRate == 0 ? "" : (GRNRate).ToString("####.00")) + "  </td> ";

                    TotalFGRNValue += GRNRate;

                    float GRNPer = float.Parse(dsFabric.Tables[4].Rows[F]["GRNPer"].ToString() == "" ? "0" : dsFabric.Tables[4].Rows[F]["GRNPer"].ToString().ToString());
                    str += "   <td align='right' valign='top' >" + (GRNPer == 0 ? "" : (GRNPer).ToString("####.00")) + "  </td> ";
                    TotalFGRNPer += GRNPer;

                    str += "   </tr> ";
                }

                str += "   <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'> ";

                str += "   <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'> ";
                str += "   <td align='right' valign='top' style='font-weight: bold' >Total</td> ";
                str += "   <td align='right' valign='top' style='font-weight: bold' >" + (TotalFAllocateValue == 0 ? "" : (TotalFAllocateValue).ToString("####.00")) + "  </td> ";
                str += "   <td align='right' valign='top' style='font-weight: bold' >" + (TotalFAllocatePer == 0 ? "" : (TotalFAllocatePer).ToString("####.00")) + "</td> ";
                str += "   <td align='right' valign='top' style='font-weight: bold' >" + (TotalFPOValue == 0 ? "" : (TotalFPOValue).ToString("####.00")) + " </td> ";
                str += "   <td align='right' valign='top' style='font-weight: bold' >" + (TotalFPOPer == 0 ? "" : (TotalFPOPer).ToString("####.00")) + " </td> ";
                str += "   <td align='right' valign='top' style='font-weight: bold' >" + (TotalFGRNValue == 0 ? "" : (TotalFGRNValue).ToString("####.00")) + " </td> ";
                str += "   <td align='right' valign='top' style='font-weight: bold' >" + (TotalFGRNPer == 0 ? "" : (TotalFGRNPer).ToString("####.00")) + " </td> ";
                str += "   </tr> ";

                str += "   <tr> ";
                str += "   <td colspan='7' style='Font-weight:bold;font-size:12px;'>Accessory Budgeting </td> ";
                str += "   </tr> ";

                //str += "   <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'> ";
                //str += "   <td align='center' valign='top' style='font-weight: bold' rowspan='2' >Accessory </td> ";
                //str += "   <td align='left' valign='top' style='font-weight: bold;text-align: center;' colspan='2'>Allocated</td> ";
                //str += "   <td align='left' valign='top' style='font-weight: bold; text-align: center;' colspan='2'   >PO</td> ";
                //str += "   <td align='left' valign='top' style='font-weight: bold' colspan='2' >GRN</td> ";
                //str += "   </tr> ";
                //str += "   <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'> ";
                //str += "   <td align='center' valign='top' style='font-weight: bold' >Value </td> ";
                //str += "   <td align='center' valign='top' style='font-weight: bold' >% </td> ";
                //str += "   <td align='center' valign='top' style='font-weight: bold' >Value </td> ";
                //str += "   <td align='center' valign='top' style='font-weight: bold' >% </td> ";
                //str += "   <td align='center' valign='top' style='font-weight: bold' >Value </td> ";
                //str += "   <td align='center' valign='top' style='font-weight: bold' >% </td> ";
                //str += "   </tr> ";

                float TotalAAllocateValue = 0;
                float TotalAAllocatePer = 0;

                float TotalAPOValue = 0;
                float TotalAPOPer = 0;
                float TotalAGRNValue = 0;
                float TotalAGRNPer = 0;

                for (int A = 0; A < dsAccessory.Tables[1].Rows.Count; A++)
                {

                    str += "   <tr> ";
                    str += "   <td align='left' valign='top' >" + dsAccessory.Tables[1].Rows[A]["FabAcc"].ToString() + " </td> ";

                    float Rate = float.Parse(dsAccessory.Tables[1].Rows[A]["Rate"].ToString() == "" ? "0" : dsAccessory.Tables[1].Rows[A]["Rate"].ToString().ToString());
                    str += "   <td align='right' valign='top' >" + (Rate == 0 ? "" : (Rate).ToString("###0.00")) + " </td> ";

                    TotalAAllocateValue += Rate;

                    float Cost = float.Parse(dsAccessory.Tables[1].Rows[A]["Cost"].ToString() == "" ? "0" : dsAccessory.Tables[1].Rows[A]["Cost"].ToString().ToString());
                    str += "   <td align='right' valign='top' >" + (Cost == 0 ? "" : (Cost).ToString("###0.00")) + "  </td> ";
                    TotalAAllocatePer += Cost;

                    float POValue = float.Parse(dsAccessory.Tables[1].Rows[A]["POValue"].ToString() == "" ? "0" : dsAccessory.Tables[1].Rows[A]["POValue"].ToString().ToString());
                    str += "   <td align='right' valign='top' >" + (POValue == 0 ? "" : (POValue).ToString("###0.00")) + " </td> ";
                    TotalAPOValue += POValue;

                    float POPer = float.Parse(dsAccessory.Tables[1].Rows[A]["POPer"].ToString() == "" ? "0" : dsAccessory.Tables[1].Rows[A]["POPer"].ToString().ToString());
                    str += "   <td align='right' valign='top' >" + (POPer == 0 ? "" : (POPer).ToString("###0.00")) + " </td> ";
                    TotalAPOPer += POPer;

                    float ActualValue = float.Parse(dsAccessory.Tables[1].Rows[A]["ActualValue"].ToString() == "" ? "0" : dsAccessory.Tables[1].Rows[A]["ActualValue"].ToString().ToString());
                    str += "   <td align='right' valign='top' >" + (ActualValue == 0 ? "" : (ActualValue).ToString("###0.00")) + "  </td> ";
                    TotalAGRNValue += ActualValue;

                    float ActualPer = float.Parse(dsAccessory.Tables[1].Rows[A]["ActualPer"].ToString() == "" ? "0" : dsAccessory.Tables[1].Rows[A]["ActualPer"].ToString().ToString());
                    str += "   <td align='right' valign='top' >" + (ActualPer == 0 ? "" : (ActualPer).ToString("###0.00")) + "  </td> ";
                    TotalAGRNPer += ActualPer;
                    str += "   </tr> ";
                }


                str += "   <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'> ";
                str += "   <td align='right' valign='top' style='font-weight: bold' >Total</td> ";
                str += "   <td align='right' valign='top' style='font-weight: bold' >" + (TotalAAllocateValue == 0 ? "" : (TotalAAllocateValue).ToString("####.00")) + "  </td> ";
                str += "   <td align='right' valign='top' style='font-weight: bold' >" + (TotalAAllocatePer == 0 ? "" : (TotalAAllocatePer).ToString("####.00")) + "</td> ";
                str += "   <td align='right' valign='top' style='font-weight: bold' >" + (TotalAPOValue == 0 ? "" : (TotalAPOValue).ToString("####.00")) + " </td> ";
                str += "   <td align='right' valign='top' style='font-weight: bold' >" + (TotalAPOPer == 0 ? "" : (TotalAPOPer).ToString("####.00")) + " </td> ";
                str += "   <td align='right' valign='top' style='font-weight: bold' >" + (TotalAGRNValue == 0 ? "" : (TotalAGRNValue).ToString("####.00")) + " </td> ";
                str += "   <td align='right' valign='top' style='font-weight: bold' >" + (TotalAGRNPer == 0 ? "" : (TotalAGRNPer).ToString("####.00")) + " </td> ";
                str += "   </tr> ";


                str += "</table></td>";

                str += "<td  valign='top'><table width='300px;' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'> ";
                str += "   <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'> ";
                str += "   <td align='left' valign='top' style='font-weight: bold' rowspan='2' >Production / Others</td> ";
                str += "   <td align='left' valign='top' style='font-weight: bold; text-align: center;' colspan='2'  >Budgeted</td> ";
                str += "   </tr> ";

                str += "   <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'> ";
                str += "   <td align='right' valign='top' style='font-weight: bold' >Value</td> ";
                str += "   <td align='right' valign='top' style='font-weight: bold' >%</td> ";
                str += "   </tr> ";
                float TotalProdRate = 0;
                float TotalProdCost = 0;
                for (int B = 0; B < dtBugeting.Rows.Count; B++)
                {
                    if (dtBugeting.Rows[B]["Prod"].ToString() != "")
                    {
                        string strStyle = "";
                        if (dtBugeting.Rows[B]["Prod"].ToString() == "ProductionTotal" || dtBugeting.Rows[B]["Prod"].ToString() == "OtherTotal")
                            strStyle = "style='background-color: #c0c0c0; border-bottom: solid 2px #000000;Font-weight:bold'";

                        str += "   <tr> ";
                        str += "   <td align='left' valign='top' " + strStyle + ">" + dtBugeting.Rows[B]["Prod"].ToString() + " </td> ";

                        float ProdRate = float.Parse(dtBugeting.Rows[B]["ProdRate"].ToString() == "" ? "0" : dtBugeting.Rows[B]["ProdRate"].ToString().ToString());
                        str += "   <td align='right' valign='top' " + strStyle + ">" + (ProdRate == 0 ? "" : (ProdRate).ToString("###0.00")) + " </td> ";

                        float ProdCost = float.Parse(dtBugeting.Rows[B]["ProdCost"].ToString() == "" ? "0" : dtBugeting.Rows[B]["ProdCost"].ToString().ToString());
                        str += "   <td align='right' valign='top' " + strStyle + ">" + (ProdCost == 0 ? "" : (ProdCost).ToString("###0.00")) + "  </td> ";


                        if (dtBugeting.Rows[B]["Prod"].ToString() != "ProductionTotal" && dtBugeting.Rows[B]["Prod"].ToString() != "OtherTotal")
                        {
                            TotalProdRate += ProdRate;
                            TotalProdCost += ProdCost;
                        }
                        str += "   </tr> ";
                    }
                }

                str += "   <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'> ";
                str += "   <td align='right' valign='top' style='font-weight: bold'>Grand Total </td> ";
                str += "   <td align='right' valign='top' style='font-weight: bold' >" + TotalProdRate + "</td> ";
                str += "   <td align='right' valign='top' style='font-weight: bold' >" + TotalProdCost + "</td> ";
                str += "   </tr> ";

                str += "</table> </td>";
                str += " </tr></table>";
            }
        }

        str += "<br/> <center> <table width='400px' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>  ";
        str += "         <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>  ";
        str += "             <td align='center' valign='top' style='font-weight: bold' >Cost </td>  ";
        str += "             <td align='center' valign='top' style='font-weight: bold'  >Allocated</td>  ";
        str += "             <td align='center' valign='top' style='font-weight: bold'  >%</td>             ";
        str += "         </tr> ";
        str += "          <tr >    ";
        str += "              <td align='left' valign='top' >Fabric</td> ";
        str += "              <td align='right' valign='top' >" + FabricTotal + "</td> ";
        str += "              <td align='right' valign='top' >" + Math.Round((FabricTotal / (Convert.ToDouble(dt.Rows[0]["Avg_Rate_Nu"].ToString()) * Convert.ToDouble(dt.Rows[0]["Ecurr_conv"].ToString()))) * 100, 2) + "</td>    ";
        str += "          </tr>     ";
        str += "                <tr >  ";
        str += "              <td align='left' valign='top' >Accessory</td> ";
        str += "              <td align='right' valign='top' >" + AccTotal + "</td> ";
        str += "              <td align='right' valign='top' >" + Math.Round((AccTotal / (Convert.ToDouble(dt.Rows[0]["Avg_Rate_Nu"].ToString()) * Convert.ToDouble(dt.Rows[0]["Ecurr_conv"].ToString()))) * 100, 2) + "</td>    ";
        str += "          </tr>     ";
        str += "                <tr >  ";
        str += "              <td align='left' valign='top' >Production</td>  ";
        str += "              <td align='right' valign='top' >" + ProdutionTotal + "</td> ";
        str += "              <td align='right' valign='top' >" + Math.Round((ProdutionTotal / (Convert.ToDouble(dt.Rows[0]["Avg_Rate_Nu"].ToString()) * Convert.ToDouble(dt.Rows[0]["Ecurr_conv"].ToString()))) * 100, 2) + "</td>    ";
        str += "          </tr>     ";
        str += "                <tr >  ";
        str += "              <td align='left' valign='top' >Others</td> ";
        str += "              <td align='right' valign='top' >" + OtherTotal + "</td> ";
        str += "              <td align='right' valign='top' >" + Math.Round((OtherTotal / (Convert.ToDouble(dt.Rows[0]["Avg_Rate_Nu"].ToString()) * Convert.ToDouble(dt.Rows[0]["Ecurr_conv"].ToString()))) * 100, 2) + "</td>    ";
        str += "          </tr>               ";
        str += "                <tr >  ";
        str += "              <td align='left' valign='top' style='background-color: #c0c0c0;font-weight: bold'>Total</td> ";
        str += "              <td align='right' valign='top' style='background-color: #c0c0c0;font-weight: bold' >" + (Convert.ToDouble(FabricTotal) + Convert.ToDouble(AccTotal) + Convert.ToDouble(ProdutionTotal) + Convert.ToDouble(OtherTotal)).ToString() + "</td> ";
        str += "              <td align='right' valign='top' style='background-color: #c0c0c0;font-weight: bold'>" + Math.Round(((FabricTotal + AccTotal + ProdutionTotal + OtherTotal) / (Convert.ToDouble(dt.Rows[0]["Avg_Rate_Nu"].ToString()) * Convert.ToDouble(dt.Rows[0]["Ecurr_conv"].ToString()))) * 100, 2) + "</td>    ";
        str += "          </tr>               ";
        str += "          </table> </center>";


        Literal1.Text = str1;
        Literal2.Text = str;
    }
}
