using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HybirdFrameworkServices
{
    public class CMD5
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
        /// 充电口
        /// </summary>
        public byte RechargeableMuzzle { get; set; }
        /// <summary>
        /// 起始命令地址
        /// <para>1-----预留</para>
        /// <para>2-----停止充电</para>
        /// <para>3-----预留</para>
        /// <para>4-----充电控制方式</para>
        /// <para>5-----预留</para>
        /// <para>6-----预留</para>
        /// <para>7-----电阻模式输出电压</para>
        /// <para>8-----电阻模式输出电流</para>
        /// <para>9-----充电模式</para>
        /// <para>10----取消预约充电</para>
        /// <para>11----设备重启</para>
        /// <para>12----进入升级模式</para>
        /// <para>13----进入正常应用模式</para>
        /// <para>14----立即上报一次签到106 报文</para>
        /// <para>15----立即上报一次桩状态信息 104 报文</para>
        /// <para>16----扫描支付成功</para>
        /// <para>17----实时充电（限制）最大充电功率</para>
        /// <para>18----负载类型</para>
        /// <para>19----绝缘检测</para>
        /// <para>20----模块类型</para>
        /// <para>21----本地计费</para>
        /// <para>22----刷卡密码输入流程</para>
        /// <para>23----充电暂停服务</para>
        /// <para>24----输出电压较准</para>
        /// <para>25----离线时默认限功率</para>
        /// <para>26----充电机限电流</para>
        /// </summary>
        public uint CommandAddress { get; set; }
        /// <summary>
        /// 命令个数
        /// </summary>
        public byte CommandNum { get; set; }
        /// <summary>
        /// 命令参数长度
        /// </summary>
        public ushort CommandLength { get; set; }
        /// <summary>
        /// 命令参数
        /// </summary>
        public byte[] CommandData { get; set; }
    }
}
