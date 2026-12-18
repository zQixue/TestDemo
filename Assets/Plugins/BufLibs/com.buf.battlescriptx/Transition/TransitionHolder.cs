#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using UnityEngine;
using UnityEditor;
using com.buf.battlescriptx.transition;
using pb = global::Google.Protobuf;
using UnityEngine.Networking;
using Google.Protobuf;

namespace com.buf.battlescriptx
{
    [Serializable]
    class BreakPointList
    {
        [SerializeField]
        public List<string> bps;
        [SerializeField]
        public bool isBreakPointActive;
        [SerializeField]
        public bool isFocusFrameMode;
    }
    //[InitializeOnLoad]
    public class TransitionHolder
    {
        static TransitionHolder _instance;
        private static bool m_started;

        public static bool IsTransitionOpened()
        {
            if (!(m_started && _instance != null)) return false;
            return true;
        }
        public static void Start()
        {
            if (m_started && _instance != null) return;            

            DebugManager.IsTransitionOpenedHandler = IsTransitionOpened;
            DebugManager.SendBlockStateHandler = SendBlockState;
            DebugManager.SendLogHandler = SendLog;
            DebugManager.SendErrorHandler = SendError;
            DebugManager.SendWarnningHandler = SendWarnning;
            DebugManager.SendActiveScriptStateHandler = SendActiveScriptState;
            DebugManager.TryReceiveEditorMessageHandler = TryReceiveEditorMessage;
            DebugManager.SendRuntimeClearHandler = SendRuntimeClear;

            _instance = new TransitionHolder();
            _instance.BuildUDP();
            m_started = true;
        }

        public static void TryReceiveEditorMessage()
        {
            if (!IsValid) return;
            _instance.ReceiveAndSolve();
        }

        public static bool IsValid { get { return _instance != null && m_started; } }

        // 必须与战斗编辑器（lib/Transition/Transport.dart）保持一致。
        // 使用 Windows 动态端口范围（49152-65535）之外的端口，
        // 避免浏览器等程序把该端口当作本地临时端口占用，导致编辑器监听失败。
        public static int portBase = 45100;

        private PackSolverMain m_packSolver;

        //sender
        private IPEndPoint m_senderTargetIpEndPoint;


        static int s_iid = 0;
        internal static int GetGlobalIncreaseId()
        {
            return s_iid++;
        }

        private UdpClient m_senderUdpClient;

        //receiver
        private IPEndPoint m_receiveIpEndPoint;
        private UdpClient m_receiveUdpClient;
        private byte[] receiveByte;
        private string receiveData = "";
        
        private void StartSession()
        {
            int IN_PORT = portBase + SSConfig.Instance.portGroup * 3 + 1;
            int OUT_PORT = portBase + SSConfig.Instance.portGroup * 3 + 2;
            m_senderTargetIpEndPoint = new IPEndPoint(IPAddress.Parse("127.0.0.1"), OUT_PORT);
            m_senderUdpClient = new UdpClient();
            m_receiveIpEndPoint = new IPEndPoint(IPAddress.Any, IN_PORT);
            m_receiveUdpClient = new UdpClient(m_receiveIpEndPoint.Port);
            Debug.LogFormat("战斗编辑器 营业中... [端口组:{0}]", SSConfig.Instance.portGroup);
        }
        protected void BuildUDP()
        {
            int IN_PORT = portBase + SSConfig.Instance.portGroup * 3 + 1;
            int OUT_PORT = portBase + SSConfig.Instance.portGroup * 3 + 2;

            if (PortHelper.IsPortInUse(IN_PORT , PortType.UDP)|| PortHelper.IsPortInUse(OUT_PORT, PortType.UDP))
            {
                Debug.LogFormat(String.Format("Port is in using！！！"));
                if (_instance != null)
                {
                    _instance.Clean();
                }
            }

            Application.runInBackground = true;
            Debug.LogFormat("transport to battleEditor start！！！");

            if (!m_started)
            {
                StartSession();
            }
            EditorApplication.update += LoomUpdate;
            //SceneView.onSceneGUIDelegate += SceneViewGuiUpdate;

            m_packSolver = new PackSolverMain();

            if (Application.isPlaying)
            {
                //从battleEditor获取断点信息
                var httpPort = portBase + SSConfig.Instance.portGroup * 3 + 0;
                UnityWebRequest webRequest = UnityWebRequest.Get(String.Format("http://127.0.0.1:{0}/bp", httpPort));
                webRequest.SendWebRequest();
                while (!webRequest.isDone&& !webRequest.isHttpError && !webRequest.isNetworkError)
                {
                    Thread.Sleep(16);
                }
                DebugManager.Instance.BreakPoints = new Dictionary<string, bool>();
                DebugManager.Instance.IsBreakPointActive = false;
                if (!webRequest.isHttpError && !webRequest.isNetworkError)
                {
                    Debug.Log(webRequest.downloadHandler.text);
                    var bpl = JsonUtility.FromJson<BreakPointList>(webRequest.downloadHandler.text);
                    DebugManager.Instance.IsBreakPointActive = bpl.isBreakPointActive;
                    DebugManager.Instance.IsFocusFrameMode = bpl.isFocusFrameMode;
                    if (bpl.bps != null && bpl.bps != null)
                    {
                        foreach (var bp in bpl.bps)
                        {
                            Debug.LogFormat("断点 {0}", bp);
                            DebugManager.Instance.BreakPoints[bp] = true;
                        }
                    }
                }
            }
        }

