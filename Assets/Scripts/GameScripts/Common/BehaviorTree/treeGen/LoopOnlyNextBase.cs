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
	[StateScriptAttribute(964841787u)]
	public partial class LoopOnlyNext : StateScriptNode

	{

		public LoopOnlyNextData __LoopOnlyNextData { get { return m_sd as LoopOnlyNextData; } }

		public bool GetInParam_count(out int val)
		{
			val = default(int);

			bool res = false;
			if (__LoopOnlyNextData.Prm_count.IsValid())
			{
				res = GetInParam<int>(ref __LoopOnlyNextData.Prm_count ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __LoopOnlyNextData.Prm_count ,out tmp);
				if (res) { val = (int)tmp; return res;}

			}

			 {val = __LoopOnlyNextData._count;return true;}

		}

		public int GetInParam_count()
		{
			int res = default(int);
			GetInParam_count(out res);
			return res;
		}

		public override void ReceiveTriggerIn(uint inPortId , StateScriptNode trigger)
		{
			#if !IS_SERVER
            ViewValid = true;
			#endif

			switch(inPortId)
			{

				case 572188439:

					OnTriggerIn_In(trigger);

					return;

				case 456402296:

					OnTriggerIn_Next(trigger);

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