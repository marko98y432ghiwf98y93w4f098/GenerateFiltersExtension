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
    

    public static void dTextRange(TextRange p)          //untested
    {
        EditPoint x1 = p.StartPoint;          //id
        EditPoint x2 = p.EndPoint;


        DTE x3 = p.DTE;          //relation
        TextRanges x4 = p.Collection;
        
        
        




















        /*
        p.Equals();          //i   object
        p.GetHashCode();
        p.GetType();
        p.ToString();
        */
    }
}