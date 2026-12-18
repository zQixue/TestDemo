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
	[StateScriptAttribute(1025460816u)]
	public partial class VarInt2Fp : StateScriptNode
	, ITriggerParam<Microsoft.MathLibs.Math.FP>
	{

		public VarInt2FpData __VarInt2FpData { get { return m_sd as VarInt2FpData; } }

		public bool GetInParam_input(out int val)
		{
			val = default(int);

			bool res = false;
			if (__VarInt2FpData.Prm_input.IsValid())
			{
				res = GetInParam<int>(ref __VarInt2FpData.Prm_input ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __VarInt2FpData.Prm_input ,out tmp);
				if (res) { val = (int)tmp; return res;}

			}

			return res;
		}

		public int GetInParam_input()
		{
			int res = default(int);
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

		public virtual void ProvideOutParam(uint iOutParamId , out Microsoft.MathLibs.Math.FP res)
		{
			switch(iOutParamId)
			{

				case 118609219:
					res = ProvideOutParam_output();

					return;

			}

			throw new Exception("ProvideOutParam id 没有定义，请检查导出数据");

		}

		public override void ProvideOutParam(uint iOutParamId , out Union res)
		{
			switch(iOutParamId)
			{

				case 118609219:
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