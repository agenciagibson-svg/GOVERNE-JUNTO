using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Turba.SessionController
{
    public class SessionController<T> : AbstractSessionController  where T : class, ISessionController, new()
    {
        protected static T CurrentSession
        {
            get
            {
                T objNovo = new T();
                T obj = System.Web.HttpContext.Current.Items[objNovo.SessionName] as T;
                if (obj == null)
                {
                    System.Web.HttpContext.Current.Items.Add(objNovo.SessionName, objNovo);
                    obj = objNovo;
                }
                return obj;
            }
        }

        public static void ClearSession()
        {
            System.Web.HttpContext.Current.Items.Remove(new T().SessionName);
        }
    }
}