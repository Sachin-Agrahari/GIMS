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

public partial class Dashboard_MenuIist : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        ltrList.Text = BindMenu();
    }

   
    public string BindMenu()
    {

        DataTable dtPremises = new DataTable();
        StringBuilder MenuStr = new StringBuilder();
        string strget = String.Empty;
        strget = "Select * from ol_tblmainmenu_Dashboard where Parent_Id = 0 and Active = 1 Order by ParentSeq";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
     //   MenuStr.Append("  <ul class='menu'> ");
      //  MenuStr.Append(" <li class='sidebar-title'>Main Menu</li> ");
        // Main_MenuLevel++;
        int MenuLevel = Main_MenuLevel;
        foreach (DataRow dtrow in dt.Rows)
        {
            if (dtrow["URL"].ToString().ToString() == "")
            {
                MenuStr.Append("<div class='row' style='font-size: 10px;'  >");
                MenuStr.Append("<div class='col-md-12  col-sm-12'>");
                MenuStr.Append("    <h4>" + dtrow["Menu_Name"].ToString() + "</h4>");
                MenuStr.Append(" </div>");
                MenuStr.Append(BindSubMenu(dtrow["id"].ToString(), MenuLevel, dtrow["Addclass"].ToString()));
                MenuStr.Append(" </div>");
            }
            else
            {
                MenuStr.Append(" <div class='row'  >");
                MenuStr.Append("<div class='col-md-12  col-sm-12'>");
                MenuStr.Append("    <a href='" + dtrow["URL"].ToString().ToString() + "' ><i data-feather='home' width='20'></i> <span>" + dtrow["Menu_Name"].ToString() + "</span></a>");
                MenuStr.Append(" </div>");
                MenuStr.Append(" </div>");
            }
        }
      
        return MenuStr.ToString();
    }

    static int Main_MenuLevel = 0;

    public string BindSubMenu(string parent_id, int MenuLevel, string Addclass)
    {

        DataTable dtPremises = new DataTable();
        StringBuilder MenuStr = new StringBuilder();
        string strget = String.Empty;

        strget = " Select * from ol_tblmainmenu_Dashboard where (Parent_Id = " + parent_id + " or Show like '" + parent_id + ",%') and Active = 1 and URL is not null Order by ParentSeq ";
        DataTable dtSub = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
        if (dtSub.Rows.Count > 0)
        {            
            MenuLevel++;        
            foreach (DataRow dtrow in dtSub.Rows)
            {
                MenuStr.Append(" <div class='col-md-1  col-sm-12'> ");
                MenuStr.Append("       <div style='text-align: center;'> ");
                MenuStr.Append("           <img src='../images/business-report-icon-vector-10473600.jpg' style='height: 60px;' /> ");
                MenuStr.Append("       </div> ");
                MenuStr.Append("      <div style='text-align: center;'> ");
                MenuStr.Append("          <a href='" + dtrow["URL"].ToString() + "' target='iframe'>" + dtrow["View_MenuName"].ToString() + "</a> ");
                MenuStr.Append("      </div>");
                MenuStr.Append("  </div>");
            }           
        }

        return MenuStr.ToString();

    }

}