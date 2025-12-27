using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace EntityClass
{
 

    public class En_BuyerOrder
    {
        public int ID { get; set; }
        public int BuyerID { get; set; }
        public string Buyer { get; set; }
        public int StyleID { get; set; }
        public string StyleNO { get; set; }
        public int MainStyleId { get; set; }
        public string MainStyleNo { get; set; }
        public string Key_number { get; set; }
        public string Edp_number { get; set; }

        public string Status { get; set; }
        public string AGDesc { get; set; }
        public string Gender { get; set; }
        public string CompCode { get; set; }
        public string Po_Type { get; set; }
        public string PdMerchant { get; set; }
        public string PdMerchant_Mail { get; set; }
        public string ProdMerchant { get; set; }
        public string ProddMerchant_Mail { get; set; }
        public string CancelledWithDate { get; set; }
        public string DelvDateFromTo { get; set; }

        public Nullable<float> FabricLeftOver { get; set; }
        public Nullable<float> AccessortLeftOver { get; set; }



        public Nullable<DateTime> OrderDate { get; set; }
        public Nullable<DateTime> DelvDate { get; set; }
      
        public int TotalQty { get; set; }
        public int Size_type { get; set; }
        public int OrderQty { get; set; }
        public int Projected_Qty { get; set; }
        public int UnShipped_Qty { get; set; }
        public int Shipped_Qty { get; set; }
        public int Cancelled_Qty { get; set; }
        public int LineCount { get; set; }

        public Nullable<float> IE_Target { get; set; }
        public Nullable<float> Sewing_Cost { get; set; }

        public int CutQty { get; set; }
        public int SewingQty { get; set; } 

        public Nullable<float> NetProfit { get; set; }
        public Nullable<float> TBudgetPer { get; set; }
        public Nullable<float> TActualPer { get; set; }

        public string ProdUnit { get; set; }
        public Nullable<DateTime> Plan_FromDate { get; set; }
        public Nullable<DateTime> Plan_ToDate { get; set; }
        public int PlanQty { get; set; }
        public int PlanDays { get; set; }
        public Nullable<float> SMV { get; set; }
        public Nullable<float> Cost_SMV { get; set; }
        public Nullable<float> Cost_IE { get; set; }

        public Nullable<DateTime> Fabric_Closure_Date { get; set; }
        public Nullable<DateTime> Accessory_Closure_Date { get; set; }
        public Nullable<DateTime> Production_Closure_Date { get; set; }
        public Nullable<DateTime> IE_Closure_Date { get; set; }
        public Nullable<DateTime> Final_Closure_Date { get; set; }


        public string type { get; set; }
        public string Description { get; set; }
        public Nullable<float> EDP_WISE_RATE { get; set; }
        public string Currency_Type { get; set; }
        public Nullable<DateTime> FIRST_DELIVERY_DATE { get; set; }
        public Nullable<DateTime> SECOND_DELIVERY_DATE { get; set; }
        public Nullable<DateTime> MinExFact { get; set; }
        public Nullable<DateTime> MaxExFact { get; set; }
        public Nullable<DateTime> Final_Ship_Date { get; set; }
        public string First_mode { get; set; }
        public string Country { get; set; }
        public string Store { get; set; }
        public int SpecSheetID { get; set; }

        public string PoNumber { get; set; }
        public string Fabric { get; set; }
        public string Print { get; set; }
        public string Colour { get; set; }
        public string Quality { get; set; }
        public string Season { get; set; }
        public string Segments { get; set; }
        public string PREMISES { get; set; }
        public string EDP_NO { get; set; }
        [DisplayName("Stop Mail(Budgeting)")]
        public Boolean Stop_MerbudMail { get; set; }
        [DisplayName("Stop Mail(Budgeting) Remarks")]
        public string Stop_MerbudMail_Remarks { get; set; }

        public int ReqAcc_PendingCnt { get; set; }
        public int POAcc_PendingCnt { get; set; }
        public int GrnAcc_PendingCnt { get; set; }
        public int ReqFab_PendingCnt { get; set; }
        public int POFab_PendingCnt { get; set; }
        public int GrnFab_PendingCnt { get; set; }

        public string S1_Name { get; set; }
        public string S2_Name { get; set; }
        public string S3_Name { get; set; }
        public string S4_Name { get; set; }
        public string S5_Name { get; set; }
        public string S6_Name { get; set; }
        public string S7_Name { get; set; }
        public string S8_Name { get; set; }
        public string S9_Name { get; set; }
        public string S10_Name { get; set; }
        public string S11_Name { get; set; }
        public string S12_Name { get; set; }
        public string S13_Name { get; set; }
        public string S14_Name { get; set; }
        public string S15_Name { get; set; }


        public int S1 { get; set; }
        public int S2 { get; set; }
        public int S3 { get; set; }
        public int S4 { get; set; }
        public int S5 { get; set; }
        public int S6 { get; set; }
        public int S7 { get; set; }
        public int S8 { get; set; }
        public int S9 { get; set; }
        public int S10 { get; set; }
        public int S11 { get; set; }
        public int S12 { get; set; }
        public int S13 { get; set; }
        public int S14 { get; set; }
        public int S15 { get; set; }
        public int PO_Confirm { get; set; }

    }


    public class ExcelCopyData
    {
        public int ID { get; set; }
        public string A { get; set; }
        public string B { get; set; }
        public string C { get; set; }
        public string D { get; set; }
        public string E { get; set; }
        public string F { get; set; }
        public string G { get; set; }
        public string H { get; set; }
        public string I { get; set; }
        public string J { get; set; }
        public string K { get; set; }
        public string L { get; set; }
        public string M { get; set; }
        public string N { get; set; }
        public string O { get; set; }
        public string P { get; set; }
        public string Q { get; set; }
        public string R { get; set; }
        public string S { get; set; }
        public string T { get; set; }
        public string U { get; set; }
        public string V { get; set; }
        public string W { get; set; }
        public string X { get; set; }
        public string Y { get; set; }
        public string Z { get; set; }

        public string AA { get; set; }
        public string AB { get; set; }
        public string AC { get; set; }
        public string AD { get; set; }
        public string AE { get; set; }
        public string AF { get; set; }
        public string AG { get; set; }
        public string AH { get; set; }
        public string AI { get; set; }
        public string AJ { get; set; }
        public string AK { get; set; }
        public string AL { get; set; }
        public string AM { get; set; }
        public string AN { get; set; }
        public string AO { get; set; }
        public string AP { get; set; }
        public string AQ { get; set; }
        public string AR { get; set; }
        public string A_S { get; set; }
        public string AT { get; set; }
        public string AU { get; set; }
        public string AV { get; set; }
        public string AW { get; set; }
        public string AX { get; set; }
        public string AY { get; set; }
        public string AZ { get; set; }

        public string BA { get; set; }
        public string BB { get; set; }
        public string BC { get; set; }
        public string BD { get; set; }
        public string BE { get; set; }
        public string BF { get; set; }
        public string BG { get; set; }
        public string BH { get; set; }
        public string BI { get; set; }
        public string BJ { get; set; }
        public string BK { get; set; }
        public string BL { get; set; }
        public string BM { get; set; }
        public string BN { get; set; }
        public string BO { get; set; }
        public string BP { get; set; }
        public string BQ { get; set; }
        public string BR { get; set; }
    }

    public class ManageExalData
    { 
        public string SIZE { get; set; }
        public string AQ { get; set; }
        public string BB { get; set; }
        public string BC { get; set; }
        public string BF { get; set; }
        public string BH { get; set; }
        public string UA { get; set; }
        public string UB { get; set; }
        public string UC { get; set; }
        public string UD { get; set; }
        public string UE { get; set; }
        public string UF { get; set; }
        public string UG { get; set; }
        public string BA { get; set; }
        public string ED { get; set; }

    }

    public class ExcelImportData
    {
        public string Description { get; set; }
        public string Style { get; set; }
        public string Color { get; set; }
        public string FC { get; set; }
        public string Store { get; set; }
        public string Date { get; set; }
        public string Quantity { get; set; }
        public string UserName { get; set; }
    }

    public class PackingListSaveModel
    {
        public string KeyNumber { get; set; }
        public string StyleID { get; set; }
        public string PoNumber { get; set; }
        public Dictionary<string, string> SizeMapping { get; set; }
        public List<PackingListRow> Rows { get; set; }
    }

    public class PackingListRow
    {
        public int RowIndex { get; set; }
        public Dictionary<string, ColumnData> Columns { get; set; }
    }

    public class ColumnData
    {
        public string Value { get; set; }
        public string MainHeader { get; set; }
        public string SubHeader { get; set; }
        public string MappedSize { get; set; }
    }
}