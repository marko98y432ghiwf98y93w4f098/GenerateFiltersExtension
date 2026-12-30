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





namespace extension;

public partial class test
{


    public static void dVcFileCodeModel(VCFileCodeModel p)          //untested
    {

        string x1 = p.Language;          //id
        bool x2 = p.IsBatchOpen;
        bool x3 = p.IsManaged;
        bool x4 = p.IsMCOldSyntax;
        bool x5 = p.IsSynchronized;
        vsCMParseStatus x6 = p.ParseStatus;

        TextPoint x7 = p.StartPoint;          //id   main
        TextPoint x8 = p.EndPoint;



        DTE x9 = p.DTE;          //relation
        ProjectItem x10 = p.Parent;


        CodeElements x11 = p.CodeElements;

        CodeElements x12 = p.Attributes;
        CodeElements x13 = p.Classes;
        CodeElements x14 = p.Delegates;
        CodeElements x15 = p.Enums;
        CodeElements x16 = p.Functions;
        CodeElements x17 = p.IDLImports;
        CodeElements x18 = p.IDLLibraries;
        CodeElements x19 = p.Imports;
        CodeElements x20 = p.Includes;
        CodeElements x21 = p.Interfaces;
        CodeElements x22 = p.Macros;
        CodeElements x23 = p.Maps;
        CodeElements x24 = p.Namespaces;
        CodeElements x25 = p.Structs;
        CodeElements x26 = p.Typedefs;
        CodeElements x27 = p.Unions;
#if !s2012
        CodeElements x28 = p.UsingAliases;
#endif
        CodeElements x29 = p.Usings;
        CodeElements x30 = p.Variables;








        /*
        p.AddAttribute();
        p.AddClass();
        p.AddDelegate();
        p.AddEnum();
        p.AddFunction();
        p.AddIDLImport();
        p.AddIDLLibrary();
        p.AddImport();
        p.AddImport_2();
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

        p.CodeElementFromFullName();
        p.CodeElementFromPoint();
        p.ElementFromID();
        p.ValidateMember();
        p.ValidateMemberName();


        p.AbortTransaction();
        p.CommitTransaction();
        p.StartTransaction();
        p.BeginBatch();
        p.EndBatch();
        p.Synchronize();
        */














        /*
        p.Equals();          //i   object
        p.GetHashCode();
        p.GetType();
        p.ToString();
        */
    }
}