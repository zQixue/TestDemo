using System;
using System.Collections;
using System.Collections.Generic;
using com.buf.battlescriptx;
using System.IO;
using BehaviorTree.Game;
namespace com.buf.battlescriptx
{
    public partial class AgentFunction : BinaryReaderBase
    {
        private OVMOperate LoadVmCode(BinaryReader br)
        {
            var op = br.ReadUInt16();
            var res = new OVMOperate();
            res.operate = op;
            switch(op)
            {
            case 100:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 101:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 102:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 103:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 104:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 105:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 108:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 110:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 111:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 120:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 121:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 122:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 200:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 201:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 202:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 203:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 204:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 205:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 208:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 210:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 211:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 220:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 221:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 222:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 300:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 400:
            {
                break;
            }
            case 1000:
            {
                break;
            }
            case 1001:
            {
                break;
            }
            case 1002:
            {
                break;
            }
            case 1003:
            {
                break;
            }
            case 1004:
            {
                break;
            }
            case 1005:
            {
                break;
            }
            case 1010:
            {
                break;
            }
            case 1011:
            {
                break;
            }
            case 1100:
            {
                break;
            }
            case 1101:
            {
                break;
            }
            case 1102:
            {
                break;
            }
            case 1103:
            {
                break;
            }
            case 1104:
            {
                break;
            }
            case 1105:
            {
                break;
            }
            case 1110:
            {
                break;
            }
            case 1111:
            {
                break;
            }
            case 1200:
            {
                break;
            }
            case 1201:
            {
                break;
            }
            case 1202:
            {
                break;
            }
            case 1203:
            {
                break;
            }
            case 1204:
            {
                break;
            }
            case 1205:
            {
                break;
            }
            case 1300:
            {
                break;
            }
            case 1301:
            {
                break;
            }
            case 1302:
            {
                break;
            }
            case 1303:
            {
                break;
            }
            case 1304:
            {
                break;
            }
            case 1305:
            {
                break;
            }
            case 1400:
            {
                break;
            }
            case 1401:
            {
                break;
            }
            case 1404:
            {
                break;
            }
            case 1405:
            {
                break;
            }
            case 1500:
            {
                break;
            }
            case 1501:
            {
                break;
            }
            case 1504:
            {
                break;
            }
            case 1505:
            {
                break;
            }
            case 2000:
            {
                break;
            }
            case 2001:
            {
                break;
            }
            case 2002:
            {
                break;
            }
            case 2003:
            {
                break;
            }
            case 2004:
            {
                break;
            }
            case 2005:
            {
                break;
            }
            case 2100:
            {
                break;
            }
            case 2101:
            {
                break;
            }
            case 2102:
            {
                break;
            }
            case 2103:
            {
                break;
            }
            case 2104:
            {
                break;
            }
            case 2105:
            {
                break;
            }
            case 2200:
            {
                break;
            }
            case 2201:
            {
                break;
            }
            case 2202:
            {
                break;
            }
            case 2203:
            {
                break;
            }
            case 2204:
            {
                break;
            }
            case 2205:
            {
                break;
            }
            case 2300:
            {
                break;
            }
            case 2301:
            {
                break;
            }
            case 2302:
            {
                break;
            }
            case 2303:
            {
                break;
            }
            case 2304:
            {
                break;
            }
            case 2305:
            {
                break;
            }
            case 2400:
            {
                break;
            }
            case 2401:
            {
                break;
            }
            case 2402:
            {
                break;
            }
            case 2403:
            {
                break;
            }
            case 2404:
            {
                break;
            }
            case 2405:
            {
                break;
            }
            case 2408:
            {
                break;
            }
            case 2410:
            {
                break;
            }
            case 2411:
            {
                break;
            }
            case 2420:
            {
                break;
            }
            case 2421:
            {
                break;
            }
            case 2422:
            {
                res.operand = br.ReadInt32();
                break;
            }
            case 2500:
            {
                break;
            }
            case 2501:
            {
                break;
            }
            case 2502:
            {
                break;
            }
            case 2503:
            {
                break;
            }
            case 2504:
            {
                break;
            }
            case 2505:
            {
                break;
            }
            case 2508:
            {
                break;
            }
            case 2510:
            {
                break;
            }
            case 2511:
            {
                break;
            }
            case 2520:
            {
                break;
            }
            case 2521:
            {
                break;
            }
            case 2522:
            {
                res.operand = br.ReadInt32();
                break;
            }
            case 3000:
            {
                res.operand = br.ReadInt32();
                break;
            }
            case 3001:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 3002:
            {
                res.operand = br.ReadSingle();
                break;
            }
            case 3003:
            {
                res.operand = br.ReadDouble();
                break;
            }
            case 3004:
            {
                res.operand = br.ReadInt64();
                break;
            }
            case 3005:
            {
                res.operand = br.ReadUInt64();
                break;
            }
            case 3008:
            {
                res.operand = br.ReadBoolean();
                break;
            }
            case 3010:
            {
                break;
            }
            case 3011:
            {
                break;
            }
            case 3020:
            {
                res.operand = br.ReadInt32();
                break;
            }
            case 3021:
            {
                break;
            }
            case 3022:
            {
                break;
            }
            case 3100:
            {
                break;
            }
            case 3101:
            {
                break;
            }
            case 3102:
            {
                break;
            }
            case 3103:
            {
                break;
            }
            case 3104:
            {
                break;
            }
            case 3105:
            {
                break;
            }
            case 3108:
            {
                break;
            }
            case 3110:
            {
                break;
            }
            case 3111:
            {
                break;
            }
            case 3120:
            {
                break;
            }
            case 3121:
            {
                break;
            }
            case 3122:
            {
                res.operand = br.ReadInt32();
                break;
            }
            case 4000:
            {
                break;
            }
            case 4100:
            {
                break;
            }
            case 4400:
            {
                res.operand = br.ReadInt32();
                break;
            }
            case 4500:
            {
                res.operand = br.ReadInt32();
                break;
            }
            case 5000:
            {
                break;
            }
            case 5001:
            {
                break;
            }
            case 5002:
            {
                break;
            }
            case 5003:
            {
                break;
            }
            case 5004:
            {
                break;
            }
            case 5010:
            {
                break;
            }
            case 5011:
            {
                break;
            }
            case 5100:
            {
                break;
            }
            case 5101:
            {
                break;
            }
            case 6000:
            {
                break;
            }
            case 7000:
            {
                res.operand = br.ReadInt32();
                break;
            }
            case 7001:
            {
                res.operand = br.ReadInt32();
                break;
            }
            case 8000:
            {
                break;
            }
            case 9000:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 9001:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 9002:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 9003:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 9004:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 9005:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 9008:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 9010:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 9011:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 9020:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 9021:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 9100:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 9101:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 9102:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 9103:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 9104:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 9105:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 9108:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 9110:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 9111:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 9120:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 9121:
            {
                res.operand = br.ReadUInt32();
                break;
            }
            case 9900:
            {
                break;
            }
            case 9901:
            {
                break;
            }
            case 9902:
            {
                break;
            }
            case 9903:
            {
                break;
            }
            case 9904:
            {
                break;
            }
            case 9905:
            {
                break;
            }
            case 9908:
            {
                break;
            }
            case 9910:
            {
                break;
            }
            case 9911:
            {
                break;
            }
            case 9920:
            {
                break;
            }
            case 9921:
            {
                break;
            }
            case 19998:
            {
                break;
            }
            case 19999:
                break;
            default :
                throw new Exception(string.Format("AgentFunction.LoadVmCode , 未知命令 {0}", op));
            }
            return res;
        }
#if SS_VM_NOT_USE_DELEGATE
        private int RunVmCode(OVMOperate codeSeg, AgentObjBase agent, StateScript script)
        {
            var op = codeSeg.operate;
            switch(op)
            {
            case 100:
            {

                OVM.SetField(agent, (uint)codeSeg.operand);
                break;
            }
            case 101:
            {

                OVM.SetField(agent, (uint)codeSeg.operand);
                break;
            }
            case 102:
            {

                OVM.SetField(agent, (uint)codeSeg.operand);
                break;
            }
            case 103:
            {

                OVM.SetField(agent, (uint)codeSeg.operand);
                break;
            }
            case 104:
            {

                OVM.SetField(agent, (uint)codeSeg.operand);
                break;
            }
            case 105:
            {

                OVM.SetField(agent, (uint)codeSeg.operand);
                break;
            }
            case 108:
            {

                OVM.SetField(agent, (uint)codeSeg.operand);
                break;
            }
            case 110:
            {

                OVM.SetField(agent, (uint)codeSeg.operand);
                break;
            }
            case 111:
            {

                OVM.SetField(agent, (uint)codeSeg.operand);
                break;
            }
            case 120:
            {

                OVM.SetField(agent, (uint)codeSeg.operand);
                break;
            }
            case 121:
            {

                OVM.SetField(agent, (uint)codeSeg.operand);
                break;
            }
            case 122:
            {

                OVM.SetField(agent, (uint)codeSeg.operand);
                break;
            }
            case 200:
            {
                OVM.PushVar(agent, (uint)codeSeg.operand);
                break;
            }
            case 201:
            {
                OVM.PushVar(agent, (uint)codeSeg.operand);
                break;
            }
            case 202:
            {
                OVM.PushVar(agent, (uint)codeSeg.operand);
                break;
            }
            case 203:
            {
                OVM.PushVar(agent, (uint)codeSeg.operand);
                break;
            }
            case 204:
            {
                OVM.PushVar(agent, (uint)codeSeg.operand);
                break;
            }
            case 205:
            {
                OVM.PushVar(agent, (uint)codeSeg.operand);
                break;
            }
            case 208:
            {
                OVM.PushVar(agent, (uint)codeSeg.operand);
                break;
            }
            case 210:
            {
                OVM.PushVar(agent, (uint)codeSeg.operand);
                break;
            }
            case 211:
            {
                OVM.PushVar(agent, (uint)codeSeg.operand);
                break;
            }
            case 220:
            {
                OVM.PushVar(agent, (uint)codeSeg.operand);
                break;
            }
            case 221:
            {
                OVM.PushVar(agent, (uint)codeSeg.operand);
                break;
            }
            case 222:
            {
                OVM.PushVar(agent, (uint)codeSeg.operand);
                break;
            }
            case 300:
            {
                OVM.CallMethod(agent, (uint)codeSeg.operand);
                break;
            }
            case 400:
            {
                throw new Exception("PushFuncId was REMOVED");

                break;
            }
            case 1000:
            {
                var _p2 = OVMStack<int>.Pop();
                var _p1 = OVMStack<int>.Pop();
                OVMStack<int>.Push((int)(_p1 + _p2));
                break;
            }
            case 1001:
            {
                var _p2 = OVMStack<uint>.Pop();
                var _p1 = OVMStack<uint>.Pop();
                OVMStack<uint>.Push((uint)(_p1 + _p2));
                break;
            }
            case 1002:
            {
                var _p2 = OVMStack<float>.Pop();
                var _p1 = OVMStack<float>.Pop();
                OVMStack<float>.Push((float)(_p1 + _p2));
                break;
            }
            case 1003:
            {
                var _p2 = OVMStack<double>.Pop();
                var _p1 = OVMStack<double>.Pop();
                OVMStack<double>.Push((double)(_p1 + _p2));
                break;
            }
            case 1004:
            {
                var _p2 = OVMStack<long>.Pop();
                var _p1 = OVMStack<long>.Pop();
                OVMStack<long>.Push((long)(_p1 + _p2));
                break;
            }
            case 1005:
            {
                var _p2 = OVMStack<ulong>.Pop();
                var _p1 = OVMStack<ulong>.Pop();
                OVMStack<ulong>.Push((ulong)(_p1 + _p2));
                break;
            }
            case 1010:
            {
                var _p2 = OVMStack<Vector3d>.Pop();
                var _p1 = OVMStack<Vector3d>.Pop();
                OVMStack<Vector3d>.Push((Vector3d)(_p1 + _p2));
                break;
            }
            case 1011:
            {
                var _p2 = OVMStack<Vector2d>.Pop();
                var _p1 = OVMStack<Vector2d>.Pop();
                OVMStack<Vector2d>.Push((Vector2d)(_p1 + _p2));
                break;
            }
            case 1100:
            {
                var _p2 = OVMStack<int>.Pop();
                var _p1 = OVMStack<int>.Pop();
                OVMStack<int>.Push((int)(_p1 - _p2));
                break;
            }
            case 1101:
            {
                var _p2 = OVMStack<uint>.Pop();
                var _p1 = OVMStack<uint>.Pop();
                OVMStack<uint>.Push((uint)(_p1 - _p2));
                break;
            }
            case 1102:
            {
                var _p2 = OVMStack<float>.Pop();
                var _p1 = OVMStack<float>.Pop();
                OVMStack<float>.Push((float)(_p1 - _p2));
                break;
            }
            case 1103:
            {
                var _p2 = OVMStack<double>.Pop();
                var _p1 = OVMStack<double>.Pop();
                OVMStack<double>.Push((double)(_p1 - _p2));
                break;
            }
            case 1104:
            {
                var _p2 = OVMStack<long>.Pop();
                var _p1 = OVMStack<long>.Pop();
                OVMStack<long>.Push((long)(_p1 - _p2));
                break;
            }
            case 1105:
            {
                var _p2 = OVMStack<ulong>.Pop();
                var _p1 = OVMStack<ulong>.Pop();
                OVMStack<ulong>.Push((ulong)(_p1 - _p2));
                break;
            }
            case 1110:
            {
                var _p2 = OVMStack<Vector3d>.Pop();
                var _p1 = OVMStack<Vector3d>.Pop();
                OVMStack<Vector3d>.Push((Vector3d)(_p1 - _p2));
                break;
            }
            case 1111:
            {
                var _p2 = OVMStack<Vector2d>.Pop();
                var _p1 = OVMStack<Vector2d>.Pop();
                OVMStack<Vector2d>.Push((Vector2d)(_p1 - _p2));
                break;
            }
            case 1200:
            {
                var _p2 = OVMStack<int>.Pop();
                var _p1 = OVMStack<int>.Pop();
                OVMStack<int>.Push((int)(_p1 * _p2));
                break;
            }
            case 1201:
            {
                var _p2 = OVMStack<uint>.Pop();
                var _p1 = OVMStack<uint>.Pop();
                OVMStack<uint>.Push((uint)(_p1 * _p2));
                break;
            }
            case 1202:
            {
                var _p2 = OVMStack<float>.Pop();
                var _p1 = OVMStack<float>.Pop();
                OVMStack<float>.Push((float)(_p1 * _p2));
                break;
            }
            case 1203:
            {
                var _p2 = OVMStack<double>.Pop();
                var _p1 = OVMStack<double>.Pop();
                OVMStack<double>.Push((double)(_p1 * _p2));
                break;
            }
            case 1204:
            {
                var _p2 = OVMStack<long>.Pop();
                var _p1 = OVMStack<long>.Pop();
                OVMStack<long>.Push((long)(_p1 * _p2));
                break;
            }
            case 1205:
            {
                var _p2 = OVMStack<ulong>.Pop();
                var _p1 = OVMStack<ulong>.Pop();
                OVMStack<ulong>.Push((ulong)(_p1 * _p2));
                break;
            }
            case 1300:
            {
                var _p2 = OVMStack<int>.Pop();
                var _p1 = OVMStack<int>.Pop();
                OVMStack<int>.Push((int)(_p1 / _p2));
                break;
            }
            case 1301:
            {
                var _p2 = OVMStack<uint>.Pop();
                var _p1 = OVMStack<uint>.Pop();
                OVMStack<uint>.Push((uint)(_p1 / _p2));
                break;
            }
            case 1302:
            {
                var _p2 = OVMStack<float>.Pop();
                var _p1 = OVMStack<float>.Pop();
                OVMStack<float>.Push((float)(_p1 / _p2));
                break;
            }
            case 1303:
            {
                var _p2 = OVMStack<double>.Pop();
                var _p1 = OVMStack<double>.Pop();
                OVMStack<double>.Push((double)(_p1 / _p2));
                break;
            }
            case 1304:
            {
                var _p2 = OVMStack<long>.Pop();
                var _p1 = OVMStack<long>.Pop();
                OVMStack<long>.Push((long)(_p1 / _p2));
                break;
            }
            case 1305:
            {
                var _p2 = OVMStack<ulong>.Pop();
                var _p1 = OVMStack<ulong>.Pop();
                OVMStack<ulong>.Push((ulong)(_p1 / _p2));
                break;
            }
            case 1400:
            {
                var _p2 = OVMStack<int>.Pop();
                var _p1 = OVMStack<int>.Pop();
                OVMStack<int>.Push((int)(_p1 / _p2));
                break;
            }
            case 1401:
            {
                var _p2 = OVMStack<uint>.Pop();
                var _p1 = OVMStack<uint>.Pop();
                OVMStack<uint>.Push((uint)(_p1 / _p2));
                break;
            }
            case 1404:
            {
                var _p2 = OVMStack<long>.Pop();
                var _p1 = OVMStack<long>.Pop();
                OVMStack<long>.Push((long)(_p1 / _p2));
                break;
            }
            case 1405:
            {
                var _p2 = OVMStack<ulong>.Pop();
                var _p1 = OVMStack<ulong>.Pop();
                OVMStack<ulong>.Push((ulong)(_p1 / _p2));
                break;
            }
            case 1500:
            {
                var _p2 = OVMStack<int>.Pop();
                var _p1 = OVMStack<int>.Pop();
                OVMStack<int>.Push((int)(_p1 % _p2));
                break;
            }
            case 1501:
            {
                var _p2 = OVMStack<uint>.Pop();
                var _p1 = OVMStack<uint>.Pop();
                OVMStack<uint>.Push((uint)(_p1 % _p2));
                break;
            }
            case 1504:
            {
                var _p2 = OVMStack<long>.Pop();
                var _p1 = OVMStack<long>.Pop();
                OVMStack<long>.Push((long)(_p1 % _p2));
                break;
            }
            case 1505:
            {
                var _p2 = OVMStack<ulong>.Pop();
                var _p1 = OVMStack<ulong>.Pop();
                OVMStack<ulong>.Push((ulong)(_p1 % _p2));
                break;
            }
            case 2000:
            {
                var _p2 = OVMStack<int>.Pop();
                var _p1 = OVMStack<int>.Pop();
                OVMStack<bool>.Push(_p1 > _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} > {1} 结果 {2}", _p1, _p2, _p1 > _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2001:
            {
                var _p2 = OVMStack<uint>.Pop();
                var _p1 = OVMStack<uint>.Pop();
                OVMStack<bool>.Push(_p1 > _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} > {1} 结果 {2}", _p1, _p2, _p1 > _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2002:
            {
                var _p2 = OVMStack<float>.Pop();
                var _p1 = OVMStack<float>.Pop();
                OVMStack<bool>.Push(_p1 > _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} > {1} 结果 {2}", _p1, _p2, _p1 > _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2003:
            {
                var _p2 = OVMStack<double>.Pop();
                var _p1 = OVMStack<double>.Pop();
                OVMStack<bool>.Push(_p1 > _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} > {1} 结果 {2}", _p1, _p2, _p1 > _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2004:
            {
                var _p2 = OVMStack<long>.Pop();
                var _p1 = OVMStack<long>.Pop();
                OVMStack<bool>.Push(_p1 > _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} > {1} 结果 {2}", _p1, _p2, _p1 > _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2005:
            {
                var _p2 = OVMStack<ulong>.Pop();
                var _p1 = OVMStack<ulong>.Pop();
                OVMStack<bool>.Push(_p1 > _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} > {1} 结果 {2}", _p1, _p2, _p1 > _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2100:
            {
                var _p2 = OVMStack<int>.Pop();
                var _p1 = OVMStack<int>.Pop();
                OVMStack<bool>.Push(_p1 >= _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} >= {1} 结果 {2}", _p1, _p2, _p1 >= _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2101:
            {
                var _p2 = OVMStack<uint>.Pop();
                var _p1 = OVMStack<uint>.Pop();
                OVMStack<bool>.Push(_p1 >= _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} >= {1} 结果 {2}", _p1, _p2, _p1 >= _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2102:
            {
                var _p2 = OVMStack<float>.Pop();
                var _p1 = OVMStack<float>.Pop();
                OVMStack<bool>.Push(_p1 >= _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} >= {1} 结果 {2}", _p1, _p2, _p1 >= _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2103:
            {
                var _p2 = OVMStack<double>.Pop();
                var _p1 = OVMStack<double>.Pop();
                OVMStack<bool>.Push(_p1 >= _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} >= {1} 结果 {2}", _p1, _p2, _p1 >= _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2104:
            {
                var _p2 = OVMStack<long>.Pop();
                var _p1 = OVMStack<long>.Pop();
                OVMStack<bool>.Push(_p1 >= _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} >= {1} 结果 {2}", _p1, _p2, _p1 >= _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2105:
            {
                var _p2 = OVMStack<ulong>.Pop();
                var _p1 = OVMStack<ulong>.Pop();
                OVMStack<bool>.Push(_p1 >= _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} >= {1} 结果 {2}", _p1, _p2, _p1 >= _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2200:
            {
                var _p2 = OVMStack<int>.Pop();
                var _p1 = OVMStack<int>.Pop();
                OVMStack<bool>.Push(_p1 < _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} < {1} 结果 {2}", _p1, _p2, _p1 < _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2201:
            {
                var _p2 = OVMStack<uint>.Pop();
                var _p1 = OVMStack<uint>.Pop();
                OVMStack<bool>.Push(_p1 < _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} < {1} 结果 {2}", _p1, _p2, _p1 < _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2202:
            {
                var _p2 = OVMStack<float>.Pop();
                var _p1 = OVMStack<float>.Pop();
                OVMStack<bool>.Push(_p1 < _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} < {1} 结果 {2}", _p1, _p2, _p1 < _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2203:
            {
                var _p2 = OVMStack<double>.Pop();
                var _p1 = OVMStack<double>.Pop();
                OVMStack<bool>.Push(_p1 < _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} < {1} 结果 {2}", _p1, _p2, _p1 < _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2204:
            {
                var _p2 = OVMStack<long>.Pop();
                var _p1 = OVMStack<long>.Pop();
                OVMStack<bool>.Push(_p1 < _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} < {1} 结果 {2}", _p1, _p2, _p1 < _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2205:
            {
                var _p2 = OVMStack<ulong>.Pop();
                var _p1 = OVMStack<ulong>.Pop();
                OVMStack<bool>.Push(_p1 < _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} < {1} 结果 {2}", _p1, _p2, _p1 < _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2300:
            {
                var _p2 = OVMStack<int>.Pop();
                var _p1 = OVMStack<int>.Pop();
                OVMStack<bool>.Push(_p1 <= _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} <= {1} 结果 {2}", _p1, _p2, _p1 <= _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2301:
            {
                var _p2 = OVMStack<uint>.Pop();
                var _p1 = OVMStack<uint>.Pop();
                OVMStack<bool>.Push(_p1 <= _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} <= {1} 结果 {2}", _p1, _p2, _p1 <= _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2302:
            {
                var _p2 = OVMStack<float>.Pop();
                var _p1 = OVMStack<float>.Pop();
                OVMStack<bool>.Push(_p1 <= _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} <= {1} 结果 {2}", _p1, _p2, _p1 <= _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2303:
            {
                var _p2 = OVMStack<double>.Pop();
                var _p1 = OVMStack<double>.Pop();
                OVMStack<bool>.Push(_p1 <= _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} <= {1} 结果 {2}", _p1, _p2, _p1 <= _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2304:
            {
                var _p2 = OVMStack<long>.Pop();
                var _p1 = OVMStack<long>.Pop();
                OVMStack<bool>.Push(_p1 <= _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} <= {1} 结果 {2}", _p1, _p2, _p1 <= _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2305:
            {
                var _p2 = OVMStack<ulong>.Pop();
                var _p1 = OVMStack<ulong>.Pop();
                OVMStack<bool>.Push(_p1 <= _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} <= {1} 结果 {2}", _p1, _p2, _p1 <= _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2400:
            {
                var _p2 = OVMStack<int>.Pop();
                var _p1 = OVMStack<int>.Pop();
                OVMStack<bool>.Push(_p1 == _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} == {1} 结果 {2}", _p1, _p2, _p1 == _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2401:
            {
                var _p2 = OVMStack<uint>.Pop();
                var _p1 = OVMStack<uint>.Pop();
                OVMStack<bool>.Push(_p1 == _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} == {1} 结果 {2}", _p1, _p2, _p1 == _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2402:
            {
                var _p2 = OVMStack<float>.Pop();
                var _p1 = OVMStack<float>.Pop();
                OVMStack<bool>.Push(_p1 == _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} == {1} 结果 {2}", _p1, _p2, _p1 == _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2403:
            {
                var _p2 = OVMStack<double>.Pop();
                var _p1 = OVMStack<double>.Pop();
                OVMStack<bool>.Push(_p1 == _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} == {1} 结果 {2}", _p1, _p2, _p1 == _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2404:
            {
                var _p2 = OVMStack<long>.Pop();
                var _p1 = OVMStack<long>.Pop();
                OVMStack<bool>.Push(_p1 == _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} == {1} 结果 {2}", _p1, _p2, _p1 == _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2405:
            {
                var _p2 = OVMStack<ulong>.Pop();
                var _p1 = OVMStack<ulong>.Pop();
                OVMStack<bool>.Push(_p1 == _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} == {1} 结果 {2}", _p1, _p2, _p1 == _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2408:
            {
                var _p2 = OVMStack<bool>.Pop();
                var _p1 = OVMStack<bool>.Pop();
                OVMStack<bool>.Push(_p1 == _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} == {1} 结果 {2}", _p1, _p2, _p1 == _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2410:
            {
                var _p2 = OVMStack<Vector3d>.Pop();
                var _p1 = OVMStack<Vector3d>.Pop();
                OVMStack<bool>.Push(_p1 == _p2);
                break;
            }
            case 2411:
            {
                var _p2 = OVMStack<Vector2d>.Pop();
                var _p1 = OVMStack<Vector2d>.Pop();
                OVMStack<bool>.Push(_p1 == _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} == {1} 结果 {2}", _p1 == null ? "null" : _p1.ToString(), _p2 == null ? "null" : _p2.ToString(), _p1 == _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2420:
            {
                var _p2 = OVMStack<int>.Pop();
                var _p1 = OVMStack<int>.Pop();
                OVMStack<bool>.Push(_p1 == _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} == {1} 结果 {2}", _p1, _p2, _p1 == _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2421:
            {
                var _p2 = OVMStack<object>.Pop();
                var _p1 = OVMStack<object>.Pop();
                OVMStack<bool>.Push(_p1 == _p2);
#if UNITY_EDITOR
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} == {1} 结果 {2}", _p1 == null ? "null" : _p1.ToString(), _p2 == null ? "null" : _p2.ToString(), _p1 == _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2422:
            {
                switch((int)codeSeg.operand)
                {
                default:
                    throw new Exception(string.Format("AgentFunction.RunVmCode Equal, 未知结构体 {0}", (int)codeSeg.operand));
                }
                break;
            }
            case 2500:
            {
                var _p2 = OVMStack<int>.Pop();
                var _p1 = OVMStack<int>.Pop();
                OVMStack<bool>.Push(_p1 != _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} != {1} 结果 {2}", _p1, _p2, _p1 != _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2501:
            {
                var _p2 = OVMStack<uint>.Pop();
                var _p1 = OVMStack<uint>.Pop();
                OVMStack<bool>.Push(_p1 != _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} != {1} 结果 {2}", _p1, _p2, _p1 != _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2502:
            {
                var _p2 = OVMStack<float>.Pop();
                var _p1 = OVMStack<float>.Pop();
                OVMStack<bool>.Push(_p1 != _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} != {1} 结果 {2}", _p1, _p2, _p1 != _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2503:
            {
                var _p2 = OVMStack<double>.Pop();
                var _p1 = OVMStack<double>.Pop();
                OVMStack<bool>.Push(_p1 != _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} != {1} 结果 {2}", _p1, _p2, _p1 != _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2504:
            {
                var _p2 = OVMStack<long>.Pop();
                var _p1 = OVMStack<long>.Pop();
                OVMStack<bool>.Push(_p1 != _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} != {1} 结果 {2}", _p1, _p2, _p1 != _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2505:
            {
                var _p2 = OVMStack<ulong>.Pop();
                var _p1 = OVMStack<ulong>.Pop();
                OVMStack<bool>.Push(_p1 != _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} != {1} 结果 {2}", _p1, _p2, _p1 != _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2508:
            {
                var _p2 = OVMStack<bool>.Pop();
                var _p1 = OVMStack<bool>.Pop();
                OVMStack<bool>.Push(_p1 != _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} != {1} 结果 {2}", _p1, _p2, _p1 != _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2510:
            {
                var _p2 = OVMStack<Vector3d>.Pop();
                var _p1 = OVMStack<Vector3d>.Pop();
                OVMStack<bool>.Push(_p1 != _p2);
                break;
            }
            case 2511:
            {
                var _p2 = OVMStack<Vector2d>.Pop();
                var _p1 = OVMStack<Vector2d>.Pop();
                OVMStack<bool>.Push(_p1 != _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} != {1} 结果 {2}", _p1 == null ? "null" : _p1.ToString(), _p2 == null ? "null" : _p2.ToString(), _p1 != _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2520:
            {
                var _p2 = OVMStack<int>.Pop();
                var _p1 = OVMStack<int>.Pop();
                OVMStack<bool>.Push(_p1 != _p2);
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} != {1} 结果 {2}", _p1, _p2, _p1 != _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2521:
            {
                var _p2 = OVMStack<object>.Pop();
                var _p1 = OVMStack<object>.Pop();
                OVMStack<bool>.Push(_p1 != _p2);
#if UNITY_EDITOR
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 比较 {0} != {1} 结果 {2}", _p1 == null ? "null" : _p1.ToString(), _p2 == null ? "null" : _p2.ToString(), _p1 != _p2 ? "true" : "false"));
                }
#endif
                break;
            }
            case 2522:
            {
                switch((int)codeSeg.operand)
                {
                default:
                    throw new Exception(string.Format("AgentFunction.RunVmCode NotEqual, 未知结构体 {0}", (int)codeSeg.operand));
                }
                break;
            }
            case 3000:
            {
                OVMStack<int>.Push((int)codeSeg.operand);
                break;
            }
            case 3001:
            {
                OVMStack<uint>.Push((uint)codeSeg.operand);
                break;
            }
            case 3002:
            {
                OVMStack<float>.Push((float)codeSeg.operand);
                break;
            }
            case 3003:
            {
                OVMStack<double>.Push((double)codeSeg.operand);
                break;
            }
            case 3004:
            {
                OVMStack<long>.Push((long)codeSeg.operand);
                break;
            }
            case 3005:
            {
                OVMStack<ulong>.Push((ulong)codeSeg.operand);
                break;
            }
            case 3008:
            {
                OVMStack<bool>.Push((bool)codeSeg.operand);
                break;
            }
            case 3010:
            {
                var z = OVMStack<float>.Pop();
                var y = OVMStack<float>.Pop();
                var x = OVMStack<float>.Pop();
                OVMStack<Vector3>.Push(new Vector3(x, y, z));
                break;
            }
            case 3011:
            {
                var y = OVMStack<float>.Pop();
                var x = OVMStack<float>.Pop();
                OVMStack<Vector2>.Push(new Vector2(x, y));
                break;
            }
            case 3020:
            {
                OVMStack<int>.Push((int)codeSeg.operand);
                break;
            }
            case 3021:
            {
                throw new Exception("Push object is invalid");
            }
            case 3022:
            {
                throw new Exception("Push struct is invalid");
            }
            case 3100:
            {
                OVMStack<int>.Pop();
                break;
            }
            case 3101:
            {
                OVMStack<uint>.Pop();
                break;
            }
            case 3102:
            {
                OVMStack<float>.Pop();
                break;
            }
            case 3103:
            {
                OVMStack<double>.Pop();
                break;
            }
            case 3104:
            {
                OVMStack<long>.Pop();
                break;
            }
            case 3105:
            {
                OVMStack<ulong>.Pop();
                break;
            }
            case 3108:
            {
                OVMStack<bool>.Pop();
                break;
            }
            case 3110:
            {
                OVMStack<Vector3d>.Pop();
                break;
            }
            case 3111:
            {
                OVMStack<Vector2d>.Pop();
                break;
            }
            case 3120:
            {
                OVMStack<int>.Pop();
                break;
            }
            case 3121:
            {
                OVMStack<object>.Pop();
                break;
            }
            case 3122:
            {
                switch((int)codeSeg.operand)
                {
                default:
                    throw new Exception(string.Format("AgentFunction.RunVmCode Pop, 未知结构体 {0}", (int)codeSeg.operand));
                }
                break;
            }
            case 4000:
            {
                var _p2 = OVMStack<bool>.Pop();
                var _p1 = OVMStack<bool>.Pop();
                OVMStack<bool>.Push(_p1 && _p2);
                break;
            }
            case 4100:
            {
                var _p2 = OVMStack<bool>.Pop();
                var _p1 = OVMStack<bool>.Pop();
                OVMStack<bool>.Push(_p1 || _p2);
                break;
            }
            case 4400:
            case 4500:
            case 5000:
            {
                var _p1 = OVMStack<int>.Pop();
                OVMStack<int>.Push((int)(-_p1));
                break;
            }
            case 5001:
            {
                var _p1 = OVMStack<uint>.Pop();
                OVMStack<uint>.Push((uint)(-_p1));
                break;
            }
            case 5002:
            {
                var _p1 = OVMStack<float>.Pop();
                OVMStack<float>.Push((float)(-_p1));
                break;
            }
            case 5003:
            {
                var _p1 = OVMStack<double>.Pop();
                OVMStack<double>.Push((double)(-_p1));
                break;
            }
            case 5004:
            {
                var _p1 = OVMStack<long>.Pop();
                OVMStack<long>.Push((long)(-_p1));
                break;
            }
            case 5010:
            {
                var _p1 = OVMStack<Vector3d>.Pop();
                OVMStack<Vector3d>.Push((Vector3d)(-_p1));
                break;
            }
            case 5011:
            {
                var _p1 = OVMStack<Vector2d>.Pop();
                OVMStack<Vector2d>.Push((Vector2d)(-_p1));
                break;
            }
            case 5100:
            {
                var _p1 = OVMStack<int>.Pop();
                OVMStack<double>.Push((double)(_p1));
                break;
            }
            case 5101:
            {
                var _p1 = OVMStack<uint>.Pop();
                OVMStack<double>.Push((double)(_p1));
                break;
            }
            case 6000:
            {
                var _p1 = OVMStack<bool>.Pop();
                OVMStack<bool>.Push(!_p1);
                break;
            }
            case 7000:
            {
                var _con = OVMStack<bool>.Pop();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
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
                break;
            }
            case 7001:
            {
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM:跳转 {0}", (int)codeSeg.operand));
                }
#endif
                return (int)codeSeg.operand;
            }
            case 8000:
            {
                OVMStack<object>.Push(null);
                break;
            }
            case 9000:
            {

                var fid = (uint)codeSeg.operand;
                script.UnionScriptVars[fid] = OVMStack<int>.Pop();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    if (script.UnionScriptVars.ContainsKey(fid))
                    {
                        DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = {1}", fid, script.UnionScriptVars[fid]));
                    }
                    else
                    {
                        DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = null", fid));
                    }
                }
#endif
                break;
            }
            case 9001:
            {

                var fid = (uint)codeSeg.operand;
                script.UnionScriptVars[fid] = OVMStack<uint>.Pop();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    if (script.UnionScriptVars.ContainsKey(fid))
                    {
                        DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = {1}", fid, script.UnionScriptVars[fid]));
                    }
                    else
                    {
                        DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = null", fid));
                    }
                }
#endif
                break;
            }
            case 9002:
            {

                var fid = (uint)codeSeg.operand;
                script.UnionScriptVars[fid] = OVMStack<float>.Pop();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    if (script.UnionScriptVars.ContainsKey(fid))
                    {
                        DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = {1}", fid, script.UnionScriptVars[fid]));
                    }
                    else
                    {
                        DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = null", fid));
                    }
                }
#endif
                break;
            }
            case 9003:
            {

                var fid = (uint)codeSeg.operand;
                script.UnionScriptVars[fid] = OVMStack<double>.Pop();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    if (script.UnionScriptVars.ContainsKey(fid))
                    {
                        DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = {1}", fid, script.UnionScriptVars[fid]));
                    }
                    else
                    {
                        DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = null", fid));
                    }
                }
#endif
                break;
            }
            case 9004:
            {

                var fid = (uint)codeSeg.operand;
                script.UnionScriptVars[fid] = OVMStack<long>.Pop();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    if (script.UnionScriptVars.ContainsKey(fid))
                    {
                        DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = {1}", fid, script.UnionScriptVars[fid]));
                    }
                    else
                    {
                        DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = null", fid));
                    }
                }
#endif
                break;
            }
            case 9005:
            {

                var fid = (uint)codeSeg.operand;
                script.UnionScriptVars[fid] = OVMStack<ulong>.Pop();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    if (script.UnionScriptVars.ContainsKey(fid))
                    {
                        DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = {1}", fid, script.UnionScriptVars[fid]));
                    }
                    else
                    {
                        DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = null", fid));
                    }
                }
#endif
                break;
            }
            case 9008:
            {

                var fid = (uint)codeSeg.operand;
                script.UnionScriptVars[fid] = OVMStack<bool>.Pop();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    if (script.UnionScriptVars.ContainsKey(fid))
                    {
                        DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = {1}", fid, script.UnionScriptVars[fid]));
                    }
                    else
                    {
                        DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = null", fid));
                    }
                }
#endif
                break;
            }
            case 9010:
            {

                var fid = (uint)codeSeg.operand;
                script.UnionScriptVars[fid] = OVMStack<Vector3>.Pop();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    if (script.UnionScriptVars.ContainsKey(fid))
                    {
                        DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = {1}", fid, script.UnionScriptVars[fid]));
                    }
                    else
                    {
                        DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = null", fid));
                    }
                }
#endif
                break;
            }
            case 9011:
            {

                var fid = (uint)codeSeg.operand;
                script.UnionScriptVars[fid] = OVMStack<Vector2>.Pop();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    if (script.UnionScriptVars.ContainsKey(fid))
                    {
                        DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = {1}", fid, script.UnionScriptVars[fid]));
                    }
                    else
                    {
                        DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = null", fid));
                    }
                }
#endif
                break;
            }
            case 9020:
            {

                var fid = (uint)codeSeg.operand;
                script.UnionScriptVars[fid] = OVMStack<int>.Pop();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    if (script.UnionScriptVars.ContainsKey(fid))
                    {
                        DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = {1}", fid, script.UnionScriptVars[fid]));
                    }
                    else
                    {
                        DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = null", fid));
                    }
                }
#endif
                break;
            }
            case 9021:
            {

                var fid = (uint)codeSeg.operand;
                script.ObjectScriptVars[fid] = OVMStack<object>.Pop();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    if (script.ObjectScriptVars.ContainsKey(fid))
                    {
                        DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = {1}", fid, script.ObjectScriptVars[fid]));
                    }
                    else
                    {
                        DebugManager.Instance.SendLog(string.Format("OVM:设置脚本变量 #{0} = null", fid));
                    }
                }
#endif
                break;
            }
            case 9100:
            {

                var fid = (uint)codeSeg.operand;
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 脚本变量压栈 #{0}", fid));
                    if (!script.UnionScriptVars.ContainsKey(fid))throw new Exception(string.Format("AgentFunction.RunVmCode PushScriptVar, 脚本变量未初始化 {0}", fid));
                }
#endif
                OVMStack<int>.Push((int)script.UnionScriptVars[fid]);
                break;
            }
            case 9101:
            {

                var fid = (uint)codeSeg.operand;
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 脚本变量压栈 #{0}", fid));
                    if (!script.UnionScriptVars.ContainsKey(fid))throw new Exception(string.Format("AgentFunction.RunVmCode PushScriptVar, 脚本变量未初始化 {0}", fid));
                }
#endif
                OVMStack<uint>.Push((uint)script.UnionScriptVars[fid]);
                break;
            }
            case 9102:
            {

                var fid = (uint)codeSeg.operand;
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 脚本变量压栈 #{0}", fid));
                    if (!script.UnionScriptVars.ContainsKey(fid))throw new Exception(string.Format("AgentFunction.RunVmCode PushScriptVar, 脚本变量未初始化 {0}", fid));
                }
#endif
                OVMStack<float>.Push((float)script.UnionScriptVars[fid]);
                break;
            }
            case 9103:
            {

                var fid = (uint)codeSeg.operand;
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 脚本变量压栈 #{0}", fid));
                    if (!script.UnionScriptVars.ContainsKey(fid))throw new Exception(string.Format("AgentFunction.RunVmCode PushScriptVar, 脚本变量未初始化 {0}", fid));
                }
#endif
                OVMStack<double>.Push((double)script.UnionScriptVars[fid]);
                break;
            }
            case 9104:
            {

                var fid = (uint)codeSeg.operand;
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 脚本变量压栈 #{0}", fid));
                    if (!script.UnionScriptVars.ContainsKey(fid))throw new Exception(string.Format("AgentFunction.RunVmCode PushScriptVar, 脚本变量未初始化 {0}", fid));
                }
#endif
                OVMStack<long>.Push((long)script.UnionScriptVars[fid]);
                break;
            }
            case 9105:
            {

                var fid = (uint)codeSeg.operand;
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 脚本变量压栈 #{0}", fid));
                    if (!script.UnionScriptVars.ContainsKey(fid))throw new Exception(string.Format("AgentFunction.RunVmCode PushScriptVar, 脚本变量未初始化 {0}", fid));
                }
#endif
                OVMStack<ulong>.Push((ulong)script.UnionScriptVars[fid]);
                break;
            }
            case 9108:
            {

                var fid = (uint)codeSeg.operand;
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 脚本变量压栈 #{0}", fid));
                    if (!script.UnionScriptVars.ContainsKey(fid))throw new Exception(string.Format("AgentFunction.RunVmCode PushScriptVar, 脚本变量未初始化 {0}", fid));
                }
#endif
                OVMStack<bool>.Push((bool)script.UnionScriptVars[fid]);
                break;
            }
            case 9110:
            {

                var fid = (uint)codeSeg.operand;
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 脚本变量压栈 #{0}", fid));
                    if (!script.UnionScriptVars.ContainsKey(fid))throw new Exception(string.Format("AgentFunction.RunVmCode PushScriptVar, 脚本变量未初始化 {0}", fid));
                }
#endif
                OVMStack<Vector3>.Push((Vector3)script.UnionScriptVars[fid]);
                break;
            }
            case 9111:
            {

                var fid = (uint)codeSeg.operand;
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 脚本变量压栈 #{0}", fid));
                    if (!script.UnionScriptVars.ContainsKey(fid))throw new Exception(string.Format("AgentFunction.RunVmCode PushScriptVar, 脚本变量未初始化 {0}", fid));
                }
#endif
                OVMStack<Vector2>.Push((Vector2)script.UnionScriptVars[fid]);
                break;
            }
            case 9120:
            {

                var fid = (uint)codeSeg.operand;
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 脚本变量压栈 #{0}", fid));
                    if (!script.UnionScriptVars.ContainsKey(fid))throw new Exception(string.Format("AgentFunction.RunVmCode PushScriptVar, 脚本变量未初始化 {0}", fid));
                }
#endif
                OVMStack<int>.Push((int)script.UnionScriptVars[fid]);
                break;
            }
            case 9121:
            {

                var fid = (uint)codeSeg.operand;
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("OVM: 脚本变量压栈 #{0}", fid));
                    if (!script.ObjectScriptVars.ContainsKey(fid))throw new Exception(string.Format("AgentFunction.RunVmCode PushScriptVar, 脚本变量未初始化 {0}", fid));
                }
#endif
                OVMStack<object>.Push(script.ObjectScriptVars[fid]);
                break;
            }
            case 9900:
            {
                string log = null;
                log = OVMStack<int>.Pop().ToString();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("-------- {0}", log));
                }
#endif
                break;
            }
            case 9901:
            {
                string log = null;
                log = OVMStack<uint>.Pop().ToString();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("-------- {0}", log));
                }
#endif
                break;
            }
            case 9902:
            {
                string log = null;
                log = OVMStack<float>.Pop().ToString();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("-------- {0}", log));
                }
#endif
                break;
            }
            case 9903:
            {
                string log = null;
                log = OVMStack<double>.Pop().ToString();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("-------- {0}", log));
                }
#endif
                break;
            }
            case 9904:
            {
                string log = null;
                log = OVMStack<long>.Pop().ToString();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("-------- {0}", log));
                }
#endif
                break;
            }
            case 9905:
            {
                string log = null;
                log = OVMStack<ulong>.Pop().ToString();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("-------- {0}", log));
                }
#endif
                break;
            }
            case 9908:
            {
                string log = null;
                log = OVMStack<bool>.Pop().ToString();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("-------- {0}", log));
                }
#endif
                break;
            }
            case 9910:
            {
                string log = null;
                log = OVMStack<Vector3>.Pop().ToString();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("-------- {0}", log));
                }
#endif
                break;
            }
            case 9911:
            {
                string log = null;
                log = OVMStack<Vector2>.Pop().ToString();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("-------- {0}", log));
                }
#endif
                break;
            }
            case 9920:
            {
                string log = null;
                log = OVMStack<int>.Pop().ToString();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("-------- {0}", log));
                }
#endif
                break;
            }
            case 9921:
            {
                string log = null;
                var obj = OVMStack<object>.Pop();
                if (obj != null) log = obj.ToString();
#if UNITY_EDITOR && !SS_DISABLE_TRANSPORT
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.SendLog(string.Format("-------- {0}", log));
                }
#endif
                break;
            }
            case 19998:
            default :
                throw new Exception(string.Format("AgentFunction.RunVmCode , 未知命令 {0}", op));
            }
            return 0;
        }
#endif
    }
}