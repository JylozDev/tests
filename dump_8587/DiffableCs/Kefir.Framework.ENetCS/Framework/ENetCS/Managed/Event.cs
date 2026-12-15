namespace Framework.ENetCS.Managed;

[IsReadOnly]
public struct Event
{
	private readonly ENetEvent _event; //Field offset: 0x0

	public byte ChannelId
	{
		 get { } //Length: 5
	}

	public uint Data
	{
		 get { } //Length: 4
	}

	public Packet Packet
	{
		 get { } //Length: 5
	}

	public Peer Peer
	{
		 get { } //Length: 5
	}

	public EventType Type
	{
		 get { } //Length: 3
	}

	public Event(ENetEvent event) { }

	public byte get_ChannelId() { }

	public uint get_Data() { }

	public Packet get_Packet() { }

	public Peer get_Peer() { }

	public EventType get_Type() { }

}

