using Service.Car.Msg.Car.Req;

namespace Service.Api.Resp;

/// <summary>
/// 车辆返回
/// </summary>
public class CarInfoResp
{
    public bool Connected { get; set; }

    public string CarNo { get; set; }

    /// <summary>
    /// 度电数据
    /// </summary>
    /// <returns></returns>
    public ElecInfo? ElecMsg { get; set; }

    /// <summary>
    /// 车辆信息
    /// </summary>
    public CarInfo? CarInfo { get; set; }

    /// <summary>
    /// 车辆状态信息
    /// </summary>
    public CarStatus? CarStatus { get; set; }
}