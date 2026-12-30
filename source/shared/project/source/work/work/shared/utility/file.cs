using EnvDTE;
using Microsoft.VisualStudio.VCCodeModel;
using Microsoft.VisualStudio.VCProjectEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using u.other;

namespace extension.shared;



public class @file
{
    public VCFile x;

    public path n;

    public filter p;







    public @file(VCFile x, filter xp) => init(x, xp);

    public void init(VCFile x, filter xp)
    {
        this.x = x;
        n = new path(x.FullPath);
        this.p = xp;
    }

}