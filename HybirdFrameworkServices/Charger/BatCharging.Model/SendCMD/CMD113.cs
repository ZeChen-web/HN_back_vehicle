using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HybirdFrameworkServices
{
    public class CMD113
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
        /// 充电口号
        /// </summary>
        public byte ChargNum { get; set; }
        /// <summary>
        /// 标志
        /// <para>1-查询</para>
        /// </summary>
        public byte Sign { get; set; }
    }
}
