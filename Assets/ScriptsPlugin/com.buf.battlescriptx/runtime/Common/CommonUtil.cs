using System;
using System.IO;

namespace com.buf.battlePus.common
{
    public class CommonUtil
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="directory"></param>
        public static void MakeDir(string directory)
        {
            try
            {
                var parent = Directory.GetParent(directory).FullName;
                if (!Directory.Exists(parent))
                {
                    MakeDir(parent);
                }
                //string s = Path.GetDirectoryName(directory);
                if (Directory.Exists(directory))
                {
                    return;
                }
                Directory.CreateDirectory(directory);
            }
            catch (System.Exception)
            {

            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="SourcePath"></param>
        /// <param name="DestinationPath"></param>
        /// <param name="overwriteexisting"></param>
        /// <returns></returns>
        public static bool CopyDirectory(string SourcePath, string DestinationPath, bool overwriteexisting)
        {
            bool ret = false;
            try
            {
                SourcePath = SourcePath.EndsWith(@"\") ? SourcePath : SourcePath + @"\";
                DestinationPath = DestinationPath.EndsWith(@"\") ? DestinationPath : DestinationPath + @"\";

                if (Directory.Exists(SourcePath))
                {
                    if (Directory.Exists(DestinationPath) == false)
                        Directory.CreateDirectory(DestinationPath);

                    foreach (string fls in Directory.GetFiles(SourcePath))
                    {
                        FileInfo flinfo = new FileInfo(fls);
                        flinfo.CopyTo(DestinationPath + flinfo.Name, overwriteexisting);
                    }
                    foreach (string drs in Directory.GetDirectories(SourcePath))
                    {
                        DirectoryInfo drinfo = new DirectoryInfo(drs);
                        if (CopyDirectory(drs, DestinationPath + drinfo.Name, overwriteexisting) == false)
                            ret = false;
                    }
                }
                ret = true;
            }
            catch (Exception ex)
            {
                //ILog.Warn(ex.Message);
                ret = false;
            }
            return ret;
        }
    }
}
