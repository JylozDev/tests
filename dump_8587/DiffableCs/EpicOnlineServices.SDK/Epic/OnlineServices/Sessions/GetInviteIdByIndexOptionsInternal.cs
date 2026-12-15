namespace Epic.OnlineServices.Sessions;

internal struct GetInviteIdByIndexOptionsInternal : ISettable<GetInviteIdByIndexOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private uint m_Index; //Field offset: 0x10

	public override void Dispose() { }

	public override void Set(ref GetInviteIdByIndexOptions other) { }

}

