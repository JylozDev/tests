namespace Models.ClientNotification.ClientNotificationSerializer;

public class DataClientNotificationSerializer : ClientNotificationSerializer<T>
{
	private readonly IPrimitiveData<T> _data; //Field offset: 0x0
	private readonly IWriteBinarySerializer _writeBinarySerializer; //Field offset: 0x0
	private readonly IReadBinarySerializer _readBinarySerializer; //Field offset: 0x0

	public DataClientNotificationSerializer`1(byte index, IPrimitiveData<T> data) { }

	public virtual bool Decode(IBinaryReadStream stream, out T notification) { }

	public virtual void Encode(IBinaryWriteStream stream, T notification) { }

}

