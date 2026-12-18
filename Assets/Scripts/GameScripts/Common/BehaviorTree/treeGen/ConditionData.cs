using System;
using System.IO;
using System.Collections.Generic;

using System.Collections;
using com.buf.battlescriptx;
#if __CSharpLua__
using Union = System.Object;
#endif
using BehaviorTree.Enum;

namespace com.buf.battlescriptx
{
	[StateScriptAttribute(359418202u)]
	public partial class ConditionData :StateScriptNodeData
	{

		public OutPort Port_True = new OutPort();

		public OutPort Port_False = new OutPort();

		public InParam Prm_Condition = InParam.DefaultInParam() ;

        public override void CollectTriggerInInfo(StateScriptNode trigger , StateScript script)
        {

			Port_True.CollectTriggerInInfo(trigger , script);

			Port_False.CollectTriggerInInfo(trigger , script);

        }

		public override void Load(BinaryReader br)
		{
			base.Load(br);

			Port_True.Load(br);

			Port_False.Load(br);

			Prm_Condition.Load(br);

		}

		#if UNITY_EDITOR && !BATTLE_LOGIC_ONLY
    	public override void OnInspectorGUI()
    	{

    	}
    	#endif

	}

}
