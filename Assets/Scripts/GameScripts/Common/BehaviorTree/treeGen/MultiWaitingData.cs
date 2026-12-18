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
	[StateScriptAttribute(656383413u)]
	public partial class MultiWaitingData :StateScriptNodeData
	{

		public List<Microsoft.MathLibs.Math.FP> _times = new List<Microsoft.MathLibs.Math.FP>() ;

		public OutPort Port_Finished = new OutPort();

		public InParam Prm_times = InParam.DefaultInParam() ;

        public override void CollectTriggerInInfo(StateScriptNode trigger , StateScript script)
        {

			Port_Finished.CollectTriggerInInfo(trigger , script);

        }

		public override void Load(BinaryReader br)
		{
			base.Load(br);

			{

				var iCount = br.ReadUInt32();
				for(int i = 0 ; i <iCount ; ++i)
				{

					var _v = ReadFP(br);
					_times.Add(_v);

				}
			}

			Port_Finished.Load(br);

			Prm_times.Load(br);

		}

		#if UNITY_EDITOR && !BATTLE_LOGIC_ONLY
    	public override void OnInspectorGUI()
    	{

    	}
    	#endif

	}

}
