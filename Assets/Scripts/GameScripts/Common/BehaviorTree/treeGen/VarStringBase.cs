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
	[StateScriptAttribute(1007495636u)]
	public partial class VarString : StateScriptNode
	, ITriggerParam<string>
	{

		public VarStringData __VarStringData { get { return m_sd as VarStringData; } }

		public bool GetInParam_group(out string val)
		{
			val = default(string);

			bool res = false;
			if (__VarStringData.Prm_group.IsValid())
			{
				res = GetInParam<string>(ref __VarStringData.Prm_group ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __VarStringData.Prm_group ,out tmp);
				if (res) { val = (string)tmp; return res;}

			}

			 {val = __VarStringData._group;return true;}

		}

		public string GetInParam_group()
		{
			string res = default(string);
			GetInParam_group(out res);
			return res;
		}

		public bool GetInParam_value(out string val)
		{
			val = default(string);

			bool res = false;
			if (__VarStringData.Prm_value.IsValid())
			{
				res = GetInParam<string>(ref __VarStringData.Prm_value ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __VarStringData.Prm_value ,out tmp);
				if (res) { val = (string)tmp; return res;}

			}

			 {val = __VarStringData._value;return true;}

		}

		public string GetInParam_value()
		{
			string res = default(string);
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

				case 603683928:

					OnTriggerIn_Set(trigger);

					return;

			}

			base.ReceiveTriggerIn(inPortId , trigger);
		}

		public virtual void ProvideOutParam(uint iOutParamId , out string res)
		{
			switch(iOutParamId)
			{

				case 119303600:
					res = ProvideOutParam_Value();

					return;

			}

			throw new Exception("ProvideOutParam id 没有定义，请检查导出数据");

		}

		public override void ProvideOutParam(uint iOutParamId , out Union res)
		{
			switch(iOutParamId)
			{

				case 119303600:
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