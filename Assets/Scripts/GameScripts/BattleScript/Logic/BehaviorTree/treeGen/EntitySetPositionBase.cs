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
	[StateScriptAttribute(186373287u)]
	public partial class EntitySetPosition : StateScriptNode

	{

		public EntitySetPositionData __EntitySetPositionData { get { return m_sd as EntitySetPositionData; } }

		public bool GetInParam_PosX(out Microsoft.MathLibs.Math.FP val)
		{
			val = default(Microsoft.MathLibs.Math.FP);

			bool res = false;
			if (__EntitySetPositionData.Prm_PosX.IsValid())
			{
				res = GetInParam<Microsoft.MathLibs.Math.FP>(ref __EntitySetPositionData.Prm_PosX ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __EntitySetPositionData.Prm_PosX ,out tmp);
				if (res) { val = (Microsoft.MathLibs.Math.FP)tmp; return res;}

			}

			 {val = __EntitySetPositionData._PosX;return true;}

		}

		public Microsoft.MathLibs.Math.FP GetInParam_PosX()
		{
			Microsoft.MathLibs.Math.FP res = default(Microsoft.MathLibs.Math.FP);
			GetInParam_PosX(out res);
			return res;
		}

		public bool GetInParam_PosY(out Microsoft.MathLibs.Math.FP val)
		{
			val = default(Microsoft.MathLibs.Math.FP);

			bool res = false;
			if (__EntitySetPositionData.Prm_PosY.IsValid())
			{
				res = GetInParam<Microsoft.MathLibs.Math.FP>(ref __EntitySetPositionData.Prm_PosY ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __EntitySetPositionData.Prm_PosY ,out tmp);
				if (res) { val = (Microsoft.MathLibs.Math.FP)tmp; return res;}

			}

			 {val = __EntitySetPositionData._PosY;return true;}

		}

		public Microsoft.MathLibs.Math.FP GetInParam_PosY()
		{
			Microsoft.MathLibs.Math.FP res = default(Microsoft.MathLibs.Math.FP);
			GetInParam_PosY(out res);
			return res;
		}

		public bool GetInParam_EntityID(out ulong val)
		{
			val = default(ulong);

			bool res = false;
			if (__EntitySetPositionData.Prm_EntityID.IsValid())
			{
				res = GetInParam<ulong>(ref __EntitySetPositionData.Prm_EntityID ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __EntitySetPositionData.Prm_EntityID ,out tmp);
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

				case 317430404:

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