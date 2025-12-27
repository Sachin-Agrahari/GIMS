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
using System.Data.SqlClient;
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;


namespace DataAccess
{
    public static class PPC
    {
                
        public static List<PPCEntity> BIND_SINGLE_FORM(string compcode)
        {
            List<PPCEntity> Lst = new List<PPCEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {   
                 //var result = rep.USP_BIND_SINGLEFORM_PCD_SMV_EFFC_PRODeNDdt(compcode);
                var result = from p in rep.USP_BIND_SINGLEFORM_PCD_SMV_EFFC_PRODeNDdt(compcode)
                             select new PPCEntity
                             {
                                 buyer = (p.buyer).Replace("MACY`S MERCHANDISING GROUP", "MACY`S MERC..."),
                                 EDP_NUMBER = p.Edp_number,
                                 styleNo = p.styleno,
                                 Description = p.description,
                                 Quantity = p.quantity.ToString(),
                                 Unit = p.Unit,
                                 ExFactoryDate = Convert.ToDateTime(p.ExFactoryDate),
                                 DeliveryDate = Convert.ToDateTime(p.DeliveryDate),
                                 First_Mode = p.first_Mode,
                                 Order_Rec_Date = Convert.ToDateTime(p.Order_Rec_Date),
                                 PCD = Convert.ToDateTime(p.PCD),
                                 SMV = Convert.ToDouble(p.SMV),
                                 MERCHANDISER = p.MERCHANDISER,
                                 PRODMERCHANDISER = p.PRODMERCHANDISER,
                                 KEY_NUMBER = p.key_number,
                                 EDP_WISE_RATE = Convert.ToDouble(p.EDP_WISE_RATE),
                                 Approx = p.Approx,
                                 Fab_Type = p.Fab_Type,
                                 ProdEndDt = Convert.ToDateTime(p.ProdEndDt),
                                 ML_PCD = Convert.ToDateTime(p.ML_PCD),
                                 currency = p.Currency
                             };
                Lst = result.ToList();
                return Lst;
            }
        }

        public static List<PPCEntity> BIND_SINGLE_FORM_FOR_USER(string compcode, string loginName)
        {
            List<PPCEntity> Lst = new List<PPCEntity>();
            List<PPCEntity> LstUser = new List<PPCEntity>();
            Lst = BIND_SINGLE_FORM(compcode);
            var result = from p in Lst
                         where (p.MERCHANDISER == loginName) //|| p.PRODMERCHANDISER == loginName)
                         select new PPCEntity
                         {
                             buyer = p.buyer,
                             EDP_NUMBER = p.EDP_NUMBER,
                             styleNo = p.styleNo,
                             Description = p.Description,
                             Quantity = p.Quantity.ToString(),
                             Unit = p.Unit,
                             ExFactoryDate = Convert.ToDateTime(p.ExFactoryDate),
                             DeliveryDate = Convert.ToDateTime(p.DeliveryDate),
                             First_Mode = p.First_Mode,
                             Order_Rec_Date = Convert.ToDateTime(p.Order_Rec_Date),
                             PCD = Convert.ToDateTime(p.PCD),
                             SMV = Convert.ToDouble(p.SMV),
                             MERCHANDISER = p.MERCHANDISER,
                             PRODMERCHANDISER = p.PRODMERCHANDISER,
                             KEY_NUMBER = p.KEY_NUMBER,
                             EDP_WISE_RATE = p.EDP_WISE_RATE,
                             Approx = p.Approx,
                             Fab_Type = p.Fab_Type
                         };
            LstUser = result.ToList();
            return LstUser;
        }

        public static void UPDATE_SINGLE_FORM(string KeyNo, string EDPNO, string PCD, string SMV, string EFF, string ProdEndDT, string fob_rate,string Approx)
        {
            List<PPCEntity> Lst = new List<PPCEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {

                try
                {
                    SqlParameter[] paramsToStore =  new SqlParameter[8];

                    paramsToStore[0] = new SqlParameter("@key_number", SqlDbType.VarChar);
                    paramsToStore[0].Size = 50;
                    paramsToStore[0].Value = KeyNo;
                    paramsToStore[1] = new SqlParameter("@EDPNO", SqlDbType.VarChar);
                    paramsToStore[1].Size = 50;
                    paramsToStore[1].Value = EDPNO;
                    paramsToStore[2] = new SqlParameter("@PCD", SqlDbType.DateTime);

                    if (PCD == "01/01/1900")
                    {
                        paramsToStore[2].Value = DBNull.Value;
                    }
                    else
                    {
                        paramsToStore[2].Value = Convert.ToDateTime(PCD);
                    }

                    paramsToStore[3] = new SqlParameter("@SMV", SqlDbType.Float);
                    paramsToStore[3].Value = SMV;
                    paramsToStore[4] = new SqlParameter("@EFF", SqlDbType.Float);
                    paramsToStore[4].Value = EFF;
                    paramsToStore[5] = new SqlParameter("@PROD_End_Dt", SqlDbType.DateTime);
                    if (ProdEndDT == "01/01/1900")
                    {
                        paramsToStore[5].Value = DBNull.Value;
                    }
                    else
                    {
                        paramsToStore[5].Value = Convert.ToDateTime(ProdEndDT);
                    }
                    paramsToStore[6] = new SqlParameter("@FOB_RATE", SqlDbType.Float);
                    paramsToStore[6].Value = fob_rate;
                    paramsToStore[7] = new SqlParameter("@Approx", SqlDbType.Int);
                    paramsToStore[7].Value = Approx;

                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "USP_UPDATE_SINGLEFORM_PCD_SMV_EFFC", paramsToStore);
                }
                catch (Exception excp)
                {
                }



                //var result = rep.USP_UPDATE_SINGLEFORM_PCD_SMV_EFFC(KeyNo, EDPNO, Convert.ToDateTime(PCD), Convert.ToDouble(SMV), Convert.ToDouble(EFF), Convert.ToDateTime(ProdEndDT), Convert.ToDouble(fob_rate),Convert .ToInt16 (Approx));

            }
        }

