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

    public delegate void vcx<T>(T x);
    public static void vcCollection<T>(IVCCollection x, vcx<T> v) { foreach (T x2 in x) v(x2); }



    public static void vcProject(VCProject p)
    {



        //children
        object o7 = p.Files;          //iVcCollection
        object o8 = p.Filters;          //iVcCollection
        object o12 = p.Items;          //iVcCollection,          files and top level filters

        object o27 = p.References;          //iVcCollection,   references?
        object o28 = p.ReferencesConsumableByDesigners;          //vcReferences,   references?
        object o40 = p.VCReferences;          //vcReferences


        //children   notImportant
        object o4 = p.Configurations;          //iVcCollection
#if !s2013
        object o1 = p.ActiveConfiguration;          //vcConfiguration          [Debug|Win32]
#endif
        object o22 = p.Platforms;          //iVcCollection, vcPlatform
        object o38 = p.ToolFiles;          //iVcCollection,          customBuild rule files


        //vcCollection<VCFile>((IVCCollection)p.Files, vcFile);
        //vcCollection<VCFilter>((IVCCollection)p.Filters, vcFilter);
















        //id
        object o18 = p.Name;          //string,          get,set          [projectName]
        object o11 = p.ItemName;          //string          [projectName]
        object o24 = p.ProjectDirectory;          //string          [<fullPath>]
        object o25 = p.ProjectFile;          //string          [<fullPath>\projectName.vcxproj]
        object o26 = p.ProjectGUID;          //string,          internal          [{68E94CA8-81F4-4C52-9BE3-8C34F323FCF7}]

        object o10 = p.IsDirty;          //bool,     internal          [false]



        //id   notImportant
        object o14 = p.Kind;          //string,          enum vsCmElement          [VCProject]
        object o13 = p.keyword;          //string,          help keyword dynamic          [Win32Proj]

        object o5 = p.FileEncoding;          //string          [utf-8]
        object o6 = p.FileFormat;          //enum   fileFormat (ansi, unicode, utf8)          [eUTF8]

        object o34 = p.ShowAllFiles;          //bool,          solutionExplorer show all disk files          [false]
#if !s2013
        object o3 = p.Capabilities;          //string          [AllTargetOutputGroups IntegratedConsoleDebugging VisualStudioWellKnownOutputGroups VCProject SDKReferences native desktop ProjectReferences SupportsOnlineEnvironments SourceItemsFromImports ProjectConfigurationsDeclaredAsItems SharedProjectReferences VisualC WinRTReferences VCProjectEngineFactory OutputGroups RunningInVisualStudio Microsoft.VisualStudio.ProjectSystem.RetailRuntime AssemblyReferences PropertyManager COMReferences HostSetActiveProjectConfiguration]
#endif
#if !s2010
        object o9 = p.GetAllowedReferencesTypes;          //uint,   enum?          [36   32-shared   4-cpp]
#endif

        object o29 = p.RootNamespace;          //string,          rootNamespace for project to be used for managed resource dll naming          [projectName]




        //platform     notImportant
#if !s2013
        object o15 = p.LatestTargetPlatformVersion;          //string          [10.0.22000.0]
#endif
#if !s2012
        object o35 = p.SupportedPlatformNames;          //string          [ARM;Win32;x64]
#endif
        object o36 = p.TargetFrameworkMoniker;          //string          [null]
        object o37 = p.TargetFrameworkVersion;          //enumFrameworkVersion          [eFrameworkVersionUnknown]







        //parent,   sibling
        Project o19 = (Project)p.Object;          //dte project
        VCProject o23 = (VCProject)p.project;          //vcProject          []
        object o21 = p.Parent;          //object,          parent immediate          [null]
        VCProjectEngine o39 = (VCProjectEngine)p.VCProjectEngine;          //vcProjectEngine          []








        //deprecated
        //object o2 = p.AssemblyReferenceSearchPaths;          deprecated
        //object o16 = p.ManagedDBConnection;          deprecated          internal
        //object o17 = p.ManagedDBProvider;          deprecated          internal

        //internal
        object o20 = p.OwnerKey;          //string,          internal          []
        object o30 = p.SccAuxPath;          //string,          internal          []
        object o31 = p.SccLocalPath;          //string,          internal          []
        object o32 = p.SccProjectName;          //string,          internal          []
        object o33 = p.SccProvider;          //string,          internal          []




































        //p.IsCapabilityPresent;          //methods
        //p.Version;




        //p.Save;
        //p.LoadUserFile;
        //p.SaveUserFile;







        //p.GetVCService;
        //p.MakeManagedDBConnection;










        //p.ContainsFileEndingWith;
        //p.ContainsFileWithItemType;
        //p.GetFilesEndingWith;
        //p.GetFilesWithItemType;
        //p.FindFile;

        //p.MatchName;          //          checked collection item









        //p.AddFile;
        //p.AddFilter;
        //p.AddToolFile;
        //p.IncludeHeaderFile;

        //p.AddConfiguration;
        //p.AddRuleDefinition;
        //p.AddPlatform;

        //p.AddActiveXReference;
        //p.AddAssemblyReference;
        //p.AddProjectReference;
        //p.AddSdkReference;
        //p.AddWebReference;
        //p.AddWinRTReference;



        //p.CanAddFile;
        //p.CanAddFilter;

        //p.CanAddActiveXReference;
        //p.CanAddAssemblyReference;
        //p.CanAddProjectReference;
        //p.CanAddSdkReference;
        //p.CanAddWinRTReference;




        //p.RemoveFile;
        //p.RemoveFilter;
        //p.RemoveToolFile;

        //p.RemoveReference;

        //p.RemoveConfiguration;
        //p.RemoveRuleDefinition;
        //p.RemovePlatform;






































        /*
        [Microsoft.VisualStudio.Project.VisualC.VCProjectEngine, Version=18.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a]
        [Microsoft.VisualStudio.Project.VisualC.VCProjectEngine.VCProjectShim]

        Microsoft.VisualStudio.Project.VisualC.IVCProjectFormatProvider     ProjectFormatProvider;
        string     ProjectFullPath;
        System.Guid     ProjectGuid;
        Microsoft.VisualStudio.Shell.Interop.IVsHierarchy     VsHierarchy;
        string[]     SharedProjectImports;
        bool     IsSharedProject;
        string     AggregateProjectTypes;
        bool     IsInConversion;
        bool     SkipEvaluation;
        VSLangProj.BuildManager     BuildManager;
        EnvDTE.DTE     DTE;
        VSLangProj.VSProjectEvents     Events;
        VSLangProj.Imports     Imports;
        EnvDTE.Project     Project;
        VSLangProj.References     References;
        string     TemplatePath;
        EnvDTE.ProjectItem     WebReferencesFolder;
        bool     WorkOffline;
        VSLangProj80.VSProjectEvents2     Events2;
        object     PublishManager;
        string     ItemFileName;
        string     ItemFullPath;
        string     ParentName;
        Microsoft.VisualStudio.VCProjectEngine.VCConfiguration     ProjectConfiguration;
        Microsoft.VisualStudio.VCProjectEngine.VCProject     ProjectInternal;
        string     PersistPath;
        bool     ExcludedFromBuildInternal;
        object     ToolInternal;
        Microsoft.VisualStudio.ProjectSystem.Properties.IProjectPropertiesContext     ProjectPropertiesContext;
        bool     IsReadOnlyProject;
        nint     ExternalCookie;
        uint     ExternalCookieID;
        object     AutomationObject;
        object     AutomationCollection;
        object     VsObject;

        void     ShowBuildCustomizationsDialog  ();
        bool     ShouldScheduleUpdateForChangedImports  (int  count,   string[]  rgImports);
        bool     IsUpdatePendingAfterImportsChanged  ();
        System.Threading.Tasks.Task`1[[System.Guid, mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089]]     GetDebugPropertyPageGuidAsync  ();
        void     OnActiveConfigurationChanged  ();
        int     OpenChildren  ();
        int     CloseChildren  ();
        int     OnBatchRetargetingBegin  ();
        int     OnBatchRetargetingEnd  ();
        System.Threading.Tasks.Task     RetargetAsync  (System.IO.TextWriter  outputLogger,   Microsoft.VisualStudio.ProjectSystem.VS.RetargetOptions  options,   Microsoft.VisualStudio.ProjectSystem.VS.IProjectTargetChange  projectTargetChange,   string  backupLocation);
        System.Threading.Tasks.Task`1[[System.Collections.Immutable.IImmutableList`1[[System.String, mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089]], System.Collections.Immutable, Version=10.0.0.1, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a]]     GetAffectedFilesAsync  (Microsoft.VisualStudio.ProjectSystem.VS.IProjectTargetChange  projectTargetChange);
        void     Close  ();
        void     CanAddFile2  (string  file);
        void     CanAddVCFile  (Microsoft.VisualStudio.VCProjectEngine.VCFile  file);
        void     CanAddFilter2  (string  filter,   bool  setErrorInfo);
        void     DoSave  (string  fileName,   bool  remember,   Microsoft.VisualStudio.VCProjectEngine.enumFileFormat  fileFormat);
        Microsoft.VisualStudio.Project.VisualC.VCProjectEngine.IVCGlobals     GetGlobals  ();
        void     AddChild  (object  child);
        void     RemoveChild  (object  child);
        void     AddConfigurationInternal  (string  configurationName);
        void     AddPlatformInternal  (string  platformName);
        void     RemovePlatformInternal  (object  platform);
        bool     IsManaged  ();
        void     SetShowAllFiles  (bool  showAllFiles);
        void     AddDelayedFiles  (string  addDelayedFiles);
        void     GetFileIdsEndingWith  (string  endingWith,   uint  celt,   uint[]  itemIds,   uint&  actual);
        void     GetFileIdsWithItemType  (string  itemType,   uint  celt,   uint[]  itemIds,   uint&  actual);
        void     BatchAddFileEventsOnLoad  (Microsoft.VisualStudio.Project.VisualC.VCProjectEngine.IVCOnLoadAddFiles  batchAddItems);
        bool     CanBeUpgraded  ();
        int     Upgrade  (bool  createBackup,   string  backupLocation);
        System.Threading.Tasks.Task`1[[System.Int32, mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089]]     UpgradeAsync  (System.IO.TextWriter  outputLogger,   Microsoft.VisualStudio.ProjectSystem.VS.RetargetOptions  options,   Microsoft.VisualStudio.ProjectSystem.VS.IProjectTargetChange  projectTargetChange,   string  backupLocation,   bool  commandLineUpgrade);
        void     DoneConvertingSolution  ();
        void     RemoveConfigurationByName  (string  configurationName);
        void     RemovePlatformByName  (string  platformName);
        void     RenameConfiguration  (string  oldName,   string  newName);
        void     CloneConfiguration  (string  templateConfigurationName,   string  configurationName);
        void     ClonePlatform  (string  templatePlatformName,   string  platformName);
        void     SetSccLocation  (string  sccProjectName,   string  sccAuxPath,   string  sccLocalPath,   string  sccProvider);
        void     CopyItemMetadata  (Microsoft.VisualStudio.VCProjectEngine.VCFile  src,   Microsoft.VisualStudio.VCProjectEngine.VCFile  dst);
        EnvDTE.ProjectItem     AddWebReference  (string  bstrUrl);
        void     CopyProject  (string  bstrDestFolder,   string  bstrDestUNCPath,   VSLangProj.prjCopyProjectOption  copyProjectOption,   string  bstrUsername,   string  bstrPassword);
        EnvDTE.ProjectItem     CreateWebReferencesFolder  ();
        void     Exec  (VSLangProj.prjExecCommand  command,   int  bSuppressUI,   object  varIn,   object&  pVarOut);
        void     GenerateKeyPairFiles  (string  publicPrivateFile,   string  publicOnlyFile);
        string     GetUniqueFilename  (object  dispatch,   string  root,   string  desiredExt);
        void     Refresh  ();
        Microsoft.VisualStudio.Project.VisualC.VCProjectEngine.CAUUID     GetPages  ();
        bool     MatchIndex  (object  index);
        string     GetPropertyValue  (string  propertyName,   string  configurationName,   string  storage);
        void     SetPropertyValue  (string  propertyName,   string  configurationName,   string  storage,   string  propertyValue);
        void     RemoveProperty  (string  propertyName,   string  configurationName,   string  storage);
        void     Dispose  ();
        string     GetContentTypeForFile  (string  fileName);
        void     GetWildcardItemsInfo  (bool&  wildcardsInProject,   bool&  wildcardsInImports,   bool&  wildcardsInProjectWereExpanded);
        System.Threading.Tasks.Task`1[[Microsoft.VisualStudio.ProjectSystem.VS.IProjectTargetChange, Microsoft.VisualStudio.ProjectSystem.VS, Version=17.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a]]     CheckForRetargetAsync  (Microsoft.VisualStudio.ProjectSystem.VS.RetargetCheckOptions  options);
        void     InternalClose  ();
        bool     Equals  (object  obj);
        bool     Equals  (object  objA,   object  objB);
        bool     ReferenceEquals  (object  objA,   object  objB);
        int     GetHashCode  ();
        System.Type     GetType  ();
        string     ToString  ();






        [Microsoft.VisualStudio.VCProjectEngine, Version=18.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a]
        [Microsoft.VisualStudio.VCProjectEngine.VCProject]

        object     References;
        string     ManagedDBProvider;
        */
    }
}