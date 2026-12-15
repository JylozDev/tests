namespace Epic.OnlineServices.Sessions;

internal struct CreateSessionModificationOptionsInternal : ISettable<CreateSessionModificationOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_SessionName; //Field offset: 0x8
	private IntPtr m_BucketId; //Field offset: 0x10
	private uint m_MaxPlayers; //Field offset: 0x18
	private IntPtr m_LocalUserId; //Field offset: 0x20
	private int m_PresenceEnabled; //Field offset: 0x28
	private IntPtr m_SessionId; //Field offset: 0x30
	private int m_SanctionsEnabled; //Field offset: 0x38
	private IntPtr m_AllowedPlatformIds; //Field offset: 0x40
	private uint m_AllowedPlatformIdsCount; //Field offset: 0x48

	public override void Dispose() { }

	public override void Set(ref CreateSessionModificationOptions other) { }

}

