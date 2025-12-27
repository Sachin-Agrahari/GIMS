using EntityClass;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public class Style_Measurement
    {
        public string InsertMeasurementEntry(tbl_Style_Measurement _Style_Measurement)
        {
            string str = "";
            if (_Style_Measurement.id == 0)
            {
                str = "insert into tbl_Style_Measurement(Key_Number,StyleId,SizeType,FabricType,PointofMeasurement,tolerance ";
                str += ", S1, S2, S3, S4, S5, S6, S7, S8, S9, S10, S11, S12, S13, S14, S15, EntryDT, EntryBy, UpdateDT, UpdateBy)  ";
                str += "values('" + _Style_Measurement.Key_Number + "','" + _Style_Measurement.StyleId + "','" + _Style_Measurement.SizeType + "','" + _Style_Measurement.FabricType
                    + "','" + _Style_Measurement.PointofMeasurement + "'," + _Style_Measurement.tolerance
                    + "," + _Style_Measurement.S1 + "," + _Style_Measurement.S2 + "," + _Style_Measurement.S3 + "," + _Style_Measurement.S4 + "," + _Style_Measurement.S5
                    + "," + _Style_Measurement.S6 + "," + _Style_Measurement.S7 + "," + _Style_Measurement.S8 + "," + _Style_Measurement.S9 + "," + _Style_Measurement.S10
                    + "," + _Style_Measurement.S11 + "," + _Style_Measurement.S12 + "," + _Style_Measurement.S13 + "," + _Style_Measurement.S14 + "," + _Style_Measurement.S15
                    + ",getdate(),'" + _Style_Measurement.EntryBy + "',getdate(),'" + _Style_Measurement.UpdateBy + "')";
            }
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            return "Record save successfully";
        }


        public List<tbl_Style_Measurement> GetStyle_Measurement(string Key_Number, int Style,int AddBlankRow)
        {
            string str = " Select * from tbl_Style_Measurement where Key_Number ='" + Key_Number + "'  and STYLEID =  '" + Style + "' ";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            List<tbl_Style_Measurement> _Measurement = new List<tbl_Style_Measurement>();

            if(AddBlankRow == 1)
            {
                _Measurement.Add(new tbl_Style_Measurement
                {
                    Key_Number = Key_Number,
                    StyleId = Style,
                    FabricType = "",
                    PointofMeasurement = "",
                    tolerance = null,
                    S1 = null,
                    S2 = null,
                    S3 = null,
                    S4 = null,
                    S5 = null,
                    S6 = null,
                    S7 = null,
                    S8 = null,
                    S9 = null,
                    S10 = null,
                    S11 = null,
                    S12 = null,
                    S13 = null,
                    S14 = null,
                    S15 = null,
                });
            }
            foreach (DataRow dr in dt.Rows)
            {
                _Measurement.Add(new tbl_Style_Measurement
                {
                    Key_Number = Key_Number,
                    StyleId = Style,
                    id = CommonModule.ConvertStringToInt(dr["id"].ToString()),
                    SizeType = CommonModule.ConvertStringToInt(dr["SizeType"].ToString()),
                    FabricType = dr["FabricType"].ToString(),
                    PointofMeasurement = dr["PointofMeasurement"].ToString(),
                    tolerance = CommonModule.ConvertStringToInt(dr["tolerance"].ToString()),
                    S1 = CommonModule.ConvertStringToFloat(dr["S1"].ToString()),
                    S2 = CommonModule.ConvertStringToFloat(dr["S2"].ToString()),
                    S3 = CommonModule.ConvertStringToFloat(dr["S3"].ToString()),
                    S4 = CommonModule.ConvertStringToFloat(dr["S4"].ToString()),
                    S5 = CommonModule.ConvertStringToFloat(dr["S5"].ToString()),
                    S6 = CommonModule.ConvertStringToFloat(dr["S6"].ToString()),
                    S7 = CommonModule.ConvertStringToFloat(dr["S7"].ToString()),
                    S8 = CommonModule.ConvertStringToFloat(dr["S8"].ToString()),
                    S9 = CommonModule.ConvertStringToFloat(dr["S9"].ToString()),
                    S10 = CommonModule.ConvertStringToFloat(dr["S10"].ToString()),
                    S11 = CommonModule.ConvertStringToFloat(dr["S11"].ToString()),
                    S12 = CommonModule.ConvertStringToFloat(dr["S12"].ToString()),
                    S13 = CommonModule.ConvertStringToFloat(dr["S13"].ToString()),
                    S14 = CommonModule.ConvertStringToFloat(dr["S14"].ToString()),
                    S15 = CommonModule.ConvertStringToFloat(dr["S15"].ToString()),
                });
            }

            return _Measurement;
        }






    }
}
