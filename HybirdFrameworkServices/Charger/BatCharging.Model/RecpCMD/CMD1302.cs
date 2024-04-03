using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HybirdFrameworkServices
{
    public class CMD1302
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
        /// 白名单类型
        /// <para>1-充电卡号</para>
        /// <para>2-VIN 码</para>
        /// </summary>
        public byte WhitelistType { get; set; }
        /// <summary>
        /// 操作
        /// <para>0：增加</para>
        /// <para>2：清空</para>
        /// <para>4:查询白名单版本号</para>
        /// </summary>
        public byte Operate { get; set; }
        /// <summary>
        /// 名单版本
        /// 
        /// 当前充电系统最新的名单版本号。为 0 时
        /// 则充电系统将清空白名单。
        /// </summary>
        public uint ListVersioe { get; set; }
        /// <summary>
        /// 操作结果
        /// 0：更新成功；其他：更新失败
        /// </summary>
        public byte OperatResult { get; set; }
    }
}
