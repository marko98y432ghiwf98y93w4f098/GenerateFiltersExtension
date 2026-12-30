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
    

    public static void dTextPane(TextPane p)          //untested
    {
        
        int x1 = p.Height;          //id
        int x2 = p.Width;
        TextPoint x3 = p.StartPoint;

        TextSelection x4 = p.Selection;






        DTE x5 = p.DTE;          //relation
        TextPanes x6 = p.Collection;
        Window x7 = p.Window;







        /*
        p.Activate();
        p.TryToShow();
        p.IsVisible();























        p.Equals();          //i   object
        p.GetHashCode();
        p.GetType();
        p.ToString();
        */
    }
}