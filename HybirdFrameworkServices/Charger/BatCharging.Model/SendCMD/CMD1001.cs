using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HybirdFrameworkServices
{
    public class CMD1001
    {
        /// <summary>
        /// 擦除查询指令
        /// 擦除:0xaa55 有效
        /// 查询:0x0000 有效
        /// </summary>
        public uint CInstruction { get; set; }
    }
}
