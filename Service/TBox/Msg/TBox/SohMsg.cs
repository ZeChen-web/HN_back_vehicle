using HybirdFrameworkCore.Autofac.Attribute;

namespace Service.TBox.Msg.TBox;

public class SohMsg : BaseMsg
{
    [Property(80, 16)] public float Soh { get; set; }
}
