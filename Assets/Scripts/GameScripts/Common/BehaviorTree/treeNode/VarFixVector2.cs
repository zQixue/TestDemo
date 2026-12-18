using System;
using System.Collections.Generic;
using System.Collections;
using com.buf.battlescriptx;
using BehaviorTree.Enum;
using Microsoft.MathLibs.Math;
namespace BehaviorTree.Game
{
	public partial class VarFixVector2
	{

        public virtual void OnTriggerIn_Set(StateScriptNode trigger)
        {
        }
        public virtual Fix64Vector2 ProvideOutParam_Value()
        {
            return default(Fix64Vector2);
        }
	}
}