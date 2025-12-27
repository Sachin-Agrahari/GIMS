using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using Microsoft.ApplicationBlocks.Data;
using Telerik.Web.UI;
using System.IO;

public partial class ExportOrder_Entry_CAD_CAD_Marker : System.Web.UI.Page
{
    #region Load Event
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

            // HKey_Number.Value = "15-7090"; 
            HKey_Number.Value = Request.QueryString["Key_Number"].ToString();
            BindGrid();


        }

    }
    #endregion

    #region Bind Grid Method
    public void BindGrid()
    {
        try
        {
            DataTable dt = new DataTable();
            string str = "SP_OL_CADMarker '" + HKey_Number.Value + "'";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            ViewState["OldData"] = dt;
            RdGridCADMarker.DataSource = dt;
            RdGridCADMarker.DataBind();
            //  if(dt.Rows.Count == 0)
            // {
            //string url = "CAD.aspx?Key_Number=" + HKey_Number.Value + "&ID=0";
            //string s = "window.open('" + url + "', 'POPopup2', 'width=940,height=600,left=220,top=150,resizable=no,dialog=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1,fullscreen=yes');";
            //ScriptManager.RegisterStartupScript(this, GetType(), "script", s, true);
            // }

        }
        catch { }
    }
    #endregion

    #region ButtonSave
    protected void Btnsave_Click(object sender, EventArgs e)
    {
        SaveData();
        //SubmitXMLDataDirect();

    }
    public void SaveData()
    {
        try
        {
            int ret = 0;
            for (int i = 0; i < RdGridCADMarker.Items.Count; i++)
            {
                CheckBox ChkSelect = (CheckBox)RdGridCADMarker.Items[i].FindControl("ChkSelect");
                Label LblLinning = (Label)RdGridCADMarker.Items[i].FindControl("LblLinning");
                Label LblFabric = (Label)RdGridCADMarker.Items[i].FindControl("LblFabric");
                DropDownList DDLTypeMarker = (DropDownList)RdGridCADMarker.Items[i].FindControl("DDLTypeMarker");
                TextBox TxtCutWidth = (TextBox)RdGridCADMarker.Items[i].FindControl("TxtCutWidth");
                TextBox TxtLayerLength = (TextBox)RdGridCADMarker.Items[i].FindControl("TxtLayerLength");
                TextBox TxtAvg = (TextBox)RdGridCADMarker.Items[i].FindControl("TxtAvg");
                TextBox TxtWastage = (TextBox)RdGridCADMarker.Items[i].FindControl("TxtWastage");
                TextBox TxtTotal = (TextBox)RdGridCADMarker.Items[i].FindControl("TxtTotal");
                TextBox TxtRemarks = (TextBox)RdGridCADMarker.Items[i].FindControl("TxtRemarks");
                HiddenField HStylerefId = (HiddenField)RdGridCADMarker.Items[i].FindControl("HStylerefId");
                FileUpload FileUpload1 = (FileUpload)RdGridCADMarker.Items[i].FindControl("FileUpload1");
                if (ChkSelect.Checked)
                {
                    SqlParameter[] SQlParam = new SqlParameter[9];

                    SQlParam[0] = new SqlParameter("@KeyNumber", SqlDbType.VarChar);
                    SQlParam[0].Value = HKey_Number.Value;

                    SQlParam[1] = new SqlParameter("@Style_Ref_ID", SqlDbType.Int);
                    SQlParam[1].Value = HStylerefId.Value;


                    SQlParam[2] = new SqlParameter("@Cut_Width", SqlDbType.Float);
                    SQlParam[2].Value = TxtCutWidth.Text;

                    SQlParam[3] = new SqlParameter("@Layer_Lengh", SqlDbType.Float);
                    SQlParam[3].Value = TxtLayerLength.Text;

                    SQlParam[4] = new SqlParameter("@Avg", SqlDbType.Float);
                    SQlParam[4].Value = TxtAvg.Text;

                    SQlParam[5] = new SqlParameter("@Wastage", SqlDbType.Float);
                    SQlParam[5].Value = TxtWastage.Text;


                    SQlParam[6] = new SqlParameter("@Total", SqlDbType.VarChar);
                    SQlParam[6].Value = TxtTotal.Text;

                    SQlParam[7] = new SqlParameter("@Remarks", SqlDbType.VarChar);
                    SQlParam[7].Value = TxtRemarks.Text;

                    SQlParam[8] = new SqlParameter("@AttachFile", SqlDbType.VarChar);
                    SQlParam[8].Value = FileUpload1.FileName;


                    ret = int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_OL_InsertCADMarker", SQlParam).ToString());

                }
            }

            if (ret != 0)
            {

                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Record Save Successfully');", true);
                return;
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Some Error Occur Please try later !');", true);
            }
        }
        catch { }
    }
    #endregion
    #region Itemcreated Event
    protected void RdGridCADMarker_ItemCreated(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        try
        {
            //if (e.Item is GridDataItem)
            //{
            //    GridDataItem GridItems = (GridDataItem)e.Item;

            //    DropDownList DDLTypeMarker = (DropDownList)GridItems.FindControl("DDLTypeMarker");
            //    TextBox TxtCutWidth = (TextBox)GridItems.FindControl("TxtCutWidth");
            //    TextBox TxtLayerLength = (TextBox)GridItems.FindControl("TxtLayerLength");
            //    TextBox TxtAvg = (TextBox)GridItems.FindControl("TxtAvg");
            //    TextBox TxtWastage = (TextBox)GridItems.FindControl("TxtWastage");
            //    TextBox TxtTotal = (TextBox)GridItems.FindControl("TxtTotal");
            //    TextBox TxtRemarks = (TextBox)GridItems.FindControl("TxtRemarks");
            //    DropDownList DDLUOM = (DropDownList)GridItems.FindControl("DDLUOM");

            //    DDLTypeMarker.Attributes.Add("onchange", "CheckCheckBox('" + GridItems.ItemIndex + "')");
            //    TxtCutWidth.Attributes.Add("onchange", "CheckCheckBox('" + GridItems.ItemIndex + "')");
            //    TxtLayerLength.Attributes.Add("onchange", "CheckCheckBox('" + GridItems.ItemIndex + "')");
            //    TxtAvg.Attributes.Add("onchange", "CheckCheckBox('" + GridItems.ItemIndex + "')");
            //    TxtWastage.Attributes.Add("onchange", "CheckCheckBox('" + GridItems.ItemIndex + "')");
            //    TxtTotal.Attributes.Add("onchange", "CheckCheckBox('" + GridItems.ItemIndex + "')");
            //    TxtRemarks.Attributes.Add("onchange", "CheckCheckBox('" + GridItems.ItemIndex + "')");
            //    TxtTotal.Attributes.Add("Onkeyup", "CalTotal('" + GridItems.ItemIndex + "')");
            //    TxtWastage.Attributes.Add("Onkeyup", "CalTotal('" + GridItems.ItemIndex + "')");
            //    TxtAvg.Attributes.Add("Onkeyup", "CalTotal('" + GridItems.ItemIndex + "')");
            //    DDLUOM.Attributes.Add("onchange", "CalTotal('" + GridItems.ItemIndex + "')");
            //}
        }
        catch { }
    }
    #endregion
    public string convertDatatabletoXML(DataTable dt)
    {
        MemoryStream str = new MemoryStream();
        dt.TableName = "XMLData";
        dt.WriteXml(str, true);
        str.Seek(0, SeekOrigin.Begin);
        StreamReader sr = new StreamReader(str);
        return sr.ReadToEnd();
    }

    protected void LnkSave_Click(object sender, EventArgs e)
    {
        try
        {
            //  int MainID = 0;
            //   LinkButton LnkSave = (LinkButton)sender;
            //  HiddenField HID = (HiddenField)LnkSave.FindControl("HID");
            //  MainID = SaveRowWiseData(sender);
            //  if (MainID != -10)
            //  {
            HiddenField HID = (HiddenField)(((LinkButton)sender).Parent.FindControl("HID"));
            string url = "CAD.aspx?Key_Number=" + HKey_Number.Value + "&ID=" + HID.Value;
            url = "/CadMarker/Create?key_number=" + HKey_Number.Value + "&id=" + HID.Value;
            string s = "window.open('" + url + "', 'POPopup2', 'width=1200,height=600,left=100,top=100,resizable=no,dialog=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1,fullscreen=yes');";
            ScriptManager.RegisterStartupScript(this, GetType(), "script", s, true);
            //  }

            //else if (MainID == -10)
            //{
            //    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please fill Data before save');", true);
            //}
        }
        catch { }
    }

    public int SaveRowWiseData(object sender)
    {
        string ret = string.Empty;
        try
        {

            LinkButton ChkSelect = (LinkButton)sender;
            Label LblLinning = (Label)ChkSelect.Parent.FindControl("LblLinning");
            Label LblFabric = (Label)ChkSelect.Parent.FindControl("LblFabric");
            DropDownList DDLTypeMarker = (DropDownList)ChkSelect.Parent.FindControl("DDLTypeMarker");
            TextBox TxtCutWidth = (TextBox)ChkSelect.Parent.FindControl("TxtCutWidth");
            TextBox TxtLayerLength = (TextBox)ChkSelect.Parent.FindControl("TxtLayerLength");
            TextBox TxtAvg = (TextBox)ChkSelect.Parent.FindControl("TxtAvg");
            TextBox TxtWastage = (TextBox)ChkSelect.Parent.FindControl("TxtWastage");
            TextBox TxtTotal = (TextBox)ChkSelect.Parent.FindControl("TxtTotal");
            TextBox TxtRemarks = (TextBox)ChkSelect.Parent.FindControl("TxtRemarks");
            HiddenField HStylerefId = (HiddenField)ChkSelect.Parent.FindControl("HStylerefId");
            DropDownList DDLUOM = (DropDownList)ChkSelect.Parent.FindControl("DDLUOM");
            HiddenField HFabricId = (HiddenField)ChkSelect.Parent.FindControl("HFabricId");
            if (DDLTypeMarker.SelectedValue == "0" || TxtCutWidth.Text == "" || TxtLayerLength.Text == "" || TxtAvg.Text == "" || TxtWastage.Text == "" || TxtTotal.Text == "")
            {
                return -10;
            }

            SqlParameter[] SQlParam = new SqlParameter[12];
            SQlParam[0] = new SqlParameter("@KeyNumber", SqlDbType.VarChar);
            SQlParam[0].Value = HKey_Number.Value;
            SQlParam[1] = new SqlParameter("@Style_Ref_ID", SqlDbType.Int);
            SQlParam[1].Value = HStylerefId.Value;
            SQlParam[2] = new SqlParameter("@Cut_Width", SqlDbType.Float);
            SQlParam[2].Value = (TxtCutWidth.Text == "" ? "0" : TxtCutWidth.Text);
            SQlParam[3] = new SqlParameter("@Layer_Lengh", SqlDbType.Float);
            SQlParam[3].Value = (TxtLayerLength.Text == "" ? "0" : TxtLayerLength.Text);
            SQlParam[4] = new SqlParameter("@Avg", SqlDbType.Float);
            SQlParam[4].Value = (TxtAvg.Text == "" ? "0" : TxtAvg.Text);
            SQlParam[5] = new SqlParameter("@Wastage", SqlDbType.Float);
            SQlParam[5].Value = (TxtWastage.Text == "" ? "0" : TxtWastage.Text);
            SQlParam[6] = new SqlParameter("@Total", SqlDbType.Float);
            SQlParam[6].Value = (TxtTotal.Text == "" ? "0" : TxtTotal.Text);
            SQlParam[7] = new SqlParameter("@Remarks", SqlDbType.VarChar);
            SQlParam[7].Value = TxtRemarks.Text;
            SQlParam[8] = new SqlParameter("@AttachFile", SqlDbType.VarChar);
            SQlParam[8].Value = "";
            SQlParam[9] = new SqlParameter("@UOM", SqlDbType.VarChar);
            SQlParam[9].Value = DDLUOM.SelectedItem.Text;
            SQlParam[10] = new SqlParameter("@FabricID", SqlDbType.Int);
            SQlParam[10].Value = HFabricId.Value;
            SQlParam[11] = new SqlParameter("@TypeOFmarker", SqlDbType.VarChar);
            SQlParam[11].Value = DDLTypeMarker.SelectedItem.Text;
            ret = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_OL_InsertCADMarker", SQlParam).ToString();
            BindGrid();
            AddnewRowWithdata((DataTable)ViewState["OldData"], LblLinning.Text, LblFabric.Text);

        }
        catch { }
        return int.Parse(ret);
    }

    public void AddnewRowWithdata(DataTable dt, string Lining, string Fabric)
    {
        DataTable dtt = new DataTable();

        dtt = dt;

        DataView DV = new DataView(dt);
        DV.RowFilter = "fabric_type = '" + Lining + "' and FABRIC='" + Fabric + "' ";

        dtt = DV.ToTable();
        int RowNo = dt.Rows.Count;

        dt.Rows.Add();
        dt.Rows[RowNo]["Srno"] = dtt.Rows[0]["Srno"];
        dt.Rows[RowNo]["FABRICID"] = dtt.Rows[0]["FABRICID"];
        dt.Rows[RowNo]["Style_Ref_id"] = dtt.Rows[0]["Style_Ref_id"];

        dt.Rows[RowNo]["KEY_NUMBER"] = dtt.Rows[0]["KEY_NUMBER"];
        dt.Rows[RowNo]["fabric_type"] = dtt.Rows[0]["fabric_type"];
        dt.Rows[RowNo]["FABRIC"] = dtt.Rows[0]["FABRIC"];
        dtt.AcceptChanges();
        ViewState["OldData"] = dt;
        RdGridCADMarker.DataSource = dt;
        RdGridCADMarker.Rebind();
    }

    protected void RdGridCADMarker_ItemDataBound(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            //HiddenField HtypeOFmarker = (HiddenField)e.Item.FindControl("HtypeOFmarker");
            //HiddenField HUOM = (HiddenField)e.Item.FindControl("HUOM");
            //DropDownList DDLTypeMarker = (DropDownList)e.Item.FindControl("DDLTypeMarker");
            //DropDownList DDLUOM = (DropDownList)e.Item.FindControl("DDLUOM");

            //DDLTypeMarker.SelectedIndex = DDLTypeMarker.Items.IndexOf(DDLTypeMarker.Items.FindByText(HtypeOFmarker.Value));
            //DDLUOM.SelectedIndex = DDLUOM.Items.IndexOf(DDLUOM.Items.FindByText(HUOM.Value));
        }
    }
    protected void ImgAdd_Click(object sender, ImageClickEventArgs e)
    {

        string url = "CAD.aspx?Key_Number=" + HKey_Number.Value + "&ID=0";
        url = "/CadMarker/Create?key_number=" + HKey_Number.Value + "&id=0";
        string s = "window.open('" + url + "', 'POPopup2', 'width=1200,height=600,left=220,top=150,resizable=no,dialog=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1,fullscreen=yes');";

        ScriptManager.RegisterStartupScript(this, GetType(), "script", s, true);
    }
}