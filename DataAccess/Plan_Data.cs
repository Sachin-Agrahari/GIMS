using EntityClass;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;

namespace DataAccess
{
    public class Plan_Data
    {
        RichaERPDataContext rep = new RichaERPDataContext();

        public List<tblPlaning_FR> GetPlaning_FR(string Compcode, string FromDate, string ToDate, int? IE_Status)
        {
            string str = " Select  Vw.FR_StyleNO,O.*,Vw.SMV from Ol_FR_PlaningData O ";
            str += " 	Left Join VW_FR_SubStyle Vw on Vw.Key_number = O.Key_Number and Vw.StyleID = O.Style  where 1=1  ";
            if (FromDate != "")
                str += " and O.PlanDate  between '" + FromDate + "' and '" + ToDate + "'  ";
            if (Compcode != "")
                str += " and O.CompCode = '" + Compcode + "' ";
            if (IE_Status == 0)
                str += " and O.PlanDate >= '2022-12-22' and ( (O.ManualEntry = 1  OR Isnull(O.Remark,'') in ('Less Target','High Target')) and isnull(O.IE_Status,0) = 0 )  ";

            if (IE_Status == 1)
            {
                str += " and O.PlanDate >= '2022-12-22' and ( (Isnull(O.Remark,'') Like '%Non Continuity%' ) and isnull(O.IE_ProductionBreak,0) = 0 )  ";
            }

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            List<tblPlaning_FR> _Planing_FR = new List<tblPlaning_FR>();
            foreach (DataRow dr in dt.Rows)
            {
                _Planing_FR.Add(new tblPlaning_FR
                {
                    Id = CommonModule.ConvertStringToInt(dr["ID"].ToString()),
                    PlanDate = Convert.ToDateTime(dr["PlanDate"].ToString()),
                    CompCode = dr["CompCode"].ToString(),
                    Line = dr["Line"].ToString(),
                    StyleNo = dr["StyleNo"].ToString(),
                    PlanQty = CommonModule.ConvertStringToInt(dr["PlanQty"].ToString()),
                    ProdQty = CommonModule.ConvertStringToInt(dr["ProdQty"].ToString()),
                    Hour = Convert.ToSingle(dr["No_of_hours"].ToString()),
                    Eff = Convert.ToSingle(dr["Eff"].ToString()),
                    Operator = Convert.ToSingle(dr["No_of_Operator"].ToString()),
                    Style = Convert.ToInt32(dr["Style"].ToString()),
                    Key_number = dr["Key_Number"].ToString(),
                    description = dr["description"].ToString(),
                    Days = IE_Status == 1 ? 1 : CommonModule.ConvertStringToInt(dr["Days"].ToString()),
                    ManualEntry = CommonModule.ConvertStringToInt(dr["ManualEntry"].ToString()),
                    IE_Status = CommonModule.ConvertStringToInt(dr["IE_Status"].ToString()),
                    IE_User = dr["IE_User"].ToString(),
                    FR_StyleNO = dr["FR_StyleNO"].ToString(),
                    IE_DTTM = CommonModule.ConvertStringToDate(dr["IE_DTTM"].ToString()),
                    SMV = CommonModule.ConvertStringToFloat(dr["SMV"].ToString()),
                    Eff_Days = CommonModule.ConvertStringToInt(dr["Eff_Days"].ToString()),
                    Plan_Days = CommonModule.ConvertStringToInt(dr["Plan_Days"].ToString()),
                    Remark = dr["Remark"].ToString()

                });
            }
            return _Planing_FR;
        }

