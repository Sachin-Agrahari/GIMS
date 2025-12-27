using DataAccess;
using EntityClass;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
//using System.Data.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using Vgems_WebApi.Models;

namespace Vgems_WebApi.Controllers
{
    public class ProductionController : ApiController
    {

        BuyerOrder_Data objBuyerOrder = new BuyerOrder_Data();
        Productions objProd = new Productions();
        PTY_MTData objPTY_MT = new PTY_MTData();

        [HttpGet]
        public IList<Line> Get_LineNo(int PoProcessType, string Date, string CompCode)
        {
            //string Date = "";
            // string CompCode = "";

            List<Line> details = new List<Line>();
            DataTable dt = new DataTable();

            string str = string.Empty;                                                                              
            str = " Select L.id LineID,L.[lineNo] ,Sum(P.S1+P.S2+P.S3+P.S4+P.S5+P.S6+P.S7+P.S8+P.S9+P.S10+P.S11+P.S12+P.S13+P.S14+P.S15) Qty  from Production P ";
            str += " inner join [lineNo] L on P.[lineNo]  = L.id  where poProcessType = " + PoProcessType + " and Ch_Ord_dt = '"
                + Date + "' and P.CompCode = '" + CompCode + "'  Group by L.id ,L.[lineNo]  ";


            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            foreach (DataRow dtrow in dt.Rows)
            {
                Line CommonDet = new Line();
                CommonDet.LineID = int.Parse(dtrow["LineID"].ToString());
                CommonDet.LineNo = dtrow["lineNo"].ToString();
                CommonDet.ProdQty = dtrow["Qty"].ToString();
                details.Add(CommonDet);
            }

            return details.ToArray();

        }

        [HttpGet]
        public IList<Style> Get_LineStyle(int PoProcessType, string Date, string CompCode, int LineID)
        {
            List<Style> details = new List<Style>();

            DataTable dt = new DataTable();

            string str = string.Empty;
            str = " Select S.id StyleID,S.STYLENO from Production P inner join Export_Order EO on EO.KEY_NUMBER = P.keyNo ";
            str += " inner join Export_Order_Detail EOD on EOD.EDP_NUMBER = P.edpNo inner join STYLE S on S.id = EOD.STYLE ";
            str += " where P.poProcessType = " + PoProcessType + " and P.Ch_Ord_dt = '" + Date + "'  and P.CompCode = '"
                + CompCode + "' and P.[lineNo] = '" + LineID + "'  Group by S.id,S.STYLENO  Order by S.STYLENO  ";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            foreach (DataRow dtrow in dt.Rows)
            {
                Style CommonDet = new Style();
                CommonDet.StyleID = int.Parse(dtrow["StyleID"].ToString());
                CommonDet.StyleName = dtrow["STYLENO"].ToString();
                details.Add(CommonDet);
            }

            return details.ToArray();

        }

