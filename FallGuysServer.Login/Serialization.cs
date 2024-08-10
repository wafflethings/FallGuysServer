using System.Reflection;
using Catapult.Network;
using Catapult.Protocol;
using Catapult.Services.Login.Protocol.Client.Requests;
using FallGuysServer.GeneratedProtocol;
using ProtoBuf;
using ProtoBuf.Meta;

namespace FallGuysServer.Login;

public static class Serialization
{
    private static ProtobufMessageSerializer s_serializer = new(new ClientGeneratedProtoSerializer());
    private static MethodInfo s_deserializeMethod = typeof(ProtobufMessageSerializer).GetMethods().First(method => method.Name == nameof(ProtobufMessageSerializer.Deserialize) && method.IsGenericMethod) 
                                                    ?? throw new MissingMethodException("Couldn't find Deserialize method.");

    public static Message Deserialize(byte[] data)
    {
        using MemoryStream ms = new(data);
        using ProtoReader state = ProtoReader.Create(ms, RuntimeTypeModel.Default);
        int messageId = state.ReadFieldHeader();
        return s_deserializeMethod.MakeGenericMethod(Headers.GetHeaderType(messageId)).Invoke(s_serializer, [data]) as Message;
    }

    public static byte[] Serialize(Message message) => s_serializer.Serialize(message);
}
