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




namespace extension;

public partial class test
{
    

    public static void dGlobals(Globals p)          //untested
    {


        DTE x1 = p.DTE;          //relation
        object x2 = p.Parent;

        object x5 = p.VariableNames;
        object x3 = p[""];
        bool x4 = p.VariableExists[""];
        bool x6 = p.VariablePersists[""];











        /*
        var x7 = p.Equals;          //i     object
        var x8 = p.GetHashCode;
        var x9 = p.GetType;
        var x10 = p.ToString;
        */
    }
}