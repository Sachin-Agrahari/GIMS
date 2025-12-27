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
    public class Shp_TrackDetail_Data
    {

        public tblShpTrackDetail GetShp_TrackDetail(string ChallanNo)
        {
            string MS_LoginName = HttpContext.Current.Session["LoginName"].ToString();
            DataSet ds = new DataSet();

            string str = " Select * from shp_TrackDetail where ChallanNo = '" + ChallanNo + "' ";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

            tblShpTrackDetail _shp_TrackDetail = new tblShpTrackDetail();
            foreach (DataRow row in ds.Tables[0].Rows)
            {
                _shp_TrackDetail.FullLoad_DriverName = row.Field<string>("FullLoad_DriverName");
                _shp_TrackDetail.FullLoad_Transporter = row.Field<string>("FullLoad_Transporter");
                _shp_TrackDetail.FullLoad_VehicleNo = row.Field<string>("FullLoad_VehicleNo");
                _shp_TrackDetail.FullLoad_SealNo = row.Field<string>("FullLoad_SealNo");
                _shp_TrackDetail.Air_FlyToAirport_DriverName = row.Field<string>("Air_FlyToAirport_DriverName");
                _shp_TrackDetail.Air_FlyToAirport_Transporter = row.Field<string>("Air_FlyToAirport_Transporter");
                _shp_TrackDetail.Air_FlyToAirport_VehicleNo = row.Field<string>("Air_FlyToAirport_VehicleNo");
                _shp_TrackDetail.Air_FlyToAirport_SealNo = row.Field<string>("Air_FlyToAirport_SealNo");
                _shp_TrackDetail.Air_MumbaiPort_DriverName = row.Field<string>("Air_MumbaiPort_DriverName");
                _shp_TrackDetail.Air_MumbaiPort_Transporter = row.Field<string>("Air_MumbaiPort_Transporter");
                _shp_TrackDetail.Air_MumbaiPort_VehicleNo = row.Field<string>("Air_MumbaiPort_VehicleNo");
                _shp_TrackDetail.Air_MumbaiPort_SealNo = row.Field<string>("Air_MumbaiPort_SealNo");
                _shp_TrackDetail.LTL_FlyToAirport_DriverName = row.Field<string>("LTL_FlyToAirport_DriverName");
                _shp_TrackDetail.LTL_FlyToAirport_Transporter = row.Field<string>("LTL_FlyToAirport_Transporter");
                _shp_TrackDetail.LTL_FlyToAirport_VehicleNo = row.Field<string>("LTL_FlyToAirport_VehicleNo");
                _shp_TrackDetail.LTL_FlyToAirport_SealNo = row.Field<string>("LTL_FlyToAirport_SealNo");
                _shp_TrackDetail.LTL_MumbaiTransport_DriverName = row.Field<string>("LTL_MumbaiTransport_DriverName");
                _shp_TrackDetail.LTL_MumbaiTransport_Transporter = row.Field<string>("LTL_MumbaiTransport_Transporter");
                _shp_TrackDetail.LTL_MumbaiTransport_VehicleNo = row.Field<string>("LTL_MumbaiTransport_VehicleNo");
                _shp_TrackDetail.LTL_MumbaiTransport_SealNo = row.Field<string>("LTL_MumbaiTransport_SealNo");
                _shp_TrackDetail.LTL_MumbaiPort_DriverName = row.Field<string>("LTL_MumbaiPort_DriverName");
                _shp_TrackDetail.LTL_MumbaiPort_Transporter = row.Field<string>("LTL_MumbaiPort_Transporter");
                _shp_TrackDetail.LTL_MumbaiPort_VehicleNo = row.Field<string>("LTL_MumbaiPort_VehicleNo");
                _shp_TrackDetail.LTL_MumbaiPort_SealNo = row.Field<string>("LTL_MumbaiPort_SealNo");
                _shp_TrackDetail.Rail_FlyToRail_DriverName = row.Field<string>("Rail_FlyToRail_DriverName");
                _shp_TrackDetail.Rail_FlyToRail_Transporter = row.Field<string>("Rail_FlyToRail_Transporter");
                _shp_TrackDetail.Rail_FlyToRail_VehicleNo = row.Field<string>("Rail_FlyToRail_VehicleNo");
                _shp_TrackDetail.Rail_FlyToRail_SealNo = row.Field<string>("Rail_FlyToRail_SealNo");
                _shp_TrackDetail.Rail_MumbaiPort_DriverName = row.Field<string>("Rail_MumbaiPort_DriverName");
                _shp_TrackDetail.Rail_MumbaiPort_Transporter = row.Field<string>("Rail_MumbaiPort_Transporter");
                _shp_TrackDetail.Rail_MumbaiPort_VehicleNo = row.Field<string>("Rail_MumbaiPort_VehicleNo");
                _shp_TrackDetail.Rail_MumbaiPort_SealNo = row.Field<string>("Rail_MumbaiPort_SealNo");
            }            


            return _shp_TrackDetail;
        }


        public void SaveDetail(tblShpTrackDetail objShpTrackDetail)
        {
            string MS_LoginName = HttpContext.Current.Session["LoginName"].ToString();
            string str = " Select * from shp_TrackDetail where ChallanNo = '" + objShpTrackDetail.ChallanNo + "' ";
            DataTable ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

            if (ds.Rows.Count > 0)
            {
                str = " update shp_TrackDetail Set FullLoad_DriverName='" + objShpTrackDetail.FullLoad_DriverName + "'";
                str += " ,FullLoad_Transporter='" + objShpTrackDetail.FullLoad_Transporter + "',FullLoad_VehicleNo='" + objShpTrackDetail.FullLoad_VehicleNo + "' ";
                str += " ,FullLoad_SealNo='" + objShpTrackDetail.FullLoad_SealNo + "',Air_FlyToAirport_DriverName='" + objShpTrackDetail.Air_FlyToAirport_DriverName + "' ";
                str += " ,Air_FlyToAirport_Transporter='" + objShpTrackDetail.Air_FlyToAirport_Transporter + "',Air_FlyToAirport_VehicleNo='" + objShpTrackDetail.Air_FlyToAirport_VehicleNo + "' ";
                str += " ,Air_FlyToAirport_SealNo='" + objShpTrackDetail.Air_FlyToAirport_SealNo + "',Air_MumbaiPort_DriverName='" + objShpTrackDetail.Air_MumbaiPort_DriverName + "' ";
                str += " ,Air_MumbaiPort_Transporter='" + objShpTrackDetail.Air_MumbaiPort_Transporter + "',Air_MumbaiPort_VehicleNo='" + objShpTrackDetail.Air_MumbaiPort_VehicleNo + "' ";
                str += " ,Air_MumbaiPort_SealNo='" + objShpTrackDetail.Air_MumbaiPort_SealNo + "',LTL_FlyToAirport_DriverName='" + objShpTrackDetail.LTL_FlyToAirport_DriverName + "' ";
                str += " ,LTL_FlyToAirport_Transporter='" + objShpTrackDetail.LTL_FlyToAirport_Transporter + "',LTL_FlyToAirport_VehicleNo='" + objShpTrackDetail.LTL_FlyToAirport_VehicleNo + "' ";
                str += " ,LTL_FlyToAirport_SealNo='" + objShpTrackDetail.LTL_FlyToAirport_SealNo + "',LTL_MumbaiTransport_DriverName='" + objShpTrackDetail.LTL_MumbaiTransport_DriverName + "' ";
                str += " ,LTL_MumbaiTransport_Transporter='" + objShpTrackDetail.LTL_MumbaiTransport_Transporter + "',LTL_MumbaiTransport_VehicleNo='" + objShpTrackDetail.LTL_MumbaiTransport_VehicleNo + "' ";
                str += " ,LTL_MumbaiTransport_SealNo='" + objShpTrackDetail.LTL_MumbaiTransport_SealNo + "',LTL_MumbaiPort_DriverName='" + objShpTrackDetail.LTL_MumbaiPort_DriverName + "' ";
                str += " ,LTL_MumbaiPort_Transporter='" + objShpTrackDetail.LTL_MumbaiPort_Transporter + "',LTL_MumbaiPort_VehicleNo='" + objShpTrackDetail.LTL_MumbaiPort_VehicleNo + "' ";
                str += " ,LTL_MumbaiPort_SealNo='" + objShpTrackDetail.LTL_MumbaiPort_SealNo + "',Rail_FlyToRail_DriverName='" + objShpTrackDetail.Rail_FlyToRail_DriverName + "' ";
                str += " ,Rail_FlyToRail_Transporter='" + objShpTrackDetail.Rail_FlyToRail_Transporter + "',Rail_FlyToRail_VehicleNo='" + objShpTrackDetail.Rail_FlyToRail_VehicleNo + "' ";
                str += " ,Rail_FlyToRail_SealNo='" + objShpTrackDetail.Rail_FlyToRail_SealNo + "',Rail_MumbaiPort_DriverName='" + objShpTrackDetail.Rail_MumbaiPort_DriverName + "' ";
                str += " ,Rail_MumbaiPort_Transporter='" + objShpTrackDetail.Rail_MumbaiPort_Transporter + "',Rail_MumbaiPort_VehicleNo='" + objShpTrackDetail.Rail_MumbaiPort_VehicleNo + "' ";
                str += " ,Rail_MumbaiPort_SealNo='" + objShpTrackDetail.Rail_MumbaiPort_SealNo + "',DTTM=getdate(),UpdateUser ='" + MS_LoginName + "' ";
                str += "  where ChallanNo = '" + objShpTrackDetail.ChallanNo + "'  ";

            }
            else
            {
                str = " insert into shp_TrackDetail (ChallanNo,FullLoad_DriverName,FullLoad_Transporter,FullLoad_VehicleNo,FullLoad_SealNo ";
                str += "  ,Air_FlyToAirport_DriverName,Air_FlyToAirport_Transporter,Air_FlyToAirport_VehicleNo,Air_FlyToAirport_SealNo ";
                str += "  ,Air_MumbaiPort_DriverName,Air_MumbaiPort_Transporter,Air_MumbaiPort_VehicleNo,Air_MumbaiPort_SealNo ";
                str += "  ,LTL_FlyToAirport_DriverName,LTL_FlyToAirport_Transporter,LTL_FlyToAirport_VehicleNo,LTL_FlyToAirport_SealNo ";
                str += "  ,LTL_MumbaiTransport_DriverName,LTL_MumbaiTransport_Transporter,LTL_MumbaiTransport_VehicleNo,LTL_MumbaiTransport_SealNo ";
                str += "  ,LTL_MumbaiPort_DriverName,LTL_MumbaiPort_Transporter,LTL_MumbaiPort_VehicleNo,LTL_MumbaiPort_SealNo ";
                str += "  ,Rail_FlyToRail_DriverName,Rail_FlyToRail_Transporter,Rail_FlyToRail_VehicleNo,Rail_FlyToRail_SealNo ";
                str += "  ,Rail_MumbaiPort_DriverName,Rail_MumbaiPort_Transporter,Rail_MumbaiPort_VehicleNo,Rail_MumbaiPort_SealNo ";
                str += "  ,EntryUser,EntryDTTM )  ";
                str += " values ('" + objShpTrackDetail.ChallanNo + "','" + objShpTrackDetail.FullLoad_DriverName + "','" + objShpTrackDetail.FullLoad_Transporter + "','" + objShpTrackDetail.FullLoad_VehicleNo + "','" + objShpTrackDetail.FullLoad_SealNo + "'";
                str += "  ,'" + objShpTrackDetail.Air_FlyToAirport_DriverName + "','" + objShpTrackDetail.Air_FlyToAirport_Transporter + "','" + objShpTrackDetail.Air_FlyToAirport_VehicleNo + "','" + objShpTrackDetail.Air_FlyToAirport_SealNo + "'";
                str += "  ,'" + objShpTrackDetail.Air_MumbaiPort_DriverName + "','" + objShpTrackDetail.Air_MumbaiPort_Transporter + "','" + objShpTrackDetail.Air_MumbaiPort_VehicleNo + "','" + objShpTrackDetail.Air_MumbaiPort_SealNo + "'";
                str += "  ,'" + objShpTrackDetail.LTL_FlyToAirport_DriverName + "','" + objShpTrackDetail.LTL_FlyToAirport_Transporter + "','" + objShpTrackDetail.LTL_FlyToAirport_VehicleNo + "','" + objShpTrackDetail.LTL_FlyToAirport_SealNo + "'";
                str += "  ,'" + objShpTrackDetail.LTL_MumbaiTransport_DriverName + "','" + objShpTrackDetail.LTL_MumbaiTransport_Transporter + "','" + objShpTrackDetail.LTL_MumbaiTransport_VehicleNo + "','" + objShpTrackDetail.LTL_MumbaiTransport_SealNo + "'";
                str += "  ,'" + objShpTrackDetail.LTL_MumbaiPort_DriverName + "','" + objShpTrackDetail.LTL_MumbaiPort_Transporter + "','" + objShpTrackDetail.LTL_MumbaiPort_VehicleNo + "','" + objShpTrackDetail.LTL_MumbaiPort_SealNo + "'";
                str += "  ,'" + objShpTrackDetail.Rail_FlyToRail_DriverName + "','" + objShpTrackDetail.Rail_FlyToRail_Transporter + "','" + objShpTrackDetail.Rail_FlyToRail_VehicleNo + "','" + objShpTrackDetail.Rail_FlyToRail_SealNo + "'";
                str += "  ,'" + objShpTrackDetail.Rail_MumbaiPort_DriverName + "','" + objShpTrackDetail.Rail_MumbaiPort_Transporter + "','" + objShpTrackDetail.Rail_MumbaiPort_VehicleNo + "','" + objShpTrackDetail.Rail_MumbaiPort_SealNo + "'";
                str += "  ,'" + MS_LoginName + "',getdate()  )  ";
            }

            SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
        }

        public DataTable GetData(string ChallanNo, string fromDate, string toDate)
        {
            string MS_LoginName = HttpContext.Current.Session["LoginName"].ToString();
            DataSet ds = new DataSet();

            string str = " Select C.Company ,S.GST_InvNo,isnull(B.PONUMBER_BREAKUP,EOD.PONUMBER) PONUMBER,S.GACDate,S.shipped_mode  ";
            str += " 	,sum(P.S1+P.S2+P.S3+P.S4+P.s5+P.S6+P.S7+P.S8+P.S9+P.S10+P.S11+P.S12+P.S13+P.S14+P.S15) Qty,(S.contto - S.contfr)+1 box ";
            str += "	,G.WebTelEwayBillDateTime,G.ExpShipDtls_Loc,PC.Crtn_NetWeight ";
            str += "	,St.FullLoad_DriverName	,ST.FullLoad_Transporter,ST.FullLoad_VehicleNo,ST.FullLoad_SealNo ";
            str += "	,ST.Air_FlyToAirport_DriverName,ST.Air_FlyToAirport_Transporter,ST.Air_FlyToAirport_VehicleNo,ST.Air_FlyToAirport_SealNo ";
            str += "	,ST.Air_MumbaiPort_DriverName,ST.Air_MumbaiPort_Transporter,ST.Air_MumbaiPort_VehicleNo,ST.Air_MumbaiPort_SealNo ";
            str += "	,ST.LTL_FlyToAirport_DriverName,ST.LTL_FlyToAirport_Transporter,ST.LTL_FlyToAirport_VehicleNo,ST.LTL_FlyToAirport_SealNo ";
            str += "	,ST.LTL_MumbaiTransport_DriverName,ST.LTL_MumbaiTransport_Transporter,ST.LTL_MumbaiTransport_VehicleNo,ST.LTL_MumbaiTransport_SealNo ";
            str += "	,ST.LTL_MumbaiPort_DriverName,ST.LTL_MumbaiPort_Transporter,ST.LTL_MumbaiPort_VehicleNo,ST.LTL_MumbaiPort_SealNo ";
            str += "	,ST.Rail_FlyToRail_DriverName,ST.Rail_FlyToRail_Transporter,ST.Rail_FlyToRail_VehicleNo,ST.Rail_FlyToRail_SealNo ";
            str += "	,ST.Rail_MumbaiPort_DriverName,ST.Rail_MumbaiPort_Transporter,ST.Rail_MumbaiPort_VehicleNo,ST.Rail_MumbaiPort_SealNo ";
            str += "from Production P  ";
            str += "	Left join SHP_DETAIL S on P.id = S.prod_ref_id  ";
            str += "	Left join PREMISES PR on PR.CompCode = P.CompCode ";
            str += "	Left join company C on C.id = PR.companyid ";
            str += "	Left Join Export_Order_Detail EOD on EOD.EDP_NUMBER = P.edpNo ";
            str += "	Left join BOBreakup B on B.EDP_NUMBER_BREAKUP = P.edpNo  ";
            str += "	Left Join shp_TrackDetail ST on ST.ChallanNo = P.Ch_Ord_No ";
            str += "	Left join tblGst_Inv G on S.GST_InvNo = G.InvNo ";
            str += "	Left join Production_Carton PC on PC.Ch_Ord_No = P.Ch_Ord_No ";
            str += "where 1=1 ";
            if (ChallanNo != "")
                str += " and P.Ch_Ord_No = '" + ChallanNo + "' ";
            str += "Group by  C.Company ,S.GST_InvNo,isnull(B.PONUMBER_BREAKUP,EOD.PONUMBER),S.GACDate,S.shipped_mode,S.contto,S.contfr ";
            str += ",G.WebTelEwayBillDateTime,G.ExpShipDtls_Loc,PC.Crtn_NetWeight ";
            str += "	,St.FullLoad_DriverName,ST.FullLoad_Transporter,ST.FullLoad_VehicleNo,ST.FullLoad_SealNo ";
            str += "	,ST.Air_FlyToAirport_DriverName,ST.Air_FlyToAirport_Transporter,ST.Air_FlyToAirport_VehicleNo,ST.Air_FlyToAirport_SealNo ";
            str += "	,ST.Air_MumbaiPort_DriverName,ST.Air_MumbaiPort_Transporter,ST.Air_MumbaiPort_VehicleNo,ST.Air_MumbaiPort_SealNo ";
            str += "	,ST.LTL_FlyToAirport_DriverName,ST.LTL_FlyToAirport_Transporter,ST.LTL_FlyToAirport_VehicleNo,ST.LTL_FlyToAirport_SealNo ";
            str += "	,ST.LTL_MumbaiTransport_DriverName,ST.LTL_MumbaiTransport_Transporter,ST.LTL_MumbaiTransport_VehicleNo,ST.LTL_MumbaiTransport_SealNo ";
            str += "	,ST.LTL_MumbaiPort_DriverName,ST.LTL_MumbaiPort_Transporter,ST.LTL_MumbaiPort_VehicleNo,ST.LTL_MumbaiPort_SealNo ";
            str += "	,ST.Rail_FlyToRail_DriverName,ST.Rail_FlyToRail_Transporter,ST.Rail_FlyToRail_VehicleNo,ST.Rail_FlyToRail_SealNo ";
            str += "	,ST.Rail_MumbaiPort_DriverName,ST.Rail_MumbaiPort_Transporter,ST.Rail_MumbaiPort_VehicleNo,ST.Rail_MumbaiPort_SealNo ";

            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

            return ds.Tables[0];
        }



    }
}

