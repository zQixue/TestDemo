#if UNITY_EDITOR || OU_TRANSITION
using System.Collections.Generic;
using System.Threading;
using System;

namespace com.buf.battlescriptx
{
    public class DebugManager //:BUFSingleton<DebugManager>
    {
        public static Func<bool> IsTransitionOpenedHandler = null;
        public static Func<string, bool> SendBlockStateHandler = null;
        public static Func<string, bool> SendLogHandler = null;
        public static Func<string, bool> SendErrorHandler = null;
        public static Func<string, bool> SendWarnningHandler = null;
        
        public static Func<bool> SendActiveScriptStateHandler = null;
        public static Action TryReceiveEditorMessageHandler = null;
        public static Action SendRuntimeClearHandler = null;
        
        public static float FlashTime = 0.4f;
        public static float FlashTimeCounter { get; set; }

        public static DebugManager _instance;
        public static DebugManager Instance {
            get
            {
                if (_instance == null)
                {
                    _instance = new DebugManager();
                }

                return _instance;
            }
            set
            {
                _instance = value;
            }
        }



        public void FixedUpdate()
        {
#if !OU_TRANSITION
            if (!GlobalDefines.IsLuaDebuging)
            {
#endif
                if (StateScriptGlobal.Debuger != null)
                    DebugManager.FlashTimeCounter += StateScriptGlobal.Debuger.GetFixedTime();
                else
                    DebugManager.FlashTimeCounter += 0.05f;
                if (GlobalDefines.SelectedDebugScript != null)
                {
#if OU_TRANSITION && __CSharpLua__
                    LuaWrapApis.SetLuaDebuging(true);
#endif
                    SendActiveScriptStateHandler?.Invoke();
                }
                else
                {
#if OU_TRANSITION && __CSharpLua__
                    LuaWrapApis.SetLuaDebuging(false);
#endif
                    SendRuntimeClearHandler?.Invoke();
                }
#if !OU_TRANSITION
            }
#endif

        }


        public bool Stepping { get; set; }

        public const int GFF_GO_AND_STOP = 3;
        public const int GFF_GO = 2;
        public const int GFF_FIXEDUPDATED = 1;
        public const int GFF_INVALID = 0;

        public int GoForward { get; set; }
        //public bool GoForward { get; set; }

        public Dictionary<string, bool> BreakPoints;
        public bool IsBreakPointActive = false;
        public bool IsFocusFrameMode = false;
        public bool BerakPointExists(string bpKey)
        {
            if (BreakPoints == null) return false;
            return BreakPoints.ContainsKey(bpKey);
        }

        public void CheckBreakPointBlock(StateScript script, string bpKey)
        {
#if OU_TRANSITION
            LuaWrapApis.CheckBreakPointBlock(script, bpKey);
#else
            if (!IsBreakPointActive) return;
            if (GlobalDefines.SelectedDebugScript != null && GlobalDefines.SelectedDebugScript != script)
            {
                //如果已经选中一个脚本，则其他脚本断点不执行
                //如果未选择脚本，自动选择
                return;
            }
            if (BerakPointExists(bpKey))
            {
                DebugManager.Instance.Stepping = true;
                GlobalDefines.SelectedDebugScript = script;
                DebugManager.Instance.IsFocusScript = true;
                //float oldTime = FlashTimeCounter;

                while (true)
                {
                    //发送当前帧信息
                    if (GlobalDefines.SelectedDebugScript != null)
                    {
                        SendActiveScriptStateHandler?.Invoke();
                    }
                    //发送断点信息
                    SendBlockStateHandler?.Invoke(bpKey);

                    TryReceiveEditorMessageHandler?.Invoke();

                    if (GoForward == DebugManager.GFF_GO || GoForward == DebugManager.GFF_GO_AND_STOP)
                    {
                        if (GoForward == DebugManager.GFF_GO_AND_STOP)
                        {
                            GlobalDefines.SelectedDebugScript.StopASAP();
                        }
                        GoForward = DebugManager.GFF_INVALID;
                        DebugManager.Instance.Stepping = false;
                        //发送断点信息
                        SendBlockStateHandler?.Invoke("");
                        //FlashTimeCounter = oldTime;
                        break;
                    }
                    

                    
                    Thread.Sleep(100);

                }

            }
#endif
        }

        public static bool IsBattlePusTransitionOpened()
        {            
            return IsTransitionOpenedHandler?.Invoke() ?? false;
        }

        public static bool CanSendLog()
        {
            if (!IsBattlePusTransitionOpened()) return false;
            return DebugManager.Instance != null && (DebugManager.Instance.IsBreakPointActive && DebugManager.Instance.IsFocusScript);
        }

        public bool IsFocusScript = false;
        public bool SendLog(string message)
        {
            if (!IsBreakPointActive || !IsFocusScript) return false;
            
            return SendLogHandler?.Invoke(message) ?? false;
        }

        public bool SendWarnning(string message)
        {
            if (!IsBreakPointActive || !IsFocusScript) return false;
            return SendWarnningHandler?.Invoke(message) ?? false;
        }

        public bool SendError(string message)
        {
            if (!IsBreakPointActive || !IsFocusScript) return false;
            return SendErrorHandler?.Invoke(message) ?? false;
        }

        public void Update()
        {
            
        }
    }
}
#endif
