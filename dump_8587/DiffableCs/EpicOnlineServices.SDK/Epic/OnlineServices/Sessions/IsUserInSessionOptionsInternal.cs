namespace Epic.OnlineServices.Sessions;

internal struct IsUserInSessionOptionsInternal : ISettable<IsUserInSessionOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_SessionName; //Field offset: 0x8
	private IntPtr m_TargetUserId; //Field offset: 0x10

	public override void Dispose() { }

	public override void Set(ref IsUserInSessionOptions other) { }

}