        private void OnBeforeAssemblyReload()
        {
            if (_instance != null)
            {
                _instance.Clean();
            }
        }

        public static int SelectTool = 0;
        private static GameObject s_goSelected;
        public static GameObject GoSelected { get { return s_goSelected; } set { s_goSelected = value; } }

        public bool m_lastIsPlaying = false;
        //private void SceneViewGuiUpdate(SceneView sceneView)
        //{
        //    //Debug.Log("SceneViewGuiUpdate");
        //    Handles.BeginGUI();
        //    GUILayout.BeginArea(new Rect(0, sceneView.position.height - 35, sceneView.position.width, 20));
        //    //string[] _Buttons = new string[] { "Tool 1", "Tool 2", "Tool 3" };
        //    //SelectTool = GUILayout.SelectionGrid(SelectTool, _Buttons, _Buttons.Length, EditorStyles.toolbarButton, GUILayout.Width(300));
        //    if (s_goSelected != Selection.activeGameObject && Selection.activeGameObject != null)
        //    {
        //        var oo = Selection.activeGameObject.GetComponent<BattlePusObject>();
        //        if (oo != null)
        //        {
        //            oo.DoSelected();
        //        }
        //    }
        //    s_goSelected = Selection.activeGameObject;

        //    //SendPlayingState(Application.isPlaying);

        //    GUILayout.Label("powered by battlePus level designer");
        //    GUILayout.EndArea();
        //    Handles.EndGUI();

        //}
        public static bool SendPlayingState(bool playing)
        {
            PlayingState st = new PlayingState();
            st.IsPlaying = playing;
            byte[] serializedBytes = new byte[st.CalculateSize()];
            {
                using (pb::CodedOutputStream pbstream = new pb::CodedOutputStream(serializedBytes))
                {
                    st.WriteTo(pbstream);
                    SendUDPData(OPackType.U2OPlayingState, serializedBytes);
                    //Debug.LogFormat("Send playing {0}", playing);
                }
            }
            return true;
        }

        public static void SendRuntimeClear()
        {
            SendUDPData(OPackType.U2ORuntimeClear, null);
        }


        private void ReceiveAndSolve()
        {
            while (m_receiveUdpClient != null && m_receiveUdpClient.Available > 0)
            {
                receiveByte = m_receiveUdpClient.Receive(ref m_receiveIpEndPoint);
                {
                    OPack pk = OPack.Parser.ParseFrom(receiveByte);//JsonUtility.FromJson<APack>(receiveData);

                    if (m_packSolver != null)
                    {
                        m_packSolver = new PackSolverMain();
                    }
                    if (m_packSolver != null)
                    {
                        m_packSolver.Process(pk);
                    }
                    else
                    {
                        Debug.LogFormat("can NOT find packSolver");
                    }
                }
            }
        }

        //private List<Action> _actions = new List<Action>();
        //public struct DelayedQueueItem
        //{
        //    public float time;
        //    public Action action;
        //}
        //private List<DelayedQueueItem> _delayed = new List<DelayedQueueItem>();