        [HttpGet]
        public IList<Style> Get_Key_Number(int PoProcessType, string Date, string CompCode, int LineID, int StyleId, string Incharge, string QA)
        {
            List<Style> details = new List<Style>();

            DataTable dt = new DataTable();

            string str = string.Empty;
            //str = " Select EO.KEY_NUMBER,Sum(P.S1+P.S2+P.S3+P.S4+P.S5+P.S6+P.S7+P.S8+P.S9+P.S10+P.S11+P.S12+P.S13+P.S14+P.S15) ProdQty  from Production P inner join Export_Order EO on EO.KEY_NUMBER = P.keyNo ";
            //str += " inner join Export_Order_Detail EOD on EOD.EDP_NUMBER = P.edpNo inner join STYLE S on S.id = EOD.STYLE ";
            //str += " where P.poProcessType = " + PoProcessType + " and P.Ch_Ord_dt = '" + Date + "'  and P.CompCode = '"
            //    + CompCode + "' and P.[lineNo] = '" + LineID + "' and EOD.STYLE='" + StyleId + "'  Group by EO.KEY_NUMBER  ";


            str = "Select EO.KEY_NUMBER ";
            str += " ,isnull((Sum(P.S1+P.S2+P.S3+P.S4+P.S5+P.S6+P.S7+P.S8+P.S9+P.S10+P.S11+P.S12+P.S13+P.S14+P.S15)-isnull(Alredy,0)) + isnull(RemBal,0),0) ProdQty";
            str += " from Production P ";
            str += " inner join Export_Order EO on EO.KEY_NUMBER = P.keyNo  ";
            str += " inner join Export_Order_Detail EOD on EOD.EDP_NUMBER = P.edpNo   ";
            str += " inner join STYLE S on S.id = EOD.STYLE    ";
            str += " left join ( 	";
            str += " Select sum(O.Audit_Qty) Alredy,O.LineID,O.Compcode,O.DDate  ";
            str += " from ol_Inspection_Sheet O 		";
            str += " where   O.DDate = '" + Date + "'  and O.CompCode = '" + CompCode + "' and O.LineID = '" + LineID + "' ";
            str += " group by O.LineID,O.Compcode,O.DDate  ";
            str += "  ) I on P.[lineNo]=I.LineID and P.CompCode=I.Compcode and I.DDate=P.Ch_Ord_dt		";
            str += " left join (";
            str += " Select sum(Audit_Qty) RemBal,LineID,Compcode,DDate  ";
            str += " from ol_Inspection_Sheet ";
            str += " where   DDate = '" + Date + "'  and CompCode ='" + CompCode + "' and LineID = '" + LineID + "'  and InchargeName='" + Incharge + "' and QA='" + QA + "'";
            str += " group by LineID,Compcode,DDate  ";
            str += " ) Q on P.[lineNo]=Q.LineID and P.CompCode=Q.Compcode and Q.DDate=P.Ch_Ord_dt	";
            str += " where P.poProcessType =  " + PoProcessType + " and P.Ch_Ord_dt ='" + Date + "'  ";
            str += " and P.CompCode =  '" + CompCode + "' and P.[lineNo] = '" + LineID + "' and EOD.STYLE='" + StyleId + "'   Group by EO.KEY_NUMBER ,Alredy ,RemBal";





            //str = "Select EO.KEY_NUMBER 	,Sum(P.S1+P.S2+P.S3+P.S4+P.S5+P.S6+P.S7+P.S8+P.S9+P.S10+P.S11+P.S12+P.S13+P.S14+P.S15)-Alredy ProdQty";
            //str += " from Production P ";
            //str += " inner join Export_Order EO on EO.KEY_NUMBER = P.keyNo  ";
            //str += " inner join Export_Order_Detail EOD on EOD.EDP_NUMBER = P.edpNo  ";
            //str += " inner join STYLE S on S.id = EOD.STYLE   ";
            //str += " inner join (";
            //str += " Select sum(O.Audit_Qty) Alredy,O.LineID,O.Compcode,O.DDate   from ol_Inspection_Sheet O 		";
            //str += " where   O.DDate = '" + Date + "'  and O.CompCode = '" + CompCode + "' and O.LineID = '" + LineID + "'  group by O.LineID,O.Compcode,O.DDate ";
            //str += " ) I on P.[lineNo]=I.LineID and P.CompCode=I.Compcode and I.DDate=P.Ch_Ord_dt	";
            //str += " where P.poProcessType =  " + PoProcessType + " and P.Ch_Ord_dt ='" + Date + "'   ";
            //str += " and P.CompCode =  '" + CompCode + "' and P.[lineNo] = '" + LineID + "' and EOD.STYLE='" + StyleId + "'  Group by EO.KEY_NUMBER ,Alredy ";


            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            foreach (DataRow dtrow in dt.Rows)
            {
                Style CommonDet = new Style();
                CommonDet.KEY_NUMBER = dtrow["KEY_NUMBER"].ToString();
                CommonDet.ProdQty = dtrow["ProdQty"].ToString();
                details.Add(CommonDet);
            }

            return details.ToArray();

        }

        [HttpGet]
        public IList<Buyer> BindBuyer(string Date, string CompCode)
        {


            List<Buyer> details = new List<Buyer>();
            DataTable dt = new DataTable();

            string str = string.Empty;
            str = " Select EO.BUYER_NAME Id,P.Alias Buyer from EXPORT_ORDER EO";
            str += " Left join PTY_MT P on EO.BUYER_NAME=P.id";
            str += " Left Join ol_Inspection_Sheet O on EO.KEY_NUMBER=O.KeyNumber";
            str += " where O.Compcode='" + CompCode + "' and O.DDate='" + Date + "'";
            str += "  group by EO.BUYER_NAME,P.Alias";


            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            foreach (DataRow dtrow in dt.Rows)
            {
                Buyer CommonDet = new Buyer();

                CommonDet.BuyerID = int.Parse(dtrow["Id"].ToString());
                CommonDet.BuyerName = dtrow["Buyer"].ToString();
                details.Add(CommonDet);
            }

            return details.ToArray();

        }

