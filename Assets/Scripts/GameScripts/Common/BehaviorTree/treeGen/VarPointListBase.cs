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
	[StateScriptAttribute(936377598u)]
	public partial class VarPointList : StateScriptNode
	, ITriggerParam<List<Fix64Vector2>>
	{

		public VarPointListData __VarPointListData { get { return m_sd as VarPointListData; } }

		public bool GetInParam_inPointList(out List<Fix64Vector2> val)
		{
			val = default(List<Fix64Vector2>);

			bool res = false;
			if (__VarPointListData.Prm_inPointList.IsValid())
			{
				res = GetInParam<List<Fix64Vector2>>(ref __VarPointListData.Prm_inPointList ,out val);
				if (res) { return res;}

			}

			return res;
		}

		public List<Fix64Vector2> GetInParam_inPointList()
		{
			List<Fix64Vector2> res = default(List<Fix64Vector2>);
			GetInParam_inPointList(out res);
			return res;
		}

		public override void ReceiveTriggerIn(uint inPortId , StateScriptNode trigger)
		{
			#if !IS_SERVER
            ViewValid = true;
			#endif

			base.ReceiveTriggerIn(inPortId , trigger);
		}

		public virtual void ProvideOutParam(uint iOutParamId , out List<Fix64Vector2> res)
		{
			switch(iOutParamId)
			{

				case 77673511:
					res = ProvideOutParam_outPointList();

					return;

			}

			throw new Exception("ProvideOutParam id 没有定义，请检查导出数据");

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