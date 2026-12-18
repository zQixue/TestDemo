using System;
using System.Collections;
using System.Collections.Generic;
using com.buf.battlescriptx;
using System.IO;
using BehaviorTree.Game;
namespace com.buf.battlescriptx
{
    public partial class AgentFunction
    {
#if !SS_VM_NOT_USE_DELEGATE
        public static Func<StateScript, int> f_1000 =  (script) =>
        {
            OVMStack<int>.Push((int)(OVMStack<int>.Pop() + OVMStack<int>.Pop()));
            return 0;
        };
        public static Func<StateScript, int> f_1001 =  (script) =>
        {
            OVMStack<uint>.Push((uint)(OVMStack<uint>.Pop() + OVMStack<uint>.Pop()));
            return 0;
        };
        public static Func<StateScript, int> f_1002 =  (script) =>
        {
            OVMStack<float>.Push((float)(OVMStack<float>.Pop() + OVMStack<float>.Pop()));
            return 0;
        };
        public static Func<StateScript, int> f_1003 =  (script) =>
        {
            OVMStack<double>.Push((double)(OVMStack<double>.Pop() + OVMStack<double>.Pop()));
            return 0;
        };
        public static Func<StateScript, int> f_1004 =  (script) =>
        {
            OVMStack<long>.Push((long)(OVMStack<long>.Pop() + OVMStack<long>.Pop()));
            return 0;
        };
        public static Func<StateScript, int> f_1005 =  (script) =>
        {
            OVMStack<ulong>.Push((ulong)(OVMStack<ulong>.Pop() + OVMStack<ulong>.Pop()));
            return 0;
        };
        public static Func<StateScript, int> f_1010 =  (script) =>
        {
            OVMStack<UnityValue<UnityVector3>>.Push((UnityValue<UnityVector3>)(OVMStack<UnityValue<UnityVector3>>.Pop() + OVMStack<UnityValue<UnityVector3>>.Pop()));
            return 0;
        };
        public static Func<StateScript, int> f_1011 =  (script) =>
        {
            OVMStack<UnityValue<UnityVector2>>.Push((UnityValue<UnityVector2>)(OVMStack<UnityValue<UnityVector2>>.Pop() + OVMStack<UnityValue<UnityVector2>>.Pop()));
            return 0;
        };
        public static Func<StateScript, int> f_1100 =  (script) =>
        {
            var _p2 = OVMStack<int>.Pop();
            OVMStack<int>.Push((int)(OVMStack<int>.Pop() - _p2));
            return 0;
        };
        public static Func<StateScript, int> f_1101 =  (script) =>
        {
            var _p2 = OVMStack<uint>.Pop();
            OVMStack<uint>.Push((uint)(OVMStack<uint>.Pop() - _p2));
            return 0;
        };
        public static Func<StateScript, int> f_1102 =  (script) =>
        {
            var _p2 = OVMStack<float>.Pop();
            OVMStack<float>.Push((float)(OVMStack<float>.Pop() - _p2));
            return 0;
        };
        public static Func<StateScript, int> f_1103 =  (script) =>
        {
            var _p2 = OVMStack<double>.Pop();
            OVMStack<double>.Push((double)(OVMStack<double>.Pop() - _p2));
            return 0;
        };
        public static Func<StateScript, int> f_1104 =  (script) =>
        {
            var _p2 = OVMStack<long>.Pop();
            OVMStack<long>.Push((long)(OVMStack<long>.Pop() - _p2));
            return 0;
        };
        public static Func<StateScript, int> f_1105 =  (script) =>
        {
            var _p2 = OVMStack<ulong>.Pop();
            OVMStack<ulong>.Push((ulong)(OVMStack<ulong>.Pop() - _p2));
            return 0;
        };
        public static Func<StateScript, int> f_1110 =  (script) =>
        {
            var _p2 = OVMStack<UnityValue<UnityVector3>>.Pop();
            OVMStack<UnityValue<UnityVector3>>.Push((UnityValue<UnityVector3>)(OVMStack<UnityValue<UnityVector3>>.Pop() - _p2));
            return 0;
        };
        public static Func<StateScript, int> f_1111 =  (script) =>
        {
            var _p2 = OVMStack<UnityValue<UnityVector2>>.Pop();
            OVMStack<UnityValue<UnityVector2>>.Push((UnityValue<UnityVector2>)(OVMStack<UnityValue<UnityVector2>>.Pop() - _p2));
            return 0;
        };
        public static Func<StateScript, int> f_1200 =  (script) =>
        {

            OVMStack<int>.Push((int)(OVMStack<int>.Pop()*OVMStack<int>.Pop()));
            return 0;
        };
        public static Func<StateScript, int> f_1201 =  (script) =>
        {

            OVMStack<uint>.Push((uint)(OVMStack<uint>.Pop()*OVMStack<uint>.Pop()));
            return 0;
        };
        public static Func<StateScript, int> f_1202 =  (script) =>
        {

            OVMStack<float>.Push((float)(OVMStack<float>.Pop()*OVMStack<float>.Pop()));
            return 0;
        };
        public static Func<StateScript, int> f_1203 =  (script) =>
        {

            OVMStack<double>.Push((double)(OVMStack<double>.Pop()*OVMStack<double>.Pop()));
            return 0;
        };
        public static Func<StateScript, int> f_1204 =  (script) =>
        {

            OVMStack<long>.Push((long)(OVMStack<long>.Pop()*OVMStack<long>.Pop()));
            return 0;
        };
        public static Func<StateScript, int> f_1205 =  (script) =>
        {

            OVMStack<ulong>.Push((ulong)(OVMStack<ulong>.Pop()*OVMStack<ulong>.Pop()));
            return 0;
        };
        public static Func<StateScript, int> f_1300 =  (script) =>
        {
            var _p2 = OVMStack<int>.Pop();

            OVMStack<int>.Push((int)(OVMStack<int>.Pop() / _p2));
            return 0;
        };
        public static Func<StateScript, int> f_1301 =  (script) =>
        {
            var _p2 = OVMStack<uint>.Pop();

            OVMStack<uint>.Push((uint)(OVMStack<uint>.Pop() / _p2));
            return 0;
        };
        public static Func<StateScript, int> f_1302 =  (script) =>
        {
            var _p2 = OVMStack<float>.Pop();

            OVMStack<float>.Push((float)(OVMStack<float>.Pop() / _p2));
            return 0;
        };
        public static Func<StateScript, int> f_1303 =  (script) =>
        {
            var _p2 = OVMStack<double>.Pop();

            OVMStack<double>.Push((double)(OVMStack<double>.Pop() / _p2));
            return 0;
        };
        public static Func<StateScript, int> f_1304 =  (script) =>
        {
            var _p2 = OVMStack<long>.Pop();

            OVMStack<long>.Push((long)(OVMStack<long>.Pop() / _p2));
            return 0;
        };
        public static Func<StateScript, int> f_1305 =  (script) =>
        {
            var _p2 = OVMStack<ulong>.Pop();

            OVMStack<ulong>.Push((ulong)(OVMStack<ulong>.Pop() / _p2));
            return 0;
        };
        public static Func<StateScript, int> f_1400 =  (script) =>
        {
            var _p2 = OVMStack<int>.Pop();

            OVMStack<int>.Push((int)(OVMStack<int>.Pop() / _p2));
            return 0;
        };
        public static Func<StateScript, int> f_1401 =  (script) =>
        {
            var _p2 = OVMStack<uint>.Pop();

            OVMStack<uint>.Push((uint)(OVMStack<uint>.Pop() / _p2));
            return 0;
        };
        public static Func<StateScript, int> f_1404 =  (script) =>
        {
            var _p2 = OVMStack<long>.Pop();

            OVMStack<long>.Push((long)(OVMStack<long>.Pop() / _p2));
            return 0;
        };
        public static Func<StateScript, int> f_1405 =  (script) =>
        {
            var _p2 = OVMStack<ulong>.Pop();

            OVMStack<ulong>.Push((ulong)(OVMStack<ulong>.Pop() / _p2));
            return 0;
        };
        public static Func<StateScript, int> f_1500 =  (script) =>
        {
            var _p2 = OVMStack<int>.Pop();

            OVMStack<int>.Push((int)(OVMStack<int>.Pop() % _p2));
            return 0;
        };
        public static Func<StateScript, int> f_1501 =  (script) =>
        {
            var _p2 = OVMStack<uint>.Pop();

            OVMStack<uint>.Push((uint)(OVMStack<uint>.Pop() % _p2));
            return 0;
        };
        public static Func<StateScript, int> f_1504 =  (script) =>
        {
            var _p2 = OVMStack<long>.Pop();

            OVMStack<long>.Push((long)(OVMStack<long>.Pop() % _p2));
            return 0;
        };
        public static Func<StateScript, int> f_1505 =  (script) =>
        {
            var _p2 = OVMStack<ulong>.Pop();

            OVMStack<ulong>.Push((ulong)(OVMStack<ulong>.Pop() % _p2));
            return 0;
        };
        public static Func<StateScript, int> f_2000 =  (script) =>
        {
            var _p2 = OVMStack<int>.Pop();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            var _p1 = OVMStack<int>.Peek();
#endif
            OVMStack<bool>.Push(OVMStack<int>.Pop() > _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} > {1} 结果 {2}", _p1, _p2, _p1 > _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
        public static Func<StateScript, int> f_2001 =  (script) =>
        {
            var _p2 = OVMStack<uint>.Pop();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            var _p1 = OVMStack<uint>.Peek();
#endif
            OVMStack<bool>.Push(OVMStack<uint>.Pop() > _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} > {1} 结果 {2}", _p1, _p2, _p1 > _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
        public static Func<StateScript, int> f_2002 =  (script) =>
        {
            var _p2 = OVMStack<float>.Pop();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            var _p1 = OVMStack<float>.Peek();
#endif
            OVMStack<bool>.Push(OVMStack<float>.Pop() > _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} > {1} 结果 {2}", _p1, _p2, _p1 > _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
        public static Func<StateScript, int> f_2003 =  (script) =>
        {
            var _p2 = OVMStack<double>.Pop();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            var _p1 = OVMStack<double>.Peek();
#endif
            OVMStack<bool>.Push(OVMStack<double>.Pop() > _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} > {1} 结果 {2}", _p1, _p2, _p1 > _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
        public static Func<StateScript, int> f_2004 =  (script) =>
        {
            var _p2 = OVMStack<long>.Pop();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            var _p1 = OVMStack<long>.Peek();
#endif
            OVMStack<bool>.Push(OVMStack<long>.Pop() > _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} > {1} 结果 {2}", _p1, _p2, _p1 > _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
        public static Func<StateScript, int> f_2005 =  (script) =>
        {
            var _p2 = OVMStack<ulong>.Pop();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            var _p1 = OVMStack<ulong>.Peek();
#endif
            OVMStack<bool>.Push(OVMStack<ulong>.Pop() > _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} > {1} 结果 {2}", _p1, _p2, _p1 > _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
        public static Func<StateScript, int> f_2100 =  (script) =>
        {
            var _p2 = OVMStack<int>.Pop();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            var _p1 = OVMStack<int>.Peek();
#endif
            OVMStack<bool>.Push(OVMStack<int>.Pop() >= _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} >= {1} 结果 {2}", _p1, _p2, _p1 >= _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
        public static Func<StateScript, int> f_2101 =  (script) =>
        {
            var _p2 = OVMStack<uint>.Pop();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            var _p1 = OVMStack<uint>.Peek();
#endif
            OVMStack<bool>.Push(OVMStack<uint>.Pop() >= _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} >= {1} 结果 {2}", _p1, _p2, _p1 >= _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
        public static Func<StateScript, int> f_2102 =  (script) =>
        {
            var _p2 = OVMStack<float>.Pop();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            var _p1 = OVMStack<float>.Peek();
#endif
            OVMStack<bool>.Push(OVMStack<float>.Pop() >= _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} >= {1} 结果 {2}", _p1, _p2, _p1 >= _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
        public static Func<StateScript, int> f_2103 =  (script) =>
        {
            var _p2 = OVMStack<double>.Pop();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            var _p1 = OVMStack<double>.Peek();
#endif
            OVMStack<bool>.Push(OVMStack<double>.Pop() >= _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} >= {1} 结果 {2}", _p1, _p2, _p1 >= _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
        public static Func<StateScript, int> f_2104 =  (script) =>
        {
            var _p2 = OVMStack<long>.Pop();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            var _p1 = OVMStack<long>.Peek();
#endif
            OVMStack<bool>.Push(OVMStack<long>.Pop() >= _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} >= {1} 结果 {2}", _p1, _p2, _p1 >= _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
        public static Func<StateScript, int> f_2105 =  (script) =>
        {
            var _p2 = OVMStack<ulong>.Pop();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            var _p1 = OVMStack<ulong>.Peek();
#endif
            OVMStack<bool>.Push(OVMStack<ulong>.Pop() >= _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} >= {1} 结果 {2}", _p1, _p2, _p1 >= _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
        public static Func<StateScript, int> f_2200 =  (script) =>
        {
            var _p2 = OVMStack<int>.Pop();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            var _p1 = OVMStack<int>.Peek();
#endif
            OVMStack<bool>.Push(OVMStack<int>.Pop() < _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} < {1} 结果 {2}", _p1, _p2, _p1 < _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
        public static Func<StateScript, int> f_2201 =  (script) =>
        {
            var _p2 = OVMStack<uint>.Pop();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            var _p1 = OVMStack<uint>.Peek();
#endif
            OVMStack<bool>.Push(OVMStack<uint>.Pop() < _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} < {1} 结果 {2}", _p1, _p2, _p1 < _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
        public static Func<StateScript, int> f_2202 =  (script) =>
        {
            var _p2 = OVMStack<float>.Pop();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            var _p1 = OVMStack<float>.Peek();
#endif
            OVMStack<bool>.Push(OVMStack<float>.Pop() < _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} < {1} 结果 {2}", _p1, _p2, _p1 < _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
        public static Func<StateScript, int> f_2203 =  (script) =>
        {
            var _p2 = OVMStack<double>.Pop();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            var _p1 = OVMStack<double>.Peek();
#endif
            OVMStack<bool>.Push(OVMStack<double>.Pop() < _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} < {1} 结果 {2}", _p1, _p2, _p1 < _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
        public static Func<StateScript, int> f_2204 =  (script) =>
        {
            var _p2 = OVMStack<long>.Pop();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            var _p1 = OVMStack<long>.Peek();
#endif
            OVMStack<bool>.Push(OVMStack<long>.Pop() < _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} < {1} 结果 {2}", _p1, _p2, _p1 < _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
        public static Func<StateScript, int> f_2205 =  (script) =>
        {
            var _p2 = OVMStack<ulong>.Pop();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            var _p1 = OVMStack<ulong>.Peek();
#endif
            OVMStack<bool>.Push(OVMStack<ulong>.Pop() < _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} < {1} 结果 {2}", _p1, _p2, _p1 < _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
        public static Func<StateScript, int> f_2300 =  (script) =>
        {
            var _p2 = OVMStack<int>.Pop();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            var _p1 = OVMStack<int>.Peek();
#endif
            OVMStack<bool>.Push(OVMStack<int>.Pop() <= _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} <= {1} 结果 {2}", _p1, _p2, _p1 <= _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
        public static Func<StateScript, int> f_2301 =  (script) =>
        {
            var _p2 = OVMStack<uint>.Pop();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            var _p1 = OVMStack<uint>.Peek();
#endif
            OVMStack<bool>.Push(OVMStack<uint>.Pop() <= _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} <= {1} 结果 {2}", _p1, _p2, _p1 <= _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
        public static Func<StateScript, int> f_2302 =  (script) =>
        {
            var _p2 = OVMStack<float>.Pop();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            var _p1 = OVMStack<float>.Peek();
#endif
            OVMStack<bool>.Push(OVMStack<float>.Pop() <= _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} <= {1} 结果 {2}", _p1, _p2, _p1 <= _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
        public static Func<StateScript, int> f_2303 =  (script) =>
        {
            var _p2 = OVMStack<double>.Pop();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            var _p1 = OVMStack<double>.Peek();
#endif
            OVMStack<bool>.Push(OVMStack<double>.Pop() <= _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} <= {1} 结果 {2}", _p1, _p2, _p1 <= _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
        public static Func<StateScript, int> f_2304 =  (script) =>
        {
            var _p2 = OVMStack<long>.Pop();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            var _p1 = OVMStack<long>.Peek();
#endif
            OVMStack<bool>.Push(OVMStack<long>.Pop() <= _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} <= {1} 结果 {2}", _p1, _p2, _p1 <= _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
        public static Func<StateScript, int> f_2305 =  (script) =>
        {
            var _p2 = OVMStack<ulong>.Pop();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            var _p1 = OVMStack<ulong>.Peek();
#endif
            OVMStack<bool>.Push(OVMStack<ulong>.Pop() <= _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} <= {1} 结果 {2}", _p1, _p2, _p1 <= _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
        public static Func<StateScript, int> f_2400 =  (script) =>
        {
            var _p2 = OVMStack<int>.Pop();
            var _p1 = OVMStack<int>.Pop();
            OVMStack<bool>.Push(_p1 == _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} == {1} 结果 {2}", _p1, _p2, _p1 == _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
#else
        public static Func<StateScript, int> f_2400 =  (script) =>
        {
            OVMStack<bool>.Push(OVMStack<int>.Pop() == OVMStack<int>.Pop());
            return 0;
        };
#endif
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
        public static Func<StateScript, int> f_2401 =  (script) =>
        {
            var _p2 = OVMStack<uint>.Pop();
            var _p1 = OVMStack<uint>.Pop();
            OVMStack<bool>.Push(_p1 == _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} == {1} 结果 {2}", _p1, _p2, _p1 == _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
#else
        public static Func<StateScript, int> f_2401 =  (script) =>
        {
            OVMStack<bool>.Push(OVMStack<uint>.Pop() == OVMStack<uint>.Pop());
            return 0;
        };
#endif
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
        public static Func<StateScript, int> f_2402 =  (script) =>
        {
            var _p2 = OVMStack<float>.Pop();
            var _p1 = OVMStack<float>.Pop();
            OVMStack<bool>.Push(_p1 == _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} == {1} 结果 {2}", _p1, _p2, _p1 == _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
#else
        public static Func<StateScript, int> f_2402 =  (script) =>
        {
            OVMStack<bool>.Push(OVMStack<float>.Pop() == OVMStack<float>.Pop());
            return 0;
        };
#endif
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
        public static Func<StateScript, int> f_2403 =  (script) =>
        {
            var _p2 = OVMStack<double>.Pop();
            var _p1 = OVMStack<double>.Pop();
            OVMStack<bool>.Push(_p1 == _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} == {1} 结果 {2}", _p1, _p2, _p1 == _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
#else
        public static Func<StateScript, int> f_2403 =  (script) =>
        {
            OVMStack<bool>.Push(OVMStack<double>.Pop() == OVMStack<double>.Pop());
            return 0;
        };
#endif
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
        public static Func<StateScript, int> f_2404 =  (script) =>
        {
            var _p2 = OVMStack<long>.Pop();
            var _p1 = OVMStack<long>.Pop();
            OVMStack<bool>.Push(_p1 == _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} == {1} 结果 {2}", _p1, _p2, _p1 == _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
#else
        public static Func<StateScript, int> f_2404 =  (script) =>
        {
            OVMStack<bool>.Push(OVMStack<long>.Pop() == OVMStack<long>.Pop());
            return 0;
        };
#endif
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
        public static Func<StateScript, int> f_2405 =  (script) =>
        {
            var _p2 = OVMStack<ulong>.Pop();
            var _p1 = OVMStack<ulong>.Pop();
            OVMStack<bool>.Push(_p1 == _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} == {1} 结果 {2}", _p1, _p2, _p1 == _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
#else
        public static Func<StateScript, int> f_2405 =  (script) =>
        {
            OVMStack<bool>.Push(OVMStack<ulong>.Pop() == OVMStack<ulong>.Pop());
            return 0;
        };
#endif
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
        public static Func<StateScript, int> f_2408 =  (script) =>
        {
            var _p2 = OVMStack<bool>.Pop();
            var _p1 = OVMStack<bool>.Pop();
            OVMStack<bool>.Push(_p1 == _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} == {1} 结果 {2}", _p1, _p2, _p1 == _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
#else
        public static Func<StateScript, int> f_2408 =  (script) =>
        {
            OVMStack<bool>.Push(OVMStack<bool>.Pop() == OVMStack<bool>.Pop());
            return 0;
        };
#endif
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
        public static Func<StateScript, int> f_2410 =  (script) =>
        {
            var _p2 = OVMStack<UnityValue<UnityVector3>>.Pop();
            var _p1 = OVMStack<UnityValue<UnityVector3>>.Pop();
            OVMStack<bool>.Push(_p1 == _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} == {1} 结果 {2}", _p1, _p2, _p1 == _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
#else
        public static Func<StateScript, int> f_2410 =  (script) =>
        {
            OVMStack<bool>.Push(OVMStack<UnityValue<UnityVector3>>.Pop() == OVMStack<UnityValue<UnityVector3>>.Pop());
            return 0;
        };
#endif
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
        public static Func<StateScript, int> f_2411 =  (script) =>
        {
            var _p2 = OVMStack<UnityValue<UnityVector2>>.Pop();
            var _p1 = OVMStack<UnityValue<UnityVector2>>.Pop();
            OVMStack<bool>.Push(_p1 == _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} == {1} 结果 {2}", _p1, _p2, _p1 == _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
#else
        public static Func<StateScript, int> f_2411 =  (script) =>
        {
            OVMStack<bool>.Push(OVMStack<UnityValue<UnityVector2>>.Pop() == OVMStack<UnityValue<UnityVector2>>.Pop());
            return 0;
        };
#endif
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
        public static Func<StateScript, int> f_2420 =  (script) =>
        {
            var _p2 = OVMStack<int>.Pop();
            var _p1 = OVMStack<int>.Pop();
            OVMStack<bool>.Push(_p1 == _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} == {1} 结果 {2}", _p1, _p2, _p1 == _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
#else
        public static Func<StateScript, int> f_2420 =  (script) =>
        {

            OVMStack<bool>.Push(OVMStack<int>.Pop() == OVMStack<int>.Pop());
            return 0;
        };
#endif
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
        public static Func<StateScript, int> f_2421 =  (script) =>
        {
            var _p2 = OVMStack<object>.Pop();
            var _p1 = OVMStack<object>.Pop();
            OVMStack<bool>.Push(_p1 == _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} == {1} 结果 {2}", _p1 == null ? "null" : _p1.ToString(), _p2 == null ? "null" : _p2.ToString(), _p1 == _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
#else
        public static Func<StateScript, int> f_2421 =  (script) =>
        {

            OVMStack<bool>.Push(OVMStack<object>.Pop() == OVMStack<object>.Pop());
            return 0;
        };
#endif
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
#else
#endif
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
        public static Func<StateScript, int> f_2500 =  (script) =>
        {
            var _p2 = OVMStack<int>.Pop();
            var _p1 = OVMStack<int>.Pop();
            OVMStack<bool>.Push(_p1 != _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} != {1} 结果 {2}", _p1, _p2, _p1 != _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
#else
        public static Func<StateScript, int> f_2500 =  (script) =>
        {
            OVMStack<bool>.Push(OVMStack<int>.Pop() != OVMStack<int>.Pop());
            return 0;
        };
#endif
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
        public static Func<StateScript, int> f_2501 =  (script) =>
        {
            var _p2 = OVMStack<uint>.Pop();
            var _p1 = OVMStack<uint>.Pop();
            OVMStack<bool>.Push(_p1 != _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} != {1} 结果 {2}", _p1, _p2, _p1 != _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
#else
        public static Func<StateScript, int> f_2501 =  (script) =>
        {
            OVMStack<bool>.Push(OVMStack<uint>.Pop() != OVMStack<uint>.Pop());
            return 0;
        };
#endif
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
        public static Func<StateScript, int> f_2502 =  (script) =>
        {
            var _p2 = OVMStack<float>.Pop();
            var _p1 = OVMStack<float>.Pop();
            OVMStack<bool>.Push(_p1 != _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} != {1} 结果 {2}", _p1, _p2, _p1 != _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
#else
        public static Func<StateScript, int> f_2502 =  (script) =>
        {
            OVMStack<bool>.Push(OVMStack<float>.Pop() != OVMStack<float>.Pop());
            return 0;
        };
#endif
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
        public static Func<StateScript, int> f_2503 =  (script) =>
        {
            var _p2 = OVMStack<double>.Pop();
            var _p1 = OVMStack<double>.Pop();
            OVMStack<bool>.Push(_p1 != _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} != {1} 结果 {2}", _p1, _p2, _p1 != _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
#else
        public static Func<StateScript, int> f_2503 =  (script) =>
        {
            OVMStack<bool>.Push(OVMStack<double>.Pop() != OVMStack<double>.Pop());
            return 0;
        };
#endif
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
        public static Func<StateScript, int> f_2504 =  (script) =>
        {
            var _p2 = OVMStack<long>.Pop();
            var _p1 = OVMStack<long>.Pop();
            OVMStack<bool>.Push(_p1 != _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} != {1} 结果 {2}", _p1, _p2, _p1 != _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
#else
        public static Func<StateScript, int> f_2504 =  (script) =>
        {
            OVMStack<bool>.Push(OVMStack<long>.Pop() != OVMStack<long>.Pop());
            return 0;
        };
#endif
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
        public static Func<StateScript, int> f_2505 =  (script) =>
        {
            var _p2 = OVMStack<ulong>.Pop();
            var _p1 = OVMStack<ulong>.Pop();
            OVMStack<bool>.Push(_p1 != _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} != {1} 结果 {2}", _p1, _p2, _p1 != _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
#else
        public static Func<StateScript, int> f_2505 =  (script) =>
        {
            OVMStack<bool>.Push(OVMStack<ulong>.Pop() != OVMStack<ulong>.Pop());
            return 0;
        };
#endif
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
        public static Func<StateScript, int> f_2508 =  (script) =>
        {
            var _p2 = OVMStack<bool>.Pop();
            var _p1 = OVMStack<bool>.Pop();
            OVMStack<bool>.Push(_p1 != _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} != {1} 结果 {2}", _p1, _p2, _p1 != _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
#else
        public static Func<StateScript, int> f_2508 =  (script) =>
        {
            OVMStack<bool>.Push(OVMStack<bool>.Pop() != OVMStack<bool>.Pop());
            return 0;
        };
#endif
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
        public static Func<StateScript, int> f_2510 =  (script) =>
        {
            var _p2 = OVMStack<UnityValue<UnityVector3>>.Pop();
            var _p1 = OVMStack<UnityValue<UnityVector3>>.Pop();
            OVMStack<bool>.Push(_p1 != _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} != {1} 结果 {2}", _p1, _p2, _p1 != _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
#else
        public static Func<StateScript, int> f_2510 =  (script) =>
        {
            OVMStack<bool>.Push(OVMStack<UnityValue<UnityVector3>>.Pop() != OVMStack<UnityValue<UnityVector3>>.Pop());
            return 0;
        };
#endif
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
        public static Func<StateScript, int> f_2511 =  (script) =>
        {
            var _p2 = OVMStack<UnityValue<UnityVector2>>.Pop();
            var _p1 = OVMStack<UnityValue<UnityVector2>>.Pop();
            OVMStack<bool>.Push(_p1 != _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} != {1} 结果 {2}", _p1, _p2, _p1 != _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
#else
        public static Func<StateScript, int> f_2511 =  (script) =>
        {
            OVMStack<bool>.Push(OVMStack<UnityValue<UnityVector2>>.Pop() != OVMStack<UnityValue<UnityVector2>>.Pop());
            return 0;
        };
#endif
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
        public static Func<StateScript, int> f_2520 =  (script) =>
        {
            var _p2 = OVMStack<int>.Pop();
            var _p1 = OVMStack<int>.Pop();
            OVMStack<bool>.Push(_p1 != _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} != {1} 结果 {2}", _p1, _p2, _p1 != _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
#else
        public static Func<StateScript, int> f_2520 =  (script) =>
        {

            OVMStack<bool>.Push(OVMStack<int>.Pop() != OVMStack<int>.Pop());
            return 0;
        };
#endif
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
        public static Func<StateScript, int> f_2521 =  (script) =>
        {
            var _p2 = OVMStack<object>.Pop();
            var _p1 = OVMStack<object>.Pop();
            OVMStack<bool>.Push(_p1 != _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} != {1} 结果 {2}", _p1 == null ? "null" : _p1.ToString(), _p2 == null ? "null" : _p2.ToString(), _p1 != _p2 ? "true" : "false"));
            }
#endif
            return 0;
        };
#else
        public static Func<StateScript, int> f_2521 =  (script) =>
        {

            OVMStack<bool>.Push(OVMStack<object>.Pop() != OVMStack<object>.Pop());
            return 0;
        };
#endif
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
#else
#endif
        public static Func<StateScript, int> f_3010 = (script) =>
        {
            var z = OVMStack<float>.Pop();
            var y = OVMStack<float>.Pop();
            var x = OVMStack<float>.Pop();
            OVMStack<UnityValue<UnityVector3>>.Push(new UnityValue<UnityVector3>(x, y, z));
            return 0;
        };
        public static Func<StateScript, int> f_3011 = (script) =>
        {
            var y = OVMStack<float>.Pop();
            var x = OVMStack<float>.Pop();
            OVMStack<UnityValue<UnityVector2>>.Push(new UnityValue<UnityVector2>(x, y));
            return 0;
        };
        public static Func<StateScript, int> f_3021 = (script) =>
        {
            throw new Exception("Push object is invalid");
        };
        public static Func<StateScript, int> f_3022 = (script) =>
        {
            throw new Exception("Push struct is invalid");
        };
        public static Func<StateScript, int> f_3100 = (script) =>
        {
            OVMStack<int>.Pop();
            return 0;
        };
        public static Func<StateScript, int> f_3101 = (script) =>
        {
            OVMStack<uint>.Pop();
            return 0;
        };
        public static Func<StateScript, int> f_3102 = (script) =>
        {
            OVMStack<float>.Pop();
            return 0;
        };
        public static Func<StateScript, int> f_3103 = (script) =>
        {
            OVMStack<double>.Pop();
            return 0;
        };
        public static Func<StateScript, int> f_3104 = (script) =>
        {
            OVMStack<long>.Pop();
            return 0;
        };
        public static Func<StateScript, int> f_3105 = (script) =>
        {
            OVMStack<ulong>.Pop();
            return 0;
        };
        public static Func<StateScript, int> f_3108 = (script) =>
        {
            OVMStack<bool>.Pop();
            return 0;
        };
        public static Func<StateScript, int> f_3110 = (script) =>
        {
            OVMStack<UnityValue<UnityVector3>>.Pop();
            return 0;
        };
        public static Func<StateScript, int> f_3111 = (script) =>
        {
            OVMStack<UnityValue<UnityVector2>>.Pop();
            return 0;
        };
        public static Func<StateScript, int> f_3120 = (script) =>
        {
            OVMStack<int>.Pop();
            return 0;
        };
        public static Func<StateScript, int> f_3121 = (script) =>
        {
            OVMStack<object>.Pop();
            return 0;
        };
        public static Func<StateScript, int> f_4000 =   (script) =>
        {
            var _p2 = OVMStack<bool>.Pop();

            OVMStack<bool>.Push(OVMStack<bool>.Pop() && _p2);
            return 0;
        };
        public static Func<StateScript, int> f_4100 =   (script) =>
        {
            var _p2 = OVMStack<bool>.Pop();

            OVMStack<bool>.Push(OVMStack<bool>.Pop() || _p2);
            return 0;
        };
        public static Func<StateScript, int> f_5000 =   (script) =>
        {
            OVMStack<int>.Push((int)(-OVMStack<int>.Pop()));
            return 0;
        };
        public static Func<StateScript, int> f_5001 =   (script) =>
        {
            OVMStack<uint>.Push((uint)(-OVMStack<uint>.Pop()));
            return 0;
        };
        public static Func<StateScript, int> f_5002 =   (script) =>
        {
            OVMStack<float>.Push((float)(-OVMStack<float>.Pop()));
            return 0;
        };
        public static Func<StateScript, int> f_5003 =   (script) =>
        {
            OVMStack<double>.Push((double)(-OVMStack<double>.Pop()));
            return 0;
        };
        public static Func<StateScript, int> f_5004 =   (script) =>
        {
            OVMStack<long>.Push((long)(-OVMStack<long>.Pop()));
            return 0;
        };
        public static Func<StateScript, int> f_5010 =   (script) =>
        {
            OVMStack<UnityValue<UnityVector3>>.Push((UnityValue<UnityVector3>)(-OVMStack<UnityValue<UnityVector3>>.Pop()));
            return 0;
        };
        public static Func<StateScript, int> f_5011 =   (script) =>
        {
            OVMStack<UnityValue<UnityVector2>>.Push((UnityValue<UnityVector2>)(-OVMStack<UnityValue<UnityVector2>>.Pop()));
            return 0;
        };
        public static Func<StateScript, int> f_5100 =   (script) =>
        {
            OVMStack<double>.Push((double)(OVMStack<int>.Pop()));
            return 0;
        };
        public static Func<StateScript, int> f_5101 =   (script) =>
        {
            OVMStack<double>.Push((double)(OVMStack<uint>.Pop()));
            return 0;
        };
        public static Func<StateScript, int> f_6000 =   (script) =>
        {

            OVMStack<bool>.Push(!OVMStack<bool>.Pop());
            return 0;
        };
        public static Func<StateScript, int> f_8000 = (script) =>
        {
            OVMStack<object>.Push(null);
            return 0;
        };
        public static Func<StateScript, int> f_9900 =  (script) =>
        {
            string log = null;
            log = OVMStack<int>.Pop().ToString();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("-------- {0}", log));
            }
#endif
            return 0;
        };
        public static Func<StateScript, int> f_9901 =  (script) =>
        {
            string log = null;
            log = OVMStack<uint>.Pop().ToString();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("-------- {0}", log));
            }
#endif
            return 0;
        };
        public static Func<StateScript, int> f_9902 =  (script) =>
        {
            string log = null;
            log = OVMStack<float>.Pop().ToString();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("-------- {0}", log));
            }
#endif
            return 0;
        };
        public static Func<StateScript, int> f_9903 =  (script) =>
        {
            string log = null;
            log = OVMStack<double>.Pop().ToString();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("-------- {0}", log));
            }
#endif
            return 0;
        };
        public static Func<StateScript, int> f_9904 =  (script) =>
        {
            string log = null;
            log = OVMStack<long>.Pop().ToString();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("-------- {0}", log));
            }
#endif
            return 0;
        };
        public static Func<StateScript, int> f_9905 =  (script) =>
        {
            string log = null;
            log = OVMStack<ulong>.Pop().ToString();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("-------- {0}", log));
            }
#endif
            return 0;
        };
        public static Func<StateScript, int> f_9908 =  (script) =>
        {
            string log = null;
            log = OVMStack<bool>.Pop().ToString();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("-------- {0}", log));
            }
#endif
            return 0;
        };
        public static Func<StateScript, int> f_9910 =  (script) =>
        {
            string log = null;
            log = OVMStack<UnityValue<UnityVector3>>.Pop().ToString();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("-------- {0}", log));
            }
#endif
            return 0;
        };
        public static Func<StateScript, int> f_9911 =  (script) =>
        {
            string log = null;
            log = OVMStack<UnityValue<UnityVector2>>.Pop().ToString();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("-------- {0}", log));
            }
#endif
            return 0;
        };
        public static Func<StateScript, int> f_9920 =  (script) =>
        {
            string log = null;
            log = OVMStack<int>.Pop().ToString();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("-------- {0}", log));
            }
#endif
            return 0;
        };
        public static Func<StateScript, int> f_9921 =  (script) =>
        {
            string log = null;
            var obj = OVMStack<object>.Pop();
            if (obj != null) log = obj.ToString();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
            if (DebugManager.CanSendLog())
            {
                DebugManager.Instance.SendLog(string.Format("-------- {0}", log));
            }
#endif
            return 0;
        };
        public Func<StateScript, int> GetVMRunDelegate(OVMOperate codeSeg)
        {
            var op = codeSeg.operate;
            switch(op)
            {
            case 100:
            {
                return (script) =>
                {
                    OVM.SetField(script.BehavicAgent, (uint)codeSeg.operand);
                    return 0;
                };
            }
            case 101:
            {
                return (script) =>
                {
                    OVM.SetField(script.BehavicAgent, (uint)codeSeg.operand);
                    return 0;
                };
            }
            case 102:
            {
                return (script) =>
                {
                    OVM.SetField(script.BehavicAgent, (uint)codeSeg.operand);
                    return 0;
                };
            }
            case 103:
            {
                return (script) =>
                {
                    OVM.SetField(script.BehavicAgent, (uint)codeSeg.operand);
                    return 0;
                };
            }
            case 104:
            {
                return (script) =>
                {
                    OVM.SetField(script.BehavicAgent, (uint)codeSeg.operand);
                    return 0;
                };
            }
            case 105:
            {
                return (script) =>
                {
                    OVM.SetField(script.BehavicAgent, (uint)codeSeg.operand);
                    return 0;
                };
            }
            case 108:
            {
                return (script) =>
                {
                    OVM.SetField(script.BehavicAgent, (uint)codeSeg.operand);
                    return 0;
                };
            }
            case 110:
            {
                return (script) =>
                {
                    OVM.SetField(script.BehavicAgent, (uint)codeSeg.operand);
                    return 0;
                };
            }
            case 111:
            {
                return (script) =>
                {
                    OVM.SetField(script.BehavicAgent, (uint)codeSeg.operand);
                    return 0;
                };
            }
            case 120:
            {
                return (script) =>
                {
                    OVM.SetField(script.BehavicAgent, (uint)codeSeg.operand);
                    return 0;
                };
            }
            case 121:
            {
                return (script) =>
                {
                    OVM.SetField(script.BehavicAgent, (uint)codeSeg.operand);
                    return 0;
                };
            }
            case 122:
            {
                return (script) =>
                {
                    OVM.SetField(script.BehavicAgent, (uint)codeSeg.operand);
                    return 0;
                };
            }
            case 200:
            {
                return (script) =>
                {
                    OVM.PushVar(script.BehavicAgent, (uint)codeSeg.operand);
                    return 0;
                };
            }
            case 201:
            {
                return (script) =>
                {
                    OVM.PushVar(script.BehavicAgent, (uint)codeSeg.operand);
                    return 0;
                };
            }
            case 202:
            {
                return (script) =>
                {
                    OVM.PushVar(script.BehavicAgent, (uint)codeSeg.operand);
                    return 0;
                };
            }
            case 203:
            {
                return (script) =>
                {
                    OVM.PushVar(script.BehavicAgent, (uint)codeSeg.operand);
                    return 0;
                };
            }
            case 204:
            {
                return (script) =>
                {
                    OVM.PushVar(script.BehavicAgent, (uint)codeSeg.operand);
                    return 0;
                };
            }
            case 205:
            {
                return (script) =>
                {
                    OVM.PushVar(script.BehavicAgent, (uint)codeSeg.operand);
                    return 0;
                };
            }
            case 208:
            {
                return (script) =>
                {
                    OVM.PushVar(script.BehavicAgent, (uint)codeSeg.operand);
                    return 0;
                };
            }
            case 210:
            {
                return (script) =>
                {
                    OVM.PushVar(script.BehavicAgent, (uint)codeSeg.operand);
                    return 0;
                };
            }
            case 211:
            {
                return (script) =>
                {
                    OVM.PushVar(script.BehavicAgent, (uint)codeSeg.operand);
                    return 0;
                };
            }
            case 220:
            {
                return (script) =>
                {
                    OVM.PushVar(script.BehavicAgent, (uint)codeSeg.operand);
                    return 0;
                };
            }
            case 221:
            {
                return (script) =>
                {
                    OVM.PushVar(script.BehavicAgent, (uint)codeSeg.operand);
                    return 0;
                };
            }
            case 222:
            {
                return (script) =>
                {
                    OVM.PushVar(script.BehavicAgent, (uint)codeSeg.operand);
                    return 0;
                };
            }
            case 300:
            {
                return (script) =>
                {
                    OVM.CallMethod(script.BehavicAgent, (uint)codeSeg.operand);
                    return 0;
                };
            }
            case 400:
            {
                return (script) =>
                {
                    throw new Exception("PushFuncId was REMOVED");

                    return 0;
                };
            }
            case 1000:
            {
                return f_1000;
            }
            case 1001:
            {
                return f_1001;
            }
            case 1002:
            {
                return f_1002;
            }
            case 1003:
            {
                return f_1003;
            }
            case 1004:
            {
                return f_1004;
            }
            case 1005:
            {
                return f_1005;
            }
            case 1010:
            {
                return f_1010;
            }
            case 1011:
            {
                return f_1011;
            }
            case 1100:
            {
                return f_1100;
            }
            case 1101:
            {
                return f_1101;
            }
            case 1102:
            {
                return f_1102;
            }
            case 1103:
            {
                return f_1103;
            }
            case 1104:
            {
                return f_1104;
            }
            case 1105:
            {
                return f_1105;
            }
            case 1110:
            {
                return f_1110;
            }
            case 1111:
            {
                return f_1111;
            }
            case 1200:
            {
                return f_1200;
            }
            case 1201:
            {
                return f_1201;
            }
            case 1202:
            {
                return f_1202;
            }
            case 1203:
            {
                return f_1203;
            }
            case 1204:
            {
                return f_1204;
            }
            case 1205:
            {
                return f_1205;
            }
            case 1300:
            {
                return f_1300;
            }
            case 1301:
            {
                return f_1301;
            }
            case 1302:
            {
                return f_1302;
            }
            case 1303:
            {
                return f_1303;
            }
            case 1304:
            {
                return f_1304;
            }
            case 1305:
            {
                return f_1305;
            }
            case 1400:
            {
                return f_1400;
            }
            case 1401:
            {
                return f_1401;
            }
            case 1404:
            {
                return f_1404;
            }
            case 1405:
            {
                return f_1405;
            }
            case 1500:
            {
                return f_1500;
            }
            case 1501:
            {
                return f_1501;
            }
            case 1504:
            {
                return f_1504;
            }
            case 1505:
            {
                return f_1505;
            }
            case 2000:
            {
                return f_2000;
            }
            case 2001:
            {
                return f_2001;
            }
            case 2002:
            {
                return f_2002;
            }
            case 2003:
            {
                return f_2003;
            }
            case 2004:
            {
                return f_2004;
            }
            case 2005:
            {
                return f_2005;
            }
            case 2100:
            {
                return f_2100;
            }
            case 2101:
            {
                return f_2101;
            }
            case 2102:
            {
                return f_2102;
            }
            case 2103:
            {
                return f_2103;
            }
            case 2104:
            {
                return f_2104;
            }
            case 2105:
            {
                return f_2105;
            }
            case 2200:
            {
                return f_2200;
            }
            case 2201:
            {
                return f_2201;
            }
            case 2202:
            {
                return f_2202;
            }
            case 2203:
            {
                return f_2203;
            }
            case 2204:
            {
                return f_2204;
            }
            case 2205:
            {
                return f_2205;
            }
            case 2300:
            {
                return f_2300;
            }
            case 2301:
            {
                return f_2301;
            }
            case 2302:
            {
                return f_2302;
            }
            case 2303:
            {
                return f_2303;
            }
            case 2304:
            {
                return f_2304;
            }
            case 2305:
            {
                return f_2305;
            }
            case 2400:
            {
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                return f_2400;
#else
                return f_2400;
#endif
            }
            case 2401:
            {
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                return f_2401;
#else
                return f_2401;
#endif
            }
            case 2402:
            {
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                return f_2402;
#else
                return f_2402;
#endif
            }
            case 2403:
            {
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                return f_2403;
#else
                return f_2403;
#endif
            }
            case 2404:
            {
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                return f_2404;
#else
                return f_2404;
#endif
            }
            case 2405:
            {
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                return f_2405;
#else
                return f_2405;
#endif
            }
            case 2408:
            {
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                return f_2408;
#else
                return f_2408;
#endif
            }
            case 2410:
            {
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                return f_2410;
#else
                return f_2410;
#endif
            }
            case 2411:
            {
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                return f_2411;
#else
                return f_2411;
#endif
            }
            case 2420:
            {
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                return f_2420;
#else
                return f_2420;
#endif
            }
            case 2421:
            {
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                return f_2421;
#else
                return f_2421;
#endif
            }
            case 2422:
            {
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                return (script) =>
                {
                    switch((int)codeSeg.operand)
                    {
                    default:
                        throw new Exception(string.Format("AgentFunction.RunVmCode Equal, 未知结构体 {0}", (int)codeSeg.operand));
                    }
                    return 0;
                };
#else
                return (script) =>
                {
                    switch((int)codeSeg.operand)
                    {
                    default:
                        throw new Exception(string.Format("AgentFunction.RunVmCode Equal, 未知结构体 {0}", (int)codeSeg.operand));
                    }
                    return 0;
                };
#endif
            }
            case 2500:
            {
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                return f_2500;
#else
                return f_2500;
#endif
            }
            case 2501:
            {
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                return f_2501;
#else
                return f_2501;
#endif
            }
            case 2502:
            {
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                return f_2502;
#else
                return f_2502;
#endif
            }
            case 2503:
            {
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                return f_2503;
#else
                return f_2503;
#endif
            }
            case 2504:
            {
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                return f_2504;
#else
                return f_2504;
#endif
            }
            case 2505:
            {
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                return f_2505;
#else
                return f_2505;
#endif
            }
            case 2508:
            {
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                return f_2508;
#else
                return f_2508;
#endif
            }
            case 2510:
            {
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                return f_2510;
#else
                return f_2510;
#endif
            }
            case 2511:
            {
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                return f_2511;
#else
                return f_2511;
#endif
            }
            case 2520:
            {
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                return f_2520;
#else
                return f_2520;
#endif
            }
            case 2521:
            {
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                return f_2521;
#else
                return f_2521;
#endif
            }
            case 2522:
            {
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                return (script) =>
                {
                    switch((int)codeSeg.operand)
                    {
                    default:
                        throw new Exception(string.Format("AgentFunction.RunVmCode NotEqual, 未知结构体 {0}", (int)codeSeg.operand));
                    }
                    return 0;
                };
#else
                return (script) =>
                {
                    switch((int)codeSeg.operand)
                    {
                    default:
                        throw new Exception(string.Format("AgentFunction.RunVmCode NotEqual, 未知结构体 {0}", (int)codeSeg.operand));
                    }
                    return 0;
                };
#endif
            }
            case 3000:
            {
                return (script) =>
                {
                    OVMStack<int>.Push((int)codeSeg.operand);
                    return 0;
                };
            }
            case 3001:
            {
                return (script) =>
                {
                    OVMStack<uint>.Push((uint)codeSeg.operand);
                    return 0;
                };
            }
            case 3002:
            {
                return (script) =>
                {
                    OVMStack<float>.Push((float)codeSeg.operand);
                    return 0;
                };
            }
            case 3003:
            {
                return (script) =>
                {
                    OVMStack<double>.Push((double)codeSeg.operand);
                    return 0;
                };
            }
            case 3004:
            {
                return (script) =>
                {
                    OVMStack<long>.Push((long)codeSeg.operand);
                    return 0;
                };
            }
            case 3005:
            {
                return (script) =>
                {
                    OVMStack<ulong>.Push((ulong)codeSeg.operand);
                    return 0;
                };
            }
            case 3008:
            {
                return (script) =>
                {
                    OVMStack<bool>.Push((bool)codeSeg.operand);
                    return 0;
                };
            }
            case 3010:
            {
                return f_3010;
            }
            case 3011:
            {
                return f_3011;
            }
            case 3020:
            {
                return (script) =>
                {
                    OVMStack<int>.Push((int)codeSeg.operand);
                    return 0;
                };
            }
            case 3021:
            {
                return f_3021;
            }
            case 3022:
            {
                return f_3022;
            }
            case 3100:
            {
                return f_3100;
            }
            case 3101:
            {
                return f_3101;
            }
            case 3102:
            {
                return f_3102;
            }
            case 3103:
            {
                return f_3103;
            }
            case 3104:
            {
                return f_3104;
            }
            case 3105:
            {
                return f_3105;
            }
            case 3108:
            {
                return f_3108;
            }
            case 3110:
            {
                return f_3110;
            }
            case 3111:
            {
                return f_3111;
            }
            case 3120:
            {
                return f_3120;
            }
            case 3121:
            {
                return f_3121;
            }
            case 3122:
            {
                return (script) =>
                {
                    switch((int)codeSeg.operand)
                    {
                    default:
                        throw new Exception(string.Format("AgentFunction.RunVmCode Pop, 未知结构体 {0}", (int)codeSeg.operand));
                    }
                    return 0;
                };
            }
            case 4000:
            {
                return f_4000;
            }
            case 4100:
            {
                return f_4100;
            }
            case 4400:
            {
                return (script) =>
                {
                    if (OVMStack<bool>.Peek())
                    {
                        return 0;
                    }
                    else
                    {
                        OVMStack<bool>.Push(true);
                        return (int)codeSeg.operand;
                    }
                };
            }
            case 4500:
            {
                return (script) =>
                {
                    if (!OVMStack<bool>.Peek())
                    {
                        return 0;
                    }
                    else
                    {
                        OVMStack<bool>.Push(true);
                        return (int)codeSeg.operand;
                    }
                };
            }
            case 5000:
            {
                return f_5000;
            }
            case 5001:
            {
                return f_5001;
            }
            case 5002:
            {
                return f_5002;
            }
            case 5003:
            {
                return f_5003;
            }
            case 5004:
            {
                return f_5004;
            }
            case 5010:
            {
                return f_5010;
            }
            case 5011:
            {
                return f_5011;
            }
            case 5100:
            {
                return f_5100;
            }
            case 5101:
            {
                return f_5101;
            }
            case 6000:
            {
                return f_6000;
            }
            case 7000:
            {
                return (script) =>
                {
                    var _con = OVMStack<bool>.Pop();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                    if (DebugManager.CanSendLog())
                    {
                        if (!_con)
                        {
                            DebugManager.Instance.SendLog(string.Format("OVM: 条件语句判断 结果 {0} 跳转 {1}", _con ? "true" : "false", (int)codeSeg.operand));
                        }
                        else
                        {
                            DebugManager.Instance.SendLog(string.Format("OVM: 条件语句判断 结果 {0} 不跳转", _con ? "true" : "false"  ));
                        }
                    }
#endif
                    if (!_con) return (int)codeSeg.operand;
                    return 0;
                };
            }
            case 7001:
            {
                return (script) =>
                {
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                    if (DebugManager.CanSendLog())
                    {
                        DebugManager.Instance.SendLog(string.Format("OVM:跳转 {0}", (int)codeSeg.operand));
                    }
#endif
                    return (int)codeSeg.operand;
                };
            }
            case 8000:
            {
                return f_8000;
            }
            case 9000:
            {
                return (script) =>
                {
                    var fid = (uint)codeSeg.operand;
                    var slot = script.RegisterVarGroup<int>("int_default");
                    slot.SetValueById(fid, OVMStack<int>.Pop());
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                    if (DebugManager.CanSendLog())
                    {
                        if (slot.ContainsKey(fid))
                        {
                            DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = {1}", fid, slot.GetValueById(fid)));
                        }
                        else
                        {
                            DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = null", fid));
                        }
                    }
#endif
                    return 0;
                };
            }
            case 9001:
            {
                return (script) =>
                {
                    var fid = (uint)codeSeg.operand;
                    var slot = script.RegisterVarGroup<uint>("uint_default");
                    slot.SetValueById(fid, OVMStack<uint>.Pop());
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                    if (DebugManager.CanSendLog())
                    {
                        if (slot.ContainsKey(fid))
                        {
                            DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = {1}", fid, slot.GetValueById(fid)));
                        }
                        else
                        {
                            DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = null", fid));
                        }
                    }
#endif
                    return 0;
                };
            }
            case 9002:
            {
                return (script) =>
                {
                    var fid = (uint)codeSeg.operand;
                    var slot = script.RegisterVarGroup<float>("float_default");
                    slot.SetValueById(fid, OVMStack<float>.Pop());
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                    if (DebugManager.CanSendLog())
                    {
                        if (slot.ContainsKey(fid))
                        {
                            DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = {1}", fid, slot.GetValueById(fid)));
                        }
                        else
                        {
                            DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = null", fid));
                        }
                    }
#endif
                    return 0;
                };
            }
            case 9003:
            {
                return (script) =>
                {
                    var fid = (uint)codeSeg.operand;
                    var slot = script.RegisterVarGroup<double>("double_default");
                    slot.SetValueById(fid, OVMStack<double>.Pop());
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                    if (DebugManager.CanSendLog())
                    {
                        if (slot.ContainsKey(fid))
                        {
                            DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = {1}", fid, slot.GetValueById(fid)));
                        }
                        else
                        {
                            DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = null", fid));
                        }
                    }
#endif
                    return 0;
                };
            }
            case 9004:
            {
                return (script) =>
                {
                    var fid = (uint)codeSeg.operand;
                    var slot = script.RegisterVarGroup<long>("long_default");
                    slot.SetValueById(fid, OVMStack<long>.Pop());
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                    if (DebugManager.CanSendLog())
                    {
                        if (slot.ContainsKey(fid))
                        {
                            DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = {1}", fid, slot.GetValueById(fid)));
                        }
                        else
                        {
                            DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = null", fid));
                        }
                    }
#endif
                    return 0;
                };
            }
            case 9005:
            {
                return (script) =>
                {
                    var fid = (uint)codeSeg.operand;
                    var slot = script.RegisterVarGroup<ulong>("ulong_default");
                    slot.SetValueById(fid, OVMStack<ulong>.Pop());
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                    if (DebugManager.CanSendLog())
                    {
                        if (slot.ContainsKey(fid))
                        {
                            DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = {1}", fid, slot.GetValueById(fid)));
                        }
                        else
                        {
                            DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = null", fid));
                        }
                    }
#endif
                    return 0;
                };
            }
            case 9008:
            {
                return (script) =>
                {
                    var fid = (uint)codeSeg.operand;
                    var slot = script.RegisterVarGroup<bool>("bool_default");
                    slot.SetValueById(fid, OVMStack<bool>.Pop());
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                    if (DebugManager.CanSendLog())
                    {
                        if (slot.ContainsKey(fid))
                        {
                            DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = {1}", fid, slot.GetValueById(fid)));
                        }
                        else
                        {
                            DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = null", fid));
                        }
                    }
#endif
                    return 0;
                };
            }
            case 9010:
            {
                return (script) =>
                {
                    var fid = (uint)codeSeg.operand;
                    var slot = script.RegisterVarGroup<UnityValue<UnityVector3>>("UnityValue<UnityVector3>_default");
                    slot.SetValueById(fid, OVMStack<UnityValue<UnityVector3>>.Pop());
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                    if (DebugManager.CanSendLog())
                    {
                        if (slot.ContainsKey(fid))
                        {
                            DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = {1}", fid, slot.GetValueById(fid)));
                        }
                        else
                        {
                            DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = null", fid));
                        }
                    }
#endif
                    return 0;
                };
            }
            case 9011:
            {
                return (script) =>
                {
                    var fid = (uint)codeSeg.operand;
                    var slot = script.RegisterVarGroup<UnityValue<UnityVector2>>("UnityValue<UnityVector2>_default");
                    slot.SetValueById(fid, OVMStack<UnityValue<UnityVector2>>.Pop());
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                    if (DebugManager.CanSendLog())
                    {
                        if (slot.ContainsKey(fid))
                        {
                            DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = {1}", fid, slot.GetValueById(fid)));
                        }
                        else
                        {
                            DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = null", fid));
                        }
                    }
#endif
                    return 0;
                };
            }
            case 9020:
            {
                return (script) =>
                {
                    var fid = (uint)codeSeg.operand;
                    var slot = script.RegisterVarGroup<int>("enum_default");
                    slot.SetValueById(fid, OVMStack<int>.Pop());
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                    if (DebugManager.CanSendLog())
                    {
                        if (slot.ContainsKey(fid))
                        {
                            DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = {1}", fid, slot.GetValueById(fid)));
                        }
                        else
                        {
                            DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = null", fid));
                        }
                    }
#endif
                    return 0;
                };
            }
            case 9021:
            {
                return (script) =>
                {
                    var fid = (uint)codeSeg.operand;
                    var slot = script.RegisterVarGroup<object>("object_default");
                    slot.SetValueById(fid, OVMStack<object>.Pop());
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                    if (DebugManager.CanSendLog())
                    {
                        if (slot.ContainsKey(fid))
                        {
                            DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = {1}", fid, slot.GetValueById(fid)));
                        }
                        else
                        {
                            DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = null", fid));
                        }
                    }
#endif
                    return 0;
                };
            }
            case 9100:
            {
                return (script) =>
                {

                    var fid = (uint)codeSeg.operand;
                    var slot = script.RegisterVarGroup<int>("int_default");
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                    if (DebugManager.CanSendLog())
                    {
                        DebugManager.Instance.SendLog(string.Format("OVM: 脚本变量压栈 #{0}", fid));
                        if (!slot.ContainsKey(fid))throw new Exception(string.Format("AgentFunction.RunVmCode PushScriptVar, 脚本变量未初始化 {0}", fid));
                    }
#endif
                    OVMStack<int>.Push((int)slot.GetValueById(fid));
                    return 0;
                };
            }
            case 9101:
            {
                return (script) =>
                {

                    var fid = (uint)codeSeg.operand;
                    var slot = script.RegisterVarGroup<uint>("uint_default");
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                    if (DebugManager.CanSendLog())
                    {
                        DebugManager.Instance.SendLog(string.Format("OVM: 脚本变量压栈 #{0}", fid));
                        if (!slot.ContainsKey(fid))throw new Exception(string.Format("AgentFunction.RunVmCode PushScriptVar, 脚本变量未初始化 {0}", fid));
                    }
#endif
                    OVMStack<uint>.Push((uint)slot.GetValueById(fid));
                    return 0;
                };
            }
            case 9102:
            {
                return (script) =>
                {

                    var fid = (uint)codeSeg.operand;
                    var slot = script.RegisterVarGroup<float>("float_default");
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                    if (DebugManager.CanSendLog())
                    {
                        DebugManager.Instance.SendLog(string.Format("OVM: 脚本变量压栈 #{0}", fid));
                        if (!slot.ContainsKey(fid))throw new Exception(string.Format("AgentFunction.RunVmCode PushScriptVar, 脚本变量未初始化 {0}", fid));
                    }
#endif
                    OVMStack<float>.Push((float)slot.GetValueById(fid));
                    return 0;
                };
            }
            case 9103:
            {
                return (script) =>
                {

                    var fid = (uint)codeSeg.operand;
                    var slot = script.RegisterVarGroup<double>("double_default");
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                    if (DebugManager.CanSendLog())
                    {
                        DebugManager.Instance.SendLog(string.Format("OVM: 脚本变量压栈 #{0}", fid));
                        if (!slot.ContainsKey(fid))throw new Exception(string.Format("AgentFunction.RunVmCode PushScriptVar, 脚本变量未初始化 {0}", fid));
                    }
#endif
                    OVMStack<double>.Push((double)slot.GetValueById(fid));
                    return 0;
                };
            }
            case 9104:
            {
                return (script) =>
                {

                    var fid = (uint)codeSeg.operand;
                    var slot = script.RegisterVarGroup<long>("long_default");
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                    if (DebugManager.CanSendLog())
                    {
                        DebugManager.Instance.SendLog(string.Format("OVM: 脚本变量压栈 #{0}", fid));
                        if (!slot.ContainsKey(fid))throw new Exception(string.Format("AgentFunction.RunVmCode PushScriptVar, 脚本变量未初始化 {0}", fid));
                    }
#endif
                    OVMStack<long>.Push((long)slot.GetValueById(fid));
                    return 0;
                };
            }
            case 9105:
            {
                return (script) =>
                {

                    var fid = (uint)codeSeg.operand;
                    var slot = script.RegisterVarGroup<ulong>("ulong_default");
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                    if (DebugManager.CanSendLog())
                    {
                        DebugManager.Instance.SendLog(string.Format("OVM: 脚本变量压栈 #{0}", fid));
                        if (!slot.ContainsKey(fid))throw new Exception(string.Format("AgentFunction.RunVmCode PushScriptVar, 脚本变量未初始化 {0}", fid));
                    }
#endif
                    OVMStack<ulong>.Push((ulong)slot.GetValueById(fid));
                    return 0;
                };
            }
            case 9108:
            {
                return (script) =>
                {

                    var fid = (uint)codeSeg.operand;
                    var slot = script.RegisterVarGroup<bool>("bool_default");
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                    if (DebugManager.CanSendLog())
                    {
                        DebugManager.Instance.SendLog(string.Format("OVM: 脚本变量压栈 #{0}", fid));
                        if (!slot.ContainsKey(fid))throw new Exception(string.Format("AgentFunction.RunVmCode PushScriptVar, 脚本变量未初始化 {0}", fid));
                    }
#endif
                    OVMStack<bool>.Push((bool)slot.GetValueById(fid));
                    return 0;
                };
            }
            case 9110:
            {
                return (script) =>
                {

                    var fid = (uint)codeSeg.operand;
                    var slot = script.RegisterVarGroup<UnityValue<UnityVector3>>("UnityValue<UnityVector3>_default");
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                    if (DebugManager.CanSendLog())
                    {
                        DebugManager.Instance.SendLog(string.Format("OVM: 脚本变量压栈 #{0}", fid));
                        if (!slot.ContainsKey(fid))throw new Exception(string.Format("AgentFunction.RunVmCode PushScriptVar, 脚本变量未初始化 {0}", fid));
                    }
#endif
                    OVMStack<UnityValue<UnityVector3>>.Push((UnityValue<UnityVector3>)slot.GetValueById(fid));
                    return 0;
                };
            }
            case 9111:
            {
                return (script) =>
                {

                    var fid = (uint)codeSeg.operand;
                    var slot = script.RegisterVarGroup<UnityValue<UnityVector2>>("UnityValue<UnityVector2>_default");
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                    if (DebugManager.CanSendLog())
                    {
                        DebugManager.Instance.SendLog(string.Format("OVM: 脚本变量压栈 #{0}", fid));
                        if (!slot.ContainsKey(fid))throw new Exception(string.Format("AgentFunction.RunVmCode PushScriptVar, 脚本变量未初始化 {0}", fid));
                    }
#endif
                    OVMStack<UnityValue<UnityVector2>>.Push((UnityValue<UnityVector2>)slot.GetValueById(fid));
                    return 0;
                };
            }
            case 9120:
            {
                return (script) =>
                {

                    var fid = (uint)codeSeg.operand;
                    var slot = script.RegisterVarGroup<int>("enum_default");
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                    if (DebugManager.CanSendLog())
                    {
                        DebugManager.Instance.SendLog(string.Format("OVM: 脚本变量压栈 #{0}", fid));
                        if (!slot.ContainsKey(fid))throw new Exception(string.Format("AgentFunction.RunVmCode PushScriptVar, 脚本变量未初始化 {0}", fid));
                    }
#endif
                    OVMStack<int>.Push((int)slot.GetValueById(fid));
                    return 0;
                };
            }
            case 9121:
            {
                return (script) =>
                {

                    var fid = (uint)codeSeg.operand;
                    var slot = script.RegisterVarGroup<object>("object_default");
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                    if (DebugManager.CanSendLog())
                    {
                        DebugManager.Instance.SendLog(string.Format("OVM: 脚本变量压栈 #{0}", fid));
                        if (!slot.ContainsKey(fid))throw new Exception(string.Format("AgentFunction.RunVmCode PushScriptVar, 脚本变量未初始化 {0}", fid));
                    }
#endif
                    OVMStack<object>.Push((object)slot.GetValueById(fid));
                    return 0;
                };
            }
            case 9900:
            {
                return f_9900;
            }
            case 9901:
            {
                return f_9901;
            }
            case 9902:
            {
                return f_9902;
            }
            case 9903:
            {
                return f_9903;
            }
            case 9904:
            {
                return f_9904;
            }
            case 9905:
            {
                return f_9905;
            }
            case 9908:
            {
                return f_9908;
            }
            case 9910:
            {
                return f_9910;
            }
            case 9911:
            {
                return f_9911;
            }
            case 9920:
            {
                return f_9920;
            }
            case 9921:
            {
                return f_9921;
            }
            case 19998:
            {
                return null;
            }
            default :
                throw new Exception(string.Format("AgentFunction.RunVmCode , 未知命令 {0}", op));
            }
            throw new Exception(string.Format("AgentFunction.RunVmCode , 未知命令"));
        }
#endif
    }
}