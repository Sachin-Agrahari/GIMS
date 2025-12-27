using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;
using Vgems_WebApi;
using Vgems_WebApi.Models;

namespace Vgems_WebApi.Controllers
{
    public class IssueController : ApiController
    {

        private vgems2005Entities db = new vgems2005Entities();

        [ResponseType(typeof(issue_acc))]
        public IHttpActionResult GetReferance(string Compcode, string Type, string PurStatus, int PurchaseType, string IssueTo, int Party
        , int Buyer, string Style, string Key_Number, string Bind, string AccIds, string Typeids, string Sizeids, string colourids
        , string Process, string Challan, int Companyid, string IssueType)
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


            var _issue_acc = (from IA in db.issue_acc
                              where (Challan != null || 1 == 2) && IA.ChallanNo == Challan
                              select new { DataId = IA.Po_no, DataValue = IA.Po_no }).Distinct().ToList();

            if (IssueTo.ToUpper() == "JOBBER")
            {
                if (Challan == null)
                {
                    //EO.ShippedStatus == 0 &&  Shipped also came discussed By Pawan sir and Dillip
                    //IA.compcode == Compcode Discussed By Pawan sir
                    if (IssueType != "Return")
                    {
                        _issue_acc = (from IA in db.issue_acc
                                      join EO in db.EXPORT_ORDER on IA.key_number equals EO.KEY_NUMBER
                                      join SA in db.Style_Accessory on IA.Style_fab_id equals SA.Id
                                      join CU in db.conv_unit on SA.punit equals CU.id
                                      where EO.Job_Buyer == "B" && IA.Qty_to_be_Issue != 0
                                       && IA.jobber_processor == IssueTo //&& IA.compcode == Compcode
                                       && IA.vendor == Party && IA.IMPORT == PurchaseType
                                       && IA.buyer == Buyer
                                       && (Styles.Contains(IA.style.Value) || cnt == 0)
                                       && (Key_Numbers.Contains(IA.key_number) || cnt1 == 0)
                                      select new { DataId = IA.Po_no, DataValue = IA.Po_no }).Distinct().OrderByDescending(IA => IA.DataValue).ToList();
                    }
                    else
                    {
                        var _issue_AccData = (from I in db.issue_acc
                                              join PT in db.PTY_MT on I.vendor equals PT.Id
                                              join PMS in db.PREMISES on PT.PREMISES equals PMS.id
                                              where PMS.CompCode == Compcode
                                              && I.IMPORT == PurchaseType
                                              && I.buyer == Buyer
                                              && (Styles.Contains(I.style.Value) || cnt == 0)
                                              && (Key_Numbers.Contains(I.key_number) || cnt1 == 0)
                                              select new { I.Po_no, I.compcode }).Distinct();

                        _issue_acc = (from PT in db.PTY_MT
                                      join PMS in db.PREMISES on PT.PREMISES equals PMS.id
                                      join IData in _issue_AccData on PMS.CompCode equals IData.compcode
                                      where PT.Id == Party

                                      select new { DataId = IData.Po_no, DataValue = IData.Po_no }).ToList();
                    }
                }
                else
                {
                    if (IssueType != "Return")
                    {
                        _issue_acc = (from IA in db.issue_acc
                                      join EO in db.EXPORT_ORDER on IA.key_number equals EO.KEY_NUMBER
                                      join SA in db.Style_Accessory on IA.Style_fab_id equals SA.Id
                                      join CU in db.conv_unit on SA.punit equals CU.id
                                      join I in db.issueAs on IA.Po_no equals I.Po_no // into ps from I in ps.DefaultIfEmpty()
                                      where I.ChallanNo == Challan
                                      select new { DataId = IA.Po_no, DataValue = IA.Po_no }).Distinct().OrderByDescending(IA => IA.DataValue).ToList();
                    }
                    else
                    {
                        _issue_acc = (from I in db.issue_acc
                                      join PT in db.PTY_MT on I.vendor equals PT.Id
                                      join PMS in db.PREMISES on PT.PREMISES equals PMS.id
                                      join ISF in db.IssueFs on I.Po_no equals ISF.Po_No // into ps from I in ps.DefaultIfEmpty()
                                      where ISF.Challanno == Challan
                                      select new { DataId = ISF.Po_No, DataValue = ISF.Po_No }).Distinct().ToList();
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

                            _issue_acc = (from PO in db.po_acc
                                          where   (PO.fpoclose != "Y" || (PO.fpoclose == "Y" && PO.Po_date >= Strdt)) 
                                             && PO.vendor == Party && PO.Company == Companyid
                                             && ((PO.process == "Grey" && Type == "Grey") || (PO.process != "Grey" && Type != "Grey"))

                                          select new { DataId = (PO.CompCode + "*" + PO.po_no + "*POACC"), DataValue = PO.po_no }).Distinct().ToList();
                        }
                        else
                        {
                            _issue_acc = (from PO in db.po_acc
                                          where PO.fpoclose != "Y" && PO.vendor == Party && PO.Company == Companyid
                                             && ((PO.process == "Grey" && Type == "Grey") || (PO.process != "Grey" && Type != "Grey"))

                                          select new { DataId = (PO.CompCode + "*" + PO.po_no + "*POACC"), DataValue = PO.po_no }).Distinct().ToList();
                        }
                    }
                    else
                    {
                        _issue_acc = (from PO in db.po_acc
                                      join POISSUE in db.PO_Acc_Issue on PO.Id equals POISSUE.PO_ID
                                      where PO.fpoclose != "Y" && PO.vendor == Party && POISSUE.Mattype == "A" && PO.Company == Companyid
                                        && ((PO.process == "Grey" && Type == "Grey") || (PO.process != "Grey" && Type != "Grey"))
                                        && (Buyer == 0 || PO.Buyer == Buyer)
                                        && (Styles.Contains(PO.Style.Value) || cnt == 0)
                                        && (Key_Numbers.Contains(PO.Key_Number) || cnt1 == 0)

                                        && POISSUE.Balance_Qty > 0
                                      select new { DataId = (PO.CompCode + "*" + PO.po_no + "*POACC"), DataValue = PO.po_no }).Distinct().ToList();

                        var _issue_fab = (from PO in db.po_fab
                                          join POISSUE in db.PO_Fab_Issue on PO.Id equals POISSUE.PO_ID
                                          where PO.FPOCLOSE != "Y" && PO.vendor == Party && POISSUE.Mattype == "A" && PO.Company == Companyid
                                            && ((PO.Process == "Grey" && Type == "Grey") || (PO.Process != "Grey" && Type != "Grey"))
                                            && (Buyer == 0 || PO.Buyer == Buyer)
                                            && (Styles.Contains(PO.Style.Value) || cnt == 0)
                                            && (Key_Numbers.Contains(PO.Key_Number) || cnt1 == 0)

                                            && POISSUE.Balance_Qty > 0
                                          select new { DataId = (PO.CompCode + "*" + PO.po_no + "*POFAB"), DataValue = PO.po_no }).Distinct().ToList();

                        _issue_acc = _issue_acc.Union(from p1 in _issue_fab
                                                      select new { DataId = p1.DataId, DataValue = p1.DataValue }).OrderByDescending(p1 => p1.DataValue).ToList();
                    }
                }
                else
                {
                    _issue_acc = (from PO in db.po_acc
                                  join POISSUE in db.PO_Acc_Issue on PO.Id equals POISSUE.PO_ID
                                  join I in db.issueAs on POISSUE.po_no equals I.Po_no
                                  where I.ChallanNo == Challan && PO.Company == Companyid
                                    && PO.fpoclose != "Y" && PO.vendor == Party && POISSUE.Mattype == "A"
                                    && ((PO.process == "Grey" && Type == "Grey") || (PO.process != "Grey" && Type != "Grey"))
                                    && (Buyer == 0 || PO.Buyer == Buyer)
                                    && (Styles.Contains(PO.Style.Value) || cnt == 0)
                                    && (Key_Numbers.Contains(PO.Key_Number) || cnt1 == 0)


                                  select new { DataId = (PO.CompCode + "*" + PO.po_no + "*POACC"), DataValue = PO.po_no }).Distinct().ToList();

                    var _issue_fab = (from PO in db.po_fab
                                      join POISSUE in db.PO_Fab_Issue on PO.Id equals POISSUE.PO_ID
                                      join I in db.issueAs on POISSUE.po_no equals I.Po_no
                                      where I.ChallanNo == Challan && PO.Company == Companyid
                                        && PO.FPOCLOSE != "Y" && PO.vendor == Party && POISSUE.Mattype == "A"
                                        && ((PO.Process == "Grey" && Type == "Grey") || (PO.Process != "Grey" && Type != "Grey"))
                                        && (Buyer == 0 || PO.Buyer == Buyer)
                                        && (Styles.Contains(PO.Style.Value) || cnt == 0)
                                        && (Key_Numbers.Contains(PO.Key_Number) || cnt1 == 0)

                                      select new { DataId = (PO.CompCode + "*" + PO.po_no + "*POFAB"), DataValue = PO.po_no }).Distinct().ToList();

                    _issue_acc = _issue_acc.Union(from p1 in _issue_fab
                                                  select new { DataId = p1.DataId, DataValue = p1.DataValue }).OrderByDescending(p1 => p1.DataValue).ToList();
                }
            }

