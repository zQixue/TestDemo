using System;
using System.Collections.Generic;
using System.IO;
using com.buf.battlescriptx;

namespace com.buf.battlescriptx
{
    public partial class AgentFunction
    {
        private List<OVMOperate> m_binCodes;

        public static AgentFunction Load(BinaryReader br)
        {
            var _function = new AgentFunction();
            _function._Load(br);

#if !SS_VM_NOT_USE_DELEGATE
            if (_function.m_delegateCodes == null || _function.m_delegateCodes.Count <= 0)
#else
            if (_function.m_binCodes == null || _function.m_binCodes.Count <= 0)
#endif
            {
                return null;
            }
            return _function;
        }

        private void _Load(BinaryReader br)
        {
            do
            {
                var op = LoadVmCode(br);
                if (op.operate == OVMDefines.OP_EOF)
                {
                    break;
                }
#if SS_VM_NOT_USE_DELEGATE
                if (m_binCodes == null) m_binCodes = new List<OVMOperate>();
                m_binCodes.Add(op);
#else
                if (m_delegateCodes == null) m_delegateCodes = new List<Func<StateScript, int>>();
                var func = GetVMRunDelegate(op);
                m_delegateCodes.Add(func);
#endif
            }
            while (true);
        }

#if !SS_VM_NOT_USE_DELEGATE
        public List<Func<StateScript, int>> m_delegateCodes;

        public void Run(AgentObjBase agent, StateScript scriptIn)
        {
            int iIdx = 0;
            while (iIdx < m_delegateCodes.Count)
            {
                var c = m_delegateCodes[iIdx];
                if (c == null)
                {
                    break;
                }
                var step = c(scriptIn);
                ++iIdx;
                if (step != 0) iIdx += step;
            }
        }
#else
        public void Run(AgentObjBase agent, StateScript script)
        {
            if (m_binCodes == null) return;
            int iIdx = 0;
            while (iIdx < m_binCodes.Count)
            {
                var c = m_binCodes[iIdx];
                if (c.operate == 19998)
                {
                    break;
                }
                var step = RunVmCode(c, agent, script);
                ++iIdx;
                if (step != 0) iIdx += step;
            }
        }
#endif

#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
        public static void CheckStacks()
        {
            Assert(OVMStack<int>.Count() == 0);
            Assert(OVMStack<uint>.Count() == 0);
            Assert(OVMStack<float>.Count() == 0);
            Assert(OVMStack<double>.Count() == 0);
            Assert(OVMStack<long>.Count() == 0);
            Assert(OVMStack<ulong>.Count() == 0);
            Assert(OVMStack<bool>.Count() == 0);
            Assert(OVMStack<UnityEngine.Vector2>.Count() == 0);
            Assert(OVMStack<UnityEngine.Vector3>.Count() == 0);
            Assert(OVMStack<object>.Count() == 0);
        }

        public static void Assert(bool res)
        {
            if (!res)
            {
                throw new Exception("堆栈错误");
            }
        }
#endif
    }
}