using EnvDTE;
using Microsoft.VisualStudio.Shell.Interop;
using Microsoft.VisualStudio.VCProjectEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using u;
using u.other;

namespace extension.shared;






public class filter
{
    public VCFilter x;

    public path xn;
    public string xn2;
    public string guid;



    public class other
    {
        public filter xp;
        public Dictionary<string, file> file = new(StringComparer.OrdinalIgnoreCase);
        public Dictionary<string, filter> filter = new(StringComparer.OrdinalIgnoreCase);
        public bool fEmpty = false;
    }
    public other o = new();


    public filter() { }
    public filter(VCFilter x, filter xp, filters.all a) => init(x, xp, a);



    public void init(VCFilter x, filter xp, filters.all a)
    {
        this.x = x;
        o.xp = xp;
        xn = new path(x.CanonicalName);
        xn2 = x.Name;
        guid = x.UniqueIdentifier;




        foreach (VCFile x2 in x.xFiles)
        {
            if (x2.ItemType == null) continue;          //proveriti
            file x3 = new(x2, this);
            o.file.Add(x3.n.x, x3);
            a.file.Add(x3.n.x, x3);
        }


        foreach (VCFilter x2 in (IVCCollection)x.Filters)
        {
            filter x3 = new(x2, this, a);
            o.filter.Add(x3.xn2, x3);
            a.filter.Add(x3.xn.x, x3);
        }

        o.fEmpty = (o.file.Count == 0 && o.filter.Count == 0);
    }






    public void initRoot(VCProject p, filters.all a)
    {
        foreach (VCFile x2 in p.xFiles)
        {
            if (!(x2.Parent is VCProject)) continue;
            if (x2.ItemType == null) continue;          //proveriti

            file x3 = new(x2, this);
            o.file.Add(x3.n.x, x3);
            a.file.Add(x3.n.x, x3);
        }


        foreach (VCFilter x2 in (IVCCollection)p.Filters)
        {
            if (!(x2.Parent is VCProject)) continue;

            filter x3 = new(x2, this, a);
            o.filter.Add(x3.xn2, x3);
            a.filter.Add(x3.xn.x, x3);
        }
    }
}













































public class filters
{
    public VCProject p;
    public filter f;


    public class all
    {
        public Dictionary<string, file> file = new(StringComparer.OrdinalIgnoreCase);
        public Dictionary<string, filter> filter = new(StringComparer.OrdinalIgnoreCase);
    }
    public all a = new();



    private void init2(VCProject p, error e)
    {
        this.p = p;

        f = new filter();
        f.initRoot(p, a);



        {
            List<string> x = new();          //check

            foreach (VCFile x2 in p.xFiles)
                if (x2.ItemType != null)
                {
                    //string s0 = x2.FullPath;
                    //string s2 = ((VCProject)x2.project).Name;
                    if (!a.file.ContainsKey(x2.FullPath)) x.Add(x2.FullPath);
                    /*if (x2.Parent is VCProject x3)
                    {                        
                        string s = x3.Name;                        
                    }*/


                    //test.vcFile(x2);
                }

            foreach (VCFilter x2 in (IVCCollection)p.Filters)
            {
                //string s0 = x2.CanonicalName;
                //string s2 = ((VCProject)x2.project).Name;
                if (!a.filter.ContainsKey(x2.CanonicalName)) x.Add(x2.CanonicalName);
                /*if (x2.Parent is VCProject x3)
                {
                    string s = x3.Name;
                }*/


                //test.vcFilter(x2);
            }

            if (x.Count != 0) e.add(new error.data() { t = error.Type.projectItemMissing, s = x.ToArray() });
        }
    }


























    public void init(shared.project p, error e)
    {
        /*VCReferences xr = (VCReferences)p.p.VCReferences;
        //HashSet<VCProject> xp = new();
        HashSet<string> xr3 = new();




        if (!p.flagVcxItems)
        {
            List<VCReference> xr2 = new();          //reference   search          VCSharedProjectReference   2013          GetReferencesOfType   2010
            foreach (VCReference x in xr)
            {
                bool f(VCReference x)
                {
#if !s2015
                    if (x.VCReferenceType == 32) return true;
#endif
                    return x.Kind == "VCSharedProjectReference" || x.FullPath.EndsWith(".vcxItems", StringComparison.OrdinalIgnoreCase);
                }
                if (!f(x)) continue;


                xr2.Add(x);

                //xp.Add((VCProject)x.project);
                //VCProject p7 = (VCProject)x.project;
                    
                xr3.Add(x.FullPath);
            }

            //xr2.xFor(xr.RemoveReference);          //reference   remove
        }*/






        Exception e2 = null;
        try
        {
            init2(p.p, e);          //projectItems
        }
        catch (Exception e3)
        {
            e2 = e3;
        }
        finally
        {

            /*if (!p.flagVcxItems)
                foreach (var x in xr3)
                {
#if !s2013
                    //xr.AddSharedProjectReference(x, out bool b);          //reference   add          AddSharedProjectReference (2013)
#else
                    //xr.AddProjectReference(x);
#endif
                }*/

        }
        if (e2 != null) throw e2;















        /*
        vcReferences
        vcReference
        vcSharedProjectReference

        getReferencesOfType
        vcReferenceType

        addProjectReference
        addSharedProjectReference
        vcSharedProjectReference.referencedProject
        removeReference
        */



        /*{
            
            VCReferences xr = (VCReferences)p.p.VCReferences;
            HashSet<string> xp = new();


            if (!p.flagVcxItems)
            {
                foreach (VCSharedProjectReference x in xr.GetReferencesOfType(32))          //reference   search
                    xp.Add(((EnvDTE.Project)x.ReferencedProject).FullName);

                foreach (VCSharedProjectReference x in xr.GetReferencesOfType(32))          //reference   remove
                    xr.RemoveReference(x);
            }




            init2(p.p, e);          //projectItems



            if (!p.flagVcxItems) xp.xFor(x => xr.AddSharedProjectReference(x, out bool x3));          //reference   add            
        }*/
    }
}