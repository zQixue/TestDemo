using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace com.buf.battlescriptx
{
    public interface IScriptLoader
    {
        byte[] LoadScript(string path);
    }
}
