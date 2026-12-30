using EnvDTE;
using Microsoft.VisualStudio.VCProjectEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using extension.shared;
using u.other;
using u;



namespace extension.dirToFilter;







public class work2
{
    public data p;




    public struct files
    {
        public filters f;          //filters
        public Dictionary<string, file> f2;
        public filter fRoot;



        public void fGet(data p)
        {
            f = new filters();
            f.init(p.p, p.e);
        }

        public void f2get(data.data2 d)
        {
            Dictionary<string, file> x2 = f.a.file;
            path d2 = new(d.i.dir);
            f2 = (d.i.mode == data.data2.@in.inMode.project) ? x2 :
                       (d.i.mode == data.data2.@in.inMode.dirSubDir) ?
                           x2.Where(x => (x.Value.n - d2) != null).ToDictionary(x => x.Key, x => x.Value) :          //projectData
                           x2.Where(x => (x.Value.n - d2)?.count == 1).ToDictionary(x => x.Key, x => x.Value);
        }









        public void fDeleteEmpty(Dictionary<string, file> filesIn, bool fEmptyDelete)          //work
        {

            foreach (var v in filesIn)          //remove from filters
            {
                file f = v.Value;
                filter f2 = f.p;
                f2.o.file.Remove(f.n.x);
                f.x.Move(this.f.p);
            }


            bool b;          //filters clean
            do
            {
                b = false;
                f.a.filter = f.a.filter.Where(x =>
                {
                    filter x2 = x.Value;
                    if (x2.o.file.Count != 0) return true;
                    if (x2.o.filter.Count != 0) return true;
                    if (!fEmptyDelete) if (x2.o.fEmpty) return true;
                    x2.o.xp.o.filter.Remove(x2.xn2);
                    x2.x.Remove();
                    b = true;
                    return false;
                }
                ).ToDictionary(x => x.Key, x => x.Value);
            } while (b);

        }




        public filter fAdd(filter f, string x)
        {
            if (x == null) return f;
            path x2 = new(x, path.separator.sDefault);


            filter x3 = f;
            foreach (string s in x2.x2.x2.Select(x => x.x))
            {
                if (!x3.o.filter.TryGetValue(s, out filter x4))
                {
                    x4 = new filter((VCFilter)((x3.x == null) ? this.f.p.AddFilter(s) : x3.x.AddFilter(s)), x3, this.f.a);
                    x3.o.filter.Add(x4.xn2, x4);
                    this.f.a.filter.Add(x4.xn.x, x4);
                }
                x3 = x4;
            }
            return x3;
        }




        public void fAdd(Dictionary<string, file> x, path dRoot)
        {
            foreach (var v in x)
            {
                file x2 = v.Value;
                path xn = (x2.n - dRoot)?.mUp;
                if (xn == null) continue;

                filter x3 = fAdd(fRoot, xn.x);

                x2.x.Move(x3.x ?? (object)f.p);
                x3.o.file.Add(x2.n.x, x2);
            }
        }
    }
    public files f;



    









    public void init(data p)          //init
    {
        this.p = p;
        f = new files();
        f.fGet(p);
    }
    



    public void work()          //work
    {
        f.f2get(p.d);

        f.fDeleteEmpty(f.f2, p.d.c.fEmptyDelete);          //delete already empty filters
        f.fRoot = f.fAdd(f.f.f, p.d.o.filter);          //rootFilter   add
        f.fAdd(f.f2, new path(p.d.c.dir));          //filters   add
    }















































    public static void filtersDeleteAll(VCProject p2)
    {
        {
            p2.xFiles.xFor(x => x.Move(p2));
        }

        {
            List<VCFilter> x = ((IVCCollection)p2.Filters).Cast<VCFilter>().ToList();
            
            foreach (VCFilter x2 in x)
                if (x2.Parent is VCProject)
                    p2.RemoveFilter(x2);
        }
    }
}