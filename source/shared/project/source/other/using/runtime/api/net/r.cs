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




namespace u.api;









public static class reflection
{

    static Dictionary<Type, string> xName2 = new()
    {
        { typeof(sbyte), "sbyte" },
        { typeof(byte), "byte" },
        { typeof(short), "short" },
        { typeof(ushort), "ushort" },
        { typeof(int), "int" },
        { typeof(uint), "uint" },
        { typeof(long), "long" },
        { typeof(ulong), "ulong" },
        { typeof(float), "float" },
        { typeof(double), "double" },
        { typeof(decimal), "decimal" },
        { typeof(bool), "bool" },
        { typeof(char), "char" },
        { typeof(string), "string" },
        { typeof(object), "object" },
        { typeof(void), "void" },
        { typeof(nint), "nint" },
        { typeof(nuint), "nuint" },
    };

    private static string xName(this Type x)
    {
        Type t2 = x.HasElementType ? x.GetElementType() : null;
        if (x.IsArray) return $"{t2.xName()}[{new string(',', x.GetArrayRank() - 1)}]";
        if (x.IsPointer) return $"{t2.xName()}*";
        if (x.IsByRef) return $"{t2.xName()}&";

        return xName2.TryGetValue(x, out var s) ? s : x.FullName;
    }




    private class property : IEquatable<property>
    {
        public PropertyInfo x;


        public override int GetHashCode() => x.Name.GetHashCode();
        public override bool Equals(object x) => x is not null && x is property x2 && Equals(x2);
        public bool Equals(property x2) => x is not null && x2.x.Name == this.x.Name && x2.x.PropertyType == this.x.PropertyType;

        public static bool operator ==(property x1, property x2) => (x1 is null && x2 is null) || object.ReferenceEquals(x1, x2) || (x1 is not null && x1.Equals(x2));
        public static bool operator !=(property x1, property x2) => !(x1 == x2);

        public override string ToString() => $"{x.PropertyType.xName()}     {x.Name};\r\n";        
    }






    private class method : IEquatable<method>
    {
        public MethodInfo x;

        public parameter[] x2;


        public bool compareParameters(method x2)
        {
            if (this.x2.Length != x2.x2.Length) return false;
            for (int i = 0; i < this.x2.Length; i++)
                if (this.x2[i] != x2.x2[i]) return false;
            return true;
        }

        public method init(MethodInfo x)
        {
            this.x = x;
            x2 = x.GetParameters().Select(x => new parameter() { x = x }).ToArray();
            return this;
        }



        public override int GetHashCode() => x.Name.GetHashCode();
        public override bool Equals(object x) => x is not null && x is method x2 && Equals(x2);
        public bool Equals(method x2) => x is not null && x2.x.Name == this.x.Name && x2.x.ReturnType == this.x.ReturnType && compareParameters(x2);

        public static bool operator ==(method x1, method x2) => (x1 is null && x2 is null) || object.ReferenceEquals(x1, x2) || (x1 is not null && x1.Equals(x2));
        public static bool operator !=(method x1, method x2) => !(x1 == x2);


        public override string ToString()
        {
            string s = string.Join(",   ", x2.Select(x => x.ToString()));

            return $"{x.ReturnType.xName()}     {x.Name}  ({s});\r\n";
        }
    }





    private class parameter : IEquatable<parameter>
    {
        public ParameterInfo x;


        public override int GetHashCode() => x.ParameterType.xName().GetHashCode();
        public override bool Equals(object x) => x is not null && x is parameter x2 && Equals(x2);
        public bool Equals(parameter x2) => x is not null /*&& x2.x.Name == this.x.Name*/ && x2.x.ParameterType == this.x.ParameterType;

        public static bool operator ==(parameter x1, parameter x2) => (x1 is null && x2 is null) || object.ReferenceEquals(x1, x2) || (x1 is not null && x1.Equals(x2));
        public static bool operator !=(parameter x1, parameter x2) => !(x1 == x2);

        public override string ToString() => $"{x.ParameterType.xName()}  {x.Name}";
    }






    private class field : IEquatable<field>
    {
        public FieldInfo x;


        public override int GetHashCode() => x.Name.GetHashCode();
        public override bool Equals(object x) => x is not null && x is field x2 && Equals(x2);
        public bool Equals(field x2) => x is not null && x2.x.Name == this.x.Name && x2.x.FieldType == this.x.FieldType;

        public static bool operator ==(field x1, field x2) => (x1 is null && x2 is null) || object.ReferenceEquals(x1, x2) || (x1 is not null && x1.Equals(x2));
        public static bool operator !=(field x1, field x2) => !(x1 == x2);

        public override string ToString() => $"{x.FieldType.xName()}     {x.Name};\r\n";
    }












    private class data
    {
        public Type t;

        public property[] p;
        public method[] m;
        public field[] f;

        public void init(Type t, BindingFlags f)
        {
            this.t = t;
            
            p = t.GetProperties(f).Select(x => new property() { x = x }).ToArray();
            m = t.GetMethods(f).Where(x => !x.IsSpecialName).Select(x => new method().init(x)).ToArray();
            this.f = t.GetFields(f).Where(x => !x.IsSpecialName).Select(x => new field() { x = x }).ToArray();
        }

        public override string ToString()
        {
            StringBuilder s = new();
            if (t != null)
            {
                s.AppendLine($"[{t.Assembly.FullName}]");
                s.AppendLine($"[{t.FullName}]");
            }
            else
                s.Append("[shared]");

            if (p.Length > 0)
            {
                s.AppendLine();
                foreach (var p2 in p)
                    s.Append(p2.ToString());
            }

            if (m.Length > 0)
            {
                s.AppendLine();
                foreach (var m2 in m)
                    s.Append(m2.ToString());
            }

            if (f.Length > 0)
            {
                s.AppendLine();
                foreach (var f2 in f)
                    s.Append(f2.ToString());
            }
            return s.ToString();
        }
    }










    public const BindingFlags f1 = /*BindingFlags.DeclaredOnly |*/ BindingFlags.FlattenHierarchy | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public /*| BindingFlags.NonPublic*/;
    public const BindingFlags f2 = /*BindingFlags.DeclaredOnly |*/ BindingFlags.FlattenHierarchy | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;


    public static string getMember(Type x1, Type x2 = null, BindingFlags f = f1)
    {
        data[] d = new data[x2 != null ? 3 : 1];
        d.xNew();


        d[0].init(x1, f);


        if (x2 != null)
        {
            d[1].init(x2, f);

            var p0 = d[0].p.ToHashSet().Except(d[1].p).ToArray();
            var p1 = d[1].p.ToHashSet().Except(d[0].p).ToArray();
            var p2 = d[0].p.ToHashSet().Intersect(d[1].p).ToArray();
            d[0].p = p0;
            d[1].p = p1;
            d[2].p = p2;

            var m0 = d[0].m.ToHashSet().Except(d[1].m).ToArray();
            var m1 = d[1].m.ToHashSet().Except(d[0].m).ToArray();
            var m2 = d[0].m.ToHashSet().Intersect(d[1].m).ToArray();
            d[0].m = m0;
            d[1].m = m1;
            d[2].m = m2;

            var f0 = d[0].f.ToHashSet().Except(d[1].f).ToArray();
            var f1 = d[1].f.ToHashSet().Except(d[0].f).ToArray();
            var f2 = d[0].f.ToHashSet().Intersect(d[1].f).ToArray();
            d[0].f = f0;
            d[1].f = f1;
            d[2].f = f2;
        }



        return string.Join("\r\n\r\n\r\n\r\n\r\n\r\n", d.Select(x => x.ToString()));
    }























}





































