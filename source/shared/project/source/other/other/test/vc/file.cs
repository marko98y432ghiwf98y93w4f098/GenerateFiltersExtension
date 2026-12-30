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
using VSLangProj;




namespace extension;

public partial class test
{





    public static void vcFile(VCFile x)
    {
        


        //id
        string name = x.Name;          //file.cpp
        string itemName = x.ItemName;          //file.cpp
        string extension = x.Extension;          //.filters, .h, .cpp

        string fullPath = x.FullPath;          //<fullPath>\\file.cpp
        string relativePath = x.RelativePath;          //<relativePath>\\file.cpp
        string unexpandedRelativePath = x.UnexpandedRelativePath;          //<relativePathUnexpanded>\\file.cpp



        string kind = x.Kind;          //[VCFile]
                                       //strings[0].Add(kind);

        string itemType = x.ItemType;          //[null, clInclude, none, clCompile]
                                               //strings[1].Add(itemType);

#if !s2015
        string contentType = x.ContentType;          //[Filters, cppHeader, "", cppCode]
#endif
        //strings[2].Add(contentType);

        string fileType = x.FileType.ToString();          //enum     eFileType[Filters, CppHeader, Document, CppCode]
                                                          //strings[3].Add(fileType);

        string subType = x.SubType;          //[""]
                                             //strings[4].Add(subType);

        bool deploymentContent = x.DeploymentContent;          //false





        //children
        IVCCollection items = (IVCCollection)x.Items;          //iVcCollection
        IVCCollection fileConfigurations = (IVCCollection)x.FileConfigurations;          //iVcCollection
        
        string customTool = x.CustomTool;          //[""]
        //strings[5].Add(customTool);







        //parent, sibling
        ProjectItem object2 = (ProjectItem)x.Object;          //projectItem
        object parent = x.Parent;          //vcProject, vcFilter
        VCProject project = (VCProject)x.project;          //vcProject
        VCProjectEngine vcProjectEngine = (VCProjectEngine)x.VCProjectEngine;          //vcProjectEngine








































        //x.MatchName;



        //x.Move;
        //x.CanMove;
        //x.Remove;

        //x.GetFileConfigurationForProjectConfiguration;



        //x.AddFile;                    da li je moguce dodati pod fajl
        //x.CanAddFile;
        //x.RemoveFile;















































        //vcFileShim
        dynamic x2 = x;


        //id
        string itemFileName = x2.ItemFileName;
        string itemFullPath = x2.ItemFullPath;
        string persistPath = x2.PersistPath;



        bool isBuildable = x2.IsBuildable;
        bool isGenerator = x2.IsGenerator;
        bool isSharedItem = x2.IsSharedItem;





        //parent,   sibling
        nint externalCookie = x2.ExternalCookie;
        uint externalCookieId = x2.ExternalCookieID;


        ProjectItem projectItem = x2.ProjectItem;
        VSProjectItem vsObject = x2.VsObject;


        //object parentName = x2.ParentName;                    deprecated

        VCProject projectInternal = x2.ProjectInternal;
        string s1 = projectInternal.Name;
        string s2 = projectInternal.ProjectFile;

        VCProject containingSharedProject = x2.ContainingSharedProject;
        string s3 = containingSharedProject?.Name;
        string s4 = containingSharedProject?.ProjectFile;

        //object toolInternal = x2.ToolInternal;                    deprecated
        //object projectConfiguration = x2.ProjectConfiguration;                    deprecated



    }
}