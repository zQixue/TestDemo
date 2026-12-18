#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
#if UNITY_EDITOR
using com.buf.battlescriptx.transition;
using pb = global::Google.Protobuf;
#endif

namespace com.buf.battlescriptx
{
    [CustomEditor(typeof(StateScriptComponent))]    
    public class StateScriptComponentEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
#if UNITY_EDITOR

            if (!Application.isPlaying)
            {
                base.OnInspectorGUI();
                return;
            }

            var tgtComp = target as StateScriptComponent;
            if (StateScriptComponent.AllTimeCount > 0)
            {
                EditorGUILayout.LabelField("平均耗时", (StateScriptComponent.AllTime / StateScriptComponent.AllTimeCount).ToString());
            }
            EditorGUILayout.LabelField("实时耗时", (StateScriptComponent.CurrentTime).ToString());

            if (tgtComp == null || tgtComp.SSObject == null)
            {
                return;
            }
            var tgt = tgtComp.SSObject;
            EditorGUILayout.LabelField("脚本名", tgt.ScriptName);
            if (tgt.Entity != null)
            {
                EditorGUILayout.LabelField("Entity Id", tgt.Entity.ID.ToString());
            }
            //EditorGUILayout.LabelField("数据类型", tgt.GlobalDataName);

            
            var scripts = tgt.Scripts;
            if (scripts != null)
            {
                EditorGUILayout.HelpBox("选择下列一个脚本，在UI中展示Debug信息", MessageType.Info);
                bool focusScript = false;
                foreach (var s in scripts)
                {
                    var selected = EditorGUILayout.Toggle(s.ScriptName, s == GlobalDefines.SelectedDebugScript ? true : false);
                    if (selected)
                    {
                        GlobalDefines.SelectedDebugScript = s;
                        GlobalDefines.SelectedDebugScriptHash = 0;
#if UNITY_EDITOR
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
#endif

                    }

                    if (GlobalDefines.SelectedDebugScript == s)
                    {
                        focusScript = true;                       
                    }
                }

                var closed = EditorGUILayout.Toggle("关闭 Debug", null == GlobalDefines.SelectedDebugScript ? true : false);
                if (closed)
                {
                    GlobalDefines.SelectedDebugScript = null;
                }

                if (StateScript.UIFocusNode != null)
                {
                    var sd = StateScript.UIFocusNode.StaticData;
                    if (sd != null)
                    {
                        EditorGUILayout.HelpBox("动态修改节点参数", MessageType.Info);
                        GUILayout.Label(string.Format("node {0}-{1}", StateScript.UIFocusNode.ID , StateScript.UIFocusNode.GetType().Name), "BoldLabel");
                        sd.OnInspectorGUI();
                        EditorGUILayout.LabelField("", GUI.skin.GetStyle("RectangleToolScaleTop"));
                        if (GUILayout.Button("关闭"))
                        {
                            StateScript.UIFocusNode = null;
                        }
                    }
                }

                else
                {
                    if (focusScript&& GlobalDefines.SelectedDebugScript!= null)
                    {
                        var s = GlobalDefines.SelectedDebugScript;
                        focusScript = true;
                        EditorGUILayout.HelpBox("如下当前脚本所有节点，可以动态修改参数", MessageType.Info);
                        EditorGUILayout.BeginHorizontal();
                        {
                            GUILayout.Label("查找");
                            EditorGUILayout.BeginHorizontal();
                            {
                                s.nodefilter = GUILayout.TextField(s.nodefilter, "SearchTextField");
                                GUILayout.Label("", "SearchCancelButtonEmpty");
                            }
                            EditorGUILayout.EndHorizontal();
                        }
                        EditorGUILayout.EndHorizontal();


                        foreach (var p in s.Nodes)
                        {
                            var n = p.Value;
                            var sd = n.StaticData;
                            if (sd == null) continue;
                            if (s.nodefilter != null)
                            {
                                bool bingo = false;
                                bingo |= sd.GetType().Name.ToLower().IndexOf(s.nodefilter.ToLower()) >= 0;
                                if (!bingo)
                                {
                                    var tmpId = -1;
                                    if (int.TryParse(s.nodefilter, out tmpId))
                                    {
                                        bingo |= n.ID == tmpId;
                                    }
                                }

                                if (!bingo) continue;
                            }
                            GUILayout.Label(string.Format("node {0}-{1}", n.ID , n.GetType().Name), "BoldLabel");
                            sd.OnInspectorGUI();
                            EditorGUILayout.LabelField("", GUI.skin.GetStyle("RectangleToolScaleTop"));
                        }
                    }
                }

            }
            EditorGUILayout.HelpBox("以下为黑板参数", MessageType.Info);
            tgt.OnAgentGUI();

            // if(GUILayout.Button("Debug"))
            // {
            //     PackSolverMain.SetDebugSelectedScript(tgtComp);
            // }
#else
                        base.OnInspectorGUI();
#endif
        }
    }
}
#endif
