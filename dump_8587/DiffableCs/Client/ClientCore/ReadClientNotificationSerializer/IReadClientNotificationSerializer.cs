namespace ClientCore.ReadClientNotificationSerializer;

public interface IReadClientNotificationSerializer
{

	public bool TryRead(IBinaryReadStream stream, ICollection<ClientNotification> notifications) { }

}

