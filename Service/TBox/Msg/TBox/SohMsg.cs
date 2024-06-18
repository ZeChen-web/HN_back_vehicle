using HybirdFrameworkCore.Autofac.Attribute;

namespace Service.TBox.Msg.TBox;

public class SohMsg : BaseMsg
{
    [Property(32, 16)] public float Soh { get; set; }
}
