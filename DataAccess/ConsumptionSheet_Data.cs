using EntityClass;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;

namespace DataAccess
{
    public class ConsumptionSheet_Data
    {

        public List<tblConsumptionSheet> BindData(string FromDate, string ToDate, int status)
        {

            DataTable Dt = new DataTable();
            string compcode = HttpContext.Current.Session["CookieConnection"].ToString();
            string str = "sp_ConsumptionSheet '" + compcode + "'," + status + ",'" + FromDate + "','" + ToDate + "'";
            Dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

           // System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
            List<tblConsumptionSheet> _ConsumptionShee = new List<tblConsumptionSheet>();

            foreach (DataRow dr in Dt.Rows)
            {
                tblConsumptionSheet StKey = new tblConsumptionSheet();
                StKey.Key_number = dr["KeyNo"].ToString();
                StKey.BuyerName = dr["BuyerName"].ToString();
                StKey.StyleNo = dr["StyleNo"].ToString();
                StKey.OrderQty = Convert.ToInt32(dr["OrderQty"].ToString());
                StKey.RecQty = Convert.ToInt32(dr["RecQty"].ToString());
                StKey.BalQty = Convert.ToInt32(dr["BalQty"].ToString());
                StKey.StyleID = Convert.ToInt32(dr["StyleName"].ToString());
                _ConsumptionShee.Add(StKey);
            }
            return _ConsumptionShee;

        }