        [HttpGet]
        public IHttpActionResult GetExportInvNo()
        {
            Productions ld = new Productions();
            var model = ld.GetExportInvNo();

            return Ok(model);
        }


        [HttpGet]
        public IHttpActionResult GetExportInvStyle(string InvNo)
        {
            Productions ld = new Productions();
            var model = ld.GetExportInvStyle(InvNo);

            return Ok(model);
        }

        [HttpGet]
        [ResponseType(typeof(TblProdBalData_Colour))]
        public IHttpActionResult ProdBalStyle(string CompCode, string Process, DateTime Date)
        {
            Productions ld = new Productions();
            List<tblStyle> Prod = new List<tblStyle>();
            if (Date == null)
                Date = DateTime.Now;

            var model = ld.ProdBalStyle(CompCode, Date, Process);

            return Ok(model);
        }
        [HttpGet]
        [ResponseType(typeof(TblProdBalData_Colour))]
        public IHttpActionResult ProdBalFinshingStyle(string CompCode, DateTime Date)
        {
            Productions ld = new Productions();
            List<tblStyle> Prod = new List<tblStyle>();
            if (Date == null)
                Date = DateTime.Now;

            var model = ld.ProdBalFinshingStyle(CompCode, Date);

            return Ok(model);
        }



        [HttpGet]
        [ResponseType(typeof(TblProdBalData_Colour))]
        public IHttpActionResult ProdBalPrint(string CompCode, DateTime Date, string KeyNumber, int Style, int? PrintId, int? ColourId, string Desc, string Process="SEWING")
        {
            Productions ld = new Productions();
            List<tblStyle> Prod = new List<tblStyle>();
            if (Date == null)
                Date = DateTime.Now;

            var model = ld.ProdBalPrint(CompCode, Date, KeyNumber, Style, PrintId, ColourId, Desc, Process);

            return Ok(model);
        }

        [HttpGet]
        [ResponseType(typeof(TblProdBalData_Colour))]
        public IHttpActionResult ProdBalDesc(string CompCode, DateTime Date, string KeyNumber, int Style, int? PrintId, int? ColourId, string Desc, string Process = "SEWING")
        {
            Productions ld = new Productions();
            List<tblStyle> Prod = new List<tblStyle>();
            if (Date == null)
                Date = DateTime.Now;

            var model = ld.ProdBalDesc(CompCode, Date, KeyNumber, Style, PrintId, ColourId, Desc, Process);

            return Ok(model);
        }

        [HttpGet]
        [ResponseType(typeof(TblProdBalData_Colour))]
        public IHttpActionResult ProdBalColour(string CompCode, DateTime Date, string KeyNumber, int Style, int? PrintId, int? ColourId, string Desc, string Process = "SEWING")
        {
            Productions ld = new Productions();
            List<tblStyle> Prod = new List<tblStyle>();
            if (Date == null)
                Date = DateTime.Now;

            var model = ld.ProdBalColour(CompCode, Date, KeyNumber, Style, PrintId, ColourId, Desc, Process);

            return Ok(model);
        }

