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
	[StateScriptAttribute(492063333u)]
	public partial class CombineStringData :StateScriptNodeData
	{

		public string _input1 = "" ;

		public string _input2 = "" ;

		public string _input3 = "" ;

		public InParam Prm_input1 = InParam.DefaultInParam() ;

		public InParam Prm_input2 = InParam.DefaultInParam() ;

		public InParam Prm_input3 = InParam.DefaultInParam() ;

        public override void CollectTriggerInInfo(StateScriptNode trigger , StateScript script)
        {

        }

		public override void Load(BinaryReader br)
		{
			base.Load(br);

			_input1 = ReadString(br);

			_input2 = ReadString(br);

			_input3 = ReadString(br);

			Prm_input1.Load(br);

			Prm_input2.Load(br);

			Prm_input3.Load(br);

		}

		#if UNITY_EDITOR && !BATTLE_LOGIC_ONLY
    	public override void OnInspectorGUI()
    	{

			_input1 = UnityEditor.EditorGUILayout.TextField("input1" , _input1);

			_input2 = UnityEditor.EditorGUILayout.TextField("input2" , _input2);

			_input3 = UnityEditor.EditorGUILayout.TextField("input3" , _input3);

    	}
    	#endif

	}

}
