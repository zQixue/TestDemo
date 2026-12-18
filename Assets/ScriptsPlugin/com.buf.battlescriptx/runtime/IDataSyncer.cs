using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace com.buf.battlescriptx
{
    public interface IDataSyncer
    {
        IDataStorage storage { get; set; }
        void Alloc(IDataStorage dataStorage);
        void ClientAuthAlloc(IDataStorage dataStorage);
    }
}