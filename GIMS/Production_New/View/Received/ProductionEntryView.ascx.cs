using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
//using ServiceReference1;
using Microsoft.ApplicationBlocks.Data;
using Telerik.Web.UI;
using System.Data.SqlClient;
using System.Reflection;
using System.Data;

public partial class Production_Production_ProductionEntryView_ProductionEntryView : System.Web.UI.UserControl
{
    #region Globle
    int Permission = 1;
    #endregion
    #region Web Service
    GGWebService a = new GGWebService();
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            try
            {
                string str_Permission = "Select PARENT_NODE from TBL_USER_Permissions_New where LOGIN_NAME = '" + Session["LoginName"].ToString() + "' and PageText = 'Menu2'";
                string[] ret_str = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_Permission).ToString().Split(',');
            }
            catch
            {
            }
        }
    }
    #region Methods : Bind Detail
    public void BindGrid(string Dep_id,string Dep_Name)
    {
        RadComboBox ddlPremises = (RadComboBox)this.Parent.FindControl("ddlPremises");

        DropDownList ddl_EmbType = (DropDownList)this.Parent.FindControl("ddl_EmbType");
        
        string EmbType= "";
        if (Dep_id == "166" || Dep_id == "94" || Dep_id == "200")
            EmbType = ddl_EmbType.SelectedValue;

        TextBox txtDate = (TextBox)this.Parent.FindControl("txtDate");
      //  RadComboBox ddlDepart = (RadComboBox)this.Parent.FindControl("ddlDepart");
        Label lbl_IsDirectGarph = (Label)this.Parent.FindControl("lbl_IsDirectGarph");
        try
        {
           // string str_Permission = "";
           // string[] ret_str = null;
            string ret_hour = "";
            DataTable Dtt = new DataTable();
            try
            {
                if (lbl_IsDirectGarph.Text == "Yes")
                {
                    ret_hour = "8";
                }
                else
                {

                    string strt = "Select Show_Hour from Company where id=" + Session["CompanyID"].ToString() + "";
                    ret_hour = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strt).ToString();
                }
            }
            catch
            {
            }
            Permission = 1;
            if (ddlPremises.SelectedItem.Text != "All")
            {

                Dtt = GetHourGird_new(ddlPremises.SelectedItem.Text, txtDate.Text, Dep_id, ret_hour, Dep_Name, EmbType);
            }
            else
            {
                string s = "";
                for (int k = 0; k < ddlPremises.Items.Count; k++)
                {
                    s = s + ddlPremises.Items[k].Value.ToString() + ",";
                }
                s = s.TrimEnd(',');
                Dtt = GetHourGird_new(s, txtDate.Text, Dep_id, ret_hour, Dep_Name, EmbType);
            }
            //if no record
            if (Dtt.Rows.Count==0)
            {
                //Literal1.Text = "";
                string str_empty = string.Empty;
                str_empty += "<table width='550px' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 13px Arial, Helvetica, sans-serif; border-collapse: collapse;'> ";
                str_empty += "<tr><td style=' font-size:14px; font-weight:bold; font-family:Calibri'>Status</td></tr>";
                str_empty += "<tr style='background:#F1F9FE; text-align:left'><td>No Records Found.</td>";
                Literal1.Text = str_empty;
                return;
            }

            DataTable Dt = AddTotalRow(Dtt);
            AddGranTotalRow(Dt);
            if (ret_hour == "8")
            {
                try
                {
                    Dt.Columns.Remove("H9");
                    Dt.Columns.Remove("H10");
                    Dt.Columns.Remove("H11");
                    Dt.Columns.Remove("H12");
                }
                catch
                {
                }
            }
            var URL = ""; 
            DataTable dtpcode = new DataTable();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@ProcessCode", SqlDbType.VarChar);
            param[0].Value = Dep_id;
            dtpcode = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_getProcess", param).Tables[0];
            if (dtpcode.Rows.Count < 0)
                return;
            string processcode = string.Empty;
            processcode = dtpcode.Rows[0]["orderAdd"].ToString() + "," + dtpcode.Rows[0]["OrderSub"].ToString();
            //URL = "javascript:window.open('../../Entry/Received/ProducttionEntry_StyleWise/DefaultPopupStyle.aspx?Type=entry&Department=" + Dep_Name + "&Date=" + txtDate.Text + "&dep_id=" + Dep_id + "&Process_code=" + processcode + "&pr_ordercode=" + dtpcode.Rows[0]["Orderadd"].ToString() + "&pr_recieveall=" + dtpcode.Rows[0]["orderSub"].ToString() + "";

            URL = "javascript:window.open('../../../Production/Report/ProductionReport_LineHourWiseView/DefaultPopup.aspx?Type=entry&Department=" + Dep_Name + "&Date=" + txtDate.Text + "&DeptId=" + Dep_id + "";

            if (Dep_id == "166" || Dep_id == "94" || Dep_id == "200")
                URL += "&EmbType=" +  EmbType ;

            if (Dep_id == "5" || Dep_id == "13" || Dep_id == "94" || Dep_id == "200" || Dep_id == "196" || Dep_id == "166" || Dep_id == "222")
          {
              string str = "<table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'> ";
              str += "<tr><th class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;'  >  Permises </th> ";
              str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left' > LineNo </th> ";
              str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H1 </th> ";
              str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H2 </th> ";
              str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H3 </th> ";
              str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H4 </th> ";
              str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H5 </th> ";
              str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H6 </th> ";
              str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H7 </th> ";
              str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H8 </th> ";
              if (ret_hour != "8")
              {
                  str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H9 </th> ";
                  str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H10 </th> ";
                  str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H11 </th> ";
                  str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H12 </th> ";
              }
              str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > Total </th> </tr> ";

              string compcode = "";

              if (Dt.Rows.Count > 0)
              {
                  for (int i = 0; i < Dt.Rows.Count; i++)
                  {
                      if (Permission == 1)
                      {
                          #region Edit Permission
                          if (i != 0)//Grouping of Permises(Rowspan exculde first row)
                          {
                              if (Dt.Rows[i]["CompCode"].ToString() == compcode)//Grouping of Permises 
                              {
                                  if ((i % 2) == 0)//Chnaging Alternate Row Color
                                      str += "<tr style='background:#F1F9FE'> ";
                                  else
                                      str += "<tr>  ";
                              }
                              else
                              {
                                  compcode = Dt.Rows[i]["CompCode"].ToString();
                                  DataView dv = new DataView(Dt);//For getting Grouping row count
                                  dv.RowFilter = "CompCode='" + compcode + "'";
                                  string rowspan_count = "";
                                  if (compcode != "Total" && compcode.Trim() != "Grand Total")
                                  {
                                      rowspan_count = dv.Count.ToString();
                                      if ((i % 2) == 0)//Chnaging Alternate Row Color
                                          str += "<tr style='background:#F1F9FE'><td rowspan='" + rowspan_count + "' style='border:1px solid black; padding-left: 10px' >  " + Dt.Rows[i][0].ToString() + " </td> ";
                                      else
                                          str += "<tr><td rowspan='" + rowspan_count + "' style='border:1px solid black; padding-left: 10px' >  " + Dt.Rows[i][0].ToString() + " </td> ";
                                  }
                                  else
                                  {
                                      rowspan_count = "1";
                                      if (compcode.Trim() == "Total")
                                          str += "<tr style='background:#bfbbbb; border-bottom: solid 2px #000000'><td rowspan='" + rowspan_count + "' style='border:1px solid black; padding-left: 10px' >  " + Dt.Rows[i][0].ToString() + " </td> ";
                                      else
                                          str += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000' ><td rowspan='" + rowspan_count + "' style='border:1px solid black; padding-left: 10px' >  " + Dt.Rows[i][0].ToString() + " </td> ";
                                  }
                              }
                          }
                          else//Grouping of Permises(First Rowspan)
                          {
                              compcode = Dt.Rows[i]["CompCode"].ToString();
                              DataView dv = new DataView(Dt);//For getting Grouping row count
                              dv.RowFilter = "CompCode='" + compcode + "'";
                              string rowspan_count = "";

                              rowspan_count = dv.Count.ToString();
                              if ((i % 2) == 0)//Chnaging Alternate Row Color
                                  str += "<tr style='background:#F1F9FE'><td rowspan='" + rowspan_count + "' style='border:1px solid black; padding-left: 10px' >  " + Dt.Rows[i][0].ToString() + " </td> ";
                              else
                                  str += "<tr><td rowspan='" + rowspan_count + "' style='border:1px solid black; padding-left: 10px' >  " + Dt.Rows[i][0].ToString() + " </td> ";
                          }
                          //Loop on columns for seting values
                          for (int c = 1; c < Dt.Columns.Count; c++)
                          {
                              if (c != Dt.Columns.Count - 1)// For Last column design
                              {
                                  if (c == 1)// For line No left align
                                  {
                                      if (Dt.Rows[i][0].ToString().Trim() != "Total" && Dt.Rows[i][0].ToString().Trim() != "Grand Total")//Set Total Row Design
                                      {
                                          //str += " <td style='border:1px solid black; text-decoration: underline; padding-right: 5px;' align='left' > <a herf=\"#\" onClick=\"" + URL + "&LineNO=" + Dt.Rows[i][1].ToString() + "&Hour=" + (c - 1).ToString() + "&Premises=" + Dt.Rows[i][0].ToString() + "','mywindow','width=800,height=500,scrollbars=1')\">" + Dt.Rows[i][c].ToString() + "</a></td>";
                                          str += " <td style='border:1px solid black;  padding-right: 5px;' align='left' > " + Dt.Rows[i][c].ToString() + "</td>";
                                      }
                                      else
                                          str += " <td style='border:1px solid black;  padding-right: 5px;font-weight:Bold' align='left' > " + Dt.Rows[i][c].ToString() + " </td>";
                                  }
                                  else
                                  {
                                      if (Dt.Rows[i][0].ToString().Trim() != "Total" && Dt.Rows[i][0].ToString().Trim() != "Grand Total") //Set Total Row Design
                                          str += " <td style='border:1px solid black; text-decoration: underline; padding-right: 5px;' align='right' > <a herf=\"#\" onClick=\"" + URL + "&LineNO=" + Dt.Rows[i][1].ToString() + "&Hour=" + (c - 1).ToString() + "&Premises=" + Dt.Rows[i][0].ToString() + "','mywindow','width=930,height=500,left=250,top=150,scrollbars=1')\">" + Dt.Rows[i][c].ToString() + "</a></td>";
                                      else
                                          str += " <td style='border:1px solid black;   padding-right: 5px;font-weight:Bold' align='right' > " + Dt.Rows[i][c].ToString() + " </td>";
                                  }
                              }
                              else
                              {
                                  if (c == 1)// For line No left align
                                      str += " <td style='border:1px solid black; padding-right: 5px;text-align:right;font-weight:Bold' align='left' > " + Dt.Rows[i][c].ToString() + "</td>";
                                  else if (Dt.Rows[i][0].ToString().Trim() != "Total" && Dt.Rows[i][0].ToString().Trim() != "Grand Total")
                                      str += " <td style='border:1px solid black;text-decoration: underline;  padding-right: 5px;text-align:right;font-weight:Bold' align='right' > <a herf=\"#\" onClick=\"" + URL + "&LineNO=0&Hour=" + (c - 1).ToString() + "&Premises=" + Dt.Rows[i][0].ToString() + "','mywindow','width=930,height=500,left=250,top=150,scrollbars=1')\">" + Dt.Rows[i][c].ToString() + "</a></td>";
                                  else
                                      str += " <td style='border:1px solid black;  padding-right: 5px;text-align:right;font-weight:Bold' align='right' > " + Dt.Rows[i][c].ToString() + "</td>";

                              }
                          }
                          str += " </tr>";
                          #endregion
                      }
                      else
                      {
                          #region View Permission
                          if (i != 0)//Grouping of Permises(Rowspan exculde first row)
                          {
                              if (Dt.Rows[i]["CompCode"].ToString() == compcode)//Grouping of Permises 
                              {
                                  if ((i % 2) == 0)//Chnaging Alternate Row Color
                                      str += "<tr style='background:#F1F9FE'> ";
                                  else
                                      str += "<tr> ";
                              }
                              else
                              {
                                  compcode = Dt.Rows[i]["CompCode"].ToString();
                                  DataView dv = new DataView(Dt);//For getting Grouping row count
                                  dv.RowFilter = "CompCode='" + compcode + "'";
                                  string rowspan_count = "";
                                  if (compcode.Trim() != "Total" && compcode.Trim() != "Grand Total")
                                  {
                                      rowspan_count = dv.Count.ToString();
                                      if ((i % 2) == 0)//Chnaging Alternate Row Color
                                          str += "<tr style='background:#F1F9FE'><td rowspan='" + rowspan_count + "' style='border:1px solid black; padding-left: 10px' >  " + Dt.Rows[i][0].ToString() + " </td> ";
                                      else
                                          str += "<tr><td rowspan='" + rowspan_count + "' style='border:1px solid black; padding-left: 10px' >  " + Dt.Rows[i][0].ToString() + " </td> ";
                                  }
                                  else
                                  {
                                      rowspan_count = "1";
                                      if (compcode.Trim() == "Total")
                                          str += "<tr style='background:#bfbbbb;border-bottom: solid 2px #000000''><td rowspan='" + rowspan_count + "' style='border:1px solid black; padding-left: 10px' >  " + Dt.Rows[i][0].ToString() + " </td> ";
                                      else
                                          str += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000' ><td rowspan='" + rowspan_count + "' style='border:1px solid black; padding-left: 10px' >  " + Dt.Rows[i][0].ToString() + " </td> ";
                                  }
                              }
                          }
                          else
                          {
                              compcode = Dt.Rows[i]["CompCode"].ToString();
                              DataView dv = new DataView(Dt);//For getting Grouping row count
                              dv.RowFilter = "CompCode='" + compcode + "'";
                              string rowspan_count = "";

                              rowspan_count = dv.Count.ToString();
                              if ((i % 2) == 0)//Chnaging Alternate Row Color
                                  str += "<tr style='background:#F1F9FE'><td rowspan='" + rowspan_count + "' style='border:1px solid black; padding-left: 10px' >  " + Dt.Rows[i][0].ToString() + " </td> ";
                              else
                                  str += "<tr><td rowspan='" + rowspan_count + "' style='border:1px solid black; padding-left: 10px' >  " + Dt.Rows[i][0].ToString() + " </td> ";
                          }
                          for (int c = 1; c < Dt.Columns.Count; c++)
                          {
                              if (c != Dt.Columns.Count - 1)// For Last column design
                              {
                                  if (Dt.Rows[i][c].ToString() != "0")
                                  {
                                      if (c == 1)// For line No left align
                                      {
                                          if (Dt.Rows[i][0].ToString().Trim() != "Total" && Dt.Rows[i][0].ToString().Trim() != "Grand Total")//Set Total Row Design
                                          {
                                              //str += " <td  style='border:1px solid black; text-decoration: underline; padding-right: 5px' align='left' > <a herf=\"#\" onClick=\"" + URL + "&LineNO=" + Dt.Rows[i][1].ToString() + "&Hour=" + (c - 1).ToString() + "&Premises=" + Dt.Rows[i][0].ToString() + "','mywindow','width=800,height=500,scrollbars=1')\">" + Dt.Rows[i][c].ToString() + "</a></td>";
                                              str += " <td  style='border:1px solid black; text-decoration: underline; padding-right: 5px' align='left' > " + Dt.Rows[i][c].ToString() + "</td>";
                                          }
                                          else
                                              str += " <td  style='border:1px solid black;  padding-right: 5px;font-weight:Bold' align='left' > " + Dt.Rows[i][c].ToString() + "</td>";
                                      }
                                      else
                                      {
                                          if (Dt.Rows[i][0].ToString().Trim() != "Total" && Dt.Rows[i][0].ToString().Trim() != "Grand Total")//Set Total Row Design
                                              str += " <td  style='border:1px solid black; text-decoration: underline; padding-right: 5px' align='right' > <a herf=\"#\" onClick=\"" + URL + "&LineNO=" + Dt.Rows[i][1].ToString() + "&Hour=" + (c - 1).ToString() + "&Premises=" + Dt.Rows[i][0].ToString() + "','mywindow','width=930,height=500,left=250,top=150,scrollbars=1')\">" + Dt.Rows[i][c].ToString() + "</a></td>";
                                          else
                                              str += " <td  style='border:1px solid black;  padding-right: 5px;font-weight:Bold' align='right' > " + Dt.Rows[i][c].ToString() + " </td>";
                                      }
                                  }
                                  else// For Last column design
                                  {
                                      str += " <td  style='border:1px solid black; text-decoration: underline; padding-right: 5px' align='right' >  </td>";
                                  }
                              }
                              else
                              {
                                  if (Dt.Rows[i][c].ToString() != "0")
                                  {
                                      if (Dt.Rows[i][0].ToString().Trim() != "Total" && Dt.Rows[i][0].ToString().Trim() != "Grand Total")
                                          str += " <td   style='border:1px solid black;text-decoration: underline; padding-right: 5px;text-align:right;font-weight:Bold' align='right' > <a herf=\"#\" onClick=\"" + URL + "&LineNO=0&Hour=" + (c - 1).ToString() + "&Premises=" + Dt.Rows[i][0].ToString() + "','mywindow','width=930,height=500,left=250,top=150,scrollbars=1')\">" + Dt.Rows[i][c].ToString() + "</a></td>";
                                      else
                                          str += " <td   style='border:1px solid black; padding-right: 5px;text-align:right;font-weight:Bold' align='right' > " + Dt.Rows[i][c].ToString() + "</td>";
                                  }
                                  else
                                      str += " <td    style='border:1px solid black; padding-right: 5px;text-align:right;font-weight:Bold' align='right' >  </td>";
                              }
                          }
                          str += " </tr>";
                          #endregion
                      }
                  }
              }
              else
              {
                  str += "<tr style='background:#F1F9FE'><td colspan='15'>No Records Found.</td>";
              }
              str += " </tr></table>";
              Literal1.Text = str;
          }

              //for other ProcessType--Cutting receiving,---

            else
          {

              string str = "<table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'> ";
              str += "<tr><th class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;'  >  Permises </th> ";
             // str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left' > LineNo </th> ";
              str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H1 </th> ";
              str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H2 </th> ";
              str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H3 </th> ";
              str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H4 </th> ";
              str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H5 </th> ";
              str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H6 </th> ";
              str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H7 </th> ";
              str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H8 </th> ";
              if (ret_hour != "8")
              {
                  str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H9 </th> ";
                  str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H10 </th> ";
                  str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H11 </th> ";
                  str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H12 </th> ";
              }
              str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > Total </th> </tr> ";

              string compcode = "";

              if (Dt.Rows.Count > 0)
              {
               
                
                 for(int i=0; i<Dt.Rows.Count;i++)
                 {


                     if (Dt.Rows[i]["CompCode"].ToString() == "Grand Total")
                     {
                         str += "<tr>";
                         str += "<td style='border:1px solid black;background-color:#bfbbbb; border-bottom: solid 2px #000000; padding-right: 5px;' align='left' >" + Dt.Rows[i]["CompCode"].ToString() + " </td>";
                         str += "<td style='border:1px solid black;background-color:#bfbbbb; border-bottom: solid 2px #000000; padding-right: 5px;' align='right' ><a href=" + URL + "></a>" + Dt.Rows[i]["H1"].ToString() + " </td>";
                         str += "<td style='border:1px solid black;background-color:#bfbbbb; border-bottom: solid 2px #000000;  padding-right: 5px;' align='right' >" + Dt.Rows[i]["H2"].ToString() + " </td>";
                         str += "<td style='border:1px solid black;background-color:#bfbbbb; border-bottom: solid 2px #000000;  padding-right: 5px;' align='right' >" + Dt.Rows[i]["H3"].ToString() + " </td>";
                         str += "<td style='border:1px solid black;background-color:#bfbbbb; border-bottom: solid 2px #000000;  padding-right: 5px;' align='right' >" + Dt.Rows[i]["H4"].ToString() + " </td>";
                         str += "<td style='border:1px solid black;background-color:#bfbbbb; border-bottom: solid 2px #000000;  padding-right: 5px;' align='right' >" + Dt.Rows[i]["H5"].ToString() + " </td>";
                         str += "<td style='border:1px solid black;background-color:#bfbbbb; border-bottom: solid 2px #000000;  padding-right: 5px;' align='right' >" + Dt.Rows[i]["H6"].ToString() + " </td>";
                         str += "<td style='border:1px solid black;background-color:#bfbbbb; border-bottom: solid 2px #000000;  padding-right: 5px;' align='right' >" + Dt.Rows[i]["H7"].ToString() + " </td>";
                         str += "<td style='border:1px solid black;background-color:#bfbbbb; border-bottom: solid 2px #000000;  padding-right: 5px;' align='right' >" + Dt.Rows[i]["H8"].ToString() + " </td>";
                         str += "<td style='border:1px solid black;background-color:#bfbbbb; border-bottom: solid 2px #000000; padding-right: 5px;' align='right' >" + Dt.Rows[i]["ToTal"].ToString() + " </td>";
                         str += "</tr>";
                        
                     }
                     else
                     {

                     str += "<tr>";
                     str += "<td style='border:1px solid black; padding-right: 5px;' align='left' >" + Dt.Rows[i]["CompCode"].ToString() + " </td>";
                     str += "<td style='border:1px solid black; text-decoration: underline; padding-right: 5px;' align='right' ><a herf=\"#\" onClick=\"" + URL + "&LineNO=" + Dt.Rows[i]["H1"].ToString() + "&Hour=1&Premises=" + Dt.Rows[i]["CompCode"].ToString() + "','mywindow','width=930,height=500,left=250,top=150,scrollbars=1')\">" + Dt.Rows[i]["H1"].ToString() + "</a> </td>";
                     str += "<td style='border:1px solid black; text-decoration: underline; padding-right: 5px;' align='right' ><a herf=\"#\" onClick=\"" + URL + "&LineNO=" + Dt.Rows[i]["H2"].ToString() + "&Hour=2&Premises=" + Dt.Rows[i]["CompCode"].ToString() + "','mywindow','width=930,height=500,left=250,top=150,scrollbars=1')\">" + Dt.Rows[i]["H2"].ToString() + "</a> </td>";
                     str += "<td style='border:1px solid black; text-decoration: underline; padding-right: 5px;' align='right' ><a herf=\"#\" onClick=\"" + URL + "&LineNO=" + Dt.Rows[i]["H3"].ToString() + "&Hour=3&Premises=" + Dt.Rows[i]["CompCode"].ToString() + "','mywindow','width=930,height=500,left=250,top=150,scrollbars=1')\">" + Dt.Rows[i]["H3"].ToString() + "</a> </td>";
                     str += "<td style='border:1px solid black; text-decoration: underline; padding-right: 5px;' align='right' ><a herf=\"#\" onClick=\"" + URL + "&LineNO=" + Dt.Rows[i]["H4"].ToString() + "&Hour=4&Premises=" + Dt.Rows[i]["CompCode"].ToString() + "','mywindow','width=930,height=500,left=250,top=150,scrollbars=1')\">" + Dt.Rows[i]["H4"].ToString() + "</a> </td>";
                     str += "<td style='border:1px solid black; text-decoration: underline; padding-right: 5px;' align='right' ><a herf=\"#\" onClick=\"" + URL + "&LineNO=" + Dt.Rows[i]["H5"].ToString() + "&Hour=5&Premises=" + Dt.Rows[i]["CompCode"].ToString() + "','mywindow','width=930,height=500,left=250,top=150,scrollbars=1')\">" + Dt.Rows[i]["H5"].ToString() + "</a> </td>";
                     str += "<td style='border:1px solid black; text-decoration: underline; padding-right: 5px;' align='right' ><a herf=\"#\" onClick=\"" + URL + "&LineNO=" + Dt.Rows[i]["H6"].ToString() + "&Hour=6&Premises=" + Dt.Rows[i]["CompCode"].ToString() + "','mywindow','width=930,height=500,left=250,top=150,scrollbars=1')\">" + Dt.Rows[i]["H6"].ToString() + "</a> </td>";
                     str += "<td style='border:1px solid black; text-decoration: underline; padding-right: 5px;' align='right' ><a herf=\"#\" onClick=\"" + URL + "&LineNO=" + Dt.Rows[i]["H7"].ToString() + "&Hour=7&Premises=" + Dt.Rows[i]["CompCode"].ToString() + "','mywindow','width=930,height=500,left=250,top=150,scrollbars=1')\">" + Dt.Rows[i]["H7"].ToString() + "</a> </td>";
                     str += "<td style='border:1px solid black; text-decoration: underline; padding-right: 5px;' align='right' ><a herf=\"#\" onClick=\"" + URL + "&LineNO=" + Dt.Rows[i]["H8"].ToString() + "&Hour=8&Premises=" + Dt.Rows[i]["CompCode"].ToString() + "','mywindow','width=930,height=500,left=250,top=150,scrollbars=1')\">" + Dt.Rows[i]["H8"].ToString() + "</a></td>";
                     str += "<td style='border:1px solid black; padding-right: 5px;text-decoration:underline' align='right' ><a herf=\"#\" onClick=\"" + URL + "&LineNO=" + Dt.Rows[i]["Total"].ToString() + "&Hour=9&Premises=" + Dt.Rows[i]["CompCode"].ToString() + "','mywindow','width=930,height=500,left=250,top=150,scrollbars=1')\">" + Dt.Rows[i]["Total"].ToString() + "</a> </td>";  
                     str += "</tr>";
                     }
                 }
                 
                   
              }
           
              str += " </tr></table>";
              Literal1.Text = str;



          } //Close Section

        }
        catch
        {
        }
    }
    #endregion
    #region Methods : Add Total Row
    public void AddLastRow(DataTable dt)
    {
        if (dt.Rows.Count > 1)
        {


            DataRow dr_Total = dt.NewRow();

            #region Set Initial Value To Cells
            try
            {
                dr_Total["Compcode"] = "Total";
            }
            catch
            {
            }
            try
            { dr_Total["H1"] = "0"; }
            catch
            {
            }
            try
            { dr_Total["H2"] = "0"; }
            catch
            {
            }
            try
            { dr_Total["H3"] = "0"; }
            catch
            {
            }
            try
            { dr_Total["H4"] = "0"; }
            catch
            {
            }
            try
            { dr_Total["H5"] = "0"; }
            catch
            {
            }
            try
            { dr_Total["H6"] = "0"; }
            catch
            {
            }
            try
            { dr_Total["H7"] = "0"; }
            catch
            {
            }
            try
            { dr_Total["H8"] = "0"; }
            catch
            {
            }
            try
            { dr_Total["H9"] = "0"; }
            catch
            {
            }
            try
            { dr_Total["H10"] = "0"; }
            catch
            {
            }
            try
            { dr_Total["H11"] = "0"; }
            catch
            {
            }
            try
            { dr_Total["H12"] = "0"; }
            catch
            {
            }
            try
            { dr_Total["Total"] = "0"; }
            catch
            {
            }

            #endregion
            dt.Rows.InsertAt(dr_Total, dt.Rows.Count);

            int Count = dt.Rows.Count;
            for (int i = 0; i < Count - 1; i++)
            {
                #region set Total Manpoer row values
                try
                {
                    dt.Rows[Count - 1]["H1"] = (Convert.ToInt32(dt.Rows[Count - 1]["H1"]) + Convert.ToInt32(dt.Rows[i]["H1"])).ToString();
                }
                catch
                {
                } try
                {
                    dt.Rows[Count - 1]["H2"] = (Convert.ToInt32(dt.Rows[Count - 1]["H2"]) + Convert.ToInt32(dt.Rows[i]["H2"])).ToString();
                }
                catch
                {
                } try
                {
                    dt.Rows[Count - 1]["H3"] = (Convert.ToInt32(dt.Rows[Count - 1]["H3"]) + Convert.ToInt32(dt.Rows[i]["H3"])).ToString();
                }
                catch
                {
                } try
                {
                    dt.Rows[Count - 1]["H4"] = (Convert.ToInt32(dt.Rows[Count - 1]["H4"]) + Convert.ToInt32(dt.Rows[i]["H4"])).ToString();
                }
                catch
                {
                } try
                {
                    dt.Rows[Count - 1]["H5"] = (Convert.ToInt32(dt.Rows[Count - 1]["H5"]) + Convert.ToInt32(dt.Rows[i]["H5"])).ToString();
                }
                catch
                {
                } try
                {
                    dt.Rows[Count - 1]["H6"] = (Convert.ToInt32(dt.Rows[Count - 1]["H6"]) + Convert.ToInt32(dt.Rows[i]["H6"])).ToString();
                }
                catch
                {
                } try
                {
                    dt.Rows[Count - 1]["H7"] = (Convert.ToInt32(dt.Rows[Count - 1]["H7"]) + Convert.ToInt32(dt.Rows[i]["H7"])).ToString();
                }
                catch
                {
                } try
                {
                    dt.Rows[Count - 1]["H8"] = (Convert.ToInt32(dt.Rows[Count - 1]["H8"]) + Convert.ToInt32(dt.Rows[i]["H8"])).ToString();
                }
                catch
                {
                } try
                {
                    dt.Rows[Count - 1]["H9"] = (Convert.ToInt32(dt.Rows[Count - 1]["H9"]) + Convert.ToInt32(dt.Rows[i]["H9"])).ToString();
                }
                catch
                {
                } try
                {
                    dt.Rows[Count - 1]["H10"] = (Convert.ToInt32(dt.Rows[Count - 1]["H10"]) + Convert.ToInt32(dt.Rows[i]["H10"])).ToString();
                }
                catch
                {
                } try
                {
                    dt.Rows[Count - 1]["H11"] = (Convert.ToInt32(dt.Rows[Count - 1]["H11"]) + Convert.ToInt32(dt.Rows[i]["H11"])).ToString();
                }
                catch
                {
                } try
                {
                    dt.Rows[Count - 1]["H12"] = (Convert.ToInt32(dt.Rows[Count - 1]["H12"]) + Convert.ToInt32(dt.Rows[i]["H12"])).ToString();
                }
                catch
                { }
                try
                {
                    dt.Rows[Count - 1]["Total"] = (Convert.ToInt32(dt.Rows[Count - 1]["Total"]) + Convert.ToInt32(dt.Rows[i]["Total"])).ToString();
                }
                catch
                { }
                #endregion
            }
        }
    }
    #endregion
    #region Methods : Add Grand Total Row
    public void AddGranTotalRow(DataTable dt)
    {
        DataRow dr_Total = dt.NewRow();

        #region Set Initial Value To Cells
        try
        {
            dr_Total["Compcode"] = "Grand Total";
        }
        catch
        {
        }
        try
        { dr_Total["H1"] = "0"; }
        catch
        {
        }
        try
        { dr_Total["H2"] = "0"; }
        catch
        {
        }
        try
        { dr_Total["H3"] = "0"; }
        catch
        {
        }
        try
        { dr_Total["H4"] = "0"; }
        catch
        {
        }
        try
        { dr_Total["H5"] = "0"; }
        catch
        {
        }
        try
        { dr_Total["H6"] = "0"; }
        catch
        {
        }
        try
        { dr_Total["H7"] = "0"; }
        catch
        {
        }
        try
        { dr_Total["H8"] = "0"; }
        catch
        {
        }
        try
        { dr_Total["H9"] = "0"; }
        catch
        {
        }
        try
        { dr_Total["H10"] = "0"; }
        catch
        {
        }
        try
        { dr_Total["H11"] = "0"; }
        catch
        {
        }
        try
        { dr_Total["H12"] = "0"; }
        catch
        {
        }
        try
        { dr_Total["Total"] = "0"; }
        catch
        {
        }

        #endregion
        dt.Rows.InsertAt(dr_Total, dt.Rows.Count);

        int Count = dt.Rows.Count;
        for (int i = 0; i < Count - 1; i++)
        {
            if (dt.Rows[i]["CompCode"].ToString().Trim() == "Total")
            {
                #region set Total Manpoer row values
                try
                {
                    dt.Rows[Count - 1]["H1"] = (Convert.ToInt32(dt.Rows[Count - 1]["H1"]) + Convert.ToInt32(dt.Rows[i]["H1"])).ToString();
                }
                catch
                {
                } try
                {
                    dt.Rows[Count - 1]["H2"] = (Convert.ToInt32(dt.Rows[Count - 1]["H2"]) + Convert.ToInt32(dt.Rows[i]["H2"])).ToString();
                }
                catch
                {
                } try
                {
                    dt.Rows[Count - 1]["H3"] = (Convert.ToInt32(dt.Rows[Count - 1]["H3"]) + Convert.ToInt32(dt.Rows[i]["H3"])).ToString();
                }
                catch
                {
                } try
                {
                    dt.Rows[Count - 1]["H4"] = (Convert.ToInt32(dt.Rows[Count - 1]["H4"]) + Convert.ToInt32(dt.Rows[i]["H4"])).ToString();
                }
                catch
                {
                } try
                {
                    dt.Rows[Count - 1]["H5"] = (Convert.ToInt32(dt.Rows[Count - 1]["H5"]) + Convert.ToInt32(dt.Rows[i]["H5"])).ToString();
                }
                catch
                {
                } try
                {
                    dt.Rows[Count - 1]["H6"] = (Convert.ToInt32(dt.Rows[Count - 1]["H6"]) + Convert.ToInt32(dt.Rows[i]["H6"])).ToString();
                }
                catch
                {
                } try
                {
                    dt.Rows[Count - 1]["H7"] = (Convert.ToInt32(dt.Rows[Count - 1]["H7"]) + Convert.ToInt32(dt.Rows[i]["H7"])).ToString();
                }
                catch
                {
                } try
                {
                    dt.Rows[Count - 1]["H8"] = (Convert.ToInt32(dt.Rows[Count - 1]["H8"]) + Convert.ToInt32(dt.Rows[i]["H8"])).ToString();
                }
                catch
                {
                } try
                {
                    dt.Rows[Count - 1]["H9"] = (Convert.ToInt32(dt.Rows[Count - 1]["H9"]) + Convert.ToInt32(dt.Rows[i]["H9"])).ToString();
                }
                catch
                {
                } try
                {
                    dt.Rows[Count - 1]["H10"] = (Convert.ToInt32(dt.Rows[Count - 1]["H10"]) + Convert.ToInt32(dt.Rows[i]["H10"])).ToString();
                }
                catch
                {
                } try
                {
                    dt.Rows[Count - 1]["H11"] = (Convert.ToInt32(dt.Rows[Count - 1]["H11"]) + Convert.ToInt32(dt.Rows[i]["H11"])).ToString();
                }
                catch
                {
                } try
                {
                    dt.Rows[Count - 1]["H12"] = (Convert.ToInt32(dt.Rows[Count - 1]["H12"]) + Convert.ToInt32(dt.Rows[i]["H12"])).ToString();
                }
                catch
                { }
                try
                {
                    dt.Rows[Count - 1]["Total"] = (Convert.ToInt32(dt.Rows[Count - 1]["Total"]) + Convert.ToInt32(dt.Rows[i]["Total"])).ToString();
                }
                catch
                { }

                #endregion
            }
        }
    }
    #endregion
    #region Methods : Filter Datatable Premises Wise
    public DataTable AddTotalRow(DataTable dt)
    {
        DataTable dt_merged = new DataTable();
        try
        {
            DataTable dt_uniqe = new DataTable();
            dt_uniqe = dt.DefaultView.ToTable(true, "Compcode");

            for (int j = 0; j < dt_uniqe.Rows.Count; j++)
            {

                DataView dv = new DataView(dt);
                dv.RowFilter = "CompCode='" + dt_uniqe.Rows[j]["Compcode"].ToString() + "'";
                DataTable dt_filtered = dv.ToTable();
                AddLastRow(dt_filtered);
                dt_merged.Merge(dt_filtered);

            }
        }
        catch
        {
        }
        return dt_merged;
    }
    #endregion
    #region  BindGrid
    public DataTable GetHourGird_new(string CompCode, string Date, string Depart, string Mode, string dept_name, string EmbType)
    {
        DataTable dtRecipie = null;
        string str = "sp_SelectHourDateWiseProd_new '" + CompCode + "','" + Date + "'," + Depart + "," + Mode + " ,'" + dept_name + "' ,'" + EmbType + "' ";
        dtRecipie = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return dtRecipie;
    }
    #endregion
}