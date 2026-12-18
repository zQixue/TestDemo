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
	[StateScriptAttribute(805871042u)]
	public partial class FrameTickData :StateScriptNodeData
	{

		public OutPort Port_OnTick = new OutPort();

		public OutPort Port_OnLocalPlayerTick = new OutPort();

        public override void CollectTriggerInInfo(StateScriptNode trigger , StateScript script)
        {

			Port_OnTick.CollectTriggerInInfo(trigger , script);

			Port_OnLocalPlayerTick.CollectTriggerInInfo(trigger , script);

        }

		public override void Load(BinaryReader br)
		{
			base.Load(br);

			Port_OnTick.Load(br);

			Port_OnLocalPlayerTick.Load(br);

		}

		#if UNITY_EDITOR && !BATTLE_LOGIC_ONLY
    	public override void OnInspectorGUI()
    	{

    	}
    	#endif

	}

}
