using System;
using System.Collections.Generic;
using System.Data.Common.CommandTrees.ExpressionBuilder;
using System.Data.Objects.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;

namespace Vgems_WebApi.Controllers
{
    public class IssueFabController : ApiController
    {

        private vgems2005Entities db = new vgems2005Entities();
        [ResponseType(typeof(issue_acc))]
        public IHttpActionResult GetReferance(string Compcode, string Type, string PurStatus, int PurchaseType, string IssueTo, int Party
        , int Buyer, string Style, string Key_Number, string Bind, string FabIds, string Printids, string Qualityids, string colourids
        , string Process, int Companyid, string IssueType, string Challan)
        {

            //   int Companyid=7;

            string[] Stylesplit = Style.Split(',');
            List<int> Styles = new List<int>();
            int cnt = 0;
            for (int i = 0; i < Stylesplit.Length; i++)
            {
                if (Stylesplit[i] != "" && int.Parse(Stylesplit[i]) != 0)
                {
                    Styles.Add(int.Parse(Stylesplit[i]));
                    cnt++;
                }
            }

            string[] Key_Numbersplit = Key_Number.Split(',');
            List<string> Key_Numbers = new List<string>();
            int cnt1 = 0;
            for (int i = 0; i < Key_Numbersplit.Length; i++)
            {
                if (Key_Numbersplit[i].Trim() != "" && Key_Numbersplit[i].Trim() != "0")
                {
                    Key_Numbers.Add(Key_Numbersplit[i]);
                    cnt1++;
                }
            }


            var _issue_Fab = (from IFB in db.issue_fab
                              where (Challan != null || 1 == 2) && IFB.challanno == Challan
                              select new { DataId = IFB.Po_no, DataValue = IFB.Po_no }).Distinct().ToList();

            if (IssueTo.ToUpper() == "JOBBER")
            {
                if (Challan == null)
                {
                    // EO.ShippedStatus == 0 &&

                    if (IssueType != "Return")
                    {
                        var _issue = (from IFB in db.issue_fab
                                      join EO in db.EXPORT_ORDER on IFB.Key_Number equals EO.KEY_NUMBER
                                      join SF in db.Style_fabric on IFB.Style_fab_id equals SF.Id
                                      join CU in db.conv_unit on SF.Punit equals CU.id
                                      where EO.Job_Buyer == "B" && IFB.Qty_to_be_Issue != 0
                                       && IFB.Jobber_Processor == IssueTo //&& IFB.compcode == Compcode
                                       && IFB.vendor == Party && IFB.import == PurchaseType
                                       && IFB.buyer == Buyer
                                       && (Styles.Contains(IFB.style.Value) || cnt == 0)
                                       && (Key_Numbers.Contains(IFB.Key_Number) || cnt1 == 0)
                                      select new { DataId = IFB.Po_no, DataValue = IFB.Po_no, challandt = IFB.challandt }
                                       ).AsEnumerable()
                                         .Select(x => new { DataValue = x.DataId + " (" + x.challandt.Value.ToString("dd-MMM-yyyy") + ")", DataId = x.DataId }).Distinct().ToList();
                        return Ok(_issue);
                        //select new
                        //              {
                        //                  DataId = IFB.Po_no,
                        //                  DataValue = IFB.Po_no + " (" + IFB.challandt == null ? "" : SqlFunctions.DatePart("d", IFB.challandt) + "-"
                        //                                                + IFB.challandt == null ? "" : SqlFunctions.DatePart("month", IFB.challandt) + "-" 
                        //                                                + IFB.challandt == null ? "" : SqlFunctions.DatePart("yyyy", IFB.challandt) + ")"
                        //              }).Distinct().ToList();
                    }
                    else
                    {

                        var _issue_FabData = (from I in db.issue_fab
                                              join PT in db.PTY_MT on I.vendor equals PT.Id
                                              join PMS in db.PREMISES on PT.PREMISES equals PMS.id
                                              where PMS.CompCode == Compcode
                                              && I.import == PurchaseType
                                              && I.buyer == Buyer
                                              && (Styles.Contains(I.style.Value) || cnt == 0)
                                              && (Key_Numbers.Contains(I.Key_Number) || cnt1 == 0)

                                              select new { I.Po_no, I.compcode }).Distinct();//.ToList().AsEnumerable();


                        _issue_Fab = (from PT in db.PTY_MT
                                      join PMS in db.PREMISES on PT.PREMISES equals PMS.id
                                      join IData in _issue_FabData on PMS.CompCode equals IData.compcode
                                      where PT.Id == Party

                                      //_issue_Fab = (from IData in _issue_FabData
                                      select new { DataId = IData.Po_no, DataValue = IData.Po_no }).ToList();
                    }
                }
                else
                {
                    if (IssueType != "Return")
                    {
                        _issue_Fab = (from IFB in db.issue_fab
                                      join EO in db.EXPORT_ORDER on IFB.Key_Number equals EO.KEY_NUMBER
                                      join SF in db.Style_fabric on IFB.Style_fab_id equals SF.Id
                                      join CU in db.conv_unit on SF.UnitId equals CU.id
                                      join I in db.IssueFs on IFB.Po_no equals I.Po_No // into ps from I in ps.DefaultIfEmpty()
                                      where I.Challanno == Challan
                                      select new { DataId = IFB.Po_no, DataValue = IFB.Po_no }).Distinct().ToList();
                    }
                    else
                    {
                        _issue_Fab = (from I in db.issue_fab
                                      join PT in db.PTY_MT on I.vendor equals PT.Id
                                      join PMS in db.PREMISES on PT.PREMISES equals PMS.id
                                      join ISF in db.IssueFs on I.Po_no equals ISF.Po_No // into ps from I in ps.DefaultIfEmpty()
                                      where ISF.Challanno == Challan
                                      select new { DataId = ISF.Po_No, DataValue = ISF.Po_No }).ToList();
                    }
                }
            }

            if (IssueTo.ToUpper() == "PROCESSOR")
            {
                if (Challan == null)
                {
                    if (PurStatus == "Reprocessing" || PurStatus == "Reject")
                    {
                        if (PurStatus == "Reject")
                        {
                            DateTime Strdt = DateTime.Now.AddYears(-1);

                            _issue_Fab = (from PO in db.po_fab
                                          where (PO.FPOCLOSE != "Y" || (PO.FPOCLOSE == "Y" && PO.Po_date >= Strdt))
                                           && PO.vendor == Party && PO.Company == Companyid
                                            && ((PO.Process == "Grey" && Type == "Grey") || (PO.Process != "Grey" && Type != "Grey"))
                                          select new { DataId = (PO.CompCode + "*" + PO.po_no + "*POFAB"), DataValue = PO.po_no }).Distinct().ToList();
                        }
                        else
                        {
                            _issue_Fab = (from PO in db.po_fab
                                          where PO.FPOCLOSE != "Y" && PO.vendor == Party && PO.Company == Companyid
                                            && ((PO.Process == "Grey" && Type == "Grey") || (PO.Process != "Grey" && Type != "Grey"))
                                          select new { DataId = (PO.CompCode + "*" + PO.po_no + "*POFAB"), DataValue = PO.po_no }).Distinct().ToList();
                        }
                    }

                    else
                    {
                        _issue_Fab = (from PO in db.po_fab
                                      join POISSUE in db.PO_Fab_Issue on PO.Id equals POISSUE.PO_ID
                                      where PO.FPOCLOSE != "Y" && PO.vendor == Party && POISSUE.Mattype == "F" && PO.Company == Companyid
                                        && ((POISSUE.Process == "Grey" && Type == "Grey") || (POISSUE.Process != "Grey" && Type != "Grey"))
                                        && (Buyer == 0 || PO.Buyer == Buyer)
                                        && (Styles.Contains(PO.Style.Value) || cnt == 0)
                                        && (Key_Numbers.Contains(PO.Key_Number) || cnt1 == 0)
                                        && POISSUE.Balance_Qty > 0

                                      select new { DataId = (PO.CompCode + "*" + PO.po_no + "*POFAB"), DataValue = PO.po_no }).Distinct().ToList();

                        var _issue_fab = (from PO in db.po_acc
                                          join POISSUE in db.PO_Acc_Issue on PO.Id equals POISSUE.PO_ID
                                          where PO.fpoclose != "Y" && PO.vendor == Party && POISSUE.Mattype == "F" && PO.Company == Companyid
                                            && ((POISSUE.Process == "Grey" && Type == "Grey") || (POISSUE.Process != "Grey" && Type != "Grey"))
                                            && (Buyer == 0 || PO.Buyer == Buyer)
                                            && (Styles.Contains(PO.Style.Value) || cnt == 0)
                                            && (Key_Numbers.Contains(PO.Key_Number) || cnt1 == 0)

                                            && POISSUE.Balance_Qty > 0
                                          select new { DataId = (PO.CompCode + "*" + PO.po_no + "*POACC"), DataValue = PO.po_no }).Distinct().ToList();

                        _issue_Fab = _issue_Fab.Union(from p1 in _issue_fab
                                                      select new { DataId = p1.DataId, DataValue = p1.DataValue }).OrderBy(p1 => p1.DataValue).ToList();
                    }


                }
                else
                {
                    _issue_Fab = (from PO in db.po_fab
                                  join POISSUE in db.PO_Acc_Issue on PO.Id equals POISSUE.PO_ID
                                  join I in db.issueAs on POISSUE.po_no equals I.Po_no
                                  where I.ChallanNo == Challan
                                    && PO.FPOCLOSE != "Y" && PO.vendor == Party && POISSUE.Mattype == "F" && PO.Company == Companyid
                                    && ((POISSUE.Process == "Grey" && Type == "Grey") || (POISSUE.Process != "Grey" && Type != "Grey"))
                                    && (Buyer == 0 || PO.Buyer == Buyer)
                                    && (Styles.Contains(PO.Style.Value) || cnt == 0)
                                    && (Key_Numbers.Contains(PO.Key_Number) || cnt1 == 0)


                                  select new { DataId = (PO.CompCode + "*" + PO.po_no + "*POACC"), DataValue = PO.po_no }).Distinct().ToList();

                    var _issue_fab = (from PO in db.po_fab
                                      join POISSUE in db.PO_Fab_Issue on PO.Id equals POISSUE.PO_ID
                                      join I in db.issueAs on POISSUE.po_no equals I.Po_no
                                      where I.ChallanNo == Challan
                                        && PO.FPOCLOSE != "Y" && PO.vendor == Party && POISSUE.Mattype == "F" && PO.Company == Companyid
                                        && ((POISSUE.Process == "Grey" && Type == "Grey") || (POISSUE.Process != "Grey" && Type != "Grey"))
                                        && (Buyer == 0 || PO.Buyer == Buyer)
                                        && (Styles.Contains(PO.Style.Value) || cnt == 0)
                                        && (Key_Numbers.Contains(PO.Key_Number) || cnt1 == 0)

                                      select new { DataId = (PO.CompCode + "*" + PO.po_no + "*POFAB"), DataValue = PO.po_no }).Distinct().ToList();

                    _issue_Fab = _issue_Fab.Union(from p1 in _issue_fab
                                                  select new { DataId = p1.DataId, DataValue = p1.DataValue }).OrderBy(p1 => p1.DataValue).ToList();
                }
            }
            else if (IssueType == "DNWO") //group PO by PO.po_no into grouped
            {
                DateTime Strdt = DateTime.Parse("01-Apr-2018");

                _issue_Fab = (from PO in db.po_fab
                              where PO.vendor == Party && PO.Company == Companyid
                                && (PO.ProcessWF == null || PO.ProcessWF == "") && PO.Process != "Grey"
                                && PO.Po_date >= Strdt

                              select new { DataId = PO.po_no, DataValue = PO.po_no }).Distinct().ToList();
            }

            if (_issue_Fab == null)
            {
                return NotFound();
            }
            return Ok(_issue_Fab);
        }

