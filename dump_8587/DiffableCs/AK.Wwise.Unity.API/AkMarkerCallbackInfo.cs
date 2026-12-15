//Type is in global namespace

public class AkMarkerCallbackInfo : AkEventCallbackInfo
{
	private IntPtr swigCPtr; //Field offset: 0x28

	public string strLabel
	{
		 get { } //Length: 172
	}

	public uint uIdentifier
	{
		 get { } //Length: 77
	}

	public uint uPosition
	{
		 get { } //Length: 77
	}

	internal AkMarkerCallbackInfo(IntPtr cPtr, bool cMemoryOwn) { }

	public AkMarkerCallbackInfo() { }

	protected virtual void Dispose(bool disposing) { }

	public string get_strLabel() { }

	public uint get_uIdentifier() { }

	public uint get_uPosition() { }

	internal static IntPtr getCPtr(AkMarkerCallbackInfo obj) { }

	internal virtual void setCPtr(IntPtr cPtr) { }

}

