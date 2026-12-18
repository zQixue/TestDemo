using System;
using System.Collections.Generic;
using System.Collections;
namespace com.buf.battlescriptx
{
	public class ObjectCreater : INodeCreater
	{
        public static Dictionary<uint, Type> Nodes;
        public static Dictionary<uint, Type> NodeDatas;
        public static Dictionary<string, Type> AgentDatas;
        public static Dictionary<int, Type> Agents;
        public ObjectCreater()
        {
            this.Init();
        }
        public void Init()
        {
            Nodes = new Dictionary<uint, Type>();
            NodeDatas = new Dictionary<uint, Type>();
            AgentDatas = new Dictionary<string, Type>();
            Agents = new Dictionary<int, Type>();
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                foreach (var t in assembly.GetTypes())
                {
                    if (t.IsSubclassOf(typeof(StateScriptNode)))
                    {
                        var attrs = t.GetCustomAttributes(typeof(StateScriptAttribute), false);
                        if (attrs != null && attrs.Length > 0)
                        {
                            var attr = (StateScriptAttribute)attrs[0];
                            Nodes[attr.uID] = t;
                        }
                    }
                    else if (t.IsSubclassOf(typeof(StateScriptNodeData)))
                    {
                        var attrs = t.GetCustomAttributes(typeof(StateScriptAttribute), false);
                        if (attrs != null && attrs.Length > 0)
                        {
                            var attr = (StateScriptAttribute)attrs[0];
                            NodeDatas[attr.uID] = t;
                        }
                    }
                    else if (t.IsSubclassOf(typeof(AgentData)))
                    {
                        var attrs = t.GetCustomAttributes(typeof(StateScriptAttribute), false);
                        if (attrs != null && attrs.Length > 0)
                        {
                            var attr = (StateScriptAttribute)attrs[0];
                            AgentDatas[attr.Name] = t;
                        }
                    }
                    else if (t.IsSubclassOf(typeof(AgentObjBase)))
                    {
                        var attrs = t.GetCustomAttributes(typeof(StateScriptAttribute), false);
                        if (attrs != null && attrs.Length > 0)
                        {
                            var attr = (StateScriptAttribute)attrs[0];
                            Agents[attr.ID] = t;
                        }
                    }
                }
            }
        }
	    public StateScriptNodeData CreateNodeData(uint objId)
        {
            if (NodeDatas.ContainsKey(objId))
            {
                return (StateScriptNodeData)Activator.CreateInstance(NodeDatas[objId]);
            }
            #if UNITY_EDITOR && !NO_LOG
				UnityEngine.Debug.LogError(string.Format("CreateNodeData, id == {0} , null", objId));
            #endif
            return null;
        }
        public StateScriptNode CreateNode(uint objId)
        {
            if (Nodes.ContainsKey(objId))
            {
                return (StateScriptNode)Activator.CreateInstance(Nodes[objId]);
            }
            #if UNITY_EDITOR && !NO_LOG
				UnityEngine.Debug.LogError(string.Format("CreateNode, id == {0} , null", objId));
            #endif
            return null;
        }
        public AgentData CreateAgent(string name)
        {
            if (AgentDatas.ContainsKey(name))
            {
                return (AgentData)Activator.CreateInstance(AgentDatas[name]);
            }
            #if UNITY_EDITOR && !NO_LOG
				UnityEngine.Debug.LogError(string.Format("CreateAgent, id == {0} , null", name));
            #endif
            return null;
        }

        public AgentObjBase CreateBehavicAgent(int id){return null;}
	}
}