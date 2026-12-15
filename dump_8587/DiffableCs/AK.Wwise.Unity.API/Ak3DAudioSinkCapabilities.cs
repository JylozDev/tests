//Type is in global namespace

public class Ak3DAudioSinkCapabilities : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public bool bMultiChannelObjects
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public bool bPassthrough
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public AkChannelConfig channelConfig
	{
		 get { } //Length: 154
		 set { } //Length: 104
	}

	public uint uAvailableSystemAudioObjects
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public uint uMaxSystemAudioObjects
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	internal Ak3DAudioSinkCapabilities(IntPtr cPtr, bool cMemoryOwn) { }

	public Ak3DAudioSinkCapabilities() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public bool get_bMultiChannelObjects() { }

	public bool get_bPassthrough() { }

	public AkChannelConfig get_channelConfig() { }

	public uint get_uAvailableSystemAudioObjects() { }

	public uint get_uMaxSystemAudioObjects() { }

	internal static IntPtr getCPtr(Ak3DAudioSinkCapabilities obj) { }

	public void set_bMultiChannelObjects(bool value) { }

	public void set_bPassthrough(bool value) { }

	public void set_channelConfig(AkChannelConfig value) { }

	public void set_uAvailableSystemAudioObjects(uint value) { }

	public void set_uMaxSystemAudioObjects(uint value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

