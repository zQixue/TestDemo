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
	[StateScriptAttribute(888045954u)]
	public partial class ulongListAdd : StateScriptNode
	, ITriggerParam<List<ulong>>
	{

		public ulongListAddData __ulongListAddData { get { return m_sd as ulongListAddData; } }

		public bool GetInParam_list(out List<ulong> val)
		{
			val = default(List<ulong>);

			bool res = false;
			if (__ulongListAddData.Prm_list.IsValid())
			{
				res = GetInParam<List<ulong>>(ref __ulongListAddData.Prm_list ,out val);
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
			if (__ulongListAddData.Prm_value.IsValid())
			{
				res = GetInParam<ulong>(ref __ulongListAddData.Prm_value ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __ulongListAddData.Prm_value ,out tmp);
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

		public bool GetInParam_isDistinct(out bool val)
		{
			val = default(bool);

			bool res = false;
			if (__ulongListAddData.Prm_isDistinct.IsValid())
			{
				res = GetInParam<bool>(ref __ulongListAddData.Prm_isDistinct ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __ulongListAddData.Prm_isDistinct ,out tmp);
				if (res) { val = (bool)tmp; return res;}

			}

			 {val = __ulongListAddData._isDistinct;return true;}

		}

		public bool GetInParam_isDistinct()
		{
			bool res = default(bool);
			GetInParam_isDistinct(out res);
			return res;
		}

		public override void ReceiveTriggerIn(uint inPortId , StateScriptNode trigger)
		{
			#if !IS_SERVER
            ViewValid = true;
			#endif

			switch(inPortId)
			{

				case 397368079:

					OnTriggerIn_In(trigger);

					return;

			}

			base.ReceiveTriggerIn(inPortId , trigger);
		}

		public virtual void ProvideOutParam(uint iOutParamId , out List<ulong> res)
		{
			switch(iOutParamId)
			{

				case 33310360:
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