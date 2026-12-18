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
	[StateScriptAttribute(834831764u)]
	public partial class EntryData :StateScriptNodeData
	{

		public bool _IsSortByID = false ;

		public OutPort Port_Out = new OutPort();

        public override void CollectTriggerInInfo(StateScriptNode trigger , StateScript script)
        {

			Port_Out.CollectTriggerInInfo(trigger , script);

        }

		public override void Load(BinaryReader br)
		{
			base.Load(br);

			_IsSortByID = ReadBoolean(br);

			Port_Out.Load(br);

		}

		#if UNITY_EDITOR && !BATTLE_LOGIC_ONLY
    	public override void OnInspectorGUI()
    	{

			_IsSortByID = UnityEditor.EditorGUILayout.Toggle("IsSortByID" , _IsSortByID);

    	}
    	#endif

	}

}
