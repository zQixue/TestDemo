using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace com.buf.battlescriptx
{
    public class StateScriptGlobal
    {
        /// <summary>
        /// 使用脚本前，赋值此变量，此Creater的实现由编辑器导出
        /// </summary>
        public static INodeCreater ObjectCreater;

        /// <summary>
        /// 外部实现 ILogger 接口输出log
        /// </summary>
        public static IDebug Debuger;

        /// <summary>
        /// 脚本二进制加载
        /// </summary>
        public static IScriptLoader ScriptLoader;
    }
}
