using HybirdFrameworkCore.Autofac.Attribute;

namespace Service.TBox.Msg.TBox;

public class SocMsg : BaseMsg
{
    [Property(80, 8)] public ushort Soc { get; set; }
}
