using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Turba.SessionController
{
    public class AbstractSessionController : ISessionController
    {
        public virtual string SessionName
        {
            get
            {
                return this.GetType().FullName;
            }
        }

        public static void ClearAllSessions()
        {
        }
    }
}