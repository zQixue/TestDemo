using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.MathLibs.Math;

namespace com.buf.battlescriptx
{
    public class UpdatableNode : StateScriptNode
    {
        /// <summary>
        /// 
        /// </summary>
        public bool IsActive { get; set; }
        /// <summary>
        /// 
        /// </summary>
        /// 
        public bool nextActive { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="active"></param>
        public void SetActive(bool active)
        {
            if (IsActive == active) return;
            IsActive = active;
            if (IsActive)
            {
                OnActive();
//#if !IS_SERVER
//                if (ViewNode != null) ViewNode.OnActive();
//#endif
            }
            else
            {
                OnInactive();
//#if !IS_SERVER
//                if (ViewNode != null) ViewNode.OnInactive();
//#endif
            }

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="active"></param>
        public void SetActiveASAP(bool active)
        {
            nextActive = active;
            IsActive = active;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dt"></param>
        public virtual void FixedUpdate(FP dt)
        {
        }
        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="dt"></param>
        //public virtual void Update(float dt)
        //{
        //}
        ///// <summary>
        ///// 
        ///// </summary>
        //public virtual void LateUpdate()
        //{
        //}

        /// <summary>
        /// 
        /// </summary>
        public void UpdateActiveState()
        {
            //bool nextIsActive = nextActive;
            //if (nextIsActive != IsActive)
            //{
            //    IsActive = nextIsActive;
            //    if (IsActive)
            //    {
            //        OnActive();
            //        //#if !IS_SERVER
            //        //                    OnActiveView();
            //        //#endif
            //    }
            //    else
            //    {
            //        OnInactive();
            //        //#if !IS_SERVER
            //        //                    OnInactiveView();
            //        //#endif
            //    }
            //}
        }
    }
}
