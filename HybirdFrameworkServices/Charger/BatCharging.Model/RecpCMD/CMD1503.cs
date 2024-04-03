using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HybirdFrameworkServices
{
    public class CMD1503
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
        /// 本次数据长度
        /// </summary>
        public uint DataLength { get; set; }
        /// <summary>
        /// 本次报文编号 新文件数据上传的第一包的数据从1 开始累加，服务器收到重复的编号要丢弃掉
        /// </summary>
        public uint MessageNum { get; set; }
        /// <summary>
        /// 日志数据
        /// </summary>
        public string LogData { get; set; }
    }
}
