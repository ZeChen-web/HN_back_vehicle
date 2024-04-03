using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HybirdFrameworkServices
{
    public class CMD2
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
        /// 充电桩编码  32位  ASCII 编码
        /// </summary>
        public string ASCIINum { get; set; }
        /// <summary>
        /// 类型
        /// <para>0-查询</para>
        /// <para>1-设置</para>
        /// </summary>
        public byte Type { get; set; }
        /// <summary>
        /// 设置/查询参数启始地址
        /// </summary>
        public uint SAddress { get; set; }
        /// <summary>
        /// 设置/查询个数 1 同设置命令地址
        /// </summary>
        public byte SNum { get; set; }
        /// <summary>
        /// 设置/查询结果
        /// <para>0 表示成功</para>
        /// <para>其它失败</para>
        /// </summary>
        public byte SResult { get; set; }
        /// <summary>
        /// 查询参数信息
        /// </summary>
        public string SData { get; set; }
    }
}
