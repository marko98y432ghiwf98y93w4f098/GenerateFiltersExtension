using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Management.Instrumentation;
using System.Windows.Forms;

using EnvDTE;

using Microsoft.VisualStudio.PlatformUI;
using Microsoft.VisualStudio.Settings;



//using Microsoft.VisualStudio.PlatformUI;
using Microsoft.VisualStudio.Shell.Interop;
using Microsoft.VisualStudio.Shell.Settings;
using Microsoft.VisualStudio.VCProjectEngine;

using u;
using u.other;

using static extension.filterToDir.work2.file2;

namespace extension.shared;











public class settings
{
    private static settings instance;
    public static settings x => instance ??= new();


    private settings()
    {
        instance = this;
        s2 = new();
        s2.load(main2.instance(null).x2);
    }

    public static bool empty => instance == null;























    public class move
    {
        public bool saveAuto = false;
    }
    public move m = new();





    public class include
    {
        public bool w = false;
        public bool wShare = true;


        public enum addressing
        {
            relative = 1, absolute, relative2, same
        }
        public addressing a = addressing.same;

        public bool aSharedRelative2 = true;


        public bool cInclude = false;
        public int cIncludeCount = 3;
        public bool cIncludeAddressing = false;
    }
    public include i = new();




    public class form
    {
        public Dictionary<Type, double> x = new()
        {
            [typeof(formQuestion)] = 1,
            [typeof(formQuestion2)] = 1,
            [typeof(formAdvanced)] = 0.9609803444828163,
            [typeof(formAdvanced2)] = 0.9609803444828163,
            [typeof(formError)] = 1,
        };
    }
    public form f = new();
















    public static VCConfiguration vcConfiguration(project p)
    {
        VCConfiguration f()
        {
#if s2013
            string s = null;
            try
            {
                Configuration x3 = p.p2.ConfigurationManager.ActiveConfiguration;          //vs2010
                s = $"{x3.ConfigurationName}|{x3.PlatformName}";
            }
            catch (Exception) { }

            if (s == null)
            {
                EnvDTE.SolutionContext f2()
                {
                    foreach (EnvDTE.SolutionContext x in u.project.dte.Solution.SolutionBuild.ActiveConfiguration.SolutionContexts)
                        if (x.ProjectName == p.p2.UniqueName) return x;
                    return null;
                    throw new("EnvDTE.SolutionContext not found");
                }

                var x4 = f2();          //vs2010
                if (x4 == null) return null;
                s = $"{x4.ConfigurationName}|{x4.PlatformName}";
            }



            

            {
                try
                {
                    var x = ((IVCCollection)p.p.Configurations).Item(s);          //vs2010
                    if (x != null)
                        return (VCConfiguration)x;
                }
                catch (Exception) { }


                VCConfiguration f3()
                {
                    List<string> s2 = new();
                    foreach (VCConfiguration x in (IVCCollection)p.p.Configurations)
                    {
                        if (x.Name == s) return x;
                        s2.Add(x.Name);
                    }
                    throw new($"vcConfiguration not found:\r\n\r\nSolution configuration is {s}, and the Project's platform probably does not match.\r\n\r\nThe Project only supports {string.Join(", ", s2)}");
                }

                return f3();
            }

#else
            return p.p.ActiveConfiguration;          //vs2013
#endif



            //var xt = u.api.com.getType(p.p.Configurations);
            //var xt1 = u.api.com.getModule(p.p.Configurations);
            //var xt2 = u.api.reflection.getMember(p.p.Configurations.GetType());
        }
        return f();
    }






