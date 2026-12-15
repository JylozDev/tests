namespace Network.Connection;

public class RoomConnections : IRoomConnections, IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public static Func<IBufferWriter`1<Byte>, IStream> <>9__9_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(1)]
		internal IStream <.ctor>b__9_0(IBufferWriter<Byte> buffer) { }

	}

	[CompilerGenerated]
	private readonly IRoomConnection <User>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IRoomConnection <RegionUser>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IRoomConnection <Battle>k__BackingField; //Field offset: 0x20

	public override IRoomConnection Battle
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IRoomConnection RegionUser
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IRoomConnection User
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RoomConnections(IHost userHost, IHost regionHost, IHost battleHost, INow now, NetworkConfig config, ConnectionState connectionState) { }

	private INetworkPeer BuildPeer(IHost host, INetworkProtocol networkProtocol, IFormat format, INow now, TimeSpan timeout) { }

	[CompilerGenerated]
	public override IRoomConnection get_Battle() { }

	[CompilerGenerated]
	public override IRoomConnection get_RegionUser() { }

	[CompilerGenerated]
	public override IRoomConnection get_User() { }

	public override void Update() { }

}

