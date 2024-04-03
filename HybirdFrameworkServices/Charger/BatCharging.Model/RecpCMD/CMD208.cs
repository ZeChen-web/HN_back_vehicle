using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HybirdFrameworkServices
{
    public class CMD208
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
        /// 充电桩编码
        /// </summary>
        public string ASCIINum { get; set; }
        /// <summary>
        /// 充电枪号
        /// </summary>
        public byte ChargGunNum { get; set; }
        /// <summary>
        ///  车辆 VIN 码 17
        /// </summary>
        public string VINNum { get; set; }
        /// <summary>
        /// 充电满策略
        /// <para>0:充满为止</para>
        /// <para>1:时间控制充电</para>
        /// <para>2:金额控制充电</para>
        /// <para>3:电量控制充电</para>
        /// </summary>
        public byte ChargStrategy { get; set; }
        /// <summary>
        /// 充电满策略参数
        /// 时间单位为 1 秒
        /// 金额单位为 0.01 元
        /// 电量时单位为 0.01kw
        /// </summary>
        public uint ChargStrategyPara { get; set; }
    }
}
