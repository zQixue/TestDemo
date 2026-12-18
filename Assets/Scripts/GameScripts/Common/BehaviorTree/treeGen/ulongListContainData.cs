using System;
using System.IO;
using System.Collections.Generic;

using System.Collections;
using com.buf.battlescriptx;
#if __CSharpLua__
using Union = System.Object;
#endif
using BehaviorTree.Enum;

namespace BehaviorTree.Game
{
	[StateScriptAttribute(150346749u)]
	public partial class ulongListContainData :StateScriptNodeData
	{

		public OutPort Port_True = new OutPort();

		public OutPort Port_False = new OutPort();

		public InParam Prm_list = InParam.DefaultInParam() ;

		public InParam Prm_value = InParam.DefaultInParam() ;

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

			Prm_list.Load(br);

			Prm_value.Load(br);

		}

		#if UNITY_EDITOR && !BATTLE_LOGIC_ONLY
    	public override void OnInspectorGUI()
    	{

    	}
    	#endif

	}

}