        public List<tblConsumptionSheetData> GetConsumptionSheet_Shipped(string FromDate, string ToDate)
        {
            DataTable Dt = new DataTable();
            string LoginName = HttpContext.Current.Session["LoginName"].ToString();
            string str = "Select T.Key_Number,T.StyleNO,T.OrderQty, Item,Fab_Acc_Process ";
            str += " ,T.StyleID,Fabric FabricID,[Print] PrintID,Colour ColourID,Quality QualityID ";
            str += " ,Cutting_Avg Sampling_Avg,CPL_PER Sampling_Wastage,Lyr_PER Sampling_CPL_Shrink,Sample_Avg_Total Sampling_Total_Avg ";
            str += " ,Cutt_Avg_PP Docket_Avg,PP_Wastage Docket_Wastage,PP_CPL_Per Docket_CPL_Shrink,PP_Avg_Total Docket_Total_Avg ";
            str += " ,Final_Avg Cutting_Avg,Cut_Wastage Cutting_Wastage,CPL_Wastage Cutting_CPL_Shrink,Final_Avg_Total Cutting_Total_Avg ";
            str += " ,round(Grn_Qty-Tot_Required_As_per_PP_avg,0) ExcessShort ";
            str += " ,(Select Count(*) from Final_Cutting_Avg_Master where Key_Number = T.Key_Number) CadCount   ";
            str += " ,case when   PO_Qty > Grn_Qty then 'Partial' else '' end+ case when round(Grn_Qty-Tot_Required_As_per_PP_avg,0) < 0 then '<br/><span style=''Color:red''>To be short</span>' else '' end GrnStatus ";
            str += " , case when PP_Avg_Total > 0 then case when (Grn_Qty/PP_Avg_Total) > T.OrderQty then round(((Grn_Qty/PP_Avg_Total) -T.OrderQty)*100/T.OrderQty,0) else 0 end else 0 end AS_Per_Fabric ";
            str += "   ,S.OrderQty BoQty,Eo.Final_Ship_Date,S.Buyer ";
            str += " from Ol_StyleAvg T ";
            str += "  Left Join EXPORT_ORDER Eo on T.Key_Number = Eo.Key_Number  ";
            str += "  Left join VW_FR_SubStyle S on S.Key_number = T.Key_Number and  S.StyleID = T.StyleID ";
            str += " where  T.OrderQty > 0 ";
            if (FromDate != "" && ToDate != "")
            {
                str += "   and Eo.Final_Ship_Date between '" + FromDate + "' and  '" + ToDate + "'";
                Dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            }

           // System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();

            List<tblConsumptionSheetData> _ConsumptionShee = new List<tblConsumptionSheetData>();
            foreach (DataRow dr in Dt.Rows)
            {

                tblConsumptionSheetData StKey = new tblConsumptionSheetData();
                //     StKey.id = Convert.ToInt32(dr["id"] == DBNull.Value ? null : dr["id"]);
                StKey.Key_number = dr["Key_number"].ToString();
                StKey.BuyerName = dr["Buyer"].ToString();  
                StKey.StyleNo = dr["STYLENO"].ToString();

                StKey.Item = dr["Item"].ToString();
                StKey.Process = dr["Fab_Acc_Process"].ToString();

                StKey.StyleID = Convert.ToInt32(dr["StyleID"].ToString());
                StKey.FabricID = Convert.ToInt32(dr["FabricID"].ToString());
                StKey.PrintID = Convert.ToInt32(dr["PrintID"].ToString());
                StKey.ColourID = Convert.ToInt32(dr["ColourID"].ToString());
                StKey.QualityID = Convert.ToInt32(dr["QualityID"].ToString());

                //   StKey.Sampling_Width_inch = Convert.ToSingle(dr["Sampling_Width_inch"] == DBNull.Value ? null : dr["Sampling_Width_inch"]);
                //       StKey.Sampling_Width_CM = Convert.ToSingle(dr["Sampling_Width_CM"] == DBNull.Value ? null : dr["Sampling_Width_CM"]);
                StKey.Sampling_Avg = Convert.ToSingle(dr["Sampling_Avg"] == DBNull.Value ? null : dr["Sampling_Avg"]);
                StKey.Sampling_Wastage = Convert.ToSingle(dr["Sampling_Wastage"] == DBNull.Value ? null : dr["Sampling_Wastage"]);
                StKey.Sampling_CPL_Shrink = Convert.ToSingle(dr["Sampling_CPL_Shrink"] == DBNull.Value ? null : dr["Sampling_CPL_Shrink"]);
                StKey.Sampling_Total_Avg = Convert.ToSingle(dr["Sampling_Total_Avg"] == DBNull.Value ? null : dr["Sampling_Total_Avg"]);


                //     StKey.Docket_Width_inch = Convert.ToSingle(dr["Docket_Width_inch"] == DBNull.Value ? null : dr["Docket_Width_inch"]);
                //      StKey.Docket_Width_CM = Convert.ToSingle(dr["Docket_Width_CM"] == DBNull.Value ? null : dr["Docket_Width_CM"]);
                StKey.Docket_Avg = Convert.ToSingle(dr["Docket_Avg"] == DBNull.Value ? null : dr["Docket_Avg"]);
                StKey.Docket_Wastage = Convert.ToSingle(dr["Docket_Wastage"] == DBNull.Value ? null : dr["Docket_Wastage"]);
                StKey.Docket_CPL_Shrink = Convert.ToSingle(dr["Docket_CPL_Shrink"] == DBNull.Value ? null : dr["Docket_CPL_Shrink"]);
                StKey.Docket_Total_Avg = Convert.ToSingle(dr["Docket_Total_Avg"] == DBNull.Value ? null : dr["Docket_Total_Avg"]);

                //     StKey.Cutting_Width_inch = Convert.ToSingle(dr["Cutting_Width_inch"] == DBNull.Value ? null : dr["Cutting_Width_inch"]);
                //     StKey.Cutting_Width_CM = Convert.ToSingle(dr["Cutting_Width_CM"] == DBNull.Value ? null : dr["Cutting_Width_CM"]);
                StKey.Cutting_Avg = Convert.ToSingle(dr["Cutting_Avg"] == DBNull.Value ? null : dr["Cutting_Avg"]);
                StKey.Cutting_Wastage = Convert.ToSingle(dr["Cutting_Wastage"] == DBNull.Value ? null : dr["Cutting_Wastage"]);
                StKey.Cutting_CPL_Shrink = Convert.ToSingle(dr["Cutting_CPL_Shrink"] == DBNull.Value ? null : dr["Cutting_CPL_Shrink"]);
                StKey.Cutting_Total_Avg = Convert.ToSingle(dr["Cutting_Total_Avg"] == DBNull.Value ? null : dr["Cutting_Total_Avg"]);
                StKey.ExcessShort = Convert.ToSingle(dr["ExcessShort"] == DBNull.Value ? null : dr["ExcessShort"]);
                StKey.CadCount = Convert.ToSingle(dr["CadCount"] == DBNull.Value ? null : dr["CadCount"]);

                StKey.AS_Per_Fabric = Convert.ToSingle(dr["AS_Per_Fabric"] == DBNull.Value ? null : dr["AS_Per_Fabric"]);
                //StKey.Extra_Cut_per = Convert.ToSingle(dr["Extra_Cut_per"] == DBNull.Value ? null : dr["Extra_Cut_per"]);
                StKey.GrnStatus = dr["GrnStatus"].ToString();
                StKey.OrderQty = Convert.ToInt32(dr["BoQty"].ToString());

                StKey.Final_Ship_Date = Convert.ToDateTime(dr["Final_Ship_Date"].ToString());

                _ConsumptionShee.Add(StKey);
            }
            return _ConsumptionShee;

        }


