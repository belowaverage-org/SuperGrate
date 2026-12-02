using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace BelowAverage
{
    static class Trust
    {
        public static string BAFoundationTrustLocation = $"C:\\Windows\\Temp\\below average";
        public static string BAFoundationTrustFullName = $"{BAFoundationTrustLocation}\\BAFoundationTrust.exe";
        public static void Startup(byte[] TrustExecutable, string[] arguments, bool LaunchElevated = false)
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
                try
                {
                    Process.Start(new ProcessStartInfo() {
                        FileName = BAFoundationTrustFullName,
                        Arguments = $"\"{Process.GetCurrentProcess().MainModule.FileName}\" /Trusted {string.Join(" ", arguments)}",
                        Verb = $"{(LaunchElevated ? "RunAs" : "")}"
                    });
                }
                catch { }
                Environment.Exit(0);
            }
        }
    }
}