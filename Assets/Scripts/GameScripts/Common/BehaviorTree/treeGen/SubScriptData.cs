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
	[StateScriptAttribute(437782293u)]
	public partial class SubScriptData :StateScriptNodeData
	{

		public string _script = "" ;

		public int _prio = 1024 ;

		public bool _neverStop = false ;

		public OutPort Port_RunOut = new OutPort();

		public OutPort Port_StopOut = new OutPort();

        public override void CollectTriggerInInfo(StateScriptNode trigger , StateScript script)
        {

			Port_RunOut.CollectTriggerInInfo(trigger , script);

			Port_StopOut.CollectTriggerInInfo(trigger , script);

        }

		public override void Load(BinaryReader br)
		{
			base.Load(br);

			_script = ReadString(br);

			_prio = ReadInt32(br);

			_neverStop = ReadBoolean(br);

			Port_RunOut.Load(br);

			Port_StopOut.Load(br);

		}

		#if UNITY_EDITOR && !BATTLE_LOGIC_ONLY
    	public override void OnInspectorGUI()
    	{

			_script = UnityEditor.EditorGUILayout.TextField("script" , _script);

			_prio = UnityEditor.EditorGUILayout.IntField("prio" , _prio);

			_neverStop = UnityEditor.EditorGUILayout.Toggle("neverStop" , _neverStop);

    	}
    	#endif

	}

}
