using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HybirdFrameworkServices
{
    public class CMD210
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
        /// 充电桩编码
        /// </summary>
        public string ASCIINum { get; set; }
        /// <summary>
        /// 充电枪号
        /// </summary>
        public byte ChargGunNum { get; set; }
        /// <summary>
        /// 启动结果 0正常
        /// </summary>
        public uint StartResult { get; set; }
    }
}
