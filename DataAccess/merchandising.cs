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


namespace DataAccess
{
    public static class merchandising
    {
        public static List<merchandiseEntity> GetPONumberGrid(string compcode, string loginName)
        {
            List<merchandiseEntity> Lst = new List<merchandiseEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.USP_BIND_PONUMBER_UPDATION(compcode)
                             select new merchandiseEntity
                             {
                                 buyer = p.buyer,
                                 EDP_NUMBER = p.Edp_number,
                                 styleNo = p.styleno,
                                 Description = p.description,
                                 Quantity = p.quantity.ToString(),
                                 Unit = p.Unit,
                                 ExFactoryDate = p.ExFactoryDate,
                                 DeliveryDate = p.DeliveryDate,
                                 First_Mode = p.first_Mode,
                                 Order_Rec_Date = p.Order_Rec_Date,
                                 PCD = p.PCD,
                                 ponumber = p.PoNumber,
                                 MERCHANDISER = p.MERCHANDISER,
                                 PRODMERCHANDISER = p.PRODMERCHANDISER
                             };
                Lst = result.ToList();
                return Lst;
            }

        }

        public static List<merchandiseEntity> GetPONumberGridForUser(string compcode, string loginName)
        {
            List<merchandiseEntity> Lst = new List<merchandiseEntity>();
            List<merchandiseEntity> LstUser = new List<merchandiseEntity>();
            Lst = GetPONumberGrid(compcode, loginName);
            LstUser = Lst.FindAll(p => (p.MERCHANDISER.Equals(loginName)) || (p.PRODMERCHANDISER.Equals(loginName)));
            return LstUser;
        }

