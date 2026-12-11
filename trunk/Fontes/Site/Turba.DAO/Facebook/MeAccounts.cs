using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.DAO.Facebook.Me
{

    public class Paging
    {
        public string next { get; set; }
        public string prev { get; set; }
    }

    public class Data
    {
        public string category { get; set; }
        public string name { get; set; }
        public string access_token { get; set; }
        public string[] perms { get; set; }
        public string id { get; set; }
    }

    public class Accounts
    {
        public List<Turba.DAO.Facebook.Me.Data> data { get; set; }
        public Paging paging { get; set; }
    }
}
