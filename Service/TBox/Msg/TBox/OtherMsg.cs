using HybirdFrameworkCore.Autofac.Attribute;

namespace Service.TBox.Msg.TBox;

public class OtherMsg : BaseMsg
{
    [Property(32, 64)]
    public byte[] Data { get; set; }
}
