using System;
using System.IO;
using System.Diagnostics;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

public static class NativeDir {
    // Only these user-supplied November 2024 CEF builds are supported.
    private class Profile {
        public string Arch, Hash, ExeHash;
        public long Length, Flag, Delta;
        public long[] Sites;
        public string[] Signatures;
        public Profile(string arch, string hash, string exeHash, long size, long flag, long delta, long[] sites, string[] signatures) {
            Arch=arch;Hash=hash;ExeHash=exeHash;Length=size;Flag=flag;Delta=delta;Sites=sites;Signatures=signatures;
        }
    }
    private static Profile[] Profiles = new Profile[] {
        new Profile("x86","7ea6661fc7b2cbfea75f8205d630481141c8285496b94638e5d7245d389c412b",
            "3f9b713d68060d84afdd2def3731ab14b5a5b377c02e3dde2b6a7d2091ad5a70",
            169084264,0x09c1471d,0xc00,
            new long[]{0x1e71d04,0x1e748f7,0x1e74e20,0x386a0f0},
            new string[]{"803d1d47c119007554","803d1d47c119000f8495fdffff","803d1d47c119000f849e000000","803d1d47c119000f849e000000"}),
        new Profile("x64","1ddce5815a7a8f3a90d2906486ca5fde2827e9ec89bbc695d08abd3d2f92ace3",
            "19828baf3daa7aee04b2e98a21af722b94f7aa4ffa423307b2257c2e132df994",
            196538216,0x0b4df9a5,0xa00,
            new long[]{0x2458861,0x245b9e6,0x245bfb9,0x42a748a},
            new string[]{"803d3d67080900755b","803db8350809000f847ffdffff","803de52f080900744d","803d147b2307000f84a8000000"})
    };
    private static Dictionary<string,string> Cache = new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
    [DllImport("kernel32.dll", SetLastError=true)]
    private static extern IntPtr OpenProcess(uint access, bool inherit, int pid);
    [DllImport("kernel32.dll", SetLastError=true)]
    private static extern bool CloseHandle(IntPtr h);
    [DllImport("kernel32.dll", SetLastError=true)]
    private static extern bool ReadProcessMemory(IntPtr h, IntPtr addr, [Out] byte[] buf, UIntPtr size, out UIntPtr count);
    [DllImport("kernel32.dll", SetLastError=true)]
    private static extern bool WriteProcessMemory(IntPtr h, IntPtr addr, byte[] buf, UIntPtr size, out UIntPtr count);
    private static string HashFile(string path) {
        FileInfo f=new FileInfo(path);
        string key=path+"|"+f.Length+"|"+f.LastWriteTimeUtc.Ticks;
        string value;
        if(Cache.TryGetValue(key,out value)) return value;
        using(FileStream stream=File.OpenRead(path)) {
            SHA256 hash=SHA256.Create();
            if(hash==null) throw new CryptographicException("SHA256 provider unavailable");
            try { value=BitConverter.ToString(hash.ComputeHash(stream)).Replace("-","").ToLowerInvariant(); }
            finally { hash.Clear(); }
        }
        Cache[key]=value;
        return value;
    }
    private static IntPtr Address(long v) {
        return IntPtr.Size==4 ? new IntPtr(unchecked((int)v)) : new IntPtr(v);
    }
    private static byte[] Read(IntPtr h,long addr,int len) {
        byte[] result=new byte[len]; UIntPtr count;
        if(!ReadProcessMemory(h,Address(addr),result,new UIntPtr((uint)len),out count) || count.ToUInt64()!=(ulong)len)
            throw new Win32Exception(Marshal.GetLastWin32Error(),"ReadProcessMemory failed");
        return result;
    }
    private static byte[] Hex(string s) {
        byte[] b=new byte[s.Length/2];
        for(int i=0;i<b.Length;i++) b[i]=Convert.ToByte(s.Substring(i*2,2),16);
        return b;
    }
    public static string ProcessRenderer(int pid,bool apply) {
        Process p=null; IntPtr h=IntPtr.Zero;
        try {
            p=Process.GetProcessById(pid);
            if(!String.Equals(p.ProcessName,"steamwebhelper",StringComparison.OrdinalIgnoreCase))
                return "SKIP: not steamwebhelper";
            string exe=p.MainModule.FileName;
            ProcessModule module=null;
            foreach(ProcessModule m in p.Modules) {
                if(String.Equals(m.ModuleName,"libcef.dll",StringComparison.OrdinalIgnoreCase)) {module=m;break;}
            }
            if(module==null) return "WAIT: libcef not loaded";
            string dll=module.FileName;
            if(!String.Equals(Path.GetDirectoryName(exe),Path.GetDirectoryName(dll),StringComparison.OrdinalIgnoreCase))
                return "SKIP: unexpected CEF module directory";
            long size=new FileInfo(dll).Length;
            Profile profile=null;
            foreach(Profile candidate in Profiles) if(size==candidate.Length) {profile=candidate;break;}
            if(profile==null || HashFile(dll)!=profile.Hash || HashFile(exe)!=profile.ExeHash)
                return "SKIP: unsupported or disk-modified build";
            long baseAddr=IntPtr.Size==4 ? (long)unchecked((uint)module.BaseAddress.ToInt32()) : module.BaseAddress.ToInt64();
            if(profile.Flag>=module.ModuleMemorySize) return "SKIP: flag outside image";
            h=OpenProcess(apply ? 0x438u : 0x410u,false,pid);
            if(h==IntPtr.Zero) throw new Win32Exception(Marshal.GetLastWin32Error(),"OpenProcess failed");
            for(int i=0;i<profile.Sites.Length;i++) {
                byte[] expected=Hex(profile.Signatures[i]);
                if(profile.Arch=="x86") {
                    // Absolute operand is relocated by ASLR; validate the actual destination.
                    byte[] relocated=BitConverter.GetBytes(unchecked((uint)(baseAddr+profile.Flag)));
                    Array.Copy(relocated,0,expected,2,4);
                }
                byte[] current=Read(h,baseAddr+profile.Sites[i]+profile.Delta,expected.Length);
                for(int k=0;k<expected.Length;k++) if(current[k]!=expected[k])
                    return "SKIP: memory signature mismatch at site "+(i+1);
            }
            long flagAddr=baseAddr+profile.Flag;
            byte before=Read(h,flagAddr,1)[0];
            if(before==1) return "OK: "+profile.Arch+" CSSPseudoDir=1";
            if(before!=0) return "SKIP: unexpected flag value "+before;
            if(!apply) return "READY: "+profile.Arch+" CSSPseudoDir=0 (read only)";
            UIntPtr count;
            if(!WriteProcessMemory(h,Address(flagAddr),new byte[]{1},new UIntPtr(1),out count) || count.ToUInt64()!=1)
                throw new Win32Exception(Marshal.GetLastWin32Error(),"WriteProcessMemory failed");
            if(Read(h,flagAddr,1)[0]!=1) return "ERROR: flag readback mismatch";
            return "APPLIED: "+profile.Arch+" CSSPseudoDir 0 -> 1";
        } catch(Exception e) {
            return "ERROR: "+e.Message;
        } finally {
            if(h!=IntPtr.Zero) CloseHandle(h);
            if(p!=null) p.Close();
        }
    }
}
