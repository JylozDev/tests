namespace Models.ClientNotification.ClientNotificationSerializer;

public interface IClientNotificationDecoder
{

	public bool Decode(IBinaryReadStream stream, out T notification) { }

}

