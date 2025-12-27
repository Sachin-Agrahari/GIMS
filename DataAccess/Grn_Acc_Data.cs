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
    public class Grn_Acc_Data
    {
        PremisesU objPre = new PremisesU();
        public List<Dictionary<string, object>> GetGrnAccList(string CompCode, int BuyerId, int StyleId)
        {
            string str = " Select Grn_no,PM.Name Buyer,PM.id BuyerId,S.STYLENO,S.id StyleId,Key_Number,A.Accessory ,A.id AccessoryId,isnull(Z.SIZEs,'') SIZEs,isnull(Z.id,0) SizeId,isnull(C.NAME,'') Colour ";
            str += "     , isnull(C.id,0) ColourId, T.[Type],T.id TypeID, sum(Recvd_qty) Recvd_qty,Convert(varchar,Max(InspectionDate),106) InspectionDate ";
            str += " from grn_acc GR ";
            str += "     Left Join PTY_MT PM on GR.Buyer = PM.id  ";
            str += "     Left Join Style S on GR.Style = S.id ";
            str += "     Left Join [Accessory] A on GR.Accessory = A.id ";
            str += "     Left Join [Type] T on GR.[Type] = T.id ";
            str += "     Left Join [COLOUR] C on GR.[Colour] = C.id ";
            str += "     Left Join [Size1] Z on GR.Size = Z.id ";
            str += " where  GR.Compcode = '" + CompCode + "' and  GR.Buyer = '" + BuyerId + "' and  GR.Style = '" + StyleId + "' and  GR.Key_Number in (Select Key_Number from EXPORT_ORDER where ShippedStatus  in (0,3)) ";
            str += " Group by GRn_no,PM.Name,PM.id,S.STYLENO,S.id,Key_Number,A.Accessory,A.id,Z.SIZEs,Z.id,COLOUR,C.NAME,C.id,T.[Type],T.id ";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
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

        public List<Dictionary<string, object>> GetBaleAccBuyer(string CompCode, string LoginCode, string MatType)
        {
            string str = objPre.GetFourPointPermissionUnitQuery(LoginCode)  + "  Select PM.Alias Name ,PM.id from Grn_Acc G  ";
            str += "  inner Join EXPORT_ORDER Eo on G.Key_Number = Eo.KEY_NUMBER ";
            str += "left join bale_detail B on B.grn_no = G.Grn_no ";
            str += "Inner Join PTY_MT PM on PM.id = Eo.BUYER_NAME ";
            str += "where Eo.ShippedStatus  in (0,3) and B.MatType='" + MatType + "' and B.bale_id is not null   ";
            // if (CompCode != "" && CompCode != null)
            str += " and ( G.CompCode = '" + CompCode + "' OR G.CompCode in (  Select CompCode from PREMISES where id in (Select PremisesID from #tempPre)) )";
            str += "Group by PM.Alias,PM.id Order by PM.Alias ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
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


        public List<Dictionary<string, object>> GetBaleAccStyle(string CompCode, int BuyerID, string LoginCode, string MatType)
        {
            string str = objPre.GetFourPointPermissionUnitQuery(LoginCode) + " Select S.StyleNo,S.id from Grn_Acc G ";
            str += " inner Join EXPORT_ORDER Eo on G.Key_Number = Eo.KEY_NUMBER ";
            str += " left join bale_detail B on B.grn_no = G.Grn_no ";
            str += " Inner Join PTY_MT PM on PM.id = Eo.BUYER_NAME ";
            str += " inner Join Style S on S.id = G.Style ";
            str += " where Eo.ShippedStatus  in (0,3) and B.MatType='" + MatType + "' and B.bale_id is not null and Eo.BUYER_NAME = " + BuyerID;
            //if (CompCode != "" && CompCode != null)
            str += " and ( G.CompCode = '" + CompCode + "' OR G.CompCode in (  Select CompCode from PREMISES where id in (Select PremisesID from #tempPre)) )";
            str += " Group by S.STYLENO,S.id Order by S.STYLENO ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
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


        public List<Dictionary<string, object>> GetStyleAccGrnNo(string compcode, int StyleId, string SearchRoll, string LoginCode)
        {
            string str = @"  Select gf.Grn_no,sum(gf.Recvd_qty) GrnQty,NoOfBales, Passed , failed , pending
                    from grn_Acc gf Inner join (Select grn_no,count(Role_No) NoOfBales
								,sum(case when isnull(Passfail,'') ='pass' then 1 else 0 end) Passed
                                ,sum(case when isnull(Passfail,'') ='fail' then 1 else 0 end) failed
                                ,sum(case when isnull(Passfail,'') not in ('pass','fail') then 1 else 0 end) pending
								from bale_detail where MatType='A'  ";
            if (SearchRoll != null && SearchRoll != "")
                str += " and bale_no = '" + SearchRoll + "'";
            str += @" Group by grn_no) B on B.grn_no = gf.Grn_no Left join EXPORT_ORDER EO on gf.Key_Number = EO.KEY_NUMBER 
                    where EO.ShippedStatus in (0, 3) and gf.Style = " + StyleId + "  ";


            str += " Group by  gf.Grn_no,NoOfBales, Passed , failed , pending Order by   gf.Grn_no ";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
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

        public List<En_Accessory> GetBaleAccessory(string GRN_No, int? StyleId, string SearchRoll, int GrnWise = 0)
        {
            string str = " ";
            str = " Select f.id,f.Accessory from Bale_Detail g left Join Accessory f on g.AccessoryId = f.id where g.Mattype='A' and 1=1  ";

            if (StyleId != null && StyleId > 0 && GrnWise == 0)
                str += " and StyleId ='" + StyleId + "'    ";

            if (SearchRoll != null && SearchRoll != "")
                str += " and bale_no = '" + SearchRoll + "'";

            if (GRN_No != null && GRN_No != "ALL")
                str += " and grn_no ='" + GRN_No + "'    ";
            str += " group by f.id,f.Accessory  ORder by f.Accessory   ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            List<En_Accessory> _fabrics = new List<En_Accessory>();
            foreach (DataRow dr in dt.Rows)
            {
                _fabrics.Add(new En_Accessory
                {
                    id = CommonModule.ConvertStringToInt(dr["id"].ToString()),
                    AccessoryID = CommonModule.ConvertStringToInt(dr["id"].ToString()),
                    Accessory = dr["Accessory"].ToString()
                });
            }
            return _fabrics;
        }

        public List<tblType> GetBaleAccessoryType(string GRN_No, int AccessoryID , int? StyleId, string SearchRoll, int GrnWise = 0)
        {
            string str = " Select P.id,isnull(P.[Type],'') Name from Bale_Detail g left Join [Type] P on g.[TypeID] = P.id where   g.Mattype='A' and G.AccessoryId = " + AccessoryID;

            if (GRN_No != null && GRN_No != "ALL")
                str += " and grn_no ='" + GRN_No + "'    ";

            if (SearchRoll != null && SearchRoll != "")
                str += " and bale_no = '" + SearchRoll + "'";

            if (StyleId != null && StyleId > 0 && GrnWise == 0)
                str += " and StyleId = '" + StyleId + "'    ";

            str += "  group by P.id,P.[Type] ORder by P.[Type] ";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            List<tblType> _prints = new List<tblType>();
            foreach (DataRow dr in dt.Rows)
            {
                _prints.Add(new tblType
                {
                    id = CommonModule.ConvertStringToInt(dr["id"].ToString()),
                    TYPE = dr["Name"].ToString()
                });
            }
            return _prints;
        }


        public List<tblSize> GetGrnAccessorySize(string GRN_No, int AccessoryID, int TypeId, int? StyleId, string SearchRoll, int GrnWise = 0)
        {
            string str = " Select P.id,isnull(P.[SIZEs],'') Name from Bale_Detail g left Join [Size1] P on g.[SizeID] = P.id where   g.Mattype='A' and G.AccessoryId = " + AccessoryID;
            str += " and TypeID ='" + TypeId + "'    ";
            if (GRN_No != null && GRN_No != "ALL")
                str += " and grn_no ='" + GRN_No + "'    ";

            if (SearchRoll != null && SearchRoll != "")
                str += " and bale_no = '" + SearchRoll + "'";

            if (StyleId != null && StyleId > 0 && GrnWise == 0)
                str += " and StyleId = '" + StyleId + "'    ";

            str += "  group by P.id,P.[SIZEs] ORder by P.[SIZEs] ";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            List<tblSize> _colours = new List<tblSize>();
            foreach (DataRow dr in dt.Rows)
            {
                _colours.Add(new tblSize
                {
                    id = CommonModule.ConvertStringToInt(dr["id"].ToString()),
                    Size = dr["Name"].ToString()
                });
            }
            return _colours;
        }

        public List<COLOUR> GetBaleAccessoryColour(string GRN_No, int AccessoryID, int TypeId, int SizeId, int? StyleId, string SearchRoll, int GrnWise = 0)
        {
            string str = " "; 
                str = " Select C.id,isnull(C.Name,'') Name from Bale_Detail g left Join Colour C on g.Colour = C.id where  g.Mattype='A' and  G.AccessoryId = " + AccessoryID + "    ";
            str += " and TypeID ='" + TypeId + "'    ";
            str += " and SizeID ='" + SizeId + "'    ";
            if (StyleId != null && StyleId > 0 && GrnWise == 0)
                str += " and StyleId ='" + StyleId + "'    ";

            if (SearchRoll != null && SearchRoll != "")
                str += " and bale_no = '" + SearchRoll + "'";

            if (GRN_No != null && GRN_No != "ALL")
                str += " and grn_no ='" + GRN_No + "'    ";
            str += " group by C.id,C.Name Order by C.Name  ";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            List<COLOUR> _colours = new List<COLOUR>();
            foreach (DataRow dr in dt.Rows)
            {
                _colours.Add(new COLOUR
                {
                    id = CommonModule.ConvertStringToInt(dr["id"].ToString()),
                    NAME = dr["Name"].ToString()
                });
            }
            return _colours;
        }

      



    }
}