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
	[StateScriptAttribute(77280866u)]
	public partial class GetEntityPos : StateScriptNode
	, ITriggerParam<Fix64Vector2>
	{

		public GetEntityPosData __GetEntityPosData { get { return m_sd as GetEntityPosData; } }

		public bool GetInParam_EntityID(out ulong val)
		{
			val = default(ulong);

			bool res = false;
			if (__GetEntityPosData.Prm_EntityID.IsValid())
			{
				res = GetInParam<ulong>(ref __GetEntityPosData.Prm_EntityID ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __GetEntityPosData.Prm_EntityID ,out tmp);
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

			base.ReceiveTriggerIn(inPortId , trigger);
		}

		public virtual void ProvideOutParam(uint iOutParamId , out Fix64Vector2 res)
		{
			switch(iOutParamId)
			{

				case 9528695:
					res = ProvideOutParam_EntityPos();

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