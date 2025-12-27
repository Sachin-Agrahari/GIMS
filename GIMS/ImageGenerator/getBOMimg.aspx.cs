 using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using EntityClass;
using DataAccess;
using System.Data;

public partial class ImageGenerator_getBOMimg : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["id"] != null)
            {
                DataTable dtImg = TimeNAction.GetImgForBOM(Request.QueryString["id"].ToString ());
                if (dtImg.Rows.Count > 0)
                {
                    try { 
                    byte[] img = (byte[])dtImg.Rows[0]["spec_sheet"];
                    string s = System.Text.Encoding.ASCII.GetString(img);
                    Response.ContentType = "image/gif";
                    Response.BinaryWrite(img);
                        }
                    catch { }
                }
            }
        }
    }
}
