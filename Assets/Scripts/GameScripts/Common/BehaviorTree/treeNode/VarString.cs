using System;
using System.Collections.Generic;
using System.Collections;
using com.buf.battlescriptx;
using BehaviorTree.Enum;
using Microsoft.MathLibs.Math;
namespace BehaviorTree.Game
{
	public partial class VarString
	{

        public virtual void OnTriggerIn_Set(StateScriptNode trigger)
        {
        }
        public virtual string ProvideOutParam_Value()
        {
            return default(string);
        }
	}
}