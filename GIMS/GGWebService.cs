using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Script.Services;
using System.Data;
using System.Data.SqlClient;
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
using System.Web.UI.WebControls;

/// <summary>
/// Summary description for MyService
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
[System.ComponentModel.ToolboxItem(false)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
[System.Web.Script.Services.ScriptService]

public class GGWebService : System.Web.Services.WebService
{

    [WebMethod]
    public string HelloWorld()
    {
        System.Threading.Thread.Sleep(1000);
        return "Hello World";
    }



    [WebMethod]
    public int Add(int value1, int value2)
    {
        return value1 + value2;
    }

    [WebMethod]
    public static List<string> GetAutoCompleteData(string StyleNo)
    {
        List<string> result = new List<string>();
        string str = " Select STYLENO from Style where STYLENO like  '" + StyleNo + "%'";

        SqlDataReader dr = SqlHelper.ExecuteReader(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        while (dr.Read())
        {
            result.Add(dr["UserName"].ToString());
        }
        return result;


    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public DataTable BindBuyer()
    {
        DataTable dt = new DataTable();

        SqlParameter[] paramsToStore = new SqlParameter[1];

        paramsToStore[0] = new SqlParameter("@Permises", SqlDbType.NVarChar);
        paramsToStore[0].Size = 15;
        paramsToStore[0].Value = "GG236";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_Ol_PopulateBuyer", paramsToStore).Tables[0];
        return dt;

    }


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public DataTable BindVendor(string Type, string compcode)
    {
        DataTable dt = new DataTable();
        string str;
        if (Type == "F")
        {
            str = "Select * from (Select 0 id,'-Select-' Name Union	Select distinct id,Name from PTY_MT  where id in(Select distinct vendor from Grn_Fab  Where  isnull(grn_Status,'')<>'FOC' and isnull(ExtraQtyLock,'')<>'Y'  and compcode='" + compcode + "' and isnull(TC,'') ='' and ((Recvd_qty <= 100 and  isnull(PO_No,'')='' ) OR isnull(PO_No,'')<>'')  ) )   p order by Case when id=0 then 1 else 2 end ,Name";
            //str = "Select * from (Select 0 id,'-Select-' Name Union	Select distinct id,Name from PTY_MT  where id in(Select distinct vendor from Grn_Fab  Where isnull(GrnHeadId,0)=0 and compcode='" + compcode + "' and isnull(TC,'') =''))  p order by Case when id=0 then 1 else 2 end ,Name";
        }
        else
        {
            str = "Select * from (Select 0 id,'-Select-' Name Union	Select distinct id,Name from PTY_MT  where id in(Select distinct vendor from Grn_Acc Where   isnull(grn_Status,'')<>'FOC'  and compcode='" + compcode + "' and isnull(TC,'') =''";
            str += " and isnull(Po_No,'')  not in (Select Distinct PO_NO  From PO_Acc ";
            str += " Where CompCode = '" + compcode + "' And Isnull(Order_type,'') <> 'St' And IsNull(rate_type,'') = 'M' And Isnull(Rate_Type_App,'') <> 'Y'";
            str += " And Convert(Varchar, PO_Date, 112) >= '20130701' And Accessory In (Select ID From Accessory Where Isnull(mv_Lock,0) = 1) And Not Vendor in (Select id From pty_mt Where trf_party = 'Y'))";
            str += " and isnull(ExtraQtyLock,'')<>'Y')) ";
            str += " p order by Case when id=0 then 1 else 2 end ,Name";

            //str = "Select * from (Select 0 id,'-Select-' Name Union	Select distinct id,Name from PTY_MT  where id in(Select distinct vendor from Grn_Acc Where isnull(GrnHeadId,0)=0 and compcode='" + compcode + "' and isnull(TC,'') ='')) p order by Case when id=0 then 1 else 2 end ,Name";
        }

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        return dt;

    }


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    //public List<ProductionHr> GetHourGird(string CompCode,string Date,string Depart )
    public DataTable GetHourGird(string CompCode, string Date, string Depart, string Mode)
    {
        DataTable dtRecipie = null;
        //ProductionHr objRecipie;
        //  string str = "Select [LineNO],'' as [H1],'' as [H2],'' as [H3],'' as [H4],'' as [H5],'' as [H6],'' as [H7],'' as [H8],'' as [H9],'' as [H10],'' as [H11],'' as [H12] from [lineNo] where compcode = 'GG236' and Process  = 'Sewing' ";
        string str = "sp_SelectHourDateWiseProd '" + CompCode + "','" + Date + "'," + Depart + "," + Mode + " ";
        dtRecipie = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        //List<ProductionHr> drlist = new List<ProductionHr>();

        //foreach (DataRow row in dtRecipie.Rows)
        //{
        //    objRecipie = new ProductionHr();
        //    objRecipie.LineNO = row["LineNO"].ToString();
        //    objRecipie.H1 = row["H1"].ToString();
        //    objRecipie.H2 = row["H2"].ToString();
        //    objRecipie.H3 = row["H3"].ToString();
        //    objRecipie.H4 = row["H4"].ToString();
        //    objRecipie.H5 = row["H5"].ToString();
        //    objRecipie.H6 = row["H6"].ToString();
        //    objRecipie.H7 = row["H7"].ToString();
        //    objRecipie.H8 = row["H8"].ToString();
        //    objRecipie.H9 = row["H9"].ToString();
        //    objRecipie.H10 = row["H10"].ToString();
        //    objRecipie.H11 = row["H11"].ToString();
        //    objRecipie.H12 = row["H12"].ToString();

        //    drlist.Add(objRecipie);
        //}
        //return drlist;
        return dtRecipie;
    }


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public DataTable GetPremises(string Dept, string CompCode)
    {
        DataTable dtRecipie = null;
        string str = "";
        str = str + "Select id,PREMISES,RTRIM(LTRIM(CompCode)) CompCode,N_CompCode   from Premises where  CompCode = '" + CompCode + "' ";
        dtRecipie = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return dtRecipie;
    }



    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    //public List<Premises> GetPremises()
    public DataTable GetPremises(string Dept)
    {
        DataTable dtRecipie = null;
        //Premises objRecipie;
        string str = "";

        if (Session["LoginName"] != null)
        {
            str = str + "Select '0' as 'id', 'All' as PREMISES, 'All' as CompCode,'All' as N_CompCode union ";
            str = str + "Select id,PREMISES,RTRIM(LTRIM(CompCode)) CompCode,N_CompCode   from Premises where  Work_Online = 'Y' ";
            str = str + "AND  (select  UserGroupPremises   from user_right where LOGIN='" + Session["LoginName"].ToString() + "') Like '%'''+ cast(id as varchar(5)) +'''%' ";
        }
        else
        {
            str = str + "Select '0' as 'id', 'All' as PREMISES, 'All' as CompCode,'All' as N_CompCode   union Select id,PREMISES,RTRIM(LTRIM(CompCode)) CompCode,N_CompCode    from Premises where  Work_Online = 'Y' ";
        }


        if (Dept == "3")
            str = str + "AND RTRIM(LTRIM(CompCode)) in  (select ie_premises from  LINKER.dbo.ie_premises  where Cut<>'N/A')";
        //else if (Dept == "94,166,196,200")
        else if (Dept == "94" || Dept == "166" || Dept == "196" || Dept == "200")
            str = str + "AND RTRIM(LTRIM(CompCode)) in  (select ie_premises from  LINKER.dbo.ie_premises  where Emb<>'N/A')";
        else if (Dept == "13")
            str = str + "AND RTRIM(LTRIM(CompCode)) in  (select ie_premises from  LINKER.dbo.ie_premises  where Fin<>'N/A')";
        else if (Dept == "33")
            str = str + "AND RTRIM(LTRIM(CompCode)) in  (select ie_premises from  LINKER.dbo.ie_premises  where Was<>'N/A')";
        else if (Dept == "80")
            str = str + "AND RTRIM(LTRIM(CompCode)) in  (select ie_premises from  LINKER.dbo.ie_premises  where Pac<>'N/A')";
        else if (Dept == "5")
            str = str + " AND RTRIM(LTRIM(CompCode)) in  (select CASE WHEN ie_premises='RC108' THEN 'RCMYP' ELSE ie_premises END as 'ie_premises' from  LINKER.dbo.ie_premises  where Sew<>'N/A')";

        dtRecipie = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        //List<Premises> drlist = new List<Premises>();

        //foreach (DataRow row in dtRecipie.Rows)
        //{
        //    objRecipie = new Premises();
        //    objRecipie.ID = row["ID"].ToString();
        //    objRecipie.PremisesName = row["Premises"].ToString();

        //    drlist.Add(objRecipie);
        //}
        return dtRecipie;
    }


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    //public List<Premises> GetPremises()
    public DataTable GetPremisesFloor(string Dept, string Compcode)
    {
        DataTable dtRecipie = null;
        //Premises objRecipie;
        string str = "";

        str = "Select isnull(FloorAlias,'')  FloorAlias from [lineNo] where compcode ='" + Compcode + "' and Process='" + Dept + "' Group by isnull(FloorAlias,'') Order by  1 ";
        dtRecipie = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        return dtRecipie;
    }


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public List<Premises> GetPremisesr()
    //public DataTable GetPremises(string Dept)
    {
        DataTable dtRecipie = null;
        Premises objRecipie;
        string str = "";
        if (Session["LoginName"] != null)
        {
            str = str + "Select '0' as 'id', 'All' as PREMISES, 'All' as CompCode union Select id,PREMISES,RTRIM(LTRIM(CompCode)) CompCode  from Premises where  Work_Online = 'Y' ";
            str = str + "AND  (select  UserGroupPremises   from user_right where LOGIN='" + Session["LoginName"].ToString() + "') Like '%'''+ cast(id as varchar(5)) +'''%' ";
        }
        else
        {
            str = str + "Select '0' as 'id', 'All' as PREMISES, 'All' as CompCode union Select id,PREMISES,RTRIM(LTRIM(CompCode)) CompCode  from Premises where  Work_Online = 'Y' ";
        }
        str = str + "AND RTRIM(LTRIM(CompCode)) in  (select CASE WHEN ie_premises='RCMYP' THEN 'RC108' ELSE ie_premises END as 'ie_premises' from  LINKER.dbo.ie_premises  where Sew<>'N/A')";

        dtRecipie = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        List<Premises> drlist = new List<Premises>();

        foreach (DataRow row in dtRecipie.Rows)
        {
            objRecipie = new Premises();
            objRecipie.ID = row["ID"].ToString();
            objRecipie.PremisesName = row["Premises"].ToString();

            drlist.Add(objRecipie);
        }
        return drlist;
    }


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public DataTable GetPremisesList()
    {
        DataTable dtRecipie = null;
        Premises objRecipie;

        if (Session["LoginName"] != null)
            dtRecipie = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select id,PREMISES,RTRIM(LTRIM(CompCode)) CompCode  from Premises where  Work_Online = 'Y' AND  (select  UserGroupPremises   from user_right where LOGIN='" + Session["LoginName"].ToString() + "') Like '%'''+ cast(id as varchar(5)) +'''%' ").Tables[0];
        else
            dtRecipie = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select id,PREMISES,RTRIM(LTRIM(CompCode)) CompCode  from Premises where  Work_Online = 'Y' ").Tables[0];
        return dtRecipie;
    }


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    //public List<Premises> GetPremises()
    public DataTable GetCompName(string CompCode)
    {
        DataTable dtRecipie = null;
        // Premises objRecipie;
        string str = " Select company.COMPANY,premises.ADDRESS1,premises.premises from company  inner join premises on premises.companyid=company.id  where premises.compcode='" + CompCode + "'";

        dtRecipie = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        return dtRecipie;

    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public DataTable GetCompanyName(string Premises)
    {
        DataTable dtRecipie = null;
        // Premises objRecipie;
        string str = " Select company.COMPANY,premises.ADDRESS1,premises.premises from company  inner join premises on premises.companyid=company.id  where premises.Premises='" + Premises + "'";

        dtRecipie = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        return dtRecipie;

    }


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public DataTable GetPermissions(string PageName, string UserName)
    {
        DataTable dt = null;

        string str = "sp_GetPermissions '" + UserName.Trim().ToUpper() + "','" + PageName.Trim().ToUpper() + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        return dt;
    }


    //[WebMethod]
    // [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public class Entery
    {

        public string id { get; set; }
        public string buyer { get; set; }
    }
    [WebMethod]

    public List<Entery> LoadBuyer()
    {
        List<Entery> BuyerInfo = new List<Entery>();
        DataTable dt = new DataTable();
        SqlParameter[] paramsToStore = new SqlParameter[1];

        paramsToStore[0] = new SqlParameter("@Permises", SqlDbType.NVarChar);
        paramsToStore[0].Size = 15;
        paramsToStore[0].Value = "GG236";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_Ol_PopulateBuyerForSearch", paramsToStore).Tables[0];

        try
        {
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dtrow in dt.Rows)
                {
                    Entery enobj = new Entery();
                    enobj.id = dtrow["id"].ToString();
                    enobj.buyer = dtrow["buyer"].ToString();
                    BuyerInfo.Add(enobj);
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return BuyerInfo;
    }
    public class EntryStyle
    {

        public string id { get; set; }
        public string styleno { get; set; }
    }
    public List<EntryStyle> styleInfo { get; set; }

    [WebMethod]
    public List<EntryStyle> LoadStyle(int id)
    {

        List<EntryStyle> styleInfo = new List<EntryStyle>();
        DataTable dt = new DataTable();
        SqlConnection con = new SqlConnection("server=192.168.41.19,1433; uid=sa; pwd=$up3r; database=VGEMS2005_BACKUP; Connect Timeout=30000");
        string stylestr = string.Empty;
        stylestr = "select  isnull(STYLENO,'') STYLENO ,isnull(id,0) id from STYLE where  styleno is not null and id in( select style from req_acc)  and buyer='" + id + "'";
        SqlDataAdapter da = new SqlDataAdapter(stylestr, con);
        da.Fill(dt);
        try
        {
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dtrow in dt.Rows)
                {
                    EntryStyle enobj = new EntryStyle();
                    enobj.styleno = dtrow["styleno"].ToString();
                    enobj.id = dtrow["id"].ToString();
                    styleInfo.Add(enobj);
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return styleInfo;
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public string Check_PartyStatus(string Compcode, string party, string Date, string FormType)
    {
        string msg = "";

        if (FormType.ToUpper() == "PRODUCTION" || FormType.ToUpper() == "SAMPLECHALLAN" || FormType.ToUpper() == "POFAB" || FormType.ToUpper() == "POACC"
            || FormType.ToUpper() == "ISSUEF" || FormType.ToUpper() == "ISSUEA" || FormType.ToUpper() == "ACC_MIS_ISSUE" || FormType.ToUpper() == "FAB_MIS_ISSUE")// || FormType.ToUpper() == "GRNFAB" || FormType.ToUpper() == "GRNACC"
        {
            string strget = "sp_Check_StopPayment " + party + ", '" + Date + "','" + Compcode + "'";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0][0].ToString() == "1")
                    msg = dt.Rows[0][1].ToString();
            }
        }

        return msg;
    }


}



public class ProductionHr
{
    public string LineNO;
    public string H1;
    public string H2;
    public string H3;
    public string H4;
    public string H5;
    public string H6;
    public string H7;
    public string H8;
    public string H9;
    public string H10;
    public string H11;
    public string H12;
}



public class Premises
{
    public string ID;
    public string PremisesName;
}


