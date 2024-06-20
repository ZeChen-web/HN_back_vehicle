namespace Service.Api.Resp;

public class CarInfo
{
    public string? CarNo { get; set; }


    public string? CarVin { get; set; }


    /// <summary>
    /// 车型数据	"0:无效值1:牵引车 2:搅拌车 3:自卸车"
    /// </summary>
    public byte? CarType { get; set; }
    
    /// <summary>
    /// 电池数
    /// </summary>
    public int BatteryNum { get; set; }


    /// <summary>
    /// 车辆电池数据
    /// </summary>
    public List<BatteryInfo> BatteryInfos { get; set; }
}