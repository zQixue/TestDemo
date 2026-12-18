using System.Collections.Generic;
using com.buf.battlePus.common;

namespace com.buf.battlescriptx
{
    public class StateScriptManager : Singleton<StateScriptManager>
    {

        HashedLinkedList<int , StateScriptEntity> m_objects = new HashedLinkedList<int , StateScriptEntity>();
        Dictionary<int, StateScriptEntity> m_addObjects = new Dictionary<int, StateScriptEntity>();
        Dictionary<int, StateScriptEntity> m_delObjects = new Dictionary<int, StateScriptEntity>();
        //public Dictionary<int, StateScriptEntity> AddObjects { get { return  m_addObjects; }
        public HashedLinkedList<int, StateScriptEntity> EntityMap { get { return m_objects; } }

        //忽略表现层
        public bool IgnoreView { get; set; }

#if UNITY_EDITOR
        //public TransitionSetting Setting { get; protected set; }
#endif

        public StateScriptEntity GetByID(int id)
        {
            return m_objects.Get(id);
        }

        private void _Add(StateScriptEntity obj)
        {
            int iId = obj.ID;
            m_objects.AddLast(iId, obj);
        }

        private void _Remove(StateScriptEntity obj)
        {
            int iId = obj.ID;
            m_objects.Remove(iId);
        }

        public void Add(StateScriptEntity obj)
        {
            int iId = obj.ID;
            if (m_delObjects.ContainsKey(iId))
            {
                m_delObjects.Remove(iId);
                return;
            }
            m_addObjects[iId] = obj;
        }

        public StateScriptEntity Add(StateScriptObject obj)
        {
            var sse = new StateScriptEntity();
            sse.SSObject = obj;
            obj.Entity = sse;
            Add(sse);
            return sse;
        }

        public void Remove(StateScriptEntity obj)
        {
            int iId = obj.ID;
            if (m_addObjects.ContainsKey(iId))
            {
                m_addObjects.Remove(iId);
                return;
            }
            m_delObjects[iId] = obj;
        }

        private void InnerUpdate()
        {
            foreach(var p in m_delObjects)
            {
                _Remove(p.Value);
            }
            m_delObjects.Clear();
            foreach (var p in m_addObjects)
            {
                _Add(p.Value);
            }
            m_addObjects.Clear();
        }


        public void FixedUpdate(float dt)
        {

            InnerUpdate();

#if !IS_SERVER
            CheckCreateView();
#endif
            var vl = m_objects.ValueList;
            foreach(var n in vl)
            {
                if (n.SSObject != null)
                {
                    n.SSObject.FixedUpdate(dt);
                }
            }


        }
        private void CheckCreateView()
        {
//#if UNITY_EDITOR
//            if (Setting == null)
//            {
//                Setting = TransitionSetting.Load();
//            }
            
//#endif

            var vl = m_objects.ValueList;
            foreach (var n in vl)
            {
                if (n.ViewData != null)
                {
                    StateScriptEntity.CreateViewObjectCallback(n);
                    if (n.SSObject != null)
                    {
                        n.SSObject.InitScriptView();
                    }
                    n.ViewData = null;
                }
            }
        }
        public void Update(float dt)
        {

#if UNITY_EDITOR
            //SendBlockState();
            //if (Stepping && GoForward == GFF_INVALID) return;
#endif
            

            //foreach(var o in m_addObjects)
            //{
            //    var n = o.Value;
            //    if (n.ViewData != null)
            //    {
            //        StateScriptEntity.CreateViewObjectCallback(n);
            //        if (n.SSObject != null)
            //        {
            //            n.SSObject.InitScriptView();
            //        }
            //        n.ViewData = null;
            //    }
            //}
            var vl = m_objects.ValueList;
            foreach (var n in vl)
            {
                //if (n.ViewData != null)
                //{
                //    StateScriptEntity.CreateViewObjectCallback(n);
                //    if (n.SSObject != null)
                //    {
                //        n.SSObject.InitScriptView();
                //    }
                //    n.ViewData = null;
                //}

                if (n.SSObject != null)
                {
                    n.SSObject.Update(dt);

                }
                
            }

        }

        //public void LateUpdate()
        //{

        //}


    }


}
