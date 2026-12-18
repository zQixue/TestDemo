using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace com.buf.battlescriptx
{
    public class TimelineNodeData : StateScriptNodeData
    {
        public float startTime;
        public float endTime;
        public override void Load(BinaryReader br)
        {
            base.Load(br);
            startTime = br.ReadSingle();
            endTime = br.ReadSingle();
        }
    }
}
