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
	[StateScriptAttribute(622558666u)]
	public partial class PetGenerateFlameColliderBoxData :StateScriptNodeData
	{

		public Microsoft.MathLibs.Math.FP _CloneDuration = Microsoft.MathLibs.Math.FP.Zero ;

		public Microsoft.MathLibs.Math.FP _Width = Microsoft.MathLibs.Math.FP.Zero ;

		public Microsoft.MathLibs.Math.FP _Height = Microsoft.MathLibs.Math.FP.Zero ;

		public Microsoft.MathLibs.Math.FP _OffsetX = Microsoft.MathLibs.Math.FP.Zero ;

		public Microsoft.MathLibs.Math.FP _OffsetY = Microsoft.MathLibs.Math.FP.Zero ;

		public List<int> _EffectIDList = new List<int>() ;

		public Microsoft.MathLibs.Math.FP _DamageDuration = Microsoft.MathLibs.Math.FP.Zero ;

		public int _IntersectionSummonID = 0 ;

		public int _CollisionBeforeNum = 0 ;

		public int _CollisionAfterNum = 0 ;

		public Microsoft.MathLibs.Math.FP _DamageCoefficient = Microsoft.MathLibs.Math.FP.Zero ;

		public OutPort Port_Out = new OutPort();

		public InParam Prm_DamageCoefficient = InParam.DefaultInParam() ;

        public override void CollectTriggerInInfo(StateScriptNode trigger , StateScript script)
        {

			Port_Out.CollectTriggerInInfo(trigger , script);

        }

		public override void Load(BinaryReader br)
		{
			base.Load(br);

			_CloneDuration = ReadFP(br);

			_Width = ReadFP(br);

			_Height = ReadFP(br);

			_OffsetX = ReadFP(br);

			_OffsetY = ReadFP(br);

			{

				var iCount = br.ReadUInt32();
				for(int i = 0 ; i <iCount ; ++i)
				{

					var _v = ReadInt32(br);
					_EffectIDList.Add(_v);

				}
			}

			_DamageDuration = ReadFP(br);

			_IntersectionSummonID = ReadInt32(br);

			_CollisionBeforeNum = ReadInt32(br);

			_CollisionAfterNum = ReadInt32(br);

			_DamageCoefficient = ReadFP(br);

			Port_Out.Load(br);

			Prm_DamageCoefficient.Load(br);

		}

		#if UNITY_EDITOR && !BATTLE_LOGIC_ONLY
    	public override void OnInspectorGUI()
    	{

			_IntersectionSummonID = UnityEditor.EditorGUILayout.IntField("IntersectionSummonID" , _IntersectionSummonID);

			_CollisionBeforeNum = UnityEditor.EditorGUILayout.IntField("CollisionBeforeNum" , _CollisionBeforeNum);

			_CollisionAfterNum = UnityEditor.EditorGUILayout.IntField("CollisionAfterNum" , _CollisionAfterNum);

    	}
    	#endif

	}

}
