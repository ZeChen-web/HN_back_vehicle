using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HybirdFrameworkServices
{
    public class CMD1008
    {
        /// <summary>
        /// 正确接收到SN
        /// </summary>
        public byte ReceiveSN { get; set; }
        /// <summary>
        /// 写入成功标志
        /// 0-写入成功 、1-写入失败
        /// </summary>
        public byte WriteFlag { get; set; }
        /// <summary>
        /// 预留
        /// </summary>
        public short Reserved1 { get; set; }
        /// <summary>
        /// 预留
        /// </summary>
        public int Reserved2 { get; set; }
    }
}
