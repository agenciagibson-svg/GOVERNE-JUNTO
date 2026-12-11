using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration.Install;
using System.Linq;


namespace GoverneJuntoService
{
    [RunInstaller(true)]
    public partial class GoverneJuntoServiceInstall : System.Configuration.Install.Installer
    {
        public GoverneJuntoServiceInstall()
        {
            InitializeComponent();
        }
    }
}
