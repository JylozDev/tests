namespace Models.ClientNotification.ClientNotificationsSerializer;

public interface IClientNotificationSerializers
{

	public void Encode(IBinaryWriteStream stream, ClientNotification notification) { }

	public bool TryDecode(IBinaryReadStream stream, out ClientNotification notification) { }

}

