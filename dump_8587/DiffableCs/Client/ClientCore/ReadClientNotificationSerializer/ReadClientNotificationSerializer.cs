namespace ClientCore.ReadClientNotificationSerializer;

public class ReadClientNotificationSerializer : IReadClientNotificationSerializer
{
	private readonly IClientNotificationSerializers _clientNotificationSerializers; //Field offset: 0x10

	public ReadClientNotificationSerializer(IClientNotificationSerializers clientNotificationSerializers) { }

	public override bool TryRead(IBinaryReadStream stream, ICollection<ClientNotification> notifications) { }

}

