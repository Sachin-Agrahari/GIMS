using Microsoft.ApplicationBlocks.Data;
using QRCoder;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Default3 : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //ltrReport.Text = HttpContext.Current.Request.IsLocal.ToString();
        //// ltrReport.Text = BindReportWIP();

        //Ping ping = new Ping();
        //PingReply pingReply = ping.Send("192.168.41.4");
        //string message = (pingReply.Status == IPStatus.Success) ? "On" : "Off";
        //ltrReport.Text += message;
        //ltrReport.Text = "false";
        //using (var client = new TcpClient("192.168.41.4", 236))
        //    ltrReport.Text = "true";http://localhost:65529/Default3.aspx.cs

        CreatebarCode();



        //string SmartOfficeDatabaseIP = "192.168.20.20";


        //string SaviorRichaConnection = "server=192.168.41.4; uid=sa; pwd=Cry$t@L; database=saviorsricha; Connect Timeout=30000";
        //string Savior_Cont_ManesarConnection = "server=192.168.41.4; uid=sa; pwd=Cry$t@L; database=Savior_Cont_Manesar; Connect Timeout=30000";

        //string SmartOfficeConnection = "server=" + SmartOfficeDatabaseIP + "; uid=sa; pwd=admin@123; database=SmartOffice; Connect Timeout=30000";

        //string str = " Select DOJ, CODE, SEMPCD from Employee where  STATUS  ='1' and SEMPCD not in ( Select cardno from dbo.tblemployeephoto ) ";
        //DataTable dt_EmpPhoto = SqlHelper.ExecuteDataset(SaviorRichaConnection, CommandType.Text, str).Tables[0];
        //SqlConnection connection = new SqlConnection(SaviorRichaConnection);
        //connection.Open();
        //foreach (DataRow row in dt_EmpPhoto.Rows)
        //{
        //    str = " Select top 1 FingerPrint  from UsersFP where EmployeeCodeInDevice = '" + GetEmployeeWithPrefix(row["CODE"].ToString(), "2") + "'";
        //    DataTable dt_SMPhoto = SqlHelper.ExecuteDataset(SmartOfficeConnection, CommandType.Text, str).Tables[0];
        //    if (dt_SMPhoto.Rows.Count > 0)
        //    {
        //        byte[] bytes = Convert.FromBase64String(dt_SMPhoto.Rows[0][0].ToString());

        //        str = " insert into tblemployeephoto(cardno,empphoto) values( '" + row["SEMPCD"].ToString() + "',@img)";
        //        SqlCommand cmd = new SqlCommand(str, connection);
        //        cmd.CommandType = CommandType.Text;
        //        cmd.Parameters.AddWithValue("@img", bytes);
        //        int count = cmd.ExecuteNonQuery();
        //    }

        //}
        //connection.Close();


        //str = " Select DOJ, CODE, SEMPCD from Employee where  STATUS  ='1' and SEMPCD not in ( Select cardno from dbo.tblemployeephoto )";
        //dt_EmpPhoto = SqlHelper.ExecuteDataset(Savior_Cont_ManesarConnection, CommandType.Text, str).Tables[0];
        //connection = new SqlConnection(Savior_Cont_ManesarConnection);
        //connection.Open();
        //foreach (DataRow row in dt_EmpPhoto.Rows)
        //{
        //    str = " Select top 1 FingerPrint  from UsersFP where EmployeeCodeInDevice = '" + GetEmployeeWithPrefix(row["CODE"].ToString(), "5") + "'";
        //    DataTable dt_SMPhoto = SqlHelper.ExecuteDataset(SmartOfficeConnection, CommandType.Text, str).Tables[0];
        //    if (dt_SMPhoto.Rows.Count > 0)
        //    {
        //        byte[] bytes = Convert.FromBase64String(dt_SMPhoto.Rows[0][0].ToString());

        //        str = " insert into tblemployeephoto(cardno,empphoto) values( '" + row["SEMPCD"].ToString() + "',@img)";
        //        SqlCommand cmd = new SqlCommand(str, connection);
        //        cmd.CommandType = CommandType.Text;
        //        cmd.Parameters.AddWithValue("@img", bytes);
        //        int count = cmd.ExecuteNonQuery();
        //    }
        //}
        //connection.Close();

    }
    public string GetEmployeeWithPrefix(string Code, string companyID)
    {
        string PADSConnection = "server=192.168.41.19; uid=sa; pwd=Cry$t@L; database=PADS; Connect Timeout=30000";
        string str = " Select isnull(CodePrefix,'') from Master_Company where ID =  " + companyID;
        DataTable dt_CodePrefix = SqlHelper.ExecuteDataset(PADSConnection, CommandType.Text, str).Tables[0];
        foreach (DataRow row in dt_CodePrefix.Rows)
        {
            Code = row[0].ToString() + Code;
        }
        return Code;
    }


    public void CreatebarCode()
    {


        DataTable dt = new DataTable();
        string strbind = " insert into ol_MachineDetail(MachineCode) Select D.MachineCode from ol_MachineDetails D where  D.MachineCode not in (Select MachineCode from ol_MachineDetail) ";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strbind);

        strbind = " Select M.id, D.MachineSrNo, D.MachineCode from ol_MachineDetails D Inner Join ol_MachineDetail  M on D.MachineCode = M.MachineCode where M.Barcode is null ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strbind).Tables[0];
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dtrow in dt.Rows)
            {
                string code = "";
                code = "Code : " + dtrow["MachineCode"].ToString();
                code += ",Sno : " + dtrow["MachineSrNo"].ToString();

                QRCodeGenerator qrGenerator = new QRCodeGenerator();
                QRCodeGenerator.QRCode qrCode = qrGenerator.CreateQrCode(code, QRCodeGenerator.ECCLevel.Q);

                using (Bitmap bitMap = qrCode.GetGraphic(20))
                {
                    using (MemoryStream ms = new MemoryStream())
                    {
                        bitMap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                        byte[] byteImage = ms.ToArray();
                        //imgBarCode.ImageUrl = "data:image/png;base64," + Convert.ToBase64String(byteImage);
                        string strcon = ConfigurationManager.ConnectionStrings["ConnectionString"].ToString();
                        SqlConnection connection = new SqlConnection(strcon);

                        string sql = "  update ol_MachineDetail Set Barcode =  @BarcodeImage where id = @RowID";
                        connection.Open();
                        SqlCommand cmd = new SqlCommand(sql, connection);
                        cmd.Parameters.AddWithValue("@RowID", dtrow["id"].ToString());
                        cmd.Parameters.AddWithValue("@BarcodeImage", byteImage);
                        cmd.ExecuteNonQuery();

                        connection.Close();

                    }

                }
            }
        }

    }

    string BindReportFabricStatus()
    {

        string str = "Select * from ViewStyleCostPrint where Convert(Date,FinalShipDate) between '2021-04-01' and  '2022-03-01' and FabricLeftOverAmt  > 0";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        StringBuilder strReport = new StringBuilder();

        strReport.Append("<table border='1' cellspacing='2' class='cell-border tblGD table table-fixed' cellpadding='2' bordercolor='#7e7e7e' style='border-collapse: collapse;width:100%;' >");
        strReport.Append("<thead>");
        strReport.Append("<tr>");
        strReport.Append("<th> Merchant </th>");
        strReport.Append("<th> Buyer </th>");
        strReport.Append("<th> StyleNo </th>");
        strReport.Append("<th> Sampling_Type </th>");
        strReport.Append("<th style='text-align:right;' > QTY </th>");
        strReport.Append("<th> SRF date  <br/> Due date </th>");
        strReport.Append("<th> PATTERN <br/>(Target/Actual/ Responsible) </th>");
        strReport.Append("<th> CUTTING <br/>(Target/Actual/ Responsible)</th>");
        strReport.Append("<th> STITCHING <br/>(Target/Actual/ Responsible)</th>");
        strReport.Append("<th> Remark </th>");
        strReport.Append("</tr>");
        strReport.Append("</thead>");
        strReport.Append("<tbody>");
        foreach (DataRow row in dt.Rows)
        {
            strReport.Append("<tr>");
            strReport.Append("<td> " + row["Merchant"] + " </td>");
            strReport.Append("<td> " + row["Buyer"] + " </td>");
            strReport.Append("<td> " + row["StyleNo"] + " </td>");
            strReport.Append("<td>  " + row["Sampling_Type"] + " </td>");
            strReport.Append("<td style='text-align:right;' > " + row["QTY"] + " </td>");
            strReport.Append("<td> " + row["ORDER_DATE"] + "  <br/> " + row["SECOND_DELIVERY_DATE"] + " </td>");

            if (row["PATTERN_Date"].ToString() != "")
            {
                if (row["PATTERN_Status"].ToString() == "Complete" || row["PATTERN_Status"].ToString() == "N/A" || row["CUTTING_Status"].ToString() == "Complete" || row["CUTTING_Status"].ToString() == "N/A")
                    strReport.Append("<td > " + row["PATTERN_Date"] + "<br/> <div Style=' text-decoration: line-through;'  > " + row["PATTERN_Act_Complete_Date"] + "</div>  " + row["PATTERN_User_name"] + "    </td>");
                else
                    strReport.Append("<td> " + row["PATTERN_Date"] + " <br/> <br/> " + row["PATTERN_User_name"] + "   </td>");
            }

            if (row["CUTTING_Date"].ToString() != "")
            {
                if (row["CUTTING_Status"].ToString() == "Complete" || row["CUTTING_Status"].ToString() == "N/A" || row["STITCHING_Status"].ToString() == "Complete" || row["STITCHING_Status"].ToString() == "N/A")
                    strReport.Append("<td> " + row["CUTTING_Date"] + "<br/> <div Style=' text-decoration: line-through;'  > " + row["CUTTING_Act_Complete_Date"] + "</div>   " + row["CUTTING_User_name"] + " </td>");
                else
                    strReport.Append("<td> " + row["CUTTING_Date"] + " <br/> <br/> " + row["CUTTING_User_name"] + "  </td>");
            }

            if (row["STITCHING_Date"].ToString() != "")
            {
                if (row["STITCHING_Status"].ToString() == "Complete" || row["STITCHING_Status"].ToString() == "N/A")
                    strReport.Append("<td Style=' text-decoration: line-through;' > " + row["STITCHING_Date"] + "<br/> <div Style=' text-decoration: line-through;'  > " + row["STITCHING_Act_Complete_Date"] + "</div>   " + row["STITCHING_User_name"] + "  </td>");
                else
                    strReport.Append("<td> " + row["STITCHING_Date"] + " <br/> <br/> " + row["STITCHING_User_name"] + "  </td>");
            }
            strReport.Append("<td>  </td>");
            strReport.Append("</tr>");
        }
        strReport.Append("</tbody>");
        strReport.Append("</table>");

        return strReport.ToString();
    }


    string BindReport()
    {

        string str = "TNAPending_Summary";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        StringBuilder strReport = new StringBuilder();

        strReport.Append("<table border='1' cellspacing='2' class='cell-border tblGD table table-fixed' cellpadding='2' bordercolor='#7e7e7e' style='border-collapse: collapse;width:100%;' >");
        strReport.Append("<thead>");
        strReport.Append("<tr>");
        strReport.Append("<th> Merchant </th>");
        strReport.Append("<th> Buyer </th>");
        strReport.Append("<th> StyleNo </th>");
        strReport.Append("<th> Sampling_Type </th>");
        strReport.Append("<th style='text-align:right;' > QTY </th>");
        strReport.Append("<th> SRF date  <br/> Due date </th>");
        strReport.Append("<th> PATTERN <br/>(Target/Actual/ Responsible) </th>");
        strReport.Append("<th> CUTTING <br/>(Target/Actual/ Responsible)</th>");
        strReport.Append("<th> STITCHING <br/>(Target/Actual/ Responsible)</th>");
        strReport.Append("<th> Remark </th>");
        strReport.Append("</tr>");
        strReport.Append("</thead>");
        strReport.Append("<tbody>");
        foreach (DataRow row in dt.Rows)
        {
            strReport.Append("<tr>");
            strReport.Append("<td> " + row["Merchant"] + " </td>");
            strReport.Append("<td> " + row["Buyer"] + " </td>");
            strReport.Append("<td> " + row["StyleNo"] + " </td>");
            strReport.Append("<td>  " + row["Sampling_Type"] + " </td>");
            strReport.Append("<td style='text-align:right;' > " + row["QTY"] + " </td>");
            strReport.Append("<td> " + row["ORDER_DATE"] + "  <br/> " + row["SECOND_DELIVERY_DATE"] + " </td>");

            if (row["PATTERN_Date"].ToString() != "")
            {
                if (row["PATTERN_Status"].ToString() == "Complete" || row["PATTERN_Status"].ToString() == "N/A" || row["CUTTING_Status"].ToString() == "Complete" || row["CUTTING_Status"].ToString() == "N/A")
                    strReport.Append("<td > " + row["PATTERN_Date"] + "<br/> <div Style=' text-decoration: line-through;'  > " + row["PATTERN_Act_Complete_Date"] + "</div>  " + row["PATTERN_User_name"] + "    </td>");
                else
                    strReport.Append("<td> " + row["PATTERN_Date"] + " <br/> <br/> " + row["PATTERN_User_name"] + "   </td>");
            }

            if (row["CUTTING_Date"].ToString() != "")
            {
                if (row["CUTTING_Status"].ToString() == "Complete" || row["CUTTING_Status"].ToString() == "N/A" || row["STITCHING_Status"].ToString() == "Complete" || row["STITCHING_Status"].ToString() == "N/A")
                    strReport.Append("<td> " + row["CUTTING_Date"] + "<br/> <div Style=' text-decoration: line-through;'  > " + row["CUTTING_Act_Complete_Date"] + "</div>   " + row["CUTTING_User_name"] + " </td>");
                else
                    strReport.Append("<td> " + row["CUTTING_Date"] + " <br/> <br/> " + row["CUTTING_User_name"] + "  </td>");
            }

            if (row["STITCHING_Date"].ToString() != "")
            {
                if (row["STITCHING_Status"].ToString() == "Complete" || row["STITCHING_Status"].ToString() == "N/A")
                    strReport.Append("<td Style=' text-decoration: line-through;' > " + row["STITCHING_Date"] + "<br/> <div Style=' text-decoration: line-through;'  > " + row["STITCHING_Act_Complete_Date"] + "</div>   " + row["STITCHING_User_name"] + "  </td>");
                else
                    strReport.Append("<td> " + row["STITCHING_Date"] + " <br/> <br/> " + row["STITCHING_User_name"] + "  </td>");
            }
            strReport.Append("<td>  </td>");
            strReport.Append("</tr>");
        }
        strReport.Append("</tbody>");
        strReport.Append("</table>");

        return strReport.ToString();
    }

    string BindReportWIP()
    {
        string str = "OrderStyleData";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        StringBuilder strReport = new StringBuilder();

        strReport.Append("<table border='1' cellspacing='2' class='cell-border tblGD table table-fixed' cellpadding='2' bordercolor='#7e7e7e' style='border-collapse: collapse;width:100%;' >");
        strReport.Append("<thead>");
        strReport.Append("<tr>");
        strReport.Append("<th> Style No </th>");
        strReport.Append("<th> Style description </th>");
        strReport.Append("<th> Ndc month / Ex-Factory Month </th>");
        strReport.Append("<th> Garment Colour </th>");
        strReport.Append("<th> PO No.  </th>");
        strReport.Append("<th style='text-align:right;' > Order qty </th>");
        strReport.Append("<th> Garment  Fob  </th>");
        strReport.Append("<th> Fabric Content With Colour /print </th>");
        strReport.Append("<th> CUTTING <br/>(Target/Actual/ Responsible)</th>");
        strReport.Append("<th> STITCHING <br/>(Target/Actual/ Responsible)</th>");
        strReport.Append("<th> Remark </th>");
        strReport.Append("</tr>");
        strReport.Append("</thead>");
        strReport.Append("<tbody>");
        foreach (DataRow row in dt.Rows)
        {
            strReport.Append("<tr>");
            strReport.Append("<td> " + row["Merchant"] + " </td>");
            strReport.Append("<td> " + row["Buyer"] + " </td>");
            strReport.Append("<td> " + row["StyleNo"] + " </td>");
            strReport.Append("<td>  " + row["Sampling_Type"] + " </td>");
            strReport.Append("<td style='text-align:right;' > " + row["QTY"] + " </td>");
            strReport.Append("<td> " + row["ORDER_DATE"] + "  <br/> " + row["SECOND_DELIVERY_DATE"] + " </td>");

            if (row["PATTERN_Date"].ToString() != "")
            {
                if (row["PATTERN_Status"].ToString() == "Complete" || row["PATTERN_Status"].ToString() == "N/A" || row["CUTTING_Status"].ToString() == "Complete" || row["CUTTING_Status"].ToString() == "N/A")
                    strReport.Append("<td > " + row["PATTERN_Date"] + "<br/> <div Style=' text-decoration: line-through;'  > " + row["PATTERN_Act_Complete_Date"] + "</div>  " + row["PATTERN_User_name"] + "    </td>");
                else
                    strReport.Append("<td> " + row["PATTERN_Date"] + " <br/> <br/> " + row["PATTERN_User_name"] + "   </td>");
            }

            if (row["CUTTING_Date"].ToString() != "")
            {
                if (row["CUTTING_Status"].ToString() == "Complete" || row["CUTTING_Status"].ToString() == "N/A" || row["STITCHING_Status"].ToString() == "Complete" || row["STITCHING_Status"].ToString() == "N/A")
                    strReport.Append("<td> " + row["CUTTING_Date"] + "<br/> <div Style=' text-decoration: line-through;'  > " + row["CUTTING_Act_Complete_Date"] + "</div>   " + row["CUTTING_User_name"] + " </td>");
                else
                    strReport.Append("<td> " + row["CUTTING_Date"] + " <br/> <br/> " + row["CUTTING_User_name"] + "  </td>");
            }

            if (row["STITCHING_Date"].ToString() != "")
            {
                if (row["STITCHING_Status"].ToString() == "Complete" || row["STITCHING_Status"].ToString() == "N/A")
                    strReport.Append("<td Style=' text-decoration: line-through;' > " + row["STITCHING_Date"] + "<br/> <div Style=' text-decoration: line-through;'  > " + row["STITCHING_Act_Complete_Date"] + "</div>   " + row["STITCHING_User_name"] + "  </td>");
                else
                    strReport.Append("<td> " + row["STITCHING_Date"] + " <br/> <br/> " + row["STITCHING_User_name"] + "  </td>");
            }
            strReport.Append("<td>  </td>");
            strReport.Append("</tr>");
        }
        strReport.Append("</tbody>");
        strReport.Append("</table>");

        return strReport.ToString();
    }
}