using HybirdFrameworkCore.Autofac.Attribute;

namespace Service.TBox.Msg.TBox;

public class SubMileMsg : BaseMsg
{
    /// <summary>
    /// 小计里程	0~16777215
    /// </summary>
    [Property(32, 32)] public double SubMile { get; set; }
}
