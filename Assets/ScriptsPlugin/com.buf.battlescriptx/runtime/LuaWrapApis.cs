
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.buf.battlescriptx
{
    public class LuaWrapApis
    {
        public static BinaryReader GetScriptReader(string filePath)
        {            
            if (!File.Exists(filePath)) return null; 
            var f = File.OpenRead(filePath);
            byte[] allBytes = new byte[f.Length];
            f.Read(allBytes, 0, (int)f.Length);
            f.Close();
            f.Dispose();
            Stream stream = new MemoryStream(allBytes);
            BinaryReader fs = new BinaryReader(stream, System.Text.Encoding.UTF8);
            return fs;
        }

        public static StateScriptData GetLuaCodeBytes(string scriptName)
        {
            throw new NotImplementedException();
        }

        public static void SetLuaDebuging(bool v)
        {
            
        }

        public static void CheckBreakPointBlock(StateScript script, string bpKey)
        {
            throw new NotImplementedException();
        }

        public static bool TryGetScriptRTRefreshers(uint scriptHashId, out HashSet<StateScript> scripts)
        {
            throw new NotImplementedException();
        }

        public static void SetScriptData(string name, StateScriptData ssd)
        {
            throw new NotImplementedException();
        }

        public static bool TryGetWithNodeScript(string key, out HashSet<StateScript> scripts)
        {
            throw new NotImplementedException();
        }
    }
}