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
	[StateScriptAttribute(964841787u)]
	public partial class LoopOnlyNextData :StateScriptNodeData
	{

		public int _count = 0 ;

		public OutPort Port_Tick = new OutPort();

		public OutPort Port_Done = new OutPort();

		public InParam Prm_count = InParam.DefaultInParam() ;

        public override void CollectTriggerInInfo(StateScriptNode trigger , StateScript script)
        {

			Port_Tick.CollectTriggerInInfo(trigger , script);

			Port_Done.CollectTriggerInInfo(trigger , script);

        }

		public override void Load(BinaryReader br)
		{
			base.Load(br);

			_count = ReadInt32(br);

			Port_Tick.Load(br);

			Port_Done.Load(br);

			Prm_count.Load(br);

		}

		#if UNITY_EDITOR && !BATTLE_LOGIC_ONLY
    	public override void OnInspectorGUI()
    	{

			_count = UnityEditor.EditorGUILayout.IntField("count" , _count);

    	}
    	#endif

	}

}
