using System;
using System.Collections.Generic;
using System.Collections;
using com.buf.battlescriptx;
using BehaviorTree.Enum;
using Microsoft.MathLibs.Math;
namespace BehaviorTree.Game
{
	public partial class VarFPList
	{

        public virtual void OnTriggerIn_Set(StateScriptNode trigger)
        {
        }
        public virtual List<Microsoft.MathLibs.Math.FP> ProvideOutParam_Value()
        {
            return default(List<Microsoft.MathLibs.Math.FP>);
        }
	}
}