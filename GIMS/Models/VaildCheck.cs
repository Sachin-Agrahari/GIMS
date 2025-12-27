using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GIMS.Models
{
    public class VaildCheck
    {
        public static int CheckLogin()
        {
            if (HttpContext.Current.Session["UID"] != null)
                return 1;
            else
                return 0;
        }
    }
}