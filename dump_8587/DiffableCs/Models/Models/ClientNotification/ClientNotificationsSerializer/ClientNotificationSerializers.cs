namespace Models.ClientNotification.ClientNotificationsSerializer;

public abstract class ClientNotificationSerializers : IClientNotificationSerializers
{
	private readonly List<IClientNotificationHeader> _headers; //Field offset: 0x10

	protected byte Index
	{
		 get { } //Length: 61
	}

	protected ClientNotificationSerializers() { }

	protected T AddHeader(T header) { }

	public abstract void Encode(IBinaryWriteStream stream, ClientNotification notification) { }

	protected void Encode(IBinaryWriteStream stream, TSerializer serializer, TData data) { }

	protected byte get_Index() { }

	public override bool TryDecode(IBinaryReadStream stream, out ClientNotification notification) { }

	protected abstract bool TryDecode(IBinaryReadStream stream, IClientNotificationHeader header, out ClientNotification data) { }

	protected bool TryDecode(IBinaryReadStream stream, IClientNotificationSerializer<T> serializer, out ClientNotification data) { }

}

