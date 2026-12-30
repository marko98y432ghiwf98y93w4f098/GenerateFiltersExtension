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


    public static void dDte(DTE p)          //untested
    {
        string x1 = p.FileName;          //id
        string x2 = p.FullName;
        string x3 = p.Name;

        string x4 = p.Edition;
        string x5 = p.Version;
        int x6 = p.LocaleID;

        string x7 = p.CommandLineArguments;        
        string x8 = p.RegistryRoot;

        bool x81 = p.UserControl;
        bool x9 = p.SuppressUI;
        vsDisplay x10 = p.DisplayMode;
        vsIDEMode x11 = p.Mode;





        DTE x12 = p.DTE;          //realtion
        DTE x13 = p.Application;


        SourceControl x14 = p.SourceControl;        
        Properties x16 = p.Properties["", ""];
        ItemOperations x17 = p.ItemOperations;
        Find x18 = p.Find;

        Events x19 = p.Events;
        Debugger x20 = p.Debugger;

        AddIns x21 = p.AddIns;
        Commands x22 = p.Commands;
        ContextAttributes x23 = p.ContextAttributes;
        Macros x24 = p.Macros;
        DTE x25 = p.MacrosIDE;
        Globals x26 = p.Globals;        
        ObjectExtenders x27 = p.ObjectExtenders;
        
        







        Solution x28 = p.Solution;
        object x29 = p.ActiveSolutionProjects;          //solution
        Documents x15 = p.Documents;
        Document x30 = p.ActiveDocument;

        SelectedItems x31 = p.SelectedItems;
        bool x32 = p.IsOpenFile["", ""];






        Window x33 = p.ActiveWindow;          //gui
        Window x34 = p.MainWindow;
        EnvDTE.Windows x35 = p.Windows;
        WindowConfigurations x36 = p.WindowConfigurations;

        object x37 = p.CommandBars;
        StatusBar x38 = p.StatusBar;

        UndoContext x39 = p.UndoContext;




        













        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        

        






        /*
        var x1 = p.GetObject(")";          //command
        var x1 = p.SatelliteDllPath("", "");

        var x1 = p.ExecuteCommand("", "");
        var x1 = p.LaunchWizard("", new object[] { });
        var x1 = p.Quit();




        var x1 = p.Equals;        //i   object
        var x1 = p.GetHashCode;
        var x1 = p.GetType;
        var x1 = p.ToString;
        */
    }
}