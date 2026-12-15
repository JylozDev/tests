//Type is in global namespace

public class AkDeviceSettings : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public bool bUseStreamCache
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public uint ePoolAttributes
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public float fTargetAutoStmBufferLength
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public IntPtr pIOMemory
	{
		 get { } //Length: 77
		 set { } //Length: 93
	}

	public AkThreadProperties threadProperties
	{
		 get { } //Length: 153
		 set { } //Length: 106
	}

	public uint uGranularity
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public uint uIOMemoryAlignment
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public uint uIOMemorySize
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public uint uMaxCachePinnedBytes
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public uint uMaxConcurrentIO
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	internal AkDeviceSettings(IntPtr cPtr, bool cMemoryOwn) { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public bool get_bUseStreamCache() { }

	public uint get_ePoolAttributes() { }

	public float get_fTargetAutoStmBufferLength() { }

	public IntPtr get_pIOMemory() { }

	public AkThreadProperties get_threadProperties() { }

	public uint get_uGranularity() { }

	public uint get_uIOMemoryAlignment() { }

	public uint get_uIOMemorySize() { }

	public uint get_uMaxCachePinnedBytes() { }

	public uint get_uMaxConcurrentIO() { }

	internal static IntPtr getCPtr(AkDeviceSettings obj) { }

	public void set_bUseStreamCache(bool value) { }

	public void set_ePoolAttributes(uint value) { }

	public void set_fTargetAutoStmBufferLength(float value) { }

	public void set_pIOMemory(IntPtr value) { }

	public void set_threadProperties(AkThreadProperties value) { }

	public void set_uGranularity(uint value) { }

	public void set_uIOMemoryAlignment(uint value) { }

	public void set_uIOMemorySize(uint value) { }

	public void set_uMaxCachePinnedBytes(uint value) { }

	public void set_uMaxConcurrentIO(uint value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

