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
    

    public static void dTextSelection(TextSelection p)          //untested
    {

        string x1 = p.Text;          //id

        bool x2 = p.IsActiveEndGreater;
        bool x3 = p.IsEmpty;
        vsSelectionMode x4 = p.Mode;



        int x5 = p.CurrentColumn;          //id          position
        int x6 = p.CurrentLine;
        VirtualPoint x7 = p.ActivePoint;

        int x8 = p.BottomLine;
        VirtualPoint x9 = p.BottomPoint;
        int x10 = p.TopLine;
        VirtualPoint x11 = p.TopPoint;
        int x12 = p.AnchorColumn;
        VirtualPoint x13 = p.AnchorPoint;

        TextPane x14 = p.TextPane;
        TextRanges x15 = p.TextRanges;


        

        
        
        
        




        DTE x16 = p.DTE;          //relation
        TextDocument x17 = p.Parent;






        



        /*
        p.StartOfDocument();
        p.StartOfLine();
        p.EndOfDocument();
        p.EndOfLine();










        p.SelectAll();
        p.SelectLine();
        p.Cancel();
        p.Collapse();
        p.OutlineSection();
        p.SmartFormat();
        p.SwapAnchor();
        p.Tabify();
        p.Untabify();


        p.Copy();
        p.Cut();
        p.Delete();
        p.DeleteLeft();
        p.DeleteWhitespace();
        p.DestructiveInsert();
        p.FindPattern();
        p.FindText();
        p.Insert();
        p.InsertFromFile();
        p.Paste();
        p.ReplacePattern();
        p.ReplaceText();


        p.Backspace();
        p.ChangeCase();
        p.CharLeft();
        p.CharRight();
        p.GotoLine();
        p.Indent();
        p.Unindent();
        p.LineDown();
        p.LineUp();
        p.MoveTo();
        p.MoveToAbsoluteOffset();
        p.MoveToDisplayColumn();
        p.MoveToLineAndOffset();
        p.MoveToPoint();
        p.NewLine();
        p.PadToColumn();
        p.PageDown();
        p.PageUp();
        p.WordLeft();
        p.WordRight();


        p.SetBookmark();
        p.NextBookmark();
        p.PreviousBookmark();
        p.ClearBookmark();



        
        


        





















        
        


        p.Equals();          //i   object
        p.GetHashCode();
        p.GetType();
        p.ToString();
        */

    }
};
