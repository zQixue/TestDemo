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
	[StateScriptAttribute(864869498u)]
	public partial class ScriptControllerData :StateScriptNodeData
	{

		public string _script = "" ;

		public InParam Prm_Entity = InParam.DefaultInParam() ;

        public override void CollectTriggerInInfo(StateScriptNode trigger , StateScript script)
        {

        }

		public override void Load(BinaryReader br)
		{
			base.Load(br);

			_script = ReadString(br);

			Prm_Entity.Load(br);

		}

		#if UNITY_EDITOR && !BATTLE_LOGIC_ONLY
    	public override void OnInspectorGUI()
    	{

			_script = UnityEditor.EditorGUILayout.TextField("script" , _script);

    	}
    	#endif

	}

}
