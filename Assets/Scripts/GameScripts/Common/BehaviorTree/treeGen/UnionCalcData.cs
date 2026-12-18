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
	[StateScriptAttribute(940161263u)]
	public partial class UnionCalcData :StateScriptNodeData
	{

		public BehaviorTree.Enum.CalcType _CalcType = BehaviorTree.Enum.CalcType.Add ;

		public Microsoft.MathLibs.Math.FP _ParamA = Microsoft.MathLibs.Math.FP.Zero ;

		public Microsoft.MathLibs.Math.FP _ParamB = Microsoft.MathLibs.Math.FP.Zero ;

		public InParam Prm_ParamA = InParam.DefaultInParam() ;

		public InParam Prm_ParamB = InParam.DefaultInParam() ;

        public override void CollectTriggerInInfo(StateScriptNode trigger , StateScript script)
        {

        }

		public override void Load(BinaryReader br)
		{
			base.Load(br);

			_CalcType = (BehaviorTree.Enum.CalcType)ReadInt32(br);

			_ParamA = ReadFP(br);

			_ParamB = ReadFP(br);

			Prm_ParamA.Load(br);

			Prm_ParamB.Load(br);

		}

		#if UNITY_EDITOR && !BATTLE_LOGIC_ONLY
    	public override void OnInspectorGUI()
    	{

    	}
    	#endif

	}

}
