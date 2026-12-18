#if UNITY_EDITOR
using UnityEngine;
using System.Collections;
using com.buf.battlescriptx.transition;
using System.IO;
using pb = global::Google.Protobuf;
using System;

#if UNITY_2021_3_OR_NEWER
using UnityEditor.SceneManagement;
#else
using UnityEditor.Experimental.SceneManagement;
#endif

namespace com.buf.battlescriptx
{
    [ExecuteInEditMode]
    [SelectionBase]
    public class BattlePusObject : MonoBehaviour
    {
        public string guid = "";
        public string showName = "";
        public string typeName = "";
        public string typeGuid = "";
        public float editorX = 0;
        public float editorY = 0;
        public string prefab = "";
        


        bool IsPrefabStage()
        {
#if !UNITY_2017
            return PrefabStageUtility.GetCurrentPrefabStage() != null;
#else
            //return UnityEditor.SceneManagement.PrefabStageUtility.GetCurrentPrefabStage() != null;
            return false;
#endif
        }
        
        private void Awake()
        {
            if (s_lock || IsPrefabStage())
            {                
                return;
            }
            if (PackSolverMain.s_nodeMap.ContainsKey(guid))
            {
                //复制的对象，发送给编辑器
                var oldGuid = guid;
                guid = Guid.NewGuid().ToString();
                DoCopyCreate(oldGuid ,  guid);
                PackSolverMain.s_nodeMap[guid] = this.gameObject;
            }
            else
            {
                if (guid == "")
                {
                    guid = Guid.NewGuid().ToString();
                    DoCreate(guid);
                    PackSolverMain.s_nodeMap[guid] = this.gameObject;

                    //if (UnityEditor.PrefabUtility.IsPartOfAnyPrefab(this.gameObject))
                    {
#if !UNITY_2017
                        UnityEditor.PrefabUtility.UnpackPrefabInstance(this.gameObject, UnityEditor.PrefabUnpackMode.OutermostRoot, UnityEditor.InteractionMode.AutomatedAction);
#endif
                    }

                    var ol = FindObjectOfType<BattlePusLevel>();
                    if (ol != null)
                    {
                        gameObject.transform.parent = ol.transform;
                    }
                    gameObject.name = String.IsNullOrEmpty(showName)? typeName : showName;

                    for (int i = 0; i < transform.childCount; i++)
                    {
                        transform.GetChild(i).hideFlags = HideFlags.HideInHierarchy | HideFlags.HideInInspector | HideFlags.NotEditable;
                    }

                }
                
            }
        }
        //private void OnDisable()
        //{
        //    Debug.Log("oo dis");
        //}
        private void OnDestroy()
        {
            var ol = FindObjectOfType<BattlePusLevel>();
            if (ol != null && ol.isActiveAndEnabled)            
            {
                if (s_lock || IsPrefabStage())
                {
                    return;
                }
                if (guid != "") { DoDelete(guid); }
            }
        }

        private Vector3 m_lastBoxSize;
        public ObjInfo ObjInfoFromEditor { get; set; }

        private void Update()
        {
            var col = GetComponent<BoxCollider>();
            bool isColSizeChanged = col != null && col.size != m_lastBoxSize;
            if (transform.hasChanged || isColSizeChanged)
            {

                UpdateInBattlePus();
                //oi.WriteTo()
                //m_transport.sen
                transform.hasChanged = false;
            }

            if (col != null)
            {
                m_lastBoxSize = col.size;
            }
        }
        public void UpdateInBattlePus()
        {
            //if (m_transport == null) return;
            var isValid = TransitionHolder.IsValid;
            if (!isValid) return;
            //Debug.Log("UpdateInBattlePus");
            ObjInfo oi = new ObjInfo();
            oi.Guid = guid;
            oi.IncreaseId = TransitionHolder.GetGlobalIncreaseId();
            oi.Position = new V3();
            oi.Position.X = transform.position.x;
            oi.Position.Y = transform.position.y;
            oi.Position.Z = transform.position.z;

            oi.Rotation = new V3();
            //var angle = 0.0f;
            //var axis = new Vector3();
            //transform.rotation.ToAngleAxis(out angle, out axis);
            var angles = transform.rotation.eulerAngles;
            oi.Rotation.X = angles.x;
            oi.Rotation.Y = angles.y;
            oi.Rotation.Z = angles.z;

            var col = GetComponent<BoxCollider>();
            if (col != null)
            {
                oi.BoxSize = new V3();
                oi.BoxSize.X = col.size.x;
                oi.BoxSize.Y = col.size.y;
                oi.BoxSize.Z = col.size.z;
            }

            //Debug.Log(angles);

            byte[] serializedBytes = new byte[oi.CalculateSize()];
            {
                using (pb::CodedOutputStream pbstream = new pb::CodedOutputStream(serializedBytes))
                {
                    oi.WriteTo(pbstream);
                    TransitionHolder.SendUDPData(OPackType.U2OUpdateTransform, serializedBytes);
                }
            }
        }

