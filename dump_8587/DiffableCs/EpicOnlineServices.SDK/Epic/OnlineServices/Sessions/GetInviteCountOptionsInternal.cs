namespace Epic.OnlineServices.Sessions;

internal struct GetInviteCountOptionsInternal : ISettable<GetInviteCountOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8

	public override void Dispose() { }

	public override void Set(ref GetInviteCountOptions other) { }

}

