using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

/// <summary>
/// Summary description for BuyerOrder
/// </summary>
public class BuyerOrder
{

    public bool KeyNoStatus(string Key_Number, string EDPNo)
    {
        string str = String.Empty;
        if (EDPNo == "" && Key_Number != "")
            str = "Select isnull(ShippedStatus,0)  from Export_ORder  where KEY_NUMBER = '" + Key_Number + "'";
        else
            str = " Select  case when [Status] in ('Un Shipped','Partial') then 0 else 1 end   from STYLE_SIZE_DELIVERY where  EDP_NUMBER =  '" + EDPNo + "'";
        if ("0" == SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0].Rows[0][0].ToString())
            return false;
        else
            return true;
    }

    public BuyerOrder()
    {

    }

    public void BindDropDown(DataTable dt, DropDownList ddl, string Text, string Value)
    {
        try
        {
            if (dt.Rows.Count > 0)
            {
                ddl.DataSource = dt;
                ddl.DataTextField = Text;
                ddl.DataValueField = Value;
                ddl.DataBind();
            }
        }
        catch
        {
        }
    }

    public void BindBuyer(DropDownList ddl, string Permises)
    {
        DataTable dt = new DataTable();
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[1];
            paramsToStore[0] = new SqlParameter("@Permises", SqlDbType.NVarChar);
            paramsToStore[0].Size = 15;
            paramsToStore[0].Value = Permises;
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_Ol_PopulateBuyer", paramsToStore).Tables[0];
            dt.DefaultView.Sort = "Buyer asc";
            BindDropDown(dt, ddl, "Buyer", "id");
        }
        catch
        {
        }

    }

    public void BindBuyerForSearch(DropDownList ddl, string Permises, string Year)
    {
        DataTable dt = new DataTable();
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[2];

            paramsToStore[0] = new SqlParameter("@Permises", SqlDbType.NVarChar);
            paramsToStore[0].Size = 15;
            paramsToStore[0].Value = Permises;
            paramsToStore[1] = new SqlParameter("@Year", SqlDbType.NVarChar);
            paramsToStore[1].Size = 15;
            paramsToStore[1].Value = Year;

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_Ol_PopulateBuyerForSearch", paramsToStore).Tables[0];
            BindDropDown(dt, ddl, "Buyer", "id");

        }
        catch
        {
        }

    }

    public void BindStyle(RadComboBox ddl, string BuyerID)
    {
        DataTable dt = new DataTable();
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[1];

            paramsToStore[0] = new SqlParameter("@BuyerID", SqlDbType.NVarChar);
            paramsToStore[0].Size = 15;
            paramsToStore[0].Value = BuyerID;

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_Ol_PopulateStyle", paramsToStore).Tables[0];
            if (dt.Rows.Count > 0)
            {
                ddl.DataSource = dt;
                ddl.DataTextField = "StyleNo";
                ddl.DataValueField = "id";
                ddl.DataBind();
            }
        }
        catch
        {
        }

    }

    public void BindStyleSearching(DropDownList ddl, string BuyerID, string Year, string Compcode)
    {
        DataTable dt = new DataTable();
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[3];

            paramsToStore[0] = new SqlParameter("@BuyerID", SqlDbType.NVarChar);
            paramsToStore[0].Size = 15;
            paramsToStore[0].Value = BuyerID;
            paramsToStore[1] = new SqlParameter("@Year", SqlDbType.NVarChar);
            paramsToStore[1].Size = 15;
            paramsToStore[1].Value = Year;
            paramsToStore[2] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
            paramsToStore[2].Size = 20;
            paramsToStore[2].Value = Compcode;

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_Ol_PopulateStyleForSearch", paramsToStore).Tables[0];
            BindDropDown(dt, ddl, "StyleNo", "id");

        }
        catch
        {
        }

    }

    public void BindKeyNoSearching(RadComboBox ddl, string BuyerID, string StyleID, string Year)
    {
        DataTable dt = new DataTable();
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[3];

            paramsToStore[0] = new SqlParameter("@BuyerID", SqlDbType.NVarChar);
            paramsToStore[0].Size = 15;
            paramsToStore[0].Value = BuyerID;
            paramsToStore[1] = new SqlParameter("@StyleID", SqlDbType.NVarChar);
            paramsToStore[1].Size = 15;
            paramsToStore[1].Value = StyleID;
            paramsToStore[2] = new SqlParameter("@Year", SqlDbType.NVarChar);
            paramsToStore[2].Size = 15;
            paramsToStore[2].Value = Year;

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_Ol_PopulateKeyNumber", paramsToStore).Tables[0];

            if (dt.Rows.Count > 0)
            {
                ddl.DataSource = dt;
                ddl.DataTextField = "Key_Number";
                ddl.DataValueField = "Key_Number";
                ddl.DataBind();
            }
        }
        catch
        {
        }

    }

    public void BindFabric(DropDownList ddl)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from (Select '0' as id,'- Select -' as Fabric Union Select id,Fabric from fabric) p order by Fabric asc").Tables[0];
            BindDropDown(dt, ddl, "Fabric", "id");
        }
        catch
        {
        }

    }

    public void BindGarmentDescription(DropDownList ddl)
    {
        DataTable dt = new DataTable();
        try
        {
            // dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from (Select '0' as id,'- Select -' as Desc_1 UNION Select id,DESC_1 from DESCRIPTION  ) p Order by Desc_1 asc").Tables[0];  //where Locked is not null
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from (Select '0' as id,'- Select -' as Desc_1 UNION SELECT Desc_1 ID, Desc_1  From Description Where IsNull(Locked,'') <> 'Y')P Order By Desc_1").Tables[0];  //where Locked is not null
            BindDropDown(dt, ddl, "Desc_1", "id");
        }
        catch
        {
        }

    }

    public void BindBrand(DropDownList ddl, string BuyerID)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from ( Select '0' as id,'- Select -' as brand  UNION   Select id,brand from Brand where buyer='" + BuyerID + "') p order by brand asc").Tables[0];
            BindDropDown(dt, ddl, "brand", "id");
        }
        catch
        {
        }

    }

    public void BindDivison(DropDownList ddl, string BuyerID)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from ( Select '0' as id,'- Select -' as Division  UNION   Select id,Division from Division where Division is not null AND buyer='" + BuyerID + "') p order by Division asc").Tables[0];
            BindDropDown(dt, ddl, "Division", "id");
        }
        catch
        {
        }

    }

    public void BindSeason(DropDownList ddl)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "select * from (Select '0' as id,'- Select -' as season  UNION   Select id,season from season where season is not null AND season<>'') p order by season").Tables[0];
            BindDropDown(dt, ddl, "Season", "id");
        }
        catch
        {
        }

    }

    public void BindAgeGroup(DropDownList ddl)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from ( Select '0' as id,'- Select -' as AGDesc  UNION   Select id,AGDesc from ageGroup where AGDesc is not null ) p order by AGDesc asc").Tables[0];
            BindDropDown(dt, ddl, "AGDesc", "id");
        }
        catch
        {
        }

    }

    public void BindGarmentType(DropDownList ddl)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from ( Select '0' as id,'- Select -' as GarmentType  UNION   Select id,GarmentType from GarmentType where GarmentType is not null ) p order by GarmentType asc").Tables[0];
            BindDropDown(dt, ddl, "GarmentType", "id");
        }
        catch
        {
        }

    }

    public void BindCategoryForPCDCalculation(DropDownList ddl)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from ( Select '0' as id,'- Select -' as 'description'  UNION   Select id,[description] from styledesc where [description] is not null ) p order by [description] asc").Tables[0];
            BindDropDown(dt, ddl, "description", "id");
        }
        catch
        {
        }

    }

    public void BindPrint(DropDownList ddl)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from ( Select '0' as id,'- Select -' as 'Print'  UNION   Select id,LTRIM(RTRIM([PRINT])) as 'Print' from [PRINT]  where [PRINT]<> '-' ) p order by [PRINT] asc").Tables[0];
            BindDropDown(dt, ddl, "Print", "id");
        }
        catch
        {
        }

    }

    public void BindColour(DropDownList ddl)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select '0' as id,'- Select -' as 'Colour'  UNION  all Select id,NAME as 'Colour' from COLOUR").Tables[0];
            BindDropDown(dt, ddl, "Colour", "id");
        }
        catch
        {
        }

    }

    public void BindQuality(DropDownList ddl, string Fabric)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select '0' as id,'- Select -' as 'QUALITY'  UNION   Select id,QUALITY from QUALITY   where FABRIC='" + Fabric + "'").Tables[0];
            BindDropDown(dt, ddl, "Quality", "id");
        }
        catch
        {
        }

    }

    public void BindcolourType(DropDownList ddl)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from (Select '0' as id,'- Select -' as 'Colour_Type'  UNION   select ID,Colour_Type from Colour_Type) p order by Colour_Type asc").Tables[0];
            BindDropDown(dt, ddl, "Colour_Type", "id");
        }
        catch
        {
        }

    }

    public void BindWidth(DropDownList ddl, string Fabric, string Quality)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from (Select '0' as id,'- Select -' as 'Width'  UNION   select ID,Cast(Width as nvarchar(50)) as Width from fabricWidth where Fabric='" + Fabric + "' AND Quality='" + Quality + "') p order by Width asc").Tables[0];
            BindDropDown(dt, ddl, "Width", "id");
        }
        catch
        {
        }

    }

    public void BindCon_UOM(DropDownList ddl)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, " Select * from (Select '0' as id,'- Select -' as 'UNITS'  UNION select id,UNITS from Unit)P order by id").Tables[0];
            BindDropDown(dt, ddl, "UNITS", "id");
        }
        catch
        {
        }

    }

    public void BindPurchase_UOM(DropDownList ddl, string ConUOMID)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "  Select * from (Select '0' as id,'- Select -' as 'Description'  UNION select id,[Description] from conv_unit)P order by id").Tables[0];
            //dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "select id,[Description] from conv_unit  where iunit='" + ConUOMID + "'").Tables[0];
            BindDropDown(dt, ddl, "Description", "id");
        }
        catch
        {
        }

    }

    public void BindCurrency(DropDownList ddl)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from (Select  '- Select -' as 'Currency' Union  select distinct Currency from COUNTRY where Currency <>'' ) p Order by Currency asc").Tables[0];
            BindDropDown(dt, ddl, "Currency", "Currency");
        }
        catch
        {
        }

    }

    public void BindSamplingMerchant(DropDownList ddl)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from (Select '0' as 'id','- Select -' as 'User' UNION Select id,[User] from user_right where mFlag='S' ) p order by [User] asc").Tables[0];
            BindDropDown(dt, ddl, "User", "id");
        }
        catch
        {
        }

    }

    public void BindProductionMerchant(DropDownList ddl)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from (Select '0' as 'id','- Select -' as 'User' UNION Select id,[User] from user_right where mFlag='P' ) p order by [User] asc").Tables[0];
            BindDropDown(dt, ddl, "User", "id");
        }
        catch
        {
        }

    }

    public void BindPDForTnA(DropDownList ddl)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from (Select '0' as 'id','- Select -' as 'User' Union SELECT id,[User] FROM   USER_RIGHT where DEPT='12') p Order by [User] asc").Tables[0];
            BindDropDown(dt, ddl, "User", "id");
        }
        catch
        {
        }

    }

    public void BindFabricCoordinationForTnA(DropDownList ddl)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from (Select '0' as 'id','- Select -' as 'User' Union SELECT  id,[USER] FROM USER_RIGHT WHERE PO_Fab_COORDINATOR = 1 And Isnull([User],'') <> '' And IsNull(User_Status,0) = 0  ) p Order by [User] asc").Tables[0];
            BindDropDown(dt, ddl, "User", "id");
        }
        catch
        {
        }

    }

    public void BindAccCoordinationForTnA(DropDownList ddl)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from (Select '0' as 'id','- Select -' as 'User' Union SELECT  id,[USER] FROM USER_RIGHT WHERE PO_ACC_COORDINATOR = 1 And Isnull([User],'') <> '' And IsNull(User_Status,0) = 0  ) p Order by [User] asc").Tables[0];
            BindDropDown(dt, ddl, "User", "id");
        }
        catch
        {
        }

    }

    public void BindManufacturingUnit(DropDownList ddl)
    {
        DataTable dt = new DataTable();
        try
        {
            //dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from (Select '0' as 'id','- Select -' as 'PREMISES' UNION Select id,PREMISES from PREMISES ) p order by PREMISES asc").Tables[0];
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select '0' as 'id', '- Select -' as PREMISES, '0' as CompCode    union   Select id,PREMISES,RTRIM(LTRIM(CompCode)) CompCode from Premises   where  Work_Online = 'Y' order by PREMISES asc ").Tables[0];

            BindDropDown(dt, ddl, "PREMISES", "id");
        }
        catch
        {
        }

    }

    public void BindMainStyleNo(DropDownList ddl, string BuyerID, string StyleNo, string CompCode)
    {
        DataTable dt = new DataTable();
        try
        {
            string str = "sp_PopulateMainStyleNo '" + BuyerID + "', '" + StyleNo + "', '" + CompCode + "'";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            BindDropDown(dt, ddl, "StyleNo", "id");
        }
        catch
        {
        }

    }

    public void BindMaiKeyNumber(DropDownList ddl, string StyleNo)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, " Select * from (Select '0' as 'id','- Select -' as 'KEY_NUMBER'  UNION select id,KEY_NUMBER  from export_order where KEY_NUMBER not like 'SO%' AND KEY_NUMBER not like 'JO%'   AND Style='" + StyleNo + "') p   Order By KEY_NUMBER asc").Tables[0];
            BindDropDown(dt, ddl, "KEY_NUMBER", "KEY_NUMBER");
        }
        catch
        {
        }

    }

    public void BindTemplateName(DropDownList ddl)
    {
        DataTable dt = new DataTable();
        try
        {
            //  dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "SELECT DISTINCT TEM_NM FROM Template Where Tem_Type = 'P' And Isnull(MV_Active,'') In ('Y','') Order By TEM_NM").Tables[0];
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, " select * from (select '-Select-' as 'TEM_NM' union all SELECT DISTINCT TEM_NM FROM Template Where Tem_Type = 'P' And Isnull(MV_Active,'') In ('Y','') ) p Order By TEM_NM").Tables[0];

            BindDropDown(dt, ddl, "TEM_NM", "TEM_NM");
        }
        catch
        {
        }

    }

    public int ChkHoliday_Sunday(string Date)
    {
        int ret = 0;
        try
        {
            string strHoliday = " if exists(select Convert(varchar(12),HOLIDAYS,106) from Holiday_1 where Convert(varchar(12),HOLIDAYS,106) ='" + Date.Replace("-", " ") + "' ) ";
            strHoliday += " BEGIN select 1 END  else BEGIN select 0 END";
            ret = Convert.ToInt32(SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strHoliday));

        }
        catch
        {
        }
        return ret;
    }
    public string GetPCD(string Key)
    {
        string retPCD = string.Empty;
        try
        {

            string str = "select PCD from style_size_delivery where key_number='" + Key + "' ";
            retPCD = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        }
        catch { }
        return retPCD;
    }
    #region Global Validation
    public Boolean CheckRequision(int style_fab_id, string MatType, string Key_Number)
    {
        string retReq = string.Empty;
        string str = string.Empty;

        try
        {
            if (MatType == "F")
            {
                str = "select style_fab_id,* from req_fab where style_fab_id ='" + style_fab_id + "' and Key_Number='" + Key_Number + "'";

            }
            else
            {
                str = "select style_fab_id,* from req_Acc where style_fab_id ='" + style_fab_id + "' and Key_Number='" + Key_Number + "'";
            }
            retReq = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        }
        catch { }
        if (retReq != "")
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    #endregion

    #region Global Validation
    public Boolean CheckBOMOrderPremises(string keyNumber, string LoginPremises)
    {
        string retBOM = string.Empty;
        string str = string.Empty;

        try
        {
            str = "select P_CompCode from EXPORT_ORDER where KEY_NUMBER='" + keyNumber + "' and  P_CompCode='" + LoginPremises + "' ";
            retBOM = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        }
        catch { }
        if (retBOM != "")
        {
            return false;

        }
        else
        {
            return true;
        }
    }
    public Boolean CheckOtherPagePremises(string keyNumber, string LoginPremises)
    {
        string retBOM = string.Empty;
        string str = string.Empty;

        try
        {
            str = "select CompCode from EXPORT_ORDER where KEY_NUMBER='" + keyNumber + "' and  CompCode='" + LoginPremises + "' ";
            retBOM = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        }
        catch { }
        if (retBOM != "")
        {
            return true;

        }
        else
        {
            return false;
        }
    }

    #endregion
}