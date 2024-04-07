using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HybirdFrameworkServices
{
    public class CMD8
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
        /// 充电枪口
        /// </summary>
        public byte ChargMuzzle { get; set; }
        /// <summary>
        /// 命令执行结果
        /// <para>0 表示成功</para>
        /// <para>其它失败</para>
        /// </summary>
        public uint CommandResult { get; set; }
        /// <summary>
        /// 充电流水号 32
        /// </summary>
        public string ChargSerialNum { get; set; }
    }
}
