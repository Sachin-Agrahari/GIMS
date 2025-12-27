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
    public class Style_Links
    {
        public List<ol_Style_links> GetStyle_links()
        {
            string str = " Select * from ol_Style_links Order by Colno, Grsrno,srno ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

            List<ol_Style_links> links = new List<ol_Style_links>(); 
            foreach (DataRow dr in dt.Rows)
            {
                links.Add(new ol_Style_links
                {
                    ID = Convert.ToInt32(dr["ID"].ToString()),
                    Group = dr["Group"].ToString(),
                    Title = dr["Title"].ToString(),
                    URL = dr["URL"].ToString(),
                    Active = CommonModule.ConvertStringToInt(dr["Active"].ToString()) ,
                    Colno = CommonModule.ConvertStringToInt(dr["Colno"].ToString()),
                    width = CommonModule.ConvertStringToInt(dr["width"].ToString()) ,
                    height = CommonModule.ConvertStringToInt(dr["height"].ToString()) ,
                    ParentID = CommonModule.ConvertStringToInt(dr["ParentID"].ToString())
                });
            }

            return links;
        }


    }
}
