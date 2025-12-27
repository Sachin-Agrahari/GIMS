using EntityClass;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;

namespace DataAccess
{
    public class Productions
    {
        string conStr1 = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        RichaERPDataContext rep = new RichaERPDataContext();
        Plan_Data planobj = new Plan_Data();

        public DataTable GetManpowerData(string compcode, string Date, string Department)
        {
            string str = " Select * from LINKER..IE_Cst_Summary where PlanDate ='" + Date + "' and Premises='" + compcode + "' and Department ='" + Department + "' ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            return dt;
        }

        public Boolean CheckManpower(string compcode, string Date, string Department)
        {
            DataTable dt = GetManpowerData(compcode, Date, Department);
            if (dt.Rows.Count > 0)
                return true;
            else
                return false;
        }

        public void InsertProductionTracker(string compcode, string Line_No, int Qty, string FileName, string Process, int Style
            , int Line, string Shift, string Key_Number, string Date, string Slot, int Party, int ColourID, int PrintID, string Descr, int Operator)
        {


            string str = " Select * from Ol_ProductionTracker where CompCode ='" + compcode + "' and ProdDate ='" + Date
                + "' and [Line_no]=  '" + Line_No + "' and TimeSlot = '" + Slot + "' ";
            if (SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0].Rows.Count > 0)
            {
                str = " update  Ol_ProductionTracker Set  Qty='" + Qty + "', Party='" + Party + "', Style='" + Style
                    + "',Key_Number='" + Key_Number + "',UpdateDt=GetDate(), ColourID =  " + ColourID + " , PrintID =  '" + PrintID + "' , Descr =  '" + Descr + "',ColourWise=1, Operator =  '" + Operator + "',TransferProduction=0 where  CompCode ='" + compcode + "' and ProdDate ='" + Date + "' and [Line_no]=  '" + Line_No + "' and TimeSlot = '" + Slot + "' ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            }
            else
            {
                str = " insert into Ol_ProductionTracker(Entry_DT,CompCode,Qty,FileName,Process,Style,Line,Shift,Line_No,Key_Number,ProdDate,TimeSlot,UpdateDt,Party,ColourID,PrintID,Descr,ColourWise,Operator) values(getdate(),'" + compcode
                   + "','" + Qty + "','" + FileName + "','" + Process + "','" + Style + "','" + Line + "','" + Shift
                   + "','" + Line_No + "','" + Key_Number + "','" + Date + "','" + Slot + "',getdate(),'" + Party + "'," + ColourID + "," + PrintID + ",'" + Descr + "',1,'" + Operator + "') ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            }

            str = "  update Ol_ProductionTracker Set Operator ='" + Operator + "',TransferProduction=0 where ProdDate='" + Date + "' and CompCode= '" + compcode + "' and Line_no = '" + Line_No + "' and Process ='" + Process + "' ";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

        }


        public tblProductionTracker GetProductionTracker(string compcode, string Process, string LineNo, string Date, string TimeSlot)
        {
            string str = " Select top 1 *,sum(Qty) Over (Partition by Compcode) TotalQty,sum(Qty) Over (Partition by Line_no) TotalLineQty  from Ol_ProductionTracker ";
            str += " where Compcode ='" + compcode + "' and Process ='" + Process + "' and ProdDate = '" + Date + "' ";
            if (TimeSlot != "")
                str += " and TimeSlot = '" + TimeSlot + "'  ";
            if (LineNo != "")
                str += " and Line_no ='" + LineNo + "'  ";
            str += " Order by id desc ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            tblProductionTracker _Tracker = null; ;

            foreach (DataRow dr in dt.Rows)
            {
                _Tracker = new tblProductionTracker
                {
                    id = Convert.ToInt32(dr["id"].ToString()),
                    Entry_DT = Convert.ToDateTime(dr["Entry_DT"].ToString()),
                    CompCode = dr["CompCode"].ToString(),
                    Line_no = dr["Line_no"].ToString(),
                    Qty = Convert.ToInt32(dr["Qty"].ToString()),
                    Process = dr["Process"].ToString(),
                    Style = Convert.ToInt32(dr["Style"].ToString()),
                    Line = Convert.ToInt32(dr["Line"].ToString()),
                    Shift = dr["Shift"].ToString(),
                    TotalQty = Convert.ToInt32(dr["TotalQty"].ToString()),
                    TotalLineQty = Convert.ToInt32(dr["TotalLineQty"].ToString()),
                    Party = Convert.ToInt32(dr["Party"].ToString() == "" ? "0" : dr["Party"].ToString()),
                    ColourID = CommonModule.ConvertStringToInt(dr["ColourID"].ToString()),
                    PrintID = CommonModule.ConvertStringToInt(dr["PrintID"].ToString()),
                    Descr = dr["Descr"].ToString(),
                    ColourWise = CommonModule.ConvertStringToInt(dr["ColourWise"].ToString()),
                    Operator = CommonModule.ConvertStringToInt(dr["Operator"].ToString())
                };
            }

            return _Tracker;
        }

        public tblProductionTracker GetLastEntryProductionTracker(string compcode, string Process, string LineNo, string Date, string TimeSlot)
        {
            tblProductionTracker objTracker = GetProductionTracker(compcode, Process, LineNo, Date, TimeSlot);

            if (objTracker == null)
            {
                objTracker = GetProductionTracker(compcode, Process, LineNo, Date, "");

                if (objTracker == null)
                {
                    var style = planobj.GetCurrentPlanStyle(compcode, LineNo, 0, Date, "");
                    objTracker = new tblProductionTracker
                    {
                        Shift = "Day",
                        Qty = 0,
                        Style = style.Style,  //GetCurrentPlanStyle(compcode, LineNo, 0, Date)
                        Party = GetParty(Date, compcode, style.Style.ToString(), style.Key_number)
                    };
                }
                objTracker.Qty = 0;
            }


            return objTracker;
        }

        public List<tblCommanEntity> GetTrackerTimeSlot(string compcode, string Date, int? Type)
        {
            string str = " Declare @StartTime DateTime,@SelectDate varchar(50) = '" + Date + "', @max DateTime ";
            str += " Select @StartTime =  Convert(DateTime,@SelectDate+ ' ' + Convert(varchar(8),PremisesTime)) from PREMISES where CompCode= '" + compcode + "' ";

            str += " Select ID,Convert(Varchar(5),CONVERT(Time, DateAdd(hour,ID-1,@StartTime))) +' - '+ Convert(Varchar(5),CONVERT(Time, DATEADD(hour,ID,@StartTime))) TimeSlot ";
            str += "   ,CONVERT(datetime, DateAdd(hour, ID - 1, @StartTime)) FromTime ,CONVERT(datetime, DATEADD(hour, ID, @StartTime)) ToTime  ";
            str += " from DaysList where ID <= 24 ";
            if (Type == 1)
                str += "  and DATEADD(hour, ID, @StartTime) <= DATEADD(hour, 1, GETDATE())   ";
            else
                str += "  and DATEADD(hour, ID, @StartTime) <=  GETDATE()   ";
            str += " and  Convert(Date,DATEADD(hour,ID,@StartTime) ) =@SelectDate   Order by 1 desc ";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            List<tblCommanEntity> _TimeSlot = new List<tblCommanEntity>();
            foreach (DataRow dr in dt.Rows)
            {
                _TimeSlot.Add(new tblCommanEntity
                {
                    DataText = dr["TimeSlot"].ToString(),
                    FromDate = CommonModule.ConvertStringToDate(dr["FromTime"].ToString()),
                    ToDate = CommonModule.ConvertStringToDate(dr["ToTime"].ToString())
                });
            }
            return _TimeSlot;
        }

        public DataTable GetProductionEntryTracker(string compcode, string Process, string LineNo, string Date)
        {
            string str = " Select PR.N_CompCode,S.StyleNo,O.* , L.sno LineSno from Ol_ProductionTracker O ";
            str += " Left Join Style S on O.Style = S.id  ";
            str += " Left Join Premises PR on PR.CompCode = O.CompCode";
            str += "  Left Join [lineNo] L on O.Line = L.id ";
            str += "  where O.Compcode ='" + compcode + "' and O.Process ='" + Process + "' and  ProdDate = '" + Date + "' ";
            if (LineNo != "")
                str += " and Line_no ='" + LineNo + "'  ";
            str += "    Order by O.CompCode,O.Line_No,O.TimeSlot";
            //str += " Order by O.CompCode,O.Line_No,O.Entry_DT";
            //        string str = " Select  * from Ol_ProductionTracker where Compcode ='" + compcode + "' and Process ='" + Process + "' and  convert(Date,Entry_DT,106) = '" + Date + "' ";
            //        if (LineNo != "")
            //            str += " and Line_no ='" + LineNo + "'  ";
            //        str += " Order by Line_no,id ";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            //List<tblProductionTracker> _Tracker = new List<tblProductionTracker>();

            //foreach (DataRow dr in dt.Rows)
            //{
            //    _Tracker.Add(new tblProductionTracker
            //    {
            //        id = Convert.ToInt32(dr["id"].ToString()),
            //        Entry_DT = Convert.ToDateTime(dr["Entry_DT"].ToString()),
            //        CompCode = dr["CompCode"].ToString(),
            //        Line_no = dr["Line_no"].ToString(),
            //        Qty = Convert.ToInt32(dr["Qty"].ToString()),
            //        Process = dr["Process"].ToString(),
            //        Style = Convert.ToInt32(dr["Style"].ToString()),
            //        Line = Convert.ToInt32(dr["Line"].ToString()),
            //        Shift = dr["Shift"].ToString()
            //    });
            //}

            return dt;
        }

        public List<tblProductionTracker> GetProductionEntryTrackerList(string compcode, string Process, string LineNo, string Date)
        {
            string str = " Select ROW_NUMBER() Over (Partition by O.CompCode,O.Line_no Order by O.CompCode,O.Line_no,O.TimeSlot) Hr_No,O.id, O.Entry_DT,PR.N_CompCode";
            str += "  ,O.Line_No,S.StyleNo,O.Qty,O.TimeSlot,O.Entry_DT,O.Style ,O.Process,O.line,O.Shift,O.CompCode,S.SMV ,O.Operator,PR.StitchActive,PR.PremisesTime from Ol_ProductionTracker O ";
            str += " Left Join VW_FR_SubStyle S on  S.Key_number = O.Key_Number and O.Style = S.Styleid  ";
            ///str += " Left Join Style S on    O.Style = S.ID  ";
            str += " Left Join Premises PR on PR.CompCode = O.CompCode";
            str += "  where Process ='" + Process + "' and  ProdDate = '" + Date + "' ";
            if (compcode != "")
                str += " and O.Compcode  ='" + compcode + "'  ";
            if (LineNo != "")
                str += " and Line_no ='" + LineNo + "'  ";
            str += "    Order by O.CompCode,O.Line_No,O.TimeSlot";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            List<tblProductionTracker> _Tracker = new List<tblProductionTracker>();
            Stitch objStitch = new Stitch();
            foreach (DataRow dr in dt.Rows)
            {
                int NoHr = 0;
                _Tracker.Add(new tblProductionTracker
                {
                    id = Convert.ToInt32(dr["id"].ToString()),
                    Entry_DT = Convert.ToDateTime(dr["Entry_DT"].ToString()),
                    CompCode = dr["CompCode"].ToString(),
                    Line_no = dr["Line_no"].ToString(),
                    Qty = Convert.ToInt32(dr["Qty"].ToString()),
                    Process = dr["Process"].ToString(),
                    Style = Convert.ToInt32(dr["Style"].ToString()),
                    Line = Convert.ToInt32(dr["Line"].ToString()),
                    Hr_No = CommonModule.ConvertStringToInt(dr["Hr_No"].ToString()),
                    Shift = dr["Shift"].ToString(),
                    TimeSlot = dr["TimeSlot"].ToString(),
                    SMV = CommonModule.ConvertStringToFloat(dr["SMV"].ToString()),
                    Operator = CommonModule.ConvertStringToInt(dr["Operator"].ToString()),
                    StitchActive = CommonModule.ConvertStringToInt(dr["StitchActive"].ToString()),
                    CurrentTimeSlot = objStitch.CreateTimesSlot(Convert.ToDateTime(dr["PremisesTime"].ToString()), DateTime.Now, out NoHr),
                    CurrentHr_No = NoHr
                });
            }

            return _Tracker;
        }

        public int GetCurrentBalance(string PlanDate, string compcode, string STYLE, string keyNo, string LineNo, string TimeSlot
            , int party, int? Colour, int? Print, string Desc)
        {
            if (Colour == null)
                Colour = 0;

            if (Print == null)
                Print = 0;

            int ret = 0;
            string str = "  Select (isnull(BalQty,0)+isnull(TodayRecQty,0))- (ISNULL(TodayRec_Without_Auto,0)  ";
            str += "     + isnull((Select sum(Qty) ";
            str += "     from Ol_ProductionTracker T ";
            str += "     where ProdDate = B.PlanDate and CompCode = B.Compcode  and STYLE = B.STYLE and Party = B.Party   ";
            str += "  and ColourId = B.ColourId and PrintId = B.PrintId and Descr = B.Descr ";
            str += "         and Key_Number = B.keyNo and not (Line_no = '" + LineNo + "' and TimeSlot = '" + TimeSlot + "' ) ";
            str += "     ),0)) BalQty ";
            str += " from TblProdBalData_Colour B  ";
            str += " where   PlanDate = '" + PlanDate + "' and BalType ='SEWING' ";
            str += " and Compcode  ='" + compcode + "' and STYLE = " + STYLE + " and keyNo = '" + keyNo + "' and B.Party = '" + party + "'";
            str += "    and isnull(B.ColourId,0) = '" + Colour + "'and isnull(B.PrintId,0) = '" + Print + "'and B.Descr = '" + Desc + "'";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
                ret = CommonModule.ConvertStringToInt(dt.Rows[0]["BalQty"].ToString());
            return ret;
        }

        public int GetParty(string PlanDate, string compcode, string STYLE, string keyNo)//, string Colour, string Print, string Desc
        {
            int ret = 0;
            string str = "  Select Max(Party) Party from TblProdBalData_Colour  where   PlanDate = '" + PlanDate + "' and keyNo = '" + keyNo
                + "'  and STYLE = " + STYLE + " and Compcode = '" + compcode + "' ";// and isnull(ColourId,0) = '" + Colour + "'and isnull(PrintId,0) = '" + Print + "'and Descr = '" + Desc + "'";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
                ret = CommonModule.ConvertStringToInt(dt.Rows[0]["Party"].ToString());
            return ret;
        }

        public DataTable GetCurrentBalance(string compcode, string process, string Date)
        {
            string str = " ";

            str = " Select *,isnull(BalQty,0)-ISNULL(TodayRecQty,0) TodayBal,Count(*) Over (Partition by KeyNo,Style,ColourID,PrintID,Descr    )  RecordCount from TblProdBalData_Colour where Compcode ='" + compcode + "' and PlanDate = '" + Date + "'Order by  STYLENO ";

            str = "   Select PlanDate,N_CompCode,CompCode,KeyNo,STYLENO,Style,Party,sum(isnull(BalQty,0)-ISNULL(TodayRecQty,0)) TodayBal,Count(*) Over (Partition by KeyNo,Style    )  RecordCount ";
            str += " from TblProdBalData_Colour where Compcode = '" + compcode + "' and BalType ='SEWING' and PlanDate = '" + Date + "'  ";
            str += " group by PlanDate,N_CompCode,CompCode,KeyNo,STYLENO,Style,Party ";
            str += " Order by  STYLENO ";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            return dt;
        }

        public List<Dictionary<string, object>> GetExportInvNo()
        {
            DataTable dt = new DataTable();
            string str = " ";
            str = "   Select Distinct SHP.InvNo ";
            str += " From SHP_Detail SHP ";
            str += " Inner Join Production P   On Shp.prod_Ref_ID = P.ID ";
            str += " Where isnull(SHP.InvNo,'') <> '' ";
            str += " And P.Ch_ord_DT >= '2023-04-01' ";
            str += " Union ";
            str += " Select Distinct InvNo ";
            str += " From ShipTab ";
            str += " Where Challan_Dt >= '2023-04-01' ";
            str += " and InvNo<> '' ";
            str += " Order By Shp.InvNo ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];


            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            foreach (DataRow dr in dt.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
            return rows;
        }

        public List<Dictionary<string, object>> GetExportInvStyle(string InvNo)
        {
            DataTable dt = new DataTable();
            string str = " ";
            str = "   Select Distinct Bo.ID As BuyerID, Bo.Name As Buyer, St.ID As StyleID, St.StyleNo, P.Ch_ord_Dt, Pm.[User], EO.Key_Number,Shp.Inv_Dt  ";
            str += "  From SHP_Detail SHP ";
            str += "  Inner Join Production           P On Shp.prod_Ref_ID = P.ID ";
            str += "  Left Join Export_order_Detail Eod On(Case When Len(P.EdpNo) = 14 Then LEFT(P.EdpNo, 11) Else LEFT(P.EdpNo, 10) End) = Eod.Edp_number ";
            str += "  Left Join Export_Order EO  On P.KEYno = EO.KEY_NUMBER ";
            str += "  Left Join User_Right PM  On EO.ProdMerchandiser = PM.ID ";
            str += "  Left Join Pty_Mt BO  On EO.Buyer_Name = Bo.ID ";
            str += "  Left Join Style St  On EOD.Style = St.ID ";
            str += "  Where Shp.InvNo = '" + InvNo + "' ";
            //str += "  And Not St.StyleNo In(" & Trim(STYLENO) & ") 
            str += "  order by Bo.Name, St.StyleNo ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];


            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            foreach (DataRow dr in dt.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
            return rows;
        }

        public List<Dictionary<string, object>> ProdBalFinshingStyle(string CompCode, DateTime Date)
        {
            DataTable dt = new DataTable();
            string str = " ";
            str = "   Select S.StyleNo,S.id StyleId,PM.Id PartyId,PM.NAME PartyName,P.keyNo KeyNumber,PR.Compcode,1 rn ";
            str += "from Production P ";
            str += "Left join EXPORT_ORDER EO on EO.KEY_NUMBER = P.keyNo ";
            str += "Left Join Export_Order_Detail EOD on EOD.EDP_NUMBER = P.edpNo ";
            str += "Left Join STYLE S on S.id = EOD.Style ";
            str += "Left Join  PTY_MT PM on PM.Id = P.party ";
            str += "Left Join PREMISES PR on PR.id = PM.PREMISES ";
            str += "where poProcessType = 12 and EO.ShippedStatus = 0 and PR.CompCode = '" + CompCode + "' ";
            str += "group by S.StyleNo,S.id  ,PM.Id  ,PM.NAME  ,P.keyNo  ,PR.CompCode ";
            str += "Order by S.StyleNo ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];


            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            foreach (DataRow dr in dt.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
            return rows;
        }

        public IEnumerable<object> ProdBalStyle(string CompCode, DateTime Date, string Process)
        {
            if (Date == null)
                Date = DateTime.Now;

            var model = (from prod in rep.TblProdBalData_Colours
                         join style in rep.STYLEs on prod.STYLE equals style.id
                         join pty in rep.PTY_MTs on prod.party equals pty.Id
                         where ((prod.Compcode == CompCode || prod.Compcode == AliasCompCode(CompCode)) && prod.PlanDate == Date) && prod.BalType == Process
                         select new
                         {
                             StyleId = prod.STYLE,
                             StyleNo = style.STYLENO,
                             PartyId = prod.party,
                             PartyName = pty.NAME,
                             KeyNumber = prod.keyNo,
                             Compcode = prod.Compcode
                         }).Distinct().ToList();

            var result = model
               .GroupBy(g => new { g.StyleId, g.KeyNumber })
               .Select(c => c.OrderBy(o => o.StyleNo).Select((v, i) => new { i, v }).ToList())
               .SelectMany(c => c)
               .Select(c => new { c.v.StyleId, StyleNo = ((c.i + 1 > 1 || !(c.v.PartyName.Contains("RICHACO") || c.v.PartyName.Contains("GAURAV"))) ? c.v.StyleNo + ", " + c.v.KeyNumber + " (" + c.v.PartyName + ")" : c.v.StyleNo + ", " + c.v.KeyNumber), c.v.PartyId, c.v.PartyName, c.v.KeyNumber, c.v.Compcode, rn = c.i + 1 })
               .ToList().OrderBy(x => x.StyleNo);

            return result;
        }

        string AliasCompCode(string CompCode)
        {
            //if (CompCode == "GG236")
            //    CompCode = "RC236";
            //else if (CompCode == "RC236")
            //    CompCode = "GG236";

            //else if (CompCode == "RC208")
            //    CompCode = "GG208";
            //else if (CompCode == "GG208")
            //    CompCode = "RC208";

            //else if (CompCode == "RC506")
            //    CompCode = "GG506";
            //else if (CompCode == "GG506")
            //    CompCode = "RC506";

            //else if (CompCode == "RC225")
            //    CompCode = "GG225";
            //else if (CompCode == "GG225")
            //    CompCode = "RC225";

            //else if (CompCode == "GI77")
            //    CompCode = "RC77";
            //else if (CompCode == "RC77")
            //    CompCode = "GI77";

            if (CompCode == "GINOIDA001")
                CompCode = "RCNOIDA001";
            else if (CompCode == "GINOIDAC-1")
                CompCode = "RCNOIDAC-1";

            return CompCode;
        }

        public IEnumerable<object> ProdBalColour(string CompCode, DateTime Date, string KeyNumber, int Style, int? PrintId, int? ColourId, string Desc, string Process)
        {
            if (Date == null)
                Date = DateTime.Now;

            var model = from prod in rep.TblProdBalData_Colours
                        where ((prod.Compcode == CompCode || prod.Compcode == AliasCompCode(CompCode)) && prod.PlanDate == Date && prod.keyNo == KeyNumber && prod.STYLE == Style) && prod.BalType == Process
                        select new
                        {
                            PrintId = prod.PrintId,
                            Descr = prod.Descr,
                            ColourId = prod.ColourId
                        };

            if (PrintId != null)
                model = from prod in model
                        where prod.PrintId == PrintId
                        select prod;

            if (ColourId != null)
                model = from prod in model
                        where prod.ColourId == ColourId
                        select prod;

            if (Desc != "" && Desc != null)
                model = from prod in model
                        where prod.Descr == Desc
                        select prod;


            var Data = from prod in model
                       join colour in rep.COLOURs on prod.ColourId equals colour.id
                         into LeftData
                       from LeftData_j in LeftData.DefaultIfEmpty()
                       select new
                       {
                           ColourId = LeftData_j == null ? 0 : LeftData_j.id,
                           ColourName = LeftData_j == null ? "" : LeftData_j.NAME
                       };


            return Data.Distinct().ToList().OrderBy(x => x.ColourName);
        }

        public IEnumerable<object> ProdBalPrint(string CompCode, DateTime Date, string KeyNumber, int Style, int? PrintId, int? ColourId, string Desc, string Process)
        {
            if (Date == null)
                Date = DateTime.Now;

            var model = from prod in rep.TblProdBalData_Colours
                        where ((prod.Compcode == CompCode || prod.Compcode == AliasCompCode(CompCode)) && prod.PlanDate == Date && prod.keyNo == KeyNumber && prod.STYLE == Style) && prod.BalType == Process
                        select new
                        {
                            PrintId = prod.PrintId,
                            Descr = prod.Descr,
                            ColourId = prod.ColourId
                        };

            if (PrintId != null)
                model = from prod in model
                        where prod.PrintId == PrintId
                        select prod;

            if (ColourId != null)
                model = from prod in model
                        where prod.ColourId == ColourId
                        select prod;

            if (Desc != "" && Desc != null)
                model = from prod in model
                        where prod.Descr == Desc
                        select prod;

            var Data = from prod in model
                       join print in rep.PRINTs on prod.PrintId equals print.id
                       into LeftData
                       from LeftData_j in LeftData.DefaultIfEmpty()
                       select new
                       {
                           PrintId = LeftData_j == null ? 0 : LeftData_j.id,
                           PrintName = LeftData_j == null ? "" : LeftData_j.Name
                       };

            return Data.Distinct().ToList().OrderBy(x => x.PrintName);
        }

        public IEnumerable<object> ProdBalDesc(string CompCode, DateTime Date, string KeyNumber, int Style, int? PrintId, int? ColourId, string Desc, string Process)
        {
            if (Date == null)
                Date = DateTime.Now;

            var model = from prod in rep.TblProdBalData_Colours
                        where ((prod.Compcode == CompCode || prod.Compcode == AliasCompCode(CompCode)) && prod.PlanDate == Date && prod.keyNo == KeyNumber && prod.STYLE == Style) && prod.BalType == Process
                        select new
                        {
                            PrintId = prod.PrintId,
                            Descr = prod.Descr,
                            ColourId = prod.ColourId
                        };

            if (PrintId != null)
                model = from prod in model
                        where prod.PrintId == PrintId
                        select prod;

            if (ColourId != null)
                model = from prod in model
                        where prod.ColourId == ColourId
                        select prod;

            if (Desc != "" && Desc != null)
                model = from prod in model
                        where prod.Descr == Desc
                        select prod;


            var Data = from prod in model
                       select new
                       {
                           Descr = prod.Descr
                       };

            return Data.Distinct().ToList().OrderBy(x => x.Descr);
        }

        public int GetTodayProdBalance(string Date, string compcode, string keyNo, int StyleId, int ColourId, int PrintId, string Desc, int party)
        {
            string str = " ";

            str = " Select SUM(BalQty+ISNULL(ToDayRecQty,0)) Bal from TblProdBalData_Colour where PlanDate ='" + Date + "' and BalType ='SEWING' and ( Compcode = '" + compcode + "' OR  Compcode = '" + AliasCompCode(compcode) + "' ) and keyNo ='" + keyNo
                + "' and STYLE=" + StyleId + " and ColourId =" + ColourId + "  and PrintId =" + PrintId + "  and Descr ='" + Desc + "' and party ='" + party + "' ";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            int ret = 0;
            foreach (DataRow row in dt.Rows)
            {
                ret = CommonModule.ConvertStringToInt(row["Bal"].ToString());
            }
            return ret;
        }

        public DataTable GetProductionStyleList(string compcode, string FromDate, string ToDate, string key_number)
        {
            string str = " ";

            str = " Select CompCode,Key_Number,Line_no,Style,Descr,SUM(Qty) Qty into #TempProd from  Ol_ProductionTracker ";
            str += " where  1=1 ";
            if (key_number != "" && key_number != null)
                str += " and  Key_Number ='" + key_number + "' ";
            else
                str += "  and  ProdDate between '" + FromDate + "' and  '" + ToDate + "' ";
            if (compcode != "" && compcode != null)
                str += " and ( Compcode = '" + compcode + "' OR  Compcode = '" + AliasCompCode(compcode) + "' ) ";

            str += "  Group by  CompCode,Key_Number,Line_no,Style,Descr ";

            str += " Select PR.N_CompCode, P.CompCode,S.BuyerID,S.Buyer,P.Key_Number,S.STYLENO,Style,p.Descr ";
            str += " 	,stuff((Select ',' + Line_no from #TempProd T where T.CompCode = P.CompCode and  T.Style = P.Style Group by Line_no for xml path('')),1,1,'') Line_no ";
            str += " 	, sum(Qty) Qty ";
            str += " 	, (Select count(distinct cast(ColourId as varchar(50)) +'*' +  cast(PrintId as varchar(50))) from style_specsheet_Color SC where SC.Key_Number = P.Key_Number ) NumColour ";
            str += " from #TempProd P  ";
            str += " 	Left Join PREMISES PR on P.CompCode = PR.CompCode ";
            str += "    Left Join VW_FR_SubStyle S on S.StyleID = P.Style  and S.KEY_NUMBER = P.KEY_NUMBER  ";
            str += " Group by PR.N_CompCode, P.CompCode, P.Key_Number,S.Buyer, S.STYLENO, Style,p.Descr,S.BuyerID ";
            str += " Order by  CompCode, Style";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            return dt;
        }

        public DataTable CutJobData(string Style, string Key, string PrintID, string FabricID, string ColourID, string QualityID, string ChallanNo)
        {
            SqlParameter[] param = new SqlParameter[8];
            param[0] = new SqlParameter("@Action", "GetBaleDetailsdata");
            param[1] = new SqlParameter("@Style", Style);
            param[2] = new SqlParameter("@KeyNumber", Key);
            param[3] = new SqlParameter("@PrintID", PrintID);
            param[4] = new SqlParameter("@FabricID", FabricID);
            param[5] = new SqlParameter("@ColourID", ColourID);
            param[6] = new SqlParameter("@QualityID", QualityID);
            param[7] = new SqlParameter("@ChallanNo", ChallanNo);
            DataTable dt = SqlHelper.ExecuteDataset(conStr1, CommandType.StoredProcedure, "Proc_FabricRoll", param).Tables[0];
            return dt;
        }

        #region CuttingReceived

        public DataSet FillJobberBasedStyleAddMode(string compCode, string PreOrderCode, string style, string Premises, string Dates, string keyNo, string Dep_id, string BuyerId)
        {
            try
            {
                DataSet ds = new DataSet();

                // Initialize DataTable
                DataTable dt = new DataTable();
                SqlParameter[] param = new SqlParameter[4];

                param[0] = new SqlParameter("@compcode", SqlDbType.VarChar);
                param[0].Value = compCode;

                param[1] = new SqlParameter("@processCode", SqlDbType.VarChar);
                param[1].Value = PreOrderCode;

                param[2] = new SqlParameter("@styleId", SqlDbType.VarChar);
                param[2].Value = style;

                param[3] = new SqlParameter("@Type", SqlDbType.VarChar);
                param[3].Value = "Received";

                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_fillJobberStyleBase", param).Tables[0];

                DataTable dt1 = GenerateChallanNo(dt.Rows[1]["id"].ToString(), Premises, Dates, keyNo, Dep_id);
                DataTable dt2 = GetDeliveryDateFun(keyNo);
                DataTable dt3 = GetBuyerName(BuyerId);

                dt.TableName = "JobberStyleBase";
                dt1.TableName = "ChallanNo";
                dt2.TableName = "DeliveryDate";
                dt3.TableName = "BuyerName";

                ds.Tables.Add(dt.Copy());
                ds.Tables.Add(dt1.Copy());
                ds.Tables.Add(dt2.Copy());
                ds.Tables.Add(dt3.Copy());

                return ds;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                throw;
            }
        }


        //public DataSet BindGridData(string Dep_id, string Styles, string keyNo, string Print, string Color,
        //                       string Premises, string Dates, string LineNO, string Hour, string compCode,
        //                       string ProcessCode, string PreOrderCode, string Prrecieveall, string Jobber)
        //{
        //    DataSet ds = new DataSet();

        //    DataTable dtt = new DataTable();
        //    DataTable dt = new DataTable();

        //    // Validate input parameters
        //    if (string.IsNullOrEmpty(Styles))
        //        return dtt;

        //    string[] styleIDs = Styles.Split(',');

        //    // Check if Dep_id matches the specific conditions
        //    if (Dep_id == "13" || Dep_id == "94" || Dep_id == "200" || Dep_id == "196" || Dep_id == "166")
        //    {
        //        // Ensure Print and Color are not null or empty
        //        if (string.IsNullOrEmpty(Print) || string.IsNullOrEmpty(Color))
        //            return dtt;

        //        string[] PrintIDs = Print.Split(',');
        //        string[] ColorIDs = Color.Split(',');

        //        // Loop through styleIDs and merge DataTables
        //        for (int i = 0; i < styleIDs.Length; i++)
        //        {
        //            DataTable dt1 = BindGridFinishing(styleIDs[i], ColorIDs[i], PrintIDs[i], Premises, Dates,
        //                                             Dep_id, LineNO, Hour, compCode, ProcessCode, PreOrderCode, Prrecieveall);

        //            if (i == 0)
        //                dtt = dt1;
        //            else
        //                dtt.Merge(dt1);
        //        }

        //        // Check if rows are available
        //        if (dtt.Rows.Count > 0)
        //        {
        //            // Add necessary actions here (e.g., data binding, view state manipulation)
        //            // gvGridLineWise.DataSource = dtt;
        //            // gvGridLineWise.DataBind();
        //            // Panel2.CssClass = "display";
        //            // Panel1.CssClass = "hide";
        //        }
        //    }
        //    else
        //    {
        //        try
        //        {
        //            // Validate remaining parameters and call BindGrid method
        //            dtt = BindGrid(Styles, "", "", keyNo, Premises, Dates, Dep_id, LineNO, Hour, compCode,
        //                           ProcessCode, PreOrderCode, Prrecieveall, Jobber);

        //            if (dtt.Rows.Count > 0)
        //            {
        //                // Bind data and handle UI components
        //                // gv_ProdHourEntry.DataSource = dtt;
        //                // gv_ProdHourEntry.DataBind();
        //                 dt =  BindHeaderText(dtt);
        //                // ddlJobber_SelectedIndexChanged(new object(), new EventArgs());
        //            }
        //            else
        //            {
        //                // Handle empty result case if necessary
        //                DataTable emptyDt = new DataTable();
        //                // gv_ProdHourEntry.DataSource = emptyDt;
        //                // gv_ProdHourEntry.DataBind();
        //                // ViewState["dt"] = null;
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            // Handle specific exception or log it
        //            // Log the exception: ex.Message or ex.ToString()
        //        }
        //    }



        //    dt.TableName = "Headerdata";
        //    dtt.TableName = "Bodydata";

        //    ds.Tables.Add(dt.Copy());
        //    ds.Tables.Add(dtt.Copy());
        //    return ds;
        //}

        public DataSet BindGridData(string Dep_id, string Styles, string keyNo, string Print, string Color,
                            string Premises, string Dates, string LineNO, string Hour, string compCode,
                            string ProcessCode, string PreOrderCode, string Prrecieveall, string Jobber)
        {
            DataSet ds = new DataSet();
            DataTable dtt = new DataTable();
            DataTable dt = new DataTable();

            if (string.IsNullOrEmpty(Styles))
                return ds;

            string[] styleIDs = Styles.Split(',');

            if (Dep_id == "13" || Dep_id == "94" || Dep_id == "200" || Dep_id == "196" || Dep_id == "166")
            {
                if (string.IsNullOrEmpty(Print) || string.IsNullOrEmpty(Color))
                    return ds;

                string[] PrintIDs = Print.Split(',');
                string[] ColorIDs = Color.Split(',');

                for (int i = 0; i < styleIDs.Length; i++)
                {
                    DataTable dt1 = BindGridFinishing(styleIDs[i], ColorIDs[i], PrintIDs[i], Premises, Dates,
                                                       Dep_id, LineNO, Hour, compCode, ProcessCode, PreOrderCode, Prrecieveall);

                    if (i == 0)
                        dtt = dt1;  // First DataTable
                    else
                        dtt.Merge(dt1);  // Merging subsequent DataTables
                }

                // Check if rows are available
                if (dtt.Rows.Count > 0)
                {
                    // Add necessary actions for non-empty data, e.g., binding the data to a GridView
                    // gvGridLineWise.DataSource = dtt;
                    // gvGridLineWise.DataBind();
                    // Panel2.CssClass = "display";
                    // Panel1.CssClass = "hide";
                }
            }
            else
            {
                try
                {

                    dtt = BindGrid(Styles, "", "", keyNo, Premises, Dates, Dep_id, LineNO, Hour, compCode,
                                   ProcessCode, PreOrderCode, Prrecieveall, Jobber);

                    if (dtt.Rows.Count > 0)
                    {
                        // Process the data and bind to the relevant controls (e.g., GridView)
                        // gv_ProdHourEntry.DataSource = dtt;
                        // gv_ProdHourEntry.DataBind();
                        dt = BindHeaderText(dtt);  // Assuming this method adds header-related data
                                                   // ddlJobber_SelectedIndexChanged(new object(), new EventArgs());
                    }
                    else
                    {
                        // Handle empty result case (you may want to reset controls or show a message)
                        DataTable emptyDt = new DataTable();
                        // gv_ProdHourEntry.DataSource = emptyDt;
                        // gv_ProdHourEntry.DataBind();
                        // ViewState["dt"] = null;
                    }
                }
                catch (Exception ex)
                {
                }
            }

            dt.TableName = "Headerdata";
            dtt.TableName = "Bodydata";

            ds.Tables.Add(dt.Copy());
            ds.Tables.Add(dtt.Copy());

            return ds;
        }


        public DataTable BindGrid(string styleid, string clr, string prnt, string Key_number, string Premises, string Dates, string Dep_id, string LineNO, string Hour, string compCode, string ProcessCode, string PreOrderCode, string Prrecieveall, string Jobber)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] paramsToStore = new SqlParameter[14];
                paramsToStore[0] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
                paramsToStore[0].Size = 500;
                paramsToStore[0].Value = Premises.Trim();

                paramsToStore[1] = new SqlParameter("@DDAte", SqlDbType.NVarChar);
                paramsToStore[1].Size = 100;
                paramsToStore[1].Value = Dates;

                paramsToStore[2] = new SqlParameter("@Dept", SqlDbType.Int);
                paramsToStore[2].Value = Dep_id;

                paramsToStore[3] = new SqlParameter("@LineNo", SqlDbType.NVarChar);
                paramsToStore[3].Size = 100;
                paramsToStore[3].Value = LineNO.Trim();

                paramsToStore[4] = new SqlParameter("@Hour_no", SqlDbType.Int);
                paramsToStore[4].Value = Hour.Trim();

                paramsToStore[5] = new SqlParameter("@Styles", SqlDbType.NVarChar);
                paramsToStore[5].Size = 1000;
                paramsToStore[5].Value = styleid;

                paramsToStore[6] = new SqlParameter("@Print", SqlDbType.NVarChar);
                paramsToStore[6].Size = 1000;
                paramsToStore[6].Value = prnt;

                paramsToStore[7] = new SqlParameter("@Color", SqlDbType.NVarChar);
                paramsToStore[7].Size = 1000;
                paramsToStore[7].Value = clr;

                paramsToStore[8] = new SqlParameter("@LoginCompCode", SqlDbType.NVarChar);
                paramsToStore[8].Size = 500;
                paramsToStore[8].Value = compCode.Trim();

                paramsToStore[9] = new SqlParameter("@process_code", SqlDbType.VarChar);
                paramsToStore[9].Value = ProcessCode;

                paramsToStore[10] = new SqlParameter("@pr_ordercode", SqlDbType.VarChar);
                paramsToStore[10].Value = PreOrderCode;

                paramsToStore[11] = new SqlParameter("@pr_recievecode", SqlDbType.VarChar);
                paramsToStore[11].Value = Prrecieveall;

                paramsToStore[12] = new SqlParameter("@jobber", SqlDbType.Int);
                paramsToStore[12].Value = Jobber;

                paramsToStore[13] = new SqlParameter("@key_number", SqlDbType.VarChar);
                paramsToStore[13].Value = Key_number;

                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectHourWiseProdWithSize_new", paramsToStore).Tables[0];
            }
            catch (Exception ex)
            {
                // Handle specific exception or log it
                // Log the exception: ex.Message or ex.ToString()
            }
            return dt;
        }

        public DataTable BindGridFinishing(string styleid, string clr, string prnt, string Premises, string Dates, string Dep_id, string LineNO, string Hour, string compCode, string ProcessCode, string PreOrderCode, string Prrecieveall)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] paramsToStore = new SqlParameter[12];
                paramsToStore[0] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
                paramsToStore[0].Size = 500;
                paramsToStore[0].Value = Premises.Trim();
                paramsToStore[1] = new SqlParameter("@DDAte", SqlDbType.VarChar);
                paramsToStore[1].Value = Dates;

