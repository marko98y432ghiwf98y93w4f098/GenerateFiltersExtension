using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
//using Microsoft.Internal.VisualStudio.PlatformUI;
using EnvDTE;

using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Shell.Interop;
using Microsoft.VisualStudio.VCProjectEngine;

using VSLangProj;




namespace extension;

public partial class test
{





    public static void vcFileShim(VCFile x)
    {



        /*[Microsoft.VisualStudio.Project.VisualC.VCProjectEngine, Version= 18.0.0.0, Culture = neutral, PublicKeyToken = b03f5f7f11d50a3a]
          [Microsoft.VisualStudio.Project.VisualC.VCProjectEngine.VCProjectFileShim]

        string UnexpandedRelativePath;
        string RelativePath;
        string SubType;
        string FullPath;
        string Name;
        string Extension;
        bool DeploymentContent;
        string ItemType;
        Microsoft.VisualStudio.VCProjectEngine.VCProject ContainingSharedProject;
        string CustomTool;
        object FileConfigurations;
        object Items;
        object Object;
        bool IsSharedItem;
        bool IsBuildable;
        bool IsGenerator;
        string ItemName;
        string Kind;
        object Parent;
        object VCProjectEngine;
        object project;
        object ContainingProject;
        object DTE;
        object ProjectItem;
        string ItemFileName;
        string ItemFullPath;
        Microsoft.VisualStudio.VCProjectEngine.VCConfiguration ProjectConfiguration;
        Microsoft.VisualStudio.VCProjectEngine.VCProject ProjectInternal;
        string PersistPath;
        bool ExcludedFromBuildInternal;
        object ToolInternal;
        string ParentName;
        nint ExternalCookie;
        uint ExternalCookieID;
        object AutomationObject;
        object AutomationCollection;
        object VsObject;

        bool CanAddFile(string subfile);
        object AddFile(string path);
        bool CanMove(object parent);
        void Move(object parent);
        void Remove();
        void RemoveFile(object file);
        Microsoft.VisualStudio.VCProjectEngine.VCFileConfiguration GetFileConfigurationForProjectConfiguration(Microsoft.VisualStudio.VCProjectEngine.VCConfiguration projectConfig);
        void CanAddFile2(string file);
        bool CanRename();
        bool CanRemove(bool deletingOnDisk);
        bool MatchName(string nameToMatch, bool fullOnly);
        void RunCustomTool();
        bool MatchIndex(object index);
        void Dispose();
        bool Equals(object obj);
        bool Equals(object objA, object objB);
        bool ReferenceEquals(object objA, object objB);
        int GetHashCode();
        System.Type GetType();
        string ToString();*/




    }
}