        public tblPlaning_FR GetCurrentPlanStyle(string compcode, string Line_No, int Line, string Date, string style)
        {
            string str = " Select * from Ol_FR_PlaningData where  CompCode = '" + compcode + "' and  PlanDate = '" + Date + "'  ";
            if (Line_No != "")
                str += "  and Line  ='" + Line_No + "' ";
            if (style != "")
                str += "  and style  ='" + style + "' ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            tblPlaning_FR _Planing_FR = new tblPlaning_FR();

            foreach (DataRow dr in dt.Rows)
            {
                _Planing_FR = new tblPlaning_FR
                {
                    PlanDate = Convert.ToDateTime(dr["PlanDate"].ToString()),
                    CompCode = dr["CompCode"].ToString(),
                    Line = dr["Line"].ToString(),
                    StyleNo = dr["StyleNo"].ToString(),

                    Style = Convert.ToInt32(dr["Style"].ToString()),
                    Hour = Convert.ToSingle(dr["No_of_hours"].ToString()),
                    Eff = Convert.ToSingle(dr["Eff"].ToString()),
                    Operator = Convert.ToSingle(dr["No_of_Operator"].ToString()),
                    Key_number = dr["Key_Number"].ToString(),
                    ManualEntry = CommonModule.ConvertStringToInt(dr["ManualEntry"].ToString())
                };
            }

            return _Planing_FR;
        }

        public void ApprovedManualPlan(int PlanQty, int id, float Eff,string UserName)
        {
            string str = " update Ol_FR_PlaningData Set  PLanQty = '" + PlanQty + "',Eff = '" + Eff + "',IE_Status=1,IE_User='" + UserName + "',IE_DTTM=getdate() where ID = '" + id + "' ";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

            str = "  insert into LINKER..IE_Cst_Mail(TblRoID,Key_number) ";
            str += "   Select  distinct tblRowID,IC.Key_number   from Ol_FR_PlaningData O  ";
            str += "  Left Join LINKER..IE_Cst_Summary IC on O.CompCode = IC.Premises and O.PlanDate = IC.PlanDate and IC.Department ='SEWING'  ";
            str += "  where O.id =   " + id;
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
        }


        public void ApprovedProductionBreak(int PlanQty, int id, float Eff, string UserName,string Reason)
        {
            string str = " update Ol_FR_PlaningData Set  IE_ProductionBreak=1,IE_ProductionBreak_User='" + UserName + "',IE_ProductionBreak_Reason='" + Reason + "',IE_ProductionBreak_DTTM=getdate() where ID = '" + id + "' ";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

            str = "  insert into LINKER..IE_Cst_Mail(TblRoID,Key_number) ";
            str += "   Select  distinct tblRowID,IC.Key_number   from Ol_FR_PlaningData O  ";
            str += "  Left Join LINKER..IE_Cst_Summary IC on O.CompCode = IC.Premises and O.PlanDate = IC.PlanDate and IC.Department ='SEWING'  ";
            str += "  where O.id =   " + id;
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
        }

        public DataTable GetManPower(string PlanDate,string Department , string CompCode)
        {
            string str = "  Select * from LINKER..IE_Cst_Summary  where PlanDate= '"+ PlanDate + "' and Department ='"+ Department + "' and Premises ='" + CompCode + "'";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            return dt;
        }

        public List<tblCommanEntity> GetIE_Process()
        {
            string str = " Select Process from Linker..IE_Process Group by Process ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            List<tblCommanEntity> _IE_Process = new List<tblCommanEntity>();
            foreach (DataRow dr in dt.Rows)
            {
                _IE_Process.Add(new tblCommanEntity
                {
                    DataText = dr["Process"].ToString()
                });
            }
            return _IE_Process;
        }

        //public Ol_FR_PlaningData GetGroupPlan(DateTime FromDate, DateTime ToDate, string CompCode)
        //{
        //    int TotalPlanQty = 0;
        //    //var PlanQty =  rep.Ol_FR_PlaningDatas.Where(x => (x.PlanDate >= FromDate && x.PlanDate <= ToDate && (CompCode == "" || x.CompCode == CompCode))).Sum(x => x.PLanQty);
                             
        //    //TotalPlanQty = (int)(PlanQty == null ? 0 : PlanQty);

        //    return TotalPlanQty;
        //}

    }
}