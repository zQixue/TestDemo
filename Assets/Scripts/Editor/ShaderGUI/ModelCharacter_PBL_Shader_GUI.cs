using UnityEngine;
using UnityEditor;

internal class ModelCharacter_PBL_Shader_GUI : ShaderGUI
{
    MaterialProperty _Mode;
    static void SetKeyword(Material m, string keyword, bool state) {
        if(state) m.EnableKeyword(keyword);
        else m.DisableKeyword(keyword);
    }
    public void FindProperties(MaterialProperty[] props) {
        _Mode = FindProperty("_Mode", props);
    }
    void ModePopup(Material material) {
        var mode = _Mode.floatValue;
        mode = EditorGUILayout.Popup("用户自定义颜色", (int)mode, new string[]{"No","Yes" });
        if(EditorGUI.EndChangeCheck()) {
            if(mode == 1) material.EnableKeyword("CHANGE_COLOR");
            else material.DisableKeyword("CHANGE_COLOR");
            _Mode.floatValue = (float)mode;
        }
    }
    public override void OnGUI(MaterialEditor materialEditor, MaterialProperty[] props) {
        FindProperties(props);
        ShaderPropertiesGUI(materialEditor.target as Material);
        base.OnGUI(materialEditor, props);
    }
    public void ShaderPropertiesGUI(Material material) {
        EditorGUI.BeginChangeCheck();
        ModePopup(material);
    }
}