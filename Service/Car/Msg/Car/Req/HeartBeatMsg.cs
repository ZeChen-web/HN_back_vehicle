using HybirdFrameworkCore.Autofac.Attribute;

namespace Service.Car.Msg.Car.Req;

public class HeartBeatMsg: BaseMsg
{
    /// <summary>
    /// 锁止状态 1 解锁状态 2 上锁状态
    /// </summary>
    [Property(248, 8)]
    public byte LockStatus { get; set; }
    /// <summary>
    /// 钥匙状态 0: OFF 1: ACC 2: ON 0xFF: 不支持
    /// </summary>
    [Property(256, 8)]
    public byte KeyStatus { get; set; }
    /// <summary>
    /// 电磁阀驱动状态  0：驱动关闭 1：驱动打开
    /// </summary>
    [Property(264, 8)]
    public byte SolenoidValveStatus { get; set; }
}