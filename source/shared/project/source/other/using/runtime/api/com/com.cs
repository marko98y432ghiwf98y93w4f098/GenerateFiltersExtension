using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;

//using EnvDTE;

//using Microsoft.VisualStudio.Shell.Interop;




namespace u.api;





using r3 = (nint i, Guid g);
using r4 = (Type t, Assembly a);

public class com
{
    [ComImport]
    [Guid("00020400-0000-0000-C000-000000000046")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface iDispatch
    {
        int typeCount();

        [return: MarshalAs(UnmanagedType.Interface)]
        ITypeInfo type(int i, int l);

        void functionNameId([In] ref Guid g, [In, MarshalAs(UnmanagedType.LPArray)] string[] name, int name2, int l, [Out, MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 3)] int[] i);
    }



















    public class type : IDisposable
    {
        public (object x, nint x2) x = new();




        public class dispatch
        {
            public (string name, string doc, int h, string h2) d = new();          //dispatch
            public Exception e;
        }
        public dispatch d = new();











        public class r1          //reflection
        {
            public nint i;
            public Guid g;
            public Type t;
            public Assembly a;

            public override int GetHashCode() => i.GetHashCode();
            public override bool Equals(object x) => x != null && x is r1 x2 && x2.i == i && x2.g == g && x2.t == t && x2.a == a;
        }


        public class r2
        {
            public r1[] x;
            public SortedDictionary<r3, SortedSet<r4>> x2;
            public (int a, int t) s;
        };
        public r2 r = new();



        public class r3c : IComparer<r3> { public int Compare(r3 x, r3 x2) => x.i == x2.i ? x.g.CompareTo(x2.g) : ((long)x.i).CompareTo((long)x2.i); }
        public class r4c : IComparer<r4> { public int Compare(r4 x, r4 x2) => x.a == x2.a ? x.t.Name.CompareTo(x2.t.Name) : x.a.FullName.CompareTo(x2.a.FullName); }











        public void Dispose()
        {
            void f(nint x)
            {
                if (x != IntPtr.Zero)
                    Marshal.Release(x);
            }

            f(x.x2);

            r.x?.xFor(x => f(x.i));
        }
    }































    public static type getType(object x)
    {
        if (!Marshal.IsComObject(x)) return null;

        type t = new();
        t.x.x = x;
        t.x.x2 = Marshal.GetIUnknownForObject(x);








        {
            List<type.r1> r = new();
            HashSet<(Guid, Type)> r2 = new();


            var a0 = AppDomain.CurrentDomain.GetAssemblies();
            t.r.s.a = a0.Length;

            foreach (var a in a0)
                try
                {
                    var t0 = a.GetTypes().Where(x => x.IsInterface && (x.GUID != Guid.Empty)).ToArray();
                    t.r.s.t += t0.Length;

                    foreach (var t2 in t0)
                        try
                        {
                            var t3 = t2.GUID;
                            if (r2.Contains((t3, t2))) continue;

                            if (Marshal.QueryInterface(t.x.x2, ref t3, out nint i) != 0 || i == 0) continue;
                            r.Add(new type.r1() { i = i, g = t3, t = t2, a = a });
                            r2.Add((t3, t2));
                        }
                        catch (Exception) { }
                }
                catch (Exception) { }

            t.r.x = r.ToArray().OrderBy(x => (long)x.i).ThenBy(x => x.g).ToArray();
            t.r.x2 = t.r.x.GroupBy(x => (x.i, x.g)).ToDictionary(x => x.Key, x => x.Select(x => (x.t, x.a)).xToSortedSet(new type.r4c())).xToSortedDictionary(new type.r3c());
        }









        try
        {
            var x3 = (iDispatch)x;

            var t2 = x3.type(0, 1033);

            t2.GetDocumentation(-1, out string name, out string doc, out int h, out string h2);

            t.d.d = (name, doc, h, h2);
        }
        catch (Exception e)
        {
            t.d.e = e;
        }






        return t;
    }






























    private static class api
    {
        [Flags]
        public enum flag : uint
        {
            fromAddress = 4,
            refUnchanged = 2,
        }

        [DllImport("kernel32", SetLastError = true)] public extern static bool GetModuleHandleEx(flag f, nint address, out nint module);
        [DllImport("kernel32", CharSet = CharSet.Auto, SetLastError = true)] public extern static uint GetModuleFileName(nint module, StringBuilder s, uint s2);
        [DllImport("kernel32", SetLastError = true)] public extern static bool FreeLibrary(nint module);

    }

    public static string getModule(object x)
    {
        if (x == null || !Marshal.IsComObject(x)) return null;

        nint x2 = Marshal.GetIUnknownForObject(x);
        try
        {
            if (x2 == 0) throw new();
            nint x3 = Marshal.ReadIntPtr(x2);
            nint x4 = Marshal.ReadIntPtr(x3);
            if (x4 == 0) throw new();

            if (!api.GetModuleHandleEx( api.flag.fromAddress | api.flag.refUnchanged, x4, out nint module))
                throw new();


            StringBuilder s = new(260);
            uint s2 = api.GetModuleFileName(module, s, (uint)s.Capacity);
            if (s2 == 0) throw new();

            return s.ToString(0, (int)s2);
        }
        catch(Exception e)
        {
            return null;
        }
        finally
        {
            Marshal.Release(x2);
        }
    }



}


































