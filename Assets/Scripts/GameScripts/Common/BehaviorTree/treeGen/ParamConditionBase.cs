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
	[StateScriptAttribute(714704026u)]
	public partial class ParamCondition : StateScriptNode
	, ITriggerParam<Union>, ITriggerParam<float>
	{

		public ParamConditionData __ParamConditionData { get { return m_sd as ParamConditionData; } }

		public bool GetInParam_True(out Union val)
		{
			val = default(Union);

			bool res = false;
			if (__ParamConditionData.Prm_True.IsValid())
			{
				res = GetInParam<Union>(ref __ParamConditionData.Prm_True ,out val);
				if (res) { return res;}

			}

			return res;
		}

		public Union GetInParam_True()
		{
			Union res = default(Union);
			GetInParam_True(out res);
			return res;
		}

		public bool GetInParam_False(out Union val)
		{
			val = default(Union);

			bool res = false;
			if (__ParamConditionData.Prm_False.IsValid())
			{
				res = GetInParam<Union>(ref __ParamConditionData.Prm_False ,out val);
				if (res) { return res;}

			}

			return res;
		}

		public Union GetInParam_False()
		{
			Union res = default(Union);
			GetInParam_False(out res);
			return res;
		}

		public bool GetInParam_Condition(out bool val)
		{
			val = default(bool);

			bool res = false;
			if (__ParamConditionData.Prm_Condition.IsValid())
			{
				res = GetInParam<bool>(ref __ParamConditionData.Prm_Condition ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __ParamConditionData.Prm_Condition ,out tmp);
				if (res) { val = (bool)tmp; return res;}

			}

			return res;
		}

		public bool GetInParam_Condition()
		{
			bool res = default(bool);
			GetInParam_Condition(out res);
			return res;
		}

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

				case 458007144:
					res = ProvideOutParam_Float();

					return;

			}

			throw new Exception("ProvideOutParam id 没有定义，请检查导出数据");

		}

		public override void ProvideOutParam(uint iOutParamId , out Union res)
		{
			switch(iOutParamId)
			{

				case 655229507:
					{
						res = ProvideOutParam_Result();

						return;
					}

				case 458007144:
					{
						var resTmp = ProvideOutParam_Float();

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