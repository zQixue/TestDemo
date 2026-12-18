using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
#if __CSharpLua__
using Union = System.Object;
#endif
namespace com.buf.battlescriptx
{
    public class StateScriptData
    {


        //public static Func<int, StateScriptNodeData> NodeCreaterFunc;
        public string name;
        //public int behavicAgentId;
        public uint scriptId;
        public uint scriptHashId;
        //public int stateNodeCount;
        //public struct TargetInterface
        //{
        //    public uint NodeId;
        //    public uint InterfaceId;
        //}
        //public Dictionary<uint, TargetInterface> InPortModuleInterfaceMapping = new Dictionary<uint, TargetInterface>();
        ////public Dictionary<uint, TargetInterface> OutPortIdToNodeId = new Dictionary<uint, TargetInterface>();
        //public Dictionary<ulong, uint> OutPortModuleInterfaces = new Dictionary<ulong, uint>();
        //public Dictionary<ulong, uint> InParamModuleInterfaces = new Dictionary<ulong, uint>();
        //public Dictionary<uint, TargetInterface> OutParamModuleInterfaceMapping = new Dictionary<uint, TargetInterface>();

        // all nodes
        public List<StateScriptNodeData> nodes = new List<StateScriptNodeData>();

        public struct ModuleInfo
        {
            public int id;
            public string scriptName;
        }
        public List<ModuleInfo> modules;

        // var name 2 id map
        //public Dictionary<string, int> varName2Id = new Dictionary<string, int>();

        //public void BuildVarName2IdMap()
        //{
        //    for (int i = 0; i < vars.Count; ++i)
        //    {
        //        varName2Id.Add(vars[i].varName, vars[i].varId);
        //    }
        //}
        public Dictionary<uint, Union> ScriptVars = new Dictionary<uint, Union>();
        public static Dictionary<uint, Union> AgentVarDefaults ;

        public static Union GetBlackBoardVarDefault(uint varId)
        {
            if (AgentVarDefaults == null) return default(Union);
            Union res;
            if (AgentVarDefaults.TryGetValue(varId , out res))
            {
                return res;
            }
            return default(Union);
        }

#if UNITY_EDITOR
        static string s_binaryVersionCode;
#endif

        //独立 ssinit.bytes 加载
        public static void LoadGlobalInit(BinaryReader br)
        {
            var binaryVersionCode = br.ReadUInt32();
            var iAgentDefaultCount = br.ReadUInt32();
            AgentVarDefaults = new Dictionary<uint, Union>((int)iAgentDefaultCount);
            for (int i = 0; i < iAgentDefaultCount; i++)
            {
                var agentVarId = br.ReadUInt32();
                var uval = StateScriptNodeData.ReadUnion(br);
                AgentVarDefaults[agentVarId] = uval;
            }
        }

