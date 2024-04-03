using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HybirdFrameworkServices
{
    public class CMD3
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
        /// 类型
        /// <para>0查询</para>
        /// <para>1设置</para>
        /// </summary>
        public byte Type { get; set; }
        /// <summary>
        /// 设置/查询参数起始地址
        /// </summary>
        public uint SAddress { get; set; }
        /// <summary>
        /// 设置参数字节数
        /// </summary>
        public ushort SBytes { get; set; }
        /// <summary>
        /// 设置数据
        /// </summary>
        public byte[] SData { get; set; }
    }
}
