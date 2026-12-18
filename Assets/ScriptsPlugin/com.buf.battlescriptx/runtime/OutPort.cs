using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;


namespace com.buf.battlescriptx
{
    public delegate void TriggerInDelegate(StateScriptNode trigger);
    public struct ViewTriggerIn
    {
        public TriggerInDelegate action;
        public StateScriptNode trigger;
    }

    public struct OutPortLink
    {        
        public uint nodeId;
        public uint portId;

        public void Load(BinaryReader br)
        {            
            nodeId = br.ReadUInt32();
            portId = br.ReadUInt32();
        }
    }
    public class OutPort
    {
        public uint id;
        List<OutPortLink> links;
#if UNITY_EDITOR
        public bool isDynamic;
#endif

        public int GetOutLinkCount(StateScriptNode trigger,StateScript script)
        {
            var res = links == null ? 0 : links.Count;
            //if (script.DynamicPorts != null)
            //{
            //    OutPort port;
            //    var tgtId = (ulong)((uint)trigger.ID << 32) + id;
            //    uint interfaceId;
            //    if (script.OutPortModuleInterfaces.TryGetValue(tgtId, out interfaceId))
            //    {
            //        if (script.DynamicPorts.TryGetValue(interfaceId, out port))
            //        {
            //            res += port.links == null ? 0 : port.links.Count;
            //        }
            //    }
            //}
            return res;
        }

        public int GetInnnerOutLinkCount()
        {
            if (links == null) return 0;
            return links.Count;
        }

        public OutPortLink GetInnnerOutLink(int iIndex)
        {
            if (links == null)
            {
                throw new Exception(string.Format("OutPort.GetInnnerOutLinkt , links == null"));
            }
            if (iIndex >= links.Count || iIndex < 0)
            {
                throw new Exception(string.Format("OutPort.GetInnnerOutLinkt , out of range :{0}" , iIndex));
            }
            return links[iIndex];
        }

        public int GetOutLinkNodeId(StateScriptNode trigger, StateScript script , int iIndex)
        {
            var max = GetOutLinkCount(trigger, script);
            if (iIndex < 0 || iIndex >= max) return -1;
            var innerCount = GetInnnerOutLinkCount();

            if (iIndex < innerCount)
            {
                var lk = links[iIndex];
                return (int)lk.nodeId;
            }

            //if (script.DynamicPorts != null)
            //{
            //    OutPort port;
            //    var tgtId = (ulong)((uint)trigger.ID << 32) + id;
            //    uint interfaceId;
            //    if (script.OutPortModuleInterfaces.TryGetValue(tgtId, out interfaceId))
            //    {
            //        if (script.DynamicPorts.TryGetValue(interfaceId, out port))
            //        {
            //            return (int)port.links[iIndex - innerCount].nodeId;
            //        }
            //    }
            //}
            return -1;
            //if (links == null) return-1;

            //var lk = links[iIndex];

            //return (int)lk.nodeId;
        }

        public string getConnectionID(uint outNodeId , uint outPort , uint inNodeId , uint inPort)
        {
#if UNITY_EDITOR
            if (isDynamic)
            {
                return string.Format("{0}_D_{1}_{2}_{3}", outNodeId, id, inNodeId, inPort);
            }
#endif
            return string.Format("{0}_{1}_{2}_{3}", outNodeId, id, inNodeId, inPort);
        }

