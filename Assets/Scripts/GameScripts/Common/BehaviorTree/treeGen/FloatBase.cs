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
	[StateScriptAttribute(1055498866u)]
	public partial class Float : StateScriptNode
	, ITriggerParam<float>, ITriggerParam<Union>
	{

		public FloatData __FloatData { get { return m_sd as FloatData; } }

		public override void ReceiveTriggerIn(uint inPortId , StateScriptNode trigger)
		{
			#if !IS_SERVER
            ViewValid = true;
			#endif

			base.ReceiveTriggerIn(inPortId , trigger);
		}

		public virtual void ProvideOutParam(uint iOutParamId , out float res)
		{
			switch(iOutParamId)
			{

				case 874435800:
					res = ProvideOutParam_FloatOut();

					return;

			}

			throw new Exception("ProvideOutParam id 没有定义，请检查导出数据");

		}

		public override void ProvideOutParam(uint iOutParamId , out Union res)
		{
			switch(iOutParamId)
			{

				case 874435800:
					{
						var resTmp = ProvideOutParam_FloatOut();

						res = (Union)resTmp;
						return;
					}

				case 161736878:
					{
						res = ProvideOutParam_UnionOut();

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