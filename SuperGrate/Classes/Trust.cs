using System.IO;
using System.Diagnostics;
using System.Linq;
using System;

namespace BelowAverage
{
    static class Trust
    {
        public static string BAFoundationTrustLocation = $"C:\\Windows\\Temp\\below average";
        public static string BAFoundationTrustFullName = $"{BAFoundationTrustLocation}\\BAFoundationTrust.exe";
        public static void Startup(byte[] TrustExecutable, string[] arguments)
        {
            if (!arguments.Contains("/Trusted"))
            {
                try
                {
                    Directory.CreateDirectory(BAFoundationTrustLocation);
                    FileStream fs = File.Open(BAFoundationTrustFullName, FileMode.Create, FileAccess.Write, FileShare.ReadWrite);
                    fs.Write(TrustExecutable, 0, TrustExecutable.Length);
                    fs.Close();
                }
                catch { }
                Process.Start(new ProcessStartInfo()
                {
                    FileName = BAFoundationTrustFullName,
                    Arguments = $"\"{Process.GetCurrentProcess().MainModule.FileName}\" /Trusted {string.Join(" ", arguments)}"
                });
                Environment.Exit(0);
            }
        }
    }
}