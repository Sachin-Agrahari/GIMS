using DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

public partial class TandAapproval_Gv_BOM : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (hd_PageLoadChk.Value == "No")
        {
            BIndGrid(Hkey_Number.Value);
        }
    }

    public void BIndGrid(string Key_Number)
    {
        DataTable dt = TimeNAction.GetBOMDtls(Key_Number);
        GV__BOM.DataSource = dt;
        GV__BOM.DataBind();
       // GV__BOM.Visible = false;

    }

    protected void GV__BOM_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {
        if ((Session["UID"] != null) && (Session["CookieConnection"] != null))
        {
            GV__BOM.DataSource = TimeNAction.GetBOMDtls(Hkey_Number.Value);
        }
        else
        {
            Response.Redirect("../Default.aspx");
        }
    }

    protected void GV__BOM_ItemDataBound(object sender, GridItemEventArgs e)
    {
        if (e.Item.ItemType == GridItemType.Item || e.Item.ItemType == GridItemType.AlternatingItem)
        {

            if (((HiddenField)e.Item.FindControl("HApprox")).Value == "1")
            {
                Label LblFOB = (Label)e.Item.FindControl("LblFOB");
                LblFOB.ForeColor = Color.Red;
            }

            Control Size = e.Item.FindControl("LkbQty");
            if (!Object.Equals(Size, null))
            {
                if (!Object.Equals(this.RadToolTipSize, null))
                {
                    //Add the button (target) id to the tooltip manager
                    string EDPNO = (e.Item.FindControl("HFEdp") as HiddenField).Value;

                    //this.RadToolTipSize.TargetControls.Add(target.ClientID, (e.Item as GridDataItem).GetDataKeyValue("PONUMBER").ToString(), true);
                    this.RadToolTipSize.TargetControls.Add(Size.ClientID, EDPNO.ToString(), true);
                }
            }

            Control SizeS = e.Item.FindControl("LkbShipped_Quantity");
            if (((LinkButton)SizeS).Text != "0")
            {
                if (!Object.Equals(SizeS, null))
                {

                    if (!Object.Equals(this.RadToolTipManager2, null))
                    {
                        //Add the button (target) id to the tooltip manager
                        string EDPNOS = (e.Item.FindControl("HFEdp") as HiddenField).Value;

                        //this.RadToolTipSize.TargetControls.Add(target.ClientID, (e.Item as GridDataItem).GetDataKeyValue("PONUMBER").ToString(), true);
                        this.RadToolTipManager2.TargetControls.Add(SizeS.ClientID, EDPNOS.ToString(), true);
                    }
                }
            }


        }
    }

    protected void OnAjaxSizeUpdate(object sender, ToolTipUpdateEventArgs args)
    {
        this.UpdateToolTipSize(args.Value, args.UpdatePanel);
    }

    private void UpdateToolTipSize(string p, UpdatePanel updatePanel)
    {
        Control ctrl = Page.LoadControl("../EDPSize.ascx");
        ctrl.ID = "EDPSize";
        updatePanel.ContentTemplateContainer.Controls.Add(ctrl);
        (ctrl.FindControl("LblEDPNo") as Label).Text = p;
    }

    protected void RadToolTipManager2_AjaxUpdate(object sender, ToolTipUpdateEventArgs e)
    {
        this.UpdateRadToolTipManager2(e.Value, e.UpdatePanel);
    }

    private void UpdateRadToolTipManager2(string EDPNo, UpdatePanel panel)
    {
        Control ctrl = Page.LoadControl("../EDPShippedSize.ascx");
        ctrl.ID = "UcEDPShippedSize";
        panel.ContentTemplateContainer.Controls.Add(ctrl);
        (ctrl.FindControl("LblEDPNo") as Label).Text = EDPNo;
    }
}