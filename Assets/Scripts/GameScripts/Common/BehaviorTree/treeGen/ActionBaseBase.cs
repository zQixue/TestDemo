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
	[StateScriptAttribute(133822071u)]
	public partial class ActionBase : UpdatableNode

	{

		public ActionBaseData __ActionBaseData { get { return m_sd as ActionBaseData; } }

		public bool GetInParam_RunCondition(out bool val)
		{
			val = default(bool);

			bool res = false;
			if (__ActionBaseData.Prm_RunCondition.IsValid())
			{
				res = GetInParam<bool>(ref __ActionBaseData.Prm_RunCondition ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __ActionBaseData.Prm_RunCondition ,out tmp);
				if (res) { val = (bool)tmp; return res;}

			}

			return res;
		}

		public bool GetInParam_RunCondition()
		{
			bool res = default(bool);
			GetInParam_RunCondition(out res);
			return res;
		}

		public bool GetInParam_StopContidion(out bool val)
		{
			val = default(bool);

			bool res = false;
			if (__ActionBaseData.Prm_StopContidion.IsValid())
			{
				res = GetInParam<bool>(ref __ActionBaseData.Prm_StopContidion ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __ActionBaseData.Prm_StopContidion ,out tmp);
				if (res) { val = (bool)tmp; return res;}

			}

			return res;
		}

		public bool GetInParam_StopContidion()
		{
			bool res = default(bool);
			GetInParam_StopContidion(out res);
			return res;
		}

		public override void ReceiveTriggerIn(uint inPortId , StateScriptNode trigger)
		{
			#if !IS_SERVER
            ViewValid = true;
			#endif

			switch(inPortId)
			{

				case 955358397:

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