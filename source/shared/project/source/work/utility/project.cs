using System;
using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Shell.Interop;
using EnvDTE;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using Microsoft.VisualStudio.VCProjectEngine;
using u;
using System.Linq;
using System.Collections;
using extension;
using Microsoft.VisualStudio;
using System.Runtime.InteropServices;

namespace u;

public static class project
{
    public static DTE dte => (DTE)Package.GetGlobalService(typeof(SDTE));          //dte





    public static void documentsRefresh()          //documents          //push   document tab lazy open
    {
        try { foreach (Document x4 in dte.Documents) { } } catch { }
        ;
    }


    public static void documentActivate(string x)          //push   document tab lazy open
    {
        if (x == null) return;
        {
            Document x2 = dte.ActiveDocument;
            if (x2?.Name == x) return;
        }
        foreach (Document x2 in dte.Documents)
            if (x2.Name == x)
            {
                x2.Activate();
                break;
            }
    }


    private static IVsRunningDocumentTable dTable2;
    public static IVsRunningDocumentTable dTable => dTable2 ??= (IVsRunningDocumentTable)Package.GetGlobalService(typeof(SVsRunningDocumentTable));

    public static void documentSave(extension.shared.@file x, bool save)
    {
        var x2 = dTable;
        if (x2.FindAndLockDocument((uint)_VSRDTFLAGS.RDT_NoLock, x.n.x, out IVsHierarchy d2, out uint xId, out nint xData, out uint xCookie) != VSConstants.S_OK) return;
        if (xCookie == 0) return;

        try
        {
            if (!save)
                x2.NotifyDocumentChanged(xCookie, (uint)__VSRDTATTRIB.RDTA_DocDataIsDirty);
            else
            {
                x2.SaveDocuments((uint)(__VSRDTSAVEOPTIONS.RDTSAVEOPT_SaveIfDirty | __VSRDTSAVEOPTIONS.RDTSAVEOPT_ForceSave), d2, xId, xCookie);

                if (xData != 0)
                {
                    var x3 = (IVsPersistDocData)Marshal.GetObjectForIUnknown(xData);          //Microsoft.VisualStudio.Editor.Implementation.VsTextBufferAdapter
                    x3?.Close();
                }
            }
        }
        finally
        {
            if (xData != 0)
                Marshal.Release(xData);
        }
    }























    public static Project pActive => getActive(dte);          //project   active


    private static Project getActive(DTE dte)
    {
        object[] x = (object[])dte.ActiveSolutionProjects;
        if (x.xEmpty()) return null;
        return (Project)x[0];
    }



    extension(Project x)
    {
        public bool xIsCpp          //project   cpp
        => x != null
                    && x.CodeModel != null          //{Microsoft.VisualStudio.CommonIDE.Solutions.Dte.DteMiscProject}
                       && (x.CodeModel.Language == CodeModelLanguageConstants.vsCMLanguageMC
                           || x.CodeModel.Language == CodeModelLanguageConstants.vsCMLanguageVC);


        public VCProject xVc => (VCProject)x.Properties.Item("project").Object;
    }













































    extension(VCProject x)
    {
        public bool xIsShared
        {
            get
            {
                try
                {
                    return ((dynamic)x).IsSharedProject;
                }
                catch { return false; }
            }
        }

        public string[] xReferenceShared
        {
            get
            {
                try
                {
                    return ((IEnumerable)((dynamic)x).SharedProjectImports).Cast<object>().Select(x => x?.ToString()).ToArray();
                }
                catch { return []; }
            }
        }

        public VCFile[] xFiles => xFile(x.Files);
    }




    extension(VCFilter x) { public VCFile[] xFiles => xFile(x.Files); }




    extension(VCFile x)
    {
        public bool xExcludedFromBuildInternal
        {
            get
            {
                try
                {
                    return ((dynamic)x).ExcludedFromBuildInternal;
                }
                catch { return false; }
            }

            set
            {
                try
                {
                    ((dynamic)x).ExcludedFromBuildInternal = value;
                }
                catch { }
            }
        }
    }







    private static VCFile[] xFile(object x)
    {
        return ((IVCCollection)x).Cast<VCFile>().Where(f).ToArray();

        bool f(VCFile x)
        {
            dynamic x2 = x;
            try
            {
                if (!x2.IsSharedItem) return true;
            }
            catch (Exception)
            {
                return true;
            }

            VCProject p2 = x2.ContainingSharedProject;
            if (p2 == null) return true;

            VCProject p1 = x2.ProjectInternal;
            return (p1.Name == p2.Name) && (p1.ProjectFile == p2.ProjectFile);
        }
    }


}
