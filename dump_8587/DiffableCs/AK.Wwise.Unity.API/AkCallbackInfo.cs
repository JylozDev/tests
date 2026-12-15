//Type is in global namespace

public class AkCallbackInfo : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public ulong gameObjID
	{
		 get { } //Length: 77
	}

	public IntPtr pCookie
	{
		 get { } //Length: 77
	}

	internal AkCallbackInfo(IntPtr cPtr, bool cMemoryOwn) { }

	public AkCallbackInfo() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public ulong get_gameObjID() { }

	public IntPtr get_pCookie() { }

	internal static IntPtr getCPtr(AkCallbackInfo obj) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