        //List<DelayedQueueItem> _currentDelayed = new List<DelayedQueueItem>();

        //public void QueueOnMainThread(Action action)
        //{
        //    QueueOnMainThread(action, 0f);
        //}
        //public void QueueOnMainThread(Action action, float time)
        //{
        //    if (time != 0)
        //    {
        //        if (this != null)
        //        {
        //            lock (this._delayed)
        //            {
        //                this._delayed.Add(new DelayedQueueItem { time = Time.time + time, action = action });
        //            }
        //        }
        //    }
        //    else
        //    {
        //        if (this != null)
        //        {
        //            lock (this._actions)
        //            {
        //                this._actions.Add(action);
        //            }
        //        }
        //    }
        //}
        List<Action> _currentActions = new List<Action>();
        public void LoomUpdate()
        {
            ReceiveAndSolve();

            if (Application.isPlaying)
            {
                m_enterdPlaying = true;
            }
            if (!Application.isPlaying && m_enterdPlaying)
            {
                m_enterdPlaying = false;
                SendRuntimeClear();
            }

            if (IsValid)
            {
                SendPlayingState(Application.isPlaying);
            }
        }


        static int pack_max_size = 8096;
        static byte[] splitBuffer = new byte[65535];
        static uint seqIndex = 0;

        public static void SendUDPData(OPackType tp, byte[] bytes)
        {
            if (!m_started || _instance == null) return;
            //sendByte = System.Text.Encoding.UTF8.GetBytes(tempData);
            if (_instance.m_senderUdpClient != null)
            {
                if (bytes == null || bytes.Length <= pack_max_size)
                {
                    OPack pk = new OPack();
                    pk.Type = tp;
                    if (bytes != null)
                    {
                        pk.Data = pb::ByteString.CopyFrom(bytes);
                    }
                    pk.Guid = seqIndex++;
                    byte[] serializedBytes = splitBuffer;//new byte[pk.CalculateSize()];
                    {

                        using (pb::CodedOutputStream pbstream = new pb::CodedOutputStream(serializedBytes))
                        {                            
                            pk.WriteTo(pbstream);
                            _instance.m_senderUdpClient.Send(serializedBytes, pk.CalculateSize(), _instance.m_senderTargetIpEndPoint);                            
                        }
                    }
                }
                else
                {
                    //分包发送
                    int iPackCount = (int)Math.Ceiling((float)bytes.Length / pack_max_size);
                    int iLeft = bytes.Length;
                    for (int i = 0; i < iPackCount; ++i)
                    {
                        OPack pk = new OPack();
                        pk.PackCount = (uint)iPackCount;
                        pk.PackIndex = (uint)i;
                        pk.Type = tp;
                        pk.Guid = seqIndex;

                        pk.Data = pb::ByteString.CopyFrom(bytes , i* pack_max_size, Math.Min(pack_max_size , iLeft));
                        iLeft -= pack_max_size;

                        byte[] serializedBytes = splitBuffer;// new byte[pk.CalculateSize()];
                        {
                            using (pb::CodedOutputStream pbstream = new pb::CodedOutputStream(serializedBytes))
                            {
                                pk.WriteTo(pbstream);
                                _instance.m_senderUdpClient.Send(serializedBytes, pk.CalculateSize(), _instance.m_senderTargetIpEndPoint);
                            }
                        }                        
                    }

                    seqIndex++;
                }


            }
        }

        private void Update()
        {
            if (!m_started) return;
        }



        //private bool m_cleand = false;
        private bool m_enterdPlaying;

        private void Clean()
        {

            if (!m_started) return;
            Debug.Log("transition close");
            //SendClear();
            //m_cleand = true;
            AssemblyReloadEvents.beforeAssemblyReload -= OnBeforeAssemblyReload;
            EditorApplication.update -= LoomUpdate;
            //SceneView.onSceneGUIDelegate -= SceneViewGuiUpdate;

            
            m_senderUdpClient.Close();
            m_senderUdpClient = null;

            m_receiveUdpClient.Close();
            m_receiveUdpClient = null;
            
        }
        //private void OnDisable()
        //{
        //    Clean();
        //}

        public static void Stop()
        {
            if (_instance != null)
            {
                _instance.Clean();
            }
            
            m_started = false;
        }

        //protected void OnApplicationQuit()
        //{
        //    Clean();
        //}


