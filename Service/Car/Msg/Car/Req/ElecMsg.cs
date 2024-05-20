using HybirdFrameworkCore.Autofac.Attribute;

namespace Service.Car.Msg.Car.Req;

public class ElecMsg : BaseMsg
{
    /// <summary>
    /// 累计放电量
    /// </summary>
    [Property(248, 24, scale: 0.01, round: 2)]
    public double AccDischargeCount { get; set; }

    /// <summary>
    /// 累计放电量
    /// </summary>
    [Property(272, 24, scale: 0.01, round: 2)]
    public double AccFallbackCount { get; set; }

    /// <summary>
    /// 累计放电量
    /// </summary>
    [Property(296, 24, scale: 0.01, round: 2)]
    public double AccChargeCount { get; set; }
}