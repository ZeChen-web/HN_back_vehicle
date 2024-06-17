using DotNetty.Transport.Channels;
using HybirdFrameworkCore.Autofac.Attribute;
using log4net;
using Service.TBox.Msg.TBox;

namespace Service.TBox.Handler;

[Order(8)]
[Scope("InstancePerDependency")]
public class SohMsgHandler : SimpleChannelInboundHandler<OtherMsg>, IBaseHandler
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(SohMsgHandler));

    protected override void ChannelRead0(IChannelHandlerContext ctx, OtherMsg msg)
    {
        Log.Info($"receive OtherMsg={msg}");
    }
}