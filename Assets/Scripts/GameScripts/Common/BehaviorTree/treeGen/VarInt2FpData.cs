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
	[StateScriptAttribute(1025460816u)]
	public partial class VarInt2FpData :StateScriptNodeData
	{

		public bool _IsDivide = false ;

		public bool _IsDivide100 = false ;

		public bool _IsDivede10000 = false ;

		public InParam Prm_input = InParam.DefaultInParam() ;

        public override void CollectTriggerInInfo(StateScriptNode trigger , StateScript script)
        {

        }

		public override void Load(BinaryReader br)
		{
			base.Load(br);

			_IsDivide = ReadBoolean(br);

			_IsDivide100 = ReadBoolean(br);

			_IsDivede10000 = ReadBoolean(br);

			Prm_input.Load(br);

		}

		#if UNITY_EDITOR && !BATTLE_LOGIC_ONLY
    	public override void OnInspectorGUI()
    	{

			_IsDivide = UnityEditor.EditorGUILayout.Toggle("IsDivide" , _IsDivide);

			_IsDivide100 = UnityEditor.EditorGUILayout.Toggle("IsDivide100" , _IsDivide100);

			_IsDivede10000 = UnityEditor.EditorGUILayout.Toggle("IsDivede10000" , _IsDivede10000);

    	}
    	#endif

	}

}
