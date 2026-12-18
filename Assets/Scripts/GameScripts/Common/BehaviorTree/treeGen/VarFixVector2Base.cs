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
	[StateScriptAttribute(9011103u)]
	public partial class VarFixVector2 : StateScriptNode
	, ITriggerParam<Fix64Vector2>
	{

		public VarFixVector2Data __VarFixVector2Data { get { return m_sd as VarFixVector2Data; } }

		public bool GetInParam_valuex(out Microsoft.MathLibs.Math.FP val)
		{
			val = default(Microsoft.MathLibs.Math.FP);

			bool res = false;
			if (__VarFixVector2Data.Prm_valuex.IsValid())
			{
				res = GetInParam<Microsoft.MathLibs.Math.FP>(ref __VarFixVector2Data.Prm_valuex ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __VarFixVector2Data.Prm_valuex ,out tmp);
				if (res) { val = (Microsoft.MathLibs.Math.FP)tmp; return res;}

			}

			 {val = __VarFixVector2Data._valuex;return true;}

		}

		public Microsoft.MathLibs.Math.FP GetInParam_valuex()
		{
			Microsoft.MathLibs.Math.FP res = default(Microsoft.MathLibs.Math.FP);
			GetInParam_valuex(out res);
			return res;
		}

		public bool GetInParam_valuey(out Microsoft.MathLibs.Math.FP val)
		{
			val = default(Microsoft.MathLibs.Math.FP);

			bool res = false;
			if (__VarFixVector2Data.Prm_valuey.IsValid())
			{
				res = GetInParam<Microsoft.MathLibs.Math.FP>(ref __VarFixVector2Data.Prm_valuey ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __VarFixVector2Data.Prm_valuey ,out tmp);
				if (res) { val = (Microsoft.MathLibs.Math.FP)tmp; return res;}

			}

			 {val = __VarFixVector2Data._valuey;return true;}

		}

		public Microsoft.MathLibs.Math.FP GetInParam_valuey()
		{
			Microsoft.MathLibs.Math.FP res = default(Microsoft.MathLibs.Math.FP);
			GetInParam_valuey(out res);
			return res;
		}

		public override void ReceiveTriggerIn(uint inPortId , StateScriptNode trigger)
		{
			#if !IS_SERVER
            ViewValid = true;
			#endif

			switch(inPortId)
			{

				case 198638233:

					OnTriggerIn_Set(trigger);

					return;

			}

			base.ReceiveTriggerIn(inPortId , trigger);
		}

		public virtual void ProvideOutParam(uint iOutParamId , out Fix64Vector2 res)
		{
			switch(iOutParamId)
			{

				case 757119286:
					res = ProvideOutParam_Value();

					return;

			}

			throw new Exception("ProvideOutParam id 没有定义，请检查导出数据");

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