            if (_issue_acc == null)
            {
                return NotFound();
            }
            return Ok(_issue_acc);
        }


        [ResponseType(typeof(issue_acc))]
        public IHttpActionResult GetMaterial(string RefNo, string ProcessType, string IssueTo, int Bind, string AccIds, string Typeids, string Sizeids, string colourids, string Process, int Status, string Compcode, int Companyid, string StyleIds)
        {




            int Typecheck = 0, SizeCheck = 0, ColourCheck = 0;

            string[] RefNosplit = RefNo.Split(',');
            List<string> RefNos = new List<string>();
            for (int i = 0; i < RefNosplit.Length; i++)
            {
                if (RefNosplit[i] != "")
                {
                    RefNos.Add(RefNosplit[i]);
                }
            }


            string[] Accsplit = AccIds.Split(',');
            List<int> AccList = new List<int>();
            for (int i = 0; i < Accsplit.Length; i++)
            {
                if (Accsplit[i] != "" && Accsplit[i] != "0")
                {
                    AccList.Add(int.Parse(Accsplit[i]));
                }
            }

            string[] Typesplit = Typeids.Split(',');
            List<int> TypeList = new List<int>();
            for (int i = 0; i < Typesplit.Length; i++)
            {
                if (Typesplit[i] != "" && Typesplit[i] != "0")
                {
                    TypeList.Add(int.Parse(Typesplit[i]));
                    Typecheck = 1;
                }
            }

            string[] Sizesplit = Sizeids.Split(',');
            List<int> SizeList = new List<int>();
            for (int i = 0; i < Sizesplit.Length; i++)
            {
                if (Sizesplit[i] != "" && Sizesplit[i] != "0")
                {
                    SizeList.Add(int.Parse(Sizesplit[i]));
                    SizeCheck = 1;
                }
            }

            string[] Coloursplit = colourids.Split(',');
            List<int> ColourList = new List<int>();
            for (int i = 0; i < Coloursplit.Length; i++)
            {
                if (Coloursplit[i] != "")
                {
                    ColourList.Add(int.Parse(Coloursplit[i]));
                    ColourCheck = 1;
                }
            }


            var _issue_acc = (from p1 in db.issue_acc
                              where 1 == 2
                              select new { DataId = p1.ID, DataValue = p1.Po_no }).Distinct().ToList();
            if (IssueTo.ToUpper() == "JOBBER")
            {
                if (Bind == 1)
                {
                    if (Status != 4)
                    {
                        _issue_acc = (from IA in db.issue_acc
                                      join PM in db.PTY_MT on IA.vendor equals PM.Id
                                      where IA.jobber_processor == IssueTo
                                      select new { DataId = PM.Id, DataValue = PM.NAME }).Distinct().OrderBy(IA => IA.DataValue).ToList();
                    }
                    else
                    {

                        _issue_acc = (from P in db.PTY_MT
                                      join PR in db.PREMISES on P.PREMISES equals PR.id
                                      where P.IE_Party == "Y" && P.TYPE != "NOT IN USE"
                                       && PR.CompCode != Compcode
                                      select new { DataId = P.Id, DataValue = P.NAME }).Distinct().OrderBy(IA => IA.DataValue).ToList();

                    }
                }

                if (Bind == 6)
                {
                    _issue_acc = (from IA in db.issue_acc
                                  join A in db.ACCESSORies on IA.Accessory equals A.ID
                                  where RefNos.Contains(IA.Po_no)
                                  select new { DataId = A.ID, DataValue = A.ACCESSORY1 }).Distinct().OrderBy(IA => IA.DataValue).ToList();
                }

                if (Bind == 7)
                {
                    // && IA.Accessory == AccIds

                    _issue_acc = (from IA in db.issue_acc
                                  join A in db.TYPEs on IA.Type equals A.id
                                  where RefNos.Contains(IA.Po_no) && AccList.Contains(IA.Accessory.Value)
                                  select new { DataId = A.id, DataValue = A.TYPE1 }).Distinct().OrderBy(IA => IA.DataValue).ToList();
                }

                if (Bind == 8)
                {
                    _issue_acc = (from IA in db.issue_acc
                                  join A in db.SIZE1 on IA.Size equals A.id
                                  where RefNos.Contains(IA.Po_no) && AccList.Contains(IA.Accessory.Value)
                                  && (TypeList.Contains(IA.Type.Value) || Typecheck == 1)
                                  select new { DataId = A.id, DataValue = A.SIZEs }).Distinct().OrderBy(IA => IA.DataValue).ToList();
                }

                if (Bind == 9)
                {
                    _issue_acc = (from IA in db.issue_acc
                                  join A in db.COLOURs on IA.Colour equals A.id
                                  where RefNos.Contains(IA.Po_no) && AccList.Contains(IA.Accessory.Value)
                                  && (TypeList.Contains(IA.Type.Value) || Typecheck == 1)
                                 && (SizeList.Contains(IA.Size.Value) || SizeCheck == 1)

                                  select new { DataId = A.id, DataValue = A.NAME }).Distinct().OrderBy(IA => IA.DataValue).ToList();
                }

                if (Bind == 10)
                {
                    var _issue_Process = (from IA in db.issue_acc
                                          where RefNos.Contains(IA.Po_no) && AccList.Contains(IA.Accessory.Value)
                                          && (TypeList.Contains(IA.Type.Value) || Typecheck == 1)
                                          && (SizeList.Contains(IA.Size.Value) || SizeCheck == 1)
                                          && (ColourList.Contains(IA.Colour.Value) || ColourCheck == 1)

                                          select new { DataId = IA.Process, DataValue = IA.Process }).Distinct().OrderBy(IA => IA.DataValue).ToList();

                    if (_issue_Process == null)
                    {
                        return NotFound();
                    }
                    return Ok(_issue_Process);

                }
                else
                {
                    if (_issue_acc == null)
                    {
                        return NotFound();
                    }
                    return Ok(_issue_acc);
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


                        _issue_acc = (from PO in db.po_acc
                                      join PM in db.PTY_MT on PO.vendor equals PM.Id
                                      where PO.fpoclose != "Y"
                                      && ((PO.process == "Grey" && ProcessType == "Grey") || (PO.process != "Grey" && ProcessType != "Grey"))
                                      select new { DataId = PM.Id, DataValue = PM.NAME }).Distinct().ToList();

                    }
                    else
                    {
                        _issue_acc = (from PO in db.po_acc
                                      join PM in db.PTY_MT on PO.vendor equals PM.Id
                                      join POISSUE in db.PO_Acc_Issue on PO.Id equals POISSUE.PO_ID
                                      where PO.fpoclose != "Y" && POISSUE.Mattype == "A"
                                        && ((POISSUE.Process == "Grey" && ProcessType == "Grey") || (POISSUE.Process != "Grey" && ProcessType != "Grey"))
                                      //   && POISSUE.Balance_Qty > 0
                                      select new { DataId = PM.Id, DataValue = PM.NAME }).Distinct().ToList();

                        var _issue_fab = (from PO in db.po_fab
                                          join PM in db.PTY_MT on PO.vendor equals PM.Id
                                          join POISSUE in db.PO_Fab_Issue on PO.Id equals POISSUE.PO_ID
                                          where PO.FPOCLOSE != "Y" && POISSUE.Mattype == "A"
                                            && ((POISSUE.Process == "Grey" && ProcessType == "Grey") || (POISSUE.Process != "Grey" && ProcessType != "Grey"))
                                          // && POISSUE.Balance_Qty > 0
                                          select new { DataId = PM.Id, DataValue = PM.NAME }).Distinct().ToList();

                        _issue_acc = _issue_acc.Union(from p1 in _issue_fab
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
                    _issue_acc = (from PO in db.po_acc
                                  join POISSUE in db.PO_Acc_Issue on PO.Id equals POISSUE.PO_ID
                                  join A in db.ACCESSORies on POISSUE.Accessory equals A.ID
                                  where RefPOAcc.Contains(PO.CompCode + "*" + PO.po_no) && PO.fpoclose != "Y" && POISSUE.Mattype == "A"
                                   && ((POISSUE.Process == "Grey" && ProcessType == "Grey") || (POISSUE.Process != "Grey" && ProcessType != "Grey"))
                                   && POISSUE.Balance_Qty > 0
                                  select new { DataId = A.ID, DataValue = A.ACCESSORY1 }).Distinct().ToList();

                    var _issue_fab = (from PO in db.po_fab
                                      join POISSUE in db.PO_Fab_Issue on PO.Id equals POISSUE.PO_ID
                                      join A in db.ACCESSORies on POISSUE.Accessory equals A.ID
                                      //join R in CollectRefNo on new { PO.po_no, PO.CompCode } equals new { R.po_no, R.CompCode }
                                      where RefPOFab.Contains(PO.CompCode + "*" + PO.po_no) && PO.FPOCLOSE != "Y" && POISSUE.Mattype == "A" //&& R.STATUS == "POFAB"
                                        && ((POISSUE.Process == "Grey" && ProcessType == "Grey") || (POISSUE.Process != "Grey" && ProcessType != "Grey"))
                                        && POISSUE.Balance_Qty > 0
                                      select new { DataId = A.ID, DataValue = A.ACCESSORY1 }).Distinct().ToList();

                    _issue_acc = _issue_acc.Union(from p1 in _issue_fab
                                                  select new { DataId = p1.DataId, DataValue = p1.DataValue }).OrderBy(p1 => p1.DataValue).ToList();

                }

                if (Bind == 7)
                {
                    _issue_acc = (from PO in db.po_acc
                                  join POISSUE in db.PO_Acc_Issue on PO.Id equals POISSUE.PO_ID
                                  join T in db.TYPEs on POISSUE.Type equals T.id
                                  where RefPOAcc.Contains(PO.CompCode + "*" + PO.po_no) && PO.fpoclose != "Y" && POISSUE.Mattype == "A"
                                   && ((POISSUE.Process == "Grey" && ProcessType == "Grey") || (POISSUE.Process != "Grey" && ProcessType != "Grey"))
                                   && POISSUE.Balance_Qty > 0
                                   && AccList.Contains(POISSUE.Accessory.Value)
                                  select new { DataId = T.id, DataValue = T.TYPE1 }).Distinct().ToList();

                    var _issue_fab = (from PO in db.po_fab
                                      join POISSUE in db.PO_Fab_Issue on PO.Id equals POISSUE.PO_ID
                                      join T in db.TYPEs on POISSUE.Type equals T.id
                                      where RefPOFab.Contains(PO.CompCode + "*" + PO.po_no) && PO.FPOCLOSE != "Y" && POISSUE.Mattype == "A"
                                        && ((POISSUE.Process == "Grey" && ProcessType == "Grey") || (POISSUE.Process != "Grey" && ProcessType != "Grey"))
                                        && POISSUE.Balance_Qty > 0
                                       && AccList.Contains(POISSUE.Accessory.Value)
                                      select new { DataId = T.id, DataValue = T.TYPE1 }).Distinct().ToList();

                    _issue_acc = _issue_acc.Union(from p1 in _issue_fab
                                                  select new { DataId = p1.DataId, DataValue = p1.DataValue }).OrderBy(p1 => p1.DataValue).ToList();

                }

                if (Bind == 8)
                {
                    _issue_acc = (from PO in db.po_acc
                                  join POISSUE in db.PO_Acc_Issue on PO.Id equals POISSUE.PO_ID
                                  join S in db.SIZE1 on POISSUE.Size equals S.id
                                  where RefPOAcc.Contains(PO.CompCode + "*" + PO.po_no) && PO.fpoclose != "Y" && POISSUE.Mattype == "A"
                                   && ((POISSUE.Process == "Grey" && ProcessType == "Grey") || (POISSUE.Process != "Grey" && ProcessType != "Grey"))
                                   && POISSUE.Balance_Qty > 0
                                   && AccList.Contains(POISSUE.Accessory.Value)
                                   && (TypeList.Contains(POISSUE.Type.Value) || Typecheck == 1)

                                  select new { DataId = S.id, DataValue = S.SIZEs }).Distinct().ToList();

                    var _issue_fab = (from PO in db.po_fab
                                      join POISSUE in db.PO_Fab_Issue on PO.Id equals POISSUE.PO_ID
                                      join S in db.SIZE1 on POISSUE.Size equals S.id
                                      where RefPOFab.Contains(PO.CompCode + "*" + PO.po_no) && PO.FPOCLOSE != "Y" && POISSUE.Mattype == "A" //&& R.STATUS == "POFAB"
                                        && ((POISSUE.Process == "Grey" && ProcessType == "Grey") || (POISSUE.Process != "Grey" && ProcessType != "Grey"))
                                        && POISSUE.Balance_Qty > 0
                                        && AccList.Contains(POISSUE.Accessory.Value)
                                       && (TypeList.Contains(POISSUE.Type.Value) || Typecheck == 1)
                                      select new { DataId = S.id, DataValue = S.SIZEs }).Distinct().ToList();

                    _issue_acc = _issue_acc.Union(from p1 in _issue_fab
                                                  select new { DataId = p1.DataId, DataValue = p1.DataValue }).OrderBy(p1 => p1.DataValue).ToList();

                }

                if (Bind == 9)
                {
                    _issue_acc = (from PO in db.po_acc
                                  join POISSUE in db.PO_Acc_Issue on PO.Id equals POISSUE.PO_ID
                                  join C in db.COLOURs on POISSUE.Colour equals C.id
                                  where RefPOAcc.Contains(PO.CompCode + "*" + PO.po_no) && PO.fpoclose != "Y" && POISSUE.Mattype == "A"
                                   && ((POISSUE.Process == "Grey" && ProcessType == "Grey") || (POISSUE.Process != "Grey" && ProcessType != "Grey"))
                                   && POISSUE.Balance_Qty > 0
                                   && AccList.Contains(POISSUE.Accessory.Value)
                                   && (TypeList.Contains(POISSUE.Type.Value) || Typecheck == 1)
                                   && (SizeList.Contains(POISSUE.Size.Value) || SizeCheck == 1)
                                  select new { DataId = C.id, DataValue = C.NAME }).Distinct().ToList();

                    var _issue_fab = (from PO in db.po_fab
                                      join POISSUE in db.PO_Fab_Issue on PO.Id equals POISSUE.PO_ID
                                      join C in db.COLOURs on POISSUE.colour equals C.id
                                      // join R in CollectRefNo on new { PO.po_no, PO.CompCode } equals new { R.po_no, R.CompCode }
                                      where RefPOFab.Contains(PO.CompCode + "*" + PO.po_no) && PO.FPOCLOSE != "Y" && POISSUE.Mattype == "A" //&& R.STATUS == "POFAB"
                                        && ((POISSUE.Process == "Grey" && ProcessType == "Grey") || (POISSUE.Process != "Grey" && ProcessType != "Grey"))
                                        && POISSUE.Balance_Qty > 0
                                        && AccList.Contains(POISSUE.Accessory.Value)
                                        && (TypeList.Contains(POISSUE.Type.Value) || Typecheck == 1)
                                        && (SizeList.Contains(POISSUE.Size.Value) || SizeCheck == 1)
                                      select new { DataId = C.id, DataValue = C.NAME }).Distinct().ToList();

                    _issue_acc = _issue_acc.Union(from p1 in _issue_fab
                                                  select new { DataId = p1.DataId, DataValue = p1.DataValue }).OrderBy(p1 => p1.DataValue).ToList();
                }

                if (Bind == 10)
                {
                    var _issue_acc_Process = (from PO in db.po_acc
                                              join POISSUE in db.PO_Acc_Issue on PO.Id equals POISSUE.PO_ID
                                              where RefPOAcc.Contains(PO.CompCode + "*" + PO.po_no) && PO.fpoclose != "Y" && POISSUE.Mattype == "A"
                                               && ((POISSUE.Process == "Grey" && ProcessType == "Grey") || (POISSUE.Process != "Grey" && ProcessType != "Grey"))
                                               && POISSUE.Balance_Qty > 0
                                               && AccList.Contains(POISSUE.Accessory.Value)
                                               && (TypeList.Contains(POISSUE.Type.Value) || Typecheck == 1)
                                               && (SizeList.Contains(POISSUE.Size.Value) || SizeCheck == 1)
                                                && (ColourList.Contains(POISSUE.Colour.Value) || ColourCheck == 1)
                                              select new { DataId = POISSUE.Process, DataValue = POISSUE.Process }).Distinct().ToList();

                    var _issue_fab_Process = (from PO in db.po_fab
                                              join POISSUE in db.PO_Fab_Issue on PO.Id equals POISSUE.PO_ID
                                              //join R in CollectRefNo on new { PO.po_no, PO.CompCode } equals new { R.po_no, R.CompCode }
                                              where RefPOFab.Contains(PO.CompCode + "*" + PO.po_no) && PO.FPOCLOSE != "Y" && POISSUE.Mattype == "F" //&& R.STATUS == "POFAB"
                                                && ((POISSUE.Process == "Grey" && ProcessType == "Grey") || (POISSUE.Process != "Grey" && ProcessType != "Grey"))
                                                && POISSUE.Balance_Qty > 0
                                                && AccList.Contains(POISSUE.Accessory.Value)
                                                && (TypeList.Contains(POISSUE.Type.Value) || Typecheck == 1)
                                                && (SizeList.Contains(POISSUE.Size.Value) || SizeCheck == 1)
                                                && (ColourList.Contains(POISSUE.colour.Value) || ColourCheck == 1)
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
                    if (_issue_acc == null)
                    {
                        return NotFound();
                    }
                    return Ok(_issue_acc);
                }

                if (_issue_acc == null)
                {
                    return NotFound();
                }
                return Ok(_issue_acc);

            }
            else
            {
                string[] Key_Numbersplit = RefNo.Split(',');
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

                string[] StyleIdssplit = StyleIds.Split(',');
                List<int> StyleIdsList = new List<int>();
                int cntStyle = 0;
                for (int i = 0; i < StyleIdssplit.Length; i++)
                {
                    if (StyleIdssplit[i].Trim() != "" && StyleIdssplit[i].Trim() != "0")
                    {
                        StyleIdsList.Add(int.Parse(StyleIdssplit[i]));
                        cntStyle++;
                    }
                }
                if (Bind == 1)
                {
                    string StrCheck = "Accessory Supplier,General Supplier";

                    string[] Pty_MtArr = StrCheck.Split(',');

                    if (Status == 5)
                    {
                        _issue_acc = (from P in db.PTY_MT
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
                        _issue_acc = (from P in db.PTY_MT
                                      join PR in db.PREMISES on P.PREMISES equals PR.id
                                      where (P.UnitInHouse == true
                                          && (P.mv_Block != "Y" || P.mv_Block == null)
                                          && P.TYPE != "NOT IN USE" && PR.companyid == Companyid
                                          && PR.CompCode != Compcode
                                          )

                                      select new { DataId = P.Id, DataValue = P.NAME }).Distinct().OrderBy(P => P.DataValue).ToList();


                        var issue_accStock = (from P in db.PTY_MT
                                              where P.Id == 338 || P.Id == 2516
                                              select new { DataId = P.Id, DataValue = P.NAME }).Distinct().OrderBy(P => P.DataValue).ToList();

                        _issue_acc = _issue_acc.Union(from p1 in issue_accStock
                                                      select new { DataId = p1.DataId, DataValue = p1.DataValue }).OrderBy(p1 => p1.DataValue).ToList();
                    }
                    else
                    {
                        _issue_acc = (from P in db.PTY_MT
                                      join PR in db.PREMISES on P.PREMISES equals PR.id
                                      where (P.UnitInHouse == true
                                          && (P.mv_Block != "Y" || P.mv_Block == null)
                                          && P.TYPE != "NOT IN USE" && PR.companyid == Companyid
                                          )

                                      select new { DataId = P.Id, DataValue = P.NAME }).Distinct().OrderBy(P => P.DataValue).ToList();


                        var issue_accStock = (from P in db.PTY_MT
                                              where P.Id == 338 || P.Id == 2516
                                              select new { DataId = P.Id, DataValue = P.NAME }).Distinct().OrderBy(P => P.DataValue).ToList();

                        _issue_acc = _issue_acc.Union(from p1 in issue_accStock
                                                      select new { DataId = p1.DataId, DataValue = p1.DataValue }).OrderBy(p1 => p1.DataValue).ToList();

                    }
                }

                if (Bind == 6)
                {
                    _issue_acc = (from G in db.grn_acc
                                  join A in db.ACCESSORies on G.Accessory equals A.ID
                                  where (cnt1 == 0 || Key_Numbers.Contains(G.Key_Number))
                                  && (cntStyle == 0 || StyleIdsList.Contains(G.Style.Value))
                                  select new { DataId = A.ID, DataValue = A.ACCESSORY1 }).Distinct().OrderBy(IA => IA.DataValue).ToList();
                }

                if (Bind == 7)
                {
                    _issue_acc = (from G in db.grn_acc
                                  join A in db.TYPEs on G.Type equals A.id
                                  where (cnt1 == 0 || Key_Numbers.Contains(G.Key_Number))
                                   && (cntStyle == 0 || StyleIdsList.Contains(G.Style.Value))
                                  && AccList.Contains(G.Accessory.Value)
                                  select new { DataId = A.id, DataValue = A.TYPE1 }).Distinct().OrderBy(IA => IA.DataValue).ToList();
                }

                if (Bind == 8)
                {
                    _issue_acc = (from G in db.grn_acc
                                  join A in db.SIZE1 on G.Size equals A.id
                                  where (cnt1 == 0 || Key_Numbers.Contains(G.Key_Number))
                                  && (cntStyle == 0 || StyleIdsList.Contains(G.Style.Value))
                                  && AccList.Contains(G.Accessory.Value)
                                  && (TypeList.Contains(G.Type.Value) || Typecheck == 1)
                                  select new { DataId = A.id, DataValue = A.SIZEs }).Distinct().OrderBy(IA => IA.DataValue).ToList();
                }

                if (Bind == 9)
                {
                    _issue_acc = (from G in db.grn_acc
                                  join A in db.COLOURs on G.Colour equals A.id
                                  where (cnt1 == 0 || Key_Numbers.Contains(G.Key_Number))
                                  && (cntStyle == 0 || StyleIdsList.Contains(G.Style.Value))
                                   && AccList.Contains(G.Accessory.Value)
                                   && (TypeList.Contains(G.Type.Value) || Typecheck == 1)
                                   && (SizeList.Contains(G.Size.Value) || SizeCheck == 1)
                                  select new { DataId = A.id, DataValue = A.NAME }).Distinct().OrderBy(IA => IA.DataValue).ToList();
                }

                if (Bind == 10)
                {
                    var _issue_Process = (from G in db.grn_acc
                                          where (cnt1 == 0 || Key_Numbers.Contains(G.Key_Number))
                                          && (cntStyle == 0 || StyleIdsList.Contains(G.Style.Value))
                                          && AccList.Contains(G.Accessory.Value)
                                          && (TypeList.Contains(G.Type.Value) || Typecheck == 1)
                                          && (SizeList.Contains(G.Size.Value) || SizeCheck == 1)
                                          && (ColourList.Contains(G.Colour.Value) || ColourCheck == 1)
                                          select new { DataId = G.Process, DataValue = G.Process }).Distinct().OrderBy(G => G.DataValue).ToList();

                    if (_issue_Process == null)
                    {
                        return NotFound();
                    }
                    return Ok(_issue_Process);

                }
                else
                {
                    if (_issue_acc == null)
                    {
                        return NotFound();
                    }
                    return Ok(_issue_acc);
                }

            }


        }

    }
}
