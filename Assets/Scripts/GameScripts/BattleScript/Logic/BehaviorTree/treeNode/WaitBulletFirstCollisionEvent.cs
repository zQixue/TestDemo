using System;
using System.Collections.Generic;
using System.Collections;
using com.buf.battlescriptx;
using BehaviorTree.Enum;
using Microsoft.MathLibs.Math;
namespace BehaviorTree.Game
{
	public partial class WaitBulletFirstCollisionEvent
	{

        public virtual void OnTriggerIn_In(StateScriptNode trigger)
        {
        }
        public virtual void OnTriggerIn_Stop(StateScriptNode trigger)
        {
        }
        public virtual int ProvideOutParam_MonsterEntityID()
        {
            return default(int);
        }
	}
}