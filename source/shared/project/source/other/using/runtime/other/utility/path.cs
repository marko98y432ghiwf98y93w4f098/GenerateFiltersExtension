//using MessagePack.Formatters;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Linq;
using u.other;


namespace u.other
{



    public class path
    {
        public string x;
        public class data
        {
            public enum t          //   \global?? - win32,     \device\xxx - device,     \Global??\globalRoot
            {
                path,

                nFile,          //'\\?\'
                nDevice,          //'\\.\'

                drive,
                share,
            }

            public class data2
            {
                public t t;
                public string x;
            }
            public List<data2> x2 = new();


            public bool bRelative;

            public List<data2> c() => x2.Select(x => new data2() { t = x.t, x = x.x }).ToList();
        }
        public data x2;



        public class separator
        {
            public char[] s = ss;
            public char s2 = ss2;

            public static char[] ss = { System.IO.Path.DirectorySeparatorChar, System.IO.Path.AltDirectorySeparatorChar };
            public static char ss2 = System.IO.Path.DirectorySeparatorChar;
            public static separator sDefault = new() { s = [ '\\', '/' ], s2 = '\\' };
        }
        public separator s = new();










































        public path(string x = null, separator s = null)
        {
            this.s = s ?? new();
            init(x);
        }

        private path(IEnumerable<data.data2> x3, path x1, bool? b = null)
        {
            s = x1.s ?? new();
            {
                x2 = new();
                x2.bRelative = b ?? x1.x2.bRelative;
                if (x3 != null)
                    x2.x2.AddRange(x3);
            }
            xJoin();
        }




        private path init(string x)
        {
            x2 = new();
            if (x != null)
            {
                bool b = true;

                void fAdd(data.t t, int i, bool b2 = false)
                {
                    x2.x2.Add(new() { t = t, x = x.Substring(0, i) });
                    x = x.Substring(i);
                    b &= b2;
                }

                void fNamespace()
                {
                    if (x.Length < 4) return;
                    if (x.StartsWith("\\\\?\\"))
                    {
                        fAdd(data.t.nFile, 4);
                        return;
                    }
                    if (x.StartsWith("\\\\.\\"))
                    {
                        fAdd(data.t.nDevice, 4);
                        return;
                    }
                }
                fNamespace();

                bool fShare()          //share
                {
                    bool b = false;
                    if (x.Length > 5) return b;

                    if (!x.StartsWith("\\\\")) return b;
                    int x3 = x.IndexOf('\\', 2);
                    if (x3 <= 2) return b;
                    int x4 = x.IndexOf('\\', x3);
                    if (x4 <= x3) return b;

                    fAdd(data.t.share, x4);
                    return true;
                }

                void fDrive()          //drive
                {
                    if (x.Length < 2) return;
                    if (x[1] != ':' || !char.IsLetter(x[0])) return;

                    fAdd(data.t.drive, 2, true);                    
                }

                if (!fShare())
                    fDrive();

                {
                    x2.bRelative = b && !(x.Length > 0 && s.s.Contains(x[0]));          //path

                    x2.x2.AddRange(x.Split(s.s, StringSplitOptions.RemoveEmptyEntries).Select(x3 => x3.Trim()).Where(x3 => !x3.xe2()).Select(x => new data.data2() { t = data.t.path, x = x }));
                }
            }


            xJoin();

            return this;
        }




        private string xJoin()
        {
            StringBuilder x3 = new();

            int i = 0;

            for (; i < x2.x2.Count; i++)          //chunks
            {
                var x4 = x2.x2[i];
                if (x4.t == data.t.path) break;
                x3.Append(x4.x);
            }

            if (!x2.bRelative) x3.Append(s.s2);          //relative

            {
                var x4 = x2.x2.GetRange(i, x2.x2.Count - i);          //path
                if (x4.Any(x => x.t != data.t.path)) throw new();
                x3.Append(string.Join(s.s2.ToString(), x4.Select(x => x.x)));
            }

            return x = x3.ToString();
        }

































        public string sLast { get => x2.x2.Count == 0 ? null : x2.x2[x2.x2.Count - 1].x; }
        public int count => x2.x2.Count;














































        public static path operator +(path x1, path x2) => path.oPlus(x1, x2);
        public static path operator +(path x1, string x2) => path.oPlus(x1, x2);
        public static path operator -(path x1, path x2) => path.oMinus(x1, x2);
        public static path operator *(path x1, path x2) => path.oCommon(x1, x2);
        public static path operator %(path x1, path x2) => path.oRelative(x1, x2);

        /*public static bool operator ==(path x1, path x2) => path.oEqual(x1, x2);
        public static bool operator !=(path x1, path x2) => !path.oEqual(x1, x2);

        public static bool operator ==(path x1, string x2) => path.oEqual(x1, new path(x2));
        public static bool operator !=(path x1, string x2) => !path.oEqual(x1, new path(x2));*/







