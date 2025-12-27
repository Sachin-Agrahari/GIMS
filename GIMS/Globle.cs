using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;


using System.IO;
using System.Text;
using System.Security.Cryptography;


/// <summary>
/// Summary description for Globle
/// </summary>

public class Globle
{
    public Globle()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public bool ChkRMGNo(string RMGNo)
    {
        string str = String.Empty;

        str = "Select count(*) from Ol_TPBillSummary where TP_No = '" + RMGNo + "'";

        if ("1" == SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0].Rows[0][0].ToString())
            return true;
        else
            return false;
    }
    public string Encrypt(string clearText)
    {
        string EncryptionKey = "DEEPAK_DISASTER";
        byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
        using (Aes encryptor = Aes.Create())
        {
            Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
            encryptor.Key = pdb.GetBytes(32);
            encryptor.IV = pdb.GetBytes(16);
            using (MemoryStream ms = new MemoryStream())
            {
                using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                {
                    cs.Write(clearBytes, 0, clearBytes.Length);
                    cs.Close();
                }
                clearText = Convert.ToBase64String(ms.ToArray());
            }
        }
        return clearText;
    }

    public string Decrypt(string cipherText)
    {
        //string EncryptionKey = "MAKV2SPBNI99212";
        string EncryptionKey = "DEEPAK_DISASTER";
        byte[] cipherBytes = Convert.FromBase64String(cipherText);
        using (Aes encryptor = Aes.Create())
        {
            Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
            encryptor.Key = pdb.GetBytes(32);
            encryptor.IV = pdb.GetBytes(16);
            using (MemoryStream ms = new MemoryStream())
            {
                using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                {
                    cs.Write(cipherBytes, 0, cipherBytes.Length);
                    cs.Close();
                }
                cipherText = Encoding.Unicode.GetString(ms.ToArray());
            }
        }
        return cipherText;
    }

    public string ConvertToFloat(string ActValue, int NoPoints)
    {
        string round2 = "0";
        if (ActValue == "")
            ActValue = "0";

        try
        {
            string str = "Select round(cast(" + ActValue + " as float)," + NoPoints + ")";
            ActValue = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
            decimal convertedFloatValue = Convert.ToDecimal(ActValue);
            if (NoPoints == 0)
                round2 = ((int)convertedFloatValue).ToString();
            else if (NoPoints == 1)
                round2 = Math.Round(convertedFloatValue, NoPoints).ToString("#0.0");
            else if (NoPoints == 2)
                round2 = Math.Round(convertedFloatValue, NoPoints).ToString("#0.00");
            else if (NoPoints == 3)
                round2 = Math.Round(convertedFloatValue, NoPoints).ToString("#0.000");
            else if (NoPoints == 4)
                round2 = Math.Round(convertedFloatValue, NoPoints).ToString("#0.0000");
        }
        catch { }
        return round2;

    }

}
