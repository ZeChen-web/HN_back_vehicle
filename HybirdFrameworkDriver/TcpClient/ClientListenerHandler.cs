using System.Net;
using Autofac;
using DotNetty.Codecs;
using DotNetty.Handlers.Timeout;
using DotNetty.Transport.Channels;
using HybirdFrameworkCore.Autofac;
using HybirdFrameworkDriver.Session;
using log4net;

namespace HybirdFrameworkDriver.TcpClient;

public class ClientListenerHandler<TH, TD, TE> : ChannelHandlerAdapter where TH : IChannelHandler
    where TD : ByteToMessageDecoder, new()
    where TE : ChannelHandlerAdapter, new()
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(ClientListenerHandler<TH, TD, TE>));

    public override void ChannelRegistered(IChannelHandlerContext context)
    {
        base.ChannelRegistered(context);
        Log.Info("register " + context.Channel);
    }

    public override void ChannelUnregistered(IChannelHandlerContext context)
    {
        base.ChannelUnregistered(context);
        Log.Info("unregister " + context.Channel);
    }

    public override void ChannelActive(IChannelHandlerContext context)
    {
        base.ChannelActive(context);
        SessionMgr.RegisterSession(context.Channel, new IoSession(context.Channel));
        Log.Info("active " + context.Channel);
    }

    public override void ChannelInactive(IChannelHandlerContext context)
    {
        base.ChannelInactive(context);
        var ioSession = SessionMgr.GetSession(context.Channel.Id.ToString());
        SessionMgr.UnregisterSession(context.Channel);
        Log.Info("inactive " + context.Channel);
        //处理重连

        TcpClient<TH, TD, TE> tcpClient = AppInfo.Container.Resolve<TcpClient<TH, TD, TE>>();
        IPEndPoint channelRemoteAddress = (IPEndPoint)ioSession.Channel.RemoteAddress;
        tcpClient.InitBootstrap(channelRemoteAddress.Address.ToString(), channelRemoteAddress.Port);
        tcpClient.Connect();
    }

    public override void UserEventTriggered(IChannelHandlerContext context, object evt)
    {
        if (evt is IdleStateEvent)
        {
            if (context.Channel.Open)
            {
                context.Channel.CloseAsync();
                context.Channel.CloseCompletion.Wait();
                Log.Info($"channel {context.Channel.Id} timeout close");
            }
        }

        base.UserEventTriggered(context, evt);
        Log.Info("UserEventTriggered " + context.Channel);
    }

    public override void ExceptionCaught(IChannelHandlerContext context, Exception exception)
    {
        base.ExceptionCaught(context, exception);
        context.Channel.CloseAsync();
        Log.Info("exception " + context.Channel);
    }
}