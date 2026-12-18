using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace com.buf.battlescriptx
{
    public interface IDataStorage
    {
        uint AllocInt();
        uint AllocFloat();
        uint AllocBoolean();

        void WriteInt(uint offset, int val);
        void WriteFloat(uint offset, float val);
        void WriteBool(uint offset, bool val);

        int ReadInt(uint offset);
        float ReadFloat(uint offset);
        bool ReadBool(uint offset);
    }
}
