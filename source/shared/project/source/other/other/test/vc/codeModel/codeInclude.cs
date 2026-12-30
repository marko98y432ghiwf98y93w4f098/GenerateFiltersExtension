using System;
using System.ComponentModel.Design;
using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Shell.Interop;
using Microsoft.VisualStudio.VCProjectEngine;
using Microsoft.VisualStudio.VCCodeModel;
//using Microsoft.Internal.VisualStudio.PlatformUI;
using EnvDTE;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Reflection;
using System.Text;
using System.Linq;
using EnvDTE80;
using stdole;
using u;





namespace extension;

public partial class test
{


    public static void dVcCodeInclude(VCCodeInclude p)          //untested
    {
        string x1 = p.Name;          //path\fileName          //id
        string x2 = p.FullName;          //path\fileName
        string x3 = p.DisplayName;          //<"fileName>"
        string x4 = p.File;          //path\fileName.cpp      parent
        string x12 = p.Location;          //path\fileName.cpp      parent

        bool x5 = p.IsCaseSensitive;
        bool x6 = p.IsCodeType;
        bool x7 = p.IsInjected;
        bool x8 = p.IsReadOnly;
        bool x9 = p.IsZombie;

        vsCMElement x10 = p.Kind;          //vsCMElementIncludeStmt
        string x11 = p.Language;          //{B5E9BD32-6D3E-4B5D-925E-8A43B79820B4}
        
        string x13 = p.Comment;          //""
        Picture x14 = p.Picture;          //com
        
        vsCMInfoLocation x15 = p.InfoLocation;          //vsCMInfoLocationProject

        TextPoint x16 = p.StartPoint;          //com
        TextPoint x18 = p.EndPoint;          //com        
        {
            int f16 = x16.DisplayColumn;
            int f18 = x18.DisplayColumn;

            void f(vsCMPart t)
            {
                try
                {
                    TextPoint x17 = p.StartPointOf[t];          //com
                    int c = x17.DisplayColumn;
                }
                catch (Exception e) { }
                try
                {
                    TextPoint x19 = p.EndPointOf[t];          //com
                    int c = x19.DisplayColumn;
                }
                catch (Exception e) { }
            }

            ((vsCMPart[])Enum.GetValues(typeof(vsCMPart))).xFor(f);
        }


        DTE x20 = p.DTE;          //relation
        VCCodeModel x21 = p.CodeModel;
        Project x22 = p.Project;
        ProjectItem x23 = p.ProjectItem;
        VCFileCodeModel x24 = p.Parent;
        CodeElements x25 = p.Collection;
        CodeElements x26 = p.Children;


        object x27 = p.Extender[""];          //null
        string x28 = p.ExtenderCATID;          //{145257E3-3B94-4d00-9EB7-0B0A5141AB22}
        string[] x29 = p.ExtenderNames;          //string[0]
        
        


        /*
        p.GetStartPoint(vsCMPart.vsCMPartWholeWithAttributes)();
        p.GetEndPoint();

        p.IsSelf();



















        p.Equals();          //i   object
        p.GetHashCode();
        p.GetType();
        p.ToString();
        */
    }
}