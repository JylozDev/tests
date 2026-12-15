namespace Epic.OnlineServices.Connect;

internal struct VerifyIdTokenOptionsInternal : ISettable<VerifyIdTokenOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_IdToken; //Field offset: 0x8

	public override void Dispose() { }

	public override void Set(ref VerifyIdTokenOptions other) { }

}

