using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace com.buf.battlescriptx
{
    public partial class StateScriptNodeData : BinaryReaderBase
    {

        // state node params
        #region state node params
        //public uint index;
        public uint nodeTypeId;
        public int posX;
        public int posY;
        public int Group;

        public Dictionary<uint, OutPort> DynamicPorts;
        public Dictionary<uint, InParam> DynamicParams;

        public uint ID { get; internal set; }
        public float startTime;
        public float endTime;
        //public string name;
        #endregion

        public virtual void Load(BinaryReader br)
        {
            //posX = br.ReadInt32();
            //posY = br.ReadInt32();
            Group = br.ReadInt32();
            if (br.ReadByte() == 1)
            {
                startTime = br.ReadSingle();
                endTime = br.ReadSingle();
            }

        }

        public void LoadDynamicOutPorts(BinaryReader br)
        {
            var count = br.ReadUInt32();
            for (int i = 0; i < count; i++)
            {
                //var opid = br.ReadUInt32();
                var op = new OutPort();
                op.Load(br);
                if (DynamicPorts == null) DynamicPorts = new Dictionary<uint, OutPort>();
                DynamicPorts[op.id] = op;

            }
        }

        public void LoadDynamicInParams(BinaryReader br)
        {
            var count = br.ReadUInt32();
            for (int i = 0; i < count; i++)
            {
                //var opid = br.ReadUInt32();
                var op = new InParam();
                op.Load(br);
                if (DynamicParams == null) DynamicParams = new Dictionary<uint, InParam>();
                DynamicParams[op.id] = op;

            }
        }

        public virtual void CollectTriggerInInfo(StateScriptNode trigger , StateScript script)
        {
        }


        /// <summary>
        /// 返回 true ，结点将填充到预加载列表
        /// </summary>
        /// <returns></returns>
        public virtual bool NeedLoadResource()
        {
            return false;
        }

        /// <summary>
        /// 结点资源加载实现
        /// </summary>
        public virtual void LoadResource()
        {

        }

        /// <summary>
        /// 加载子脚本
        /// </summary>
        public virtual void GetSubScripts(List<string> outScripts)
        {            
        }

        public virtual void OnInspectorGUI() { }
    }
}
