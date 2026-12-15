namespace Epic.OnlineServices.Sessions;

internal struct SessionModificationSetAllowedPlatformIdsOptionsInternal : ISettable<SessionModificationSetAllowedPlatformIdsOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_AllowedPlatformIds; //Field offset: 0x8
	private uint m_AllowedPlatformIdsCount; //Field offset: 0x10

	public override void Dispose() { }

	public override void Set(ref SessionModificationSetAllowedPlatformIdsOptions other) { }

}

