//Type is in global namespace

public class AkDurationCallbackInfo : AkEventCallbackInfo
{
	private IntPtr swigCPtr; //Field offset: 0x28

	public uint audioNodeID
	{
		 get { } //Length: 77
	}

	public bool bStreaming
	{
		 get { } //Length: 77
	}

	public float fDuration
	{
		 get { } //Length: 77
	}

	public float fEstimatedDuration
	{
		 get { } //Length: 77
	}

	public uint mediaID
	{
		 get { } //Length: 77
	}

	internal AkDurationCallbackInfo(IntPtr cPtr, bool cMemoryOwn) { }

	public AkDurationCallbackInfo() { }

	protected virtual void Dispose(bool disposing) { }

	public uint get_audioNodeID() { }

	public bool get_bStreaming() { }

	public float get_fDuration() { }

	public float get_fEstimatedDuration() { }

	public uint get_mediaID() { }

	internal static IntPtr getCPtr(AkDurationCallbackInfo obj) { }

	internal virtual void setCPtr(IntPtr cPtr) { }

}

