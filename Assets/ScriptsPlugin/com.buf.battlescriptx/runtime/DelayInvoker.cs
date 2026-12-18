using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace com.buf.battlescriptx
{
    public struct DelayAction
    {
        public uint nnvolkFrame;
        public Action action;
        public string key;
    }
    public class DelayInvoker
    {
        private static DelayInvoker _instance ;
        public static DelayInvoker Instance {
            get
            {
                if (_instance == null) _instance = new DelayInvoker();
                return _instance;
            }
        }

        //private List<DelayAction> m_actions = new List<DelayAction>(32);

        private LinkedList<DelayAction> m_linkActions = new LinkedList<DelayAction>();
        Dictionary<string, bool> m_keyMap = new Dictionary<string, bool>();
        private int m_frameCount = 0;
        public void Append(uint delayFrame , Action action ,string key = null)
        {
            if (delayFrame == 0) delayFrame = 1;
            if (action == null) return;
            //m_actions.Add(new DelayAction() { InvolkFrame = (uint)(Time.frameCount + delayFrame), action = action });
            if (key != null && m_keyMap.ContainsKey(key)) return; 
            m_linkActions.AddLast(new DelayAction() { nnvolkFrame = (uint)(m_frameCount + delayFrame), action = action ,key = key});
            if (key != null) m_keyMap[key] = true;
        }

        //private List<int> _deleted = new List<int>();
        public void Involk()
        {
            var node = m_linkActions.First;
            //if (node == null) return;
            while(node != null)
            {
                var a = node.Value;
                var next = node.Next;
                if (a.nnvolkFrame <= m_frameCount)
                {
                    
                    if (node.Value.key != null)
                    {
                        m_keyMap.Remove(node.Value.key);
                    }
                    m_linkActions.Remove(node);
                    a.action();
                };
                node = next;
            }

            ++m_frameCount;
            //_deleted.Clear();
            //for (int i = 0; i < m_actions.Count; i++)
            //{
            //    var a = m_actions[i];
            //if (a.InvolkFrame >= Time.frameCount)
            //{
            //    a.action();
            //    _deleted.Add(i);
            //};
            //}

            //for (int i = _deleted.Count-1; i >=0; --i)
            //{
            //    m_actions.RemoveAt(i);
            //}
        }

        public void Clear()
        {
            m_linkActions.Clear();
            m_keyMap.Clear();
        }
    }
}
