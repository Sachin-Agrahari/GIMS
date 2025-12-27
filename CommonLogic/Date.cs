using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonLogic
{
    public static class Date
    {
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

        public static DateTime GetFinancialYearFromDate(string cdate)
        {
            string FromDate = "";
            DateTime dt = Conversion.ConvertStringToDate(cdate);
            int m = dt.Month;
            int y = dt.Year;
            if (m > 3)
            {
                FromDate = (y) + "-04-01";
            }
            else
            {
                FromDate = (y-1) + "-04-01";
            }
            return Conversion.ConvertStringToDate(FromDate);
        }

        public static DateTime GetFinancialYearToDate(string cdate)
        {
            string ToDate = "";
            DateTime dt = Conversion.ConvertStringToDate(cdate);
            int m = dt.Month;
            int y = dt.Year;
            if (m > 3)
            {
                ToDate = (y+1) + "-03-31";
            }
            else
            {
                ToDate = (y) + "-03-31";
            }
            return Conversion.ConvertStringToDate(ToDate);
        }

    }
}
