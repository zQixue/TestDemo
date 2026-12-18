using System;
using System.Collections.Generic;
using System.Collections;
using com.buf.battlescriptx;
using BehaviorTree.Enum;
using Microsoft.MathLibs.Math;
namespace BehaviorTree.Game
{
	public partial class VarFP
	{

        public virtual void OnTriggerIn_Set(StateScriptNode trigger)
        {
        }
        public virtual Microsoft.MathLibs.Math.FP ProvideOutParam_Value()
        {
            return default(Microsoft.MathLibs.Math.FP);
        }
	}
}