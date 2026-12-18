using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace com.buf.battlescriptx
{
    public enum BebavicResult
    {
        None,        
        Success,
        Failure,
        Running,
    }

    public interface IBehavic
    {
        void ReceiveChildResult(int nodeId, BebavicResult result);
        void ReturnResult(BebavicResult result);
    }
}
