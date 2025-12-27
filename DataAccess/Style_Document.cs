using EntityClass;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace DataAccess
{
    public class Style_Document
    {
        string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;

        public List<ol_tblStyleDocument> GetStyle_links(string Key_number, int StyleId)
        {
            string str = " Select * from ol_tblStyleDocument where Key_number = '" + Key_number + "' and StyleId =" + StyleId + " ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

            List<ol_tblStyleDocument> links = new List<ol_tblStyleDocument>();
            foreach (DataRow dr in dt.Rows)
            {
                links.Add(new ol_tblStyleDocument
                {
                    id = Convert.ToInt32(dr["ID"].ToString()),
                    Key_number = dr["Key_number"].ToString(),
                    StyleID = CommonModule.ConvertStringToInt(dr["StyleId"].ToString())
                });
            }

            return links;
        }

        #region UploadBuyerStyleImage

        public DataTable GetUploadImage(string styleId, string KeyNumber, string DocumenttypeID)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"SELECT DocPath,ID FROM ol_tblStyleDocument 
                         WHERE StyleId = @StyleId AND Key_number = @KeyNumber AND DocumenttypeID = @DocumenttypeID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    
                    cmd.Parameters.AddWithValue("@StyleId", styleId);
                    cmd.Parameters.AddWithValue("@KeyNumber", KeyNumber);
                    cmd.Parameters.AddWithValue("@DocumenttypeID", DocumenttypeID);

                    conn.Open();

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }


        public int UploadImage(HttpPostedFileBase file, string styleID, string keyNumber,string ID,string DocumentTypeID,string URL)
        {
            var loginName = HttpContext.Current.Session["LoginName"].ToString();
            int newID = 0;
            if (file == null || file.ContentLength <= 0)
                throw new ArgumentException("File is required.");

            if (ID == "")
            {
                string insertQuery = "INSERT INTO ol_tblStyleDocument (StyleID, Key_number, DocumentType, EntryDt, DocumentTypeID,AddUser,URL) " +
                                "VALUES (@StyleID, @KeyNumber, 'Buyer Style Images', GETDATE(),'" + DocumentTypeID + "','" + loginName + "','"+ URL + "')";


                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@StyleID", styleID);
                        cmd.Parameters.AddWithValue("@KeyNumber", keyNumber);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT ID FROM ol_tblStyleDocument WHERE Key_number = '" + keyNumber + "' AND StyleID = '"+ styleID + "' AND DocumentTypeID = '" + DocumentTypeID + "'", conn))
                    {
                        conn.Open();
                        object result = cmd.ExecuteScalar();
                        newID = (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;
                    }
                }


                string folderPath = HttpContext.Current.Server.MapPath($"~/GIMS_DOCUMENTS/BuyerStyleImage/{keyNumber}/");

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                string fileName = Path.GetFileName(file.FileName);
                string uniqueName = Convert.ToString(newID) + Path.GetExtension(fileName);
                string filePath = Path.Combine(folderPath, uniqueName);

                file.SaveAs(filePath);

                if (newID > 0)
                {
                    string UpdateQuery = " UPDATE ol_tblStyleDocument SET DocPath = @DocPath WHERE ID = @ID";

                    using (SqlConnection conn = new SqlConnection(connStr))
                    {
                        using (SqlCommand cmd = new SqlCommand(UpdateQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@ID", newID);
                            cmd.Parameters.AddWithValue("@DocPath", uniqueName);

                            conn.Open();
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                return newID;
            }
            else
            {
                string fileName = Path.GetFileName(file.FileName);
                string extension = Path.GetExtension(fileName);
                string folderPath = HttpContext.Current.Server.MapPath($"~/GIMS_DOCUMENTS/BuyerStyleImage/{keyNumber}/");
                string uniqueName = ID + extension;
                string filePath = Path.Combine(folderPath, uniqueName);
                if (File.Exists(uniqueName))
                {
                    File.Delete(uniqueName); 
                }
                file.SaveAs(filePath);
                return Convert.ToInt32(ID);
            }
            
        }

        #endregion UploadBuyerStyleImage

    }
}
