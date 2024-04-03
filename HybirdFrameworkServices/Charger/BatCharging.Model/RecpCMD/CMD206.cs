using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HybirdFrameworkServices
{
    public class CMD206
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
        /// 充电卡号
        /// </summary>
        public string ChargID { get; set; }
        /// <summary>
        /// 用户充电密码
        /// </summary>
        public string ChargPassword { get; set; }
        /// <summary>
        /// 卡扇区数据随机数
        /// </summary>
        public string RandomData { get; set; }
    }
}
