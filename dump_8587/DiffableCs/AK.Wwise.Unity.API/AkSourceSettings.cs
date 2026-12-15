//Type is in global namespace

public class AkSourceSettings : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public IntPtr pMediaMemory
	{
		 get { } //Length: 173
		 set { } //Length: 188
	}

	public uint sourceID
	{
		 get { } //Length: 173
		 set { } //Length: 186
	}

	public uint uMediaSize
	{
		 get { } //Length: 173
		 set { } //Length: 186
	}

	internal AkSourceSettings(IntPtr cPtr, bool cMemoryOwn) { }

	public AkSourceSettings() { }

	public void Clear() { }

	public void Clone(AkSourceSettings other) { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public IntPtr get_pMediaMemory() { }

	public uint get_sourceID() { }

	public uint get_uMediaSize() { }

	internal static IntPtr getCPtr(AkSourceSettings obj) { }

	public static int GetSizeOf() { }

	public void set_pMediaMemory(IntPtr value) { }

	public void set_sourceID(uint value) { }

	public void set_uMediaSize(uint value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

