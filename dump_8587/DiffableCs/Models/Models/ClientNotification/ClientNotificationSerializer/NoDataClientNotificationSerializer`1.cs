namespace Models.ClientNotification.ClientNotificationSerializer;

public class NoDataClientNotificationSerializer : ClientNotificationSerializer<T>
{
	private readonly T _notification; //Field offset: 0x0

	public NoDataClientNotificationSerializer`1(byte index) { }

	public virtual bool Decode(IBinaryReadStream stream, out T notification) { }

	public virtual void Encode(IBinaryWriteStream stream, T notification) { }

}

