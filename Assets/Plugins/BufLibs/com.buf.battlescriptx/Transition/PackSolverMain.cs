#if UNITY_EDITOR
using UnityEngine;
using System.Collections;
using com.buf.battlescriptx.transition;
using System;
using System.IO;
using UnityEditor;
using System.Collections.Generic;
using UnityEditor.SceneManagement;
#if USE_MAP_BUILDER
using MUF.MapBuilder;
using MUF.MapBuilder.Editor;
#endif
using pb = global::Google.Protobuf;



namespace com.buf.battlescriptx
{
    public class PackSolverMain 
    {
        public static string PREFABS_PATH = "Assets/Plugins/buf/com.buf.battlescriptx/Editor/prefabs";

        public void Process(OPack pk)
        {
#if USE_MAP_BUILDER
            //地编相关的协议处理,如果处理过，就直接return ,不继续执行
            if (PlotBuilderManager.Instance.Process(pk) == true)
                return;
#endif

            switch (pk.Type)
            {
                case OPackType.O2UFullObjects:
                    ObjInfos objs = ObjInfos.Parser.ParseFrom(pk.Data);
                    solve_O2UFullObjects(objs);
                    break;
                case OPackType.O2USigleObject:
                    ObjInfo obj = ObjInfo.Parser.ParseFrom(pk.Data);
                    solve_O2USigleObject(obj);
                    break;
                case OPackType.O2UDeleteObject:
                    SimpleNode n = SimpleNode.Parser.ParseFrom(pk.Data);
                    solve_O2UDeleteObject(n);
                    break;
                case OPackType.O2UReloadScript:
                    Debug.Log("reload script");
                    StateScriptReload();
                    break;
                case OPackType.O2URtrefreshNodeData:
                    //Debug.Log("reload script");
                    NodeDataRTRefresh nnd = NodeDataRTRefresh.Parser.ParseFrom(pk.Data);
                    StateScriptData.RuntimeRefreshNodeData(nnd.ScriptHashId, nnd.NodeIndex, nnd.Data.ToByteArray());
                    
                    break;
                case OPackType.O2URtrefreshScriptData:
                    //Debug.Log("reload script");
                    if (DebugManager.Instance.Stepping)
                    {
                        //中断状态，不允许更新脚本
                        return;
                    }
                    ScriptDataRTRefresh sd = ScriptDataRTRefresh.Parser.ParseFrom(pk.Data);
                    StateScriptData.RuntimeRefreshScriptData(sd.ScriptHashId, sd.Data.ToByteArray());

                    break;
                case OPackType.O2UStepForward:
                    if (Application.isPlaying)
                    {
                        DebugManager.Instance.GoForward = DebugManager.GFF_GO;
                    }
                    break;
                case OPackType.O2UStepForwardAndStop:
                    if (Application.isPlaying)
                    {
                        DebugManager.Instance.GoForward = DebugManager.GFF_GO_AND_STOP;
                    }
                    break;

                case OPackType.O2UStepMode:
                    if (Application.isPlaying)
                    {
                        DebugBlocked db = DebugBlocked.Parser.ParseFrom(pk.Data);
                        DebugManager.Instance.Stepping = db.IsBlocked;


                    }
                    break;

                case OPackType.O2URefreshFunction:
#if UNITY_EDITOR && USE_DYNAMIC_FUNC
                    if (Application.isPlaying)
                    {
                        RefreshFunction rf = RefreshFunction.Parser.ParseFrom(pk.Data);

                        SSDynamicRunner.Instance.ReloadFromFile(rf.Path);                        
                    }
#endif
                    break;
                case OPackType.O2UClearBreakPoints:
                    if (Application.isPlaying)
                    {
                        
                        if (DebugManager.Instance.BreakPoints != null)
                        {
                            DebugManager.Instance.BreakPoints.Clear();
                        }
                        DebugManager.Instance.GoForward = DebugManager.GFF_GO;

                    }
                    break;
                case OPackType.O2UAddBreakPoint:
                    if (Application.isPlaying)
                    {
                        BreakPoint bp = BreakPoint.Parser.ParseFrom(pk.Data);
                        if (DebugManager.Instance.BreakPoints != null)
                        {
                            Debug.LogFormat("断点 {0}", bp.BreakPointKey);
                            DebugManager.Instance.BreakPoints[bp.BreakPointKey] = true;
                        }
                    }
                    break;
                case OPackType.O2URemoveBreakPoint:
                    if (Application.isPlaying)
                    {
                        BreakPoint bp = BreakPoint.Parser.ParseFrom(pk.Data);
                        if (DebugManager.Instance.BreakPoints != null)
                        {
                            DebugManager.Instance.BreakPoints.Remove(bp.BreakPointKey);
                        }

                    }
                    break;
                case OPackType.O2UEnableBreakPoints:
                    if (Application.isPlaying)
                    {
                        DebugManager.Instance.IsBreakPointActive = true;
                    }
                    break;
                case OPackType.O2UDisableBreakPoints:
                    if (Application.isPlaying)
                    {
                        DebugManager.Instance.IsBreakPointActive = false;
                    }
                    break;

                case OPackType.O2UFocusFrameMode:
                    if (Application.isPlaying)
                    {
                        DebugManager.Instance.IsFocusFrameMode = true;
                    }
                    break;
                case OPackType.O2UExitFocusFrameMode:
                    if (Application.isPlaying)
                    {
                        DebugManager.Instance.IsFocusFrameMode = false;
                    }
                    break;

                case OPackType.O2UFrameStepMode:
                    if (Application.isPlaying)
                    {
                        DebugManager.Instance.BreakPoints["step_mode"] = true;
                    }
                    break;
                case OPackType.O2UExitFrameStepMode:
                    if (Application.isPlaying)
                    {
                        DebugManager.Instance.BreakPoints.Remove("step_mode");
                    }
                    break;

                case OPackType.O2URuntimeSetTime:
                    if (Application.isPlaying && GlobalDefines.SelectedDebugScript != null)
                    {
                        TimelineTime tt = TimelineTime.Parser.ParseFrom(pk.Data);
                        GlobalDefines.SelectedDebugScript.StopASAP();
                        GlobalDefines.SelectedDebugScript.DoReset();
                        GlobalDefines.SelectedDebugScript.Run();

                        GlobalDefines.SelectedDebugScript.TimelineTimeSinceStart = 0.0f;                        
                        while (GlobalDefines.SelectedDebugScript.TimelineTimeSinceStart <= tt.Time)
                        {
                            //StateScriptObject.SelectedDebugScript.Fixed
                            var oldTime = GlobalDefines.SelectedDebugScript.TimelineTimeSinceStart;
                            GlobalDefines.SelectedDebugScript.UpdateScript(0.033f);
                            if (oldTime == GlobalDefines.SelectedDebugScript.TimelineTimeSinceStart)
                            {                                
                                break;
                            }
                        }
                        if (GlobalDefines.SelectedDebugScript.TimelineTimeSinceStart > tt.Time)
                        {
                            GlobalDefines.SelectedDebugScript.TimelineTimeSinceStart = tt.Time;
                        }

                        TimelineTime db = new TimelineTime();
                        db.Time = GlobalDefines.SelectedDebugScript.TimelineTimeSinceStart;                        
                        byte[] serializedBytes = new byte[db.CalculateSize()];
                        {
                            using (pb::CodedOutputStream pbstream = new pb::CodedOutputStream(serializedBytes))
                            {
                                db.WriteTo(pbstream);
                                TransitionHolder.SendUDPData(OPackType.U2OResponceRuntimeSetTime, serializedBytes);
                            }
                        }

                        Debug.LogFormat("-------------------- focus time : {0}", GlobalDefines.SelectedDebugScript.TimelineTimeSinceStart);
                    }
                    break;
                case OPackType.O2UDebugInfos:
                    
                    DebugInfos di = DebugInfos.Parser.ParseFrom(pk.Data);
                    if (di.DebugScriptGuids.Count > 0)
                    {
                        var hash = di.DebugScriptGuids[0];

                        GlobalDefines.SelectedDebugScript = null;
                        if (GlobalDefines.SelectedDebugScript == null)
                        {
                            GlobalDefines.SelectedDebugScriptHash = hash;
                        }
                    }
                    else
                    {
                        GlobalDefines.SelectedDebugScript = null;
                        GlobalDefines.SelectedDebugScriptHash = 0;
                    }

                    break;
            }
        }

