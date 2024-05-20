using HybirdFrameworkCore.Autofac.Attribute;

namespace Service.Car.Msg.Host.Req;

public class SetParamMsg: BaseMsg
{
    /// <summary>
    /// 车辆累计放电量
    /// </summary>
    [Property(248, 24, scale: 0.01, round: 2)]
    public double AccDischargeCount { get; set; }

    /// <summary>
    /// 车辆累计回馈电量
    /// </summary>
    [Property(272, 24, scale: 0.01, round: 2)]
    public double AccFallbackCount { get; set; }

    /// <summary>
    /// 车辆累计插枪充电量
    /// </summary>
    [Property(296, 24, scale: 0.01, round: 2)]
    public double AccChargeCount { get; set; }

    /// <summary>
    /// 5 车辆累计综合能耗
    /// </summary>
    [Property(320, 24, scale: 0.01, round: 2)]
    public double AccKgce { get; set; }

    /// <summary>
    /// 6 本次实时放电量
    /// </summary>
    [Property(344, 24, scale: 0.01, round: 2)]
    public double ThisTimeRealDischarge { get; set; }

    /// <summary>
    /// 7 上一次结算放电量
    /// </summary>
    [Property(368, 24, scale: 0.01, round: 2)]
    public double LastTimeBalanceDischarge { get; set; }

    /// <summary>
    /// 8 本次实时回馈电量
    /// </summary>
    [Property(392, 24, scale: 0.01, round: 2)]
    public double ThisTimeRealFeedbackPower { get; set; }

    /// <summary>
    /// 9 上一次结算回馈电量
    /// </summary>
    [Property(416, 24, scale: 0.01, round: 2)]
    public double LastTimeBalanceFeedbackPower { get; set; }

    /// <summary>
    /// 10 本次实时插枪充电量
    /// </summary>
    [Property(440, 24, scale: 0.01, round: 2)]
    public double ThisTimeRealChargeCount { get; set; }

    /// <summary>
    /// 11 上一次结算插枪充电量
    /// </summary>
    [Property(464, 24, scale: 0.01, round: 2)]
    public double LastTimeBalanceChargeCount { get; set; }

    /// <summary>
    /// 12 本次实时综合能耗
    /// </summary>
    [Property(488, 24, scale: 0.01, round: 2)]
    public double ThisTimeRealKgce { get; set; }

    /// <summary>
    /// 13 上一次结算综合能耗
    /// </summary>
    [Property(512, 24, scale: 0.01, round: 2)]
    public double LastTimeBalanceKgce { get; set; }

    /// <summary>
    /// 14 待结算电费电量
    /// </summary>
    [Property(536, 24, scale: 0.01, round: 2)]
    public double ElectricityToBeSettled { get; set; }

    public SetParamMsg()
    {
        Cmd = 0x11;
        Length = 70;
    }
}