using System;
using System.Collections.Generic;
using System.Collections;
using com.buf.battlescriptx;
using BehaviorTree.Enum;
using Microsoft.MathLibs.Math;
namespace BehaviorTree.Game
{
	public partial class Float
	{

        public virtual float ProvideOutParam_FloatOut()
        {
            return default(float);
        }
        public virtual Union ProvideOutParam_UnionOut()
        {
            return default(Union);
        }
	}
}