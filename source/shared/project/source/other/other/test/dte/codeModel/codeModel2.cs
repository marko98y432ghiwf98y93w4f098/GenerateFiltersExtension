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
using EnvDTE80;



namespace extension;

public partial class test
{


    public static void dCodeModel2(CodeModel2 p)          //untested
    {

        bool x1 = p.IsCaseSensitive;          //info
        string x2 = p.Language;


        DTE x3 = p.DTE;          //relation
        Project x4 = p.Parent;

        CodeElements x5 = p.CodeElements;
















        /*
        CodeAttribute x1 = p.AddAttribute();
        CodeClass x1 = p.AddClass();
        CodeDelegate x1 = p.AddDelegate();
        CodeEnum x1 = p.AddEnum();
        CodeFunction x1 = p.AddFunction();
        CodeInterface x1 = p.AddInterface();
        CodeNamespace x1 = p.AddNamespace();
        CodeStruct x1 = p.AddStruct();
        CodeVariable x1 = p.AddVariable();

        var x1 = p.Remove();

        var x1 = p.IsValidID("");

        CodeType x1 = p.CodeTypeFromFullName("");
        CodeTypeRef x1 = p.CreateCodeTypeRef();

        
        



        var x1 = p.Equals();          //i   object
        var x1 = p.GetHashCode();
        var x1 = p.GetType();
        var x1 = p.ToString();
        */





        /*
        CodeElement x1 = p.ElementFromID(0);          //codeModel2
        p.Synchronize();
        string x1 = p.DotNetNameFromLanguageSpecific();
        string x1 = p.LanguageSpecificNameFromDotNet("");
        */
    }
}