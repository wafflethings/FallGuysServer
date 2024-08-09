using System;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using Catapult.Protocol;
using ProtoBuf;
using WebSocketSharp.Server;

namespace CatapultServer.Proxy
{
    class Program
    {
        static void Main(string[] args)
        {

            // Build serializer and check for errors
            Serializer.PrepareSerializer<Message>();
            Console.WriteLine("Certificate path: ");
            var path = Console.ReadLine();
            Console.WriteLine("Certificate password: ");
            var password = Console.ReadLine();

            // Start login and gateway servers
            var loginServer = new WebSocketServer(IPAddress.Parse("0.0.0.0"), 443, true) // Bind login server to 127.0.0.1
            {
                SslConfiguration = { ServerCertificate = new X509Certificate2(path, password) }, // TODO: Assign custom trusted certificate here
		EnabledSslProtocols = System.Security.Authentication.SslProtocols.Tls12 | System.Security.Authentication.SslProtocols.Tls11 | System.Security.Authentication.SslProtocols.Tls
            };
            loginServer.AddWebSocketService<FGLoginServerProxy>("/ws");
            loginServer.Start();

            var gatewayServer = new WebSocketServer(IPAddress.Parse("192.168.1.101"), 440, true) // TODO: Assign localhost IP which is different from 127.0.0.1
            {
                SslConfiguration = { ServerCertificate = new X509Certificate2(path, password) }, // TODO: Assign custom trusted certificate here
		EnabledSslProtocols = System.Security.Authentication.SslProtocols.Tls12 | System.Security.Authentication.SslProtocols.Tls11 | System.Security.Authentication.SslProtocols.Tls
            };
            gatewayServer.AddWebSocketService<FGGatewayServerProxy>("/ws");
            gatewayServer.Start();

            Console.WriteLine("SSL authentication accepted!\n");
            Console.WriteLine("███████████████████    ████████████████    ██████████████      ████████████████");
            Console.WriteLine("██                   ██                  ██              ██  ██");
            Console.WriteLine("██                   ██                  ██   ██    ██   ██  ██");
            Console.WriteLine("██                   ██                  ██   ██    ██   ██  ██");
            Console.WriteLine("██                   ██                  ██   ██    ██   ██  ██");
            Console.WriteLine("██                   ██                  ██   ██    ██   ██  ██");
            Console.WriteLine("██                   ██                  ██              ██  ██");
            Console.WriteLine("████████████         ██   █████████████  ████████████████      ████████████████");
            Console.WriteLine("██                   ██              ██  ██                                  ██");
            Console.WriteLine("██                   ██              ██  ██                                ██");
            Console.WriteLine("██                   ██              ██  ██                              ██");
            Console.WriteLine("██                   ██              ██  ██                            ██");
            Console.WriteLine("██                   ██              ██  ██                          ██");
            Console.WriteLine("██                   ██              ██  ██                        ██");
            Console.WriteLine("██                   ██              ██  ██                      ██");
            Console.WriteLine("██                     ██████████████    ██                    ██");
            Console.WriteLine("FALL GUYS PRIVATE SERVER (FGPS) for Fall Guys version 4.5 and under. Developed by Popular Toppling Jelly and co. Based off of CatapultServer.Proxy.");
            Console.WriteLine("Both servers Running. Press any key to stop");

            Console.ReadKey(true);

            loginServer.Stop();
            gatewayServer.Stop();
        }
    }
}
