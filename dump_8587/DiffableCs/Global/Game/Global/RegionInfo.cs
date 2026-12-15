namespace Game.Global;

public class RegionInfo
{
	public RegionClusterDescription Region; //Field offset: 0x10
	public int PingAddressIndex; //Field offset: 0x18
	public long LastPingTs; //Field offset: 0x20
	public bool WasPingAttempted; //Field offset: 0x28
	public int Ping; //Field offset: 0x2C
	public bool IsRequesting; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IReadOnlyList<String> <Addresses>k__BackingField; //Field offset: 0x38

	public IReadOnlyList<String> Addresses
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool WasPinged
	{
		 get { } //Length: 9
	}

	public RegionInfo() { }

	[CompilerGenerated]
	public IReadOnlyList<String> get_Addresses() { }

	public bool get_WasPinged() { }

	public void IncIndex() { }

	[CompilerGenerated]
	public void set_Addresses(IReadOnlyList<String> value) { }

}

