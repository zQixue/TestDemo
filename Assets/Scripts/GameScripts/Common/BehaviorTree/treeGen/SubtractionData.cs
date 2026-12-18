using System;
using System.IO;
using System.Collections.Generic;

using System.Collections;
using com.buf.battlescriptx;
#if __CSharpLua__
using Union = System.Object;
#endif
using BehaviorTree.Enum;

namespace com.buf.battlescriptx
{
	[StateScriptAttribute(515813394u)]
	public partial class SubtractionData :StateScriptNodeData
	{

		public Microsoft.MathLibs.Math.FP _a = Microsoft.MathLibs.Math.FP.Zero ;

		public Microsoft.MathLibs.Math.FP _b = Microsoft.MathLibs.Math.FP.Zero ;

		public InParam Prm_a = InParam.DefaultInParam() ;

		public InParam Prm_b = InParam.DefaultInParam() ;

        public override void CollectTriggerInInfo(StateScriptNode trigger , StateScript script)
        {

        }

		public override void Load(BinaryReader br)
		{
			base.Load(br);

			_a = ReadFP(br);

			_b = ReadFP(br);

			Prm_a.Load(br);

			Prm_b.Load(br);

		}

		#if UNITY_EDITOR && !BATTLE_LOGIC_ONLY
    	public override void OnInspectorGUI()
    	{

    	}
    	#endif

	}

}
