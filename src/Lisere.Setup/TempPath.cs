using System;
using System.IO;

namespace Lisere.Setup
{
    /// <summary>
    /// Best-effort removal of a temporary file or directory: cleanup must never
    /// mask the failure that triggered it, so IO errors are swallowed on purpose.
    /// </summary>
    internal static class TempPath
    {
        public static void Delete(string path)
        {
            try
            {
                if (Directory.Exists(path))
                {
                    Directory.Delete(path, recursive: true);
                }
                else if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
            catch (Exception exception)
                when (exception is IOException or UnauthorizedAccessException)
            {
            }
        }
    }
}
