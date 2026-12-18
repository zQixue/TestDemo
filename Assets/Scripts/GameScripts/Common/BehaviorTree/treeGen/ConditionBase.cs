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
	[StateScriptAttribute(359418202u)]
	public partial class Condition : StateScriptNode

	{

		public ConditionData __ConditionData { get { return m_sd as ConditionData; } }

		public bool GetInParam_Condition(out bool val)
		{
			val = default(bool);

			bool res = false;
			if (__ConditionData.Prm_Condition.IsValid())
			{
				res = GetInParam<bool>(ref __ConditionData.Prm_Condition ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __ConditionData.Prm_Condition ,out tmp);
				if (res) { val = (bool)tmp; return res;}

			}

			return res;
		}

		public bool GetInParam_Condition()
		{
			bool res = default(bool);
			GetInParam_Condition(out res);
			return res;
		}

		public override void ReceiveTriggerIn(uint inPortId , StateScriptNode trigger)
		{
			#if !IS_SERVER
            ViewValid = true;
			#endif

			switch(inPortId)
			{

				case 362328972:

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