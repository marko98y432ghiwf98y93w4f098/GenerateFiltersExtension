using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Xml;

using EnvDTE;

//using Microsoft.Internal.VisualStudio.PlatformUI;
using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Shell.Interop;
using Microsoft.VisualStudio.VCProjectEngine;

//using Newtonsoft.Json.Linq;

using u.api;

using VSLangProj;




namespace extension;

public partial class test
{
    public static void vcFilter(VCFilter x)
    {



        //id
        string name = x.Name;          //string          source          [change]
        string itemName = x.ItemName;          //string          source          [change]
        string canonicalName = x.CanonicalName;          //string          source\path          [change]
        string uniqueIdentifier = x.UniqueIdentifier;          //string          {44320350-60d6-4c45-b982-939b9678d4b7}          [change]



        //id   notImportant
        string kind = x.Kind;          //string          VCFilter

        string webReference = x.WebReference;          //string          ""          (url for webReference)
        eWebRefUrlBehavior urlBehavior = x.UrlBehavior;          //enum eWebRefUrlBehavior          eSaticUrl          (for webReference filters, is it hard coded in generated cs proxy code)
        
        string filter = x.Filter;          //string          ""          (file extension filter, use?)
        bool parseFiles = x.ParseFiles;          //bool          true          (intellisense allow)
        bool sourceControlFiles = x.SourceControlFiles;          //bool          true          (sourceControl allow)
        
        




        //children
        //x.Files          //iVcCollection
        //x.Filters          //iVcCollection
        //x.Items          //iVcCollection





        //parent, sibling
        ProjectItem projectItem = (ProjectItem)x.Object;          //projectItem?
        object parent = x.Parent;          //vcProject, vcFilter?
        VCProject project = (VCProject)x.project;          //vcProject
        VCProjectEngine vcProjectEngine = (VCProjectEngine)x.VCProjectEngine;          //vcProjectEngine

























        //id
        //x.MatchName;

        //x.Move;
        //x.CanMove;
        //x.Remove;


        //children
        //x.AddFile;
        //x.AddFilter;
        //x.AddWebReference;

        //x.CanAddFile;
        //x.CanAddFilter;

        //x.RemoveFile;
        //x.RemoveFilter;



































        //vcFilterShim
        dynamic x2 = x;




        {
            string s3 = reflection.getMember(typeof(VCFilter), x.GetType());

            var a = Assembly.Load("Microsoft.VisualStudio.Project.VisualC.VCProjectEngine, Version=18.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a");
            var t4 = a.GetType("Microsoft.VisualStudio.Project.VisualC.VCProjectEngine.IVSProjectItemImpl");
            string s4 = reflection.getMember(typeof(VCFilter), t4);

            var t5 = a.GetType("Microsoft.VisualStudio.Project.VisualC.VCProjectEngine.VCFilterShim");
            var f5 = t5.GetProperty("ProjectShim", BindingFlags.FlattenHierarchy | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            object o5 = f5.GetValue(x2);
            VCProject o6 = (VCProject)o5;
            string s5 = o6.Name;
        }




        //internal     vcFilterShim
        nint externalCookie = x2.ExternalCookie;
        uint externalCookieID = x2.ExternalCookieID;
        ProjectItem automationObject = x2.AutomationObject;
        ProjectItems automationCollection = x2.AutomationCollection;
        //var t = com.getType(automationCollection);
        //Microsoft.VisualStudio.Project.VisualC.VCProjectEngine.IVSProjectItemImpl automationObject2 = automationObject;
        //object vsObject = x2.VsObject;                    com     eFail


    }
}