        public static bool SendBlockState(string bpKey)
        {
            DebugBlocked db = new DebugBlocked();
            db.IsBlocked = DebugManager.Instance.Stepping;
            db.BreakPointKey = bpKey;
            byte[] serializedBytes = new byte[db.CalculateSize()];
            {
                using (pb::CodedOutputStream pbstream = new pb::CodedOutputStream(serializedBytes))
                {
                    db.WriteTo(pbstream);
                    SendUDPData(OPackType.U2OStepBlocked, serializedBytes);
                }
            }
            return true;
        }

        
        public static bool SendLog(string message)
        {
            
            OLog db = new OLog();
            db.Type = OLogType.OltLog;
            db.Message = message;
            byte[] serializedBytes = new byte[db.CalculateSize()];
            {
                using (pb::CodedOutputStream pbstream = new pb::CodedOutputStream(serializedBytes))
                {
                    db.WriteTo(pbstream);
                    SendUDPData(OPackType.U2OLog, serializedBytes);
                }
            }
            return true;
        }

        public static bool SendWarnning(string message)
        {            
            OLog db = new OLog();
            db.Type = OLogType.OltWarnning;
            db.Message = message;
            byte[] serializedBytes = new byte[db.CalculateSize()];
            {
                using (pb::CodedOutputStream pbstream = new pb::CodedOutputStream(serializedBytes))
                {
                    db.WriteTo(pbstream);
                    SendUDPData(OPackType.U2OLog, serializedBytes);
                }
            }
            return true;
        }

        public static bool SendError(string message)
        {
            
            OLog db = new OLog();
            db.Type = OLogType.OltError;
            db.Message = message;
            byte[] serializedBytes = new byte[db.CalculateSize()];
            {
                using (pb::CodedOutputStream pbstream = new pb::CodedOutputStream(serializedBytes))
                {
                    db.WriteTo(pbstream);
                    SendUDPData(OPackType.U2OLog, serializedBytes);
                }
            }
            return true;
        }

        public static bool SendOPack(OPackType tp, IMessage msg)
        {
            byte[] serializedBytes = new byte[msg.CalculateSize()];
            {
                using (pb::CodedOutputStream pbstream = new pb::CodedOutputStream(serializedBytes))
                {
                    msg.WriteTo(pbstream);
                    //Debug.Log("send runtime state : " + serializedBytes.Length);
                    //m_senderUdpClient.Send(serializedBytes, serializedBytes.Length, m_senderTargetIpEndPoint);
                    SendUDPData(tp, serializedBytes);
                }
            }
            return true;
        }

