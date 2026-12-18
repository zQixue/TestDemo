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
	[StateScriptAttribute(955170950u)]
	public partial class MonsterLinkCheck : StateScriptNode

	{

		public MonsterLinkCheckData __MonsterLinkCheckData { get { return m_sd as MonsterLinkCheckData; } }

		public bool GetInParam_LinkID(out int val)
		{
			val = default(int);

			bool res = false;
			if (__MonsterLinkCheckData.Prm_LinkID.IsValid())
			{
				res = GetInParam<int>(ref __MonsterLinkCheckData.Prm_LinkID ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __MonsterLinkCheckData.Prm_LinkID ,out tmp);
				if (res) { val = (int)tmp; return res;}

			}

			return res;
		}

		public int GetInParam_LinkID()
		{
			int res = default(int);
			GetInParam_LinkID(out res);
			return res;
		}

		public bool GetInParam_GroupID(out int val)
		{
			val = default(int);

			bool res = false;
			if (__MonsterLinkCheckData.Prm_GroupID.IsValid())
			{
				res = GetInParam<int>(ref __MonsterLinkCheckData.Prm_GroupID ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __MonsterLinkCheckData.Prm_GroupID ,out tmp);
				if (res) { val = (int)tmp; return res;}

			}

			return res;
		}

		public int GetInParam_GroupID()
		{
			int res = default(int);
			GetInParam_GroupID(out res);
			return res;
		}

		public override void ReceiveTriggerIn(uint inPortId , StateScriptNode trigger)
		{
			#if !IS_SERVER
            ViewValid = true;
			#endif

			switch(inPortId)
			{

				case 159129845:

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