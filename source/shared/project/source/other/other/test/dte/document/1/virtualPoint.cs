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
    

    public static void dVirtualPoint(VirtualPoint p)          //untested
    {

        int x1 = p.AbsoluteCharOffset;          //id
        int x2 = p.Line;
        int x3 = p.LineCharOffset;
        int x4 = p.LineLength;
        int x5 = p.DisplayColumn;

        int x6 = p.VirtualCharOffset;
        int x7 = p.VirtualDisplayColumn;


        bool x8 = p.AtStartOfDocument;
        bool x9 = p.AtStartOfLine;
        bool x10 = p.AtEndOfDocument;
        bool x11 = p.AtEndOfLine;





        DTE x12 = p.DTE;          //relation
        TextDocument x13 = p.Parent;
        CodeElement x14 = p.CodeElement[vsCMElement.vsCMElementOther];
        



        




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