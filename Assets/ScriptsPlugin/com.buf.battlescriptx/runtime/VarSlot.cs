using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.buf.battlescriptx
{
    public class VarSlot<T>
    {
        protected Dictionary<uint, T> m_id2Values = new Dictionary<uint, T>();
        protected Dictionary<string, T> m_string2Values = new Dictionary<string, T>();

        public void SetValueByName(string name , T val)
        {
#if UNITY_EDITOR
            if (string.IsNullOrEmpty(name))
            {
                throw new Exception("VarSlot.SetValueByName , name is empty");
            }
#endif

            m_string2Values[name] = val;
        }

        public void SetValueById(uint id, T val)
        {
            m_id2Values[id] = val;
        }

        public T GetValueByName(string name)
        {
            T res;
            if (m_string2Values.TryGetValue(name , out res))
            {
                return res;
            }            
            return default(T);
        }

        public T GetValueById(uint id)
        {
            T res;
            if (m_id2Values.TryGetValue(id, out res))
            {
                return res;
            }
            return default(T);
        }

        public bool ContainsKey(uint fid)
        {
            return m_id2Values.ContainsKey(fid);
        }

        public bool ContainsKey(string name)
        {
            return m_string2Values.ContainsKey(name);
        }
    }
}
