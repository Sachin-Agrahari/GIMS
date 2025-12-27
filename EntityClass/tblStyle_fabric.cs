using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EntityClass
{
    public class tblStyle_fabric
    {
        public int Id { get; set; }
        public Nullable<int> fabric { get; set; }
        public Nullable<int> print { get; set; }
        public Nullable<int> colour { get; set; }
        public Nullable<int> quality { get; set; }
        public string fabric_type { get; set; }
        public Nullable<double> cutting_avg { get; set; }
        public Nullable<bool> fabric_processed { get; set; }
        public string required_for { get; set; }
        public Nullable<double> rate { get; set; }
        public Nullable<double> value { get; set; }
        public Nullable<bool> Size_Break { get; set; }
        public string width { get; set; }
        public Nullable<int> Style_Ref_id { get; set; }
        public Nullable<int> St_Ref_Key_Tag_Id { get; set; }
        public string Edp_Number { get; set; }
        public Nullable<double> sample_avg { get; set; }
        public string approval_req { get; set; }
        public Nullable<System.DateTime> approval_date { get; set; }
        public string purchase_type { get; set; }
        public Nullable<double> cutting_wastage { get; set; }
        public string Fab_Remark { get; set; }
        public string PIC_1 { get; set; }
        public string APP_PIC { get; set; }
        public Nullable<int> Iunit { get; set; }
        public Nullable<int> Punit { get; set; }
        public string greyWidth { get; set; }
        public Nullable<int> process { get; set; }
        public Nullable<int> colReq { get; set; }
        public Nullable<int> printreq { get; set; }
        public Nullable<int> edpBreakup { get; set; }
        public Nullable<double> revised_cutting_avg { get; set; }
        public Nullable<int> Check_data { get; set; }
        public Nullable<System.DateTime> IHDate { get; set; }
        public Nullable<int> Supplier { get; set; }
        public Nullable<int> Edpbreakup1 { get; set; }
        public string Edp_Number1 { get; set; }
        public string Taged { get; set; }
        public string Exclude { get; set; }
        public Nullable<System.DateTime> DTTM { get; set; }
        public string CUserName { get; set; }
        public string SUserName { get; set; }
        public string CompName { get; set; }
        public string CompCode { get; set; }
        public string Approve { get; set; }
        public Nullable<double> Final_Avg { get; set; }
        public Nullable<int> UnitId { get; set; }
        public Nullable<int> GSM { get; set; }
        public Nullable<int> Tube { get; set; }
        public Nullable<int> Count { get; set; }
        public Nullable<decimal> YARNSHEETNO { get; set; }
        public Nullable<bool> REQ_FLAG { get; set; }
        public Nullable<decimal> itemid { get; set; }
        public Nullable<double> avgDup { get; set; }
        public Nullable<int> combo { get; set; }
        public Nullable<int> BRK_FLAG { get; set; }
        public Nullable<int> poGroup { get; set; }
        public Nullable<int> FabricDays { get; set; }
        public Nullable<int> Exclude_TNA { get; set; }
        public string DaysType { get; set; }
        public Nullable<double> b_imp_gsm { get; set; }
        public Nullable<double> b_mrk_wst { get; set; }
        public string b_dlv_trm { get; set; }
        public string b_pmt_trm { get; set; }
        public string b_shp_mod { get; set; }
        public Nullable<bool> b_lin_usd { get; set; }
        public Nullable<System.DateTime> Entry_Dt { get; set; }
        public Nullable<int> Colour_Type { get; set; }
        public Nullable<System.DateTime> PCD { get; set; }
        public Nullable<int> Authorised_By { get; set; }
        public string ProcessCode { get; set; }
        public Nullable<int> New_Process { get; set; }
        public string PP_Flag { get; set; }
        public string PP_Flag_Mail { get; set; }
        public Nullable<System.DateTime> PP_Flag_Mail_Date { get; set; }
        public string FA_Flag { get; set; }
        public string FA_Flag_Mail { get; set; }
        public Nullable<System.DateTime> FA_Flag_Mail_Date { get; set; }
        public string Wk_Flag_Mail { get; set; }
        public Nullable<System.DateTime> Wk_Flag_Mail_Date { get; set; }
        public string PP_Width { get; set; }
        public string FA_Width { get; set; }
        public Nullable<int> Final_UOM { get; set; }
        public Nullable<double> Final_Avg_Mean { get; set; }
        public Nullable<double> Fit_Avg { get; set; }
        public Nullable<double> CPL_pr { get; set; }
        public Nullable<double> PP_Cut_Wastage { get; set; }
        public Nullable<double> PP_CPL_Wastage { get; set; }
        public string Avg_Remarks { get; set; }
        public string Avg_Reason { get; set; }
    }
}