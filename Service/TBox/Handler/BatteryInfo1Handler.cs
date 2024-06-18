using DotNetty.Transport.Channels;
using HybirdFrameworkCore.Autofac.Attribute;
using log4net;
using Service.TBox.Msg.TBox;
using Service.TBox.Server;

namespace Service.TBox.Handler;

[Order(8)]
[Scope("InstancePerDependency")]
public class BatteryInfo1Handler : SimpleChannelInboundHandler< BatteryInfo1>, IBaseHandler
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(BatteryInfo1Handler));

    protected override void ChannelRead0(IChannelHandlerContext ctx,  BatteryInfo1 msg)
    {
        Log.Info($"receive OtherMsg={msg}");
        var server = TBoxServerMgr.Server;
        if (server != null) server.BatteryInfo1 = msg;
    }
}