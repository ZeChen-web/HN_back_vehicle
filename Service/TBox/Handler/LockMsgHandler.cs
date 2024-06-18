using DotNetty.Transport.Channels;
using HybirdFrameworkCore.Autofac.Attribute;
using log4net;
using Service.TBox.Msg.Host;
using Service.TBox.Msg.TBox;
using Service.TBox.Server;

namespace Service.TBox.Handler;

[Order(8)]
[Scope("InstancePerDependency")]
public class LockMsgHandler : SimpleChannelInboundHandler<LockMsg>, IBaseHandler
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(LockMsgHandler));

    protected override void ChannelRead0(IChannelHandlerContext ctx, LockMsg msg)
    {
        Log.Info($"receive OtherMsg={msg}");
        var server = TBoxServerMgr.Server;
        if (server != null) server.LockMsg = msg;
    }
}