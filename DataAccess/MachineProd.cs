using EntityClass;
using Microsoft.ApplicationBlocks.Data;
using QRCoder;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public class MachineProd
    {

        RichaERPDataContext rep = new RichaERPDataContext();

        string conStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;

        public List<Dictionary<string, object>> GetMachineDetail(string MachineCode)
        {
            DataTable dt = new DataTable();
            string str = "";

            str = " Select M.* from ol_MachineDetails M where  MachineCode='" + MachineCode + "'  ";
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

        public List<Dictionary<string, object>> GetModelNo(string CompCode, string LineID)
        {
            DataTable dt = new DataTable();
            string str = "";

            str = " Select ModelNo from ol_MachineDetails where CompCode ='" + CompCode + "' and ModelNo  <> '' " +
               (LineID == "" || LineID == null ? "" : "and LineiD = " + LineID) + " " +
                " group by ModelNo order by ModelNo  ";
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

        public List<Dictionary<string, object>> GetMachineList(string CompCode, string ModelNo, string LineID)
        {
            DataTable dt = new DataTable();
            string str = "";

            str = " Select ID,MachineCode,ModelNo,MachineSrNo from ol_MachineDetails where CompCode ='" + CompCode + "'" +
                  (LineID == "" || LineID == null ? "" : "and LineiD = " + LineID) + " " +
                 (ModelNo == "" || ModelNo == null ? "" : " and ModelNo ='" + ModelNo + "' ") +
                " Order by MachineCode ";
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

        public List<Dictionary<string, object>> GetProdMachineReport(string Group, string Header,string CompCode, string LineNo)
        {
            DataSet dt = new DataSet();
            string str = "";

            str = "   GetProdMachineReport '" + Group + "','" + Header + "','" + CompCode + "','" + LineNo + "' ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str) ;
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            if (dt.Tables.Count > 0)
            {
                foreach (DataRow dr in dt.Tables[0].Rows)
                {
                    row = new Dictionary<string, object>();
                    foreach (DataColumn col in dt.Tables[0].Columns)
                    {
                        row.Add(col.ColumnName, dr[col]);
                    }
                    rows.Add(row);
                }
            }
            return rows;
        }

        public List<Dictionary<string, object>> GetMachineProblemList(int id = 0, string username = "", string status = "", string fromDate = "", string toDate = "")
        {
            DataTable dt = new DataTable();
            string str = "";

            str = " Select D.Make,D.ModelNo,S. *,R.Remark,D.LineId,L.[LineNo] from Ol_Defect_and_Solution_machine S" +
                "  Left Join ol_MachineDetails D on S.MachineCode = D.MachineCode" +
                "  Left Join tblStitch_Remark R on S.ReasonID = R.ID " +
               "  Left Join [LineNo] L on S.LineID = L.ID " +
                "                 ";
            str += " where 1=1  ";
            if (id > 0)
                str += " and S.id = " + id;
            if (status != "" && status != null)
            {
                str += " and S.Status = '" + status + "' ";
            }
            if (fromDate != "" && toDate != "" && fromDate != null && toDate != null)
            {
                str += " and S.Ddate Between '" + fromDate + "' and '" + toDate + "' ";
            }
            str += "  Order by S.DTTM Desc ";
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

        public string GetMachineComplaintCount(string CompCode, string Status, string User)
        {
            DataTable dt = new DataTable();
            string str = "";

            str = " Select  count(*) from Ol_Defect_and_Solution_machine where CompCode ='" + CompCode + "' ";
            if (User != null)
                str += " and EnteredBy = '" + User + "' ";
            if (Status != "")
            {
                if (Status == "Pending")
                    str += "  and isnull(Status,'Pending') ='Pending' ";
                if (Status == "Complete")
                    str += "  and isnull(Status,'Pending') ='Complete' ";
            }
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            return dt.Rows[0][0].ToString();
        }

        public string InsertDefect_and_Solution_machine(Ol_Defect_and_Solution_machine _Defect_and_Solution_machine, string fileName)
        {
            string str = "";

            str = " insert into Ol_Defect_and_Solution_machine(DDate,Compcode,MachineCode,ReasonID,Problem,Url, EnteredBy,Entrydt,dttm,ImageData,LineId) " +
            "values('" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + _Defect_and_Solution_machine.Compcode
            + "','" + _Defect_and_Solution_machine.MachineCode + "','" + _Defect_and_Solution_machine.Style + "','" + _Defect_and_Solution_machine.Problem
            + "','" + _Defect_and_Solution_machine.Url + "','" + _Defect_and_Solution_machine.EnteredBy.ToUpper() + "',getdate(),Getdate(),'" + fileName + "','" + _Defect_and_Solution_machine.LineId + "')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        
            str = " update ol_MachineDetails Set lineID =" + _Defect_and_Solution_machine.LineId + " where   MachineCode = '" + _Defect_and_Solution_machine.MachineCode + "'  ";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);


            return "";
        }

        public string UpdateStatus_machine(int id, string UpdateBy, string Status, string Remark)
        {
            string str = "";

            str = " update Ol_Defect_and_Solution_machine Set  UpdateBy='" + UpdateBy + "',Status='" + Status + "',Solution='" + Remark + "',dttm=Getdate() where id =  " + id;
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            return "";
        }


        #region Machine
        public DataTable GetAutoCompleteData(string Action, string Value)
        {
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@Action", Action);
            param[1] = new SqlParameter("@Value", Value);
            DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.StoredProcedure, "Ol_Proc_MachineData", param).Tables[0];
            return dt;
        }


        public string ManageMachineData(ol_MachineDetails MachineValue, string UserName)
        {
            string resultMessage;
            SqlParameter[] param = new SqlParameter[12];
            param[0] = new SqlParameter("@Action", "ManageMachineData");
            param[1] = new SqlParameter("@MachineType", MachineValue.MachineType);
            param[2] = new SqlParameter("@ModelNo", MachineValue.ModelNo);
            param[3] = new SqlParameter("@Make", MachineValue.Make);
            param[4] = new SqlParameter("@MachineCode", MachineValue.MachineCode);
            param[5] = new SqlParameter("@MachineSrNo", MachineValue.MachineSrNo);
            param[6] = new SqlParameter("@CompCode", MachineValue.CompCode);
            param[7] = new SqlParameter("@Line", MachineValue.Line);
            param[8] = new SqlParameter("@Active", MachineValue.Active);
            param[9] = new SqlParameter("@MachineID", MachineValue.MachineID);
            param[10] = new SqlParameter("@Result", SqlDbType.VarChar, 200);
            param[11] = new SqlParameter("@UserName", UserName);
            param[10].Direction = ParameterDirection.Output;
            int result = SqlHelper.ExecuteNonQuery(conStr, CommandType.StoredProcedure, "Ol_Proc_MachineData", param);
            resultMessage = param[10].Value.ToString();
            if (resultMessage.Split('*')[0] != "MachineSrNo Is Already Exists !!")
            {
                CreatebarCode(resultMessage.Split('*')[1]);
                return resultMessage.Split('*')[0];
            }
            else
            {
                return resultMessage;
            }

        }


        public void CreatebarCode(string MachineCode)
        {

            string strbind = "if  not exists(Select * from ol_MachineDetail where MachineCode in (Select item from dbo.split('" + MachineCode + "',',')) ) insert into ol_MachineDetail(MachineCode) Select item from dbo.split('" + MachineCode + "',',') ";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strbind);

            DataTable dt = new DataTable();
            strbind = " Select M.id, D.MachineSrNo, D.MachineCode from ol_MachineDetails D Inner Join ol_MachineDetail  M on D.MachineCode = M.MachineCode where D.MachineCode in (Select item from dbo.split('" + MachineCode + "',',')) ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strbind).Tables[0];
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dtrow in dt.Rows)
                {
                    string code = "";
                    code = "Code : " + dtrow["MachineCode"].ToString();
                    code += ",Sno : " + dtrow["MachineSrNo"].ToString();

                    QRCodeGenerator qrGenerator = new QRCodeGenerator();
                    QRCodeGenerator.QRCode qrCode = qrGenerator.CreateQrCode(code, QRCodeGenerator.ECCLevel.Q);

                    using (Bitmap bitMap = qrCode.GetGraphic(20))
                    {
                        using (MemoryStream ms = new MemoryStream())
                        {
                            bitMap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                            byte[] byteImage = ms.ToArray();
                            //imgBarCode.ImageUrl = "data:image/png;base64," + Convert.ToBase64String(byteImage);
                            string strcon = ConfigurationManager.ConnectionStrings["ConnectionString"].ToString();
                            SqlConnection connection = new SqlConnection(strcon);

                            string sql = "  update ol_MachineDetail Set Barcode =  @BarcodeImage where id = @RowID";
                            connection.Open();
                            SqlCommand cmd = new SqlCommand(sql, connection);
                            cmd.Parameters.AddWithValue("@RowID", dtrow["id"].ToString());
                            cmd.Parameters.AddWithValue("@BarcodeImage", byteImage);
                            cmd.ExecuteNonQuery();

                            connection.Close();

                        }

                    }
                }
            }

        }

        public List<ol_MachineDetails> GetMachineData(string Data, string searchQuery = "", int page = 1, string Premises = "")
        {
            SqlParameter[] param = new SqlParameter[5];
            param[0] = new SqlParameter("@Action", "GetMachineCode");
            param[1] = new SqlParameter("@Data", Data);
            param[2] = new SqlParameter("@Search", searchQuery);
            param[3] = new SqlParameter("@PageNumber", page);
            param[4] = new SqlParameter("@Premises", Premises);
            DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.StoredProcedure, "Ol_Proc_MachineData", param).Tables[0];
            List<ol_MachineDetails> _parts = new List<ol_MachineDetails>();
            foreach (DataRow dr in dt.Rows)
            {
                _parts.Add(new ol_MachineDetails
                {
                    MachineType = dr["Machine_Type"].ToString(),
                    ModelNo = dr["ModelNo"].ToString(),
                    Make = dr["Make"].ToString(),
                    MachineSrNo = dr["MachineSrNo"].ToString(),
                    MachineCode = dr["MachineCode"].ToString(),
                    TotalCount = Convert.ToInt32(dr["TotalCount"]),
                    MachineID = Convert.ToInt32(dr["id"]),
                    Line = dr["lineNo"].ToString(),
                    N_CompCode = dr["N_CompCode"].ToString()
                });
            }
            return _parts;
        }


        public DataTable SetMachineData(string Data)
        {
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@Action", "SetMachineData");
            param[1] = new SqlParameter("@Data", Data);
            DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.StoredProcedure, "Ol_Proc_MachineData", param).Tables[0];
            return dt;
        }

        public DataTable GetCode()
        {
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@Action", "GetCode");
            DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.StoredProcedure, "Ol_Proc_MachineData", param).Tables[0];
            return dt;
        }

        public string ManageExcelData(List<ol_MachineDetails> ManageExcelData, string Status, string UserName)
        {
            string Returnvalue = "";
            try
            {
                var ExcelData = ToDataTable(ManageExcelData.Select(x => new { x.CompCode, x.MachineType, x.ModelNo, x.Make, x.MachineSrNo, x.LineId }).ToList());

                SqlParameter[] param = new SqlParameter[5];
                param[0] = new SqlParameter("@Action", "ManageExcelData");
                param[1] = new SqlParameter("@GetExcelTempValue", ExcelData);
                param[2] = new SqlParameter("@ReturnValue", SqlDbType.VarChar, 5000);
                if (Status != "")
                {
                    param[3] = new SqlParameter("@Data", Status);
                }
                else
                {
                    param[3] = new SqlParameter("@Data", "");
                }
                param[4] = new SqlParameter("@UserName", UserName);
                param[2].Direction = ParameterDirection.Output;
                int result = SqlHelper.ExecuteNonQuery(conStr, CommandType.StoredProcedure, "Ol_Proc_MachineData", param);
                Returnvalue = param[2].Value.ToString();
                var ret = Returnvalue.Split('*');
                if (ret.Length > 1)
                {
                    CreatebarCode(ret[1]);
                }
                return ret[0];
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        public static DataTable ToDataTable<T>(List<T> list)
        {
            DataTable table = new DataTable();
            System.Reflection.PropertyInfo[] properties = typeof(T).GetProperties();
            foreach (System.Reflection.PropertyInfo property in properties)
            {
                table.Columns.Add(property.Name, Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType);
            }
            foreach (T item in list)
            {
                DataRow row = table.NewRow();
                foreach (System.Reflection.PropertyInfo property in properties)
                {
                    row[property.Name] = property.GetValue(item, null) ?? DBNull.Value;
                }
                table.Rows.Add(row);
            }
            return table;
        }

        public DataTable DownloadExcelData(string CompCode)
        {
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@Action", "DownloadExcelData");
            param[1] = new SqlParameter("@Premises", CompCode);
            DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.StoredProcedure, "Ol_Proc_MachineData", param).Tables[0];
            return dt;
        }
        #endregion Machine

    }
}
