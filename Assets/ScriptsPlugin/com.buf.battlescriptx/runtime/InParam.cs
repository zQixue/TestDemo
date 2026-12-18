using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;


namespace com.buf.battlescriptx
{
    public class InParam
    {
        public uint id;
        public int nodeId ;
        public uint paramId;

#if UNITY_EDITOR
        public bool isDynamic;
#endif

        public static InParam DefaultInParam()
        {
            InParam res = new InParam()
            {
                id = 0,
                nodeId = -1,
                paramId = 0,
            };
            return res;
        }

        public bool IsValid()
        {
            return nodeId >= 0;
        }
        public string getConnectionID(uint inNodeId , uint outNodeId, uint outPort)
        {
#if UNITY_EDITOR
            if (isDynamic)
            {
                return string.Format("{0}_D_{1}_{2}_{3}", inNodeId, id, outNodeId, outPort);
            }
#endif
            return string.Format("{0}_{1}_{2}_{3}", inNodeId, id, outNodeId, outPort);
        }
#if __CSharpLua__
        public bool Get(out object res, StateScriptNode triggerNode, StateScript script)
        {
            if (nodeId < 0)
            {
                res = null;
                return false;
            }
            var tgtId = (int)nodeId;
            if (triggerNode.ModuleIdPrefix > 0)
            {
                if (nodeId >= GlobalDefines.MODULE_NODE_ID_SHIFT_VALUE)
                {
                    tgtId = (triggerNode.ModuleIdPrefix << GlobalDefines.MODULE_NODE_ID_SHIFT_ALL) + (int)nodeId;
                }
                else
                {
                    tgtId = (triggerNode.ModuleIdPrefix << GlobalDefines.MODULE_NODE_ID_SHIFT) + (int)nodeId;
                }
            }

            StateScriptNode funcer = null;
            if (!script.Nodes.TryGetValue((int)tgtId, out funcer))
            {
                res = null;
                return false;
            }


            //var funcer = node;
            if (funcer != null)
            {
#if (UNITY_EDITOR ||OU_TRANSITION) && !SS_DISABLE_TRANSPORT

                var connectionId = getConnectionID((uint)triggerNode.ID, (uint)tgtId, paramId);
                var bpKey = string.Format("{0}_{1}_{2}", script.ScriptId, 3, connectionId);
                DebugManager.Instance.CheckBreakPointBlock(script, bpKey);
#endif
                funcer.ProvideOutParamVal(paramId, out res);

#if (UNITY_EDITOR ||OU_TRANSITION) && !SS_DISABLE_TRANSPORT
                var bpDoneKey = string.Format("{0}_{1}_{2}", script.ScriptId, 4, funcer.ID);
                DebugManager.Instance.CheckBreakPointBlock(script, bpDoneKey);
#endif

#if (UNITY_EDITOR ||OU_TRANSITION) && !SS_DISABLE_TRANSPORT
                //node.TriggerInCount += 1;
                funcer.OwnerScript.AddParamConnectionTriggerCount(connectionId);
                funcer.Flash = DebugManager.FlashTimeCounter + DebugManager.FlashTime;
                funcer.OwnerScript.FlashParamConnection(connectionId, DebugManager.FlashTimeCounter + DebugManager.FlashTime);
                if (res != null)
                {
                    //Debug.LogFormat("prm {0} = {1}", id, res.ToString());
                    triggerNode.ParamInfos[id] = res.ToString();
                }

#endif
                return true;
            }

            res = null;
            return false;
        }
#else
        public bool Get<T>(out T res ,StateScriptNode triggerNode , StateScript script)
        {
            if (nodeId <0)
            {
                //没有输入
                //查找module inparam
                //if (script.ModuleNode != null)
                //{
                //    InParam moduleParam;
                //    if (script.ModuleNode.GetModuleOutParamProvider((uint)triggerNode.ID , id , out moduleParam))
                //    {
                //        return moduleParam.Get<T>(out res, triggerNode, script.ParentScript);
                //    }
                //}
                
                //if (nodeId.)
                res = default(T);
                return false;
            }
            var tgtId = (int)nodeId;
            if (triggerNode.ModuleIdPrefix > 0)
            {
                if (nodeId >= GlobalDefines.MODULE_NODE_ID_SHIFT_VALUE)
                {
                    tgtId = (triggerNode.ModuleIdPrefix << GlobalDefines.MODULE_NODE_ID_SHIFT_ALL) + (int)nodeId;
                }
                else
                {
                    tgtId = (triggerNode.ModuleIdPrefix << GlobalDefines.MODULE_NODE_ID_SHIFT) + (int)nodeId;
                }
            }
            //var node = script.Nodes[tgtId];
            //if (node == null)
            //{
            //    res = default(T);
            //    return false;
            //}

            StateScriptNode node = null;
            if (!script.Nodes.TryGetValue((int)tgtId, out node))
            {
                res = default(T);
                return false;
            }            


            var funcer = node as ITriggerParam<T>;
            if (funcer != null)
            {
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                string connectionId = null;
                if (DebugManager.IsBattlePusTransitionOpened())
                {
                    connectionId = getConnectionID((uint)triggerNode.ID, (uint)tgtId, paramId);
                    var bpKey = string.Format("{0}_{1}_{2}", script.ScriptId, 3, connectionId);
                    DebugManager.Instance.CheckBreakPointBlock(script, bpKey);
                }
#endif
                funcer.ProvideOutParam(paramId, out res);

#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.IsBattlePusTransitionOpened())
                {
                    var bpDoneKey = string.Format("{0}_{1}_{2}", script.ScriptId, 4, node.ID);
                    DebugManager.Instance.CheckBreakPointBlock(script, bpDoneKey);
                }
#endif

#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.IsBattlePusTransitionOpened())
                {
                    //node.TriggerInCount += 1;
                    node.OwnerScript.AddParamConnectionTriggerCount(connectionId);
                    node.Flash = DebugManager.FlashTimeCounter + DebugManager.FlashTime;
                    node.OwnerScript.FlashParamConnection(connectionId, DebugManager.FlashTimeCounter + DebugManager.FlashTime);
                    if (res != null)
                    {
                        //Debug.LogFormat("prm {0} = {1}", id, res.ToString());
                        triggerNode.ParamInfos[id] = res.ToString();
                    }
                }
                
#endif
                return true;
            }     

            //if (node != null)
            //{
            //    //检查是否是module param
            //    InParam real;
            //    StateScript module;
            //    if (node.GetModuleInParamProvider(ref this , out real , out module))
            //    {
            //        return real.Get<T>(out res, triggerNode,module);
            //    }
            //}

            res = default(T);
            return false;
        }
#endif

        //        public bool GetUnion(out Union res, StateScript script)
        //        {
        //            if (nodeId < 0)
        //            {
        //                res = (Union)0;
        //                return false;
        //            }

        //            var node = script.Nodes[(int)nodeId];

        //            if (node != null)
        //            {
        //#if UNITY_EDITOR
        //                node.TriggerInCount += 1;
        //                node.Flash = StateScriptManager.FlashTimeCounter + StateScriptManager.FlashTime;
        //#endif
        //                return node.ProvideOutParamForUnion(paramId, out res);
        //                //return true;
        //            }

        //            res = (Union)0;
        //            return false;
        //        }

        public void Load(BinaryReader br)
        {
            id = br.ReadUInt32();
            
            nodeId = br.ReadInt32();
            if (nodeId >= 0)
            {
                paramId = br.ReadUInt32();                
            }
        }

        public static InParam Build(uint inId , int inNodeId,uint inParamId)
        {
            var p = new InParam();
            p.id = inId;
            p.nodeId = inNodeId;
            p.paramId = inParamId;
            return p; 
        }
    }
}
