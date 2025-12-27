using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

public partial class TandAapproval_Controls_ViewSketch : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        BindGrid();
    }

    public void BindGrid()
    {

        string strSelect = string.Empty;
        string str = string.Empty;
        string strPre = string.Empty;
        string SetPre = string.Empty;
        string SetDes = string.Empty;

        try
        {



            //str = " Select Export_ORder.Key_Number,Pty_mt.Alias BuyerAlias,Brand.Brand,Style.StyleNo,Export_Order_Detail.long_description,Brand.Brand+','+StyleNo KeyValue,Sum(First_Quantity) Quantity, ";
            //str += " case when Min(Style_Size_Delivery.First_Delivery_Date) = Max(Style_Size_Delivery.First_Delivery_Date)  ";
            //str += " then convert(varchar(20),Min(Style_Size_Delivery.First_Delivery_Date),6) else convert(varchar(20),Min(Style_Size_Delivery.First_Delivery_Date),6) +' To ' + ";
            //str += " convert(varchar(20),Max(Style_Size_Delivery.First_Delivery_Date),6) end DDate,  Sum(Shipped_Quantity) Shipped_Quantity,Style_Size_Delivery.CompCode, ";
            //str += " Style_Size_Delivery.pREMISES  ,style_specsheet.id as SpecSheetID,cast(Avg_Rate_Nu as varchar(5)) + ' ' + cast(Currency_Type as varchar(5)) FOB  ";
            //str += " From Style_Size_Delivery inner Join Export_Order on Export_ORder.Key_Number =  Style_Size_Delivery.Key_number and  Export_ORder.CompCode =  Style_Size_Delivery.Compcode  ";
            //str += " inner Join Pty_mt on Pty_mt.Id = Export_Order.Buyer_Name   inner Join Brand on Export_Order.Brand =  Brand.ID inner Join Style on  ";
            //str += " Style.ID  = Export_ORder.Style  inner join Export_Order_Detail on Export_Order_Detail.Key_Number =  Export_ORder.Key_Number and  ";
            //str += " Export_Order_Detail.Edp_Number =  Style_Size_Delivery.Edp_Number and  Export_Order_Detail.CompCode =  Export_ORder.CompCode   ";
            //str += " LEFT JOIN style_specsheet ON STYLE.id=style_specsheet.StyleId where Style_Size_Delivery.KEY_NUMBER in ('" + hd_KeyNo_ViewSketch.Value.Replace(",", "','") + "') ";


            //str += strSelect + "Group By  Export_ORder.Key_Number,Alias,Brand.Brand,StyleNo,Export_Order_Detail.long_description,style_specsheet.id,Style_Size_Delivery.CompCode,Style_Size_Delivery.pREMISES ,Avg_Rate_Nu,Currency_Type      ORder By case when style_specsheet.id is not null then 1 else 2 end ,Min(First_delivery_date)  ";


            str = " Select Export_ORder.Key_Number,Pty_mt.Alias BuyerAlias, Brand.Brand,Style.StyleNo,EOD.long_description,Brand.Brand + ',' + StyleNo KeyValue,Sum(First_Quantity) Quantity  ";
            str += " ,case when Min(Style_Size_Delivery.First_Delivery_Date) = Max(Style_Size_Delivery.First_Delivery_Date) ";
            str += "          then convert(varchar(20),Min(Style_Size_Delivery.First_Delivery_Date),6) else convert(varchar(20), Min(Style_Size_Delivery.First_Delivery_Date), 6) + ' To ' +  ";
            str += "          convert(varchar(20), Max(Style_Size_Delivery.First_Delivery_Date), 6) end DDate ";
            str += "   , Sum(Shipped_Quantity) Shipped_Quantity,Style_Size_Delivery.CompCode ";
            str += " ,Style_Size_Delivery.pREMISES ";
            str += " ,cast(Avg_Rate_Nu as varchar(6)) + ' ' + cast(Currency_Type as varchar(5)) FOB  ,EOD.STYLE StyleID ";
            str += " From Style_Size_Delivery ";
            str += "     inner Join Export_Order on Export_ORder.Key_Number = Style_Size_Delivery.Key_number and Export_ORder.CompCode = Style_Size_Delivery.Compcode ";
            str += "     inner Join Pty_mt on Pty_mt.Id = Export_Order.Buyer_Name ";
            str += "     inner Join Brand on Export_Order.Brand = Brand.ID ";
            str += "     inner join Export_Order_Detail EOD on EOD.Key_Number = Export_ORder.Key_Number and ";
            str += "                                     EOD.Edp_Number = Style_Size_Delivery.Edp_Number and EOD.CompCode = Export_ORder.CompCode ";
            str += "     inner Join Style on  Style.ID = EOD.Style ";
            str += " Where Style_Size_Delivery.KEY_NUMBER in ('" + hd_KeyNo_ViewSketch.Value.Replace(",", "','") + "') ";
            str += " Group By Export_ORder.Key_Number,Alias,Brand.Brand,StyleNo,EOD.long_description,EOD.STYLE,Style_Size_Delivery.CompCode,Style_Size_Delivery.pREMISES ,Avg_Rate_Nu,Currency_Type ";
            str += " ORder By Min(First_delivery_date) ";



            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
             CommandType.Text, str).Tables[0];
            dl_tvolunteer.DataSource = dt;
            dl_tvolunteer.DataBind();

          

        }
        catch { }

    }
}

