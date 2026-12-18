using System;
using System.Collections.Generic;
using System.Collections;
using com.buf.battlescriptx;
#if __CSharpLua__
using Union = System.Object;
#endif
namespace BehaviorTree.Game
{
	public partial class AgentVarManager
	{
        public static void SetAgentVar(int iVarId , Union val , StateScriptNode node)
        {
            var agent = node.SSObject.InstData;
            SetAgentVar(iVarId,val,agent);
        }
	    public static void SetAgentVar(int iVarId , Union val , AgentData agent)
        {
            switch(iVarId)
            {
            }
            #if !NO_LOG
            if (StateScriptGlobal.Debuger != null) StateScriptGlobal.Debuger.LogError(string.Format("SetAgentVar, id == {0} , error", iVarId));
            #endif
        }
        public static Union GetAgentVar(int iVarId , Union val , StateScriptNode node)
        {
            var agent = node.SSObject.InstData;
            return GetAgentVar(iVarId,agent);
        }
        public static Union GetAgentVar(int iVarId, AgentData agent)
        {
            switch(iVarId)
            {
            }
            #if !NO_LOG
            if (StateScriptGlobal.Debuger != null) StateScriptGlobal.Debuger.LogError(string.Format("SetAgentVar, id == {0} , error", iVarId));
            #endif
            return (Union)0;
        }
        public static string GetAgentVarName(int iVarId, StateScriptNode node)
        {
            var agent = node.SSObject.InstData;
            switch(iVarId)
            {
            }
            #if !NO_LOG
            if (StateScriptGlobal.Debuger != null) StateScriptGlobal.Debuger.LogError(string.Format("GetAgentVarName, id == {0} , error", iVarId));
            #endif
            return "ERROR";
        }
	}
}