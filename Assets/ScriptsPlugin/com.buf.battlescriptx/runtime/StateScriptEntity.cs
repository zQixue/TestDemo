using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace com.buf.battlescriptx
{
    public class StateScriptEntity
    {
        public int ID { get; set; }

        public int Tag { get; private set; }

        public void AddTag(int iTag)
        {
            var t = 1 << iTag;
            Tag = Tag | t;
        }

        public void RemoveTag(int iTag)
        {
            var t = ~(1 << iTag);
            Tag = Tag & t;
        }

        public StateScriptObject SSObject { get; set; }
        static int s_crtDynamicObjectCounter = 10000;
#if !IS_SERVER
        public object ViewData;
        public static Action<StateScriptEntity> CreateViewObjectCallback;
#endif
        public StateScriptEntity()
        {
            ID = s_crtDynamicObjectCounter++;            
        }

        public StateScriptEntity(int iId)
        {
            ID = iId;            
        }

        public override string ToString()
        {
            return string.Format("SSE({0})", ID);
        }
    }
}
