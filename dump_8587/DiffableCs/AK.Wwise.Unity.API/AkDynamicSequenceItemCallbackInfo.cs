//Type is in global namespace

public class AkDynamicSequenceItemCallbackInfo : AkCallbackInfo
{
	private IntPtr swigCPtr; //Field offset: 0x20

	public uint audioNodeID
	{
		 get { } //Length: 77
	}

	public IntPtr pCustomInfo
	{
		 get { } //Length: 77
	}

	public uint playingID
	{
		 get { } //Length: 77
	}

	internal AkDynamicSequenceItemCallbackInfo(IntPtr cPtr, bool cMemoryOwn) { }

	public AkDynamicSequenceItemCallbackInfo() { }

	protected virtual void Dispose(bool disposing) { }

	public uint get_audioNodeID() { }

	public IntPtr get_pCustomInfo() { }

	public uint get_playingID() { }

	internal static IntPtr getCPtr(AkDynamicSequenceItemCallbackInfo obj) { }

	internal virtual void setCPtr(IntPtr cPtr) { }

}

