//Type is in global namespace

public class AkEventCallbackInfo : AkCallbackInfo
{
	private IntPtr swigCPtr; //Field offset: 0x20

	public uint eventID
	{
		 get { } //Length: 77
	}

	public uint playingID
	{
		 get { } //Length: 77
	}

	internal AkEventCallbackInfo(IntPtr cPtr, bool cMemoryOwn) { }

	public AkEventCallbackInfo() { }

	protected virtual void Dispose(bool disposing) { }

	public uint get_eventID() { }

	public uint get_playingID() { }

	internal static IntPtr getCPtr(AkEventCallbackInfo obj) { }

	internal virtual void setCPtr(IntPtr cPtr) { }

}

