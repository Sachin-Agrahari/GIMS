using EntityClass;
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
    public class Stitch
    {
        Productions objProd = new Productions();
        PremisesU objPremises = new PremisesU();

        public void Log(string msg)
        {
            string str = "insert into ErrorLog(Msg,Report,DTTM) values('" + msg + "','Stitch',GETDATE())";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
        }

        public string InsertStitchSetup(tblStitchSetup _tblStitchSetup)
        {
            try
            {
                string str = "   Declare @PreFix varchar(6) = convert(varchar, getdate(), 12),@NextNo varchar(10),@RefNo varchar(10) " +
                    "  Select @NextNo = isnull(Max(cast( REPLACE(RefNo,@PreFix,'0' ) as int)), 0) + 1 from OL_Stitch_Setup  where RefNo Like @PreFix +'%' " +
                    "  Set @RefNo  = @PreFix + REPLICATE('0', 4 - len(@NextNo)) + @NextNo " +
                    "  insert into OL_Stitch_Setup(ProdDate,LineId,StyleId,Operation,OperatorCode,MachineCode,LoginType,LoginCode,DTTM,PrintID,ColorID,CompCode,KeyNumber,PartyID,Descr,RefNo) ";
                str += " values('" + _tblStitchSetup.ProdDate.ToString("dd-MMM-yyyy")
                        + "','" + _tblStitchSetup.LineId + "','" + _tblStitchSetup.StyleId + "','" + _tblStitchSetup.Operation + "','" + _tblStitchSetup.OperatorCode + "','" + _tblStitchSetup.MachineCode
                        + "','" + _tblStitchSetup.LoginType + "','" + _tblStitchSetup.LoginCode + "',GetDate(),'" + _tblStitchSetup.PrintID + "','" + _tblStitchSetup.ColorID
                        + "','" + _tblStitchSetup.CompCode + "','" + _tblStitchSetup.KeyNumber + "','" + _tblStitchSetup.PartyID + "','" + _tblStitchSetup.Descr + "',@RefNo ) ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
                return "Record save successfully";
            }
            catch (Exception e)
            {
                return e.Message;
            } 
        }

        public string InsertStitchDetail(ol_Stitch_Detail _ol_Stitch_Detail)
        {
            try
            {
                string str = "  insert into ol_Stitch_Detail(RefNo,ProdDate,Pass, OperatorCode,OperatorName,LoginCode,Entry_DT,AlterPCS,AlterReason) ";
                str += " values('" + _ol_Stitch_Detail.RefNo
                        + "','" + _ol_Stitch_Detail.ProdDate.ToString("dd-MMM-yyyy HH:mm") + "','" + _ol_Stitch_Detail.Pass + "','" + _ol_Stitch_Detail.OperatorCode + "' ,'" 
                        + _ol_Stitch_Detail.OperatorName + "','" + _ol_Stitch_Detail.LoginCode + "',GetDate(),'" + _ol_Stitch_Detail.AlterPCS + "','" + _ol_Stitch_Detail.AlterReason + "') ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
                return "Record save successfully";
            }
            catch (Exception e)
            {
                return e.Message;
            }
        }

        public DataTable GetStitchSetup(string OperatorCode,string LoginCode)
        {
            //string str = " Select top 1 * from OL_Stitch_Setup where  OperatorCode = '" + OperatorCode + "' Order by id desc ";

            string str = " Select Top 1 L.[lineNo],S.STYLENO,C.[NAME] Color,P.[Print] ,SS.* from OL_Stitch_Setup SS ";
            str += " Left join [lineNo] l on SS.LineId = L.id ";
            str += " Left join  Style S on S.ID = SS.StyleId ";
            str += " Left join  COLOUR C on C.ID = SS.ColorID ";
            str += " Left join[PRINT] P on P.ID = SS.PrintID ";
            str += " where OperatorCode = '" + OperatorCode + "' Order by SS.id desc ";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

            return dt;
        }

        public string InsertStitchEntry(string compcode, string Line_No, int Style
            , int Line, string Key_Number, string Date, string Shift, int ColourID, int PrintID, string Size, string Descr
            , string RejectReason, string RejectRemark, int Stype, string fileName
            , string AlterReason, string AlterRemark, string AlterFileName, string UserName, int Operator, int party, string AlterPassDate, int OTOperator
            , string OBOperation, string LoginType, string AlterPassFileName, int? AlterID, float? OT_Hour, string OperatorCode, string OperatorName, int Qty)
        {
            int Pass = 0, Alter = 0, AlterPass = 0, Reject = 0;

            string str = String.Empty;

            if (Stype == 1)
            {
                Pass = 1;
            }
            else if (Stype == 2)
            {
                Alter = 1;
            }
            else
            {
                AlterReason = "";
                AlterRemark = "";
                AlterFileName = "";
            }

            // rep.PREMISEs.Where(x => x.CompCode == compcode).Single().PremisesTime
            DateTime EntryDT = DateTime.Now;
            DateTime StartTime = objPremises.GetPremises(compcode).Single().PremisesTime ?? DateTime.Now;
            int NoHr = 0;
            var Slot = CreateTimesSlot(StartTime, EntryDT, out NoHr);


            if ((LoginType == "MID LINE" || LoginType == "END LINE"))
            {

                if ((Stype == 1 || Stype == 2))
                {
                    var Stitch = GetTodayStitchEntry(Date, compcode, Key_Number, Style, ColourID, PrintID, Descr, party, "");
                    var ProdQty = objProd.GetTodayProdBalance(Date, compcode, Key_Number, Style, ColourID, PrintID, Descr, party);
                    if (Stitch >= ProdQty)
                    {
                        return "Balance Not Available In Production";
                    }
                }

                if (Stype == 3)
                {
                    Pass = 1;
                    AlterPass = 1;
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




                if (NoHr > 9 && OTOperator == 0 && (LoginType == "MID LINE" || LoginType == "END LINE"))
                {
                    return "Enter OT Operator";
                }

                if (Stype != 3)
                    AlterID = 0;

                if (AlterID > 0)
                {
                    str = "  Select * from OL_StitchEntry(nolock) where isnull(AlterID,0) = " + AlterID;
                    DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
                    if (dt.Rows.Count > 0)
                        return "Alter already Pass";
                }



                str = "  Select top 1 id from OL_StitchEntry(nolock) where Proddate = '" + Date + "' and CompCode = '" + compcode + "' and[Line] = '" + Line + "'  ";
                str += " and Key_number = '" + Key_Number + "' and Style = '" + Style + "' and UserName = '" + UserName + "' and TimeSlot = '" + Slot + "' ";
                str += "  and party = " + party + " and LoginType = '" + LoginType + "' and isnull(Pass,0) <> 0 and AlterPCS = 0  and AlterPass = 0 and ColourID = " + ColourID + " and PrintID = " + PrintID + " and Descr = '" + Descr + "' and Size =  '" + Size + "' ";
                var id = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

                if (id == null || Alter == 1 || AlterPass == 1 || Reject == 1)
                {
                    str = " insert into OL_StitchEntry (Entry_DT,CompCode,Style,Line,Line_No,Key_Number,ProdDate,Shift,UpdateDt,ColourID,PrintID,Descr,Size" +
                        ",Reason,ReasonRemark,Pass,[AlterPCS],AlterPass,Reject,fileName,AlterReason,AlterRemark,AlterFileName,UserName,TimeSlot,Party,AlterPassDate,OBOperation,LoginType" +
                        ",AlterPassFileName,AlterID) ";
                    str += " values(getdate(),'" + compcode
                            + "','" + Style + "','" + Line + "','" + Line_No + "','" + Key_Number + "','" + Date + "','" + Shift + "','" + EntryDT.ToString("dd-MMM-yyyy HH:mm:ss") + "'," + ColourID + "," + PrintID + ",'" + Descr
                            + "','" + Size + "','" + RejectReason + "','" + RejectRemark + "','" + Pass + "','" + Alter + "','" + AlterPass + "','" + Reject
                            + "','" + fileName + "','" + AlterReason + "','" + AlterRemark + "','" + AlterFileName + "' ,'" + UserName + "','" + Slot + "','" + party
                            + "','" + AlterPassDate + "','" + OBOperation + "','" + LoginType + "','" + AlterPassFileName + "','" + AlterID + "') ";
                }
                else
                {
                    str = "  update OL_StitchEntry Set Pass=Pass+1,Entry_DT=GetDate() where id = '" + id + "' ";
                }

                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

                if (AlterID > 0)
                {
                    str = "  Update OL_StitchEntry Set AlterComplete = (Select top 1 id from OL_StitchEntry where isnull(AlterID,0) = " + AlterID + "),AlterPassFileName='" + AlterPassFileName + "' where id = " + AlterID;
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
                }

                if (Operator > 0)
                {
                    str = "  update OL_StitchEntry Set Operator ='" + Operator + "' where ProdDate='" + Date + "' and CompCode= '" + compcode + "' and Line_no = '" + Line_No + "' and isnull(LoginType,'') ='" + LoginType + "' ";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
                }

                if (OTOperator > 0)
                {
                    str = "  update OL_StitchEntry Set OTOperator ='" + OTOperator + "',OT_Hour ='" + OT_Hour + "' where ProdDate='" + Date + "' and CompCode= '" + compcode + "' and Line_no = '" + Line_No + "' and isnull(LoginType,'')  ='" + LoginType + "' ";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
                }
            }
            else
            {
                str = " insert into OL_StitchEntry_Roaming(Entry_DT,CompCode,Style,Line,Line_No,Key_Number,ProdDate,Shift,UpdateDt,ColourID,PrintID,Descr,Size" +
                           ",Reason,ReasonRemark,Pass,[AlterPCS],AlterPass,Reject,fileName,AlterReason,AlterRemark,AlterFileName,UserName,TimeSlot,Party,AlterPassDate,OBOperation,LoginType" +
                           ",AlterPassFileName,AlterID,OperatorCode,OperatorName,Qty) ";
                str += " values(getdate(),'" + compcode
                        + "','" + Style + "','" + Line + "','" + Line_No + "','" + Key_Number + "','" + Date + "','" + Shift + "','" + EntryDT.ToString("dd-MMM-yyyy HH:mm:ss") + "'," + ColourID + "," + PrintID + ",'" + Descr
                        + "','" + Size + "','" + RejectReason + "','" + RejectRemark + "','" + Pass + "','" + Alter + "','" + AlterPass + "','" + Reject
                        + "','" + fileName + "','" + AlterReason + "','" + AlterRemark + "','" + AlterFileName + "' ,'" + UserName + "','" + Slot + "','" + party
                        + "','" + AlterPassDate + "','" + OBOperation + "','" + LoginType + "','" + AlterPassFileName + "','" + AlterID + "','" + OperatorCode + "','" + OperatorName + "','" + Qty + "') ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            }

            //return "Re-Start your App - Record Saved";
            return "Record save successfully*1";
        }

        public List<tblStitchEntry> GetStitchSummary(int unitData, string compcode, string LineNo, string FromDate, string ToDate
           , int? style, int? Colour, int? Print, string Desc, string Size, string AlterReason, string LoginType)
        {
            LoginType = (LoginType == "" || LoginType == null) ? "END LINE" : LoginType;
            List<tblStitchEntry> _stitch = new List<tblStitchEntry>();
            try
            {
                string str = " ";
                str = " Select ProdDate,sum(Pass)-isnull(sum(AlterPass),0) Pass,sum(case when AlterReason Like '%" + AlterReason + "%' then AlterPCS else 0 end) AlterPCS  from OL_StitchEntry(nolock) ";
                str += " where 1=1 ";
                if (style != null && style != 0)
                    str += " and Style ='" + style + "'  ";

                if (FromDate != "")
                    str += " and  ProdDate >= '" + FromDate + "' and  ProdDate <= '" + ToDate + "' ";
                if (compcode != "")
                    str += " and Compcode ='" + compcode + "'  ";
                if (LineNo != "")
                    str += " and Line_no ='" + LineNo + "'  ";

                // str += "   and (AlterReason Like '%" + AlterReason + "%' or isnull(AlterReason,'') ='' )";


                if (unitData == 0)
                {
                    str += " and Style ='" + style + "'  ";
                    str += " and ColourID ='" + Colour + "'  ";
                    str += " and PrintID ='" + Print + "'  ";
                    str += " and Descr ='" + Desc + "'  ";
                    str += " and Size ='" + Size + "'  ";
                }

                if (LoginType == "MID LINE")
                    str += " and LoginType ='" + LoginType + "'  ";
                else
                    str += " and LoginType <> 'MID LINE'  ";

                str += "  Group by ProdDate Having sum(case when AlterReason Like '%" + AlterReason + "%' then AlterPCS else 0 end)  > 0 Order by 1  ";
                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

                foreach (DataRow dr in dt.Rows)
                {
                    tblStitchEntry _st = new tblStitchEntry();
                    _st.ProdDate = Convert.ToDateTime(dr["ProdDate"].ToString());
                    _st.Pass = CommonModule.ConvertStringToInt(dr["Pass"].ToString());
                    _st.Alter = CommonModule.ConvertStringToInt(dr["AlterPCS"].ToString());
                    _st.DHU = ((CommonModule.ConvertStringToFloat(dr["AlterPCS"].ToString()) * (float)100.0) / CommonModule.ConvertStringToInt(dr["Pass"].ToString()));

                    _stitch.Add(_st);
                }
            }
            catch (Exception e)
            {

            }

            return _stitch;
        }

        public List<tblStitchEntry> GetStitchEntry(int unitData, string compcode, string LineNo, string FromDate, string ToDate
            , int? style, int? Colour, int? Print, string Desc, string Size, string AlterReason, string LoginType, int? id = 0)
        {
            LoginType = (LoginType == "" || LoginType == null) ? "END LINE" : LoginType;

            List<tblStitchEntry> _stitch = new List<tblStitchEntry>();
            try
            {
                //string str = " Select PR.N_CompCode, S.STYLENO,PM.Name Buyer,C.NAME Colour, P.[Print] [Print], E.ProdDate +CONVERT(DATETIME,PR.PremisesTime) StartTime,PR.StitchActive,E.* ";
                //str += " ,DENSE_RANK() over(Order by ProdDate, Line, TimeSlot) HourNo, MAX(Operator) Over (Partition by ProdDate,E.Compcode,Line_NO) LineOperator, MAX(OTOperator) Over (Partition by ProdDate,E.Compcode,Line_NO) LineOTOperator,E.Line_no + isnull(L.Alias,'') LineAlias from OL_StitchEntry(nolock) E ";

                string str = "  Select PR.N_CompCode, S.STYLENO,PM.Name Buyer, C.NAME Colour, P.[Print] [Print], E.ProdDate +CONVERT(DATETIME, PR.PremisesTime) StartTime,PR.StitchActive ";
                str += "  , max(E.id) id,max(E.Entry_DT) Entry_DT,E.ProdDate,E.CompCode,E.Line_no,E.Style,E.Key_Number,E.Line,E.[Shift],E.Party,E.ColourID,E.PrintID,E.Descr,E.Size ";
                str += " ,sum(E.Pass) Pass,E.AlterPCS,E.AlterPass,E.Reject,E.Reason,E.AlterRemark,E.AlterReason ";
                str += " ,StitchActive,E.AlterFileName,E.AlterPassFileName,E.OBOperation,E.LoginType,E.AlterID,E.AlterComplete,E.TimeSlot,E.Operator,E.OTOperator ";
                str += " ,DENSE_RANK() over(Order by ProdDate, Line, TimeSlot) HourNo, MAX(Operator) Over(Partition by ProdDate, E.Compcode, Line_NO) LineOperator, MAX(OTOperator) Over(Partition by ProdDate, E.Compcode, Line_NO) LineOTOperator  ";
                str += " ,E.Line_no + isnull(L.Alias,'') LineAlias,L.Sno from OL_StitchEntry(nolock) E";

                str += "    Left Join STYLE S on E.Style = S.id ";
                str += "    LEFT Join PTY_MT PM on PM.Id = S.Buyer ";
                str += "    Left Join COLOUR C on C.id = E.ColourID  ";
                str += "    Left Join [PRINT] P on P.id = E.PrintID ";
                str += "    Left join PREMISES PR on  PR.CompCode = E.CompCode  ";
                str += "    Left join [lineNo] L on  L.id = E.Line  ";
                str += " where 1=1 ";
                if (style != null && style != 0)
                    str += " and E.Style ='" + style + "'  ";
                if (id > 0)
                {
                    str += " and  E.id = '" + id + "' ";
                }
                if (FromDate != "")
                    str += " and  isnull(Actual_Ch_Ord_Dt,ProdDate) >= '" + FromDate + "' and  isnull(Actual_Ch_Ord_Dt,ProdDate) <= '" + ToDate + "' ";
                if (compcode != "")
                    str += " and E.Compcode ='" + compcode + "'  ";
                if (LineNo != "" && LineNo != null)
                    str += " and Line_no ='" + LineNo + "'  ";

                if (AlterReason != "")
                    str += " and ( E.AlterReason Like '%" + AlterReason + "%' OR isnull(E.AlterReason,'') = '' ) ";

                if (LoginType == "MID LINE")
                    str += " and isnull(E.LoginType,'') ='" + LoginType + "'  ";
                else
                    str += " and isnull(E.LoginType,'') <> 'MID LINE'  ";


                if (unitData == 0)
                {
                    str += " and Style ='" + style + "'  ";
                    str += " and ColourID ='" + Colour + "'  ";
                    str += " and PrintID ='" + Print + "'  ";
                    str += " and Descr ='" + Desc + "'  ";
                    if (Size != null)
                        str += " and Size ='" + Size + "'  ";
                }

                str += "    Group by PR.N_CompCode, S.STYLENO,PM.Name ,C.NAME , P.[Print] , E.ProdDate + CONVERT(DATETIME, PR.PremisesTime) ,PR.StitchActive ";
                str += " ,E.ProdDate,E.CompCode,E.Line_no,E.Style,E.Key_Number,E.Line,E.[Shift],E.Party,E.ColourID,E.PrintID,E.Descr,E.Size ";
                str += " ,E.AlterPCS,E.AlterPass,E.Reject,E.Reason,E.AlterRemark,E.AlterReason ";
                str += " ,StitchActive,E.AlterFileName,E.AlterPassFileName,E.OBOperation,E.LoginType,E.AlterID,E.AlterComplete,E.TimeSlot,E.Operator,E.OTOperator ";
                str += "  ,L.Alias,L.Sno";

                str += " Order by L.Sno desc ";

                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
                // var dr = SqlHelper.ExecuteReader(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
                foreach (DataRow dr in dt.Rows)
                {
                    tblStitchEntry _st = new tblStitchEntry();
                    _st.id = Convert.ToInt32(dr["id"].ToString());
                    _st.Entry_DT = Convert.ToDateTime(dr["Entry_DT"].ToString());
                    _st.ProdDate = Convert.ToDateTime(dr["ProdDate"].ToString());
                    _st.CompCode = dr["CompCode"].ToString();
                    _st.Line_no = dr["Line_no"].ToString();
                    _st.LineAlias = dr["LineAlias"].ToString();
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
                    _st.OTOperator = CommonModule.ConvertStringToInt(dr["LineOTOperator"].ToString());
                    _st.StitchActive = CommonModule.ConvertStringToInt(dr["StitchActive"].ToString());

                    _st.CurrentTimeSlot = CreateTimesSlot(Convert.ToDateTime(dr["StartTime"].ToString()), DateTime.Now, out Hr_No);
                    _st.Hr_No = Hr_No;
                    _st.HourNo = CommonModule.ConvertStringToInt(dr["HourNo"].ToString());

                    _st.AlterFileName = "http://192.168.41.4:236//GIMS_DOCUMENTS/StitchGarmentImage/Alter/" + dr["AlterFileName"].ToString();
                    _st.AlterPassFileName = "http://192.168.41.4:236//GIMS_DOCUMENTS/StitchGarmentImage/AlterPass/" + dr["AlterPassFileName"].ToString();

                    //_st.AlterFileName = "http://192.168.41.148//Vgems_WebApi//GIMS_DOCUMENTS/StitchGarmentImage/Alter/" + dr["AlterFileName"].ToString();
                    //_st.AlterPassFileName = "http://192.168.41.148//Vgems_WebApi//GIMS_DOCUMENTS/StitchGarmentImage/AlterPass/" + dr["AlterPassFileName"].ToString();


                    _st.OBOperation = dr["OBOperation"].ToString();
                    _st.LoginType = dr["LoginType"].ToString();
                    _st.AlterID = CommonModule.ConvertStringToInt(dr["AlterID"].ToString());
                    _st.AlterComplete = CommonModule.ConvertStringToInt(dr["AlterComplete"].ToString());

                    _stitch.Add(_st);
                }


            }
            catch (Exception e)
            {

            }

            return _stitch;
        }

        public List<tblStitchEntry> GetTodayEntryNew(int unitData, string compcode, string LineNo, string FromDate, string ToDate
            , int? style, int? Colour, int? Print, string Desc, string Size, string AlterReason, string LoginType, string User = "", string OperatorCode = "")
        {
            LoginType = (LoginType == "" || LoginType == null) ? "END LINE" : LoginType;
            List<tblStitchEntry> _stitch = new List<tblStitchEntry>();
            try
            {
                string str = " Select   E.CompCode,";
                str += "  E.ProdDate,E.Line_no,E.Style,E.Key_Number,E.Line,sum(case when AlterPass = 1 then 0 else E.Pass end) Pass,SUM(AlterPCS) AlterPCS,SUM(AlterPass) AlterPass,SUM(Reject) Reject ";
                str += " ,E.Reason,E.AlterRemark,Max(E.AlterReason) AlterReason ";
                str += " ,max(E.Operator) Operator,max(E.OTOperator) OTOperator ";
                if (LoginType == "MID LINE" || LoginType == "END LINE")
                    str += " from OL_StitchEntry(nolock) E ";
                else
                    str += " from OL_StitchEntry_Roaming(nolock) E ";
                //str += "    Left Join STYLE S on E.Style = S.id ";
                //str += "    LEFT Join PTY_MT PM on PM.Id = S.Buyer ";
                //str += "    Left Join COLOUR C on C.id = E.ColourID  ";
                //str += "    Left Join [PRINT] P on P.id = E.PrintID ";
                //str += "    Left join PREMISES PR on  PR.CompCode = E.CompCode  ";
                //str += "    Left join [lineNo] L on  L.id = E.Line  ";
                str += " where 1=1 ";
                if (style != null && style != 0)
                    str += " and E.Style ='" + style + "'  ";

                if (FromDate != "")
                    str += " and   Convert(Date,ProdDate) >= '" + FromDate + "' and   Convert(Date,ProdDate) <= '" + ToDate + "' ";
                if (compcode != "")
                    str += " and E.Compcode = '" + compcode + "' ";// in (Select CompCode from dbo.FunPremisesAliasTransfer('" + compcode + "',ProdDate))   ";
                if (LineNo != "" && LineNo != null)
                    str += " and Line_no ='" + LineNo + "'  ";
                //if (LoginType != "")
                //    str += " and isnull(E.LoginType,'') ='" + LoginType + "'  ";

                if (AlterReason != "")
                    str += " and ( E.AlterReason Like '%" + AlterReason + "%' OR isnull(E.AlterReason,'') = '' ) ";

                //  if (LoginType == "MID LINE")
                str += " and isnull(E.LoginType,'END LINE') ='" + LoginType + "'  ";
                // else
                //    str += " and isnull(E.LoginType,'') <> 'MID LINE'  ";

                if (LoginType != "MID LINE" && LoginType != "END LINE")
                {
                    str += " and isnull(E.UserName,'') ='" + User + "'  ";
                    if (unitData == 0)
                        str += " and isnull(E.OperatorCode,'') ='" + OperatorCode + "'  ";
                }

                if (unitData == 0)
                {
                    str += " and Style ='" + style + "'  ";
                    str += " and ColourID ='" + Colour + "'  ";
                    str += " and PrintID ='" + Print + "'  ";
                    str += " and Descr ='" + Desc + "'  ";
                    if (Size != null)
                        str += " and Size ='" + Size + "'  ";
                }
                str += " Group by E.CompCode, ";//
                str += " E.ProdDate,E.Line_no,E.Style,E.Key_Number,E.Line ";
                str += "  ,E.Reason,E.AlterRemark ";//,E.AlterReason  ,E.AlterPass ";


                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
                // var dr = SqlHelper.ExecuteReader(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
                foreach (DataRow dr in dt.Rows)
                {
                    tblStitchEntry _st = new tblStitchEntry();

                    _st.ProdDate = Convert.ToDateTime(dr["ProdDate"].ToString());
                    _st.CompCode = dr["CompCode"].ToString();
                    _st.Line_no = dr["Line_no"].ToString();
                    //_st.LineAlias = dr["LineAlias"].ToString();
                    _st.Style = Convert.ToInt32(dr["Style"].ToString());
                    //_st.Key_Number = dr["Key_Number"].ToString();
                    _st.Line = Convert.ToInt32(dr["Line"].ToString());

                    _st.Pass = CommonModule.ConvertStringToInt(dr["Pass"].ToString());
                    _st.Alter = CommonModule.ConvertStringToInt(dr["AlterPCS"].ToString());
                    _st.AlterPass = CommonModule.ConvertStringToInt(dr["AlterPass"].ToString());
                    _st.Reject = CommonModule.ConvertStringToInt(dr["Reject"].ToString());
                    _st.ReasonReject = dr["Reason"].ToString();
                    _st.AlterRemark = dr["AlterRemark"].ToString();
                    _st.AlterReason = dr["AlterReason"].ToString();


                    _st.Operator = CommonModule.ConvertStringToInt(dr["Operator"].ToString());
                    _st.OTOperator = CommonModule.ConvertStringToInt(dr["OTOperator"].ToString());


                    _stitch.Add(_st);
                }

            }
            catch (Exception e)
            {

            }

            return _stitch;
        }

        public List<tblStitchEntry> GetStitchRovingSummary(string compcode, string LineNo, string ProdDate, string OperatorCode, string LoginType, string UserName)
        {
            LoginType = (LoginType == "" || LoginType == null) ? "END LINE" : LoginType;
            List<tblStitchEntry> _stitch = new List<tblStitchEntry>();
            try
            {
                //   ProdDate = "2024-10-21";

                string str = "Select CAST( DateName(HOUR,ProdDate) as int) HR,SUM(Pass) Pass,SUM(AlterPCS) Fail,SUM(Pass+AlterPCS) Total from OL_StitchEntry_Roaming(nolock) ";
                str += " where Convert(Date, ProdDate) = '" + ProdDate + "' and  LoginType ='ROVING' and Line_no = '" + LineNo + "' and OperatorCode = '" + OperatorCode + "'   and UserName = '" + UserName + "' ";
                str += " Group by DateName(HOUR, ProdDate) Order by  1 ";

                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
                // var dr = SqlHelper.ExecuteReader(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
                foreach (DataRow dr in dt.Rows)
                {
                    tblStitchEntry _st = new tblStitchEntry();

                    _st.HourNo = CommonModule.ConvertStringToInt(dr["HR"].ToString());

                    _st.Pass = CommonModule.ConvertStringToInt(dr["Pass"].ToString());
                    _st.Alter = CommonModule.ConvertStringToInt(dr["Fail"].ToString());
                    _st.Qty = CommonModule.ConvertStringToInt(dr["Total"].ToString());

                    _stitch.Add(_st);
                }

            }
            catch (Exception e)
            {

            }

            return _stitch;
        }


        public List<tblStitchEntry> GetStitchRovingSummaryNew(string LoginCode, string RefNo,string ProdDate)
        { 
            List<tblStitchEntry> _stitch = new List<tblStitchEntry>();
            try
            {
                //   ProdDate = "2024-10-21";

                string str = "Select CAST( DateName(HOUR,ProdDate) as int) HR,SUM(Pass) Pass,SUM(AlterPCS) Fail,SUM(Pass+AlterPCS) Total from OL_Stitch_Detail  ";
                str += " where LoginCode = '" + LoginCode + "'   and RefNo = '" + RefNo + "' and   Convert(Date,ProdDate) = '" + ProdDate + "'  ";
                str += " Group by DateName(HOUR, ProdDate) Order by  1 ";

                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
                // var dr = SqlHelper.ExecuteReader(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
                foreach (DataRow dr in dt.Rows)
                {
                    tblStitchEntry _st = new tblStitchEntry();

                    _st.HourNo = CommonModule.ConvertStringToInt(dr["HR"].ToString());

                    _st.Pass = CommonModule.ConvertStringToInt(dr["Pass"].ToString());
                    _st.Alter = CommonModule.ConvertStringToInt(dr["Fail"].ToString());
                    _st.Qty = CommonModule.ConvertStringToInt(dr["Total"].ToString());

                    _stitch.Add(_st);
                }

            }
            catch (Exception e)
            {

            }

            return _stitch;
        }



        public List<tblStitchEntry> GetStitchSummaryReport(int unitData, string compcode, string LineNo, string FromDate, string ToDate
         , int? style, int? Colour, int? Print, string Desc, string Size, string AlterReason, string LoginType)
        {
            LoginType = (LoginType == "" || LoginType == null) ? "END LINE" : LoginType;
            List<tblStitchEntry> _stitch = new List<tblStitchEntry>();
            try
            {
                string str = " Select PR.N_CompCode, S.STYLENO,PM.Name Buyer,C.NAME Colour, P.[Print] [Print],E.CompCode ";
                str += " , E.ProdDate,E.Line_no,E.Line_no + isnull(L.Alias, '') LineAlias,E.Style,E.Key_Number,E.Line,sum(case when AlterPass = 1 then 0 else E.Pass end) Pass,SUM(AlterPCS) AlterPCS,SUM(AlterPass) AlterPass,SUM(Reject) Reject ";
                str += " ,E.Reason,E.AlterRemark,E.AlterReason ";
                str += " ,E.Line_no + isnull(L.Alias, '') LineAlias ";
                str += " ,L.sno,max(E.Operator) Operator,max(E.OTOperator) OTOperator ";
                str += " from OL_StitchEntry(nolock) E ";
                str += "    Left Join STYLE S on E.Style = S.id ";
                str += "    LEFT Join PTY_MT PM on PM.Id = S.Buyer ";
                str += "    Left Join COLOUR C on C.id = E.ColourID  ";
                str += "    Left Join [PRINT] P on P.id = E.PrintID ";
                str += "    Left join PREMISES PR on  PR.CompCode = E.CompCode  ";
                str += "    Left join [lineNo] L on  L.id = E.Line  ";
                str += " where 1=1 ";
                if (style != null && style != 0)
                    str += " and E.Style ='" + style + "'  ";

                if (FromDate != "")
                    str += " and  ProdDate >= '" + FromDate + "' and  ProdDate <= '" + ToDate + "' ";
                if (compcode != "")
                    str += " and E.Compcode ='" + compcode + "'  ";
                if (LineNo != "" && LineNo != null)
                    str += " and Line_no ='" + LineNo + "'  ";
                //if (LoginType != "")
                //    str += " and isnull(E.LoginType,'') ='" + LoginType + "'  ";

                if (AlterReason != "")
                    str += " and ( E.AlterReason Like '%" + AlterReason + "%' OR isnull(E.AlterReason,'') = '' ) ";

                if (LoginType == "MID LINE")
                    str += " and isnull(E.LoginType,'') ='" + LoginType + "'  ";
                else
                    str += " and isnull(E.LoginType,'') <> 'MID LINE'  ";


                if (unitData == 0)
                {
                    str += " and Style ='" + style + "'  ";
                    str += " and ColourID ='" + Colour + "'  ";
                    str += " and PrintID ='" + Print + "'  ";
                    str += " and Descr ='" + Desc + "'  ";
                    if (Size != null)
                        str += " and Size ='" + Size + "'  ";
                }
                str += " Group by PR.N_CompCode, S.STYLENO,PM.Name ,C.NAME , P.[Print],PR.StitchActive ,E.CompCode";
                str += " ,E.ProdDate,E.Line_no,E.Line_no + isnull(L.Alias, '') ,E.Style,E.Key_Number,E.Line ";
                str += "  ,E.Reason,E.AlterRemark,E.AlterReason ,L.sno ,E.AlterPass ";
                str += " Order by L.Sno, E.ProdDate  ";

                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
                // var dr = SqlHelper.ExecuteReader(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
                foreach (DataRow dr in dt.Rows)
                {
                    tblStitchEntry _st = new tblStitchEntry();

                    _st.ProdDate = Convert.ToDateTime(dr["ProdDate"].ToString());
                    _st.CompCode = dr["CompCode"].ToString();
                    _st.Line_no = dr["Line_no"].ToString();
                    _st.LineAlias = dr["LineAlias"].ToString();
                    _st.Style = Convert.ToInt32(dr["Style"].ToString());
                    _st.Key_Number = dr["Key_Number"].ToString();
                    _st.Line = Convert.ToInt32(dr["Line"].ToString());

                    _st.Pass = CommonModule.ConvertStringToInt(dr["Pass"].ToString());
                    _st.Alter = CommonModule.ConvertStringToInt(dr["AlterPCS"].ToString());
                    _st.AlterPass = CommonModule.ConvertStringToInt(dr["AlterPass"].ToString());
                    _st.Reject = CommonModule.ConvertStringToInt(dr["Reject"].ToString());
                    _st.ReasonReject = dr["Reason"].ToString();
                    _st.AlterRemark = dr["AlterRemark"].ToString();
                    _st.AlterReason = dr["AlterReason"].ToString();

                    _st.StyleNo = dr["STYLENO"].ToString();
                    _st.Buyer = dr["Buyer"].ToString();
                    _st.N_CompCode = dr["N_CompCode"].ToString();
                    _st.Operator = CommonModule.ConvertStringToInt(dr["Operator"].ToString());
                    _st.OTOperator = CommonModule.ConvertStringToInt(dr["OTOperator"].ToString());


                    _stitch.Add(_st);
                }

            }
            catch (Exception e)
            {

            }

            return _stitch;
        }


        public List<tblStitchEntry> GetStitchSummaryEntry(string compcode, string LineNo, string FromDate, string ToDate
            , int? style, string TimeSlot, int DefectOnly, string LoginType)
        {
            LoginType = (LoginType == "" || LoginType == null) ? "END LINE" : LoginType;
            List<tblStitchEntry> _stitch = new List<tblStitchEntry>();
            try
            {
                // string str = " Select PR.N_CompCode, S.STYLENO,PM.Name Buyer,C.NAME Colour, P.[Print] [Print], E.ProdDate +CONVERT(DATETIME,PR.PremisesTime) StartTime,PR.StitchActive,E.* , MAX(Operator) Over (Partition by ProdDate,E.Compcode,Line_NO) LineOperator from OL_StitchEntry(nolock) E ";

                string str = "    Select Max(E.id) id,max(E.Entry_DT) Entry_DT,ProdDate,E.CompCode,Line_no,Style,Key_Number,Line,[Shift], ";
                str += " Party,ColourID,PrintID,Descr,Size,sum(Pass) Pass,AlterPCS,AlterPass,  ";
                str += " Reject,Reason,AlterRemark,AlterReason,AlterFileName,AlterPassFileName, ";
                str += " STYLENO,Buyer,N_CompCode,  StitchActive ";
                str += " ,PR.N_CompCode, S.STYLENO,PM.Name Buyer, C.NAME Colour, P.[Print] [Print] ";
                str += " , E.ProdDate +CONVERT(DATETIME, PR.PremisesTime) StartTime,PR.StitchActive ";
                str += " ,MAX(Operator) Over(Partition by ProdDate, E.Compcode, Line_NO) LineOperator ";
                str += " from OL_StitchEntry(nolock) E ";

                str += " left Join STYLE S on E.Style = S.id ";
                str += " LEFT Join PTY_MT PM on PM.Id = S.Buyer ";
                str += " Left Join COLOUR C on C.id = E.ColourID  ";
                str += " Left Join [PRINT] P on P.id = E.PrintID ";
                str += " Left join PREMISES PR on  PR.CompCode = E.CompCode  ";
                str += " where 1=1 ";
                if (style != null && style != 0)
                    str += " and E.Style ='" + style + "'  ";

                if (FromDate != "")
                    str += " and  ProdDate >= '" + FromDate + "' and  ProdDate <= '" + ToDate + "' ";
                if (compcode != "")
                    str += " and E.Compcode ='" + compcode + "'  ";
                if (LineNo != "")
                    str += " and Line_no ='" + LineNo + "'  ";

                if (TimeSlot != null && TimeSlot != "")
                    str += " and TimeSlot ='" + TimeSlot + "'  ";
                if (DefectOnly == 1)
                    str += " and AlterPCS =  1 ";

                if (LoginType == "MID LINE")
                    str += " and isnull(E.LoginType,'') ='" + LoginType + "'  ";
                else
                    str += " and isnull(E.LoginType,'') <> 'MID LINE'  ";
                str += "   Group by ProdDate,E.CompCode,Line_no,Style,Key_Number,Line,[Shift], ";
                str += " Party,ColourID,PrintID,Descr,Size,AlterPCS,AlterPass, ";
                str += " Reject,Reason,AlterRemark,AlterReason,AlterFileName,AlterPassFileName, ";
                str += " STYLENO,Buyer,N_CompCode,  StitchActive ";
                str += " ,PR.N_CompCode, S.STYLENO,PM.Name,C.NAME , P.[Print]  ";
                str += " , E.ProdDate +CONVERT(DATETIME, PR.PremisesTime) ,PR.StitchActive ";
                str += " ,Operator ";

                //if (unitData == 0)
                //{
                //    str += " and Style ='" + style + "'  ";
                //}
                str += " Order by id desc ";
                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

                foreach (DataRow dr in dt.Rows)
                {
                    //_stitch.Add(new tblStitchEntry
                    //{
                    //    id = Convert.ToInt32(dr["id"].ToString()),
                    //    Entry_DT = Convert.ToDateTime(dr["Entry_DT"].ToString()),
                    //    CompCode = dr["CompCode"].ToString(),
                    //    Line_no = dr["Line_no"].ToString(),
                    //    //Qty = Convert.ToInt32(dr["Qty"].ToString()),
                    //    //Process = dr["Process"].ToString(),
                    //    Style = Convert.ToInt32(dr["Style"].ToString()),
                    //    Key_Number = dr["Key_Number"].ToString(),
                    //    Line = Convert.ToInt32(dr["Line"].ToString()),
                    //    Shift = dr["Shift"].ToString(),
                    //    //TotalQty = Convert.ToInt32(dr["TotalQty"].ToString()),
                    //    //TotalLineQty = Convert.ToInt32(dr["TotalLineQty"].ToString()),
                    //    Party = Convert.ToInt32(dr["Party"].ToString() == "" ? "0" : dr["Party"].ToString()),
                    //    ColourID = CommonModule.ConvertStringToInt(dr["ColourID"].ToString()),
                    //    PrintID = CommonModule.ConvertStringToInt(dr["PrintID"].ToString()),
                    //    Descr = dr["Descr"].ToString(),
                    //    Size = dr["Size"].ToString(),
                    //    Pass = CommonModule.ConvertStringToInt(dr["Pass"].ToString()),
                    //    Alter = CommonModule.ConvertStringToInt(dr["AlterPCS"].ToString()),
                    //    AlterPass = CommonModule.ConvertStringToInt(dr["AlterPass"].ToString()),
                    //    Reject = CommonModule.ConvertStringToInt(dr["Reject"].ToString()),
                    //    ReasonReject = dr["Reason"].ToString(),
                    //    AlterRemark = dr["AlterRemark"].ToString(),
                    //    AlterReason = dr["AlterReason"].ToString(),
                    //    Slot =  objProd.GetTrackerTimeSlot(compcode, Date, 1).Where(x => (x.FromDate <= Convert.ToDateTime(dr["Entry_DT"].ToString())
                    //                && x.ToDate >= Convert.ToDateTime(dr["Entry_DT"].ToString()))).Single().DataText,
                    //    StyleNo = dr["STYLENO"].ToString(),
                    //    Buyer = dr["Buyer"].ToString(),
                    //    N_CompCode = dr["N_CompCode"].ToString(),
                    //    Colour = dr["Colour"].ToString(),
                    //    Print = dr["Print"].ToString(),
                    //});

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
                    _st.AlterFileName = dr["AlterFileName"].ToString();
                    _st.AlterPassFileName = dr["AlterPassFileName"].ToString();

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

        public tblStitchEntry GetOP_OBByMachineCode(string MachineCode)
        {
            List<tblStitchEntry> _stitch = new List<tblStitchEntry>();
            tblStitchEntry _st = new tblStitchEntry();
            string str = " Select top 1 OperatorCode,OBOperation ,CompCode,Key_Number,Style ,Party,Line from OL_StitchEntry_Roaming  where MachineCode ='" + MachineCode + "' Order by 1 desc ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            foreach (DataRow dr in dt.Rows)
            {
                _st.OperatorCode = dr["OperatorCode"].ToString();
                _st.OBOperation = dr["OBOperation"].ToString();
                _st.CompCode = dr["CompCode"].ToString();
                _st.Key_Number = dr["Key_Number"].ToString();
                _st.Style = CommonModule.ConvertStringToInt(dr["Style"].ToString());
                _st.Party = CommonModule.ConvertStringToInt(dr["Party"].ToString());
                _st.Line = CommonModule.ConvertStringToInt(dr["Line"].ToString());
            }

            return _st;
        }

        public List<tblStitchEntry> GetLastStitchEntry(string UserName, string LoginType)
        {
            LoginType = (LoginType == "" || LoginType == null) ? "END LINE" : LoginType;
            List<tblStitchEntry> _stitch = new List<tblStitchEntry>();
            try
            {
                string str = " Select top 1 * from OL_StitchEntry(nolock) E ";
                str += " where     UserName = '" + UserName + "' ";
                if (LoginType == "MID LINE")
                    str += " and isnull(E.LoginType,'') ='" + LoginType + "'  ";
                else
                    str += " and isnull(E.LoginType,'') <> 'MID LINE'  ";

                str += " Order by 1 desc ";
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

        public int GetTodayStitchEntry(string Date, string compcode, string keyNo, int StyleId, int ColourId, int PrintId, string Desc, int party, string LoginType)
        {
            string str = " ";
            LoginType = (LoginType == "" || LoginType == null) ? "END LINE" : LoginType;
            str = " Select SUM(Pass+AlterPCS) Pass from OL_StitchEntry(nolock) E where ProdDate ='" + Date + "' and Compcode = '" + compcode + "' and Key_Number ='" + keyNo
                + "' and Style=" + StyleId + " and ColourID =" + ColourId + "  and PrintID  =" + PrintId + "  and Descr ='" + Desc + "' and party ='" + party + "' and isnull(AlterPASS,0) = 0 ";
            if (LoginType == "MID LINE")
                str += " and isnull(E.LoginType,'') ='" + LoginType + "'  ";
            else
                str += " and isnull(E.LoginType,'') <> 'MID LINE'  ";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            int ret = 0;
            foreach (DataRow row in dt.Rows)
            {
                ret = CommonModule.ConvertStringToInt(row["Pass"].ToString());
            }
            return ret;
        }

        public tblStitchEntry GetLastEntryStitch(string compcode, string LineNo, string Date, string TimeSlot)
        {
            tblStitchEntry _stitch = new tblStitchEntry();
            List<tblStitchEntry> objStitch = GetStitchEntry(1, compcode, LineNo, Date, Date, null, null, null, "", "", "", "");
            if (objStitch.Count == 0)
            {
                objStitch = GetStitchEntry(1, compcode, LineNo, Date, Date, null, null, null, "", "", "", "");

                if (objStitch.Count != 0)
                    _stitch = objStitch.First();
            }
            else
            {
                _stitch = objStitch.First();
            }
            return _stitch;
        }

        public List<tblStitchEntry> GetRejectReason(string Type)
        {
            DataSet ds = new DataSet();

            string str = " Select id, Remark,CASE when isnull(Code,'') = '' then Remark else Code+'-'+Remark+' ('+ RemarkHindi+')'  end RemarkText ,Code from tblStitch_Remark where Rtype = '" + Type + "' Order by Remark ";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            List<tblStitchEntry> _RejectReason = new List<tblStitchEntry>();
            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                _RejectReason.Add(new tblStitchEntry
                {
                    id = CommonModule.ConvertStringToInt(dr["id"].ToString()),
                    ReasonReject = dr["Remark"].ToString(),
                    RemarkText = dr["RemarkText"].ToString(),
                    ReasonRemark = dr["Code"].ToString()
                });
            }
            return _RejectReason;
        }


        public List<Dictionary<string, object>> GridProductionStatus(string ProdDate, string CompCode, string Line_no, int StyleID)
        {
            DataTable dt = new DataTable();
            string str = "Sp_ProductionDaliyStatus '" + ProdDate + "' ,'" + CompCode + "','" + Line_no + "','" + StyleID + "'";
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

        public List<Dictionary<string, object>> GetLastDefectList(string RefNo )
        {
            DataTable dt = new DataTable();
            string str = " Select top 5 Max(Entry_DT) Entry_DT,AlterReason from ol_Stitch_Detail where RefNo  = '" + RefNo + "' and AlterReason <> '' Group by AlterReason Order by 1 desc ";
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

        public List<tblStitchEntry> GetStitchStyle(string ProdDate, string CompCode, int LineID)
        {
            DataSet ds = new DataSet();

            string str = " ";// Select Styleno,StyleID from VW_FR_SubStyle where StyleID in (Select Style from OL_StitchEntry where  CompCode ='" + CompCode + "' and ProdDate ='" + ProdDate + "' and Line = " + LineID + ") group by Styleno,StyleID  ";
            str = "  Select Styleno, S.id StyleID, Max(E.UpdateDt) LastUpdate from OL_StitchEntry(nolock) E left join Style S on E.Style = S.id ";
            str += "     where E.CompCode = '" + CompCode + "' and ProdDate ='" + ProdDate + "' and Line = " + LineID + " Group by Styleno, S.id  ";
            str += "  Order by 3  desc ";

            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            List<tblStitchEntry> _RejectReason = new List<tblStitchEntry>();
            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                _RejectReason.Add(new tblStitchEntry
                {
                    id = CommonModule.ConvertStringToInt(dr["StyleID"].ToString()),
                    RemarkText = dr["Styleno"].ToString()
                });
            }
            return _RejectReason;
        }

        public List<tblStitchEntry> GetStitchLine(string ProdDate, string CompCode, string Floor = "")
        {
            DataSet ds = new DataSet();
            string str = "  Select D.Line, D.Line_no + ' (' + S.Styleno +')' Line_Alias , D.Line_no   ";
            str += "   from OL_StitchEntry(nolock) D ";
            str += "    Left Join Style S on D.Style = S.Id ";
            str += "    Left Join [LineNo] L  on D.Line_no = L.[lineNo] ";
            str += "  where D.ProdDate = '" + ProdDate + "'and D.CompCode = '" + CompCode + "'";
            if (Floor != "")
            {
                str += "  and ( L.Floor = '" + Floor + "' OR L.Tv_Floor = '" + Floor + "' ) ";
            }
            str += "  Group by  D.Line_no,D.Line,S.Styleno  ";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            List<tblStitchEntry> _RejectReason = new List<tblStitchEntry>();
            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                _RejectReason.Add(new tblStitchEntry
                {
                    Line = CommonModule.ConvertStringToInt(dr["Line"].ToString()),
                    Line_no = dr["Line_no"].ToString(),
                    LineAlias = dr["Line_Alias"].ToString()
                });
            }
            return _RejectReason;
        }

        public List<tblStitchEntry> GetStitchDefectList(string FromDate, string ToDate, string CompCode, string LineNo, int? style)
        {
            DataSet ds = new DataSet();

            string str = " ";// Select Styleno,StyleID from VW_FR_SubStyle where StyleID in (Select Style from OL_StitchEntry where  CompCode ='" + CompCode + "' and ProdDate ='" + ProdDate + "' and Line = " + LineID + ") group by Styleno,StyleID  ";
            str = "  Select CompCode,Line_no,AlterReason,AlterPCS  from OL_StitchEntry(nolock) where ProdDate >= '" + FromDate + "' and  ProdDate <= '" + ToDate + "' ";
            str += " and isnull(AlterReason,'') <> '' and isnull(LoginType,'') <> 'MID LINE' ";
            if (CompCode != "")
                str += "   and CompCode ='" + CompCode + "'";
            if (LineNo != "")
                str += " and Line_no ='" + LineNo + "'  ";
            if (style != null && style != 0)
                str += " and Style ='" + style + "'  ";

            str += "  Order by 3  desc ";

            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            List<tblStitchEntry> _RejectReason = new List<tblStitchEntry>();
            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                _RejectReason.Add(new tblStitchEntry
                {
                    CompCode = dr["CompCode"].ToString(),
                    Line_no = dr["Line_no"].ToString(),
                    AlterReason = dr["AlterReason"].ToString(),
                    Alter = CommonModule.ConvertStringToInt(dr["AlterPCS"].ToString()),
                });
            }
            return _RejectReason;
        }

        public void TransferProduction(int FromLineId, string CompCode, DateTime ProdDate, string UserName, string KeyNo, int Style, int ColourID, int PrintID
            , string Desc, int ToLineId, string ToLine_no)
        {
            string str = " ";
            str = "  update OL_StitchEntry Set FromLine = '" + FromLineId + "', TransferBy ='" + UserName + "', TransferDTTM = GETDATE(), Line ='" + ToLineId + "', Line_no ='" + ToLine_no + "' where  CompCode = '" + CompCode
                + "' and ProdDate = '" + ProdDate.ToString("dd-MMM-yyyy") + "' and Line  =  '" + FromLineId + "' and Style = '" + Style + "' and ColourID = '" + ColourID + "'  and PrintID = '" + PrintID
                + "'  and Descr = '" + Desc + "'";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

            str = " update OL_ProductionTracker Set Line ='" + ToLineId + "', Line_no ='" + ToLine_no + "'  where  CompCode = '" + CompCode
                + "' and ProdDate = '" + ProdDate.ToString("dd-MMM-yyyy") + "' and Line  =  '" + FromLineId + "' and Style = '" + Style + "' and ColourID = '" + ColourID + "'  and PrintID = '" + PrintID
                + "'  and Descr = '" + Desc + "'";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

            str = "  update Production Set [lineNo] ='" + ToLineId + "' where edpNo in (Select EDP_NUMBER from Export_Order_Detail E  where KEY_NUMBER ='" + KeyNo + "' and  Style = '"
                + Style + "' and COLOUR = '" + ColourID + "' and [Print] =  '" + PrintID + "' and DESCRIPTION = '" + Desc + "' ) and [lineNo] = '" + FromLineId + "' and Ch_Ord_Dt = '" + ProdDate.ToString("dd-MMM-yyyy") + "' ";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
        }

    }

}
