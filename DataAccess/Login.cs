using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public class Login
    {
        RichaERPDataContext db = new RichaERPDataContext();

        public USER_RIGHT ValidateUser(string username, string password)
        { 
            return db.USER_RIGHTs.FirstOrDefault(user =>
            (user.LOGIN.ToLower() == username.ToLower() || user.PayCode.ToLower() == username.ToLower())
            && user.PASSWORD == password);
        }

    }
}
