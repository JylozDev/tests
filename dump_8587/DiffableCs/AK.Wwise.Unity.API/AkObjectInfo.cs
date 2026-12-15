//Type is in global namespace

public class AkObjectInfo : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public int iDepth
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public uint objID
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public uint parentID
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	internal AkObjectInfo(IntPtr cPtr, bool cMemoryOwn) { }

	public AkObjectInfo() { }

	public void Clear() { }

	public void Clone(AkObjectInfo other) { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public int get_iDepth() { }

	public uint get_objID() { }

	public uint get_parentID() { }

	internal static IntPtr getCPtr(AkObjectInfo obj) { }

	public static int GetSizeOf() { }

	public void set_iDepth(int value) { }

	public void set_objID(uint value) { }

	public void set_parentID(uint value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