        [ResponseType(typeof(issue_acc))]
        public IHttpActionResult GetMaterial(string Style, string Key_Number, string RefNo, string ProcessType, string IssueTo, int Bind
            , string FabIds, string Printids, string Qualityids, string colourids, string Process, int Status, string Compcode, int Companyid, string IssueType, int Party)
        {


            string[] Stylesplit = Style.Split(',');
            List<int> Styles = new List<int>();
            int cnt = 0;
            for (int i = 0; i < Stylesplit.Length; i++)
            {
                if (Stylesplit[i] != "" && int.Parse(Stylesplit[i]) != 0)
                {
                    Styles.Add(int.Parse(Stylesplit[i]));
                    cnt++;
                }
            }

            string[] Key_Numbersplit = Key_Number.Split(',');
            List<string> Key_Numbers = new List<string>();
            int cnt1 = 0;
            for (int i = 0; i < Key_Numbersplit.Length; i++)
            {
                if (Key_Numbersplit[i].Trim() != "" && Key_Numbersplit[i].Trim() != "0")
                {
                    Key_Numbers.Add(Key_Numbersplit[i]);
                    cnt1++;
                }
            }


            int Printcheck = 0, QualityCheck = 0, ColourCheck = 0;

            string[] RefNosplit = RefNo.Split(',');
            List<string> RefNos = new List<string>();
            for (int i = 0; i < RefNosplit.Length; i++)
            {
                if (RefNosplit[i] != "")
                {
                    RefNos.Add(RefNosplit[i]);
                }
            }

            string[] Fabsplit = FabIds.Split(',');
            List<Double> FabList = new List<Double>();
            for (int i = 0; i < Fabsplit.Length; i++)
            {
                if (Fabsplit[i] != "" && Fabsplit[i] != "0")
                {
                    FabList.Add(int.Parse(Fabsplit[i]));
                }
            }

            string[] Printsplit = Printids.Split(',');
            List<Double> PrintList = new List<Double>();
            for (int i = 0; i < Printsplit.Length; i++)
            {
                if (Printsplit[i] != "" && int.Parse(Printsplit[i]) != 0)
                {
                    PrintList.Add(int.Parse(Printsplit[i]));
                    Printcheck = 1;
                }
            }

            string[] Qualitysplit = Qualityids.Split(',');
            List<Double> QualityList = new List<Double>();
            for (int i = 0; i < Qualitysplit.Length; i++)
            {
                if (Qualitysplit[i] != "" && int.Parse(Qualitysplit[i]) != 0)
                {
                    QualityList.Add(int.Parse(Qualitysplit[i]));
                    QualityCheck = 1;
                }
            }

            string[] Coloursplit = colourids.Split(',');
            List<Double> ColourList = new List<Double>();
            for (int i = 0; i < Coloursplit.Length; i++)
            {
                if (Coloursplit[i] != "" && int.Parse(Coloursplit[i]) != 0)
                {
                    ColourList.Add(int.Parse(Coloursplit[i]));
                    ColourCheck = 1;
                }
            }


            var _issue_Fab = (from p1 in db.po_fab
                              where 1 == 2
                              select new { DataId = p1.Id, DataValue = p1.po_no }).Distinct().ToList();
            if (IssueTo.ToUpper() == "JOBBER")
            {
                if (Bind == 1)
                {
                    _issue_Fab = (from ISF in db.issue_fab
                                  join PM in db.PTY_MT on ISF.vendor equals PM.Id
                                  where ISF.Jobber_Processor == IssueTo
                                  select new { DataId = PM.Id, DataValue = PM.NAME }).Distinct().OrderBy(ISF => ISF.DataValue).ToList();
                }

                if (Bind == 6)
                {
                    _issue_Fab = (from ISF in db.issue_fab
                                  join F in db.FABRICs on ISF.Fabric equals F.id
                                  where RefNos.Contains(ISF.Po_no)
                                  select new { DataId = F.id, DataValue = F.FABRIC1 }).Distinct().OrderBy(ISF => ISF.DataValue).ToList();
                }

                if (Bind == 7)
                {
                    _issue_Fab = (from ISF in db.issue_fab
                                  join P in db.PRINTs on ISF.Print equals P.id
                                  where RefNos.Contains(ISF.Po_no) && FabList.Contains(ISF.Fabric.Value)
                                  select new { DataId = P.id, DataValue = P.Print1 }).Distinct().OrderBy(IA => IA.DataValue).ToList();
                }

                if (Bind == 8)
                {

                    _issue_Fab = (from ISF in db.issue_fab
                                  join C in db.COLOURs on ISF.colour equals C.id
                                  where RefNos.Contains(ISF.Po_no)
                                  && FabList.Contains(ISF.Fabric.Value)
                                  && (PrintList.Contains(ISF.Print.Value) || Printcheck == 0)
                                  select new { DataId = C.id, DataValue = C.NAME }).Distinct().OrderBy(ISF => ISF.DataValue).ToList();
                }

                if (Bind == 9)
                {

                    _issue_Fab = (from ISF in db.issue_fab
                                  join Q in db.QUALITies on ISF.Quality equals Q.Id
                                  where RefNos.Contains(ISF.Po_no)
                                  && FabList.Contains(ISF.Fabric.Value)
                                  && (PrintList.Contains(ISF.Print.Value) || Printcheck == 0)
                                  && (ColourList.Contains(ISF.colour.Value) || ColourCheck == 0)
                                  select new { DataId = Q.Id, DataValue = Q.QUALITY1 }).Distinct().OrderBy(ISF => ISF.DataValue).ToList();


                }

                if (Bind == 10)
                {
                    var _issue_Process = (from ISF in db.issue_fab
                                          where RefNos.Contains(ISF.Po_no)
                                            && FabList.Contains(ISF.Fabric.Value)
                                            && (PrintList.Contains(ISF.Print.Value) || Printcheck == 0)
                                            && (ColourList.Contains(ISF.colour.Value) || ColourCheck == 0)
                                            && (QualityList.Contains(ISF.Quality.Value) || QualityCheck == 0)

                                          select new { DataId = ISF.Process, DataValue = ISF.Process }).Distinct().OrderBy(ISF => ISF.DataValue).ToList();

                    if (_issue_Process == null)
                    {
                        return NotFound();
                    }
                    return Ok(_issue_Process);

                }
                else
                {
                    if (_issue_Fab == null)
                    {
                        return NotFound();
                    }
                    return Ok(_issue_Fab);
                }

            }
            else if (IssueTo.ToUpper() == "PROCESSOR")
            {
                List<string> RefPOFab = new List<string>();
                List<string> RefPOAcc = new List<string>();

                if (Bind == 1)
                {
                    if (Status == 3 || Status == 5)
                    {


                        _issue_Fab = (from PO in db.po_fab
                                      join PM in db.PTY_MT on PO.vendor equals PM.Id
                                      where PO.FPOCLOSE != "Y"
                                        && ((PO.Process == "Grey" && ProcessType == "Grey") || (PO.Process != "Grey" && ProcessType != "Grey"))
                                      select new { DataId = PM.Id, DataValue = PM.NAME }).Distinct().ToList();

                        _issue_Fab = (from p1 in _issue_Fab
                                      select new { DataId = p1.DataId, DataValue = p1.DataValue }).OrderBy(p1 => p1.DataValue).ToList();
                    }
                    else if (Status == 2)
                    {
                        _issue_Fab = (from PO in db.po_fab
                                      join PM in db.PTY_MT on PO.vendor equals PM.Id
                                      join POISSUE in db.PO_Fab_Issue on PO.Id equals POISSUE.PO_ID
                                      where PO.FPOCLOSE != "Y" && POISSUE.Mattype == "F"
                                      select new { DataId = PM.Id, DataValue = PM.NAME }).Distinct().OrderBy(ISF => ISF.DataValue).ToList();


                        var _issue_fab = (from PO in db.po_acc
                                          join PM in db.PTY_MT on PO.vendor equals PM.Id
                                          join POISSUE in db.PO_Acc_Issue on PO.Id equals POISSUE.PO_ID
                                          where PO.fpoclose != "Y" && POISSUE.Mattype == "F"
                                          select new { DataId = PM.Id, DataValue = PM.NAME }).Distinct().ToList();

                        _issue_Fab = _issue_Fab.Union(from p1 in _issue_fab
                                                      select new { DataId = p1.DataId, DataValue = p1.DataValue }).OrderBy(p1 => p1.DataValue).ToList();
                    }

                    else
                    {
                        _issue_Fab = (from PO in db.po_fab
                                      join PM in db.PTY_MT on PO.vendor equals PM.Id
                                      join POISSUE in db.PO_Fab_Issue on PO.Id equals POISSUE.PO_ID
                                      where PO.FPOCLOSE != "Y" && POISSUE.Mattype == "F"
                                        && ((POISSUE.Process == "Grey" && ProcessType == "Grey") || (POISSUE.Process != "Grey" && ProcessType != "Grey"))
                                      select new { DataId = PM.Id, DataValue = PM.NAME }).Distinct().OrderBy(ISF => ISF.DataValue).ToList();


                        var _issue_fab = (from PO in db.po_acc
                                          join PM in db.PTY_MT on PO.vendor equals PM.Id
                                          join POISSUE in db.PO_Acc_Issue on PO.Id equals POISSUE.PO_ID
                                          where PO.fpoclose != "Y" && POISSUE.Mattype == "F"
                                            && ((POISSUE.Process == "Grey" && ProcessType == "Grey") || (POISSUE.Process != "Grey" && ProcessType != "Grey"))
                                          select new { DataId = PM.Id, DataValue = PM.NAME }).Distinct().ToList();

                        _issue_Fab = _issue_Fab.Union(from p1 in _issue_fab
                                                      select new { DataId = p1.DataId, DataValue = p1.DataValue }).OrderBy(p1 => p1.DataValue).ToList();
                    }

                }
                else
                {
                    po_fab _PO = new po_fab();
                    if (RefNo != "0")
                    {
                        string[] RefNosplitPO = RefNo.Split(',');

                        for (int i = 0; i < RefNosplitPO.Length; i++)
                        {
                            if (RefNosplitPO[i] != "")
                            {
                                if (RefNosplitPO[i].Split('*')[2] == "POFAB")
                                    RefPOFab.Add(RefNosplitPO[i].Split('*')[0] + "*" + RefNosplitPO[i].Split('*')[1]);

                                if (RefNosplitPO[i].Split('*')[2] == "POACC")
                                    RefPOAcc.Add(RefNosplitPO[i].Split('*')[0] + "*" + RefNosplitPO[i].Split('*')[1]);
                            }
                        }

                    }
                }


                if (Bind == 6)
                {
                    _issue_Fab = (from PO in db.po_fab
                                  join POISSUE in db.PO_Fab_Issue on PO.Id equals POISSUE.PO_ID
                                  join F in db.FABRICs on POISSUE.fabric equals F.id
                                  where RefPOFab.Contains(PO.CompCode + "*" + PO.po_no) && PO.FPOCLOSE != "Y" && POISSUE.Mattype == "F"
                                   && ((POISSUE.Process == "Grey" && ProcessType == "Grey") || (POISSUE.Process != "Grey" && ProcessType != "Grey"))
                                   && POISSUE.Balance_Qty > 0
                                  select new { DataId = F.id, DataValue = F.FABRIC1 }).Distinct().ToList();

                    var _issue_fab = (from PO in db.po_acc
                                      join POISSUE in db.PO_Acc_Issue on PO.Id equals POISSUE.PO_ID
                                      join F in db.FABRICs on POISSUE.Fabric equals F.id
                                      where RefPOAcc.Contains(PO.CompCode + "*" + PO.po_no) && PO.fpoclose != "Y" && POISSUE.Mattype == "F"
                                        && ((POISSUE.Process == "Grey" && ProcessType == "Grey") || (POISSUE.Process != "Grey" && ProcessType != "Grey"))
                                        && POISSUE.Balance_Qty > 0
                                      select new { DataId = F.id, DataValue = F.FABRIC1 }).Distinct().ToList();

                    _issue_Fab = _issue_Fab.Union(from p1 in _issue_fab
                                                  select new { DataId = p1.DataId, DataValue = p1.DataValue }).OrderBy(p1 => p1.DataValue).ToList();

                }

                if (Bind == 7)
                {
                    _issue_Fab = (from PO in db.po_fab
                                  join POISSUE in db.PO_Fab_Issue on PO.Id equals POISSUE.PO_ID
                                  join T in db.PRINTs on POISSUE.print equals T.id
                                  where RefPOFab.Contains(PO.CompCode + "*" + PO.po_no) && PO.FPOCLOSE != "Y" && POISSUE.Mattype == "F"
                                   && ((POISSUE.Process == "Grey" && ProcessType == "Grey") || (POISSUE.Process != "Grey" && ProcessType != "Grey"))
                                   && POISSUE.Balance_Qty > 0
                                   && FabList.Contains(PO.Fabric.Value)

                                  select new { DataId = T.id, DataValue = T.Print1 }).Distinct().ToList();

                    var _issue_fab = (from PO in db.po_acc
                                      join POISSUE in db.PO_Acc_Issue on PO.Id equals POISSUE.PO_ID
                                      join T in db.PRINTs on POISSUE.Type equals T.id
                                      where RefPOAcc.Contains(PO.CompCode + "*" + PO.po_no) && PO.fpoclose != "Y" && POISSUE.Mattype == "F"
                                        && ((POISSUE.Process == "Grey" && ProcessType == "Grey") || (POISSUE.Process != "Grey" && ProcessType != "Grey"))
                                        && POISSUE.Balance_Qty > 0
                                        && FabList.Contains(POISSUE.Fabric.Value)

                                      select new { DataId = T.id, DataValue = T.Print1 }).Distinct().ToList();

                    _issue_Fab = _issue_Fab.Union(from p1 in _issue_fab
                                                  select new { DataId = p1.DataId, DataValue = p1.DataValue }).OrderBy(p1 => p1.DataValue).ToList();

                }

                if (Bind == 8)
                {

                    _issue_Fab = (from PO in db.po_fab
                                  join POISSUE in db.PO_Fab_Issue on PO.Id equals POISSUE.PO_ID
                                  join C in db.COLOURs on POISSUE.colour equals C.id
                                  where RefPOFab.Contains(PO.CompCode + "*" + PO.po_no) && PO.FPOCLOSE != "Y" && POISSUE.Mattype == "F"
                                   && ((POISSUE.Process == "Grey" && ProcessType == "Grey") || (POISSUE.Process != "Grey" && ProcessType != "Grey"))
                                   && POISSUE.Balance_Qty > 0
                                   && FabList.Contains(POISSUE.fabric.Value)
                                   && (PrintList.Contains(POISSUE.print.Value) || Printcheck == 0)
                                  select new { DataId = C.id, DataValue = C.NAME }).Distinct().ToList();

                    var _issue_fab = (from PO in db.po_acc
                                      join POISSUE in db.PO_Acc_Issue on PO.Id equals POISSUE.PO_ID
                                      join C in db.COLOURs on POISSUE.Colour equals C.id
                                      where RefPOAcc.Contains(PO.CompCode + "*" + PO.po_no) && PO.fpoclose != "Y" && POISSUE.Mattype == "F"
                                        && ((POISSUE.Process == "Grey" && ProcessType == "Grey") || (POISSUE.Process != "Grey" && ProcessType != "Grey"))
                                        && POISSUE.Balance_Qty > 0
                                        && FabList.Contains(POISSUE.Fabric.Value)
                                        && (PrintList.Contains(POISSUE.Print.Value) || Printcheck == 0)
                                      select new { DataId = C.id, DataValue = C.NAME }).Distinct().ToList();

                    _issue_Fab = _issue_Fab.Union(from p1 in _issue_fab
                                                  select new { DataId = p1.DataId, DataValue = p1.DataValue }).OrderBy(p1 => p1.DataValue).ToList();

                }

                if (Bind == 9)
                {
                    _issue_Fab = (from PO in db.po_fab
                                  join POISSUE in db.PO_Fab_Issue on PO.Id equals POISSUE.PO_ID
                                  join S in db.QUALITies on POISSUE.Quality equals S.Id
                                  where RefPOAcc.Contains(PO.CompCode + "*" + PO.po_no) && PO.FPOCLOSE != "Y" && POISSUE.Mattype == "F"
                                   && ((POISSUE.Process == "Grey" && ProcessType == "Grey") || (POISSUE.Process != "Grey" && ProcessType != "Grey"))
                                   && POISSUE.Balance_Qty > 0
                                   && FabList.Contains(PO.Fabric.Value)
                                   && (PrintList.Contains(POISSUE.print.Value) || Printcheck == 0)
                                  select new { DataId = S.Id, DataValue = S.QUALITY1 }).Distinct().ToList();

                    var _issue_fab = (from PO in db.po_fab
                                      join POISSUE in db.PO_Acc_Issue on PO.Id equals POISSUE.PO_ID
                                      join S in db.QUALITies on POISSUE.Quality equals S.Id
                                      where RefPOFab.Contains(PO.CompCode + "*" + PO.po_no) && PO.FPOCLOSE != "Y" && POISSUE.Mattype == "F"
                                        && ((POISSUE.Process == "Grey" && ProcessType == "Grey") || (POISSUE.Process != "Grey" && ProcessType != "Grey"))
                                        && POISSUE.Balance_Qty > 0
                                        && FabList.Contains(POISSUE.Fabric.Value)
                                            && (PrintList.Contains(POISSUE.Print.Value) || Printcheck == 0)
                                      select new { DataId = S.Id, DataValue = S.QUALITY1 }).Distinct().ToList();

                    _issue_Fab = _issue_Fab.Union(from p1 in _issue_fab
                                                  select new { DataId = p1.DataId, DataValue = p1.DataValue }).OrderBy(p1 => p1.DataValue).ToList();

                }

                if (Bind == 10)
                {
                    var _issue_acc_Process = (from PO in db.po_fab
                                              join POISSUE in db.PO_Fab_Issue on PO.Id equals POISSUE.PO_ID
                                              where RefPOFab.Contains(PO.CompCode + "*" + PO.po_no) && PO.FPOCLOSE != "Y" && POISSUE.Mattype == "F"
                                               && ((POISSUE.Process == "Grey" && ProcessType == "Grey") || (POISSUE.Process != "Grey" && ProcessType != "Grey"))
                                               && POISSUE.Balance_Qty > 0
                                               && FabList.Contains(POISSUE.fabric.Value)
                                               && (PrintList.Contains(POISSUE.print.Value) || Printcheck == 0)
                                               && (ColourList.Contains(POISSUE.colour.Value) || ColourCheck == 0)
                                               && (QualityList.Contains(POISSUE.Quality.Value) || QualityCheck == 0)

                                              select new { DataId = POISSUE.Process, DataValue = POISSUE.Process }).Distinct().ToList();

                    var _issue_fab_Process = (from PO in db.po_acc
                                              join POISSUE in db.PO_Acc_Issue on PO.Id equals POISSUE.PO_ID
                                              where RefPOAcc.Contains(PO.CompCode + "*" + PO.po_no) && PO.fpoclose != "Y" && POISSUE.Mattype == "F"
                                                && ((POISSUE.Process == "Grey" && ProcessType == "Grey") || (POISSUE.Process != "Grey" && ProcessType != "Grey"))
                                                && FabList.Contains(POISSUE.Fabric.Value)
                                                && (PrintList.Contains(POISSUE.Print.Value) || Printcheck == 0)
                                                && (ColourList.Contains(POISSUE.Colour.Value) || ColourCheck == 0)
                                                && (QualityList.Contains(POISSUE.Quality.Value) || QualityCheck == 0)

                                              select new { DataId = POISSUE.Process, DataValue = POISSUE.Process }).Distinct().ToList();

                    _issue_acc_Process = _issue_acc_Process.Union(from p1 in _issue_fab_Process
                                                                  select new { DataId = p1.DataId, DataValue = p1.DataValue }).OrderBy(p1 => p1.DataValue).ToList();

                    if (_issue_acc_Process == null)
                    {
                        return NotFound();
                    }
                    return Ok(_issue_acc_Process);

                }
                else
                {
                    if (_issue_Fab == null)
                    {
                        return NotFound();
                    }
                    return Ok(_issue_Fab);
                }

                if (_issue_Fab == null)
                {
                    return NotFound();
                }
                return Ok(_issue_Fab);

            }

            else
            {
                string StrCheck = "Fabric Supplier,General Supplier";

                if (IssueType != "DNWO" && IssueType != "RSFC")
                {

                    if (Bind == 1)
                    {


                        string[] Pty_MtArr = StrCheck.Split(',');
                        if (Status == 5)
                        {
                            _issue_Fab = (from P in db.PTY_MT
                                          join PMT in db.PTY_MT_Type on P.Id equals PMT.PTY_MTID
                                          join J in db.jobberProes on P.Id equals J.ptyName into ps
                                          from J in ps.DefaultIfEmpty()
                                          where (
                                               (Pty_MtArr.Contains(PMT.TYPE)) ||
                                                (PMT.TYPE == "Jobber" && (J.jobType == null || J.jobType == "" || J.jobType == "Dyer/Printers"))
                                                )

                                          && (P.mv_Block != "Y" || P.mv_Block == null)
                                          && P.TYPE != "NOT IN USE"
                                          select new { DataId = P.Id, DataValue = P.NAME }).Distinct().OrderBy(P => P.DataValue).ToList();


                        }
                        else if (Status == 4)
                        {
                            _issue_Fab = (from P in db.PTY_MT
                                          join PR in db.PREMISES on P.PREMISES equals PR.id
                                          where P.UnitInHouse == true
                                              && (P.mv_Block != "Y" || P.mv_Block == null)
                                              && P.TYPE != "NOT IN USE" && PR.companyid == Companyid && PR.CompCode != Compcode
                                          select new { DataId = P.Id, DataValue = P.NAME }).Distinct().OrderBy(P => P.DataValue).ToList();

                            var issue_FabStock = (from P in db.PTY_MT
                                                  where P.Id == 338 || P.Id == 9041
                                                  select new { DataId = P.Id, DataValue = P.NAME }).Distinct().OrderBy(P => P.DataValue).ToList();

                            _issue_Fab = _issue_Fab.Union(from p1 in issue_FabStock
                                                          select new { DataId = p1.DataId, DataValue = p1.DataValue }).OrderBy(p1 => p1.DataValue).ToList();

                        }

                        else
                        {
                            _issue_Fab = (from P in db.PTY_MT
                                          join PR in db.PREMISES on P.PREMISES equals PR.id
                                          where P.UnitInHouse == true && !P.NAME.Contains("cutting")
                                              && (P.Inc_Cost == null || P.Inc_Cost == "" || P.Inc_Cost != "Y")
                                              && (P.mv_Block != "Y" || P.mv_Block == null)
                                              && P.TYPE != "NOT IN USE" && PR.companyid == Companyid
                                          select new { DataId = P.Id, DataValue = P.NAME }).Distinct().OrderBy(P => P.DataValue).ToList();

                            var issue_FabStock = (from P in db.PTY_MT
                                                  where P.Id == 338 || P.Id == 9041 || P.Id == 12694 || P.Id == 15252
                                                  select new { DataId = P.Id, DataValue = P.NAME }).Distinct().OrderBy(P => P.DataValue).ToList();

                            _issue_Fab = _issue_Fab.Union(from p1 in issue_FabStock
                                                          select new { DataId = p1.DataId, DataValue = p1.DataValue }).OrderBy(p1 => p1.DataValue).ToList();

                        }
                    }

                    if (Bind == 6)
                    {
                        _issue_Fab = (from G in db.grn_fab
                                      join F in db.FABRICs on G.Fabric equals F.id
                                      where
                                      (cnt == 0 || Styles.Contains(G.Style.Value))
                                      && (cnt1 == 0 || Key_Numbers.Contains(G.Key_Number))

                                      select new { DataId = F.id, DataValue = F.FABRIC1 }).Distinct().OrderBy(IA => IA.DataValue).ToList();
                    }

                    if (Bind == 7)
                    {
                        _issue_Fab = (from G in db.grn_fab
                                      join P in db.PRINTs on G.Print equals P.id
                                      where
                                       (cnt == 0 || Styles.Contains(G.Style.Value))
                                        && (cnt1 == 0 || Key_Numbers.Contains(G.Key_Number))
                                            && FabList.Contains(G.Fabric.Value)
                                      select new { DataId = P.id, DataValue = P.Print1 }).Distinct().OrderBy(IA => IA.DataValue).ToList();
                    }

                    if (Bind == 8)
                    {
                        _issue_Fab = (from G in db.grn_fab
                                      join A in db.COLOURs on G.Colour equals A.id
                                      where Key_Numbers.Contains(G.Key_Number)
                                       && FabList.Contains(G.Fabric.Value)
                                       && (PrintList.Contains(G.Print.Value) || Printcheck == 0)
                                      select new { DataId = A.id, DataValue = A.NAME }).Distinct().OrderBy(IA => IA.DataValue).ToList();

                    }

                    if (Bind == 9)
                    {

                        _issue_Fab = (from G in db.grn_fab
                                      join Q in db.QUALITies on G.quality equals Q.Id
                                      where
                                         //(cnt == 0 || Styles.Contains(G.Style.Value))
                                         // && (cnt1 == 0 || Key_Numbers.Contains(G.Key_Number))
                                         // && 
                                         FabList.Contains(G.Fabric.Value)

                                      //    && (PrintList.Contains(G.Print.Value) || Printcheck == 0)
                                      //  && (ColourList.Contains(G.Colour.Value) || ColourCheck == 0)

                                      select new { DataId = Q.Id, DataValue = Q.QUALITY1 }).Distinct().OrderBy(IA => IA.DataValue).ToList();
                    }

                    if (Bind == 10)
                    {
                        var _issue_Process = (from G in db.grn_fab
                                              where
                                               (cnt == 0 || Styles.Contains(G.Style.Value))
                                                && (cnt1 == 0 || Key_Numbers.Contains(G.Key_Number))
                                                && FabList.Contains(G.Fabric.Value)
                                              // && (PrintList.Contains(G.Print.Value) || Printcheck == 0)
                                              //  && (ColourList.Contains(G.Colour.Value) || ColourCheck == 0)
                                              // && (QualityList.Contains(G.quality.Value) || QualityCheck == 0)
                                              select new
                                              {
                                                  DataId = (G.ProcessWF == null ? G.Process : G.ProcessWF),
                                                  DataValue = (G.ProcessWF == null ? G.Process : G.ProcessWF)
                                              }).Distinct().OrderBy(G => G.DataValue).ToList();

                        if (_issue_Process == null)
                        {
                            return NotFound();
                        }
                        return Ok(_issue_Process);

                    }
                    else
                    {
                        if (_issue_Fab == null)
                        {
                            return NotFound();
                        }
                        return Ok(_issue_Fab);
                    }
                }
                else // Debit  Note /Write Off
                {
                    string[] PONOsArr = RefNo.Split(',');
                    if (Bind == 1)
                    {


                        string[] Pty_MtArr = StrCheck.Split(',');


                        if (IssueType == "RSFC")
                        {
                            _issue_Fab = (from P in db.PTY_MT
                                          join PR in db.PREMISES on P.PREMISES equals PR.id
                                          where (P.IE_Party == "Y" || P.IE_Party == "P") //&& PR.CompCode != Compcode  

                                          select new { DataId = P.Id, DataValue = P.NAME }).Distinct().OrderBy(P => P.DataValue).ToList();
                        }
                        else if (IssueType == "DNWO")
                        {
                            _issue_Fab = (from P in db.PTY_MT
                                          join PMT in db.PTY_MT_Type on P.Id equals PMT.PTY_MTID
                                          join J in db.jobberProes on P.Id equals J.ptyName
                                          where (
                                               (Pty_MtArr.Contains(PMT.TYPE)) ||
                                                (PMT.TYPE == "Jobber" && (J.jobType == null || J.jobType == "" || J.jobType == "Dyer/Printers"))
                                                )

                                          && (P.mv_Block != "Y" || P.mv_Block == null)
                                          && P.TYPE != "NOT IN USE"
                                          select new { DataId = P.Id, DataValue = P.NAME }).Distinct().OrderBy(P => P.DataValue).ToList();


                        }
                    }

                    if (Bind == 6)
                    {

                        _issue_Fab = (from PO in db.po_fab
                                      join F in db.FABRICs on PO.Fabric equals F.id
                                      where 1 == 1 && PONOsArr.Contains(PO.po_no)

                                      select new { DataId = F.id, DataValue = F.FABRIC1 }).ToList();

                        var _issueFabric = (from PO in db.PO_Fab_Issue
                                            join F in db.FABRICs on PO.fabric equals F.id
                                            where 1 == 1 && PONOsArr.Contains(PO.po_no) && PO.Mattype == "F"
                                            select new { DataId = F.id, DataValue = F.FABRIC1 }).ToList();


                        _issue_Fab = _issue_Fab.Union(from p1 in _issueFabric
                                                      select new { DataId = p1.DataId, DataValue = p1.DataValue }).Distinct().OrderBy(p1 => p1.DataValue).ToList();


                    }
                    DateTime testDate = DateTime.Now.AddMonths(-24);
                    if (Bind == 7)
                    {
                        if (IssueType == "DNWO")
                        {
                            _issue_Fab = (from issue in db.IssueFs
                                          join P in db.PRINTs on issue.Print equals P.id
                                          where issue.ChallanDt >= testDate && P.Active == 1 && issue.Vendor == Party
                                          select new { DataId = P.id, DataValue = P.Print1 }).Distinct().OrderBy(p1 => p1.DataValue).ToList();


                        }
                        else
                        {
                            _issue_Fab = (from PO in db.po_fab
                                          join P in db.PRINTs on PO.Fabric equals P.id
                                          where 1 == 1 && PONOsArr.Contains(PO.po_no) //&& P.Active == 1

                                          select new { DataId = P.id, DataValue = P.Print1 }).ToList();

                            var _issuePrint = (from PO in db.PO_Fab_Issue
                                               join P in db.PRINTs on PO.print equals P.id
                                               where 1 == 1 && PONOsArr.Contains(PO.po_no) && PO.Mattype == "F"

                                               select new { DataId = P.id, DataValue = P.Print1 }).ToList();

                            _issue_Fab = _issue_Fab.Union(from p1 in _issuePrint
                                                          select new { DataId = p1.DataId, DataValue = p1.DataValue }).Distinct().OrderBy(p1 => p1.DataValue).ToList();

                        }
                    }

                    if (Bind == 8)
                    {
                        if (IssueType == "DNWO")
                        {
                            _issue_Fab = (from issue in db.IssueFs
                                          join C in db.COLOURs on issue.Colour equals C.id
                                          where issue.ChallanDt >= testDate && C.Active == 1 && issue.Vendor == Party
                                          select new { DataId = C.id, DataValue = C.NAME }).Distinct().OrderBy(p1 => p1.DataValue).ToList();
                        }
                        else
                        {
                            _issue_Fab = (from PO in db.po_fab
                                          join C in db.COLOURs on PO.Fabric equals C.id
                                          where 1 == 1 && PONOsArr.Contains(PO.po_no)
                                          select new { DataId = C.id, DataValue = C.NAME }).ToList();

                            var _issueColour = (from PO in db.PO_Fab_Issue
                                                join C in db.COLOURs on PO.colour equals C.id
                                                where 1 == 1 && PONOsArr.Contains(PO.po_no) && PO.Mattype == "F"
                                                select new { DataId = C.id, DataValue = C.NAME }).ToList();

                            _issue_Fab = _issue_Fab.Union(from p1 in _issueColour
                                                          select new { DataId = p1.DataId, DataValue = p1.DataValue }).Distinct().OrderBy(p1 => p1.DataValue).ToList();
                        }
                    }

                    if (Bind == 9)
                    {

                        _issue_Fab = (from Q in db.QUALITies
                                      where FabList.Contains(Q.FABRIC.Value)
                                      select new { DataId = Q.Id, DataValue = Q.QUALITY1 }).Distinct().OrderBy(IA => IA.DataValue).ToList();
                    }

                    if (Bind == 10)
                    {
                        if (IssueType == "DNWO")
                        {
                            _issue_Fab = (from proc in db.Processes
                                          where proc.Active == true
                                          select new { DataId = proc.Id, DataValue = proc.Process_Type }).Distinct().OrderBy(p1 => p1.DataValue).ToList();
                        }
                        else
                        {
                            _issue_Fab = (from PO in db.po_fab
                                          join PR in db.Processes on ((PO.ProcessWF == null || PO.ProcessWF == "") ? PO.Process : PO.ProcessWF) equals PR.Process_Type
                                          where 1 == 1 && PONOsArr.Contains(PO.po_no)
                                          select new { DataId = PR.Id, DataValue = PR.Process_Type }).ToList();

                            var _issueProcess = (from PO in db.PO_Fab_Issue
                                                 join PR in db.Processes on PO.Process equals PR.Process_Type
                                                 where 1 == 1 && PONOsArr.Contains(PO.po_no)
                                                 select new { DataId = PR.Id, DataValue = PR.Process_Type }).ToList();

                            _issue_Fab = _issue_Fab.Union(from p1 in _issueProcess
                                                          select new { DataId = p1.DataId, DataValue = p1.DataValue }).Distinct().OrderBy(p1 => p1.DataValue).ToList();
                        }
                        //select new
                        //{
                        //    DataId = PR.Id,
                        //    DataValue = PR.Process_Type
                        //}).Distinct().OrderBy(IA => IA.DataValue).ToList();

                    }


                    return Ok(_issue_Fab);
                }

            }

        }

    }
}