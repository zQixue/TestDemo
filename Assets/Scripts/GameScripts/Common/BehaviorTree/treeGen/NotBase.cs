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
	[StateScriptAttribute(588818879u)]
	public partial class Not : StateScriptNode
	, ITriggerParam<bool>
	{

		public NotData __NotData { get { return m_sd as NotData; } }

		public bool GetInParam_Input(out bool val)
		{
			val = default(bool);

			bool res = false;
			if (__NotData.Prm_Input.IsValid())
			{
				res = GetInParam<bool>(ref __NotData.Prm_Input ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __NotData.Prm_Input ,out tmp);
				if (res) { val = (bool)tmp; return res;}

			}

			return res;
		}

		public bool GetInParam_Input()
		{
			bool res = default(bool);
			GetInParam_Input(out res);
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

				case 977888108:
					res = ProvideOutParam_Output();

					return;

			}

			throw new Exception("ProvideOutParam id 没有定义，请检查导出数据");

		}

		public override void ProvideOutParam(uint iOutParamId , out Union res)
		{
			switch(iOutParamId)
			{

				case 977888108:
					{
						var resTmp = ProvideOutParam_Output();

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