#if UNITY_EDITOR
    using UnityEngine;
    using com.buf.battlePus.common;
#endif

using System;
using System.IO;


namespace com.buf.battlescriptx
{
    [Serializable]
    public class SSConfig
    {        
        public int portGroup = 0;

        static SSConfig _instance;
        public static SSConfig Instance {
            
            get
            {
#if UNITY_EDITOR
                if (_instance != null) return _instance;
                string filePath = Application.dataPath + "/../Tools/battleEditor/save/state_script_extra_config.json";
                try
                {
                    if (File.Exists(filePath))
                    {
                        StreamReader sr = new StreamReader(filePath);
                        string json = sr.ReadToEnd();
                        _instance = JsonUtility.FromJson<SSConfig>(json);
                        sr.Close();
                    }
  
                }
                catch (Exception ex)
                {
                    
                }
                if (_instance == null)
                {
                    _instance = new SSConfig();
                    var str = JsonUtility.ToJson(_instance);
                    CommonUtil.MakeDir(Path.GetDirectoryName(filePath));
                    File.WriteAllText(filePath, str);
                }

                
                return _instance;
#else
                if (_instance != null) return _instance;
                if (_instance != null) _instance = new SSConfig();
                return _instance;
#endif
            }
        }
    }
}
