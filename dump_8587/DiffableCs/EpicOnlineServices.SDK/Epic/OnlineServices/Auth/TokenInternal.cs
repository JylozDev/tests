namespace Epic.OnlineServices.Auth;

internal struct TokenInternal : IGettable<Token>, ISettable<Token>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_App; //Field offset: 0x8
	private IntPtr m_ClientId; //Field offset: 0x10
	private IntPtr m_AccountId; //Field offset: 0x18
	private IntPtr m_AccessToken; //Field offset: 0x20
	private double m_ExpiresIn; //Field offset: 0x28
	private IntPtr m_ExpiresAt; //Field offset: 0x30
	private AuthTokenType m_AuthType; //Field offset: 0x38
	private IntPtr m_RefreshToken; //Field offset: 0x40
	private double m_RefreshExpiresIn; //Field offset: 0x48
	private IntPtr m_RefreshExpiresAt; //Field offset: 0x50

	public override void Dispose() { }

	public override void Get(out Token other) { }

	public override void Set(ref Token other) { }

}