        static private separator oInit(path x1, path x2, separator s = null)
        {
            if (x1.xNull()) return null;
            if (x2.xNull()) return null;
            s ??= new();
            return s;
        }

        static private int oCommon2(path x1, path x2)
        {
            int i = 0;
            {
                int i1 = Math.Min(x1.x2.x2.Count, x2.x2.x2.Count);
                for (; i < i1; i++)
                    if (x1.x2.x2[i].t != x2.x2.x2[i].t || string.Compare(x1.x2.x2[i].x, x2.x2.x2[i].x, StringComparison.OrdinalIgnoreCase) != 0) break;
            }
            return i;
        }









        private static path oPlus(path x1, path x2, separator s = null)
        {
            if ((s = oInit(x1, x2, s)) == null) return null;
            if (!x2.xPath2()) throw new();

            return new path(x1.x2.c().Concat(x2.x2.c()), x1);
        }


        private static path oPlus(path x1, string x2, separator s = null)
        {
            if (x1.xNull()) return null;
            if (x2.xe2()) return new path(x1.x2.c(), x1);          //clone
            s ??= new();

            return new path(x1.x2.c().Append(new() { t = data.t.path, x = x2 }), x1);
        }


        private static path oMinus(path x1, path x2, separator s = null)
        {
            if ((s = oInit(x1, x2, s)) == null) return null;

            if (x1.x2.x2.Count < x2.x2.x2.Count) return null;

            if (oCommon2(x1, x2) < x2.x2.x2.Count) return null;

            return new path(x1.x2.c().Skip(x2.x2.x2.Count), x1);
        }








        private static path oCommon(path x1, path x2, separator s = null)          //common
        {
            if ((s = oInit(x1, x2, s)) == null) return null;

            return new path(x1.x2.c().Take(oCommon2(x1, x2)).ToArray(), x1);
        }


        public static path oCommon(string[] p, separator s = null)
        {
            if (p.xEmpty()) return null;          //check
            s ??= new();



            path x = null;
            foreach (string p2 in p)
            {
                if (x == null)
                {
                    x = (new path(p2, s)).mUp;
                    continue;
                }
                x = oCommon(x, new path(p2, s).mUp, s);
                if (x == null) break;
                if (x.x2.x2.Count == 0) break;
            }

            return x;
        }







        public static path oRelative(path x1, path x2, separator s = null)
        {
            path p = x1 * x2;
            if (p.xNull() || p.count == 0) return null;

            int i1 = x1.count - p.count;
            List<string> l = new();
            for (int i = 0; i < i1; i++)
                l.Add("..");

            return new(l.Select(x => new data.data2() { t = data.t.path, x = x }).Concat(x2.x2.c().Skip(p.count)), x1, true);
        }























        public static bool oEqual(path x1, path x2)
        {
            bool b1 = !x1.xNull();
            bool b2 = !x2.xNull();
            if (!(b1 || b2)) return true;
            if (b1 ^ b2) return false;
            return x1.x.xc2(x2.x);
        }

        public bool oEqual(string x2) => oEqual(this, new path(x2));
        
        
        


        public path mUp
        {
            get
            {
                int i = x2.x2.Count - 1;
                if (i < 0) return null;
                return new path(x2.c().Take(i), this);
            }
        }


        public path sRoot => new(x2.c().Where(x => x.t != data.t.path), this);
        public bool sRoot2 => x2.x2.Any(x => x.t != data.t.path);

        public path sCrunch
        {
            get
            {
                List<data.data2> x3 = new();
                List<data.data2> x4 = new();
                int i = 0;

                for (; i < x2.x2.Count; i++)
                {
                    var i2 = x2.x2[i];
                    if (i2.t == data.t.path) break;
                    x3.Add(i2);
                }

                for (; i < x2.x2.Count; i++)
                {
                    var i2 = x2.x2[i];
                    if (i2.t != data.t.path) throw new();
                    if (i2.x == ".") continue;
                    if (i2.x == "..")
                    {
                        if (x4.Count != 0)
                            x4.RemoveAt(x4.Count - 1);
                        continue;
                    }
                    x4.Add(i2);
                }

                return new(x3.Concat(x4), this);
            }
        }

































        public override int GetHashCode() => x?.ToLower().GetHashCode() ?? 0;          //interface

        public override bool Equals(object x) => x != null && x is path x2 && path.oEqual(this, x2);

        public override string ToString() => x;
    }
}

















































namespace u
{
    public static class xPath
    {
        public static bool xNull(this path x) => x == null || x.x2 == null || x.x == null;          //extension

        public static bool xFull(this path x) => x != null && x.x2.x2.Count != 0;

        public static bool xPath2(this path x)
        {
            foreach (var x2 in x.x2.x2)
                if (x2.t != path.data.t.path)
                    return false;
            return true;
        }
    }
}