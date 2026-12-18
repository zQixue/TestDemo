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
	[StateScriptAttribute(721536589u)]
	public partial class SubtractionInt : StateScriptNode
	, ITriggerParam<int>
	{

		public SubtractionIntData __SubtractionIntData { get { return m_sd as SubtractionIntData; } }

		public bool GetInParam_a(out int val)
		{
			val = default(int);

			bool res = false;
			if (__SubtractionIntData.Prm_a.IsValid())
			{
				res = GetInParam<int>(ref __SubtractionIntData.Prm_a ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __SubtractionIntData.Prm_a ,out tmp);
				if (res) { val = (int)tmp; return res;}

			}

			 {val = __SubtractionIntData._a;return true;}

		}

		public int GetInParam_a()
		{
			int res = default(int);
			GetInParam_a(out res);
			return res;
		}

		public bool GetInParam_b(out int val)
		{
			val = default(int);

			bool res = false;
			if (__SubtractionIntData.Prm_b.IsValid())
			{
				res = GetInParam<int>(ref __SubtractionIntData.Prm_b ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __SubtractionIntData.Prm_b ,out tmp);
				if (res) { val = (int)tmp; return res;}

			}

			 {val = __SubtractionIntData._b;return true;}

		}

		public int GetInParam_b()
		{
			int res = default(int);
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

		public virtual void ProvideOutParam(uint iOutParamId , out int res)
		{
			switch(iOutParamId)
			{

				case 119288419:
					res = ProvideOutParam_result();

					return;

			}

			throw new Exception("ProvideOutParam id 没有定义，请检查导出数据");

		}

		public override void ProvideOutParam(uint iOutParamId , out Union res)
		{
			switch(iOutParamId)
			{

				case 119288419:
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