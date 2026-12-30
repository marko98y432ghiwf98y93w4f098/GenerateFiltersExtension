using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace u.api;

public partial class w32
{
    public class info
    {
        [DllImport("ntdll.dll", CallingConvention = CallingConvention.StdCall)] public extern static int RtlGetVersion([In, Out] osVersion x);          //5.0


        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        public class osVersion
        {
            uint size = (uint)Marshal.SizeOf<osVersion>();
            public uint v1;
            public uint v2;
            public uint v3;
            public uint platform;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string nameSp = null;
        }









        public enum ntStatus : int
        {
            bufferSmall = unchecked((int)0xc0000023),
            bufferSmall2 = unchecked((int)0xc0000004),
        }

        public enum ntQueryObject2 : int
        {
            basic = 0,
            name = 1,
            type = 2,
            types = 3,
            flag = 4,
            session = 5,
            address = 6,
        }

        [DllImport("ntdll.dll", EntryPoint = "NtQueryObject")]
        public static extern ntStatus ntQueryObject(nint x, ntQueryObject2 x2, nint b, uint b2, out uint b3);


    }
}

