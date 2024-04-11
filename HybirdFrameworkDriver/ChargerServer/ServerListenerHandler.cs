using DotNetty.Transport.Channels;
using HybirdFrameworkCore.Autofac.Attribute;
using log4net;

namespace HybirdFrameworkDriver.ChargerServer

{
    [Scope("InstancePerDependency")]
    public class ServerListenerHandler : ChannelHandlerAdapter
    {
        private readonly ILog Log = LogManager.GetLogger(typeof(ServerListenerHandler));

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
            SessionMgr.RegisterSession(context.Channel.Id.ToString(), new IoSession(context.Channel));
            Log.Info("active " + context.Channel);
        }

        public override void ChannelInactive(IChannelHandlerContext context)
        {
            base.ChannelInactive(context);
            SessionMgr.UnregisterSession(context.Channel);
            Log.Info("inactive " + context.Channel);
        }

        public override void UserEventTriggered(IChannelHandlerContext context, object evt)
        {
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
}