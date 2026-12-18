using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace com.buf.battlescriptx
{

    public class HashedLinkedList<Key , Value>
    {
        LinkedList<Value> m_valueList = new LinkedList<Value>();
        Dictionary<Key, LinkedListNode<Value>> m_mapping = new Dictionary<Key, LinkedListNode<Value>>();

        public LinkedList<Value> ValueList { get { return m_valueList; } }
        public void AddLast(Key key , Value val)
        {
            var node = m_valueList.AddLast(val);
            m_mapping[key] = node;
        }
        public Value Get(Key iId)
        {
            LinkedListNode<Value> res;
            if (m_mapping.TryGetValue(iId,out res))
            {
                return res.Value;
            }

            return default(Value);
        }

        public void Clear()
        {
            m_valueList.Clear();
            m_mapping.Clear();
        }

        public void Remove(Key iId)
        {
            LinkedListNode<Value> node;
            if(m_mapping.TryGetValue(iId , out node))
            {
                m_valueList.Remove(node);
                m_mapping.Remove(iId);
            }
        }

    }
}