        public static List<PPCEntity> COUNT_SINGLE_FORM_FOR_USER(string compcode, string loginName, bool isAdmin)
        {
            List<PPCEntity> Lst = new List<PPCEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.USP_COUNT_SINGLEFORM_PCD_SMV_EFFC_PRODeNDdt_NEW(compcode, isAdmin, loginName)
                             select new PPCEntity
                             {
                                 PPCCount = Convert.ToInt32(p.PPCCount)
                             };
                Lst = result.ToList();
                return Lst;
            }
        }

        public static List<PPCEntity> BIND_PO_Raised_FORM(string compcode)
        {
            List<PPCEntity> Lst = new List<PPCEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.USP_REQUISITION_Close_Acc_NEW(compcode)
                             select new PPCEntity
                             {
                                 buyer = p.Name,
                                 item = p.Item,
                                 styleNo = p.styleno,
                                 process = p.Process,
                                 Total_Qty = Convert.ToDecimal(p.Requistion_Qty),
                                 RequiRase = Convert.ToDouble(p.Ordered_Qty),
                                 poRaised = Convert.ToDouble(p.po_to_be_made),
                                 buyerid = Convert.ToInt32(p.buyerID),
                                 styleid = Convert.ToInt32(p.StyleID),
                                 typeid = Convert.ToInt32(p.TypeID),
                                 sizeid = Convert.ToInt32(p.SizeID),
                                 colorid = Convert.ToInt32(p.ColorID),
                                 accessoryid = Convert.ToInt32(p.AccessoryID),
                                 unitid = Convert.ToInt32(p.UnitID),
                                 Unit = p.UNITS,
                                 DeliveryDate = Convert.ToDateTime(p.FIRST_DELIVERY_DATE),
                                 reqno = p.req_no


                             };
                Lst = result.ToList();
                return Lst;
            }

        }

        public static List<PPCEntity> BIND_PO_Raised_FAB_FORM(string compcode)
        {
            List<PPCEntity> Lst = new List<PPCEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.USP_REQUISITION_Close_FAB_NEW(compcode)
                             select new PPCEntity
                             {
                                 buyer = p.Name,
                                 item = p.Item,
                                 styleNo = p.styleno,
                                 process = p.process,
                                 Total_Qty = Convert.ToDecimal(p.Requistion_Qty),
                                 RequiRase = Convert.ToDouble(p.Ordered_Qty),
                                 poRaised = Convert.ToDouble(p.po_to_be_made),
                                 buyerid = Convert.ToInt32(p.BuyerID),
                                 styleid = Convert.ToInt32(p.StyleID),
                                 printid = Convert.ToInt32(p.PrintID),
                                 colorid = Convert.ToInt32(p.ColorID),
                                 fabricid = Convert.ToInt32(p.FabricID),
                                 quality = Convert.ToInt32(p.QualityID),
                                 Unit = p.Units,
                                 DeliveryDate = Convert.ToDateTime(p.FIRST_DELIVERY_DATE),
                                 reqno = p.req_no
                             };
                Lst = result.ToList();
                return Lst;
            }

        }




        public static void UPDATE_REQ_FAB_CLOSE(string Req_No, int buyerId, int styleId, int fabricid, int printid, int colorId, int qualityid, int BOM_CLOSE)
        {
            List<PPCEntity> Lst = new List<PPCEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = rep.USP_Update_CLOSE_FABRIC_REQUISITION_New(Req_No, buyerId, fabricid, printid, colorId, qualityid, styleId, BOM_CLOSE);

            }
        }

        public static List<PPCEntity> BIND_REQ_FORM(string compcode)
        {
            List<PPCEntity> Lst = new List<PPCEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.USP_BILL_OF_MATERIAL_ACCESSORY_NEW(compcode)
                             select new PPCEntity
                             {
                                 buyer = p.pname,
                                 item = p.fabdet,
                                 styleNo = p.styleno,
                                 process = p.FAB_ACC_PROCESS,
                                 UOM = p.UOM,
                                 Total_Qty = Convert.ToDecimal(p.TOTAL_QTY),
                                 RequiRase = Convert.ToDouble(p.requirase),
                                 Req_To_Be_Made = Convert.ToDouble(p.Req_To_Be_Made),
                                 //ExFactoryDate = Convert.ToDateTime(p.Req_date),
                                 KEY_NUMBER = p.key_Number,
                                 PURCHASETYPE = p.PURCHASE_TYPE_BOTH,
                                 DeliveryDate = Convert.ToDateTime(p.ExFactoryDate),
                                 //reqno = p.Req_no


                             };
                Lst = result.ToList();
                return Lst;
            }

        }

        public static List<PPCEntity> BIND_REQ_FORM_FAB(string compcode)
        {
            List<PPCEntity> Lst = new List<PPCEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.USP_BILL_OF_MATERIAL_FABRIC_NEW(compcode)
                             select new PPCEntity
                             {
                                 buyer = p.pname,
                                 item = p.fabdet,
                                 styleNo = p.styleno,
                                 process = p.FAB_ACC_PROCESS,
                                 UOM = p.UOM,
                                 Total_Qty = Convert.ToDecimal(p.TOTAL_QTY),
                                 RequiRase = Convert.ToDouble(p.requirase),
                                 Req_To_Be_Made = Convert.ToDouble(p.Req_To_Be_Made),
                                 //ExFactoryDate = Convert.ToDateTime(p.req_date),
                                 DeliveryDate = Convert.ToDateTime(p.ExFactoryDate),
                                 KEY_NUMBER = p.key_Number,
                                 PURCHASETYPE = p.PURCHASE_TYPE_BOTH,
                                 //reqno = p.req_no

                             };
                Lst = result.ToList();
                return Lst;
            }

        }

        public static void UPDATE_PORaise_ACC_CLOSE(string item, string key_no, string UOM, string compcode, string process, int purchasetype, string BOM_CLOSE)
        {
            List<PPCEntity> Lst = new List<PPCEntity>();

            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = rep.USP_CLOSEBOMITEM_FOR_ACC_NEW(item, key_no, UOM, compcode, process, purchasetype, BOM_CLOSE);

            }
        }
        
      
        public static void UPDATE_PORaise_FAB_CLOSE(string item, string key_no, string UOM, string compcode, string process, int purchasetype)
        {
            List<PPCEntity> Lst = new List<PPCEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = rep.USP_CLOSE_BOM_ITEM_FOR_FAB_NEW(item, key_no, UOM, compcode, process, purchasetype);

            }
        }


        public static List<PPCEntity> BIND_Detail_PO_ACC(string Req_No, int BuyerID, int StyleID, int UnitID, int SizeID, int ColorID, int AccessoryID)
        {
            List<PPCEntity> Lst = new List<PPCEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.usp_view_req_Acc_Detail_NEW(Req_No, BuyerID, StyleID, UnitID, SizeID, ColorID, AccessoryID)
                             select new PPCEntity
                             {
                                 ponumber = p.po_no,
                                 po_date = Convert.ToDateTime(p.Po_date),
                                 ordered_qty = Convert.ToDouble(p.ordered_qty),
                                 reqclose = Convert.ToInt32(p.Balance_Qty)

                             };
                Lst = result.ToList();
                return Lst;

            }


        }

        //public static List<PPCEntity> BIND_Detail_PO_FAB(string Req_No, int BuyerID, int FabricID, int PrintID, int ColorID, int QualityID, int Style)
        //{
        //    List<PPCEntity> Lst = new List<PPCEntity>();
        //    using (RichaERPDataContext rep = new RichaERPDataContext())
        //    {
        //        var result = from p in rep.usp_view_req_Fab_Detail_NEW(Req_No, BuyerID, FabricID, PrintID, ColorID, QualityID, Style)
        //                     select new PPCEntity
        //                     {
        //                         ponumber = p.po_no,
        //                         po_date = Convert.ToDateTime(p.Po_date),
        //                         ordered_qty = Convert.ToDouble(p.ordered_qty),
        //                         reqclose = Convert.ToInt32(p.Balance_Qty)

        //                     };
        //        Lst = result.ToList();
        //        return Lst;

        //    }


        //}

        public static void UPDATE_REQ_ACC_CLOSE(string Req_No, int buyerId, int styleId, int unitId, int sizeId, int colorId, int accessoryID, int CloseBom,int TypeId)
        {
            List<PPCEntity> Lst = new List<PPCEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = rep.USP_CLOSE_REQUISITION_Acc_NEW(Req_No, buyerId, styleId, unitId, sizeId, colorId, accessoryID, CloseBom, TypeId);

            }
        }
    }
}

        
    

