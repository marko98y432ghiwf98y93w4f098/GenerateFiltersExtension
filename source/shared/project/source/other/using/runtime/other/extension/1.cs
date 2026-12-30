using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;


namespace u;

public static partial class xCommon
{
    public static bool xe(this string s) => string.IsNullOrEmpty(s);          //string
    public static bool xe2(this string x) => string.IsNullOrWhiteSpace(x);
    public static string xe(this string s, string s2) => string.IsNullOrEmpty(s) ? "" : s + s2;



    public static bool xc(this string x, string x2) => string.Equals(x, x2, StringComparison.Ordinal);
    public static bool xc2(this string x, string x2) => string.Equals(x, x2, StringComparison.OrdinalIgnoreCase);




















    public static string xs(this byte[] x)          //byte[]
    {
        if (x == null) return null;

        StringBuilder x2 = new(x.Length);
        x2.Append(x.Select(x => (char)x).ToArray());
        return x2.ToString();
    }



    public static string xs(this IEnumerable<string> x) => string.Join(Environment.NewLine, x);




    public static string xs(this bool x) => x ? "true" : "false";          //bool
    public static string xs2(this bool x) => x ? "true" : "";

    public static bool x(this bool? x2) => x2 != null && x2 == true;          //bool?













































    public static bool xEmpty(this Array x) => x == null || x.Length == 0;          //array
    public static void xNew<t>(this t[] x) where t : class, new()
    {
        if (x.xEmpty()) return;

        //Type t2 = typeof(t);
        //var t3 = t2.GetConstructor(Type.EmptyTypes);

        int x2 = x.Length;
        //var x3 = x.AsSpan();
        for (int i = 0; i < x2; i++)
            //x.SetValue(t2.Invoke(null), i);
            x[i] = new t();
    }


    







    public static IEnumerable<t> xFor<t>(this IEnumerable<t> x, Action<t> x2) { foreach (t x3 in x) x2(x3); return x; }          //collection




    private static class xForList<t>
    {
        public static readonly FieldInfo x = typeof(List<t>).GetField("_items", BindingFlags.NonPublic | BindingFlags.Instance);
    }

    public delegate void actionRef<t1, t2>(ref t1 t1, t2 t2);
    public static t[] xFor<t>(this t[] x, actionRef<t, int> x2, int i2 = -1)
    {
        if (i2 < 0) i2 = x.Length;

        for (int i = 0; i < i2; i++)
            x2(ref x[i], i);

        return x;
    }

    public static List<t> xFor<t>(this List<t> x, actionRef<t, int> x2)
    {
        //CollectionsMarshal.AsSpan(x).xFor(x2);
        t[] x3 = (t[])xForList<t>.x.GetValue(x);
        x3.xFor(x2, x.Count);
        return x;
    }

    public delegate void actionRef<t1>(ref t1 t1);
    public static t[] xFor<t>(this t[] x, actionRef<t> x2, int i2 = -1)
    {
        if (i2 < 0) i2 = x.Length;

        for (int i = 0; i < i2; i++)
            x2(ref x[i]);

        return x;
    }

    public static List<t> xFor<t>(this List<t> x, actionRef<t> x2)
    {
        //CollectionsMarshal.AsSpan(x).xFor(x2);
        t[] x3 = (t[])xForList<t>.x.GetValue(x);
        x3.xFor(x2, x.Count);
        return x;
    }









    public static t xMinBy<t, t2>(this IEnumerable<t> x, Func<t, t2> f, IComparer<t2> c = null)
    {
        c ??= Comparer<t2>.Default;
        return x.Aggregate((x, x2) => c.Compare(f(x), f(x2)) > 0 ? x2 : x);
    }
    public static t xMaxBy<t, t2>(this IEnumerable<t> x, Func<t, t2> f, IComparer<t2> c = null)
    {
        c ??= Comparer<t2>.Default;
        return x.Aggregate((x, x2) => c.Compare(f(x), f(x2)) < 0 ? x2 : x);
    }



    public static SortedSet<t> xToSortedSet<t>(this IEnumerable<t> x, IComparer<t> x2 = null) => new SortedSet<t>(x, x2);

    public static SortedDictionary<t, t2> xToSortedDictionary<t, t2>(this IDictionary<t, t2> x, IComparer<t> x2 = null) => new SortedDictionary<t, t2>(x, x2);
























































    public static string xs(this Enum x) => x.ToString();          //enum

    public static bool xFlag(this Enum x, Enum x2) => (int)(IConvertible)x2 == 0 ? (int)(IConvertible)x == 0 : x.HasFlag(x2);


    public static Dictionary<long, string> xArray(this Enum x)
    {
        var t2 = x.GetType();
        List<long> x2 = Enum.GetValues(t2).Cast<object>().Select(Convert.ToInt64).ToList();

        
        Dictionary<long, string> x4 = new();
        if (x2.Count == 0) return x4;

        foreach (var x3 in x2)
            x4.Add(x3, Enum.GetName(t2, x3));

        return x4;
    }




    /*public static void set<T>(this ref T x, T x2, bool b) where T : struct          //p   ne menja valueType
    {
        try
        {
            Type t = x.GetType();
            TypeCode t2 = Type.GetTypeCode(Enum.GetUnderlyingType(t));
            dynamic y = Convert.ChangeType(x, t2);
            dynamic y2 = Convert.ChangeType(x2, t2);
            if (b)
                y |= y2;
            else
                y &= ~y2;
            x = (T)y;
        }
        catch(Exception e)
        {

        }
    }*/

    /*public static bool get(this Enum x, Enum x2)
    {
        try
        {
            TypeCode t = Type.GetTypeCode(Enum.GetUnderlyingType(x.GetType()));          //popraviti   da li dynamic usporava
            dynamic y = Convert.ChangeType(x, t);
            dynamic y2 = Convert.ChangeType(x2, t);
            if (y2 == 0) return y == y2;
            return (y & y2) == y2;
        }
        catch (Exception e)
        {
            return true;
        }
    }*/

























































    public static Size xMul(this Size x, double x2)          //size
    {
        x.Width = (int)(x.Width * x2);
        x.Height = (int)(x.Height * x2);
        return x;
    }

    public static bool xComS(this Size x, Size x2) => x.Width < x2.Width || x.Height < x2.Height;





    public static Size xSize(this SizeF x)          //sizeF
    {
        Size x2 = new();
        x2.Width = (int)Math.Ceiling(x.Width);
        x2.Height = (int)Math.Ceiling(x.Height);
        return x2;
    }

    public static SizeF xDiv(this SizeF x, SizeF x2)
    {
        x.Width /= x2.Width;
        x.Height /= x2.Height;
        return x;
    }
























    public static u.api.w32.info.ntStatus xt(this u.api.w32.info.ntStatus x, u.api.w32.info.ntStatus x2 = 0)          //api     native
    {
        if (x == x2) return x;
        throw new Exception($"ntStatus {x} instead of {x2}");
    }
}