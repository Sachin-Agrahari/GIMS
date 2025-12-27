using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Data;
using EntityClass;
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
using System.Web;
using System.Data.SqlClient;
using System.Data.SqlTypes;

namespace DataAccess
{
    public static class PURCHASE
    {

        public static List<PurchaseEntity> BindDataForPoClosePurchaseDept(DateTime FindByDate, string compcode)
        {
            List<PurchaseEntity> Lst = new List<PurchaseEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.AccessDBForPurchaseDept_NEW(FindByDate, compcode)
                             select new PurchaseEntity
                             {
                                 buyer = (p.Buyer).Replace("MACY`S MERCHANDISING GROUP", "MACY`S MERC..."),
                                 EDP_NUMBER = p.EDP_NUMBER,
                                 styleNo = p.STYLENO,
                                 Item1 = p.Item1,
                                 vendor = p.Vendor,
                                 po_no = p.po_no,
                                 Ordered_qty = Convert.ToDouble(p.ordered_qty),
                                 balance_qty = Convert.ToDouble(p.Balance_Qty),
                                 deldate = Convert.ToDateTime(p.delDate),
                                 RIH_NEW = Convert.ToDateTime(p.RIH_NEW),
                                 DaysDelayed = Convert.ToInt16(p.DaysDelayed),
                                 Import = Convert.ToInt16(p.Import)

                             };
                Lst = result.ToList();
                return Lst;
            }
        }
        public static List<PurchaseEntity> BindDataForPoCloseApprovalAdmin(DateTime FindByDate, string compcode)
        {
            List<PurchaseEntity> Lst = new List<PurchaseEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.usp_BindPOClose_Approval_NEW(FindByDate, compcode)
                             select new PurchaseEntity
                             {
                                 buyer = (p.Buyer).Replace("MACY`S MERCHANDISING GROUP", "MACY`S MERC..."),
                                 EDP_NUMBER = p.EDP_NUMBER,
                                 styleNo = p.STYLENO,
                                 Item1 = p.Item1,
                                 vendor = p.Vendor,
                                 po_no = p.po_no,
                                 Ordered_qty = Convert.ToDouble(p.ordered_qty),
                                 balance_qty = Convert.ToDouble(p.Balance_Qty),
                                 deldate = Convert.ToDateTime(p.delDate),
                                 RIH_NEW = Convert.ToDateTime(p.RIH_NEW),
                                 DaysDelayed = Convert.ToInt16(p.DaysDelayed),
                                 Import = Convert.ToInt16(p.Import)

                             };
                Lst = result.ToList();
                return Lst;
            }
        }
        public static List<PurchaseEntity> BindDataForPoClosePurchaseDept_User(DateTime FindByDate, string compcode, int Usrloginid)
        {
            List<PurchaseEntity> Lst = new List<PurchaseEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.AccessDBForPurchaseDept_User_NEW(FindByDate, compcode, Usrloginid)
                             select new PurchaseEntity
                             {
                                 buyer = (p.Buyer).Replace("MACY`S MERCHANDISING GROUP", "MACY`S MERC..."),
                                 EDP_NUMBER = p.EDP_NUMBER,
                                 styleNo = p.STYLENO,
                                 Item1 = p.Item1,
                                 vendor = p.Vendor,
                                 po_no = p.po_no,
                                 Ordered_qty = Convert.ToDouble(p.ordered_qty),
                                 balance_qty = Convert.ToDouble(p.Balance_Qty),
                                 deldate = Convert.ToDateTime(p.delDate),
                                 RIH_NEW = Convert.ToDateTime(p.RIH_NEW),
                                 DaysDelayed = Convert.ToInt16(p.DaysDelayed),
                                 Import = Convert.ToInt16(p.Import)

                             };
                Lst = result.ToList();
                return Lst;
            }
        }
        public static List<PurchaseEntity> BindDataForPoCloseApproval_User(DateTime FindByDate, string compcode, int Usrloginid, string LoginName)
        {
            List<PurchaseEntity> Lst = new List<PurchaseEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.usp_BindPOClose_Approval_User_NEW(FindByDate, compcode, Usrloginid, LoginName)
                             select new PurchaseEntity
                             {
                                 buyer = (p.Buyer).Replace("MACY`S MERCHANDISING GROUP", "MACY`S MERC..."),
                                 EDP_NUMBER = p.EDP_NUMBER,
                                 styleNo = p.STYLENO,
                                 Item1 = p.item,
                                 vendor = p.Vendor,
                                 po_no = p.po_no,
                                 Ordered_qty = Convert.ToDouble(p.ordered_qty),
                                 balance_qty = Convert.ToDouble(p.Balance_Qty),
                                 deldate = Convert.ToDateTime(p.delDate),
                                 //RIH_NEW = Convert.ToDateTime(p.RIH_NEW),
                                 DaysDelayed = Convert.ToInt16(p.DaysDelayed),
                                 Import = Convert.ToInt16(p.Import)

                             };
                Lst = result.ToList();
                return Lst;
            }
        }
        public static List<PurchaseEntity> BindDataForPoCloseFabric(DateTime FindByDate, string compcode)
        {
            List<PurchaseEntity> Lst = new List<PurchaseEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.USP_POCLOSURE_FABRIC(FindByDate, compcode)
                             select new PurchaseEntity
                             {

                                 buyer = (p.Buyer).Replace("MACY`S MERCHANDISING GROUP", "MACY`S MERC..."),
                                 EDP_NUMBER = p.EDP_NUMBER,
                                 styleNo = p.STYLENO,
                                 Item1 = p.item,
                                 vendor = p.Vendor,
                                 po_no = p.po_no,
                                 Ordered_qty = Convert.ToDouble(p.ordered_qty),
                                 balance_qty = Convert.ToDouble(p.Balance_Qty),
                                 deldate = Convert.ToDateTime(p.delDate),
                                 DaysDelayed = Convert.ToInt16(p.DaysDelayed),
                                 Import = Convert.ToInt16(p.Import)

                             };
                Lst = result.ToList();
                return Lst;
            }
        }
        public static List<PurchaseEntity> BindDataForPoCloseApproveFabric(DateTime FindByDate, string compcode)
        {
            List<PurchaseEntity> Lst = new List<PurchaseEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.USP_POCLOSUREApprove_FABRIC(FindByDate, compcode)
                             select new PurchaseEntity
                             {

                                 buyer = (p.Buyer).Replace("MACY`S MERCHANDISING GROUP", "MACY`S MERC..."),
                                 EDP_NUMBER = p.EDP_NUMBER,
                                 styleNo = p.STYLENO,
                                 Item1 = p.item,
                                 vendor = p.Vendor,
                                 po_no = p.po_no,
                                 Ordered_qty = Convert.ToDouble(p.ordered_qty),
                                 balance_qty = Convert.ToDouble(p.Balance_Qty),
                                 deldate = Convert.ToDateTime(p.delDate),
                                 DaysDelayed = Convert.ToInt16(p.DaysDelayed),
                                 Import = Convert.ToInt16(p.Import)

                             };
                Lst = result.ToList();
                return Lst;
            }
        }
        public static List<PurchaseEntity> BindDataForPoCloseFabric_User(DateTime FindByDate, string compcode, int usrLoginID)
        {
            List<PurchaseEntity> Lst = new List<PurchaseEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.USP_POCLOSURE_FABRIC_User(FindByDate, compcode, usrLoginID)
                             select new PurchaseEntity
                             {

                                 buyer = (p.Buyer).Replace("MACY`S MERCHANDISING GROUP", "MACY`S MERC..."),
                                 EDP_NUMBER = p.EDP_NUMBER,
                                 styleNo = p.STYLENO,
                                 Item1 = p.item,
                                 vendor = p.Vendor,
                                 po_no = p.po_no,
                                 Ordered_qty = Convert.ToDouble(p.ordered_qty),
                                 balance_qty = Convert.ToDouble(p.Balance_Qty),
                                 deldate = Convert.ToDateTime(p.delDate),
                                 DaysDelayed = Convert.ToInt16(p.DaysDelayed),
                                 Import = Convert.ToInt16(p.Import)

                             };
                Lst = result.ToList();
                return Lst;
            }
        }
        public static List<PurchaseEntity> BindDataForPoCloseApprove_Fabric_User(DateTime FindByDate, string compcode, int usrLoginID, string LoginName)
        {
            List<PurchaseEntity> Lst = new List<PurchaseEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.USP_POCLOSURE_Approve_FABRIC_User(FindByDate, compcode, usrLoginID, LoginName)
                             select new PurchaseEntity
                             {

                                 buyer = (p.Buyer).Replace("MACY`S MERCHANDISING GROUP", "MACY`S MERC..."),
                                 EDP_NUMBER = p.EDP_NUMBER,
                                 styleNo = p.STYLENO,
                                 Item1 = p.item,
                                 vendor = p.Vendor,
                                 po_no = p.po_no,
                                 Ordered_qty = Convert.ToDouble(p.ordered_qty),
                                 balance_qty = Convert.ToDouble(p.Balance_Qty),
                                 deldate = Convert.ToDateTime(p.delDate),
                                 DaysDelayed = Convert.ToInt16(p.DaysDelayed),
                                 Import = Convert.ToInt16(p.Import)

                             };
                Lst = result.ToList();
                return Lst;
            }
        }
        public static void PoclosureForApproval(string PO_No, string Buyer, string style, string Item, string approvedBy)
        {
            List<PurchaseEntity> Lst = new List<PurchaseEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = rep.USP_SEND_PO_CLOSURE_ITEM_FOR_APPROVAL(PO_No, Buyer.Replace("MACY`S MERC...", "MACY`S MERCHANDISING GROUP"), style, Item, approvedBy);

            }
        }
        public static void PoclosureDisapprove(string PO_No, string Buyer, string style, string Item)
        {
            List<PurchaseEntity> Lst = new List<PurchaseEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = rep.USP_Disapprove_PO_CLOSURE_ITEM(PO_No, Buyer.Replace("MACY`S MERC...", "MACY`S MERCHANDISING GROUP"), style, Item);

            }
        }

        public static void ClosePOITEM(string PO_No, string Buyer, string Item,string check1)
        {
            List<PurchaseEntity> Lst = new List<PurchaseEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = rep.USP_CLOSE_PO(PO_No, Buyer.Replace("MACY`S MERC...", "MACY`S MERCHANDISING GROUP"), check1, Item);

            }
        }
        public static void ClosePOITEMFabric(string PO_No, string Buyer, string Item, string check)
        {
            List<PurchaseEntity> Lst = new List<PurchaseEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = rep.USP_CLOSE_PO_Fab_NEW(PO_No, Buyer.Replace("MACY`S MERC...", "MACY`S MERCHANDISING GROUP"), Item, check);

            }
        }
        public static int ClosePOITEM_ApproveFabric(string PO_No, string Buyer, string deldate, string style, string Item, string approvedBy,string Check)
        {
            int a = 0;

            try
            {
                SqlParameter[] paramsToStore = new SqlParameter[7];

                paramsToStore[0] = new SqlParameter("@PO_No", SqlDbType.VarChar);
                paramsToStore[0].Size = 30;
                paramsToStore[0].Value = PO_No;
                paramsToStore[1] = new SqlParameter("@Buyer", SqlDbType.VarChar);
                paramsToStore[1].Size = 50;
                paramsToStore[1].Value = Buyer;
                paramsToStore[2] = new SqlParameter("@StyleNO", SqlDbType.VarChar);
                paramsToStore[2].Size = 30;
                paramsToStore[2].Value = style;
                paramsToStore[3] = new SqlParameter("@Item", SqlDbType.VarChar);
                paramsToStore[3].Size = 150;
                paramsToStore[3].Value = Item;
                paramsToStore[4] = new SqlParameter("@deldate", SqlDbType.DateTime);
                if (deldate == "null")
                {
                    paramsToStore[4].Value = "01/01/1900";
                }
                else
                {
                    paramsToStore[4].Value = Convert.ToDateTime(deldate);
                }
                paramsToStore[5] = new SqlParameter("@ApprovedBy", SqlDbType.VarChar);
                paramsToStore[5].Size = 50;
                paramsToStore[5].Value = approvedBy;

                paramsToStore[6] = new SqlParameter("@Check", SqlDbType.VarChar);
                paramsToStore[6].Size = 30;
                paramsToStore[6].Value = Check;
                a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "USP_Send_PO_Approve_Fab_NEW", paramsToStore);
            }
            catch (Exception excp)
            {
            }
            return a;
        }
        public static void ClosePOITEM_DisApproveFabric(string PO_No, string Buyer, DateTime deldate, string style, string Item)
        {
            List<PurchaseEntity> Lst = new List<PurchaseEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = rep.USP_Disapprove_PO_CLOSURE_ITEM_FAB(PO_No, Buyer.Replace("MACY`S MERC...", "MACY`S MERCHANDISING GROUP"), style, Item, deldate);

            }
        }
        public static List<PurchaseEntity> CountPOClosure(DateTime FindByDate, string compcode)
        {
            List<PurchaseEntity> Lst = new List<PurchaseEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.USP_CountPOClosure_NEW(FindByDate, compcode)
                             select new PurchaseEntity { PurchaseCount = Convert.ToInt16(p.PurchaseCount) };
                Lst = result.ToList();
                return Lst;
            }
        }

        public static List<PurchaseEntity> FillPONumberInPoQtyChange()
        {
            List<PurchaseEntity> Lst = new List<PurchaseEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = (from poAcc in rep.po_accs
                              where poAcc.fpoclose == 'N'
                              orderby poAcc.po_no
                              select new PurchaseEntity
                             {
                                 po_no = poAcc.po_no
                             }).Distinct();
                Lst = result.ToList();

                return Lst;
            }
        }
        public static List<PurchaseEntity> FillPONumberForFabricInPoQtyChange()
        {
            List<PurchaseEntity> Lst = new List<PurchaseEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = (from poFab in rep.po_fabs
                              where (poFab.FPOCLOSE == 'N' || poFab.FPOCLOSE == null)
                              orderby poFab.po_no
                              select new PurchaseEntity
                              {
                                  po_no = poFab.po_no
                              }).Distinct();
                Lst = result.ToList();

                return Lst;
            }
        }

        public static List<PurchaseEntity> FillUsers1()
        {
            List<PurchaseEntity> Lst = new List<PurchaseEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = (from usr in rep.USER_RIGHTs
                              orderby usr.LOGIN
                              select new PurchaseEntity
                             {
                                 Login = usr.LOGIN,
                                 Email = usr.mail1
                             }).Distinct();
                Lst = result.ToList();

                return Lst;
            }
        }

        public static DataTable BindFillAccessoryAmendmentGrid(string compcode, string POitems)
        {
            string strSelect = "Select po_acc.Id as POaccID, accessory.accessory,accessory.id as aid,type.type,type.id as tid,size1.sizes,size1.id as sid,colour.name,colour.id as cid, SUM(po_acc.ordered_qty) as Qty,po_acc.grnextrapc,(((po_acc.grnextrapc)*SUM(po_acc.ordered_qty))/100) as OldExtra,po_acc.po_no,po_acc.process,po_acc.Req_No,po_acc.Del_Date,po_acc.NuDel_Date,po_acc.DelDateRemark,po_acc.Key_Number, ACCESSORY.DECIMALS,(export_order.prodMerchandiser) as prodMerchandiser ,(User_Right.Login) as Login,User_Right.mail1 from po_acc inner join  accessory on po_acc.accessory=accessory.id left outer join  type on po_acc.type=type.id left outer join  size1 on po_acc.[size]=size1.id left outer join  colour on po_acc.colour=colour.id left outer join export_order on export_order.key_number=po_acc.key_number left outer join user_right on export_order.prodMerchandiser=user_right.id   where  po_acc.compcode='" + compcode + "'  and po_no in ('" + POitems + "') GROUP BY accessory.accessory,accessory.id ,type.type,type.id ,size1.sizes,size1.id ,colour.name,colour.id,po_acc.grnextrapc,po_acc.po_no,po_acc.process,po_acc.Req_No,po_acc.Del_Date,po_acc.NuDel_Date,po_acc.DelDateRemark,po_acc.Key_Number, ACCESSORY.DECIMALS,export_order.prodMerchandiser,User_Right.Login,User_Right.mail1,po_acc.Id";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strSelect).Tables[0];
            return dt;
        }
        public static DataTable BindFillFabricAmendmentGrid(string compcode, string POitems)
        {
            string strSelect = "Select PO_FAB.Id as POFabID,fabric.fabric,fabric.id as fid,[print].[print],[print].id as pid,colour.name,colour.id as cid,quality.quality,quality.id as qid, SUM(po_fab.ordered_qty) as Qty,po_fab.grnextrapc,(((po_fab.grnextrapc)*SUM(po_fab.ordered_qty))/100) as OldExtra,po_fab.po_no,po_fab.process,po_fab.Req_No,po_fab.Del_Date,po_fab.NuDel_Date,po_fab.DelDateRemark,po_fab.Key_Number,FABRIC.DECIMALS ,(User_Right.Login) as Login,User_Right.mail1 from po_fab inner join  fabric on po_fab.fabric=fabric.id left outer join  [print] on po_fab.[print]=[print].id left outer join  quality on po_fab.quality=quality.id left outer join  colour on po_fab.colour=colour.id left outer join export_order on export_order.key_number=po_FAB.key_number left outer join user_right on export_order.prodMerchandiser=user_right.id where  po_fab.compcode='" + compcode + "'  and po_no in ('" + POitems + "') GROUP BY fabric.fabric,fabric.id ,[print].[print],[print].id,quality.quality,quality.id ,colour.name,colour.id,po_fab.grnextrapc,po_fab.po_no,po_fab.process,po_fab.Req_No,po_fab.Del_Date,po_fab.NuDel_Date,po_fab.DelDateRemark,po_fab.Key_Number,FABRIC.DECIMALS,User_Right.Login,User_Right.mail1,PO_FAB.Id";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strSelect).Tables[0];
            return dt;
        }


        public static int UpdateTblPo_Acc_For_QtyAmendment(string poid, string NewPc, string NewQty, string MOQ, string rate)
        {
            string strUpdate = "Update po_acc set grnextrapc=" + NewPc + ",grnExtra=" + NewQty + ",MOQ=" + MOQ + ",rate=" + rate + " where id=" + poid;
            int a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strUpdate);
            return a;
        }


        public static int UpdateTblPo_Acc_For_RateAmendment(string poid, string rate)
        {
            string strUpdate = "Update po_acc set rate=" + rate + " where id=" + poid;
            int a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strUpdate);
            return a;
        }

        public static int ChangeStatusIn_pogrnextralog(string poid, DateTime approvalDateTime, string TxtReason)
        {
            string strUpdate = "Update pogrnextralog set ApprovedFlag='Y' , approveddatetime='" + approvalDateTime + "' , ReasonAfterApproval='" + TxtReason + "' where poid=" + poid;
            int a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strUpdate);
            return a;
        }

        public static int Disapprove_Approval_Acc(string poid)
        {
            string strUpdate = "Delete from pogrnextralog where poid=" + poid;
            int a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strUpdate);
            return a;
        }

        public static int UpdateTblPo_QtyAmendment_fabric(string poid, string NewPc, string NewQty, string MOQ, string rate)
        {
            string strUpdate = "Update po_fab set grnextrapc=" + NewPc + ",grnExtra=" + NewQty + ",MOQ=" + MOQ + ",rate=" + rate + " where id=" + poid;
            int a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strUpdate);
            return a;
        }


        public static int UpdateTblPo_RateAmendment_fabric(string poid, string rate)
        {
            string strUpdate = "Update po_fab set rate=" + rate + " where id=" + poid;
            int a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strUpdate);
            return a;
        }



        public static DataTable GetPoIdForParticularRow(string AID, string TID, string SID, string CID, string PONO)
        {
            if (AID == "")
                AID = "0";
            if (TID == "")
                TID = "0";
            if (SID == "")
                SID = "0";
            if (CID == "")
                CID = "0";

            string strUpdate = "Select ID FROM PO_ACC WHERE PO_NO='" + PONO + "' AND ACCESSORY=" + AID + " AND TYPE=" + TID + " AND SIZE=" + SID + " AND COLOUR=" + CID;
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strUpdate).Tables[0];
            return dt;
        }


        public static DataTable GetPoIDForParticularRowForFabric(string FabID, string PrintID, string QualityID, string ColorID, string PONO)
        {
            if (FabID == "")
                FabID = "0";
            if (PrintID == "")
                PrintID = "0";
            if (QualityID == "")
                QualityID = "0";
            if (ColorID == "")
                ColorID = "0";

            string strUpdate = "Select ID FROM PO_FAB WHERE PO_NO='" + PONO + "' AND FABRIC=" + FabID + " AND [PRINT]=" + PrintID + " AND QUALITY=" + QualityID + " AND COLOUR=" + ColorID;
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strUpdate).Tables[0];
            return dt;
        }




        public static int POAmmendmentSendForApproval
           (double grnextrapc,
            double grnExtra,
            string TransactionType,
            string Po_no,
            string poid,
            string ordered_qty,
            string grnextraPcOld,
            string grnextraPcNew,
            string grnextraqtyOld,
            string grnextraqtyNew,
            string Approvedby,
            string mailid,
            string compcode,
            string Reason,
            string usernm,
            string MOQ,
           double rate,
            string toApprove)
        {
            string StrSelect = "insert into POGRNextraLog " +
  " (TransactionType,Po_no ,poid,ordered_qty,grnextraPcOld,grnextraPcNew,grnextraqtyOld,   " +
  " grnextraqtyNew,Approvedby,mailid,logdatetime,compcode,Reason,usernm,MOQ,approvedflag,approveddatetime,Rate,toApprove )    " +
  " values('" + TransactionType + "' ,'" + Po_no + "' ," + Convert.ToInt32(poid) + " ," + Convert.ToDouble(ordered_qty) + "," + Convert.ToDouble(grnextraPcOld) + "," + Convert.ToDouble(grnextraPcNew) + " ," + Convert.ToDouble(grnextraqtyOld) + ",  " +
  " " + Convert.ToDouble(grnextraqtyNew) + ",'" + Approvedby + "','" + mailid + "',GETDATE (),'" + compcode + "','" + Reason + "','" + usernm + "', " + Convert.ToDouble(MOQ) + ",'N',GETDATE ()," + rate + ",'" + toApprove + "')  ";
            int a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, StrSelect);
            return a;
            //using (RichaERPDataContext rep = new RichaERPDataContext())
            //{
            //    var result = rep.usp_PO_QtyAmmendmente_Send_ForApprove_NEW(Po_no, grnextrapc, grnExtra, Convert.ToDouble(MOQ), TransactionType, Convert.ToInt32(poid), Convert.ToDouble(ordered_qty), Convert.ToDouble(grnextraPcOld), Convert.ToDouble(grnextraPcNew), Convert.ToDouble(grnextraqtyOld), Convert.ToDouble(grnextraqtyNew), Approvedby, mailid, compcode, Reason, usernm, rate);

            //}
        }

        public static void LogCollectionPO(string userName, string po_no, string actiononPO)
        {
            List<TandAentity> Lst = new List<TandAentity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = rep.USP_LOG_COLLECTION_PO_NEW(userName, HttpContext.Current.Request.Url.ToString(), DateTime.Now,
                                 HttpContext.Current.Request.UserHostAddress, po_no, actiononPO);


            }

        }


        public static void POAmmendmentDirectApproval
            (double grnextrapc,
             double grnExtra,
             string TransactionType,
             string Po_no,
             string poid,
             string ordered_qty,
             string grnextraPcOld,
             string grnextraPcNew,
             string grnextraqtyOld,
             string grnextraqtyNew,
             string Approvedby,
             string mailid,
             string compcode,
             string Reason,
             string usernm,
             string MOQ,
            double rate)
        {
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                //var result = rep.usp_PO_QtyAmmendmentDirectApprove_NEW(Po_no, grnextrapc, grnExtra, Convert.ToDouble(MOQ), TransactionType, Convert.ToInt32(poid), Convert.ToDouble(ordered_qty), Convert.ToDouble(grnextraPcOld), Convert.ToDouble(grnextraPcNew), Convert.ToDouble(grnextraqtyOld), Convert.ToDouble(grnextraqtyNew), Approvedby, mailid, compcode, Reason, usernm,rate);

            }
        }


        public static void POAmmendmentSendForApprovalFABRIC
        (double grnextrapc,
         double grnExtra,
         string TransactionType,
         string Po_no,
         string poid,
         string ordered_qty,
         string grnextraPcOld,
         string grnextraPcNew,
         string grnextraqtyOld,
         string grnextraqtyNew,
         string Approvedby,
         string mailid,
         string compcode,
         string Reason,
         string usernm,
         string MOQ,
          double rate,
            string toApprove)
        {
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = rep.usp_PO_QtyAmmendmente_Send_ForApprove_NEW_FAB(Po_no, grnextrapc, grnExtra, Convert.ToDouble(MOQ), TransactionType, Convert.ToInt32(poid), Convert.ToDouble(ordered_qty), Convert.ToDouble(grnextraPcOld), Convert.ToDouble(grnextraPcNew), Convert.ToDouble(grnextraqtyOld), Convert.ToDouble(grnextraqtyNew), Approvedby, mailid, compcode, Reason, usernm, rate, toApprove);

            }
        }



        public static void POAmmendmentDirectApprovalFABRIC
          (double grnextrapc,
           double grnExtra,
           string TransactionType,
           string Po_no,
           string poid,
           string ordered_qty,
           string grnextraPcOld,
           string grnextraPcNew,
           string grnextraqtyOld,
           string grnextraqtyNew,
           string Approvedby,
           string mailid,
           string compcode,
           string Reason,
           string usernm,
           string MOQ,
            double rate)
        {
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                //var result = rep.usp_PO_QtyAmmendmentDirectApproveFAB_NEW(Po_no, grnextrapc, grnExtra, Convert.ToDouble(MOQ), TransactionType, Convert.ToInt32(poid), Convert.ToDouble(ordered_qty), Convert.ToDouble(grnextraPcOld), Convert.ToDouble(grnextraPcNew), Convert.ToDouble(grnextraqtyOld), Convert.ToDouble(grnextraqtyNew), Approvedby, mailid, compcode, Reason, usernm,rate);

            }
        }


        public static void InsertIntoGRNeXTRAlOG
           (string TransactionType,
            string Po_no,
            string poid,
            string ordered_qty,
            string grnextraPcOld,
            string grnextraPcNew,
            string grnextraqtyOld,
            string grnextraqtyNew,
            string Approvedby,
            string mailid,
            string compcode,
            string Reason,
            string usernm,
            string MOQ)
        {
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = rep.USP_SavePOAmmendmentAcc_NEW(TransactionType, Po_no, Convert.ToInt32(poid), Convert.ToDouble(ordered_qty), Convert.ToDouble(grnextraPcOld), Convert.ToDouble(grnextraPcNew), Convert.ToDouble(grnextraqtyOld), Convert.ToDouble(grnextraqtyNew), Approvedby, mailid, compcode, Reason, usernm, Convert.ToDouble(MOQ));

            }
        }

        public static List<PurchaseEntity> BindPoDateRevisionData(DateTime FindByDate, string compcode)
        {

            List<PurchaseEntity> Lst = new List<PurchaseEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.AccessDB_New1(FindByDate, compcode)
                             select new PurchaseEntity
                             {
                                 buyer = (p.Buyer).Replace("MACY`S MERCHANDISING GROUP", "MACY`S MERC..."),
                               //  EDP_NUMBER = p.EDP_NUMBER,
                                  styleNo = p.StyleNo,
                                 Item1 = p.Item1,
                                 vendor = p.Vendor,
                                 po_no = p.po_no,
                                 Ordered_qty = Convert.ToDouble(p.ordered_qty),
                                 balance_qty = Convert.ToDouble(p.Balance_Qty),
                                 deldate = Convert.ToDateTime(p.delDate),
                               //  RIH_NEW = Convert.ToDateTime(p.RIH_NEW),
                                 DaysDelayed = Convert.ToInt16(p.DaysDelayed),
                                 Import = Convert.ToInt16(p.Import),
                                 NuDel_Date = Convert.ToDateTime(p.NuDel_date ),
                                 Rev_Del_Date = Convert.ToDateTime(p.Rev_Del_Date),
                                 Rev_NuDel_Date = Convert.ToDateTime(p.Rev_NuDel_Date),
                                 delDateStr = p.delDateStr,
                                 Nu_delDateStr = p.Nu_delDateStr,
                                 remarks = p.PoDateRevisionRemarks,
                                 Rate = Convert.ToDouble(p.Rate),
                                 //*********************for accessory*********************
                                 ItemID = Convert.ToInt32(p.ItemID),
                               //  Key_Number = p.Key_Number,
                                 //  PrintID = Convert.ToInt32(p.PrintID),
                                 ColorID = Convert.ToInt32(p.ColorID),
                                 // QualityID = Convert.ToInt32(p.QualityID),
                                 BuyerID = Convert.ToInt32(p.BuyerID),
                                // StyleID = Convert.ToInt32(p.StyleID),
                                 CompCode = p.CompCode,
                                 Punitid = Convert.ToInt32(p.PUNITID),
                                 process = p.Process,
                                 //  processWF = p.processwf,
                                 PO_Date = Convert.ToDateTime(p.Po_date).ToString("dd-MMM-yyyy").Replace("01-01-0001", ""),
                                 Remark = p.remark,
                                UOM=p.UNITS1,
                                ImportedVal =p.ImportValue 
                             };
                Lst = result.ToList();
                return Lst;
            }
        }


        public static List<PurchaseEntity> BindPoDateRevisionDataGroup(DateTime FindByDate, string compcode, string Po_No, string item)
        {

            List<PurchaseEntity> Lst = new List<PurchaseEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.AccessDB_New1_Group(FindByDate, compcode, Po_No, item)
                             select new PurchaseEntity
                             {
                                 buyer = (p.Buyer).Replace("MACY`S MERCHANDISING GROUP", "MACY`S MERC..."),
                                 EDP_NUMBER = p.EDP_NUMBER,
                                 styleNo = p.STYLENO,
                                 Item1 = p.Item1,
                                 vendor = p.Vendor,
                                 po_no = p.po_no,
                                 Ordered_qty = Convert.ToDouble(p.ordered_qty),
                                 balance_qty = Convert.ToDouble(p.Balance_Qty),
                                 deldate = Convert.ToDateTime(p.delDate),
                                 RIH_NEW = Convert.ToDateTime(p.RIH_NEW),
                                 DaysDelayed = Convert.ToInt16(p.DaysDelayed),
                                 Import = Convert.ToInt16(p.Import),
                                 NuDel_Date = Convert.ToDateTime(p.nudel_date),
                                 Rev_Del_Date = Convert.ToDateTime(p.Rev_Del_Date),
                                 Rev_NuDel_Date = Convert.ToDateTime(p.Rev_NuDel_Date),
                                 delDateStr = p.delDateStr,
                                 Nu_delDateStr = p.Nu_delDateStr,
                                 remarks = p.PoDateRevisionRemarks,
                                 //*********************for accessory*********************
                                 ItemID = Convert.ToInt32(p.ItemID),
                                 Key_Number = p.Key_Number,
                                 //  PrintID = Convert.ToInt32(p.PrintID),
                                 ColorID = Convert.ToInt32(p.ColorID),
                                 // QualityID = Convert.ToInt32(p.QualityID),
                                 BuyerID = Convert.ToInt32(p.BuyerID),
                                 StyleID = Convert.ToInt32(p.StyleID),
                                 CompCode = p.CompCode,
                                 Punitid = Convert.ToInt32(p.PUNITID),
                                 process = p.Process,
                                 //  processWF = p.processwf,
                                 // PO_Date = Convert.ToDateTime(p.PO_date ).ToString("dd-MMM-yyyy").Replace("01-01-0001", ""),
                                 // Remark =p.Remark
                                 Rate=Convert.ToDouble(p.Rate),
                                 Req_No = p.req_No,
                                 Req_Date = Convert.ToDateTime(p.Req_Date).ToString("dd-MMM-yyyy").Replace("01-01-0001", ""),
                                 Merchandiser = p.MERCHANDISER,
                                 UOM = p.UOM
                             };
                Lst = result.ToList();
                return Lst;
            }
        }
        public static List<PurchaseEntity> BindPoDateRevisionData_Approval(DateTime FindByDate, string compcode)
        {
            List<PurchaseEntity> Lst = new List<PurchaseEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.AccessDB_New1_Approve(FindByDate, compcode)
                             select new PurchaseEntity
                             {
                                 buyer = (p.Buyer).Replace("MACY`S MERCHANDISING GROUP", "MACY`S MERC..."),
                                 EDP_NUMBER = p.EDP_NUMBER,
                                 styleNo = p.STYLENO,
                                 Item1 = p.Item1,
                                 vendor = p.Vendor,
                                 po_no = p.po_no,
                                 Ordered_qty = Convert.ToDouble(p.ordered_qty),
                                 balance_qty = Convert.ToDouble(p.Balance_Qty),
                                 deldate = Convert.ToDateTime(p.delDate),
                                 RIH_NEW = Convert.ToDateTime(p.RIH_NEW),
                                 DaysDelayed = Convert.ToInt16(p.DaysDelayed),
                                 Import = Convert.ToInt16(p.Import),
                                 remarks = p.PoDateRevisionRemarks,
                                 approvedate = Convert.ToDateTime(p.ReviseDateApprovable)


                             };
                Lst = result.ToList();
                return Lst;
            }
        }



        public static List<PurchaseEntity> BindPoDateRevisionData_User(DateTime FindByDate, string compcode, int loginid)
        {
            List<PurchaseEntity> Lst = new List<PurchaseEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.AccessDB_For_User_New1(FindByDate, compcode, loginid)
                             select new PurchaseEntity
                             {
                                 buyer = (p.Buyer).Replace("MACY`S MERCHANDISING GROUP", "MACY`S MERC..."),
                                 EDP_NUMBER = p.EDP_NUMBER,
                                 styleNo = p.STYLENO,
                                 Item1 = p.Item1,
                                 vendor = p.Vendor,
                                 po_no = p.po_no,
                                 Ordered_qty = Convert.ToDouble(p.ordered_qty),
                                 balance_qty = Convert.ToDouble(p.Balance_Qty),
                                 deldate = Convert.ToDateTime(p.delDate),
                                 RIH_NEW = Convert.ToDateTime(p.RIH_NEW),
                                 DaysDelayed = Convert.ToInt16(p.DaysDelayed),
                                 Import = Convert.ToInt16(p.Import),
                                 NuDel_Date = Convert.ToDateTime(p.nudel_date),
                                 Rev_Del_Date = Convert.ToDateTime(p.Rev_Del_Date),
                                 Rev_NuDel_Date = Convert.ToDateTime(p.Rev_NuDel_Date),
                                 delDateStr = p.delDateStr,
                                 Nu_delDateStr = p.Nu_delDateStr,
                                 remarks = p.PoDateRevisionRemarks



                             };
                Lst = result.ToList();
                return Lst;
            }
        }

        public static List<PurchaseEntity> BindPoDateRevisionData_User_Approve(DateTime FindByDate, string compcode, int loginid, string loginName)
        {
            List<PurchaseEntity> Lst = new List<PurchaseEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.AccessDB_Approval_For_User_New1(FindByDate, compcode, loginid, loginName)
                             select new PurchaseEntity
                             {
                                 buyer = (p.Buyer).Replace("MACY`S MERCHANDISING GROUP", "MACY`S MERC..."),
                                 EDP_NUMBER = p.EDP_NUMBER,
                                 styleNo = p.STYLENO,
                                 Item1 = p.item,
                                 vendor = p.Vendor,
                                 po_no = p.po_no,
                                 Ordered_qty = Convert.ToDouble(p.ordered_qty),
                                 balance_qty = Convert.ToDouble(p.Balance_Qty),
                                 deldate = Convert.ToDateTime(p.delDate),
                                 //RIH_NEW = Convert.ToDateTime(p.RIH_NEW),
                                 DaysDelayed = Convert.ToInt16(p.DaysDelayed),
                                 Import = Convert.ToInt16(p.Import),
                                 remarks = p.PoDateRevisionRemarks,
                                 approvedate = Convert.ToDateTime(p.ReviseDateApprovable)


                             };
                Lst = result.ToList();
                return Lst;
            }
        }


        public static List<PurchaseEntity> BindPoDateRevisionFabData(DateTime FindByDate, string PONO, string Item, string compcode)
        {
            List<PurchaseEntity> Lst = new List<PurchaseEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.BindPO_DateRevision_Fab_New(FindByDate, PONO, Item, compcode)
                             select new PurchaseEntity
                             {
                                 buyer = (p.Buyer).Replace("MACY`S MERCHANDISING GROUP", "MACY`S MERC..."),
                                 EDP_NUMBER = p.EDP_NUMBER,
                                 styleNo = p.STYLENO,
                                 Item1 = p.item,
                                 vendor = p.Vendor,
                                 po_no = p.po_no,
                                 Ordered_qty = Convert.ToDouble(p.ordered_qty),
                                 balance_qty = Convert.ToDouble(p.Balance_Qty),
                                 deldate = Convert.ToDateTime(p.delDate),
                                 DaysDelayed = Convert.ToInt16(p.DaysDelayed),
                                 Import = Convert.ToInt16(p.Import),
                                 NuDel_Date = Convert.ToDateTime(p.NuDel_date),
                                 Rev_Del_Date = Convert.ToDateTime(p.Rev_Del_Date),
                                 Rev_NuDel_Date = Convert.ToDateTime(p.Rev_NuDel_Date),
                                 delDateStr = p.delDateStr,
                                 Nu_delDateStr = Convert.ToDateTime(p.NuDel_date).ToString("dd-MM-yyyy").Replace("01-01-0001", ""),
                                 remarks = p.PoDateRevisionRemarks,
                                 ItemID = Convert.ToInt32(p.ItemID),
                                 Key_Number = p.Key_Number,
                                 PrintID = Convert.ToInt32(p.PrintID),
                                 ColorID = Convert.ToInt32(p.ColorID),
                                 QualityID = Convert.ToInt32(p.QualityID),
                                 BuyerID = Convert.ToInt32(p.BuyerID),
                                 StyleID = Convert.ToInt32(p.StyleID),
                                 CompCode = p.CompCode,
                                 Punitid = Convert.ToInt32(p.punitID),
                                 process = p.Process1,
                                 processWF = p.processwf,
                                 PO_Date = Convert.ToDateTime(p.Po_date).ToString("dd-MMM-yyyy").Replace("01-01-0001", ""),
                                 Rate = Convert.ToDouble(p.Rate),
                                 Req_No = p.Req_No,
                                 Req_Date = Convert.ToDateTime(p.Req_Date).ToString("dd-MMM-yyyy").Replace("01-01-0001", ""),
                                 Merchandiser = p.Merchandiser,
                                 UOM = p.UOM,
                                 //   FIRST_DELIVERY_DATE=p.FIRST_DELIVERY_DATE 
                                 FIRST_DELIVERY_DATE = Convert.ToDateTime(p.FIRST_DELIVERY_DATE).ToString("dd-MMM-yyyy").Replace("01-01-0001", ""),

                             };
                Lst = result.ToList();
                return Lst;
            }
        }

        public static List<PurchaseEntity> BindPODateRevisionFabNewGroupData(DateTime FindByDate, string compcode)
        {

            List<PurchaseEntity> Lst = new List<PurchaseEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.BindPO_DateRevision_Fab_New_Group(FindByDate, compcode)
                             select new PurchaseEntity
                             {

                                 buyer = (p.Buyer).Replace("MACY`S MERCHANDISING GROUP", "MACY`S MERC..."),
                                 // EDP_NUMBER = p.EDP_NUMBER,
                                 styleNo = p.STYLENO,
                                 Item1 = p.item,
                                 vendor = p.Vendor,
                                 po_no = p.PO_no,
                                 Ordered_qty = Convert.ToDouble(p.ordered_qty),
                                 balance_qty = Convert.ToDouble(p.Balance_Qty),
                                 deldate = Convert.ToDateTime(p.delDate),
                                 DaysDelayed = Convert.ToInt16(p.DaysDelayed),
                                 Import = Convert.ToInt16(p.Import),
                                 NuDel_Date = Convert.ToDateTime(p.NuDel_date),
                                 Rev_Del_Date = Convert.ToDateTime(p.Rev_Del_Date),
                                 Rev_NuDel_Date = Convert.ToDateTime(p.Rev_NuDel_Date),
                                 delDateStr = p.delDateStr,
                                 Nu_delDateStr = Convert.ToDateTime(p.NuDel_date).ToString("dd-MM-yyyy").Replace("01-01-0001", ""),
                                 remarks = p.PoDateRevisionRemarks,
                                 ItemID = Convert.ToInt32(p.ItemID),
                                 Key_Number = p.Key_Number,
                                 PrintID = Convert.ToInt32(p.PrintID),
                                 ColorID = Convert.ToInt32(p.ColorID),
                                 QualityID = Convert.ToInt32(p.QualityID),
                                 BuyerID = Convert.ToInt32(p.BuyerID),
                                 StyleID = Convert.ToInt32(p.StyleID),
                                 CompCode = p.CompCode,
                                 Punitid = Convert.ToInt32(p.punitID),
                                 process = p.Process,
                                 processWF = p.processwf,
                                 PO_Date = Convert.ToDateTime(p.Po_date).ToString("dd-MMM-yyyy").Replace("01-01-0001", ""),
                                 Rate = Convert.ToDouble(p.Rate),
                                 UOM = p.UOM,
                                 Remark = p.Remark,
                                 ImportedVal =p.ImportVal 

                             };
                Lst = result.ToList();
                return Lst;
            }
        }
        public static List<PurchaseEntity> BindPoDateRevisionFabData_Approve(DateTime FindByDate, string compcode)
        {
            List<PurchaseEntity> Lst = new List<PurchaseEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.BindPO_DateRevision_Approve_Fab_New(FindByDate, compcode)
                             select new PurchaseEntity
                             {

                                 buyer = (p.Buyer).Replace("MACY`S MERCHANDISING GROUP", "MACY`S MERC..."),
                                 EDP_NUMBER = p.EDP_NUMBER,
                                 styleNo = p.STYLENO,
                                 Item1 = p.item,
                                 vendor = p.Vendor,
                                 po_no = p.po_no,
                                 Ordered_qty = Convert.ToDouble(p.ordered_qty),
                                 balance_qty = Convert.ToDouble(p.Balance_Qty),
                                 deldate = Convert.ToDateTime(p.delDate),
                                 DaysDelayed = Convert.ToInt16(p.DaysDelayed),
                                 Import = Convert.ToInt16(p.Import),
                                 remarks = p.PoDateRevisionRemarks,
                                 approvedate = Convert.ToDateTime(p.ReviseDateApprovable)

                             };
                Lst = result.ToList();
                return Lst;
            }
        }

        public static List<PurchaseEntity> BindPoDateRevisionFabData_User(DateTime FindByDate, string compcode, int UsrLoginID)
        {
            List<PurchaseEntity> Lst = new List<PurchaseEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.BindPO_DateRevision_Fab_User_New(FindByDate, compcode, UsrLoginID)
                             select new PurchaseEntity
                             {
                                 buyer = (p.Buyer).Replace("MACY`S MERCHANDISING GROUP", "MACY`S MERC..."),
                                 EDP_NUMBER = p.EDP_NUMBER,
                                 styleNo = p.STYLENO,
                                 Item1 = p.item,
                                 vendor = p.Vendor,
                                 po_no = p.po_no,
                                 Ordered_qty = Convert.ToDouble(p.ordered_qty),
                                 balance_qty = Convert.ToDouble(p.Balance_Qty),
                                 deldate = Convert.ToDateTime(p.delDate),
                                 DaysDelayed = Convert.ToInt16(p.DaysDelayed),
                                 Import = Convert.ToInt16(p.Import),
                                 delDateStr = p.delDateStr,
                                 Nu_delDateStr = p.Nu_delDateStr,
                                 Rev_Del_Date = Convert.ToDateTime(p.Rev_Del_Date),
                                 Rev_NuDel_Date = Convert.ToDateTime(p.Rev_NuDel_Date),
                                 remarks = p.PoDateRevisionRemarks
                             };
                Lst = result.ToList();
                return Lst;
            }
        }

        public static List<PurchaseEntity> BindPoDateRevisionFabData_User_Approve(DateTime FindByDate, string compcode, int UsrLoginID, string loginName)
        {
            List<PurchaseEntity> Lst = new List<PurchaseEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.BindPO_DateRevision_Approve_Fab_User_New(FindByDate, compcode, UsrLoginID, loginName)
                             select new PurchaseEntity
                             {
                                 buyer = (p.Buyer).Replace("MACY`S MERCHANDISING GROUP", "MACY`S MERC..."),
                                 EDP_NUMBER = p.EDP_NUMBER,
                                 styleNo = p.STYLENO,
                                 Item1 = p.item,
                                 vendor = p.Vendor,
                                 po_no = p.po_no,
                                 Ordered_qty = Convert.ToDouble(p.ordered_qty),
                                 balance_qty = Convert.ToDouble(p.Balance_Qty),
                                 deldate = Convert.ToDateTime(p.delDate),
                                 DaysDelayed = Convert.ToInt16(p.DaysDelayed),
                                 Import = Convert.ToInt16(p.Import),
                                 remarks = p.PoDateRevisionRemarks,
                                 approvedate = Convert.ToDateTime(p.ReviseDateApprovable)


                             };
                Lst = result.ToList();
                return Lst;
            }
        }


        public static void InsertReviseDataApprovable(string PO_No, string Buyer, string style, string Item, DateTime revisedDt, string Remarks, string approvedBy)
        {
            List<PurchaseEntity> Lst = new List<PurchaseEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                //var result = rep.USP_APPROVE_PO_REVISION_DATE_NEW1 (PO_No, Buyer.Replace("MACY`S MERC...", "MACY`S MERCHANDISING GROUP"), style, Item, revisedDt, Remarks);
                var result = rep.USP_SEND_PO_DATE_REVISION_FOR_APPROVAL(PO_No, Buyer.Replace("MACY`S MERC...", "MACY`S MERCHANDISING GROUP"), style, Item, revisedDt, Remarks, approvedBy);

            }
        }

        public static void ApproveReviseData(string PO_No, string Buyer, string Item, DateTime revisedstartDt, DateTime revisedendDt,DateTime Del_date,DateTime Nudel_date, string Remarks)
        {
            List<PurchaseEntity> Lst = new List<PurchaseEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = rep.USP_APPROVE_PO_REVISION_DATE_NEW1(PO_No, Buyer.Replace("MACY`S MERC...", "MACY`S MERCHANDISING GROUP"), Item, revisedstartDt, revisedendDt, Del_date, Nudel_date, Remarks);

            }
        }

        public static void DisApproveReviseData(string PO_No, string Buyer, string style, string Item, DateTime revisedDt, string Remarks)
        {
            List<PurchaseEntity> Lst = new List<PurchaseEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                //var result = rep.USP_DISAPPROVE_PO_REVISION_DATE_NEW1(PO_No, Buyer.Replace("MACY`S MERC...", "MACY`S MERCHANDISING GROUP"), style, Item, revisedDt, Remarks);


            }
        }

        public static int InsertReviseDataApprovableFabric(string PO_No, string Buyer, DateTime deldate, string style, string Item, DateTime revisedDt, DateTime revisedEndDt, string Remarks, string Rate, string Balance)
        {
            int a = 0;
            try
            {
                SqlParameter[] paramsToStore = new SqlParameter[7];

                paramsToStore[0] = new SqlParameter("@PO_No", SqlDbType.VarChar);
                paramsToStore[0].Size = 30;
                paramsToStore[0].Value = PO_No;
                paramsToStore[1] = new SqlParameter("@Buyer", SqlDbType.VarChar);
                paramsToStore[1].Size = 50;
                paramsToStore[1].Value = Buyer.Replace("MACY`S MERC...", "MACY`S MERCHANDISING GROUP");
                paramsToStore[2] = new SqlParameter("@StyleNO", SqlDbType.VarChar);
                paramsToStore[2].Size = 30;
                paramsToStore[2].Value = style;
                paramsToStore[3] = new SqlParameter("@Item", SqlDbType.VarChar);
                paramsToStore[3].Size = 150;
                paramsToStore[3].Value = Item;
                paramsToStore[4] = new SqlParameter("@RevStartDt", SqlDbType.DateTime);
                paramsToStore[4].Value = revisedDt;
                paramsToStore[5] = new SqlParameter("@RevEndDt", SqlDbType.DateTime);
                paramsToStore[5].Value = revisedEndDt;
                paramsToStore[6] = new SqlParameter("@Remarks", SqlDbType.VarChar);
                paramsToStore[6].Size = 100;
                paramsToStore[6].Value = Remarks;

                paramsToStore[6] = new SqlParameter("@Rate", SqlDbType.NVarChar);
                paramsToStore[6].Size = 100;


                paramsToStore[6] = new SqlParameter("@Balance", SqlDbType.NVarChar);
                paramsToStore[6].Size = 100;


                a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "USP_SEND_PO_DATE_REVISION_FOR_APPROVAL_FAB", paramsToStore);
            }
            catch (Exception excp)
            {
            }
            return a;
        }


        public static int ApproveReviseDataFabric(string PO_No, string Buyer, string Item, DateTime revisedStartDt, DateTime revisedEndDt, string Remarks, string Rate, string Balance_Qty, DateTime del_date, DateTime NuDel_date)
        {
            //List<PurchaseEntity> Lst = new List<PurchaseEntity>();
            //using (RichaERPDataContext rep = new RichaERPDataContext())
            //{
            //    var result = rep.USP_APPROVE_PO_REVISION_DATE_FABRIC_NEW1(PO_No, Buyer.Replace("MACY`S MERC...", "MACY`S MERCHANDISING GROUP"), Item, revisedStartDt, revisedEndDt, Remarks, Rate, Balance_Qty);

            //}

            try
            {
                SqlParameter[] paramsToStore = new SqlParameter[10];

                paramsToStore[0] = new SqlParameter("@PO_No", SqlDbType.VarChar);
                paramsToStore[0].Size = 30;
                paramsToStore[0].Value = PO_No;
                paramsToStore[1] = new SqlParameter("@Buyer", SqlDbType.VarChar);
                paramsToStore[1].Size = 50;
                paramsToStore[1].Value = Buyer.Replace("'", "''");
                paramsToStore[2] = new SqlParameter("@Item", SqlDbType.VarChar);
                paramsToStore[2].Size = 150;
                paramsToStore[2].Value = Item;
                paramsToStore[3] = new SqlParameter("@RevStartDt", SqlDbType.DateTime);
                paramsToStore[3].Value = revisedStartDt;
                paramsToStore[4] = new SqlParameter("@RevEndDt", SqlDbType.DateTime);
                paramsToStore[4].Value = revisedEndDt;
                paramsToStore[5] = new SqlParameter("@Remarks", SqlDbType.VarChar);
                paramsToStore[5].Size = 100;
                paramsToStore[5].Value = Remarks.Replace("'", "''");
                paramsToStore[6] = new SqlParameter("@Rate", SqlDbType.NVarChar);
                paramsToStore[6].Size = 100;
                if (Rate != "" || Rate != null)
                {
                    paramsToStore[6].Value = Rate;
                }
                paramsToStore[7] = new SqlParameter("@Balance_Qty", SqlDbType.NVarChar);
                paramsToStore[7].Size = 100;
                if (Balance_Qty != "" || Balance_Qty != null)
                {
                    paramsToStore[7].Value = Balance_Qty;
                }
                paramsToStore[8] = new SqlParameter("@del_Date", SqlDbType.DateTime);
                paramsToStore[8].Value = del_date;

                paramsToStore[9] = new SqlParameter("@NuDel_date", SqlDbType.DateTime);
                paramsToStore[9].Value = NuDel_date;

                int a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "USP_APPROVE_PO_REVISION_DATE_FABRIC_NEW1", paramsToStore);
                return a;

            }
            catch (Exception excp)
            {
                return 0;
            }

        }

        public static void DisApproveReviseDataFabric(string PO_No, string Buyer, DateTime deldate, string style, string Item, DateTime revisedDt, string Remarks)
        {
            List<PurchaseEntity> Lst = new List<PurchaseEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = rep.USP_DISAPPROVE_PO_REVISION_DATE_FABRIC_NEW1(PO_No, Buyer.Replace("MACY`S MERC...", "MACY`S MERCHANDISING GROUP"), deldate, style, Item, revisedDt, Remarks);

            }
        }


        public static DataTable GetPOAdminStatus(int usrid)
        {
            string strSelect = "select PO_AdminQtyRate,PO_AdminReviseClose,po_amend,po_revise from USER_RIGHT where id=" + usrid + "";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strSelect).Tables[0];
            return dt;
            //using (RichaERPDataContext rep = new RichaERPDataContext())
            //{
            //    var result = from p in rep.usp_getPO_Admin_New(usrid)
            //                 select PO_Admin = p.PO_Admin;
            //}
            //return PO_Admin;

        }



        public static List<PurchaseEntity> BindPoQty_Ammendment(string compcode, string po_no)
        {
            List<PurchaseEntity> Lst = new List<PurchaseEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.usp_bind_Acc_For_POQty_Ammendment_new(compcode, po_no)
                             select new PurchaseEntity
                             {
                                 POaccID = p.POaccID,
                                 fpoclose = (p.fpoclose).ToString(),
                                 Rate = Convert.ToDouble(p.Rate),
                                 Accessory = p.accessory,
                                 Type = p.type,
                                 Sizes = p.sizes,
                                 Name = p.name,
                                 Qty = p.Qty.ToString(),
                                 OldExtra = (p.OldExtra).ToString(),
                                 po_no = p.po_no,
                                 Del_Date = Convert.ToDateTime(p.Del_Date),
                                 NuDel_Date = Convert.ToDateTime(p.NuDel_Date),
                                 DelDateRemark = p.DelDateRemark,
                                 process = p.process,
                                 grnextrapc_Double = Convert.ToDouble(p.grnextrapc)


                             };
                Lst = result.ToList();
                return Lst;
            }
        }

        public static List<PurchaseEntity> BindPoQty_Ammendment_For_Approval(string compcode, string login)
        {
            List<PurchaseEntity> Lst = new List<PurchaseEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.USP_Get_Qty_Rate_Change_APPROVAL_NEW(compcode, login)
                             select new PurchaseEntity
                             {
                                 //POaccID = p.POaccID,
                                 //fpoclose = (p.fpoclose).ToString(),
                                 Rate = Convert.ToDouble(p.Rate),
                                 Accessory = p.accessory,
                                 Type = p.type,
                                 Sizes = p.sizes,
                                 Name = p.name,
                                 Qty = p.Qty.ToString(),
                                 NewExtra = (p.grnextraqtyNew).ToString(),
                                 OldExtra = (p.OldExtra).ToString(),
                                 po_no = p.po_no,
                                 grnextrapc = p.grnextraPcNew.ToString(),
                                 grnextrepcOld = Convert.ToDouble(p.GRNEXTRAPCOLD),

                                 //Del_Date = Convert.ToDateTime(p.Del_Date),
                                 //NuDel_Date = Convert.ToDateTime(p.NuDel_Date),
                                 //DelDateRemark = p.DelDateRemark,
                                 process = p.process,
                                 MOQ = Convert.ToDouble(p.MOQ),
                                 ApprovedBy = p.approvedby,
                                 aid = p.aid,
                                 tid = Convert.ToInt32(p.tid),
                                 sid = Convert.ToInt32(p.sid),
                                 cid = Convert.ToInt32(p.cid),
                                 remarks = p.Reason,
                                 toApprove = p.toApprove

                             };
                Lst = result.ToList();
                return Lst;
            }
        }


        public static List<PurchaseEntity> BindPoQty_Ammendment_Fab(string compcode, string po_no)
        {
            List<PurchaseEntity> Lst = new List<PurchaseEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.usp_bind_Fab_For_POQty_Ammendment_new(compcode, po_no)
                             select new PurchaseEntity
                             {
                                 POFabID = p.POFabID,
                                 fpoclose = (p.fpoclose).ToString(),
                                 Rate = Convert.ToDouble(p.Rate),
                                 Fabric = p.fabric,
                                 Print = p.print,
                                 Quality = p.quality,
                                 Name = p.name,
                                 Qty = p.Qty.ToString(),
                                 OldExtra = (p.OldExtra).ToString(),
                                 po_no = p.po_no,
                                 Del_Date = Convert.ToDateTime(p.Del_Date),
                                 NuDel_Date = Convert.ToDateTime(p.NuDel_Date),
                                 DelDateRemark = p.DelDateRemark,
                                 process = p.process,
                                 grnextrapc_Double = Convert.ToDouble(p.grnextrapc)


                             };
                Lst = result.ToList();
                return Lst;
            }
        }

        public static List<PurchaseEntity> BindPoQty_Ammendment_For_Approval_Fab(string compcode, string login)
        {
            List<PurchaseEntity> Lst = new List<PurchaseEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.USP_Get_Qty_Rate_Change_APPROVAL_FAB_NEW(compcode, login)
                             select new PurchaseEntity
                             {
                                 //POFabID = p.POFabID,
                                 //fpoclose = (p.fpoclose).ToString(),
                                 Rate = Convert.ToDouble(p.Rate),
                                 Fabric = p.fabric,
                                 Print = p.print,
                                 Quality = p.quality,
                                 Name = p.name,
                                 Qty = p.Qty.ToString(),
                                 NewExtra = (p.grnextraqtyNew).ToString(),
                                 OldExtra = (p.OldExtra).ToString(),
                                 po_no = p.po_no,
                                 grnextrapc = p.grnextraPcNew.ToString(),
                                 grnextrepcOld = Convert.ToDouble(p.GRNEXTRAPCOLD),
                                 //Del_Date = Convert.ToDateTime(p.Del_Date),
                                 //NuDel_Date = Convert.ToDateTime(p.NuDel_Date),
                                 //DelDateRemark = p.DelDateRemark,
                                 process = p.process,
                                 MOQ = Convert.ToDouble(p.MOQ),
                                 ApprovedBy = p.approvedby,
                                 aid = Convert.ToInt32(p.fid),
                                 pid = Convert.ToInt32(p.pid),
                                 qid = Convert.ToInt32(p.qid),
                                 cid = Convert.ToInt32(p.cid),
                                 remarks = p.Reason,
                                 toApprove = p.toApprove


                             };
                Lst = result.ToList();
                return Lst;
            }
        }

        public static int UpdateStartDateEndDateFab(string TXT_PO_No, string TXT_Buyer, string TXT_deldate, string TXT_StyleNO, string TXT_Item, string TXT_StartDt, string TXT_EndDt)
        {
            int a = 0;

            try
            {
                SqlParameter[] paramsToStore = new SqlParameter[6];

                paramsToStore[0] = new SqlParameter("@PO_No", SqlDbType.VarChar);
                paramsToStore[0].Size = 30;
                paramsToStore[0].Value = TXT_PO_No.Replace("'", "''");
                paramsToStore[1] = new SqlParameter("@Buyer", SqlDbType.VarChar);
                paramsToStore[1].Size = 50;
                paramsToStore[1].Value = TXT_Buyer.Replace("'", "''");

                paramsToStore[2] = new SqlParameter("@StyleNO", SqlDbType.VarChar);
                paramsToStore[2].Size = 30;
                paramsToStore[2].Value = TXT_StyleNO.Replace("'", "''");
                paramsToStore[3] = new SqlParameter("@Item", SqlDbType.VarChar);
                paramsToStore[3].Size = 150;
                paramsToStore[3].Value = TXT_Item.Replace("'", "''");
                paramsToStore[4] = new SqlParameter("@StartDt", SqlDbType.DateTime);
                if (TXT_StartDt == "01/01/1900")
                {
                    paramsToStore[4].Value = DBNull.Value;
                }
                else
                {
                    paramsToStore[4].Value = Convert.ToDateTime(TXT_StartDt);
                }

                paramsToStore[5] = new SqlParameter("@EndDt", SqlDbType.DateTime);
                if (TXT_EndDt == "01/01/1900")
                {
                    paramsToStore[5].Value = DBNull.Value;
                }
                else
                {
                    paramsToStore[5].Value = Convert.ToDateTime(TXT_EndDt);
                }

                a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "USP_APPROVE_PO_StartDateEndDate_FABRIC", paramsToStore);
            }
            catch (Exception excp)
            {
            }
            return a;

        }

        public static int UpdateStartDateEndDateAcc(string TXT_PO_No, string TXT_Buyer, string TXT_deldate, string TXT_StyleNO, string TXT_Item, string TXT_StartDt, string TXT_EndDt)
        {
            int a = 0;
            try
            {
                SqlParameter[] paramsToStore = new SqlParameter[6];

                paramsToStore[0] = new SqlParameter("@PO_No", SqlDbType.VarChar);
                paramsToStore[0].Size = 30;
                paramsToStore[0].Value = TXT_PO_No.Replace("'", "''");
                paramsToStore[1] = new SqlParameter("@Buyer", SqlDbType.VarChar);
                paramsToStore[1].Size = 50;
                paramsToStore[1].Value = TXT_Buyer.Replace("'", "''");
                paramsToStore[2] = new SqlParameter("@StyleNO", SqlDbType.VarChar);
                paramsToStore[2].Size = 30;
                paramsToStore[2].Value = TXT_StyleNO.Replace("'", "''");
                paramsToStore[3] = new SqlParameter("@Item", SqlDbType.VarChar);
                paramsToStore[3].Size = 150;
                paramsToStore[3].Value = TXT_Item.Replace("'", "''");
                paramsToStore[4] = new SqlParameter("@StartDt", SqlDbType.DateTime);
                if (TXT_StartDt == "01/01/1900")
                {
                    paramsToStore[4].Value = DBNull.Value;
                }
                else
                {
                    paramsToStore[4].Value = Convert.ToDateTime(TXT_StartDt);
                }

                paramsToStore[5] = new SqlParameter("@EndDt", SqlDbType.DateTime);
                if (TXT_EndDt == "01/01/1900")
                {
                    paramsToStore[5].Value = DBNull.Value;
                }
                else
                {
                    paramsToStore[5].Value = Convert.ToDateTime(TXT_EndDt);
                }
                a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "USP_APPROVE_PO_StartEndDate", paramsToStore);
            }
            catch (Exception excp)
            {
            }
            return a;

        }



    }
}




