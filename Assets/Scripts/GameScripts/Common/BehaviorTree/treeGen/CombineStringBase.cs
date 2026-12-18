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
	[StateScriptAttribute(492063333u)]
	public partial class CombineString : StateScriptNode
	, ITriggerParam<string>
	{

		public CombineStringData __CombineStringData { get { return m_sd as CombineStringData; } }

		public bool GetInParam_input1(out string val)
		{
			val = default(string);

			bool res = false;
			if (__CombineStringData.Prm_input1.IsValid())
			{
				res = GetInParam<string>(ref __CombineStringData.Prm_input1 ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __CombineStringData.Prm_input1 ,out tmp);
				if (res) { val = (string)tmp; return res;}

			}

			 {val = __CombineStringData._input1;return true;}

		}

		public string GetInParam_input1()
		{
			string res = default(string);
			GetInParam_input1(out res);
			return res;
		}

		public bool GetInParam_input2(out string val)
		{
			val = default(string);

			bool res = false;
			if (__CombineStringData.Prm_input2.IsValid())
			{
				res = GetInParam<string>(ref __CombineStringData.Prm_input2 ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __CombineStringData.Prm_input2 ,out tmp);
				if (res) { val = (string)tmp; return res;}

			}

			 {val = __CombineStringData._input2;return true;}

		}

		public string GetInParam_input2()
		{
			string res = default(string);
			GetInParam_input2(out res);
			return res;
		}

		public bool GetInParam_input3(out string val)
		{
			val = default(string);

			bool res = false;
			if (__CombineStringData.Prm_input3.IsValid())
			{
				res = GetInParam<string>(ref __CombineStringData.Prm_input3 ,out val);
				if (res) { return res;}

				Union tmp = default(Union);
				res = GetInParam<Union>(ref __CombineStringData.Prm_input3 ,out tmp);
				if (res) { val = (string)tmp; return res;}

			}

			 {val = __CombineStringData._input3;return true;}

		}

		public string GetInParam_input3()
		{
			string res = default(string);
			GetInParam_input3(out res);
			return res;
		}

		public override void ReceiveTriggerIn(uint inPortId , StateScriptNode trigger)
		{
			#if !IS_SERVER
            ViewValid = true;
			#endif

			base.ReceiveTriggerIn(inPortId , trigger);
		}

		public virtual void ProvideOutParam(uint iOutParamId , out string res)
		{
			switch(iOutParamId)
			{

				case 977311454:
					res = ProvideOutParam_result();

					return;

			}

			throw new Exception("ProvideOutParam id 没有定义，请检查导出数据");

		}

		public override void ProvideOutParam(uint iOutParamId , out Union res)
		{
			switch(iOutParamId)
			{

				case 977311454:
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