    public static string[] includeDirectories(project p)
    {
        p ??= new project(u.project.pActive.xVc);

        var x = p.c;
        if (x == null) return p.p.xIsShared ? [p.dir] : null;
        IVCCollection x1 = (IVCCollection)x.Tools;
        VCCLCompilerTool x2 = (VCCLCompilerTool)x1.Item("VCCLCompilerTool");
        if (x2 == null) return p.p.xIsShared ? [p.dir] : null;


        string s = x2.AdditionalIncludeDirectories ?? "";
        string[] s2 = s.Split(';', ',').Where(x => !x.xe2()).Select(x => x.Trim()).ToArray();
        string[] s3 = s2.Select(x.Evaluate).GroupBy(x => x).Select(x => x.Key).ToArray();
        for (int i = 0; i < s3.Length; i++)
        {
            u.other.path p2 = new(s3[i]);
            if (!p2.x2.bRelative) continue;
            p2 = new u.other.path(p.dir) + p2;
            p2 = p2.sCrunch;
            s3[i] = p2.x;
        }
        string[] s4 = s3.Where(Directory.Exists).ToArray();

        if (p.p.xIsShared && (s4.Length == 0)) s4 = [p.dir];
        return s4;
    }













































    public class setting2
    {


        public class setting3
        {
            public class setting4
            {
                public string x;
                public SettingsType x2;
                public object x3;
                public enum flags
                {
                    none = 0,
                    loaded = 1,
                    saved = 2,
                }
                public flags f;
            }

            public u.other.path x;
            public Dictionary<string, setting4> v = new();
            public Dictionary<string, setting3> x2 = new();



            public setting3 init(WritableSettingsStore s, string x)
            {
                this.x = new(x);

                void f()
                {
                    foreach (var x2 in s.GetPropertyNames(this.x.x))
                    {
                        object f2(string x4, SettingsType x5) =>
                         x5 switch
                         {
                             SettingsType.Binary => s.GetMemoryStream(this.x.x, x2).ToArray(),
                             SettingsType.Int32 => s.GetInt32(this.x.x, x2),
                             SettingsType.Int64 => s.GetInt64(this.x.x, x2),
                             SettingsType.String => s.GetString(this.x.x, x2),
                             _ => null,
                         };

                        var x3 = s.GetPropertyType(this.x.x, x2);
                        v.Add(x2, new() { x = x2, x2 = x3, x3 = f2(x2, x3) });
                    }

                    x2 = s.GetSubCollectionNames(this.x.x).Select(x => new setting3().init(s, (this.x + x).x)).ToDictionary(x => x.x.x, x => x);
                }
                f();
                return this;
            }

            public void delete(WritableSettingsStore s)
            {
                foreach (var x2 in v.Where(x => x.Value.f == setting4.flags.none))
                    s.DeleteProperty(x.x, x2.Value.x);
                v = v.Where(x => x.Value.f != setting4.flags.none).ToDictionary(x => x.Key, x => x.Value);

                x2.xFor(x3 => x3.Value.delete(s));
                foreach (var x3 in x2.Where(x => x.Value.v.Count == 0 && x.Value.x2.Count == 0))
                    s.DeleteCollection(x3.Value.x.x);
                x2 = x2.Where(x => x.Value.v.Count != 0 || x.Value.x2.Count != 0).ToDictionary(x => x.Key, x => x.Value);
            }

            public void save(WritableSettingsStore s)
            {
                foreach (var x2 in v.Select(x => x.Value).Where(x => x.f == setting4.flags.saved))
                {
                    switch (x2.x2)
                    {
                        case SettingsType.Binary: s.SetMemoryStream(this.x.x, x2.x, new MemoryStream((byte[])x2.x3)); break;
                        case SettingsType.Int32: s.SetInt32(this.x.x, x2.x, (int)x2.x3); break;
                        case SettingsType.Int64: s.SetInt64(this.x.x, x2.x, (long)x2.x3); break;
                        case SettingsType.String: s.SetString(this.x.x, x2.x, (string)x2.x3); break;
                        default: break;
                    }
                }

                x2.xFor(x => x.Value.save(s));
            }
        }


        WritableSettingsStore store;
        setting3 x;








