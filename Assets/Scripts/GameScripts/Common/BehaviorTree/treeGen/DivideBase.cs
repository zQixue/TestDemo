using System;
using System.Collections.Generic;
using com.buf.battlescriptx;
#if __CSharpLua__
using Union = System.Object;
#endif
using BehaviorTree.Enum;
using Microsoft.MathLibs.Math;

namespace com.buf.battlescriptx
{
	[StateScriptAttribute(584266160u)]
	public partial class Divide : StateScriptNode
	, ITriggerParam<Union>
	{

		public DivideData __DivideData { get { return m_sd as DivideData; } }

		public bool GetInParam_a(out Union val)
		{
			val = default(Union);

			bool res = false;
			if (__DivideData.Prm_a.IsValid())
			{
				res = GetInParam<Union>(ref __DivideData.Prm_a ,out val);
				if (res) { return res;}

			}

			 {val = __DivideData._a;return true;}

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
			if (__DivideData.Prm_b.IsValid())
			{
				res = GetInParam<Union>(ref __DivideData.Prm_b ,out val);
				if (res) { return res;}

			}

			 {val = __DivideData._b;return true;}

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

				case 640099488:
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