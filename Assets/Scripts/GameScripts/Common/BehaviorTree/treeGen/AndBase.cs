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
	[StateScriptAttribute(85347451u)]
	public partial class And : StateScriptNode
	, ITriggerParam<bool>
	{

		public AndData __AndData { get { return m_sd as AndData; } }

		public bool GetInParam_Input1(out bool val)
		{
			val = default(bool);

			bool res = false;
			if (__AndData.Prm_Input1.IsValid())
			{
				res = GetInParam<bool>(ref __AndData.Prm_Input1 ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __AndData.Prm_Input1 ,out tmp);
				if (res) { val = (bool)tmp; return res;}

			}

			return res;
		}

		public bool GetInParam_Input1()
		{
			bool res = default(bool);
			GetInParam_Input1(out res);
			return res;
		}

		public bool GetInParam_Input2(out bool val)
		{
			val = default(bool);

			bool res = false;
			if (__AndData.Prm_Input2.IsValid())
			{
				res = GetInParam<bool>(ref __AndData.Prm_Input2 ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __AndData.Prm_Input2 ,out tmp);
				if (res) { val = (bool)tmp; return res;}

			}

			return res;
		}

		public bool GetInParam_Input2()
		{
			bool res = default(bool);
			GetInParam_Input2(out res);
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

				case 838589631:
					res = ProvideOutParam_Output();

					return;

			}

			throw new Exception("ProvideOutParam id 没有定义，请检查导出数据");

		}

		public override void ProvideOutParam(uint iOutParamId , out Union res)
		{
			switch(iOutParamId)
			{

				case 838589631:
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