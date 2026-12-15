//Type is in global namespace

public class AkCommunicationSettings : IDisposable
{
	internal enum AkCommSystem : int
	{
		AkCommSystem_Socket = 0,
		AkCommSystem_HTCS = 1,
	}

	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public bool bInitSystemLib
	{
		 get { } //Length: 178
		 set { } //Length: 187
	}

	public AkCommSystem commSystem
	{
		 get { } //Length: 173
		 set { } //Length: 186
	}

	public string szAppNetworkName
	{
		 get { } //Length: 218
		 set { } //Length: 218
	}

	public ushort uCommandPort
	{
		 get { } //Length: 173
		 set { } //Length: 188
	}

	public ushort uDiscoveryBroadcastPort
	{
		 get { } //Length: 173
		 set { } //Length: 188
	}

	public uint uPoolSize
	{
		 get { } //Length: 173
		 set { } //Length: 186
	}

	internal AkCommunicationSettings(IntPtr cPtr, bool cMemoryOwn) { }

	public AkCommunicationSettings() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public bool get_bInitSystemLib() { }

	public AkCommSystem get_commSystem() { }

	public string get_szAppNetworkName() { }

	public ushort get_uCommandPort() { }

	public ushort get_uDiscoveryBroadcastPort() { }

	public uint get_uPoolSize() { }

	internal static IntPtr getCPtr(AkCommunicationSettings obj) { }

	public void set_bInitSystemLib(bool value) { }

	public void set_commSystem(AkCommSystem value) { }

	public void set_szAppNetworkName(string value) { }

	public void set_uCommandPort(ushort value) { }

	public void set_uDiscoveryBroadcastPort(ushort value) { }

	public void set_uPoolSize(uint value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

