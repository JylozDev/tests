//Type is in global namespace

public class AkInitializationSettings : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public bool bUseSubFoldersForGeneratedFiles
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public AkDeviceSettings deviceSettings
	{
		 get { } //Length: 154
		 set { } //Length: 104
	}

	public AkInitSettings initSettings
	{
		 get { } //Length: 154
		 set { } //Length: 104
	}

	public AkPlatformInitSettings platformSettings
	{
		 get { } //Length: 153
		 set { } //Length: 106
	}

	public AkStreamMgrSettings streamMgrSettings
	{
		 get { } //Length: 153
		 set { } //Length: 106
	}

	public uint uMemDebugLevel
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public uint uMemoryMediaAllocSizeHuge
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public uint uMemoryMediaReservedLimit
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public uint uMemoryMediaTlsfInitSize
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public uint uMemoryMediaTlsfSpanSize
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public uint uMemoryPrimaryAllocSizeHuge
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public uint uMemoryPrimaryReservedLimit
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public uint uMemoryPrimarySbaInitSize
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public uint uMemoryPrimaryTlsfInitSize
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public uint uMemoryPrimaryTlsfSpanSize
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	internal AkInitializationSettings(IntPtr cPtr, bool cMemoryOwn) { }

	public AkInitializationSettings() { }

	protected override void Dispose(bool disposing) { }

	public override void Dispose() { }

	protected virtual void Finalize() { }

	public bool get_bUseSubFoldersForGeneratedFiles() { }

	public AkDeviceSettings get_deviceSettings() { }

	public AkInitSettings get_initSettings() { }

	public AkPlatformInitSettings get_platformSettings() { }

	public AkStreamMgrSettings get_streamMgrSettings() { }

	public uint get_uMemDebugLevel() { }

	public uint get_uMemoryMediaAllocSizeHuge() { }

	public uint get_uMemoryMediaReservedLimit() { }

	public uint get_uMemoryMediaTlsfInitSize() { }

	public uint get_uMemoryMediaTlsfSpanSize() { }

	public uint get_uMemoryPrimaryAllocSizeHuge() { }

	public uint get_uMemoryPrimaryReservedLimit() { }

	public uint get_uMemoryPrimarySbaInitSize() { }

	public uint get_uMemoryPrimaryTlsfInitSize() { }

	public uint get_uMemoryPrimaryTlsfSpanSize() { }

	internal static IntPtr getCPtr(AkInitializationSettings obj) { }

	public void set_bUseSubFoldersForGeneratedFiles(bool value) { }

	public void set_deviceSettings(AkDeviceSettings value) { }

	public void set_initSettings(AkInitSettings value) { }

	public void set_platformSettings(AkPlatformInitSettings value) { }

	public void set_streamMgrSettings(AkStreamMgrSettings value) { }

	public void set_uMemDebugLevel(uint value) { }

	public void set_uMemoryMediaAllocSizeHuge(uint value) { }

	public void set_uMemoryMediaReservedLimit(uint value) { }

	public void set_uMemoryMediaTlsfInitSize(uint value) { }

	public void set_uMemoryMediaTlsfSpanSize(uint value) { }

	public void set_uMemoryPrimaryAllocSizeHuge(uint value) { }

	public void set_uMemoryPrimaryReservedLimit(uint value) { }

	public void set_uMemoryPrimarySbaInitSize(uint value) { }

	public void set_uMemoryPrimaryTlsfInitSize(uint value) { }

	public void set_uMemoryPrimaryTlsfSpanSize(uint value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