                paramsToStore[2] = new SqlParameter("@Dept", SqlDbType.VarChar);
                paramsToStore[2].Value = Dep_id;

                paramsToStore[3] = new SqlParameter("@LineNo", SqlDbType.NVarChar);
                paramsToStore[3].Size = 100;
                paramsToStore[3].Value = LineNO;

                paramsToStore[4] = new SqlParameter("@Hour_no", SqlDbType.Int);
                paramsToStore[4].Value = Hour;


                paramsToStore[5] = new SqlParameter("@Styles", SqlDbType.NVarChar);
                paramsToStore[5].Value = styleid;

                paramsToStore[6] = new SqlParameter("@LoginCompCode", SqlDbType.NVarChar);
                paramsToStore[6].Size = 500;
                paramsToStore[6].Value = compCode;

                paramsToStore[7] = new SqlParameter("@Color", SqlDbType.NVarChar);
                paramsToStore[7].Value = clr;

                paramsToStore[8] = new SqlParameter("@Print", SqlDbType.NVarChar);
                paramsToStore[8].Value = prnt;

                paramsToStore[9] = new SqlParameter("@process_code", SqlDbType.VarChar);
                paramsToStore[9].Value = ProcessCode;

                paramsToStore[10] = new SqlParameter("@pr_ordercode", SqlDbType.VarChar);
                paramsToStore[10].Value = PreOrderCode;

