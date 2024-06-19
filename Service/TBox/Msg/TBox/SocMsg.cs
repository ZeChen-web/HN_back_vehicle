using HybirdFrameworkCore.Autofac.Attribute;

namespace Service.TBox.Msg.TBox;

public class SocMsg : BaseMsg
{
    /// <summary>
    /// 电池包SOC	范围（0~102）%
    /// </summary>
    [Property(32, 8)] public ushort Soc { get; set; }
}
