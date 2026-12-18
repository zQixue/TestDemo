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
	[StateScriptAttribute(16178468u)]
	public partial class CheckEntityDeadData :StateScriptNodeData
	{

		public BehaviorTree.Enum.EntityType _EntityType = BehaviorTree.Enum.EntityType.Monster ;

		public OutPort Port_Living = new OutPort();

		public OutPort Port_Dead = new OutPort();

		public InParam Prm_EntityID = InParam.DefaultInParam() ;

        public override void CollectTriggerInInfo(StateScriptNode trigger , StateScript script)
        {

			Port_Living.CollectTriggerInInfo(trigger , script);

			Port_Dead.CollectTriggerInInfo(trigger , script);

        }

		public override void Load(BinaryReader br)
		{
			base.Load(br);

			_EntityType = (BehaviorTree.Enum.EntityType)ReadInt32(br);

			Port_Living.Load(br);

			Port_Dead.Load(br);

			Prm_EntityID.Load(br);

		}

		#if UNITY_EDITOR && !BATTLE_LOGIC_ONLY
    	public override void OnInspectorGUI()
    	{

    	}
    	#endif

	}

}
