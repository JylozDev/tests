namespace Models.ClientNotification.ClientNotificationSerializer;

public interface IClientNotificationEncoder
{

	public void Encode(IBinaryWriteStream stream, T notification) { }

}

