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
	[StateScriptAttribute(888941447u)]
	public partial class ModuleData :StateScriptNodeData
	{

		public string _module = "" ;

        public override void CollectTriggerInInfo(StateScriptNode trigger , StateScript script)
        {

        }

		public override void Load(BinaryReader br)
		{
			base.Load(br);

			_module = ReadString(br);

		}

		#if UNITY_EDITOR && !BATTLE_LOGIC_ONLY
    	public override void OnInspectorGUI()
    	{

			_module = UnityEditor.EditorGUILayout.TextField("module" , _module);

    	}
    	#endif

	}

}
