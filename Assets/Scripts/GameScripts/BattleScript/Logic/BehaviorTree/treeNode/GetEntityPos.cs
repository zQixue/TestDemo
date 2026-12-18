using System;
using System.Collections.Generic;
using System.Collections;
using com.buf.battlescriptx;
using BehaviorTree.Enum;
using Microsoft.MathLibs.Math;
namespace BehaviorTree.Game
{
	public partial class GetEntityPos
	{

        public virtual Fix64Vector2 ProvideOutParam_EntityPos()
        {
            return default(Fix64Vector2);
        }
	}
}