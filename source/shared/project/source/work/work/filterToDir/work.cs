using System;
using System.ComponentModel.Design;
//using Microsoft.VisualStudio.Shell;
//using Microsoft.VisualStudio.Shell.Interop;
using Microsoft.VisualStudio.VCProjectEngine;
//using Microsoft.Internal.VisualStudio.PlatformUI;
using EnvDTE;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Reflection;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using u.other;
using u.forms;
using u;
using extension.filterToDir;

namespace extension;

internal sealed partial class main2
{


    private void button2Click(object sender, EventArgs e)          //callback
    {
        //ThreadHelper.ThrowIfNotOnUIThread();          2012







        List<filterToDir.data> p = new();          //init     project, data

        {
            VCProject f2(Project x) => (VCProject)x.Properties.Item("project").Object;          //project

            Project x = project.pActive;
            if (!x.xIsCpp) { ErrorMessageBox("A C++ project must be selected"); return; }          //check   1   project
            List<VCProject> p2 = [f2(x)];

            if (p2[0].xIsShared)
            {
                object[] p3 = project.dte.Solution.Projects.Cast<object>().ToArray();
                //var p4 = u.api.com.getType(p3[0]);
                p2.AddRange(p3.Cast<Project>().Where(x => x.xIsCpp).Select(f2).Where(x => !x.xIsShared && x.xReferenceShared.Contains(p2[0].ProjectFile)));
            }


            void f5(VCProject x)          //info
            {
                bool x1 = x.xIsShared;
                string[] x2 = x.xReferenceShared;
            }
            p2.ForEach(f5);



            filterToDir.data f(VCProject x)          //data
            {
                filterToDir.data p = new();
                p.p = new shared.project(x);
                return p;
            }
            p = p2.Select(f).ToList();
        }


        List<work2> w = p.Select(x => new work2(x)).ToList(); ;          //init   work
        w.xFor(x => x.fGet());          //init     data.files, filters


        {
            void f3(filterToDir.data p)          //init     data
            {
                p.d.o.dir = new path(p.p.dir);
                if (!p.d.o.dir.xFull()) { ErrorMessageBox("project root dir is not valid"); return; }
            }
            p.xFor(f3);
        }





































        {

            formQuestion2.Result f3(data p)          //gui          //check   2
            {
                using formQuestion2 fq = new();
                {
                    fq.labelInfoProject2.Text = p.p.name;
                    fq.labelInfoCalculate3.Text = p.d.c.filter.x;
                    fq.labelInfoOut3.Text = p.d.o.dir.x;
                    p.s.formScaleLoad(fq);
                }
                {
                    //fq.Width = Math.Max(fq.Width, 200 + TextRenderer.MeasureText(p.d.o.dir.x, fq.labelInfoOut3.Font).Width + 79);
                }
                fq.StartPosition = FormStartPosition.CenterScreen;
                fq.ShowDialog((IWin32Window)project.dte.MainWindow.LinkedWindowFrame);
                
                if (fq.r != formQuestion2.Result.none) p.s.formScaleSave(fq);
                return fq.r;
            }


            void f5(data p)          //check   2   advanced
            {
                using formAdvanced2 fa = new();
                p.s.advanced2Load(fa);

                fa.StartPosition = FormStartPosition.CenterScreen;
                fa.ShowDialog((IWin32Window)project.dte.MainWindow.LinkedWindowFrame);

                if (fa.r == formAdvanced2.Result.ok) p.s.advanced2Save(fa);          //results
            }



            var p1 = p[0];
            while (true)
            {
                var r = f3(p1);
                if (r == formQuestion2.Result.none) return;
                if (r == formQuestion2.Result.yes) break;


                if (r == formQuestion2.Result.advanced)
                    f5(p1);
                else
                    return;
            }
        }





        p.xFor(p => p.f.check(p.e));          //check   3







































        //string s2 = u.api.reflection.getMember(p[0].p.p.GetType(), typeof(VCProject));


        if (!p.Any(p => p.e.full))          //work          //dir
        {
            u.project.documentsRefresh();
            string dn = project.dte.ActiveDocument?.Name;

            int i2 = w[0].p.s.i.wShare ? w.Count : 1;
            for (int i = 0; i < i2; i++)
            {
                work2 w2 = w[i];
                if (i == 0) w2.f2get();
                if (w2.p.s.i.w)
                {
                    new include().init(w2.p, i == 0 ? null : w[0].p);
                    //GC.Collect();
                    //GC.WaitForPendingFinalizers();
                    //GC.Collect();
                }
            }

            w[0].work();

            u.project.documentActivate(dn);
        }












        if (p.Any(p => p.e.full))          //error
        {
            using formError fe = new();

            string[] s = p.Where(x => x.e.full).Select(x => x.e.ToString()).ToArray();
            fe.textBox.Text = string.Join("\r\r\r\r\r\r", s);
            p[0].s.formScaleLoad(fe);
            
            fe.StartPosition = FormStartPosition.CenterScreen;
            fe.ShowDialog((IWin32Window)project.dte.MainWindow.LinkedWindowFrame);
            p[0].s.formScaleSave(fe);
            return;
        }

        void f4(filterToDir.data p)
        {
            //p.p.p.Save();
            //p.p.p.SaveUserFile();
        }
        p.xFor(f4);
        {
            //Solution s = project.dte.Solution;
            //if (s.IsDirty) s.SaveAs(s.FullName);
        }
    }
}