        /// <summary>
        /// 检测并发送运行状态
        /// </summary>
        public static bool SendActiveScriptState()
        {
            if (!IsValid) return false;
            var focusScript = GlobalDefines.SelectedDebugScript;
            // if (focusScript != this) return false;
            //Debug.LogFormat("send name : {0}", ScriptName);
            ONodeStates nodes = new ONodeStates();
            nodes.TimelineTime = focusScript.TimelineTimeSinceStart;
            nodes.Id = focusScript.ScriptId; //ScriptName;
            //Debug.LogFormat("script name : {0}", nodes.scriptName);
            foreach (var pp in focusScript.Nodes)
            {
                var n = pp.Value;
                ONodeState ns = new ONodeState();
                //ns.TriggerCount = n.TriggerInCount;
                ns.Id = n.ID;
                ns.Flashing = n.Flash >= DebugManager.FlashTimeCounter;
                //ns.OutFlashing = n.OutFlash >= StateScriptManager.FlashTimeCounter;
                if (n.debugString != null)
                {
                    ns.DebugInfo = n.debugString;
                }
                
                foreach (var p in n.ParamInfos)
                {
                    if (p.Value.Length > 64)
                    {
                        ns.InParamValues[p.Key] = p.Value.Substring(0, 64);
                    }
                    else
                    {
                        ns.InParamValues[p.Key] = p.Value;
                    }
                }
#if __CSharpLua__
                if (n.IsUpdateNode())
                {
                    ns.IsActive = (n as UpdatableNode).IsActive;
                }
#else
                if (n is UpdatableNode)
                {
                    ns.IsActive = (n as UpdatableNode).IsActive;
                }
#endif
                nodes.Nodes.Add(ns);
            }

            foreach(var p in focusScript.PrtConnectionTriggerCount)
            {
                nodes.PrtTriggerCount[p.Key] = p.Value;
            }
            foreach (var p in focusScript.PrmConnectionTriggerCount)
            {
                nodes.PrmTriggerCount[p.Key] = p.Value;                
            }

            foreach (var p in focusScript.PrtConnectionFlash)
            {
                nodes.PrtFlashing[p.Key] = p.Value >= DebugManager.FlashTimeCounter;
            }

            foreach (var p in focusScript.PrmConnectionFlash)
            {
                nodes.PrmFlashing[p.Key] = p.Value >= DebugManager.FlashTimeCounter;
            }
            nodes.VarData = new VarData();
#if !REMOVE_OLD_SCRIPT_VAR
            //脚本变量
            foreach (var p in focusScript.GetScriptVars())
            {
                var varInfo = new VarInfo();
                varInfo.VarId = (int)p.Key;
                varInfo.Value = p.Value.ToString();
                nodes.VarData.ScriptVars.Add(varInfo);
            }
            //agent变量
            foreach (var p in focusScript.SSObject.GetBlackBoardVars())
            {
                var varInfo = new VarInfo();
                varInfo.VarId = (int)p.Key;
                varInfo.Value = p.Value.ToString();
                nodes.VarData.AgentVars.Add(varInfo);
            }
            //agent table 变量
            foreach (var p in focusScript.SSObject.GetBlackBoardTableVars())
            {
                var varInfo = new MapVarInfo();
                varInfo.VarId = (int)p.Key;
                //varInfo.Value = p.Value.ToString();
                var tbl = p.Value;
                foreach(var tp in tbl)
                {
                    VarPairInfo vpi = new VarPairInfo();
                    vpi.Key = tp.Key.ToString();
                    vpi.Value = tp.Value.ToString();
                    varInfo.Pairs.Add(vpi);
                }
                nodes.VarData.AgentMapVars.Add(varInfo);
                //nodes.VarData.ScriptVars.Add(varInfo);
            }
#endif
            Debug.Log("SelectedDebugScript = " + focusScript.SSObject.ID);
            byte[] serializedBytes = new byte[nodes.CalculateSize()];
            {
                using (pb::CodedOutputStream pbstream = new pb::CodedOutputStream(serializedBytes))
                {
                    nodes.WriteTo(pbstream);
                    //Debug.Log("send runtime state : " + serializedBytes.Length);
                    //m_senderUdpClient.Send(serializedBytes, serializedBytes.Length, m_senderTargetIpEndPoint);
                    SendUDPData(OPackType.U2ORuntimeState, serializedBytes);
                }
            }
            //SendUDPData(OPackType.U2ORuntimeState, serializedBytes);
            return true;
        }
    }
}
#endif

#if OU_TRANSITION
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace com.buf.battlescriptx
{
    [Serializable]
    class BreakPointList
    {
        [SerializeField]
        public List<string> bps;
        [SerializeField]
        public bool isBreakPointActive;
        [SerializeField]
        public bool isFocusFrameMode;
    }
    
    public class TransitionHolder
    {

        public static void Start()
        {
        }


        public static void TryReceiveEditorMessage()
        {
        }



        static int s_iid = 0;
        internal static int GetGlobalIncreaseId()
        {
            return s_iid++;
        }


        
        private void StartSession()
        {
        }
        protected void BuildUDP()
        {
        }

        private void OnBeforeAssemblyReload()
        {
        }



        public static bool SendPlayingState(bool playing)
        {

            return true;
        }

        public static void SendRuntimeClear()
        {
        }


        private void ReceiveAndSolve()
        {
        }

        public void LoomUpdate()
        {
        }



        public static void SendUDPData(object tp, byte[] bytes)
        {
        }

        private void Update()
        {
        }



        private void Clean()
        {

            
        }

        public static void Stop()
        {

        }


        public static bool SendBlockState(string bpKey)
        {

            return true;
        }

        
        public static bool SendLog(string message)
        {
            
 
            return true;
        }

        public static bool SendWarnning(string message)
        {            

            return true;
        }

        public static bool SendError(string message)
        {

            return true;
        }

        public static bool SendActiveScriptState()
        {
            return true;
        }
    }
}
#endif