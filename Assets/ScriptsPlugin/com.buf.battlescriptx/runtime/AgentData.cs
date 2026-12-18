using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace com.buf.battlescriptx
{
    public abstract class AgentData //: MonoBehaviour
    {
        public abstract void SetDefault();
        public abstract void InitManual();
        public abstract void OnGUI();
    }
}
