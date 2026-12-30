using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;

//using System.Security.RightsManagement;

using EnvDTE;

using EnvDTE80;

using extension.shared;

using Microsoft.VisualStudio.Shell.Interop;
using Microsoft.VisualStudio.VCCodeModel;
using Microsoft.VisualStudio.VCProjectEngine;

using u;
using u.other;

using static extension.filterToDir.work2;

namespace extension.filterToDir;










public class include
{
    public project p;
    public project p2;

    List<include2> x2;




    public class project
    {
        public data p;
        public path pRoot;
        public Dictionary<path, file> f;
        public Dictionary<file, file2> f2 = [];

        public path[] includeDirectories;
        public settings s = settings.x;

        public project(data x)
        {
            if (x == null) return;
            p = x;
            pRoot = new path(p.p.dir).sRoot;
            includeDirectories = settings.includeDirectories(p.p).Select(x => new path(x)).ToArray();
            f = p.f.f.a.file.ToDictionary(x => x.Value.n, x => x.Value);
            f2 = p.f.f2?.ToDictionary(x => x.f, x => x);
        }
    }





    public class include3
    {
        public VCCodeInclude x;
        public string x1;
        public string x2;
        public string x3;
        public string x4 = "    ";

        public @file f;
        public file2 f2;

        public settings.include.addressing a;
        public settings.include.addressing a2;
        public project p2;
        public bool shared;

        public path p;

        public include3(VCCodeInclude x)
        {
            this.x = x;
            //test.dVcCodeInclude(x);
            x1 = x.FullName;
            x2 = x.DisplayName;

            //var t = u.api.com.getType(x);
            //string s = u.api.reflection.getMember(x.GetType(), typeof(VCCodeInclude));
            //string s2 = u.api.reflection.getMember(typeof(VCCodeInclude), null, u.api.reflection.f2);
            //string s3 = u.api.com.getModule(x);
        }
    }











    public class include2
    {
        public VCFileCodeModel x;
        public List<include3> x2 = [];

        public @file f;
        public file2 f2;





        public static include2 init(file x, include i)
        {
            VCFileCodeModel x2 = (VCFileCodeModel)((ProjectItem)x.x.Object).FileCodeModel;
            if (x2 == null)
                return null;

            if (!x2.ParseStatus.HasFlag(EnvDTE80.vsCMParseStatus.vsCMParseStatusComplete))
            {

            }
            if (x2.ParseStatus.HasFlag(EnvDTE80.vsCMParseStatus.vsCMParseStatusError))
            {

            }



            include2 i2 = new() { x = x2, f = x };
            foreach (VCCodeInclude i3 in x2.Includes)
            {
                if (i3.IsZombie || i3.IsInjected) continue;
                i2.x2.Add(new(i3));
            }

            i.p.f2?.TryGetValue(i2.f, out i2.f2);

            return i2;
        }










