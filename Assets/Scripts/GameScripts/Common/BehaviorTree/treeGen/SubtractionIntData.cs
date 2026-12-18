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
	[StateScriptAttribute(721536589u)]
	public partial class SubtractionIntData :StateScriptNodeData
	{

		public int _a = 0 ;

		public int _b = 0 ;

		public InParam Prm_a = InParam.DefaultInParam() ;

		public InParam Prm_b = InParam.DefaultInParam() ;

        public override void CollectTriggerInInfo(StateScriptNode trigger , StateScript script)
        {

        }

		public override void Load(BinaryReader br)
		{
			base.Load(br);

			_a = ReadInt32(br);

			_b = ReadInt32(br);

			Prm_a.Load(br);

			Prm_b.Load(br);

		}

		#if UNITY_EDITOR && !BATTLE_LOGIC_ONLY
    	public override void OnInspectorGUI()
    	{

			_a = UnityEditor.EditorGUILayout.IntField("a" , _a);

			_b = UnityEditor.EditorGUILayout.IntField("b" , _b);

    	}
    	#endif

	}

}
