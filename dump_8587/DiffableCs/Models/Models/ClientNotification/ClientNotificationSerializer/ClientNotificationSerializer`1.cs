namespace Models.ClientNotification.ClientNotificationSerializer;

public abstract class ClientNotificationSerializer : IClientNotificationSerializer<T>, IClientNotificationHeader, IClientNotificationEncoder<T>, IClientNotificationDecoder<T>
{
	[CompilerGenerated]
	private readonly byte <Index>k__BackingField; //Field offset: 0x0

	public override byte Index
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	protected ClientNotificationSerializer`1(byte index) { }

	public abstract bool Decode(IBinaryReadStream stream, out T notification) { }

	public abstract void Encode(IBinaryWriteStream stream, T notification) { }

	[CompilerGenerated]
	public override byte get_Index() { }

}