        public void init(include i)
        {

            bool f3(include3 i3)
            {
                if (i3.x1.xe2() || i3.x2.xe2()) return false;
                if (i3.x2.StartsWith("<") || i3.x2.EndsWith(">")) return false;
                {
                    string s1 = i3.x.StartPoint.CreateEditPoint().GetText(i3.x.EndPoint);          //i3     string
                    int x1 = s1.IndexOf("#include");
                    int x2 = s1.IndexOf('\"');
                    int x21 = s1.LastIndexOf('\"');
                    if (x2 == -1 || x21 == -1 || x2 >= x21) return false;

                    i3.x3 = s1.Substring(x2 + 1, x21 - x2 - 1);
                    if (x1 != -1)
                    {
                        string s2 = s1.Substring(x1 += 8, x2 - x1);
                        if (s2.xe2()) i3.x4 = s2;
                    }
                    if (i3.x3 != i3.x1)
                    {

                    }
                }
                path x3 = new(i3.x3);




                bool f4(project p)
                {
                    if (p.p == null) return false;
                    file x4 = null;
                    file f4(path x)
                    {
                        p.f.TryGetValue(x.sCrunch, out file x2);          //i3     file, a
                        return x2;
                    }

                    if (!x3.x2.bRelative)
                    {
                        x4 = f4(x3.sRoot2 ? x3 : p.pRoot + x3);
                        i3.a = settings.include.addressing.absolute;
                    }
                    else
                    {
                        x4 = f4(f.n.mUp + x3);
                        i3.a = settings.include.addressing.relative;

                        if (x4 == null)
                        {
                            var l2 = p.includeDirectories.Select(x => (x + x3).sCrunch).Where(x => File.Exists(x.x)).Select(f4).ToArray();
                            if (!l2.xEmpty())
                                x4 = l2[0];
                            //x4 = f4(new path(p.p.p.dir) + x3);
                            i3.a = settings.include.addressing.relative2;
                        }
                    }

                    if (x4 == null) return false;

                    i3.f = x4;
                    p.f2.TryGetValue(i3.f, out i3.f2);
                    i3.shared = (p == i.p2);
                    i3.a2 = i3.shared && i.p.s.i.aSharedRelative2 ? settings.include.addressing.relative2 : (i.p.s.i.a == settings.include.addressing.same) ? i3.a : i.p.s.i.a;          //i3     f2, shared, a2, p2
                    i3.p2 = p;

                    return true;
                }
                if (!f4(i.p2 ?? i.p)) return false;





                {
                    if (f2 == null && i3.f2 == null) return false;

                    path p2 = i3.f2?.p2 ?? i3.f.n;
                    path p1 = i.p2 == null ? f2?.d2 ?? f.n.mUp : f.n.mUp;          //i3     p

                    path f5(path p)
                    {
                        var l = i3.p2.includeDirectories.Select(x => (count: x.count - ((x * p)?.count ?? 0), p3: x % p)).Where(x => x.p3 != null).GroupBy(x => x.count).OrderBy(x => x.Key).ToArray();
                        if (l.Length == 0) return null;
                        var l2 = l[0];
                        return l2.xMinBy(x => x.p3.count).p3;
                    }

                    path f6(settings.include.addressing x) =>
                        x switch
                        {
                            settings.include.addressing.absolute => p2,
                            settings.include.addressing.relative => p1 % p2,
                            settings.include.addressing.relative2 => f5(p2),
                            _ => null,
                        };

                    {
                        settings.include.addressing[] x = [i3.a2, settings.include.addressing.relative2, settings.include.addressing.relative, settings.include.addressing.absolute];
                        for (int i = 0; (i < x.Length) && i3.p is null; i++)
                            i3.p = f6(x[i]);
                    }

                    if (i3.p == null || i3.p.oEqual(i3.x3)) return false;
                }


                return true;
            }
            x2 = x2.Where(f3).ToList();
        }
    }
























    public void init(data p1, data p2)
    {
        p = new(p1);
        if (p2 != null) this.p2 = new(p2);


        x2 = [];          //include2, 3
        {
            var x3 = p.f;
            foreach (var x4 in x3)
                x2.Add(include2.init(x4.Value, this));
            x2 = x2.Where(x => x != null).ToList();
            x2.xFor(x => x.init(this));
        }

        {
            include4 x3 = new();
            x3.init(x2, p);
        }
    }





















    public class include4
    {
        public class include5
        {
            public enum type
            {
                comment = 1,
                include = 2,
            }
            public type t;
            public int i;
            public int i2;

            public string s;
        }

        public List<include5> x = [];








