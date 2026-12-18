using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace com.buf.battlescriptx
{
    public class AgentObjBase
    {
        public StateScriptObject m_SSO;//= new StateScriptObject();

        public virtual void SetField(uint fid)
        {
            
        }
        
		public virtual void PushVar(uint fid)
        {

        }
        
		public virtual void CallMethod(uint mid)
        {

        }
    }
}
