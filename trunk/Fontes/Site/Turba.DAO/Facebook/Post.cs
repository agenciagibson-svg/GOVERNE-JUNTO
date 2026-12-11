using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.DAO.Facebook
{
    public class Post
    {
        public string id { get; set; }
        public string from { get; set; }
        public string to { get; set; }
        public string message { get; set; }
        public string[] message_tags { get; set; }
        public string picture { get; set; }
    }
}
