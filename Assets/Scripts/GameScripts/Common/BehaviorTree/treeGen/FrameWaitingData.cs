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
	[StateScriptAttribute(511796329u)]
	public partial class FrameWaitingData :StateScriptNodeData
	{

		public int _TargetFrameNum = 0 ;

		public OutPort Port_Finished = new OutPort();

		public InParam Prm_time = InParam.DefaultInParam() ;

        public override void CollectTriggerInInfo(StateScriptNode trigger , StateScript script)
        {

			Port_Finished.CollectTriggerInInfo(trigger , script);

        }

		public override void Load(BinaryReader br)
		{
			base.Load(br);

			_TargetFrameNum = ReadInt32(br);

			Port_Finished.Load(br);

			Prm_time.Load(br);

		}

		#if UNITY_EDITOR && !BATTLE_LOGIC_ONLY
    	public override void OnInspectorGUI()
    	{

			_TargetFrameNum = UnityEditor.EditorGUILayout.IntField("TargetFrameNum" , _TargetFrameNum);

    	}
    	#endif

	}

}
