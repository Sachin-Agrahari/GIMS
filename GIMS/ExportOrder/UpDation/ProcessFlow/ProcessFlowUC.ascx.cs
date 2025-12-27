using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using System.Data;
using System.Data.SqlClient;
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;

public partial class ExportOrder_UpDation_ProcessFlow_ProcessFlowUC : System.Web.UI.UserControl
{
    public DataTable dt = new DataTable();
    public DataTable dtnew = new DataTable();
    #region Load Event
    int BuyerID = 0;
    public static int StyleID = 0;
    public static string Strarr = "";
    public static int Item_Index = 0;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            ViewState["ProcessFloWdt"] = "";
            ViewState["lastAddedRow"] = "1";
            BuyerID = int.Parse(Request.QueryString["Buyer"].ToString());
            StyleID = int.Parse(Request.QueryString["Style"].ToString());

            LblBuyer.Text = GetBuyerName(BuyerID);
            LblStyle.Text = Request.QueryString["StyleNo"].ToString();
            txtJobber.Text = "0";
            BindGrid(StyleID);
            //  First_Row();

            BindJobber();
            FillDefaultProcess();
        }
    }
    #endregion
    #region Bind Process DropDown On ItemDatabound
    protected void GVProcessFlow_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        //string str;
        //if (e.Item is GridDataItem)
        //{
        //    HiddenField HProcessID = (HiddenField)e.Item.FindControl("HProcessID");
        //    DropDownList DDLProcess = (DropDownList)e.Item.FindControl("DDLProcess");

        //    //if (Strarr != "")
        //    //{
        //    //    str = "Select code id, JOB process From JobCode Where ProcessFlow = 'Y' and code not in (select item from dbo.split('" + Strarr + "',','))  Order by 1";
        //    //}
        //    //else
        //    //{
        //    //    str = "Select code id, JOB process From JobCode Where ProcessFlow = 'Y'  Order by 1";
        //    //}
        //    str = "Select code id, JOB process From JobCode Where ProcessFlow = 'Y'  Order by 1";
        //        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
        //                    CommandType.Text, str).Tables[0];
        //    DDLProcess.DataSource = dt;
        //    DDLProcess.DataValueField = "id";
        //    DDLProcess.DataTextField = "process";
        //    DDLProcess.DataBind();
        //   DDLProcess.SelectedValue = HProcessID.Value;
        //}
        string str = string.Empty;
        if (e.Item is GridDataItem)
        {
            //ViewState["lastRow"] = "1";
            int row_index = e.Item.ItemIndex;
            HiddenField HProcessID = (HiddenField)e.Item.FindControl("HProcessID");
            DropDownList DDLProcess = (DropDownList)e.Item.FindControl("DDLProcess");
            int res = ((String.IsNullOrEmpty(ViewState["lastAddedRow"].ToString())) ? 1 : int.Parse(ViewState["lastAddedRow"].ToString()));
            if (res != row_index)
            {
                str = "Select code id, JOB process From JobCode Where ProcessFlow = 'Y'  Order by 1";
            }
            else
            {
                str = "Select code id, JOB process From JobCode Where ProcessFlow = 'Y' and code not in (select item from dbo.split('" + Strarr + "',','))  Order by 1";
            }
            //else
            //{
            //    str = "Select code id, JOB process From JobCode Where ProcessFlow = 'Y' and code not in (select item from dbo.split('" + Strarr + "',','))  Order by 1";
            //}
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            CommandType.Text, str).Tables[0];
            DDLProcess.DataSource = dt;
            DDLProcess.DataValueField = "id";
            DDLProcess.DataTextField = "process";
            DDLProcess.DataBind();
            //  DDLProcess.SelectedValue = HProcessID.Value;


        }
    }
    #endregion
    #region FirstRow At first time Binding
    public void First_Row()
    {
        try
        {
            if (ddl_jobber.Items.Count == 1)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Record Not Found To Add More.');", true);
                return;
            }

            else
            {

                DataTable dt = new DataTable();
                DataRow dr = null;
                if (ViewState["ProcessFloWdt"].ToString() != "")
                {
                    dt = (DataTable)ViewState["ProcessFloWdt"];
                }
                else
                {

                    dt.Columns.Add(new DataColumn("Process", typeof(string)));
                    dt.Columns.Add(new DataColumn("ProcessID", typeof(int)));
                    dt.Columns.Add(new DataColumn("TargetCost", typeof(float)));
                    dt.Columns.Add(new DataColumn("StyleId", typeof(int)));
                    dt.Columns.Add(new DataColumn("RowNumber", typeof(int)));
                    dt.Columns.Add(new DataColumn("Srno", typeof(int)));
                }

                dr = dt.NewRow();
                dr["RowNumber"] = ((dt.Rows.Count == 0) ? 0 : dt.Rows.Count);
                dr["Process"] = ddl_jobber.SelectedItem.Text;
                dr["ProcessID"] = ddl_jobber.SelectedValue;
                dr["TargetCost"] = (txtJobber.Text == "" ? "0" : txtJobber.Text);
                dr["StyleId"] = StyleID;
                dr["Srno"] = 0;
                dt.Rows.Add(dr);
                GVProcessFlow.DataSource = dt;
                GVProcessFlow.DataBind();
                ViewState["ProcessFloWdt"] = dt;
                ddl_jobber.Items.RemoveAt(ddl_jobber.SelectedIndex);
            }
        }
        catch { }
    }
    #endregion
    #region Add New RoW On itemCommand
    protected void GVProcessFlow_ItemCommand(object source, GridCommandEventArgs e)
    {
        try
        {
            if (e.Item is GridDataItem)
            {
                btnDel.Visible = true;
                Label lblrowNumber = (Label)e.Item.FindControl("lblrowNumber");
                Item_Index = int.Parse(lblrowNumber.Text);
                int index = Convert.ToInt32(e.CommandArgument);

                if (e.CommandName == "Up")
                {
                    if (index == 0)
                    {
                        Label1.Text = "You Can't move record Up";
                        Label1.Visible = true;
                        return;
                    }
                    dt = (DataTable)ViewState["ProcessFloWdt"];
                    //  int SrIndex = Convert.ToInt32(dt.Rows[index]["Srno"].ToString());
                    string processName = string.Empty;
                    processName = dt.Rows[index]["Process"].ToString();
                    if (processName != "Cutting Order" && processName != "Fabrication Order" && processName != "Finishing Order" && processName != "Packing Order" && index > 1)
                    {
                        int value = Convert.ToInt32(dt.Rows[index]["RowNumber"].ToString());
                        dt.Rows[index]["RowNumber"] = Convert.ToInt32(index) - 1;
                        dt.Rows[index - 1]["RowNumber"] = value;// Convert.ToInt32(index);
                        dt.DefaultView.Sort = "RowNumber";
                        dt.AcceptChanges();
                        dtnew = dt.Copy();
                        GVProcessFlow.DataSource = dt;
                        GVProcessFlow.DataBind();
                        dt.AcceptChanges();
                        for (int i = 0; i <= GVProcessFlow.Items.Count - 1; i++)
                        {
                            Label Txt_TargetCost = (Label)GVProcessFlow.Items[i].FindControl("lblTargetCost");
                            HiddenField DDLProcess = (HiddenField)GVProcessFlow.Items[i].FindControl("HProcessID");
                            Label RowNumber = (Label)GVProcessFlow.Items[i].FindControl("lblrowNumber");
                            Label lblProcess = (Label)GVProcessFlow.Items[i].FindControl("lblProcess");
                            dtnew.Rows[i]["ProcessId"] = DDLProcess.Value;
                            dtnew.Rows[i]["TargetCost"] = Txt_TargetCost.Text;
                            dtnew.Rows[i]["Process"] = lblProcess.Text;
                            dtnew.Rows[i]["StyleID"] = int.Parse(Request.QueryString["Style"].ToString());
                            dtnew.Rows[i]["RowNumber"] = RowNumber.Text;


                        }
                        ViewState["ProcessFloWdt"] = dtnew;
                        Label1.Text = string.Empty;
                    }
                    else
                    {

                    }

                }
                if (e.CommandName == "Down")
                {

                    dt = (DataTable)ViewState["ProcessFloWdt"];
                    if (Convert.ToInt16(index + 1) == dt.Rows.Count)
                    {
                        Label1.Text = "You Can't move record down";
                        Label1.Visible = true;
                        return;
                    }

                    int value = Convert.ToInt32(dt.Rows[index]["RowNumber"].ToString());
                    //  int SrIndex = Convert.ToInt32(dt.Rows[index]["Srno"].ToString());

                    string processName = string.Empty;
                    processName = dt.Rows[index]["Process"].ToString();
                    if (processName != "Cutting Order" && processName != "Fabrication Order" && processName != "Finishing Order" && processName != "Packing Order" && index >= 1)
                    {
                        dt.Rows[index]["RowNumber"] = Convert.ToInt32(dt.Rows[index]["RowNumber"].ToString()) + 1;
                        dt.Rows[index + 1]["RowNumber"] = value;
                        dt.AcceptChanges();
                        dt.DefaultView.Sort = "RowNumber";
                        dt.AcceptChanges();
                        dtnew = dt.Copy();
                        GVProcessFlow.DataSource = dt;
                        GVProcessFlow.DataBind();
                        dt.AcceptChanges();
                        for (int i = 0; i <= GVProcessFlow.Items.Count - 1; i++)
                        {

                            Label Txt_TargetCost = (Label)GVProcessFlow.Items[i].FindControl("lblTargetCost");
                            HiddenField DDLProcess = (HiddenField)GVProcessFlow.Items[i].FindControl("HProcessID");
                            Label RowNumber = (Label)GVProcessFlow.Items[i].FindControl("lblrowNumber");
                            Label lblProcess = (Label)GVProcessFlow.Items[i].FindControl("lblProcess");
                            dtnew.Rows[i]["ProcessId"] = DDLProcess.Value;
                            dtnew.Rows[i]["TargetCost"] = Txt_TargetCost.Text;
                            dtnew.Rows[i]["Process"] = lblProcess.Text;
                            dtnew.Rows[i]["StyleID"] = int.Parse(Request.QueryString["Style"].ToString());
                            dtnew.Rows[i]["RowNumber"] = RowNumber.Text;
                        }
                        ViewState["ProcessFloWdt"] = dtnew;
                        Label1.Text = string.Empty;
                    }
                    else
                    {

                    }
                }

            }
        }
        catch { }
    }
    #endregion
    #region Add new Row With GridData
    public void AddNewRowWithData()
    {
        //try
        //{
        //    int rowIndex = 0;
        //    int i;
        //    if (ViewState["ProcessFloWdt"] != null)
        //    {
        //        DataTable dtCurrentTable = new DataTable();

        //        dtCurrentTable.Columns.Add(new DataColumn("Row_number", typeof(string)));
        //        dtCurrentTable.Columns.Add(new DataColumn("Process", typeof(string)));
        //        dtCurrentTable.Columns.Add(new DataColumn("ProcessID", typeof(string)));
        //        dtCurrentTable.Columns.Add(new DataColumn("TargetCost", typeof(float)));

        //        DataRow drCurrentRow = null;
        //        for (i = 0; i < GVProcessFlow.Items.Count; i++)
        //        {

        //            TextBox Txt_TargetCost = (TextBox)GVProcessFlow.Items[i].FindControl("Txt_TargetCost");
        //            DropDownList DDLProcess = (DropDownList)GVProcessFlow.Items[i].FindControl("DDLProcess");
        //            HiddenField HProcessID = (HiddenField)GVProcessFlow.Items[i].FindControl("HProcessID");

        //            drCurrentRow = dtCurrentTable.NewRow();
        //            dtCurrentTable.Rows.Add(drCurrentRow);
        //            dtCurrentTable.Rows[i]["Row_number"] = i + 1;
        //            dtCurrentTable.Rows[i]["Process"] = DDLProcess.SelectedValue;
        //            dtCurrentTable.Rows[i]["ProcessID"] = DDLProcess.SelectedValue;
        //            dtCurrentTable.Rows[i]["TargetCost"] = (Txt_TargetCost.Text == "" ? "0" : Txt_TargetCost.Text);

        //            Strarr += DDLProcess.SelectedValue + ",";
        //        }

        //        drCurrentRow = dtCurrentTable.NewRow();
        //        dtCurrentTable.Rows.Add(drCurrentRow);
        //        dtCurrentTable.Rows[i]["Row_number"] = i+1;
        //        dtCurrentTable.Rows[i]["Process"] = 0;
        //        dtCurrentTable.Rows[i]["ProcessID"] = 0;
        //        dtCurrentTable.Rows[i]["TargetCost"] = 0;
        //        ViewState["ProcessFloWdt"] = dtCurrentTable;
        //        GVProcessFlow.DataSource = dtCurrentTable;
        //        GVProcessFlow.DataBind();
        //    }
        //}
        //catch { }
        try
        {
           // int rowIndex = 0;
            int i;
            if (ViewState["ProcessFloWdt"] != null)
            {
                DataTable dtCurrentTable = new DataTable();

                dtCurrentTable.Columns.Add(new DataColumn("RowNumber", typeof(string)));
                dtCurrentTable.Columns.Add(new DataColumn("Process", typeof(string)));
                dtCurrentTable.Columns.Add(new DataColumn("ProcessID", typeof(string)));
                dtCurrentTable.Columns.Add(new DataColumn("TargetCost", typeof(float)));
                Strarr = "";
                DataRow drCurrentRow = null;
                for (i = 0; i < GVProcessFlow.Items.Count; i++)
                {
                    TextBox Txt_TargetCost = (TextBox)GVProcessFlow.Items[i].FindControl("Txt_TargetCost");
                    DropDownList DDLProcess = (DropDownList)GVProcessFlow.Items[i].FindControl("DDLProcess");
                    HiddenField HProcessID = (HiddenField)GVProcessFlow.Items[i].FindControl("HProcessID");
                    drCurrentRow = dtCurrentTable.NewRow();
                    dtCurrentTable.Rows.Add(drCurrentRow);
                    dtCurrentTable.Rows[i]["RowNumber"] = i + 1;
                    dtCurrentTable.Rows[i]["Process"] = DDLProcess.SelectedValue;
                    dtCurrentTable.Rows[i]["ProcessID"] = DDLProcess.SelectedValue;
                    dtCurrentTable.Rows[i]["TargetCost"] = (Txt_TargetCost.Text == "" ? "0" : Txt_TargetCost.Text);

                    Strarr += DDLProcess.SelectedValue + ",";
                }

                drCurrentRow = dtCurrentTable.NewRow();
                dtCurrentTable.Rows.Add(drCurrentRow);
                dtCurrentTable.Rows[i]["RowNumber"] = i + 1;

                dtCurrentTable.Rows[i]["Process"] = 0;
                dtCurrentTable.Rows[i]["ProcessID"] = 0;
                dtCurrentTable.Rows[i]["TargetCost"] = 0;
                ViewState["ProcessFloWdt"] = dtCurrentTable;
                GVProcessFlow.DataSource = dtCurrentTable;
                ViewState["lastAddedRow"] = dtCurrentTable.Rows[i]["RowNumber"].ToString();
                GVProcessFlow.DataBind();

            }
        }
        catch { }
    }
    #endregion
    public void BindGrid(int Style_ID)
    {
        string str = "SP_OLProcessFlow " + Style_ID + "";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                        CommandType.Text, str).Tables[0];
        GVProcessFlow.DataSource = dt;
        GVProcessFlow.DataBind();
        ViewState["ProcessFloWdt"] = dt;
    }
    protected void BtnSave_Click(object sender, EventArgs e)
    {
        try
        {
            string retCOde = "";
            int ret = 0;

            if (GVProcessFlow.Items.Count > 0)
            {
                string str = string.Empty;
                str = "delete from ProcessFlowDetail where StyleID='" + int.Parse(Request.QueryString["Style"].ToString()) + "'  ";
                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            }
            DataTable dt = (DataTable)ViewState["ProcessFloWdt"];
            for (int j = 0; j < dt.Rows.Count; j++)
            {
                if (retCOde == "")
                {
                    retCOde = dt.Rows[j]["ProcessID"].ToString();
                }
                else
                {
                    retCOde = retCOde + "," + dt.Rows[j]["ProcessID"].ToString();
                }
            }
            string[] arrec = retCOde.Split(',');
            if (GVProcessFlow.Items.Count == 1)
            {
                Label Txt_TargetCost = (Label)GVProcessFlow.Items[0].FindControl("lblTargetCost");
                HiddenField DDLProcess = (HiddenField)GVProcessFlow.Items[0].FindControl("HProcessID");
                Label lblrowNumber = (Label)GVProcessFlow.Items[0].FindControl("lblrowNumber");
                SqlParameter[] paramsToStore = new SqlParameter[5];

                paramsToStore[0] = new SqlParameter("@StyleID", SqlDbType.Int);
                paramsToStore[0].Size = 4000;
                paramsToStore[0].Value = int.Parse(Request.QueryString["Style"].ToString());

                paramsToStore[1] = new SqlParameter("@JobCode", SqlDbType.Int);
                paramsToStore[1].Size = 2000;
                paramsToStore[1].Value = DDLProcess.Value;

                paramsToStore[2] = new SqlParameter("@TargetCost", SqlDbType.Decimal);
                paramsToStore[2].Size = 2000;
                paramsToStore[2].Value = Convert.ToDecimal(Txt_TargetCost.Text == "" ? "0" : Txt_TargetCost.Text);

                paramsToStore[3] = new SqlParameter("@RowNumber", SqlDbType.Int);
                paramsToStore[3].Size = 2000;
                paramsToStore[3].Value = 0;
                paramsToStore[4] = new SqlParameter("@RecCode", SqlDbType.Int);
                paramsToStore[4].Value = 1;
                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_OL_InsertProcessFlow", paramsToStore);
            }
            else
            {
                for (int i = 0; i < GVProcessFlow.Items.Count; i++)
                {

                    Label Txt_TargetCost = (Label)GVProcessFlow.Items[i].FindControl("lblTargetCost");
                    HiddenField DDLProcess = (HiddenField)GVProcessFlow.Items[i].FindControl("HProcessID");
                    Label lblrowNumber = (Label)GVProcessFlow.Items[i].FindControl("lblrowNumber");
                    SqlParameter[] paramsToStore = new SqlParameter[5];

                    paramsToStore[0] = new SqlParameter("@StyleID", SqlDbType.Int);
                    paramsToStore[0].Size = 4000;
                    paramsToStore[0].Value = int.Parse(Request.QueryString["Style"].ToString());

                    paramsToStore[1] = new SqlParameter("@JobCode", SqlDbType.Int);
                    paramsToStore[1].Size = 2000;
                    paramsToStore[1].Value = DDLProcess.Value;

                    paramsToStore[2] = new SqlParameter("@TargetCost", SqlDbType.Decimal);
                    paramsToStore[2].Size = 2000;
                    paramsToStore[2].Value = Convert.ToDecimal(Txt_TargetCost.Text == "" ? "0" : Txt_TargetCost.Text);

                    paramsToStore[3] = new SqlParameter("@RowNumber", SqlDbType.Int);
                    paramsToStore[3].Size = 2000;
                    paramsToStore[3].Value = ((i == 0) ? 0 : i);
                    paramsToStore[4] = new SqlParameter("@RecCode", SqlDbType.Int);
                    paramsToStore[4].Value = ((i == 0) ? 1 : int.Parse(arrec[i - 1]));
                    int retcode = Convert.ToInt32(paramsToStore[4].Value);
                    DataTable dtrec = GetRecCode(retcode);
                    if (dtrec.Rows.Count == 0 && DDLProcess.Value == "2")
                        paramsToStore[4].Value = 1;
                    else
                        paramsToStore[4].Value = Convert.ToInt32(dtrec.Rows[0]["Code"].ToString());
                    ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_OL_InsertProcessFlow", paramsToStore);
                }
            }
            if (ret > 0)
            {
                // ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "SP_OLUpdateJobSequence");
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Record saved Successfully');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Some error occur please try later');", true);

            }
            BindGrid(int.Parse(Request.QueryString["Style"].ToString()));
        }
        catch { }
    }
    DataTable GetRecCode(int JobID)
    {
        //string str = string.Empty;
        //str = " select * from ol_ProcessTab where OrderAdd in ('" + JobID + "') and ProcessType='Received'";
        //DataTable dt = new DataTable();
        //dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        //return dt;
        DataTable dt = new DataTable();
        string str = string.Empty;
        str = " select top 1 JOb from JOBCODE where CODE='" + JobID + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        string Proc_Name = string.Empty;
        Proc_Name = dt.Rows[0]["Job"].ToString();
        string[] arProc = Proc_Name.Split(' ');

        str = "  select * from JOBCODE where Job like '" + arProc[0].ToString() + "%' and Process_type='Received' and Main_JobCode='" + JobID + "'";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return dt;
    }
    protected void DDLProcess_SelectedIndexChanged(object sender, EventArgs e)
    {
        // AddNewRowWithData();
    }
    public string GetBuyerName(int Bid)
    {
        string str = "select Alias Buyer from PTY_MT where id=" + Bid + "";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                        CommandType.Text, str).Tables[0];
        return dt.Rows[0]["Buyer"].ToString();
    }
    protected void BtnAdd_Click(object sender, EventArgs e)
    {
        try
        {
            if (ViewState["ProcessFloWdt"] != null)
            {
                DataTable dt = (DataTable)ViewState["ProcessFloWdt"];
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (ddl_jobber.SelectedValue == dt.Rows[i]["ProcessId"].ToString())
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Script", "alert('Please Select Another Process.Selected Process Is Already Taken.');", true);
                        return;
                    }
                }
            }
            // AddNewRowWithData();
            First_Row();
        }
        catch { }
    }
    void BindJobber()
    {
        string str = string.Empty;
        str = "Select code id, JOB process From JobCode Where ProcessFlow = 'Y'  Order by 1";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
         CommandType.Text, str).Tables[0];
        ddl_jobber.DataSource = dt;
        ddl_jobber.DataValueField = "id";
        ddl_jobber.DataTextField = "process";
        ddl_jobber.DataBind();
    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        try
        {
            BindJobber();
            //BindGrid(int.Parse(Request.QueryString["Style"].ToString()));
            FillDefaultProcess();
            btnDel.Visible = false;
        }
        catch
        {

        }


    }
    protected void btnDel_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dt = (DataTable)ViewState["ProcessFloWdt"];
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (int.Parse(dt.Rows[i]["RowNumber"].ToString()) == Item_Index)
                {
                    ddl_jobber.Items.Insert(int.Parse(dt.Rows[i]["processId"].ToString()), dt.Rows[i]["Process"].ToString());
                    dt.Rows[i].Delete();
                    i--;
                    dt.AcceptChanges();
                }
            }
            //  ddl_jobber.Items.Add(Item_Index,)   
            GVProcessFlow.DataSource = dt;
            GVProcessFlow.DataBind();
            btnDel.Visible = false;
        }
        catch { }
    }
    protected void GVProcessFlow_ItemCommand1(object source, GridCommandEventArgs e)
    {

    }
    protected void btnclose_Click(object sender, EventArgs e)
    {
        try
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Close_Window", "self.close();", true);
        }
        catch { }
    }
    protected void UpbtnProcess_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            if (GVProcessFlow.Items.Count > 0)
            {
                if (ViewState["ProcessFloWdt"] != null)
                {
                    DataTable dt = (DataTable)ViewState["ProcessFloWdt"];
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        int value = Convert.ToInt32(dt.Rows[Item_Index]["RowNumber"].ToString());

                        dt.Rows[Item_Index]["RowNumber"] = Convert.ToInt32(Item_Index) - 1;
                        dt.Rows[Item_Index - 1]["RowNumber"] = value;
                        dt.DefaultView.Sort = "RowNumber";
                        dt.AcceptChanges();
                        dtnew = dt.Copy();
                        GVProcessFlow.DataSource = dt;
                        GVProcessFlow.DataBind();
                        dt.AcceptChanges();
                    }
                    ViewState["ProcessFloWdt"] = dtnew;
                }
            }
        }
        catch { }
    }
    protected void DownbtnProcess_Click(object sender, ImageClickEventArgs e)
    {

        try
        {
            if (GVProcessFlow.Items.Count > 0)
            {

            }
        }
        catch { }
    }
    protected void FillDefaultProcess()
    {
        string str = string.Empty;
        str = "Cutting Order,Fabrication Order,Finishing Order,Washing Order,Packing Order";

        string strcode = string.Empty;
        strcode = "2,4,12,16,30";

        string[] arr = new string[5];
        arr = str.Split(',');
        string[] arrcode = new string[5];
        arrcode = strcode.Split(',');
        DataTable dt = new DataTable();
        if (ViewState["ProcessFloWdt"].ToString() != "")
        {
            dt = (DataTable)ViewState["ProcessFloWdt"];
        }
        if (dt.Rows.Count == 0)
        {
            // dt.Columns.Add(new DataColumn("Srno", typeof(int)));
            for (int i = 0; i < arr.Length; i++)
            {
                DataRow dr = null;
                dr = dt.NewRow();
                dr["RowNumber"] = ((dt.Rows.Count == 0) ? 0 : dt.Rows.Count);
                dr["Process"] = arr[i].ToString();
                dr["ProcessID"] = arrcode[i].ToString();
                dr["TargetCost"] = 0;
                dr["StyleId"] = StyleID;
                dr["Srno"] = i;
                dt.Rows.Add(dr);
            }
            GVProcessFlow.DataSource = dt;
            ViewState["ProcessFloWdt"] = dt;
            GVProcessFlow.DataBind();
        }

    }
}