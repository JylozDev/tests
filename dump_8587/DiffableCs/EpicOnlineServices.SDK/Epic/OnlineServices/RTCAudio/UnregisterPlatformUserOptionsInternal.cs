namespace Epic.OnlineServices.RTCAudio;

internal struct UnregisterPlatformUserOptionsInternal : ISettable<UnregisterPlatformUserOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_PlatformUserId; //Field offset: 0x8

	public override void Dispose() { }

	public override void Set(ref UnregisterPlatformUserOptions other) { }

}

