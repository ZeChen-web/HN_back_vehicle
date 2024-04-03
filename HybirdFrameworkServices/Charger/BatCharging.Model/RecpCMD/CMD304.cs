using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HybirdFrameworkServices
{
    public class CMD304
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
        /// 工作状态
        /// <para>0-空闲中</para>
        /// <para>1-正准备开始充电</para>
        /// <para>2-充电进行中</para>
        /// <para>3-充电结束</para>
        /// <para>4-启动失败</para>
        /// <para>5-预约状态</para>
        /// <para>6-系统故障(不能给汽车充电)</para>
        /// </summary>
        public byte WorkState { get; set; }
        /// <summary>
        /// 车连接状态
        /// <para>0-断开</para>
        /// <para>1-半连接</para>
        /// <para>2-连接</para>
        /// </summary>
        public byte connectState { get; set; }
        /// <summary>
        /// BRM 车辆辨识报文 64
        /// </summary>
        public string BRMMessage { get; set; }
        /// <summary>
        /// VBI 报文 64
        /// </summary>
        public string VBIMessage { get; set; }
        /// <summary>
        /// BCP 动力蓄电池充电参数 16
        /// </summary>
        public string ChargParameter { get; set; }
        /// <summary>
        /// BRO 电池充电准备就绪状态
        /// </summary>
        public ulong ReadyState { get; set; }
        /// <summary>
        /// BCL 电池充电需求
        /// </summary>
        public ulong ChargDemand { get; set; }
        /// <summary>
        /// BCS 电池充电总状态 16
        /// </summary>
        public string TotalState { get; set; }
        /// <summary>
        /// BSM 动力蓄电池状态信息
        /// </summary>
        public uint StateInfo { get; set; }
        /// <summary>
        /// BST 中止充电
        /// </summary>
        public uint StopCharg { get; set; }
        /// <summary>
        /// BSD BMS 统计数据
        /// </summary>
        public uint StatisticData { get; set; }
        /// <summary>
        /// BEM 报文
        /// </summary>
        public uint BEMMessage { get; set; }
    }
}
