using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.ApplicationBlocks.Data;
using System.Data;
using System.Configuration;

public partial class TandAapproval_Controls_UploadNoOfLine : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
  
    }

    public void show(string compcode, string date)
    {
        HDDate.Value = date;
        HDCompCode.Value = compcode;

        string str = " Select isnull(NoofLine,'') from Production where poProcessType = 5 and Ch_Ord_Dt = '" + date + "' and CompCode='" + compcode + "' and NoofLine is not null group by NoofLine ";
        DataTable Dt=  SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if(Dt.Rows.Count > 0)
            TxtNofLine.Text = Dt.Rows[0][0].ToString();
    }

    void Update(string compcode,string date)
    {
        string str = " Update Production Set  NoOFline = "+ TxtNofLine.Text +" where CompCode = '"+ compcode  +"' and Ch_ord_dt = '"+ date +"'";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),CommandType.Text,str);
    }
    protected void BtnUpdate_Click(object sender, EventArgs e)
    {
        Update(HDCompCode.Value, HDDate.Value);
    }
}