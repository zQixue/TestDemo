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
	[StateScriptAttribute(656383413u)]
	public partial class MultiWaiting : UpdatableNode

	{

		public MultiWaitingData __MultiWaitingData { get { return m_sd as MultiWaitingData; } }

		public bool GetInParam_times(out List<Microsoft.MathLibs.Math.FP> val)
		{
			val = default(List<Microsoft.MathLibs.Math.FP>);

			bool res = false;
			if (__MultiWaitingData.Prm_times.IsValid())
			{
				res = GetInParam<List<Microsoft.MathLibs.Math.FP>>(ref __MultiWaitingData.Prm_times ,out val);
				if (res) { return res;}

			}

			 {val = __MultiWaitingData._times;return true;}

		}

		public List<Microsoft.MathLibs.Math.FP> GetInParam_times()
		{
			List<Microsoft.MathLibs.Math.FP> res = default(List<Microsoft.MathLibs.Math.FP>);
			GetInParam_times(out res);
			return res;
		}

		public override void ReceiveTriggerIn(uint inPortId , StateScriptNode trigger)
		{
			#if !IS_SERVER
            ViewValid = true;
			#endif

			switch(inPortId)
			{

				case 959795013:

					OnTriggerIn_In(trigger);

					return;

				case 74875549:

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