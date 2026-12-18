using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace com.buf.battlescriptx
{
    public class StateScriptViewNode
    {        
        public bool Invalid { get; protected set; }
        protected StateScriptNode m_logicNode;
        public bool LastLogicNodeActive;
        
        public StateScriptNode SSLogicNode { get { return m_logicNode; } }

        public int TriggerStateCount { get; protected set; }
       
        public bool IsTriggerStateChanged { get { return m_logicNode.TriggerStateCount > TriggerStateCount; } }
        public void SyncTriggerState()
        {
            TriggerStateCount = m_logicNode.TriggerStateCount;
        }
        /// <summary>
        /// 
        /// </summary>
        public virtual void OnTriggerStateChanged()
        {

        }

        /// <summary>
        /// 
        /// </summary>
        public virtual void Init()
        {
        }
        /// <summary>
        /// 
        /// </summary>
        public virtual void Reset()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual void OnStop()
        {

        }

        public virtual void OnLoad(StateScript stateScript, int iLoadLevel)
        {

        }
        public virtual void OnViewActive()
        {
        }
        public virtual void OnViewInactive()
        {            
        }

        public virtual void OnViewDestroyed()
        {

        }
        

        public virtual void LogicUpdated()
        {
        }
        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="dt"></param>
        //public virtual bool NeedViewInit()
        //{
        //    return false;
        //}
        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="dt"></param>
        //public virtual void ViewInit()
        //{
        //}
        /// <summary>
        /// 
        /// </summary>
        /// <param name="dt"></param>
        public virtual void Update(float dt)
        {
        }
        /// <summary>
        /// 
        /// </summary>
        public virtual void LateUpdate()
        {
        }
    }
}