        /// <summary>
        /// 重新加载脚本
        /// </summary>
        void StateScriptReload()
        {
            //for c#
            {
                StateScriptDataStorage.ClearCache();
                var focusScript = GlobalDefines.SelectedDebugScript;
                StateScriptObject focusComp = null;
                String scriptName = "";
                var comps = GameObject.FindObjectsOfType<StateScriptComponent>();
                foreach (var comp in comps)
                {
                    if (comp.SSObject == null) continue;
                    foreach (var s in comp.SSObject.Scripts)
                    {
                        if (focusScript == s)
                        {
                            focusComp = comp.SSObject;
                            scriptName = s.ScriptName;
                            GlobalDefines.SelectedDebugScript = null;
                        }
                    }
                    comp.SSObject.ReloadScript();

                }
                if (focusComp != null)
                {
                    foreach (var s in focusComp.Scripts)
                    {
                        if (scriptName == s.ScriptName)
                        {
                            GlobalDefines.SelectedDebugScript = s;
                        }
                    }
                }

#if UNITY_EDITOR && USE_DYNAMIC_FUNC
                SSDynamicRunner.Instance.Reload();
#endif
            }
            //for lua
            {
                if (LuaStateScriptComponentHolder.OnReloadStateScriptComponent != null)
                {
                    LuaStateScriptComponentHolder.OnReloadStateScriptComponent();
                }
            }
        }

