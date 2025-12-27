using CommonLogic;
using EntityClass;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace DataAccess
{
    public class BuyerOrder_Data
    {

        RichaERPDataContext rep = new RichaERPDataContext();
        public List<tblExport_Order_Detail> GetExport_Order_Detail(string KEY_NUMBER)
        {
            DataSet ds = new DataSet();

            string str = "Select * from Export_Order_Detail where Key_Number = '" + KEY_NUMBER + "' ";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            List<tblExport_Order_Detail> _Export_Order_Detail = new List<tblExport_Order_Detail>();

            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                _Export_Order_Detail.Add(new tblExport_Order_Detail
                {
                    KEY_NUMBER = dr["KEY_NUMBER"].ToString(),
                    EDP_NUMBER = dr["EDP_NUMBER"].ToString(),
                    STYLE = CommonModule.ConvertStringToInt(dr["STYLE"].ToString()),
                    PONUMBER = dr["PONUMBER"].ToString(),
                    COUNTRY = CommonModule.ConvertStringToInt(dr["COUNTRY"].ToString()),
                    EXTRA_PER = CommonModule.ConvertStringToFloat(dr["EXTRA_PER"].ToString()),
                    Fabric = CommonModule.ConvertStringToInt(dr["Fabric"].ToString()),
                    PRINT = CommonModule.ConvertStringToInt(dr["PRINT"].ToString()),
                    COLOUR = CommonModule.ConvertStringToInt(dr["COLOUR"].ToString()),
                    QUALITY = CommonModule.ConvertStringToInt(dr["QUALTITY"].ToString()),
                    Quantity = CommonModule.ConvertStringToInt(dr["QUANTITY"].ToString()),
                    TYPE = dr["TYPE"].ToString(),
                    GROUP_NM = dr["GROUP_NM"].ToString(),
                    DESCRIPTION = dr["DESCRIPTION"].ToString(),
                    SMV = CommonModule.ConvertStringToFloat(dr["SMV"].ToString())
                }
                );
            }
            return _Export_Order_Detail;
        }

        public float GetSMV(string KEY_NUMBER, int Style)
        {
            DataSet ds = new DataSet();

            string str = "Select * from Export_Order_Detail where Key_Number = '" + KEY_NUMBER + "' and Style = " + Style;
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            List<tblExport_Order_Detail> _Export_Order_Detail = new List<tblExport_Order_Detail>();

            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                _Export_Order_Detail.Add(new tblExport_Order_Detail
                {
                    KEY_NUMBER = dr["KEY_NUMBER"].ToString(),
                    EDP_NUMBER = dr["EDP_NUMBER"].ToString(),
                    STYLE = CommonModule.ConvertStringToInt(dr["STYLE"].ToString()),
                    PONUMBER = dr["PONUMBER"].ToString(),
                    COUNTRY = CommonModule.ConvertStringToInt(dr["COUNTRY"].ToString()),
                    EXTRA_PER = CommonModule.ConvertStringToFloat(dr["EXTRA_PER"].ToString()),
                    Fabric = CommonModule.ConvertStringToInt(dr["Fabric"].ToString()),
                    PRINT = CommonModule.ConvertStringToInt(dr["PRINT"].ToString()),
                    COLOUR = CommonModule.ConvertStringToInt(dr["COLOUR"].ToString()),
                    QUALITY = CommonModule.ConvertStringToInt(dr["QUALTITY"].ToString()),
                    Quantity = CommonModule.ConvertStringToInt(dr["QUANTITY"].ToString()),
                    TYPE = dr["TYPE"].ToString(),
                    GROUP_NM = dr["GROUP_NM"].ToString(),
                    DESCRIPTION = dr["DESCRIPTION"].ToString(),
                    SMV = CommonModule.ConvertStringToFloat(dr["SMV"].ToString())
                }
                );
            }
            return _Export_Order_Detail.Max(P => P.SMV);
        }

        public En_BuyerOrder GetStyleQtyData(string KEY_NUMBER)
        {
            string MS_LoginName = HttpContext.Current.Session["LoginName"].ToString();
            DataSet ds = new DataSet();

            string str = " Select Buyer.id BuyerID, Buyer.NAME Buyer, EOD.KEY_NUMBER,S.STYLENO,EOD.STYLE StyleID,MS.STYLENO MainStyleNo ,EO.STYLE MainStyleId";
            str += " 	,Sum(SSD.FIRST_QUANTITY) TotalQty ";
            str += "	,Sum(case when isnull(SSD.[STATUS],'') ='Projected' then SSD.FIRST_QUANTITY else 0 end) Projected_Qty ";
            str += "	,Sum(case when isnull(SSD.[STATUS],'') ='Un Shipped' then SSD.FIRST_QUANTITY else 0 end) UnShipped_Qty ";
            str += "	,Sum(case when isnull(SSD.[STATUS],'') ='Cancelled' then SSD.FIRST_QUANTITY else 0 end) Cancelled_Qty ";
            str += " , Isnull(Eo.Stop_MerbudMail,0) Stop_MerbudMail ";
            str += " ,isnull(Eo.Stop_MerbudMail_Remarks,'') Stop_MerbudMail_Remarks  ";
            str += "from EXPORT_ORDER EO  ";
            str += "	Left join Export_Order_Detail EOD on EOD.KEY_NUMBER = Eo.KEY_NUMBER and  EOD.CompCode = Eo.CompCode ";
            str += "	Left join STYLE_SIZE_DELIVERY SSD on SSD.EDP_NUMBER = EOD.EDP_NUMBER  and  SSD.CompCode = EOD.CompCode ";
            str += "	Left join PTY_MT Buyer on Buyer.id = Eo.BUYER_NAME ";
            str += "	Left join STYLE S on S.id = EOD.STYLE ";
            str += "	Left join STYLE MS on MS.id = EO.STYLE ";
            str += "where Eo.KEY_NUMBER = '" + KEY_NUMBER + "' ";
            str += "Group by Buyer.id ,Buyer.NAME,EOD.KEY_NUMBER,S.STYLENO,EOD.STYLE,MS.STYLENO,EO.STYLE, Isnull(Eo.Stop_MerbudMail,0) ,isnull(Eo.Stop_MerbudMail_Remarks,'')  ";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            En_BuyerOrder _buyerorder = new En_BuyerOrder();

            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                _buyerorder = (new En_BuyerOrder
                {
                    Key_number = dr["KEY_NUMBER"].ToString(),
                    BuyerID = Convert.ToInt32(dr["BuyerID"].ToString()),
                    Buyer = dr["Buyer"].ToString(),
                    StyleID = Convert.ToInt32(dr["StyleID"].ToString()),
                    StyleNO = dr["StyleNO"].ToString(),
                    MainStyleNo = dr["MainStyleNo"].ToString(),
                    MainStyleId = Convert.ToInt32(dr["MainStyleId"].ToString()),
                    TotalQty = Convert.ToInt32(dr["TotalQty"].ToString()),
                    Projected_Qty = Convert.ToInt32(dr["Projected_Qty"].ToString()),
                    UnShipped_Qty = Convert.ToInt32(dr["UnShipped_Qty"].ToString()),
                    Cancelled_Qty = Convert.ToInt32(dr["Cancelled_Qty"].ToString()),
                    Stop_MerbudMail = CommonModule.ConvertStringToBoolean(dr["Stop_MerbudMail"].ToString()),
                    Stop_MerbudMail_Remarks = dr["Stop_MerbudMail_Remarks"].ToString()
                });
            }

            return _buyerorder;
        }



        public En_BuyerOrder GetKeyStyleQtyData(string KEY_NUMBER, int? style, int? Colour, int? Print)
        {
            //string MS_LoginName = HttpContext.Current.Session["LoginName"].ToString();
            DataSet ds = new DataSet();

            string str = " Select Buyer.id BuyerID, Buyer.NAME Buyer, EOD.KEY_NUMBER,S.STYLENO,EOD.STYLE StyleID,MS.STYLENO MainStyleNo ,EO.STYLE MainStyleId";
            str += " 	,Sum(SSD.FIRST_QUANTITY) TotalQty ";
            str += "	,Sum(case when isnull(SSD.[STATUS],'') ='Projected' then SSD.FIRST_QUANTITY else 0 end) Projected_Qty ";
            str += "	,Sum(case when isnull(SSD.[STATUS],'') ='Un Shipped' then SSD.FIRST_QUANTITY else 0 end) UnShipped_Qty ";
            str += "	,Sum(case when isnull(SSD.[STATUS],'') ='Cancelled' then SSD.FIRST_QUANTITY else 0 end) Cancelled_Qty ";
            str += "	,Sum(case when isnull(SSD.[STATUS],'') <> 'Cancelled' then SSD.FIRST_QUANTITY else 0 end) OrderQty ";
            str += " , Isnull(Eo.Stop_MerbudMail,0) Stop_MerbudMail ";
            str += " , min(SSD.FIRST_DELIVERY_DATE) MinExFact  ";
            str += " , max(SSD.FIRST_DELIVERY_DATE) MaxExFact ";
            str += " , Eo.Final_Ship_Date  ";
            str += " ,isnull(Eo.Stop_MerbudMail_Remarks,'') Stop_MerbudMail_Remarks,SSD.SIZE_TYPE  ";
            if (Colour != null || Colour != 0)
                str += ",C.Name Colour ";
            if (Print != null || Print != 0)
                str += ",P.Name [Print] ";
            str += "from EXPORT_ORDER EO  ";
            str += "	Left join Export_Order_Detail EOD on EOD.KEY_NUMBER = Eo.KEY_NUMBER and  EOD.CompCode = Eo.CompCode ";
            str += "	Left join STYLE_SIZE_DELIVERY SSD on SSD.EDP_NUMBER = EOD.EDP_NUMBER  and  SSD.CompCode = EOD.CompCode ";
            str += "	Left join PTY_MT Buyer on Buyer.id = Eo.BUYER_NAME ";
            str += "	Left join STYLE S on S.id = EOD.STYLE ";
            str += "	Left join STYLE MS on MS.id = EO.STYLE ";
            str += "	Left join Colour C on C.id = EOD.COLOUR ";
            str += "	Left join [Print] P on P.id = EOD.[PRINT] ";
            str += "where Eo.KEY_NUMBER = '" + KEY_NUMBER + "' ";
            if (style != null || style != 0)
                str += " and EOD.STYLE = '" + style + "' ";

            if (Colour != null && Colour != 0)
                str += " and EOD.COLOUR = '" + Colour + "' ";

            if (Print != null && Print != 0)
                str += " and EOD.[PRINT] = '" + Print + "' ";

            str += "Group by Buyer.id ,Buyer.NAME,EOD.KEY_NUMBER,S.STYLENO,EOD.STYLE,MS.STYLENO,EO.STYLE, Isnull(Eo.Stop_MerbudMail,0) ,isnull(Eo.Stop_MerbudMail_Remarks,''),SSD.SIZE_TYPE ,Final_Ship_Date ";
            if (Colour != null || Colour != 0)
                str += ",C.Name  ";
            if (Print != null || Print != 0)
                str += ",P.Name ";

            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            En_BuyerOrder _buyerorder = new En_BuyerOrder();

            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                _buyerorder = (new En_BuyerOrder
                {
                    Key_number = dr["KEY_NUMBER"].ToString(),
                    BuyerID = Convert.ToInt32(dr["BuyerID"].ToString()),
                    Buyer = dr["Buyer"].ToString(),
                    StyleID = Convert.ToInt32(dr["StyleID"].ToString()),
                    Size_type = Convert.ToInt32(dr["SIZE_TYPE"].ToString()),
                    StyleNO = dr["StyleNO"].ToString(),
                    MainStyleNo = dr["MainStyleNo"].ToString(),
                    MainStyleId = Convert.ToInt32(dr["MainStyleId"].ToString()),
                    TotalQty = Convert.ToInt32(dr["TotalQty"].ToString()),
                    OrderQty = Convert.ToInt32(dr["OrderQty"].ToString()),
                    MinExFact = Convert.ToDateTime(dr["MinExFact"].ToString()),
                    MaxExFact = Convert.ToDateTime(dr["MaxExFact"].ToString()),
                    Final_Ship_Date = dr["Final_Ship_Date"].ToString() == "" ? (DateTime?)null : CommonModule.ConvertStringToDate(dr["Final_Ship_Date"].ToString()),
                    Projected_Qty = Convert.ToInt32(dr["Projected_Qty"].ToString()),
                    UnShipped_Qty = Convert.ToInt32(dr["UnShipped_Qty"].ToString()),
                    Cancelled_Qty = Convert.ToInt32(dr["Cancelled_Qty"].ToString()),
                    Stop_MerbudMail = CommonModule.ConvertStringToBoolean(dr["Stop_MerbudMail"].ToString()),
                    Stop_MerbudMail_Remarks = dr["Stop_MerbudMail_Remarks"].ToString(),
                    Colour = dr["Colour"].ToString(),
                    Print = dr["Print"].ToString()
                });
            }

            return _buyerorder;
        }

        public List<En_BuyerOrder> GetStyleQtyDataList(string KEY_NUMBER)
        {
            ///string MS_LoginName = HttpContext.Current.Session["LoginName"].ToString();
            DataSet ds = new DataSet();

            string str = " Select Buyer.id BuyerID, Buyer.NAME Buyer, EOD.KEY_NUMBER,S.STYLENO,EOD.STYLE StyleID,MS.STYLENO MainStyleNo ,EO.STYLE MainStyleId";
            str += " 	,Sum(SSD.FIRST_QUANTITY) TotalQty ";
            str += "	,Sum(case when isnull(SSD.[STATUS],'') ='Projected' then SSD.FIRST_QUANTITY else 0 end) Projected_Qty ";
            str += "	,Sum(case when isnull(SSD.[STATUS],'') not in ('Shipped','Short Shipped','Cancelled' ,'Projected') then SSD.FIRST_QUANTITY else 0 end) UnShipped_Qty ";
            str += "	,Sum(case when isnull(SSD.[STATUS],'') ='Cancelled' then SSD.FIRST_QUANTITY else 0 end) Cancelled_Qty ";
            str += "	,Sum(case when isnull(SSD.[STATUS],'') in ('Shipped','Short Shipped') then SSD.FIRST_QUANTITY else 0 end) Shipped_Qty ";
            str += "from EXPORT_ORDER EO  ";
            str += "	Left join Export_Order_Detail EOD on EOD.KEY_NUMBER = Eo.KEY_NUMBER and  EOD.CompCode = Eo.CompCode ";
            str += "	Left join STYLE_SIZE_DELIVERY SSD on SSD.EDP_NUMBER = EOD.EDP_NUMBER  and  SSD.CompCode = EOD.CompCode ";
            str += "	Left join PTY_MT Buyer on Buyer.id = Eo.BUYER_NAME ";
            str += "	Left join STYLE S on S.id = EOD.STYLE ";
            str += "	Left join STYLE MS on MS.id = EO.STYLE ";
            str += "where Eo.KEY_NUMBER = '" + KEY_NUMBER + "' ";
            str += "Group by Buyer.id ,Buyer.NAME,EOD.KEY_NUMBER,S.STYLENO,EOD.STYLE,MS.STYLENO,EO.Style ";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);


            List<En_BuyerOrder> _buyerorder = new List<En_BuyerOrder>();
            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                _buyerorder.Add(new En_BuyerOrder
                {
                    BuyerID = Convert.ToInt32(dr["BuyerID"].ToString()),
                    Buyer = dr["Buyer"].ToString(),
                    StyleID = Convert.ToInt32(dr["StyleID"].ToString()),
                    StyleNO = dr["StyleNO"].ToString(),
                    MainStyleNo = dr["MainStyleNo"].ToString(),
                    Key_number = dr["Key_number"].ToString(),
                    TotalQty = Convert.ToInt32(dr["TotalQty"].ToString()),
                    Projected_Qty = Convert.ToInt32(dr["Projected_Qty"].ToString()),
                    UnShipped_Qty = Convert.ToInt32(dr["UnShipped_Qty"].ToString()),
                    Cancelled_Qty = Convert.ToInt32(dr["Cancelled_Qty"].ToString()),
                    Shipped_Qty = Convert.ToInt32(dr["Shipped_Qty"].ToString()),
                });
            }
            return _buyerorder;
        }

        public string UpdateGroupStyle(string Key_Number, string Main_Key_Number)
        {
            string ret = "";
            string str = "";
            try
            {
                str = "Select Count(*) from EXPORT_ORDER where Key_Number='" + Main_Key_Number + "'";

                if (SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString() != "0")
                {
                    str = "update EXPORT_ORDER Set Main_Key_Number='" + Main_Key_Number + "' where KEY_NUMBER = '" + Key_Number + "'";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
                    ret = "Update Successfully";
                }
                else
                    ret = "Key Number Not Exist !";
            }
            catch { }

            return ret.ToString();
        }

        public List<Dictionary<string, object>> GridStyle(string Style, string CustomStyle, string Fabric, string UserId)
        {
            // UserId = HttpContext.Current.Session["UID"].ToString();

            DataTable dt = new DataTable();
            string str = "sp_SelectOnStyleEntering '" + Style + "',0,'" + Fabric + "','" + UserId + "'";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            if (CustomStyle != "" && CustomStyle != null)
            {
                DataView dv = new DataView();
                string Condition = "STYLENO like '" + CustomStyle.Trim() + "%'";

                if (CustomStyle != "")
                {
                    dv = dt.DefaultView;
                    dv.RowFilter = Condition;
                    dt = dv.ToTable();
                }
            }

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


        public string UpdateBuyerStyleInImport(string Key_Number, int? Style, string BuyerStyle, string BuyerDesc)
        {
            string ret = "";
            string str = "";
            try
            {

                str = "update Export_Order_Detail Set Buyer_Style='" + BuyerStyle + "',Buyer_Description='" + BuyerDesc + "' where Key_Number  = '" + Key_Number + "' and STYLE =" + Style;
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            }
            catch { }

            return ret.ToString();
        }

        public string UpdateKey_numberSettings(En_BuyerOrder objBuyerOrder)
        {
            string ret = "";
            string str = "";
            try
            {
                str = "update EXPORT_ORDER Set Stop_MerbudMail=" + (objBuyerOrder.Stop_MerbudMail ? 1 : 0) + ",Stop_MerbudMail_Remarks= '" + objBuyerOrder.Stop_MerbudMail_Remarks.Trim() + "' ";
                str += " where KEY_NUMBER = '" + objBuyerOrder.Key_number + "'";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
                ret = "Update Successfully";
            }
            catch (Exception e)
            {
                ret = e.Message;
            }

            return ret.ToString();
        }
        public En_BuyerOrder GetFR_KeyStyle(string KEY_NUMBER)
        {
            DataSet ds = new DataSet();

            string str = " Select EO.Main_Key_Number,FR_EO.Style";

            str += " from EXPORT_ORDER EO  ";
            str += "	Left join EXPORT_ORDER FR_EO on FR_EO.KEY_NUMBER = Eo.Main_Key_Number   ";
            str += "where Eo.KEY_NUMBER = '" + KEY_NUMBER + "' ";
            str += "Group by  EO.Main_Key_Number,FR_EO.Style  ";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            En_BuyerOrder _buyerorder = new En_BuyerOrder();

            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                _buyerorder = (new En_BuyerOrder
                {
                    StyleID = CommonModule.ConvertStringToInt(dr["Style"].ToString()),
                    Key_number = dr["Main_Key_Number"].ToString()
                });
            }

            return _buyerorder;
        }

        public List<tblSize> GetStyleSize(string KEY_NUMBER, int StyleID)
        {
            DataSet ds = new DataSet();

            string strget = " Select C.* from SIZE_MA S cross apply(";
            strget += "  values  ";
            strget += "  ('S1',S.S1 ), ";
            strget += "  ('S2',S.S2 ), ";
            strget += "  ('S3',S.S3 ), ";
            strget += "  ('S4',S.S4 ), ";
            strget += "  ('S5',S.S5 ), ";
            strget += "  ('S6',S.S6 ), ";
            strget += "  ('S7',S.S7 ), ";
            strget += "  ('S8',S.S8 ), ";
            strget += "  ('S9',S.S9 ), ";
            strget += "  ('S10',S.S10), ";
            strget += "  ('S11',S.S11), ";
            strget += "  ('S12',S.S12),  ";
            strget += "  ('S13',S.S13), ";
            strget += "  ('S14',S.S14), ";
            strget += "  ('S15',S.S15) ";
            strget += "   ) c (SizeRow,Size)  ";
            strget += "  where id =  (Select distinct SSD.SIZE_TYPE from STYLE_SIZE_DELIVERY SSD  ";
            strget += "                     Left Join Export_Order_Detail EOD on SSD.EDP_NUMBER = EOD.EDP_NUMBER ";
            strget += "               where SSD.KEY_NUMBER = '" + KEY_NUMBER + "' and EOD.STYLE = " + StyleID + " and SSD.STATUS <>'Cancelled' ";
            strget += "  ) and C.Size <> '' ";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget);
            List<tblSize> _tblSize = new List<tblSize>();

            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                _tblSize.Add(new tblSize
                {
                    Size = dr["Size"].ToString()
                });
            }

            return _tblSize;
        }

        public DataTable GetFR_StyleReport(int style)
        {
            DataTable dt = new DataTable();

            //string str = " Select FR_KeyNumber into #TempKey from VW_FR_SubStyle where StyleID = " + style;
            //str += " Select Buyer,Key_number,Styleno,FR_KeyNumber,FR_StyleNO, Convert(varchar,MaxExFactoryDate,106) ExFactoryDate,case when ShippedStatus_EOD = 1 then Convert(varchar,Shipped_Date,106) else '' end Shipped_Date " +
            //    ",case when ShippedStatus_EOD = 1 then 'Shipped' else 'UnShipped' end Status , OrderQty, Shipped_Quantity from VW_FR_SubStyle where FR_KeyNumber in (Select FR_KeyNumber from #TempKey) ";

            string str = "  Select Buyer,Key_number,Styleno,Main_Key_Number FR_KeyNumber,Main_Styleno FR_StyleNO, Convert(varchar,MaxExFactoryDate,106) ExFactoryDate ";
            str += ", Convert(varchar, Shipped_Date, 106)  Shipped_Date,case when ShippedStatus = 1 then 'Shipped' else 'UnShipped' end Status, OrderQty, Shipped_Quantity ";
            str += "from VW_FR_SubStyle_New where KeySearch  in (Select Key_number from EXPORT_ORDER where Style = " + style + ")   ";
            str += "Order by ShippedStatus desc, MaxExFactoryDate ";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            return dt;
        }
        public void SetDefaultStyle(string Key_Number, string LoginName)
        {
            string ret = string.Empty;
            string strupdate = "update USER_RIGHT set DefaultKeyNo='" + Key_Number + "' where [User]='" + LoginName + "'";
            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strupdate).ToString();
        }

        //public void SetDefaultStyle(string Key_Number, string LoginName, int val)
        //{
        //    string ret = string.Empty;
        //    string strupdate = "update USER_RIGHT set DefaultKeyNo='" + Key_Number + "' where [User]='" + LoginName + "'";
        //    ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strupdate).ToString();
        //}
        public void NotificationStyle(string Key_Number, int Notification)
        {
            string ret = string.Empty;
            DataTable dtPremises = new DataTable();
            string strupdate = "update EXPORT_ORDER set Notification=" + Notification + " where KEY_NUMBER in (Select Item from dbo.split('" + Key_Number + "',',')) ";
            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strupdate).ToString();


        }


        public En_BuyerOrder GetFR_KeyStyleCost(string KEY_NUMBER)
        {
            DataSet ds = new DataSet();

            En_BuyerOrder _buyerorder = new En_BuyerOrder();

            string str = "  Select * from VW_FR_SubStyle_WithCancel where Key_number in (Select item from dbo.split('" + KEY_NUMBER + "',',')) ";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                _buyerorder.Fabric_Closure_Date = dr["OCR_Fab_Date"].ToString() == "" ? null : (DateTime?)CommonModule.ConvertStringToDate(dr["OCR_Fab_Date"].ToString());
                _buyerorder.Accessory_Closure_Date = dr["OCR_acc_Date"].ToString() == "" ? null : (DateTime?)CommonModule.ConvertStringToDate(dr["OCR_acc_Date"].ToString());
                _buyerorder.Production_Closure_Date = dr["OCR_Prod_Date"].ToString() == "" ? null : (DateTime?)CommonModule.ConvertStringToDate(dr["OCR_Prod_Date"].ToString());
                _buyerorder.IE_Closure_Date = dr["ocr_Sewing_Date"].ToString() == "" ? null : (DateTime?)CommonModule.ConvertStringToDate(dr["ocr_Sewing_Date"].ToString());
                _buyerorder.Final_Ship_Date = dr["Final_Ship_Date"].ToString() == "" ? null : (DateTime?)CommonModule.ConvertStringToDate(dr["Final_Ship_Date"].ToString());

                //_buyerorder.Accessory_Closure_Date = CommonModule.ConvertStringToDate(dr["OCR_acc_Date"].ToString());
                //_buyerorder.Production_Closure_Date = CommonModule.ConvertStringToDate(dr["OCR_Prod_Date"].ToString());
                //_buyerorder.IE_Closure_Date = CommonModule.ConvertStringToDate(dr["ocr_Sewing_Date"].ToString());
                ////_buyerorder.Final_Closure_Date = CommonModule.ConvertStringToDate(dr["OCR_Mail_Auto_date"].ToString());
                //_buyerorder.Final_Ship_Date = CommonModule.ConvertStringToDate(dr["Final_Ship_Date"].ToString());
            }

            str = " Select Count(distinct Line_no) LineCnt from LINKER..IE_Cst_Summary where Key_Number = '" + KEY_NUMBER + "' and Department ='SEWING' and Not Line_no Like '%Fixed%' and Not Line_no Like '%Extra%' ";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                _buyerorder.LineCount = CommonModule.ConvertStringToInt(dr["LineCnt"].ToString());
            }


            str = " sp_SelectSketchData '','','','','" + KEY_NUMBER + "' ";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                _buyerorder.StyleID = CommonModule.ConvertStringToInt(dr["StyleID"].ToString());
                _buyerorder.StyleNO = dr["StyleNO"].ToString();
                _buyerorder.Key_number = dr["Key_number"].ToString();
                _buyerorder.CompCode = dr["P_CompCode"].ToString();
                _buyerorder.Buyer = dr["BuyerAlias"].ToString();
                _buyerorder.Description = dr["long_description"].ToString();
                _buyerorder.BuyerID = CommonModule.ConvertStringToInt(dr["BuyerID"].ToString());

                _buyerorder.OrderQty = CommonModule.ConvertStringToInt(dr["TotalOrderQty"].ToString());
                _buyerorder.UnShipped_Qty = CommonModule.ConvertStringToInt(dr["UnShipped_Quantity"].ToString());
                _buyerorder.UnShipped_Qty = _buyerorder.UnShipped_Qty < 0 ? 0 : _buyerorder.UnShipped_Qty;
                _buyerorder.Cancelled_Qty = CommonModule.ConvertStringToInt(dr["CancelledQty"].ToString());
                _buyerorder.CancelledWithDate = dr["CancelledWithDate"].ToString();
                _buyerorder.Shipped_Qty = CommonModule.ConvertStringToInt(dr["Shipped_Quantity"].ToString());

                _buyerorder.OrderDate = CommonModule.ConvertStringToDate(dr["Order_Date"].ToString());
                _buyerorder.DelvDateFromTo = dr["DDate"].ToString();

                _buyerorder.PREMISES = dr["pREMISES"].ToString();

                _buyerorder.PdMerchant = dr["MERCHANDISER"].ToString();
                _buyerorder.PdMerchant_Mail = dr["MERCHANDISER_MAIL"].ToString();
                _buyerorder.ProdMerchant = dr["ProdMERCHANDISER"].ToString();
                _buyerorder.ProddMerchant_Mail = dr["prodMerchandiser_MAIL"].ToString();

                _buyerorder.PlanQty = CommonModule.ConvertStringToInt(dr["TotalPlanQty"].ToString());
                _buyerorder.PlanDays = CommonModule.ConvertStringToInt(dr["ProdDays"].ToString());
                _buyerorder.SMV = CommonModule.ConvertStringToFloat(dr["SMV"].ToString());
                _buyerorder.IE_Target = CommonModule.ConvertStringToFloat(dr["BUD_IE_Target"].ToString());

                _buyerorder.Gender = dr["Gender"].ToString();


                _buyerorder.SpecSheetID = CommonModule.ConvertStringToInt(dr["SpecSheetID"].ToString());

                _buyerorder.Plan_FromDate = dr["MinPlanDate"].ToString() == "" ? null : (DateTime?)CommonModule.ConvertStringToDate(dr["MinPlanDate"].ToString());//  CommonModule.ConvertStringToDate(dr["MinPlanDate"].ToString());
                _buyerorder.Plan_ToDate = dr["MaxPlanDate"].ToString() == "" ? null : (DateTime?)CommonModule.ConvertStringToDate(dr["MaxPlanDate"].ToString());  //CommonModule.ConvertStringToDate(dr["MaxPlanDate"].ToString());

            }

            str = " OL_SPGetCostDetail '" + KEY_NUMBER + "' ";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                _buyerorder.ReqAcc_PendingCnt = CommonModule.ConvertStringToInt(dr["ReqAcc_Cnt"].ToString());
                _buyerorder.POAcc_PendingCnt = CommonModule.ConvertStringToInt(dr["POAcc_Cnt"].ToString());
                _buyerorder.GrnAcc_PendingCnt = CommonModule.ConvertStringToInt(dr["GrnAcc_Cnt"].ToString());
                _buyerorder.ReqFab_PendingCnt = CommonModule.ConvertStringToInt(dr["ReqFab_Cnt"].ToString());
                _buyerorder.POFab_PendingCnt = CommonModule.ConvertStringToInt(dr["POFab_Cnt"].ToString());
                _buyerorder.GrnFab_PendingCnt = CommonModule.ConvertStringToInt(dr["GrnFab_Cnt"].ToString());
                _buyerorder.Cost_IE = CommonModule.ConvertStringToInt(dr["TotalDayCost"].ToString());
            }

            str = " SP_OrderDetail '" + KEY_NUMBER + "',0 ";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                _buyerorder.TBudgetPer = CommonModule.ConvertStringToFloat(dr["TBudgetPer"].ToString());
                _buyerorder.TActualPer = CommonModule.ConvertStringToFloat(dr["TActualPer"].ToString());
                _buyerorder.NetProfit = CommonModule.ConvertStringToFloat(dr["NetProfit"].ToString());
                _buyerorder.CutQty = CommonModule.ConvertStringToInt(dr["cut_Qty"].ToString());
                _buyerorder.SewingQty = CommonModule.ConvertStringToInt(dr["SewingQty"].ToString());
                _buyerorder.Sewing_Cost = CommonModule.ConvertStringToFloat(dr["Sewing"].ToString());
                _buyerorder.FabricLeftOver = CommonModule.ConvertStringToFloat(dr["LeftOver"].ToString());
                _buyerorder.AccessortLeftOver = CommonModule.ConvertStringToFloat(dr["LeftOverAcc"].ToString());
            }

            return _buyerorder;
        }

        public List<RITREPORT_Status_ForDashBoard> GetOrderDetailByDelivery(DateTime FromDate, DateTime ToDate, int status, int Notification, string key_number)
        {
            var model = (from EO in rep.RITREPORT_Status_ForDashBoards
                         join PR in rep.PREMISEs on EO.PREMISES equals PR.PREMISES
                         where (
                                    (
                                        (EO.ShippedStatus == 1 && (EO.Final_Ship_date >= FromDate.Date && EO.Final_Ship_date <= ToDate.Date) )
                                        ||
                                        (EO.ShippedStatus == 0 && (EO.BUYER_DELIVERY_DATE >= FromDate.Date && EO.BUYER_DELIVERY_DATE <= ToDate.Date) && status != 1)
                                    )
                                    && Notification == 0                                    
                                )
                                ||
                                (
                                    (EO.Notification == 1)// && (EO.Final_Ship_date >= FromDate.Date && EO.Final_Ship_date <= ToDate.Date))
                                     && Notification == 1
                                )                                
                                ||
                                    (EO.KEY_NUMBER == key_number && key_number != "")
                             select new RITREPORT_Status_ForDashBoard
                             {
                                 PREMISES = EO.PREMISES,
                                 KEY_NUMBER = EO.KEY_NUMBER,
                                 STYLENO = EO.STYLENO,
                                 StyleID = EO.StyleID,
                                 BuyerAlias = EO.BuyerAlias,
                                 ShippedStatus = EO.ShippedStatus,
                                 DESCRIPTION = EO.DESCRIPTION,
                                 CompCode = PR.CompCode,
                                 Final_Ship_date = EO.Final_Ship_date,
                                 BUYER_DELIVERY_DATE = EO.BUYER_DELIVERY_DATE,
                                 Buyer_ID = EO.Buyer_ID,

                                 FR_Styleno = EO.FR_Styleno,
                                 FR_StyleId = EO.FR_StyleId
                             }
                         ).ToList();

            return model;
        }

        public List<En_BuyerOrder> GetBuyerPOData(string KEY_NUMBER, int StyleID)
        {
            DataSet ds = new DataSet();

            string strget = " SELECT EXPORT_ORDER.KEY_NUMBER, EXPORT_ORDER.Avg_Rate, EXPORT_ORDER.Currency_Type, PTY_MT.NAME,EXPORT_ORDER_DETAIL.STYLE, ";
            strget += "          EXPORT_ORDER_DETAIL.EDP_NUMBER, EXPORT_ORDER_DETAIL.PONUMBER,EXPORT_ORDER_DETAIL.PO_TYPE, EXPORT_ORDER_DETAIL.QUANTITY, EXPORT_ORDER_DETAIL.DESCRIPTION, ";
            strget += "        COUNTRY.COUNTRY, ";
            strget += "        STYLE_SIZE_DELIVERY.S1, STYLE_SIZE_DELIVERY.S2, STYLE_SIZE_DELIVERY.S3, STYLE_SIZE_DELIVERY.S4, STYLE_SIZE_DELIVERY.S5, STYLE_SIZE_DELIVERY.S6, STYLE_SIZE_DELIVERY.S7, STYLE_SIZE_DELIVERY.S8, STYLE_SIZE_DELIVERY.S9, STYLE_SIZE_DELIVERY.S10, STYLE_SIZE_DELIVERY.FIRST_DELIVERY_DATE, STYLE_SIZE_DELIVERY.FIRST_MODE, STYLE_SIZE_DELIVERY.SECOND_DELIVERY_DATE, STYLE_SIZE_DELIVERY.STATUS, STYLE_SIZE_DELIVERY.S11, STYLE_SIZE_DELIVERY.S12, STYLE_SIZE_DELIVERY.S13, STYLE_SIZE_DELIVERY.S14, STYLE_SIZE_DELIVERY.S15, STYLE_SIZE_DELIVERY.ord_rate, STYLE_SIZE_DELIVERY.BUYER_DELIVERY_DATE,";
            strget += "        STYLE.STYLENO,";
            strget += "        SIZE_MA.size_type, SIZE_MA.S1 S1_Name, SIZE_MA.S2 S2_Name, SIZE_MA.S3 S3_Name, SIZE_MA.S4 S4_Name, SIZE_MA.S5 S5_Name, SIZE_MA.S6 S6_Name, SIZE_MA.S7 S7_Name";
            strget += "     , SIZE_MA.S8 S8_Name, SIZE_MA.S9 S9_Name, SIZE_MA.S10 S10_Name";
            strget += "    , SIZE_MA.s11 S11_Name, SIZE_MA.s12 S12_Name, SIZE_MA.s13 S13_Name, SIZE_MA.s14 S14_Name, SIZE_MA.s15 S15_Name,EXPORT_ORDER_DETAIL.PO_Confirm ";
            strget += "    FROM EXPORT_ORDER";
            strget += "                    ";
            strget += "         LEFT OUTER JOIN EXPORT_ORDER_DETAIL ON";
            strget += "            EXPORT_ORDER.KEY_NUMBER = EXPORT_ORDER_DETAIL.KEY_NUMBER";
            strget += "         LEFT OUTER JOIN PTY_MT PTY_MT ON";
            strget += "            EXPORT_ORDER.BUYER_NAME = PTY_MT.Id";
            strget += "         LEFT OUTER JOIN STYLE_SIZE_DELIVERY STYLE_SIZE_DELIVERY ON";
            strget += "            EXPORT_ORDER_DETAIL.EDP_NUMBER = STYLE_SIZE_DELIVERY.EDP_NUMBER";
            strget += "         LEFT OUTER JOIN STYLE STYLE ON";
            strget += "            EXPORT_ORDER_DETAIL.STYLE = STYLE.id";
            strget += "         LEFT OUTER JOIN COUNTRY COUNTRY ON";
            strget += "            EXPORT_ORDER_DETAIL.COUNTRY = COUNTRY.id";
            strget += "         LEFT OUTER JOIN SIZE_MA SIZE_MA ON";
            strget += "            STYLE_SIZE_DELIVERY.SIZE_TYPE = SIZE_MA.id";
            strget += "    where EXPORT_ORDER.Key_number = '" + KEY_NUMBER + "' and EXPORT_ORDER_DETAIL.Style = " + StyleID;
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget);
            List<En_BuyerOrder> _En_BuyerOrder = new List<En_BuyerOrder>();

            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                _En_BuyerOrder.Add(new En_BuyerOrder
                {
                    Key_number = dr["KEY_NUMBER"].ToString(),
                    EDP_WISE_RATE = CommonModule.ConvertStringToFloat(dr["ord_rate"].ToString()),
                    Currency_Type = dr["Currency_Type"].ToString(),
                    Buyer = dr["NAME"].ToString(),
                    StyleNO = dr["STYLENO"].ToString(),
                    StyleID = CommonModule.ConvertStringToInt(dr["STYLE"].ToString()),
                    Edp_number = dr["EDP_NUMBER"].ToString(),
                    PoNumber = dr["PONUMBER"].ToString(),
                    Po_Type = dr["PO_TYPE"].ToString(),
                    OrderQty = CommonModule.ConvertStringToInt(dr["QUANTITY"].ToString()),
                    Description = dr["DESCRIPTION"].ToString(),
                    FIRST_DELIVERY_DATE = CommonModule.ConvertStringToDate(dr["FIRST_DELIVERY_DATE"].ToString()),
                    SECOND_DELIVERY_DATE = CommonModule.ConvertStringToDate(dr["SECOND_DELIVERY_DATE"].ToString()),
                    First_mode = dr["First_mode"].ToString(),
                    PO_Confirm = CommonModule.ConvertStringToInt(dr["PO_Confirm"].ToString()),

                    S1 = CommonModule.ConvertStringToInt(dr["S1"].ToString()),
                    S2 = CommonModule.ConvertStringToInt(dr["S2"].ToString()),
                    S3 = CommonModule.ConvertStringToInt(dr["S3"].ToString()),
                    S4 = CommonModule.ConvertStringToInt(dr["S4"].ToString()),
                    S5 = CommonModule.ConvertStringToInt(dr["S5"].ToString()),
                    S6 = CommonModule.ConvertStringToInt(dr["S6"].ToString()),
                    S7 = CommonModule.ConvertStringToInt(dr["S7"].ToString()),
                    S8 = CommonModule.ConvertStringToInt(dr["S8"].ToString()),
                    S9 = CommonModule.ConvertStringToInt(dr["S9"].ToString()),
                    S10 = CommonModule.ConvertStringToInt(dr["S10"].ToString()),
                    S11 = CommonModule.ConvertStringToInt(dr["S11"].ToString()),
                    S12 = CommonModule.ConvertStringToInt(dr["S12"].ToString()),
                    S13 = CommonModule.ConvertStringToInt(dr["S13"].ToString()),
                    S14 = CommonModule.ConvertStringToInt(dr["S14"].ToString()),
                    S15 = CommonModule.ConvertStringToInt(dr["S15"].ToString()),

                    S1_Name = dr["S1_Name"].ToString(),
                    S2_Name = dr["S2_Name"].ToString(),
                    S3_Name = dr["S3_Name"].ToString(),
                    S4_Name = dr["S4_Name"].ToString(),
                    S5_Name = dr["S5_Name"].ToString(),
                    S6_Name = dr["S6_Name"].ToString(),
                    S7_Name = dr["S7_Name"].ToString(),
                    S8_Name = dr["S8_Name"].ToString(),
                    S9_Name = dr["S9_Name"].ToString(),
                    S10_Name = dr["S10_Name"].ToString(),
                    S11_Name = dr["S11_Name"].ToString(),
                    S12_Name = dr["S12_Name"].ToString(),
                    S13_Name = dr["S13_Name"].ToString(),
                    S14_Name = dr["S14_Name"].ToString(),
                    S15_Name = dr["S15_Name"].ToString(),

                });
            }

            return _En_BuyerOrder;
        }

        public void GetBuyerPOData(En_BuyerOrder objBuyerOrder, string user)
        {
            string strget = " update EXPORT_ORDER_Detail Set PO_Confirm=1,PO_Confirm_DTTM=Getdate(),PO_Confirm_USER='" + user + "' where EDP_NUMBER = '" + objBuyerOrder.Edp_number + "' ";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget);
        }

        public List<Dictionary<string, object>> GetStyleLeftOverData(string KeyNumber, string MatType)
        {
            DataTable dt = new DataTable();
            string str = " [sp_SelectFabAccStatus_Test] '" + KeyNumber + "',4,'" + MatType + "','','','','' ";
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

        public List<Dictionary<string, object>> GetStyleLeftOverParty(string KeyNumber, string MatType, string MatID, string AccType, string Size, string colour, string print, string Quality, string process)
        {
            DataTable dt = new DataTable();
            string str = "";
            if (MatType == "A")
                str = " Select Vendor from IssueA where Key_number ='" + KeyNumber + "' and Accessory ='" + MatID + "' and [Type] ='" + AccType + "' and Size ='" + Size + "' and Colour ='" + colour + "' ";
            else
                str = " Select Vendor from IssueF where Key_number ='" + KeyNumber + "' and Fabric ='" + MatID + "' and [Print] ='"
                    + print + "' and Colour ='" + colour + "' and Quality =   '" + Quality
                    + "' and case when isnull(ProcessWF,'') = '' then Process  else ProcessWF end =  '" + process + "'";

            str = " Select '0' as 'id','- Select -' as Party Union select id,Alias as Party from PTY_MT where isnull(UnitInHouse,0)=1 and id in (" + str + ") and isnull([TYPE],'')<>'NOT IN USE'   ";
            str += "  order by Party asc";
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

        public void SaveActLeftover(List<En_BOM> List_BOM, string User)
        {
            foreach (var ObjBOM in List_BOM)
            {
                string str = "";
                if (ObjBOM.MatType == "A")
                {

                    if ((ObjBOM.ActLeftOver != "" && ObjBOM.ActLeftOver != "0") || ObjBOM.Mat_Remarks != "")
                    {
                        str = " update Ol_OrderSpecification Set  ActLeftOver='" + (ObjBOM.ActLeftOver == "" ? "0" : ObjBOM.ActLeftOver) + "',Mat_Remarks='" + ObjBOM.Mat_Remarks + "' where id = " + ObjBOM.BOM_id;
                        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

                        str = " update Grn_acc set ActLeftOver = '" + (ObjBOM.ActLeftOver == "" ? "0" : ObjBOM.ActLeftOver) + "',ActLeftOver_User='" + User + "',ActLeftOver_DTTM=getdate(),Mat_Remarks='" + ObjBOM.Mat_Remarks
                            + "' where Key_NUmber = '" + ObjBOM.Key_number + "' and Accessory = " + ObjBOM.Accessory + " ";
                        str += " and [Type] = " + ObjBOM.Type + " and [Size] = " + ObjBOM.Size + " and [Colour] = " + ObjBOM.ColourId + "  ";
                    }
                    else
                    {
                        str = " update Grn_acc set ActLeftOver =  null,ActLeftOver_User='" + User + "',ActLeftOver_DTTM=getdate() where Key_NUmber = '" + ObjBOM.Key_number + "' and Accessory = " + ObjBOM.Accessory + " ";
                        str += " and [Type] = " + ObjBOM.Type + " and [Size] = " + ObjBOM.Size + " and [Colour] = " + ObjBOM.ColourId + "  ";
                    }
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);



                }
                else
                {

                    if ((ObjBOM.ActLeftOver != "" && ObjBOM.ActLeftOver != "0") || ObjBOM.Mat_Remarks != "")
                    {
                        str = " update Ol_OrderSpecification Set  ActLeftOver='" + (ObjBOM.ActLeftOver == "" ? "0" : ObjBOM.ActLeftOver) + "',Mat_Remarks='" + ObjBOM.Mat_Remarks + "' where id = " + ObjBOM.BOM_id;
                        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

                        str = " update Grn_Fab set ActLeftOver = '" + (ObjBOM.ActLeftOver == "" ? "0" : ObjBOM.ActLeftOver) + "',ActLeftOver_User='" + User + "',ActLeftOver_DTTM=getdate(),Mat_Remarks='" + ObjBOM.Mat_Remarks
                            + "'  where Key_NUmber = '" + ObjBOM.Key_number + "' and Fabric = " + ObjBOM.FabricId + " ";
                        str += " and [Print] = " + ObjBOM.PrintId + " and [Colour] = " + ObjBOM.ColourId + " and [Quality] = " + ObjBOM.QualityID + "  ";
                        str += " and case when isnull(ProcessWF,'') = '' then Process else ProcessWF end = '" + ObjBOM.Process + "'";
                    }
                    else
                    {
                        str = " update Grn_Fab set ActLeftOver =null where Key_NUmber = '" + ObjBOM.Key_number + "' and Fabric = " + ObjBOM.FabricId + " ";
                        str += " and [Print] = " + ObjBOM.PrintId + " and [Colour] = " + ObjBOM.ColourId + " and [Quality] = " + ObjBOM.QualityID + "  ";
                        str += " and case when isnull(ProcessWF,'') = '' then Process else ProcessWF end = '" + ObjBOM.Process + "'";
                    }
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

                }
            }


        }

        public List<Dictionary<string, object>> GetStyleLeftOverClosing(string UserID, int ViewAll, string MatType, int ShippedOnly)
        {
            DataTable dt = new DataTable();
            string str = "";

            str = " SP_LeftOver_Closing " + UserID + "," + ViewAll + ",0,'" + MatType + "','" + ShippedOnly + "'";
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

        public List<Dictionary<string, object>> SP_CutAvg_Closing(string CompCode)
        {
            DataTable dt = new DataTable();
            string str = "";

            str = " SP_CutAvg_Closing '" + CompCode + "'";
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

        public void SaveMatSplit(List<En_BOM> List_BOM, string User)
        {

        }

        public List<style_specsheet_Color> StyleColourWiseList(string keyNumber)
        {
            var StyleColours = rep.style_specsheet_Colors.Where(x => x.Key_Number == keyNumber).ToList();

            return StyleColours;
        }

        public List<Dictionary<string, object>> LogHistory(string FromDate, string ToDate, string ReportType, string SubGroup, string BuyerId, string StyleId, string KeyNumber)
        {
            // UserId = HttpContext.Current.Session["UID"].ToString();

            DataTable dt = new DataTable();
            string str = "OL_LogHistory '" + FromDate + "','" + ToDate + "','" + SubGroup + "','','" + BuyerId + "','" + StyleId + "','" + KeyNumber + "'";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            DataView dv = new DataView();
            dv = dt.DefaultView;
            dt = dv.ToTable();


            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            foreach (DataRow dr in dt.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    //List<DataTable> result = dt.AsEnumerable()
                    //  .Where(w => (w.Field<int>("TranNo") == CommonModule.ConvertStringToInt(dr["TranNo"].ToString())) && (w.Field<string>("EDP_NUMBER") == dr["EDP_NUMBER"].ToString()))
                    //  .GroupBy(x => new { TranNo = x.Field<int>("TranNo"), EDP_NUMBER = x.Field<string>("EDP_NUMBER") } )
                    //  .Select(grp => grp.CopyToDataTable())
                    //  .ToList();

                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
            return rows;
        }

        string Constr = ConfigurationManager.ConnectionStrings["Connectionstring"].ConnectionString;

        #region StyleUpdate
        public string UpdateNewStyle(En_BuyerOrder UpdateStyle)
        {
            SqlParameter[] param = new SqlParameter[6];
            param[0] = new SqlParameter("@Action", "UpdateStyle");
            param[1] = new SqlParameter("@BuyerID", UpdateStyle.BuyerID);
            param[2] = new SqlParameter("@OldStyle", UpdateStyle.MainStyleId);
            param[3] = new SqlParameter("@KeyNumber", UpdateStyle.Key_number);
            param[4] = new SqlParameter("@NewStyle", UpdateStyle.StyleID);
            param[5] = new SqlParameter("@ReturnValue", SqlDbType.VarChar, 100);
            param[5].Direction = ParameterDirection.Output;
            int r = SqlHelper.ExecuteNonQuery(Constr, CommandType.StoredProcedure, "Proc_UpdateStyle", param);
            string result = param[5].Value.ToString();
            return result;
        }
        #endregion StyleUpdate



        #region ShowExcelCopyData
        public int ManageCopyExcelData(List<ExcelCopyData> ExcelCopyData)
        {
            var ExcelData = SqlData.ToDataTable(ExcelCopyData);
            SqlParameter[] param = new SqlParameter[4];
            param[0] = new SqlParameter("@Action", "ManageExcelCopyData");
            param[1] = new SqlParameter("@UserName", HttpContext.Current.Session["LoginName"]?.ToString());
            param[2] = new SqlParameter("@TypeTableExportCopyData", ExcelData);
            param[3] = new SqlParameter("@Style", ExcelCopyData[2].A);
            int r = SqlHelper.ExecuteNonQuery(Constr, CommandType.StoredProcedure, "Proc_ExcelExportCopyData", param);
            return r;
        }


        public int ManageSizeScaleExalData(List<ManageExalData> SizeScaleData)
        {
            var ExcelData = SqlData.ToDataTable(SizeScaleData);
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@Action", "ManageSizeScalesData");
            param[1] = new SqlParameter("@SizeScaleData", ExcelData);
            param[2] = new SqlParameter("@UserName", HttpContext.Current.Session["LoginName"].ToString());
            int r = SqlHelper.ExecuteNonQuery(Constr, CommandType.StoredProcedure, "Proc_ExcelExportCopyData", param);
            return r;
        }

        public int ManageFinalExcelData(List<En_BuyerOrder> ExcelCopydata, string UserName)
        {
            int r = 0;
            foreach (var item in ExcelCopydata)
            {
                SqlParameter[] param = new SqlParameter[34];
                param[0] = new SqlParameter("@Action", "ManageFinalExcelData");
                param[1] = new SqlParameter("@S1", item.S1_Name);
                param[2] = new SqlParameter("@S2", item.S2_Name);
                param[3] = new SqlParameter("@S3", item.S3_Name);
                param[4] = new SqlParameter("@S4", item.S4_Name);
                param[5] = new SqlParameter("@S5", item.S5_Name);
                param[6] = new SqlParameter("@S6", item.S6_Name);
                param[7] = new SqlParameter("@S7", item.S7_Name);
                param[8] = new SqlParameter("@S8", item.S8_Name);
                param[9] = new SqlParameter("@S9", item.S9_Name);
                param[10] = new SqlParameter("@S10", item.S10_Name);
                param[11] = new SqlParameter("@S11", item.S11_Name);
                param[12] = new SqlParameter("@S12", item.S12_Name);
                param[13] = new SqlParameter("@S13", item.S13_Name);
                param[14] = new SqlParameter("@S14", item.S14_Name);
                param[15] = new SqlParameter("@S15", item.S15_Name);
                param[16] = new SqlParameter("@SizeQty1", item.S1);
                param[17] = new SqlParameter("@SizeQty2", item.S2);
                param[18] = new SqlParameter("@SizeQty3", item.S3);
                param[19] = new SqlParameter("@SizeQty4", item.S4);
                param[20] = new SqlParameter("@SizeQty5", item.S5);
                param[21] = new SqlParameter("@SizeQty6", item.S6);
                param[22] = new SqlParameter("@SizeQty7", item.S7);
                param[23] = new SqlParameter("@SizeQty8", item.S8);
                param[24] = new SqlParameter("@SizeQty9", item.S9);
                param[25] = new SqlParameter("@SizeQty10", item.S10);
                param[26] = new SqlParameter("@SizeQty11", item.S11);
                param[27] = new SqlParameter("@SizeQty12", item.S12);
                param[28] = new SqlParameter("@SizeQty13", item.S13);
                param[29] = new SqlParameter("@SizeQty14", item.S14);
                param[30] = new SqlParameter("@SizeQty15", item.S15);
                param[31] = new SqlParameter("@Color", item.Colour);
                param[32] = new SqlParameter("@Style", item.StyleNO);
                param[33] = new SqlParameter("@UserName", UserName);
                r += SqlHelper.ExecuteNonQuery(Constr, CommandType.StoredProcedure, "Proc_ExcelExportCopyData", param);
            }
            return r;
        }


        public DataSet GetExcelFilterData(string Styles)
        {
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@Action", "GetExcelFilterData");
            param[1] = new SqlParameter("@UserName", HttpContext.Current.Session["LoginName"]?.ToString());
            param[2] = new SqlParameter("@Style", Styles);
            DataSet ds = SqlHelper.ExecuteDataset(Constr, CommandType.StoredProcedure, "Proc_ExcelExportCopyData", param);
            return ds;
        }


        #endregion ShowExcelCopyData

        #region ImportExcelData

        public int ManageImportExcelData(List<ExcelImportData> ExcelImportData)
        {
            var UserName = HttpContext.Current.Session["LoginName"]?.ToString();
            var ExcelData = SqlData.ToDataTable(ExcelImportData);
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@Action", "ImportExcelData");
            param[1] = new SqlParameter("@ImportExcelData", ExcelData);
            param[2] = new SqlParameter("@UserName", UserName);
            int r = SqlHelper.ExecuteNonQuery(Constr, CommandType.StoredProcedure, "Proc_ExcelExportCopyData", param);
            return r;
        }


        #endregion ImportExcelData

        #region GetBuyerData

        public DataTable GetBuyerStyleFabric(string BuyerID, string StyleID, string KeyNo)
        {
            DataTable dt = new DataTable();
            string str = "  SELECT F.FABRIC DataText ,F.id DataValue FROM   Export_Order_Detail EOD  ";
            str += "  inner join Ol_Material_Requirement OMR on OMR.Edp_Number = EOD.EDP_NUMBER and OMR.MatType ='F'  ";
            str += " Left join FABRIC F on F.id = OMR.Fabric ";
            str += " where   EOD.STYLE = " + StyleID + "    AND EOD.KEY_NUMBER = '" + KeyNo + "'  ";
            str += " Group by F.FABRIC ,F.id     ";
            str += " Order by F.FABRIC";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            return dt;
        }

        public DataTable GetBuyerStyleColor(string BuyerID, string StyleID, string KeyNo, string FabricId)
        {
            DataTable dt = new DataTable();

            string str = "  SELECT C.[Name] DataText ,C.id DataValue FROM   Export_Order_Detail EOD ";
            str += " inner join Ol_Material_Requirement OMR on OMR.Edp_Number = EOD.EDP_NUMBER  ";
            str += " Left join COLOUR C on C.id = OMR.COLOUR ";
            str += " where   EOD.STYLE = " + StyleID + "    AND EOD.KEY_NUMBER = '" + KeyNo + "'  AND EOD.Fabric = " + FabricId + "  ";
            str += " Group by C.[Name] ,C.id     ";
            str += " Order by C.[Name]";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            return dt;
        }

        public DataTable GetBuyerStylePrint(string BuyerID, string StyleID, string KeyNo, string FabricId, string ColorId)
        {
            DataTable dt = new DataTable();
            string str = "  SELECT P.[Name] DataText ,P.id DataValue FROM   Export_Order_Detail EOD ";
            str += " inner join Ol_Material_Requirement OMR on OMR.Edp_Number = EOD.EDP_NUMBER  ";
            str += " Left join [PRINT] P on P.id = OMR.[PRINT] ";
            str += " where   EOD.STYLE = " + StyleID + "  AND EOD.KEY_NUMBER = '" + KeyNo + "'  AND EOD.Fabric = " + FabricId + " AND EOD.COLOUR = " + ColorId + "  ";
            str += " Group by P.[Name] ,P.id     ";
            str += " Order by P.[Name]";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            return dt;
        }


        public DataTable GetBuyerStyleQuality(string BuyerID, string StyleID, string KeyNo, string FabricId, string ColorId, string PrintId)
        {
            DataTable dt = new DataTable();
            string str = "  SELECT Q.QUALITY DataText ,Q.id DataValue   FROM   Export_Order_Detail EOD ";
            str += " inner join Ol_Material_Requirement OMR on OMR.Edp_Number = EOD.EDP_NUMBER  ";
            str += " Left join QUALITY Q on Q.id = OMR.QUALITY ";
            str += " where   EOD.STYLE = " + StyleID + "   AND EOD.KEY_NUMBER = '" + KeyNo + "'  AND EOD.Fabric = " + FabricId + " AND EOD.COLOUR = " + ColorId + " AND EOD.[PRINT] = " + PrintId + "  ";
            str += " Group by Q.QUALITY ,Q.id     ";
            str += " Order by Q.QUALITY";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            return dt;
        }

        public DataTable GetBuyerStyleGRN(string StyleID, string FabricId, string ColorId, string PrintId, string QualityId)
        {
            string str = "";
            if ((FabricId == "0" || FabricId == ""|| FabricId == null))
            {
                str = "  Select gf.Grn_no from grn_fab gf Inner join bale_detail B on B.grn_no = gf.Grn_no Left join EXPORT_ORDER EO on gf.Key_Number = EO.KEY_NUMBER where EO.ShippedStatus = 0 and gf.Style =" + StyleID + " Group by  gf.Grn_no Order by   gf.Grn_no ";
            }
            else
            {
                str = "  Select gf.Grn_no from grn_fab gf Inner join bale_detail B on B.grn_no = gf.Grn_no Left join EXPORT_ORDER EO on gf.Key_Number = EO.KEY_NUMBER where EO.ShippedStatus = 0 and gf.Fabric =" + FabricId;
                if (ColorId != "" && ColorId != null)
                    str += "  and gf.Colour =" + ColorId;
                if (PrintId != "" && PrintId != null)
                    str += " and gf.[Print] =" + PrintId;
                if (QualityId != "" && QualityId != null)
                    str += " and gf.quality =" + QualityId;
                str += " Group by  gf.Grn_no Order by   gf.Grn_no ";
            }
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            return dt;
        }

        #endregion GetBuyerData

        #region Export Order Packing list
        public DataTable GetSystemSizesByStyleID(string styleID)
        {

            DataTable dt = new DataTable();
            string query = $@"
                     SELECT 
                         M.S1, M.S2, M.S3, M.S4, M.S5, M.S6,
                         M.S7, M.S8, M.S9, M.S10, M.S11, M.S12,
                         M.S13, M.S14, M.S15
                     FROM VW_FR_SubStyle s
                     JOIN Export_Order_Detail e 
                         ON s.Key_number = e.KEY_NUMBER
                         AND S.StyleID = E.STYLE
                     JOIN STYLE_SIZE_DELIVERY d 
                         ON e.KEY_NUMBER = d.KEY_NUMBER 
                         AND e.EDP_NUMBER = d.EDP_NUMBER
                     JOIN SIZE_MA m 
                         ON d.SIZE_TYPE = m.id
                     WHERE s.StyleID = '{styleID}'
                     GROUP BY  M.S1, M.S2, M.S3, M.S4, M.S5, M.S6,
                         M.S7, M.S8, M.S9, M.S10, M.S11, M.S12,
                         M.S13, M.S14, M.S15";

            using (SqlConnection conn = new SqlConnection(Constr))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataAdapter Da = new SqlDataAdapter(cmd))
                    {
                        Da.Fill(dt);
                    }
                }
            }

            return dt;
        }

        public DataTable BindPoNumber(string styleID)
        {

            DataTable dt = new DataTable();
            string query = $@"select distinct PONUMBER from Export_Order_Detail where style = '{styleID}' ";

            using (SqlConnection conn = new SqlConnection(Constr))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataAdapter Da = new SqlDataAdapter(cmd))
                    {
                        Da.Fill(dt);
                    }
                }
            }

            return dt;
        }


        public bool SaveOrUpdateExportOrderPackingList(PackingListSaveModel Entity)
        {
            string LoginName = HttpContext.Current.Session["LoginName"]?.ToString() ?? "System";

            try
            {
                using (SqlConnection conn = new SqlConnection(Constr))
                {
                    conn.Open();
                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            string createdBy = LoginName;
                            DateTime createdDate = DateTime.Now;

                            string CheckQuery = $@"
                                SELECT COUNT(*) FROM Export_Order_PackegingList
                                WHERE StyleID = '{Entity.StyleID}'
                                AND Po_Number = '{Entity.PoNumber}'";

                            int rowCount = 0;
                            using (SqlCommand checkCmd = new SqlCommand(CheckQuery, conn, transaction))
                            {
                                rowCount = (int)checkCmd.ExecuteScalar();
                            }

                            if (rowCount > 0)
                            {
                                string FetchQuery = $@"
                                    SELECT TOP 1 CreatedBy, CreatedDate 
                                    FROM Export_Order_PackegingList
                                    WHERE StyleID = '{Entity.StyleID}'
                                    AND Po_Number = '{Entity.PoNumber}'";

                                using (SqlCommand fetchCmd = new SqlCommand(FetchQuery, conn, transaction))
                                {
                                    using (SqlDataReader reader = fetchCmd.ExecuteReader())
                                    {
                                        if (reader.Read())
                                        {
                                            createdBy = reader["CreatedBy"]?.ToString() ?? LoginName;
                                            createdDate = reader["CreatedDate"] != DBNull.Value ?
                                                Convert.ToDateTime(reader["CreatedDate"]) : DateTime.Now;
                                        }
                                    }
                                }

                                string DeleteQuery = $@"
                                    DELETE FROM Export_Order_PackegingList
                                    WHERE StyleID = '{Entity.StyleID}'
                                    AND Po_Number = '{Entity.PoNumber}'";

                                using (SqlCommand deleteCmd = new SqlCommand(DeleteQuery, conn, transaction))
                                {
                                    deleteCmd.ExecuteNonQuery();
                                }
                            }

                            DataTable dt = new DataTable();
                            dt.Columns.Add("RowNumber", typeof(int));
                            dt.Columns.Add("C_Index", typeof(int));
                            dt.Columns.Add("C_Name", typeof(string));
                            dt.Columns.Add("C_Value", typeof(string));
                            dt.Columns.Add("Mapped_Size", typeof(string));
                            dt.Columns.Add("StyleID", typeof(string));
                            dt.Columns.Add("Po_Number", typeof(string));
                            dt.Columns.Add("CreatedBy", typeof(string));
                            dt.Columns.Add("CreatedDate", typeof(DateTime));
                            dt.Columns.Add("UpdatedBy", typeof(string));
                            dt.Columns.Add("UpdatedDate", typeof(DateTime));

                            int rowNumber = 1;

                            foreach (var row in Entity.Rows)
                            {
                                string description = row.Columns.ContainsKey("0") ?
                                    SafeString(row.Columns["0"].Value, 1000) : string.Empty;

                                foreach (var col in row.Columns)
                                {
                                    if (int.TryParse(col.Key, out int colIndex))
                                    {
                                        var colData = col.Value;

                                        DataRow dr = dt.NewRow();
                                        dr["RowNumber"] = rowNumber;
                                        dr["C_Index"] = colIndex;

                                        dr["C_Name"] = SafeString(colData.SubHeader, 500) ?? $"Column_{colIndex}";
                                        dr["C_Value"] = SafeString(colData.Value, -1);

                                        string mappedSize = null;
                                        if (Entity.SizeMapping != null && Entity.SizeMapping.ContainsKey(colIndex.ToString()))
                                        {
                                            mappedSize = SafeString(Entity.SizeMapping[colIndex.ToString()], 100);
                                            Console.WriteLine($"Mapping column {colIndex} to size: {mappedSize}");
                                        }
                                        dr["Mapped_Size"] = mappedSize ?? (object)DBNull.Value;

                                        dr["StyleID"] = SafeString(Entity.StyleID, 200);
                                        dr["Po_Number"] = SafeString(Entity.PoNumber, 200);
                                        dr["CreatedBy"] = SafeString(createdBy, 200);
                                        dr["CreatedDate"] = createdDate;

                                        if (rowCount > 0)
                                        {
                                            dr["UpdatedBy"] = SafeString(LoginName, 200);
                                            dr["UpdatedDate"] = DateTime.Now;
                                        }
                                        else
                                        {
                                            dr["UpdatedBy"] = DBNull.Value;
                                            dr["UpdatedDate"] = DBNull.Value;
                                        }

                                        dt.Rows.Add(dr);
                                    }
                                }
                                rowNumber++;
                            }

                            using (SqlBulkCopy bulkCopy = new SqlBulkCopy(conn, SqlBulkCopyOptions.Default, transaction))
                            {
                                bulkCopy.DestinationTableName = "Export_Order_PackegingList";
                                bulkCopy.BulkCopyTimeout = 60;

                                // Column mappings
                                bulkCopy.ColumnMappings.Add("RowNumber", "RowNumber");
                                bulkCopy.ColumnMappings.Add("C_Index", "C_Index");
                                bulkCopy.ColumnMappings.Add("C_Name", "C_Name");
                                bulkCopy.ColumnMappings.Add("C_Value", "C_Value");
                                bulkCopy.ColumnMappings.Add("Mapped_Size", "Mapped_Size");
                                bulkCopy.ColumnMappings.Add("StyleID", "StyleID");
                                bulkCopy.ColumnMappings.Add("Po_Number", "Po_Number");
                                bulkCopy.ColumnMappings.Add("CreatedBy", "CreatedBy");
                                bulkCopy.ColumnMappings.Add("CreatedDate", "CreatedDate");
                                bulkCopy.ColumnMappings.Add("UpdatedBy", "UpdatedBy");
                                bulkCopy.ColumnMappings.Add("UpdatedDate", "UpdatedDate");

                                try
                                {
                                    bulkCopy.WriteToServer(dt);
                                }
                                catch (Exception ex)
                                {
                                    if (ex.InnerException != null)
                                    {
                                        Console.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                                    }

                                    foreach (DataRow row in dt.Rows)
                                    {
                                        if (row["Mapped_Size"] != DBNull.Value)
                                        {
                                            Console.WriteLine($"Row {row["RowNumber"]}, Col {row["C_Index"]}: Mapped_Size = {row["Mapped_Size"]}");
                                        }
                                    }
                                    throw;
                                }
                            }

                            transaction.Commit();
                            return true;
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            Console.WriteLine($"Transaction rolled back: {ex.Message}");
                            Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving packing list: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                return false;
            }
        }


        private string SafeString(string value, int maxLength = -1)
        {
            if (string.IsNullOrEmpty(value))
                return null;
            if (value == DBNull.Value.ToString())
                return null;
            string cleanedValue = value.Trim();
            if (maxLength > 0 && cleanedValue.Length > maxLength)
            {
                cleanedValue = cleanedValue.Substring(0, maxLength);
            }
            return cleanedValue;
        }



        //public DataTable GetPackingListFromDatabase(string styleId, string poNumber)
        //{
        //    DataTable dt = new DataTable();

        //    try
        //    {
        //        using (SqlConnection conn = new SqlConnection(Constr))
        //        {
        //            conn.Open();

        //            string query = $@"
        //            SELECT RowNumber, C_Index, C_Name, C_Value, Mapped_Size, StyleID, Po_Number
        //            FROM Export_Order_PackegingList
        //            WHERE StyleID = '{styleId}'";

        //            if (!string.IsNullOrEmpty(poNumber))
        //            {
        //                query += $" AND Po_Number = '{poNumber}'";
        //            }

        //            query += " ORDER BY RowNumber, C_Index";

        //            using (SqlCommand cmd = new SqlCommand(query, conn))
        //            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
        //            {
        //                da.Fill(dt);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        System.Diagnostics.Debug.WriteLine($"Error fetching packing list: {ex.Message}");
        //    }

        //    return dt;
        //}


        public DataTable GetPackingListFromDatabase(string styleId, string poNumber)
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection conn = new SqlConnection(Constr))
                {
                    conn.Open();

                    string query = $@"
                    SELECT RowNumber, C_Index, C_Name, C_Value, Mapped_Size, StyleID, Po_Number
                    FROM Export_Order_PackegingList
                    WHERE StyleID = '{styleId}' AND Po_Number = '{poNumber}' 
                        ORDER BY RowNumber, C_Index";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error fetching packing list: {ex.Message}");
            }

            return dt;
        }

        public bool DeletePackingList(string styleId, string poNumber)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(Constr))
                {
                    conn.Open();

                    string query = $@"
                    DELETE FROM Export_Order_PackegingList
                    WHERE StyleID = '{styleId}'";

                    if (!string.IsNullOrEmpty(poNumber))
                    {
                        query += $" AND Po_Number = '{poNumber}'";
                    }

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error deleting packing list: {ex.Message}");
                return false;
            }
        }

        #endregion Export Order Packing list

        #region Export Order TechPack Starts

        public DataTable GetExportOrderTechPackData(string KeyNumber, string StyleID, string Description, string TechPackType,
            string Length, string Width)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(Constr))
            {
                string Query = $@"
                    SELECT RowNumber,C_Name, C_Value, StyleID,Key_Number AS KeyNumber, Descriptions,TechPackType 
                    FROM Export_Order_Tech_Pack
                    WHERE Key_Number = '{KeyNumber}'
                    AND StyleID = '{StyleID}'  AND TechPackType = '{TechPackType}'";
                if (!string.IsNullOrEmpty(Length))
                {
                    Query += $" AND [Length] = '{Length}' ";
                }

                if (!string.IsNullOrEmpty(Width))
                {
                    Query += $" AND Width = '{Width}' ";
                }

                using (SqlCommand cmd = new SqlCommand(Query, conn))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }

        public bool SaveOrUpdateExportOrderTechPack(List<Dictionary<string, string>> Data, List<string> headers, string KeyNumber,
            string Description, string StyleID, string TechPackType, string Length, string Width, string Measurement)
        {
            string LoginName = HttpContext.Current.Session["LoginName"].ToString();

            try
            {
                using (SqlConnection conn = new SqlConnection(Constr))
                {
                    conn.Open();
                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            string createdBy = LoginName;
                            DateTime createdDate = DateTime.Now;

                            string ExistingLength = "";
                            string ExistingWidth = "";
                            string ExistingMeasurement = "";

                            string CheckQuery = $@"
                                    SELECT COUNT(*) FROM Export_Order_Tech_Pack
                                    WHERE Key_Number = '{KeyNumber}'
                                    AND StyleID = '{StyleID}'
                                    AND TechPackType = '{TechPackType}'
                                    AND Length = '{Length}'
                                    AND Width = '{Width}'
                                    AND Measurement = '{Measurement}'";

                            int rowCount = 0;
                            using (SqlCommand checkCmd = new SqlCommand(CheckQuery, conn, transaction))
                            {
                                rowCount = (int)checkCmd.ExecuteScalar();
                            }

                            if (rowCount > 0)
                            {
                                string FetchQuery = $@"
                                  SELECT TOP 1 CreatedBy, CreatedDate, Length, Width, Measurement 
                                  FROM Export_Order_Tech_Pack
                                  WHERE Key_Number = '{KeyNumber}'
                                  AND StyleID = '{StyleID}'
                                  AND TechPackType = '{TechPackType}'
                                  AND Length = '{Length}'
                                  AND Width = '{Width}'
                                  AND Measurement = '{Measurement}'";

                                using (SqlCommand fetchCmd = new SqlCommand(FetchQuery, conn, transaction))
                                using (SqlDataReader reader = fetchCmd.ExecuteReader())
                                {
                                    if (reader.Read())
                                    {
                                        createdBy = reader["CreatedBy"].ToString();
                                        ExistingLength = reader["Length"].ToString();
                                        ExistingWidth = reader["Width"].ToString();
                                        ExistingMeasurement = reader["Measurement"].ToString();
                                        createdDate = Convert.ToDateTime(reader["CreatedDate"]);
                                    }
                                }

                                string DeleteQuery = $@"
                                    DELETE FROM Export_Order_Tech_Pack
                                    WHERE Key_Number = '{KeyNumber}'
                                    AND StyleID = '{StyleID}'
                                    AND TechPackType = '{TechPackType}'
                                    AND Length = '{Length}'
                                    AND Width = '{Width}'
                                    AND Measurement = '{Measurement}'";

                                using (SqlCommand deleteCmd = new SqlCommand(DeleteQuery, conn, transaction))
                                {
                                    deleteCmd.ExecuteNonQuery();
                                }
                            }

                            DataTable dt = new DataTable();
                            dt.Columns.Add("RowNumber", typeof(int));
                            dt.Columns.Add("C_Name", typeof(string));
                            dt.Columns.Add("C_Value", typeof(string));
                            dt.Columns.Add("StyleID", typeof(string));
                            dt.Columns.Add("Key_Number", typeof(string));
                            dt.Columns.Add("Descriptions", typeof(string));
                            dt.Columns.Add("CreatedBy", typeof(string));
                            dt.Columns.Add("CreatedDate", typeof(DateTime));
                            dt.Columns.Add("UpdatedBy", typeof(string));
                            dt.Columns.Add("UpdatedDate", typeof(DateTime));
                            dt.Columns.Add("POM", typeof(string));
                            dt.Columns.Add("TechPackType", typeof(string));
                            dt.Columns.Add("Length", typeof(string));
                            dt.Columns.Add("Width", typeof(string));
                            dt.Columns.Add("Measurement", typeof(string));

                            int RowNumber = 1;

                            foreach (var row in Data)
                            {
                                foreach (var col in row)
                                {
                                    DataRow dr = dt.NewRow();
                                    dr["RowNumber"] = RowNumber;

                                    int columnIndex = int.Parse(col.Key);
                                    string headerName = columnIndex < headers.Count ? headers[columnIndex] : $"Column_{columnIndex}";
                                    dr["C_Name"] = headerName;

                                    dr["C_Value"] = string.IsNullOrEmpty(col.Value) ? DBNull.Value : (object)col.Value;

                                    dr["StyleID"] = StyleID;
                                    dr["Key_Number"] = KeyNumber;
                                    dr["Width"] = Width;
                                    dr["Length"] = Length;
                                    dr["Measurement"] = Measurement;
                                    dr["TechPackType"] = TechPackType;

                                    dr["Descriptions"] = row.ContainsKey("1") && !string.IsNullOrEmpty(row["1"])
                                     ? (object)row["1"] : DBNull.Value;

                                    dr["POM"] = row.ContainsKey("0") && !string.IsNullOrEmpty(row["0"])
                                       ? (object)row["0"] : DBNull.Value;

                                    dr["CreatedBy"] = createdBy;
                                    dr["CreatedDate"] = createdDate;

                                    if (rowCount > 0)
                                    {
                                        dr["UpdatedBy"] = LoginName;
                                        dr["UpdatedDate"] = DateTime.Now;
                                    }
                                    else
                                    {
                                        dr["UpdatedBy"] = DBNull.Value;
                                        dr["UpdatedDate"] = DBNull.Value;
                                    }

                                    dt.Rows.Add(dr);
                                }
                                RowNumber++;
                            }

                            using (SqlBulkCopy BulkCopy = new SqlBulkCopy(conn, SqlBulkCopyOptions.Default, transaction))
                            {
                                BulkCopy.DestinationTableName = "Export_Order_Tech_Pack";
                                BulkCopy.ColumnMappings.Add("RowNumber", "RowNumber");
                                BulkCopy.ColumnMappings.Add("C_Name", "C_Name");
                                BulkCopy.ColumnMappings.Add("C_Value", "C_Value");
                                BulkCopy.ColumnMappings.Add("StyleID", "StyleID");
                                BulkCopy.ColumnMappings.Add("Key_Number", "Key_Number");
                                BulkCopy.ColumnMappings.Add("Descriptions", "Descriptions");
                                BulkCopy.ColumnMappings.Add("CreatedBy", "CreatedBy");
                                BulkCopy.ColumnMappings.Add("CreatedDate", "CreatedDate");
                                BulkCopy.ColumnMappings.Add("UpdatedBy", "UpdatedBy");
                                BulkCopy.ColumnMappings.Add("UpdatedDate", "UpdatedDate");
                                BulkCopy.ColumnMappings.Add("POM", "POM");
                                BulkCopy.ColumnMappings.Add("TechPackType", "TechPackType");
                                BulkCopy.ColumnMappings.Add("Measurement", "Measurement");
                                BulkCopy.ColumnMappings.Add("Width", "Width");
                                BulkCopy.ColumnMappings.Add("Length", "Length");
                                BulkCopy.WriteToServer(dt);
                            }

                            transaction.Commit();
                            return true;
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            Console.WriteLine($"Transaction rolled back: {ex.Message}");
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error found {ex.Message}");
                return false;
            }
        }


        public bool DeleteTechPackType(string KeyNumber, string StyleID, string TechPackType, string Length,
            string Width, string Measurement)
        {
            try
            {
                string query = $@"DELETE FROM Export_Order_Tech_Pack
                         WHERE Key_Number = '{KeyNumber}'
                         AND StyleID = '{StyleID}'
                         AND TechPackType = '{TechPackType}'
                         AND Length = '{Length}'
                         AND Width = '{Width}'
                         AND Measurement = '{Measurement}'";

                using (SqlConnection conn = new SqlConnection(Constr))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public DataTable BindMesurment(string KeyNumber, string StyleID, string TechPackType)
        {
            DataTable dt = new DataTable();
            string Query = $@"select DISTINCT [Length],Width ,Measurement
                                from Export_Order_Tech_Pack where 
                                Key_Number = '{KeyNumber}' 
                                AND StyleID = '{StyleID}' 
                                AND TechPackType = '{TechPackType}'
                            ";
            using (SqlConnection conn = new SqlConnection(Constr))
            {
                using (SqlCommand cmd = new SqlCommand(Query, conn))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }
        #endregion Export Order TechPack end

        #region Measurement  Report
        public DataTable GetTechPackMeasurmentReport(string StyleId, string Keyno, string TechPackType, string Size, string Date,string LineId)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[6];
                param[0] = new SqlParameter("@StyleId", StyleId);
                param[1] = new SqlParameter("@KeyNo", Keyno);
                param[2] = new SqlParameter("@ReportType", TechPackType);
                param[3] = new SqlParameter("@Size", Size);
                param[4] = new SqlParameter("@ProdDate", Date);
                param[5] = new SqlParameter("@lineId", LineId);
                DataTable dt = SqlHelper.ExecuteDataset(Constr, CommandType.StoredProcedure, "Sp_Prod_MeasureReport", param).Tables[0];
                return dt;
            }
            catch (Exception ex)
            {
                return new DataTable();
            }
        }
        #endregion Measurement  Report
    }
}
