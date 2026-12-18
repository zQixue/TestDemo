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
	[StateScriptAttribute(11694840u)]
	public partial class MonsterSpineUVControllerData :StateScriptNodeData
	{

		public int _LongEffectID = 0 ;

		public int _ShortEffectID = 0 ;

		public int _IntPosX = 0 ;

		public OutPort Port_Out = new OutPort();

        public override void CollectTriggerInInfo(StateScriptNode trigger , StateScript script)
        {

			Port_Out.CollectTriggerInInfo(trigger , script);

        }

		public override void Load(BinaryReader br)
		{
			base.Load(br);

			_LongEffectID = ReadInt32(br);

			_ShortEffectID = ReadInt32(br);

			_IntPosX = ReadInt32(br);

			Port_Out.Load(br);

		}

		#if UNITY_EDITOR && !BATTLE_LOGIC_ONLY
    	public override void OnInspectorGUI()
    	{

			_LongEffectID = UnityEditor.EditorGUILayout.IntField("LongEffectID" , _LongEffectID);

			_ShortEffectID = UnityEditor.EditorGUILayout.IntField("ShortEffectID" , _ShortEffectID);

			_IntPosX = UnityEditor.EditorGUILayout.IntField("IntPosX" , _IntPosX);

    	}
    	#endif

	}

}
