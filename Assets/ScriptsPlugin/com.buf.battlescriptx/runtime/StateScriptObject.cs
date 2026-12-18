#if __CSharpLua__
using Union = System.Object;
#endif
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
#if SS_USE_ECS
using Leopotam.Ecs;
#endif

namespace com.buf.battlescriptx
{
    public class StateScriptObjectVar<T>
    {
        public string Group;
        public string Name;
        public T Value;
    }
    
    public partial class StateScriptObject : object
    {
        public AgentObjBase BehavicAgent { get; set; }
        public bool IsTimelineEnded { get; set; }

        public List<StateScriptObjectVar<int>> IntVarList {get; set; }= new();
        public List<StateScriptObjectVar<List<Microsoft.MathLibs.Math.FP>>> FPListVarList {get; set; }= new();
        
        //static int s_crtDynamicObjectCounter = 10000;
        public bool WithViewNode { get; set; }

        public ulong ID { get; set; } = 99999999;
        
        public StateScriptObject():this(true)
        {
        }

        public StateScriptObject(bool bWithViewNode)
        {
            //ID = s_crtDynamicObjectCounter++;
            WithViewNode = bWithViewNode;
        }
        
        public StateScriptObject(ulong uId, bool bWithViewNode = true)
        {
            ID = uId;
            WithViewNode = bWithViewNode;
        }

        public string ScriptName;
        public string AgentName;
        public AgentData InstData;
        /// <summary>
        /// 脚本是否正在运行
        /// </summary>
        private bool m_isRunning = false;
        public bool IsRunning()
        {
            return m_isRunning;
        }

        private bool __inited = false;

