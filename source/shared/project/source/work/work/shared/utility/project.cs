using Microsoft.VisualStudio.VCProjectEngine;
using System;

namespace extension.shared;







public class project
{
    public VCProject p;
    public EnvDTE.Project p2;


    public string name;          //id
    public string dir;
    public string dirFile;
    public string guid;


    public VCConfiguration c;




    public project(VCProject x)
    {
        p = x;
        p2 = (EnvDTE.Project)p.Object;

        name = p.Name;
        dir = p.ProjectDirectory;
        dirFile = p.ProjectFile;
        guid = p.ProjectGUID;

        c = settings.vcConfiguration(this);
    }

    //public bool flagDirty => p.IsDirty;
    //public bool flagVcxItems => dirFile.EndsWith(".vcxItems", StringComparison.OrdinalIgnoreCase);
}