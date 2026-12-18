#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


using UnityEngine;

namespace com.buf.battlescriptx
{

    public class StateScriptComponent : MonoBehaviour //: FrameBehaviour<StateScriptObject>
    {
        public StateScriptObject SSObject;

        public static double AllTime { get; set; }
        public static double CurrentTime { get; set; }
        public static int AllTimeCount { get; set; }
    }

}
#endif