using System.Reflection;
using Catapult.Network;
using Catapult.Protocol;
using FallGuysServer.GeneratedProtocol;
using ProtoBuf;
using ProtoBuf.Meta;

namespace FallGuysServer.Catapult.Utils;

public static class Serialization
{
    private static ProtobufMessageSerializer s_serializer = new(new ClientGeneratedProtoSerializer());
    private static MethodInfo s_deserializeMethod = typeof(ProtobufMessageSerializer).GetMethods().First(method => method.Name == nameof(ProtobufMessageSerializer.Deserialize) && method.IsGenericMethod) 
                                                    ?? throw new MissingMethodException("Couldn't find Deserialize method.");

    public static Message Deserialize(this byte[] data)
    {
        using MemoryStream ms = new(data);
        using ProtoReader state = ProtoReader.Create(ms, RuntimeTypeModel.Default);
        int messageId = state.ReadFieldHeader();
        return s_deserializeMethod.MakeGenericMethod(Headers.GetHeaderType(messageId)).Invoke(s_serializer, [data]) as Message ?? throw new Exception("Message was null after deserialization");
    }

    public static byte[] Serialize(this Message message) => s_serializer.Serialize(message);
}
