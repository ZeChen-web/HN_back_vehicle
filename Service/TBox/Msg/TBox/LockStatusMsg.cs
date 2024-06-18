using HybirdFrameworkCore.Autofac.Attribute;

namespace Service.TBox.Msg.TBox;

public class LockStatusMsg : BaseMsg
{
    [Property(32, 2)] public byte LockStatus { get; set; }
}
