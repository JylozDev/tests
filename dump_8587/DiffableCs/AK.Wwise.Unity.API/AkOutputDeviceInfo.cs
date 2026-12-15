//Type is in global namespace

public class AkOutputDeviceInfo : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public uint audioDeviceShareset
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public Ak3DAudioSinkCapabilities capabilities
	{
		 get { } //Length: 154
		 set { } //Length: 104
	}

	public AkChannelConfig channelConfig
	{
		 get { } //Length: 154
		 set { } //Length: 104
	}

	public IntPtr customData
	{
		 get { } //Length: 77
		 set { } //Length: 93
	}

	public uint idDevice
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public uint pluginID
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	internal AkOutputDeviceInfo(IntPtr cPtr, bool cMemoryOwn) { }

	public AkOutputDeviceInfo() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public uint get_audioDeviceShareset() { }

	public Ak3DAudioSinkCapabilities get_capabilities() { }

	public AkChannelConfig get_channelConfig() { }

	public IntPtr get_customData() { }

	public uint get_idDevice() { }

	public uint get_pluginID() { }

	internal static IntPtr getCPtr(AkOutputDeviceInfo obj) { }

	public void set_audioDeviceShareset(uint value) { }

	public void set_capabilities(Ak3DAudioSinkCapabilities value) { }

	public void set_channelConfig(AkChannelConfig value) { }

	public void set_customData(IntPtr value) { }

	public void set_idDevice(uint value) { }

	public void set_pluginID(uint value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