        public static bool s_lock; 
        internal void DoSelected()
        {
            if (s_lock || IsPrefabStage())
            {
                return;
            }
            var isValid = TransitionHolder.IsValid;
            if (!isValid) return;
            FocusToNode node = new FocusToNode();
            node.Guid = guid;
            byte[] serializedBytes = new byte[node.CalculateSize()];
            {
                using (pb::CodedOutputStream pbstream = new pb::CodedOutputStream(serializedBytes))
                {
                    node.WriteTo(pbstream);
                    TransitionHolder.SendUDPData(OPackType.U2OFocusNode, serializedBytes);
                }
            }
        }

        internal void DoDelete(string guid)
        {

            var isValid = TransitionHolder.IsValid;
            if (!isValid) return;
            SimpleNode node = new SimpleNode();            
            node.Guid = guid;
            byte[] serializedBytes = new byte[node.CalculateSize()];
            {
                using (pb::CodedOutputStream pbstream = new pb::CodedOutputStream(serializedBytes))
                {
                    node.WriteTo(pbstream);
                    TransitionHolder.SendUDPData(OPackType.U2ODeleteNode, serializedBytes);
                }
            }
        }
        internal void DoCreate(string newGuid)
        {
            if (s_lock || IsPrefabStage())
            {
                return;
            }
            var isValid = TransitionHolder.IsValid;
            if (!isValid) return;
            CopyObject node = new CopyObject();
            node.CopyGuid = "";
            node.Guid = newGuid;
            node.TypeGuid = typeGuid;
            node.Prefab = prefab;
            byte[] serializedBytes = new byte[node.CalculateSize()];
            {
                using (pb::CodedOutputStream pbstream = new pb::CodedOutputStream(serializedBytes))
                {
                    node.WriteTo(pbstream);
                    TransitionHolder.SendUDPData(OPackType.U2OCreateNode, serializedBytes);
                }
            }
        }
        internal void DoCopyCreate(string oldGuid , string newGuid)
        {
            if (s_lock || IsPrefabStage())
            {
                return;
            }
            var isValid = TransitionHolder.IsValid;
            if (!isValid) return;
            CopyObject node = new CopyObject();
            node.CopyGuid = oldGuid;
            node.Guid = newGuid;
            node.Prefab = prefab;
            byte[] serializedBytes = new byte[node.CalculateSize()];
            {
                using (pb::CodedOutputStream pbstream = new pb::CodedOutputStream(serializedBytes))
                {
                    node.WriteTo(pbstream);
                    TransitionHolder.SendUDPData(OPackType.U2OCreateNode, serializedBytes);
                }
            }
        }

        private void OnDrawGizmos()
        {
            var col = GetComponent<BoxCollider>();
            if (col != null)
            {
                var oldClr = Gizmos.color;
                Gizmos.color = new Color32(0, 0, 255, 60);
                Gizmos.DrawCube(transform.TransformPoint(Vector3.zero), col.size);
                Gizmos.color = new Color32(0, 0, 255, 255);
                Gizmos.DrawWireCube(transform.TransformPoint(Vector3.zero), col.size);                
                
                Gizmos.color = oldClr;
            }
        }
    }
}
#endif
