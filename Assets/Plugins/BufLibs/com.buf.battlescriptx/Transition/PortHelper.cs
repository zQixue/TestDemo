using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Text;

namespace com.buf.battlescriptx
{
    class PortHelper
    {

        #region 指定类型的端口是否已经被使用了
        /// <summary>
        /// 指定类型的端口是否已经被使用了
        /// </summary>
        /// <param name="port">端口号</param>
        /// <param name="type">端口类型</param>
        /// <returns></returns>
        public static bool IsPortInUse(int port, PortType type)
        {
            return false;
            //bool flag = false;
            //IPGlobalProperties properties = IPGlobalProperties.GetIPGlobalProperties();
            //IPEndPoint[] ipendpoints = null;
            //if (type == PortType.TCP)
            //{
            //    ipendpoints = properties.GetActiveTcpListeners();
            //}
            //else
            //{
            //    ipendpoints = properties.GetActiveUdpListeners();
            //}
            //foreach (IPEndPoint ipendpoint in ipendpoints)
            //{
            //    if (ipendpoint.Port == port)
            //    {
            //        flag = true;
            //        break;
            //    }
            //}
            //ipendpoints = null;
            //properties = null;
            //return flag;
        }
        #endregion

    }

    #region 端口枚举类型
    /// <summary>
    /// 端口类型
    /// </summary>
    enum PortType
    {
        /// <summary>
        /// TCP类型
        /// </summary>
        TCP,
        /// <summary>
        /// UDP类型
        /// </summary>
        UDP
    }
    #endregion
}
