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
	[StateScriptAttribute(52004027u)]
	public partial class BlackBoardString : StateScriptNode
	, ITriggerParam<string>
	{

		public BlackBoardStringData __BlackBoardStringData { get { return m_sd as BlackBoardStringData; } }

		public bool GetInParam_inParam(out string val)
		{
			val = default(string);

			bool res = false;
			if (__BlackBoardStringData.Prm_inParam.IsValid())
			{
				res = GetInParam<string>(ref __BlackBoardStringData.Prm_inParam ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __BlackBoardStringData.Prm_inParam ,out tmp);
				if (res) { val = (string)tmp; return res;}

			}

			return res;
		}

		public string GetInParam_inParam()
		{
			string res = default(string);
			GetInParam_inParam(out res);
			return res;
		}

		public override void ReceiveTriggerIn(uint inPortId , StateScriptNode trigger)
		{
			#if !IS_SERVER
            ViewValid = true;
			#endif

			switch(inPortId)
			{

				case 295890655:

					OnTriggerIn_In(trigger);

					return;

			}

			base.ReceiveTriggerIn(inPortId , trigger);
		}

		public virtual void ProvideOutParam(uint iOutParamId , out string res)
		{
			switch(iOutParamId)
			{

				case 606414886:
					res = ProvideOutParam_outParam();

					return;

			}

			throw new Exception("ProvideOutParam id 没有定义，请检查导出数据");

		}

		public override void ProvideOutParam(uint iOutParamId , out Union res)
		{
			switch(iOutParamId)
			{

				case 606414886:
					{
						var resTmp = ProvideOutParam_outParam();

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