        public void TriggerOutIndex(StateScriptNode trigger, StateScript script , int iIndex)
        {
//#if !IS_SERVER
//            if (trigger.RegViewTriggerIn != null)
//            {
//                trigger.RegViewTriggerIn.Value.action(trigger.RegViewTriggerIn.Value.trigger);
//                trigger.RegViewTriggerIn = null;
//            }
//#endif

            var max = GetOutLinkCount(trigger, script);
            if (iIndex < 0 || iIndex >= max) return;
            var innerCount = GetInnnerOutLinkCount();
            //if (links == null) return;
#if UNITY_EDITOR
            //trigger.OutFlash = StateScriptManager.FlashTimeCounter + StateScriptManager.FlashTime;
#endif
            //if (iIndex < 0 || iIndex >= links.Count) return;
            //foreach (var lk in links)
            if (iIndex < innerCount)
            {
                var lk = links[iIndex];
                {
                    var node = GetTargetNode(trigger, script, lk.portId, lk.nodeId);//script.Nodes[(int)lk.nodeId];
                    if (node == null) return ;
#if (UNITY_EDITOR ||OU_TRANSITION) && !SS_DISABLE_TRANSPORT
                    string connectionId = null;
                    if (DebugManager.IsBattlePusTransitionOpened())
                    {
                        connectionId = getConnectionID((uint)trigger.ID, id, (uint)node.ID, lk.portId);
                        var bpKey = string.Format("{0}_{1}_{2}", script.ScriptId, 1, connectionId);
                        DebugManager.Instance.CheckBreakPointBlock(script, bpKey);
                    }
#endif


#if (UNITY_EDITOR || OU_TRANSITION )&& !SS_DISABLE_TRANSPORT
                    if (DebugManager.IsBattlePusTransitionOpened())
                    {
                        //node.TriggerInCount += 1;
                        node.OwnerScript.AddPortConnectionTriggerCount(connectionId);
                        node.Flash = DebugManager.FlashTimeCounter + DebugManager.FlashTime;
                        node.OwnerScript.FlashPortConnection(connectionId, DebugManager.FlashTimeCounter + DebugManager.FlashTime);
                    }
#endif
                    node.ReceiveTriggerIn(lk.portId, trigger);

#if (UNITY_EDITOR || OU_TRANSITION )&& !SS_DISABLE_TRANSPORT
                    if (DebugManager.IsBattlePusTransitionOpened())
                    {
                        var bpDoneKey = string.Format("{0}_{1}_{2}", script.ScriptId, 2, node.ID);
                        DebugManager.Instance.CheckBreakPointBlock(script, bpDoneKey);
                    }
#endif
                }
            }
            //else
            //{
            //    if (script.DynamicPorts != null)
            //    {
            //        OutPort port;
            //        var tgtId = (ulong)((uint)trigger.ID << 32) + id;
            //        uint interfaceId;
            //        if (script.OutPortModuleInterfaces.TryGetValue(tgtId, out interfaceId))
            //        {
            //            if (script.DynamicPorts.TryGetValue(interfaceId, out port))
            //            {
            //                //port.TriggerOut(trigger, script.ParentScript);
            //                port.TriggerOutIndex(trigger, script.ParentScript, iIndex - innerCount);

            //            }
            //        }
            //    }
            //}
        }

        StateScriptNode GetTargetNode(StateScriptNode trigger , StateScript script , uint inportId , uint nodeId)
        {
            if (trigger.ModuleIdPrefix <= 0)
            {
                StateScriptNode mNode = null;
                if (script.Nodes.TryGetValue((int)nodeId, out mNode))
                {
                    return mNode;
                }
                return null;
            }
            if (nodeId>= GlobalDefines.MODULE_NODE_ID_SHIFT_VALUE)
            {
                var mdNodeId = (trigger.ModuleIdPrefix << GlobalDefines.MODULE_NODE_ID_SHIFT_ALL) + (int)nodeId;
                StateScriptNode mNode = null;
                if (script.Nodes.TryGetValue(mdNodeId,out mNode))
                {
                    return mNode;
                }
                return null;
            }
            return script.Nodes[(trigger.ModuleIdPrefix << GlobalDefines.MODULE_NODE_ID_SHIFT) + (int)nodeId];
        }

