namespace Epic.OnlineServices.IntegratedPlatform;

internal struct FinalizeDeferredUserLogoutOptionsInternal : ISettable<FinalizeDeferredUserLogoutOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_PlatformType; //Field offset: 0x8
	private IntPtr m_LocalPlatformUserId; //Field offset: 0x10
	private LoginStatus m_ExpectedLoginStatus; //Field offset: 0x18

	public override void Dispose() { }

	public override void Set(ref FinalizeDeferredUserLogoutOptions other) { }

}