        public List<tblConsumptionSheetData> GetConsumptionSheet_PendingApprovaData(string Key_Number, int StyleID)
        {
            DataTable Dt = new DataTable();
            string LoginName = HttpContext.Current.Session["LoginName"].ToString();
            string str = "[Sp_ConsumptionSheet_PendingApproval]  '" + LoginName + "','" + Key_Number + "','" + StyleID + "'";
            Dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

           // System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();

            List<tblConsumptionSheetData> _ConsumptionShee = new List<tblConsumptionSheetData>();
            foreach (DataRow dr in Dt.Rows)
            {

                tblConsumptionSheetData StKey = new tblConsumptionSheetData();
                StKey.id = Convert.ToInt32(dr["id"] == DBNull.Value ? null : dr["id"]);
                StKey.Key_number = dr["Key_number"].ToString();
                StKey.BuyerName = dr["Buyer"].ToString();
                StKey.StyleNo = dr["STYLENO"].ToString();

                StKey.Item = dr["Item"].ToString();
                StKey.Process = dr["Process"].ToString();

                StKey.StyleID = Convert.ToInt32(dr["StyleID"].ToString());
                StKey.FabricID = Convert.ToInt32(dr["FabricID"].ToString());
                StKey.PrintID = Convert.ToInt32(dr["PrintID"].ToString());
                StKey.ColourID = Convert.ToInt32(dr["ColourID"].ToString());
                StKey.QualityID = Convert.ToInt32(dr["QualityID"].ToString());

                StKey.Sampling_Width_inch = Convert.ToSingle(dr["Sampling_Width_inch"] == DBNull.Value ? null : dr["Sampling_Width_inch"]);
                StKey.Sampling_Width_CM = Convert.ToSingle(dr["Sampling_Width_CM"] == DBNull.Value ? null : dr["Sampling_Width_CM"]);
                StKey.Sampling_Avg = Convert.ToSingle(dr["Sampling_Avg"].ToString());
                StKey.Sampling_Wastage = Convert.ToSingle(dr["Sampling_Wastage"].ToString());
                StKey.Sampling_CPL_Shrink = Convert.ToSingle(dr["Sampling_CPL_Shrink"].ToString());
                StKey.Sampling_Total_Avg = Convert.ToSingle(dr["Sampling_Total_Avg"].ToString());


                StKey.Docket_Width_inch = Convert.ToSingle(dr["Docket_Width_inch"] == DBNull.Value ? null : dr["Docket_Width_inch"]);
                StKey.Docket_Width_CM = Convert.ToSingle(dr["Docket_Width_CM"] == DBNull.Value ? null : dr["Docket_Width_CM"]);
                StKey.Docket_Avg = Convert.ToSingle(dr["Docket_Avg"].ToString());
                StKey.Docket_Wastage = Convert.ToSingle(dr["Docket_Wastage"].ToString());
                StKey.Docket_CPL_Shrink = Convert.ToSingle(dr["Docket_CPL_Shrink"].ToString());
                StKey.Docket_Total_Avg = Convert.ToSingle(dr["Docket_Total_Avg"].ToString());

                StKey.Cutting_Width_inch = Convert.ToSingle(dr["Cutting_Width_inch"] == DBNull.Value ? null : dr["Cutting_Width_inch"]);
                StKey.Cutting_Width_CM = Convert.ToSingle(dr["Cutting_Width_CM"] == DBNull.Value ? null : dr["Cutting_Width_CM"]);
                StKey.Cutting_Avg = Convert.ToSingle(dr["Cutting_Avg"].ToString());
                StKey.Cutting_Wastage = Convert.ToSingle(dr["Cutting_Wastage"].ToString());
                StKey.Cutting_CPL_Shrink = Convert.ToSingle(dr["Cutting_CPL_Shrink"].ToString());
                StKey.Cutting_Total_Avg = Convert.ToSingle(dr["Cutting_Total_Avg"].ToString());
                StKey.ExcessShort = Convert.ToSingle(dr["ExcessShort"] == DBNull.Value ? null : dr["ExcessShort"]);
                StKey.CadCount = Convert.ToSingle(dr["CadCount"] == DBNull.Value ? null : dr["CadCount"]);

                StKey.AS_Per_Fabric = Convert.ToSingle(dr["AS_Per_Fabric"] == DBNull.Value ? null : dr["AS_Per_Fabric"]);
                StKey.Extra_Cut_per = Convert.ToSingle(dr["Extra_Cut_per"] == DBNull.Value ? null : dr["Extra_Cut_per"]);
                StKey.GrnStatus = dr["GrnStatus"].ToString();

                StKey.Delivery_Date = Convert.ToDateTime(dr["ExFactory"].ToString());
                _ConsumptionShee.Add(StKey);
            }
            return _ConsumptionShee;

        }


