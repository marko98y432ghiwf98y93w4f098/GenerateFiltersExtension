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
    





    public static void dProjects(Projects p)          //untested
    {


        int x1 = p.Count;          //info
        string x3 = p.Kind;


        DTE x2 = p.DTE;        //relation
        object x4 = p.Parent;          //com.get


        Properties x5 = p.Properties;





        /*
        object x11 = p.Item();








        
        object x6 = p.Equals();        //i   object
        object x7 = p.GetHashCode();
        object x8 = p.GetType();
        object x9 = p.ToString();

        object x10 = p.GetEnumerator();          //i   iEnumerator
        */
    }
}