        public void CollectTriggerInInfo(StateScriptNode trigger, StateScript script)
        {
            if (links != null)
            {
#if UNITY_EDITOR
                //trigger.OutFlash = StateScriptManager.FlashTimeCounter + StateScriptManager.FlashTime;
#endif
                if (script.SortUpdateNodeByID)
                {
                    if (links is { Count: > 1 })
                        links.Sort((a, b) => a.nodeId.CompareTo(b.nodeId));
                }
                
                foreach (var lk in links)
                {
                    var node = GetTargetNode(trigger, script, lk.portId, lk.nodeId);//script.Nodes[(int)lk.nodeId];
                    if (node == null || !(node is ITriggerInCollector)) continue;

                    (node as ITriggerInCollector).CollectTriggerInInfo(lk.portId, trigger);
                }
            }

        }

        public void TriggerOut(StateScriptNode trigger , StateScript script)
        {

//#if !IS_SERVER
//            if (trigger.RegViewTriggerIn != null)
//            {
//                trigger.RegViewTriggerIn.Value.action(trigger.RegViewTriggerIn.Value.trigger);
//                trigger.RegViewTriggerIn = null;
//            }
//#endif

            if (links != null)
            {
#if UNITY_EDITOR
                //trigger.OutFlash = StateScriptManager.FlashTimeCounter + StateScriptManager.FlashTime;
#endif
                foreach (var lk in links)
                {
                    var node = GetTargetNode(trigger, script, lk.portId, lk.nodeId);//script.Nodes[(int)lk.nodeId];
                    if (node == null) continue;
#if (UNITY_EDITOR||OU_TRANSITION) && !SS_DISABLE_TRANSPORT
                    string connectionId = null;
                    if (DebugManager.IsBattlePusTransitionOpened())
                    {
                        connectionId = getConnectionID((uint)trigger.ID, id, (uint)node.ID, lk.portId);
                        var bpKey = string.Format("{0}_{1}_{2}", script.ScriptId, 1, connectionId);
                        DebugManager.Instance.CheckBreakPointBlock(script, bpKey);
                    }
#endif


#if (UNITY_EDITOR || OU_TRANSITION) && !SS_DISABLE_TRANSPORT
                    if (DebugManager.IsBattlePusTransitionOpened())
                    {
                        //node.TriggerInCount += 1;
                        node.OwnerScript.AddPortConnectionTriggerCount(connectionId);
                        node.Flash = DebugManager.FlashTimeCounter + DebugManager.FlashTime;
                        node.OwnerScript.FlashPortConnection(connectionId, DebugManager.FlashTimeCounter + DebugManager.FlashTime);
                    }
#endif

                    node.ReceiveTriggerIn(lk.portId, trigger);

#if (UNITY_EDITOR|| OU_TRANSITION) && !SS_DISABLE_TRANSPORT
                    if (DebugManager.IsBattlePusTransitionOpened())
                    {
                        var bpDoneKey = string.Format("{0}_{1}_{2}", script.ScriptId, 2, node.ID);
                        DebugManager.Instance.CheckBreakPointBlock(script, bpDoneKey);
                    }
#endif
                }
            }

            //if (script.DynamicPorts != null)
            //{
            //    OutPort port;
            //    //从脚本 动态 interface 寻找
            //    //首先需要从结点和port获得interface id，key 是 结点id<<32 + OutPortId，指向唯一的interface id
            //    var tgtId = (ulong)((uint)trigger.ID << 32) + id;
            //    uint interfaceId;
            //    if (script.OutPortModuleInterfaces.TryGetValue(tgtId, out interfaceId))
            //    {
            //        //查找到 interface id
            //        //script.DynamicPorts 通过这个id查找port，port的key和interface id保持一致
            //        if (script.DynamicPorts.TryGetValue(interfaceId, out port))
            //        {
            //            //查找到 OutPort
            //            port.TriggerOut(trigger, script.ParentScript);
            //        }
            //    }
            //}
        }

        public void Load(BinaryReader br)
        {
            id = br.ReadUInt32();
            var count = br.ReadUInt32();
            if (count >0)
            {
                links = new List<OutPortLink>();
                for(int i = 0; i < count; ++i)
                {
                    OutPortLink link = new OutPortLink();
                    link.Load(br);
                    links.Add(link);
                }
            }
        }
    }
}
