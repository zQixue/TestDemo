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
	[StateScriptAttribute(519659095u)]
	public partial class WaitingData :StateScriptNodeData
	{

		public Microsoft.MathLibs.Math.FP _time = Microsoft.MathLibs.Math.FP.Zero ;

		public OutPort Port_Finished = new OutPort();

		public InParam Prm_time = InParam.DefaultInParam() ;

        public override void CollectTriggerInInfo(StateScriptNode trigger , StateScript script)
        {

			Port_Finished.CollectTriggerInInfo(trigger , script);

        }

		public override void Load(BinaryReader br)
		{
			base.Load(br);

			_time = ReadFP(br);

			Port_Finished.Load(br);

			Prm_time.Load(br);

		}

		#if UNITY_EDITOR && !BATTLE_LOGIC_ONLY
    	public override void OnInspectorGUI()
    	{

    	}
    	#endif

	}

}
