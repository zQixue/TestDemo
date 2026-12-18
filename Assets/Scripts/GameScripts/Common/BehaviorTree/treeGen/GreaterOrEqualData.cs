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
	[StateScriptAttribute(175323930u)]
	public partial class GreaterOrEqualData :StateScriptNodeData
	{

		public Union _a = (Union)0 ;

		public Union _b = (Union)0 ;

		public InParam Prm_a = InParam.DefaultInParam() ;

		public InParam Prm_b = InParam.DefaultInParam() ;

        public override void CollectTriggerInInfo(StateScriptNode trigger , StateScript script)
        {

        }

		public override void Load(BinaryReader br)
		{
			base.Load(br);

			_a = ReadUnion(br);

			_b = ReadUnion(br);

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