                paramsToStore[11] = new SqlParameter("@pr_recievecode", SqlDbType.VarChar);
                paramsToStore[11].Value = Prrecieveall;

                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_BindReceiveLineWise", paramsToStore).Tables[0];
            }
            catch
            {
            }
            return dt;
        }

        public DataTable BindHeaderText(DataTable dt)
        {
            string edp_number = string.Empty;

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (string.IsNullOrEmpty(edp_number))
                {
                    edp_number = dt.Rows[i]["edpNo"].ToString();
                }
                else
                {
                    edp_number = edp_number + "," + dt.Rows[i]["edpNo"].ToString();
                }
            }

            DataTable dtsize = GetSizeId(edp_number);
            DataTable dt1 = null;
            if (dtsize.Rows.Count > 0)
            {
                dt1 = changeHeaderTextOtherProcess(dtsize.Rows[0]["size_type"].ToString());
            }
            return dt1;
        }

        public DataTable changeHeaderTextOtherProcess(string sizeType)
        {
            string str = string.Empty;
            str = "select * from size_ma where id='" + sizeType + "'";
            DataTable dtsize = new DataTable();
            dtsize = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            return dtsize;

        }

        public DataTable GetSizeId(string edp_number)
        {
            DataTable dt = new DataTable();
            string str = string.Empty;
            str += "select top 1 SIZE_TYPE from STYLE_SIZE_DELIVERY where  EDP_NUMBER in ( select item from dbo.Split('" + edp_number + "',','))   ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            return dt;
        }

        public DataTable GenerateChallanNo(string Jobber, string compcode, string date, string keyNo, string processType)
        {
            //date = lbl_Date.Text;
            string str = string.Empty;
            string party = Jobber;
            str = "select [dbo].[OL_Fun_Generate_Chalan_Order_NoOrder] ('" + compcode + "','" + date + "', '" + keyNo + "','" + processType + "','" + party + "') ChalanNo";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            return dt;
            //if (dt.Rows.Count > 0)
            //    /*lblchallanno.Text =*/ dt.Rows[0]["ChalanNo"].ToString();
        }

        public DataTable GetDeliveryDateFun(string key_number)
        {
            string str = string.Empty;
            str = "SELECT CONVERT(varchar(15), MIN(FIRST_DELIVERY_DATE),106)FIRST_DELIVERY_DATE FROM STYLE_SIZE_DELIVERY  WHERE KEY_NUMBER='" + key_number + "'";
            DataTable dt = new DataTable();
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            //if (dt.Rows.Count > 0)
            //{
            //    GetDeliveryDate = dt.Rows[0]["FIRST_DELIVERY_DATE"].ToString();
            //}
            return dt;
        }

        public DataTable GetBuyerName(string id)
        {
            DataTable dt = new DataTable();
            string str = string.Empty;
            str += "select alias from pty_mt where id='" + id + "'";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            return dt;
        }

        public DataTable FillFloor(string CompCode)
        {
            DataTable dt = new DataTable();
            string str = "";
            str = "Select  '' Floor union All Select distinct [FLOOR] from [lineNo] where compcode ='" + CompCode + "' and Process =(Select JOBGroup from JOBCODE where Code = 3) and [Floor] <> ''";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            return dt;
        }
        #endregion CuttingReceived

        #region FabricAvg

        public DataTable GetFabricAvgdata(string key_number, string Ch_ord_no, string EDPNo, string OrderNo)
        {
            SqlParameter[] param = new SqlParameter[3];

            param[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
            param[0].Value = key_number;

            param[1] = new SqlParameter("@Ch_ord_no", SqlDbType.VarChar);
            param[1].Value = Ch_ord_no;

            param[2] = new SqlParameter("@Edpnumbers", SqlDbType.VarChar);
            param[2].Value = EDPNo;

            DataTable ds = new DataTable();
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_Cutting_Bom_Show_FF", param).Tables[0];


            //grd_ProductionAvg.DataSource = dt;
            //grd_ProductionAvg.DataBind();

            return ds;
            // DataTable dtempty = new DataTable();
            //grd_ProductionAvg.DataSource = dtempty;
            //grd_ProductionAvg.Rebind();
        }

        public DataTable FillCPLRemarks(string CplReq)
        {
            DataTable dt = new DataTable();
            string str = "Select '' Remark,'' CplReq Union ";
            str += "Select Remark,CplReq from tbl_ProductionRemark where  CplReq = '' ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            return dt;
        }

        public DataTable BindGridJobberBase(string Style, string KeyNo, string Jobber, string Premises, string Dates, string Dep_id, string LineNO, string Hour, string compCode,
            string ProcessCode, string PreOrderCode, string Prrecieveall
            )
        {
            DataTable dtt = new DataTable();
            try
            {
                dtt = BindGrid(Style, "", "", KeyNo, Premises, Dates, Dep_id, LineNO, Hour, compCode,
                                   ProcessCode, PreOrderCode, Prrecieveall, Jobber);
            }
            catch
            { }
            //ViewState["dt"] = dtt;
            //gv_ProdHourEntry.DataSource = dtt;
            //gv_ProdHourEntry.DataBind();
            return dtt;
        }

        #endregion FabricAvg

        public DataSet BindGridJobberWise(string Jobber, string AliasName, string Dep_id, string Styles, string keyNo, string Premises, string Dates, string compCode, string Mode, string LineNO, string Hour,
                                  string ProcessCode, string PreOrderCode, string Prrecieveall)
        {
            DataSet ds = new DataSet();
            DataTable dt1 = new DataTable();
            DataTable dt2 = new DataTable();
            DataTable dt3 = new DataTable();
            if (Jobber != "0")
            {
                string str = string.Empty;
                str += "select top 1 Alias,NAME from Alias_Master left join PTY_MT on PTY_MT.Id=Alias_Master.Party   where CompCode='" + compCode + "' and party='" + Jobber + "'  ";
                DataTable dt = new DataTable();
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
                if (dt.Rows.Count > 0)
                {
                    AliasName = dt.Rows[0]["Alias"].ToString();
                }
                else
                {
                    AliasName = Jobber;
                }
                if (Mode == "Add Mode" && Dep_id != "13" && Dep_id != "94" && Dep_id != "200" && Dep_id != "196" && Dep_id != "166")
                {
                    dt1 = BindGridJobberBase(Styles, keyNo, Jobber, Premises, Dates, Dep_id, LineNO, Hour, compCode, ProcessCode, PreOrderCode, Prrecieveall);
                    dt2 = BindHeaderText(dt1);
                }

                // GenerateChallanNo(Jobber, compCode, Dates, keyNo, Dep_id);
                dt2.TableName = "Headerdata";
                dt1.TableName = "Bodydata";
                dt3.TableName = "AliasName";
                dt3.Columns.Add("AliasName", typeof(string));
                dt3.Rows.Add(AliasName);

                ds.Tables.Add(dt1.Copy());
                ds.Tables.Add(dt2.Copy());
                ds.Tables.Add(dt3.Copy());
            }

            else
            {
                DataSet ds1 = new DataSet();
                return ds1;
                //gv_ProdHourEntry.DataSource = dt;
                //gv_ProdHourEntry.DataBind();
            }
            return ds;
        }

        #region FabricDetails

        public void SaveLineWiseRecord(List<ProductionEntrySizeWise> entrydata, string LoginName, string UserHostAddress, string ddlCompany)
        {
            try
            {
                int ret = 0;
                foreach (var entry in entrydata)
                {
                    // Here you would access the properties of each entry like entry.OrderNo, entry.StyleID, etc.
                    if (entry.txt_CurrentQty1 != 0 || entry.txt_CurrentQty2 != 0 || entry.txt_CurrentQty3 != 0 || entry.txt_CurrentQty4 != 0 || entry.txt_CurrentQty5 != 0 || entry.txt_CurrentQty6 != 0 || entry.txt_CurrentQty7 != 0 || entry.txt_CurrentQty8 != 0 || entry.txt_CurrentQty9 != 0 || entry.txt_CurrentQty10 != 0 || entry.txt_CurrentQty11 != 0 || entry.txt_CurrentQty12 != 0 || entry.txt_CurrentQty13 != 0 || entry.txt_CurrentQty14 != 0 || entry.txt_CurrentQty15 != 0)
                    {
                        SqlParameter[] paramsToStore = new SqlParameter[32];

                        paramsToStore[0] = new SqlParameter("@OrderNum", SqlDbType.NVarChar);
                        paramsToStore[0].Size = 200;
                        paramsToStore[0].Value = entry.lbl_OrderNo;  // Use properties from the entry

                        paramsToStore[1] = new SqlParameter("@Style", SqlDbType.NVarChar);
                        paramsToStore[1].Size = 200;
                        paramsToStore[1].Value = entry.lbl_StyleID;

                        paramsToStore[2] = new SqlParameter("@ColorID", SqlDbType.Int);
                        paramsToStore[2].Value = entry.lbl_ColorID;

                        paramsToStore[3] = new SqlParameter("@PrintID", SqlDbType.Int);
                        paramsToStore[3].Value = entry.lbl_PrintID;

                        paramsToStore[4] = new SqlParameter("@ss1", SqlDbType.Int);
                        paramsToStore[4].Value = entry.txt_CurrentQty1;

                        paramsToStore[5] = new SqlParameter("@ss2", SqlDbType.Int);
                        paramsToStore[5].Value = entry.txt_CurrentQty2;

                        paramsToStore[6] = new SqlParameter("@ss3", SqlDbType.Int);
                        paramsToStore[6].Value = entry.txt_CurrentQty3;

                        paramsToStore[7] = new SqlParameter("@ss4", SqlDbType.Int);
                        paramsToStore[7].Value = entry.txt_CurrentQty4;

                        paramsToStore[8] = new SqlParameter("@ss5", SqlDbType.Int);
                        paramsToStore[8].Value = entry.txt_CurrentQty5;

                        paramsToStore[9] = new SqlParameter("@ss6", SqlDbType.Int);
                        paramsToStore[9].Value = entry.txt_CurrentQty6;

                        paramsToStore[10] = new SqlParameter("@ss7", SqlDbType.Int);
                        paramsToStore[10].Value = entry.txt_CurrentQty7;

                        paramsToStore[11] = new SqlParameter("@ss8", SqlDbType.Int);
                        paramsToStore[11].Value = entry.txt_CurrentQty8;

                        paramsToStore[12] = new SqlParameter("@ss9", SqlDbType.Int);
                        paramsToStore[12].Value = entry.txt_CurrentQty9;

                        paramsToStore[13] = new SqlParameter("@ss10", SqlDbType.Int);
                        paramsToStore[13].Value = entry.txt_CurrentQty10;

                        paramsToStore[14] = new SqlParameter("@ss11", SqlDbType.Int);
                        paramsToStore[14].Value = entry.txt_CurrentQty11;

                        paramsToStore[15] = new SqlParameter("@ss12", SqlDbType.Int);
                        paramsToStore[15].Value = entry.txt_CurrentQty12;

                        paramsToStore[16] = new SqlParameter("@ss13", SqlDbType.Int);
                        paramsToStore[16].Value = entry.txt_CurrentQty13;

                        paramsToStore[17] = new SqlParameter("@ss14", SqlDbType.Int);
                        paramsToStore[17].Value = entry.txt_CurrentQty14;

                        paramsToStore[18] = new SqlParameter("@ss15", SqlDbType.Int);
                        paramsToStore[18].Value = entry.txt_CurrentQty15;

                        paramsToStore[19] = new SqlParameter("@Date", SqlDbType.NVarChar);
                        paramsToStore[19].Size = 50;
                        paramsToStore[19].Value = entry.Date.Trim();

                        paramsToStore[20] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                        paramsToStore[20].Size = 50;
                        paramsToStore[20].Value = entry.Premises.Trim();

                        paramsToStore[21] = new SqlParameter("@Line_No", SqlDbType.NVarChar);
                        paramsToStore[21].Size = 10;
                        paramsToStore[21].Value = entry.LineNo.Trim();

                        paramsToStore[22] = new SqlParameter("Hour_No", SqlDbType.Int);
                        paramsToStore[22].Value = entry.Hour;

                        paramsToStore[23] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                        paramsToStore[23].Size = 50;
                        paramsToStore[23].Value = LoginName;

                        paramsToStore[24] = new SqlParameter("@ComputerName", SqlDbType.NVarChar);
                        paramsToStore[24].Size = 50;
                        paramsToStore[24].Value = UserHostAddress;

                        paramsToStore[25] = new SqlParameter("@dep_id", SqlDbType.Int);
                        paramsToStore[25].Size = 50;
                        paramsToStore[25].Value = entry.Dep_ID;

                        paramsToStore[26] = new SqlParameter("@process_code", SqlDbType.VarChar);
                        paramsToStore[26].Value = entry.Process_code;

                        paramsToStore[27] = new SqlParameter("@pr_ordercode", SqlDbType.VarChar);
                        paramsToStore[27].Value = entry.pr_ordercode;

                        paramsToStore[28] = new SqlParameter("@pr_recievecode", SqlDbType.VarChar);
                        paramsToStore[28].Value = entry.pr_recieveall;

                        paramsToStore[29] = new SqlParameter("@remark", SqlDbType.VarChar);
                        paramsToStore[29].Value = entry.remark;

                        paramsToStore[30] = new SqlParameter("@Floor", SqlDbType.VarChar);
                        paramsToStore[30].Value = entry.Floor;

                        paramsToStore[31] = new SqlParameter("@AliasCompany", SqlDbType.VarChar);
                        paramsToStore[31].Value = ddlCompany;

                        int ret2 = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_InsertLine_new", paramsToStore);
                        ret += ret2;
                    }
                }

                // Notify user if any records were inserted
                if (ret != 0)
                {
                    // Success message or logic
                    //ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Data Submitted Successfully.');", true);
                }
                else
                {
                    // Error message or logic
                    //ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Some Error Occured, Please Try Again.');", true);
                }
            }
            catch (Exception ex)
            {
                // Log the exception or handle it as necessary
                //ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('An error occurred: " + ex.Message + "');", true);
            }
        }

        int SaveRecord(List<ProductionEntrySizeWise> entrydata, string Mode, string LineNo, string HourNo, string LoginName, string UserHostAddress, string Date, string ChallanNo, string ddlCompany, string ddlJobber, string KeyNo)
        {
            try
            {
                int ret2 = 0;
                if (Mode == "1")
                {
                    foreach (var entry in entrydata)
                    {
                        // Here you would access the properties of each entry like entry.OrderNo, entry.StyleID, etc.
                        if (entry.txt_CurrentQty1 != 0 || entry.txt_CurrentQty2 != 0 || entry.txt_CurrentQty3 != 0 || entry.txt_CurrentQty4 != 0 || entry.txt_CurrentQty5 != 0 || entry.txt_CurrentQty6 != 0 || entry.txt_CurrentQty7 != 0 || entry.txt_CurrentQty8 != 0 || entry.txt_CurrentQty9 != 0 || entry.txt_CurrentQty10 != 0 || entry.txt_CurrentQty11 != 0 || entry.txt_CurrentQty12 != 0 || entry.txt_CurrentQty13 != 0 || entry.txt_CurrentQty14 != 0 || entry.txt_CurrentQty15 != 0)
                        {
                            SqlParameter[] paramsToStore = new SqlParameter[36];


                            paramsToStore[0] = new SqlParameter("@OrderNum", SqlDbType.NVarChar);
                            paramsToStore[0].Size = 200;
                            paramsToStore[0].Value = entry.lbl_OrderNo;

                            paramsToStore[1] = new SqlParameter("@Style", SqlDbType.NVarChar);
                            paramsToStore[1].Size = 200;
                            paramsToStore[1].Value = entry.lbl_StyleID;

                            paramsToStore[2] = new SqlParameter("@ColorID", SqlDbType.Int);
                            paramsToStore[2].Value = entry.lbl_ColorID;

                            paramsToStore[3] = new SqlParameter("@PrintID", SqlDbType.Int);
                            paramsToStore[3].Value = entry.lbl_PrintID;

                            paramsToStore[4] = new SqlParameter("@ss1", SqlDbType.Int);
                            paramsToStore[4].Value = entry.txt_CurrentQty1;

                            paramsToStore[5] = new SqlParameter("@ss2", SqlDbType.Int);
                            paramsToStore[5].Value = entry.txt_CurrentQty2;

                            paramsToStore[6] = new SqlParameter("@ss3", SqlDbType.Int);
                            paramsToStore[6].Value = entry.txt_CurrentQty3;

                            paramsToStore[7] = new SqlParameter("@ss4", SqlDbType.Int);
                            paramsToStore[7].Value = entry.txt_CurrentQty4;

                            paramsToStore[8] = new SqlParameter("@ss5", SqlDbType.Int);
                            paramsToStore[8].Value = entry.txt_CurrentQty5;

                            paramsToStore[9] = new SqlParameter("@ss6", SqlDbType.Int);
                            paramsToStore[9].Value = entry.txt_CurrentQty6;

                            paramsToStore[10] = new SqlParameter("@ss7", SqlDbType.Int);
                            paramsToStore[10].Value = entry.txt_CurrentQty7;

                            paramsToStore[11] = new SqlParameter("@ss8", SqlDbType.Int);
                            paramsToStore[11].Value = entry.txt_CurrentQty8;

                            paramsToStore[12] = new SqlParameter("@ss9", SqlDbType.Int);
                            paramsToStore[12].Value = entry.txt_CurrentQty9;

                            paramsToStore[13] = new SqlParameter("@ss10", SqlDbType.Int);
                            paramsToStore[13].Value = entry.txt_CurrentQty10;

                            paramsToStore[14] = new SqlParameter("@ss11", SqlDbType.Int);
                            paramsToStore[14].Value = entry.txt_CurrentQty11;

                            paramsToStore[15] = new SqlParameter("@ss12", SqlDbType.Int);
                            paramsToStore[15].Value = entry.txt_CurrentQty12;

                            paramsToStore[16] = new SqlParameter("@ss13", SqlDbType.Int);
                            paramsToStore[16].Value = entry.txt_CurrentQty13;

                            paramsToStore[17] = new SqlParameter("@ss14", SqlDbType.Int);
                            paramsToStore[17].Value = entry.txt_CurrentQty14;

                            paramsToStore[18] = new SqlParameter("@ss15", SqlDbType.Int);
                            paramsToStore[18].Value = entry.txt_CurrentQty15;

                            paramsToStore[19] = new SqlParameter("@Date", SqlDbType.NVarChar);
                            paramsToStore[19].Size = 50;
                            paramsToStore[19].Value = entry.Date;

                            paramsToStore[20] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                            paramsToStore[20].Size = 50;
                            paramsToStore[20].Value = entry.Premises;

                            paramsToStore[21] = new SqlParameter("@Line_No", SqlDbType.NVarChar);
                            paramsToStore[21].Size = 10;
                            paramsToStore[21].Value = entry.LineNo.Trim();

                            paramsToStore[22] = new SqlParameter("Hour_No", SqlDbType.Int);
                            paramsToStore[22].Value = entry.Hour;

                            paramsToStore[23] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                            paramsToStore[23].Size = 50;
                            paramsToStore[23].Value = LoginName;

                            paramsToStore[24] = new SqlParameter("@ComputerName", SqlDbType.NVarChar);
                            paramsToStore[24].Size = 50;
                            paramsToStore[24].Value = UserHostAddress;  //commanclass.GetComputer_LanIP(); //"192.168.85.32.41";

                            paramsToStore[25] = new SqlParameter("@dep_id", SqlDbType.Int);
                            paramsToStore[25].Size = 50;
                            paramsToStore[25].Value = entry.Dep_ID;

                            paramsToStore[26] = new SqlParameter("@process_code", SqlDbType.VarChar);
                            paramsToStore[26].Value = entry.Process_code;

                            paramsToStore[27] = new SqlParameter("@pr_ordercode", SqlDbType.VarChar);
                            paramsToStore[27].Value = entry.pr_ordercode;

                            paramsToStore[28] = new SqlParameter("@pr_recievecode", SqlDbType.VarChar);
                            paramsToStore[28].Value = entry.pr_recieveall;

                            paramsToStore[29] = new SqlParameter("@challanNo", SqlDbType.VarChar);
                            paramsToStore[29].Value = ChallanNo;
                            paramsToStore[30] = new SqlParameter("@jobber", SqlDbType.Int);
                            paramsToStore[30].Value = Convert.ToInt32(ddlJobber);
                            paramsToStore[31] = new SqlParameter("@keyNoParam", SqlDbType.VarChar);
                            paramsToStore[31].Value = KeyNo;
                            paramsToStore[32] = new SqlParameter("@edpNoParam", SqlDbType.VarChar);
                            paramsToStore[32].Value = entry.lbledpno;
                            paramsToStore[33] = new SqlParameter("@remark", SqlDbType.VarChar);
                            paramsToStore[33].Value = entry.remark;
                            paramsToStore[34] = new SqlParameter("@Floor", SqlDbType.VarChar);
                            paramsToStore[34].Value = entry.Floor;

                            paramsToStore[35] = new SqlParameter("@AliasCompany", SqlDbType.Int);
                            paramsToStore[35].Value = 2;

                            ret2 = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_InsertHourWiseProd_Size_new", paramsToStore);
                            ret2++;
                        }
                    }



                    string LogS = " GetProductionLogTransNo '" + Date + "' ";
                    var TransNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, LogS);

                    LogS = " Sp_Production_log '" + ChallanNo + "','" + Date + "','" + TransNo + "', 'After','" + LoginName + "', '" + UserHostAddress + "'";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, LogS);

                }
                else // Edit Mode
                {
                    string LogS = " GetProductionLogTransNo '" + Date + "' ";
                    var TransNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, LogS);

                    LogS = " Sp_Production_log '" + ChallanNo + "','" + Date + "','" + TransNo + "', 'Before','" + LoginName + "', '" + UserHostAddress + "'";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, LogS);



                    foreach (var entry in entrydata)
                    {
                        if (entry.txt_CurrentQty1 != 0 || entry.txt_CurrentQty2 != 0 || entry.txt_CurrentQty3 != 0 || entry.txt_CurrentQty4 != 0 || entry.txt_CurrentQty5 != 0 || entry.txt_CurrentQty6 != 0 || entry.txt_CurrentQty7 != 0 || entry.txt_CurrentQty8 != 0 || entry.txt_CurrentQty9 != 0 || entry.txt_CurrentQty10 != 0 || entry.txt_CurrentQty11 != 0 || entry.txt_CurrentQty12 != 0 || entry.txt_CurrentQty13 != 0 || entry.txt_CurrentQty14 != 0 || entry.txt_CurrentQty15 != 0)
                        {


                            SqlParameter[] paramsToStore = new SqlParameter[35];

                            paramsToStore[0] = new SqlParameter("@OrderNum", SqlDbType.NVarChar);
                            paramsToStore[0].Size = 200;
                            paramsToStore[0].Value = entry.lbl_OrderNo;

                            paramsToStore[1] = new SqlParameter("@Style", SqlDbType.NVarChar);
                            paramsToStore[1].Size = 200;
                            paramsToStore[1].Value = entry.lbl_StyleID;

                            paramsToStore[2] = new SqlParameter("@ColorID", SqlDbType.Int);
                            paramsToStore[2].Value = entry.lbl_ColorID;

                            paramsToStore[3] = new SqlParameter("@PrintID", SqlDbType.Int);
                            paramsToStore[3].Value = entry.lbl_PrintID;

                            paramsToStore[4] = new SqlParameter("@ss1", SqlDbType.Int);
                            paramsToStore[4].Value = entry.txt_CurrentQty1;

                            paramsToStore[5] = new SqlParameter("@ss2", SqlDbType.Int);
                            paramsToStore[5].Value = entry.txt_CurrentQty2;

                            paramsToStore[6] = new SqlParameter("@ss3", SqlDbType.Int);
                            paramsToStore[6].Value = entry.txt_CurrentQty3;

                            paramsToStore[7] = new SqlParameter("@ss4", SqlDbType.Int);
                            paramsToStore[7].Value = entry.txt_CurrentQty4;

                            paramsToStore[8] = new SqlParameter("@ss5", SqlDbType.Int);
                            paramsToStore[8].Value = entry.txt_CurrentQty5;

                            paramsToStore[9] = new SqlParameter("@ss6", SqlDbType.Int);
                            paramsToStore[9].Value = entry.txt_CurrentQty6;

                            paramsToStore[10] = new SqlParameter("@ss7", SqlDbType.Int);
                            paramsToStore[10].Value = entry.txt_CurrentQty7;

                            paramsToStore[11] = new SqlParameter("@ss8", SqlDbType.Int);
                            paramsToStore[11].Value = entry.txt_CurrentQty8;

                            paramsToStore[12] = new SqlParameter("@ss9", SqlDbType.Int);
                            paramsToStore[12].Value = entry.txt_CurrentQty9;

                            paramsToStore[13] = new SqlParameter("@ss10", SqlDbType.Int);
                            paramsToStore[13].Value = entry.txt_CurrentQty10;

                            paramsToStore[14] = new SqlParameter("@ss11", SqlDbType.Int);
                            paramsToStore[14].Value = entry.txt_CurrentQty11;

                            paramsToStore[15] = new SqlParameter("@ss12", SqlDbType.Int);
                            paramsToStore[15].Value = entry.txt_CurrentQty12;

                            paramsToStore[16] = new SqlParameter("@ss13", SqlDbType.Int);
                            paramsToStore[16].Value = entry.txt_CurrentQty13;

                            paramsToStore[17] = new SqlParameter("@ss14", SqlDbType.Int);
                            paramsToStore[17].Value = entry.txt_CurrentQty14;

                            paramsToStore[18] = new SqlParameter("@ss15", SqlDbType.Int);
                            paramsToStore[18].Value = entry.txt_CurrentQty15;

                            paramsToStore[19] = new SqlParameter("@Date", SqlDbType.NVarChar);
                            paramsToStore[19].Size = 50;
                            paramsToStore[19].Value = entry.Date.Trim();

                            paramsToStore[20] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                            paramsToStore[20].Size = 50;
                            paramsToStore[20].Value = entry.Premises.Trim();

                            paramsToStore[21] = new SqlParameter("@Line_No", SqlDbType.NVarChar);
                            paramsToStore[21].Size = 10;
                            paramsToStore[21].Value = LineNo;

                            paramsToStore[22] = new SqlParameter("Hour_No", SqlDbType.Int);
                            paramsToStore[22].Value = LineNo;
                            paramsToStore[23] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                            paramsToStore[23].Size = 50;
                            paramsToStore[23].Value = LoginName;

                            paramsToStore[24] = new SqlParameter("@ComputerName", SqlDbType.NVarChar);
                            paramsToStore[24].Size = 50;
                            paramsToStore[24].Value = UserHostAddress;

                            paramsToStore[25] = new SqlParameter("@dep_id", SqlDbType.Int);
                            paramsToStore[25].Size = 50;
                            paramsToStore[25].Value = entry.Dep_ID;

                            paramsToStore[26] = new SqlParameter("@process_code", SqlDbType.VarChar);
                            paramsToStore[26].Value = entry.Process_code;

                            paramsToStore[27] = new SqlParameter("@pr_ordercode", SqlDbType.VarChar);
                            paramsToStore[27].Value = entry.pr_ordercode;

                            paramsToStore[28] = new SqlParameter("@pr_recievecode", SqlDbType.VarChar);
                            paramsToStore[28].Value = entry.pr_recieveall;

                            paramsToStore[29] = new SqlParameter("@ChallanOrdNo", SqlDbType.VarChar);
                            paramsToStore[29].Value = ChallanNo;
                            paramsToStore[30] = new SqlParameter("@jobber", SqlDbType.Int);
                            paramsToStore[30].Value = Convert.ToInt32(ddlJobber);
                            paramsToStore[31] = new SqlParameter("@remark", SqlDbType.VarChar);
                            paramsToStore[31].Value = entry.remark;

                            paramsToStore[32] = new SqlParameter("@edp_Number", SqlDbType.VarChar);
                            paramsToStore[32].Size = 50;
                            paramsToStore[32].Value = entry.lbledpno;

                            paramsToStore[34] = new SqlParameter("@AliasCompany", SqlDbType.VarChar);
                            paramsToStore[34].Value = 2;

                            ret2 = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_UpdateReceive", paramsToStore);
                            ret2++;
                        }


                    }
                    LogS = " Sp_Production_log '" + ChallanNo + "','" + Date + "','" + TransNo + "', 'After','" + LoginName + "', '" + UserHostAddress + "'";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, LogS);
                }
                return ret2;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public int ManageFabricAvgData(List<ProductionEntrySizeWise> Challandata, FinalSaveFabricAvgDataRequest request,
             string challanNo,
             string lblMode,
             string Dep_ID,
             string ExtraChk,
             string KeyNo,
             string OrderName,
             string Premises,
             string LoginName,
             string UserHostAddress,
             string Date,
             string ddlCompany,
             string ddlJobber,
             string SpeardingStartTime,
             string SpeardingEndTime,
             string CuttingStartTime,
             string CuttingEndTime,
             string TableNo)
        {
            try
            {
                List<FinalSaveFabricAvgData> Finaldata = request.Finaldata;
                string EDPQTy = GetStringEDPQty(Challandata, Finaldata);
                string ProdAvg = ProductionAvgString(Challandata, Finaldata);
                string returnValue = FinalSave(Challandata, Finaldata, challanNo, lblMode, Dep_ID, ExtraChk, KeyNo, OrderName, Premises, LoginName, UserHostAddress, Date, ddlCompany, ddlJobber);
                if (returnValue != "Not Insertted Data !!")
                {
                    return 1;
                }
                else
                {
                    return 0;
                }
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public string ProductionAvgString(List<ProductionEntrySizeWise> Challandata, List<FinalSaveFabricAvgData> Finaldata)
        {
            string AllValues = string.Empty;

            foreach (var entry in Challandata)
            {

                float CalQty = ((entry.txtFinalAvg * entry.txtWastage) / 100) + ((entry.txtFinalAvg * entry.Cpl_Wastage) / 100) + entry.txtFinalAvg;


                AllValues += entry.lblfabid + "*Fabric" + "|" + entry.lbl_PrintID + "*Print" + "|" + entry.lbl_ColorID + "*Color" + "|" + entry.lblqualityId + "*Quality" + "|" + entry.lblProcessFabric + "*Process" + "|" + entry.lblpunitid + "*UOM" + "|" + Math.Round(CalQty, 2) + "*FAvg" + ",";

            }
            return AllValues.TrimEnd(',');
        }

        public string GetStringEDPQty(List<ProductionEntrySizeWise> Challandata, List<FinalSaveFabricAvgData> Finaldata)
        {
            string AllEDPQTY = string.Empty;

            foreach (var entry in Challandata)
            {
                int tot_qty = 0;
                if (entry.txt_CurrentQty1 != 0 || entry.txt_CurrentQty2 != 0 || entry.txt_CurrentQty3 != 0 || entry.txt_CurrentQty4 != 0 || entry.txt_CurrentQty5 != 0 || entry.txt_CurrentQty6 != 0 || entry.txt_CurrentQty7 != 0 || entry.txt_CurrentQty8 != 0 || entry.txt_CurrentQty9 != 0 || entry.txt_CurrentQty10 != 0 || entry.txt_CurrentQty11 != 0 || entry.txt_CurrentQty12 != 0 || entry.txt_CurrentQty13 != 0 || entry.txt_CurrentQty14 != 0 || entry.txt_CurrentQty15 != 0)
                {
                    tot_qty = (entry.txt_CurrentQty1) + (entry.txt_CurrentQty2) + (entry.txt_CurrentQty3) + (entry.txt_CurrentQty4) + (entry.txt_CurrentQty5) + (entry.txt_CurrentQty6) + (entry.txt_CurrentQty7) + (entry.txt_CurrentQty8) + (entry.txt_CurrentQty9) + (entry.txt_CurrentQty10) + (entry.txt_CurrentQty11) + (entry.txt_CurrentQty12) + (entry.txt_CurrentQty13) + (entry.txt_CurrentQty14) + (entry.txt_CurrentQty15);
                    AllEDPQTY += entry.lbledpno + "*" + tot_qty + ",";
                }
            }
            return AllEDPQTY.TrimEnd(',');

        }

        public string FinalSave(List<ProductionEntrySizeWise> Challandata, List<FinalSaveFabricAvgData> Finaldata, string challanNo, string lblMode, string Dep_ID
            , string ExtraChk, string KeyNo, string OrderName, string Premises, string LoginName, string UserHostAddress, string Date, string ddlCompany, string ddlJobber)
        {
            try
            {
                string IP = "";
                string strHostName = "";

                string StyleID = Finaldata[0].lbl_StyleID;

                DateTime datetime = Convert.ToDateTime(DateTime.Now.ToString());
                strHostName = Dns.GetHostName();
                IPHostEntry ipEntry = Dns.GetHostEntry(strHostName);
                IPAddress[] addr = ipEntry.AddressList;
                IP = addr[1].ToString();
                string UserName = Environment.UserName;
                string softUserName = "UserHostAddress";  //commanclass.GetComputer_LanIP();

                int ret = 0;
                string ch_ord_no = "";

                if (lblMode == "Add Mode")
                    ch_ord_no = challanNo;
                else
                    ch_ord_no = Finaldata[0].lbl_OrderNo;

                if (lblMode == "Add Mode")
                {
                    if (challanNo == "")
                    {
                        return "Not Insertted Data !!";
                    }
                    if (Save_AfterFF(Finaldata, challanNo, LoginName, KeyNo) == true)
                    {
                        try
                        {
                            string StrCheck = string.Empty;
                            DataTable dt = new DataTable();

                            StrCheck = "Select * from Production where Ch_Ord_No='" + challanNo + "' ";
                            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrCheck).Tables[0];
                            if (dt.Rows.Count > 0)
                            {
                                GenerateChallanNo(ddlJobber, Premises, Date, KeyNo, Dep_ID);
                            }

                            string str = " Update OrderWise Set Act_Complete_Date = (Select MIN(Ch_Ord_Dt) from Production P Left Join Export_Order_Detail EOD ";
                            str += " on P.edpNo = EOD.EDP_NUMBER where  poProcessType = 3 and P.keyNo = Key_no and EOD.STYLE = OrderWise.STYLE_NO),Status='Complete' ";
                            str += " where ACT_NAME = 824 and Key_no in (Select KeyNo from Production  where  poProcessType = 3)  and Act_Complete_Date is Null  ";
                            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

                            foreach (var entry in Challandata)
                            {

                                if (entry.txt_CurrentQty1 != 0 || entry.txt_CurrentQty2 != 0 || entry.txt_CurrentQty3 != 0 || entry.txt_CurrentQty4 != 0 || entry.txt_CurrentQty5 != 0 || entry.txt_CurrentQty6 != 0 || entry.txt_CurrentQty7 != 0 || entry.txt_CurrentQty8 != 0 || entry.txt_CurrentQty9 != 0 || entry.txt_CurrentQty10 != 0 || entry.txt_CurrentQty11 != 0 || entry.txt_CurrentQty12 != 0 || entry.txt_CurrentQty13 != 0 || entry.txt_CurrentQty14 != 0 || entry.txt_CurrentQty15 != 0)
                                {
                                    SqlParameter[] paramsToStore = new SqlParameter[36];
                                    paramsToStore[0] = new SqlParameter("@OrderNum", SqlDbType.NVarChar);
                                    paramsToStore[0].Size = 200;
                                    paramsToStore[0].Value = entry.lbl_OrderNo;

                                    paramsToStore[1] = new SqlParameter("@Style", SqlDbType.NVarChar);
                                    paramsToStore[1].Size = 200;
                                    paramsToStore[1].Value = entry.lbl_StyleID;

                                    paramsToStore[2] = new SqlParameter("@ColorID", SqlDbType.Int);
                                    paramsToStore[2].Value = entry.lbl_ColorID;


                                    paramsToStore[3] = new SqlParameter("@PrintID", SqlDbType.Int);
                                    paramsToStore[3].Value = entry.lbl_PrintID;

                                    paramsToStore[4] = new SqlParameter("@ss1", SqlDbType.Int);
                                    paramsToStore[4].Value = entry.txt_CurrentQty1;

                                    paramsToStore[5] = new SqlParameter("@ss2", SqlDbType.Int);
                                    paramsToStore[5].Value = entry.txt_CurrentQty2;

                                    paramsToStore[6] = new SqlParameter("@ss3", SqlDbType.Int);
                                    paramsToStore[6].Value = entry.txt_CurrentQty3;

                                    paramsToStore[7] = new SqlParameter("@ss4", SqlDbType.Int);
                                    paramsToStore[7].Value = entry.txt_CurrentQty4;

                                    paramsToStore[8] = new SqlParameter("@ss5", SqlDbType.Int);
                                    paramsToStore[8].Value = entry.txt_CurrentQty5;

                                    paramsToStore[9] = new SqlParameter("@ss6", SqlDbType.Int);
                                    paramsToStore[9].Value = entry.txt_CurrentQty6;

                                    paramsToStore[10] = new SqlParameter("@ss7", SqlDbType.Int);
                                    paramsToStore[10].Value = entry.txt_CurrentQty7;

                                    paramsToStore[11] = new SqlParameter("@ss8", SqlDbType.Int);
                                    paramsToStore[11].Value = entry.txt_CurrentQty8;

                                    paramsToStore[12] = new SqlParameter("@ss9", SqlDbType.Int);
                                    paramsToStore[12].Value = entry.txt_CurrentQty9;

                                    paramsToStore[13] = new SqlParameter("@ss10", SqlDbType.Int);
                                    paramsToStore[13].Value = entry.txt_CurrentQty10;

                                    paramsToStore[14] = new SqlParameter("@ss11", SqlDbType.Int);
                                    paramsToStore[14].Value = entry.txt_CurrentQty11;

                                    paramsToStore[15] = new SqlParameter("@ss12", SqlDbType.Int);
                                    paramsToStore[15].Value = entry.txt_CurrentQty12;

                                    paramsToStore[16] = new SqlParameter("@ss13", SqlDbType.Int);
                                    paramsToStore[16].Value = entry.txt_CurrentQty13;

                                    paramsToStore[17] = new SqlParameter("@ss14", SqlDbType.Int);
                                    paramsToStore[17].Value = entry.txt_CurrentQty14;

                                    paramsToStore[18] = new SqlParameter("@ss15", SqlDbType.Int);
                                    paramsToStore[18].Value = entry.txt_CurrentQty15;

                                    paramsToStore[19] = new SqlParameter("@Date", SqlDbType.NVarChar);
                                    paramsToStore[19].Size = 50;
                                    paramsToStore[19].Value = entry.Date;

                                    paramsToStore[20] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                                    paramsToStore[20].Size = 50;
                                    paramsToStore[20].Value = entry.Premises;

                                    paramsToStore[21] = new SqlParameter("@Line_No", SqlDbType.NVarChar);
                                    paramsToStore[21].Size = 10;
                                    paramsToStore[21].Value = entry.LineNo.Trim();

                                    paramsToStore[22] = new SqlParameter("Hour_No", SqlDbType.Int);
                                    paramsToStore[22].Value = entry.Hour;

                                    paramsToStore[23] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                                    paramsToStore[23].Size = 50;
                                    paramsToStore[23].Value = LoginName;

                                    paramsToStore[24] = new SqlParameter("@ComputerName", SqlDbType.NVarChar);
                                    paramsToStore[24].Size = 50;
                                    paramsToStore[24].Value = UserHostAddress;  //commanclass.GetComputer_LanIP(); //"192.168.85.32.41";

                                    paramsToStore[25] = new SqlParameter("@dep_id", SqlDbType.Int);
                                    paramsToStore[25].Size = 50;
                                    paramsToStore[25].Value = entry.Dep_ID;


                                    paramsToStore[26] = new SqlParameter("@process_code", SqlDbType.VarChar);
                                    paramsToStore[26].Value = entry.Process_code;

                                    paramsToStore[27] = new SqlParameter("@pr_ordercode", SqlDbType.VarChar);
                                    paramsToStore[27].Value = entry.pr_ordercode;

                                    paramsToStore[28] = new SqlParameter("@pr_recievecode", SqlDbType.VarChar);
                                    paramsToStore[28].Value = entry.pr_recieveall;


                                    paramsToStore[29] = new SqlParameter("@challanNo", SqlDbType.VarChar);
                                    paramsToStore[29].Value = challanNo;
                                    paramsToStore[30] = new SqlParameter("@jobber", SqlDbType.Int);
                                    paramsToStore[30].Value = Convert.ToInt32(ddlJobber);

                                    paramsToStore[31] = new SqlParameter("@keyNoParam", SqlDbType.VarChar);
                                    paramsToStore[31].Value = KeyNo;

                                    paramsToStore[32] = new SqlParameter("@edpNoParam", SqlDbType.VarChar);
                                    paramsToStore[32].Value = entry.lbledpno;
                                    paramsToStore[33] = new SqlParameter("@remark", SqlDbType.VarChar);
                                    paramsToStore[33].Value = entry.remark;
                                    paramsToStore[34] = new SqlParameter("@Floor", SqlDbType.VarChar);
                                    paramsToStore[34].Value = entry.Floor;

                                    paramsToStore[35] = new SqlParameter("@AliasCompany", SqlDbType.Int);
                                    paramsToStore[35].Value = 2;

                                    int ret2 = 0;
                                    ret2 = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_InsertHourWiseProd_Size_new", paramsToStore);
                                    ret = ret + ret2;
                                }

                            }
                            if (ret > 0)
                            {
                                List<TagRollsdata> rollsData = new List<TagRollsdata>();
                                if (Finaldata != null && Finaldata.Count > 0)
                                {
                                    foreach (var fabricData in Finaldata)
                                    {
                                        if (fabricData.tagrolsdata != null && fabricData.tagrolsdata.Count > 0)
                                        {

                                            rollsData.AddRange(fabricData.tagrolsdata);
                                        }
                                    }
                                }
                                if (rollsData != null)
                                {
                                    int result = 0;
                                    SqlParameter[] param = new SqlParameter[27];
                                    foreach (var f in rollsData)
                                    {
                                        param[0] = new SqlParameter("@Action", "ManageFabricRolls");
                                        param[1] = new SqlParameter("@Style", StyleID);
                                        param[2] = new SqlParameter("@KeyNumber", KeyNo);
                                        param[3] = new SqlParameter("@Role_No", f.RoelNo);
                                        param[4] = new SqlParameter("@Bale_No", f.baleNo);
                                        param[5] = new SqlParameter("@Lot_No", f.LotNo);
                                        param[6] = new SqlParameter("@Quantity", f.UsedMtr);
                                        param[7] = new SqlParameter("@Width", f.Width);
                                        param[8] = new SqlParameter("@LayersLength", f.LayersLength);
                                        param[9] = new SqlParameter("@NoOfLayers", f.NoOfLayers);
                                        param[10] = new SqlParameter("@Style_FabID", f.Style_Fab_ID);
                                        param[11] = new SqlParameter("@ChallanNo", challanNo);

                                        param[12] = new SqlParameter("@FabricID", f.FabricID);
                                        param[13] = new SqlParameter("@PrintID", f.PrintID);
                                        param[14] = new SqlParameter("@ColourID", f.ColourID);
                                        param[15] = new SqlParameter("@QualityID", f.QualityID);
                                        param[16] = new SqlParameter("@GrnNo", f.GrnNo);
                                        param[17] = new SqlParameter("@LayerPlanNo", f.LayerPlanNo);
                                        param[18] = new SqlParameter("@SpeardingStartTime", f.SpeardingStartTime);
                                        param[19] = new SqlParameter("@SpeardingEndTime", f.SpeardingEndTime);
                                        param[20] = new SqlParameter("@CuttingStartTime", f.CuttingStartTime);
                                        param[21] = new SqlParameter("@CuttingEndTime", f.CuttingEndTime);
                                        param[22] = new SqlParameter("@SrNo", f.SrNo);
                                        param[23] = new SqlParameter("@PlyHeight", f.PlyHeight);
                                        param[24] = new SqlParameter("@CutterName", f.CutterName);
                                        param[25] = new SqlParameter("@SpreaderName", f.SpreaderName);
                                        param[26] = new SqlParameter("@RollStyleID", f.RollStyleID);

                                        result = SqlHelper.ExecuteNonQuery(conStr1, CommandType.StoredProcedure, "Proc_FabricRoll", param);
                                        if (result > 0)
                                        {
                                        }
                                        else
                                        {
                                            return "Not Insertted Data !!";
                                        }
                                    }
                                }
                            }

                        }
                        catch
                        {

                        }

                        if (ret > 0)
                        {

                            if (SaveAfterChallanFF(Finaldata, challanNo, KeyNo, "FINAL_AVG", StyleID, Dep_ID) == true)
                            { }
                            else
                            {
                                return "Not Insertted Data !!";
                            }

                        }
                        else
                        {
                            return "Not Insertted Data !!";
                        }
                    }
                    else
                    {
                        return "Not Insertted Data !!";
                    }
                }

                else
                {

                    try
                    {
                        if (Save_AfterFF(Finaldata, challanNo, LoginName, KeyNo) == true)
                        {
                            try
                            {
                                foreach (var entry in Challandata)
                                {
                                    if (entry.txt_CurrentQty1 != 0 || entry.txt_CurrentQty2 != 0 || entry.txt_CurrentQty3 != 0 || entry.txt_CurrentQty4 != 0 || entry.txt_CurrentQty5 != 0 || entry.txt_CurrentQty6 != 0 || entry.txt_CurrentQty7 != 0 || entry.txt_CurrentQty8 != 0 || entry.txt_CurrentQty9 != 0 || entry.txt_CurrentQty10 != 0 || entry.txt_CurrentQty11 != 0 || entry.txt_CurrentQty12 != 0 || entry.txt_CurrentQty13 != 0 || entry.txt_CurrentQty14 != 0 || entry.txt_CurrentQty15 != 0)
                                    {
                                        SqlParameter[] paramsToStore = new SqlParameter[33];

                                        paramsToStore[0] = new SqlParameter("@OrderNum", SqlDbType.NVarChar);
                                        paramsToStore[0].Size = 200;
                                        paramsToStore[0].Value = entry.lbl_OrderNo;


                                        paramsToStore[1] = new SqlParameter("@Style", SqlDbType.NVarChar);
                                        paramsToStore[1].Size = 200;
                                        paramsToStore[1].Value = entry.lbl_StyleID;

                                        paramsToStore[2] = new SqlParameter("@ColorID", SqlDbType.Int);
                                        paramsToStore[2].Value = entry.lbl_ColorID;


                                        paramsToStore[3] = new SqlParameter("@PrintID", SqlDbType.Int);
                                        paramsToStore[3].Value = entry.lbl_PrintID;

                                        paramsToStore[4] = new SqlParameter("@ss1", SqlDbType.Int);
                                        paramsToStore[4].Value = entry.txt_CurrentQty1;

                                        paramsToStore[5] = new SqlParameter("@ss2", SqlDbType.Int);
                                        paramsToStore[5].Value = entry.txt_CurrentQty2;

                                        paramsToStore[6] = new SqlParameter("@ss3", SqlDbType.Int);
                                        paramsToStore[6].Value = entry.txt_CurrentQty3;

                                        paramsToStore[7] = new SqlParameter("@ss4", SqlDbType.Int);
                                        paramsToStore[7].Value = entry.txt_CurrentQty4;

                                        paramsToStore[8] = new SqlParameter("@ss5", SqlDbType.Int);
                                        paramsToStore[8].Value = entry.txt_CurrentQty5;

                                        paramsToStore[9] = new SqlParameter("@ss6", SqlDbType.Int);
                                        paramsToStore[9].Value = entry.txt_CurrentQty6;

                                        paramsToStore[10] = new SqlParameter("@ss7", SqlDbType.Int);
                                        paramsToStore[10].Value = entry.txt_CurrentQty7;

                                        paramsToStore[11] = new SqlParameter("@ss8", SqlDbType.Int);
                                        paramsToStore[11].Value = entry.txt_CurrentQty8;

                                        paramsToStore[12] = new SqlParameter("@ss9", SqlDbType.Int);
                                        paramsToStore[12].Value = entry.txt_CurrentQty9;

                                        paramsToStore[13] = new SqlParameter("@ss10", SqlDbType.Int);
                                        paramsToStore[13].Value = entry.txt_CurrentQty10;

                                        paramsToStore[14] = new SqlParameter("@ss11", SqlDbType.Int);
                                        paramsToStore[14].Value = entry.txt_CurrentQty11;

                                        paramsToStore[15] = new SqlParameter("@ss12", SqlDbType.Int);
                                        paramsToStore[15].Value = entry.txt_CurrentQty12;

                                        paramsToStore[16] = new SqlParameter("@ss13", SqlDbType.Int);
                                        paramsToStore[16].Value = entry.txt_CurrentQty13;

                                        paramsToStore[17] = new SqlParameter("@ss14", SqlDbType.Int);
                                        paramsToStore[17].Value = entry.txt_CurrentQty14;

                                        paramsToStore[18] = new SqlParameter("@ss15", SqlDbType.Int);
                                        paramsToStore[18].Value = entry.txt_CurrentQty15;
                                        paramsToStore[19] = new SqlParameter("@Date", SqlDbType.NVarChar);
                                        paramsToStore[19].Size = 50;
                                        paramsToStore[19].Value = entry.Date;

                                        paramsToStore[20] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                                        paramsToStore[20].Size = 50;
                                        paramsToStore[20].Value = entry.Premises;

                                        paramsToStore[21] = new SqlParameter("@Line_No", SqlDbType.NVarChar);
                                        paramsToStore[21].Size = 10;
                                        paramsToStore[21].Value = "0";

                                        paramsToStore[22] = new SqlParameter("Hour_No", SqlDbType.Int);
                                        paramsToStore[22].Value = "0";
                                        paramsToStore[23] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                                        paramsToStore[23].Size = 50;
                                        paramsToStore[23].Value = LoginName;

                                        paramsToStore[24] = new SqlParameter("@ComputerName", SqlDbType.NVarChar);
                                        paramsToStore[24].Size = 50;
                                        paramsToStore[24].Value = softUserName;

                                        paramsToStore[25] = new SqlParameter("@dep_id", SqlDbType.Int);
                                        paramsToStore[25].Size = 50;
                                        paramsToStore[25].Value = Dep_ID;

                                        paramsToStore[26] = new SqlParameter("@process_code", SqlDbType.VarChar);
                                        paramsToStore[26].Value = entry.Process_code;

                                        paramsToStore[27] = new SqlParameter("@pr_ordercode", SqlDbType.VarChar);
                                        paramsToStore[27].Value = entry.pr_ordercode;

                                        paramsToStore[28] = new SqlParameter("@pr_recievecode", SqlDbType.VarChar);
                                        paramsToStore[28].Value = entry.pr_recieveall;
                                        paramsToStore[29] = new SqlParameter("@ChallanOrdNo", SqlDbType.VarChar);
                                        paramsToStore[29].Value = challanNo;
                                        paramsToStore[30] = new SqlParameter("@jobber", SqlDbType.Int);
                                        paramsToStore[30].Value = Convert.ToInt32(ddlJobber);
                                        paramsToStore[31] = new SqlParameter("@remark", SqlDbType.VarChar);
                                        paramsToStore[31].Value = entry.remark;
                                        paramsToStore[32] = new SqlParameter("@edp_Number", SqlDbType.VarChar);
                                        paramsToStore[32].Value = entry.lbledpno;
                                        int ret2 = 0;
                                        ret2 = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_UpdateReceive", paramsToStore);
                                        ret = ret + ret2;
                                    }

                                }


                                if (ret != 0)
                                {
                                    SaveAfterChallanFF(Finaldata, challanNo, KeyNo, "FINAL_AVG", StyleID, Dep_ID);
                                }
                                else
                                {
                                }

                            }
                            catch (Exception)
                            {
                                return "Not Insertted Data !!";
                            }
                        }

                    }
                    catch { }
                }
                return "Inserted data SuccesFully !!";
            }
            catch (Exception)
            {
                return "Not Insertted Data !!";
            }
        }

        bool SaveAfterChallanFF(List<FinalSaveFabricAvgData> entrydata, string Challan_Number, string Key_Number, string Type, string StyleID, string Dep_ID)
        {
            int res = 0;
            try
            {
                res = Update_StyleAvgLog_new(DateTime.Now.ToString(), Challan_Number, Key_Number, Type, StyleID);

                string str = string.Empty;
                str = " Sp_Cutting_Mean_Avg '" + Challan_Number + "', 'FINAL_AVG' ";
                res = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
                SqlParameter[] param3 = new SqlParameter[5];
                param3[0] = new SqlParameter("@key_number", SqlDbType.VarChar);
                param3[0].Value = Key_Number;
                param3[1] = new SqlParameter("@dep_id", SqlDbType.Int);
                param3[1].Value = Dep_ID;
                param3[2] = new SqlParameter("@ch_ord_no", SqlDbType.VarChar);
                param3[2].Value = Challan_Number;
                param3[3] = new SqlParameter("@mode", SqlDbType.Int);
                param3[3].Value = "10";
                param3[4] = new SqlParameter("@StyleID", SqlDbType.Int);
                param3[4].Value = StyleID;
                res = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderFinalAvg", param3);

                foreach (var entry in entrydata)
                {
                    SqlParameter[] param1 = new SqlParameter[4];
                    param1[0] = new SqlParameter("@style_fabricId", SqlDbType.Int);
                    param1[0].Value = Convert.ToInt32(entry.Style_Fab_ID_);
                    param1[1] = new SqlParameter("@mode", SqlDbType.Int);
                    param1[1].Value = "4";
                    param1[2] = new SqlParameter("@MatType", SqlDbType.VarChar);
                    param1[2].Value = entry.Type;
                    param1[3] = new SqlParameter("@StyleID", SqlDbType.Int);
                    param1[3].Value = StyleID;
                    res = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderFinalAvg", param1);
                }

                foreach (var entry in entrydata)
                {
                    SqlParameter[] param1 = new SqlParameter[4];
                    param1[0] = new SqlParameter("@style_fabricId", SqlDbType.Int);
                    param1[0].Value = Convert.ToInt32(entry.Style_Fab_ID_);
                    param1[1] = new SqlParameter("@mode", SqlDbType.Int);
                    param1[1].Value = "2";
                    param1[2] = new SqlParameter("@MatType", SqlDbType.VarChar);
                    param1[2].Value = entry.Type;
                    param1[3] = new SqlParameter("@StyleID", SqlDbType.Int);
                    param1[3].Value = StyleID;
                    res = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderFinalAvg", param1);
                }
            }
            catch { }
            //if (res > 0)
            //    return true;
            //else
            //    return false;
            return true;
        }

        bool Save_AfterFF(List<FinalSaveFabricAvgData> FinalData, string ChallanNo, string LoginName, string KeyNo)
        {
            int checkPp = 0;
            string IP = "";
            string strHostName = "";
            DateTime datetime = Convert.ToDateTime(DateTime.Now.ToString());
            strHostName = System.Net.Dns.GetHostName();
            IPHostEntry ipEntry = System.Net.Dns.GetHostEntry(strHostName);
            IPAddress[] addr = ipEntry.AddressList;
            IP = addr[1].ToString();
            string UserName = Environment.UserName;
            string softUserName = "UserHostAddress"; //commanclass.GetComputer_LanIP();
            int StyleID = 0;

            string ch_ordNo = string.Empty;
            string lblMode = "Add Mode";
            if (lblMode == "Add Mode")
            {
                ch_ordNo = ChallanNo;
            }
            else
                ch_ordNo = FinalData[0].lbl_OrderNo;

            try
            {
                foreach (var entry in FinalData)
                {
                    if (entry.Type == "F")
                    {
                        if (entry.txtFinalAvg != null)
                        {
                            if (entry.txtFinalAvg == 0)
                                return false;
                        }
                        else
                            return false;
                    }
                }

                foreach (var entry in FinalData)
                {
                    SqlParameter[] param = new SqlParameter[8];
                    param[0] = new SqlParameter("@style_fabricId", SqlDbType.VarChar);
                    param[0].Value = entry.Style_Fab_ID_;

                    param[1] = new SqlParameter("@Final_Avg", SqlDbType.Float);
                    param[1].Value = entry.txtFinalAvg;

                    param[2] = new SqlParameter("@Fin_Width", SqlDbType.Int);
                    param[2].Value = entry.Fin_Width;

                    param[3] = new SqlParameter("@Fin_UOM", SqlDbType.Int);
                    param[3].Value = entry.ddl_CutUom;
                    param[4] = new SqlParameter("@mode", SqlDbType.Int);
                    param[4].Value = "1";
                    param[5] = new SqlParameter("@MatType", SqlDbType.VarChar);
                    param[5].Value = entry.Type;
                    param[6] = new SqlParameter("@SizeID", SqlDbType.Int);
                    param[6].Value = entry.lblSizeID;
                    param[7] = new SqlParameter("@StyleID", SqlDbType.Int);
                    param[7].Value = StyleID;

                    checkPp = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderFinalAvg", param);


                    //************************************************************************Insert
                    SqlParameter[] param5 = new SqlParameter[24];
                    param5[0] = new SqlParameter("@style_fabricId", SqlDbType.Int);
                    param5[0].Value = entry.Style_Fab_ID_;
                    param5[1] = new SqlParameter("@Final_Avg", SqlDbType.Float);
                    param5[1].Value = entry.txtFinalAvg;
                    param5[2] = new SqlParameter("@Fin_Width", SqlDbType.Int);
                    param5[2].Value = entry.Fin_Width;

                    param5[3] = new SqlParameter("@Fin_UOM", SqlDbType.Int);
                    param5[3].Value = entry.ddl_CutUom;

                    param5[4] = new SqlParameter("@cUserName", SqlDbType.VarChar);
                    param5[4].Value = UserName;

                    param5[5] = new SqlParameter("@sUserName", SqlDbType.VarChar);
                    param5[5].Value = LoginName;

                    param5[6] = new SqlParameter("@CompNAme", SqlDbType.VarChar);
                    param5[6].Value = softUserName;

                    param5[7] = new SqlParameter("@key_number", SqlDbType.VarChar);
                    param5[7].Value = KeyNo;
                    param5[8] = new SqlParameter("@ch_ord_no", SqlDbType.VarChar);
                    param5[8].Value = "";
                    param5[9] = new SqlParameter("@timeCheck", SqlDbType.VarChar);
                    param5[9].Value = DateTime.Now.ToString();

                    param5[10] = new SqlParameter("@fabric", SqlDbType.Int);
                    param5[10].Value = entry.Fabric;

                    param5[11] = new SqlParameter("@print", SqlDbType.Int);
                    param5[11].Value = entry.lbl_PrintID;

                    param5[12] = new SqlParameter("@colour", SqlDbType.Int);
                    param5[12].Value = entry.lbl_ColorID;

                    param5[13] = new SqlParameter("@Quality", SqlDbType.Int);
                    param5[13].Value = entry.Quality;

                    param5[14] = new SqlParameter("@uom", SqlDbType.Int);
                    param5[14].Value = entry.lblunitId;

                    param5[15] = new SqlParameter("@Fab_acc_Process", SqlDbType.VarChar);
                    param5[15].Value = entry.lblProcessFabric;

                    param5[16] = new SqlParameter("@mode", SqlDbType.Int);
                    param5[16].Value = "5";
                    param5[17] = new SqlParameter("@CutWastage", SqlDbType.Decimal);
                    param5[17].Value = entry.lbl_RevisedCutAvg;
                    param5[18] = new SqlParameter("@cut_Type", SqlDbType.VarChar);
                    param5[18].Value = entry.ddl_EndPalla;
                    param5[19] = new SqlParameter("@CPl_Wastage", SqlDbType.Decimal);
                    param5[19].Value = entry.Cpl_Wastage;
                    param5[20] = new SqlParameter("@MatType", SqlDbType.VarChar);
                    param5[20].Value = entry.Type;
                    param5[21] = new SqlParameter("@SizeID", SqlDbType.Int);
                    param5[21].Value = entry.lblSizeID;

                    param5[22] = new SqlParameter("@Remark", SqlDbType.VarChar);
                    param5[22].Value = entry.remark;

                    param5[23] = new SqlParameter("@StyleID", SqlDbType.Int);
                    param5[23].Value = StyleID;

                    checkPp = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderFinalAvg", param5);
                    //}
                    //**********************Check If Cutting_Details_PP Record Found

                    SqlParameter[] param6 = new SqlParameter[11];
                    param6[0] = new SqlParameter("@key_number", SqlDbType.VarChar);
                    param6[0].Value = KeyNo;
                    param6[1] = new SqlParameter("@fabric", SqlDbType.Int);
                    param6[1].Value = entry.Fabric;
                    param6[2] = new SqlParameter("@print", SqlDbType.Int);
                    param6[2].Value = entry.lbl_PrintID;
                    param6[3] = new SqlParameter("@colour", SqlDbType.Int);
                    param6[3].Value = entry.lbl_ColorID;
                    param6[4] = new SqlParameter("@quality", SqlDbType.Int);
                    param6[4].Value = entry.Quality;
                    param6[5] = new SqlParameter("@uom", SqlDbType.Int);
                    param6[5].Value = entry.ddl_CutUom;
                    param6[6] = new SqlParameter("@Fab_acc_Process", SqlDbType.VarChar);
                    param6[6].Value = entry.lblProcessFabric;
                    param6[7] = new SqlParameter("@mode", SqlDbType.Int);
                    param6[7].Value = "6";
                    param6[8] = new SqlParameter("@MatType", SqlDbType.VarChar);
                    param6[8].Value = entry.Type;
                    param6[9] = new SqlParameter("@SizeID", SqlDbType.Int);
                    param6[9].Value = entry.lblSizeID;
                    param6[10] = new SqlParameter("@StyleID", SqlDbType.Int);
                    param6[10].Value = StyleID;

                    DataTable dtCutPP = new DataTable();
                    dtCutPP = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderFinalAvg", param6).Tables[0];
                    if (dtCutPP.Rows.Count > 0)  //If Found Then Update
                    {
                        SqlParameter[] param7 = new SqlParameter[13];
                        param7[0] = new SqlParameter("@key_number", SqlDbType.VarChar);
                        param7[0].Value = KeyNo;
                        param7[1] = new SqlParameter("@fabric", SqlDbType.Int);
                        param7[1].Value = entry.lblProcessFabric;
                        param7[2] = new SqlParameter("@print", SqlDbType.Int);
                        param7[2].Value = entry.lbl_PrintID;
                        param7[3] = new SqlParameter("@colour", SqlDbType.Int);
                        param7[3].Value = entry.lbl_ColorID;
                        param7[4] = new SqlParameter("@quality", SqlDbType.Int);
                        param7[4].Value = entry.Quality;
                        param7[5] = new SqlParameter("@uom", SqlDbType.Int);
                        param7[5].Value = entry.ddl_CutUom;
                        param7[6] = new SqlParameter("@Fab_acc_Process", SqlDbType.VarChar);
                        param7[6].Value = entry.lblProcessFabric;
                        param7[7] = new SqlParameter("@Final_Avg", SqlDbType.Float);
                        param7[7].Value = entry.txtFinalAvg;
                        param7[8] = new SqlParameter("@mode", SqlDbType.Int);
                        param7[8].Value = "7";
                        param7[9] = new SqlParameter("@CutWastage", SqlDbType.Float);
                        param7[9].Value = entry.txtWastage;
                        param7[10] = new SqlParameter("@MatType", SqlDbType.VarChar);
                        param7[10].Value = entry.Type;
                        param7[11] = new SqlParameter("@SizeID", SqlDbType.Int);
                        param7[11].Value = entry.lblSizeID;
                        param7[12] = new SqlParameter("@StyleID", SqlDbType.Int);
                        param7[12].Value = StyleID;
                        int result = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderFinalAvg", param7);
                    }
                    else   //Insert Into Cutting_Details_PP 
                    {
                        SqlParameter[] param8 = new SqlParameter[13];
                        param8[0] = new SqlParameter("@key_number", SqlDbType.VarChar);
                        param8[0].Value = KeyNo;
                        param8[1] = new SqlParameter("@fabric", SqlDbType.Int);
                        param8[1].Value = entry.Fabric;
                        param8[2] = new SqlParameter("@print", SqlDbType.Int);
                        param8[2].Value = entry.lbl_PrintID;
                        param8[3] = new SqlParameter("@colour", SqlDbType.Int);
                        param8[3].Value = entry.lbl_ColorID;
                        param8[4] = new SqlParameter("@quality", SqlDbType.Int);
                        param8[4].Value = entry.Quality;
                        param8[5] = new SqlParameter("@uom", SqlDbType.Int);
                        param8[5].Value = entry.ddl_CutUom;
                        param8[6] = new SqlParameter("@Fab_acc_Process", SqlDbType.VarChar);
                        param8[6].Value = entry.lblProcessFabric;
                        param8[7] = new SqlParameter("@Final_Avg", SqlDbType.Float);
                        param8[7].Value = entry.txtFinalAvg;
                        param8[8] = new SqlParameter("@mode", SqlDbType.Int);
                        param8[8].Value = "8";
                        param8[9] = new SqlParameter("@CutWastage", SqlDbType.Float);
                        param8[9].Value = entry.txtWastage;
                        param8[10] = new SqlParameter("@MatType", SqlDbType.VarChar);
                        param8[10].Value = entry.Type;
                        param8[11] = new SqlParameter("@SizeID", SqlDbType.Int);
                        param8[11].Value = entry.lblSizeID;
                        param8[12] = new SqlParameter("@StyleID", SqlDbType.Int);
                        param8[12].Value = StyleID;
                        int result = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderFinalAvg", param8);
                    }
                }
            }
            catch
            {
                checkPp = 0;
            }
            if (checkPp > 0)
                return true;
            else
                return false;
        }

        public int UpdatelogFlag = 0;

        public int Update_StyleAvgLog_new(string currdate, string challanNo, string key_number, string Type, string StyleID)
        {

            string strTimeCheck = string.Empty;
            strTimeCheck = "select * from Style_Fabric_Avg_Log where time_check='" + currdate + "' and key_number='" + key_number + "' and Type='" + Type + "' and StyleID=" + StyleID + "";
            DataTable dttimecheck = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["connectionString"].ToString(), CommandType.Text, strTimeCheck).Tables[0];
            if (dttimecheck.Rows.Count > 0)
            {
                for (int j = 0; j < dttimecheck.Rows.Count; j++)
                {
                    string strupdate = "update Style_Fabric_Avg_Log set ch_ord_no='" + challanNo + "' where time_check='" + dttimecheck.Rows[j]["Time_check"].ToString() + "'";
                    strupdate += " and key_number='" + key_number + "' and Type='" + Type + "'  and ch_ord_no = '' and StyleID=" + StyleID + " ";
                    UpdatelogFlag = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strupdate);
                }
            }
            return UpdatelogFlag;
        }
        #endregion FabricDetails 

        #region Inspection Booking

        public DataTable GetInspectionBooking(string StyleID, string KeyNo, string InspectionType)
        {
            string Query = $@"
                            SELECT 
                                    S.STYLENO AS StyleName,
                                    EOD.PONUMBER,
                                    C.[NAME] AS ColourName,
                                    P.[NAME] AS PrintName,
                                    EOD.COLOUR AS ColourID,
                                    EOD.STYLE AS StyleID,
                                    EOD.[PRINT] AS PrintID,
                                    EOD.QUANTITY,
                                    EOI.InspectionID AS ID,
                                    FORMAT( TRY_CAST(EOI.InspectionDate AS DATE),'yyyy-MM-dd') AS InspectionDate,
                                    EOI.Inspector
                                FROM Export_Order_Detail EOD
                                LEFT JOIN Export_Order_Inspection EOI ON EOI.KeyNumber = EOD.KEY_NUMBER 
                                           AND EOI.StyleID = EOD.STYLE AND EOI.PoNumber = EOD.PONUMBER
                                           AND EOI.PrintID = EOD.[PRINT] AND EOI.ColourID = EOD.COLOUR AND EOI.InspectionType = '{InspectionType}' 
                                LEFT JOIN COLOUR C ON C.id = EOD.COLOUR
                                LEFT JOIN STYLE S ON S.id = EOD.STYLE   
                                LEFT JOIN [PRINT] P ON P.id = EOD.[PRINT] 
                        WHERE EOD.STYLE = '{StyleID}'
                          AND EOD.KEY_NUMBER = '{KeyNo}'
            ";

            DataTable dt = new DataTable();
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["connectionString"].ToString(), CommandType.Text, Query).Tables[0];
            return dt;
        }

        public bool SaveInspectionData(List<EntityClass.InspectionBooking> InspectionData, string LoginName)
        {
            bool result = false;
            string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ToString();

            foreach (var Entity in InspectionData)
            {
                DateTime date = DateTime.Parse(Entity.InspectionDate.ToString());
                string formattedDate = date.ToString("yyyy-MM-dd");
                string ChkQuery = $@"
                        SELECT COUNT(*) AS Cnt 
                        FROM Export_Order_Inspection  
                        WHERE 
                            StyleID = '{Entity.StyleID}' AND KeyNumber = '{Entity.KeyNumber}' AND PoNumber = '{Entity.Ponumber}' AND ColourID = '{Entity.ColourName}' 
                        AND PrintID = '{Entity.PrintName}' AND InspectionType = '{Entity.InspectionType}'
                ";

                DataTable chkDt = SqlHelper.ExecuteDataset(connStr, CommandType.Text, ChkQuery).Tables[0];
                int recordCount = Convert.ToInt32(chkDt.Rows[0]["Cnt"]);

                if (recordCount > 0)
                {
                    string UpdateQuery = $@"
                        UPDATE Export_Order_Inspection 
                        SET InspectionDate = '{formattedDate}', Inspector = '{Entity.Inspector}', UpadatedBy = '{LoginName}', UpadatedDate = GETDATE()
                        WHERE InspectionID = '{Entity.InspectionID}'
                    ";

                    SqlHelper.ExecuteNonQuery(connStr, CommandType.Text, UpdateQuery);
                    result = true;
                }
                else
                {
                    string InsertQuery = $@"
                        INSERT INTO Export_Order_Inspection
                            (StyleID, KeyNumber, PoNumber, ColourID, PrintID, InspectionDate, InspectionType, Inspector, CreatedBy, CreatedDate)
                        VALUES ('{Entity.StyleID}', '{Entity.KeyNumber}', '{Entity.Ponumber}', '{Entity.ColourName}', '{Entity.PrintName}', 
                             '{formattedDate}', '{Entity.InspectionType}', '{Entity.Inspector}', '{LoginName}', GETDATE())
                    ";

                    SqlHelper.ExecuteNonQuery(connStr, CommandType.Text, InsertQuery);
                    result = true;
                }
            }
            return result;
        }

        #endregion Inspection Booking

        #region  production Inspection Report

        public DataTable BindInspectionReport(string KeyNo, string styleID, string BuyerID)
        {
            string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ToString();
            DataTable dt = new DataTable();
             
            string Query =  $@"
                WITH SplitData AS 
                (
                    SELECT 
                        EOD.STYLE,
                        r.UserName,
                        r.StyleID,
                        r.PONumber,
                        v.SourceType,
		                CLR.[NAME] AS ColourName,
		                SUM(EOD.Quantity) AS OrderQuantity,
		                SUM(r.PackingQty) AS PackingQty,
		                SUM(r.InspectQty) AS InspectQty,
		                PM.[NAME] AS BuyerName,
		                P.N_CompCode AS Unit,
		                R.Visual_Check,
		                R.Spec_Check,
		                R.Pack_Package_Check,
                        R.SrNo,
                        CASE WHEN CHARINDEX('*', s.value) > 0 
                                THEN LEFT(s.value, CHARINDEX('*', s.value) - 1)
                             ELSE NULL
                        END AS StitchRemarkID,
                        CASE WHEN CHARINDEX('*', s.value) > 0 
                                THEN SUBSTRING(s.value, CHARINDEX('*', s.value) + 1, LEN(s.value))
                             ELSE NULL
                        END AS NoOfPcs
                    FROM tblStyleQCReport r
                    CROSS APPLY 
                    (
                        VALUES 
                            ('Visual', r.Visual_Error),
                            ('Spec',   r.Spec_Error),
                            ('Package', r.Pack_Package_Error)
                    ) v(SourceType, ErrorColumn)
                    CROSS APPLY STRING_SPLIT(v.ErrorColumn, ',') s
	                LEFT JOIN Export_Order_Detail EOD ON EOD.STYLE = R.StyleID 
		                AND EOD.KEY_NUMBER = R.KeyNo 
		                AND EOD.[PRINT] = R.PrintID 
		                AND EOD.COLOUR = R.ColourID
		                AND EOD.PONUMBER = R.PONumber
	                LEFT JOIN PTY_MT PM ON PM.Id = R.BuyerID
	                LEFT JOIN PREMISES P ON P.CompCode = EOD.CompCode
	                LEFT JOIN COLOUR CLR ON CLR.id = R.ColourID
                    WHERE KeyNo='{KeyNo}' AND StyleID = '{styleID}' AND BuyerID = '{BuyerID}'
	                GROUP BY  r.UserName, r.PONumber,v.SourceType,s.value,PM.[NAME],P.N_CompCode,CLR.[NAME],R.Visual_Check,
		                R.Spec_Check,
		                R.Pack_Package_Check,EOD.STYLE,R.SrNo,r.StyleID
                ),
                RemarkJoin AS 
                (
                    SELECT s.*, sr.Remark AS StitchRemark
                    FROM SplitData s
                    LEFT JOIN tblStitch_Remark sr ON sr.ID = s.StitchRemarkID
                )
                SELECT STYLE.STYLENO ,R.* FROM RemarkJoin R INNER JOIN STYLE ON STYLE.id = R.StyleID";

            DataSet ds = SqlHelper.ExecuteDataset(connStr, CommandType.Text, Query);

            if (ds.Tables.Count > 0)
                dt = ds.Tables[0];

            return dt;
        }

        #endregion  production Inspection Report
    }
}