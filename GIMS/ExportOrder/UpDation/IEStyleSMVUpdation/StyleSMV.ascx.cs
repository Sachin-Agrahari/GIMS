using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

public partial class ExportOrder_UpDation_IEStyleSMVUpdation_StyleSMV : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    #region BIndGrid Method
    public void BindGrid( int styleno)
    {
        try
        {
            ViewState["StyleNo"] = styleno;
            //string str = "Select *,ROW_NUMBER() OVER (ORDER BY id DESC) AS Row_number from Style_IE_Target where style_no=" + DDLStyle.SelectedValue + " ";
            string str = "Select *,ROW_NUMBER() OVER (ORDER BY id DESC) AS Row_number from Style_IE_Target where style_no=" + styleno + " ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                            CommandType.Text, str).Tables[0];
            GVStyle_IE_Target.DataSource = dt;
            GVStyle_IE_Target.DataBind();
            ViewState["IE_Target"] = dt;
        }
        catch { }


    }
    #endregion
    #region Add new Row At Itemcommand
    protected void GVStyle_IE_Target_ItemCommand(object source, Telerik.Web.UI.GridCommandEventArgs e)
    {
        try
        {
            HiddenField HRowNumber = (HiddenField)e.Item.FindControl("HRowNumber");
            if (e.CommandName == "Add")
            {
                AddNewRowWithData();
            }
            if (e.CommandName == "Delete")
            {
                DeleteSelectedRow(int.Parse(HRowNumber.Value));
            }
        }
        catch { }

    }
    #endregion
    #region FirstRow At first time Binding
    public void First_Row()
    {
        try
        {
            DataTable dt = new DataTable();

            if (((DataTable)ViewState["IE_Target"]).Rows.Count <= 0)
            {

                DataRow dr = null;
                dt.Columns.Add(new DataColumn("Id", typeof(Int64)));
                dt.Columns.Add(new DataColumn("Row_number", typeof(string)));
                dt.Columns.Add(new DataColumn("Date", typeof(DateTime)));
                dt.Columns.Add(new DataColumn("Qty_Up_To", typeof(float)));
                dt.Columns.Add(new DataColumn("IE_Target", typeof(float)));
                dr = dt.NewRow();
                dr["Id"] = 0;
                dr["Row_number"] = 1;
                dr["Date"] = DateTime.Now;
                dr["Qty_Up_To"] = 0;
                dr["IE_Target"] = 0;

                dt.Rows.Add(dr);
            }
            else
            {
                dt = (DataTable)ViewState["IE_Target"];
                DataRow dr = null;
                dt.Columns.Add(new DataColumn("Id", typeof(Int64)));
                dt.Columns.Add(new DataColumn("Row_number", typeof(string)));
                dt.Columns.Add(new DataColumn("Date", typeof(DateTime)));
                dt.Columns.Add(new DataColumn("Qty_Up_To", typeof(float)));
                dt.Columns.Add(new DataColumn("IE_Target", typeof(float)));
                dr = dt.NewRow();
                dr["Id"] = 0;
                dr["Row_number"] = 1;
                dr["Date"] = DateTime.Now;
                dr["Qty_Up_To"] = 0;
                dr["IE_Target"] = 0;

                dt.Rows.Add(dr);

            }

            GVStyle_IE_Target.DataSource = dt;
            GVStyle_IE_Target.DataBind();
            ViewState["IE_Target"] = dt;
        }
        catch { }
    }
    #endregion

    #region Add new Row With GridData
    public void AddNewRowWithData()
    {
        try
        {
           // int rowIndex = 0;
            int i;
            if (ViewState["IE_Target"] != null)
            {
                DataTable dtCurrentTable = new DataTable();
                dtCurrentTable.Columns.Add(new DataColumn("Id", typeof(Int64)));
                dtCurrentTable.Columns.Add(new DataColumn("Row_number", typeof(string)));
                dtCurrentTable.Columns.Add(new DataColumn("Date", typeof(DateTime)));
                dtCurrentTable.Columns.Add(new DataColumn("Qty_Up_To", typeof(float)));
                dtCurrentTable.Columns.Add(new DataColumn("IE_Target", typeof(float)));

                DataRow drCurrentRow = null;
                for (i = 0; i < GVStyle_IE_Target.Items.Count; i++)
                {
                    RadDatePicker RdDate = (RadDatePicker)GVStyle_IE_Target.Items[i].FindControl("RdDate");
                    TextBox TxtQtyUPTO = (TextBox)GVStyle_IE_Target.Items[i].FindControl("TxtQtyUPTO");
                    TextBox TxtIE_Target = (TextBox)GVStyle_IE_Target.Items[i].FindControl("TxtIE_Target");
                    HiddenField HUniqueiD = (HiddenField)GVStyle_IE_Target.Items[i].FindControl("HUniqueiD");

                    drCurrentRow = dtCurrentTable.NewRow();

                    dtCurrentTable.Rows.Add(drCurrentRow);

                    dtCurrentTable.Rows[i]["Id"] = HUniqueiD.Value;
                    dtCurrentTable.Rows[i]["Row_number"] = i + 1;

                    if (RdDate.SelectedDate.ToString() != null && RdDate.SelectedDate.ToString() != "")
                        dtCurrentTable.Rows[i]["Date"] = RdDate.SelectedDate.ToString();
                    else
                        dtCurrentTable.Rows[i]["Date"] = DateTime.Now;


                    dtCurrentTable.Rows[i]["Qty_Up_To"] = (TxtQtyUPTO.Text == "" ? "0" : TxtQtyUPTO.Text);
                    dtCurrentTable.Rows[i]["IE_Target"] = (TxtIE_Target.Text == "" ? "0" : TxtIE_Target.Text);
                    //rowIndex++;
                }
                // dtCurrentTable.Rows.Add(drCurrentRow);
                drCurrentRow = dtCurrentTable.NewRow();
                dtCurrentTable.Rows.Add(drCurrentRow);
                dtCurrentTable.Rows[i]["Id"] = 0;
                dtCurrentTable.Rows[i]["Row_number"] = i + 1;
                dtCurrentTable.Rows[i]["Date"] = DateTime.Now;


                ViewState["IE_Target"] = dtCurrentTable;

                GVStyle_IE_Target.DataSource = dtCurrentTable;
                GVStyle_IE_Target.DataBind();

            }
        }
        catch { }
    }
    #endregion
    #region Submit record 
    protected void BtnSubmit_Click(object sender, EventArgs e)
    {
        Submit_Record();
    }
    public void Submit_Record()
    {
        try
        {
            int ret = 0;
            for (int i = 0; i < GVStyle_IE_Target.Items.Count; i++)
            {

                RadDatePicker RdDate = (RadDatePicker)GVStyle_IE_Target.Items[i].FindControl("RdDate");
                TextBox TxtQtyUPTO = (TextBox)GVStyle_IE_Target.Items[i].FindControl("TxtQtyUPTO");
                TextBox TxtIE_Target = (TextBox)GVStyle_IE_Target.Items[i].FindControl("TxtIE_Target");

                HiddenField HUniqueiD = (HiddenField)GVStyle_IE_Target.Items[i].FindControl("HUniqueiD");

                SqlParameter[] paramsToStore = new SqlParameter[5];

                paramsToStore[0] = new SqlParameter("@Date", SqlDbType.DateTime);
                paramsToStore[0].Size = 4000;
                paramsToStore[0].Value = RdDate.SelectedDate;

                paramsToStore[1] = new SqlParameter("@QtyUpTo", SqlDbType.Float);
                paramsToStore[1].Size = 2000;
                paramsToStore[1].Value = Convert.ToDecimal(TxtQtyUPTO.Text == "" ? "0" : TxtQtyUPTO.Text);

                paramsToStore[2] = new SqlParameter("@IETarget", SqlDbType.Float);
                paramsToStore[2].Size = 2000;
                paramsToStore[2].Value = Convert.ToDecimal(TxtIE_Target.Text == "" ? "0" : TxtIE_Target.Text);


                paramsToStore[3] = new SqlParameter("@StyleNo", SqlDbType.Int);
                paramsToStore[3].Size = 2000;
                paramsToStore[3].Value = int.Parse(ViewState["StyleNo"].ToString());

                paramsToStore[4] = new SqlParameter("@UniQId", SqlDbType.Int);
                paramsToStore[4].Size = 2000;
                paramsToStore[4].Value = HUniqueiD.Value;

                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "OL_SP_StyleIETarget_Insert", paramsToStore);

            }
            //if (ret > 0)
            //{
            //    ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Record saved Successfully');", true);
            //}
            //else
            //{
            //    ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Some error occur please try later');", true);
              
            //}
            BindGrid(int.Parse(ViewState["StyleNo"].ToString()));

        }
        catch { }

    }
    #endregion
    #region Bind Dropdown
    public void Bind_DropDrown()
    {
        try
        {
            string str;
            str = "select id,Alias buyer from PTY_MT  where id in(Select  Buyer   from style) order by Alias";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            DDLBuyer.DataSource = dt;
            DDLBuyer.DataTextField = "Buyer";
            DDLBuyer.DataValueField = "id";
            DDLBuyer.DataBind();

            BindStyle(int.Parse(DDLBuyer.SelectedValue));
        }
        catch { }

    }
    #endregion
    #region BindGrid Selected Buyer on Buyer Dropdown
    protected void DDLBuyer_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BindStyle(int.Parse(DDLBuyer.SelectedValue));
          //  BindGrid();
            First_Row();
        }
        catch { }

    }
    #endregion
    #region Bind Style of selected Buyer
    public void BindStyle(int StyleID)
    {
        try
        {
            string str;

            str = "Select  id,StyleNo  from style where id='" + StyleID + "'";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            DDLStyle.DataSource = dt;
            DDLStyle.DataTextField = "StyleNo";
            DDLStyle.DataValueField = "id";
            DDLStyle.DataBind();
        }
        catch { }

    }
    #endregion
    #region Delete selected Record
    public void DeleteSelectedRow(int rowIndex)
    {
        try
        {
            DataTable dt = new DataTable();

            dt.Columns.Add(new DataColumn("Id", typeof(Int64)));
            dt.Columns.Add(new DataColumn("Row_number", typeof(string)));
            dt.Columns.Add(new DataColumn("Date", typeof(DateTime)));
            dt.Columns.Add(new DataColumn("Qty_Up_To", typeof(float)));
            dt.Columns.Add(new DataColumn("IE_Target", typeof(float)));

            DataRow drCurrentRow = null;


            for (int i = 0; i < GVStyle_IE_Target.Items.Count; i++)
            {
                RadDatePicker RdDate = (RadDatePicker)GVStyle_IE_Target.Items[i].FindControl("RdDate");
                TextBox TxtQtyUPTO = (TextBox)GVStyle_IE_Target.Items[i].FindControl("TxtQtyUPTO");
                TextBox TxtIE_Target = (TextBox)GVStyle_IE_Target.Items[i].FindControl("TxtIE_Target");
                HiddenField HRowNumber = (HiddenField)GVStyle_IE_Target.Items[i].FindControl("HRowNumber");
                HiddenField HUniqueiD = (HiddenField)GVStyle_IE_Target.Items[i].FindControl("HUniqueiD");
                drCurrentRow = dt.NewRow();

                dt.Rows.Add(drCurrentRow);

                dt.Rows[i]["Id"] = (HUniqueiD.Value == "" ? "0" : HUniqueiD.Value);

                dt.Rows[i]["Row_number"] = HRowNumber.Value;

                if (RdDate.SelectedDate.ToString() != null && RdDate.SelectedDate.ToString() != "")
                    dt.Rows[i]["Date"] = RdDate.SelectedDate.ToString();
                else
                    dt.Rows[i]["Date"] = DateTime.Now;


                dt.Rows[i]["Qty_Up_To"] = (TxtQtyUPTO.Text == "" ? "0" : TxtQtyUPTO.Text);
                dt.Rows[i]["IE_Target"] = (TxtIE_Target.Text == "" ? "0" : TxtIE_Target.Text);
                //rowIndex++;
            }



            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (dt.Rows[i]["Row_number"].ToString() == rowIndex.ToString())
                {
                    DeleteRecodFROMTable(int.Parse(dt.Rows[i]["Id"].ToString()));
                    dt.Rows[i].Delete();
                    //i--;
                    dt.AcceptChanges();

                }
            }


            ViewState["IE_Target"] = dt;
            GVStyle_IE_Target.DataSource = dt;
            GVStyle_IE_Target.DataBind();

        }
        catch { }
    }
    #endregion
    #region Delete record From Table
    public void DeleteRecodFROMTable(int UniQID)
    {
        try
        {
            int ret = 0;
            string str = "Delete from Style_IE_Target where id=" + UniQID + "";
            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        }
        catch { }

    }
    #endregion
   
}