using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using Microsoft.ApplicationBlocks.Data;

public partial class Production_New_Report_Cutting_Report_Cutting_Report : System.Web.UI.Page
{
    GGWebService a = new GGWebService();
    protected void Page_Load(object sender, EventArgs e)
    {
         if(!IsPostBack)
         {
             DataTable Dt = new DataTable();
          //   Request.QueryString["Dep_id"].ToString()
             Dt = a.GetPremises("3");
             //ddl_Premises.DataSource = Dt;
             //ddl_Premises.DataTextField = "PREMISES";
             //ddl_Premises.DataValueField = "CompCode";
             //ddl_Premises.DataBind();
             if (DateTime.Now.AddDays(-1).DayOfWeek.ToString() == "Sunday")
             {
                 cal1.EndDate = DateTime.Now.AddDays(1);
                 txtDate.Text = DateTime.Now.AddDays(-1).ToString("dd-MMM-yyyy");
             }

             else
             {
                 cal1.EndDate = DateTime.Now.AddDays(1);
                 txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
             }
             DataTable DCom = new DataTable();
             DCom = a.GetCompName(Session["CookieConnection"].ToString());
             LblCompName.Text = DCom.Rows[0]["COMPANY"].ToString();
             LblAddress.Text = DCom.Rows[0]["ADDRESS1"].ToString();    
             MainBind();
         }
    }
    public void MainBind()
    {
     
        // BindGrid("GG236", "21-jan-2015");

        //if (ddl_Premises.SelectedItem.Text != "All")
        //{
        //    BindGrid(ddl_Premises.SelectedValue, txtDate.Text);

        //}
        //else
        //{
        //    string s = "";
        //    for (int k = 0; k < ddl_Premises.Items.Count; k++)
        //    {
        //        s = s + ddl_Premises.Items[k].Value.ToString() + ",";
        //    }
        //    s = s.TrimEnd(',');
        lblPremises.Text = Session["CookieConnection"].ToString();
        BindGrid(lblPremises.Text, txtDate.Text);
        lbldate.Text = txtDate.Text;
            
    }
    int BuyerOrderQty = 0,Cutting_ordQty=0,Cutting_Today=0,Cutting_total=0,Emb_issueToday=0,Emb_issueTotal=0,Emb_recToday=0,Emb_recTotal=0,Cutting_issueToday=0,Cutting_issueTotal=0;

