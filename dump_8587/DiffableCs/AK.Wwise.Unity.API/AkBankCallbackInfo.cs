//Type is in global namespace

public class AkBankCallbackInfo : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public uint bankID
	{
		 get { } //Length: 77
	}

	public IntPtr inMemoryBankPtr
	{
		 get { } //Length: 77
	}

	public AKRESULT loadResult
	{
		 get { } //Length: 77
	}

	internal AkBankCallbackInfo(IntPtr cPtr, bool cMemoryOwn) { }

	public AkBankCallbackInfo() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public uint get_bankID() { }

	public IntPtr get_inMemoryBankPtr() { }

	public AKRESULT get_loadResult() { }

	internal static IntPtr getCPtr(AkBankCallbackInfo obj) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

