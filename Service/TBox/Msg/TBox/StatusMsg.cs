using HybirdFrameworkCore.Autofac.Attribute;

namespace Service.TBox.Msg.TBox;

public class StatusMsg : BaseMsg
{
    /// <summary>
    /// 车辆档位	最小值：-1，最大值 14 ，0x0F表示无效，-1 代表倒档 R；0 代表空挡 N；大于 0 代表前进档 D；
    /// </summary>
    [Property(32, 4, offset: 1)]
    public short Gear { get; set; }

    /// <summary>
    /// 刹车状态	"0:未拉手刹1：已拉手刹 其它值无效"
    /// </summary>
    [Property(36, 2)]
    public byte Break { get; set; }

    /// <summary>
    /// 钥匙状态	"0:OFF1:ACC ON 2:IG ON 其它值无效"
    /// </summary>
    [Property(38, 2)]
    public byte Keys { get; set; }

    /// <summary>
    /// 主继电器状态	"0:无效值1:开启 2:闭合" 1开启是下高压
    /// </summary>
    [Property(40, 2)]
    public byte MainRelay { get; set; }

    /// <summary>
    /// 车型数据	"0:无效值1:牵引车 2:搅拌车 3:自卸车"
    /// </summary>
    [Property(42, 2)]
    public byte CarType { get; set; }

    /// <summary>
    /// 电磁阀驱动状态（预留，默认无效发0）	"0:无效值1:开启 2:闭合"
    /// </summary>
    [Property(44, 2)]
    public byte Solenoid { get; set; }

    /// <summary>
    /// 换电车辆不在线标志位	"0：不在线1：在线"
    /// </summary>
    [Property(46, 2)]
    public byte Online { get; set; }

    /// <summary>
    /// Wifi数据转换控制器电源电压故障标志位	"0：无故障1：电压过低 2：电压过高"
    /// </summary>
    [Property(48, 2)]
    public byte WifiError { get; set; }
}