using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HybirdFrameworkServices
{
    public class CMD108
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
        /// 充电桩编码 32
        /// </summary>
        public string ASCIINum { get; set; }
        /// <summary>
        /// 告警位信息 32
        /// </summary>
        public string AlarmBitInfo { get; set; }
    }
}
