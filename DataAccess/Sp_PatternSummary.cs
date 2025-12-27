using EntityClass;
using EntityClass.Procedure;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public class Sp_PatternSummary
    {
        public void CancelSampleOrder(string Key_number, string CompCode, string User)
        {
            var str = "  update EXPORT_ORDER Set ShippedStatus = 2, CancelDate = GETDATE(), EditOrderdt = GETDATE(), userName = '" + User + "' where Key_number = '" + Key_number + "' and  CompCode = '" + CompCode + "' ";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
        }

        public void UpdateResponsibleSampleOrder(int OrderWiseID, int ResponsibleID)
        {
            var str = "  UPDATE Orderwise Set USER_NM=" + ResponsibleID + " where id = '" + OrderWiseID + "'   ";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
        }

        public List<Sp_PatternSummary_En> GetPatternSummary(int Type, string Date, string ToDate, string CompCode, int detail, string ReportType, string ReportValue, string ActName, string UserID, string UserName, string PatternMaster, string Merchant)
        {
            DataSet ds = new DataSet();
            //DataTable Pivot_dt = new DataTable();
            string str = " ";
            /// if(ReportType == "All")
            str = "Sp_PatternSummaryAll '" + Date + "','" + Type + "','" + CompCode + "','" + ReportType + "','','" + (ReportValue == "undefined" ? "" : ReportValue) + "','" + ActName + "'," + UserID + ",'" + UserName + "' ,'" + PatternMaster + "' ,'" + ToDate + "','" + Merchant + "' ";
            //else
            //    str = "Sp_PatternSummary '" + Date + "','" + Type + "','" + CompCode + "','" + ReportType + "','','" + PatternMaster + "','" + Merchant + "' ";

            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

            DataTable Pivot_dt = new DataTable();
            if (ds.Tables.Count > 3)
                Pivot_dt = ds.Tables[3];
            else
                Pivot_dt = null;
            int cnt = 0;
            StringBuilder sb_Responsible = new StringBuilder();
            if (Pivot_dt != null)
            {
                if (Pivot_dt.Rows.Count > 0)
                {
                    sb_Responsible.Append("<table id='tbl_Responsible' class='table  table-bordered nowrap cell-border ' > <thead><tr>");
                    sb_Responsible.Append("<th>Name</th>");
                    sb_Responsible.Append("<th style='text-align:right;' >Qty.</th>");
                    sb_Responsible.Append("</tr></thead>");
                    sb_Responsible.Append("<tbody>");
                    foreach (DataRow row in Pivot_dt.Rows)
                    {
                        sb_Responsible.Append("<tr>");
                        sb_Responsible.Append("<td style='text-align:left;' > ");
                        sb_Responsible.Append("  <div class='custom-control custom-radio'> ");
                        sb_Responsible.Append("     <input class='custom-control-input' type='radio' value='" + row["ResponsibleID"] + "' id='customRadio" + cnt++ + "' name='rdResponsible'> ");
                        sb_Responsible.Append("     <label for='customRadio1' class='custom-control-label'>" + row["PatternMaster"] + " </label> ");
                        sb_Responsible.Append("  </div> ");
                        sb_Responsible.Append("</td>");

                        sb_Responsible.Append("<td style='text-align:right;' > " + row["Total"] + "  </td>");
                        sb_Responsible.Append("</tr>");
                    }
                    sb_Responsible.Append("</tbody> </table>");
                }
            }

            List<Sp_PatternSummary_En> _Sp_PatternSummary = new List<Sp_PatternSummary_En>();

            if (detail == 0)
            {
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    _Sp_PatternSummary.Add(new Sp_PatternSummary_En
                    {
                        N_CompCode = dr["N_CompCode"].ToString(),
                        CompCode = dr["CompCode"].ToString(),
                        ACt_Name = dr["Act_Name"].ToString(),
                        PatternMaster = dr["PatternMaster"].ToString(),
                        PendingQty = CommonModule.ConvertStringToInt(dr["PendingQty"].ToString()),
                        CompleteQty = CommonModule.ConvertStringToInt(dr["CompleteQty"].ToString()),
                        TodayQty = CommonModule.ConvertStringToInt(dr["TodayQty"].ToString()),
                        PrevPending = CommonModule.ConvertStringToInt(dr["PrevPending"].ToString()),
                        Accepted = CommonModule.ConvertStringToInt(dr["Accepted"].ToString()),
                        HoldQty = CommonModule.ConvertStringToInt(dr["HoldQty"].ToString()),
                        NoOfEmp = CommonModule.ConvertStringToInt(dr["NoOfEmp"].ToString()),
                        Present = CommonModule.ConvertStringToInt(dr["Present"].ToString())

                    });
                }
            }


            if (detail == 1)
            {
                cnt = 0;
                foreach (DataRow dr in ds.Tables[1].Rows)
                {
                    _Sp_PatternSummary.Add(new Sp_PatternSummary_En
                    {
                        N_CompCode = dr["N_CompCode"].ToString(),
                        Buyer = dr["Buyer"].ToString(),
                        Style = dr["StyleNo"].ToString(),
                        KeyNumber = dr["Key_Number"].ToString(),
                        Description = dr["Description"].ToString(),
                        Merchant = dr["Merchant"].ToString(),
                        PatternMaster = dr["PatternMaster"].ToString(),
                        Status = dr["Status"].ToString(),
                        Qty = CommonModule.ConvertStringToInt(dr["Qty"].ToString()),
                        OrderDate = CommonModule.ConvertStringToDate(dr["Order_Date"].ToString()).ToString("dd-MMM-yyyy"),
                        Remark = dr["remark"].ToString(),
                        Responsible_List = cnt == 0 ? sb_Responsible.ToString() : "",
                        CompCode = dr["CompCode"].ToString(),
                        ResponsibleID = CommonModule.ConvertStringToInt(dr["ResponsibleID"].ToString()),
                        OrderwiseID = CommonModule.ConvertStringToInt(dr["OrderWiseID"].ToString()),
                    });

                    cnt++;
                }
            }

            return _Sp_PatternSummary;
        }


        public DataTable GetPatternSummaryPivot(int Type, string Date, string ToDate, string CompCode, int detail, string ReportType, string ReportValue, string ActName, string UserID, string UserName, string PatternMaster)
        {
            DataSet ds = new DataSet();

            string str = "";// "Sp_PatternSummary '" + Date + "','" + Type + "','" + CompCode + "','P' ";
            str = "Sp_PatternSummaryAll '" + Date + "','" + Type + "','" + CompCode + "','" + ReportType + "','','" + (ReportValue == "undefined" ? "" : ReportValue) + "','" + ActName + "'," + UserID + ",'" + UserName + "','" + PatternMaster + "','" + ToDate + "'  ";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);


            return ds.Tables[2];
        }

        public List<Sp_PatternSummary_En> GetPatternSummaryUserWise(string Date, string CompCode, string ReportType, string Empcode)
        {
            DataSet ds = new DataSet();

            string str = "Sp_PatternSummary '" + Date + "','0','" + CompCode + "','" + ReportType + "','" + Empcode + "' ";

            str = "  Declare @P_Date varchar(50) = CONVERT(varchar(50), getdate(), 106) ";
            str += " Select sum(case When (Act_Complete_date is null or Act_Complete_date > @P_Date ) and status<> 'Hold' Then QUANTITY Else 0 End) PendingQty ";
            str += " 		, sum(Case When Act_Complete_date = @P_Date Then QUANTITY Else 0 End) CompleteQty ";
            str += " 		, sum(Case When OrderDate = @P_Date Then QUANTITY Else 0 End) TodayQty ";
            str += " 		, sum(Case When OrderDate < @P_Date and status <> 'Hold'  and(Act_Complete_date is null or Act_Complete_date >= @P_Date) Then QUANTITY Else 0 End) PrevPending ";
            str += " From OrderWise o ";
            str += " Left join USER_RIGHT u on o.USER_NM = u.id Where (Key_no Like 'SO%' Or  Key_no Like 'DS%') And Act_name<> 1163 And Act_name<> 1164 ";
            str += "     and(u.PayCode = '" + Empcode + "'  and(Act_Complete_Date = @P_Date OR Act_Complete_Date is null)) ";

            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            List<Sp_PatternSummary_En> _Sp_PatternSummary = new List<Sp_PatternSummary_En>();
            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                _Sp_PatternSummary.Add(new Sp_PatternSummary_En
                {

                    PendingQty = CommonModule.ConvertStringToInt(dr["PendingQty"].ToString()),
                    CompleteQty = CommonModule.ConvertStringToInt(dr["CompleteQty"].ToString()),
                    TodayQty = CommonModule.ConvertStringToInt(dr["TodayQty"].ToString()),
                    PrevPending = CommonModule.ConvertStringToInt(dr["PrevPending"].ToString()),
                });
            }
            return _Sp_PatternSummary;
        }


        public List<tblGeneral> GetReportType(string ReportType, string UserID, string UserName)
        {
            DataSet ds = new DataSet();

            string str = " ";

            str = " Declare @User_Nm int, @UserName varchar(50),@Edp  int = 0, @Admin  int = 0     ";
            str += "  Select @User_Nm = " + UserID + ",@UserName= '" + UserName + "'";

            str += "  if exists(Select * from dbo.[Fun_GetPermissions](@UserName, 'PENDING ACTIVITY', '') where PermissionName = 'EDP') ";
            str += "  Set @Edp = 1 ";

            str += "  if exists(Select * from dbo.[Fun_GetPermissions](@UserName, 'PENDING ACTIVITY', '') where PermissionName = 'ADMIN') ";
            str += "  Set @Admin = 1 ";

            str += "   Select User_nm into #Usernm from Usernm where AsstUser=@User_Nm  ";
            str += "    insert into #Usernm values(@User_Nm)  ";
            str += "  insert into #Usernm Select id  from USER_RIGHT where Merchant_head = (Select [Login]   from USER_RIGHT where id = @User_Nm)  ";


            if (ReportType == "Merchant")
            {
                str += "  Select UR.[LOGIN] DataValue,UR.id DataID from EXPORT_ORDER EO Left Join USER_RIGHT UR on EO.MERCHANDISER = UR.id ";
                str += " Left Join Orderwise Ow on Ow.KEY_NO = EO.Key_number and Ow.CompCOde = EO.CompCOde ";
                str += "       where EO.Job_Buyer in ('S','P','D','E') and EO.ORDER_DATE >= DATEADD(d,-30, getdate()) ";
                str += "    and (@Admin = 1 or @Edp = 1 or  Ow.USER_NM  in (Select User_nm from   #Usernm ) or   eo.MERCHANDISER in ( Select User_nm from   #Usernm ) ) ";
                str += "  Group by UR.[LOGIN],UR.id ";
                str += "  Order by 1 ";
            }
            else if (ReportType == "Premises")
            {
                str += "    Select Case When PR.N_CompCode = 'RC193' THEN CASE WHEN Segments = 'Knitted' Then 'RC193 (Knits)' Else 'RC193 (Woven)' End Else PR.N_CompCode End  DataValue ";
                str += "	,Case When PR.N_CompCode = 'RC193' THEN CASE WHEN Segments = 'Knitted' Then 'RC193 (Knits)' Else 'RC193 (Woven)' End Else PR.N_CompCode End  DataID ";
                str += "from EXPORT_ORDER EO ";
                str += "    Left Join PREMISES PR on EO.CompCode = PR.CompCode ";
                str += "    Left Join Orderwise Ow on Ow.KEY_NO = EO.Key_number and Ow.CompCOde = EO.CompCOde ";
                str += "where EO.Job_Buyer in ('S', 'P', 'D', 'E') and EO.ORDER_DATE >= DATEADD(d, -30, getdate()) ";
                str += "    and (@Admin = 1 or @Edp = 1 or  Ow.USER_NM  in (Select User_nm from   #Usernm ) or   eo.MERCHANDISER in ( Select User_nm from   #Usernm ) ) ";
                str += "Group by Case When PR.N_CompCode = 'RC193' THEN CASE WHEN Segments = 'Knitted' Then 'RC193 (Knits)' Else 'RC193 (Woven)' End Else PR.N_CompCode End ";
                str += " Order by 1 ";
            }
            else if (ReportType == "Responsible")
            {
                str += " Select UR.[LOGIN] DataValue,UR.id DataID from EXPORT_ORDER EO ";
                str += "   Left Join ORDERWISE OW on OW.KEY_NO = EO.KEY_NUMBER and  OW.CompCode = EO.CompCode ";
                str += "    Left Join USER_RIGHT UR on OW.USER_NM = UR.id ";
                str += "     where EO.Job_Buyer in ('S','P','D','E') and EO.ORDER_DATE >= DATEADD(d,-30, getdate()) ";
                str += "    and (@Admin = 1 or @Edp = 1 or  Ow.USER_NM  in (Select User_nm from   #Usernm ) or   eo.MERCHANDISER in ( Select User_nm from   #Usernm ) ) ";
                str += " Group by UR.[LOGIN],UR.id ";
                str += " Order by 1 ";
            }

            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            List<tblGeneral> _Sp_PatternSummary = new List<tblGeneral>();
            //_Sp_PatternSummary.Add(new tblGeneral
            //{
            //    DataID = 0,
            //    DataValue = ""
            //});
            if (ds.Tables.Count > 0)
            {
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    _Sp_PatternSummary.Add(new tblGeneral
                    {
                        DataID = CommonModule.ConvertStringToInt(dr["DataID"].ToString()),
                        DataValue = dr["DataValue"].ToString()
                    });
                }
            }



            return _Sp_PatternSummary;
        }
    }
}
