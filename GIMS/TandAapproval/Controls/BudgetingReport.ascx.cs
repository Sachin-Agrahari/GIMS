using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TandAapproval_Controls_BudgetingReport : System.Web.UI.UserControl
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
        string str = "", str1 = "",qry = "";
        str = "Select Company.company,Premises.add1,Premises.city from Premises inner Join Company on Premises.companyid = Company.id inner Join Export_Order on Export_Order.CompCode = PREMISES.CompCode where Export_Order.KEY_NUMBER ='" + Key_number + "' ";
        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        lblCmpName.Text = dt.Rows[0][0].ToString();
        lblCmpAddress.Text = dt.Rows[0][1].ToString();
        lblCmpCity.Text = dt.Rows[0][2].ToString();

        str = " Select  COnvert(varchar(15),Order_Date,106) Order_Date ,BuyerAlias,STYLENO,brand,AGDesc,SEGMENTS,ProdMerchant,Merchant,FABRIC,isnull(FabPrint,'')+isnull(FabColor,'') FabColor,QUALITY,Season,long_description, ";
        str += " Avg_Rate_Nu,Ccurr_conv,COnvert(varchar(15),PCD,106) PCD,COnvert(varchar(15),First_delivery_date,106) First_delivery_date,COnvert(varchar(15),SECOND_DELIVERY_DATE,106) SECOND_DELIVERY_DATE,Shipped_Mode,COUNTRY,Premises,sum(FIRST_QUANTITY) FIRST_QUANTITY,SpecSheetID  from vwConsolidate_Export_Order where KEy_NUmber = '" + Key_number + "' ";
        str += " Group By Order_Date,BuyerAlias,STYLENO,brand,AGDesc,SEGMENTS,ProdMerchant,Merchant,FABRIC,FabPrint,FabColor,QUALITY,Season,long_description, ";
        str += " Avg_Rate_Nu,Ccurr_conv,PCD,First_delivery_date,SECOND_DELIVERY_DATE,Shipped_Mode,COUNTRY,Premises,SpecSheetID ";
                
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];



        str = " <br/>   <table width='1000px' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'> ";
        str += "           <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'> ";
        str += "               <td align='center' valign='top' style='font-weight: bold'>S.No. </td> ";
        str += "               <td align='center' valign='top' style='font-weight: bold; text-align: left' >Ex-Factory</td> ";
        str += "               <td align='center' valign='top' style='font-weight: bold; text-align: left' >Ex-Country</td> ";
        str += "               <td align='center' valign='top' style='font-weight: bold; text-align: center' >PCD</td> ";
        str += "               <td align='left' valign='top' style='font-weight: bold; text-align: center' >Print / Color</td> ";
        str += "               <td align='left' valign='top' style='font-weight: bold; text-align: center' >Mode</td> ";
        str += "               <td align='left' valign='top' style='font-weight: bold; text-align: center' >Country</td> ";
        str += "              <td align='left' valign='top' style='font-weight: bold; text-align: center' >Qty</td> ";
        str += "               <td align='left' valign='top' style='font-weight: bold; text-align: center' >Premises</td> ";
        str += "           </tr> ";

        long Qty = 0;
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            str += "           <tr> ";
            str += "               <td align='left' valign='top'>" + (i + 1) + "</td> ";
            str += "               <td align='left' valign='top'>" + dt.Rows[i]["First_delivery_date"].ToString() + "</td> ";
            str += "               <td align='left' valign='top'>" + dt.Rows[i]["SECOND_DELIVERY_DATE"].ToString() + "</td> ";
            str += "               <td align='left' valign='top'>" + dt.Rows[i]["PCD"].ToString() + "</td> ";
            str += "               <td align='left' valign='top'>" + dt.Rows[i]["FabColor"].ToString() + "</td> ";
            str += "               <td align='Center' valign='top'>" + dt.Rows[i]["Shipped_Mode"].ToString() + "</td> ";
            str += "               <td align='Center' valign='top'>" + dt.Rows[i]["COUNTRY"].ToString() + "</td> ";
            str += "               <td align='right' valign='top'>" + dt.Rows[i]["FIRST_QUANTITY"].ToString() + "</td> ";
            str += "               <td align='right' valign='top'>" + dt.Rows[i]["Premises"].ToString() + "</td> ";
            str += "           </tr> ";
            Qty +=  Convert.ToInt64(dt.Rows[i]["FIRST_QUANTITY"].ToString());
        }
        str += "   <tr> <td align='right' colspan='7'><strong>Total Qty :</strong></td> ";
        str += "   <td align='right'><strong>" + Qty.ToString()  + "</strong></td><td></td> </tr>";
        str += "   </table> ";

         #region Order
         Image1.ImageUrl = "../getBOMimg.aspx?id=" + dt.Rows[0]["SpecSheetID"].ToString() + "";
       
         //str1 += " <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'><td align='center' valign='top' style='font-weight: bold'>S.No.</td> ";
         //str1 += " <td align='center' valign='top' style='font-weight: bold; text-align: left'>Parts</td><td align='center' valign='top' style='font-weight: bold; text-align: left'>Operation</td> ";
         //str1 += " <td align='center' valign='top' style='font-weight: bold; text-align: center'>M/c<br />SMV</td><td align='left' valign='top' style='font-weight: bold; text-align: center'>Req.<br />Mc</td></tr>";
         //str1 += " <tr> ";
         str1 += "<table border='1' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;width:100%;height:150px'><tr> <td align='left' valign='top'><strong>Our Ref. No.</strong></td> ";
         str1 += "           <td align='left' valign='top'>" + Key_number + "    Initail / " + dt.Rows[0]["Order_Date"].ToString() + "</td> ";
         str1 += "           <td align='left' valign='top'><b>Fabric</b></td> ";
         str1 += "           <td align='right' valign='top'>" + dt.Rows[0]["FABRIC"].ToString() + " </td> ";         
         str1 += "       </tr> ";
         str1 += "       <tr> ";
         str1 += "           <td align='left' valign='top'><b>Buyer</b></td> ";
         str1 += "           <td align='left' valign='top'>" + dt.Rows[0]["BuyerAlias"].ToString() + " </td> ";
         str1 += "           <td align='left' valign='top'><b>Print / Colour</b></td> ";
         str1 += "           <td align='right' valign='top'>" + dt.Rows[0]["FabColor"].ToString() + " </td> ";         
         str1 += "       </tr> ";
         str1 += "       <tr> ";
         str1 += "           <td align='left' valign='top'><b>Style</b></td> ";
         str1 += "           <td align='left' valign='top'>" + dt.Rows[0]["STYLENO"].ToString() + " </td> ";
         str1 += "          <td align='left' valign='top'><b>Quality</b></td> ";
         str1 += "           <td align='right' valign='top'>" + dt.Rows[0]["QUALITY"].ToString() + "  </td> ";         
         str1 += "       </tr> ";
         str1 += "       <tr> ";
         str1 += "           <td align='left' valign='top'><b>Brand</b></td> ";
         str1 += "           <td align='left' valign='top'>" + dt.Rows[0]["brand"].ToString() + " </td> ";
         str1 += "           <td align='left' valign='top'><b>Garment Desc.</b></td> ";
         str1 += "           <td align='right' valign='top'>" + dt.Rows[0]["long_description"].ToString() + " </td> ";         
         str1 += "       </tr> ";
         str1 += "       <tr> ";
         str1 += "           <td align='left' valign='top'><b>Season</b></td> ";
         str1 += "           <td align='left' valign='top'>" + dt.Rows[0]["Season"].ToString() + "</td> ";
         str1 += "           <td align='left' valign='top'><b>Total Quantity</b></td> ";
         str1 += "           <td align='right' valign='top'>"+ Qty.ToString() +"</td> ";         
         str1 += "       </tr> ";
         str1 += "       <tr> ";
         str1 += "           <td align='left' valign='top'><b>Age Group</b></td> ";
         str1 += "           <td align='left' valign='top'>" + dt.Rows[0]["AGDesc"].ToString() + " </td> ";
         str1 += "           <td align='left' valign='top'><b>Avg. Rate</b></td> ";
         str1 += "           <td align='right' valign='top'>" + dt.Rows[0]["Avg_Rate_Nu"].ToString() + " </td> ";         
         str1 += "       </tr> ";
         str1 += "       <tr> ";
         str1 += "           <td align='left' valign='top'><b>Samp / Prod.</b></td> ";
         str1 += "           <td align='left' valign='top'>" + dt.Rows[0]["Merchant"].ToString() + "/ " + dt.Rows[0]["ProdMerchant"].ToString() + "</td> ";
         str1 += "           <td align='left' valign='top'><b>Costing Conv. Rt.</b></td> ";
         str1 += "           <td align='right' valign='top'>" + dt.Rows[0]["Ccurr_conv"].ToString() + " </td> ";         
         str1 += "       </tr> ";
         str1 += "       </table> ";
         #endregion

         #region FabricAccDetail
         str += "<br/> <table width='1000px' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'> ";
         str += "   <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'> ";
         str += "   <td align='center' valign='top' style='font-weight: bold' rowspan='2' >Fabric / Accessory </td> ";
         str += "   <td align='center' valign='top' style='font-weight: bold'  rowspan='2' >Purchase Type</td> ";
         str += "   <td align='center' valign='top' style='font-weight: bold'  rowspan='2' >Qty</td> ";
         str += "   <td align='center' valign='top' style='font-weight: bold'  rowspan='2'>UOM</td> ";
         str += "   <td align='left' valign='top' style='font-weight: bold'  rowspan='2'>Rate</td> ";
         str += "   <td align='left' valign='top' style='font-weight: bold; text-align: center;' colspan='2'  >Budgeted</td> ";
         str += "   <td align='left' valign='top' style='font-weight: bold' rowspan='2' >Production / Others</td> ";
         str += "   <td align='left' valign='top' style='font-weight: bold; text-align: center;' colspan='2'  >Budgeted</td> ";
         str += "   </tr> ";
         str += "   <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'> ";
         str += "   <td align='left' valign='top' style='font-weight: bold' >Value</td> ";
         str += "   <td align='left' valign='top' style='font-weight: bold' >%</td> ";
         str += "   <td align='left' valign='top' style='font-weight: bold' >Value</td> ";
         str += "   <td align='left' valign='top' style='font-weight: bold' >%</td> ";
         str += "   </tr> ";

         qry = " Sp_SelectBugetingMaterial '" + Key_number + "' ";
         DataTable dtFabric = new DataTable();
         string StrStyle= "";
         Double FabricTotal = 0, AccTotal = 0, ProdutionTotal = 0, OtherTotal = 0;
         dtFabric = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, qry).Tables[0];
         for (int i = 0; i < dtFabric.Rows.Count; i++)
         {          
             if (dtFabric.Rows[i]["Type"].ToString() == "F")
             {
                 FabricTotal = Convert.ToDouble(dtFabric.Rows[i]["Rate"].ToString());
             }
             if (dtFabric.Rows[i]["Type"].ToString() == "A")
             {
                 AccTotal = Convert.ToDouble(dtFabric.Rows[i]["Rate"].ToString());
             }
             if (dtFabric.Rows[i]["PType"].ToString() == "P")
             {
                 ProdutionTotal = Convert.ToDouble(dtFabric.Rows[i]["ProdRate"].ToString());
             }
             if (dtFabric.Rows[i]["PType"].ToString() == "O")
             {
                 OtherTotal = Convert.ToDouble(dtFabric.Rows[i]["ProdRate"].ToString());
             }
             StrStyle = "";
             if (dtFabric.Rows[i]["Prod"].ToString() == "ProductionTotal" || dtFabric.Rows[i]["Prod"].ToString() == "OtherTotal")
             {
                 StrStyle = "style='background-color: #c0c0c0;font-weight: bold;'";
             }

             if (dtFabric.Rows[i]["Material"].ToString() == "Fabric Total" )
             {
                 str += "   <tr> <td align='right' style='background-color: #c0c0c0;' colspan='5'><strong>"+ dtFabric.Rows[i]["Material"].ToString() +"</strong></td> ";
                 str += "   <td align='right' valign='top' style='background-color: #c0c0c0;font-weight: bold;' >" + FabricTotal.ToString() + " </td> ";
                 str += "   <td align='right' valign='top' style='background-color: #c0c0c0;font-weight: bold;' >" + Math.Round((FabricTotal / (Convert.ToDouble(dt.Rows[0]["Avg_Rate_Nu"].ToString()) * Convert.ToDouble(dt.Rows[0]["Ccurr_conv"].ToString()))) * 100, 2) + " </td> ";
                 str += "   <td align='left' " + StrStyle + " valign='top'>" + dtFabric.Rows[i]["Prod"].ToString() + " </td> ";
                 str += "   <td align='right' " + StrStyle + " valign='top'>" + dtFabric.Rows[i]["ProdRate"].ToString() + " </td> ";
                 str += "   <td align='right' " + StrStyle + " valign='top'>" + dtFabric.Rows[i]["ProdCost"].ToString() + " </td> ";
                 str += "   </tr> ";
             }
             else if( dtFabric.Rows[i]["Material"].ToString() == "Accessory Total")
             {
                 str += "   <tr> <td align='right' style='background-color: #c0c0c0;' colspan='5'><strong>"+ dtFabric.Rows[i]["Material"].ToString() +"</strong></td> ";
                 str += "   <td align='right' valign='top' style='background-color: #c0c0c0;font-weight: bold;' >" + AccTotal.ToString() + " </td> ";
                 str += "   <td align='right' valign='top' style='background-color: #c0c0c0;font-weight: bold;' >" + Math.Round((AccTotal / (Convert.ToDouble(dt.Rows[0]["Avg_Rate_Nu"].ToString()) * Convert.ToDouble(dt.Rows[0]["Ccurr_conv"].ToString()))) * 100, 2) + " </td> ";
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
             str += "   <td align='right' valign='top'>" + Math.Round((Convert.ToDouble(dtFabric.Rows[i]["Rate"].ToString()) / (Convert.ToDouble(dt.Rows[0]["Avg_Rate_Nu"].ToString()) * Convert.ToDouble(dt.Rows[0]["Ccurr_conv"].ToString()))) * 100, 2) + " </td> ";
             str += "   <td align='left' " + StrStyle + " valign='top'>" + dtFabric.Rows[i]["Prod"].ToString() + " </td> ";
             str += "   <td align='right' " + StrStyle + " valign='top'>" + dtFabric.Rows[i]["ProdRate"].ToString() + " </td> ";
             str += "   <td align='right' " + StrStyle + " valign='top'>" + dtFabric.Rows[i]["ProdCost"].ToString() + " </td> ";
             str += "   </tr> ";
             }
         }
         str += "   </table> ";
         #endregion


        str += "<br/> <center> <table width='400px' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>  ";
        str += "         <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>  ";
        str += "             <td align='center' valign='top' style='font-weight: bold' >Cost </td>  ";
        str += "             <td align='center' valign='top' style='font-weight: bold'  >Allocated</td>  ";
        str += "             <td align='center' valign='top' style='font-weight: bold'  >%</td>             ";       
        str += "         </tr> ";
       str += "          <tr >    ";               
       str += "              <td align='left' valign='top' >Fabric</td> ";
       str += "              <td align='right' valign='top' >"+ FabricTotal+"</td> ";
       str += "              <td align='right' valign='top' >" + Math.Round((FabricTotal / (Convert.ToDouble(dt.Rows[0]["Avg_Rate_Nu"].ToString()) * Convert.ToDouble(dt.Rows[0]["Ccurr_conv"].ToString()))) * 100, 2) + "</td>    ";            
       str += "          </tr>     ";
       str += "                <tr >  ";                 
       str += "              <td align='left' valign='top' >Accessory</td> ";
       str += "              <td align='right' valign='top' >" + AccTotal + "</td> ";
       str += "              <td align='right' valign='top' >" + Math.Round((AccTotal / (Convert.ToDouble(dt.Rows[0]["Avg_Rate_Nu"].ToString()) * Convert.ToDouble(dt.Rows[0]["Ccurr_conv"].ToString()))) * 100, 2) + "</td>    ";
       str += "          </tr>     ";
       str += "                <tr >  ";                 
       str += "              <td align='left' valign='top' >Production</td>  ";
       str += "              <td align='right' valign='top' >" + ProdutionTotal  + "</td> ";
       str += "              <td align='right' valign='top' >" + Math.Round((ProdutionTotal / (Convert.ToDouble(dt.Rows[0]["Avg_Rate_Nu"].ToString()) * Convert.ToDouble(dt.Rows[0]["Ccurr_conv"].ToString()))) * 100, 2) + "</td>    ";
       str += "          </tr>     ";
       str += "                <tr >  ";                 
       str += "              <td align='left' valign='top' >Others</td> ";
       str += "              <td align='right' valign='top' >" + OtherTotal + "</td> ";
       str += "              <td align='right' valign='top' >" + Math.Round((OtherTotal / (Convert.ToDouble(dt.Rows[0]["Avg_Rate_Nu"].ToString()) * Convert.ToDouble(dt.Rows[0]["Ccurr_conv"].ToString()))) * 100, 2) + "</td>    ";
       str += "          </tr>               ";
       str += "                <tr >  ";
       str += "              <td align='left' valign='top' style='background-color: #c0c0c0;font-weight: bold'>Total</td> ";
       str += "              <td align='right' valign='top' style='background-color: #c0c0c0;font-weight: bold' >" + (Convert.ToDouble(FabricTotal) +Convert.ToDouble( AccTotal) + Convert.ToDouble(ProdutionTotal) +Convert.ToDouble( OtherTotal)).ToString() + "</td> ";
       str += "              <td align='right' valign='top' style='background-color: #c0c0c0;font-weight: bold'>" + Math.Round(((FabricTotal + AccTotal + ProdutionTotal + OtherTotal) / (Convert.ToDouble(dt.Rows[0]["Avg_Rate_Nu"].ToString()) * Convert.ToDouble(dt.Rows[0]["Ccurr_conv"].ToString()))) * 100, 2) + "</td>    ";
       str += "          </tr>               ";
       str += "          </table> </center>";

         //#region FabricAccDetail
         //str += "<br/> <table width='1000px' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'> ";
         //str += "   <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'> ";
         //str += "   <td align='center' valign='top' style='font-weight: bold' rowspan='2' >Fabric / Accessory </td> ";
         //str += "   <td align='center' valign='top' style='font-weight: bold'  rowspan='2' >Purchase Type</td> ";
         //str += "   <td align='center' valign='top' style='font-weight: bold'  rowspan='2' >Qty</td> ";
         //str += "   <td align='center' valign='top' style='font-weight: bold'  rowspan='2'>UOM</td> ";
         //str += "   <td align='left' valign='top' style='font-weight: bold'  rowspan='2'>Rate</td> ";
         //str += "   <td align='left' valign='top' style='font-weight: bold; text-align: center;' colspan='2'  >Budgeted</td> ";
         //str += "   <td align='left' valign='top' style='font-weight: bold' rowspan='2' >Production / Others</td> ";
         //str += "   <td align='left' valign='top' style='font-weight: bold; text-align: center;' colspan='2'  >Budgeted</td> ";
         //str += "   </tr> ";
         //str += "   <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'> ";
         //str += "   <td align='left' valign='top' style='font-weight: bold' >Value</td> ";
         //str += "   <td align='left' valign='top' style='font-weight: bold' >%</td> ";
         //str += "   <td align='left' valign='top' style='font-weight: bold' >Value</td> ";
         //str += "   <td align='left' valign='top' style='font-weight: bold' >%</td> ";
         //str += "   </tr> ";

         //qry = " Sp_SelectBugetingMaterial '14-8273' ";
         //DataTable dtFabric = new DataTable();
         //string MType = "F", StrStyle = "";
         //Double FabricTotal = 0, AccTotal = 0, ProdutionTotal = 0, OtherTotal = 0;
         //dtFabric = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, qry).Tables[0];
         //for (int i = 0; i < dtFabric.Rows.Count; i++)
         //{
         //    if (dtFabric.Rows[i]["Type"].ToString() == "F")
         //    {
         //        FabricTotal += Convert.ToDouble(dtFabric.Rows[i]["Rate"].ToString());
         //    }
         //    if (dtFabric.Rows[i]["Type"].ToString() == "A")
         //    {
         //        AccTotal += Convert.ToDouble(dtFabric.Rows[i]["Rate"].ToString());
         //    }
         //    if (dtFabric.Rows[i]["PType"].ToString() == "P")
         //    {
         //        ProdutionTotal += Convert.ToDouble(dtFabric.Rows[i]["ProdRate"].ToString());
         //    }
         //    if (dtFabric.Rows[i]["PType"].ToString() == "O")
         //    {
         //        OtherTotal += Convert.ToDouble(dtFabric.Rows[i]["ProdRate"].ToString());
         //    }
         //    StrStyle = "";
         //    if (dtFabric.Rows[i]["Prod"].ToString() == "ProductionTotal" || dtFabric.Rows[i]["Prod"].ToString() == "OtherTotal")
         //    {
         //        StrStyle = "style='background-color: #c0c0c0;font-weight: bold;'";
         //    }


         //    if (MType != dtFabric.Rows[i]["Type"].ToString())
         //    {
         //        str += "   <tr> <td align='right' style='background-color: #c0c0c0;' colspan='5'><strong>Fabric Total</strong></td> ";
         //        str += "   <td align='right' valign='top' style='background-color: #c0c0c0;' >" + FabricTotal.ToString() + " </td> ";
         //        str += "   <td align='right' valign='top' style='background-color: #c0c0c0;' >" + Math.Round((FabricTotal / (Convert.ToDouble(dt.Rows[0]["Avg_Rate_Nu"].ToString()) * Convert.ToDouble(dt.Rows[0]["Ccurr_conv"].ToString()))) * 100, 2) + " </td> ";

         //        str += "   <td align='left' " + StrStyle + " valign='top'>" + dtFabric.Rows[i]["Prod"].ToString() + " </td> ";
         //        str += "   <td align='right' " + StrStyle + " valign='top'>" + dtFabric.Rows[i]["ProdRate"].ToString() + " </td> ";
         //        str += "   <td align='right' " + StrStyle + " valign='top'>" + dtFabric.Rows[i]["ProdCost"].ToString() + " </td> ";
         //        str += "   </tr> ";

         //        str += "   <tr> ";
         //        str += "   <td align='left' valign='top'>" + dtFabric.Rows[i]["Material"].ToString() + " </td> ";
         //        str += "   <td align='left' valign='top'>" + dtFabric.Rows[i]["Imported"].ToString() + "</td> ";
         //        str += "   <td align='right' valign='top'>" + dtFabric.Rows[i]["Consumption"].ToString() + "</td> ";
         //        str += "   <td align='right' valign='top'>" + dtFabric.Rows[i]["UNITS"].ToString() + " </td> ";
         //        str += "   <td align='right' valign='top'>" + dtFabric.Rows[i]["itemRate"].ToString() + " </td> ";
         //        str += "   <td align='right' valign='top'>" + dtFabric.Rows[i]["Rate"].ToString() + " </td> ";
         //        str += "   <td align='right' valign='top'>" + Math.Round((Convert.ToDouble(dtFabric.Rows[i]["Rate"].ToString()) / (Convert.ToDouble(dt.Rows[0]["Avg_Rate_Nu"].ToString()) * Convert.ToDouble(dt.Rows[0]["Ccurr_conv"].ToString()))) * 100, 2) + " </td> ";
         //        str += "   <td align='left' " + StrStyle + " valign='top'>" + dtFabric.Rows[i]["Prod"].ToString() + " </td> ";
         //        str += "   <td align='right' " + StrStyle + " valign='top'>" + dtFabric.Rows[i]["ProdRate"].ToString() + " </td> ";
         //        str += "   <td align='right' " + StrStyle + "  valign='top'>" + dtFabric.Rows[i]["ProdCost"].ToString() + " </td> ";
         //        str += "   </tr> ";

         //        MType = dtFabric.Rows[i]["Type"].ToString();
         //    }
         //    else if (i == dtFabric.Rows.Count - 1)
         //    {
         //        str += "   <tr> ";
         //        str += "   <td align='left' valign='top'>" + dtFabric.Rows[i]["Material"].ToString() + " </td> ";
         //        str += "   <td align='left' valign='top'>" + dtFabric.Rows[i]["Imported"].ToString() + "</td> ";
         //        str += "   <td align='right' valign='top'>" + dtFabric.Rows[i]["Consumption"].ToString() + "</td> ";
         //        str += "   <td align='right' valign='top'>" + dtFabric.Rows[i]["UNITS"].ToString() + " </td> ";
         //        str += "   <td align='right' valign='top'>" + dtFabric.Rows[i]["itemRate"].ToString() + " </td> ";
         //        str += "   <td align='right' valign='top'>" + dtFabric.Rows[i]["Rate"].ToString() + " </td> ";
         //        str += "   <td align='right' valign='top'>" + Math.Round((Convert.ToDouble(dtFabric.Rows[i]["Rate"].ToString()) / (Convert.ToDouble(dt.Rows[0]["Avg_Rate_Nu"].ToString()) * Convert.ToDouble(dt.Rows[0]["Ccurr_conv"].ToString()))) * 100, 2) + " </td> ";
         //        str += "   <td align='left' " + StrStyle + " valign='top'>" + dtFabric.Rows[i]["Prod"].ToString() + " </td> ";
         //        str += "   <td align='right' " + StrStyle + " valign='top'>" + dtFabric.Rows[i]["ProdRate"].ToString() + " </td> ";
         //        str += "   <td align='right' " + StrStyle + " valign='top'>" + dtFabric.Rows[i]["ProdCost"].ToString() + " </td> ";
         //        str += "   </tr> ";

         //        str += "   <tr> <td align='right' style='background-color: #c0c0c0;' colspan='5'><strong>Accessory Total</strong></td> ";
         //        str += "   <td align='right' valign='top' style='background-color: #c0c0c0;' >" + AccTotal.ToString() + " </td> ";
         //        str += "   <td align='right' valign='top' style='background-color: #c0c0c0;' >" + Math.Round((AccTotal / (Convert.ToDouble(dt.Rows[0]["Avg_Rate_Nu"].ToString()) * Convert.ToDouble(dt.Rows[0]["Ccurr_conv"].ToString()))) * 100, 2) + " </td> ";
         //        str += "   <td align='left' " + StrStyle + " valign='top'>" + dtFabric.Rows[i]["Prod"].ToString() + " </td> ";
         //        str += "   <td align='right' " + StrStyle + " valign='top'>" + dtFabric.Rows[i]["ProdRate"].ToString() + " </td> ";
         //        str += "   <td align='right' " + StrStyle + " valign='top'>" + dtFabric.Rows[i]["ProdCost"].ToString() + " </td> ";
         //        str += "   </tr> ";
         //        MType = dtFabric.Rows[i]["Type"].ToString();
         //    }
         //    else
         //    {
         //        str += "   <tr> ";
         //        str += "   <td align='left' valign='top'>" + dtFabric.Rows[i]["Material"].ToString() + " </td> ";
         //        str += "   <td align='left' valign='top'>" + dtFabric.Rows[i]["Imported"].ToString() + "</td> ";
         //        str += "   <td align='right' valign='top'>" + dtFabric.Rows[i]["Consumption"].ToString() + "</td> ";
         //        str += "   <td align='right' valign='top'>" + dtFabric.Rows[i]["UNITS"].ToString() + " </td> ";
         //        str += "   <td align='right' valign='top'>" + dtFabric.Rows[i]["itemRate"].ToString() + " </td> ";
         //        str += "   <td align='right' valign='top'>" + dtFabric.Rows[i]["Rate"].ToString() + " </td> ";
         //        str += "   <td align='right' valign='top'>" + Math.Round((Convert.ToDouble(dtFabric.Rows[i]["Rate"].ToString()) / (Convert.ToDouble(dt.Rows[0]["Avg_Rate_Nu"].ToString()) * Convert.ToDouble(dt.Rows[0]["Ccurr_conv"].ToString()))) * 100, 2) + " </td> ";
         //        str += "   <td align='left' " + StrStyle + " valign='top'>" + dtFabric.Rows[i]["Prod"].ToString() + " </td> ";
         //        str += "   <td align='right' " + StrStyle + " valign='top'>" + dtFabric.Rows[i]["ProdRate"].ToString() + " </td> ";
         //        str += "   <td align='right' " + StrStyle + " valign='top'>" + dtFabric.Rows[i]["ProdCost"].ToString() + " </td> ";
         //        str += "   </tr> ";
         //    }
         //}
         //str += "   </table> ";
         //#endregion
         Literal1.Text = str1;
         Literal2.Text = str;
    }
}
