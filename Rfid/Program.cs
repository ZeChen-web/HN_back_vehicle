using System;
using System.IO;
using DotNetty.Handlers.Logging;
using log4net.Config;

namespace Rfid
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            XmlConfigurator.ConfigureAndWatch(new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"\log4net.xml"));

            RfidServer rfidServer = new RfidServer()
            {
                LogLevel = LogLevel.TRACE
            };
            rfidServer.Start(5037);
            string? readLine = Console.In.ReadLine();
            while (true)
            {
                 readLine= Console.In.ReadLine();
            }

        }
    }
}