        public static void InsertUpdateFebricBOM(string ID, string Fabric, string Print, string Color, string Quality, string Width, string FabricType, string CuttingAvg, bool ToBeProcess, string RequireAt, string DIHDays, string PurchaseType,
                    string SizeBreakUp, string Remark, string ConsUnit, string PurchaseUnit, string GreyWidth, string ProcessType, string ColorReq, string Breakup, string RevisedAvg)
        {
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var query = rep.POFabricIUD(ID, Fabric,Print, Color, Quality, Width, FabricType, CuttingAvg, ToBeProcess, RequireAt, DIHDays, PurchaseType , SizeBreakUp, Remark, ConsUnit,PurchaseUnit,GreyWidth, ProcessType, ColorReq, Breakup,RevisedAvg);


            }
        }

        public static void updatePONumber(string edpNumber,string PONumber)
        {
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var query = rep.USP_UPDATE_PO_NUMBER_NEW(edpNumber, PONumber);
            }
        }

        public static List<merchandiseEntity> CountPOnumberUpdation(string compcode)
        {
            List<merchandiseEntity> Lst = new List<merchandiseEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var query = from p in rep.USP_Count_PONUMBER_UPDATION_NEW(compcode)
                            select new merchandiseEntity { CountPOUpdation = Convert.ToInt32(p.CountpoUpdation) };
                Lst = query.ToList();

            }
            return Lst;

        }

        public static List<merchandiseEntity> BIND_PCD_CONFIRMATION(string compcode)
        {
            List<merchandiseEntity> Lst = new List<merchandiseEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.USP_BIND_PCD_CONFIRMATION_FORM(compcode)
                             select new merchandiseEntity
                             {
                                 buyer = p.buyer,
                                 EDP_NUMBER = p.Edp_number,
                                 styleNo = p.styleno,
                                 Description = p.description,
                                 Quantity = p.quantity.ToString(),
                                 Unit = p.Unit,
                                 ExFactoryDate = p.ExFactoryDate,
                                 DeliveryDate = p.DeliveryDate,
                                 First_Mode = p.first_Mode,
                                 Order_Rec_Date = p.Order_Rec_Date,
                                 PCD = p.PCD,
                                 ponumber = p.PoNumber,
                                 MERCHANDISER = p.MERCHANDISER,
                                 PRODMERCHANDISER = p.PRODMERCHANDISER
                             };
                Lst = result.ToList();
                return Lst;
            }
        }
        public static List<merchandiseEntity> BIND_PCD_CONFIRMATION_FOR_USER(string compcode, string loginName)
        {
            List<merchandiseEntity> Lst = new List<merchandiseEntity>();
            List<merchandiseEntity> LstUser = new List<merchandiseEntity>();
            Lst = BIND_PCD_CONFIRMATION(compcode);
            LstUser = Lst.FindAll(p => (p.MERCHANDISER.Equals(loginName)) || (p.PRODMERCHANDISER.Equals(loginName)));
            return LstUser;
        }

        public static List<merchandiseEntity> BIND_SMV_UPDATION_EMBROIDRYS(string compcode,string Key_Number,string Type)
        {
            merchandiseEntity t = new merchandiseEntity();
            List<merchandiseEntity> Lst = new List<merchandiseEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.USP_BIND_SMV_UPDATION_EMBRODeryLIST(Key_Number,compcode ,Type)
                             select new merchandiseEntity
                             {
                                 ACCESSORYID = p.ID,
                                 ACCESSORY = p.Accessory,
                                 BID = p.BID,
                                 Rate = Convert.ToDouble(p.Rate)
                             };
                Lst = result.ToList();
                return Lst;
            }
        }

        public static List<merchandiseEntity> BIND_SMV_UPDATION(string compcode)
        {
            merchandiseEntity t = new merchandiseEntity();
           
            List<merchandiseEntity> Lst = new List<merchandiseEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.USP_BIND_SMV_UPDATION_NEW1(compcode)
                             select new merchandiseEntity
                             {
                                 buyer = (p.buyer).Replace("MACY`S MERCHANDISING GROUP", "MACY`S MERC..."),
                                 KEY_NUMBER = p.key_number,
                                 styleNo = p.STYLENO,
                                 Description = p.description,
                                 Quantity = p.quantity.ToString(),
                                 Unit = p.Unit,
                                 DtExFactoryDate = Convert .ToDateTime ( p.ExFactoryDate),
                                 DtDeliveryDate = Convert .ToDateTime (p.DeliveryDate),                         
                                 DtOrder_Rec_Date = Convert .ToDateTime (p.Order_Rec_Date),
                                 DtPCD = Convert .ToDateTime (p.PCD),
                                 SMV = p.SMV.ToString(),
                                 MERCHANDISER = p.MERCHANDISER,
                                 PRODMERCHANDISER = p.PRODMERCHANDISER,
                                 SampleSMV = Convert.ToDouble(p.SampleSMV),
                                 CUTTING = p.CUTTING.ToString(),
                                 SEWING = p.SEWING.ToString(),
                                 EMBROIDERY = p.EMBROIDERY.ToString(),
                                 OTHER = p.Other.ToString(),                                 
                                 FINISHING = p.FINISHING.ToString(),
                                 WASHING = p.WASHING.ToString(),
                                 PACKING = p.PACKING.ToString(),
                                 
                                 //IE_Cost = p.IE_Cost.ToString(),
                                 //EFF = p.EFF.ToString()
                             };
                Lst = result.ToList();
                return Lst;
            }
        }

        public static List<merchandiseEntity> BIND_SMV_UPDATION_FOR_USER(string compcode, string loginName)
        {
            List<merchandiseEntity> Lst = new List<merchandiseEntity>();
            List<merchandiseEntity> LstUser = new List<merchandiseEntity>();
            Lst = BIND_SMV_UPDATION(compcode);
            LstUser = Lst.FindAll(p => (p.MERCHANDISER.Equals(loginName)) || (p.PRODMERCHANDISER.Equals(loginName)));
            return LstUser;
        }

        public static void Update_SMV(double SampleSMV, string key_no, double IE_Target, double EFF_Per)
        {
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                rep.usp_update_SMV_On_KeyNo_NEW(SampleSMV, key_no, IE_Target, EFF_Per);                
            }
        }

        public static void Update_SMVAccessory(string key_no,string Accessory,string CompCode,double Rate, string CUserName,string SUserName,string U_CompName)
        {
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                rep.usp_update_SMVAccessory_On_KeyNo_NEW(key_no,Accessory,CompCode,Rate,CUserName,SUserName,U_CompName);

              
            }
        }
    }
}
        

