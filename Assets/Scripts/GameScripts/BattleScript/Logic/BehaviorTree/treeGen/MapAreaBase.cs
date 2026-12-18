using System;
using System.Collections.Generic;
using com.buf.battlescriptx;
#if __CSharpLua__
using Union = System.Object;
#endif
using BehaviorTree.Enum;
using Microsoft.MathLibs.Math;

namespace BehaviorTree.Game
{
	[StateScriptAttribute(472493761u)]
	public partial class MapArea : StateScriptNode
	, ITriggerParam<Microsoft.MathLibs.Math.FP>
	{

		public MapAreaData __MapAreaData { get { return m_sd as MapAreaData; } }

		public override void ReceiveTriggerIn(uint inPortId , StateScriptNode trigger)
		{
			#if !IS_SERVER
            ViewValid = true;
			#endif

			base.ReceiveTriggerIn(inPortId , trigger);
		}

		public virtual void ProvideOutParam(uint iOutParamId , out Microsoft.MathLibs.Math.FP res)
		{
			switch(iOutParamId)
			{

				case 699650864:
					res = ProvideOutParam_MapMaxX();

					return;

				case 200824935:
					res = ProvideOutParam_MapMinX();

					return;

				case 633761908:
					res = ProvideOutParam_MapMaxY();

					return;

				case 364421987:
					res = ProvideOutParam_MapMinY();

					return;

				case 284284725:
					res = ProvideOutParam_MapCenterX();

					return;

				case 1046445676:
					res = ProvideOutParam_MapCenterY();

					return;

				case 124195844:
					res = ProvideOutParam_BulletAreaTop();

					return;

				case 234908040:
					res = ProvideOutParam_BulletAreaBottom();

					return;

				case 71691943:
					res = ProvideOutParam_BulletWidthOffset();

					return;

				case 6616701:
					res = ProvideOutParam_TopBloodArea();

					return;

			}

			throw new Exception("ProvideOutParam id 没有定义，请检查导出数据");

		}

		public override void ProvideOutParam(uint iOutParamId , out Union res)
		{
			switch(iOutParamId)
			{

				case 699650864:
					{
						var resTmp = ProvideOutParam_MapMaxX();

						res = (Union)resTmp;
						return;
					}

				case 200824935:
					{
						var resTmp = ProvideOutParam_MapMinX();

						res = (Union)resTmp;
						return;
					}

				case 633761908:
					{
						var resTmp = ProvideOutParam_MapMaxY();

						res = (Union)resTmp;
						return;
					}

				case 364421987:
					{
						var resTmp = ProvideOutParam_MapMinY();

						res = (Union)resTmp;
						return;
					}

				case 284284725:
					{
						var resTmp = ProvideOutParam_MapCenterX();

						res = (Union)resTmp;
						return;
					}

				case 1046445676:
					{
						var resTmp = ProvideOutParam_MapCenterY();

						res = (Union)resTmp;
						return;
					}

				case 124195844:
					{
						var resTmp = ProvideOutParam_BulletAreaTop();

						res = (Union)resTmp;
						return;
					}

				case 234908040:
					{
						var resTmp = ProvideOutParam_BulletAreaBottom();

						res = (Union)resTmp;
						return;
					}

				case 71691943:
					{
						var resTmp = ProvideOutParam_BulletWidthOffset();

						res = (Union)resTmp;
						return;
					}

				case 6616701:
					{
						var resTmp = ProvideOutParam_TopBloodArea();

						res = (Union)resTmp;
						return;
					}

				default:
					break;
			}
			base.ProvideOutParam(iOutParamId , out res);
		}

		public override void TryCreateViewNode()
		{

		}

		public override void RebindViewNodeData()
		{

		}

	}
}