        public static string s = "extension.visualStudio.generateCppFilters";
        public void load(IServiceProvider package)
        {
            var x = new ShellSettingsManager(package);
            store = x.GetWritableSettingsStore(Microsoft.VisualStudio.Settings.SettingsScope.UserSettings);

            if (!store.CollectionExists(s))
                store.CreateCollection(s);


            this.x = new setting3().init(store, s);

            load(settings.x.m, "m");
            load(settings.x.i, "i");
            load(settings.x.f, "f");
            this.x.delete(store);
        }



        public void load(object x, string xn)
        {
            setting3 f(string x1, string x2, out setting3.setting4 s)
            {
                s = null;
                path x3 = new(x1);
                setting3 x4 = this.x;
                path p = new(setting2.s);
                foreach (var x5 in x3.x2.x2)
                {
                    p += x5.x;
                    if (!x4.x2.TryGetValue(p.x, out setting3 x6)) return null;
                    x4 = x6;
                }
                x4.v.TryGetValue(x2, out s);
                return x4;
            }

            Type x2 = x.GetType();
            foreach (var x3 in x2.GetFields(System.Reflection.BindingFlags.DeclaredOnly | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public))
            {
                var x4 = x3.FieldType;
                var x5 = x3.Name;

                if (x4 == typeof(bool))
                {
                    var x6 = f(xn, x5, out var x7);
                    if (x7 == null) continue;
                    if (x7.x2 != SettingsType.Int32) continue;
                    x3.SetValue(x, ((int)x7.x3) > 0);
                    x7.f = setting3.setting4.flags.loaded;
                    continue;
                }

                if (x4 == typeof(int))
                {
                    var x6 = f(xn, x5, out var x7);
                    if (x7 == null) continue;
                    if (x7.x2 != SettingsType.Int32) continue;
                    x3.SetValue(x, (int)x7.x3);
                    x7.f = setting3.setting4.flags.loaded;
                    continue;
                }

                if (x4.IsEnum)
                {
                    var x6 = f(xn, x5, out var x7);
                    if (x7 == null) continue;
                    if (x7.x2 != SettingsType.Int32) continue;
                    x3.SetValue(x, (int)x7.x3);
                    x7.f = setting3.setting4.flags.loaded;
                    continue;
                }

                if (x4 == typeof(Dictionary<Type, double>))
                {
                    var x6 = f(xn, x5, out _);
                    if (x6 == null) continue;
                    var x7 = (Dictionary<Type, double>)x3.GetValue(x);
                    foreach (var x8 in x7.Keys.ToList())
                    {
                        if (!x6.v.TryGetValue(x8.Name, out var x9)) continue;

                        if (x9 == null) continue;
                        if (x9.x2 != SettingsType.Int64) continue;
                        x7[x8] = BitConverter.Int64BitsToDouble((long)x9.x3);
                        x9.f = setting3.setting4.flags.loaded;
                    }
                    continue;
                }
            }
        }




        public void save()
        {
            save(settings.x.m, "m");
            save(settings.x.i, "i");
            save(settings.x.f, "f");
            this.x.save(store);
        }



