using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.BLL.Performance.Cache
{
    [AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
    public sealed class NoCacheControlAttribute : Attribute
    {
        private readonly bool dependenciaPageLoadPai;

        public bool DependenciaPageLoadPai
        {
            get { return dependenciaPageLoadPai; }
        } 

        public NoCacheControlAttribute() { this.dependenciaPageLoadPai = false; }

        public NoCacheControlAttribute(bool DependenciaPageLoadPai) { this.dependenciaPageLoadPai = DependenciaPageLoadPai; }


    }
}
