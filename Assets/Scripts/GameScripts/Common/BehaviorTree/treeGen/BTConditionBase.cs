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
	[StateScriptAttribute(188909856u)]
	public partial class BTCondition : BehavicBase

	{

		public BTConditionData __BTConditionData { get { return m_sd as BTConditionData; } }

		public bool GetInParam_Input(out bool val)
		{
			val = default(bool);

			bool res = false;
			if (__BTConditionData.Prm_Input.IsValid())
			{
				res = GetInParam<bool>(ref __BTConditionData.Prm_Input ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __BTConditionData.Prm_Input ,out tmp);
				if (res) { val = (bool)tmp; return res;}

			}

			return res;
		}

		public bool GetInParam_Input()
		{
			bool res = default(bool);
			GetInParam_Input(out res);
			return res;
		}

		public override void ReceiveTriggerIn(uint inPortId , StateScriptNode trigger)
		{
			#if !IS_SERVER
            ViewValid = true;
			#endif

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