using System;
using System.Collections.Generic;
using com.buf.battlescriptx;
#if __CSharpLua__
using Union = System.Object;
#endif
using BehaviorTree.Enum;
using Microsoft.MathLibs.Math;

namespace com.buf.battlescriptx
{
	[StateScriptAttribute(419653167u)]
	public partial class FuncCondition : StateScriptNode

	{

		public FuncConditionData __FuncConditionData { get { return m_sd as FuncConditionData; } }

		public override void ReceiveTriggerIn(uint inPortId , StateScriptNode trigger)
		{
			#if !IS_SERVER
            ViewValid = true;
			#endif

			switch(inPortId)
			{

				case 571945093:

					OnTriggerIn_In(trigger);

					return;

			}

			base.ReceiveTriggerIn(inPortId , trigger);
		}

		public override void ProvideOutParam(uint iOutParamId , out Union res)
		{
			switch(iOutParamId)
			{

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