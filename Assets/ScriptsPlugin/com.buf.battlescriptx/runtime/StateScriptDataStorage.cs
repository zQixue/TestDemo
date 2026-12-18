
using System;
using System.Collections.Generic;
using System.IO;

namespace com.buf.battlescriptx
{
    /// <summary>
    /// 
    /// </summary>
    public class StateScriptDataStorage
    {

#if UNITY_EDITOR || LUA_EDITOR_RESOURCE
        public static string EDITOR_SCRIPT_BYTES_PATH = "/BytesData/bytes" ;
#endif
        public static bool m_useLuaCode = false;

        public static Func<string , byte[]> ScriptBytesLoader { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public static Dictionary<string, StateScriptData> scriptDatas = new Dictionary<string, StateScriptData>();

        public static void ClearCache()
        {
            scriptDatas.Clear();
        }

        static Dictionary<int, string> Id2Prefabs;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="scriptName"></param>
        /// <returns></returns>
        public static StateScriptData GetStateScriptData(string scriptName , List<StateScriptNodeData> nodeNeedLoadResources = null)
        {
            StateScriptData res;
            if (scriptDatas.TryGetValue(scriptName, out res))
            {
                return res;
            }
#if IS_SERVER || DEBUG
            //Debuger.Log(scriptName);
#endif

            //TextAsset scriptData = ResourceManager.LoadAsset(scriptName, ResourceType.SSE) as TextAsset;
            //if (scriptData == null)
            //{
            //    ILog.Error("State script load failed:", scriptName);
            //    return null;
            //}
            if (ScriptBytesLoader == null)
            {
                // ILog.Error("ScriptBytesLoader == null , State script load failed:", scriptName);
                return null;
            }
            byte[] allBytes = ScriptBytesLoader(scriptName); //scriptData.bytes;

            Stream stream = new MemoryStream(allBytes);
            BinaryReader fs = new BinaryReader(stream, System.Text.Encoding.UTF8);

            var data = new StateScriptData();
            data.Load(fs, scriptName);
            scriptDatas[scriptName] = data;

            //搜集所有需要加载的结点
            if (nodeNeedLoadResources != null)
            {
                foreach(var n in data.nodes)
                {
                    if (n.NeedLoadResource())
                    {
                        nodeNeedLoadResources.Add(n);
                    }
                }
            }
            return data;
        }

        public static void LoadPrefabInfos()
        {

            //TextAsset prefabData = ResourceManager.LoadAsset("prefabs", ResourceType.StateScript) as TextAsset;
            //if(prefabData == null)
            //{
            //    ILog.Error("prefabs.bytes load failed:");
            //    return;
            //}
            //byte[] allBytes = prefabData.bytes;

            //Stream stream = new MemoryStream(allBytes);
            //BinaryReader fs = new BinaryReader(stream, System.Text.Encoding.UTF8);
            //Id2Prefabs = new Dictionary<int, string>();

            //var count = fs.ReadInt32();
            //for (int i = 0; i < count; i++)
            //{
            //    var key = fs.ReadInt32();
            //    var address = fs.ReadString();
            //    if (Id2Prefabs.ContainsKey(key))
            //    {
            //        Debug.LogErrorFormat("!!! ERROR !!! prefab hash code 碰撞 {0} <-> {1}", address, Id2Prefabs[key]);
            //        continue;
            //    }
            //    Id2Prefabs[key] = address;
            //}

        }

        
        public static void PrepareLoad(List<string> scripts , List<StateScriptNodeData> nodeNeedLoadResources)
        {
            foreach(var script in scripts)
            {
                var scriptData = GetStateScriptData(script , nodeNeedLoadResources);
                List<string> subScripts = new List<string>();
                foreach (var sd in scriptData.nodes)
                {
                    subScripts.Clear();
                    sd.GetSubScripts(subScripts);
                    if (subScripts != null && subScripts.Count>0)
                    {
                        PrepareLoad(subScripts, nodeNeedLoadResources);
                    }
                }
            }
        }
    }


}
