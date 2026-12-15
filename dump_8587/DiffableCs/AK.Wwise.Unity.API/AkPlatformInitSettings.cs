//Type is in global namespace

public class AkPlatformInitSettings : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public bool bEnableAvxSupport
	{
		 get { } //Length: 178
		 set { } //Length: 187
	}

	public AkThreadProperties threadBankManager
	{
		 get { } //Length: 249
		 set { } //Length: 199
	}

	public AkThreadProperties threadLEngine
	{
		 get { } //Length: 249
		 set { } //Length: 199
	}

	public AkThreadProperties threadMonitor
	{
		 get { } //Length: 249
		 set { } //Length: 199
	}

	public AkThreadProperties threadOutputMgr
	{
		 get { } //Length: 249
		 set { } //Length: 199
	}

	public uint uMaxSystemAudioObjects
	{
		 get { } //Length: 173
		 set { } //Length: 186
	}

	public ushort uNumRefillsInVoice
	{
		 get { } //Length: 173
		 set { } //Length: 188
	}

	public uint uSampleRate
	{
		 get { } //Length: 173
		 set { } //Length: 186
	}

	internal AkPlatformInitSettings(IntPtr cPtr, bool cMemoryOwn) { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public bool get_bEnableAvxSupport() { }

	public AkThreadProperties get_threadBankManager() { }

	public AkThreadProperties get_threadLEngine() { }

	public AkThreadProperties get_threadMonitor() { }

	public AkThreadProperties get_threadOutputMgr() { }

	public uint get_uMaxSystemAudioObjects() { }

	public ushort get_uNumRefillsInVoice() { }

	public uint get_uSampleRate() { }

	internal static IntPtr getCPtr(AkPlatformInitSettings obj) { }

	public void set_bEnableAvxSupport(bool value) { }

	public void set_threadBankManager(AkThreadProperties value) { }

	public void set_threadLEngine(AkThreadProperties value) { }

	public void set_threadMonitor(AkThreadProperties value) { }

	public void set_threadOutputMgr(AkThreadProperties value) { }

	public void set_uMaxSystemAudioObjects(uint value) { }

	public void set_uNumRefillsInVoice(ushort value) { }

	public void set_uSampleRate(uint value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

