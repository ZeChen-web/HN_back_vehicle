using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HybirdFrameworkServices
{
    public class CMD103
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
        /// 充电口号（这个字段与 104 报文字段 5 一致）
        /// </summary>
        public byte ChargNum { get; set; }
        /// <summary>
        /// 是否立即上报一次104 报文
        /// <para>0：否</para>
        /// <para>1：是</para>
        /// </summary>
        public bool Reported { get; set; }
    }
}
