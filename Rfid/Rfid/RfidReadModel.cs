namespace Rfid;

public class RfidReadModel
{
    /// <summary>
    /// 1：成功 0:失败
    /// </summary>
    public int Result { get; set; }

    /// <summary>
    /// 车辆VIN码
    /// </summary>
    public string VelVin { get; set; }


    /// <summary>
    /// 车辆MAC地址
    /// </summary>
    public string? VelMac { set; get; }

    /// <summary>
    /// 车辆车牌号
    /// </summary>
    public string VelNo { set; get; }
}
