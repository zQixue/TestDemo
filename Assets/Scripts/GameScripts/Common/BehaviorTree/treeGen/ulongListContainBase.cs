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
	[StateScriptAttribute(150346749u)]
	public partial class ulongListContain : StateScriptNode

	{

		public ulongListContainData __ulongListContainData { get { return m_sd as ulongListContainData; } }

		public bool GetInParam_list(out List<ulong> val)
		{
			val = default(List<ulong>);

			bool res = false;
			if (__ulongListContainData.Prm_list.IsValid())
			{
				res = GetInParam<List<ulong>>(ref __ulongListContainData.Prm_list ,out val);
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
			if (__ulongListContainData.Prm_value.IsValid())
			{
				res = GetInParam<ulong>(ref __ulongListContainData.Prm_value ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __ulongListContainData.Prm_value ,out tmp);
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

				case 811772422:

					OnTriggerIn_In(trigger);

					return;

			}

			base.ReceiveTriggerIn(inPortId , trigger);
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