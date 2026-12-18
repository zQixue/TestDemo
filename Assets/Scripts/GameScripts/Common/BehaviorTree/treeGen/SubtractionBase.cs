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
	[StateScriptAttribute(515813394u)]
	public partial class Subtraction : StateScriptNode
	, ITriggerParam<Microsoft.MathLibs.Math.FP>
	{

		public SubtractionData __SubtractionData { get { return m_sd as SubtractionData; } }

		public bool GetInParam_a(out Microsoft.MathLibs.Math.FP val)
		{
			val = default(Microsoft.MathLibs.Math.FP);

			bool res = false;
			if (__SubtractionData.Prm_a.IsValid())
			{
				res = GetInParam<Microsoft.MathLibs.Math.FP>(ref __SubtractionData.Prm_a ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __SubtractionData.Prm_a ,out tmp);
				if (res) { val = (Microsoft.MathLibs.Math.FP)tmp; return res;}

			}

			 {val = __SubtractionData._a;return true;}

		}

		public Microsoft.MathLibs.Math.FP GetInParam_a()
		{
			Microsoft.MathLibs.Math.FP res = default(Microsoft.MathLibs.Math.FP);
			GetInParam_a(out res);
			return res;
		}

		public bool GetInParam_b(out Microsoft.MathLibs.Math.FP val)
		{
			val = default(Microsoft.MathLibs.Math.FP);

			bool res = false;
			if (__SubtractionData.Prm_b.IsValid())
			{
				res = GetInParam<Microsoft.MathLibs.Math.FP>(ref __SubtractionData.Prm_b ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __SubtractionData.Prm_b ,out tmp);
				if (res) { val = (Microsoft.MathLibs.Math.FP)tmp; return res;}

			}

			 {val = __SubtractionData._b;return true;}

		}

		public Microsoft.MathLibs.Math.FP GetInParam_b()
		{
			Microsoft.MathLibs.Math.FP res = default(Microsoft.MathLibs.Math.FP);
			GetInParam_b(out res);
			return res;
		}

		public override void ReceiveTriggerIn(uint inPortId , StateScriptNode trigger)
		{
			#if !IS_SERVER
            ViewValid = true;
			#endif

			base.ReceiveTriggerIn(inPortId , trigger);
		}

		public virtual void ProvideOutParam(uint iOutParamId , out Microsoft.MathLibs.Math.FP res)
		{
			switch(iOutParamId)
			{

				case 592546929:
					res = ProvideOutParam_result();

					return;

			}

			throw new Exception("ProvideOutParam id 没有定义，请检查导出数据");

		}

		public override void ProvideOutParam(uint iOutParamId , out Union res)
		{
			switch(iOutParamId)
			{

				case 592546929:
					{
						var resTmp = ProvideOutParam_result();

						res = (Union)resTmp;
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