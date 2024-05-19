using DotNetty.Codecs;
using DotNetty.Handlers.Timeout;
using DotNetty.Transport.Channels;
using HybirdFrameworkDriver.Session;
using log4net;

namespace HybirdFrameworkDriver.TcpClient;

public class ClientListenerHandler<TH, TD, TE> : ChannelHandlerAdapter where TH : IChannelHandler
    where TD : ByteToMessageDecoder, new()
    where TE : ChannelHandlerAdapter, new()
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(ClientListenerHandler<TH, TD, TE>));
    
    private bool AutoReconnect { get; set; }

    public ClientListenerHandler(TcpClient<TH, TD, TE> client, bool autoReconnect)
    {
        Client = client;
        AutoReconnect = autoReconnect;
    }

    public TcpClient<TH, TD, TE> Client { get; set; }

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
        SessionMgr.UnregisterSession(context.Channel);
        Log.Info("inactive " + context.Channel);

        context.Channel.CloseAsync().Wait();
        context.Channel.CloseCompletion.Wait();

        if (AutoReconnect)
        {
            new Thread(Client.BaseConnect).Start();
        }
    }

    public override void UserEventTriggered(IChannelHandlerContext context, object evt)
    {
        if (evt is IdleStateEvent)
            if (context.Channel.Open)
            {
                context.Channel.CloseAsync();
                context.Channel.CloseCompletion.Wait();
                Log.Info($"channel {context.Channel.Id} timeout close");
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