        public List<tblConsumptionSheet> GetConsumptionSheet(string Key_number, int StyleID, int? FabricID, int? PrintID, int? ColourID, int? QualityID, string Process)
        {

            DataTable Dt = new DataTable();
            string compcode = HttpContext.Current.Session["CookieConnection"].ToString();
            string str = "[Sp_Cutting_Details_ConsumptionSheet]  '" + Key_number + "','','" + (FabricID == null ? "" : FabricID.ToString()) + "','" + (PrintID == null ? "" : PrintID.ToString()) + "','" + (ColourID == null ? "" : ColourID.ToString()) + "','" + (QualityID == null ? "" : QualityID.ToString()) + "','" + Process + "','Y','', '" + StyleID + "'";
            Dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

          //  System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();

            List<tblConsumptionSheet> _ConsumptionShee = new List<tblConsumptionSheet>();
            foreach (DataRow dr in Dt.Rows)
            {
                // Buyer_Name,C.STYLENO, C.Key_number, C.Item
                //     FabricID ,C.[Print] PrintID, C.Colour ColourID,C.Quality QualityID , C.Fab_Acc_Process

                tblConsumptionSheet StKey = new tblConsumptionSheet();
                StKey.id = Convert.ToInt32(dr["id"] == DBNull.Value ? null : dr["id"]);
                StKey.Key_number = dr["Key_number"].ToString();
                StKey.StyleNo = dr["STYLENO"].ToString();
                StKey.OrderQty = Convert.ToInt32(dr["OrderQty"].ToString());
                StKey.Item = dr["Item"].ToString();
                StKey.Process = dr["Fab_Acc_Process"].ToString();

                StKey.StyleID = Convert.ToInt32(dr["StyleID"].ToString());
                StKey.FabricID = Convert.ToInt32(dr["FabricID"].ToString());
                StKey.PrintID = Convert.ToInt32(dr["PrintID"].ToString());
                StKey.ColourID = Convert.ToInt32(dr["ColourID"].ToString());
                StKey.QualityID = Convert.ToInt32(dr["QualityID"].ToString());

                StKey.Sampling_Width_inch = Convert.ToSingle(dr["Sampling_Width_inch"] == DBNull.Value ? null : dr["Sampling_Width_inch"]);
                StKey.Sampling_Width_CM = Convert.ToSingle(dr["Sampling_Width_CM"] == DBNull.Value ? null : dr["Sampling_Width_CM"]);
                StKey.Sampling_Avg = Convert.ToSingle(dr["Sampling_Avg"].ToString());
                StKey.Sampling_Wastage = Convert.ToSingle(dr["Sampling_Wastage"].ToString());
                StKey.Sampling_CPL_Shrink = Convert.ToSingle(dr["Sampling_CPL_Shrink"].ToString());
                StKey.Sampling_Total_Avg = Convert.ToSingle(dr["Sampling_Total_Avg"].ToString());


                StKey.Docket_Width_inch = Convert.ToSingle(dr["Docket_Width_inch"] == DBNull.Value ? null : dr["Docket_Width_inch"]);
                StKey.Docket_Width_CM = Convert.ToSingle(dr["Docket_Width_CM"] == DBNull.Value ? null : dr["Docket_Width_CM"]);
                StKey.Docket_Avg = Convert.ToSingle(dr["Docket_Avg"].ToString());
                StKey.Docket_Wastage = Convert.ToSingle(dr["Docket_Wastage"].ToString());
                StKey.Docket_CPL_Shrink = Convert.ToSingle(dr["Docket_CPL_Shrink"].ToString());
                StKey.Docket_Total_Avg = Convert.ToSingle(dr["Docket_Total_Avg"].ToString());

                StKey.Cutting_Width_inch = Convert.ToSingle(dr["Cutting_Width_inch"] == DBNull.Value ? null : dr["Cutting_Width_inch"]);
                StKey.Cutting_Width_CM = Convert.ToSingle(dr["Cutting_Width_CM"] == DBNull.Value ? null : dr["Cutting_Width_CM"]);
                StKey.Cutting_Avg = Convert.ToSingle(dr["Cutting_Avg"].ToString());
                StKey.Cutting_Wastage = Convert.ToSingle(dr["Cutting_Wastage"].ToString());
                StKey.Cutting_CPL_Shrink = Convert.ToSingle(dr["Cutting_CPL_Shrink"].ToString());
                StKey.Cutting_Total_Avg = Convert.ToSingle(dr["Cutting_Total_Avg"].ToString());
                StKey.CadCount = Convert.ToSingle(dr["CadCount"] == DBNull.Value ? null : dr["CadCount"]);

                _ConsumptionShee.Add(StKey);
            }
            return _ConsumptionShee;

        }

