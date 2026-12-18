using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.buf.battlescriptx
{
    public class GlobalDefines
    {
        public static int MODULE_NODE_ID_SHIFT = 11;
        public static int MODULE_NODE_ID_SHIFT_VALUE = 1 << MODULE_NODE_ID_SHIFT;
        public static int MODULE_SHIFT = 5;
        public static int MODULE_NODE_ID_SHIFT_ALL = MODULE_SHIFT + MODULE_NODE_ID_SHIFT;

        //For debug
        public static StateScript SelectedDebugScript { get; set; }
        public static uint SelectedDebugScriptHash { get; set; }

        public static bool IsLuaDebuging = false;
#if OU_TRANSITION
        public static bool LuaStateScriptWithDebug = true;
#else
        public static bool LuaStateScriptWithDebug = false;
#endif
    }
}
