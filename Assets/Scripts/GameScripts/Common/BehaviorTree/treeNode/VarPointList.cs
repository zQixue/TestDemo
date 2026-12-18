using System;
using System.Collections.Generic;
using System.Collections;
using com.buf.battlescriptx;
using BehaviorTree.Enum;
using Microsoft.MathLibs.Math;
namespace BehaviorTree.Game
{
	public partial class VarPointList
	{

        public virtual List<Fix64Vector2> ProvideOutParam_outPointList()
        {
            return default(List<Fix64Vector2>);
        }
	}
}