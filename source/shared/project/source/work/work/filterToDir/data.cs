using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading;

using EnvDTE;

using extension.shared;

using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.VCProjectEngine;

using u.other;

using static extension.filterToDir.work2;

using project = extension.shared.project;

namespace extension.filterToDir;



public partial class data
{

    public project p;          //project



    public class data2
    {
        public class calculate
        {
            public path filter = new("");
            public bool saveAuto = false;
        }
        public calculate c = new();



        public class @out
        {
            public path dir;
        }
        public @out o = new();

    }
    public data2 d = new();





    public settings s = settings.x;








    public class files
    {
        public filters f;
        public file2[] f2;





        public void check(error e)          //check
        {
            HashSet<char> checkC = Path.GetInvalidPathChars().Union(Path.GetInvalidFileNameChars()).Select(char.ToLower).ToHashSet();


            void check2(filter x, error e)
            {
                if (x.xn2 != null)
                    if (x.xn2.ToHashSet().Select(char.ToLower).ToHashSet().Overlaps(checkC))          //chars   filter
                        e.add(new error.data() { t = error.Type.dirName, s = [x.xn.x] });


                foreach (var x3 in x.o.file.Where(x2 => !File.Exists(x2.Key)))
                    e.add(new error.data() { t = error.Type.existFile, s = ["path:     " + x3.Key, "filter:   " + work2.file2.pFilterFile(x3.Value).x] });          //exist   file


                foreach (var x3 in x.o.file.GroupBy(x2 => work2.file2.pFilterFile(x2.Value).x.ToLower()).Where(x2 => x2.Count() > 1))          //same   file
                    e.add(new error.data() { t = error.Type.sameFile, s = [x3.Key] });


                foreach (var x3 in x.o.filter.GroupBy(x2 => x2.Value.xn.x.ToLower()).Where(x2 => x2.Count() > 1))          //same   filter
                    e.add(new error.data() { t = error.Type.sameFilter, s = [x3.Key] });



                foreach (var x2 in x.o.filter)
                    check2(x2.Value, e);
            }

            check2(f.f, e);
        }

    }
    public files f = new();


















    



    public error e = new();
}