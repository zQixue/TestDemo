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
	[StateScriptAttribute(940161263u)]
	public partial class UnionCalc : StateScriptNode
	, ITriggerParam<Union>
	{

		public UnionCalcData __UnionCalcData { get { return m_sd as UnionCalcData; } }

		public bool GetInParam_ParamA(out Microsoft.MathLibs.Math.FP val)
		{
			val = default(Microsoft.MathLibs.Math.FP);

			bool res = false;
			if (__UnionCalcData.Prm_ParamA.IsValid())
			{
				res = GetInParam<Microsoft.MathLibs.Math.FP>(ref __UnionCalcData.Prm_ParamA ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __UnionCalcData.Prm_ParamA ,out tmp);
				if (res) { val = (Microsoft.MathLibs.Math.FP)tmp; return res;}

			}

			 {val = __UnionCalcData._ParamA;return true;}

		}

		public Microsoft.MathLibs.Math.FP GetInParam_ParamA()
		{
			Microsoft.MathLibs.Math.FP res = default(Microsoft.MathLibs.Math.FP);
			GetInParam_ParamA(out res);
			return res;
		}

		public bool GetInParam_ParamB(out Microsoft.MathLibs.Math.FP val)
		{
			val = default(Microsoft.MathLibs.Math.FP);

			bool res = false;
			if (__UnionCalcData.Prm_ParamB.IsValid())
			{
				res = GetInParam<Microsoft.MathLibs.Math.FP>(ref __UnionCalcData.Prm_ParamB ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __UnionCalcData.Prm_ParamB ,out tmp);
				if (res) { val = (Microsoft.MathLibs.Math.FP)tmp; return res;}

			}

			 {val = __UnionCalcData._ParamB;return true;}

		}

		public Microsoft.MathLibs.Math.FP GetInParam_ParamB()
		{
			Microsoft.MathLibs.Math.FP res = default(Microsoft.MathLibs.Math.FP);
			GetInParam_ParamB(out res);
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

				case 1069192312:
					{
						res = ProvideOutParam_Result();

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