namespace Epic.OnlineServices.Platform;

internal struct InitializeOptionsInternal : ISettable<InitializeOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_AllocateMemoryFunction; //Field offset: 0x8
	private IntPtr m_ReallocateMemoryFunction; //Field offset: 0x10
	private IntPtr m_ReleaseMemoryFunction; //Field offset: 0x18
	private IntPtr m_ProductName; //Field offset: 0x20
	private IntPtr m_ProductVersion; //Field offset: 0x28
	private IntPtr m_Reserved; //Field offset: 0x30
	private IntPtr m_SystemInitializeOptions; //Field offset: 0x38
	private IntPtr m_OverrideThreadAffinity; //Field offset: 0x40

	public override void Dispose() { }

	public override void Set(ref InitializeOptions other) { }

}

