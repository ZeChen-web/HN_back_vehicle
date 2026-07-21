using Autofac;
using HybirdFrameworkCore.Autofac;

namespace Service.Car.Server;

public class CarServerMgr
{
    public static CarServer? CarServer { get; set; }

    public static void InitServer(int port)
    {
        CarServer = AppInfo.Container.Resolve<CarServer>();
        CarServer.Start(port,3,3,3);
    }
}