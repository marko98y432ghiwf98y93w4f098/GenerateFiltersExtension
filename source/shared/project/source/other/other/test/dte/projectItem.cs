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


    public static void dProjectItem(ProjectItem p)
    {

        string o15 = p.Name;          //id
        short o10 = p.FileCount;
        string o11 = p.FileNames[0];

        string o14 = p.Kind;          //6BB5F8EE-4483-11D3-8BCF-00C04F8EC28C
        bool o12 = p.IsDirty;         //false
        bool o13 = p.IsOpen;          //false
        bool o19 = p.Saved;          //true

        Document o4 = p.Document;          //null
        object o16 = p.Object;          //com.get          vcFiltersFileShim








        ConfigurationManager o2 = p.ConfigurationManager;          //relation
        FileCodeModel o9 = p.FileCodeModel;          //null
        Properties o18 = p.Properties;

        






        DTE o5 = p.DTE;
        ProjectItems o1 = p.Collection;
        ProjectItems o17 = p.ProjectItems;
        Project o3 = p.ContainingProject;        
        Project o20 = p.SubProject;          //null
                

        //object o6 = p.Extender[""];
        string o7 = p.ExtenderCATID;          //610d461f-d0d5-11d2-8599-006097c68e81
        string[] o8 = (string[])p.ExtenderNames;          //string[0]










        /*object o21 = p.Delete;
        object o26 = p.Open;
        object o27 = p.Remove;
        object o28 = p.Save;
        object o29 = p.SaveAs;
        object o23 = p.ExpandView;




























        object o30 = p.ToString;        //i   object
        object o24 = p.GetHashCode;
        object o22 = p.Equals;
        object o25 = p.GetType;*/
    }
}