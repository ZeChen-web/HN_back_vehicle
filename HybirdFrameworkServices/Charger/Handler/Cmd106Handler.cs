using DotNetty.Transport.Channels;
using HybirdFrameworkCore.Autofac.Attribute;
using HybirdFrameworkDriver.ChargerServer;
using HybirdFrameworkServices.Charger.Msg;

namespace HybirdFrameworkServices.Charger.Handler;

[Order(9)]
[Scope("InstancePerDependency")]
public class Cmd106Handler : SimpleChannelInboundHandler<Cmd106>, IMsgHandler
{
    protected override void ChannelRead0(IChannelHandlerContext ctx, Cmd106 msg)
    {
    }
}