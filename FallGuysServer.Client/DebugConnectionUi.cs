using System;
using System.Net;
using FG.Common.CatapultServices;
using UnityEngine;

namespace FallGuysServer.Client;

public class DebugConnectionUi : MonoBehaviour
{
    private bool _enabled;
    private readonly string[] _ipBuffer = new string[3];
    private readonly string[] _portBuffer = new string[3];

    private void Awake()
    {
        SetBuffer(0, Plugin.ServicesEnvironment.LoginServer);
        SetBuffer(1, Plugin.ServicesEnvironment.GatewayServer);
        SetBuffer(2, Plugin.ServicesEnvironment.AnalyticsServer);
    }

    private void SetBuffer(int index, ServicesEnvironment.Server server)
    {
        _ipBuffer[index] = server.Address;
        _portBuffer[index] = server.Port.ToString();
    }
    
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F6))
        {
            _enabled = !_enabled;
        }
    }
    
    private void OnGUI()
    {
        if (!_enabled)
        {
            return;
        }
        
        GUI.Box(new Rect(10, 10, 150, 90), "Server Config");
        DrawBox(0, "Login", Plugin.ServicesEnvironment.LoginServer);
        DrawBox(1, "Gateway", Plugin.ServicesEnvironment.GatewayServer);
        DrawBox(2, "Analytics", Plugin.ServicesEnvironment.AnalyticsServer);
    }

    private void DrawBox(int index, string title, ServicesEnvironment.Server server)
    {
        GUIStyle errorBox = new();
        errorBox.font.material = new(errorBox.font.material)
        {
            color = Color.red 
        };

        GUIStyle ipStyle = new();
        if (IPAddress.TryParse(_ipBuffer[index], out _))
        {
            server.Address = _ipBuffer[index];
        }
        else
        {
            ipStyle = errorBox;
        }
        
        GUIStyle portStyle = new();
        if (int.TryParse(_ipBuffer[index], out int port))
        {
            server.Port = port;
        }
        else
        {
            portStyle = errorBox;
        }
        
        int height = 20 + (index * 10);
        GUI.Label(new Rect(10, height, 20, 10), title);
        _ipBuffer[index] = GUI.TextField(new Rect(30, height, 60, 10), _ipBuffer[index], ipStyle);
        GUI.Label(new Rect(90, height, 10, 10), ":");
        _portBuffer[index] = GUI.TextField(new Rect(100, height, 40, 10), _portBuffer[index], portStyle);
    }
}
