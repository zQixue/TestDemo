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
	[StateScriptAttribute(749181613u)]
	public partial class InfiniteLoop : StateScriptNode

	{

		public InfiniteLoopData __InfiniteLoopData { get { return m_sd as InfiniteLoopData; } }

		public override void ReceiveTriggerIn(uint inPortId , StateScriptNode trigger)
		{
			#if !IS_SERVER
            ViewValid = true;
			#endif

			switch(inPortId)
			{

				case 841984252:

					OnTriggerIn_In(trigger);

					return;

				case 212945558:

					OnTriggerIn_Next(trigger);

					return;

				case 717564145:

					OnTriggerIn_Stop(trigger);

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