        public void Save(tblConsumptionSheet ObjConsumptionSheet)
        {

            DataTable Dt = new DataTable();
            string str = "Select * from tblConsumptionSheet where Key_number = '" + ObjConsumptionSheet.Key_number
                + "' and StyleID = " + ObjConsumptionSheet.StyleID + "  and FabricID = " + ObjConsumptionSheet.FabricID + "  and PrintID = " + ObjConsumptionSheet.PrintID
                + " and ColourID = " + ObjConsumptionSheet.ColourID + "  and QualityID = " + ObjConsumptionSheet.QualityID + "    and Process = '" + ObjConsumptionSheet.Process + "'  ";
            Dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (Dt.Rows.Count > 0)
            {
                str = " update tblConsumptionSheet Set Sampling_Width_inch='" + ObjConsumptionSheet.Sampling_Width_inch + "',Sampling_Width_CM='" + ObjConsumptionSheet.Sampling_Width_CM
                    + "',Sampling_Avg='" + ObjConsumptionSheet.Sampling_Avg + "',Sampling_Wastage='" + ObjConsumptionSheet.Sampling_Wastage
                    + "',Sampling_CPL_Shrink='" + ObjConsumptionSheet.Sampling_CPL_Shrink + "',Sampling_Total_Avg='" + ObjConsumptionSheet.Sampling_Total_Avg
                    + "',Docket_Width_inch='" + ObjConsumptionSheet.Docket_Width_inch + "',Docket_Width_CM='" + ObjConsumptionSheet.Docket_Width_CM
                    + "',Docket_Avg='" + ObjConsumptionSheet.Docket_Avg + "',Docket_Wastage='" + ObjConsumptionSheet.Docket_Wastage
                    + "',Docket_CPL_Shrink='" + ObjConsumptionSheet.Docket_CPL_Shrink + "',Docket_Total_Avg='" + ObjConsumptionSheet.Docket_Total_Avg
                    + "',Cutting_Width_inch='" + ObjConsumptionSheet.Cutting_Width_inch + "',Cutting_Width_CM='" + ObjConsumptionSheet.Cutting_Width_CM
                    + "',Cutting_Avg='" + ObjConsumptionSheet.Cutting_Avg + "',Cutting_Wastage='" + ObjConsumptionSheet.Cutting_Wastage
                    + "',Cutting_CPL_Shrink='" + ObjConsumptionSheet.Cutting_CPL_Shrink + "',Cutting_Total_Avg='" + ObjConsumptionSheet.Cutting_Total_Avg + "',DTTMDate=GetDate(),UpdatedBy='" + ObjConsumptionSheet.ApprovedBy + "' where Key_number = '" + ObjConsumptionSheet.Key_number
                    + "' and StyleID = " + ObjConsumptionSheet.StyleID + "  and FabricID = " + ObjConsumptionSheet.FabricID + "  and PrintID = " + ObjConsumptionSheet.PrintID
                    + " and ColourID = " + ObjConsumptionSheet.ColourID + "  and QualityID = " + ObjConsumptionSheet.QualityID + "    and Process = '" + ObjConsumptionSheet.Process + "'  ";
            }
            else
            {
                str = " insert into tblConsumptionSheet( Key_number,StyleID,FabricID,PrintID,ColourID,QualityID,Process ";
                str += " ,Sampling_Width_inch,Sampling_Width_CM,Sampling_Avg,Sampling_Wastage,Sampling_CPL_Shrink,Sampling_Total_Avg ";
                str += " ,Docket_Width_inch,Docket_Width_CM,Docket_Avg,Docket_Wastage,Docket_CPL_Shrink,Docket_Total_Avg ";
                str += " ,Cutting_Width_inch,Cutting_Width_CM,Cutting_Avg,Cutting_Wastage,Cutting_CPL_Shrink,Cutting_Total_Avg ";
                str += " ,EntryDate,EnterdBy,CompCode) ";
                str += " values('" + ObjConsumptionSheet.Key_number + "','" + ObjConsumptionSheet.StyleID
                    + "','" + ObjConsumptionSheet.FabricID + "','" + ObjConsumptionSheet.PrintID + "','" + ObjConsumptionSheet.ColourID + "','" + ObjConsumptionSheet.QualityID + "','" + ObjConsumptionSheet.Process
                    + "','" + ObjConsumptionSheet.Sampling_Width_inch + "','" + ObjConsumptionSheet.Sampling_Width_CM + "','" + ObjConsumptionSheet.Sampling_Avg
                    + "','" + ObjConsumptionSheet.Sampling_Wastage + "','" + ObjConsumptionSheet.Sampling_CPL_Shrink + "','" + ObjConsumptionSheet.Sampling_Total_Avg

                    + "','" + ObjConsumptionSheet.Docket_Width_inch + "','" + ObjConsumptionSheet.Docket_Width_CM + "','" + ObjConsumptionSheet.Docket_Avg
                    + "','" + ObjConsumptionSheet.Docket_Wastage + "','" + ObjConsumptionSheet.Docket_CPL_Shrink + "','" + ObjConsumptionSheet.Docket_Total_Avg

                    + "','" + ObjConsumptionSheet.Cutting_Width_inch + "','" + ObjConsumptionSheet.Cutting_Width_CM + "','" + ObjConsumptionSheet.Cutting_Avg
                    + "','" + ObjConsumptionSheet.Cutting_Wastage + "','" + ObjConsumptionSheet.Cutting_CPL_Shrink + "','" + ObjConsumptionSheet.Cutting_Total_Avg
                    + "',GetDate(),'" + HttpContext.Current.Session["LoginName"] + "','" + HttpContext.Current.Session["CookieConnection"] + "') ";
            }
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        }

