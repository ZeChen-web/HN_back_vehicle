using HybirdFrameworkCore.Autofac.Attribute;

namespace Service.TBox.Msg.TBox;

public class TotalMileMsg : BaseMsg
{
    /// <summary>
    /// 车辆总里程	0~16777215
    /// </summary>
    [Property(32, 32)] public double TotalMile { get; set; }
}
