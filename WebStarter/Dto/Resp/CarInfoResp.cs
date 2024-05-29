using Service.Car.Msg.Car.Req;

namespace WebStarter.Dto.Resp;

/// <summary>
/// 车辆数据
/// </summary>
public class CarInfoResp
{
    /// <summary>
    /// 连接状态
    /// </summary>
    public bool Connected { get; set; }

    /// <summary>
    /// vin码
    /// </summary>
    public string? CarNo { get; set; }

    /// <summary>
    /// 度电数据
    /// </summary>
    public ElecMsg? ElecMsg { get; set; }

    /// <summary>
    /// 状态数据
    /// </summary>
    public HeartBeatMsg? HeartBeatMsg { get; set; }
}