using System;
using System.ComponentModel.Design;
using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Shell.Interop;
using Microsoft.VisualStudio.VCProjectEngine;
//using Microsoft.Internal.VisualStudio.PlatformUI;
using EnvDTE;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Reflection;
using System.Text;
using System.Linq;




namespace extension;

public partial class test
{
    




    public static void dProperties(Properties p)          //untested
    {
        
        int x1 = p.Count;          //id
        


        



        DTE x2 = p.DTE;          //relation
        object x3 = p.Application;
        object x4 = p.Parent;




        /*
        Property x5 = p.Item(0);
        





























        p.Equals();        //i   object
        p.GetHashCode();
        p.GetType();
        p.ToString();

        p.GetEnumerator();          //i   iEnumerator
        */
    }
}