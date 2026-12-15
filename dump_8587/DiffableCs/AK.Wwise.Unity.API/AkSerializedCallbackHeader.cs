//Type is in global namespace

public class AkSerializedCallbackHeader : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public AkCallbackCategory eCategory
	{
		 get { } //Length: 77
	}

	public uint eType
	{
		 get { } //Length: 77
	}

	public AkSerializedCallbackHeader pNext
	{
		 get { } //Length: 154
	}

	public IntPtr pPackage
	{
		 get { } //Length: 77
	}

	internal AkSerializedCallbackHeader(IntPtr cPtr, bool cMemoryOwn) { }

	public AkSerializedCallbackHeader() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public AkCallbackCategory get_eCategory() { }

	public uint get_eType() { }

	public AkSerializedCallbackHeader get_pNext() { }

	public IntPtr get_pPackage() { }

	internal static IntPtr getCPtr(AkSerializedCallbackHeader obj) { }

	public IntPtr GetData() { }

	internal override void setCPtr(IntPtr cPtr) { }

}

