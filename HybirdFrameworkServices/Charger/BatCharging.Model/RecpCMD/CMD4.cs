using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HybirdFrameworkServices
{
    public class CMD4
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
        /// 充电桩编码 32位
        /// </summary>
        public string ASCIINum { get; set; }
        /// <summary>
        /// 类型
        /// </summary>
        public byte Type { get; set; }
        /// <summary>
        /// 设置/查询参数启始地址
        /// </summary>
        public uint SAddress { get; set; }
        /// <summary>
        /// 设置/查询结果
        /// </summary>
        public byte SResult { get; set; }
        /// <summary>
        /// 设置参数信息
        /// </summary>
        public string SData { get; set; }
    }
}
