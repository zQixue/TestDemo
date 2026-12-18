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
	[StateScriptAttribute(1057066110u)]
	public partial class VarBoolData :StateScriptNodeData
	{

		public string _name = "" ;

		public int _varId = -1 ;

		public bool _value = false ;

		public bool _default = false ;

		public string _group = "" ;

		public bool _isGlobal = false ;

		public OutPort Port_Out = new OutPort();

		public InParam Prm_group = InParam.DefaultInParam() ;

		public InParam Prm_value = InParam.DefaultInParam() ;

        public override void CollectTriggerInInfo(StateScriptNode trigger , StateScript script)
        {

			Port_Out.CollectTriggerInInfo(trigger , script);

        }

		public override void Load(BinaryReader br)
		{
			base.Load(br);

			_name = ReadString(br);

			_varId = ReadInt32(br);

			_value = ReadBoolean(br);

			_default = ReadBoolean(br);

			_group = ReadString(br);

			_isGlobal = ReadBoolean(br);

			Port_Out.Load(br);

			Prm_group.Load(br);

			Prm_value.Load(br);

		}

		#if UNITY_EDITOR && !BATTLE_LOGIC_ONLY
    	public override void OnInspectorGUI()
    	{

			_name = UnityEditor.EditorGUILayout.TextField("name" , _name);

			_varId = UnityEditor.EditorGUILayout.IntField("varId" , _varId);

			_value = UnityEditor.EditorGUILayout.Toggle("value" , _value);

			_default = UnityEditor.EditorGUILayout.Toggle("default" , _default);

			_group = UnityEditor.EditorGUILayout.TextField("group" , _group);

			_isGlobal = UnityEditor.EditorGUILayout.Toggle("isGlobal" , _isGlobal);

    	}
    	#endif

	}

}
