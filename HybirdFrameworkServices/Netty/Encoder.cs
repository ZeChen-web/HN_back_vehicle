using DotNetty.Buffers;
using DotNetty.Codecs;
using DotNetty.Transport.Channels;
using HybirdFrameworkCore.Autofac.Attribute;

namespace HybirdFrameworkServices.Netty;

[Scope("InstancePerDependency")]
public class Encoder : MessageToByteEncoder<byte[]>
{
    protected override void Encode(IChannelHandlerContext context, byte[] message, IByteBuffer output)
    {
        output.WriteBytes(message);
    }
}