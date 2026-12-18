using System;
using System.Collections;
using System.Collections.Generic;
using com.buf.battlescriptx;
using BehaviorTree.Game;
namespace BehaviorTree.Game
{
    public class OVM
    {

        public static void SetField(AgentObjBase agent, uint fid)
        {
            agent.SetField(fid);
        }

        public static void PushVar(AgentObjBase agent, uint fid)
        {
            agent.PushVar(fid);
        }

        public static void CallMethod(AgentObjBase agent, uint mid)
        {
            agent.CallMethod(mid);
        }
    }
}