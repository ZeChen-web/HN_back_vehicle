using HybirdFrameworkCore.Autofac.Attribute;

namespace Service.TBox.Msg.TBox;

public class LockStatusMsg : BaseMsg
{
    [Property(80, 2)] public byte LockStatus { get; set; }
}
