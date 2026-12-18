using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace com.buf.battlescriptx
{
    public interface INodeCreater
    {
        StateScriptNodeData CreateNodeData(uint objId);
        StateScriptNode CreateNode(uint objId);
        AgentData CreateAgent(string name);
        AgentObjBase CreateBehavicAgent(int id);
    }
}
