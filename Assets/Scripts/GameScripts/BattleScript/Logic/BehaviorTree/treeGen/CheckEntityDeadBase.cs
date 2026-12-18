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
	[StateScriptAttribute(16178468u)]
	public partial class CheckEntityDead : StateScriptNode

	{

		public CheckEntityDeadData __CheckEntityDeadData { get { return m_sd as CheckEntityDeadData; } }

		public bool GetInParam_EntityID(out ulong val)
		{
			val = default(ulong);

			bool res = false;
			if (__CheckEntityDeadData.Prm_EntityID.IsValid())
			{
				res = GetInParam<ulong>(ref __CheckEntityDeadData.Prm_EntityID ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __CheckEntityDeadData.Prm_EntityID ,out tmp);
				if (res) { val = (ulong)tmp; return res;}

			}

			return res;
		}

		public ulong GetInParam_EntityID()
		{
			ulong res = default(ulong);
			GetInParam_EntityID(out res);
			return res;
		}

		public override void ReceiveTriggerIn(uint inPortId , StateScriptNode trigger)
		{
			#if !IS_SERVER
            ViewValid = true;
			#endif

			switch(inPortId)
			{

				case 236580475:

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