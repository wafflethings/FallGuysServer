using System.Net;
using System.Security.Cryptography.X509Certificates;
using WebSocketSharp.Server;

namespace FallGuysServer.Login;

public static class Program
{
    private static void Main(string[] args)
    {
        WebSocketServer loginServer = new(IPAddress.Parse("127.0.0.1"), 443, false) 
        {
            // SslConfiguration = { ServerCertificate = new X509Certificate2("A:\\CertGen\\certificate.pfx", "falling123") }
        };
        loginServer.AddWebSocketService<LoginServerBehaviour>("/ws");
        loginServer.Start();

        Console.WriteLine("Running...");
        Console.ReadKey();
    }
}