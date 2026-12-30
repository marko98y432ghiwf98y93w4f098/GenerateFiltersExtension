using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using EnvDTE;
using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.VCProjectEngine;
using System.Threading;
using extension.shared;
using Project = extension.shared.project;
using u.other;
using u;

namespace extension.filterToDir;






public partial class work2
{

    public class file2
    {
        public @file f;          //info
        public path p1;
        public path p2;
        public path d1;
        public path d2;
        




        public class configuration
        {
            public string itemType;
            //public string contentType;          //contentType   cannot be empty string or start with null char
            public eFileType fileType;

            public bool deploymentContent;
            //public string customTool;
            public bool excludedFromBuild;

            public bool document = false;



            public configuration(VCFile x, data p)
            {
                itemType = x.ItemType;
                //contentType = x.ContentType;
                fileType = x.FileType;

                deploymentContent = x.DeploymentContent;
                //customTool = x.CustomTool;
                //excludedFromBuild = x.xExcludedFromBuildInternal;


                {
                    ProjectItem x2 = (ProjectItem)x.Object;
                    /*try
                    {
                        if (!x2.Saved || x2.IsDirty)
                            x2.Save("");
                    }
                    catch(Exception e2)
                    {

                    }*/

                    Document x3 = x2.Document;
                    if (x3 != null)
                    {
                        document = true;
                        if ((p.d.c.saveAuto || p.s.m.saveAuto) && !x3.Saved)
                            x3.Save("");

                        x3.Close(/*vsSaveChanges.vsSaveChangesYes*/);
                    }
                }
            }

            public void set(VCFile x)
            {
                if (x == null) return;

                x.ItemType = itemType;
                //x.ContentType = contentType;
                x.FileType = fileType;

                x.DeploymentContent = deploymentContent;
                //x.CustomTool = customTool;          notImplemented
                //x.xExcludedFromBuildInternal = excludedFromBuild;

                if (document)
                    try { ((ProjectItem)x.Object).DTE.Documents.Open(x.FullPath); }          //((ProjectItem)x.Object).Open(Document.Kind   {8E7B96A8-E33D-11D0-A6D5-00C04FB67F6A}   );
                    catch (Exception) { }
            }
        }


















        public file2 init()
        {
            d1 = p1.mUp;
            d2 = p2.mUp;
            if (!Directory.Exists(d1.x)) throw new();
            return this;
        }


        public void createMoveD()          //move
        {
            if (Directory.Exists(d2.x)) return;
            Directory.CreateDirectory(d2.x);
        }




        public bool move(data p, error e)
        {
            bool move2(path p1, path p2, error e)
            {
                while (true)
                {
                    try
                    {
                        File.Move(p1.x, p2.x);
                    }
                    catch (Exception ex)
                    {
                        if (ex.Message.Contains("because it is being used by another process"))
                        {
                            e.t++;
                            System.Threading.Thread.Sleep(1000);
                            if (e.t < 30) continue;
                        }
                        e.add(new error.data() { t = error.Type.move, s = [p1.x, p2.x], e = ex });
                        return false;
                    }
                    break;
                }
                return true;
            }


            if (File.Exists(p2.x)) return false;

            VCFilter x = f.p.x;
            bool b = x != null;
            path p3 = p2;

            configuration c = new(f.x, p);
            {
                if (b) x.RemoveFile(f.x); else p.p.p.RemoveFile(f.x);
                {
                    if (!move2(p1, p2, e)) p3 = p1;
                }
                f.x = (VCFile)(b ? x.AddFile(p3.x) : p.p.p.AddFile(p3.x));
            }
            c.set(f.x);
            return true;
        }




































        
        public static path pFilterFile(file x) => (x.p.xn ?? new path("")) + x.n.sLast;          //scan          //static

        public static List<file2> filesGet(path r, filter x, List<file2> x2)
        {
            foreach (var x3 in x.o.file.Values)
            {
                path p1 = x3.n;
                path p2 = r + pFilterFile(x3);
                if (!path.oEqual(p1, p2)) x2.Add(new file2() { f = x3, p1 = p1, p2 = p2 }.init());
            }

            foreach (var x3 in x.o.filter)
                filesGet(r, x3.Value, x2);

            return x2;
        }
    }
}