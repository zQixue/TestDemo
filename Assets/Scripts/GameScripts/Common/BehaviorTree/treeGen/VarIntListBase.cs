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
	[StateScriptAttribute(90921239u)]
	public partial class VarIntList : StateScriptNode
	, ITriggerParam<List<int>>
	{

		public VarIntListData __VarIntListData { get { return m_sd as VarIntListData; } }

		public bool GetInParam_group(out string val)
		{
			val = default(string);

			bool res = false;
			if (__VarIntListData.Prm_group.IsValid())
			{
				res = GetInParam<string>(ref __VarIntListData.Prm_group ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __VarIntListData.Prm_group ,out tmp);
				if (res) { val = (string)tmp; return res;}

			}

			 {val = __VarIntListData._group;return true;}

		}

		public string GetInParam_group()
		{
			string res = default(string);
			GetInParam_group(out res);
			return res;
		}

		public bool GetInParam_value(out List<int> val)
		{
			val = default(List<int>);

			bool res = false;
			if (__VarIntListData.Prm_value.IsValid())
			{
				res = GetInParam<List<int>>(ref __VarIntListData.Prm_value ,out val);
				if (res) { return res;}

			}

			 {val = __VarIntListData._value;return true;}

		}

		public List<int> GetInParam_value()
		{
			List<int> res = default(List<int>);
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

				case 696771438:

					OnTriggerIn_Set(trigger);

					return;

			}

			base.ReceiveTriggerIn(inPortId , trigger);
		}

		public virtual void ProvideOutParam(uint iOutParamId , out List<int> res)
		{
			switch(iOutParamId)
			{

				case 718161310:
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