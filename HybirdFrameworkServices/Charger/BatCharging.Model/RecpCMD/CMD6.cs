using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HybirdFrameworkServices
{
    public class CMD6
    {
        /// <summary>
        /// 预留
        /// </summary>
        public ushort value01 { get; set; }
        /// <summary>
        /// 预留
        /// </summary>
        public ushort Reserved2 { get; set; }
        /// <summary>
        /// 充电桩编码 32位
        /// </summary>
        public string ASCIINum { get; set; }
        /// <summary>
        /// 充电枪口
        /// </summary>
        public byte ChargMuzzle { get; set; }
        /// <summary>
        /// 命令起始标志
        /// </summary>
        public uint CommandMark { get; set; }
        /// <summary>
        /// 命令个数
        /// </summary>
        public byte CommandNum { get; set; }
        /// <summary>
        /// 命令执行结果
        /// </summary>
        public byte CommandResult { get; set; }
    }
}
