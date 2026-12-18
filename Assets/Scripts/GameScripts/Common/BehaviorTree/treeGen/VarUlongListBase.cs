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
	[StateScriptAttribute(323423305u)]
	public partial class VarUlongList : StateScriptNode
	, ITriggerParam<List<ulong>>
	{

		public VarUlongListData __VarUlongListData { get { return m_sd as VarUlongListData; } }

		public bool GetInParam_group(out string val)
		{
			val = default(string);

			bool res = false;
			if (__VarUlongListData.Prm_group.IsValid())
			{
				res = GetInParam<string>(ref __VarUlongListData.Prm_group ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __VarUlongListData.Prm_group ,out tmp);
				if (res) { val = (string)tmp; return res;}

			}

			 {val = __VarUlongListData._group;return true;}

		}

		public string GetInParam_group()
		{
			string res = default(string);
			GetInParam_group(out res);
			return res;
		}

		public bool GetInParam_value(out List<ulong> val)
		{
			val = default(List<ulong>);

			bool res = false;
			if (__VarUlongListData.Prm_value.IsValid())
			{
				res = GetInParam<List<ulong>>(ref __VarUlongListData.Prm_value ,out val);
				if (res) { return res;}

			}

			return res;
		}

		public List<ulong> GetInParam_value()
		{
			List<ulong> res = default(List<ulong>);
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

				case 601764309:

					OnTriggerIn_Set(trigger);

					return;

			}

			base.ReceiveTriggerIn(inPortId , trigger);
		}

		public virtual void ProvideOutParam(uint iOutParamId , out List<ulong> res)
		{
			switch(iOutParamId)
			{

				case 361305744:
					res = ProvideOutParam_outList();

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