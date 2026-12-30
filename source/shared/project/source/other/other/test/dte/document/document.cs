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


    public static void dDocument(Document p)          //untested
    {


        string x1 = p.Name;          //info
        string x2 = p.FullName;
        string x3 = p.Path;

        string x4 = p.Kind;
        string x5 = p.Type;
        string x6 = p.Language;

        bool x7 = p.ReadOnly;
        bool x8 = p.Saved;

        int x9 = p.TabSize;
        int x10 = p.IndentSize;




        DTE x11 = p.DTE;          //relation
        Documents x19 = p.Collection;
        ProjectItem x17 = p.ProjectItem;
        object x18 = p.Object();

        Window x15 = p.ActiveWindow;
        EnvDTE.Windows x16 = p.Windows;

        object x12 = p.Extender[""];
        string x13 = p.ExtenderCATID;
        object x14 = p.ExtenderNames;

        object x20 = p.Selection;

        

        
        
        
        
       
        
        
        


        







        /*
        p.Activate();          //command
        p.NewWindow();
        p.Close();
                
        p.Save();        
        p.Undo();
        p.Redo();



        p.Equals();        //i   object
        p.GetHashCode();
        p.GetType();
        p.ToString();
        */
    }
}