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
	[StateScriptAttribute(714704026u)]
	public partial class ParamConditionData :StateScriptNodeData
	{

		public InParam Prm_True = InParam.DefaultInParam() ;

		public InParam Prm_False = InParam.DefaultInParam() ;

		public InParam Prm_Condition = InParam.DefaultInParam() ;

        public override void CollectTriggerInInfo(StateScriptNode trigger , StateScript script)
        {

        }

		public override void Load(BinaryReader br)
		{
			base.Load(br);

			Prm_True.Load(br);

			Prm_False.Load(br);

			Prm_Condition.Load(br);

		}

		#if UNITY_EDITOR && !BATTLE_LOGIC_ONLY
    	public override void OnInspectorGUI()
    	{

    	}
    	#endif

	}

}
