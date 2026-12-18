using System;
using System.Collections.Generic;
using System.Collections;
using com.buf.battlescriptx;
using BehaviorTree.Enum;
using Microsoft.MathLibs.Math;
namespace BehaviorTree.Game
{
	public partial class Blocker
	{

        public virtual void OnTriggerIn_In(StateScriptNode trigger)
        {
        }
        public virtual void OnTriggerIn_Unblock(StateScriptNode trigger)
        {
        }
        public virtual bool ProvideOutParam_IsBlocked()
        {
            return default(bool);
        }
	}
}