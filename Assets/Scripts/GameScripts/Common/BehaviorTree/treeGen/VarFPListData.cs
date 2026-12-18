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
	[StateScriptAttribute(1023552254u)]
	public partial class VarFPListData :StateScriptNodeData
	{

		public string _name = "" ;

		public int _varId = 0 ;

		public List<Microsoft.MathLibs.Math.FP> _value = new List<Microsoft.MathLibs.Math.FP>() ;

		public List<Microsoft.MathLibs.Math.FP> _default = new List<Microsoft.MathLibs.Math.FP>() ;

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

			{

				var iCount = br.ReadUInt32();
				for(int i = 0 ; i <iCount ; ++i)
				{

					var _v = ReadFP(br);
					_value.Add(_v);

				}
			}

			{

				var iCount = br.ReadUInt32();
				for(int i = 0 ; i <iCount ; ++i)
				{

					var _v = ReadFP(br);
					_default.Add(_v);

				}
			}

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

			_group = UnityEditor.EditorGUILayout.TextField("group" , _group);

			_isGlobal = UnityEditor.EditorGUILayout.Toggle("isGlobal" , _isGlobal);

    	}
    	#endif

	}

}
