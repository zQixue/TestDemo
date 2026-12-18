using System;
using System.Collections.Generic;
using System.Collections;
using com.buf.battlescriptx;
using BehaviorTree.Enum;
using Microsoft.MathLibs.Math;
namespace com.buf.battlescriptx
{
	public partial class ParamCondition
	{

        public virtual Union ProvideOutParam_Result()
        {
            return default(Union);
        }
        public virtual float ProvideOutParam_Float()
        {
            return default(float);
        }
	}
}