        /// <summary>
        /// 更新单个 object
        /// </summary>
        /// <param name="obj"></param>
        private void solve_O2UDeleteObject(SimpleNode obj)
        {
            BattlePusObject.s_lock = true;
            var root = GetOrCreate("level_root", null);
            var go = FindNodeByGuid(obj.Guid);
            if (go == null)
            {
                BattlePusObject.s_lock = false;
                return;
            }

            GameObject.DestroyImmediate(go);
            //Selection.activeGameObject = root.gameObject;
            SceneView.lastActiveSceneView.FrameSelected();
            EditorApplication.RepaintHierarchyWindow();
            UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            BattlePusObject.s_lock = false;
        }
        /// <summary>
        /// 更新单个 object
        /// </summary>
        /// <param name="obj"></param>
        private void solve_O2USigleObject(ObjInfo obj)
        {
            BattlePusObject.s_lock = true;
            var root = GetOrCreate("level_root" , null);
            var go = FindNodeByGuid(obj.Guid);
            if (go == null)
            {
                go = CreateNewObject(obj, root);
            }
            go.transform.position = new Vector3(obj.Position.X, obj.Position.Y, obj.Position.Z);
            if (obj.Rotation != null)
            {
                go.transform.rotation = Quaternion.Euler(new Vector3(obj.Rotation.X, obj.Rotation.Y, obj.Rotation.Z));
            }
            go.transform.hasChanged = false;
            //SceneView.RepaintAll();
            //EditorApplication.RepaintHierarchyWindow();

            EditorGUIUtility.PingObject(go);
            TransitionHolder.GoSelected = go;
            Selection.activeGameObject = go;
            SceneView.lastActiveSceneView.FrameSelected();
            EditorApplication.RepaintHierarchyWindow();
            UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            BattlePusObject.s_lock = false;

        }

        public Transform GetOrCreate(string goName, string guid)
        {
            var go = GameObject.Find(goName);
            if (go == null)
            {
                go = new GameObject(goName);
            }

            var ol = go.GetComponent<BattlePusLevel>();
            if (ol == null)
            {
                ol = go.AddComponent<BattlePusLevel>();
            }

            if (guid != null)
            { 
                ol.guid = guid;
            }

            go.tag = "EditorOnly";

            return go.transform;
        }

        public void ClearAll()
        {
            var root = GetOrCreate("level_root",null);
            for (var i = root.childCount - 1; i >= 0; --i)
            {
                var child = root.GetChild(i).gameObject;
                var oo = child.GetComponent<BattlePusObject>();
                oo.guid = null;
                GameObject.DestroyImmediate(child);
            }
        }

        public static Dictionary<string, GameObject> s_nodeMap = new Dictionary<string, GameObject>();
        public GameObject FindNodeByGuid(string guid)
        {
            if (s_nodeMap.Count <= 0)
            {
                var root = GetOrCreate("level_root",null);
                for (var i = root.childCount - 1; i >= 0; --i)
                {
                    var oo = root.GetChild(i).GetComponent<BattlePusObject>();
                    s_nodeMap[oo.guid] = oo.gameObject;
                }
            }

            GameObject res = null;
            if (s_nodeMap.TryGetValue(guid, out res))
            {
                return res;
            }
            return null;
        }
        /// <summary>
        /// 清除scene中所有object ，更新所有 object
        /// </summary>
        /// <param name="objs"></param>
        public void solve_O2UFullObjects(ObjInfos objs)
        {
            BattlePusObject.s_lock = true;
            ClearAll();
            var root = GetOrCreate("level_root", objs.Guid);
            var defaultPrefabPath = Path.Combine(PREFABS_PATH, "default.prefab");
            foreach (var obj in objs.Objs)
            {
                CreateNewObject(obj, root);
            }

            SceneView.RepaintAll();
            EditorApplication.RepaintHierarchyWindow();
            UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            BattlePusObject.s_lock = false;
        }

