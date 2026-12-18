#if UNITY_EDITOR
using UnityEngine;
using System.Collections;
using com.buf.battlescriptx.transition;
using System.IO;
using pb = global::Google.Protobuf;
namespace com.buf.battlescriptx
{
    [ExecuteInEditMode]
    public class BattlePusLevel : MonoBehaviour
    {
        public string guid = "";
        public string templatePath = "";
        public string showName = "";
        public bool Valid { get; set; }
        private void Awake()
        {
            var isValid = TransitionHolder.IsValid;
            if (!isValid) return;
            OLevel lvl = new OLevel();
            lvl.LevelGuid = guid;
            byte[] serializedBytes = new byte[lvl.CalculateSize()];
            {
                using (pb::CodedOutputStream pbstream = new pb::CodedOutputStream(serializedBytes))
                {
                    lvl.WriteTo(pbstream);
                    TransitionHolder.SendUDPData(OPackType.U2OLevelSelected, serializedBytes);
                }
            }
        }

        private void OnEnable()
        {
            //Valid = true;
        }

        private void OnDisable()
        {
            //Valid = false;
        }



        //private void Update()
        //{
        //    if (transform.hasChanged)
        //    {

        //        //if (m_transport == null) return;
        //        var transport = TransitionEditor.GetInstance();
        //        if (transport == null) return;
        //        //Debug.Log("transform changed");
        //        ObjInfo oi = new ObjInfo();
        //        oi.Guid = guid;
        //        oi.IncreaseId = TransitionEditor.GetGlobalIncreaseId();
        //        oi.Position = new V3();
        //        oi.Position.X = transform.position.x;
        //        oi.Position.Y = transform.position.y;
        //        oi.Position.Z = transform.position.z;

        //        oi.Rotation = new V3();
        //        //var angle = 0.0f;
        //        //var axis = new Vector3();
        //        //transform.rotation.ToAngleAxis(out angle, out axis);
        //        var angles = transform.rotation.eulerAngles;
        //        oi.Rotation.X = angles.x;
        //        oi.Rotation.Y = angles.y;
        //        oi.Rotation.Z = angles.z;

        //        //Debug.Log(angles);

        //        byte[] serializedBytes = new byte[oi.CalculateSize()];
        //        {
        //            using (pb::CodedOutputStream pbstream = new pb::CodedOutputStream(serializedBytes))
        //            {
        //                oi.WriteTo(pbstream);
        //                transport.SendUDPData(OPackType.U2OUpdateTransform, serializedBytes);
        //            }
        //        }
        //        //oi.WriteTo()
        //        //m_transport.sen
        //        transform.hasChanged = false;
        //    }
        //}
    }
}
#endif
