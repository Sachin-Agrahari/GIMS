using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GIMS.ExportOrder.Entry.GRN.GRN_AgainstPO
{
    public partial class GRN_BaleDetails : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var CompCode = Session["CookieConnection"].ToString();
            var UserId = Session["LoginName"].ToString();
            var ApiPort = "http://localhost:50229/api/";
            ApiPort = ConfigurationManager.AppSettings["ApiPort"].ToString();

            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + ApiPort + "','" + CompCode + "','" + UserId + "');", true);
        }

        public class BaleDetail
        {
            public int bale_id { get; set; }
            public string Role_No { get; set; }
            public string Style { get; set; }
            public string Bale_No { get; set; }
            public string Quantity { get; set; }
            public string Passed_Qty { get; set; }
            public string Rejected_Qty { get; set; }
            public string Un_InspectedQty { get; set; }
            public string Shortage_Qty { get; set; }
            public string Lot_No { get; set; }
            public string Shade { get; set; }
            public string MillRole_No { get; set; }
            public string MillLot_No { get; set; }
            public string UsedStyle { get; set; }
        }

        [WebMethod]
        public static string saveRemarks(string GRN_NO, string Date, string Remarks)
        {
            if (string.IsNullOrEmpty(GRN_NO) || string.IsNullOrEmpty(Date) || string.IsNullOrEmpty(Remarks))
            {
                return "All Fields Required";
            }
            if (Date != "" && Date != "null")
            {
                string str = " Update Grn_Fab Set InspectionDate='" + Date + "',InspectionRemark='"+ Remarks  + "'  where Grn_no = '" + GRN_NO + "' ";// and Compcode = '" + Compcode + "' ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
                return "Saved successfully";
            }
            return "";

        }

        [WebMethod]
        public static string SaveRecord(string Compcode,string Grn_No, string Fabric, string Colour,string PrintId,string QualityId, BaleDetail[] BaleDetail
            ,string User,int StyleId,string InspectionDate,string MatType,string AccessoryID,string TypeID,string SizeID)
        {
            var ret = "";
            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            conn.Open();
            using (SqlTransaction trans = conn.BeginTransaction(IsolationLevel.ReadUncommitted))
            {
                try
                {
                    ret = "Enter Bale No";

                    //if (InspectionDate != "" && InspectionDate != "null")
                    //{
                    //    string str = " Update Grn_Fab Set InspectionDate='"+ InspectionDate + "'  where Grn_no = '" + Grn_No + "' and Compcode = '" + Compcode + "' ";
                    //    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
                    //    ret = "Inspection Date Saved";
                    //}

                    //string strDelBale = "Delete from  Bale_Detail  where Grn_no='" + Grn_No + "' and Fabric ='" + Fabric + "' and Colour  = '"+ Colour + "' and [Print]  = '" + PrintId + "' and quality  = '" + QualityId + "' and StyleId  = '" + StyleId + "' ";
                    //SqlHelper.ExecuteNonQuery(trans, CommandType.Text, strDelBale).ToString();
                    
                    foreach (BaleDetail Balerow in BaleDetail.ToList())
                    {

                        if (Balerow.Bale_No != "" && Balerow.Bale_No != "0")
                        {
                            if (Balerow.bale_id == 0 || Balerow.bale_id <= 0)
                            {
                                string strBale = " insert into Bale_detail(grn_id,Role_No,bale_no,quantity,bale_pass_qty,bale_rej_qty, ";
                                strBale += " bale_uni_qty,Width,grn_no,code,Fabric,[Print],Colour,quality,unit,Yardqty,layerlength,shortage,CompCode,Npo_no,UnitId,Lot_No,Shade,UserName,DTTM,StyleId,IsFR,Mattype,MillRole_No,MillLot_No,TypeId,SizeId,AccessoryId,UsedStyle ) ";

                                strBale += " values(NULL,'" + Balerow.Role_No + "','" + Balerow.Bale_No + "','" + Balerow.Quantity + "','" + Balerow.Passed_Qty + "','" + Balerow.Rejected_Qty + "'";
                                strBale += " ,'" + Balerow.Un_InspectedQty + "','0','" + Grn_No + "','0','" + Fabric + "'";
                                strBale += " ,'" + PrintId + "','" + Colour + "','" + QualityId + "',NULL,0,0,0,'" + Compcode + "',NULL,NULL,'" + Balerow.Lot_No + "','" + Balerow.Shade + "','" + User + "',getdate(),'" + Balerow.Style + "','1','" + MatType + "','" + Balerow.MillRole_No + "','" + Balerow.MillLot_No + "','" + TypeID + "','" + SizeID + "','" + AccessoryID + "'," +
                                    "'" + Balerow.UsedStyle + "')";

                                SqlHelper.ExecuteNonQuery(trans, CommandType.Text, strBale).ToString();
                                ret = "Record Saved";
                            }
                            else
                            {
                                string strBale = " UPDATE  Bale_detail SET  Role_No = '" + Balerow.Role_No + "',bale_no = '" + Balerow.Bale_No + "' ,quantity = '" + Balerow.Quantity + "',bale_pass_qty = '" + Balerow.Passed_Qty + "',bale_rej_qty = '" + Balerow.Rejected_Qty + "', ";
                                strBale += " bale_uni_qty = '" + Balerow.Un_InspectedQty + "',grn_no = '" + Grn_No + "',Fabric = '" + Fabric + "',[Print] = '" + PrintId + "',Colour = '" + Colour + "',quality = '" + QualityId + "',CompCode = '" + Compcode + "',Lot_No = '" + Balerow.Lot_No + "'," +
                                    "Shade = '" + Balerow.Shade + "',UsedStyle = '" + Balerow.UsedStyle + "',UserName = '" + User + "',DTTM = GETDATE(),MillRole_No = '" + Balerow.MillRole_No + "' ,MillLot_No = '" + Balerow.MillLot_No + "',StyleId = '" + Balerow.Style + "',TypeId = '" + TypeID + "',SizeId = '" + SizeID + "',AccessoryId = '" + AccessoryID + "'" +
                                    " WHERE bale_id = '" + Balerow.bale_id + "' ";
                                SqlHelper.ExecuteNonQuery(trans, CommandType.Text, strBale).ToString();
                                ret = "Record Update";
                            }
                            
                        }
                        else
                        {
                            string strBale = " DELETE  FROM Bale_detail WHERE bale_id = '" + Balerow.bale_id + "' ";
                            SqlHelper.ExecuteNonQuery(trans, CommandType.Text, strBale).ToString();
                            ret = "Record Delete";
                        }
                    }
                    trans.Commit(); 

                }
                catch(Exception e)
                {
                    trans.Rollback();
                    ret = e.Message;
                   
                }
                finally
                {
                    conn.Close();
                }
            }
            return ret;
        }

        #region Bind Bale Entry
        [WebMethod]
        public static List<Dictionary<string, object>> BindBaleEntry(string Grn_No, string Fabric
            , string Colour,int PrintId,int QualityId,int StyleId,int GrnWise,string MatType,int AccessoryId,int SizeId,int TypeId)
        {

            string str = "";
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            //  Grn_No = "P1709-08-E-W-0174";    

            DataTable dt = new DataTable();
            if (MatType  == "A")
            {
                if (GrnWise == 1)
                {
                    str = "Select Mattype,StyleId,bale_id,isnull(Role_No,0) Role_No, bale_no Bale_No,quantity Quantity,bale_pass_qty Passed_Qty,bale_rej_qty Rejected_Qty,bale_uni_qty Un_InspectedQty,shortage Shortage_Qty ,Shade,isnull(Lot_No,'') Lot_No,ISNULL(Passfail,'') Passfail, isnull(MillRole_No,0) MillRole_No,isnull(MillLot_No,0) MillLot_No,UsedStyle  from Bale_Detail " +
                        " where Grn_no='" + Grn_No + "' and AccessoryId='" + AccessoryId + "'  and Colour='" + Colour + "'  and SizeId ='" + SizeId + "'  and TypeId='" + TypeId + "' and Mattype='" + MatType + "'   Order by bale_id";
                    dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
                    //if (dt.Rows.Count <= 0)
                    //{

                    for (int i = 0; i < 5; i++)
                    {
                        DataRow _Sachin = dt.NewRow();
                        _Sachin["Role_No"] = "0";
                        _Sachin["StyleId"] = StyleId;
                        _Sachin["Bale_No"] = "0";
                        _Sachin["Quantity"] = "0";
                        _Sachin["Passed_Qty"] = "0";
                        _Sachin["Rejected_Qty"] = "0";
                        _Sachin["Un_InspectedQty"] = "0";
                        _Sachin["Shortage_Qty"] = "0";
                        _Sachin["Shade"] = "";
                        _Sachin["Lot_No"] = "";
                        _Sachin["MillRole_No"] = "0";
                        _Sachin["MillLot_No"] = "0";
                        _Sachin["bale_id"] = "0";
                        _Sachin["Passfail"] = "";
                        _Sachin["UsedStyle"] = "";
                        dt.Rows.Add(_Sachin);
                    }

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
                    //}

                }
                else if (GrnWise == 0)
                {
                    str = "Select Mattype,StyleId,bale_id,isnull(Role_No,0) Role_No, bale_no Bale_No,quantity Quantity,bale_pass_qty Passed_Qty,bale_rej_qty Rejected_Qty,bale_uni_qty Un_InspectedQty,shortage Shortage_Qty ,Shade,isnull(Lot_No,'') Lot_No,ISNULL(Passfail,'') Passfail, isnull(MillRole_No,0) MillRole_No,isnull(MillLot_No,0) MillLot_No,UsedStyle  from Bale_Detail " +
                           " where Grn_no='" + Grn_No + "' and AccessoryId='" + AccessoryId + "'  and Colour='" + Colour + "'  and SizeId ='" + SizeId + "'  and TypeId='" + TypeId + "' and StyleId='" + StyleId + "' and Mattype='" + MatType + "'  Order by bale_id";
                    dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
                    //if (dt.Rows.Count <= 0)
                    //{

                    //dt.Clear();
                    //dt.Columns.Add("Role_No");
                    //dt.Columns.Add("Bale_No");
                    //dt.Columns.Add("Quantity");
                    //dt.Columns.Add("Passed_Qty");
                    //dt.Columns.Add("Rejected_Qty");
                    //dt.Columns.Add("Un_InspectedQty");
                    //dt.Columns.Add("Shortage_Qty");
                    //dt.Columns.Add("Shade");
                    //dt.Columns.Add("Lot_No");
                    //dt.Columns.Add("bale_id");

                    for (int i = 0; i < 5; i++)
                    {
                        DataRow _Sachin = dt.NewRow();
                        _Sachin["Role_No"] = "0";
                        _Sachin["StyleId"] = StyleId;
                        _Sachin["Bale_No"] = "0";
                        _Sachin["Quantity"] = "0";
                        _Sachin["Passed_Qty"] = "0";
                        _Sachin["Rejected_Qty"] = "0";
                        _Sachin["Un_InspectedQty"] = "0";
                        _Sachin["Shortage_Qty"] = "0";
                        _Sachin["Shade"] = "";
                        _Sachin["MillRole_No"] = "0";
                        _Sachin["MillLot_No"] = "0";
                        _Sachin["Lot_No"] = "";
                        _Sachin["bale_id"] = "0";
                        _Sachin["Passfail"] = "";
                        _Sachin["UsedStyle"] = "";
                        dt.Rows.Add(_Sachin);
                    }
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

                }
            }
            else
            {
                if (GrnWise == 1)
                {
                    str = "Select Mattype,StyleId,bale_id,isnull(Role_No,0) Role_No, bale_no Bale_No,quantity Quantity,bale_pass_qty Passed_Qty,bale_rej_qty Rejected_Qty,bale_uni_qty Un_InspectedQty,shortage Shortage_Qty ,Shade,isnull(Lot_No,'') Lot_No,ISNULL(Passfail,'') Passfail, isnull(MillRole_No,0) MillRole_No,isnull(MillLot_No,0) MillLot_No,UsedStyle  from Bale_Detail " +
                        " where Grn_no='" + Grn_No + "' and Fabric='" + Fabric + "'  and Colour='" + Colour + "'  and [Print] ='" + PrintId + "'  and quality='" + QualityId + "' and Mattype='" + MatType + "'   Order by bale_id";
                    dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
                    //if (dt.Rows.Count <= 0)
                    //{

                    for (int i = 0; i < 5; i++)
                    {
                        DataRow _Sachin = dt.NewRow();
                        _Sachin["Role_No"] = "0";
                        _Sachin["StyleId"] = StyleId;
                        _Sachin["Bale_No"] = "0";
                        _Sachin["Quantity"] = "0";
                        _Sachin["Passed_Qty"] = "0";
                        _Sachin["Rejected_Qty"] = "0";
                        _Sachin["Un_InspectedQty"] = "0";
                        _Sachin["Shortage_Qty"] = "0";
                        _Sachin["Shade"] = "";
                        _Sachin["Lot_No"] = "";
                        _Sachin["MillRole_No"] = "0";
                        _Sachin["MillLot_No"] = "0";
                        _Sachin["bale_id"] = "0";
                        _Sachin["Passfail"] = "";
                        _Sachin["UsedStyle"] = "";
                        dt.Rows.Add(_Sachin);
                    }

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
                    //}

                }
                else if (GrnWise == 0)
                {
                    str = "Select Mattype,StyleId,bale_id,isnull(Role_No,0) Role_No, bale_no Bale_No,quantity Quantity,bale_pass_qty Passed_Qty,bale_rej_qty Rejected_Qty,bale_uni_qty Un_InspectedQty,shortage Shortage_Qty ,Shade,isnull(Lot_No,'') Lot_No,ISNULL(Passfail,'') Passfail, isnull(MillRole_No,0) MillRole_No,isnull(MillLot_No,0) MillLot_No,UsedStyle  from Bale_Detail " +
                           " where Grn_no='" + Grn_No + "' and Fabric='" + Fabric + "'  and Colour='" + Colour + "'  and [Print] ='" + PrintId + "'  and quality='" + QualityId + "' and StyleId='" + StyleId + "' and Mattype='" + MatType + "'  Order by bale_id";
                    dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
                    //if (dt.Rows.Count <= 0)
                    //{

                    //dt.Clear();
                    //dt.Columns.Add("Role_No");
                    //dt.Columns.Add("Bale_No");
                    //dt.Columns.Add("Quantity");
                    //dt.Columns.Add("Passed_Qty");
                    //dt.Columns.Add("Rejected_Qty");
                    //dt.Columns.Add("Un_InspectedQty");
                    //dt.Columns.Add("Shortage_Qty");
                    //dt.Columns.Add("Shade");
                    //dt.Columns.Add("Lot_No");
                    //dt.Columns.Add("bale_id");

                    for (int i = 0; i < 5; i++)
                    {
                        DataRow _Sachin = dt.NewRow();
                        _Sachin["Role_No"] = "0";
                        _Sachin["StyleId"] = StyleId;
                        _Sachin["Bale_No"] = "0";
                        _Sachin["Quantity"] = "0";
                        _Sachin["Passed_Qty"] = "0";
                        _Sachin["Rejected_Qty"] = "0";
                        _Sachin["Un_InspectedQty"] = "0";
                        _Sachin["Shortage_Qty"] = "0";
                        _Sachin["Shade"] = "";
                        _Sachin["MillRole_No"] = "0";
                        _Sachin["MillLot_No"] = "0";
                        _Sachin["Lot_No"] = "";
                        _Sachin["bale_id"] = "0";
                        _Sachin["Passfail"] = "";
                        _Sachin["UsedStyle"] = "";
                        dt.Rows.Add(_Sachin);
                    }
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

                }
            }
            //else if (Grn_No == "")
            //{
            //    dt.Clear();
            //    dt.Columns.Add("Role_No");
            //    dt.Columns.Add("Bale_No");
            //    dt.Columns.Add("Quantity");
            //    dt.Columns.Add("Passed_Qty");
            //    dt.Columns.Add("Rejected_Qty");
            //    dt.Columns.Add("Un_InspectedQty");
            //    dt.Columns.Add("Shortage_Qty");
            //    dt.Columns.Add("Shade");
            //    dt.Columns.Add("Lot_No");
            //    dt.Columns.Add("bale_id");

            //    for (int i = 0; i < 5; i++)
            //    {
            //        DataRow _Sanjay = dt.NewRow();
            //        _Sanjay["Role_No"] = "0";
            //        _Sanjay["Bale_No"] = "0";
            //        _Sanjay["Quantity"] = "0";
            //        _Sanjay["Passed_Qty"] = "0";
            //        _Sanjay["Rejected_Qty"] = "0";
            //        _Sanjay["Un_InspectedQty"] = "0";
            //        _Sanjay["Shortage_Qty"] = "0";
            //        _Sanjay["Shade"] = "";
            //        _Sanjay["Lot_No"] = "";
            //        _Sanjay["bale_id"] = "0";
            //        dt.Rows.Add(_Sanjay);
            //    }
            //}


           
           
            return rows;
        }
        #endregion

        [WebMethod]
        public static List<Dictionary<string, object>> GetStyleGrnNo(string CompCode, int BuyerId, int StyleId,string MatType)
        {
            string tableName = (MatType == "A") ? "grn_acc" : "grn_fab";
            string str = " Select Grn_no  ";
            str += " from "+ tableName + " GR ";
            str += "     Left Join PTY_MT PM on GR.Buyer = PM.id  ";
            str += "     inner Join VW_FR_SubStyle VW on VW.key_number = GR.key_number  and VW.StyleID = GR.Style ";
            if (MatType == "A")
            {
                str += " Left Join [TYPE] T on GR.[Type] = T.id ";
                str += " Left Join SIZE1 S on GR.Size = S.id ";
            }
            else
            {
                str += " Left Join [Fabric] F on GR.Fabric = F.id ";
                str += " Left Join [Print] P on GR.[Print] = P.id ";
                str += " Left Join [QUALITY] Q on GR.quality = Q.id ";
            }
            str += "     Left Join [COLOUR] C on GR.[Colour] = C.id ";
            str += " where  GR.Compcode = '" + CompCode + "' and  GR.Buyer = '" + BuyerId + "'  and VW.FR_StyleID in ( Select FR_StyleID from VW_FR_SubStyle where StyleID = '" + StyleId + "')    and VW.ShippedStatus_EOD in (0,3)   ";
            str += " Group by Grn_no ";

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

        [WebMethod]
        public static List<Dictionary<string, object>> GetGrnList(string CompCode, int BuyerId, int StyleId, string GrnNo,int GrnWise,string MatType)
        {

            string str = "";

            if (MatType == "A")
            {
                if (GrnWise == 1)
                {
                    str = "  Select Grn_no,PM.Name Buyer,PM.id BuyerId,'' STYLENO ,Max(GR.Style) StyleId,'' 'Fabric' ,'0' 'FabricId','' [Print],'0' PrintId,isnull(C.NAME,'') Colour  ";
                    str += "         , isnull(C.id,0) ColourId, '' 'QUALITY','0' 'QualityId', round(sum(Recvd_qty),0) Recvd_qty,Convert(varchar,Max(InspectionDate),106) InspectionDate, ";
                    str += "        	S.SIZEs Size ,isnull(s.id,0) SizeId,isnull(T.id,0) TypeId,t.[TYPE] Types ,isnull(Acc.ID,0) AccessoryId,Acc.ACCESSORY ";
                    str += " from grn_acc GR ";
                    str += "     Left Join PTY_MT PM on GR.Buyer = PM.id  ";
                    str += "     Left Join [COLOUR] C on GR.[Colour] = C.id ";
                    str += "     LEFT JOIN [TYPE] T ON T.id = GR.[Type] ";
                    str += "     LEFT JOIN SIZE1 S ON S.id = GR.Size ";
                    str += "     LEFT JOIN ACCESSORY Acc ON Acc.ID = gr.Accessory ";
                    str += " where  GR.Grn_no = '" + GrnNo + "'  ";
                    str += "  Group by GRn_no,PM.Name,PM.id  ,COLOUR,C.NAME,C.id,S.SIZEs,s.id,T.id,t.[TYPE],Acc.ID,Acc.ACCESSORY ";

                }
                else
                {

                    str = "  Select Grn_no,PM.Name Buyer,PM.id BuyerId,VW.Styleno STYLENO ,VW.StyleID StyleId,'' 'Fabric' ,'0' 'FabricId','' [Print],'0' PrintId,isnull(C.NAME,'') Colour  ";
                    str += "         , isnull(C.id,0) ColourId, '' 'QUALITY','0' 'QualityId', round(sum(Recvd_qty),0) Recvd_qty,Convert(varchar,Max(InspectionDate),106) InspectionDate, ";
                    str += "        	S.SIZEs Size ,isnull(s.id,0) SizeId,isnull(T.id,0) TypeId,t.[TYPE] Types ,isnull(Acc.ID,0) AccessoryId,Acc.ACCESSORY ";
                    str += " from grn_acc GR ";
                    str += "     Left Join PTY_MT PM on GR.Buyer = PM.id  ";
                    str += "     inner Join VW_FR_SubStyle VW on VW.key_number = GR.key_number  and VW.StyleID = GR.Style   ";
                    str += "     Left Join [COLOUR] C on GR.[Colour] = C.id ";
                    str += "     LEFT JOIN [TYPE] T ON T.id = GR.[Type] ";
                    str += "     LEFT JOIN SIZE1 S ON S.id = GR.Size ";
                    str += "     LEFT JOIN ACCESSORY Acc ON Acc.ID = gr.Accessory ";
                    str += " where  GR.Compcode = '" + CompCode + "' and  GR.Buyer = '" + BuyerId + "'  and VW.StyleID  = '" + StyleId + "'   and VW.ShippedStatus_EOD in (0,3)   ";
                    str += "  Group by VW.StyleID,VW.Styleno,GRn_no,PM.Name,PM.id  ,COLOUR,C.NAME,C.id,S.SIZEs,s.id,T.id,t.[TYPE] , Acc.ID,Acc.ACCESSORY ";


                }
            }
            else
            {
                if (GrnWise == 1)
                {
                    str = " Select Grn_no,PM.Name Buyer,PM.id BuyerId,'' STYLENO ,Max(GR.Style) StyleId,F.Fabric ,F.id FabricId,isnull(P.Name,'') [Print],isnull(P.id,0) PrintId,isnull(C.NAME,'') Colour ";
                    str += "     , isnull(C.id,0) ColourId, Q.QUALITY,Q.id QualityId, round(sum(Recvd_qty),0) Recvd_qty,Convert(varchar,Max(InspectionDate),106) InspectionDate,'' Size ,'0' SizeId,'0' TypeId,'' Types,'' ACCESSORY,'0' AccessoryId ";
                    str += " from grn_fab GR ";
                    str += "     Left Join PTY_MT PM on GR.Buyer = PM.id  ";
                    str += "     Left Join [Fabric] F on GR.Fabric = F.id ";
                    str += "     Left Join [Print] P on GR.[Print] = P.id ";
                    str += "     Left Join [COLOUR] C on GR.[Colour] = C.id ";
                    str += "     Left Join [QUALITY] Q on GR.quality = Q.id ";
                    str += " where  GR.Grn_no = '" + GrnNo + "'  ";
                    str += " Group by GRn_no,PM.Name,PM.id  ,F.Fabric,F.id,P.Name,P.id,COLOUR,C.NAME,C.id,Q.QUALITY,Q.id";

                }
                else
                {
                    str = " Select Grn_no,PM.Name Buyer,PM.id BuyerId,VW.StyleNo STYLENO,VW.StyleID StyleId,GR.Key_Number,F.Fabric ,F.id FabricId,isnull(P.Name,'') [Print],isnull(P.id,0) PrintId,isnull(C.NAME,'') Colour ";
                    str += "     , isnull(C.id,0) ColourId, Q.QUALITY,Q.id QualityId, round(sum(Recvd_qty),0) Recvd_qty,Convert(varchar,Max(InspectionDate),106) InspectionDate,'' Size ,'0' SizeId,'0' TypeId,'' Types,'' ACCESSORY,'0' AccessoryId ";
                    str += " from grn_fab GR ";
                    str += "     Left Join PTY_MT PM on GR.Buyer = PM.id  ";
                    str += "     inner Join VW_FR_SubStyle VW on VW.key_number = GR.key_number  and VW.StyleID = GR.Style   ";
                    str += "     Left Join [Fabric] F on GR.Fabric = F.id ";
                    str += "     Left Join [Print] P on GR.[Print] = P.id ";
                    str += "     Left Join [COLOUR] C on GR.[Colour] = C.id ";
                    str += "     Left Join [QUALITY] Q on GR.quality = Q.id ";
                    str += " where  GR.Compcode = '" + CompCode + "' and  GR.Buyer = '" + BuyerId + "'  and VW.StyleID  = '" + StyleId + "'   and VW.ShippedStatus_EOD in (0,3)   ";
                    str += " Group by VW.StyleID,VW.Styleno,GRn_no,PM.Name,PM.id,VW.STYLENO ,VW.StyleID,GR.Key_Number,F.Fabric,F.id,P.Name,P.id,COLOUR,C.NAME,C.id,Q.QUALITY,Q.id ";
                }
            }
           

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

        [WebMethod]
        public static List<Dictionary<string, object>> GetGrnStyle(string GrnNo,string MatType)
        {
            string tableName = (MatType == "A") ? "grn_acc" : "grn_fab";
            string str = " Select S.Styleno,S.id StyleID from "+ tableName + " GR   ";
            str += " Left join Style S on GR.Style = S.id ";
            str += "     where Grn_no='"+ GrnNo +"'  ";
            str += "     Group by S.Styleno,S.id  Order by 1  ";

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

        [WebMethod]
        public static List<Dictionary<string, object>> GetUsedStyle(string compCode, string BuyerID)
        {
            string str = " SELECT S.STYLENO,S.id StyleId FROM Production P  ";
            str += " Left join Export_Order_Detail EOD on P.edpNo = EOD.EDP_NUMBER  ";
            str += " Left join Export_Order  EO on P.keyNo  = EO.KEY_NUMBER  ";
            str += "     Left join Style S on S.id = EOD.STYLE  ";
            str += "     Left join PTY_MT PRT on PRT.id = P.party  ";
            str += "     Left join PREMISES PR on PR.id = PRT.PREMISES  ";
            str += "     where poProcessType = 2  and  ";
            str += "    isnull(PR.CompCode,P.CompCode) = '" + compCode + "'   ";
            str += "    and EO.BUYER_NAME = '"+ BuyerID +"'      ";
            str += "   Group by S.STYLENO,S.id Order by S.STYLENO    ";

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

    }
}