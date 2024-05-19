using HybirdFrameworkDriver.TcpServer;
using Service.Car.Codec;
using Service.Car.Handler;

namespace Service.Car.Server;

public class CarServer : TcpServer<IBaseHandler, Decoder, Encoder>
{
    
}