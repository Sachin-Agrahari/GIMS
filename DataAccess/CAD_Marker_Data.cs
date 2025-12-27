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
    public class CAD_Marker_Data
    {

        public void Sp_CadMarker_PostDetail(int? MasterID, string Desc)
        {

            string str = "Sp_CadMarker_PostDetail " + MasterID + ",'" + Desc + "'";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

        }

        public int Sp_CadMarker_PostDetail(string Key_Number, string STYLEID, string FabricID, string PRINTID, string COLOURID
            , string TypeofMarker, string FabricType, string Descr,string MatType,int? AccessoryId, string AccTypeIds, int? SizeId)
        {
            int ret = 0;
            string str = " Select count(*) from Final_Cutting_Avg_Detail where Key_Number ='" + Key_Number + "' ";
            str += " and STYLEID in (select item from dbo.split('" + STYLEID + "',',')) ";
            str += " and FabricID  in (select item from dbo.split('" + FabricID + "',',')) ";
            str += " and PRINTID  in (select item from dbo.split('" + PRINTID + "',',')) ";
            str += " and COLOURID  in (select item from dbo.split('" + COLOURID + "',',')) ";
            str += "  and TypeofMarker= '" + TypeofMarker + "' and FabricType =  '" + FabricType + "' and Descr =  '" + Descr + "' ";
            str += "  and MatType= '" + MatType + "'  and AccessoryId= '" + AccessoryId + "'  and AccTypeId in (select item from dbo.split('" + AccTypeIds + "',','))   and SizeId= '" + SizeId + "' ";
            ret = Convert.ToInt32(SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str));

            return ret;
        }

    }
}