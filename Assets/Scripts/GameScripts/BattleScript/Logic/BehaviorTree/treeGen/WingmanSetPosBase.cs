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
	[StateScriptAttribute(790748943u)]
	public partial class WingmanSetPos : StateScriptNode

	{

		public WingmanSetPosData __WingmanSetPosData { get { return m_sd as WingmanSetPosData; } }

		public bool GetInParam_Position(out Fix64Vector2 val)
		{
			val = default(Fix64Vector2);

			bool res = false;
			if (__WingmanSetPosData.Prm_Position.IsValid())
			{
				res = GetInParam<Fix64Vector2>(ref __WingmanSetPosData.Prm_Position ,out val);
				if (res) { return res;}

			}

			return res;
		}

		public Fix64Vector2 GetInParam_Position()
		{
			Fix64Vector2 res = default(Fix64Vector2);
			GetInParam_Position(out res);
			return res;
		}

		public override void ReceiveTriggerIn(uint inPortId , StateScriptNode trigger)
		{
			#if !IS_SERVER
            ViewValid = true;
			#endif

			switch(inPortId)
			{

				case 938779129:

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