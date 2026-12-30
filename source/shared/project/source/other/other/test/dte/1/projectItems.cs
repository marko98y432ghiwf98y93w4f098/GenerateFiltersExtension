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
using Microsoft.VisualStudio.PlatformUI;




namespace extension;

public partial class test
{
    

    public static void dProjectItems(ProjectItems p)
    {
        
        int o2 = p.Count;          //2
        string o4 = p.Kind;          //guid          26FE99B0-8BBA-4436-83FC-B546C6FD3EDC





        DTE o3 = p.DTE;          //com
        Project o1 = p.ContainingProject;          //com
        Project o5 = (Project)p.Parent;          //com.get





        /*
        ProjectItem o15 = p.Item(0);
        
        object o6 = p.AddFolder;
        object o7 = p.AddFromDirectory;
        object o8 = p.AddFromFile;
        object o9 = p.AddFromFileCopy;
        object o10 = p.AddFromTemplate;

























        object o11 = p.Equals;        //i   object
        object o13 = p.GetHashCode;
        object o14 = p.GetType;
        object o16 = p.ToString;

        object o12 = p.GetEnumerator;          //i   iEnumerator
        */
    }

}