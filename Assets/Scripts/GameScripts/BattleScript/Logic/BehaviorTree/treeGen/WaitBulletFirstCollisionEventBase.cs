using System;
using System.Collections.Generic;
using com.buf.battlescriptx;
#if __CSharpLua__
using Union = System.Object;
#endif
using BehaviorTree.Enum;
using Microsoft.MathLibs.Math;

namespace BehaviorTree.Game
{
	[StateScriptAttribute(952448841u)]
	public partial class WaitBulletFirstCollisionEvent : UpdatableNode
	, ITriggerParam<int>
	{

		public WaitBulletFirstCollisionEventData __WaitBulletFirstCollisionEventData { get { return m_sd as WaitBulletFirstCollisionEventData; } }

		public override void ReceiveTriggerIn(uint inPortId , StateScriptNode trigger)
		{
			#if !IS_SERVER
            ViewValid = true;
			#endif

			switch(inPortId)
			{

				case 789328310:

					OnTriggerIn_In(trigger);

					return;

				case 1028679439:

					OnTriggerIn_Stop(trigger);

					return;

			}

			base.ReceiveTriggerIn(inPortId , trigger);
		}

		public virtual void ProvideOutParam(uint iOutParamId , out int res)
		{
			switch(iOutParamId)
			{

				case 3512285:
					res = ProvideOutParam_MonsterEntityID();

					return;

			}

			throw new Exception("ProvideOutParam id 没有定义，请检查导出数据");

		}

		public override void ProvideOutParam(uint iOutParamId , out Union res)
		{
			switch(iOutParamId)
			{

				case 3512285:
					{
						var resTmp = ProvideOutParam_MonsterEntityID();

						res = (Union)resTmp;
						return;
					}

				default:
					break;
			}
			base.ProvideOutParam(iOutParamId , out res);
		}

		public override void TryCreateViewNode()
		{

		}

		public override void RebindViewNodeData()
		{

		}

	}
}