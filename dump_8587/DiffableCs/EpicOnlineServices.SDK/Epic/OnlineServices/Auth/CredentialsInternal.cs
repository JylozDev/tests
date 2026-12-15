namespace Epic.OnlineServices.Auth;

internal struct CredentialsInternal : ISettable<Credentials>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_Id; //Field offset: 0x8
	private IntPtr m_Token; //Field offset: 0x10
	private LoginCredentialType m_Type; //Field offset: 0x18
	private IntPtr m_SystemAuthCredentialsOptions; //Field offset: 0x20
	private ExternalCredentialType m_ExternalType; //Field offset: 0x28

	public override void Dispose() { }

	public override void Set(ref Credentials other) { }

}