        public void Load(BinaryReader br, string scriptName = "")
        {
            //添加二进制版本，用于数据和代码一致性检查
            var binaryVersionCode = br.ReadUInt32();
            //behavicAgentId = br.ReadInt32();
            name = br.ReadString();
            scriptId = br.ReadUInt32();
            scriptHashId = br.ReadUInt32();
            ScriptVars.Clear();
            //InPortModuleInterfaceMapping.Clear();
            //OutPortModuleInterfaces.Clear();
            //InParamModuleInterfaces.Clear();
            //OutParamModuleInterfaceMapping.Clear();
            nodes.Clear();
            
            //agent default value
            //TODO 721,需要独立出来，减少冗余
            if (AgentVarDefaults == null) AgentVarDefaults = new Dictionary<uint, Union>();
            var iAgentDefaultCount = br.ReadUInt32();
            for (int i = 0; i < iAgentDefaultCount; i++)
            {
                var agentVarId = br.ReadUInt32();
                var uval = StateScriptNodeData.ReadUnion(br);
                AgentVarDefaults[agentVarId] = uval;
            }
            
            var iVarCount = br.ReadUInt32();
            for (int i = 0; i < iVarCount; i++)
            {
                var scriptVarId = br.ReadUInt32();
                var uval = StateScriptNodeData.ReadUnion(br);
                ScriptVars[scriptVarId] = uval;
            }
            
            var nodeCount = br.ReadUInt32();

            nodes = new List<StateScriptNodeData>();
            
            for (int i = 0; i < nodeCount; i++)
            {
                uint nodeId = br.ReadUInt32();
#if UNITY_EDITOR
                if (StateScriptGlobal.Debuger != null)
                {
                    StateScriptGlobal.Debuger.Log(String.Format("---------- load node: {0}.{1}", name, nodeId));
                }
#endif
                
                uint nodeType = br.ReadUInt32();
                
                StateScriptNodeData tmp = StateScriptGlobal.ObjectCreater.CreateNodeData(nodeType);// (StateScriptNodeData)ObjectCreater.CreateObject(nodeId);
                
                //tmp.index = nodeId;
                tmp.ID = nodeId;
                tmp.nodeTypeId = nodeType;
                tmp.Load(br);
                nodes.Add(tmp);

#if UNITY_EDITOR || OU_TRANSITION
                //battlePus 实时修改
                var index = i;
                AppendRuntimeRefresher(scriptHashId, (int)nodeId, (bs)=> {
                    StateScriptNodeData tmp2 = StateScriptGlobal.ObjectCreater.CreateNodeData(nodeType);
                    tmp2.nodeTypeId = nodeType;
                    Stream stream = new MemoryStream(bs);
                    BinaryReader fs = new BinaryReader(stream, System.Text.Encoding.UTF8);

                    fs.ReadUInt32();
                    fs.ReadUInt32();
                    tmp2.ID = nodeId;
                    tmp2.Load(fs);
                    nodes[index] = tmp2;
                    return tmp2;
                });
#endif
            }
            
#if UNITY_EDITOR || OU_TRANSITION
            var ssd = this;
            AppendRuntimeRefresher(scriptHashId, (bs) =>
            {
            Stream stream = new MemoryStream(bs);
            BinaryReader fs = new BinaryReader(stream, System.Text.Encoding.UTF8);
            ssd.Load(fs);
#if !__CSharpLua__
                StateScriptDataStorage.scriptDatas[ssd.name] = ssd;
#else
            LuaWrapApis.SetScriptData(name, ssd);
#endif
                return ssd;
            });
#endif
                var moduleCount = br.ReadUInt32();
            if (moduleCount > 0)
            {
                modules = new List<ModuleInfo>();
                for(int i = 0; i < moduleCount; ++i)
                {
                    ModuleInfo mi = new ModuleInfo() {
                        id = (int)br.ReadUInt32(),
                        scriptName= br.ReadString()
                    };

                    modules.Add(mi);
                }
            }
        }

#if UNITY_EDITOR || OU_TRANSITION
        public static Action<uint, byte[]> OnRuntimeRefreshScriptData { get; set; }
        public static void RuntimeRefreshScriptData(uint scriptHashId, byte[] datas)
        { 
#if !__CSharpLua__
            //721 , 此处通知 lua 侧，更新节点
            if (OnRuntimeRefreshScriptData != null) OnRuntimeRefreshScriptData(scriptHashId, datas);
#endif
            var key = string.Format("{0}", scriptHashId);

            Func<byte[], StateScriptData> act;
            if (RTRER_Scripts.TryGetValue(scriptHashId, out act))
            {
                var sd = act(datas);
                HashSet<StateScript> scripts;
#if __CSharpLua__
                if (LuaWrapApis.TryGetScriptRTRefreshers(scriptHashId, out scripts))
#else
                if (StateScript.ScriptRTRefreshers.TryGetValue(scriptHashId, out scripts))
#endif
                {
                    foreach (var ss in scripts)
                    {
                        ss.RuntimeReload();
                    }
                }
            }

        }
        public static Dictionary<uint, Func<byte[], StateScriptData>> RTRER_Scripts = new Dictionary<uint, Func<byte[], StateScriptData>>();
        private static void AppendRuntimeRefresher(uint scriptHashId, Func<byte[], StateScriptData> ss)
        {            
            RTRER_Scripts[scriptHashId] = ss;
        }

        //public delegate void OnRuntimeRefreshNodeDataCallback(uint scriptHashId, int i, byte[] datas);
        public static Action<uint, int, byte[]> OnRuntimeRefreshNode { get; set; }
        public static void RuntimeRefreshNodeData(uint scriptHashId, int i , byte[] datas)
        {
#if !__CSharpLua__
            //721 , 此处通知 lua 侧，更新节点
            if (OnRuntimeRefreshNode != null) OnRuntimeRefreshNode(scriptHashId , i , datas);
#endif
            var key = string.Format("{0}/{1}", scriptHashId, i);
            
            Func<byte[],StateScriptNodeData > act;
            if (RTRER.TryGetValue(key, out act))
            {
                var sd = act(datas);
                HashSet<StateScript> scripts; 
#if __CSharpLua__
                if (LuaWrapApis.TryGetWithNodeScript(key, out scripts))
#else
                if (StateScript.WithNodeScript.TryGetValue(key, out scripts))
#endif
                {
                    foreach (var ss in scripts)
                    {
                        ss.Nodes[i].m_sd = sd;
                        ss.Nodes[i].RebindViewNodeData();
                    }
                }
            }

        }
        public static Dictionary<string, Func<byte[], StateScriptNodeData>> RTRER = new Dictionary<string, Func<byte[],StateScriptNodeData>>();
        private static void AppendRuntimeRefresher(uint scriptHashId, int i, Func<byte[], StateScriptNodeData> ss)
        {
            var key = string.Format("{0}/{1}", scriptHashId, i);
            RTRER[key] = ss;

        }
#endif
        public static void ClearStateScript()
        {
#if UNITY_EDITOR || OU_TRANSITION
            
            RTRER.Clear();
            RTRER_Scripts.Clear();
    
#endif
        }
        }
    }
