//Type is in global namespace

public class AkThreadProperties : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public uint dwAffinityMask
	{
		 get { } //Length: 173
		 set { } //Length: 186
	}

	public int nPriority
	{
		 get { } //Length: 173
		 set { } //Length: 186
	}

	public uint uStackSize
	{
		 get { } //Length: 173
		 set { } //Length: 186
	}

	internal AkThreadProperties(IntPtr cPtr, bool cMemoryOwn) { }

	public AkThreadProperties() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public uint get_dwAffinityMask() { }

	public int get_nPriority() { }

	public uint get_uStackSize() { }

	internal static IntPtr getCPtr(AkThreadProperties obj) { }

	public void set_dwAffinityMask(uint value) { }

	public void set_nPriority(int value) { }

	public void set_uStackSize(uint value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

