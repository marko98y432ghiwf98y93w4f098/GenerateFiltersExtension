using System;
using System.ComponentModel.Design;
using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Shell.Interop;
using Microsoft.VisualStudio.VCProjectEngine;
////using Microsoft.Internal.VisualStudio.PlatformUI;
using EnvDTE;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Reflection;
using System.Text;
using System.Linq;
using System.Configuration;




namespace extension;

public partial class test
{
    

    public static void dConfigurationManager(EnvDTE.ConfigurationManager p)          //untested
    {

        int x3 = p.Count;          //id






        DTE x1 = p.DTE;        //relation
        object x2 = p.Parent;


        object x4 = p.ConfigurationRowNames;
        EnvDTE.Configuration x5 = p.ActiveConfiguration;
        object x6 = p.PlatformNames;
        object x7 = p.SupportedPlatforms;








        /*
        p.Item();

        
        Configurations x1 = p.ConfigurationRow();
        Configurations x1 = p.Platform();

        Configurations x1 = p.AddConfigurationRow();
        Configurations x1 = p.AddPlatform();

        var x1 = p.DeleteConfigurationRow();
        var x1 = p.DeletePlatform();
        
        
        
        


















        p.Equals();        //i   object
        p.GetHashCode();
        p.GetType();
        p.ToString();

        p.GetEnumerator();          //i   iEnumerator
        */
    }
}