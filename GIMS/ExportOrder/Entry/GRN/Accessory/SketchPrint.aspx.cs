using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class ExportOrder_Entry_GRN_Accessory_SketchPrint : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    #region Bind ToolTip

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CSketch[] BindSketch(string Compcode, string FileIndex)
    {
        string str = "Sp_PrintAccessorySketch 'RCACCSTR','"+FileIndex+"'";
        List<CSketch> details = new List<CSketch>();
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CSketch CSketch = new CSketch();            
            CSketch.Accessory = dtrow["Accessory"].ToString();
            CSketch.Size = dtrow["Size"].ToString();           
            CSketch.Type = dtrow["Type"].ToString();
            CSketch.Colour = dtrow["Colour"].ToString();
            CSketch.FileIndex = dtrow["FileIndex"].ToString();
            details.Add(CSketch);
        }
        return details.ToArray();
    }

    public class CSketch
    {
        public string Accessory { get; set; }
        public string Size { get; set; }
        public string Type { get; set; }
        public string Colour { get; set; }
        public string FileIndex { get; set; }
    }
    #endregion
}