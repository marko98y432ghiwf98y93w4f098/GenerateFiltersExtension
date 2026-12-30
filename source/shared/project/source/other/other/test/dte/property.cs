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


    public static void dProperty(Property p)          //untested
    {
        string x1 = p.Name;          //id



        object x2 = p.Value;
        object x3 = p.Object;
        short x4 = p.NumIndices;
        object x5 = p.IndexedValue[0];






        DTE x6 = p.DTE;          //relation
        object x7 = p.Application;
        Properties x8 = p.Collection;
        Properties x9 = p.Parent;

        

        /*
        p.let_Value();

































        p.Equals();        //i   object
        p.GetHashCode();
        p.GetType();
        p.ToString();
        */
    }
























































    public static void dPropertyList()
    {

        void dProperty(Properties p, HashSet<string> x)          //properties
        {
            foreach (Property x2 in p)
                x.Add(x2.Name);
        }


        IEnumerable<Property> dProperty2(Properties p)
        {
            List<Property> p2 = new();
            foreach (Property p3 in p)
                p2.Add(p3);
            return p2;
        }




        DTE d = u.project.dte;




        {


            HashSet<string> s = new();
            foreach (Project x in d.Solution.Projects)          //solution.projects.properties
                dProperty(x.Properties, s);
            string s2 = "";
            foreach (string s3 in s.ToList().OrderBy(x => x)) s2 += s3 + "\r\n";
        }





        {
            HashSet<string> s = new();
            foreach (Project p1 in d.Solution.Projects)          //solution.projects.projectItems.properties
                foreach (ProjectItem p2 in p1.ProjectItems)
                {
                    if (p2.Kind != EnvDTE.Constants.vsProjectItemKindPhysicalFile) continue;
                    dProperty(p2.Properties, s);
                }
            string s2 = "";
            foreach (string s3 in s.ToList().OrderBy(x => x)) s2 += s3 + "\r\n";
        }
    }
}