        [HttpGet]
        public IHttpActionResult GetProductionStyleListData(string compcode, string FromDate, string ToDate, int Type, string Desc, string key_number)
        {
            if (Type == 1)
            {
                // var BuyerOrder_Data = objBuyerOrder.GetOrderDetailByDelivery(CommonModule.ConvertStringToDate(FromDate), CommonModule.ConvertStringToDate(ToDate), 1, 0);
                //if (Desc != "" && Desc != null)
                //    BuyerOrder_Data = BuyerOrder_Data.Where(x => x.DESCRIPTION == Desc);

                var BuyerOrder_Data = (from EO in objBuyerOrder.GetOrderDetailByDelivery(CommonModule.ConvertStringToDate(FromDate), CommonModule.ConvertStringToDate(ToDate), 0, 0, key_number)
                                       group EO by new { EO.PREMISES, EO.KEY_NUMBER, EO.STYLENO, EO.StyleID, EO.BuyerAlias, EO.ShippedStatus, EO.DESCRIPTION, EO.CompCode, EO.Buyer_ID } into g
                                       select new
                                       {
                                           N_CompCode = g.Key.PREMISES,
                                           CompCode = g.Key.CompCode,
                                           Key_Number = g.Key.KEY_NUMBER,
                                           StyleNo = g.Key.STYLENO,
                                           Style = g.Key.StyleID,
                                           StyleDesc = g.Key.ShippedStatus == 1 ? "Ship. date : " + g.Max(x => x.Final_Ship_date).Value.ToString("dd-MMM-yyyy") : "Del. date : " + g.Max(x => x.BUYER_DELIVERY_DATE).Value.ToString("dd-MMM-yyyy"),
                                           BuyerAlias = g.Key.BuyerAlias,
                                           DESCRIPTION = g.Key.DESCRIPTION,
                                           BuyerID = g.Key.Buyer_ID
                                       }).OrderByDescending(x => x.N_CompCode);

                return Ok(BuyerOrder_Data);
            }
            else if (Type == 2)
            {
                var BuyerOrder_Data = (from EO in objBuyerOrder.GetOrderDetailByDelivery(CommonModule.ConvertStringToDate(FromDate), CommonModule.ConvertStringToDate(ToDate), 0, 1, key_number)
                                       where (EO.DESCRIPTION == Desc || Desc == "" || Desc == null)
                                       group EO by new { EO.PREMISES, EO.KEY_NUMBER, EO.STYLENO, EO.StyleID, EO.BuyerAlias, EO.ShippedStatus, EO.DESCRIPTION, EO.CompCode, EO.Buyer_ID } into g
                                       select new
                                       {
                                           N_CompCode = g.Key.PREMISES,
                                           CompCode = g.Key.CompCode,
                                           Key_Number = g.Key.KEY_NUMBER,
                                           StyleNo = g.Key.STYLENO,
                                           Style = g.Key.StyleID,
                                           StyleDesc = g.Key.ShippedStatus == 1 ? "Ship. date : " + g.Max(x => x.Final_Ship_date).Value.ToString("dd-MMM-yyyy") : "Del. date : " + g.Max(x => x.BUYER_DELIVERY_DATE).Value.ToString("dd-MMM-yyyy"),
                                           BuyerAlias = g.Key.BuyerAlias,
                                           DESCRIPTION = g.Key.DESCRIPTION,
                                           BuyerID = g.Key.Buyer_ID
                                       })
                                        .OrderByDescending(x => x.N_CompCode);

                return Ok(BuyerOrder_Data);
            }
            else if (Type == 3)
            {
                // var BuyerOrder_Data = objBuyerOrder.GetOrderDetailByDelivery(CommonModule.ConvertStringToDate(FromDate), CommonModule.ConvertStringToDate(ToDate), 1, 0);
                //if (Desc != "" && Desc != null)
                //    BuyerOrder_Data = BuyerOrder_Data.Where(x => x.DESCRIPTION == Desc);

                //var BuyerOrder_Data = (from EO in objBuyerOrder.GetOrderDetailByDelivery(CommonModule.ConvertStringToDate(FromDate), CommonModule.ConvertStringToDate(ToDate), 1, 0, key_number)
                //                       group EO by new { EO.PREMISES, EO.KEY_NUMBER, EO.FR_Styleno, EO.FR_StyleId, EO.BuyerAlias, EO.ShippedStatus
                //                            , EO.DESCRIPTION, EO.CompCode, EO.Buyer_ID } into g
                //                       select new
                //                       {
                //                           N_CompCode = g.Key.PREMISES,
                //                           CompCode = g.Key.CompCode,
                //                           Key_Number = g.Key.KEY_NUMBER,
                //                           StyleNo = g.Key.FR_Styleno,
                //                           Style = g.Key.FR_StyleId,
                //                           StyleDesc = g.Key.ShippedStatus == 1 ? "Ship. date : " + g.Max(x => x.Final_Ship_date).Value.ToString("dd-MMM-yyyy") : "Del. date : " + g.Max(x => x.BUYER_DELIVERY_DATE).Value.ToString("dd-MMM-yyyy"),
                //                           BuyerAlias = g.Key.BuyerAlias,
                //                           DESCRIPTION = g.Key.DESCRIPTION,
                //                           BuyerID = g.Key.Buyer_ID
                //                       }).OrderByDescending(x => x.N_CompCode);

                var BuyerOrder_Data = (
                                from EO in objBuyerOrder.GetOrderDetailByDelivery(
                                    CommonModule.ConvertStringToDate(FromDate),
                                    CommonModule.ConvertStringToDate(ToDate),
                                    1, 0, key_number
                                )
                                group EO by new
                                {
                                    EO.PREMISES,
                                    EO.KEY_NUMBER,
                                    EO.FR_Styleno,
                                    EO.FR_StyleId,
                                    EO.BuyerAlias,
                                    EO.ShippedStatus,
                                    EO.CompCode,
                                    EO.Buyer_ID
                                } into g
                                select new
                                {
                                    N_CompCode = g.Key.PREMISES,
                                    CompCode = g.Key.CompCode,
                                    Key_Number = g.Key.KEY_NUMBER,
                                    StyleNo = g.Key.FR_Styleno,
                                    Style = g.Key.FR_StyleId,
                                    StyleDesc = g.Key.ShippedStatus == 1
                                        ? "Ship. date : " + g.Max(x => x.Final_Ship_date).Value.ToString("dd-MMM-yyyy")
                                        : "Del. date : " + g.Max(x => x.BUYER_DELIVERY_DATE).Value.ToString("dd-MMM-yyyy"),
                                    BuyerAlias = g.Key.BuyerAlias,
                                    DESCRIPTION = string.Join(", ", g.Select(x => x.DESCRIPTION).Distinct()),
                                    BuyerID = g.Key.Buyer_ID
                                }
                            ).OrderByDescending(x => x.N_CompCode);


                return Ok(BuyerOrder_Data);
            }
            else
            {
                var Prod_Data = objProd.GetProductionStyleList(compcode, FromDate, ToDate, key_number).AsEnumerable().
                               Select(item => new
                               {
                                   N_CompCode = item.Field<string>("N_CompCode"),
                                   //Line_No = item.Field<string>("Line_No"),
                                   Key_Number = item.Field<string>("Key_Number"),
                                   StyleNo = item.Field<string>("StyleNo"),
                                   BuyerAlias = item.Field<string>("Buyer"),
                                   //Qty = item.Field<int>("Qty"),
                                   CompCode = item.Field<string>("CompCode"),
                                   Style = item.Field<int>("Style"),
                                   DESCRIPTION = item.Field<string>("Descr"),
                                   StyleDesc = item.Field<string>("Line_No") + " (Qty " + item.Field<int>("Qty") + ")",
                                   NumColour = item.Field<int>("NumColour"),
                                   BuyerID = item.Field<int>("BuyerID"),
                               });
                if (Desc != "" && Desc != null)
                    Prod_Data = Prod_Data.Where(x => x.DESCRIPTION == Desc);

                return Ok(Prod_Data);
            }


        }

