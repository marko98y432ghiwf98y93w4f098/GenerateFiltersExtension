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
    

    public static void dEditPoint(EditPoint p)          //untested
    {


        int x1 = p.AbsoluteCharOffset;          //id
        int x2 = p.Line;
        int x3 = p.LineCharOffset;
        int x4 = p.LineLength;
        int x5 = p.DisplayColumn;

        bool x6 = p.AtStartOfDocument;
        bool x7 = p.AtStartOfLine;
        bool x8 = p.AtEndOfDocument;
        bool x9 = p.AtEndOfLine;
        
        
        
        
        
        
        

        DTE x10 = p.DTE;          //relation
        TextDocument x11 = p.Parent;
        CodeElement x12 = p.CodeElement[vsCMElement.vsCMElementOther];









        /*
        p.GetLines();
        p.GetText();
        p.CreateEditPoint();

        p.ReadOnly();
        p.StartOfDocument();
        p.StartOfLine();
        p.EndOfDocument();
        p.EndOfLine();

        p.EqualTo();
        p.GreaterThan();
        p.LessThan();





        p.TryToShow();
        p.OutlineSection();
        p.SmartFormat();


        p.Copy();
        p.Cut();
        p.Delete();
        p.DeleteWhitespace();
        p.FindPattern();
        p.Insert();
        p.InsertFromFile();
        p.Paste();
        p.ReplacePattern();
        p.ReplaceText();


        p.ChangeCase();
        p.Indent();
        p.Unindent();
        p.PadToColumn();
        p.LineDown();
        p.LineUp();
        p.MoveToAbsoluteOffset();
        p.MoveToLineAndOffset();
        p.MoveToPoint();
        p.CharLeft();
        p.CharRight();
        p.WordLeft();
        p.WordRight();


        p.ClearBookmark();
        p.NextBookmark();
        p.PreviousBookmark();
        p.SetBookmark();

        


        


























        p.Equals();          //i   object
        p.GetHashCode();
        p.GetType();
        p.ToString();
        */
    }
}