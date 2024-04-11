using DotNetty.Transport.Channels;
using HybirdFrameworkCore.Autofac.Attribute;
using HybirdFrameworkDriver.ChargerServer;

namespace HybirdFrameworkServices.Charger.Handler;

[Order(8)]
[Scope("InstancePerDependency")]
public class IoSessionHandler : SimpleChannelInboundHandler<IoSession>, IMsgHandler
{
    protected override void ChannelRead0(IChannelHandlerContext ctx, IoSession msg)
    {
    }
}