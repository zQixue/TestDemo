using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.buf.battlescriptx
{
    public interface ITriggerInCollector
    {
        void CollectTriggerInInfo(uint iPort, com.buf.battlescriptx.StateScriptNode trigger);
    }
}
