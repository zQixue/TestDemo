using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace com.buf.battlescriptx
{
    public class LuaStateScriptComponentHolder : MonoBehaviour
    {

        public string ScriptName;
        public string AgentName;
        public bool AutoRun;

        public static Action<GameObject , string, string, bool> OnCreateLuaStateScriptComponent;
        public static Action OnReloadStateScriptComponent;
        // Use this for initialization
        void Awake()
        {
            if (OnCreateLuaStateScriptComponent != null)
            {                
                OnCreateLuaStateScriptComponent(gameObject, ScriptName, AgentName, AutoRun);
            }
        }

    }
}
