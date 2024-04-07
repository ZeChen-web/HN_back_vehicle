using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace HybirdFrameworkServices
{
    public class CMD1403
    {
        /// <summary>
        /// 预留
        /// </summary>
        public ushort Reserved1 { get; set; }
        /// <summary>
        /// 预留
        /// </summary>
        public ushort Reserved2 { get; set; }
        /// <summary>
        /// 进度结果
        /// <para>1:ftp 地址连接失败</para>
        /// <para>2:ftp 服务登录失败</para>
        /// <para>3:目录无权限</para>
        /// <para>4:下载失败</para>
        /// <para>5:下载 50%</para>
        /// <para>6:下载完成，进入升级模式</para>
        /// </summary>
        public byte ScheduleResult { get; set; }
    }
}
