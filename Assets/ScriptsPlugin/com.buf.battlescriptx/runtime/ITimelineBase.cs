using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace com.buf.battlescriptx
{
    public interface ITimelineBase
    {
        float GetStartTime();
        float GetEndTime();
        void CheckEnd();
        void StartPlay();
        void EndPlay();
    }

}
