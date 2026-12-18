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
	[StateScriptAttribute(955170950u)]
	public partial class MonsterLinkCheckData :StateScriptNodeData
	{

		public OutPort Port_Linking = new OutPort();

		public OutPort Port_UnLinking = new OutPort();

		public InParam Prm_LinkID = InParam.DefaultInParam() ;

		public InParam Prm_GroupID = InParam.DefaultInParam() ;

        public override void CollectTriggerInInfo(StateScriptNode trigger , StateScript script)
        {

			Port_Linking.CollectTriggerInInfo(trigger , script);

			Port_UnLinking.CollectTriggerInInfo(trigger , script);

        }

		public override void Load(BinaryReader br)
		{
			base.Load(br);

			Port_Linking.Load(br);

			Port_UnLinking.Load(br);

			Prm_LinkID.Load(br);

			Prm_GroupID.Load(br);

		}

		#if UNITY_EDITOR && !BATTLE_LOGIC_ONLY
    	public override void OnInspectorGUI()
    	{

    	}
    	#endif

	}

}
