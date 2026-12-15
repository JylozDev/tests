//Type is in global namespace

public class AkOutputSettings : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public uint audioDeviceShareset
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public AkChannelConfig channelConfig
	{
		 get { } //Length: 154
		 set { } //Length: 104
	}

	public AkPanningRule ePanningRule
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public uint idDevice
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	internal AkOutputSettings(IntPtr cPtr, bool cMemoryOwn) { }

	public AkOutputSettings(string in_szDeviceShareSet) { }

	public AkOutputSettings(string in_szDeviceShareSet, uint in_idDevice, AkChannelConfig in_channelConfig) { }

	public AkOutputSettings(string in_szDeviceShareSet, uint in_idDevice, AkChannelConfig in_channelConfig, AkPanningRule in_ePanning) { }

	public AkOutputSettings() { }

	public AkOutputSettings(string in_szDeviceShareSet, uint in_idDevice) { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public uint get_audioDeviceShareset() { }

	public AkChannelConfig get_channelConfig() { }

	public AkPanningRule get_ePanningRule() { }

	public uint get_idDevice() { }

	internal static IntPtr getCPtr(AkOutputSettings obj) { }

	public void set_audioDeviceShareset(uint value) { }

	public void set_channelConfig(AkChannelConfig value) { }

	public void set_ePanningRule(AkPanningRule value) { }

	public void set_idDevice(uint value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