    public void BindGrid(string Premises,string date)
    {
        string str = string.Empty;
        SqlParameter[] param = new SqlParameter[2];
        param[0] = new SqlParameter("@premises", SqlDbType.VarChar);
        param[0].Value = Premises;
        param[1] = new SqlParameter("@Date", SqlDbType.VarChar);
        param[1].Value = date;
        DataTable dt = new DataTable();
        string style = string.Empty;
        string style1 = string.Empty;
        string style2 = string.Empty;
        string style3 = string.Empty;
        style = "font-weight:bold;font-size:12px;font-family:calibri;";
        style1 = "font-weight:bold;font-size:11px;font-family:calibri;";
        style2 = "font-size:10px;font-family:calibri;text-align:right;";
        style3 = "font-family:calibri;font-weight:bold;font-size:13px;text-align:right;";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_CuttingStatusReport", param).Tables[0];
        if (dt.Rows.Count>0)
        {
            str+= "<table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'> ";
         
       // str+=  "<tr>";
       // str+="<td rowspan='2' style='"+style+"' >Buyer Fabric Description</td>";
       //  str+="<td rowspan='2'>Style No Item</td>";
       //str+="<td rowspan='2'> Buyer Order Qty</td>";
       // str+="<td rowspan='2'>Cutting Order Qty</td>";
       //str+=  "<td colspan='2'>Cutting</td>";
       // str+="<td colspan='2'>Emp. Issue</td>";
       // str+="<td colspan='2'>Recd. From</td>";
       //   str+="<td colspan='2'>Cutting Issue</td>";

       //      str+= "<td colspan='5'>From Units</td>";
       //      str+="<td rowspan='3'>Stock</td>";
       //      str+= "<td rowspan='3'>Rem.</td>";     
       //      str+="</tr>";   
       //      str+=  "<tr>";
       // str+= "<td rowspan='2'>Today</td>";
       //  str+="<td rowspan='2'>Total</td>";
       //   str+="<td rowspan='2'>Today</td>";
       //  str+="<td rowspan='2'>Total</td>";
       // str+="<td rowspan='2'>Today</td>";
       // str+="<td rowspan='2'>Total</td>";
       // str+="<td rowspan='2'>Today</td>";
       //  str+= "<td rowspan='2'>Total</td>";

       //   str+="<td>A";
       //     str+="<table>";
       //        str+="<tr><td>Today</td><td>Total</td></tr>";
       //      str+="</table>";
       //   str +="</td>";
       // str +="<td  >B";
       //     str+="<table>";
       //        str+="<tr><td>Today</td><td>Total</td></tr>";
       //       str+="</table>";
       //   str+="</td>";
       //  str+="<td>C";
       //    str+="<table>";
       //   str+="<tr><td>Today</td><td>Total</td></tr>";
       //     str+="</table>";
       //     str+="</td>";
       //   str+="<td  >D";
       //      str+="<table>";
       //        str+="<tr><td>Today</td><td>Total</td></tr>";
       //      str+="</table>";
       //  str+="</td>";
       //   str+="<td>E";
       //      str+="<table>";
       //         str+="<tr><td>Today</td><td>Total</td></tr>";
       //    str+="</table>";
       //  str+="</td>";
       //  str += "</tr>"; //Header Section
            DataTable dt_uniqe = new DataTable();
            dt_uniqe = dt.DefaultView.ToTable(true, "compcode");
                    str+="<tr>";
                    str+="<td rowspan='3' style='"+style+" width:150px' >Buyer </br> Fabric Description</td>";
                    str += "<td rowspan='3' style='" + style + " width:80px'>Style No </br> Item</td>";
                    str += "<td rowspan='3' style='" + style + " width:50px;text-align:center'>Buyer </br>Order Qty</td>";
                    str += "<td rowspan='3' style='" + style + " width:50px;text-align:center'>Cutting </br> Order Qty</td>";
                    str += "<td colspan='2' style='" + style + " width:70px;text-align:center'>Cutting</td>";
                    str += "<td colspan='2' style='" + style + " width:70px;text-align:center'>Emb. Issue</td>";
                    str += "<td colspan='2' style='" + style + " width:70px;text-align:center'>Recd. From</td>";
                    str += "<td colspan='2' style='" + style + " width:70px;text-align:center'>Cutting Issue</td>";
                
                    str += "<td colspan='" + dt_uniqe.Rows.Count * 2 + "' style='" + style + " width:200px;text-align:center'>From Units</td>";
                    str += "<td rowspan='3' style='" + style + " width:40px;text-align:center'>Stock</td>";
                    str += "<td rowspan='3' style='" + style + " width:40px;text-align:center'>Rem.</td>";
              str+="</tr>";
              str+="<tr >";

              str += "<td rowspan='2' style='" + style1 + "text-align:center'>Today</td>";
              str += "<td rowspan='2' style='" + style1 + "text-align:center'>Total</td>";
              str += "<td rowspan='2' style='" + style1 + "text-align:center'>Today</td>";
              str += "<td rowspan='2' style='" + style1 + "text-align:center'>Total</td>";
              str += "<td rowspan='2' style='" + style1 + "text-align:center'>Today</td>";
              str += "<td rowspan='2' style='" + style1 + "text-align:center'>Total</td>";
              str += "<td rowspan='2' style='" + style1 + "text-align:center'>Today</td>";
              str += "<td rowspan='2' style='" + style1 + "text-align:center'>Total</td>";

                

                 for (int j = 0; j < dt_uniqe.Rows.Count; j++)
                 {
                     str += "<td colspan='2' style='" + style1 + "text-align:center;font-weight:normal'>" + dt_uniqe.Rows[j]["compcode"].ToString() + "</td>";
                 }
                   str+= "</tr>";
                   str+="<tr>";
             
                     for (int k = 0; k < dt_uniqe.Rows.Count;k++)
                     {

                         str += "<td style='" + style1 + "text-align:center'>Today</td>";
                         str += "<td style='" + style1 + "text-align:center'>Total</td>";
                     }
                str += "</tr>";


         for (int i = 0; i < dt.Rows.Count; i++ )
         {
             str += "<tr>";
             str += "<td  style='" + style2 + " width:150px; text-align:left;padding-left:6px'>" + dt.Rows[i]["Buyer"].ToString() + " </br> " + dt.Rows[i]["printname"].ToString() + "</td>";
             str += "<td  style='" + style2 + " width:80px;text-align:left;padding-left:6px'>" + dt.Rows[i]["style"].ToString() + " </br> " + dt.Rows[i]["itemname"].ToString() + "</td>";
             str += "<td  style='" + style2 + " width:50px;'>" + dt.Rows[i]["BuyerOrderQty"].ToString() + "</td>";
             str += "<td  style='" + style2 + " width:50px;'>" + dt.Rows[i]["cuttingOrderQty"].ToString() + "</td>";
             str += "<td  style='" + style2 + "'>" + dt.Rows[i]["cutt_today"].ToString() + "</td>";
             str += "<td style='" + style2 + "'>" + dt.Rows[i]["cutting_total"].ToString() + "</td>";
             str += "<td style='" + style2 + "'>" + dt.Rows[i]["Emb_ordToday"].ToString() + "</td>";
             str += "<td style='" + style2 + "'>" + dt.Rows[i]["Emb_ordTotal"].ToString() + "</td>";
             str += "<td style='" + style2 + "'>" + dt.Rows[i]["Emb_recToday"].ToString() + "</td>";
             str += "<td style='" + style2 + "'>" + dt.Rows[i]["Emb_recTotal"].ToString() + "</td>";
             str += "<td style='" + style2 + "'>" + dt.Rows[i]["Fabrication_ordToday"].ToString() + "</td>";
             str += "<td style='" + style2 + "'>" + dt.Rows[i]["Fabrication_ordTotal"].ToString() + "</td>";
             for (int k = 0; k < dt_uniqe.Rows.Count;k++ )
             {
                 if (dt.Rows[k]["Per_TodayQty"].ToString() !="")
                 {
                     str += "<td style='" + style2 + "'>" + dt.Rows[k]["Per_TodayQty"].ToString() + "</td>";
                 }
                 else if (dt.Rows[k]["Per_TodayQty"].ToString() == "")
                 {
                     str += "<td></td>";
                 }
                 if (dt.Rows[k]["Per_TotalQty"].ToString() != "")
                 {
                     str += "<td style='" + style2 + "'>" + dt.Rows[k]["Per_TotalQty"].ToString() + "</td>";
                 }
                 else if (dt.Rows[k]["Per_TotalQty"].ToString()=="")
                 {
                     str += "<td></td>";
                 }
                 
               //  str += "<td style='" + style2 + "'></td>";
             }
                 //for (int k = 0; k < dt_uniqe.Rows.Count; k++)
                 //{
                
                 
            // }
           //  str += "<td></td>";
             string stock = string.Empty;
             stock = dt.Rows[i]["Stock"].ToString();
             if (stock == "0")
                 stock = "";
             str += "<td style='" + style2 + "'>" + stock + "</td>";
             str += "<td>"+dt.Rows[i]["Rem"].ToString()+"</td>";
           //Total
             BuyerOrderQty += Convert.ToInt32(((dt.Rows[i]["BuyerOrderQty"].ToString()) == "") ? "0" : dt.Rows[i]["BuyerOrderQty"].ToString());
             Cutting_ordQty +=Convert.ToInt32(((dt.Rows[i]["cuttingOrderQty"].ToString()) == "") ? "0" : dt.Rows[i]["cuttingOrderQty"].ToString());
             Cutting_Today += Convert.ToInt32(((dt.Rows[i]["cutt_today"].ToString()) == "") ? "0" : dt.Rows[i]["cutt_today"].ToString());

             Cutting_total +=  Convert.ToInt32(((dt.Rows[i]["cutting_total"].ToString()) == "") ? "0" : dt.Rows[i]["cutting_total"].ToString());

             Emb_issueToday +=Convert.ToInt32(((dt.Rows[i]["Emb_ordToday"].ToString()) == "") ? "0" : dt.Rows[i]["Emb_ordToday"].ToString());

             Emb_issueTotal += Convert.ToInt32(((dt.Rows[i]["Emb_ordTotal"].ToString()) == "") ? "0" : dt.Rows[i]["Emb_ordTotal"].ToString());

             Emb_recToday +=  Convert.ToInt32(((dt.Rows[i]["Emb_recToday"].ToString()) == "") ? "0" : dt.Rows[i]["Emb_recToday"].ToString());

             Emb_recTotal +=  Convert.ToInt32(((dt.Rows[i]["Emb_recTotal"].ToString()) == "") ? "0" : dt.Rows[i]["Emb_recTotal"].ToString());

             Cutting_issueToday += Convert.ToInt32( ((dt.Rows[i]["Fabrication_ordToday"].ToString()) == "") ? "0" : dt.Rows[i]["Fabrication_ordToday"].ToString());

             Cutting_issueTotal += Convert.ToInt32(((dt.Rows[i]["Fabrication_ordTotal"].ToString()) == "") ? "0" : dt.Rows[i]["Fabrication_ordTotal"].ToString());

             str += "</tr>";
          
         }
         str += "<tr>";
         str += "<td style='" + style3 + "'>Grand Total</td><td></td><td></td> <td style='" + style3 + "'>" + Cutting_ordQty + "</td> <td style='" + style3 + "'>" + Cutting_Today + "</td> <td style='" + style3 + "'>" + Cutting_total + "</td> <td style='" + style3 + "'>" + Emb_issueToday + "</td> <td style='" + style3 + "'>" + Emb_issueTotal + "</td> <td style='" + style3 + "'>" + Emb_recToday + "</td> <td style='" + style3 + "'>" + Emb_recTotal + "</td> <td style='" + style3 + "'>" + Cutting_issueToday + "</td><td style='" + style3 + "'>" + Cutting_issueTotal + "</td> ";
         str += "</tr>";
           
        }
        else
        {
            str += "<tr style='background:#F1F9FE'><td colspan='15'>No Records Found.</td></tr>";
        }

        str += "</table>";
        Literal1.Text = str;
      
    }
    protected void btn_Show_Click(object sender, EventArgs e)
    {
      //  BindGrid(ddl_Premises.SelectedValue, txtDate.Text);
        MainBind();
        lbldate.Text = txtDate.Text;
    }
}