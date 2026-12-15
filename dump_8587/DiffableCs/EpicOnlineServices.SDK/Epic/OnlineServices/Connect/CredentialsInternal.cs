namespace Epic.OnlineServices.Connect;

internal struct CredentialsInternal : ISettable<Credentials>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_Token; //Field offset: 0x8
	private ExternalCredentialType m_Type; //Field offset: 0x10

	public override void Dispose() { }

	public override void Set(ref Credentials other) { }

}

