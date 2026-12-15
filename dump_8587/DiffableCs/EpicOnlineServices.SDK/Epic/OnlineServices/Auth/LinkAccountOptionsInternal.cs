namespace Epic.OnlineServices.Auth;

internal struct LinkAccountOptionsInternal : ISettable<LinkAccountOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private LinkAccountFlags m_LinkAccountFlags; //Field offset: 0x4
	private IntPtr m_ContinuanceToken; //Field offset: 0x8
	private IntPtr m_LocalUserId; //Field offset: 0x10

	public override void Dispose() { }

	public override void Set(ref LinkAccountOptions other) { }

}

