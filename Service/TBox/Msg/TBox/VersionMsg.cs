using HybirdFrameworkCore.Autofac.Attribute;

namespace Service.TBox.Msg.TBox;

public class VersionMsg : BaseMsg
{
    /// <summary>
    /// 换电控制器软硬件版本号
    /// </summary>
    [Property(32, 8)] public byte SoftR { get; set; }
    /// <summary>
    /// 换电控制器软硬件版本号
    /// </summary>
    [Property(40, 8)] public byte SoftB { get; set; }
    /// <summary>
    /// 换电控制器软硬件版本号
    /// </summary>
    [Property(48, 8)] public byte HardV { get; set; }
    /// <summary>
    /// 换电控制器软硬件版本号
    /// </summary>
    [Property(56, 8)] public byte HardB { get; set; }
}