        public tblConsumptionSheet GetFabriconsumptionData(string Key_number, int? StyleID, int? FabricID, int? PrintID, int? ColourID, int? QualityID, string Process)
        {

            DataTable Dt = new DataTable();
            string compcode = HttpContext.Current.Session["CookieConnection"].ToString();
            string str = "[Sp_Cutting_Details_ConsumptionSheet]  '" + Key_number + "','','" + (FabricID == null ? "" : FabricID.ToString()) + "','" + (PrintID == null ? "" : PrintID.ToString()) + "','" + (ColourID == null ? "" : ColourID.ToString()) + "','" + (QualityID == null ? "" : QualityID.ToString()) + "','" + Process + "','Y','', '" + StyleID + "'";
            Dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

          //  System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
            tblConsumptionSheet StKey = new tblConsumptionSheet();
            //List<tblConsumptionSheet> _ConsumptionShee = new List<tblConsumptionSheet>();
            foreach (DataRow dr in Dt.Rows)
            {
                // Buyer_Name,C.STYLENO, C.Key_number, C.Item
                //     FabricID ,C.[Print] PrintID, C.Colour ColourID,C.Quality QualityID , C.Fab_Acc_Process

                StKey.id = Convert.ToInt32(dr["id"] == DBNull.Value ? null : dr["id"]);
                StKey.Key_number = dr["Key_number"].ToString();
                StKey.StyleNo = dr["STYLENO"].ToString();
                StKey.OrderQty = Convert.ToInt32(dr["OrderQty"].ToString());
                StKey.Item = dr["Item"].ToString();
                StKey.Process = dr["Fab_Acc_Process"].ToString();

                StKey.StyleID = Convert.ToInt32(dr["StyleID"].ToString());
                StKey.FabricID = Convert.ToInt32(dr["FabricID"].ToString());
                StKey.PrintID = Convert.ToInt32(dr["PrintID"].ToString());
                StKey.ColourID = Convert.ToInt32(dr["ColourID"].ToString());
                StKey.QualityID = Convert.ToInt32(dr["QualityID"].ToString());

                StKey.Sampling_Width_inch = Convert.ToSingle(dr["Sampling_Width_inch"] == DBNull.Value ? null : dr["Sampling_Width_inch"]);
                StKey.Sampling_Width_CM = Convert.ToSingle(dr["Sampling_Width_CM"] == DBNull.Value ? null : dr["Sampling_Width_CM"]);
                StKey.Sampling_Avg = Convert.ToSingle(dr["Sampling_Avg"].ToString());
                StKey.Sampling_Wastage = Convert.ToSingle(dr["Sampling_Wastage"].ToString());
                StKey.Sampling_CPL_Shrink = Convert.ToSingle(dr["Sampling_CPL_Shrink"].ToString());
                StKey.Sampling_Total_Avg = Convert.ToSingle(dr["Sampling_Total_Avg"].ToString());


                StKey.Docket_Width_inch = Convert.ToSingle(dr["Docket_Width_inch"] == DBNull.Value ? null : dr["Docket_Width_inch"]);
                StKey.Docket_Width_CM = Convert.ToSingle(dr["Docket_Width_CM"] == DBNull.Value ? null : dr["Docket_Width_CM"]);
                StKey.Docket_Avg = Convert.ToSingle(dr["Docket_Avg"].ToString());
                StKey.Docket_Wastage = Convert.ToSingle(dr["Docket_Wastage"].ToString());
                StKey.Docket_CPL_Shrink = Convert.ToSingle(dr["Docket_CPL_Shrink"].ToString());
                StKey.Docket_Total_Avg = Convert.ToSingle(dr["Docket_Total_Avg"].ToString());

                StKey.Cutting_Width_inch = Convert.ToSingle(dr["Cutting_Width_inch"] == DBNull.Value ? null : dr["Cutting_Width_inch"]);
                StKey.Cutting_Width_CM = Convert.ToSingle(dr["Cutting_Width_CM"] == DBNull.Value ? null : dr["Cutting_Width_CM"]);
                StKey.Cutting_Avg = Convert.ToSingle(dr["Cutting_Avg"].ToString());
                StKey.Cutting_Wastage = Convert.ToSingle(dr["Cutting_Wastage"].ToString());
                StKey.Cutting_CPL_Shrink = Convert.ToSingle(dr["Cutting_CPL_Shrink"].ToString());
                StKey.Cutting_Total_Avg = Convert.ToSingle(dr["Cutting_Total_Avg"].ToString());
                StKey.CadCount = Convert.ToSingle(dr["CadCount"] == DBNull.Value ? null : dr["CadCount"]);

                //_ConsumptionShee.Add(StKey);
            }
            return StKey;

        }