        //[HttpGet]
        //[ResponseType(typeof(tblColour))]
        //public IHttpActionResult CurrentBalanceStyleColour(string CompCode, string Process, string Date, int style)
        //{
        //    Productions ld = new Productions();
        //    List<tblStyle> Prod = new List<tblStyle>();
        //    if (Date == null)
        //        Date = DateTime.Now.ToString("dd-MMM-yyyy");
        //    DataTable DvCurrentBal = objProd.GetProductionEntryTracker(CompCode, Process, "", Date);//.DefaultView;

        //    foreach (DataRow dr in ld.GetCurrentBalance(CompCode, Process, Date).Rows)
        //    {
        //        int Qty = DvCurrentBal.AsEnumerable().Where(row => row.Field<string>("key_Number") == dr["keyNo"].ToString()
        //            && row.Field<int>("style") == Convert.ToInt32(dr["STYLE"].ToString())).Sum(row => row.Field<int>("Qty"));

        //        Prod.Add(new tblStyle
        //        {
        //            id = Convert.ToInt32(dr["STYLE"].ToString()),
        //            Style = dr["StyleNO"].ToString(),
        //            //Select = Convert.ToInt32(dr["STYLE"].ToString()) == ld.GetCurrentPlanStyle(CompCode, LineNo, 0) ? 1 : 0,
        //            KeyNumber = dr["keyNo"].ToString(),
        //            val = CommonModule.ConvertStringToInt(dr["RecordCount"].ToString()),
        //            val2 = Qty,
        //            val3 = CommonModule.ConvertStringToInt(dr["Party"].ToString()),
        //            PartyName = objPTY_MT.GetPartyDetail(CommonModule.ConvertStringToInt(dr["Party"].ToString())).Alias
        //        });
        //    }
        //    //if (Prod == null)
        //    //{
        //    //    return NotFound();
        //    //}
        //    return Ok(Prod);
        //}

    }
}
