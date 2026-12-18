#if UNITY_EDITOR
using System.Diagnostics;
using System.IO;
using UnityEngine;
using UnityEditor;

public class BattlePusTools : ScriptableObject
{
    public static bool OpenDebug = false;
    [MenuItem("Tools/战斗编辑器")]
    public static void OpenBattlePus()
    {            
        // 可执行文件的路径
        string filePath = Path.Combine(Application.dataPath, "../Tools/battleEditor/battleEditor.exe");

        // 检查文件是否存在
        if (File.Exists(filePath))
        {
            // 创建进程启动信息
            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = filePath, // 可执行文件路径
                Arguments = "openStateScript", // 启动后直接进入状态脚本编辑界面
                UseShellExecute = true, // 是否使用系统外壳启动
                CreateNoWindow = true // 是否隐藏窗口
            };

            // 启动进程
            Process process = new Process
            {
                StartInfo = startInfo
            };

            try
            {
                process.Start(); // 启动外部程序
            }
            catch (System.Exception e)
            {
                UnityEngine.Debug.LogError($"启动程序失败：{e.Message}");
            }
        }
        else
        {
            UnityEngine.Debug.LogError("文件不存在，请检查路径！");
        }
    }
}
#endif