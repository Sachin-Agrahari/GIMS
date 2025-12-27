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
    public class SampleOrderBal
    {
        RichaERPDataContext rep = new RichaERPDataContext();
        Productions objProd = new Productions();
        PremisesU objPremises = new PremisesU();

        public string InsertSampleOrderEntry(string compcode, string Line_No, int Style
            , int Line, string Key_Number, string Date, string Shift, int ColourID, int PrintID, string Size, string Descr
            , string RejectReason, string RejectRemark, int Stype, string fileName
            , string AlterReason, string AlterRemark, string AlterFileName, string UserName, int Operator, int party, string AlterPassDate)
        {
            int Pass = 0, Alter = 0, AlterPass = 0, Reject = 0;

            if (Stype == 1)
            {
                Pass = 1;
                var Stitch = GetTodayStitchEntry("", compcode, Key_Number, Style, ColourID, PrintID, Descr);
                var ProdQty = GetTodayProdBalance(Date, compcode, Key_Number, Style, ColourID, PrintID, Descr);
                if (Stitch >= ProdQty)
                {
                    return "Balance Not Available In Production";
                }
            }

            string str = String.Empty;
            if (Stype == 2)
            {
                Alter = 1;
            }
            else
            {
                AlterReason = "";
                AlterRemark = "";
                AlterFileName = "";
            }

            if (Stype == 3)
            {
                Pass = 1;
                AlterPass = 1;
                str = "    Select Key_Number from TblSampleRecEntry where isnull(AlterPassDate,ProdDate) ='" + AlterPassDate + "'  and CompCode ='" + compcode + "' and Style = '" + Style + "' and[Line] = '" + Line + "' ";
                str += "and Key_Number = '" + Key_Number + "' and ColourID = '" + ColourID + "' and PrintID = '" + PrintID + "'and Descr ='" + Descr + "' and Size = '" + Size + "'";
                str += " Group by Key_Number";
                str += " having  Sum(AlterPCS) > Sum(AlterPass)";
                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
                if (dt.Rows.Count == 0)
                    return "Alter PCS not Available";
            }

            if (Stype == 4)
            {
                Reject = 1;
            }
            else
            {
                RejectReason = "";
                RejectRemark = "";
            }

            // rep.PREMISEs.Where(x => x.CompCode == compcode).Single().PremisesTime
            DateTime EntryDT = DateTime.Now;
            DateTime StartTime = objPremises.GetPremises(compcode).Single().PremisesTime ?? DateTime.Now;
            int NoHr = 0;
            var Slot = CreateTimesSlot(StartTime, EntryDT, out NoHr);

            //str = "    Select id,TimeSlot,Entry_DT,ProdDate + '08:30' StartTime from TblSampleRecEntry where ProdDate >= '21-Feb-2023'   ";
            //DataTable dtd = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            //foreach(DataRow row  in dtd.Rows)
            //{
            //    str = " update TblSampleRecEntry Set TimeSlot = '" + CreateTimesSlot(Convert.ToDateTime(row["StartTime"].ToString()), Convert.ToDateTime(row["Entry_DT"].ToString())) + "'  where  id = " + row["id"].ToString();
            //    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            //}



            str = " insert into TblSampleRecEntry(Entry_DT,CompCode,Style,Line,Line_No,Key_Number,ProdDate,Shift,UpdateDt,ColourID,PrintID,Descr,Size" +
                ",Reason,ReasonRemark,Pass,[AlterPCS],AlterPass,Reject,fileName,AlterReason,AlterRemark,AlterFileName,UserName,TimeSlot,Party,AlterPassDate) ";
            str += " values(getdate(),'" + compcode
                    + "','" + Style + "','" + Line + "','" + Line_No + "','" + Key_Number + "','" + Date + "','" + Shift + "','" + EntryDT.ToString("dd-MMM-yyyy HH:mm:ss") + "'," + ColourID + "," + PrintID + ",'" + Descr
                    + "','" + Size + "','" + RejectReason + "','" + RejectRemark + "','" + Pass + "','" + Alter + "','" + AlterPass + "','" + Reject
                    + "','" + fileName + "','" + AlterReason + "','" + AlterRemark + "','" + AlterFileName + "' ,'" + UserName + "','" + Slot + "','" + party + "','" + AlterPassDate + "') ";

            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);


            str = "  update B Set B.RecQty = R.pass,B.BalQty = B.OrderQty - ISNULL(R.pass, 0)  from TblSampleBalData B ";
            str += "     inner join (Select CompCode, Key_Number, SUM(pass)pass from TblSampleRecEntry group by CompCode,Key_Number) R On B.keyNo = R.Key_Number  and B.Compcode = R.Compcode ";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            //if (Operator > 0)
            //{
            //    str = "  update TblSampleRecEntry Set Operator ='" + Operator + "' where ProdDate='" + Date + "' and CompCode= '" + compcode + "' and Line_no = '" + Line_No + "'  ";
            //    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            //}

            return "Record save successfully";
        }


        public int GetTodayProdBalance(string Date, string compcode, string keyNo, int StyleId, int ColourId, int PrintId, string Desc)
        {
            string str = " ";


            str = " Select SUM(OrderQty) Bal from TblSampleBalData where   Compcode = '" + compcode + "' and keyNo ='" + keyNo
                + "' ";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            int ret = 0;
            foreach (DataRow row in dt.Rows)
            {
                ret = CommonModule.ConvertStringToInt(row["Bal"].ToString());
            }
            return ret;
        }


        public List<tblStitchEntry> GetStitchEntry(int unitData, string compcode, string LineNo, string FromDate, string ToDate
            , int? style, int? Colour, int? Print, string Desc, string Size)
        {
            List<tblStitchEntry> _stitch = new List<tblStitchEntry>();
            try
            {
                string str = " Select PR.N_CompCode, S.STYLENO,PM.Name Buyer,C.NAME Colour, P.[Print] [Print], E.ProdDate +CONVERT(DATETIME,PR.PremisesTime) StartTime,PR.StitchActive,E.* , MAX(Operator) Over (Partition by ProdDate,E.Compcode,Line_NO) LineOperator from TblSampleRecEntry E ";
                str += " left Join STYLE S on E.Style = S.id ";
                str += " LEFT Join PTY_MT PM on PM.Id = S.Buyer ";
                str += "  Left Join COLOUR C on C.id = E.ColourID  ";
                str += "   Left Join [PRINT] P on P.id = E.PrintID ";
                str += "  Left join PREMISES PR on  PR.CompCode = E.CompCode  ";
                str += " where 1=1 ";
                if (style != null && style != 0)
                    str += " and E.Style ='" + style + "'  ";

                if (FromDate != "")
                    str += " and  ProdDate >= '" + FromDate + "' and  ProdDate <= '" + ToDate + "' ";
                if (compcode != "")
                    str += " and E.Compcode ='" + compcode + "'  ";
                if (LineNo != "")
                    str += " and Line_no ='" + LineNo + "'  ";



                if (unitData == 0)
                {
                    str += " and Style ='" + style + "'  ";
                    str += " and ColourID ='" + Colour + "'  ";
                    str += " and PrintID ='" + Print + "'  ";
                    str += " and Descr ='" + Desc + "'  ";
                    str += " and Size ='" + Size + "'  ";
                }
                str += " Order by id desc ";

                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];


                foreach (DataRow dr in dt.Rows)
                {

                    tblStitchEntry _st = new tblStitchEntry();

                    _st.id = Convert.ToInt32(dr["id"].ToString());
                    _st.Entry_DT = Convert.ToDateTime(dr["Entry_DT"].ToString());
                    _st.ProdDate = Convert.ToDateTime(dr["ProdDate"].ToString());
                    _st.CompCode = dr["CompCode"].ToString();
                    _st.Line_no = dr["Line_no"].ToString();
                    _st.Style = Convert.ToInt32(dr["Style"].ToString());
                    _st.Key_Number = dr["Key_Number"].ToString();
                    _st.Line = Convert.ToInt32(dr["Line"].ToString());
                    _st.Shift = dr["Shift"].ToString();
                    _st.Party = Convert.ToInt32(dr["Party"].ToString() == "" ? "0" : dr["Party"].ToString());
                    _st.ColourID = CommonModule.ConvertStringToInt(dr["ColourID"].ToString());
                    _st.PrintID = CommonModule.ConvertStringToInt(dr["PrintID"].ToString());
                    _st.Descr = dr["Descr"].ToString();
                    _st.Size = dr["Size"].ToString();
                    _st.Pass = CommonModule.ConvertStringToInt(dr["Pass"].ToString());
                    _st.Alter = CommonModule.ConvertStringToInt(dr["AlterPCS"].ToString());
                    _st.AlterPass = CommonModule.ConvertStringToInt(dr["AlterPass"].ToString());
                    _st.Reject = CommonModule.ConvertStringToInt(dr["Reject"].ToString());
                    _st.ReasonReject = dr["Reason"].ToString();
                    _st.AlterRemark = dr["AlterRemark"].ToString();
                    _st.AlterReason = dr["AlterReason"].ToString();
                    int Hr_No = 0;

                    _st.Slot = CreateTimesSlot(Convert.ToDateTime(dr["StartTime"].ToString()), Convert.ToDateTime(dr["Entry_DT"].ToString()), out Hr_No);
                    //_st.Slot = objProd.GetTrackerTimeSlot(dr["CompCode"].ToString(), Date, 1).Where(x => (x.FromDate <= Convert.ToDateTime(dr["Entry_DT"].ToString())
                    //          && x.ToDate >= Convert.ToDateTime(dr["Entry_DT"].ToString()))).Take(1).Single().DataText;

                    _st.StyleNo = dr["STYLENO"].ToString();
                    _st.Buyer = dr["Buyer"].ToString();
                    _st.N_CompCode = dr["N_CompCode"].ToString();
                    _st.Colour = dr["Colour"].ToString();
                    _st.Print = dr["Print"].ToString();

                    _st.Operator = CommonModule.ConvertStringToInt(dr["LineOperator"].ToString());
                    _st.StitchActive = CommonModule.ConvertStringToInt(dr["StitchActive"].ToString());

                    _st.CurrentTimeSlot = CreateTimesSlot(Convert.ToDateTime(dr["StartTime"].ToString()), DateTime.Now, out Hr_No);
                    _st.Hr_No = Hr_No;


                    _stitch.Add(_st);
                }
            }
            catch (Exception e)
            {

            }

            return _stitch;
        }
        public string CreateTimesSlot(DateTime start, DateTime end, out int NoOfHour)
        {
            int interval = 60;
            DateTime currentStart = start;
            string ret = string.Empty;
            NoOfHour = 0;
            while (currentStart < end && currentStart < end)
            {
                //Console.WriteLine(String.Format("{0} - {1}", currentStart.ToString("HH:mm"), currentStart.AddMinutes(interval).ToString("HH:mm")));
                ret = String.Format("{0} - {1}", currentStart.ToString("HH:mm"), currentStart.AddMinutes(interval).ToString("HH:mm"));
                currentStart = currentStart.AddMinutes(60);
                NoOfHour++;
            }
            return ret;
        }

        public int GetTodayStitchEntry(string Date, string compcode, string keyNo, int StyleId, int ColourId, int PrintId, string Desc)
        {
            string str = " ";

            str = " Select SUM(Pass+AlterPCS) Pass from TblSampleRecEntry where  Compcode = '" + compcode + "' and Key_Number ='" + keyNo
                + "' and Style=" + StyleId + " and ColourID =" + ColourId + "  and PrintID  =" + PrintId + "  and Descr ='" + Desc + " ' ";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            int ret = 0;
            foreach (DataRow row in dt.Rows)
            {
                ret = CommonModule.ConvertStringToInt(row["Pass"].ToString());
            }
            return ret;
        }

        public string CreateOrderWiseLog(string OrderWiseID, string Type, string User)
        {
            string str = " ";
            str += " insert into OrderwiseLog(OrderWiseId, KEY_NO, EDPNO, COMPANY, BUYER, MERCHANDISER, QUANTITY, STYLE_NO, PONO, ORDERDATE, SHIPMENTDATE, TEM_NM, ";
            str += " SRNO, ACT_NAME, DEPT_NM, USER_NM, TARGETDATE, REVISEDATE, RBD, CAD, CDATE,[DAYS],[start_date], reminddate,[Status], partialqty, currdate, ";
            str += " remark, STYLE_DESC, ClosureRemark, First_Del_Date, Second_Del_Date, Group_nm, SPLIT_FOR, Act_Complete_Date, ActPlannedDate, ";
            str += " PCD, DaysType, SentOn, CompCode, DTTM, Check_PO, TNA_TYPE, TNA_ENTRY_DATE, Sampling_Type, StatusLogID, Edit_Restriction, PCDConfirmation, ";
            str += " FileHandoverDate, Temp_Remark, D_Dependent, D_SRNO, ISApproved, FullRemarksStyleWise, TNAapprovalRemarks, ACT_CANCEL_DT, RECMND_TARGT_DT, ";
            str += " RecommendedDate, TempType, ViewLogs, Colour,[Print], Pcd_Bulk, Ex_Factory_Bulk, Ex_Closure_dt, ChallanNo, Res_per_type, Mod_Flag, Default_Status, ";
            str += " prd_Avg, Sample_Mail_Flag, Sample_Mail_DTTM, Tem_Type, UserName,[LineNo], QA_ID, Tailor, O_CompCode, LogUserName, LogType, LogDate) ";
            str += " Select id, KEY_NO, EDPNO, COMPANY, BUYER, MERCHANDISER, QUANTITY, STYLE_NO, PONO, ORDERDATE, SHIPMENTDATE, TEM_NM, ";
            str += " SRNO, ACT_NAME, DEPT_NM, USER_NM, TARGETDATE, REVISEDATE, RBD, CAD, CDATE,[DAYS],[start_date], reminddate,[Status], partialqty, currdate, ";
            str += " remark, STYLE_DESC, ClosureRemark, First_Del_Date, Second_Del_Date, Group_nm, SPLIT_FOR, Act_Complete_Date, ActPlannedDate, ";
            str += " PCD, DaysType, SentOn, CompCode, DTTM, Check_PO, TNA_TYPE, TNA_ENTRY_DATE, Sampling_Type, StatusLogID, Edit_Restriction, PCDConfirmation, ";
            str += " FileHandoverDate, Temp_Remark, D_Dependent, D_SRNO, ISApproved, FullRemarksStyleWise, TNAapprovalRemarks, ACT_CANCEL_DT, RECMND_TARGT_DT, ";
            str += " RecommendedDate, TempType, ViewLogs, Colour,[Print], Pcd_Bulk, Ex_Factory_Bulk, Ex_Closure_dt, ChallanNo, Res_per_type, Mod_Flag, Default_Status, ";
            str += " prd_Avg, Sample_Mail_Flag, Sample_Mail_DTTM, Tem_Type, UserName,[LineNo], QA_ID, Tailor, O_CompCode ";
            str += " ,'" + User + "','" + Type + "',GetDate() from Orderwise where id = " + OrderWiseID;

            str = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
            return str;
        }

        public string SaveData(string OrderWiseID, string Type, string Date, string EmpCode, string Status, string KeyNumber, int recvQty)
        {

            string str = " ";
            try
            {
                var error = "insert into ErrorLog(Report,Msg,DTTM) values('TAB Sample 1','" + Date + "',Getdate())";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, error);

                if (Date.Trim() == "")
                    Date = DateTime.Now.ToString("dd-MMM-yyyy");

                if (CommonModule.ConvertStringToDate(Date.Trim()).Year == 1900)
                {
                    Date = DateTime.Now.ToString("dd-MMM-yyyy");
                }
                error = "insert into ErrorLog(Report,Msg,DTTM) values('TAB Sample 2','" + Date + "',Getdate())";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, error);

                string[] values = OrderWiseID.Split(',');
                for (int i = 0; i < values.Length; i++)
                {
                    var Orderid = values[i].Trim();
                    if (Orderid != "")
                    {
                        CreateOrderWiseLog(Orderid, "Before", EmpCode);

                        if (Type == "1")
                            str = "  update Orderwise set Ex_Closure_dt='" + Date + "'  where id = " + Orderid;

                        if (Type == "3")
                        {
                            str = " insert into Orderwise_Rec (Orderwise_id,RecQty,UserName,Complete_Date,DTTM) values(" + Orderid + "," + recvQty + ",'" + EmpCode + "','" + Date + "',GETDATE()) ";
                            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

                            str = "  update Orderwise set Act_Complete_Date='" + Date + "',status='Complete'  where (Select sum(RecQty) RecQty from Orderwise_Rec where Orderwise_id = " + Orderid + ") = QUANTITY and  id = " + Orderid;
                        }

                        if (Type == "4")
                            str = " OL_SPUpdateTNA '" + KeyNumber + "',0,'','','',''," + Orderid + ",'" + Status + "','','','','" + EmpCode + "' ";


                        str = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
                        CreateOrderWiseLog(Orderid, "After", EmpCode);
                    }

                }
            }
            catch(Exception e)
            {
                str = "insert into ErrorLog(Report,Msg,DTTM) values('TAB Sample','" + e.Message + "',Getdate())";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            }


            return str;
        }

        public IEnumerable<object> GetActivityStatus(string RefNo, string Compcode, string EmpCode)
        {

            //var model = (from o in rep.ORDERWISEs
            //             join a in rep.Activities on o.ACT_NAME equals a.ID
            //             join u in rep.USER_RIGHTs on o.USER_NM equals u.id
            //             where (u.PayCode == EmpCode && o.KEY_NO == RefNo && o.CompCode == Compcode)
            //             select new
            //             {
            //                 OrderwiseID = o.id,
            //                 TARGETDATE = (o.Ex_Closure_dt == null ? ((DateTime)o.TARGETDATE.Value).ToString("dd-MMM-yyyy") : ((DateTime)o.Ex_Closure_dt.Value).ToString("dd-MMM-yyyy")),
            //                 Status = o.Status,
            //                 Act_Complete_Date = o.Act_Complete_Date == null ? "" : ((DateTime)o.Act_Complete_Date.Value).ToString("dd-MMM-yyyy"),
            //                 USER_NM = o.USER_NM,
            //                 CompCode = o.CompCode,
            //                 ACt_Name = a.ACt_Name,
            //                 Act_id = a.ID,
            //                 Active = o.Act_Complete_Date == null ? 1 : 0
            //             }).Distinct().ToList();

            string str = " ";

            str = " Declare @User_Nm int, @UserName varchar(50),@Edp  int = 0, @Admin  int = 0     ";
            str += "  Select @User_Nm = id,@UserName=[LOGIN] from USER_RIGHT where paycode = '" + EmpCode + "' ";

            str += "  if exists(Select * from dbo.[Fun_GetPermissions](@UserName, 'PENDING ACTIVITY', '') where PermissionName = 'EDP') ";
            str += "  Set @Edp = 1 ";

            str += "  if exists(Select * from dbo.[Fun_GetPermissions](@UserName, 'PENDING ACTIVITY', '') where PermissionName = 'ADMIN') ";
            str += "  Set @Admin = 1 ";

            str += "   Select User_nm into #Usernm from Usernm where AsstUser=@User_Nm  ";
            str += "    insert into #Usernm values(@User_Nm)  ";
            str += "  insert into #Usernm Select id  from USER_RIGHT where Merchant_head = (Select [Login]   from USER_RIGHT where id = @User_Nm)  ";
            str += "  ";
            str += "    Select O.ID,Convert(varchar(15), isnull(O.Ex_Closure_dt, O.TARGETDATE), 106) TARGETDATE ,Convert(varchar(15),O.Act_Complete_Date,106) Act_Complete_Date ,a.ACt_Name ";
            str += "  ,case when o.Act_Complete_Date is null then 1 else  0 end Active,O.Status,O.QUANTITY,O.QUANTITY -  isnull(Rec.RecQty,0) BalQty ";
            str += " from  Orderwise O ";
            str += "     left join Activity a on a.ID = O.ACT_NAME ";
            str += "     left join Export_Order eo on eo.key_number = O.KEY_NO and eo.CompCode = O.CompCode ";
            str += "     Left Join Orderwise D on O.KEY_NO = D.KEY_NO and O.CompCode = D.CompCode and O.D_Dependent = D.ACT_NAME ";
            str += "    Left Join (Select Orderwise_id,sum(RecQty) RecQty from Orderwise_Rec Group by Orderwise_id) Rec on Rec.Orderwise_id = O.id ";
            //  str += "     Left Join  USER_RIGHT u on u.id = O.USER_NM ";
            str += " where O.KEY_NO  ='" + RefNo + "' and o.CompCOde = '" + Compcode + "' and   (  @Admin = 1 or @Edp = 1 or  O.USER_NM  in ( Select User_nm from   #Usernm ) or   eo.MERCHANDISER in ( Select User_nm from   #Usernm ) ) ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            List<Sp_PatternSummary_En> _Sample = new List<Sp_PatternSummary_En>();

            foreach (DataRow dr in dt.Rows)
            {
                _Sample.Add(new Sp_PatternSummary_En
                {
                    OrderwiseID = CommonModule.ConvertStringToInt(dr["ID"].ToString()),
                    TargetDate = dr["TARGETDATE"].ToString(),
                    Act_Complete_Date = dr["Act_Complete_Date"].ToString(),
                    ACt_Name = dr["ACt_Name"].ToString(),
                    Status = dr["Status"].ToString(),
                    Active = CommonModule.ConvertStringToInt(dr["Active"].ToString()),
                    Qty = CommonModule.ConvertStringToInt(dr["QUANTITY"].ToString()),
                    PendingQty = CommonModule.ConvertStringToInt(dr["BalQty"].ToString())
                });
            }

            return _Sample;
        }

        public IEnumerable<Vw_OrderWise> GetSampleRecData(string CompCode, string EmpCode, DateTime Date)
        {
            if (Date == null)
                Date = DateTime.Now;

            string str = " Declare @User_Nm int,@UserName varchar(50),@Edp  int = 0 ,@Admin  int = 0     ";
            str += "  Select @User_Nm = id,@UserName=[LOGIN] from USER_RIGHT where paycode = '" + EmpCode + "' ";

            str += "  if exists(Select * from dbo.[Fun_GetPermissions](@UserName, 'PENDING ACTIVITY', '') where PermissionName = 'EDP') ";
            str += "  Set @Edp = 1 ";

            str += "  if exists(Select * from dbo.[Fun_GetPermissions](@UserName, 'PENDING ACTIVITY', '') where PermissionName = 'ADMIN') ";
            str += "  Set @Admin = 1 ";

            str += "   Select User_nm into #Usernm from Usernm where ( AsstUser= @User_Nm  )  ";
            str += "    insert into #Usernm values(@User_Nm)  ";
            str += "  insert into #Usernm Select id  from USER_RIGHT where (Merchant_head = (Select [Login]   from USER_RIGHT where id = @User_Nm)  ) ";
            str += "  Select User_nm, @Edp edp, @Admin admin from   #Usernm  ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

            List<int> Styles = new List<int>();
            int edp = 0, admin = 0;
            foreach (DataRow row in dt.Rows)
            {
                Styles.Add(int.Parse(row["User_nm"].ToString()));
                edp = CommonModule.ConvertStringToInt(row["edp"].ToString());
                admin = CommonModule.ConvertStringToInt(row["admin"].ToString());
            }

            var model = from o in rep.ORDERWISEs
                        join eo in rep.EXPORT_ORDERs on new { KEY_NUMBER = o.KEY_NO, o.CompCode } equals new { eo.KEY_NUMBER, eo.CompCode }
                        where ((Styles.Contains(o.USER_NM.Value) || Styles.Contains(eo.MERCHANDISER.Value) || edp == 1 || admin == 1) && o.Act_Complete_Date == null && eo.Job_Buyer != "B")// && o.KEY_NO.Contains("SO-"))
                        select new Vw_OrderWise
                        {
                            Style_No = o.STYLE_NO,
                            D_StyleNo = eo.D_StyleNo,
                            Key_no = o.KEY_NO,
                            BuyerId = o.BUYER,
                            CompCode = o.CompCode,
                            O_CompCode = o.O_CompCode,
                            Sampling_Type = eo.Sampling_Type,
                            TOTAL_QUANTITY = eo.TOTAL_QUANTITY,
                        };


            //select o;
            //select new
            //{ 
            //    KEY_NO = o.KEY_NO,
            //    CompCode = o.CompCode,
            //    O_CompCode = o.O_CompCode,
            //    STYLE_NO = o.STYLE_NO,
            //    BUYER = o.BUYER
            //};

            return model;
        }

        public IEnumerable<object> GetSampleRecPremisesData(string CompCode, string EmpCode, DateTime Date)
        {
            if (Date == null)
                Date = DateTime.Now;


            var model = (from o in GetSampleRecData(CompCode, EmpCode, Date)
                         join p in rep.PREMISEs on (o.CompCode ?? o.O_CompCode) equals p.CompCode
                         select new
                         {
                             N_CompCode = p.N_CompCode,
                             CompCode = o.CompCode
                         }).Distinct().ToList().OrderBy(x => x.N_CompCode);


            return model;
        }

        public IEnumerable<object> GetSampleRecBuyerData(string CompCode, string EmpCode, DateTime Date)
        {
            if (Date == null)
                Date = DateTime.Now;



            var model = (from o in GetSampleRecData(CompCode, EmpCode, Date)
                         join p in rep.PTY_MTs on o.BuyerId equals p.Id
                         where (o.CompCode ?? o.O_CompCode) == CompCode
                         select new
                         {
                             BuyerId = p.Id,
                             BuyerName = p.Alias
                         }).Distinct().ToList().OrderBy(x => x.BuyerName);


            return model;
        }

        public IEnumerable<dynamic> ProdBalStyle(string CompCode, string EmpCode, int BuyerID, DateTime Date)
        {
            if (Date == null)
                Date = DateTime.Now;

            //string str = " Declare @User_Nm int  ";
            //str += "  Select @User_Nm = id from USER_RIGHT where paycode = '" + EmpCode + "' ";
            //str += "   Select User_nm into #Usernm from Usernm where AsstUser=@User_Nm  ";
            //str += "    insert into #Usernm values(@User_Nm)  ";
            //str += "  insert into #Usernm Select id  from USER_RIGHT where Merchant_head = (Select [Login]   from USER_RIGHT where id = @User_Nm)  ";
            //str += "  Select User_nm from   #Usernm  ";
            //DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

            //List<int> Styles = new List<int>();
            //foreach (DataRow row in dt.Rows)
            //{
            //    Styles.Add(int.Parse(row["User_nm"].ToString()));
            //}                       

            var model = (from o in GetSampleRecData(CompCode, EmpCode, Date)
                             //  join eo in rep.EXPORT_ORDERs on new { KEY_NUMBER = o.KEY_NO, o.CompCode } equals new { eo.KEY_NUMBER, eo.CompCode }
                         join s in rep.STYLEs on o.Style_No equals s.id
                         where (o.CompCode ?? o.O_CompCode) == CompCode && o.BuyerId == BuyerID
                         select new
                         {
                             StyleId = o.D_StyleNo == null ? s.id.ToString() : o.D_StyleNo,
                             StyleNo = (o.D_StyleNo == null ? s.STYLENO : o.D_StyleNo) + " (" + o.Key_no + ") " + (o.Sampling_Type == "0" ? "" : o.Sampling_Type),
                             KeyNumber = o.Key_no,
                             CompCode = o.CompCode,
                             Sampling_Type = o.Sampling_Type,
                             TOTAL_QUANTITY = o.TOTAL_QUANTITY
                         }).Distinct().ToList().OrderBy(x => x.StyleNo);


            return model;
        }

        public IEnumerable<object> ProdBalColour(string CompCode, string EmpCode, DateTime Date, string KeyNumber, int Style, int? PrintId, int? ColourId, string Desc)
        {
            if (Date == null)
                Date = DateTime.Now;

            var model = from prod in rep.TblSampleBalDatas
                        where (prod.PayCode == EmpCode && prod.BalQty > 0 && prod.keyNo == KeyNumber && prod.STYLE == Style)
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

        public IEnumerable<object> ProdBalPrint(string CompCode, string EmpCode, DateTime Date, string KeyNumber, int Style, int? PrintId, int? ColourId, string Desc)
        {
            if (Date == null)
                Date = DateTime.Now;

            var model = from prod in rep.TblSampleBalDatas
                        where (prod.PayCode == EmpCode && prod.BalQty > 0 && prod.keyNo == KeyNumber && prod.STYLE == Style)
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


        public IEnumerable<object> ProdBalDesc(string CompCode, string EmpCode, DateTime Date, string KeyNumber, int Style, int? PrintId, int? ColourId, string Desc)
        {
            if (Date == null)
                Date = DateTime.Now;

            var model = from prod in rep.TblSampleBalDatas
                        where (prod.PayCode == EmpCode && prod.BalQty > 0 && prod.keyNo == KeyNumber && prod.STYLE == Style)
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



    }
}
