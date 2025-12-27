using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using EntityClass;
using DataAccess;
using Telerik.Web;
using System.Data;
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
using System.Data.SqlClient;
using Telerik.Web.UI;
using Microsoft.ApplicationBlocks.Data;
public partial class Purchase_BreakupPage : System.Web.UI.Page
{

    #region constants

    const string NAME = "NAME";
    const string ID = "ID";

    #endregion
    string Key_Number;
    string po_no;
    string StyleID;
    string ItemID;
    string ColorID;
    string QualityID;
    string BuyerID;
    string UOM;
    string Compcode;
    string Process;
    string Processwf;
    string Print;
    string OrderQty;
    string OrderQty1;     
    DateTime podate;
    string StartDate = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {

        if (((string[])Session["AllBreakup"])[0] == "Acc")
        {
            Key_Number = ((string[])Session["AllBreakup"])[1];
            po_no = ((string[])Session["AllBreakup"])[2];
            StyleID = ((string[])Session["AllBreakup"])[3];
            ItemID = ((string[])Session["AllBreakup"])[4];
            ColorID = ((string[])Session["AllBreakup"])[5];
            BuyerID = ((string[])Session["AllBreakup"])[6];
            Compcode = ((string[])Session["AllBreakup"])[7];
            Process = ((string[])Session["AllBreakup"])[8];

            OrderQty1 = ((string[])Session["AllBreakup"])[9];
            UOM = ((string[])Session["AllBreakup"])[10];
            podate = Convert.ToDateTime(((string[])Session["AllBreakup"])[11]);

            LblPoNo.Text = po_no;
            LblItmName.Text = Session["ItemName"].ToString();
            LblOQty.Text = OrderQty1;

        }
        else if (((string[])Session["AllBreakup"])[0] == "Fab")
        {
            Key_Number = ((string[])Session["AllBreakup"])[1];
            po_no = ((string[])Session["AllBreakup"])[2];
            StyleID = ((string[])Session["AllBreakup"])[3];
            ItemID = ((string[])Session["AllBreakup"])[4];
            ColorID = ((string[])Session["AllBreakup"])[5];
            QualityID = ((string[])Session["AllBreakup"])[6];
            BuyerID = ((string[])Session["AllBreakup"])[7];
            Compcode = ((string[])Session["AllBreakup"])[8];
            Process = ((string[])Session["AllBreakup"])[9];
            Processwf = ((string[])Session["AllBreakup"])[10];
            Print = ((string[])Session["AllBreakup"])[11];
            OrderQty1 = ((string[])Session["AllBreakup"])[12];
            UOM = ((string[])Session["AllBreakup"])[13];
            podate = Convert.ToDateTime(((string[])Session["AllBreakup"])[14]);

            LblPoNo.Text = po_no;
            LblItmName.Text = ((string[])Session["AllBreakup"])[15];
            LblOQty.Text = OrderQty1;
            StartDate = ((string[])Session["AllBreakup"])[16];

        }
        if (Print == "0" || Print == "")
            Print = "0";


        if (!IsPostBack)
        {

            if (((string[])Session["AllBreakup"])[0] == "Acc")
            {
                BindAccGrid();
            }
            else
            {
                FirstGridViewRow();
                BindGrid();
                AddRow();
                //LblMinDate.Text = Convert.ToDateTime(StartDate).ToString("dd-MMM-yyyy");
            }

        }


    }
    public void SetInitialFun()
    {
        DataTable dt = new DataTable();
        //dt.Columns.AddRange(new DataColumn[2] { new DataColumn("Breakupdate", typeof(DateTime)),
        //                    new DataColumn("Qty", typeof(Int32))
        //                     });
        dt.Columns.Add(new DataColumn("BreakupDates", typeof(string)));
        dt.Columns.Add(new DataColumn("TxtQty", typeof(Int32)));

        //  DataRow dr = null;
        //  dr["BreakupDates"] = string.Empty;
        //dr["TxtQty"] = 0;        

        GV_PODateReviseFab.DataSource = dt;
        GV_PODateReviseFab.DataBind();


    }
    private void loadDynamicGrid()
    {

        #region Code for preparing the DataTable

        DataTable dt = new DataTable();
        DataColumn dcol = new DataColumn(ID, typeof(System.Int32));
        dcol.AutoIncrement = true;
        dt.Columns.Add(dcol);
        dcol = new DataColumn(NAME, typeof(System.String));
        dt.Columns.Add(dcol);

        for (int nIndex = 0; nIndex < 10; nIndex++)
        {
            DataRow drow = dt.NewRow();
            drow[NAME] = "Row-" + Convert.ToString((nIndex + 1));
            dt.Rows.Add(drow);

        }

        #endregion
        //foreach (DataColumn col in dt.Columns)
        //{
        //    TemplateColumn Tfi
        //    BoundField bfield = new BoundField();
        //    bfield.DataField = col.ColumnName;
        //    bfield.HeaderText = col.ColumnName;
        //    GV_PODateReviseFab.Columns.Add(bfield);

        //}
        GV_PODateReviseFab.DataSource = dt;

        GV_PODateReviseFab.DataBind();

    }
    public void SubmitRecord()
    {
        try
        {
            string str = string.Empty;

            int TotQty = 0;
            int i;
            int ret = 0;
            for (i = 0; i < GV_PODateReviseFab.Items.Count; i++)
            {
                if (((RadDatePicker)GV_PODateReviseFab.Items[i].FindControl("BreakupDates")).SelectedDate != null && LblMinDate.Text != "")
                {

                    if (Convert.ToDateTime(LblMinDate.Text) > ((RadDatePicker)GV_PODateReviseFab.Items[i].FindControl("BreakupDates")).SelectedDate.Value)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('You can't select less than minimum Date')", true);
                        return;
                    }


                    if (((TextBox)GV_PODateReviseFab.Items[i].FindControl("TxtQty")).Text == "")
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Blank Record Can't be Submit')", true);
                        return;
                    }

                    TotQty += Convert.ToInt32(((TextBox)GV_PODateReviseFab.Items[i].FindControl("TxtQty")).Text);

                    if (podate > ((RadDatePicker)GV_PODateReviseFab.Items[i].FindControl("BreakupDates")).SelectedDate.Value)
                    {
                        BindGrid();
                        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Breakup date can't Less than Podate')", true);

                        return;
                    }
                }


            }

            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            con.Open();
            SqlCommand cmd = new SqlCommand();

            string SelectStr = "select * from Grn_Fab_Flow where  PO_NO='" + po_no + "' and CompCode ='" + Compcode + "'  and Buyer =" + BuyerID + " and STyle=" + StyleID + " and Key_Number='" + Key_Number + "' and Fabric =" + ItemID + " and isnull([Print],0) =" + Print + " and Colour =" + ColorID + " and Quality =" + QualityID + " and Process ='" + Process + "' and ProcessWF ='" + Processwf + "' and UOM =" + UOM + "";
            DataTable DT = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, SelectStr).Tables[0];


            for (i = 0; i < GV_PODateReviseFab.Items.Count; i++)
            {
                HiddenField HID = (HiddenField)GV_PODateReviseFab.Items[i].FindControl("HID");

                if (((RadDatePicker)GV_PODateReviseFab.Items[i].FindControl("BreakupDates")).SelectedDate != null)
                {
                    if (HID != null)
                    {
                        if (HID.Value == "")
                        {
                            if (TotQty <= Convert.ToInt32(LblOQty.Text))
                            {

                                con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
                                cmd = new SqlCommand("sp_InsertBreakup", con);
                                cmd.CommandType = CommandType.StoredProcedure;
                                con.Open();
                                cmd.Parameters.AddWithValue("@PO_NO", po_no);
                                cmd.Parameters.AddWithValue("@CompCode", Compcode);
                                cmd.Parameters.AddWithValue("@Buyer", BuyerID);
                                cmd.Parameters.AddWithValue("@Style", StyleID);
                                cmd.Parameters.AddWithValue("@Key_number", Key_Number);
                                cmd.Parameters.AddWithValue("@Fabric", ItemID);
                                cmd.Parameters.AddWithValue("@Print", Print);
                                cmd.Parameters.AddWithValue("@Colour", ColorID);
                                cmd.Parameters.AddWithValue("@Quality", QualityID);
                                cmd.Parameters.AddWithValue("@Process", Process);
                                cmd.Parameters.AddWithValue("@ProcessWF", Processwf);
                                cmd.Parameters.AddWithValue("@UOM", UOM);
                                cmd.Parameters.AddWithValue("@Del_Date", ((RadDatePicker)GV_PODateReviseFab.Items[i].FindControl("BreakupDates")).SelectedDate.Value.ToString("dd-MMM-yyyy"));
                                cmd.Parameters.AddWithValue("@Qty", ((TextBox)GV_PODateReviseFab.Items[i].FindControl("TxtQty")).Text);
                                ret = cmd.ExecuteNonQuery();

                                //str = "Select min(Del_Date) MinDel_Date,Max(Del_Date) maxDel_Date from Grn_Fab_Flow where PO_No = '" + po_no + "' and Fabric =" + ItemID + " ";
                                //str += " and [Print] = " + Print + " and Colour= " + ColorID + " and Quality= " + QualityID + " and process='" + Process + "'  ";
                                //DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                                //CommandType.Text, str).Tables[0];

                                //if (dt.Rows.Count > 0)
                                //{
                                //    str = "update po_fab set Rev_Del_Date ='" + dt.Rows[0][0].ToString() + "' ,Rev_NuDel_Date ='" + dt.Rows[0][0].ToString() + "' where po_fab.ID in (select ID from VIEW_GET_ITEM_FOR_PO_CLOSE_FAB	where RTRIM(LTRIM(item)) = '" + LblItmName.Text + "'	";
                                //    str += " and PO_NO = '" + po_no + "' )";
                                //    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
                                //}
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Order Qty is less than breakup Qty.')", true);
                                //  ClientScript.RegisterClientScriptBlock(GetType(), "Javascript", "<script>alert('Order Qty is less than breakup Qty.')</script>");
                                BindGrid();
                                break;
                            }
                        }
                        else
                        {
                            string strString = string.Empty;
                            strString = "Update Grn_Fab_Flow set Del_date='" + ((RadDatePicker)GV_PODateReviseFab.Items[i].FindControl("BreakupDates")).SelectedDate.Value.ToString("dd-MMM-yyyy") + "' ,Qty=" + ((TextBox)GV_PODateReviseFab.Items[i].FindControl("TxtQty")).Text + "  where Id=" + HID.Value + "";
                            cmd = new SqlCommand(strString, con);
                            ret = cmd.ExecuteNonQuery();

                            //str = "Select min(Del_Date) MinDel_Date,Max(Del_Date) maxDel_Date from Grn_Fab_Flow where PO_No = '" + po_no + "' and Fabric =" + ItemID + " ";
                            //str += " and [Print] = " + Print + " and Colour= " + ColorID + " and Quality= " + QualityID + " and process='" + Process + "'  ";
                            //DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                            //CommandType.Text, str).Tables[0];

                            //if (dt.Rows.Count > 0)
                            //{
                            //    str = "update po_fab set Rev_Del_Date ='" + dt.Rows[0][0].ToString() + "' ,Rev_NuDel_Date ='" + dt.Rows[0][0].ToString() + "' where po_fab.ID in (select ID from VIEW_GET_ITEM_FOR_PO_CLOSE_FAB	where RTRIM(LTRIM(item)) = '" + LblItmName.Text + "'	";
                            //    str += " and PO_NO = '" + po_no + "' )";
                            //    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
                            //}

                        }
                    }
                }

            }


            if (ret > 0)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "Javascript", "<script>alert('Record Submitted Successfully')</script>");
                UpdateDate();
                BindGrid();
                AddRow();
            }
            else if (ret == -1)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "Javascript", "<script>alert('Sorry ! Record already exist')</script>");
            }
            // BindGrid();
        }
        catch { }
    }
    private void FirstGridViewRow()
    {
        try
        {
            DataTable dt = new DataTable();
            DataRow dr = null;
            dt.Columns.Add(new DataColumn("Row_number", typeof(string)));
            dt.Columns.Add(new DataColumn("Del_Date", typeof(string)));
            dt.Columns.Add(new DataColumn("Qty", typeof(string)));
            dt.Columns.Add(new DataColumn("ID", typeof(int)));
            dr = dt.NewRow();
            dr["Row_number"] = 1;
            // dr["Del_Date"] = DateTime.Now.ToString("dd-MMM-yyyy");
            dr["Qty"] = string.Empty;

           // dt.Rows.Add(dr);

            ViewState["CurrentTable"] = dt;

            GV_PODateReviseFab.DataSource = dt;
            GV_PODateReviseFab.DataBind();
        }
        catch { }
    }
    protected void BtnSubmit_Click(object sender, EventArgs e)
    {       

        SubmitRecord();
    }
    public void AddRow()
    {

        try
        {            
            if (ViewState["CurrentTable"] != null)
            {
                DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
                DataRow drCurrentRow = null;
                drCurrentRow = dtCurrentTable.NewRow();
                dtCurrentTable.Rows.Add(drCurrentRow);
                ViewState["CurrentTable"] = dtCurrentTable;
                GV_PODateReviseFab.DataSource = dtCurrentTable;
                GV_PODateReviseFab.DataBind();
            }
            else
            {
                Response.Write("");
            }
        }
        catch { }

    }
    public void AddNewRow()
    {
        int rowIndex = 0;

        if (ViewState["CurrentTable"] != null)
        {
            // DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
            DataTable dtCurrentTable = new DataTable();

            dtCurrentTable.Columns.Add("Qty", typeof(Int32));
            dtCurrentTable.Columns.Add("Del_Date", typeof(DateTime));

            DataRow drCurrentRow = null;
            //if (dtCurrentTable.Rows.Count > 0)
            // {
            for (int i = 1; i <= GV_PODateReviseFab.Items.Count; i++)
            {
                TextBox TextBoxName = (TextBox)GV_PODateReviseFab.Items[rowIndex].Cells[1].FindControl("TxtQty");
                RadDatePicker Dtime = (RadDatePicker)GV_PODateReviseFab.Items[rowIndex].Cells[2].FindControl("BreakupDates");

                drCurrentRow = dtCurrentTable.NewRow();
                //  drCurrentRow["Row_number"] = i + 1;

                // dtCurrentTable.Rows[i-1]["Qty"] = TextBoxName.Text;

                dtCurrentTable.Rows[i - 1]["Qty"] = TextBoxName.Text;

                if (Dtime.SelectedDate.ToString() != null || Dtime.SelectedDate.ToString() != "")
                {
                    dtCurrentTable.Rows[i - 1]["Del_Date"] = Dtime.SelectedDate.ToString();
                }
                else
                    dtCurrentTable.Rows[i - 1]["Del_Date"] = null;
                rowIndex++;
            }
            dtCurrentTable.Rows.Add(drCurrentRow);
            ViewState["CurrentTable"] = dtCurrentTable;

            GV_PODateReviseFab.DataSource = dtCurrentTable;
            GV_PODateReviseFab.DataBind();
            // }
            //}
            //elsek
            //{
            //    Response.Write("ViewState is null");
            //}
            // SetPreviousData();
        }
    }
    protected void GV_PODateReviseFab_ItemCommand(object source, GridCommandEventArgs e)
    {
        if (e.CommandName == "InitInsert")
        {

            //  BindGrid();
            AddRow();


        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        BindGrid();

    }
    public void BindGrid()
    {
        try
        {
            string str = "Select * from Grn_Fab_Flow where PO_NO='" + po_no + "'";
            str += " and CompCode ='" + Compcode + "'  and Buyer =" + BuyerID + " and STyle=" + StyleID + " and Key_Number='" + Key_Number + "' ";
            str += " and Fabric =" + ItemID + " and isnull([Print],0) =" + Print + " and Colour =" + ColorID + " and Quality =" + QualityID + " and Process ='" + Process + "' ";
            str += " and ProcessWF ='" + Processwf + "' and UOM =" + UOM + " ";
            str += "order by del_date";


            DataTable dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                            CommandType.Text, str).Tables[0];
            GV_PODateReviseFab.DataSource = dtt;
            GV_PODateReviseFab.DataBind();
            ViewState["CurrentTable"] = dtt;
            GV_PODateReviseFab.ShowFooter = true;
        }
        catch { }
    }
    decimal Tot = 0;
    decimal RemQty = 0;
    protected void GV_PODateReviseFab_ItemDataBound(object sender, GridItemEventArgs e)
    {
        try
        {
            if (e.Item is GridDataItem)
            {
                TextBox TxtQty = (TextBox)e.Item.FindControl("TxtQty");
                if (TxtQty.Text != "" && TxtQty.Text != null)
                {
                    Tot += Convert.ToDecimal(TxtQty.Text);
                }
                GV_PODateReviseFab.MasterTableView.IsItemInserted = false;
                if (TxtQty.Text == "")
                {
                    TxtQty.Text = RemQty.ToString();
                }
            }
            if (e.Item is GridFooterItem)
            {
                Label LblTotQty = (Label)e.Item.FindControl("LblTotQty");
                LblTotQty.Text = Tot.ToString();
                LblAllocated.Text = Tot.ToString();
                LblRemainQty.Text = (Convert.ToDecimal(LblOQty.Text) - Tot).ToString();
                Tot = 0;
                RemQty = Convert.ToDecimal(LblRemainQty.Text);
            }
        }
        catch { }

    }
    protected void BtnDelete_Command(object sender, CommandEventArgs e)
    {
        try
        {
            string SelTblName;


            if (((string[])Session["AllBreakup"])[0] == "Acc")
            {
                SelTblName = "Grn_Fab_Flow";

            }
            else
            {
                SelTblName = "Grn_Fab_Flow";
                // SelTblName = "Grn_Acc_Flow";
            }


            ImageButton Btn = (ImageButton)sender;
            GridDataItem gvFindDel = (GridDataItem)Btn.NamingContainer;
            RadDatePicker BreakupDates = (RadDatePicker)gvFindDel.FindControl("BreakupDates");
            TextBox TxtQty = (TextBox)gvFindDel.FindControl("TxtQty");
            HiddenField Id = (HiddenField)gvFindDel.FindControl("Id");

            if (TxtQty.Text != "" && BreakupDates.SelectedDate.Value.ToString() != "")
            {
                DataTable DT = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, "select * from " + SelTblName + " where del_date= '" + BreakupDates.SelectedDate.Value.ToString("yyyy-MM-dd") + "' and Qty='" + TxtQty.Text + "'").Tables[0];

                if (DT.Rows.Count > 0)
                {
                    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
                    con.Open();

                    string str1 = "delete from " + SelTblName + " where PO_NO='" + po_no + "'";
                    str1 += " and CompCode ='" + Compcode + "' ";
                    str1 += " and Fabric =" + ItemID + " and isnull([Print],0) =" + Print + " and Colour =" + ColorID + " and Quality =" + QualityID + " and Process ='" + Process + "' ";
                    str1 += " and UOM =" + UOM + "  ";
                    str1 += "and del_date= '" + BreakupDates.SelectedDate.Value.ToString("yyyy-MM-dd") + "' and Qty='" + TxtQty.Text + "'";
                    SqlCommand cmd = new SqlCommand(str1, con);
                    cmd.ExecuteNonQuery();
                    ClientScript.RegisterClientScriptBlock(GetType(), "Javascript", "<script>alert('Selected record deleted successfully')</script>");
                    BindGrid();
                }
                else
                {
                    BindGrid();
                }
            }
            else
            {
                BindGrid();
            }
        }
        catch { }
    }
    public void UpdateDate()
    {
        try
        {
            string SelTblName, TarTblName;
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            con.Open();
            if (((string[])Session["AllBreakup"])[0] == "Acc")
            {
                SelTblName = "Grn_Acc_Flow";
                TarTblName = "po_Acc";
            }
            else
            {
                SelTblName = "Grn_Fab_Flow";
                TarTblName = "po_Fab";
            }

            string strDate = "select convert(varchar(15),min(del_date),106) as MinDate,Convert(Varchar(15),Max(Del_date),106) as MaxDate from " + SelTblName + " where PO_NO='" + po_no + "'";

            strDate += " and CompCode ='" + Compcode + "'  and Buyer =" + BuyerID + " and STyle=" + StyleID + " and Key_Number='" + Key_Number + "' ";
            strDate += " and Fabric =" + ItemID + " and isnull([Print],0) =" + Print + " and Colour =" + ColorID + " and Quality =" + QualityID + " and Process ='" + Process + "' ";
            strDate += " and ProcessWF ='" + Processwf + "' and UOM =" + UOM + "  ";

            DataTable dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                              CommandType.Text, strDate).Tables[0];
            string MinDate = dtt.Rows[0]["MinDate"].ToString();
            string MaxDate = dtt.Rows[0]["MaxDate"].ToString();

            string StrUpdate = "update " + TarTblName + " set Rev_Del_Date='" + MinDate + "',Rev_NuDel_Date='" + MaxDate + "'";
            StrUpdate += "where CompCode='" + Compcode + "' and Buyer=" + BuyerID + " and Style=" + StyleID + " and Key_Number='" + Key_Number + "' and Process ='" + Process + "' ";
            StrUpdate += "and ProcessWF='" + Processwf + "' and Fabric=" + ItemID + " and isnull([Print],0) =" + Print + " and [Colour]=" + ColorID + " and Quality=" + QualityID + " and UOM=" + UOM + "";

            StrUpdate = "update po_fab set Rev_Del_Date ='" + MinDate + "' ,Rev_NuDel_Date ='" + MaxDate + "' where po_fab.ID in (select ID from VIEW_GET_ITEM_FOR_PO_CLOSE_FAB	where RTRIM(LTRIM(item)) = '" + LblItmName.Text + "' and Style =" + StyleID + "	";
            StrUpdate += " and PO_NO = '" + po_no + "' )";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, StrUpdate);

            SqlCommand cmd = new SqlCommand(StrUpdate, con);
            cmd.ExecuteNonQuery();
        }
        catch { }
    }
    public void BindAccGrid()
    {
        try
        {
            string str = "Select * from Grn_Acc_Flow where PO_NO='" + po_no + "'";
            str += " and CompCode ='" + Compcode + "'  and Buyer =" + BuyerID + " and STyle=" + StyleID + " and Key_Number='" + Key_Number + "' ";
            str += " and Fabric =" + ItemID + " and isnull([Print],0) =" + Print + " and Colour =" + ColorID + " and Quality =" + QualityID + " and Process ='" + Process + "' ";
            str += " and ProcessWF ='" + Processwf + "' and UOM =" + UOM + " ";
            str += "order by del_date";


            DataTable dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                            CommandType.Text, str).Tables[0];
            GV_PODateReviseFab.DataSource = dtt;
            GV_PODateReviseFab.DataBind();
            ViewState["CurrentTable"] = dtt;
            GV_PODateReviseFab.ShowFooter = true;
        }
        catch { }
    }
    public void SubmitRecordaCC()
    {
        try
        {
            string str = string.Empty;

            int TotQty = 0;
            int i;
            int ret = 0;
            for (i = 0; i < GV_PODateReviseFab.Items.Count; i++)
            {
                TotQty += Convert.ToInt32(((TextBox)GV_PODateReviseFab.Items[i].FindControl("TxtQty")).Text);

                if (podate > ((RadDatePicker)GV_PODateReviseFab.Items[i].FindControl("BreakupDates")).SelectedDate)
                {
                    BindGrid();
                    ClientScript.RegisterClientScriptBlock(GetType(), "Javascript", "<script>alert('Breakup date can't Less than Podate')</script>");

                    return;
                }
            }

            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            con.Open();
            string str1 = "delete from Grn_Fab_Flow where PO_NO='" + po_no + "'";
            str1 += " and CompCode ='" + Compcode + "'  and Buyer =" + BuyerID + " and STyle=" + StyleID + " and Key_Number='" + Key_Number + "' ";
            str1 += " and Fabric =" + ItemID + " and isnull([Print],0) =" + Print + " and Colour =" + ColorID + " and Quality =" + QualityID + " and Process ='" + Process + "' ";
            str1 += " and ProcessWF ='" + Processwf + "' and UOM =" + UOM + " ";

            SqlCommand cmd = new SqlCommand(str1, con);
            cmd.ExecuteNonQuery();
            con.Close();

            for (i = 0; i < GV_PODateReviseFab.Items.Count; i++)
            {

                if (TotQty <= Convert.ToInt32(LblOQty.Text))
                {

                    con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
                    cmd = new SqlCommand("sp_InsertBreakup", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();
                    cmd.Parameters.AddWithValue("@PO_NO", po_no);
                    cmd.Parameters.AddWithValue("@CompCode", Compcode);
                    cmd.Parameters.AddWithValue("@Buyer", BuyerID);
                    cmd.Parameters.AddWithValue("@Style", StyleID);
                    cmd.Parameters.AddWithValue("@Key_number", Key_Number);
                    cmd.Parameters.AddWithValue("@Fabric", ItemID);
                    cmd.Parameters.AddWithValue("@Print", Print);
                    cmd.Parameters.AddWithValue("@Colour", ColorID);
                    cmd.Parameters.AddWithValue("@Quality", QualityID);
                    cmd.Parameters.AddWithValue("@Process", Process);
                    cmd.Parameters.AddWithValue("@ProcessWF", Processwf);
                    cmd.Parameters.AddWithValue("@UOM", UOM);
                    cmd.Parameters.AddWithValue("@Del_Date", ((RadDatePicker)GV_PODateReviseFab.Items[i].FindControl("BreakupDates")).SelectedDate);
                    cmd.Parameters.AddWithValue("@Qty", ((TextBox)GV_PODateReviseFab.Items[i].FindControl("TxtQty")).Text);
                    ret = cmd.ExecuteNonQuery();

                }
                else
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "Javascript", "<script>alert('Order Qty is less than breakup Qty.')</script>");
                    break;
                }

            }
            if (ret > 0)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "Javascript", "<script>alert('Record Submitted Successfully')</script>");
                UpdateDate();
                BindGrid();
            }
            else if (ret == -1)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "Javascript", "<script>alert('Sorry ! Record already exist')</script>");
            }
        }
        catch { }
    }
    protected void BtnClose_Click(object sender, EventArgs e)
    {
        //Response.Write("<script>window.close();</" + "script>");
        //Response.End();   

    }
}

