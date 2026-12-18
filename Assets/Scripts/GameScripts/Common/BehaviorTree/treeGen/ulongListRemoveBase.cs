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
	[StateScriptAttribute(89430190u)]
	public partial class ulongListRemove : StateScriptNode
	, ITriggerParam<List<ulong>>
	{

		public ulongListRemoveData __ulongListRemoveData { get { return m_sd as ulongListRemoveData; } }

		public bool GetInParam_list(out List<ulong> val)
		{
			val = default(List<ulong>);

			bool res = false;
			if (__ulongListRemoveData.Prm_list.IsValid())
			{
				res = GetInParam<List<ulong>>(ref __ulongListRemoveData.Prm_list ,out val);
				if (res) { return res;}

			}

			return res;
		}

		public List<ulong> GetInParam_list()
		{
			List<ulong> res = default(List<ulong>);
			GetInParam_list(out res);
			return res;
		}

		public bool GetInParam_value(out ulong val)
		{
			val = default(ulong);

			bool res = false;
			if (__ulongListRemoveData.Prm_value.IsValid())
			{
				res = GetInParam<ulong>(ref __ulongListRemoveData.Prm_value ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __ulongListRemoveData.Prm_value ,out tmp);
				if (res) { val = (ulong)tmp; return res;}

			}

			return res;
		}

		public ulong GetInParam_value()
		{
			ulong res = default(ulong);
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

				case 192128025:

					OnTriggerIn_In(trigger);

					return;

			}

			base.ReceiveTriggerIn(inPortId , trigger);
		}

		public virtual void ProvideOutParam(uint iOutParamId , out List<ulong> res)
		{
			switch(iOutParamId)
			{

				case 340395759:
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