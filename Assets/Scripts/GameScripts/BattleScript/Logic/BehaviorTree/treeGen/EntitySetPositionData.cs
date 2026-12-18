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
	[StateScriptAttribute(186373287u)]
	public partial class EntitySetPositionData :StateScriptNodeData
	{

		public bool _RewriteX = true ;

		public Microsoft.MathLibs.Math.FP _PosX = Microsoft.MathLibs.Math.FP.Zero ;

		public bool _RewriteY = true ;

		public Microsoft.MathLibs.Math.FP _PosY = Microsoft.MathLibs.Math.FP.Zero ;

		public BehaviorTree.Enum.EntityType _EntityType = BehaviorTree.Enum.EntityType.None ;

		public OutPort Port_Out = new OutPort();

		public InParam Prm_PosX = InParam.DefaultInParam() ;

		public InParam Prm_PosY = InParam.DefaultInParam() ;

		public InParam Prm_EntityID = InParam.DefaultInParam() ;

        public override void CollectTriggerInInfo(StateScriptNode trigger , StateScript script)
        {

			Port_Out.CollectTriggerInInfo(trigger , script);

        }

		public override void Load(BinaryReader br)
		{
			base.Load(br);

			_RewriteX = ReadBoolean(br);

			_PosX = ReadFP(br);

			_RewriteY = ReadBoolean(br);

			_PosY = ReadFP(br);

			_EntityType = (BehaviorTree.Enum.EntityType)ReadInt32(br);

			Port_Out.Load(br);

			Prm_PosX.Load(br);

			Prm_PosY.Load(br);

			Prm_EntityID.Load(br);

		}

		#if UNITY_EDITOR && !BATTLE_LOGIC_ONLY
    	public override void OnInspectorGUI()
    	{

			_RewriteX = UnityEditor.EditorGUILayout.Toggle("RewriteX" , _RewriteX);

			_RewriteY = UnityEditor.EditorGUILayout.Toggle("RewriteY" , _RewriteY);

    	}
    	#endif

	}

}
