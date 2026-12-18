using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace com.buf.battlescriptx
{
    public class OVMStack<T> //:Singleton<OVMStack<T>>
    {
        private static Stack<T> m_stack = new Stack<T>();

        public static void Push(T val)
        {
            m_stack.Push(val);
        }
        public static T Pop()
        {
            return m_stack.Pop();
        }
        public static T Peek()
        {            
            return m_stack.Peek();
        }

        public static void Clear()
        {
            if (m_stack.Count > 0)
            {                
                m_stack.Clear();
            }
        }

        public static int Count()
        {
            return m_stack.Count;
        }
        public override string ToString()
        {
            return string.Format("{0} count = {1}",this.GetType().FullName, OVMStack<T>.m_stack.Count);
        }
    }
}
