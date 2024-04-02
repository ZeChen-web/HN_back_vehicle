using System.Collections.Concurrent;
using DotNetty.Transport.Channels;
using HybirdFrameworkCore.Autofac.Attribute;
using log4net;

namespace HybirdFrameworkServices.Netty
{
    [Scope("InstancePerDependency")]
    public class ServerListenerHandler : ChannelHandlerAdapter
    {
        private readonly ILog Log = LogManager.GetLogger(typeof(ServerListenerHandler));

        public static readonly ConcurrentDictionary<IChannelId, IChannel> Container =
            new ConcurrentDictionary<IChannelId, IChannel>();

        public event EventHandler? ClientUpdated;

        private void SendClientIp()
        {
            string ip = "";
            foreach (IChannel channel in Container.Values)
            {
                ip += channel.RemoteAddress;
            }
        }

        public override void ChannelRegistered(IChannelHandlerContext context)
        {
            base.ChannelRegistered(context);
            SendClientIp();
            Log.Info("register " + context.Channel);
        }

        public override void ChannelUnregistered(IChannelHandlerContext context)
        {
            base.ChannelUnregistered(context);
            SendClientIp();
            Log.Info("unregister " + context.Channel);
        }

        public override void ChannelActive(IChannelHandlerContext context)
        {
            base.ChannelActive(context);
            Container[context.Channel.Id] = context.Channel;
            Log.Info("active " + context.Channel);
        }

        public override void ChannelInactive(IChannelHandlerContext context)
        {
            base.ChannelInactive(context);
            IChannel? o;
            Container.Remove(context.Channel.Id, out o);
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
            IChannel? o;
            Container.Remove(context.Channel.Id, out o);
            SendClientIp();
            Log.Info("exception " + context.Channel);
        }
    }
}