        //结点脚本变量实现
        private Dictionary<string, object> m_varGroups = new Dictionary<string, object>();
        public VarSlot<T> RegisterVarGroup<T>(string name)
        {
            object res;
            if (m_varGroups.TryGetValue(name, out res))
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

        public void SetVarByName<T>(string group, string name, T val)
        {
#if UNITY_EDITOR
            if (string.IsNullOrEmpty(group))
            {
                throw new Exception("StateScriptObject.SetVarByName , group is empty");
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
                throw new Exception("StateScriptObject.SetVarById , group is empty");
            }
#endif
            VarSlot<T> slot = RegisterVarGroup<T>(group);
            if (slot != null)
            {
                slot.SetValueById(id, val);
            }
        }

        public void AddVarByName<T>(string group, string name, T val)
        {
            if(typeof(T) == typeof(int))
            {
                StateScriptObjectVar<int> var = new StateScriptObjectVar<int>();
                var.Group = group;
                var.Name = name;
                var.Value = (int)(object)val;
                IntVarList.Add(var);
            }
            else if(typeof(List<Microsoft.MathLibs.Math.FP>) == typeof(T))
            {
                
            }
            else
            {
                throw new Exception("StateScriptObject.AddVarByName , 不支持的类型");
            }
        }

        public void SetVar()
        {
            foreach (var var in IntVarList)
            {
                SetVarByName(var.Group, var.Name,   var.Value);
            }

            IntVarList.Clear();
        }

#if !REMOVE_OLD_SCRIPT_VAR
#if !REMOVE_SIMPLE_BLACKBOARD
        /// <summary>
        /// 简化版 Agent 变量处理
        /// </summary>
        //普通值类型实现
        private Dictionary<int, Union> m_blackBoardVars;
        //字典实现，key 为 Union
        private Dictionary<int, Dictionary<Union, Union>> m_blackBoardTableVars;

        public Dictionary<int, Union> GetBlackBoardVars()
        {
            return m_blackBoardVars;
        }
        public Dictionary<int, Dictionary<Union, Union>> GetBlackBoardTableVars()
        {
            return m_blackBoardTableVars;
        }

        public void InitBlackBoardVars()
        {
            m_blackBoardVars = new Dictionary<int, Union>();
            m_blackBoardTableVars = new Dictionary<int, Dictionary<Union, Union>>();
        }

        public void SetBlackBoardVar(int bbVarId , Union u)
        {
            m_blackBoardVars[bbVarId] = u;
        }

        public bool GetBlackBoardVar(int bbVarId , out Union u)
        {            
            if (m_blackBoardVars.TryGetValue(bbVarId , out u))
            {
                return true;
            }
            else
            {
                if (StateScriptData.AgentVarDefaults.TryGetValue((uint)bbVarId , out u))
                {
                    m_blackBoardVars[bbVarId] = u;
                    return true;
                }
            }
            return false;
        }

        public Union GetBlackBoardVar(int bbVarId)
        {
            Union res;
            if (m_blackBoardVars.TryGetValue(bbVarId, out res))
            {
                return res;
            }
            else
            {
                if (StateScriptData.AgentVarDefaults.TryGetValue((uint)bbVarId, out res))
                {
                    m_blackBoardVars[bbVarId] = res;
                    return res;
                }
            }
            return res;
        }

        public void SetBlackBoardTableVar(int bbVarId, Union key , Union val)
        {
            Dictionary<Union, Union> tgtTable = null; 
            if (!m_blackBoardTableVars.TryGetValue(bbVarId , out tgtTable))
            {
#if __CSharpLua__
                tgtTable = new Dictionary<Union, Union>();
#else
tgtTable = new Dictionary<Union, Union>(UnionComparer.UnionComparerInstance);
#endif
                m_blackBoardTableVars[bbVarId] = tgtTable;
            }
            tgtTable[key] = val;
        }

        public bool GetBlackBoardTableVar(int bbVarId, Union key, out Union val)
        {
            Dictionary<Union, Union> tgtTable = null;
            if (!m_blackBoardTableVars.TryGetValue(bbVarId, out tgtTable))
            {
                val = default(Union);
                return false;
            }
            if (tgtTable.TryGetValue(key , out val))
            {
                return true;
            }
            return false;
        }

        public Union GetBlackBoardTableVar(int bbVarId, Union key)
        {
            Dictionary<Union, Union> tgtTable = null;
            if (!m_blackBoardTableVars.TryGetValue(bbVarId, out tgtTable))
            {
                return default(Union);                
            }
            Union res;
            if (tgtTable.TryGetValue(key, out res))
            {
                return res;
            }
            return res;
        }
#endif
#endif


        /// <summary>
        /// 
        /// </summary>
        //public GlobalVarsBase GlobarVars { get; set; }

        /// <summary>
        /// 
        /// </summary>
        //public VarsStorage VarsStorageBuff { get; set; }
        public StateScript RootScript { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        //protected override void Awake()
        //public void Awake()
        //{
        //    if (!string.IsNullOrEmpty(ScriptName))
        //    {
        //        //加载脚本
        //        LoadScript();

        //    }
        //}

        /// <summary>
        /// 
        /// </summary>
        //public void OnStart()
        //{
        //    if (string.IsNullOrEmpty(ScriptName)) return;
        //    //初始化脚本
        //    InitScript();
        //}

        /// <summary>
        /// 
        /// </summary>
        public void InitScript()
        {
            if (__inited) return;
            if (InstData != null)
            {
                InstData.InitManual();
            }
            //初始化脚本
            foreach (var s in m_scripts)
            {
                s.InitScript();

                m_hashid2scripts[s.ScriptHashId] = s;
            }
            __inited = true;
        }

        public void InitScriptView()
        {
#if !IS_SERVER
            //初始化脚本 view
            foreach (var s in m_scripts)
            {
                s.InitScriptView();
            }
#endif
        }

        public StateScript LoadScriptWithName(string scriptName , bool bInitBlackBoard = false)
        {
            #if !REMOVE_OLD_SCRIPT_VAR
#if !REMOVE_SIMPLE_BLACKBOARD
            //简化黑板变量初始化
            if (bInitBlackBoard) InitBlackBoardVars();
#endif
#endif
            //加载所有脚本
            var rootScript = StateScript.Load(this, scriptName);
            rootScript.IsRoot = true;
            if (RootScript == null) RootScript = rootScript;
            //脚本排序
            SortSubScript();

            return rootScript;
        }
        /// <summary>
        /// 
        /// </summary>
        public StateScript LoadScript(Action<StateScriptObject> onInitAgent = null)
        {
            if (AgentName != null && AgentName.Trim() != "")
            {
                InstData = StateScriptGlobal.ObjectCreater.CreateAgent(AgentName);
                if (InstData != null)
                {
                    InstData.SetDefault();
                }
            }
            if (onInitAgent != null) onInitAgent(this);
#if !REMOVE_OLD_SCRIPT_VAR
#if !REMOVE_SIMPLE_BLACKBOARD
            //简化黑板变量初始化
            InitBlackBoardVars();
#endif
#endif
            //加载所有脚本
            var rootScript = StateScript.Load(this, ScriptName);
            rootScript.IsRoot = true;

            RootScript = rootScript;
            //脚本排序
            SortSubScript();

            //var typeData = PluginTypeUtils.FindType("GlobalVars" + GlobalDataName , typeof(StateScriptComponent).Assembly);
            //if (typeData == null) return;
            ////创建 global var
            //GlobarVars = typeData.Assembly.CreateInstance(typeData.FullName) as GlobalVarsBase;
            //GlobarVars.ResetVars();
#if !IS_SERVER
            foreach (var s in m_scripts)
            {
                foreach (var node in s.ViewNodes)
                {                  
                    if (node != null) node.OnLoad(s, 0);
                }
            }
#endif
            return rootScript;
        }

        /// <summary>
        /// 
        /// </summary>
        public void SortSubScript()
        {
            //m_scripts = m_scripts.OrderBy(x => x.Prio).ToList();
            ArraySort.Sort<StateScript>(m_scripts,
            /*m_scripts.Sort(*/(x, y) =>
            {
                if (x.Prio == y.Prio)
                {
                    return (int)x.ScriptId - (int)y.ScriptId;
                }

                return x.Prio - y.Prio;
            });
        }

        private int m_frameCount;
        public int FrameCount { get { return m_frameCount; } }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="dt"></param>
#if UNITY_EDITOR
        public void FixedUpdate(float dt)
        {

            if (DebugManager.Instance.IsFocusFrameMode)
            {
                //ff 模式，不走
                return;
            }
            DoFixedUpdate(dt);
        }

        public void DoFixedUpdate(float dt)
#else
        public void FixedUpdate(float dt)
#endif
        {
            if (!m_isRunning) return;
            foreach (var s in m_scripts)
            {
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT

                if (GlobalDefines.SelectedDebugScriptHash > 0)
                {
                    if (s.ScriptHashId == GlobalDefines.SelectedDebugScriptHash && s.m_isNew)
                    {
                        GlobalDefines.SelectedDebugScript = s;
                        GlobalDefines.SelectedDebugScriptHash = 0;
                        s.m_isNew = true;
                    }
                }

                DebugManager.Instance.IsFocusScript = GlobalDefines.SelectedDebugScript == s;

                foreach(var n in s.Nodes)
                {
                    n.Value.OnDebugUpdate();
                }
#endif

#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (GlobalDefines.SelectedDebugScript == null)
                {
                    if (DebugManager.Instance.BerakPointExists("step_mode"))
                    {
                        GlobalDefines.SelectedDebugScript = s;
                    }
                }
                if (GlobalDefines.SelectedDebugScript == s)
                {
                    //检查单步执行                    
                    var bpKey = string.Format("step_mode");
                    DebugManager.Instance.CheckBreakPointBlock(s, bpKey);
                }
#endif
                if (s.IsPause) continue;
                bool isSwitchRun = s.UpdateRunningState();
                //if (isSwitchRun) continue;

                if (s.IsRunning )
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

            ++m_frameCount;
        }

        private int m_lastFrameCount;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="dt"></param>
        public void Update(float dt)
        {
            
            if (!m_isRunning) return;
            bool bIsFrameUpdated = m_lastFrameCount != m_frameCount;
            foreach (var s in m_scripts)
            {
                if (s.IsPause) continue;
                if (s.IsRunning )
                {                    
                    var nodes = s.ViewNodes;
                    foreach(var n in nodes)
                    {
                        if (bIsFrameUpdated)
                        {
                            //var ln = n.SSLogicNode as UpdatableNode;
                            //if (ln!= null && ln.IsActive)
                            n.LogicUpdated();
                        }
                        if (n.IsTriggerStateChanged)
                        {
                            n.OnTriggerStateChanged();
                            n.SyncTriggerState();
                        }
                        //if (n.NeedViewInit()) n.ViewInit();
                        if (!n.Invalid && n.SSLogicNode.ViewValid)
                        {
#if __CSharpLua__
                            UpdatableNode ln = null;
                            if (n.SSLogicNode.IsUpdateNode())
                            {
                                ln = n.SSLogicNode as UpdatableNode;
#else
                            var ln = n.SSLogicNode as UpdatableNode;
                            if (ln != null)
                            {
#endif

                                if (n.LastLogicNodeActive != ln.IsActive)
                                {
                                    if (ln.IsActive)
                                    {
                                        n.OnViewActive();
                                    }
                                    else
                                    {
                                        n.OnViewInactive();
                                    }
                                }
                            }
                            n.Update(dt);

                            if (ln != null)
                            {
                                n.LastLogicNodeActive = ln.IsActive;
                            }

                        }


                    }
                }
            }
            m_lastFrameCount = m_frameCount;
        }


        /// <summary>
        /// 
        /// </summary>
        private List<StateScript> m_scripts = new List<StateScript>();
        private Dictionary<string,bool> m_scriptLoadedInfos = new Dictionary<string, bool>();
        private Dictionary<uint , StateScript> m_hashid2scripts = new Dictionary<uint, StateScript>();
        public List<StateScript> Scripts { get { return m_scripts; } }

        public bool IsScriptLoaded(string name)
        {
            bool res;
            if (m_scriptLoadedInfos.TryGetValue(name , out res))
            {
                return res;
            }
            return false;
        }

        public StateScript GetScriptByHashId(uint hashId)
        {
            StateScript res;
            if (m_hashid2scripts.TryGetValue(hashId ,out res))
            {
                return res;
            }
            return null;
        }

#if !REMOVE_OLD_SCRIPT_VAR
        public void SetScriptVar(uint scripthashId , uint varHashId , Union val)
        {
            StateScript script;
            if (m_hashid2scripts.TryGetValue(scripthashId , out script))
            {
                script.SetScriptVar(varHashId, val);
            }
#if DEBUG
            //Debug.LogFormat("StateScriptObject.SetScriptVar , 没有找到变量");
            if (StateScriptGlobal.Debuger != null) StateScriptGlobal.Debuger.Log("StateScriptObject.SetScriptVar , 没有找到变量");
#endif
        }

        public Union GetScriptVar(uint scripthashId, uint varHashId)
        {
            StateScript script;
            if (m_hashid2scripts.TryGetValue(scripthashId, out script))
            {
                return script.GetScriptVar(varHashId);
            }
#if DEBUG
            //Debug.LogFormat("StateScriptObject.GetScriptVar , 没有找到变量");
            if (StateScriptGlobal.Debuger != null) StateScriptGlobal.Debuger.Log("StateScriptObject.GetScriptVar , 没有找到变量");
#endif
            return default(Union);
        }
#endif

        /// <summary>
        /// 
        /// </summary>
        /// <param name="stateScript"></param>
        public void Add(StateScript stateScript)
        {
            m_scripts.Add(stateScript);
            m_scriptLoadedInfos[stateScript.ScriptName] = true;
        }


        /// <summary>
        /// 
        /// </summary>
        public void RunScript(bool updateASAP = false)
        {
            //RootScript.Run();
            foreach(var s in m_scripts)
            {
                if (s.IsRoot) s.Run();
            }
            m_isRunning = true;
            if (updateASAP)
            {
                FixedUpdate(0);
            }
        }

        public void RunScript<T>(bool updateASAP = false)
        {
            //RootScript.Run();
            foreach (var s in m_scripts)
            {
                if (s.IsRoot) s.Run<T>();
            }
            m_isRunning = true;
            if (updateASAP)
            {
                FixedUpdate(0);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public void StopScript()
        {
            //RootScript.Stop();
            foreach (var s in m_scripts)
            {
                if (s.IsRoot) s.Stop();
            }
            m_isRunning = false;
        }

        public void StopScriptASAP()
        {
            //if (RootScript != null)
            //{
            //    RootScript.StopASAP();
            //}
            foreach (var s in m_scripts)
            {
                if (s.IsRoot) s.StopASAP();
            }
            m_isRunning = false;
        }

        /// <summary>
        /// 
        /// </summary>
        public void ResetScript()
        {
            StopScript();
            //if (RootScript != null)
            //{
            //    RootScript.DoReset();
            //}
            foreach (var s in m_scripts)
            {
                if (s.IsRoot) s.DoReset();
            }
            RunScript();
            m_isRunning = true;
        }


        public void ResetOnly()
        {
            foreach (var s in m_scripts)
            {
                if (s.IsRoot) s.DoReset();
            }
        }
        /// <summary>
        /// for obj pool reset 
        /// </summary>
        public void Reset()
        {            
            StopScript();
            foreach (var s in m_scripts)
            {
                if (s.IsRoot) s.DoReset();
            }
            m_isRunning = false;
            BehavicAgent = null;
        }

        public void ReloadScript()
        {
            StopScript();
            m_scripts.Clear();
            LoadScript();
            __inited = false;
            InitScript();
            RunScript();
        }

        public void OnDisable()
        {
            //if (RootScript != null)
            //{
            //    RootScript.StopASAP();
            //}
            foreach (var s in m_scripts)
            {
                if (s.IsRoot) s.StopASAP();
            }
            m_isRunning = true;           
        }

        public T GetAgentComponent<T>() where T : class
        {
            return InstData as T;
        }

        public void Dispose()
        {

            foreach(var s in Scripts)
            {
                s.Dispose();
            }
#if !REMOVE_OLD_SCRIPT_VAR
            if (m_blackBoardVars != null)
            {
                m_blackBoardVars.Clear();
                m_blackBoardVars = null;
            }
            if (m_blackBoardTableVars != null)
            {
                m_blackBoardTableVars.Clear();
                m_blackBoardTableVars = null;
            }
#endif
            if (m_varGroups != null)
            {
                m_varGroups.Clear();
                m_varGroups = null;
            }

            Entity = null;
            BehavicAgent = null;
            InstData = null;
            RootScript = null;
        }

        //protected override void OnDestroy()
        //{
        //    base.OnDestroy();            
        //}


        public StateScriptEntity Entity { get; set; }

#if SS_USE_ECS
        public EcsEntity entity { get; set; }
#endif


#if UNITY_EDITOR

        //public int ID { get; internal set; }


        public static bool s_showAgentVars = false;
        //private Vector2 m_skillScrollPos;
        //private string m_selectScriptName;
        // UnityEngine.Vector2 _spos;

#endif
#if UNITY_EDITOR
        public void OnAgentGUI()
        {
            //if (RootScript == null) return;

            if (InstData != null)
            {
                //SelectedDebugScript.OnGUI();                
                InstData.OnGUI();
            }
        }
#endif

    }


}
