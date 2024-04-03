using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HybirdFrameworkServices
{
    public class CMD221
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
        /// 充电口号
        /// </summary>
        public byte ChargNum { get; set; }
        /// <summary>
        /// 充电卡号 32
        /// </summary>
        public string ChargID { get; set; }
        /// <summary>
        /// 内部索引号
        /// </summary>
        public uint IndexNum { get; set; }
        /// <summary>
        /// 7、8、9 字段有效标志
        /// <para>0- 无效</para>
        /// <para>1- 有效</para>
        /// </summary>
        public byte ValidMark { get; set; }
        /// <summary>
        /// 充电优惠前金额
        /// </summary>
        public uint InitialCost { get; set; }
        /// <summary>
        /// 充电折扣金额
        /// </summary>
        public uint DiscountCost { get; set; }
        /// <summary>
        /// 充电实扣金额
        /// </summary>
        public uint NetCost { get; set; }
        /// <summary>
        /// 用户剩余金额
        /// </summary>
        public uint Balance { get; set; }
        /// <summary>
        /// 充电实扣电费
        /// </summary>
        public uint NetElectricCost { get; set; }
        /// <summary>
        /// 充电实扣服务费
        /// </summary>
        public uint NetServiceCost { get; set; }
    }
}
