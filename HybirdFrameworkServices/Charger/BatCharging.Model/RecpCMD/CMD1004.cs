using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HybirdFrameworkServices
{
    public class CMD1004
    {
        /// <summary>
        /// 允许服务发送的升级数据报文数据长度
        /// 1. CMD=1007 的数据长度不能超过此限制, 建议不超过 4096 byte
        /// </summary>
        public int DataLength { get; set; }
    }
}
