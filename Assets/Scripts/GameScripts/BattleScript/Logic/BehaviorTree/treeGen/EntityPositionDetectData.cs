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
	[StateScriptAttribute(904683116u)]
	public partial class EntityPositionDetectData :StateScriptNodeData
	{

		public bool _IsAdsorb = false ;

		public bool _DetectX = true ;

		public Microsoft.MathLibs.Math.FP _PosX = Microsoft.MathLibs.Math.FP.Zero ;

		public bool _DetectY = true ;

		public Microsoft.MathLibs.Math.FP _PosY = Microsoft.MathLibs.Math.FP.Zero ;

		public OutPort Port_Out = new OutPort();

        public override void CollectTriggerInInfo(StateScriptNode trigger , StateScript script)
        {

			Port_Out.CollectTriggerInInfo(trigger , script);

        }

		public override void Load(BinaryReader br)
		{
			base.Load(br);

			_IsAdsorb = ReadBoolean(br);

			_DetectX = ReadBoolean(br);

			_PosX = ReadFP(br);

			_DetectY = ReadBoolean(br);

			_PosY = ReadFP(br);

			Port_Out.Load(br);

		}

		#if UNITY_EDITOR && !BATTLE_LOGIC_ONLY
    	public override void OnInspectorGUI()
    	{

			_IsAdsorb = UnityEditor.EditorGUILayout.Toggle("IsAdsorb" , _IsAdsorb);

			_DetectX = UnityEditor.EditorGUILayout.Toggle("DetectX" , _DetectX);

			_DetectY = UnityEditor.EditorGUILayout.Toggle("DetectY" , _DetectY);

    	}
    	#endif

	}

}
