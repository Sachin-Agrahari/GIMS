using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.draw;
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

public partial class Production_Report_DOPReport_DOP_Mail : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        var ShowHTML = "0"; var Shift = "";
        if (Request.QueryString["DDate"] != null)
        {
            var PlanDate = Request.QueryString["DDate"].ToString();
            var CompCode = "";
            if (Request.QueryString["CompCode"] != null)
                CompCode = Request.QueryString["CompCode"].ToString();

            if (Request.QueryString["ShowHTML"] != null)
                ShowHTML = Request.QueryString["CompCode"].ToString();

            if (Request.QueryString["Shift"] != null)
                Shift = Request.QueryString["Shift"].ToString();

            if (ShowHTML == "0")
            {
                string str = "Sp_StyleIEPlan_Data_New_new '1','" + CompCode + "','" + PlanDate + "','" + PlanDate + "',''";
                //   DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
                SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
                SqlConnectionStringBuilder connectionStringBuilder = new SqlConnectionStringBuilder(connection.ConnectionString);
                DataSet ds = new DataSet();
                connectionStringBuilder.ConnectTimeout = 0;
                connection.ConnectionString = connectionStringBuilder.ConnectionString;
                //connection.Open();
                SqlCommand command = new SqlCommand(str, connection);
                command.CommandType = CommandType.Text;
                command.CommandTimeout = connection.ConnectionTimeout;
                SqlDataAdapter da = new SqlDataAdapter(command);
                //command.ExecuteNonQuery();            
                //  connection.Close();                  
                da.Fill(ds);

                DataView Dv = ds.Tables[0].DefaultView;
                DataView view = new DataView(ds.Tables[0]);
                DataTable distinctValues = view.ToTable(true, "F_Name");
                foreach (DataRow row in distinctValues.Rows)
                {
                    Dv.RowFilter = " F_Name = '" + row["F_Name"].ToString() + "' ";
                    GeneratePDF(PlanDate, Dv.ToTable(), row["F_Name"].ToString());
                }
            }
            else
            {
                ltrReport.Text = Production_Report_DOPReport_Default.BindReport("1", CompCode, PlanDate, PlanDate, "", "Sewing", Shift,"");
            }
        }

    }

    void GeneratePDF(string PlanDate, DataTable ds, string fileName)
    {

        try
        {

            Font FontHeaderTop = FontFactory.GetFont("Calibri", 11, Font.BOLD, BaseColor.BLACK);
            Font times = FontFactory.GetFont("Calibri", 9, Font.NORMAL);
            Font timesRed = FontFactory.GetFont("Calibri", 9, Font.NORMAL, BaseColor.RED);
            Font timesGreen = FontFactory.GetFont("Calibri", 9, Font.NORMAL, BaseColor.DARK_GRAY);

            PdfPTable tableHeader = new PdfPTable(4);
            tableHeader.TotalWidth = 780f;
            tableHeader.LockedWidth = true;
            tableHeader.SetWidths(new float[4] { 4f, 4f, 4f, 4f });


            PdfPTable table = new PdfPTable(23);

            table.TotalWidth = 780f;
            table.LockedWidth = true;
            //  table.DefaultCell.Border = Rectangle.NO_BORDER;
            //  table.DefaultCell.Padding = 10;



            table.DefaultCell.Phrase = new Phrase() { Font = times };

            table.SetWidths(new float[23] { .6f, 1.2f, 1f, 1.6f, 0.8f, 1f, 1.3f, 0.7f, 0.9f, 0.9f, 0.8f, 0.8f, 1.1f, 1, 1, 1, 1.3f, 1.3f, 1.3f, 1.3f, 1.3f, 1.3f, 1.8f });//

            table.HeaderRows = 1;

            Font FontHeader = FontFactory.GetFont("Calibri", 8, Font.BOLD, BaseColor.BLACK);
            table.SpacingBefore = 10;

            PdfPCell H1 = new PdfPCell(new Phrase("", FontHeader));
            H1.BackgroundColor = BaseColor.LIGHT_GRAY;
            H1.PaddingLeft = 3;
            table.AddCell(H1);

            //PdfPCell H2 = new PdfPCell(new Phrase("Factory", FontHeader));
            //H2.BackgroundColor = BaseColor.LIGHT_GRAY;
            //H2.PaddingLeft = 5;
            //table.AddCell(H2);

            PdfPCell H3 = new PdfPCell(new Phrase("Line", FontHeader));
            H3.BackgroundColor = BaseColor.LIGHT_GRAY;
            H3.PaddingLeft = 3;
            table.AddCell(H3);

            H3 = new PdfPCell(new Phrase("%", FontHeader));
            H3.BackgroundColor = BaseColor.LIGHT_GRAY;
            H3.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            H3.PaddingRight = 3;
            table.AddCell(H3);

            PdfPCell H4 = new PdfPCell(new Phrase("Style", FontHeader));
            H4.BackgroundColor = BaseColor.LIGHT_GRAY;
            H4.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
            H4.PaddingLeft = 10;
            H4.PaddingRight = 10;
            table.AddCell(H4);

            PdfPCell H5 = new PdfPCell(new Phrase("Plan Days", FontHeader));
            H5.BackgroundColor = BaseColor.LIGHT_GRAY;
            H5.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            H5.PaddingRight = 3;
            table.AddCell(H5);

            H5 = new PdfPCell(new Phrase("Plan PCS", FontHeader));
            H5.BackgroundColor = BaseColor.LIGHT_GRAY;
            H5.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            H5.PaddingRight = 5;
            table.AddCell(H5);

            H5 = new PdfPCell(new Phrase("Load Dt", FontHeader));
            H5.BackgroundColor = BaseColor.LIGHT_GRAY;
            H5.PaddingLeft = 5;
            table.AddCell(H5);

            H5 = new PdfPCell(new Phrase("Day", FontHeader));
            H5.BackgroundColor = BaseColor.LIGHT_GRAY;
            H5.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            H5.PaddingRight = 3;
            table.AddCell(H5);


            H5 = new PdfPCell(new Phrase("SAM", FontHeader));
            H5.BackgroundColor = BaseColor.LIGHT_GRAY;
            H5.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            H5.PaddingRight = 5;
            table.AddCell(H5);

            H5 = new PdfPCell(new Phrase("Work Hours", FontHeader));
            H5.BackgroundColor = BaseColor.LIGHT_GRAY;
            H5.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            H5.PaddingRight = 3;
            table.AddCell(H5);

            H5 = new PdfPCell(new Phrase("Plan OP", FontHeader));
            H5.BackgroundColor = BaseColor.LIGHT_GRAY;
            H5.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            H5.PaddingRight = 3;
            table.AddCell(H5);

            H5 = new PdfPCell(new Phrase("Act OP", FontHeader));
            H5.BackgroundColor = BaseColor.LIGHT_GRAY;
            H5.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            H5.PaddingRight = 3;
            table.AddCell(H5);

            H5 = new PdfPCell(new Phrase("Line Cost", FontHeader));
            H5.BackgroundColor = BaseColor.LIGHT_GRAY;
            H5.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            H5.PaddingRight = 3;
            table.AddCell(H5);

            H5 = new PdfPCell(new Phrase("Target PCS", FontHeader));
            H5.BackgroundColor = BaseColor.LIGHT_GRAY;
            H5.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            H5.PaddingRight = 2;
            table.AddCell(H5);

            H5 = new PdfPCell(new Phrase("Actual Out Pcs", FontHeader));
            H5.BackgroundColor = BaseColor.LIGHT_GRAY;
            H5.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            H5.PaddingRight = 2;
            table.AddCell(H5);

            H5 = new PdfPCell(new Phrase("Variance", FontHeader));
            H5.BackgroundColor = BaseColor.LIGHT_GRAY;
            H5.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            H5.PaddingRight = 3;
            table.AddCell(H5);

            H5 = new PdfPCell(new Phrase("Revenue", FontHeader));
            H5.BackgroundColor = BaseColor.LIGHT_GRAY;
            H5.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            H5.PaddingRight = 3;
            table.AddCell(H5);

            H5 = new PdfPCell(new Phrase("IE Target Per PCS", FontHeader));
            H5.BackgroundColor = BaseColor.LIGHT_GRAY;
            H5.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            H5.PaddingRight = 2;
            table.AddCell(H5);

            H5 = new PdfPCell(new Phrase("Today Cost Per PCS", FontHeader));
            H5.BackgroundColor = BaseColor.LIGHT_GRAY;
            H5.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            H5.PaddingRight = 2;
            table.AddCell(H5);

            H5 = new PdfPCell(new Phrase("Cumulative Cost Per PCS", FontHeader));
            H5.BackgroundColor = BaseColor.LIGHT_GRAY;
            H5.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            H5.PaddingRight = 2;
            table.AddCell(H5);

            H5 = new PdfPCell(new Phrase("Target Efficiency ", FontHeader));
            H5.BackgroundColor = BaseColor.LIGHT_GRAY;
            H5.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            H5.PaddingRight = 2;
            table.AddCell(H5);

            H5 = new PdfPCell(new Phrase("Actual Efficiency", FontHeader));
            H5.BackgroundColor = BaseColor.LIGHT_GRAY;
            H5.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            H5.PaddingRight = 2;
            table.AddCell(H5);

            H5 = new PdfPCell(new Phrase("Remark", FontHeader));
            H5.BackgroundColor = BaseColor.LIGHT_GRAY;
            H5.PaddingLeft = 5;
            table.AddCell(H5);

            int rowCount = 1;
            decimal TotalPlanQty = 0;
            decimal TotalPlanDays = 0;
            decimal TotalActOP = 0;
            decimal TotalPlanOP = 0;
            decimal TotalTargetPCS = 0;
            decimal TotalActOutPCS = 0;
            decimal TotalTarEff = 0;
            decimal TotalActEff = 0;
            decimal TotalRevenue = 0;
            string Header = "";
            foreach (DataRow dtrow in ds.Rows)
            {
                Header = dtrow["PlanningPer"].ToString();

                TotalPlanQty += Convert.ToDecimal(dtrow["TotalPlanQty"].ToString());
                TotalPlanDays += Convert.ToDecimal(dtrow["PlanDays"].ToString());

                TotalActOP += Convert.ToDecimal(dtrow["Act OP"].ToString());
                TotalPlanOP += Convert.ToDecimal(dtrow["No_Of_Operator"].ToString());
                TotalTargetPCS += Convert.ToDecimal(dtrow["Target @"].ToString());
                TotalActOutPCS += Convert.ToDecimal(dtrow["Out Pcs"].ToString());
                TotalTarEff = Convert.ToDecimal((dtrow["Target_Eff_Shift"].ToString() == "" ? "0" : dtrow["Target_Eff_Shift"].ToString()));
                TotalActEff = Convert.ToDecimal((dtrow["Efficiency_Shift"].ToString() == "" ? "0" : dtrow["Efficiency_Shift"].ToString()));
                TotalRevenue += Convert.ToDecimal((dtrow["Revenue"].ToString() == "" ? "0" : dtrow["Revenue"].ToString()));

                if (rowCount == 1)
                {
                    PdfPCell Row_Header = new PdfPCell(new Phrase(PlanDate, FontHeaderTop));
                    Row_Header.PaddingLeft = 3;
                    Row_Header.Border = Rectangle.NO_BORDER;
                    tableHeader.AddCell(Row_Header);

                    Row_Header = new PdfPCell(new Phrase("Factory : " + dtrow["Premises"].ToString(), FontHeaderTop));
                    Row_Header.PaddingLeft = 3;
                    Row_Header.Border = Rectangle.NO_BORDER;
                    tableHeader.AddCell(Row_Header);

                    Row_Header = new PdfPCell(new Phrase("Planning : " + dtrow["PlanningPer"].ToString() + "%", FontHeaderTop));
                    Row_Header.PaddingLeft = 3;
                    Row_Header.Border = Rectangle.NO_BORDER;
                    tableHeader.AddCell(Row_Header);

                    Row_Header = new PdfPCell(new Phrase("Efficiency : " + dtrow["Efficiency_Shift"].ToString() + "%", FontHeaderTop));
                    Row_Header.PaddingLeft = 3;
                    Row_Header.Border = Rectangle.NO_BORDER;
                    tableHeader.AddCell(Row_Header);
                }

                PdfPCell Row1 = new PdfPCell(new Phrase(rowCount.ToString(), times));
                Row1.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                Row1.PaddingRight = 3;
                Row1.PaddingBottom = 5;
                Row1.PaddingTop = 5;
                table.AddCell(Row1);

                //if (dtrow["UnitRow"].ToString() == "1")
                //{
                //    Row1 = new PdfPCell(new Phrase(dtrow["Premises"].ToString(), times));
                //    Row1.PaddingLeft = 3;
                //    Row1.Rowspan = Convert.ToInt32(dtrow["UnitCount"].ToString());
                //    table.AddCell(Row1);
                //}
                Row1 = new PdfPCell(new Phrase(dtrow["Line_no"].ToString(), times));
                Row1.PaddingLeft = 3;
                table.AddCell(Row1);

                Row1 = new PdfPCell(new Phrase(dtrow["Time_Percent"].ToString(), times));
                Row1.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                Row1.PaddingRight = 3;
                table.AddCell(Row1);

                Row1 = new PdfPCell(new Phrase(dtrow["StyleNo"].ToString(), times));
                Row1.PaddingLeft = 3;
                table.AddCell(Row1);

                Row1 = new PdfPCell(new Phrase(FormatString(dtrow["PlanDays"].ToString()), times));
                Row1.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                Row1.PaddingRight = 3;
                table.AddCell(Row1);

                Row1 = new PdfPCell(new Phrase(FormatString(dtrow["TotalPlanQty"].ToString()), times));
                Row1.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                Row1.PaddingRight = 2;
                table.AddCell(Row1);

                Row1 = new PdfPCell(new Phrase(FormatString(dtrow["LoadDt"].ToString()), times));
                Row1.PaddingLeft = 2;
                table.AddCell(Row1);

                Row1 = new PdfPCell(new Phrase(FormatString(dtrow["Days"].ToString()), times));
                Row1.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                Row1.PaddingRight = 3;
                table.AddCell(Row1);

                Row1 = new PdfPCell(new Phrase(FormatString(Convert.ToSingle(dtrow["SMV"].ToString()).ToString("#####.00")), times));
                Row1.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                Row1.PaddingRight = 3;
                table.AddCell(Row1);

                Row1 = new PdfPCell(new Phrase(FormatString(dtrow["Total_HRS"].ToString()), times));
                Row1.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                Row1.PaddingRight = 3;
                table.AddCell(Row1);

                Row1 = new PdfPCell(new Phrase(FormatString(dtrow["No_Of_Operator"].ToString()), times));
                Row1.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                Row1.PaddingRight = 3;
                table.AddCell(Row1);

                Row1 = new PdfPCell(new Phrase(FormatString(dtrow["Act OP"].ToString()), times));
                Row1.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                Row1.PaddingRight = 3;
                table.AddCell(Row1);



                Row1 = new PdfPCell(new Phrase(FormatString(dtrow["Total Cost"].ToString()), times));
                Row1.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                Row1.PaddingRight = 1;
                table.AddCell(Row1);

                Row1 = new PdfPCell(new Phrase(FormatString(dtrow["Target @"].ToString()), times));
                Row1.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                Row1.PaddingRight = 5;
                table.AddCell(Row1);

                Row1 = new PdfPCell(new Phrase(FormatString(dtrow["Out Pcs"].ToString()), times));
                Row1.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                Row1.PaddingRight = 5;
                table.AddCell(Row1);

                if (ConvertToFloat(dtrow["Target @"].ToString()) > 0 && ConvertToFloat(dtrow["Lost Pcs"].ToString()) != 0)
                {
                    if (ConvertToFloat(dtrow["Lost Pcs"].ToString()) > 0)
                    {
                        Row1 = new PdfPCell(new Phrase("-" + Math.Abs((ConvertToFloat(dtrow["Lost Pcs"].ToString()) < 0 ? 0 : ConvertToFloat(dtrow["Lost Pcs"].ToString()))).ToString("########"), timesRed));
                    }
                    else
                    {
                        Row1 = new PdfPCell(new Phrase(Math.Abs(ConvertToFloat(dtrow["Lost Pcs"].ToString())).ToString("########"), timesGreen));
                    }
                }
                else
                {
                    Row1 = new PdfPCell();
                }
                Row1.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                Row1.PaddingRight = 5;
                table.AddCell(Row1);


                if (ConvertToFloat(dtrow["Revenue"].ToString()) != 0)
                {
                    if (ConvertToFloat(dtrow["Revenue"].ToString()) < 0)
                    {
                        Row1 = new PdfPCell(new Phrase("-" + Math.Abs((ConvertToFloat(dtrow["Revenue"].ToString()) > 0 ? 0 : ConvertToFloat(dtrow["Revenue"].ToString()))).ToString("########"), timesRed));
                    }
                    else
                    {
                        Row1 = new PdfPCell(new Phrase(Math.Abs(ConvertToFloat(dtrow["Revenue"].ToString())).ToString("########"), timesGreen));
                    }
                }
                else
                {
                    Row1 = new PdfPCell();
                }
                Row1.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                Row1.PaddingRight = 5;
                table.AddCell(Row1);


                Row1 = new PdfPCell(new Phrase((FormatString(dtrow["IE_Target"].ToString()) == "" ? "" : Convert.ToSingle(FormatString(dtrow["IE_Target"].ToString())).ToString("#######")), times));
                Row1.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                Row1.PaddingRight = 5;
                table.AddCell(Row1);


                Row1 = new PdfPCell(new Phrase(FormatString(dtrow["TodayCost"].ToString()), times));
                Row1.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                Row1.PaddingRight = 3;
                table.AddCell(Row1);

                Row1 = new PdfPCell(new Phrase(FormatString(dtrow["CumCost"].ToString()), times));
                Row1.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                Row1.PaddingRight = 5;
                table.AddCell(Row1);

                Row1 = new PdfPCell(new Phrase((FormatString(dtrow["Target Eff"].ToString()) == "" ? "" : Convert.ToSingle(FormatString(dtrow["Target Eff"].ToString())).ToString("#######")), times));
                Row1.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                Row1.PaddingRight = 5;
                table.AddCell(Row1);

                Row1 = new PdfPCell(new Phrase((FormatString(dtrow["Efficiency"].ToString()) == "" ? "" : Convert.ToSingle(FormatString(dtrow["Efficiency"].ToString())).ToString("#######")), times));
                Row1.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                Row1.PaddingRight = 3;
                table.AddCell(Row1);

                Row1 = new PdfPCell(new Phrase(FormatString(dtrow["Remark"].ToString()), times));
                Row1.PaddingLeft = 5;
                table.AddCell(Row1);

                if (dtrow["IEShiftRow"].ToString() == dtrow["IEShiftCount"].ToString()
                      && dtrow["Fixed_Count_OP"].ToString() != "0" && dtrow["Fixed_Count_OP"].ToString() != "")
                {
                    TotalActOP += Convert.ToDecimal(dtrow["Fixed_Count_OP"].ToString());

                    Row1 = new PdfPCell(); Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    table.AddCell(Row1);

                    Row1 = new PdfPCell(new Phrase("Fixed", FontHeader));
                    Row1.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                    Row1.PaddingRight = 3;
                    Row1.Colspan = 3;
                    Row1.PaddingTop = 3;
                    Row1.PaddingBottom = 3;
                    Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    table.AddCell(Row1);

                    Row1 = new PdfPCell(); Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    table.AddCell(Row1);
                    Row1 = new PdfPCell(); Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    table.AddCell(Row1);
                    Row1 = new PdfPCell(); Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    table.AddCell(Row1);
                    Row1 = new PdfPCell(); Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    table.AddCell(Row1);
                    Row1 = new PdfPCell(); Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    table.AddCell(Row1);

                    Row1 = new PdfPCell(); Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    table.AddCell(Row1);

                    Row1 = new PdfPCell(); Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    table.AddCell(Row1);

                    Row1 = new PdfPCell(new Phrase(dtrow["Fixed_Count_OP"].ToString(), FontHeader));
                    Row1.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                    Row1.PaddingTop = 3;
                    Row1.PaddingBottom = 3;
                    Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    table.AddCell(Row1);



                    Row1 = new PdfPCell(); Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    table.AddCell(Row1);
                    Row1 = new PdfPCell(); Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    table.AddCell(Row1);
                    Row1 = new PdfPCell(); Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    table.AddCell(Row1);
                    Row1 = new PdfPCell(); Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    table.AddCell(Row1);
                    Row1 = new PdfPCell(); Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    table.AddCell(Row1);
                    Row1 = new PdfPCell(); Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    table.AddCell(Row1);
                    Row1 = new PdfPCell(); Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    table.AddCell(Row1);
                    Row1 = new PdfPCell(); Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    table.AddCell(Row1);
                    Row1 = new PdfPCell(); Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    table.AddCell(Row1);
                    Row1 = new PdfPCell(); Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    table.AddCell(Row1);
                    Row1 = new PdfPCell(); Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    table.AddCell(Row1);
                }

                if (dtrow["IEShiftRow"].ToString() == dtrow["IEShiftCount"].ToString())
                {

                    Row1 = new PdfPCell(); Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    table.AddCell(Row1);

                    Row1 = new PdfPCell(new Phrase("Total", FontHeader));
                    Row1.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                    Row1.PaddingRight = 3;
                    Row1.Colspan = 3;
                    Row1.PaddingTop = 3;
                    Row1.PaddingBottom = 3;
                    Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    table.AddCell(Row1);

                    Row1 = new PdfPCell(new Phrase((TotalPlanDays == 0 ? "" : TotalPlanDays.ToString()), FontHeader));
                    Row1.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                    Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    Row1.PaddingTop = 3;
                    Row1.PaddingBottom = 3;
                    table.AddCell(Row1);

                    Row1 = new PdfPCell(new Phrase((TotalPlanQty == 0 ? "" : TotalPlanQty.ToString()), FontHeader));
                    Row1.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                    Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    Row1.PaddingTop = 3;
                    Row1.PaddingBottom = 3;
                    table.AddCell(Row1);

                    Row1 = new PdfPCell(); Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    table.AddCell(Row1);
                    Row1 = new PdfPCell(); Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    table.AddCell(Row1);
                    Row1 = new PdfPCell(); Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    table.AddCell(Row1);

                    Row1 = new PdfPCell(); Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    table.AddCell(Row1);

                    Row1 = new PdfPCell(new Phrase((TotalPlanOP == 0 ? "" : TotalPlanOP.ToString()), FontHeader));
                    Row1.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                    Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    Row1.PaddingTop = 3;
                    Row1.PaddingBottom = 3;
                    table.AddCell(Row1);

                    Row1 = new PdfPCell(new Phrase((TotalActOP == 0 ? "" : TotalActOP.ToString()), FontHeader));
                    Row1.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                    Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    Row1.PaddingTop = 3;
                    Row1.PaddingBottom = 3;
                    table.AddCell(Row1);



                    Row1 = new PdfPCell(new Phrase(dtrow["Total_Cost_Shift"].ToString(), FontHeader));
                    Row1.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                    Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    Row1.PaddingTop = 3;
                    Row1.PaddingBottom = 3;
                    table.AddCell(Row1);

                    Row1 = new PdfPCell(new Phrase((TotalTargetPCS == 0 ? "" : TotalTargetPCS.ToString()), FontHeader));
                    Row1.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                    Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    Row1.PaddingTop = 3;
                    Row1.PaddingBottom = 3;
                    table.AddCell(Row1);

                    Row1 = new PdfPCell(new Phrase((TotalActOutPCS == 0 ? "" : TotalActOutPCS.ToString()), FontHeader));
                    Row1.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                    Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    Row1.PaddingTop = 3;
                    Row1.PaddingBottom = 3;
                    table.AddCell(Row1);


                    if ((TotalTargetPCS - TotalActOutPCS) != 0)
                    {
                        if ((TotalTargetPCS - TotalActOutPCS) > 0)
                        {
                            Row1 = new PdfPCell(new Phrase("-" + Math.Abs((TotalTargetPCS - TotalActOutPCS)).ToString(), timesRed));
                        }
                        else
                        {
                            Row1 = new PdfPCell(new Phrase(Math.Abs((TotalTargetPCS - TotalActOutPCS)).ToString(), timesGreen));
                        }
                    }
                    else
                    {
                        Row1 = new PdfPCell();
                    }
                    Row1.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                    Row1.PaddingRight = 3;
                    Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    table.AddCell(Row1);


                    if ((TotalRevenue) < 0)
                    {
                        Row1 = new PdfPCell(new Phrase("-" + Math.Abs(TotalRevenue).ToString(), timesRed));
                    }
                    else
                    {
                        Row1 = new PdfPCell(new Phrase(Math.Abs(TotalRevenue).ToString(), timesGreen));
                    }
                    Row1.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                    Row1.PaddingRight = 3;
                    Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    table.AddCell(Row1);

                    //Row1 = new PdfPCell(); Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    //table.AddCell(Row1);

                    Row1 = new PdfPCell(); Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    table.AddCell(Row1);
                    Row1 = new PdfPCell(); Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    table.AddCell(Row1);

                    Row1 = new PdfPCell(); Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    table.AddCell(Row1);
                    //Row1 = new PdfPCell(); Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    //table.AddCell(Row1);

                    //Row1 = new PdfPCell(); Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    //table.AddCell(Row1);

                    Row1 = new PdfPCell(new Phrase((TotalTarEff == 0 ? "" : TotalTarEff.ToString()), FontHeader));
                    Row1.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                    Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    table.AddCell(Row1);

                    Row1 = new PdfPCell(new Phrase((TotalActEff == 0 ? "" : TotalActEff.ToString()), FontHeader));
                    Row1.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                    Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    table.AddCell(Row1);

                    Row1 = new PdfPCell(); Row1.BackgroundColor = BaseColor.LIGHT_GRAY;
                    table.AddCell(Row1);

                    TotalPlanQty = 0;
                    TotalPlanDays = 0;
                    TotalActOP = 0;
                    TotalPlanOP = 0;
                    TotalTargetPCS = 0;
                    TotalActOutPCS = 0;
                    TotalTarEff = 0;
                    TotalActEff = 0;
                    TotalRevenue = 0;
                }

                rowCount++;
            }

            var inputFile = "\\Type";
            inputFile = Server.MapPath("~/GIMS_DOCUMENTS/DOPReport/") + fileName.Replace("/", "-").Trim() + ".pdf";

            Document document = new Document(PageSize.A4.Rotate(), 10f, 10f, 10f, 10f);

            PdfWriter.GetInstance(document, new FileStream(inputFile, FileMode.Create));
            document.Open();


            // Font FontHeaderTop = FontFactory.GetFont("Calibri", 12, Font.BOLD, BaseColor.BLACK);
            //Chunk glue = new Chunk(new VerticalPositionMark(), 700);
            //Paragraph para = new Paragraph(PlanDate, FontHeaderTop);

            //para.Add(new Chunk(glue));
            //para.Add("Planing " + Header + "%");
            //para.IndentationLeft = 22;
            //document.Add(para);

            //Paragraph para = new Paragraph(PlanDate, FontHeader);
            //para.IndentationLeft = 10;
            //document.Add(para);

            document.Add(tableHeader);
            document.Add(table);

            //para = new Paragraph("Above Cost Includes (pf @ 6% + esi @ 4% + bonus @ 4% + (Leave + Gratuity) @ 2%) 16% Approx", FontHeader);
            Paragraph para = new Paragraph("* As Per Salary", FontHeader);
            para.Alignment = Element.ALIGN_RIGHT;
            para.IndentationRight = 22;
            document.Add(para);

            document.Close();
        }
        catch (Exception e)
        {

        }
    }


    string FormatString(string text)
    {
        text = (text == "0" ? "" : text);
        return text;
    }

    public static float ConvertToFloat(string val)
    {
        if (val == "")
            return Convert.ToSingle(0);
        else
            return Convert.ToSingle(val);
    }

}