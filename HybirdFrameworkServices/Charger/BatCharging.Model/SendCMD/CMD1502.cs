using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HybirdFrameworkServices
{
    public class CMD1502
    {
        /// <summary>
        /// 预留1 长度2byte 
        /// </summary>
        public ushort Reserved1 { get; set; }
        /// <summary>
        /// 预留2 长度2byte 
        /// </summary>
        public ushort Reserved2 { get; set; }
        /// <summary>
        /// 应答码
        /// 0-允许发送 其他-不支持日志上传
        /// </summary>
        public uint AnswerCode { get; set; }
    }
}
