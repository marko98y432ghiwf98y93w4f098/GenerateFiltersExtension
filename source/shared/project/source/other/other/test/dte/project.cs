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


    


    public static void dProject(Project p)
    {





        
        string o13 = p.Name;          //test                    //id
        string o9 = p.FullName;          //path\test.vcxproj
        string o8 = p.FileName;          //path\test.vcxproj
        string o19 = p.UniqueName;          //dirSolutionRelative\test.vcxproj
        

        bool o11 = p.IsDirty;
        bool o18 = p.Saved;
        string o12 = p.Kind;          //guid


        




        CodeModel o1 = p.CodeModel;                    //com                    //members
        ConfigurationManager o3 = p.ConfigurationManager;                    //com
        Globals o10 = p.Globals;                    //com
        Properties o17 = p.Properties;                    //com





        

        

        DTE o4 = p.DTE;                    //com                    //relations

        VCProject o14 = (VCProject)p.Object;

        Projects o2 = p.Collection;                    //com

        ProjectItem o15 = p.ParentProjectItem;                    //com
        ProjectItems o16 = p.ProjectItems;                    //com

        //object o5 = p.Extender[""];
        string o6 = p.ExtenderCATID;          //guid
        string[] o7 = (string[])p.ExtenderNames;

























        /*object o24 = p.Save();                    //method
        object o25 = p.SaveAs();
        p.Delete();


        object o21 = p.Equals;          //i     object
        object o22 = p.GetHashCode;
        object o26 = p.ToString;
        object o23 = p.GetType;*/
    }
}