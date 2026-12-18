using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
#if __CSharpLua__
using Union = System.Object;
#endif

namespace com.buf.battlescriptx
{
    public class SubStateScript : StateScript
    {
        public event Action OnSubStateScriptStop;   

        public void StopSubStateScript()
        {
            OnSubStateScriptStop?.Invoke();
        }

        public void ClearEvent()
        {
            OnSubStateScriptStop = null;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public partial class StateScript //: VarSyncer
    {
#if UNITY_EDITOR
        public bool m_isNew = false;
        public StateScript()
        {
            m_isNew = true;
        }
#endif
        /// <summary>
        /// 
        /// </summary>
        public string ScriptName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public uint ScriptId { get; set; }
        public uint ScriptHashId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        //public int StateNodeCount { get; set; }

        //public StateScriptNode ModuleNode;
                
        public StateScriptObject SSObject { get; set; }

        //timeline 721
        public float TimelineTimeSinceStart { get; set; }
        public bool BlockTimeline { get; set; }
        private LinkedList<ITimelineBase> PrepareActiveTimelineNodes = new LinkedList<ITimelineBase>();
        public void AddPrepareTimelineNode(ITimelineBase node)
        {

            if (node != null)
            {
                PrepareActiveTimelineNodes.AddLast(node);
            }
        }

        public void UpdateTimeline(float dt)
        {
            if(!BlockTimeline) TimelineTimeSinceStart += dt;
            if (PrepareActiveTimelineNodes.Count <= 0) return; 
            var crt = PrepareActiveTimelineNodes.First;
            while(crt != null)
            {
                var n = crt.Value;
                var next = crt.Next;
                if (n.GetStartTime()<= TimelineTimeSinceStart)
                {
                    n.StartPlay();
                    PrepareActiveTimelineNodes.Remove(crt);
                }
                crt = next;
            }
        }

        //timeline

        /// <summary>
        /// 
        /// </summary>
        private Dictionary<int, StateScriptNode> m_nodes;


        public AgentObjBase BehavicAgent { get { return SSObject.BehavicAgent; } }
        /// <summary>
        /// 
        /// </summary>
        public int Prio { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public bool NeverStop { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Dictionary<int, StateScriptNode> Nodes { get { return m_nodes; } }
        private List<StateScriptViewNode> m_viewNodes;
        internal List<StateScriptNode> UpdatableNodes;

        public void Pause()
        {
            IsPause = true;
            foreach (var sub in SubScripts)
            {
                sub.Pause();
            }
        }

        public void Resume()
        {
            IsPause = false;
            foreach (var sub in SubScripts)
            {
                sub.Resume();
            }
        }

        public List<StateScriptViewNode> ViewNodes { get { return m_viewNodes; } }
        /// <summary>
        /// 
        /// </summary>
        public StateScript ParentScript { get; set; }

        /// <summary>
        /// 
        /// </summary>
        private Dictionary<int, List<StateScriptNode>> m_subGroups = new Dictionary<int, List<StateScriptNode>>();



        //public Dictionary<uint, StateScriptNode> InPortInterfaceToTargetNode;//= Dictionary<int, StateScriptNode>
        //public void RegisterInPortInterfaceTargetNode(uint interfaceId , StateScriptNode node)
        //{
        //    if (InPortInterfaceToTargetNode == null) InPortInterfaceToTargetNode = new Dictionary<uint, StateScriptNode>();
        //    InPortInterfaceToTargetNode[interfaceId] = node;
        //}

        //public Dictionary<uint, OutPort> DynamicPorts;
        //public Dictionary<ulong, uint> OutPortModuleInterfaces;




        /// <summary>
        /// 
        /// </summary>
        public bool IsRunning { get; private set; }
        /// <summary>
        /// 
        /// </summary>
        public IEntry EntryNode { get; set; }
        public IEntry DefaultEntryNode { get; set; }
        public bool SortUpdateNodeByID { get; set; } = false;
        public IAIRoot AIRoot { get; set; }
        public bool IsPause { get; private set; }
        public bool nextIsRunning { get; private set; }
#if !REMOVE_OLD_SCRIPT_VAR
        private Dictionary<uint, Union> m_scriptVars = new Dictionary<uint, Union>();
#endif

        //结点脚本变量实现


        private Dictionary<string, object> m_varGroups = new Dictionary<string, object>();
        public VarSlot<T> RegisterVarGroup<T>(string name)
        {
            object res;
            if (m_varGroups.TryGetValue(name , out res))
            {
                if (!(res is VarSlot<T>))
                {
                    var info = string.Format("不同类型变量组发生重复注册，请查看代码, group 名: {0} ", name);
                    throw new Exception(info);
                }
                return res as VarSlot<T>;
            }

            res = new VarSlot<T>();
            m_varGroups[name] = res;
            return res as VarSlot<T>;
        }

        public void SetVarByName<T>(string group , string name , T val)
        {
#if UNITY_EDITOR
            if (string.IsNullOrEmpty(group))
            {
                throw new Exception("StateScript.SetVarByName , group is empty");
            }
#endif
            VarSlot<T> slot = RegisterVarGroup<T>(group);
            if (slot != null)
            {
                slot.SetValueByName(name, val);
            }
        }

        public void SetVarById<T>(string group, uint id, T val)
        {
#if UNITY_EDITOR
            if (string.IsNullOrEmpty(group))
            {
                throw new Exception("StateScript.SetVarById , group is empty");
            }
#endif
            VarSlot<T> slot = RegisterVarGroup<T>(group);
            if (slot != null)
            {
                slot.SetValueById(id, val);
            }
        }

#if !REMOVE_OLD_SCRIPT_VAR
        //新脚本变量系统
        public Dictionary<uint, Union> UnionScriptVars = new Dictionary<uint, Union>();
        public Dictionary<uint, object> ObjectScriptVars = new Dictionary<uint, object>();
#endif
#if !REMOVE_OLD_SCRIPT_VAR
        public Dictionary<uint, Union> GetScriptVars()
        {
            return m_scriptVars;
        }


        public Union GetScriptVar(uint iHash)
        {
            Union res;
            if (m_scriptVars.TryGetValue(iHash, out res))
            {
                return res;
            }
            //Debug.LogErrorFormat("{0} GetScriptVar 无效的脚本参数哈希 : {1}" , ScriptName , iHash);
            if (StateScriptGlobal.Debuger != null) StateScriptGlobal.Debuger.LogError(string.Format("{0} GetScriptVar 无效的脚本参数哈希 : {1}", ScriptName, iHash));
            return default(Union);
        }

        public void SetScriptVar(uint iHash, Union val)
        {
            m_scriptVars[iHash] = val;
        }
#endif
        private DelayInvoker m_delayInvoker;
        public DelayInvoker DelayInvoker {
            get
            {
                if (m_delayInvoker == null)
                {
                    m_delayInvoker = new DelayInvoker();
                }
                return m_delayInvoker;
            }
        }



        public List<StateScript> SubScripts = new List<StateScript>();//{ get; private set; }

        /// <summary>
        /// 开始运行
        /// </summary>
        public void Run()
        {
            EntryNode = DefaultEntryNode;
            nextIsRunning = true;
        }

        private Dictionary<string,IEntry> m_entrys = new Dictionary<string,IEntry>();
        public void RegistEntry(IEntry entry, bool sortByID)
        {
            var tp = entry.GetType().Name;
            IEntry exEntry;
            if (m_entrys.TryGetValue(tp, out exEntry))
            {
                throw new Exception("指定类型的脚本入口已存在:" + tp);
            }
            m_entrys[tp] = entry;
            if (DefaultEntryNode == null && entry.IsDefault())
            {
                DefaultEntryNode = entry;
            }
            
            SortUpdateNodeByID = sortByID;
        }

        public void Run<T>()
        {
            var tp = typeof(T).Name;
            IEntry entry;
            if (m_entrys.TryGetValue(tp, out entry))
            {
                //如果找到了，标记入口
                EntryNode = entry;
            }
            else
            {                
                EntryNode = null;         
            }
            nextIsRunning = true;
        }


        //public void FixedUpdate(float dt)
        //{
        //    for (int i = 0; i < StateNodeCount; i++)
        //    {
        //        var node = m_nodes[i] as UpdatableNode;
        //        if(node.IsActive)
        //        {
        //            node.FixedUpdate(dt);

        //        }
        //    }
        //}

        //public void Update(float dt)
        //{
        //    for (int i = 0; i < StateNodeCount; i++)
        //    {
        //        var node = m_nodes[i] as UpdatableNode;
        //        if (node == null || node.ViewNode == null) continue;
        //        if (node.IsActive)
        //        {
        //            node.ViewNode.Update(dt);
        //        }
        //    }
        //}
        /// <summary>
        /// 
        /// </summary>
        private void DoRun()
        {
            if (EntryNode != null)
            {
                if (EntryNode is IEntry)
                {
                    //触发根节点Trigger Out
                    (EntryNode as IEntry).StartScript();
                }
                else
                {
                    //Debug.LogErrorFormat("EntryNode 请实现 IEntry 接口");     
#if UNITY_EDITOR                    
                    if (StateScriptGlobal.Debuger != null) StateScriptGlobal.Debuger.LogError("EntryNode 请实现 IEntry 接口");
#endif
                }

            }
            else
            {
#if UNITY_EDITOR
                if (StateScriptGlobal.Debuger != null) StateScriptGlobal.Debuger.Log("没有脚本入口，忽略本次脚本运行");
#endif
            }
        }


        /// <summary>
        /// 停止运行
        /// </summary>
        public void Stop()
        {
            if (NeverStop) return; //永远运行

            nextIsRunning = false;
            //====================================================
            foreach (var s in SubScripts)
            {
                s.Stop();
            }
        }

        public void StopASAP()
        {
            nextIsRunning = false;
            IsRunning = false;
            BlockTimeline = false;
            //====================================================
            foreach (var s in SubScripts)
            {
                s.StopASAP();
            }
            DoStopAllNodes();
        }

        public void DoReset()
        {
            foreach (var p in m_nodes)
            {
                var n = p.Value;
                n.Reset();
#if !IS_SERVER
                if (n.ViewNode != null) n.ViewNode.Reset();
#endif
            }
            foreach (var s in SubScripts)
            {
                s.DoReset();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public void DoStop()
        {
            DoStopAllNodes();
            DelayInvoker.Clear();
            PrepareActiveTimelineNodes.Clear();
            IsRunning = false;
            BlockTimeline = false;
            //====================================================
            foreach (var s in SubScripts)
            {
                s.Stop();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public bool UpdateRunningState()
        {
            bool nextActive = nextIsRunning;
            if (nextActive != IsRunning)
            {
                IsRunning = nextActive;
                if (IsRunning)
                {
                    DoRun();
                    return true;
                }
                else
                {
                    DoStop();
                }
            }
            return false;
        }

        ///// <summary>
        ///// 
        ///// </summary>
        //public void Pause()
        //{
        //    IsPause = true;
        //    //====================================================
        //    foreach (var s in SubScripts)
        //    {
        //        s.Pause();
        //    }
        //}

        ///// <summary>
        ///// Resume
        ///// </summary>
        //public void Resume()
        //{
        //    IsPause = false;
        //    //====================================================
        //    foreach (var s in SubScripts)
        //    {
        //        s.Resume();
        //    }
        //}

        /// <summary>
        /// 
        /// </summary>
        private void DoStopAllNodes()
        {
            foreach (var p in m_nodes)
            {
                var n = p.Value;
                n.OnStop();
#if !IS_SERVER
                if (n.ViewNode != null) n.ViewNode.OnStop();
#endif
#if __CSharpLua__
                if (n.IsUpdateNode())
                {
                    var un = n as UpdatableNode;
#else
                var un = n as UpdatableNode;
                if (un != null)
                {
#endif
                    bool isActive = un.IsActive;
                    if (isActive)
                    {
                        un.SetActiveASAP(false);
                        n.OnInactive();
                        //#if !IS_SERVER
                        //                        if (n.ViewNode != null) n.ViewNode.OnInactive();
                        //#endif
                    }
                }
                //#if !IS_SERVER
                //                n.OnInactiveView();
                //#endif
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public static StateScript Load(StateScriptObject ssc, string name)
        {
            StateScript s = new StateScript
            {
                SSObject = ssc,
                ScriptName = name
            };
            s.LoadScript();
            return s;
        }

        void ResetModuleScripts(string mdlName)
        {
            StateScriptData ssdata = StateScriptDataStorage.GetStateScriptData(mdlName);
            if (ssdata == null) return;
#if !REMOVE_OLD_SCRIPT_VAR
            foreach (var svar in ssdata.ScriptVars)
            {
                if (m_scriptVars.ContainsKey(svar.Key)) continue;
                m_scriptVars[svar.Key] = svar.Value;
            }
#endif

            if (ssdata.modules != null)
            {
                foreach (var m in ssdata.modules)
                {
                    if (string.IsNullOrEmpty(m.scriptName))
                    {
                        continue;
                    }
                    ResetModuleScripts(m.scriptName);
                }
            }
        }

        void Reset()
        {
            DoStopAllNodes();
#if !REMOVE_OLD_SCRIPT_VAR
            //老脚本变量
            m_scriptVars.Clear();

            //新脚本变量
            UnionScriptVars.Clear();
            ObjectScriptVars.Clear();
#endif
            StateScriptData ssdata = StateScriptDataStorage.GetStateScriptData(ScriptName);

#if !REMOVE_OLD_SCRIPT_VAR
            foreach (var svar in ssdata.ScriptVars)
            {
                m_scriptVars[svar.Key] = svar.Value;
            }
#endif

            if (ssdata.modules != null)
            {
                //重置子脚本变量
                foreach (var m in ssdata.modules)
                {
                    if (string.IsNullOrEmpty(m.scriptName))
                    {
                        continue;
                    }
                    ResetModuleScripts(m.scriptName);
                }
            }

        }


        /// <summary>
        /// 加载脚本
        /// </summary>
        public void LoadScript(int iLevel = 0, int prio = 0)
        {
            if (ScriptName == "" || ScriptName == null)
            {
                //Debug.LogError("++++++ load script error " + ScriptName);
                if (StateScriptGlobal.Debuger != null) StateScriptGlobal.Debuger.LogError("++++++ load script error " + ScriptName);
                return;
            }

            StateScriptData ssdata = StateScriptDataStorage.GetStateScriptData(ScriptName);
            if(null == ssdata)
            {
                if (StateScriptGlobal.Debuger != null) StateScriptGlobal.Debuger.Log("LoadScript : script data NOT exists , skip loading!!!");
                return;
            }

            Dictionary<int, StateScriptNode> overideNodesWithoutModuleLoaded = new Dictionary<int, StateScriptNode>();
            //Debug.Assert(ssdata != null, "StateScript.InitScript , ssdata must != null");
            if (StateScriptGlobal.Debuger != null) StateScriptGlobal.Debuger.Assert(ssdata != null, "StateScript.InitScript , ssdata must != null");
            //if (ssdata.behavicAgentId != -1)
            //{
            //    BehavicAgent = StateScriptGlobal.ObjectCreater.CreateBehavicAgent(ssdata.behavicAgentId);                
            //}

            // set script id
            ScriptId = ssdata.scriptId;
            ScriptHashId = ssdata.scriptHashId;
            //StateNodeCount = 0;//ssdata.stateNodeCount;
            var dnodes = ssdata.nodes;
            m_nodes = new Dictionary<int, StateScriptNode>(dnodes.Count);
            Prio = iLevel * 10000 + prio;
#if UNITY_EDITOR
            Level = iLevel;
#endif
            SSObject.Add(this);

            int iCount = dnodes.Count;

            m_viewNodes = new List<StateScriptViewNode>();
            for (int i = 0; i < iCount; i++)
            {
                //var nodeData = ssdata.nodes[i];
                //int iTypeId = nodeData.nodeTypeId;
                var nodeData = dnodes[i];
                var iTypeId = nodeData.nodeTypeId;
                StateScriptNode node = StateScriptGlobal.ObjectCreater.CreateNode(iTypeId) as StateScriptNode;

                //if (node is UpdatableNode)
                //{
                //    StateNodeCount++;
                //}
#if SS_DEBUG
            if (node == null)
            {
                Debuger.Log("--- load node error " + StateScriptDefines.SSNodeStaticInfo[iTypeId].name);
            }
#endif
                node.StaticData = nodeData;
                node.ID = (int)nodeData.ID;////nodeData.index;
#if UNITY_EDITOR || OU_TRANSITION
                //battlePus 实时修改
                AppendRuntimeRefresher(ScriptHashId, node.ID, this);
#endif

                node.SSObject = SSObject;
                //node.OnLoad(this, iLevel + 1);
                if (node is IEntry)
                    node.OnLoad(this, iLevel + 1);
                m_nodes[node.ID] = node;//.Add(node);
                if (node.ID >= GlobalDefines.MODULE_NODE_ID_SHIFT_VALUE)
                {
                    overideNodesWithoutModuleLoaded[node.ID]=node;
                }
                //var baseData = nodeData as BaseData;
                //if (!String.IsNullOrEmpty(nodeData.Group))

                //移除 runtime 的 设置
                //if (nodeData.Group != 0)
                //{
                //    List<StateScriptNode> subGroup;
                //    if (!m_subGroups.TryGetValue(nodeData.Group, out subGroup))
                //    {
                //        subGroup = new List<StateScriptNode>();
                //        m_subGroups.Add(nodeData.Group, subGroup);
                //    }

                //    subGroup.Add(node); 
                //}
                node.OwnerScript = this;

#if !IS_SERVER
                if (SSObject.WithViewNode)
                {
                    //create view node
                    node.TryCreateViewNode();
                    if (node.ViewNode != null)
                    {
                        m_viewNodes.Add(node.ViewNode);
                    }
                }
#endif
            }

            //加载模块结点
            if (ssdata.modules != null)
            {
                foreach (var m in ssdata.modules)
                {
                    if (string.IsNullOrEmpty(m.scriptName))
                    {
                        continue;
                    }
                    LoadModule(m.id, m.scriptName , overideNodesWithoutModuleLoaded);
                }
            }

            foreach (var p in overideNodesWithoutModuleLoaded.Keys)
            {
                m_nodes.Remove(p);
            }


            foreach (var n in m_nodes)
            {
                n.Value.CollectTriggerInInfo();
            }

            UpdatableNodes = new List<StateScriptNode>();
            foreach (var p in m_nodes)
            {
                var node = p.Value;
                if (node is not IEntry)
                    node.OnLoad(this, iLevel + 1);
#if __CSharpLua__
                if (node.IsUpdateNode())
                {
                    UpdatableNodes.Add(node);
                }
#else
                if (node is UpdatableNode)
                {
                    UpdatableNodes.Add(node);
                }
#endif
            }

            //foreach(var n in m_nodes)
            //{
            //    n.RegisterTriggerOutParam();
            //}
            
            if (SortUpdateNodeByID)
                if (UpdatableNodes is { Count: > 1 })
                    UpdatableNodes.Sort((x, y)=>x.ID.CompareTo(y.ID));
            
            Reset();

#if UNITY_EDITOR || OU_TRANSITION
            AppendRuntimeScriptRefresher(ScriptHashId, this);
#endif
        }

        private void LoadModule(int id, string scriptName , Dictionary<int, StateScriptNode> overideNodesWithoutModuleLoaded)
        {
            StateScriptData ssdata = StateScriptDataStorage.GetStateScriptData(scriptName);

            if (null == ssdata)
            {
                if (StateScriptGlobal.Debuger != null) StateScriptGlobal.Debuger.Log("LoadModule : script data NOT exists , skip loading!!!");
                return;
            }


            var dnodes = ssdata.nodes;
            int iCount = dnodes.Count;
            Dictionary<int, StateScriptNode> selfOverideNodesWithoutModuleLoaded = new Dictionary<int, StateScriptNode>();
            for (int i = 0; i < iCount; i++)
            {
                //var nodeData = ssdata.nodes[i];
                //int iTypeId = nodeData.nodeTypeId;
                var nodeData = dnodes[i];
                var iTypeId = nodeData.nodeTypeId;

                var nodeID = (id << GlobalDefines.MODULE_NODE_ID_SHIFT) + (int)nodeData.ID;
                if (nodeData.ID >= (1 << GlobalDefines.MODULE_NODE_ID_SHIFT))
                {
                    nodeID = (id << (GlobalDefines.MODULE_NODE_ID_SHIFT + GlobalDefines.MODULE_SHIFT)) + (int)nodeData.ID;
                }
                if (m_nodes.ContainsKey(nodeID))
                {
                    overideNodesWithoutModuleLoaded.Remove(nodeID);
                    continue;
                }
                StateScriptNode node = StateScriptGlobal.ObjectCreater.CreateNode(iTypeId) as StateScriptNode;

                //if (node is UpdatableNode)
                //{
                //    StateNodeCount++;
                //}
#if SS_DEBUG
            if (node == null)
            {
                Debuger.Log("--- load node error " + StateScriptDefines.SSNodeStaticInfo[iTypeId].name);
            }
#endif
                node.StaticData = nodeData;
                node.ID = nodeID;// (id << 11) + (int)nodeData.ID;////nodeData.index;
                if ((int)nodeData.ID >= GlobalDefines.MODULE_NODE_ID_SHIFT_VALUE)
                {
                    selfOverideNodesWithoutModuleLoaded[nodeID] = node;
                }
#if UNITY_EDITOR || OU_TRANSITION
                //battlePus 实时修改
                AppendRuntimeRefresher(ScriptHashId, node.ID, this);
#endif

                node.SSObject = SSObject;
                node.ModuleIdPrefix = id;
                //node.OnLoad(this, iLevel + 1);
                m_nodes[node.ID] = node;//.Add(node);

                node.OwnerScript = this;

#if !IS_SERVER
                if (SSObject.WithViewNode)
                {
                    //create view node
                    node.TryCreateViewNode();
                    if (node.ViewNode != null)
                    {
                        m_viewNodes.Add(node.ViewNode);
                    }
                }
#endif


            }

            //加载模块结点
            if (ssdata.modules != null)
            {
                foreach (var m in ssdata.modules)
                {
                    if (string.IsNullOrEmpty(m.scriptName))
                    {
                        continue;
                    }
                    LoadModule((id << GlobalDefines.MODULE_SHIFT) + m.id, m.scriptName , selfOverideNodesWithoutModuleLoaded);
                }
            }

            foreach(var p in selfOverideNodesWithoutModuleLoaded.Keys)
            {
                m_nodes.Remove(p);
            }
        }

        internal void Dispose()
        {
#if UNITY_EDITOR
            if (this == GlobalDefines.SelectedDebugScript)
            {
                GlobalDefines.SelectedDebugScript = null;
            }
#endif
            foreach (var p in m_nodes)
            {
                p.Value.Dispose();
            }
            if (m_nodes != null) { m_nodes.Clear(); m_nodes = null; }
            if (m_subGroups != null) m_subGroups.Clear(); m_subGroups = null;
            if (UpdatableNodes != null) UpdatableNodes.Clear(); UpdatableNodes = null;
#if !REMOVE_OLD_SCRIPT_VAR
            if (m_scriptVars != null) m_scriptVars.Clear(); m_scriptVars = null;
            if (ObjectScriptVars != null) ObjectScriptVars.Clear(); ObjectScriptVars = null;
            if (UnionScriptVars != null) UnionScriptVars.Clear(); UnionScriptVars = null;
#endif
            if (m_varGroups != null) m_varGroups.Clear(); m_varGroups = null;
            if (SubScripts != null) SubScripts.Clear(); SubScripts = null;
            if (m_delayInvoker != null) m_delayInvoker.Clear(); m_delayInvoker = null;
            if (PrepareActiveTimelineNodes != null) PrepareActiveTimelineNodes.Clear(); PrepareActiveTimelineNodes = null;


            SSObject = null;
            ParentScript = null;
            EntryNode = null;
            
        }

#if UNITY_EDITOR || OU_TRANSITION
        public void RuntimeReload()
        {
            //清理
            PrtConnectionFlash.Clear();
            PrmConnectionFlash.Clear();
            PrmConnectionTriggerCount.Clear();
            PrtConnectionTriggerCount.Clear();
            m_entrys.Clear();


            //ScriptRTRefreshers[ScriptHashId] = null;            
            foreach (var p in WithNodeScript)
            {
                p.Value.Remove(this);
            }

            if (ScriptName == "" || ScriptName == null)
            {
                //Debug.LogError("++++++ reload script error " + ScriptName);
                if (StateScriptGlobal.Debuger != null) StateScriptGlobal.Debuger.LogError("++++++ reload script error " + ScriptName);
                return;
            }
            Dictionary<int, StateScriptNode> overideNodesWithoutModuleLoaded = new Dictionary<int, StateScriptNode>();
            StateScriptData ssdata = StateScriptDataStorage.GetStateScriptData(ScriptName);
            //Debug.Assert(ssdata != null, "reload StateScript.InitScript , ssdata must != null");
            if (StateScriptGlobal.Debuger != null) StateScriptGlobal.Debuger.Assert(ssdata != null, "reload StateScript.InitScript , ssdata must != null");


            // set script id
            ScriptId = ssdata.scriptId;
            ScriptHashId = ssdata.scriptHashId;
            //StateNodeCount = 0;//ssdata.stateNodeCount;
            var dnodes = ssdata.nodes;
            m_nodes = new Dictionary<int, StateScriptNode>(dnodes.Count);

            EntryNode = null;
            int iCount = dnodes.Count;
            foreach (var n in m_viewNodes)
            {
                n.OnViewDestroyed();
            }

            m_viewNodes = new List<StateScriptViewNode>();
            for (int i = 0; i < iCount; i++)
            {
                var nodeData = dnodes[i];
                var iTypeId = nodeData.nodeTypeId;
                StateScriptNode node = StateScriptGlobal.ObjectCreater.CreateNode(iTypeId) as StateScriptNode;

                //if (node is UpdatableNode)
                //{
                //    StateNodeCount++;
                //}
#if SS_DEBUG
            if (node == null)
            {
                Debuger.Log("--- load node error " + StateScriptDefines.SSNodeStaticInfo[iTypeId].name);
            }
#endif
                node.StaticData = nodeData;
                node.ID = (int)nodeData.ID;//i;////nodeData.index;

#if UNITY_EDITOR || OU_TRANSITION
                //battlePus 实时修改
                AppendRuntimeRefresher(ScriptHashId, node.ID , this);
#endif
                
                node.SSObject = SSObject;
                //node.OnLoad(this, iLevel + 1);
                if (node is IEntry)
                {
                    EntryNode = node as IEntry;
                }
                m_nodes[node.ID] = node; //.Add(node);

                if (node.ID >= GlobalDefines.MODULE_NODE_ID_SHIFT_VALUE)
                {
                    overideNodesWithoutModuleLoaded[node.ID] = node;
                }

                //var baseData = nodeData as BaseData;
                //if (!String.IsNullOrEmpty(nodeData.Group))
                if (nodeData.Group != 0)
                {
                    List<StateScriptNode> subGroup;
                    if (!m_subGroups.TryGetValue(nodeData.Group, out subGroup))
                    {
                        subGroup = new List<StateScriptNode>();
                        m_subGroups.Add(nodeData.Group, subGroup);
                    }

                    subGroup.Add(node);
                }
                node.OwnerScript = this;
                node.IsReloaded = true;
#if !IS_SERVER
                if (SSObject.WithViewNode)
                {
                    //create view node
                    node.TryCreateViewNode();
                    if (node.ViewNode != null)
                    {
                        m_viewNodes.Add(node.ViewNode);
                    }
                }
#endif
            }
            //sub script 不做处理
            //加载模块结点
            if (ssdata.modules != null)
            {
                foreach (var m in ssdata.modules)
                {
                    if (string.IsNullOrEmpty(m.scriptName))
                    {
                        continue;
                    }
                    LoadModule(m.id, m.scriptName , overideNodesWithoutModuleLoaded);
                }
            }

            foreach (var p in overideNodesWithoutModuleLoaded.Keys)
            {
                m_nodes.Remove(p);
            }

            UpdatableNodes = new List<StateScriptNode>();
            foreach (var p in m_nodes)
            {
                var node = p.Value;
                //node.OnLoad(this, 0);
#if __CSharpLua__
                if (node.IsUpdateNode())
                {
                    UpdatableNodes.Add(node);
                }
#else
                if (node is UpdatableNode)
                {
                    UpdatableNodes.Add(node);
                }
#endif
            }


            foreach (var p in m_nodes)
            {
                var node = p.Value;
                node.OnLoad(this, Level + 1);
            }

            foreach (var node in m_viewNodes)
            {
                node.OnLoad(this, Level + 1);
            }

            InitScript();
            InitScriptView();
            DelayInvoker.Clear();
            if (IsRunning && EntryNode != null)
            {
                var entryNode = EntryNode as IEntry;
                if (entryNode != null)
                {
                    entryNode.StartScript();
                }
            }

//#if UNITY_EDITOR
//            AppendRuntimeScriptRefresher(ScriptHashId, this);
//#endif

        }
        public int Level { get; set; }
        
        public static Dictionary<uint, HashSet<StateScript>> ScriptRTRefreshers = new Dictionary<uint, HashSet<StateScript>>();
        private static void AppendRuntimeScriptRefresher(uint scriptHashId, StateScript ss)
        {
            
            HashSet<StateScript> acts;
            if (!ScriptRTRefreshers.TryGetValue(scriptHashId, out acts) || acts == null)
            {
                acts = new HashSet<StateScript>();
                ScriptRTRefreshers[scriptHashId] = acts;
            }

            if (acts.Contains(ss)) return;
            acts.Add(ss);
        }

        public static Dictionary<string, HashSet<StateScript>> WithNodeScript = new Dictionary<string, HashSet<StateScript>>();
        private static void AppendRuntimeRefresher(uint scriptHashId, int i, StateScript ss)
        {
            var key = string.Format("{0}/{1}", scriptHashId, i);
            HashSet<StateScript> acts;
            if (!WithNodeScript.TryGetValue(key , out acts))
            {
                acts = new HashSet<StateScript>();
                WithNodeScript[key] = acts;
            }

            if (acts.Contains(ss)) return;
            acts.Add(ss);
        }
#endif

                /// <summary>
                /// 初始化脚本
                /// </summary>
                public void InitScript()
        {
            foreach(var p in m_nodes)
            {
                var n = p.Value;
                //n.InstData = n.SSComp.InstData;
                n.Init();
//#if !IS_SERVER
//                if (n.ViewNode != null) n.ViewNode.Init();
//#endif
            }
        }

        public List<T> GetNodeOfType<T>() where T : StateScriptNode
        {
            List<T> res = new List<T>();
            foreach(var n in Nodes)
            {
                if (n.Value is T)
                {
                    res.Add(n.Value as T);                    
                }
            }
            return res;
        }

        public bool IsRoot { get; internal set; }

        public void InitScriptView()
        {

#if !IS_SERVER
            foreach (var p in m_nodes)
            {
                var n = p.Value;
                //某些节点只有 view ，没有 logic
                //直接作为显示节点处理
                n.InitAsView();
            }

            foreach (var p in m_nodes)
            {
                var n = p.Value;
                if (n.ViewNode != null) n.ViewNode.Init();
            }
#endif
        }

#if UNITY_EDITOR
        public string nodefilter { get; set; }
        public static StateScriptNode UIFocusNode { get;  set; }

        public IDataStorage storage
        {
            get
            {
                throw new NotImplementedException();
            }

            set
            {
                throw new NotImplementedException();
            }
        }

#endif

#if UNITY_EDITOR || OU_TRANSITION
            //param链接调用次数
        public Dictionary<string, uint> PrmConnectionTriggerCount = new Dictionary<string, uint>();
        //port链接调用次数
        public Dictionary<string, uint> PrtConnectionTriggerCount = new Dictionary<string, uint>();

        //param链接闪烁时间
        public Dictionary<string, float> PrmConnectionFlash = new Dictionary<string, float>();
        //port链接闪烁时间
        public Dictionary<string, float> PrtConnectionFlash = new Dictionary<string, float>();

        public void FlashPortConnection(string conId , float time)
        {
            PrtConnectionFlash[conId] = time;
        }

        public void FlashParamConnection(string conId, float time)
        {
            PrmConnectionFlash[conId] = time;
        }

        public void AddPortConnectionTriggerCount(string conId)
        {
            uint count;
            if (PrtConnectionTriggerCount.TryGetValue(conId , out count))
            {
                PrtConnectionTriggerCount[conId] = count + 1;
            }
            else
            {
                PrtConnectionTriggerCount[conId] = 1;
            }
        }

        public void AddParamConnectionTriggerCount(string conId)
        {
            uint count;
            if (PrmConnectionTriggerCount.TryGetValue(conId, out count))
            {
                PrmConnectionTriggerCount[conId] = count + 1;
            }
            else
            {
                PrmConnectionTriggerCount[conId] = 1;
            }
        }

        //public void OnGUI()
        //{
        //    //ShowGraph();
        //}
#endif

#if UNITY_EDITOR
        public void UpdateScript(float dt)
        {
            var s = this;
            if (s.IsPause) return;
            bool isSwitchRun = s.UpdateRunningState();
            //if (isSwitchRun) continue;

            if (s.IsRunning)
            {
                s.UpdateTimeline(dt);
                s.DelayInvoker.Involk();
                if (s.AIRoot != null) s.AIRoot.NextExec();
                var nodes = s.UpdatableNodes;
                for (int i = 0; i < nodes.Count; i++)
                {
                    if (!s.nextIsRunning) break;
                    var n = nodes[i] as UpdatableNode;
                    if (n == null)
                    {
                        //Debug.LogErrorFormat("not a UpdatableNode : {0}", nodes[i].StaticData.nodeTypeId);
                        if (StateScriptGlobal.Debuger != null) StateScriptGlobal.Debuger.Log(string.Format("not a UpdatableNode : {0}", nodes[i].StaticData.nodeTypeId));
                    }
                    n.UpdateActiveState();

                    if (n.IsActive)
                    {
                        n.FixedUpdate(dt);
                    }
#if __CSharpLua__
                    if (n.IsTimelineNode())
#else
                    if (n is ITimelineBase)
#endif
                    {
                        (n as ITimelineBase).CheckEnd();
                    }
                }
            }
        }
#endif
        
        public static void ClearStateScript()
        {
#if UNITY_EDITOR || OU_TRANSITION
            
            ScriptRTRefreshers.Clear();
            WithNodeScript.Clear();
#endif
        }
    }
}
