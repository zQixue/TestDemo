using System;
using System.Collections;
using System.Collections.Generic;
using com.buf.battlescriptx;

namespace BehaviorTree.Logic
{

    [StateScriptAttribute(1056409724)]
    public partial class EntityAgent : AgentObjBase
    {

        public int EntityID = 0 ;

        public BehaviorTree.Enum.EntityType EntityType = BehaviorTree.Enum.EntityType.None ;

        public int Param = 0 ;

        public override void SetField(uint fid)
        {

            switch(fid)
            {

                case 811238062 :
                {

                    var __val = OVMStack<int>.Pop();

                    this.EntityID = __val;

                    #if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                    if (DebugManager.CanSendLog()) DebugManager.Instance.SendLog(string.Format("OVM:设置变量{0}={1}","EntityID",__val));
                    #endif

                    break;
                }

                case 674704919 :
                {

                    var __val = (BehaviorTree.Enum.EntityType)OVMStack<int>.Pop();

                    this.EntityType = __val;

                    #if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                    if (DebugManager.CanSendLog()) DebugManager.Instance.SendLog(string.Format("OVM:设置变量{0}={1}","EntityType",__val));
                    #endif

                    break;
                }

                case 207775791 :
                {

                    var __val = OVMStack<int>.Pop();

                    this.Param = __val;

                    #if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                    if (DebugManager.CanSendLog()) DebugManager.Instance.SendLog(string.Format("OVM:设置变量{0}={1}","Param",__val));
                    #endif

                    break;
                }

            default:
                throw new Exception("SetField error !!! BehaviorTree.Logic.EntityAgent fid  !!!");
                break;
            }

        }

        public override void PushVar(uint fid)
        {

            switch(fid)
            {

                case 811238062 :
                {

                    var _val = this.EntityID;

                    OVMStack<int>.Push(_val);

                    #if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                    if (DebugManager.CanSendLog())
                    {
                        DebugManager.Instance.SendLog(string.Format("OVM: Agent变量压栈 {0}"  , "BehaviorTree.Logic.EntityAgent.EntityID"));
                    }
                    #endif
                    break;
                }

                case 674704919 :
                {

                    var _val = this.EntityType;

                    OVMStack<int>.Push((int)_val);

                    #if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                    if (DebugManager.CanSendLog())
                    {
                        DebugManager.Instance.SendLog(string.Format("OVM: Agent变量压栈 {0}"  , "BehaviorTree.Logic.EntityAgent.EntityType"));
                    }
                    #endif
                    break;
                }

                case 207775791 :
                {

                    var _val = this.Param;

                    OVMStack<int>.Push(_val);

                    #if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                    if (DebugManager.CanSendLog())
                    {
                        DebugManager.Instance.SendLog(string.Format("OVM: Agent变量压栈 {0}"  , "BehaviorTree.Logic.EntityAgent.Param"));
                    }
                    #endif
                    break;
                }

                default:
                    throw new Exception("PushVar error !!! set BehaviorTree.Logic.EntityAgent fid  !!!");
                    break;
            }

        }

        public override void CallMethod(uint mid)
        {
            switch(mid)
            {

                default:
                    break;
            }
        }
    }
}