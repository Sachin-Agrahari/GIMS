using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace DataAccess
{
    public static class CommonModule
    {
        public static DateTime CreateFYFromDate(string Date)
        {
            DateTime FromDate = new DateTime();
            try
            {
                if (Date != "")
                {
                    FromDate = ConvertStringToDate(Date);
                    if (FromDate.Month > 3)
                    {
                        FromDate = ConvertStringToDate(FromDate.Year + "-04-01");
                    }
                    else
                    {
                        FromDate = ConvertStringToDate(FromDate.Year - 1 + "-04-01");
                    }
                }

            }
            catch
            {

            }

            return FromDate;
        }

        public static DateTime CreateFYToDate(string Date)
        {
            DateTime FromDate = new DateTime();
            try
            {
                if (Date != "")
                {
                    FromDate = ConvertStringToDate(Date);
                    if (FromDate.Month > 3)
                    {
                        FromDate = ConvertStringToDate(FromDate.Year + 1 + "-03-31");
                    }
                    else
                    {
                        FromDate = ConvertStringToDate(FromDate.Year + "-03-31");
                    }
                }

            }
            catch
            {

            }

            return FromDate;
        }

        public static string ConvertNumberToString(string str, int round)
        {
            float val = 0;
            if (str != "")
                val = Convert.ToSingle(str);

            string fixDigi = string.Concat(Enumerable.Repeat("0", round));
            if (round > 0)
                return val.ToString(("#######." + fixDigi));
            else
                return val.ToString("#######");
        }

        public static DateTime ConvertStringToDate(string str)
        {
            DateTime val = new DateTime();
            try
            {
                if (str != "")
                    val = Convert.ToDateTime(str);

            }
            catch
            {

            }

            return val;
        }

        public static int ConvertStringToInt(string str)
        {
            int val = 0;
            try
            {
                if (str != "")
                    val = Convert.ToInt32(str);
            }
            catch
            {

            }

            return val;
        }

        public static float ConvertStringToFloat(string str)
        {
            float val = 0;
            try
            {
                if (str != "")
                    val = Convert.ToSingle(str);
            }
            catch
            {

            }

            return val;
        }

        public static Boolean ConvertStringToBoolean(string str)
        {
            Boolean val = false;
            try
            {
                if (str != "")
                    val = Convert.ToBoolean(str == "1" ? true : false);
            }
            catch
            {

            }

            return val;
        }

        public static byte[] String_To_Bytes2(string strInput)
        {
            int numBytes = (strInput.Length) / 2;

            byte[] bytes = new byte[numBytes];

            for (int x = 0; x < numBytes; ++x)
            {
                bytes[x] = Convert.ToByte(strInput.Substring(x * 2, 2), 16);
            }

            return bytes;
        }
    }
}