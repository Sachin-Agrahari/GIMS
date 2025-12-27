using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;

namespace Vgems_WebApi
{
    public class NumberFormatter
    {

        public string NumberWithAccountFormat(float Number)
        {
            string ret = "";
            if (Number > 0)
            {
                ret = (Number).ToString("N", new CultureInfo("en-IN"));
            }
            return ret;
        }

        public string NumberWithAccountFormat(string Number)
        {
            float Val = (Number == "" ? 0 : float.Parse(Number));
            string ret = "";
            if (Val > 0)
            {
                ret = (Val).ToString("N", new CultureInfo("en-IN"));
            }
            return ret;
        }


        public string NumberRound(float Number, int round)
        {
            string ret = "";
            if (Number > 0)
            {
                if (round > 0)
                {
                    string FRN = new string('0', round);
                    ret = (Number).ToString("######0." + FRN);
                }
                else
                    ret = (Number).ToString("######0");
            }
            return ret;
        }

        public string NumberRound(string Number, int round)
        {
            float Val = (Number == "" ? 0 : float.Parse(Number));
            string ret = "";
            if (Val > 0)
            {
                if (round > 0)
                {
                    string FRN = new string('0', round);
                    ret = (Val).ToString("######0." + FRN);
                }
                else
                    ret = (Val).ToString("######0");
            }
            return ret;
        }

    }
}