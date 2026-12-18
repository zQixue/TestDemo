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
	[StateScriptAttribute(9011103u)]
	public partial class VarFixVector2Data :StateScriptNodeData
	{

		public string _name = "" ;

		public int _varId = -1 ;

		public Microsoft.MathLibs.Math.FP _valuex = Microsoft.MathLibs.Math.FP.Zero ;

		public Microsoft.MathLibs.Math.FP _valuey = Microsoft.MathLibs.Math.FP.Zero ;

		public string _group = "" ;

		public bool _isGlobal = false ;

		public OutPort Port_Out = new OutPort();

		public InParam Prm_valuex = InParam.DefaultInParam() ;

		public InParam Prm_valuey = InParam.DefaultInParam() ;

        public override void CollectTriggerInInfo(StateScriptNode trigger , StateScript script)
        {

			Port_Out.CollectTriggerInInfo(trigger , script);

        }

		public override void Load(BinaryReader br)
		{
			base.Load(br);

			_name = ReadString(br);

			_varId = ReadInt32(br);

			_valuex = ReadFP(br);

			_valuey = ReadFP(br);

			_group = ReadString(br);

			_isGlobal = ReadBoolean(br);

			Port_Out.Load(br);

			Prm_valuex.Load(br);

			Prm_valuey.Load(br);

		}

		#if UNITY_EDITOR && !BATTLE_LOGIC_ONLY
    	public override void OnInspectorGUI()
    	{

			_name = UnityEditor.EditorGUILayout.TextField("name" , _name);

			_varId = UnityEditor.EditorGUILayout.IntField("varId" , _varId);

			_group = UnityEditor.EditorGUILayout.TextField("group" , _group);

			_isGlobal = UnityEditor.EditorGUILayout.Toggle("isGlobal" , _isGlobal);

    	}
    	#endif

	}

}
