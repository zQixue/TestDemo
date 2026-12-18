using System;
using System.Collections.Generic;
using System.Collections;
using com.buf.battlescriptx;
using BehaviorTree.Enum;
using Microsoft.MathLibs.Math;
namespace BehaviorTree.Game
{
	public partial class ulongListRemove
	{

        public virtual void OnTriggerIn_In(StateScriptNode trigger)
        {
        }
        public virtual List<ulong> ProvideOutParam_outList()
        {
            return default(List<ulong>);
        }
	}
}