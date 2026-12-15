//Type is in global namespace

public class AkDynamicSequenceSelectCallbackInfo : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public IntPtr arExternalSources
	{
		 get { } //Length: 77
		 set { } //Length: 93
	}

	public uint audioNodeID
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public int msDelay
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public IntPtr pCustomInfo
	{
		 get { } //Length: 77
		 set { } //Length: 93
	}

	internal AkDynamicSequenceSelectCallbackInfo(IntPtr cPtr, bool cMemoryOwn) { }

	public AkDynamicSequenceSelectCallbackInfo() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public IntPtr get_arExternalSources() { }

	public uint get_audioNodeID() { }

	public int get_msDelay() { }

	public IntPtr get_pCustomInfo() { }

	internal static IntPtr getCPtr(AkDynamicSequenceSelectCallbackInfo obj) { }

	public void set_arExternalSources(IntPtr value) { }

	public void set_audioNodeID(uint value) { }

	public void set_msDelay(int value) { }

	public void set_pCustomInfo(IntPtr value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

