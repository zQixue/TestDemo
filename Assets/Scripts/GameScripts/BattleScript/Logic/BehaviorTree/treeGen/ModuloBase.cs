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
	[StateScriptAttribute(1062004885u)]
	public partial class Modulo : StateScriptNode
	, ITriggerParam<Union>
	{

		public ModuloData __ModuloData { get { return m_sd as ModuloData; } }

		public bool GetInParam_a(out Union val)
		{
			val = default(Union);

			bool res = false;
			if (__ModuloData.Prm_a.IsValid())
			{
				res = GetInParam<Union>(ref __ModuloData.Prm_a ,out val);
				if (res) { return res;}

			}

			 {val = __ModuloData._a;return true;}

		}

		public Union GetInParam_a()
		{
			Union res = default(Union);
			GetInParam_a(out res);
			return res;
		}

		public bool GetInParam_b(out Union val)
		{
			val = default(Union);

			bool res = false;
			if (__ModuloData.Prm_b.IsValid())
			{
				res = GetInParam<Union>(ref __ModuloData.Prm_b ,out val);
				if (res) { return res;}

			}

			 {val = __ModuloData._b;return true;}

		}

		public Union GetInParam_b()
		{
			Union res = default(Union);
			GetInParam_b(out res);
			return res;
		}

		public override void ReceiveTriggerIn(uint inPortId , StateScriptNode trigger)
		{
			#if !IS_SERVER
            ViewValid = true;
			#endif

			base.ReceiveTriggerIn(inPortId , trigger);
		}

		public override void ProvideOutParam(uint iOutParamId , out Union res)
		{
			switch(iOutParamId)
			{

				case 643159892:
					{
						res = ProvideOutParam_result();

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