using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace com.buf.battlescriptx
{
    public interface ITriggerParam<T>
    {
        void ProvideOutParam(uint iOutParamId , out T res);
    }
}
