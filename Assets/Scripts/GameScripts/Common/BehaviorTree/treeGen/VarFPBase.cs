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
	[StateScriptAttribute(286024579u)]
	public partial class VarFP : StateScriptNode
	, ITriggerParam<Microsoft.MathLibs.Math.FP>
	{

		public VarFPData __VarFPData { get { return m_sd as VarFPData; } }

		public bool GetInParam_group(out string val)
		{
			val = default(string);

			bool res = false;
			if (__VarFPData.Prm_group.IsValid())
			{
				res = GetInParam<string>(ref __VarFPData.Prm_group ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __VarFPData.Prm_group ,out tmp);
				if (res) { val = (string)tmp; return res;}

			}

			 {val = __VarFPData._group;return true;}

		}

		public string GetInParam_group()
		{
			string res = default(string);
			GetInParam_group(out res);
			return res;
		}

		public bool GetInParam_value(out Microsoft.MathLibs.Math.FP val)
		{
			val = default(Microsoft.MathLibs.Math.FP);

			bool res = false;
			if (__VarFPData.Prm_value.IsValid())
			{
				res = GetInParam<Microsoft.MathLibs.Math.FP>(ref __VarFPData.Prm_value ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __VarFPData.Prm_value ,out tmp);
				if (res) { val = (Microsoft.MathLibs.Math.FP)tmp; return res;}

			}

			 {val = __VarFPData._value;return true;}

		}

		public Microsoft.MathLibs.Math.FP GetInParam_value()
		{
			Microsoft.MathLibs.Math.FP res = default(Microsoft.MathLibs.Math.FP);
			GetInParam_value(out res);
			return res;
		}

		public override void ReceiveTriggerIn(uint inPortId , StateScriptNode trigger)
		{
			#if !IS_SERVER
            ViewValid = true;
			#endif

			switch(inPortId)
			{

				case 503382797:

					OnTriggerIn_Set(trigger);

					return;

			}

			base.ReceiveTriggerIn(inPortId , trigger);
		}

		public virtual void ProvideOutParam(uint iOutParamId , out Microsoft.MathLibs.Math.FP res)
		{
			switch(iOutParamId)
			{

				case 119448883:
					res = ProvideOutParam_Value();

					return;

			}

			throw new Exception("ProvideOutParam id 没有定义，请检查导出数据");

		}

		public override void ProvideOutParam(uint iOutParamId , out Union res)
		{
			switch(iOutParamId)
			{

				case 119448883:
					{
						var resTmp = ProvideOutParam_Value();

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