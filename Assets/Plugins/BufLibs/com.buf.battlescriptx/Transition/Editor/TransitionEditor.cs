#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace com.buf.battlescriptx
{
    class TransitionEditor :EditorWindow
    {
        //TransitionSetting m_setting;
        [MenuItem("Tools/战斗编辑器断点 editor模式")]
        public static void Initor()
        {            
            var window = EditorWindow.GetWindow<TransitionEditor>("战斗编辑器断点 editor模式");
            window.Show();
            //window.OpenTransition();
        }

        private void OnEnable()
        {
            Debug.Log("Transition editor enable");      
             
        }

        private void OnDisable()
        {
            Debug.Log("Transition editor disable");
            CloseTransition();
        }

        public void OpenTransition()
        {
            TransitionHolder.Start();
        }

        public void CloseTransition()
        {            
            TransitionHolder.Stop();
        }

        private void OnDestroy()
        {
            Debug.Log("Transition editor destroy");
        }
        
        private void Update()
        {
            if (TransitionHolder.IsValid)
            {
                TransitionHolder.SendPlayingState(Application.isPlaying);
            }            
        }
        private void OnGUI()
        {
            if (!TransitionHolder.IsValid)
            {
                Debug.Log("Transition editor first open transition");
                OpenTransition();
            }
            EditorGUILayout.LabelField("battleEditor started...");
            EditorGUILayout.LabelField(String.Format("战斗编辑器 运行中... [端口:{0}]",SSConfig.Instance.portGroup));

#if UNITY_EDITOR && USE_DYNAMIC_FUNC
            if (GUILayout.Button("编译函数"))
            {
                SSDynamicRunner.DoCompile();
            }
#endif
            //Handles.BeginGUI();
            //GUILayout.BeginArea(new Rect(0, sceneView.position.height - 35, sceneView.position.width, 20));
            ////string[] _Buttons = new string[] { "Tool 1", "Tool 2", "Tool 3" };
            ////SelectTool = GUILayout.SelectionGrid(SelectTool, _Buttons, _Buttons.Length, EditorStyles.toolbarButton, GUILayout.Width(300));
            //if (s_goSelected != Selection.activeGameObject && Selection.activeGameObject != null)
            //{
            //    var oo = Selection.activeGameObject.GetComponent<BattlePusObject>();
            //    if (oo != null)
            //    {
            //        oo.DoSelected();
            //    }
            //}
            //s_goSelected = Selection.activeGameObject;

            ////SendPlayingState(Application.isPlaying);

            //GUILayout.Label("powered by battlePus level designer");
            //GUILayout.EndArea();
            //Handles.EndGUI();
        }
    }
}
#endif
