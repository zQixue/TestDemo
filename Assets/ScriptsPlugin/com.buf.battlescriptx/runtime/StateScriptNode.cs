using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
#if __CSharpLua__
using Union = System.Object;
#endif
namespace com.buf.battlescriptx
{
    /// <summary>
    /// 
    /// </summary>
    public struct StateScriptNodeStaticInfo
    {
        public string name;
        public bool onlyLocalUpdate;
    }

#if !__CSharpLua__
    /// <summary>
    /// 
    /// </summary>
    public partial class StateScriptNode : ITriggerParam<Union> //: VarSyncer //, IBinSerializable
#else
    public partial class StateScriptNode
#endif
    {
        /// <summary>
        /// 
        /// </summary>
        public int ID { get; internal set; }

        //public string Group { get; set; }
#if !IS_SERVER
        public bool ViewValid { get; set; }
        public StateScriptViewNode ViewNode { get; set; }
#endif
        public StateScriptNodeData m_sd;
        //public void SetStaticData(StateScriptNodeData sd) { m_sd = sd; }
        //public void GetStaticData(StateScriptNodeData sd) { m_sd = sd; }
        public StateScriptNodeData StaticData { get { return m_sd; } set { m_sd = value; } }

        public AgentData InstData { get { return SSObject == null ? null : SSObject.InstData; } }
        //public GlobalVarsBase globalVars { get; internal set; }
        public StateScriptObject SSObject { get; internal set; }
        public int ModuleIdPrefix { get; internal set; }
        private StateScript m_ownerScript;


        public int TriggerStateCount { get; protected set; }
        public StateScript OwnerScript
        {
            get
            {
                return m_ownerScript;
            }
            set
            {
                m_ownerScript = value;
                //globalVars = m_ownerScript.SSComp.GlobarVars;
                if (m_ownerScript != null) SSObject = m_ownerScript.SSObject;
            }
        }
#if UNITY_EDITOR || OU_TRANSITION
        public bool IsReloaded { get; set; }
#endif
        ////TODO , delete
        //public StateScriptComponent GetSSComponent(Transform tr)
        //{            
        //    var ssc = tr.GetComponent<StateScriptComponent>();
        //    if (ssc != null) return ssc;
        //    if (tr.parent != null)
        //    {
        //        ssc = GetSSComponent(tr.parent);
        //        if (ssc != null) return ssc;
        //    }
        //    return null;
        //}

        //public virtual void SetCSData(CSData data)
        //{
        //}
        //public virtual CSData GetCSData() { return null; }

        /// <summary>
        /// 
        /// </summary>
        public virtual void Init()
        {
        }

        /// <summary>
        /// 节点直接作为显示节点
        /// </summary>
        public virtual void InitAsView()
        {
        }
        ///// <summary>
        ///// 脚本 所有 view 结点初始化后调用
        ///// </summary>
        //public virtual void InitAfterView()
        //{
        //}
        /// <summary>
        /// 
        /// </summary>
        public virtual void Reset()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual void OnStop()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual void OnActive()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual void OnInactive()
        {
        }

        


        //public ViewTriggerIn? RegViewTriggerIn;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="whoTrigger"></param>
        /// <param name="outIndex"></param>
        /// <param name="inIndex"></param>
        public virtual void ReceiveTriggerIn(uint inPortId, StateScriptNode trigger)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="stateScript"></param>
        public virtual void OnLoad(StateScript stateScript , int iLoadLevel)
        {

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="outIndex"></param>
        //TODO
        //public virtual void SendTriggerOut(int outIndex)
        //{
        //    SendTriggerOut(this, outIndex);

        //}

        public struct TriggerNodeInfo
        {
            public int NodeId;
            public int OutIndex;
        }
#if !__CSharpLua__
        public virtual bool ProvideOutParamForUnion(uint iOutParamId, out Union res)
        {
#if UNITY_EDITOR
            throw new Exception("ProvideOutParamForUnion id 没有定义，请检查导出数据 " + iOutParamId);
#else
            res = (Union)0; return false;
#endif
        }
#endif


        protected Dictionary<int, TriggerNodeInfo> m_inParamInfo;

        public void RegisterInParamInfo(int iNodeId , int iOutIndex , int iInIndex)
        {
            if (m_inParamInfo == null)
            {
                m_inParamInfo = new Dictionary<int, TriggerNodeInfo>();
            }
            if (m_inParamInfo.ContainsKey(iInIndex)) return;
            m_inParamInfo[iInIndex] = new TriggerNodeInfo() { NodeId = iNodeId, OutIndex = iOutIndex };
        }

        //public virtual bool GetModuleOutParamProvider(uint iNodeId, uint iInParamId, out InParam inParam)
        //{
        //    inParam = default(InParam);            
        //    return false;
        //}
        //public virtual bool GetModuleInParamProvider(ref InParam inParam , out InParam outRes , out StateScript module)
        //{
        //    outRes = default(InParam);
        //    module = null;
        //    return false;
        //}

        

        public virtual void SendTriggerOut(ref OutPort port)
        {
            port.TriggerOut(this, OwnerScript);
        }

        public virtual void CollectTriggerInInfo()
        {
            m_sd.CollectTriggerInInfo(this , OwnerScript);
        }


#if __CSharpLua__
        public virtual bool GetInParam(InParam prm , out object res)
        {
            //res = default(T);
#if UNITY_EDITOR || OU_TRANSITION
            //TriggerInCount += 1;
            Flash = DebugManager.FlashTimeCounter + DebugManager.FlashTime;
#endif
            return prm.Get(out res , this , OwnerScript);
        }


        public virtual bool GetInParam<T>(ref InParam prm, out T res)
        {
            throw new Exception("not supported in lua verion");
        }

#else
        public virtual bool GetInParam<T>(ref InParam prm , out T res)
        {
            //res = default(T);
#if UNITY_EDITOR
            //TriggerInCount += 1;
            Flash = DebugManager.FlashTimeCounter + DebugManager.FlashTime;
#endif
            return prm.Get(out res , this , OwnerScript);
        }

        public Union GetInParamValue(ref InParam iprm)
        {
            Union val = default(Union);
            bool res = false;
            if (iprm.IsValid())
            {
                res = GetInParam<Union>(ref iprm, out val);
                //if (res) { return res; }
            }
            return val;
            //return res;
        }
#endif

        //TODO
        //public void RegisterTriggerOutParam()
        //{
        //    //List<NodeTrigger> outs;
        //    //if (!m_sd.triggerOuts.TryGetValue(outIndex, out outs))
        //    //{
        //    //    return;
        //    //}

        //    foreach (var p in m_sd.triggerOuts)
        //    {
        //        var outs = p.Value;
        //        var outIndex = p.Key;
        //        int iCount = outs.Count;
        //        for (int i = 0; i < iCount; i++)
        //        {
        //            var aOut = outs[i];
        //            var nodeId = aOut.nodeId;
        //            var triggerIndex = aOut.triggerIndex;

        //            var node = OwnerScript.Nodes[nodeId];

        //            node.RegisterInParamInfo(ID, outIndex, triggerIndex);

        //        }
        //    }

        //}

        //TODO
        //        public virtual void SendTriggerOut(StateScriptNode whoTrigger, int outIndex)
        //        {
        //#if DEBUG
        //            //if (DEBUG_SCRIPT == null || DEBUG_SCRIPT == ParentStateScript.ScriptName)
        //            //{
        //            //    var str = string.Format("{3}: {2}+++++ trigger out = {0} script = {1} node = {4}", 0, ParentStateScript.ScriptName, GetRoom().FrameSinceGameStartup, GetNetId(), GetCSData().nodeTypeId, GetCSData().index);
        //            //    Debuger.LogError(str);
        //            //}
        //#endif

        //            List<NodeTrigger> outs;
        //            if (!m_sd.triggerOuts.TryGetValue(outIndex, out outs))
        //            {
        //                return;
        //            }
        //            int iCount = outs.Count;
        //            for (int i = 0; i < iCount; i++)
        //            {
        //                var aOut = outs[i];
        //                var nodeId = aOut.nodeId;
        //                var triggerIndex = aOut.triggerIndex;

        //                var node = OwnerScript.Nodes[nodeId];
        //#if UNITY_EDITOR
        //                node.TriggerInCount += 1;
        //                node.Flash = Time.realtimeSinceStartup + 0.26f;
        //#endif

        //                node.ReceiveTriggerIn(whoTrigger, outIndex, triggerIndex);

        //            }

        //        }

        //TODO
        //public bool GetInParam<T>(int iInIndex, out T p)
        //{
        //    p = default(T);
        //    TriggerNodeInfo paramInfo;
        //    if (!m_inParamInfo.TryGetValue(iInIndex, out paramInfo))
        //    {
        //        return false;
        //    }

        //    var trigger = OwnerScript.Nodes[paramInfo.NodeId];

        //    var funcer = trigger as ITriggerParam<T>;
        //    if (funcer == null) return false;
        //    p = funcer.GetParam(paramInfo.OutIndex);
        //    return true;
        //}

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="whoTrigger"></param>
        /// <param name="outIndex"></param>
        /// <param name="val"></param>
        //public virtual void SetParamOut<T>(StateScriptNode whoTrigger, int outIndex , T val)
        //{
        //    List<NodeTrigger> outs;
        //    if (!m_sd.triggerOuts.TryGetValue(outIndex, out outs))
        //    {
        //        return;
        //    }
        //    int iCount = outs.Count;
        //    for (int i = 0; i < iCount; i++)
        //    {
        //        var aOut = outs[i];
        //        var nodeId = aOut.nodeId;
        //        var triggerIndex = aOut.triggerIndex;
        //        var node = OwnerScript.Nodes[nodeId];
        //        node.SetParamIn<T>(whoTrigger, outIndex, triggerIndex, val);
        //    }
        //}

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="whoTrigger"></param>
        /// <param name="triggerIndex"></param>
        /// <param name="val"></param>
        //public virtual void SetParamIn<T>(StateScriptNode whoTrigger, int outIndex , int inIndex, T val)
        //{
        //    ITriggerParam<T> setter = this as ITriggerParam<T>;
        //    if (setter != null)
        //    {
        //        setter.SetParam(inIndex, val);
        //    }
        //    else
        //    {
        //        Debug.LogErrorFormat("传参错误!");
        //    }
        //}

#if UNITY_EDITOR || OU_TRANSITION
        public float Flash { get; set; }
        //移除
        //public float OutFlash { get; internal set; }
        //移除
        //public int TriggerInCount { get; internal set; }
        //param 调用后的值
        public Dictionary<uint, string> ParamInfos = new Dictionary<uint, string>();
        //param链接调用次数
        public Dictionary<uint, uint> PrmConnectionTriggerCount = new Dictionary<uint, uint>();
        //port链接调用次数
        public Dictionary<uint, uint> PrtConnectionTriggerCount = new Dictionary<uint, uint>();

        public string debugString;
        public void SetDebugString(string str)
        {
            debugString = str;
        } 
#endif

        public virtual void SetVarByName(string varName , float val)
        {

        }

        public virtual void ResetVars()
        {

        }


        public void ThrowException(string msg)
        {
            throw new Exception(String.Format("{2} , {0} node {1}", OwnerScript.ScriptName, ID , msg));
        }
        [Conditional("SSLOG")]
        public void SSLog(string msg)
        {
            if (StateScriptGlobal.Debuger != null) StateScriptGlobal.Debuger.Log(String.Format("{2} , {0} node {1}", OwnerScript.ScriptName, ID, msg));
        }
        public virtual void TryCreateViewNode()
        {

        }

        public virtual void RebindViewNodeData()
        {
        }

        public virtual void InitViewNode()
        {

        }

        public virtual void ProvideOutParam(uint iOutParamId, out Union res)
        {
            throw new NotImplementedException();
        }
#if __CSharpLua__
        public void ProvideOutParamVal(uint iOutParamId, out object res)
        {
            throw new NotImplementedException();
        }
#endif

        public virtual bool IsUpdateNode()
        {
            return false;
        }

        public virtual bool IsBehavicNode()
        {
            return false;
        }

        public virtual bool IsTimelineNode()
        {
            return false;
        }
#if UNITY_EDITOR
        public virtual void OnDebugUpdate()
        {

        }
#endif

        public virtual void Dispose()
        {
            OwnerScript = null;
            ViewNode = null;
            m_sd = null;
            SSObject = null;
        }
    }
}

