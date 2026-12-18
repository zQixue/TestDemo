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
	[StateScriptAttribute(133822071u)]
	public partial class ActionBaseData :StateScriptNodeData
	{

		public InParam Prm_RunCondition = InParam.DefaultInParam() ;

		public InParam Prm_StopContidion = InParam.DefaultInParam() ;

        public override void CollectTriggerInInfo(StateScriptNode trigger , StateScript script)
        {

        }

		public override void Load(BinaryReader br)
		{
			base.Load(br);

			Prm_RunCondition.Load(br);

			Prm_StopContidion.Load(br);

		}

		#if UNITY_EDITOR && !BATTLE_LOGIC_ONLY
    	public override void OnInspectorGUI()
    	{

    	}
    	#endif

	}

}