        private static Dictionary<string, string> s_prefabCache;
        private static void BuildPrefabCache()
        {
            s_prefabCache = new Dictionary<string, string>();
            var prefabs = AssetDatabase.FindAssets("t:GameObject");
            foreach(var guid in prefabs)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                //Debug.Log(path);
                if (path.EndsWith(".prefab"))
                {
                    var name = Path.GetFileNameWithoutExtension(path).ToLower();
                    s_prefabCache[name] = path;
                }
            }
        }

        public static void ForceBuildPrefabCache()
        {
            s_prefabCache = null;
            BuildPrefabCache();
        }


        public static void SetDebugSelectedScript(StateScriptComponent comp)
        {

            StateScriptDataStorage.ClearCache();
            var focusScript = GlobalDefines.SelectedDebugScript;
            StateScriptObject focusComp = null;
            var scriptName = "";
            if (comp.SSObject == null) return ;
            foreach (var s in comp.SSObject.Scripts)
            {
                if (focusScript == s)
                {
                    focusComp = comp.SSObject;
                    scriptName = s.ScriptName;
                    GlobalDefines.SelectedDebugScript = null;
                }
            }
            comp.SSObject.ReloadScript();

            
            if (focusComp != null)
            {
                foreach (var s in focusComp.Scripts)
                {
                    if (scriptName == s.ScriptName)
                    {
                        GlobalDefines.SelectedDebugScript = s;
                    }
                }
            }

#if UNITY_EDITOR && USE_DYNAMIC_FUNC
                SSDynamicRunner.Instance.Reload();
#endif


        }
        public static string GetPrefabPath(string prefabName)
        {
            if (s_prefabCache == null)
            {
                BuildPrefabCache();
            }

            string res = null;
            if (s_prefabCache.TryGetValue(prefabName.ToLower()+"_view", out res))
            {
                return res;
            }
            s_prefabCache.TryGetValue(prefabName.ToLower(), out res);
            return res;
        }

        public GameObject CreateNewObject(ObjInfo obj, Transform root)
        {
            var defaultPrefabPath = Path.Combine(PREFABS_PATH, "default.prefab");
            //Debug.Log(obj.Guid);
            var tpName = obj.Name;
            var prefabPath = Path.Combine(PREFABS_PATH, tpName + ".prefab");
            //Debug.Log(obj.Prefab);
            string spePrefab = "";
            if (obj.Prefab != null && obj.Prefab.Trim()!= "")
            {
                var specialPrefab = GetPrefabPath(obj.Prefab.Trim());
                if (specialPrefab != null)
                {
                    //Debug.Log(specialPrefab);
                    prefabPath = specialPrefab;
                    spePrefab = obj.Prefab.Trim();
                }
            }

            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null) prefab = AssetDatabase.LoadAssetAtPath<GameObject>(defaultPrefabPath);

            var go = GameObject.Instantiate(prefab, root);
            go.transform.position = new Vector3(obj.Position.X, obj.Position.Y, obj.Position.Z);
            if (obj.Rotation != null)
            {
                go.transform.rotation = Quaternion.Euler(new Vector3(obj.Rotation.X, obj.Rotation.Y, obj.Rotation.Z));
            }
            var oo = go.GetComponent<BattlePusObject>();
            if (oo == null)
            {
                oo = go.AddComponent<BattlePusObject>();
            }
            oo.guid = obj.Guid;
            go.name = obj.ShowName;
            oo.typeName = obj.Name;
            oo.showName = obj.ShowName;
            oo.editorX = obj.Ex;
            oo.editorY = obj.Ey;
            oo.prefab = spePrefab;

            var col = go.GetComponent<BoxCollider>();
            if (col != null && obj.BoxSize != null)
            {
                col.size = new Vector3(obj.BoxSize.X, obj.BoxSize.Y, obj.BoxSize.Z);
                oo.ObjInfoFromEditor = obj;
            }

            for (int i = 0; i < go.transform.childCount; i++)
            {
                go.transform.GetChild(i).hideFlags = HideFlags.HideInHierarchy | HideFlags.HideInInspector | HideFlags.NotEditable;
            }

            s_nodeMap[obj.Guid] = go;
            return go;
        }
    }
}

#endif
