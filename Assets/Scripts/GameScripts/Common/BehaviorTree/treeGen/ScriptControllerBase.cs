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
	[StateScriptAttribute(864869498u)]
	public partial class ScriptController : StateScriptNode

	{

		public ScriptControllerData __ScriptControllerData { get { return m_sd as ScriptControllerData; } }

		public bool GetInParam_Entity(out StateScriptEntity val)
		{
			val = default(StateScriptEntity);

			bool res = false;
			if (__ScriptControllerData.Prm_Entity.IsValid())
			{
				res = GetInParam<StateScriptEntity>(ref __ScriptControllerData.Prm_Entity ,out val);
				if (res) { return res;}

			}

			return res;
		}

		public StateScriptEntity GetInParam_Entity()
		{
			StateScriptEntity res = default(StateScriptEntity);
			GetInParam_Entity(out res);
			return res;
		}

		public override void ReceiveTriggerIn(uint inPortId , StateScriptNode trigger)
		{
			#if !IS_SERVER
            ViewValid = true;
			#endif

			switch(inPortId)
			{

				case 768963715:

					OnTriggerIn_Pause(trigger);

					return;

				case 476873157:

					OnTriggerIn_Resume(trigger);

					return;

			}

			base.ReceiveTriggerIn(inPortId , trigger);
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