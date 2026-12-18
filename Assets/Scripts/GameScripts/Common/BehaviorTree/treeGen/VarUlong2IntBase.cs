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
	[StateScriptAttribute(381991572u)]
	public partial class VarUlong2Int : StateScriptNode
	, ITriggerParam<int>
	{

		public VarUlong2IntData __VarUlong2IntData { get { return m_sd as VarUlong2IntData; } }

		public bool GetInParam_input(out ulong val)
		{
			val = default(ulong);

			bool res = false;
			if (__VarUlong2IntData.Prm_input.IsValid())
			{
				res = GetInParam<ulong>(ref __VarUlong2IntData.Prm_input ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __VarUlong2IntData.Prm_input ,out tmp);
				if (res) { val = (ulong)tmp; return res;}

			}

			return res;
		}

		public ulong GetInParam_input()
		{
			ulong res = default(ulong);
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

				case 880879070:
					res = ProvideOutParam_output();

					return;

			}

			throw new Exception("ProvideOutParam id 没有定义，请检查导出数据");

		}

		public override void ProvideOutParam(uint iOutParamId , out Union res)
		{
			switch(iOutParamId)
			{

				case 880879070:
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