using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

public partial class CAD : System.Web.UI.Page
{
    #region Load Events
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

            BuyerOrderHeader1.BindHeader(Request.QueryString["KEY_NUMBER"].ToString());
            // string AA = Request.QueryString["StylerefId"].ToString();
            // string FT = Request.QueryString["fabric_type"].ToString();
            //  string CW = Request.QueryString["CutWidth"].ToString();
            //  string FID = Request.QueryString["FABRIC"].ToString();
            //  string ID = Request.QueryString["ID"].ToString();
            HID.Value = Request.QueryString["ID"].ToString();
            HKeyNumber.Value = Request.QueryString["KEY_NUMBER"].ToString();
            HStyle.Value = ((Label)(BuyerOrderHeader1.FindControl("LblStyle"))).Text;
            BindStyle(Request.QueryString["KEY_NUMBER"].ToString());
            BindFabric(Request.QueryString["KEY_NUMBER"].ToString(), Request.QueryString["ID"].ToString(), DDLMLining.SelectedValue);
            BindGrid(Request.QueryString["KEY_NUMBER"].ToString());

        }
    }
    #endregion

    #region BindGrid
    public void BindGrid(string KeyNumber)
    {

        string URL = ConfigurationManager.AppSettings["portno"].ToString();

        string str = "Select 'http://192.168.41.4:82/Cad/'+[FileName] path,[FileName],Cut_Type,Fab_Type,isnull(Key_Number,'') Key_Number from Final_Cutting_Avg where (Key_Number = '" + KeyNumber + "'   ) AND (isnull(MasterId,0)=" + int.Parse(HID.Value) + " OR isnull(MasterId,0) = 0 ) Group BY Key_Number,[FileName],Cut_Type,Fab_Type ORder BY Key_Number Desc";

        str = "Select '/Cad/'+[FileName] path,[FileName],Cut_Type,Fab_Type,isnull(Key_Number,'') Key_Number from Final_Cutting_Avg where (Key_Number = '" + KeyNumber + "'   ) AND (isnull(MasterId,0)=" + int.Parse(HID.Value) + " OR isnull(MasterId,0) = 0 ) Group BY Key_Number,[FileName],Cut_Type,Fab_Type ORder BY Key_Number Desc";

        //string str = "Select 'http://192.168.41.4:82/Cad/'+[FileName] path,[FileName],Cut_Type,Fab_Type,isnull(Key_Number,'') Key_Number from Final_Cutting_Avg where (Key_Number = '" + KeyNumber + "' Or Key_NUmber = '' OR FileName Like '" + HStyle.Value + "%'  ) AND (isnull(MasterId,0)=" + int.Parse(HID.Value) + " or isnull(MasterId,0)=0) Group BY Key_Number,[FileName],Cut_Type,Fab_Type ORder BY Key_Number Desc";


        str = "Select '/Cad/'+[FileName] path,[FileName],Cut_Type,Fab_Type,isnull(Key_Number,'') Key_Number from Final_Cutting_Avg where (Key_Number = '" + KeyNumber + "' OR FileName Like '" + HStyle.Value + "%' ) AND (isnull(MasterId,0)=" + int.Parse(HID.Value) + " OR isnull(MasterId,0) = 0 ) Group BY Key_Number,[FileName],Cut_Type,Fab_Type ORder BY Key_Number Desc";

        //str = "Select 'http://192.168.41.4:89/Cad/'+[FileName] path,[FileName],Cut_Type,Fab_Type,isnull(Key_Number,'') Key_Number,MasterId from Final_Cutting_Avg where ((FileName Like '" + HStyle.Value + "%' ) )  Group BY Key_Number,[FileName],Cut_Type,Fab_Type,MasterId ORder BY Key_Number Desc";

        //  string str = "Select 'http://192.168.41.4:82/Cad/'+[FileName] path,[FileName],Cut_Type,Fab_Type,isnull(Key_Number,'') Key_Number from Final_Cutting_Avg where  FileName Like '" + HStyle.Value + "%'  AND  (isnull(MasterId,0)=1 OR  isnull(MasterId,0)=0)  Group BY Key_Number,[FileName],Cut_Type,Fab_Type ORder BY Key_Number Desc";

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        GV_CADFile.DataSource = dt;
        ViewState["MainData"] = dt;
        GV_CADFile.DataBind();
        ViewState["Key_Number"] = KeyNumber;

    }
    #endregion

    #region Submit record
    protected void BtnSave_Click(object sender, EventArgs e)
    {
        if (ValidateData())
        {
            int updatedId = 0;
            updatedId = SaveRowWiseData();
            SubmitGridRecord(updatedId);
            BindGrid(ViewState["Key_Number"].ToString());
        }
    }


    public void SubmitGridRecord(int Ids)
    {
        try
        {
            int ret = 0;

            for (int i = 0; i < GV_CADFile.Items.Count; i++)
            {
                CheckBox Chk = (CheckBox)GV_CADFile.Items[i].FindControl("Chk");
                HiddenField HFilename = (HiddenField)GV_CADFile.Items[i].FindControl("HFilename");
                TextBox txtCut_Type = (TextBox)GV_CADFile.Items[i].FindControl("txtCut_Type");
                TextBox txtFab_Type = (TextBox)GV_CADFile.Items[i].FindControl("txtFab_Type");
                HiddenField HTableID = (HiddenField)GV_CADFile.Items[i].FindControl("HTableID");

                SqlParameter[] paramsToStore = new SqlParameter[5];

                paramsToStore[0] = new SqlParameter("@File_Name", SqlDbType.NVarChar);
                paramsToStore[0].Size = 4000;
                paramsToStore[0].Value = HFilename.Value;

                paramsToStore[1] = new SqlParameter("@Key_Number", SqlDbType.NVarChar);
                paramsToStore[1].Size = 2000;

                if (Chk.Checked == true)
                {
                    paramsToStore[1].Value = ViewState["Key_Number"].ToString();
                }
                else
                {
                    paramsToStore[1].Value = "";
                }


                paramsToStore[2] = new SqlParameter("@Fab_Type", SqlDbType.NVarChar);
                paramsToStore[2].Size = 4000;
                if (Chk.Checked == true)
                {
                    paramsToStore[2].Value = txtFab_Type.Text;
                }
                else
                {
                    paramsToStore[2].Value = "";
                }

                paramsToStore[3] = new SqlParameter("@Cut_Type", SqlDbType.NVarChar);
                paramsToStore[3].Size = 4000;
                if (Chk.Checked == true)
                {
                    paramsToStore[3].Value = txtCut_Type.Text;
                }
                else
                {
                    paramsToStore[3].Value = "";
                }

                paramsToStore[4] = new SqlParameter("@MasterID", SqlDbType.Int);
                paramsToStore[4].Value = Ids;


                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "OL_SP_UpdateKEy_Number", paramsToStore);

            }
            if (ret != 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Record Save successfully.');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert(Some error occur !.');", true);
            }
        }
        catch { }

    }
    #endregion



    #region ItemDataBound check Saved Data
    protected void GV_CADFile_ItemDataBound(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            CheckBox Chk = (CheckBox)e.Item.FindControl("Chk");
            HiddenField HKey_Number = (HiddenField)e.Item.FindControl("HKey_Number");
            if (HKey_Number.Value != "")
            {
                Chk.Checked = true;
            }
            else
            {
                Chk.Checked = false;
            }
        }
    }
    #endregion

    protected void GV_CADFile_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
    {
        try
        {
            //string str = "Select 'http://192.168.41.4:89/Cad/'+[FileName] path,[FileName],Cut_Type,Fab_Type,isnull(Key_Number,'') Key_Number,MasterId from Final_Cutting_Avg where ((FileName Like '" + HStyle.Value + "%' and  isnull(MasterId,0)=1) OR  isnull(MasterId,0)=0)  Group BY Key_Number,[FileName],Cut_Type,Fab_Type,MasterId ORder BY Key_Number Desc";

            string str = "Select 'http://192.168.41.4:82/Cad/'+[FileName] path,[FileName],Cut_Type,Fab_Type,isnull(Key_Number,'') Key_Number,MasterId from Final_Cutting_Avg where ((FileName Like '" + HStyle.Value + "%' and  isnull(Key_Number,'')<>'') or  isnull(Key_Number,'')='')  Group BY Key_Number,[FileName],Cut_Type,Fab_Type,MasterId ORder BY Key_Number Desc";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

            // GV_CADFile.DataSource = (DataTable)ViewState["MainData"];
            GV_CADFile.DataSource = dt;
        }
        catch { }
    }
    public int SaveRowWiseData()
    {
        string ret = string.Empty;
        try
        {

            SqlParameter[] SQlParam = new SqlParameter[16];

            SQlParam[0] = new SqlParameter("@KeyNumber", SqlDbType.VarChar);
            SQlParam[0].Value = Request.QueryString["KEY_NUMBER"].ToString();

            SQlParam[1] = new SqlParameter("@Style_Ref_ID", SqlDbType.Int);
            SQlParam[1].Value = 0;

            SQlParam[2] = new SqlParameter("@Cut_Width", SqlDbType.Float);
            SQlParam[2].Value = (TxtCutWidth.Text == "" ? "0" : TxtCutWidth.Text);

            SQlParam[3] = new SqlParameter("@Layer_Lengh", SqlDbType.Float);
            SQlParam[3].Value = (TxtLayerLength.Value.ToString() == "" ? "0" : TxtLayerLength.Value.ToString()); //.TextWithLiterals);

            SQlParam[4] = new SqlParameter("@Avg", SqlDbType.Float);
            SQlParam[4].Value = (TxtAvg.Value.ToString() == "" ? "0" : TxtAvg.Value.ToString());

            SQlParam[5] = new SqlParameter("@Wastage", SqlDbType.Float);
            SQlParam[5].Value = (TxtWastage.Value.ToString() == "" ? "0" : TxtWastage.Value.ToString());

            SQlParam[6] = new SqlParameter("@Total", SqlDbType.Float);
            SQlParam[6].Value = (TxtTotal.Text == "" ? "0" : TxtTotal.Text);

            SQlParam[7] = new SqlParameter("@Remarks", SqlDbType.VarChar);
            SQlParam[7].Value = TxtRemarks.Text;

            SQlParam[8] = new SqlParameter("@AttachFile", SqlDbType.VarChar);
            SQlParam[8].Value = "";

            SQlParam[9] = new SqlParameter("@UOM", SqlDbType.VarChar);
            SQlParam[9].Value = DDLUOM.SelectedItem.Text;

            SQlParam[10] = new SqlParameter("@FabricID", SqlDbType.Int);
            SQlParam[10].Value = DDLFabric.SelectedValue;

            SQlParam[11] = new SqlParameter("@TypeOFmarker", SqlDbType.VarChar);
            SQlParam[11].Value = DDLTypeMarker.SelectedItem.Text;

            SQlParam[12] = new SqlParameter("@FileURL", SqlDbType.VarChar);
            SQlParam[12].Value = HFileURL.Value;

            SQlParam[13] = new SqlParameter("@DDLMLining", SqlDbType.VarChar);
            SQlParam[13].Value = DDLMLining.SelectedValue;

            SQlParam[14] = new SqlParameter("@Shrinkage", SqlDbType.VarChar);
            SQlParam[14].Value = TxtShrinkage.Value;

            SQlParam[15] = new SqlParameter("@UserName", SqlDbType.VarChar);
            SQlParam[15].Value = Session["LoginName"].ToString();

            ret = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString()
                , CommandType.StoredProcedure, "SP_OL_InsertCADMarker", SQlParam).ToString();

        }
        catch { }
        return int.Parse(ret);
    }

    public void BindStyle(string key_number)
    {
        string str = string.Empty;
        //str = "Select id,Fabric from (Select 0 id,'-Select-' fabric Union Select id,fabric from Fabric where Id in (Select fabric from Style_fabric where Style_Ref_id in ( Select min(Style_Ref_Id) from Style_Ref_Key_Tag SRKT inner Join Export_ORder EO on EO.KEY_NUMBER = SRKT.Key_Number  and EO.P_CompCode = SRKT.CompCode where SRKT.Key_Number = '" + Request.QueryString["KEY_NUMBER"].ToString() + "' )) )P order by Case When id=0 then cast(id as varchar(20)) else  fabric end";
        str = "Select StyleID,STYLENO from VW_FR_SubStyle where Key_Number = '" + key_number + "' ";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        DDLStyle.DataSource = dt;
        DDLStyle.DataTextField = "STYLENO";
        DDLStyle.DataValueField = "StyleID";
        DDLStyle.DataBind();
        try
        {
            DDLStyle.SelectedIndex = 1;
        }
        catch { }
    }

    public void BindPrint()
    {
        string str = string.Empty;

        str = " Select id,Print from (Select '' id,'-Select-' Print Union  ";
        str += "    Select P.id,P.[Print] from Ol_Material_Requirement MR  ";
        str += "  Left join Style_fabric SF on SF.id = MR.Fab_Acc_ID ";
        str += " Left join Export_Order_Detail EOD on MR.Edp_Number = EOD.EDP_NUMBER ";
        str += " Left Join [PRINT] P on P.id = MR.Fabric ";
        str += " where MR.Key_Number = '" + HKeyNumber.Value + "' and EOD.STYLE=" + DDLStyle.SelectedValue + "  and fabric_type='" + DDLMLining.SelectedValue + "' and MR.Fabric  = " + DDLFabric.SelectedValue + " ";
        str += " Group by  P.id,P.Print ";
        str += "   )P order by Case When id=0 then cast(id as varchar(20)) else  Print end";

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        DDLPrint.DataSource = dt;
        DDLPrint.DataTextField = "Print";
        DDLPrint.DataValueField = "Id";
        DDLPrint.DataBind();
    }

    public void BindFabric(string key_number, string MarkerID, string Type)
    {
        string str = string.Empty;
        //str = "Select id,Fabric from (Select 0 id,'-Select-' fabric Union Select id,fabric from Fabric where Id in (Select fabric from Style_fabric where Style_Ref_id in ( Select min(Style_Ref_Id) from Style_Ref_Key_Tag SRKT inner Join Export_ORder EO on EO.KEY_NUMBER = SRKT.Key_Number  and EO.P_CompCode = SRKT.CompCode where SRKT.Key_Number = '" + Request.QueryString["KEY_NUMBER"].ToString() + "' )) )P order by Case When id=0 then cast(id as varchar(20)) else  fabric end";
        str = "Select id,Fabric from (Select 0 id,'-Select-' fabric Union Select id,fabric from Fabric where Id in (Select fabric from Style_fabric where Style_Ref_id in ( Select min(Style_Ref_Id) from Style_Ref_Key_Tag SRKT inner Join Export_ORder EO on EO.KEY_NUMBER = SRKT.Key_Number  and EO.P_CompCode = SRKT.CompCode where SRKT.Key_Number = '" + Request.QueryString["KEY_NUMBER"].ToString() + "' ) and fabric_type='" + Type + "') )P order by Case When id=0 then cast(id as varchar(20)) else  fabric end";

        str = " Select id,Fabric from (Select 0 id,'-Select-' fabric Union  ";
        str += "    Select F.id,F.FABRIC from Ol_Material_Requirement MR  ";
        str += "  Left join Style_fabric SF on SF.id = MR.Fab_Acc_ID ";
        str += " Left join Export_Order_Detail EOD on MR.Edp_Number = EOD.EDP_NUMBER ";
        str += " Left Join FABRIC F on F.id = MR.Fabric ";
        str += " where MR.Key_Number = '" + key_number + "' and EOD.STYLE=" + DDLStyle.SelectedValue + "  and fabric_type='" + Type + "' ";
        str += " Group by  F.id,F.FABRIC ";
        str += "   )P order by Case When id=0 then cast(id as varchar(20)) else  fabric end";

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        DDLFabric.DataSource = dt;
        DDLFabric.DataTextField = "Fabric";
        DDLFabric.DataValueField = "Id";
        DDLFabric.DataBind();
        try
        {
            //DDLFabric.SelectedIndex = 1;
        }
        catch { }

        if (MarkerID != "0")
        {
            str = "SP_OL_CADMarker '" + key_number + "'," + MarkerID;
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            if (dt.Rows.Count > 0)
            {
                DDLMLining.SelectedValue = dt.Rows[0]["Fabric_type"].ToString();
                DDLFabric.SelectedValue = dt.Rows[0]["FabricID"].ToString();
                DDLTypeMarker.SelectedValue = dt.Rows[0]["TypeOfmarker"].ToString();
                TxtCutWidth.Text = dt.Rows[0]["Cut_Width"].ToString();
                TxtLayerLength.Text = dt.Rows[0]["Layer_Lengh"].ToString();
                TxtAvg.Text = dt.Rows[0]["Avg"].ToString();
                DDLUOM.Text = dt.Rows[0]["UOM"].ToString();
                TxtWastage.Text = dt.Rows[0]["Wastage"].ToString();
                TxtTotal.Text = dt.Rows[0]["Total"].ToString();
                TxtRemarks.Text = dt.Rows[0]["Remarks"].ToString();

            }
        }

    }

    protected void DDLMLining_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindFabric(Request.QueryString["KEY_NUMBER"].ToString(), Request.QueryString["ID"].ToString(), DDLMLining.SelectedValue);
    }

    public Boolean ValidateData()
    {
        if (DDLFabric.SelectedValue == "0")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please select Fabric');", true);
            return false;
        }

        if (DDLTypeMarker.SelectedValue == "0")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please select Type of Marker');", true);
            return false;
        }

        if (TxtCutWidth.Text == "")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please enter cuttable width');", true);
            return false;
        }

        if (TxtLayerLength.Text == "")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please enter Layer Length');", true);
            return false;
        }

        if (TxtAvg.Text == "")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please enter Avg.');", true);
            return false;
        }


        if (DDLUOM.SelectedValue == "0")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Select UOM.');", true);
            return false;
        }
        //if (TxtWastage.Text == "")
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter wastage');", true);
        //    return false;
        //}

        if (TxtTotal.Text == "")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Total');", true);
            return false;
        }

        return true;
    }

    protected void BtnUpload_Click(object sender, EventArgs e)
    {
        //try
        //{
        string NewFileName = string.Empty;
        int ret = 0;
        FileUpload FileUpload1 = FileUploadControl;
        //   string physicalFolder = "\\\\192.168.41.19\\CadData\\";


        string virtualFolder = "~//CAD//";
        string physicalFolder = Server.MapPath(virtualFolder);



        string extension = Path.GetExtension(FileUpload1.PostedFile.FileName);
        NewFileName = HStyle.Value + "_" + (GV_CADFile.Items.Count + 1) + "-" + DateTime.Now.ToString("dd-MMM-yyyy");
        if (extension.Trim().ToUpper() != ".xlsx".Trim().ToUpper() && extension.Trim().ToUpper() != ".xls".Trim().ToUpper() && extension.Trim().ToUpper() != ".pdf".Trim().ToUpper() && extension.Trim().ToUpper() != ".jpeg".Trim().ToUpper() && extension.Trim().ToUpper() != ".jpg".Trim().ToUpper())
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Select pdf,xlsx,jpg,jpeg or xls Type Only)');", true);
            return;
        }
        FileUpload1.SaveAs(physicalFolder + NewFileName + extension);
        HFileURL.Value = NewFileName + extension;

        //***********************Saving Process ***********************************
        SqlParameter[] paramsToStore = new SqlParameter[9];

        paramsToStore[0] = new SqlParameter("@Key_Number", SqlDbType.NVarChar);
        paramsToStore[0].Value = ViewState["Key_Number"].ToString();

        paramsToStore[1] = new SqlParameter("@Cut_Type", SqlDbType.NVarChar);
        paramsToStore[1].Value = "";

        paramsToStore[2] = new SqlParameter("@Fab_Type", SqlDbType.NVarChar);
        paramsToStore[2].Value = "";

        paramsToStore[3] = new SqlParameter("@Row_Id", SqlDbType.Int);
        paramsToStore[3].Value = 1;

        paramsToStore[4] = new SqlParameter("@File_Name", SqlDbType.NVarChar);
        paramsToStore[4].Value = HFileURL.Value;

        paramsToStore[5] = new SqlParameter("@Column_1", SqlDbType.NVarChar);
        paramsToStore[5].Value = "";

        paramsToStore[6] = new SqlParameter("@Column_2", SqlDbType.NVarChar);
        paramsToStore[6].Value = "";

        paramsToStore[7] = new SqlParameter("@ch_ord_no", SqlDbType.NVarChar);
        paramsToStore[7].Value = "";

        paramsToStore[8] = new SqlParameter("@MasterID", SqlDbType.Int);
        paramsToStore[8].Value = 0;

        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_OL_InsertCAD_File", paramsToStore);

        if (ret != 0)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('File Uploaded successfully.');", true);
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Some error occur Please try later !');", true);
        }
        BindGrid(Request.QueryString["KEY_NUMBER"].ToString());
        //}
        //catch { }
    }

    protected void BtnaddFile_Click(object sender, EventArgs e)
    {
        ShowUploadFile.Show();

    }

    protected void DDLFabric_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindPrint();
    }
}