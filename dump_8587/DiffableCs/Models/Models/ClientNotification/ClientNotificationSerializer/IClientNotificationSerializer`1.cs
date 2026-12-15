namespace Models.ClientNotification.ClientNotificationSerializer;

public interface IClientNotificationSerializer : IClientNotificationHeader, IClientNotificationEncoder<T>, IClientNotificationDecoder<T>
{

}

