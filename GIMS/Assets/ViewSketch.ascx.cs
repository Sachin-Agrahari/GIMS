using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

public partial class Asset_ViewSketch : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        
    }

    public DataTable getData(int type, string premises, string HostName, string AssetCode, string Make, string ModelNo, string LicenseType, string BilledOs
        , string MachineType, string Billed_Sr_no, string BillVendor, int Scrap, string SearchAssetCode)
    {
        
        


        string strSelect = string.Empty;
        string str = string.Empty;
        string strPre = string.Empty;
        string SetPre = string.Empty;
        string SetDes = string.Empty;
        DataTable dt = new DataTable();
        //try
        //{
          //  var ty = Directory.GetFiles(Server.MapPath("~") + @"\assetimg", "*.*", SearchOption.AllDirectories).ToList();

        string img = "", path = @"E:\Assets\AssetImage";
    //    string img = "", path = Server.MapPath("~") + @"\AssetImage";

            foreach (string f in Directory.GetFiles(path))
            {
                //if (type == 5 && !f.Replace(@"E:\AssetImage", ",").Contains("-D"))
                //{
                //    img += (f.Replace(@"E:\AssetImage", ",")).Replace("-D", "");
                //}
                //if (type == 6)
                //{
                //    img += (f.Replace(@"E:\AssetImage", ",")).Replace("-D", "");
                //}
                //if (type == 7)
                //{
                img += (f.Replace(path, ","));
                //}
            }

            img = img.Replace("\\", "");

            str = " ViewAsset " + type + ",'" + img + "','" + premises + "','" + HostName + "','" + AssetCode + "','" + Make + "',";
            str += " '" + ModelNo + "','" + LicenseType + "','" + BilledOs + "','" + MachineType + "','" + Billed_Sr_no + "','" + BillVendor + "'," + Scrap + ",'" + SearchAssetCode + "'";


             dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
             CommandType.Text, str).Tables[0];
            

        //}
        //catch { }
        return dt;
      
    }

    public string  CreateString(int type, string premises, string HostName, string AssetCode, string Make, string ModelNo, string LicenseType, string BilledOs
        , string MachineType, string Billed_Sr_no, string BillVendor, int Scrap, string SearchAssetCode)
    {

        string strSelect = string.Empty;
        string str = string.Empty;
        string strPre = string.Empty;
        string SetPre = string.Empty;
        string SetDes = string.Empty;
        DataTable dt = new DataTable();
        //try
        //{
        //  var ty = Directory.GetFiles(Server.MapPath("~") + @"\assetimg", "*.*", SearchOption.AllDirectories).ToList();

        string img = "", path = @"E:\Assets\AssetImage";
        //    string img = "", path = Server.MapPath("~") + @"\AssetImage";

        foreach (string f in Directory.GetFiles(path))
        {
        
            img += (f.Replace(path, ","));
            //}
        }

        img = img.Replace("\\", "");

        str = " ViewAsset " + type + ",'" + img + "','" + premises + "','" + HostName + "','" + AssetCode + "','" + Make + "',";
        str += " '" + ModelNo + "','" + LicenseType + "','" + BilledOs + "','" + MachineType + "','" + Billed_Sr_no + "','" + BillVendor + "'," + Scrap + ",'" + SearchAssetCode + "'";


    


        //}
        //catch { }
        return str;

    }

    public void BindGrid(int type, string premises, string HostName, string AssetCode, string Make, string ModelNo, string LicenseType, string BilledOs, string MachineType, string Billed_Sr_no, string BillVendor, int Scrap, string SearchAssetCode)
    {

        dl_tvolunteer.DataSource = getData(type, premises, HostName, AssetCode, Make, ModelNo, LicenseType, BilledOs, MachineType, Billed_Sr_no, BillVendor, Scrap, SearchAssetCode);
        dl_tvolunteer.DataBind();
    }



    protected void dl_tvolunteer_ItemCommand(object source, DataListCommandEventArgs e)
    {
       if(e.CommandName == "KeyDetail")
       {
           Response.Redirect(e.CommandArgument.ToString());
       }
    }
    protected void dl_tvolunteer_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        HiddenField HLType = (HiddenField)e.Item.FindControl("HLType");
        DropDownList DDL_LicenseType = (DropDownList)e.Item.FindControl("DDL_LicenseType");
        DDL_LicenseType.SelectedValue = HLType.Value ;

        HiddenField HDBilled_OS = (HiddenField)e.Item.FindControl("HDBilled_OS");
        DropDownList ddl_Billed_OS = (DropDownList)e.Item.FindControl("ddl_Billed_OS");
        ddl_Billed_OS.SelectedValue = HDBilled_OS.Value;

        HiddenField HDBill_Vendor = (HiddenField)e.Item.FindControl("HDBill_Vendor");
        DropDownList ddl_Vendor = (DropDownList)e.Item.FindControl("ddl_Vendor");
        ddl_Vendor.SelectedValue = HDBill_Vendor.Value;
    }
}