        public void init(List<include2> x2, project p)
        {



            foreach (var x3 in x2)
            {
                foreach (var x4 in x3.x2)
                {
                    EditPoint p1 = x4.x.StartPointOf[vsCMPart.vsCMPartWhole].CreateEditPoint();
                    EditPoint p2 = x4.x.EndPointOf[vsCMPart.vsCMPartWhole].CreateEditPoint();
                    EditPoint p3 = x4.x.EndPointOf[vsCMPart.vsCMPartBody].CreateEditPoint();

                    string s1 = p1.GetText(p2);
                    string s2 = p2.GetText(p3);




                    try
                    {

                        string f()
                        {
                            string f2() => s1 + (p.s.i.cIncludeAddressing ? $"     [{x4.a2}, {x4.a}{(x4.shared ? ", shared" : "")}]" : "");

                            include5 f3(int i2)
                            {
                                i2 = s2.IndexOf("#include", i2 + 1);
                                if (i2 < 0) return null;

                                int i = i2;
                                int i3 = i2 - 1;
                                for (; i3 >= 0; i3--)
                                {
                                    char s3 = s2[i3];
                                    if (s3 == '/') i = i3;
                                    if (!(char.IsWhiteSpace(s3) || s3 == '/')) break;
                                }

                                return new() { i = i, i2 = i2, t = include5.type.include };
                            }




                            {
                                List<include5> x5 = [];

                                for (int i2 = -1; ;)
                                {
                                    include5 x6 = f3(i2);
                                    if (x6 == null) break;
                                    x5.Add(x6);
                                    i2 = x6.i2;
                                }
                                x5.xFor((ref x, i) => x.s = s2.Substring(x.i, (i + 1 < x5.Count ? x5[i + 1].i : s2.Length) - x.i).Trim());

                                x5.Insert(0, new() { t = include5.type.include, s = "// " + f2() });


                                string s3 = new string(' ', 15);
                                string s = string.Join(s3, x5.Select(x => x.s).Take(p.s.i.cIncludeCount).ToArray());
                                if (!s.xe2()) s = new string(' ', 20) + s;


                                string s4 = s2.Substring(0, x5.Count > 1 ? x5[1].i : s2.Length).TrimEnd();
                                if (s4.xe2()) s4 = "";

                                return s4 + s;
                            }
                        }
                        string s4 = p.s.i.cInclude ? f() : s2;






                        string s3 = $"#include{x4.x4 ?? "    "}\"{x4.p}\"";
                        p1.ReplaceText(p3, s3 + s4, (int)(vsEPReplaceTextOptions.vsEPReplaceTextAutoformat | vsEPReplaceTextOptions.vsEPReplaceTextKeepMarkers));
                    }
                    finally
                    {
                        /*void f<t>(ref t x)
                        {
                            if (x != null && Marshal.IsComObject(x))
                                Marshal.FinalReleaseComObject(x);
                        }
                        f(ref p1);
                        f(ref p2);
                        f(ref p3);*/
                    }
                }
            }


            foreach (var x3 in x2)
            {
                if (x3.x2.Count == 0) continue;
                try
                {
                    var x4 = ((ProjectItem)x3.f.x.Object);
                    if (x4.Document != null) continue;
                    if (x4.IsOpen) continue;
                    //Window x5 = x4.Open(EnvDTE.Constants.vsViewKindPrimary);
                    //x5.Document.Close(vsSaveChanges.vsSaveChangesYes);
                    u.project.documentSave(x3.f, (x3.f2 != null) && (x3.f2.p1 != x3.f2.p2));
                }
                catch (Exception e)
                {

                }
            }
        }












        public void f(List<include2> x2)
        {
            List<include3> i3 = [];          //work
            foreach (var x3 in x2)
                foreach (var x4 in x3.x2)
                    i3.Add(x4);


            foreach (var x3 in i3)
            {
                //x3.x.Name = "\"" + x3.x1 + "\"";          //x3.p.x;
                //test.dVcCodeInclude(x3.x);


                CodeElement2 x4 = (CodeElement2)x3.x;
                try
                {
                    x4.Name = x3.p.x;
                }
                catch (Exception e)
                {

                }


                try
                {
                    x4.RenameSymbol(x3.p.x);
                }
                catch (Exception e)
                {

                }


                {
                    string s = x3.x.Comment;
                    x3.x.Comment = s.Substring(0, Math.Min(50, s.Length));
                    x3.x.StartPoint.CreateEditPoint().Insert("#include    \"" + x3.p + "\"          //");

                    var x5 = (VCFileCodeModel)x3.x.Parent;
                    x5.AddInclude("\"" + x3.p.x + "\"", 0);
                    x5.Remove(x3.x);
                }
            }
        }
    }
}