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





namespace extension;

public partial class test
{


    public static void dVcCodeModel(VCCodeModel p)          //untested
    {

        string x1 = p.Language;          //id
        bool x2 = p.IsCaseSensitive;
        bool x3 = p.IsSynchronized;






        DTE x4 = p.DTE;          //relation
        Project x5 = p.Parent;



        CodeElements x6 = p.CodeElements;

        CodeElements x7 = p.Attributes;
        CodeElements x8 = p.Classes;
        CodeElements x9 = p.Delegates;
        CodeElements x10 = p.DialogClasses;
        CodeElements x11 = p.Enums;
        CodeElements x12 = p.Functions;
        CodeElements x13 = p.IDLImports;
        CodeElements x14 = p.IDLLibraries;
        CodeElements x15 = p.Imports;
        CodeElements x16 = p.Includes;
        CodeElements x17 = p.Interfaces;
        CodeElements x18 = p.Macros;
        CodeElements x19 = p.Maps;
        CodeElements x20 = p.Namespaces;
        CodeElements x21 = p.Structs;
        CodeElements x22 = p.Typedefs;
        CodeElements x23 = p.Unions;
#if !s2012
        CodeElements x24 = p.UsingAliases;
#endif
        CodeElements x25 = p.Usings;
        CodeElements x26 = p.Variables;







        /*
        p.AddAttribute();
        p.AddClass();
        p.AddDelegate();
        p.AddEnum();
        p.AddFunction();
        p.AddIDLImport();
        p.AddIDLLibrary();
        p.AddImport();
        p.AddInclude();
        p.AddInterface();
        p.AddMacro();
        p.AddMap();
        p.AddNamespace();
        p.AddStruct();
        p.AddTypedef();
        p.AddUnion();
        p.AddUsing();
        p.AddUsingAlias();
        p.AddVariable();

        p.Remove();
        p.RemoveEx();

        p.ValidateMember();
        p.ValidateMemberName();
        p.IsValidID();
        p.ElementFromID();

        p.CodeElementFromFullName();
        p.CodeElementFromFullName2();
        p.CodeTypeFromFullName();
        p.CodeTypeFromFullName2();

        p.CreateCodeTypeRef();
        p.GetClassesDerivedFrom();

        p.LanguageSpecificNameFromDotNet();
        p.DotNetNameFromLanguageSpecific();




        p.StartTransaction();
        p.AbortTransaction();
        p.CommitTransaction();

        p.Synchronize();
        p.SynchronizeCancellable();
        p.SynchronizeFiles();
        */




















        /*
        p.Equals();          //i   object
        p.GetHashCode();
        p.GetType();
        p.ToString();
        */

    }
}