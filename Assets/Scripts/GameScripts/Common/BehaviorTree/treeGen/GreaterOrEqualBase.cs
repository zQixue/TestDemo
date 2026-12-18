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
	[StateScriptAttribute(175323930u)]
	public partial class GreaterOrEqual : StateScriptNode
	, ITriggerParam<bool>
	{

		public GreaterOrEqualData __GreaterOrEqualData { get { return m_sd as GreaterOrEqualData; } }

		public bool GetInParam_a(out Union val)
		{
			val = default(Union);

			bool res = false;
			if (__GreaterOrEqualData.Prm_a.IsValid())
			{
				res = GetInParam<Union>(ref __GreaterOrEqualData.Prm_a ,out val);
				if (res) { return res;}

			}

			 {val = __GreaterOrEqualData._a;return true;}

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
			if (__GreaterOrEqualData.Prm_b.IsValid())
			{
				res = GetInParam<Union>(ref __GreaterOrEqualData.Prm_b ,out val);
				if (res) { return res;}

			}

			 {val = __GreaterOrEqualData._b;return true;}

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

		public virtual void ProvideOutParam(uint iOutParamId , out bool res)
		{
			switch(iOutParamId)
			{

				case 238767015:
					res = ProvideOutParam_result();

					return;

			}

			throw new Exception("ProvideOutParam id 没有定义，请检查导出数据");

		}

		public override void ProvideOutParam(uint iOutParamId , out Union res)
		{
			switch(iOutParamId)
			{

				case 238767015:
					{
						var resTmp = ProvideOutParam_result();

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