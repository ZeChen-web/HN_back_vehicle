using HybirdFrameworkCore.Autofac.Attribute;

namespace Service.TBox.Msg.TBox;

public class SohMsg : BaseMsg
{
    /// <summary>
    /// 电池SOH	范围（0~100）%
    /// </summary>
    [Property(32, 16)] public float Soh { get; set; }
}
