using Catapult.Protocol;
using Catapult.Protocol.Headers;
using FallGuysServer.Catapult.Utils;
using Newtonsoft.Json;
using WebSocketSharp.Server;

namespace FallGuysServer.Catapult;

public abstract class BaseServerBehaviour : WebSocketBehavior
{
    protected void ReplyTo(Message replyingTo, Message result)
    {
        OperationHeader header = new() { RequestId = replyingTo.GetHeader<OperationHeader>()?.RequestId ?? throw new Exception("Tried to reply to message without OperationHeader."), Type = OperationType.Reply };
        result.AttachHeader(header);
        SendMessage(result);
        Console.WriteLine($"{GetType().Name} -> CLIENT | Type = {result.GetType()}");
    }

    protected void SendMessage(Message message) => Send(message.Serialize());
}
