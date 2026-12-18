#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

namespace com.buf.battlescriptx
{
    [CustomEditor(typeof(com.buf.battlescriptx.BattlePusLevel))]
    public class BattlePusLevelEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            var tgtComp = target as BattlePusLevel;
            EditorGUILayout.LabelField("关卡ID",tgtComp.guid);
            EditorGUILayout.LabelField("模板路径", tgtComp.templatePath);

        }
    }

}
#endif