using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace com.buf.battlescriptx
{
    public interface IDebug
    {
        void LogError(string log);
        void LogWarning(string log);
        void Log(string log);
        void Assert(bool condition, string msg);
        float GetFixedTime();
    }
}
