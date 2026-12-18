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
	[StateScriptAttribute(1023552254u)]
	public partial class VarFPList : StateScriptNode
	, ITriggerParam<List<Microsoft.MathLibs.Math.FP>>
	{

		public VarFPListData __VarFPListData { get { return m_sd as VarFPListData; } }

		public bool GetInParam_group(out string val)
		{
			val = default(string);

			bool res = false;
			if (__VarFPListData.Prm_group.IsValid())
			{
				res = GetInParam<string>(ref __VarFPListData.Prm_group ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __VarFPListData.Prm_group ,out tmp);
				if (res) { val = (string)tmp; return res;}

			}

			 {val = __VarFPListData._group;return true;}

		}

		public string GetInParam_group()
		{
			string res = default(string);
			GetInParam_group(out res);
			return res;
		}

		public bool GetInParam_value(out List<Microsoft.MathLibs.Math.FP> val)
		{
			val = default(List<Microsoft.MathLibs.Math.FP>);

			bool res = false;
			if (__VarFPListData.Prm_value.IsValid())
			{
				res = GetInParam<List<Microsoft.MathLibs.Math.FP>>(ref __VarFPListData.Prm_value ,out val);
				if (res) { return res;}

			}

			 {val = __VarFPListData._value;return true;}

		}

		public List<Microsoft.MathLibs.Math.FP> GetInParam_value()
		{
			List<Microsoft.MathLibs.Math.FP> res = default(List<Microsoft.MathLibs.Math.FP>);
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

				case 2312305:

					OnTriggerIn_Set(trigger);

					return;

			}

			base.ReceiveTriggerIn(inPortId , trigger);
		}

		public virtual void ProvideOutParam(uint iOutParamId , out List<Microsoft.MathLibs.Math.FP> res)
		{
			switch(iOutParamId)
			{

				case 350740036:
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