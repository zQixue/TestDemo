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
	[StateScriptAttribute(52004027u)]
	public partial class BlackBoardStringData :StateScriptNodeData
	{

		public string _VarName = "" ;

		public OutPort Port_Out = new OutPort();

		public InParam Prm_inParam = InParam.DefaultInParam() ;

        public override void CollectTriggerInInfo(StateScriptNode trigger , StateScript script)
        {

			Port_Out.CollectTriggerInInfo(trigger , script);

        }

		public override void Load(BinaryReader br)
		{
			base.Load(br);

			_VarName = ReadString(br);

			Port_Out.Load(br);

			Prm_inParam.Load(br);

		}

		#if UNITY_EDITOR && !BATTLE_LOGIC_ONLY
    	public override void OnInspectorGUI()
    	{

			_VarName = UnityEditor.EditorGUILayout.TextField("VarName" , _VarName);

    	}
    	#endif

	}

}
