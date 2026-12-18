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
	[StateScriptAttribute(365266733u)]
	public partial class PlayerCollisionBulletReflectionData :StateScriptNodeData
	{

		public Microsoft.MathLibs.Math.FP _Radius = Microsoft.MathLibs.Math.FP.Zero ;

		public bool _IsPinkBullet = false ;

		public int _EffectID = 0 ;

		public Microsoft.MathLibs.Math.FP _OffestX = Microsoft.MathLibs.Math.FP.Zero ;

		public Microsoft.MathLibs.Math.FP _OffestY = Microsoft.MathLibs.Math.FP.Zero ;

		public bool _IsEntity = false ;

		public Microsoft.MathLibs.Math.FP _Duration = Microsoft.MathLibs.Math.FP.Zero ;

		public Microsoft.MathLibs.Math.FP _AddDuration = Microsoft.MathLibs.Math.FP.Zero ;

		public Microsoft.MathLibs.Math.FP _RatioValue = Microsoft.MathLibs.Math.FP.Zero ;

		public Microsoft.MathLibs.Math.FP _MaxDistance = Microsoft.MathLibs.Math.FP.Zero ;

		public OutPort Port_Out = new OutPort();

        public override void CollectTriggerInInfo(StateScriptNode trigger , StateScript script)
        {

			Port_Out.CollectTriggerInInfo(trigger , script);

        }

		public override void Load(BinaryReader br)
		{
			base.Load(br);

			_Radius = ReadFP(br);

			_IsPinkBullet = ReadBoolean(br);

			_EffectID = ReadInt32(br);

			_OffestX = ReadFP(br);

			_OffestY = ReadFP(br);

			_IsEntity = ReadBoolean(br);

			_Duration = ReadFP(br);

			_AddDuration = ReadFP(br);

			_RatioValue = ReadFP(br);

			_MaxDistance = ReadFP(br);

			Port_Out.Load(br);

		}

		#if UNITY_EDITOR && !BATTLE_LOGIC_ONLY
    	public override void OnInspectorGUI()
    	{

			_IsPinkBullet = UnityEditor.EditorGUILayout.Toggle("IsPinkBullet" , _IsPinkBullet);

			_EffectID = UnityEditor.EditorGUILayout.IntField("EffectID" , _EffectID);

			_IsEntity = UnityEditor.EditorGUILayout.Toggle("IsEntity" , _IsEntity);

    	}
    	#endif

	}

}
