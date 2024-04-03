using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HybirdFrameworkServices
{
    public class CMD1402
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
        /// 结果
        /// <para>1:收到开始连接</para>
        /// <para>2:版本号一致,不执行下载</para>
        /// <para>3:充电中,空闲执行下载</para>
        /// <para>4.:其他原因，执行失败</para>
        /// </summary>
        public byte Result { get; set; }
    }
}