        public void Approved(string ids)
        {
            string[] idList = ids.Split(',');
            foreach (string id in idList)
            {
                if (id != "")
                {
                    string str = "update tblConsumptionSheet Set ApprovedStatus =1,ApprovedBy='" + HttpContext.Current.Session["LoginName"] + "',ApprovedDateTime=getdate() where id = " + id;
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
                }
            }
        }

        public List<tblConsumptionSheet> GetFabricData(string Key_number, int StyleID, int? FabricID, int? PrintID, int? ColourID, int? QualityID, string Process)
        {

            DataTable Dt = new DataTable();
            string compcode = HttpContext.Current.Session["CookieConnection"].ToString();
            string str = "[Sp_Cutting_Details_ConsumptionSheet]  '" + Key_number + "','','" + (FabricID == null ? "" : FabricID.ToString()) + "','" + (PrintID == null ? "" : PrintID.ToString()) + "','" + (ColourID == null ? "" : ColourID.ToString()) + "','" + (QualityID == null ? "" : QualityID.ToString()) + "','" + Process + "','Y','', '" + StyleID + "'";
            Dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

          //  System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();

            List<tblConsumptionSheet> _ConsumptionShee = new List<tblConsumptionSheet>();
            foreach (DataRow dr in Dt.Rows)
            {
                // Buyer_Name,C.STYLENO, C.Key_number, C.Item
                //     FabricID ,C.[Print] PrintID, C.Colour ColourID,C.Quality QualityID , C.Fab_Acc_Process

                tblConsumptionSheet StKey = new tblConsumptionSheet();
                StKey.id = Convert.ToInt32(dr["id"] == DBNull.Value ? null : dr["id"]);
                StKey.Key_number = dr["Key_number"].ToString();
                StKey.StyleNo = dr["STYLENO"].ToString();
                StKey.OrderQty = Convert.ToInt32(dr["OrderQty"].ToString());
                StKey.Item = dr["Item"].ToString();
                StKey.Process = dr["Fab_Acc_Process"].ToString();

                StKey.StyleID = Convert.ToInt32(dr["StyleID"].ToString());
                StKey.FabricID = Convert.ToInt32(dr["FabricID"].ToString());
                StKey.PrintID = Convert.ToInt32(dr["PrintID"].ToString());
                StKey.ColourID = Convert.ToInt32(dr["ColourID"].ToString());
                StKey.QualityID = Convert.ToInt32(dr["QualityID"].ToString());

                StKey.Sampling_Width_inch = Convert.ToSingle(dr["Sampling_Width_inch"] == DBNull.Value ? null : dr["Sampling_Width_inch"]);
                StKey.Sampling_Width_CM = Convert.ToSingle(dr["Sampling_Width_CM"] == DBNull.Value ? null : dr["Sampling_Width_CM"]);
                StKey.Sampling_Avg = Convert.ToSingle(dr["Sampling_Avg"].ToString());
                StKey.Sampling_Wastage = Convert.ToSingle(dr["Sampling_Wastage"].ToString());
                StKey.Sampling_CPL_Shrink = Convert.ToSingle(dr["Sampling_CPL_Shrink"].ToString());
                StKey.Sampling_Total_Avg = Convert.ToSingle(dr["Sampling_Total_Avg"].ToString());


                StKey.Docket_Width_inch = Convert.ToSingle(dr["Docket_Width_inch"] == DBNull.Value ? null : dr["Docket_Width_inch"]);
                StKey.Docket_Width_CM = Convert.ToSingle(dr["Docket_Width_CM"] == DBNull.Value ? null : dr["Docket_Width_CM"]);
                StKey.Docket_Avg = Convert.ToSingle(dr["Docket_Avg"].ToString());
                StKey.Docket_Wastage = Convert.ToSingle(dr["Docket_Wastage"].ToString());
                StKey.Docket_CPL_Shrink = Convert.ToSingle(dr["Docket_CPL_Shrink"].ToString());
                StKey.Docket_Total_Avg = Convert.ToSingle(dr["Docket_Total_Avg"].ToString());

                StKey.Cutting_Width_inch = Convert.ToSingle(dr["Cutting_Width_inch"] == DBNull.Value ? null : dr["Cutting_Width_inch"]);
                StKey.Cutting_Width_CM = Convert.ToSingle(dr["Cutting_Width_CM"] == DBNull.Value ? null : dr["Cutting_Width_CM"]);
                StKey.Cutting_Avg = Convert.ToSingle(dr["Cutting_Avg"].ToString());
                StKey.Cutting_Wastage = Convert.ToSingle(dr["Cutting_Wastage"].ToString());
                StKey.Cutting_CPL_Shrink = Convert.ToSingle(dr["Cutting_CPL_Shrink"].ToString());
                StKey.Cutting_Total_Avg = Convert.ToSingle(dr["Cutting_Total_Avg"].ToString());
                StKey.CadCount = Convert.ToSingle(dr["CadCount"] == DBNull.Value ? null : dr["CadCount"]);

                _ConsumptionShee.Add(StKey);
            }
            return _ConsumptionShee;

        }


    }
}