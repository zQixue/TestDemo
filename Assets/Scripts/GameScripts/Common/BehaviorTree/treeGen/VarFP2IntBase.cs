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
	[StateScriptAttribute(981740800u)]
	public partial class VarFP2Int : StateScriptNode
	, ITriggerParam<int>
	{

		public VarFP2IntData __VarFP2IntData { get { return m_sd as VarFP2IntData; } }

		public bool GetInParam_input(out Microsoft.MathLibs.Math.FP val)
		{
			val = default(Microsoft.MathLibs.Math.FP);

			bool res = false;
			if (__VarFP2IntData.Prm_input.IsValid())
			{
				res = GetInParam<Microsoft.MathLibs.Math.FP>(ref __VarFP2IntData.Prm_input ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __VarFP2IntData.Prm_input ,out tmp);
				if (res) { val = (Microsoft.MathLibs.Math.FP)tmp; return res;}

			}

			return res;
		}

		public Microsoft.MathLibs.Math.FP GetInParam_input()
		{
			Microsoft.MathLibs.Math.FP res = default(Microsoft.MathLibs.Math.FP);
			GetInParam_input(out res);
			return res;
		}

		public override void ReceiveTriggerIn(uint inPortId , StateScriptNode trigger)
		{
			#if !IS_SERVER
            ViewValid = true;
			#endif

			base.ReceiveTriggerIn(inPortId , trigger);
		}

		public virtual void ProvideOutParam(uint iOutParamId , out int res)
		{
			switch(iOutParamId)
			{

				case 845489790:
					res = ProvideOutParam_output();

					return;

			}

			throw new Exception("ProvideOutParam id 没有定义，请检查导出数据");

		}

		public override void ProvideOutParam(uint iOutParamId , out Union res)
		{
			switch(iOutParamId)
			{

				case 845489790:
					{
						var resTmp = ProvideOutParam_output();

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