        private void save(object x, string xn)
        {
            setting3 f(string x1, string x2, out setting3.setting4 s)
            {
                s = null;
                path x3 = new(x1);
                setting3 x4 = this.x;
                path p = new(setting2.s);
                foreach (var x5 in x3.x2.x2)
                {
                    p += x5.x;
                    x4.x2.TryGetValue(p.x, out setting3 x6);
                    if (x6 == null)
                    {
                        x4.x2.Add(p.x, x6 = new() { x = new(p.x) });
                        store.CreateCollection(p.x);
                    }
                    x4 = x6;
                }
                x4.v.TryGetValue(x2, out s);
                return x4;
            }

            Type x2 = x.GetType();
            foreach (var x3 in x2.GetFields(System.Reflection.BindingFlags.DeclaredOnly | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public))
            {
                var x4 = x3.FieldType;
                var x5 = x3.Name;

                if (x4 == typeof(bool))
                {
                    var x6 = f(xn, x5, out var x7);
                    if (x7 == null) x6.v.Add(x5, x7 = new setting3.setting4() { x = x5, x2 = SettingsType.Int32, x3 = 0, f = setting3.setting4.flags.saved });

                    var x8 = (bool)x3.GetValue(x) ? 1 : 0;
                    if ((int)x7.x3 == x8) continue;
                    x7.x3 = x8;
                    x7.f = setting3.setting4.flags.saved;
                    continue;
                }

                if (x4 == typeof(int))
                {
                    var x6 = f(xn, x5, out var x7);
                    if (x7 == null) x6.v.Add(x5, x7 = new setting3.setting4() { x = x5, x2 = SettingsType.Int32, x3 = 0, f = setting3.setting4.flags.saved });

                    var x8 = (int)x3.GetValue(x);
                    if ((int)x7.x3 == x8) continue;
                    x7.x3 = x8;
                    x7.f = setting3.setting4.flags.saved;
                    continue;
                }

                if (x4.IsEnum)
                {
                    var x6 = f(xn, x5, out var x7);
                    if (x7 == null) x6.v.Add(x5, x7 = new setting3.setting4() { x = x5, x2 = SettingsType.Int32, x3 = 0, f = setting3.setting4.flags.saved });

                    var x8 = (int)x3.GetValue(x);
                    if ((int)x7.x3 == x8) continue;
                    x7.x3 = x8;
                    x7.f = setting3.setting4.flags.saved;
                    continue;
                }

                if (x4 == typeof(Dictionary<Type, double>))
                {
                    var x6 = f(xn, "", out _);
                    var x7 = (Dictionary<Type, double>)x3.GetValue(x);
                    foreach (var x8 in x7.Keys.ToList())
                    {
                        if (!x6.v.TryGetValue(x8.Name, out var x9))
                            x6.v.Add(x8.Name, x9 = new setting3.setting4() { x = x8.Name, x2 = SettingsType.Int64, x3 = 0L, f = setting3.setting4.flags.saved });

                        var x10 = BitConverter.DoubleToInt64Bits(x7[x8]);
                        if ((long)x9.x3 == x10) continue;
                        x9.x3 = x10;
                        x9.f = setting3.setting4.flags.saved;
                    }
                    continue;
                }
            }
        }
    }
    public setting2 s2;















































    public void formScaleLoad(form3 f) => f.xScaleValue = this.f.x[f.GetType()];
    public void formScaleSave(form3 f) => this.f.x[f.GetType()] = f.xScaleValue;





    public void advanced2Load(formAdvanced2 f)
    {
        f.cbmSave.Checked = m.saveAuto;
        f.cbiTry.Checked = i.w;
        f.cbipSharedDependant.Checked = i.wShare;


        f.cbifaSharedRelative2.Checked = i.aSharedRelative2;

        f.cbifAddressing.SelectedIndex = i.a switch
        {
            shared.settings.include.addressing.same => 0,
            shared.settings.include.addressing.relative => 1,
            shared.settings.include.addressing.relative2 => 2,
            shared.settings.include.addressing.absolute => 3,
            _ => 0,
        };


        f.cbic.Checked = i.cInclude;
        f.niAddressingNumber.Value = i.cIncludeCount;
        f.cbicAddressing.Checked = i.cIncludeAddressing;

        formScaleLoad(f);
    }




    public void advanced2Save(formAdvanced2 f)
    {
        m.saveAuto = f.cbmSave.Checked;
        i.w = f.cbiTry.Checked;
        i.wShare = f.cbipSharedDependant.Checked;


        i.aSharedRelative2 = f.cbifaSharedRelative2.Checked;

        i.a = f.cbifAddressing.SelectedIndex switch
        {
            0 => shared.settings.include.addressing.same,
            1 => shared.settings.include.addressing.relative,
            2 => shared.settings.include.addressing.relative2,
            3 => shared.settings.include.addressing.absolute,
            _ => 0,
        };


        i.cInclude = f.cbic.Checked;
        i.cIncludeCount = (int)f.niAddressingNumber.Value;
        i.cIncludeAddressing = f.cbicAddressing.Checked;

        formScaleSave(f);
    }
}



























