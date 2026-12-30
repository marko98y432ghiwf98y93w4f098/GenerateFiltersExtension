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
    

    public static void dTextDocument(TextDocument p)          //untested
    {
        string x1 = p.Type;          //id
        string x2 = p.Language;
        int x3 = p.IndentSize;
        int x4 = p.TabSize;



        DTE x5 = p.DTE;          //relation
        Document x6 = p.Parent;

        TextPoint x7 = p.StartPoint;
        TextPoint x8 = p.EndPoint;
        TextSelection x9 = p.Selection;







        /*
        p.CreateEditPoint();
        
        p.MarkText();
        p.ReplacePattern();
        p.ReplaceText();

        p.ClearBookmarks();

        p.PrintOut();





        




















        p.Equals();          //i   object
        p.GetHashCode();
        p.GetType();
        p.ToString();
        */
    }
}