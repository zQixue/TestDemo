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
	[StateScriptAttribute(622558666u)]
	public partial class PetGenerateFlameColliderBox : UpdatableNode

	{

		public PetGenerateFlameColliderBoxData __PetGenerateFlameColliderBoxData { get { return m_sd as PetGenerateFlameColliderBoxData; } }

		public bool GetInParam_DamageCoefficient(out Microsoft.MathLibs.Math.FP val)
		{
			val = default(Microsoft.MathLibs.Math.FP);

			bool res = false;
			if (__PetGenerateFlameColliderBoxData.Prm_DamageCoefficient.IsValid())
			{
				res = GetInParam<Microsoft.MathLibs.Math.FP>(ref __PetGenerateFlameColliderBoxData.Prm_DamageCoefficient ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __PetGenerateFlameColliderBoxData.Prm_DamageCoefficient ,out tmp);
				if (res) { val = (Microsoft.MathLibs.Math.FP)tmp; return res;}

			}

			 {val = __PetGenerateFlameColliderBoxData._DamageCoefficient;return true;}

		}

		public Microsoft.MathLibs.Math.FP GetInParam_DamageCoefficient()
		{
			Microsoft.MathLibs.Math.FP res = default(Microsoft.MathLibs.Math.FP);
			GetInParam_DamageCoefficient(out res);
			return res;
		}

		public override void ReceiveTriggerIn(uint inPortId , StateScriptNode trigger)
		{
			#if !IS_SERVER
            ViewValid = true;
			#endif

			switch(inPortId)
			{

				case 998876645:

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