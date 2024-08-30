using System.Net;
using System.Reflection;
using FallGuysServer.Catapult.Analytics;
using FallGuysServer.Catapult.Gateway;
using FallGuysServer.Catapult.Login;
using FallGuysServer.ServerCms;
using UnityEngine;
using WebSocketSharp.Server;

namespace FallGuysServer.Catapult;

public static class Program
{
    public static readonly HttpClient Client = new();
    
    private static void Main(string[] args)
    {
        FieldInfo fieldInfo = typeof(Debug).GetField("s_Logger", BindingFlags.GetField | BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Static) ?? throw new Exception("Couldn't find unity logger");
        fieldInfo.SetValue(null, new Logger(new ServerLogHandler())); //default unity logger makes debug.log calls error ... insane hack so we can use unity dlls inside this
        
        WebSocketServer loginServer = new(IPAddress.Parse("0.0.0.0"), 443, false);
        loginServer.AddWebSocketService<LoginServerBehaviour>("/ws");
        loginServer.Start();
        
        WebSocketServer gatewayServer = new(IPAddress.Parse("0.0.0.0"), 80, false);
        gatewayServer.AddWebSocketService<GatewayServerBehaviour>("/ws");
        gatewayServer.Start();
        
        WebSocketServer analyticsServer = new(IPAddress.Parse("0.0.0.0"), 160, false);
        analyticsServer.AddWebSocketService<AnalyticsServerBehaviour>("/ws");
        analyticsServer.Start();

        Console.WriteLine("Running...");
        Console.ReadKey();
    }
}
