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
    

    public static void dCodeElement(CodeElement p)          //untested
    {

        string x1 = p.Name;          //id
        string x2 = p.FullName;
        vsCMElement x3 = p.Kind;
        string x4 = p.Language;
        bool x5 = p.IsCodeType;




        TextPoint x6 = p.StartPoint;          //id          main
        TextPoint x7 = p.EndPoint;
        TextPoint x8 = p.GetStartPoint();
        TextPoint x9 = p.GetEndPoint();
        vsCMInfoLocation x10 = p.InfoLocation;




        DTE x11 = p.DTE;          //relation
        CodeElements x12 = p.Collection;
        ProjectItem x13 = p.ProjectItem;
        CodeElements x14 = p.Children;
        
        object x15 = p.Extender[""];
        string x16 = p.ExtenderCATID;
        object x17 = p.ExtenderNames;
















        /*object x18 = p.Equals();          //i   object
        object x19 = p.GetHashCode();
        object x20 = p.GetType();
        object x21 = p.ToString();*/
    }
}