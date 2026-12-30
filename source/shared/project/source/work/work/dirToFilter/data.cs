using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using EnvDTE;
using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.VCProjectEngine;
using extension.shared;
using u.other;
using u;


namespace extension.dirToFilter;



public class data
{
    public shared.project p;






    public class data2
    {
        public class @in
        {
            public enum inMode
            {
                project,
                dir,
                dirSubDir
            }
            public inMode mode;
            public string dir;
        }
        public @in i = new();


        public class calculate
        {
            public string dir;
            public bool fEmptyDelete = true;
            public string dirOptionHighest;
        }
        public calculate c = new();


        public class @out
        {
            public static bool filterCheck(string s)
            {
                if (s.xe2()) return true;
                return !s.Any(x => !(char.IsLetterOrDigit(x) || x == ' ' || x == '\\' || x == '/'));
            }


            public string filter
            {
                set
                {
                    string s = value;
                    if (s.xe2()) { field = ""; return; }

                    if (!filterCheck(s)) throw new();          //check
                    {
                        string[] s2 = s.Split(['\\', '/'], StringSplitOptions.RemoveEmptyEntries).Where(x => !x.xe2()).ToArray();
                        field = string.Join("\\", s2);
                    }
                }
                get => field;
            }
        }
        public @out o = new();
    }
    public data2 d = new();







    public settings s = settings.x;

























    public error e = new();
}