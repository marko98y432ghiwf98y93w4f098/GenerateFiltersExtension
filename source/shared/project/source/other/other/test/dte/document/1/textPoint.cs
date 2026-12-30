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
    

    public static void dTextPoint(TextPoint p)          //untested
    {


        int x1 = p.AbsoluteCharOffset;          //id
        int x2 = p.Line;
        int x3 = p.LineCharOffset;
        int x4 = p.LineLength;
        int x5 = p.DisplayColumn;

        bool x6 = p.AtStartOfDocument;
        bool x7 = p.AtStartOfLine;
        bool x8 = p.AtEndOfDocument;
        bool x9 = p.AtEndOfLine;
        
        
        
        
        
        
        

        DTE x10 = p.DTE;          //relation
        TextDocument x11 = p.Parent;
        CodeElement x12 = p.CodeElement[vsCMElement.vsCMElementOther];




        /*
        p.TryToShow();
        p.CreateEditPoint();
        
        p.EqualTo();        
        p.GreaterThan();
        p.LessThan();
        
        















        p.Equals();          //i   object
        p.GetHashCode();
        p.GetType();
        p.ToString();
        */
    }
}