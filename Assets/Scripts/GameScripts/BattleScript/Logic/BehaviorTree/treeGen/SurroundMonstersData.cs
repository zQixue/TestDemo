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
	[StateScriptAttribute(920517880u)]
	public partial class SurroundMonstersData :StateScriptNodeData
	{

		public List<int> _MonsterIDs = new List<int>() ;

		public int _Count = 5 ;

		public Microsoft.MathLibs.Math.FP _Radius = Microsoft.MathLibs.Math.FP.Zero ;

		public Microsoft.MathLibs.Math.FP _GenerateCD = Microsoft.MathLibs.Math.FP.Zero ;

		public int _RotateSpeed = 30 ;

		public int _BottomCount = 1 ;

		public Microsoft.MathLibs.Math.FP _BottomCD = Microsoft.MathLibs.Math.FP.Zero ;

		public Microsoft.MathLibs.Math.FP _BottomStartPosY = Microsoft.MathLibs.Math.FP.Zero ;

		public int _GenGoldenRate = 0 ;

		public string _RuneID = "" ;

		public OutPort Port_Out = new OutPort();

        public override void CollectTriggerInInfo(StateScriptNode trigger , StateScript script)
        {

			Port_Out.CollectTriggerInInfo(trigger , script);

        }

		public override void Load(BinaryReader br)
		{
			base.Load(br);

			{

				var iCount = br.ReadUInt32();
				for(int i = 0 ; i <iCount ; ++i)
				{

					var _v = ReadInt32(br);
					_MonsterIDs.Add(_v);

				}
			}

			_Count = ReadInt32(br);

			_Radius = ReadFP(br);

			_GenerateCD = ReadFP(br);

			_RotateSpeed = ReadInt32(br);

			_BottomCount = ReadInt32(br);

			_BottomCD = ReadFP(br);

			_BottomStartPosY = ReadFP(br);

			_GenGoldenRate = ReadInt32(br);

			_RuneID = ReadString(br);

			Port_Out.Load(br);

		}

		#if UNITY_EDITOR && !BATTLE_LOGIC_ONLY
    	public override void OnInspectorGUI()
    	{

			_Count = UnityEditor.EditorGUILayout.IntField("Count" , _Count);

			_RotateSpeed = UnityEditor.EditorGUILayout.IntField("RotateSpeed" , _RotateSpeed);

			_BottomCount = UnityEditor.EditorGUILayout.IntField("BottomCount" , _BottomCount);

			_GenGoldenRate = UnityEditor.EditorGUILayout.IntField("GenGoldenRate" , _GenGoldenRate);

			_RuneID = UnityEditor.EditorGUILayout.TextField("RuneID" , _RuneID);

    	}
    	#endif

	}

}
