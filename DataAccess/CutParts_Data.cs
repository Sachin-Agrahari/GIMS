using EntityClass;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Web;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
namespace DataAccess
{
    public class CutParts_Data
    {
        string conStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;

        string loginName = HttpContext.Current.Session["LoginName"]?.ToString();
       
        public List<Ol_CutParts> GetCutParts()
        {
            string str = " Select * from  Ol_CutParts Order by Parts ";
            DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.Text, str).Tables[0];
            List<Ol_CutParts> _parts = new List<Ol_CutParts>();
            foreach (DataRow dr in dt.Rows)
            {
                _parts.Add(new Ol_CutParts
                {
                    CutPartid = CommonModule.ConvertStringToInt(dr["id"].ToString()),
                    PartsName = dr["Parts"].ToString(),
                    Active = CommonModule.ConvertStringToBoolean(dr["Active"].ToString())
                });
            }
            return _parts;
        }

        public Ol_CutParts GetCutPartsByID(int CutPartid)
        {
            string str = " Select * from  Ol_CutParts where id = " + CutPartid + " Order by Parts ";
            DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.Text, str).Tables[0];
            Ol_CutParts _parts = new Ol_CutParts();
            foreach (DataRow dr in dt.Rows)
            {

                _parts.CutPartid = CommonModule.ConvertStringToInt(dr["id"].ToString());
                _parts.PartsName = dr["Parts"].ToString();
                _parts.Active = CommonModule.ConvertStringToBoolean(dr["Active"].ToString());

            }
            return _parts;
        }

        public string AddEditCutParts(int Add, Ol_CutParts _CutParts)
        {
            string ret = "";
            string str = " ";
            if (Add == 1)
            {
                str = " Select * from  Ol_CutParts where Parts ='" + _CutParts.PartsName + "' ";
                DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.Text, str).Tables[0];
                if (dt.Rows.Count == 0)
                {
                    str = " insert into Ol_CutParts(Parts,Active) values('" + _CutParts.PartsName + "'," + (_CutParts.Active ? 1 : 0) + ") ";
                    SqlHelper.ExecuteNonQuery(conStr, CommandType.Text, str);
                    ret = "Record Saved";
                }
                else
                {
                    ret = "Duplicate Record";
                }
            }
            else
            {
                str = " Select * from  Ol_CutParts where Parts ='" + _CutParts.PartsName + "' and  id <> '" + _CutParts.CutPartid + "'  ";
                DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.Text, str).Tables[0];
                if (dt.Rows.Count == 0)
                {
                    str = "update Ol_CutParts set Parts='" + _CutParts.PartsName + "',Active='" + (_CutParts.Active ? 1 : 0) + "'  where id = '" + _CutParts.CutPartid + "'  ";
                    SqlHelper.ExecuteNonQuery(conStr, CommandType.Text, str);
                    ret = "Record Update";
                }
                else
                {
                    ret = "Duplicate Record";
                }
            }
            return ret;
        }

        public DataTable BindCutParts()
        {
            string str = "SELECT * FROM Ol_CutParts ORDER BY Parts";
            DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.Text, str).Tables[0];
            return dt;
        }

        public int DeleteStyleData(string Key, string Style, string PartsId, string Description)
        {
            SqlParameter[] param = new SqlParameter[5];
            param[0] = new SqlParameter("@Action", "DeleteStyleData");
            param[1] = new SqlParameter("@Description", Description);
            param[2] = new SqlParameter("@Key_Number", Key);
            param[3] = new SqlParameter("@Style_ID", Style);
            param[4] = new SqlParameter("@Parts_ID", Convert.ToInt32(PartsId));
            int r = SqlHelper.ExecuteNonQuery(conStr, CommandType.StoredProcedure, "Proc_OL_StyleCutParts", param);
            return r;
        }

        public DataTable GetStyleDataByDescription(string Description,string Key,string Style)
        {
            SqlParameter[] param = new SqlParameter[4];
            param[0] = new SqlParameter("@Action", "GetStyleDataByDescription");
            param[1] = new SqlParameter("@Description", Description);
            param[2] = new SqlParameter("@Key_Number", Key);
            param[3] = new SqlParameter("@Style_ID", Convert.ToInt32(Style));
            DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.StoredProcedure, "Proc_OL_StyleCutParts", param).Tables[0];
            return dt;
        }

        public int DeleteAllStyleDataByDescription(string Description, string Key, string Style)
        {
            SqlParameter[] param = new SqlParameter[4];
            param[0] = new SqlParameter("@Action", "DeleteAllStyleDataByDescription");
            param[1] = new SqlParameter("@Description", Description);
            param[2] = new SqlParameter("@Key_Number", Key);
            param[3] = new SqlParameter("@Style_ID", Convert.ToInt32(Style));
            int result = SqlHelper.ExecuteNonQuery(conStr, CommandType.StoredProcedure, "Proc_OL_StyleCutParts", param);
            return result;
        }

        public int ManageCutPartsData(List<ManageStyleCutParts> dataToInsert)
        {
            int totalRowsAffected = 0;
            foreach (var cutPart in dataToInsert)
            {
                try
                {
                    if (!string.IsNullOrEmpty(cutPart.ID) && cutPart.ID != "0")
                    {
                        string deleteQuery = @"DELETE FROM OL_StyleCutParts WHERE Key_Number = @Key_Number AND Style_ID = @Style_ID AND Description = @Description AND Parts_ID = @Parts_ID";
                        using (SqlConnection conn = new SqlConnection(conStr))
                        {
                            conn.Open();
                            using (SqlCommand deleteCmd = new SqlCommand(deleteQuery, conn))
                            {
                                deleteCmd.Parameters.AddWithValue("@Key_Number", cutPart.Key_Number);
                                deleteCmd.Parameters.AddWithValue("@Style_ID", cutPart.Style_ID);
                                deleteCmd.Parameters.AddWithValue("@Description", cutPart.Description);
                                deleteCmd.Parameters.AddWithValue("@Parts_ID", cutPart.Parts_ID);
                                deleteCmd.ExecuteNonQuery();
                            }
                            // Inserting The Same Record After Deleting
                            if (!string.IsNullOrEmpty(cutPart.PartsSequence))
                            {
                                string[] sequences = cutPart.PartsSequence.Split(',');
                                foreach (string sequence in sequences)
                                {
                                    if (!string.IsNullOrWhiteSpace(sequence))
                                    {
                                        string insertQuery = @"INSERT INTO OL_StyleCutParts(Key_Number, Style_ID, Description, Parts_ID, Parts_Name, PartsSequence, Status, UpdatedBy, UpdatedDate) VALUES(@Key_Number, @Style_ID, @Description, @Parts_ID, @Parts_Name, UPPER(@PartsSequence), '0', @EntredBy, @DTTM)";
                                        using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                                        {
                                            insertCmd.Parameters.AddWithValue("@Key_Number", cutPart.Key_Number);
                                            insertCmd.Parameters.AddWithValue("@Style_ID", cutPart.Style_ID);
                                            insertCmd.Parameters.AddWithValue("@Description", cutPart.Description);
                                            insertCmd.Parameters.AddWithValue("@Parts_ID", cutPart.Parts_ID);
                                            insertCmd.Parameters.AddWithValue("@Parts_Name", cutPart.Parts_Name);
                                            insertCmd.Parameters.AddWithValue("@PartsSequence", sequence.Trim());
                                            insertCmd.Parameters.AddWithValue("@EntredBy", loginName);
                                            insertCmd.Parameters.AddWithValue("@DTTM", DateTime.Now);
                                            totalRowsAffected += insertCmd.ExecuteNonQuery();
                                        }
                                    }
                                }
                            }
                            else
                            {
                                string insertQuery = @"INSERT INTO OL_StyleCutParts(Key_Number, Style_ID, Description, Parts_ID, Parts_Name, PartsSequence, Status, UpdatedBy, UpdatedDate) VALUES(@Key_Number, @Style_ID, @Description, @Parts_ID, @Parts_Name, @PartsSequence, '0', @EntredBy, @DTTM)";
                                using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                                {
                                    insertCmd.Parameters.AddWithValue("@Key_Number", cutPart.Key_Number);
                                    insertCmd.Parameters.AddWithValue("@Style_ID", cutPart.Style_ID);
                                    insertCmd.Parameters.AddWithValue("@Description", cutPart.Description);
                                    insertCmd.Parameters.AddWithValue("@Parts_ID", cutPart.Parts_ID);
                                    insertCmd.Parameters.AddWithValue("@Parts_Name", cutPart.Parts_Name);
                                    insertCmd.Parameters.AddWithValue("@PartsSequence", string.IsNullOrEmpty(cutPart.PartsSequence) ? (object)DBNull.Value : cutPart.PartsSequence);
                                    insertCmd.Parameters.AddWithValue("@EntredBy", loginName);
                                    insertCmd.Parameters.AddWithValue("@DTTM", DateTime.Now);
                                    totalRowsAffected += insertCmd.ExecuteNonQuery();
                                }
                            }
                        }
                    }
                    else
                    {
                        string checkQuery = @"SELECT COUNT(*) FROM OL_StyleCutParts WHERE Key_Number = @Key_Number AND Style_ID = @Style_ID AND Description = @Description  AND Parts_ID = @Parts_ID";
                        using (SqlConnection conn = new SqlConnection(conStr))
                        {
                            conn.Open();
                            using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                            {
                                checkCmd.Parameters.AddWithValue("@Key_Number", cutPart.Key_Number);
                                checkCmd.Parameters.AddWithValue("@Style_ID", cutPart.Style_ID);
                                checkCmd.Parameters.AddWithValue("@Description", cutPart.Description);
                                checkCmd.Parameters.AddWithValue("@Parts_ID", cutPart.Parts_ID);
                                int existingCount = (int)checkCmd.ExecuteScalar();
                                if (existingCount > 0)
                                {
                                    string deleteQuery = @"DELETE FROM OL_StyleCutParts WHERE Key_Number = @Key_Number AND Style_ID = @Style_ID AND Description = @Description AND Parts_ID = @Parts_ID";
                                    using (SqlCommand deleteCmd = new SqlCommand(deleteQuery, conn))
                                    {
                                        deleteCmd.Parameters.AddWithValue("@Key_Number", cutPart.Key_Number);
                                        deleteCmd.Parameters.AddWithValue("@Style_ID", cutPart.Style_ID);
                                        deleteCmd.Parameters.AddWithValue("@Description", cutPart.Description);
                                        deleteCmd.Parameters.AddWithValue("@Parts_ID", cutPart.Parts_ID);
                                        deleteCmd.ExecuteNonQuery();
                                    }
                                }

                                if (!string.IsNullOrEmpty(cutPart.PartsSequence))
                                {
                                    string[] sequences = cutPart.PartsSequence.Split(',');
                                    foreach (string sequence in sequences)
                                    {
                                        if (!string.IsNullOrWhiteSpace(sequence))
                                        {
                                            string insertQuery = @"INSERT INTO OL_StyleCutParts(Key_Number, Style_ID, Description, Parts_ID, Parts_Name, PartsSequence, Status, EntredBy, DTTM) VALUES(@Key_Number, @Style_ID, @Description, @Parts_ID, @Parts_Name, UPPER(@PartsSequence), '0', @EntredBy, @DTTM)";
                                            using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                                            {
                                                insertCmd.Parameters.AddWithValue("@Key_Number", cutPart.Key_Number);
                                                insertCmd.Parameters.AddWithValue("@Style_ID", cutPart.Style_ID);
                                                insertCmd.Parameters.AddWithValue("@Description", cutPart.Description);
                                                insertCmd.Parameters.AddWithValue("@Parts_ID", cutPart.Parts_ID);
                                                insertCmd.Parameters.AddWithValue("@Parts_Name", cutPart.Parts_Name);
                                                insertCmd.Parameters.AddWithValue("@PartsSequence", sequence.Trim());
                                                insertCmd.Parameters.AddWithValue("@EntredBy", loginName);
                                                insertCmd.Parameters.AddWithValue("@DTTM", DateTime.Now);
                                                totalRowsAffected += insertCmd.ExecuteNonQuery();
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    // Fixed: Handle case when PartsSequence is null or empty
                                    string insertQuery = @"INSERT INTO OL_StyleCutParts(Key_Number, Style_ID, Description, Parts_ID, Parts_Name, PartsSequence, Status, EntredBy, DTTM) VALUES(@Key_Number, @Style_ID, @Description, @Parts_ID, @Parts_Name, @PartsSequence, '0', @EntredBy, @DTTM)";
                                    using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                                    {
                                        insertCmd.Parameters.AddWithValue("@Key_Number", cutPart.Key_Number);
                                        insertCmd.Parameters.AddWithValue("@Style_ID", cutPart.Style_ID);
                                        insertCmd.Parameters.AddWithValue("@Description", cutPart.Description);
                                        insertCmd.Parameters.AddWithValue("@Parts_ID", cutPart.Parts_ID);
                                        insertCmd.Parameters.AddWithValue("@Parts_Name", cutPart.Parts_Name);
                                        insertCmd.Parameters.AddWithValue("@PartsSequence", string.IsNullOrEmpty(cutPart.PartsSequence) ? (object)DBNull.Value : cutPart.PartsSequence);
                                        insertCmd.Parameters.AddWithValue("@EntredBy", loginName);
                                        insertCmd.Parameters.AddWithValue("@DTTM", DateTime.Now);
                                        totalRowsAffected += insertCmd.ExecuteNonQuery();
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error processing record: Parts_ID={cutPart.Parts_ID}, Error={ex.Message}");
                    throw;
                }
            }
            return totalRowsAffected;
        }
    
        public DataTable GetStyleData(string Style)
        {
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@Action", "GetStyleData");
            param[1] = new SqlParameter("@Style", Style);
            DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.StoredProcedure, "Proc_OL_StyleCutParts", param).Tables[0];
            return dt;
        }
    }
}                 