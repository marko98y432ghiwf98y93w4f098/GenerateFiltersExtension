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
    

    public static void dCodeElements(CodeElements p)          //untested
    {


        int x1 = p.Count;          //id


        DTE x2 = p.DTE;          //relation
        object x3 = p.Parent;








        /*
        p.Item(0);

        p.Reserved1();
        p.CreateUniqueID();







        

        p.Equals();        //i   object
        p.GetHashCode();
        p.GetType();
        p.ToString();

        p.GetEnumerator();          //i   iEnumerator
        */

    }
}