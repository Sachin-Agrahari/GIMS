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

public partial class TandAapproval_Controls_ProdutionManPowerStatus : System.Web.UI.UserControl
{
    int w = 0;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            try
            {
                //lbl_Date.Text = "29 Nov 2014";
                //lbl_Dept.Text = "SEWING";
                //lbl_Permises.Text = "GG208";
                //lbl_Style.Text = "364661";
                string str = "select Company.Company  from PREMISES left Join Company on Company.id=PREMISES.companyid where PREMISES.CompCode='" + lbl_Permises.Text + "'";
                string ret = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
                lbl_PremiseName.Text = ret;
            }
            catch
            {
            }
            BindDeptDropDown();

        }




    }

    public void BindGrid()
    {
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[6];

            paramsToStore[0] = new SqlParameter("@Date", SqlDbType.DateTime);
            paramsToStore[0].Value = lbl_Date.Text;
            paramsToStore[1] = new SqlParameter("@Department", SqlDbType.NVarChar);
            paramsToStore[1].Size = 50;
            paramsToStore[1].Value = lbl_Dept.Text;
            paramsToStore[2] = new SqlParameter("@Permises", SqlDbType.NVarChar);
            paramsToStore[2].Size = 50;
            paramsToStore[2].Value = lbl_Permises.Text;
            paramsToStore[3] = new SqlParameter("@Style", SqlDbType.NVarChar);
            paramsToStore[3].Size = 50;
            paramsToStore[3].Value = lbl_Style.Text;
            paramsToStore[4] = new SqlParameter("@LineNo", SqlDbType.NVarChar);
            paramsToStore[4].Size = 50;
            if (Request.QueryString["Lineno"] != null)
            {
                paramsToStore[4].Value = Request.QueryString["Lineno"].ToString();
            }
            else
            {
                paramsToStore[4].Value = "";
            }

            paramsToStore[5] = new SqlParameter("@Shift", SqlDbType.NVarChar);
            paramsToStore[5].Size = 50;
            paramsToStore[5].Value = DDLShift.Text.Trim();

            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectProdManPowerStatus", paramsToStore);

            if (ds.Tables[0].Rows.Count > 0)
            {
                tbl_NoRecords.Visible = false;
                gv_Prod_ManPower.Visible = true;
                td_3.Visible = false;

                AddNewRows(ds.Tables[0], ds.Tables[1], ds.Tables[2]);
                ds.Tables[0].Columns.RemoveAt(0);
                gv_Prod_ManPower.DataSource = ds.Tables[0];
                gv_Prod_ManPower.DataBind();

                for (int i = 0; i < gv_Prod_ManPower.MasterTableView.Items.Count; i++)
                {
                    if (gv_Prod_ManPower.MasterTableView.Items[i]["descrip2"].Text == "<Span style='font-weight:bold;'>Styles</Span>")
                    {
                        string[] s = ds.Tables[2].Rows[0]["ColName"].ToString().Split(',');

                        for (int j = 0; j < s.Length; j++)
                        {
                            LinkButton lnkbtn_StylePre = new LinkButton();
                            lnkbtn_StylePre.ForeColor = System.Drawing.Color.Blue;
                            lnkbtn_StylePre.ID = "lnkbtn_StylePre" + j.ToString();
                            lnkbtn_StylePre.CommandName = "StylePer";
                            lnkbtn_StylePre.CommandArgument = gv_Prod_ManPower.MasterTableView.Items[0][s[j].ToString()].Text + "," + lbl_Permises.Text;
                            lnkbtn_StylePre.Text = gv_Prod_ManPower.MasterTableView.Items[i][s[j].ToString()].Text;
                            gv_Prod_ManPower.Items[i][s[j].ToString()].Controls.Add(lnkbtn_StylePre);

                        }
                        //break;
                    }
                }

                ViewState["StylePer"] = ds.Tables[2];


            }
            else
            {
                tbl_NoRecords.Visible = true;
                gv_Prod_ManPower.Visible = false;
                td_3.Visible = false;
            }
        }
        catch
        {
        }
    }

    public void AddNewRows(DataTable dt, DataTable dt2, DataTable dt3)
    {
        int TotalManPower = 0;
        int TotProd = 0;
        int Count = 0;
        try
        {


            //DataRow dr = dt.NewRow();
            //dr["descrip2"] = "Name of Supervisor";
            //dt.Rows.InsertAt(dr, 1);

            DataRow dr_TtlManPower = dt.NewRow();

            #region Add Total man Power
            #region Set Initial Value To Cells
            try
            {
                dr_TtlManPower["descrip2"] = "   <Span style='font-weight:bold'>Total Manpower</Span>   ";
            }
            catch
            {
            }
            try
            { dr_TtlManPower["col1"] = "0"; }
            catch
            {
            }
            try
            { dr_TtlManPower["col2"] = "0"; }
            catch
            {
            }
            try
            { dr_TtlManPower["col3"] = "0"; }
            catch
            {
            }
            try
            { dr_TtlManPower["col4"] = "0"; }
            catch
            {
            }
            try
            { dr_TtlManPower["col5"] = "0"; }
            catch
            {
            }
            try
            { dr_TtlManPower["col6"] = "0"; }
            catch
            {
            }
            try
            { dr_TtlManPower["col7"] = "0"; }
            catch
            {
            }
            try
            { dr_TtlManPower["col8"] = "0"; }
            catch
            {
            }
            try
            { dr_TtlManPower["col9"] = "0"; }
            catch
            {
            }
            try
            { dr_TtlManPower["col10"] = "0"; }
            catch
            {
            }
            try
            { dr_TtlManPower["col11"] = "0"; }
            catch
            {
            }
            try
            { dr_TtlManPower["col12"] = "0"; }
            catch
            {
            }
            try
            { dr_TtlManPower["col13"] = "0"; }
            catch
            {
            }
            try
            { dr_TtlManPower["col14"] = "0"; }
            catch
            {
            }
            try
            { dr_TtlManPower["col15"] = "0"; }
            catch
            {
            }
            try
            { dr_TtlManPower["col16"] = "0"; }
            catch
            {
            }
            try
            { dr_TtlManPower["col17"] = "0"; }
            catch
            {
            }
            try
            { dr_TtlManPower["col18"] = "0"; }
            catch
            {
            }
            try
            { dr_TtlManPower["col19"] = "0"; }
            catch
            {
            }
            try
            { dr_TtlManPower["col20"] = "0"; }
            catch
            {
            }
            try
            { dr_TtlManPower["col21"] = "0"; }
            catch
            {
            }
            try
            { dr_TtlManPower["col22"] = "0"; }
            catch
            {
            }
            try
            { dr_TtlManPower["col23"] = "0"; }
            catch
            {
            }
            try
            { dr_TtlManPower["col24"] = "0"; }
            catch
            {
            }
            try
            { dr_TtlManPower["col25"] = "0"; }
            catch
            {
            }
            try
            { dr_TtlManPower["col26"] = "0"; }
            catch
            {
            }
            try
            { dr_TtlManPower["col27"] = "0"; }
            catch
            {
            }
            try
            { dr_TtlManPower["col28"] = "0"; }
            catch
            {
            }
            try
            {
                dr_TtlManPower["Total"] = "0";
            }
            catch
            {
            }
            #endregion
            dt.Rows.InsertAt(dr_TtlManPower, dt.Rows.Count);
            int index = 0;
            Count = dt.Rows.Count;
            for (int i = 1; i < Count - 1; i++)
            {
                string First_ColVal = dt.Rows[i]["descrip2"].ToString();
                //if (First_ColVal != "Total Prod." && First_ColVal != "STYLES" && First_ColVal != "Target Qty" && First_ColVal != "Name of Supervisor" && First_ColVal != "Lines" && First_ColVal != "Machines/Line" && First_ColVal != "Working Hours" && First_ColVal != "Consumable Cost" && First_ColVal != "Styles" && First_ColVal != "WORKING HOURS(OT)" && First_ColVal != "SAM" && First_ColVal != "TARGET EFF%" && First_ColVal != "TARGET PCS" && First_ColVal != "ACTUAL EFF%")
                if (dt.Rows[i]["ManPower"].ToString() == "1")
                {
                    index = index + 1;
                    #region set Total Manpoer row values
                    dt.Rows[i]["descrip2"] = index.ToString() + ".  " + dt.Rows[i]["descrip2"].ToString();
                    try
                    {
                        dt.Rows[Count - 1]["col1"] = (Convert.ToInt32(dt.Rows[Count - 1]["col1"]) + Convert.ToInt32(dt.Rows[i]["col1"])).ToString();
                    }
                    catch
                    {
                    } try
                    {
                        dt.Rows[Count - 1]["col2"] = (Convert.ToInt32(dt.Rows[Count - 1]["col2"]) + Convert.ToInt32(dt.Rows[i]["col2"])).ToString();
                    }
                    catch
                    {
                    } try
                    {
                        dt.Rows[Count - 1]["col3"] = (Convert.ToInt32(dt.Rows[Count - 1]["col3"]) + Convert.ToInt32(dt.Rows[i]["col3"])).ToString();
                    }
                    catch
                    {
                    } try
                    {
                        dt.Rows[Count - 1]["col4"] = (Convert.ToInt32(dt.Rows[Count - 1]["col4"]) + Convert.ToInt32(dt.Rows[i]["col4"])).ToString();
                    }
                    catch
                    {
                    } try
                    {
                        dt.Rows[Count - 1]["col5"] = (Convert.ToInt32(dt.Rows[Count - 1]["col5"]) + Convert.ToInt32(dt.Rows[i]["col5"])).ToString();
                    }
                    catch
                    {
                    } try
                    {
                        dt.Rows[Count - 1]["col6"] = (Convert.ToInt32(dt.Rows[Count - 1]["col6"]) + Convert.ToInt32(dt.Rows[i]["col6"])).ToString();
                    }
                    catch
                    {
                    } try
                    {
                        dt.Rows[Count - 1]["col7"] = (Convert.ToInt32(dt.Rows[Count - 1]["col7"]) + Convert.ToInt32(dt.Rows[i]["col7"])).ToString();
                    }
                    catch
                    {
                    } try
                    {
                        dt.Rows[Count - 1]["col8"] = (Convert.ToInt32(dt.Rows[Count - 1]["col8"]) + Convert.ToInt32(dt.Rows[i]["col8"])).ToString();
                    }
                    catch
                    {
                    } try
                    {
                        dt.Rows[Count - 1]["col9"] = (Convert.ToInt32(dt.Rows[Count - 1]["col9"]) + Convert.ToInt32(dt.Rows[i]["col9"])).ToString();
                    }
                    catch
                    {
                    } try
                    {
                        dt.Rows[Count - 1]["col10"] = (Convert.ToInt32(dt.Rows[Count - 1]["col10"]) + Convert.ToInt32(dt.Rows[i]["col10"])).ToString();
                    }
                    catch
                    {
                    } try
                    {
                        dt.Rows[Count - 1]["col11"] = (Convert.ToInt32(dt.Rows[Count - 1]["col11"]) + Convert.ToInt32(dt.Rows[i]["col11"])).ToString();
                    }
                    catch
                    {
                    } try
                    {
                        dt.Rows[Count - 1]["col12"] = (Convert.ToInt32(dt.Rows[Count - 1]["col12"]) + Convert.ToInt32(dt.Rows[i]["col12"])).ToString();
                    }
                    catch
                    {
                    } try
                    {
                        dt.Rows[Count - 1]["col13"] = (Convert.ToInt32(dt.Rows[Count - 1]["col13"]) + Convert.ToInt32(dt.Rows[i]["col13"])).ToString();
                    }
                    catch
                    {
                    } try
                    {
                        dt.Rows[Count - 1]["col14"] = (Convert.ToInt32(dt.Rows[Count - 1]["col14"]) + Convert.ToInt32(dt.Rows[i]["col14"])).ToString();
                    }
                    catch
                    {
                    } try
                    {
                        dt.Rows[Count - 1]["col15"] = (Convert.ToInt32(dt.Rows[Count - 1]["col15"]) + Convert.ToInt32(dt.Rows[i]["col15"])).ToString();
                    }
                    catch
                    {
                    } try
                    {
                        dt.Rows[Count - 1]["col16"] = (Convert.ToInt32(dt.Rows[Count - 1]["col16"]) + Convert.ToInt32(dt.Rows[i]["col16"])).ToString();
                    }
                    catch
                    {
                    } try
                    {
                        dt.Rows[Count - 1]["col17"] = (Convert.ToInt32(dt.Rows[Count - 1]["col17"]) + Convert.ToInt32(dt.Rows[i]["col17"])).ToString();
                    }
                    catch
                    {
                    } try
                    {
                        dt.Rows[Count - 1]["col18"] = (Convert.ToInt32(dt.Rows[Count - 1]["col18"]) + Convert.ToInt32(dt.Rows[i]["col18"])).ToString();
                    }
                    catch
                    {
                    } try
                    {
                        dt.Rows[Count - 1]["col19"] = (Convert.ToInt32(dt.Rows[Count - 1]["col19"]) + Convert.ToInt32(dt.Rows[i]["col19"])).ToString();
                    }
                    catch
                    {
                    } try
                    {
                        dt.Rows[Count - 1]["col20"] = (Convert.ToInt32(dt.Rows[Count - 1]["col20"]) + Convert.ToInt32(dt.Rows[i]["col20"])).ToString();
                    }
                    catch
                    {
                    } try
                    {
                        dt.Rows[Count - 1]["col21"] = (Convert.ToInt32(dt.Rows[Count - 1]["col21"]) + Convert.ToInt32(dt.Rows[i]["col21"])).ToString();
                    }
                    catch
                    {
                    } try
                    {
                        dt.Rows[Count - 1]["col22"] = (Convert.ToInt32(dt.Rows[Count - 1]["col22"]) + Convert.ToInt32(dt.Rows[i]["col22"])).ToString();
                    }
                    catch
                    {
                    } try
                    {
                        dt.Rows[Count - 1]["col23"] = (Convert.ToInt32(dt.Rows[Count - 1]["col23"]) + Convert.ToInt32(dt.Rows[i]["col23"])).ToString();
                    }
                    catch
                    {
                    } try
                    {
                        dt.Rows[Count - 1]["col24"] = (Convert.ToInt32(dt.Rows[Count - 1]["col24"]) + Convert.ToInt32(dt.Rows[i]["col24"])).ToString();
                    }
                    catch
                    {
                    } try
                    {
                        dt.Rows[Count - 1]["col25"] = (Convert.ToInt32(dt.Rows[Count - 1]["col25"]) + Convert.ToInt32(dt.Rows[i]["col25"])).ToString();
                    }
                    catch
                    {
                    } try
                    {
                        dt.Rows[Count - 1]["col26"] = (Convert.ToInt32(dt.Rows[Count - 1]["col26"]) + Convert.ToInt32(dt.Rows[i]["col26"])).ToString();
                    }
                    catch
                    {
                    } try
                    {
                        dt.Rows[Count - 1]["col27"] = (Convert.ToInt32(dt.Rows[Count - 1]["col27"]) + Convert.ToInt32(dt.Rows[i]["col27"])).ToString();
                    }
                    catch
                    {
                    } try
                    {
                        dt.Rows[Count - 1]["col28"] = (Convert.ToInt32(dt.Rows[Count - 1]["col28"]) + Convert.ToInt32(dt.Rows[i]["col28"])).ToString();
                    }
                    catch
                    {
                    } try
                    {
                        dt.Rows[Count - 1]["Total"] = (Convert.ToInt32(dt.Rows[Count - 1]["Total"]) + Convert.ToInt32(dt.Rows[i]["Total"])).ToString();
                    }
                    catch
                    {
                    }
                    #endregion
                }
                else
                {
                    dt.Rows[i]["descrip2"] = "<Span style='font-weight:bold;'>" + dt.Rows[i]["descrip2"].ToString() + "</Span>";
                }

                if (dt.Rows[i]["descrip2"].ToString().Trim().ToUpper() == "<Span style='font-weight:bold;'>TOTAL PROD.</Span>".Trim().ToUpper())
                {

                    try
                    {
                        TotProd = Convert.ToInt32(dt.Rows[i]["col1"]);
                    }
                    catch
                    {
                    } try
                    {
                        TotProd = TotProd + Convert.ToInt32(dt.Rows[i]["col2"]);
                    }
                    catch
                    {
                    } try
                    {
                        TotProd = TotProd + Convert.ToInt32(dt.Rows[i]["col3"]);
                    }
                    catch
                    {
                    } try
                    {
                        TotProd = TotProd + Convert.ToInt32(dt.Rows[i]["col4"]);
                    }
                    catch
                    {
                    } try
                    {
                        TotProd = TotProd + Convert.ToInt32(dt.Rows[i]["col5"]);
                    }
                    catch
                    {
                    } try
                    {
                        TotProd = TotProd + Convert.ToInt32(dt.Rows[i]["col6"]);
                    }
                    catch
                    {
                    } try
                    {
                        TotProd = TotProd + Convert.ToInt32(dt.Rows[i]["col7"]);
                    }
                    catch
                    {
                    } try
                    {
                        TotProd = TotProd + Convert.ToInt32(dt.Rows[i]["col8"]);
                    }
                    catch
                    {
                    } try
                    {
                        TotProd = TotProd + Convert.ToInt32(dt.Rows[i]["col9"]);
                    }
                    catch
                    {
                    } try
                    {
                        TotProd = TotProd + Convert.ToInt32(dt.Rows[i]["col10"]);
                    }
                    catch
                    {
                    } try
                    {
                        TotProd = TotProd + Convert.ToInt32(dt.Rows[i]["col11"]);
                    }
                    catch
                    {
                    } try
                    {
                        TotProd = TotProd + Convert.ToInt32(dt.Rows[i]["col12"]);
                    }
                    catch
                    {
                    } try
                    {
                        TotProd = TotProd + Convert.ToInt32(dt.Rows[i]["col13"]);
                    }
                    catch
                    {
                    } try
                    {
                        TotProd = TotProd + Convert.ToInt32(dt.Rows[i]["col14"]);
                    }
                    catch
                    {
                    } try
                    {
                        TotProd = TotProd + Convert.ToInt32(dt.Rows[i]["col15"]);
                    }
                    catch
                    {
                    } try
                    {
                        TotProd = TotProd + Convert.ToInt32(dt.Rows[i]["col16"]);
                    }
                    catch
                    {
                    } try
                    {
                        TotProd = TotProd + Convert.ToInt32(dt.Rows[i]["col17"]);
                    }
                    catch
                    {
                    } try
                    {
                        TotProd = TotProd + Convert.ToInt32(dt.Rows[i]["col18"]);
                    }
                    catch
                    {
                    } try
                    {
                        TotProd = TotProd + Convert.ToInt32(dt.Rows[i]["col19"]);
                    }
                    catch
                    {
                    } try
                    {
                        TotProd = TotProd + Convert.ToInt32(dt.Rows[i]["col20"]);
                    }
                    catch
                    {
                    } try
                    {
                        TotProd = TotProd + Convert.ToInt32(dt.Rows[i]["col21"]);
                    }
                    catch
                    {
                    } try
                    {
                        TotProd = TotProd + Convert.ToInt32(dt.Rows[i]["col22"]);
                    }
                    catch
                    {
                    } try
                    {
                        TotProd = TotProd + Convert.ToInt32(dt.Rows[i]["col23"]);
                    }
                    catch
                    {
                    } try
                    {
                        TotProd = TotProd + Convert.ToInt32(dt.Rows[i]["col24"]);
                    }
                    catch
                    {
                    } try
                    {
                        TotProd = TotProd + Convert.ToInt32(dt.Rows[i]["col25"]);
                    }
                    catch
                    {
                    } try
                    {
                        TotProd = TotProd + Convert.ToInt32(dt.Rows[i]["col26"]);
                    }
                    catch
                    {
                    } try
                    {
                        TotProd = TotProd + Convert.ToInt32(dt.Rows[i]["col27"]);
                    }
                    catch
                    {
                    } try
                    {
                        TotProd = TotProd + Convert.ToInt32(dt.Rows[i]["col28"]);
                    }
                    catch
                    {
                    }


                    dt.Rows[i]["Total"] = TotProd;
                }

            }

            dt.Rows[0]["descrip2"] = "<Span style='font-weight:bold;'>" + dt.Rows[0]["descrip2"].ToString() + "</Span>";
            dt.Rows[1]["descrip2"] = "<Span style='font-weight:bold;'>" + dt.Rows[1]["descrip2"].ToString() + "</Span>";
            #endregion

            #region Set Total Man Power
            try
            {

                try
                {
                    TotalManPower += Convert.ToInt32(dt.Rows[Count - 1]["col1"]);
                }
                catch { }
                try
                {
                    TotalManPower += Convert.ToInt32(dt.Rows[Count - 1]["col2"]);
                }
                catch { }
                try
                {
                    TotalManPower += Convert.ToInt32(dt.Rows[Count - 1]["col3"]);
                }
                catch { }
                try
                {
                    TotalManPower += Convert.ToInt32(dt.Rows[Count - 1]["col4"]);
                }
                catch { }
                try
                {
                    TotalManPower += Convert.ToInt32(dt.Rows[Count - 1]["col5"]);
                }
                catch { }
                try
                {
                    TotalManPower += Convert.ToInt32(dt.Rows[Count - 1]["col6"]);
                }
                catch { }
                try
                {
                    TotalManPower += Convert.ToInt32(dt.Rows[Count - 1]["col7"]);
                }
                catch { }
                try
                {
                    TotalManPower += Convert.ToInt32(dt.Rows[Count - 1]["col8"]);
                }
                catch { }
                try
                {
                    TotalManPower += Convert.ToInt32(dt.Rows[Count - 1]["col9"]);
                }
                catch { }
                try
                {
                    TotalManPower += Convert.ToInt32(dt.Rows[Count - 1]["col10"]);
                }
                catch { }
                try
                {
                    TotalManPower += Convert.ToInt32(dt.Rows[Count - 1]["col11"]);
                }
                catch { }
                try
                {
                    TotalManPower += Convert.ToInt32(dt.Rows[Count - 1]["col12"]);
                }
                catch { }
                try
                {
                    TotalManPower += Convert.ToInt32(dt.Rows[Count - 1]["col13"]);
                }
                catch { }
                try
                {
                    TotalManPower += Convert.ToInt32(dt.Rows[Count - 1]["col14"]);
                }
                catch { }
                try
                {
                    TotalManPower += Convert.ToInt32(dt.Rows[Count - 1]["col15"]);
                }
                catch { }
                try
                {
                    TotalManPower += Convert.ToInt32(dt.Rows[Count - 1]["col16"]);
                }
                catch { }
                try
                {
                    TotalManPower += Convert.ToInt32(dt.Rows[Count - 1]["col17"]);
                }
                catch { }
                try
                {
                    TotalManPower += Convert.ToInt32(dt.Rows[Count - 1]["col18"]);
                }
                catch { }
                try
                {
                    TotalManPower += Convert.ToInt32(dt.Rows[Count - 1]["col19"]);
                }
                catch
                { }
                try
                {
                    TotalManPower += Convert.ToInt32(dt.Rows[Count - 1]["col20"]);
                }
                catch { }
                try
                {
                    TotalManPower += Convert.ToInt32(dt.Rows[Count - 1]["col21"]);
                }
                catch { }
                try
                {
                    TotalManPower += Convert.ToInt32(dt.Rows[Count - 1]["col22"]);
                }
                catch { }
                try
                {
                    TotalManPower += Convert.ToInt32(dt.Rows[Count - 1]["col23"]);
                }
                catch { }
                try
                {
                    TotalManPower += Convert.ToInt32(dt.Rows[Count - 1]["col24"]);
                }
                catch { }
                try
                {
                    TotalManPower += Convert.ToInt32(dt.Rows[Count - 1]["col25"]);
                }
                catch { }
                try
                {
                    TotalManPower += Convert.ToInt32(dt.Rows[Count - 1]["col26"]);
                }
                catch { }
                try
                {
                    TotalManPower += Convert.ToInt32(dt.Rows[Count - 1]["col27"]);
                }
                catch { }
                try
                {
                    TotalManPower += Convert.ToInt32(dt.Rows[Count - 1]["col28"]);
                }
                catch { }
            }
            catch
            {
            }
            lblTotalManPower.Text = TotalManPower.ToString();
            #endregion

            DataRow dr_LineCost = dt.NewRow();
            DataRow dr_FixedCost = dt.NewRow();
            DataRow dr_AvgCost = dt.NewRow();
            DataRow dr_OtherCost = dt.NewRow();
            DataRow dr_Total = dt.NewRow();
            DataRow dr_Narration = dt.NewRow();
            DataRow dr_TotalAvgCost = dt.NewRow();
            #region Add Line Cost, Fixed Cost, Avg Cost & Style Percentage

            dr_LineCost["descrip2"] = "  <Span style='font-weight:bold;'>Line Cost</Span>  ";
            dt.Rows.InsertAt(dr_LineCost, dt.Rows.Count);

            dr_FixedCost["descrip2"] = "  <Span style='font-weight:bold;'>Addl. Fixed Cost On Line</Span>  ";
            dt.Rows.InsertAt(dr_FixedCost, dt.Rows.Count);

            dr_OtherCost["descrip2"] = "  <Span style='font-weight:bold;'>Others Cost</Span>  ";
            dt.Rows.InsertAt(dr_OtherCost, dt.Rows.Count);


            dr_Total["descrip2"] = "  <Span style='font-weight:bold;'>Total</Span>  ";
            dt.Rows.InsertAt(dr_Total, dt.Rows.Count);

            dr_AvgCost["descrip2"] = " <Span style='font-weight:bold;'>Avg. Cost Per Garment</Span> ";
            dt.Rows.InsertAt(dr_AvgCost, dt.Rows.Count);

            //   dr_Narration["descrip2"] = "  <Span style='font-weight:bold;'>" + dt2.Rows[0]["Narration"].ToString() + "</Span>  ";
            dt.Rows.InsertAt(dr_Narration, dt.Rows.Count);

            dr_TotalAvgCost["descrip2"] = " <Span style='font-weight:bold;'>Total Avg. Cost Per Garment</Span> ";
            dt.Rows.InsertAt(dr_TotalAvgCost, dt.Rows.Count);


            Count = dt.Rows.Count;
            decimal LineCost = 0;
            decimal FixedAmount = 0;
            decimal FixedCost = 0;
            decimal TotalProd = 0;
            decimal PCSWiseCost = 0;
            decimal OtherCost = 0;
            //  decimal FixedCost = 0;
            for (int i = 1; i < dt.Columns.Count; i++)
            {
                #region set Line Cost, Fixed Cost & Avg Cost
                try
                {
                    //Adding Line Cost, Fixed Cost & Avg Cost
                    for (int k = 0; k < dt2.Rows.Count; k++)
                    {
                        if (dt.Rows[0][i].ToString().ToUpper() == dt2.Rows[k]["Line_no"].ToString().ToUpper())
                        {
                            LineCost += Convert.ToDecimal(dt2.Rows[k]["LineCost"]);
                            dt.Rows[Count - 7][i] = dt2.Rows[k]["LineCost"].ToString();//Line Cost

                            FixedAmount += Convert.ToDecimal(dt2.Rows[k]["Fixed_Amount"]);
                            dt.Rows[Count - 6][i] = dt2.Rows[k]["Fixed_Amount"].ToString();//Fixed Cost  

                            OtherCost += Convert.ToDecimal(dt2.Rows[k]["OtherCost"]);
                            dt.Rows[Count - 5][i] = Convert.ToDecimal(dt2.Rows[k]["OtherCost"]).ToString("######.00");//Fixed Cost

                            dt.Rows[Count - 4][i] = (Convert.ToDecimal(dt2.Rows[k]["LineCost"]) + Convert.ToDecimal(dt2.Rows[k]["Fixed_Amount"]) + Convert.ToDecimal(dt2.Rows[k]["OtherCost"])).ToString();//Total Cost  
                            //  OtherCost = (LineCost + FixedCost);
                            //  dt.Rows[Count - 2][i] = (OtherCost).ToString();//Total Cost  

                            TotalProd += Convert.ToDecimal(dt2.Rows[k]["ProdQty"]);
                            dt.Rows[Count - 3][i] = ((Convert.ToDecimal(dt2.Rows[k]["LineCost"]) + Convert.ToDecimal(dt2.Rows[k]["Fixed_Amount"]) + Convert.ToDecimal(dt2.Rows[k]["OtherCost"])) / Convert.ToInt32(dt2.Rows[k]["ProdQty"])).ToString("######.##");// Avg Cost
                            if (Convert.ToDecimal(dt2.Rows[k]["FixedCost"]) > 0)
                            {
                                FixedCost = Convert.ToDecimal(dt2.Rows[k]["FixedCost"].ToString());
                                dr_Narration["descrip2"] = "  <Span style='font-weight:bold;'>Finishing Fixed Cost</Span>  ";
                            }
                            break;
                        }
                    }
                    // Adding Line Cost, Fixed Cost & Avg Cost in last column
                    if (dt.Rows[0][i].ToString() == "")
                    {
                        dt.Rows[Count - 7][i] = "<Span style='font-weight:bold;'>" + (Math.Round(LineCost)).ToString() + "</Span>";
                        dt.Rows[Count - 6][i] = "<Span style='font-weight:bold;'>" + (Math.Round(FixedAmount)).ToString() + "</Span>";
                        dt.Rows[Count - 5][i] = "<Span style='font-weight:bold;'>" + Math.Round(OtherCost).ToString() + "</Span>";//Other Cost  
                        dt.Rows[Count - 4][i] = "<Span style='font-weight:bold;'>" + (Math.Round(((LineCost + FixedAmount + OtherCost)), 2)).ToString("######.##") + "</Span>";//Total Cost  

                         OtherCost = ((LineCost + FixedAmount + OtherCost) / TotalProd);
                        dt.Rows[Count - 3][i] = "<Span style='font-weight:bold;'>" + Math.Round(OtherCost).ToString("######.##") + "</Span>";//Total Avg Cost 
                        //dt.Rows[Count - 1][i] = "<Span style='font-weight:bold;'>" + (Math.Round(((LineCost + FixedCost) / TotalProd) + OtherCost, 2)).ToString("######.##") + "</Span>"; 
                        if (FixedCost > 0)
                            dt.Rows[Count - 2][i] = "<Span style='font-weight:bold;'>" + Math.Round(FixedCost).ToString("######.##") + "</Span>";

                        OtherCost = (OtherCost + Convert.ToDecimal(dt2.Rows[0]["FixedCost"]));

                        lbl_CosrPErPCS.Text = (Math.Round(((LineCost + FixedAmount + OtherCost) / TotalProd), 2)).ToString();
                        lbl_FixedCostPerPCS.Text = Math.Round(PCSWiseCost, 2).ToString();
                        lbl_TotalCostPerPCS.Text = Math.Round(Convert.ToDecimal(lbl_CosrPErPCS.Text) + Convert.ToDecimal(lbl_FixedCostPerPCS.Text), 2).ToString("######.00");

                        dt.Rows[Count - 1][i] = "<Span style='font-weight:bold;'>" + Math.Round(OtherCost).ToString("######.##") + "</Span>";

                        dt.Rows[0][i] = "<Span style='font-weight:bold;'>Total</Span>";

                    }
                }
                catch
                {
                }
                #endregion

                //#region set Style Percentage
                //try
                //{

                //    //Adding Style Percentage
                //    for (int l = 0; l < dt3.Rows.Count; l++)
                //    {
                //        if (dt.Rows[0][i].ToString().ToUpper() == dt3.Rows[l]["Line_no"].ToString().ToUpper())
                //        {

                //            dt.Rows[Count - 5][i] = dt3.Rows[l]["Time_Percent"].ToString();//Style Percentage                      

                //            break;
                //        }
                //        // dt.Rows[Count - 5][i] = "0%";

                //    }
                //}
                //catch
                //{
                //}
                //#endregion
            }
            #endregion


        }
        catch
        {
        }
    }

    protected void gv_Prod_ManPower_ColumnCreated(object sender, Telerik.Web.UI.GridColumnCreatedEventArgs e)
    {
        try
        {
            GridColumn column = e.Column as GridColumn;
            //if (column.DataType == typeof(int) || column.DataType == typeof(decimal) || column.DataType == typeof(float) || column.DataType == typeof(double) || column.DataType == typeof(Int32))
            if (column.HeaderText != "descrip2")
            {
                column.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
                column.ItemStyle.Width = 55;
                column.ItemStyle.BorderStyle = BorderStyle.Solid;
                column.ItemStyle.BorderColor = System.Drawing.Color.Black;
                w += (int)column.ItemStyle.Width.Value;
            }
            else
            {
                column.ItemStyle.HorizontalAlign = HorizontalAlign.Left;
                column.ItemStyle.Width = 200;
                column.ItemStyle.BorderStyle = BorderStyle.Solid;
                column.ItemStyle.BorderColor = System.Drawing.Color.Black;
                w += (int)column.ItemStyle.Width.Value;
            }
        }
        catch
        {
        }
    }

    protected void gv_Prod_ManPower_ItemDataBound(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            if (e.Item.ItemIndex == 0)
            {

            }
        }
    }

    protected void gv_Prod_ManPower_ItemCommand(object source, GridCommandEventArgs e)
    {
        if (e.CommandName == "StylePer")
        {
            string[] s = e.CommandArgument.ToString().Split(',');
            RadGrid_StylePer.DataSource = ((DataTable)ViewState["StylePer"]).Select("Line_no='" + s[0].ToString() + "'");
            RadGrid_StylePer.DataBind();
            ModalPopupExtender1.Show();
        }
    }
    public void BindDeptDropDown()
    {
        try
        {
            string str = "Select Distinct Shift  from  [Linker].dbo.IE_Cst  Where Dt = '" + lbl_Date.Text + "' ";
            str += "And  case when isnull([Type],'') = '' then Dept else Dept  + ' ('+[Type] + ')' end = '" + lbl_Dept.Text + "' AND   COMPCD ='" + lbl_Permises.Text + "'  ";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            if (dt.Rows.Count > 0)
            {
                DDLShift.DataSource = dt;
                DDLShift.DataTextField = "Shift";
                DDLShift.DataValueField = "Shift";
                DDLShift.DataBind();
                DDLShift.SelectedIndex = 0;
                BindGrid();
            }
        }
        catch { }
    }
    protected void DDLShift_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindGrid();
    }
}