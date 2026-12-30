using System.Collections.Generic;
using System.IO;
using System.Linq;

using extension.shared;

//using Microsoft.VisualStudio.Package;

using u.other;

using static u.forms.control.form.form2.message.nc;

namespace extension.filterToDir;






public partial class work2
{
    public data p;
    public path root;


    public work2(data p) => this.p = p;


    public void fGet()
    {
        p.f.f = new filters();
        p.f.f.init(p.p, p.e);
    }


    public void f2get()
    {
        root = p.d.o.dir;
        if (!Directory.Exists(root.x)) throw new();

        List<file2> x1 = new();
        file2.filesGet(root, p.f.f.f, x1);
        p.f.f2 = x1.ToArray();
    }




    /*public void include(work2 w2)
    {
        filterToDir.include i = new();          //include
        i.init(this.p, w2?.p);
    }*/












    public void work()
    {
        error e = p.e;
        file2[] x = p.f.f2;
        



        HashSet<dir2> x2 = new();          //dir   get(source),   create(destination)
        foreach (file2 x3 in x)
        {
            x2.Add(new dir2() { d = x3.f.n.mUp });
            x3.createMoveD();
        }





        do          //file   move
        {
            int x3 = x.Length;
            x = x.Where(x4 => !x4.move(p, e)).ToArray();
            if (x3 == x.Length) break;
        } while (true);

        foreach (file2 x3 in x)
            e.add(new error.data() { t = error.Type.move, s = [x3.p1.x, x3.p2.x] });          //error




        foreach (dir2 x3 in x2)          //dir   delete
            x3.info();
        x2 = x2.Where(x3 => x3.r.file == 0).ToHashSet();

        do
        {
            int x3 = x2.Count;
            foreach (dir2 x4 in x2.Where(x4 => x4.r.dir == 0))
            {
                dir2.delete(x4.d, e);
                dir2.deleteUp(root, x4.d.mUp, e);
            }

            x2 = x2.Where(x4 => x4.r.dir != 0).ToHashSet();

            x2 = x2.Where(x4 => x4.info()).ToHashSet();

            if (x3 == x2.Count) break;
        } while (true);




        foreach (dir2 x3 in x2) { dir2.deleteDown(root, x3.d, e); dir2.deleteUp(root, x3.d.mUp, e); }          //dir   deleteDown
    }
}